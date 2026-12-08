using System;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class PatchOfflineServer
{
    static void ReplaceOfflinePlayerString(MethodDefinition method, MethodReference getAccRef)
    {
        var il = method.Body.GetILProcessor();
        var targets = method.Body.Instructions
            .Where(i => i.OpCode == OpCodes.Ldstr && (string)i.Operand == "offline_player")
            .ToList();
        foreach (var ins in targets)
        {
            il.Replace(ins, il.Create(OpCodes.Call, getAccRef));
        }
    }

    static void Main(string[] args)
    {
        string managedDir = @"apk_extracted\assets\bin\Data\Managed";
        string offlinePath = Path.Combine(managedDir, "OfflineServer.dll");
        string backupPath = @"tools\OfflineServer.dll.bak";
        string syncPath = Path.Combine(managedDir, "SupabaseSync.dll");

        if (!File.Exists(backupPath))
        {
            File.Copy(offlinePath, backupPath, true);
            Console.WriteLine("Backed up original OfflineServer.dll -> " + backupPath);
        }
        else
        {
            File.Copy(backupPath, offlinePath, true);
            Console.WriteLine("Restored clean OfflineServer.dll from backup.");
        }

        var resolver = new DefaultAssemblyResolver();
        resolver.AddSearchDirectory(managedDir);

        var syncAsm = AssemblyDefinition.ReadAssembly(syncPath);
        var syncType = syncAsm.MainModule.GetType("SupabaseSync.SyncClient");
        var pullMethod = syncType.Methods.First(m => m.Name == "PullSave");
        var pushMethod = syncType.Methods.First(m => m.Name == "PushSave");
        var logMethod = syncType.Methods.First(m => m.Name == "LogAction");
        var getAccMethod = syncType.Methods.First(m => m.Name == "GetCurrentAccount");
        var getSaveFileMethod = syncType.Methods.First(m => m.Name == "GetSaveFileName");
        var prepAccMethod = syncType.Methods.First(m => m.Name == "PrepareAccount");
        var sanitizeMethod = syncType.Methods.First(m => m.Name == "SanitizeBrokenHeroes");

        var featType = syncAsm.MainModule.GetType("SupabaseSync.FeatureHandlers");
        var tryHandleMethod = featType.Methods.First(m => m.Name == "TryHandle");
        var authType = syncAsm.MainModule.GetType("SupabaseSync.AuthUI");
        var handleLoginMethod = authType.Methods.First(m => m.Name == "HandleOnLoginServer");
        var drawAuthMethod = authType.Methods.First(m => m.Name == "Draw");
        var blockAuthMethod = authType.Methods.First(m => m.Name == "IsBlockingInput");

        var module = ModuleDefinition.ReadModule(
            offlinePath,
            new ReaderParameters { AssemblyResolver = resolver, ReadWrite = false }
        );

        var pullRef = module.ImportReference(pullMethod);
        var pushRef = module.ImportReference(pushMethod);
        var logRef = module.ImportReference(logMethod);
        var getAccRef = module.ImportReference(getAccMethod);
        var getSaveFileRef = module.ImportReference(getSaveFileMethod);
        var prepAccRef = module.ImportReference(prepAccMethod);
        var sanitizeRef = module.ImportReference(sanitizeMethod);
        var tryHandleRef = module.ImportReference(tryHandleMethod);
        var handleLoginRef = module.ImportReference(handleLoginMethod);
        var drawAuthRef = module.ImportReference(drawAuthMethod);
        var blockAuthRef = module.ImportReference(blockAuthMethod);

        // --- OfflineServer hooks ---
        var srvType = module.GetType("OfflineEmulator.OfflineServer");
        var getSavePath = srvType.Methods.First(m => m.Name == "get_SaveFilePath");
        var accountField = srvType.Fields.First(f => f.Name == "_accountName");

        // -1. get_SaveFilePath() -> per-account save filename
        {
            var il = getSavePath.Body.GetILProcessor();
            var target = getSavePath.Body.Instructions.FirstOrDefault(
                i => i.OpCode == OpCodes.Ldstr && (string)i.Operand == "lmht_offline_save.json"
            );
            if (target != null)
            {
                il.InsertBefore(target, il.Create(OpCodes.Ldarg_0));
                il.InsertBefore(target, il.Create(OpCodes.Ldfld, accountField));
                il.Replace(target, il.Create(OpCodes.Call, getSaveFileRef));
                Console.WriteLine("Hooked get_SaveFilePath() -> per-account");
            }
        }

        // 0. EnsureInitialized(string account) start -> PrepareAccount(this, account), end -> SanitizeBrokenHeroes(this)
        var ensureInit = srvType.Methods.First(m => m.Name == "EnsureInitialized");
        {
            var il = ensureInit.Body.GetILProcessor();
            var first = ensureInit.Body.Instructions[0];
            il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
            il.InsertBefore(first, il.Create(OpCodes.Ldarg_1));
            il.InsertBefore(first, il.Create(OpCodes.Call, prepAccRef));
            var rets = ensureInit.Body.Instructions.Where(i => i.OpCode == OpCodes.Ret).ToList();
            foreach (var ret in rets)
            {
                il.InsertBefore(ret, il.Create(OpCodes.Ldarg_0));
                il.InsertBefore(ret, il.Create(OpCodes.Call, sanitizeRef));
            }
            Console.WriteLine("Hooked EnsureInitialized()");
        }

        // 1. LoadState() start -> PullSave
        var loadState = srvType.Methods.First(m => m.Name == "LoadState");
        {
            var il = loadState.Body.GetILProcessor();
            var first = loadState.Body.Instructions[0];
            il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
            il.InsertBefore(first, il.Create(OpCodes.Call, getSavePath));
            il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
            il.InsertBefore(first, il.Create(OpCodes.Ldfld, accountField));
            il.InsertBefore(first, il.Create(OpCodes.Call, pullRef));
            Console.WriteLine("Hooked LoadState()");
        }

        // 2. SaveState() before Ret -> PushSave
        var saveState = srvType.Methods.First(m => m.Name == "SaveState");
        {
            var il = saveState.Body.GetILProcessor();
            var rets = saveState.Body.Instructions.Where(i => i.OpCode == OpCodes.Ret).ToList();
            foreach (var ret in rets)
            {
                il.InsertBefore(ret, il.Create(OpCodes.Ldarg_0));
                il.InsertBefore(ret, il.Create(OpCodes.Call, getSavePath));
                il.InsertBefore(ret, il.Create(OpCodes.Ldarg_0));
                il.InsertBefore(ret, il.Create(OpCodes.Ldfld, accountField));
                il.InsertBefore(ret, il.Create(OpCodes.Call, pushRef));
            }
            Console.WriteLine("Hooked SaveState() (" + rets.Count + " ret points)");
        }

        // 3. Dispatch() start -> LogAction + FeatureHandlers.TryHandle
        var dispatch = srvType.Methods.First(m => m.Name == "Dispatch");
        {
            var il = dispatch.Body.GetILProcessor();
            var first = dispatch.Body.Instructions[0];
            il.InsertBefore(first, il.Create(OpCodes.Ldarg_1));
            il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
            il.InsertBefore(first, il.Create(OpCodes.Ldfld, accountField));
            il.InsertBefore(first, il.Create(OpCodes.Call, logRef));

            il.InsertBefore(first, il.Create(OpCodes.Ldarg_1));
            il.InsertBefore(first, il.Create(OpCodes.Ldarg_2));
            il.InsertBefore(first, il.Create(OpCodes.Ldarg_3));
            il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
            il.InsertBefore(first, il.Create(OpCodes.Call, tryHandleRef));
            il.InsertBefore(first, il.Create(OpCodes.Brfalse_S, first));
            il.InsertBefore(first, il.Create(OpCodes.Ret));
            Console.WriteLine("Hooked Dispatch() + FeatureHandlers");
        }

        // --- OfflineBridge hooks (Login / Register UI) ---
        var bridgeType = module.GetType("OfflineEmulator.OfflineBridge");

        // 4. OnLoginPlat: use GetCurrentAccount()
        var onLoginPlat = bridgeType.Methods.First(m => m.Name == "OnLoginPlat");
        ReplaceOfflinePlayerString(onLoginPlat, getAccRef);
        Console.WriteLine("Hooked OnLoginPlat()");

        // 5. OnLoginServer: gate behind AuthUI.HandleOnLoginServer(mgr) + use GetCurrentAccount()
        var onLoginServer = bridgeType.Methods.First(m => m.Name == "OnLoginServer");
        ReplaceOfflinePlayerString(onLoginServer, getAccRef);
        {
            var il = onLoginServer.Body.GetILProcessor();
            var origFirst = onLoginServer.Body.Instructions[0];
            il.InsertBefore(origFirst, il.Create(OpCodes.Ldarg_0));
            il.InsertBefore(origFirst, il.Create(OpCodes.Call, handleLoginRef));
            il.InsertBefore(origFirst, il.Create(OpCodes.Brtrue_S, origFirst));
            il.InsertBefore(origFirst, il.Create(OpCodes.Ret));
            Console.WriteLine("Hooked OnLoginServer()");
        }

        // 6. OnGUI: draw AuthUI after OfflineAdminUI
        var onGui = bridgeType.Methods.First(m => m.Name == "OnGUI");
        {
            var il = onGui.Body.GetILProcessor();
            var ret = onGui.Body.Instructions.Last(i => i.OpCode == OpCodes.Ret);
            il.InsertBefore(ret, il.Create(OpCodes.Call, drawAuthRef));
            Console.WriteLine("Hooked OnGUI()");
        }

        // 7. ShouldBlockGameInput: OfflineAdminUI.IsBlockingInput() || AuthUI.IsBlockingInput()
        var shouldBlock = bridgeType.Methods.First(m => m.Name == "ShouldBlockGameInput");
        var adminBlock = module.GetType("OfflineEmulator.OfflineAdminUI").Methods.First(m => m.Name == "IsBlockingInput");
        {
            var il = shouldBlock.Body.GetILProcessor();
            shouldBlock.Body.Instructions.Clear();
            shouldBlock.Body.Variables.Clear();
            shouldBlock.Body.InitLocals = false;
            var retTrue = il.Create(OpCodes.Ldc_I4_1);
            var retInst = il.Create(OpCodes.Ret);
            il.Append(il.Create(OpCodes.Call, adminBlock));
            il.Append(il.Create(OpCodes.Brtrue_S, retTrue));
            il.Append(il.Create(OpCodes.Call, blockAuthRef));
            il.Append(retInst);
            il.Append(retTrue);
            il.Append(il.Create(OpCodes.Ret));
            Console.WriteLine("Hooked ShouldBlockGameInput()");
        }

        module.Write(offlinePath + ".patched");
        module.Dispose();
        File.Copy(offlinePath + ".patched", offlinePath, true);
        File.Delete(offlinePath + ".patched");
        Console.WriteLine("Successfully patched OfflineServer.dll!");
    }
}

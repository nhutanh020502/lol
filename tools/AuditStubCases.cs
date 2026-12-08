using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class AuditStubCases {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var asmGame = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        var asmOff = ModuleDefinition.ReadModule(@"tools\OfflineServer.dll.bak", new ReaderParameters { AssemblyResolver = r });

        var disp = asmOff.GetType("OfflineEmulator.OfflineServer").Methods.First(m => m.Name == "Dispatch");
        var ins = disp.Body.Instructions;

        // Collect opcodes whose switch target immediately calls HideConnecting or branches to Ret
        var stubOps = new HashSet<int>();
        for (int i = 0; i < ins.Count; i++) {
            if (ins[i].OpCode == OpCodes.Switch) {
                var targets = (Instruction[])ins[i].Operand;
                int baseOp = 0;
                for (int j = i - 1; j >= Math.Max(0, i - 6); j--) {
                    if (ins[j].OpCode == OpCodes.Sub && j > 0 && (ins[j-1].OpCode == OpCodes.Ldc_I4 || ins[j-1].OpCode == OpCodes.Ldc_I4_S)) {
                        baseOp = Convert.ToInt32(ins[j-1].Operand);
                        break;
                    }
                }
                for (int k = 0; k < targets.Length; k++) {
                    var t = targets[k];
                    // If target is Ret/Br or calls HideConnecting within 2 instructions
                    bool isStub = (t.OpCode == OpCodes.Ret || t.OpCode == OpCodes.Br || t.OpCode == OpCodes.Br_S);
                    if (!isStub && t.Next != null && t.Next.Operand is MethodReference && ((MethodReference)t.Next.Operand).Name == "HideConnecting")
                        isStub = true;
                    if (isStub) stubOps.Add(baseOp + k);
                }
            }
        }

        var appImpl = asmGame.GetType("AppImpl");
        foreach (var md in appImpl.Methods.Where(m => m.HasBody && m.Name != ".ctor").OrderBy(m => m.Name)) {
            var mins = md.Body.Instructions;
            for (int i = 0; i < mins.Count; i++) {
                var mr = mins[i].Operand as MethodReference;
                if (mr != null && mr.DeclaringType.Name == "AppInvoker" && mr.Name == "CallServer") {
                    int op = -1;
                    for (int j = 0; j < i; j++) {
                        if (mins[j].OpCode == OpCodes.Newarr) break;
                        if (mins[j].OpCode == OpCodes.Ldc_I4 || mins[j].OpCode == OpCodes.Ldc_I4_S)
                            op = Convert.ToInt32(mins[j].Operand);
                        else if (mins[j].OpCode.Code >= Code.Ldc_I4_0 && mins[j].OpCode.Code <= Code.Ldc_I4_8)
                            op = mins[j].OpCode.Code - Code.Ldc_I4_0;
                    }
                    if (stubOps.Contains(op)) {
                        Console.WriteLine(string.Format("[STUB] op={0,-5} | AppImpl::{1}", op, md.Name));
                    }
                }
            }
        }
    }
}

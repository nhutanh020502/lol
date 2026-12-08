using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class AuditMailAndUnhandled {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var asmGame = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        var asmOff = ModuleDefinition.ReadModule(@"tools\OfflineServer.dll.bak", new ReaderParameters { AssemblyResolver = r });

        // List all AppImpl methods and their exact opcode passed to CallServer
        var appImpl = asmGame.GetType("AppImpl");
        var map = new SortedDictionary<int, string>();
        foreach (var md in appImpl.Methods.Where(m => m.HasBody && m.Name != ".ctor")) {
            var ins = md.Body.Instructions;
            for (int i = 0; i < ins.Count; i++) {
                var mr = ins[i].Operand as MethodReference;
                if (mr != null && mr.DeclaringType.Name == "AppInvoker" && mr.Name == "CallServer") {
                    int op = -1;
                    // Opcode is the first ldc.i4 before newarr (or before callvirt CallServer)
                    for (int j = 0; j < i; j++) {
                        if (ins[j].OpCode == OpCodes.Newarr) break;
                        if (ins[j].OpCode == OpCodes.Ldc_I4 || ins[j].OpCode == OpCodes.Ldc_I4_S) {
                            op = Convert.ToInt32(ins[j].Operand);
                            break;
                        }
                        if (ins[j].OpCode.Code >= Code.Ldc_I4_0 && ins[j].OpCode.Code <= Code.Ldc_I4_8) {
                            op = ins[j].OpCode.Code - Code.Ldc_I4_0;
                            break;
                        }
                    }
                    if (!map.ContainsKey(op)) map[op] = md.Name;
                    else map[op] += ", " + md.Name;
                }
            }
        }
        foreach (var kv in map) {
            Console.WriteLine(string.Format("op={0,-5} -> {1}", kv.Key, kv.Value));
        }
    }
}

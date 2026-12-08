using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class AuditCalls {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var asmGame = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        var asmOff = ModuleDefinition.ReadModule(@"tools\OfflineServer.dll.bak", new ReaderParameters { AssemblyResolver = r });

        // Find all ServerScript methods (or CallServer callers)
        var ss = asmGame.GetType("ServerScript");
        if (ss != null) {
            Console.WriteLine("ServerScript methods: " + ss.Methods.Count);
            foreach (var m in ss.Methods.Where(x => x.Name != ".ctor" && x.Name != ".cctor")) {
                int op = -1;
                if (m.HasBody) {
                    foreach (var ins in m.Body.Instructions) {
                        if (ins.OpCode == OpCodes.Ldc_I4 || ins.OpCode == OpCodes.Ldc_I4_S) {
                            op = Convert.ToInt32(ins.Operand);
                            break;
                        }
                    }
                }
                Console.WriteLine("  [" + op + "] " + m.Name);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class AuditOpcodes {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");

        var asmGame = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        var asmOff = ModuleDefinition.ReadModule(@"tools\OfflineServer.dll.bak", new ReaderParameters { AssemblyResolver = r });

        // 1. Find enums or opcode constants in Assembly-CSharp.dll
        foreach (var t in asmGame.Types) {
            if (t.Name.Contains("Opcode") || t.Name.Contains("RPC") || t.Name.Contains("NetCmd") || t.Name.Contains("Proto")) {
                Console.WriteLine("GAME TYPE: " + t.FullName + (t.IsEnum ? " [ENUM]" : ""));
                if (t.IsEnum) {
                    foreach (var f in t.Fields.Where(x => x.HasConstant).Take(80)) {
                        Console.WriteLine("  " + f.Name + " = " + f.Constant);
                    }
                }
            }
        }

        // 2. Find all opcodes handled in OfflineServer.Dispatch
        var srv = asmOff.GetType("OfflineEmulator.OfflineServer");
        var disp = srv.Methods.First(m => m.Name == "Dispatch");
        var handled = new HashSet<int>();
        foreach (var ins in disp.Body.Instructions) {
            if (ins.OpCode == OpCodes.Switch) {
                var targets = (Instruction[])ins.Operand;
                Console.WriteLine("Dispatch switch cases: " + targets.Length);
            }
            if (ins.OpCode == OpCodes.Ldc_I4 || ins.OpCode == OpCodes.Ldc_I4_S) {
                int v = Convert.ToInt32(ins.Operand);
                if (v >= 100 && v <= 50000) handled.Add(v);
            }
        }
        Console.WriteLine("Numeric constants in Dispatch (100..50000): " + string.Join(", ", handled.OrderBy(x => x).Select(x => x.ToString()).ToArray()));
    }
}

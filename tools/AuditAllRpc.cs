using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class AuditAllRpc {
    static HashSet<int> GetHandledOpcodes(MethodDefinition disp) {
        var set = new HashSet<int>();
        // Walk instructions: before each Switch, look back for Sub (ldarg.1 - base)
        var ins = disp.Body.Instructions;
        for (int i = 0; i < ins.Count; i++) {
            if (ins[i].OpCode == OpCodes.Switch) {
                var targets = (Instruction[])ins[i].Operand;
                int baseOp = 0;
                // Look back up to 5 instructions for ldc.i4 before sub
                for (int j = i - 1; j >= Math.Max(0, i - 6); j--) {
                    if (ins[j].OpCode == OpCodes.Sub && j > 0 && (ins[j-1].OpCode == OpCodes.Ldc_I4 || ins[j-1].OpCode == OpCodes.Ldc_I4_S)) {
                        baseOp = Convert.ToInt32(ins[j-1].Operand);
                        break;
                    }
                }
                for (int k = 0; k < targets.Length; k++) {
                    // If target != default ret/break, it's handled
                    set.Add(baseOp + k);
                }
            }
            if ((ins[i].OpCode == OpCodes.Beq || ins[i].OpCode == OpCodes.Beq_S) && i > 0) {
                if (ins[i-1].OpCode == OpCodes.Ldc_I4 || ins[i-1].OpCode == OpCodes.Ldc_I4_S) {
                    set.Add(Convert.ToInt32(ins[i-1].Operand));
                }
            }
        }
        return set;
    }

    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var asmGame = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        var asmOff = ModuleDefinition.ReadModule(@"tools\OfflineServer.dll.bak", new ReaderParameters { AssemblyResolver = r });

        var disp = asmOff.GetType("OfflineEmulator.OfflineServer").Methods.First(m => m.Name == "Dispatch");
        var handled = GetHandledOpcodes(disp);

        var callers = new List<string>();
        foreach (var t in asmGame.Types) {
            foreach (var md in t.Methods) {
                if (!md.HasBody) continue;
                var ins = md.Body.Instructions;
                for (int i = 0; i < ins.Count; i++) {
                    var mr = ins[i].Operand as MethodReference;
                    if (mr != null && mr.DeclaringType.Name == "AppInvoker" && mr.Name == "CallServer") {
                        int op = -1;
                        for (int j = i - 1; j >= Math.Max(0, i - 15); j--) {
                            if (ins[j].OpCode == OpCodes.Ldc_I4 || ins[j].OpCode == OpCodes.Ldc_I4_S) {
                                int v = Convert.ToInt32(ins[j].Operand);
                                if (v >= 100 && v <= 5000) { op = v; break; }
                            }
                        }
                        string tag = handled.Contains(op) ? "OK" : "MISSING";
                        callers.Add(string.Format("[{0}] op={1} in {2}::{3}", tag, op, t.Name, md.Name));
                    }
                }
            }
        }
        foreach (var c in callers.Where(x => x.StartsWith("[MISSING]")).Distinct().OrderBy(x => x)) {
            Console.WriteLine(c);
        }
        Console.WriteLine("--- Summary ---");
        Console.WriteLine("Total CallServer sites: " + callers.Count + ", Missing: " + callers.Count(x => x.StartsWith("[MISSING]")));
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class AuditMissingReal {
    static HashSet<int> GetHandledOpcodes(MethodDefinition disp) {
        var set = new HashSet<int>();
        var ins = disp.Body.Instructions;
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
                for (int k = 0; k < targets.Length; k++) set.Add(baseOp + k);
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
        // Add our FeatureHandlers opcodes
        foreach (int x in new[] { 1200, 1300, 1400, 1401, 1600, 1601, 1602, 1603 }) handled.Add(x);

        var appImpl = asmGame.GetType("AppImpl");
        foreach (var md in appImpl.Methods.Where(m => m.HasBody && m.Name != ".ctor").OrderBy(m => m.Name)) {
            var ins = md.Body.Instructions;
            for (int i = 0; i < ins.Count; i++) {
                var mr = ins[i].Operand as MethodReference;
                if (mr != null && mr.DeclaringType.Name == "AppInvoker" && mr.Name == "CallServer") {
                    // Find ldc.i4 right before newarr System.Object (or before CallServer if args=0)
                    int op = -1;
                    for (int j = 0; j < i; j++) {
                        if (ins[j].OpCode == OpCodes.Newarr) break;
                        if (ins[j].OpCode == OpCodes.Ldc_I4 || ins[j].OpCode == OpCodes.Ldc_I4_S) {
                            op = Convert.ToInt32(ins[j].Operand);
                        } else if (ins[j].OpCode.Code >= Code.Ldc_I4_0 && ins[j].OpCode.Code <= Code.Ldc_I4_8) {
                            op = ins[j].OpCode.Code - Code.Ldc_I4_0;
                        }
                    }
                    if (!handled.Contains(op)) {
                        Console.WriteLine(string.Format("[UNHANDLED] op={0,-5} | AppImpl::{1}", op, md.Name));
                    }
                }
            }
        }
    }
}

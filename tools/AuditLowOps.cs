using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class AuditLowOps {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var asmGame = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        var appImpl = asmGame.GetType("AppImpl");

        foreach (var md in appImpl.Methods.Where(m => m.HasBody && m.Name != ".ctor")) {
            var ins = md.Body.Instructions;
            for (int i = 0; i < ins.Count; i++) {
                var mr = ins[i].Operand as MethodReference;
                if (mr != null && mr.DeclaringType.Name == "AppInvoker" && mr.Name == "CallServer") {
                    // First arg to CallServer is short opcode (often loaded right after 'this' or near start)
                    int op = -1;
                    for (int j = Math.Max(0, i - 15); j < i; j++) {
                        if (ins[j].OpCode == OpCodes.Ldc_I4 || ins[j].OpCode == OpCodes.Ldc_I4_S) {
                            op = Convert.ToInt32(ins[j].Operand);
                            break;
                        }
                        if (ins[j].OpCode.Code >= Code.Ldc_I4_0 && ins[j].OpCode.Code <= Code.Ldc_I4_8) {
                            op = ins[j].OpCode.Code - Code.Ldc_I4_0;
                            break;
                        }
                    }
                    if (op >= 0 && op < 100) {
                        Console.WriteLine(string.Format("op={0,-3} | AppImpl::{1}", op, md.Name));
                    }
                }
            }
        }
    }
}

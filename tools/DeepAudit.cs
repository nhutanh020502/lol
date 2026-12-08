using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class DeepAudit {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var asmGame = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        var appImpl = asmGame.GetType("AppImpl");
        foreach (var name in new[] { "playerLogout", "playerGetFundBonus", "playerReconnect", "playerAttachAccount", "announcement", "playerStatIncrease", "playerStatMax", "BossStartBattle" }) {
            var md = appImpl.Methods.FirstOrDefault(m => m.Name == name);
            if (md == null) continue;
            int op = -1;
            foreach (var ins in md.Body.Instructions) {
                if (ins.OpCode == OpCodes.Ldc_I4 || ins.OpCode == OpCodes.Ldc_I4_S) {
                    op = Convert.ToInt32(ins.Operand);
                    break;
                }
                if (ins.OpCode.Code >= Code.Ldc_I4_0 && ins.OpCode.Code <= Code.Ldc_I4_8) {
                    op = ins.OpCode.Code - Code.Ldc_I4_0;
                    break;
                }
            }
            Console.WriteLine(name + " -> opcode=" + op);
        }
    }
}

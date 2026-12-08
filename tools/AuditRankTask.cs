using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class AuditRankTask {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var m = ModuleDefinition.ReadModule(@"tools\OfflineServer.dll.bak", new ReaderParameters { AssemblyResolver = r });
        var srv = m.GetType("OfflineEmulator.OfflineServer");
        foreach (var name in new[] { "HandleTaskReward", "HandleActivityList", "HandleActivityReceiveAward", "EnsureArenaBots" }) {
            var md = srv.Methods.First(x => x.Name == name);
            Console.WriteLine("=== " + name + " (IL=" + md.Body.Instructions.Count + ") ===");
            foreach (var ins in md.Body.Instructions.Where(i => i.Operand is MethodReference || i.OpCode == OpCodes.Ldstr)) {
                if (ins.OpCode == OpCodes.Ldstr)
                    Console.WriteLine("  STR: \"" + ins.Operand + "\"");
                else {
                    var mr = (MethodReference)ins.Operand;
                    if (mr.DeclaringType.Name == "ClientInterface" || mr.DeclaringType.Name == "OfflineServer")
                        Console.WriteLine("  CALL: " + mr.DeclaringType.Name + "::" + mr.Name);
                }
            }
        }
    }
}

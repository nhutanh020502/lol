using System;
using System.Linq;
using Mono.Cecil;

class DumpBattleState {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var m = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        var bs = m.GetType("BattleState");
        foreach (var md in bs.Methods.Where(x => x.Name == "StartBattle")) {
            var ps = string.Join(", ", md.Parameters.Select(p => p.ParameterType.Name).ToArray());
            if (ps.Contains("BossBattleReport")) {
                Console.WriteLine("=== BattleState::StartBattle(" + ps + ") ===");
                foreach (var ins in md.Body.Instructions) Console.WriteLine("  " + ins);
            }
        }
    }
}

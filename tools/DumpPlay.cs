using System;
using System.Linq;
using Mono.Cecil;

class DumpPlay {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var m = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        var t = m.GetType("PlayBackMgr");
        foreach (var md in t.Methods.Where(x => x.Name == "Play")) {
            var ps = string.Join(", ", md.Parameters.Select(p => p.ParameterType.Name).ToArray());
            if (ps == "PlayBackEntityBase") {
                Console.WriteLine("=== PlayBackMgr::Play(PlayBackEntityBase) ===");
                foreach (var ins in md.Body.Instructions) Console.WriteLine("  " + ins);
            }
        }
    }
}

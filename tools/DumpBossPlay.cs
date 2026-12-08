using System;
using System.Linq;
using Mono.Cecil;

class DumpBossPlay {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var m = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        var ci = m.GetType("BossCmder");
        var md = ci.Methods.First(x => x.Name == "BossPlayBattle");
        Console.WriteLine("=== ClientImpl::BossPlayBattle ===");
        foreach (var ins in md.Body.Instructions) Console.WriteLine("  " + ins);
    }
}

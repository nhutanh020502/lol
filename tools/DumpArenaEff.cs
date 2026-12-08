using System;
using System.Linq;
using Mono.Cecil;

class DumpArenaEff {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var m = ModuleDefinition.ReadModule(@"tools\OfflineServer.dll.bak", new ReaderParameters { AssemblyResolver = r });
        var t = m.GetType("OfflineEmulator.OfflineServer");
        var md = t.Methods.First(x => x.Name == "BuildSimpleArenaEffects");
        foreach (var ins in md.Body.Instructions.Take(110)) Console.WriteLine("  " + ins);
    }
}

using System;
using System.Linq;
using Mono.Cecil;

class DumpReplay {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var m = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        var t = m.GetType("UnitBrain");
        var md = t.Methods.First(x => x.Name == "ReplayBeHurted");
        foreach (var ins in md.Body.Instructions.Skip(70).Take(80)) Console.WriteLine("  " + ins);
    }
}

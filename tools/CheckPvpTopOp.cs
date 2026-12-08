using System;
using System.Linq;
using Mono.Cecil;

class CheckPvpTopOp {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var m = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        var md = m.GetType("AppImpl").Methods.First(x => x.Name == "pvpGetTops");
        foreach (var ins in md.Body.Instructions) Console.WriteLine("  " + ins);
        var aw = m.GetType("ArenaWrap");
        Console.WriteLine("=== ArenaWrap fields ===");
        foreach (var f in aw.Fields) Console.WriteLine("  " + f.FieldType.Name + " " + f.Name);
    }
}

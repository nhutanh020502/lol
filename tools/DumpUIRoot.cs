using System;
using System.Linq;
using Mono.Cecil;

class DumpUIRoot {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var m = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        var t = m.GetType("UIRoot");
        foreach (var f in t.Fields) Console.WriteLine("UIRoot field: " + f.FieldType.Name + " " + f.Name);
        var md = t.Methods.First(x => x.Name == "get_activeHeight");
        Console.WriteLine("=== UIRoot.get_activeHeight ===");
        foreach (var ins in md.Body.Instructions) Console.WriteLine("  " + ins);
    }
}

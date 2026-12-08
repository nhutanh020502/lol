using System;
using System.Linq;
using Mono.Cecil;

class DumpCalc {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var m = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        var t = m.GetType("BaseFrame");
        var md = t.Methods.First(x => x.Name == "CalcViewport");
        foreach (var ins in md.Body.Instructions) Console.WriteLine("  " + ins);
    }
}

using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class FindViewport {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var m = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        foreach (var t in m.Types) {
            foreach (var md in t.Methods) {
                if (!md.HasBody) continue;
                foreach (var ins in md.Body.Instructions) {
                    var mr = ins.Operand as MethodReference;
                    if (mr != null && (mr.Name == "set_rect" || mr.Name == "SetResolution" || mr.Name == "set_aspect")) {
                        Console.WriteLine(t.FullName + "::" + md.Name + " -> " + mr.DeclaringType.Name + "::" + mr.Name);
                    }
                }
            }
        }
    }
}

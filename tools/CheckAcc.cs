using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class CheckAcc {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var m = ModuleDefinition.ReadModule(@"tools\OfflineServer.dll.bak", new ReaderParameters { AssemblyResolver = r });
        foreach (var t in m.Types) {
            foreach (var md in t.Methods) {
                if (!md.HasBody) continue;
                foreach (var ins in md.Body.Instructions) {
                    if (ins.OpCode == OpCodes.Ldstr && ((string)ins.Operand).Contains("offline")) {
                        Console.WriteLine(t.Name + "::" + md.Name + " -> \"" + ins.Operand + "\"");
                    }
                }
            }
        }
    }
}

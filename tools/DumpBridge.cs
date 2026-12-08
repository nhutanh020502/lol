using System;
using System.Linq;
using Mono.Cecil;

class Dump {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var m = ModuleDefinition.ReadModule(@"tools\OfflineServer.dll.bak", new ReaderParameters { AssemblyResolver = r });
        var b = m.GetType("OfflineEmulator.OfflineBridge");
        foreach (var name in new[] { "OnLoginPlat", "OnLoginServer", "ShouldBlockGameInput", "OnGUI" }) {
            var md = b.Methods.First(x => x.Name == name);
            Console.WriteLine("=== " + name + " ===");
            foreach (var ins in md.Body.Instructions) Console.WriteLine("  " + ins);
        }
    }
}

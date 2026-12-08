using System;
using System.Linq;
using Mono.Cecil;

class DumpStubs {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var m = ModuleDefinition.ReadModule(@"tools\OfflineServer.dll.bak", new ReaderParameters { AssemblyResolver = r });
        var srv = m.GetType("OfflineEmulator.OfflineServer");
        foreach (var name in new[] { "HandleLuckPlateBuy", "HandleRuneCastReset", "HandleLuckPlateRefresh" }) {
            var md = srv.Methods.First(x => x.Name == name);
            Console.WriteLine("=== " + name + " ===");
            foreach (var ins in md.Body.Instructions) Console.WriteLine("  " + ins);
        }
    }
}

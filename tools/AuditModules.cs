using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class AuditModules {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var m = ModuleDefinition.ReadModule(@"tools\OfflineServer.dll.bak", new ReaderParameters { AssemblyResolver = r });
        var srv = m.GetType("OfflineEmulator.OfflineServer");
        foreach (var md in srv.Methods.Where(x => x.Name.StartsWith("Handle"))) {
            int len = md.HasBody ? md.Body.Instructions.Count : 0;
            bool hasSave = md.HasBody && md.Body.Instructions.Any(i => (i.Operand is MethodReference && ((MethodReference)i.Operand).Name == "SaveState"));
            Console.WriteLine(string.Format("{0,-32} | IL={1,-4} | Save={2}", md.Name, len, hasSave));
        }
    }
}

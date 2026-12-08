using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class DumpInitPlayer {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var m = ModuleDefinition.ReadModule(@"tools\OfflineServer.dll.bak", new ReaderParameters { AssemblyResolver = r });
        var srv = m.GetType("OfflineEmulator.OfflineServer");
        var md = srv.Methods.First(x => x.Name == "InitNewPlayer");
        foreach (var ins in md.Body.Instructions) {
            if (ins.OpCode == OpCodes.Ldc_I4 || ins.OpCode == OpCodes.Ldc_I4_S || (ins.Operand is MethodReference))
                Console.WriteLine("  " + ins);
        }
    }
}

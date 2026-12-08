using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class CheckMailOps {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var asmGame = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });
        var appImpl = asmGame.GetType("AppImpl");
        foreach (var name in new[] { "mailClear", "mailGetAwards", "mailRemove", "mailSend", "playerGetFundBonus", "actSystemList", "actTaskReward", "restPveElite", "buyShop", "pvpNotice" }) {
            var md = appImpl.Methods.FirstOrDefault(m => m.Name == name);
            if (md == null) continue;
            Console.WriteLine("=== AppImpl::" + name + " ===");
            foreach (var ins in md.Body.Instructions.Take(15)) Console.WriteLine("  " + ins);
        }
    }
}

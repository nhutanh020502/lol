using System;
using System.Linq;
using Mono.Cecil;

class InspectMissing {
    static void Main() {
        var r = new DefaultAssemblyResolver();
        r.AddSearchDirectory(@"apk_extracted\assets\bin\Data\Managed");
        var asmGame = ModuleDefinition.ReadModule(@"apk_extracted\assets\bin\Data\Managed\Assembly-CSharp.dll", new ReaderParameters { AssemblyResolver = r });

        var appImpl = asmGame.GetType("AppImpl");
        foreach (var name in new[] { "getAcAward", "buyGoodsM", "GetChatMessages", "SendChatMessage", "BossStartBattle", "BossBoost", "BossRevive" }) {
            var md = appImpl.Methods.FirstOrDefault(m => m.Name == name);
            if (md != null) {
                var ps = string.Join(", ", md.Parameters.Select(p => p.ParameterType.Name + " " + p.Name).ToArray());
                Console.WriteLine("AppImpl::" + name + "(" + ps + ")");
            }
        }

        Console.WriteLine("=== ClientInterface callbacks ===");
        var ci = asmGame.GetType("ClientInterface");
        foreach (var md in ci.Methods.Where(m =>
            m.Name.IndexOf("Chat", StringComparison.OrdinalIgnoreCase) >= 0 ||
            m.Name.IndexOf("Boss", StringComparison.OrdinalIgnoreCase) >= 0 ||
            m.Name.IndexOf("Ac", StringComparison.OrdinalIgnoreCase) >= 0 ||
            m.Name.IndexOf("Award", StringComparison.OrdinalIgnoreCase) >= 0 ||
            m.Name.IndexOf("Goods", StringComparison.OrdinalIgnoreCase) >= 0 ||
            m.Name.IndexOf("Buy", StringComparison.OrdinalIgnoreCase) >= 0)) {
            var ps = string.Join(", ", md.Parameters.Select(p => p.ParameterType.Name + " " + p.Name).ToArray());
            Console.WriteLine("  " + md.Name + "(" + ps + ")");
        }
    }
}

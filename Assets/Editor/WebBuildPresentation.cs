using System.IO;
using System;
using System.Security.Cryptography;

public static class WebBuildPresentation
{
    public static void Apply()
    {
        const string root = "Build/WebGL/";
        string html = File.ReadAllText(root + "index.html");
        // Keep a rebuilt data file from loading alongside a cached, incompatible runtime.
        string buildVersion = Fingerprint(root + "Build/WebGL.wasm") + Fingerprint(root + "Build/WebGL.data");
        foreach (string file in new[] { "WebGL.loader.js", "WebGL.framework.js", "WebGL.wasm", "WebGL.data" })
            html = html.Replace("/" + file + "\"", "/" + file + "?v=" + buildVersion + "\"");
        html = html.Replace("// config.autoSyncPersistentDataPath = true;", "config.autoSyncPersistentDataPath = true;");
        html = html.Replace("</head>", "<meta name=\"viewport\" content=\"width=device-width, initial-scale=1, viewport-fit=cover\"><meta name=\"description\" content=\"The Midnight Express - a vintage railway lounge slot game with a five-spin journey.\"><link rel=\"stylesheet\" href=\"responsive.css\"></head>");
        html = html.Replace("var config = {", "var config = { devicePixelRatio: Math.min(window.devicePixelRatio || 1, 2),");
        html = html.Replace("tabindex=\"-1\"", "tabindex=\"0\" aria-label=\"The Midnight Express slot game. Tap or drag the lever, or press Space to spin.\"");
        html = html.Replace("</body>", "<script src=\"responsive.js\"></script></body>");
        File.WriteAllText(root + "index.html", html);
        File.WriteAllText(root + "responsive.css", @"
html, body { margin: 0; width: 100%; height: 100%; background: #120b21; overflow: hidden; }
#unity-container, #unity-container.unity-desktop, #unity-container.unity-mobile { position: fixed; inset: 0; width: 100%; height: 100%; transform: none; }
#unity-fullscreen-container { width: 100% !important; height: 100% !important; }
#unity-canvas { display: block; width: 100% !important; height: 100% !important; touch-action: none; }
#unity-footer { display: none; }
#unity-canvas:focus-visible { outline: 2px solid #e894bd; outline-offset: -2px; }
#unity-loading-bar { max-width: 80vw; }
");
        File.WriteAllText(root + "responsive.js", @"
(function () {
  function fitGame() {
    const canvas = document.getElementById('unity-canvas');
    const ratio = Math.min(window.devicePixelRatio || 1, 2);
    canvas.style.width = window.innerWidth + 'px';
    canvas.style.height = window.innerHeight + 'px';
    canvas.width = Math.round(window.innerWidth * ratio);
    canvas.height = Math.round(window.innerHeight * ratio);
  }
  window.addEventListener('resize', fitGame);
  document.addEventListener('fullscreenchange', fitGame);
  fitGame();
})();
");
    }

    static string Fingerprint(string path)
    {
        using (var stream = File.OpenRead(path))
        using (var hash = SHA256.Create())
            return BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "").Substring(0, 12).ToLowerInvariant();
    }
}

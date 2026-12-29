using System;
using System.Collections.Generic;

namespace KeyboardRepeatFilter
{
    // Discord's detectable-games list includes executable names that also belong
    // to compilers, shells, and other everyday tools (cl.exe, gh.exe, rg.exe,
    // setup.exe, ...). Matching those names as "a game is running" flips the
    // gaming profile on and off while the user is typing, and each flip used to
    // tear down the keyboard hook. Chatter that arrived in that gap was not
    // filtered. Explicit GameProfileMap entries still win: a name the user mapped
    // from the tray is a game even if it is on this list.
    public static class GameExeDenylist
    {
        private static readonly HashSet<string> Names = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "bash.exe",
            "cl.exe",
            "cmd.exe",
            "conhost.exe",
            "devenv.exe",
            "dotnet.exe",
            "fc.exe",
            "gh.exe",
            "git.exe",
            "installer.exe",
            "lib.exe",
            "link.exe",
            "mono.exe",
            "msbuild.exe",
            "nmake.exe",
            "node.exe",
            "perl.exe",
            "powershell.exe",
            "pwsh.exe",
            "python.exe",
            "pythonw.exe",
            "rg.exe",
            "ruby.exe",
            "sc.exe",
            "setup.exe",
            "sh.exe",
            "uninstall.exe",
            "unitycrashhandler32.exe",
            "unitycrashhandler64.exe",
            "update.exe",
            "zsh.exe"
        };

        public static bool IsDenied(string exeName)
        {
            return !string.IsNullOrWhiteSpace(exeName) && Names.Contains(exeName.Trim());
        }
    }
}

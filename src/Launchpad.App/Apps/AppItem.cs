using System.Windows.Media;

namespace Launchpad.App.Apps;

public sealed class AppItem
{
    public AppItem(string id, string name, string target, bool isUtility = false, bool isCustom = false, bool isShellApplication = false, string? settingKeywords = null)
    {
        Id = id; Name = name; Target = target; IsUtility = isUtility; IsCustom = isCustom; IsShellApplication = isShellApplication;
        NameLower = name.ToLowerInvariant();
        Initials = Launchpad.Core.Apps.AppNameMatcher.InitialsOf(NameLower);
        if (settingKeywords != null) { IsSetting = true; SearchText = (NameLower + " " + settingKeywords).ToLowerInvariant(); }
    }

    /// <summary>A Settings page (<c>ms-settings:</c> link) or Control Panel task: only shown in search results, never on the grid.</summary>
    public bool IsSetting { get; }

    /// <summary>Name plus the extra words a setting is searched by ("storage" also finds "disk space").</summary>
    internal string? SearchText { get; }

    public string Id { get; }
    public string Name { get; }

    /// <summary>Shell parsing name inside <c>shell:AppsFolder</c>, or a direct path for a user-added item.</summary>
    public string Target { get; }

    /// <summary>Installed but not something people open as an app (admin consoles, docs links, updaters...). Kept out of the grid, still searchable.</summary>
    public bool IsUtility { get; }

    /// <summary>A file, shortcut, or folder explicitly added by the user.</summary>
    public bool IsCustom { get; }

    /// <summary>A pinned installed app launched by its shell:AppsFolder parsing name.</summary>
    public bool IsShellApplication { get; }

    public ImageSource? Icon { get; set; }

    internal string NameLower { get; }
    internal string Initials { get; }
}

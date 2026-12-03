using Launchpad.App.Apps;

namespace Launchpad.Tests;

public class SettingsPagesTests
{
    [Fact]
    public void EveryPageIsAUniqueSettingsLinkWithAUniqueName()
    {
        Assert.All(SettingsPages.All, p => Assert.StartsWith("ms-settings:", p.Uri));
        Assert.Equal(SettingsPages.All.Length, SettingsPages.All.Select(p => p.Uri).Distinct().Count());
        Assert.Equal(SettingsPages.All.Length, SettingsPages.All.Select(p => p.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }
}

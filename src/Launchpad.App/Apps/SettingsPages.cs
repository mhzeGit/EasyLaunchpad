namespace Launchpad.App.Apps;

/// <summary>
/// Pages of the Windows Settings app, searchable like apps. Windows has no API that lists them with launch links,
/// so this is Microsoft's documented <c>ms-settings:</c> table with the words people search for. A page a build lacks
/// just opens Settings' home.
/// </summary>
public static class SettingsPages
{
    // Which icon font a page's glyph is in. Glyphs are the ones the Settings search index (ImmersiveControlPanel\Settings\*.xml) gives each page.
    public const bool Fluent = false;        // Segoe Fluent Icons (Windows\Fonts\SegoeIcons.ttf)
    public const bool SettingsFont = true;   // Settings Fluent Icons (the Settings app's own SettingsIcons.ttf)

    public static readonly (string Name, string Uri, string Keywords, int Glyph, bool InSettingsFont)[] All =
    {
        // System
        ("System", "ms-settings:system", "settings", 0xE770, Fluent),
        ("Display", "ms-settings:display", "screen monitor resolution brightness scale scaling orientation refresh rate hdr multiple displays", 0xE770, SettingsFont),
        ("Night light", "ms-settings:nightlight", "blue light warm color temperature display", 0xE770, SettingsFont),
        ("Advanced display settings", "ms-settings:display-advanced", "refresh rate hz monitor display information", 0xE770, SettingsFont),
        ("Graphics settings", "ms-settings:display-advancedgraphics", "gpu graphics performance preference hardware accelerated scheduling", 0xE770, SettingsFont),
        ("HDR", "ms-settings:display-hdr", "high dynamic range video color display", 0xE770, SettingsFont),
        ("Sound", "ms-settings:sound", "audio volume speakers headphones output input microphone", 0xE767, Fluent),
        ("Sound devices", "ms-settings:sound-devices", "audio output input devices speakers microphone", 0xE767, Fluent),
        ("Volume mixer", "ms-settings:apps-volume", "app volume sound audio levels", 0xE767, Fluent),
        ("Notifications", "ms-settings:notifications", "alerts banners do not disturb", 0xEA8F, SettingsFont),
        ("Focus", "ms-settings:focus", "focus session concentration timer do not disturb", 0xE5C4, SettingsFont),
        ("Power & battery", "ms-settings:powersleep", "power sleep battery screen timeout energy saver power mode shutdown", 0xE7E8, Fluent),
        ("Battery saver", "ms-settings:batterysaver", "energy saver battery power", 0xE7E8, Fluent),
        ("Battery usage", "ms-settings:batterysaver-usagedetails", "battery use apps power", 0xE7E8, Fluent),
        ("Storage", "ms-settings:storagesense", "disk drive space free up storage sense cleanup hard drive ssd", 0xEDA2, Fluent),
        ("Storage Sense", "ms-settings:storagepolicies", "automatic cleanup temporary files recycle bin disk space", 0xEDA2, Fluent),
        ("Disks & volumes", "ms-settings:disksandvolumes", "drives partitions format disk volume", 0xEDA2, Fluent),
        ("Where new content is saved", "ms-settings:savelocations", "save locations default drive storage", 0xEDA2, Fluent),
        ("Nearby sharing", "ms-settings:crossdevice", "share files nearby devices", 0xE72D, SettingsFont),
        ("Multitasking", "ms-settings:multitasking", "snap windows alt tab virtual desktops title bar shake", 0xEE40, Fluent),
        ("Activation", "ms-settings:activation", "product key windows license edition upgrade", 0xE930, Fluent),
        ("Troubleshoot", "ms-settings:troubleshoot", "fix problems troubleshooters", 0xE90F, Fluent),
        ("Recovery", "ms-settings:recovery", "reset this pc go back advanced startup restore reinstall", 0xEBC4, Fluent),
        ("Projecting to this PC", "ms-settings:project", "wireless display miracast cast", 0xE7F4, Fluent),
        ("Remote Desktop", "ms-settings:remotedesktop", "rdp remote connection", 0xE8AF, Fluent),
        ("Clipboard", "ms-settings:clipboard", "copy paste history clipboard sync", 0xE77F, Fluent),
        ("About", "ms-settings:about", "pc info system information device specifications rename pc computer name windows version ram processor", 0xE946, Fluent),
        ("Optional features", "ms-settings:optionalfeatures", "add features windows capabilities", 0xF775, SettingsFont),
        ("For developers", "ms-settings:developers", "developer mode sideload powershell terminal", 0xEC7A, Fluent),
        ("Presence sensing", "ms-settings:presence", "wake on approach lock on leave", 0xE425, Fluent),
        ("Energy recommendations", "ms-settings:energyrecommendations", "power saving efficiency", 0xE7E8, Fluent),

        // Bluetooth & devices
        ("Bluetooth & devices", "ms-settings:bluetooth", "bluetooth pair add device wireless headphones", 0xE702, Fluent),
        ("Devices", "ms-settings:connecteddevices", "connected devices other devices add device", 0xE772, Fluent),
        ("Printers & scanners", "ms-settings:printers", "printer scanner print add printer", 0xE749, Fluent),
        ("Mouse", "ms-settings:mousetouchpad", "mouse pointer speed scroll buttons primary button", 0xE962, Fluent),
        ("Touchpad", "ms-settings:devices-touchpad", "trackpad gestures tap scroll", 0xEFA5, Fluent),
        ("Pen & Windows Ink", "ms-settings:pen", "stylus pen handwriting", 0xEDC6, Fluent),
        ("Typing", "ms-settings:typing", "keyboard autocorrect spelling text suggestions touch keyboard", 0xE765, Fluent),
        ("AutoPlay", "ms-settings:autoplay", "autorun removable drive memory card", 0xEC57, Fluent),
        ("USB", "ms-settings:usb", "usb notifications connection", 0xE88E, Fluent),
        ("Cameras", "ms-settings:camera", "webcam camera", 0xE722, Fluent),
        ("Phone Link", "ms-settings:mobile-devices", "phone mobile devices android iphone", 0xE8EA, SettingsFont),
        ("Wheel", "ms-settings:wheel", "dial surface wheel", 0xEE94, Fluent),

        // Network & internet
        ("Network & internet", "ms-settings:network", "internet connection network status", 0xE701, Fluent),
        ("Network status", "ms-settings:network-status", "connection internet network status", 0xE701, Fluent),
        ("Wi-Fi", "ms-settings:network-wifi", "wifi wireless wlan network hidden networks", 0xE701, Fluent),
        ("Manage known Wi-Fi networks", "ms-settings:network-wifisettings", "wifi saved networks forget password", 0xE701, Fluent),
        ("Ethernet", "ms-settings:network-ethernet", "wired lan cable network ip address", 0xE839, Fluent),
        ("VPN", "ms-settings:network-vpn", "vpn virtual private network", 0xE705, Fluent),
        ("Mobile hotspot", "ms-settings:network-mobilehotspot", "hotspot tethering share internet", 0xE704, Fluent),
        ("Airplane mode", "ms-settings:network-airplanemode", "flight mode wireless off", 0xE709, Fluent),
        ("Proxy", "ms-settings:network-proxy", "proxy server network", 0xE968, Fluent),
        ("Dial-up", "ms-settings:network-dialup", "modem dial up", 0xE83C, Fluent),
        ("Data usage", "ms-settings:datausage", "data limit metered network usage", 0xEDA3, Fluent),
        ("Advanced network settings", "ms-settings:network-advancedsettings", "network adapters reset dns ip", 0xEDA3, Fluent),
        ("Cellular", "ms-settings:network-cellular", "mobile data sim lte 5g", 0xE904, Fluent),

        // Personalization
        ("Personalization", "ms-settings:personalization", "customize look appearance", 0xE771, Fluent),
        ("Background", "ms-settings:personalization-background", "wallpaper desktop background picture slideshow spotlight", 0xEB9F, Fluent),
        ("Colors", "ms-settings:colors", "dark mode light mode accent color theme transparency", 0xE2B1, Fluent),
        ("Themes", "ms-settings:themes", "theme desktop icons cursors sounds", 0xE771, Fluent),
        ("Lock screen", "ms-settings:lockscreen", "lock screen picture spotlight", 0xEE3F, Fluent),
        ("Text input", "ms-settings:personalization-textinput", "touch keyboard emoji theme", 0xE765, Fluent),
        ("Start", "ms-settings:personalization-start", "start menu layout recommended recent", 0xE8FC, SettingsFont),
        ("Folders on Start", "ms-settings:personalization-start-places", "start menu folders", 0xE8B7, Fluent),
        ("Taskbar", "ms-settings:taskbar", "taskbar alignment icons system tray corner overflow widgets", 0xE90E, Fluent),
        ("Fonts", "ms-settings:fonts", "font install typeface", 0xE8D2, Fluent),
        ("Device usage", "ms-settings:deviceusage", "customize experience", 0xE771, Fluent),
        ("Dynamic Lighting", "ms-settings:personalization-lighting", "rgb lighting devices", 0xF431, SettingsFont),

        // Apps
        ("Installed apps", "ms-settings:appsfeatures", "apps programs uninstall remove installed apps features", 0xE71D, Fluent),
        ("Advanced app settings", "ms-settings:appsfeatures-app", "app installer where to get apps", 0xEFDD, SettingsFont),
        ("Default apps", "ms-settings:defaultapps", "default browser default programs file associations open with", 0xE42A, SettingsFont),
        ("Offline maps", "ms-settings:maps", "maps download", 0xE826, Fluent),
        ("Apps for websites", "ms-settings:appsforwebsites", "links open apps", 0xF6AB, SettingsFont),
        ("Video playback", "ms-settings:videoplayback", "video hdr streaming", 0xE714, Fluent),
        ("Startup apps", "ms-settings:startupapps", "startup programs run at login boot", 0xE7B5, Fluent),

        // Accounts
        ("Accounts", "ms-settings:accounts", "account microsoft account profile", 0xE77B, Fluent),
        ("Your info", "ms-settings:yourinfo", "account picture profile", 0xE77B, Fluent),
        ("Email & accounts", "ms-settings:emailandaccounts", "email accounts mail", 0xE779, Fluent),
        ("Sign-in options", "ms-settings:signinoptions", "password pin windows hello fingerprint face login dynamic lock", 0xE8D7, Fluent),
        ("Access work or school", "ms-settings:workplace", "work school organization mdm", 0xE821, Fluent),
        ("Other users", "ms-settings:otherusers", "family users add user account guest", 0xE8FA, Fluent),
        ("Family", "ms-settings:family-group", "family parental controls", 0xE4B0, SettingsFont),
        ("Windows backup", "ms-settings:sync", "sync settings backup remember preferences", 0xEE6E, SettingsFont),

        // Time & language
        ("Date & time", "ms-settings:dateandtime", "clock time zone date sync time", 0xEC92, Fluent),
        ("Language & region", "ms-settings:regionlanguage", "language region country format display language keyboard", 0xF2B7, Fluent),
        ("Region formatting", "ms-settings:regionformatting", "date format number format currency", 0xF2B7, Fluent),
        ("Keyboard", "ms-settings:keyboard", "keyboard layout input method", 0xE765, Fluent),
        ("Speech", "ms-settings:speech", "speech recognition voice microphone", 0xEFA9, SettingsFont),

        // Gaming
        ("Gaming", "ms-settings:gaming", "games gaming", 0xE7FC, Fluent),
        ("Game Bar", "ms-settings:gaming-gamebar", "xbox game bar overlay", 0xF192, SettingsFont),
        ("Captures", "ms-settings:gaming-gamedvr", "game dvr record screenshot capture", 0xF7EE, SettingsFont),
        ("Game Mode", "ms-settings:gaming-gamemode", "game mode performance", 0xE7FC, Fluent),

        // Accessibility
        ("Accessibility", "ms-settings:easeofaccess", "ease of access accessibility", 0xE776, Fluent),
        ("Text size", "ms-settings:easeofaccess-display", "text size bigger larger font scale", 0xE8E9, Fluent),
        ("Visual effects", "ms-settings:easeofaccess-visualeffects", "animation transparency scrollbars", 0xE794, SettingsFont),
        ("Mouse pointer and touch", "ms-settings:easeofaccess-mousepointer", "cursor size color pointer", 0xE7C9, Fluent),
        ("Text cursor", "ms-settings:easeofaccess-cursor", "caret cursor thickness", 0xE330, SettingsFont),
        ("Magnifier", "ms-settings:easeofaccess-magnifier", "zoom magnify", 0xE8A3, Fluent),
        ("Color filters", "ms-settings:easeofaccess-colorfilter", "colorblind grayscale invert", 0xE2B1, Fluent),
        ("Contrast themes", "ms-settings:easeofaccess-highcontrast", "high contrast", 0xE7A1, SettingsFont),
        ("Narrator", "ms-settings:easeofaccess-narrator", "screen reader read aloud", 0xED4D, Fluent),
        ("Audio", "ms-settings:easeofaccess-audio", "mono audio flash screen notifications", 0xE995, Fluent),
        ("Captions", "ms-settings:easeofaccess-closedcaptioning", "subtitles closed captions live captions", 0xE7F0, Fluent),
        ("Voice access", "ms-settings:easeofaccess-speechrecognition", "speech voice typing", 0xE720, Fluent),
        ("Keyboard accessibility", "ms-settings:easeofaccess-keyboard", "sticky keys filter keys toggle keys on-screen keyboard", 0xE765, Fluent),
        ("Mouse keys", "ms-settings:easeofaccess-mouse", "mouse keys numeric keypad", 0xE962, Fluent),
        ("Eye control", "ms-settings:easeofaccess-eyecontrol", "eye tracking", 0xF19D, Fluent),

        // Privacy & security
        ("Privacy & security", "ms-settings:privacy", "privacy permissions security", 0xEA18, Fluent),
        ("Windows Security", "ms-settings:windowsdefender", "defender antivirus virus protection firewall security", 0xEA18, SettingsFont),
        ("Find my device", "ms-settings:findmydevice", "lost device location", 0xE707, Fluent),
        ("Device encryption", "ms-settings:deviceencryption", "bitlocker encrypt", 0xF55A, SettingsFont),
        ("General privacy", "ms-settings:privacy-general", "advertising id tracking", 0xF4DD, SettingsFont),
        ("Speech privacy", "ms-settings:privacy-speech", "online speech recognition", 0xEFA9, Fluent),
        ("Inking & typing personalization", "ms-settings:privacy-speechtyping", "custom dictionary", 0xF67B, SettingsFont),
        ("Diagnostics & feedback", "ms-settings:privacy-feedback", "telemetry diagnostic data feedback frequency", 0xE9D9, SettingsFont),
        ("Activity history", "ms-settings:privacy-activityhistory", "timeline history", 0xF31C, SettingsFont),
        ("Search permissions", "ms-settings:search-permissions", "safesearch cloud search history", 0xE773, SettingsFont),
        ("Searching Windows", "ms-settings:cortana-windowssearch", "search index indexer indexing locations", 0xF5E2, SettingsFont),
        ("Location", "ms-settings:privacy-location", "gps location services permission", 0xE37A, SettingsFont),
        ("Camera privacy", "ms-settings:privacy-webcam", "camera access webcam permission", 0xE722, Fluent),
        ("Microphone privacy", "ms-settings:privacy-microphone", "microphone access mic permission", 0xE720, Fluent),
        ("Notifications privacy", "ms-settings:privacy-notifications", "notification access permission", 0xEA8F, SettingsFont),
        ("Account info privacy", "ms-settings:privacy-accountinfo", "account info permission", 0xE779, Fluent),
        ("Contacts privacy", "ms-settings:privacy-contacts", "contacts permission", 0xE716, Fluent),
        ("Calendar privacy", "ms-settings:privacy-calendar", "calendar permission", 0xE787, Fluent),
        ("Phone calls privacy", "ms-settings:privacy-phonecalls", "phone calls permission", 0xE717, Fluent),
        ("Call history privacy", "ms-settings:privacy-callhistory", "call history permission", 0xE81C, Fluent),
        ("Email privacy", "ms-settings:privacy-email", "email permission", 0xE715, Fluent),
        ("Tasks privacy", "ms-settings:privacy-tasks", "tasks permission", 0xF7EC, SettingsFont),
        ("Messaging privacy", "ms-settings:privacy-messaging", "messaging sms permission", 0xE8BD, Fluent),
        ("Radios privacy", "ms-settings:privacy-radios", "radios bluetooth permission", 0xEC05, Fluent),
        ("Background apps", "ms-settings:privacy-backgroundapps", "background apps permission", 0xE9D9, Fluent),
        ("App diagnostics", "ms-settings:privacy-appdiagnostics", "app diagnostics permission", 0xF568, SettingsFont),
        ("File system access", "ms-settings:privacy-broadfilesystemaccess", "file system permission", 0xE8B7, SettingsFont),
        ("Documents privacy", "ms-settings:privacy-documents", "documents library permission", 0xE8A5, SettingsFont),
        ("Pictures privacy", "ms-settings:privacy-pictures", "pictures library permission", 0xEB9F, Fluent),
        ("Videos privacy", "ms-settings:privacy-videos", "videos library permission", 0xE8B2, Fluent),
        ("Screenshot borders", "ms-settings:privacy-graphicscaptureprogrammatic", "screen capture permission", 0xE91B, Fluent),

        // Windows Update
        ("Windows Update", "ms-settings:windowsupdate", "update updates check for updates patch upgrade", 0xE895, Fluent),
        ("Update history", "ms-settings:windowsupdate-history", "installed updates uninstall updates", 0xE895, Fluent),
        ("Advanced update options", "ms-settings:windowsupdate-options", "active hours restart delivery optimization optional updates", 0xE895, Fluent),
        ("Optional updates", "ms-settings:windowsupdate-optionalupdates", "driver updates optional", 0xE895, Fluent),
        ("Restart options", "ms-settings:windowsupdate-restartoptions", "schedule restart update", 0xE895, Fluent),
        ("Delivery Optimization", "ms-settings:delivery-optimization", "download bandwidth update peers", 0xE895, Fluent),
        ("Windows Insider Program", "ms-settings:windowsinsider", "insider preview builds beta dev channel", 0xF1AD, SettingsFont),
    };
}

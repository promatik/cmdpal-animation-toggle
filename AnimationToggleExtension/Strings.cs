using System.Globalization;
using System.Resources;

namespace AnimationToggleExtension;

/// <summary>
/// The texts in Properties/Strings.resx (English) and Properties/Strings.pt.resx (Portuguese).
/// </summary>
internal static class Strings
{
    private static readonly ResourceManager Resources = new("AnimationToggleExtension.Properties.Strings", typeof(Strings).Assembly);

    public static string StateOn => Get(nameof(StateOn));

    public static string StateOff => Get(nameof(StateOff));

    public static string Subtitle => Get(nameof(Subtitle));

    public static string TurnOn => Get(nameof(TurnOn));

    public static string TurnOff => Get(nameof(TurnOff));

    public static string TurnedOn => Get(nameof(TurnedOn));

    public static string TurnedOff => Get(nameof(TurnedOff));

    public static string NotSaved => Get(nameof(NotSaved));

    public static string Failed(string reason) => string.Format(CultureInfo.CurrentCulture, Get(nameof(Failed)), reason);

    private static string Get(string name) => Resources.GetString(name, CultureInfo.CurrentUICulture) ?? name;
}

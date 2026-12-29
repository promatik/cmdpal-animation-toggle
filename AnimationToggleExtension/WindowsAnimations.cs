using System.ComponentModel;
using System.Runtime.InteropServices;

namespace AnimationToggleExtension;

/// <summary>
/// Reads and changes what the "Animation effects" switch controls in
/// Settings > Accessibility > Visual effects.
/// </summary>
/// <remarks>
/// The switch is not a single value. Settings changes the seven actions in <see cref="SetEnabled"/>,
/// in that order, saving each one in the user's profile and announcing it to the open apps.
/// </remarks>
internal static partial class WindowsAnimations
{
    private const uint SpiSetAnimation = 0x0049;
    private const uint SpiSetMenuAnimation = 0x1003;
    private const uint SpiSetComboBoxAnimation = 0x1005;
    private const uint SpiSetListBoxSmoothScrolling = 0x1007;
    private const uint SpiSetSelectionFade = 0x1015;
    private const uint SpiSetTooltipAnimation = 0x1017;
    private const uint SpiGetClientAreaAnimation = 0x1042;
    private const uint SpiSetClientAreaAnimation = 0x1043;

    private const uint SaveAndAnnounce = 0x01 | 0x02; // SPIF_UPDATEINIFILE | SPIF_SENDCHANGE

    /// <summary>Gets a value indicating whether the switch in Settings is on.</summary>
    public static bool AreEnabled
    {
        get
        {
            ThrowIfFailed(SystemParametersInfo(SpiGetClientAreaAnimation, 0, out int enabled, 0));
            return enabled != 0;
        }
    }

    public static void SetEnabled(bool enabled)
    {
        SetEffect(SpiSetMenuAnimation, enabled);
        SetEffect(SpiSetComboBoxAnimation, enabled);
        SetEffect(SpiSetListBoxSmoothScrolling, enabled);
        SetEffect(SpiSetSelectionFade, enabled);
        SetEffect(SpiSetTooltipAnimation, enabled);
        SetWindowAnimation(enabled);

        // Last, because AreEnabled reads this one: whoever reacts to its announcement finds the rest done.
        SetEffect(SpiSetClientAreaAnimation, enabled);
    }

    private static void SetEffect(uint action, bool enabled) =>
        ThrowIfFailed(SystemParametersInfo(action, 0, enabled ? 1 : 0, SaveAndAnnounce));

    /// <summary>Opening, closing, minimizing and maximizing windows.</summary>
    private static void SetWindowAnimation(bool enabled)
    {
        var info = new AnimationInfo { Size = (uint)Marshal.SizeOf<AnimationInfo>(), MinAnimate = enabled ? 1 : 0 };
        ThrowIfFailed(SystemParametersInfo(SpiSetAnimation, info.Size, ref info, SaveAndAnnounce));
    }

    private static void ThrowIfFailed(bool succeeded)
    {
        if (!succeeded)
        {
            throw new Win32Exception();
        }
    }

    [LibraryImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SystemParametersInfo(uint action, uint parameter, out int value, uint flags);

    [LibraryImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SystemParametersInfo(uint action, uint parameter, nint value, uint flags);

    [LibraryImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SystemParametersInfo(uint action, uint parameter, ref AnimationInfo value, uint flags);

    /// <summary>The Win32 ANIMATIONINFO structure.</summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct AnimationInfo
    {
        public uint Size;
        public int MinAnimate;
    }
}

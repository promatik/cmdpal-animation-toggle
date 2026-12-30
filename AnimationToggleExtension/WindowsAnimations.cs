using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32;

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

    /// <summary>
    /// Saves the current state in the same place as Settings, for the next time the user signs in.
    /// </summary>
    /// <remarks>
    /// Windows keeps what a packaged app writes to the registry in a private copy, and that is where
    /// <see cref="SetEnabled"/> saves. The programs that the app starts write to the real registry, so
    /// reg.exe, which comes with Windows, copies the two values there.
    /// </remarks>
    /// <returns>Whether it was saved.</returns>
    public static bool TrySave() =>
        TryCopy(@"Control Panel\Desktop", "UserPreferencesMask")
        && TryCopy(@"Control Panel\Desktop\WindowMetrics", "MinAnimate");

    private static bool TryCopy(string key, string name)
    {
        using var source = Registry.CurrentUser.OpenSubKey(key);
        var (type, data) = source?.GetValue(name) switch
        {
            byte[] bytes => ("REG_BINARY", Convert.ToHexString(bytes)),
            string text => ("REG_SZ", text),
            _ => default,
        };

        if (type is null)
        {
            return false;
        }

        var reg = new ProcessStartInfo(
            Path.Combine(Environment.SystemDirectory, "reg.exe"),
            ["add", $@"HKCU\{key}", "/v", name, "/t", type, "/d", data, "/f"])
        {
            CreateNoWindow = true,
        };

        try
        {
            using var process = Process.Start(reg)!;
            return process.WaitForExit(5000) && process.ExitCode == 0;
        }
        catch (Win32Exception)
        {
            return false;
        }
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

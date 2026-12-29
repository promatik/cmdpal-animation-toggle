using System.Threading;
using System.Threading.Tasks;
using Microsoft.CommandPalette.Extensions.Toolkit;
using Microsoft.Win32;

namespace AnimationToggleExtension;

/// <summary>
/// The entry in Command Palette. It always shows the current state, also when the animations are
/// changed somewhere else, such as in Settings.
/// </summary>
internal sealed partial class AnimationsItem : CommandItem
{
    private static readonly IconInfo OnIcon = new("\uF19F");
    private static readonly IconInfo OffIcon = new("\uF19E");

    private readonly ToggleAnimationsCommand _command;
    private readonly Lock _refreshLock = new();

    public AnimationsItem()
        : this(new ToggleAnimationsCommand())
    {
    }

    private AnimationsItem(ToggleAnimationsCommand command)
        : base(command)
    {
        _command = command;
        Subtitle = Strings.Subtitle;
        Refresh();

        // Windows waits for every open app to handle the announcement, so the refresh, which calls
        // into Command Palette, runs on another thread.
        SystemEvents.UserPreferenceChanged += (_, _) => Task.Run(Refresh);
    }

    private void Refresh()
    {
        // One change raises several announcements. Reading the state inside the lock keeps a
        // slower refresh from putting an old state back.
        lock (_refreshLock)
        {
            var enabled = WindowsAnimations.AreEnabled;

            Title = enabled ? Strings.StateOn : Strings.StateOff;
            Icon = enabled ? OnIcon : OffIcon;
            _command.Name = enabled ? Strings.TurnOff : Strings.TurnOn;
        }
    }
}

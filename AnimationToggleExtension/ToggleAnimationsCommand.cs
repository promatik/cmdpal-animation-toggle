using System.ComponentModel;
using System.Threading;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace AnimationToggleExtension;

/// <summary>
/// Turns the animations off when they are on, and on when they are off.
/// </summary>
/// <remarks>
/// A direct command rather than a page, so that a hotkey runs it without opening Command Palette.
/// </remarks>
internal sealed partial class ToggleAnimationsCommand : InvokableCommand
{
    private readonly Lock _invokeLock = new();

    public ToggleAnimationsCommand()
    {
        // Without an id, Command Palette makes one from the title. The title changes with the
        // state, so the user's hotkey and alias would be lost.
        Id = "AnimationToggle.Toggle";
    }

    public override ICommandResult Invoke()
    {
        // One run at a time, so that the last state is also the last one saved.
        lock (_invokeLock)
        {
            try
            {
                var enable = !WindowsAnimations.AreEnabled;
                WindowsAnimations.SetEnabled(enable);

                if (!WindowsAnimations.TrySave())
                {
                    return CommandResult.ShowToast(Strings.NotSaved);
                }

                return CommandResult.ShowToast(enable ? Strings.TurnedOn : Strings.TurnedOff);
            }
            catch (Win32Exception exception)
            {
                return CommandResult.ShowToast(Strings.Failed(exception.Message));
            }
        }
    }
}

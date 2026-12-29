using System.ComponentModel;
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
    public ToggleAnimationsCommand()
    {
        // Without an id, Command Palette makes one from the title. The title changes with the
        // state, so the user's hotkey and alias would be lost.
        Id = "AnimationToggle.Toggle";
    }

    public override ICommandResult Invoke()
    {
        try
        {
            var enable = !WindowsAnimations.AreEnabled;
            WindowsAnimations.SetEnabled(enable);

            return CommandResult.ShowToast(enable ? Strings.TurnedOn : Strings.TurnedOff);
        }
        catch (Win32Exception exception)
        {
            return CommandResult.ShowToast(Strings.Failed(exception.Message));
        }
    }
}

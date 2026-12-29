using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace AnimationToggleExtension;

public sealed partial class AnimationToggleExtensionCommandsProvider : CommandProvider
{
    private readonly ICommandItem[] _commands = [new AnimationsItem()];

    public AnimationToggleExtensionCommandsProvider()
    {
        Id = "AnimationToggle";
        DisplayName = "Animation Toggle";
        Icon = IconHelpers.FromRelativePath("Assets\\Icon.png");

        // The title shows the current state, so Command Palette must keep the extension running
        // instead of caching its commands.
        Frozen = false;
    }

    public override ICommandItem[] TopLevelCommands() => _commands;
}

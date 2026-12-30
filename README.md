# Animation Toggle

Turn Windows animations on or off from [PowerToys Command Palette](https://learn.microsoft.com/windows/powertoys/command-palette/overview).

It is the same switch as **Settings > Accessibility > Visual effects > Animation effects**, without opening Settings.

- One command, which shows the current state: `Animations: on` or `Animations: off`.
- The change is immediate, and is saved in the same place as when you make it in Settings.
- The command stays up to date when the animations are changed somewhere else.
- A global hotkey can run it without opening Command Palette.
- It is in English and Portuguese, following the language of Windows.

## Requirements

- Windows 11
- [PowerToys](https://learn.microsoft.com/windows/powertoys/install), with Command Palette turned on. Tested with version 0.103.

## Install

Animation Toggle is not in the Microsoft Store or in the Command Palette gallery yet. For now, you install it from the source code:

1. Install Git, the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and [PowerShell 7](https://learn.microsoft.com/powershell/scripting/install/install-powershell-on-windows).
2. Turn on [Developer Mode](https://learn.microsoft.com/windows/advanced-settings/developer-mode), in **Settings > System > Advanced**. Before Windows 11 25H2, it is in **Settings > System > For developers**.
3. In PowerShell 7, run:

   ```powershell
   git clone https://github.com/promatik/cmdpal-animation-toggle.git
   cd cmdpal-animation-toggle
   .\tools\Install-Local.ps1
   ```

Keep the folder afterwards: Windows runs the extension from the `Installed` folder that the script creates in it.

To uninstall the extension:

```powershell
Get-AppxPackage promatik.AnimationToggleforCommandPalette | Remove-AppxPackage
```

## Use

Open Command Palette (<kbd>Win</kbd>+<kbd>Alt</kbd>+<kbd>Space</kbd>), type `animations` and press <kbd>Enter</kbd>.

To set a global hotkey:

1. In Command Palette, select **Settings**.
2. Under **Extensions**, select **Installed**, and then **Animation Toggle**.
3. Set the **Global hotkey** of the command.

The hotkey switches the animations and shows a short message with the new state. Command Palette does not open.

## Build

You only need the .NET 10 SDK and PowerShell 7, not Visual Studio or the Windows SDK.

| Script | What it does |
| --- | --- |
| `tools\Install-Local.ps1` | Builds the extension for your computer and installs it. |
| `tools\Build-Store.ps1` | Builds the package for the Microsoft Store, for x64 and ARM64, in `AppPackages`. It is not signed, because the Store signs it. |
| `tools\New-Icons.ps1` | Draws all the icons again. |

## Limitations

- It switches everything that the Windows setting controls. It cannot turn off only some of the animations.
- It was tested on Windows 11 on ARM, with both the ARM64 and the x64 versions. The package also accepts Windows 10 version 2004 or later, but it was not tested there.
- If you install a new version while Command Palette is open, the command can appear more than once. Run **Reload** in Command Palette to fix it.

## How it works

The switch in Settings changes seven separate settings, which animate menus, drop-down lists, list scrolling, selections, tooltips, windows, and what apps draw inside their windows. The extension changes the same seven with [`SystemParametersInfo`](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-systemparametersinfow), which also tells the open apps.

Windows keeps what a packaged app writes to the registry in a private copy, so the change would be lost when you sign out. To save it in the same place as Settings, the extension starts `reg.exe`, which comes with Windows and writes to the real registry. It saves two values, both in `HKEY_CURRENT_USER\Control Panel\Desktop`: `UserPreferencesMask`, and `MinAnimate` in the `WindowMetrics` subkey.

## License

[MIT](LICENSE). Parts of the project come from the [Command Palette extension template](https://github.com/microsoft/PowerToys/tree/main/src/modules/cmdpal/ExtensionTemplate) of PowerToys, which is also under the MIT license.

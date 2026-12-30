# Microsoft Store: what to fill in

The sections and fields have the names and the order of the submission form in Partner Center. Copy each block as it is. Leave everything that is not here as the form has it.

## Product name

Reserved in Partner Center on 29 December 2026, for three months.

```text
Animation Toggle for Command Palette
```

## Pricing and availability

- **Base price**: Free

## Properties

- **Category**: Utilities + tools, with no subcategory
- **Does this product access, collect, or transmit any personal information?**: No
- **Product declarations** and **System requirements**: no changes

**Website**

```text
https://github.com/promatik/cmdpal-animation-toggle
```

**Support contact info**

```text
https://github.com/promatik/cmdpal-animation-toggle/issues
```

### Privacy policy

The Store asks every packaged desktop app for one, also when the answer above is No. Paste the text. If the form only takes an address, publish this file on GitHub and use `https://github.com/promatik/cmdpal-animation-toggle/blob/master/store/listing.md#privacy-policy`.

```text
Animation Toggle privacy policy
29 December 2026

Animation Toggle does not collect, store or send personal information. It has no ads, no analytics and no accounts, and it does not connect to the internet.

When you run its command, it reads and changes one Windows setting on your computer: the animation effects. It keeps no data of its own.

Questions: https://github.com/promatik/cmdpal-animation-toggle/issues
```

## Age ratings

It is a utility with no content of its own: no violence, no purchases, no chat, no location, no web pages. The answer to every question is No.

## Packages

`AppPackages\AnimationToggle_<version>.msixbundle`, which `tools\Build-Store.ps1` creates. `AnimationToggleExtension\Package.appxmanifest` has the values of **Product management > Product identity** and the reserved name.

## Store listings

Two languages: English (United States) and Portuguese (Portugal). The logo of both is `store\icon-300.png`, in **Store logos > 1:1 App tile icon (300 x 300)**. Leave **What's new in this version** and **Developed by** empty.

**Copyright and trademark info**, in both

```text
© 2026 António Almeida. An independent project, not made or endorsed by Microsoft.
```

**Additional license terms**, in both

```text
https://github.com/promatik/cmdpal-animation-toggle/blob/master/LICENSE
```

### English (United States)

**Description**

```text
Animation Toggle needs Microsoft PowerToys, with Command Palette turned on. PowerToys is free in the Microsoft Store.

Animation Toggle integrates with the Windows Command Palette to turn Windows animations on or off. It is the same switch as Settings > Accessibility > Visual effects > Animation effects, without opening Settings.

Open Command Palette, type "animations" and press Enter. The change is immediate, and is saved in the same place as when you make it in Settings.

WHAT IT DOES

- Shows the current state: "Animations: on" or "Animations: off".
- Stays up to date when the animations are changed somewhere else, such as in Settings.
- Can have a global hotkey, which switches the animations without opening anything and shows a short message with the new state.
- Works in English and Portuguese, following the language of Windows.

GOOD TO KNOW

- It switches everything that the Windows setting controls: windows, menus, lists, tooltips and the apps that follow the setting. It cannot turn off only some of the animations or change their speed.
- It has no window of its own and is not in the Start menu. You use it from Command Palette.
- It was tested on Windows 11, but not on Windows 10.
- It does not collect any data and does not connect to the internet.
- It is open source, under the MIT license.
```

**Product features**, one per line

```text
One command that turns Windows animations on or off
Shows the current state, also when you change it in Settings
Can run with a global hotkey, without opening Command Palette
No window, no data collection and no internet access
In English and Portuguese
```

**Short description**

```text
Turn Windows animations on or off from PowerToys Command Palette, or with a hotkey. It is the same switch as in Settings, without opening Settings.
```

**Additional system requirements**, minimum

```text
Microsoft PowerToys, with Command Palette turned on
```

**Keywords**, one per line

```text
animations
animation effects
disable animations
reduce motion
visual effects
accessibility
hotkey
```

### Portuguese (Portugal)

**Description**

```text
O Animation Toggle precisa do Microsoft PowerToys, com a Paleta de Comandos ligada. O PowerToys é gratuito na Microsoft Store.

O Animation Toggle integra-se na Paleta de Comandos do Windows para ligar ou desligar as animações do Windows. É o mesmo interruptor que está em Definições > Acessibilidade > Efeitos visuais > Efeitos de animação, sem abrir as Definições.

Abra a Paleta de Comandos, escreva "animações" e prima Enter. A alteração é imediata e fica guardada no mesmo sítio que quando a faz nas Definições.

O QUE FAZ

- Mostra o estado atual: "Animações: ligadas" ou "Animações: desligadas".
- Mantém-se atualizado quando as animações são alteradas noutro sítio, como nas Definições.
- Pode ter uma tecla de atalho global, que muda as animações sem abrir nada e mostra uma mensagem curta com o novo estado.
- Funciona em português e em inglês, conforme o idioma do Windows.

CONVÉM SABER

- Muda tudo o que a definição do Windows controla: janelas, menus, listas, dicas e as aplicações que a seguem. Não desliga só algumas animações nem muda a velocidade delas.
- Não tem janela própria nem está no menu Iniciar. Usa-se na Paleta de Comandos.
- Foi testado no Windows 11, mas não no Windows 10.
- Não recolhe dados nem se liga à Internet.
- É de código aberto, com a licença MIT.
```

**Product features**, one per line

```text
Um comando que liga ou desliga as animações do Windows
Mostra o estado atual, também quando o muda nas Definições
Pode ter uma tecla de atalho global, sem abrir a Paleta de Comandos
Sem janela, sem recolha de dados e sem acesso à Internet
Em português e em inglês
```

**Short description**

```text
Ligue ou desligue as animações do Windows na Paleta de Comandos do PowerToys, ou com uma tecla de atalho. É o mesmo interruptor das Definições, sem abrir as Definições.
```

**Additional system requirements**, minimum

```text
Microsoft PowerToys, com a Paleta de Comandos ligada
```

**Keywords**, one per line

```text
animações
efeitos de animação
desativar animações
reduzir movimento
efeitos visuais
acessibilidade
tecla de atalho
```

### Screenshots

At least one in each language: PNG, 1366 x 768 or larger, with what matters in the top two thirds. They are in `screenshots`, with the ones for English in `en-` and the ones for Portuguese in `pt-`.

| File | Caption in English | Caption in Portuguese |
| --- | --- | --- |
| `1-palette.png` | The command shows whether the animations are on | O comando mostra se as animações estão ligadas |
| `2-message.png` | One press of Enter, or a hotkey, switches them | Basta premir Enter, ou uma tecla de atalho, para mudar |

## Submission options

**Notes for certification**

```text
WHAT IT IS
Animation Toggle is an extension for Command Palette, which is part of Microsoft PowerToys (Store ID XP89DCGQ3K6VLD). It has no window and no Start menu entry: Command Palette finds it and starts it. No account is needed.

SET UP
1. Install Microsoft PowerToys and open it. Command Palette is on by default.
2. Install Animation Toggle.

TEST
1. Press Win+Alt+Space to open Command Palette and type "animations". The result is "Animations: on" or "Animations: off". If it is not there, type "reload", run Reload and try again.
2. Press Enter. A message says "Animations turned off". Minimize a window: it goes away at once, with no animation.
3. Settings > Accessibility > Visual effects > Animation effects shows the same state.
4. Run the command again to turn the animations back on.

HOW IT WORKS
The command calls SystemParametersInfo for the seven settings behind the Animation effects switch. Windows keeps what a package writes to the registry in a private copy, so the extension also starts reg.exe, which comes with Windows, to save the switch in the registry of the current user, where Settings saves it. It writes two values, UserPreferencesMask and MinAnimate, in HKCU\Control Panel\Desktop. It does this only when the user runs the command. It needs no administrator rights and no internet connection.

Source code: https://github.com/promatik/cmdpal-animation-toggle
```

**Restricted capabilities**: why the product needs `runFullTrust`, and how it uses it

```text
Animation Toggle is a packaged .NET desktop program. Command Palette (Microsoft PowerToys) starts it as an out-of-process COM server, as in Microsoft's extension template, which also declares runFullTrust. It needs full trust to change the Windows animation setting with the Win32 function SystemParametersInfo and to save it with reg.exe. It does this only when the user runs the command, and never asks for administrator rights.
```

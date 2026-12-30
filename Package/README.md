# Tanuki.Atlyss.FluffUtilities

Multifunctional plugin for [ATLYSS](https://store.steampowered.com/app/2768430/). Adjustable character appearance sliders, auto-pickup, free camera, no clip, hotkeys, a bunch of auxiliary commands, and more.

## Features

- Advanced character appearance control:

  - Adjustable slider ranges and parameters for each race.

  - Option to allow parameters beyond their limits.

  - Change character appearance with hotkeys.

    Default bindings:<br>
    `Keypad2`|`Keypad8` - Height<br>
    `Keypad4`|`Keypad6` - Width<br>
    `Keypad7`|`Keypad9` - Breast size<br>
    `Keypad1`|`Keypad3` - Bottom size<br>
    `KeypadMinus`|`KeypadPlus` - Belly size

    *These and other parameter bindings are [configurable](#configuration).*

- Free camera:

  - Toggle with a command or hotkey (default: `End`).

  - Adjust the speed using the mouse wheel.

  - Option to lock character controls.

  - Configurable look smoothing.

- No clip:

  - Toggle with a command or hotkey (default: `Delete`).

  - Configurable movement speed.

- Integration with [EasySettings](https://thunderstore.io/c/atlyss/p/Nessie/EasySettings/).

...

### Commands

| Command | Help |
|-|-|
| `/autopickup [radius]` | Automatic item pickup. |
| `/complete-quest <name\|*>` | Complete accepted quests. |
| `/currency <delta>` | Add or remove currency. |
| `/disenchant` | Remove the enchantment from the item in the first (top-left) slot on the equipment tab. |
| `/enchant <[damage type]> [modifier ID]` | Enchant the item in the first (top-left) slot on the equipment tab. |
| `/experience <delta>` | Add or remove experience. |
| `/freecamera` | Free camera mode. |
| `/get-quest <name>` | Get a quest. |
| `/heal <delta>` | Add or remove health. |
| `/immortality` | Immortality mode. |
| `/infinitejumps` | Infinite jumps. |
| `/item <name> [quantity]` | Give an item. |
| `/list-items [search]` | Display a list of items. |
| `/list-players` | Display a list of players. |
| `/list-quests [search]` | Display a list of quests. |
| `/movespeed [speed]` | Change the movement speed. |
| `/noclip` | No clip mode. |
| `/noskillcooldown` | Toggle the skill cooldown timer. |
| `/noskilltimer` | Toggle the skill timer. |
| `/steamprofile <SteamID\|NetID\|nickname>` | Open the player's Steam profile. |
| `/teleporttoplayer <SteamID\|NetID\|nickname>` | Teleport to a player. |
| `/time [time] [AM\|PM]` | Set the time. |
| `/weather [0\|1]` | Set the weather state. |

## Translations

Available locales: `neutral` (English), `russian`.

## Configuration

- Plugin configuration:<br>
  Location: `BepInEx/config/cc8615a747a44321be7911e36887b64a.cfg`

*Commands and translations are handled by [Tanuki.Atlyss](https://github.com/TimofeyTanuki/Tanuki.Atlyss/). Refer to its documentation for details.*

## Installation

### Automatic

- [Thunderstore package](https://thunderstore.io/c/atlyss/p/Tanuki/Tanuki_Atlyss_FluffUtilities/)

### Manual

1. Install [BepInEx](https://docs.bepinex.dev/articles/user_guide/installation/index.html).

   *The [preconfigured package](https://thunderstore.io/c/atlyss/p/BepInEx/BepInExPack/) is recommended.*

2. Install [Tanuki.Atlyss](https://github.com/TimofeyTanuki/Tanuki.Atlyss/).

3. Install [Tanuki.Atlyss.FluffUtilities](https://github.com/TimofeyTanuki/Tanuki.Atlyss.FluffUtilities/releases).

### Optional

- [EasySettings](https://thunderstore.io/c/atlyss/p/Nessie/EasySettings/) - Allows changing settings in-game.

## Anything else?

- [Developer's personal website](https://tanu.su/)

![AttractiveFurryWoman](https://github.com/user-attachments/assets/09263e00-2b1c-41aa-842c-68f2bead85e9)
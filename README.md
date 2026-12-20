# Stopgap

A LabAPI plugin that fixes eight bugs in the SCP: Secret Laboratory 15.0 public beta and the early access build. Each fix has its own config switch, so you can turn one off when Northwood patches it.

## What it fixes

| Config key | Bug | With the plugin |
|---|---|---|
| `protect079_glass` | SCPs can break the glass over SCP-079's recontainment button and kill their own teammate ([4067](https://git.scpslgame.com/northwood-qa/scpsl-bug-reporting/-/issues/4067)). In 14.2.9 they couldn't. | SCPs can't damage that pane. Humans still can. |
| `pocket_exits` | Leaving the pocket dimension on the surface can put you inside the locked CASSIE building ([3717](https://git.scpslgame.com/northwood-qa/scpsl-bug-reporting/-/issues/3717)) or drop you into the pit next to the garage. | Those three exits are removed. The other 19 stay. |
| `duplicate_scps` | The round-start SCP limit counts SCP-3114, which only spawns during holidays. Once a round has more SCP slots than SCPs that can spawn, the game hands out a second copy of one that's already in play. With the default spawn queue that takes 57 players, with an SCP-heavy `team_respawn_queue` a lot fewer ([3813](https://git.scpslgame.com/northwood-qa/scpsl-bug-reporting/-/issues/3813)). | The limit only counts SCPs that can actually spawn. The extra player starts as a human. |
| `warhead_elevators` | Call a Gate A or Gate B elevator right before the warhead goes off, jump in after the blast, and it takes you back into the facility. The round can then drag on with people hiding in a dead facility ([3956](https://git.scpslgame.com/northwood-qa/scpsl-bug-reporting/-/issues/3956), [3984](https://git.scpslgame.com/northwood-qa/scpsl-bug-reporting/-/issues/3984)). | The warhead kills anyone in an elevator that's still moving after the blast, the same way it kills the people who were inside when it went off. |
| `surface_room_names` | In the early access build every surface room has the wrong name: Gate A says `Hcz953`, Gate B says `SzGateA`, the CASSIE room says `SzGateB` and the garage says `SzCassie`. Any plugin that checks `Room.Name` on the surface gets the wrong room. | The rooms get their right names when the map is generated. On 15.0 there's nothing to fix, so it leaves them alone. |
| `elevator_shafts` | The surface backup generator opens every elevator door up there, including the ones with no elevator behind them ([4031](https://git.scpslgame.com/northwood-qa/scpsl-bug-reporting/-/issues/4031)). Fixed by Northwood in early access, where this does nothing. | Doors without an elevator stay shut and open when one arrives. |
| `micro_overcharge` | Overcharging the Micro H.I.D. doesn't kill you if you're wearing SCP-1344 ([3970](https://git.scpslgame.com/northwood-qa/scpsl-bug-reporting/-/issues/3970)). | It kills you like it does everyone else. |
| `keycard_leak` | Every time a player pulls out a keycard, the server creates another copy of the model and keeps the old one ([3957](https://git.scpslgame.com/northwood-qa/scpsl-bug-reporting/-/issues/3957)). | The existing model is reused. |

## Installation

Download the zip from the releases page and unpack it into your server's `LabAPI` folder:

- Windows: `%AppData%\SCP Secret Laboratory\LabAPI`
- Linux: `~/.config/SCP Secret Laboratory/LabAPI`

That puts `Stopgap.dll` in `plugins/global` and `0Harmony.dll` in `dependencies/global`. If you already have `0Harmony.dll` 2.4.3 or newer there, keep yours. Restart the server and look for this line:

```
Successfully enabled 'Stopgap', Version: 1.3.0
```

Don't pair it with an older Harmony. With 2.2.2 in that folder, one of EXILED 10.0.0-beta1's own patches fails to load.

## Config

`LabAPI/configs/<port>/Stopgap/config.yml` is created on the first start. Everything is on by default. Restart the server after changing it.

If a game update changes something a fix relies on, that fix turns itself off and logs a warning. The others keep working.

## Requirements

- SCP:SL 15.0 public beta or early access, with LabAPI 2.0.0
- Works with or without EXILED 10.0.0-beta1

## Known limits

- The 079 glass and pocket exit fixes are applied at round start.
- A few pocket exits still land right against the outside wall of the CASSIE building. You aren't locked in there.

## Reporting a problem

Open an issue with your game version, the Stopgap version, whether you run EXILED, and the server log from startup until the problem. Turning off one fix at a time helps narrow it down.

Please report exploits that aren't public yet to Northwood, not here.

## Building

Set `SL_REFERENCES` to the server's `SCPSL_Data/Managed` folder, or copy the DLLs listed in `Stopgap.csproj` into `lib`. Then run:

```
dotnet build -c Release
```

## License

MIT. The release zip includes [Harmony](https://github.com/pardeike/Harmony), also MIT.

# SOL_OG_ETH: networked multiplayer OpenGL game (C# / Ethernet)

A multiplayer OpenGL game where each player is a ball on a shared playing field. Player positions are sent over the
local network as Ethernet frames, so every machine displays all of the players in real time.

> School project carried out as part of the BTS SIO curriculum. The original repository is hosted on Azure DevOps; this is a public mirror.

## Features
- Local player (`JOUEUR_PRINCIPAL`) and remote players (`JOUEUR_DISTANT`) shown in the same scene
- Player state serialised into a DTO (`JOUEUR_DTO`) and broadcast on the network
- Collision detection between balls
- **CREATION_BOTS**: a separate console app that creates 10 bots with random positions and speeds,
  then continuously sends them over the network, to test the game without other players

## Solution structure
| Project | Role |
|---|---|
| `OG_ETH` | The OpenGL game client: rendering, local player and network send/receive |
| `CREATION_BOTS` | Bot generator used for load and behaviour testing |

## Tech stack
- C# / .NET 10, OpenGL
- `SharpPcap` and `JLV.LibNet.Core` for sending and receiving raw Ethernet frames

## My contribution
The OpenGL engine (`MOTEUR/`) was provided by our teacher as a starting framework. The game logic, the networking,
the DTOs, the collisions and the bot generator are my own work.

## Getting started
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 (17.14+) or later, with the *.NET desktop development* workload (to open the `.slnx` solution)
- [Npcap](https://npcap.com/) (Windows) so that SharpPcap can capture and send frames

```bash
git clone https://github.com/dertrix989/SOL_OG_ETH.git
cd SOL_OG_ETH
dotnet run --project OG_ETH
# optional, in another terminal:
dotnet run --project CREATION_BOTS
```

**Author:** Maoris Fernandez, BTS SIO student (SLAM option, software development), Lycée CCI du Gard, Nîmes, France.

# UCH Follow Mine

New trap for Ultimate Chicken Horse: a mine that sits still until a player comes close, blinks, chases
that player and explodes. It flies through blocks. Outrun it for four seconds and it blows up on its own.
It is back in its place for the next run.

You find it in the party box, in the free-play inventory next to the other hazards, and on the tablet,
where you can change how often it appears.

Needs the [Prop Library](https://github.com/Tobias2888/UCH-PropLib). Everyone in a lobby needs both mods in the same version.

The numbers (wake radius, speed, chase time, blast radius) are constants at the top of `FollowMine.cs`.

## Install

Download the zips from the latest releases of the [Prop Library](https://github.com/Tobias2888/UCH-PropLib/releases/latest)
and of [Follow Mine](https://github.com/Tobias2888/UCH-FollowMine/releases/latest), then import both in r2modman
(Settings > Import local mod), the library first.

## Build

Clone both repositories next to each other:

    git clone https://github.com/Tobias2888/UCH-PropLib
    git clone https://github.com/Tobias2888/UCH-FollowMine
    cd UCH-FollowMine
    dotnet build -c Release -t:Package

The zip ends up in `dist/`. The build needs the game and an r2modman profile with BepInEx. If they are not in the default places, pass
`-p:GameDir=...` and `-p:ProfileDir=...`, or set both in a `Directory.Build.props`.

## License

[MIT](LICENSE)

# oni-magma-glow

An Oxygen Not Included mod that makes every magma cell a real light source. Darkness mods that
read a cell's lux (`Grid.LightIntensity`), or reveal fog of war from light, then treat magma like
any other lamp.

**How it works:**

Once a second the mod scans the grid. Each magma cell gets its own `LightGridEmitter`, the same
class every lamp uses, and a cell that stops being magma has its emitter removed. Interior magma
cells glow too, not only the surface. Light is blocked by solid cells and passes through liquid.

On its own the game tints any cell with lux above zero as lit, so lit magma looks brighter, but the
brightness setting makes no visible difference. No coloured light is drawn around the magma, as it
is for shine bugs or lumen quartz. A darkness mod that scales visibility with lux, such as Darkness
Not Excluded, is what makes the setting visible.

**Requirements:**

- .NET 10 SDK.
- Oxygen Not Included installed. If it is not at the default path in the `.csproj`, pass
  `-p:OniManaged="<game folder>\OxygenNotIncluded_Data\Managed"` to `dotnet build`.
- Internet access for the first build, to restore three NuGet packages: `PLib` (the options screen),
  `Lib.Harmony.Ref` (compile-time Harmony, matched to the game's 2.4.2) and
  `ILRepack.Lib.MSBuild.Task`. `ILRepack.targets` merges PLib into `MagmaGlow.dll`, so the mod
  stays a single file.

**Build and deploy:**

    dotnet build -c Release

The build copies `MagmaGlow.dll`, `mod.yaml` and `mod_info.yaml` to
`Documents\Klei\OxygenNotIncluded\mods\Dev\oni-magma-glow`.

**Check it worked:**

1. Enable _Magma Glow_ in the _Mods_ screen and load a colony with magma.
2. Search `Player.log` for `[oni-magma-glow] first scan`. It reports how many magma cells were lit
   and how long the first scan took.
3. Open the _Lights_ overlay and hover over magma. The hover text shows the cell's lux.

**Brightness:**

The _Options_ button on the mod's entry in the _Mods_ screen sets the light per magma cell, in lux.
The default is 300. For comparison, a floor lamp gives 1000 lux and the game calls anything under
500 lux "very low light". Each magma cell lights itself and the four cells directly beside it (not
the diagonals, and solid cells are skipped), and light from neighbouring magma cells adds up. So a
magma cell surrounded by magma is five times the setting, an open cell beside a flat magma edge is
one times the setting, and cells two away get nothing. A change applies the next time a colony is
loaded. The value is stored in `config.json` in the mod's folder.

**Choosing a brightness with a darkness mod:**

Pick the setting relative to the mod's thresholds. Darkness Not Excluded's _Lux threshold_, the lux
at which a tile is fully visible, defaults to 1000. At the default setting of 300, magma cells with
magma on at least three sides reach it, because they get four or five times the setting. Corner
cells and thin streams get less, and the open cells beside magma are only partly lit. Raising the
setting past the threshold changes only those cells beside the magma. That mod also gives unlit
cells near lit ones an implied light level, so the visible fade reaches a few cells further than
the real light does. Its decor and lit workspace thresholds default to 1000, and its limit for
sleeping to 500. All of these can be changed in its options.

`Radius` at the top of `MagmaGlow.cs` is fixed at 1 and is not an option.

**Known limits:**

- Light from a magma cell is worked out when its emitter is created, so digging or building next to
  magma does not change what it lights until that magma cell next changes.
- Fear The Darkness has its own _Glowing magma_ option, on by default. With both mods active the
  light adds up. Turn that option off in Fear The Darkness if you want only this mod's light.
- Performance: the first scan of a save with 3,900 magma cells took 3 ms, and the magma biome
  was played on the official Mono build without trouble. Worldgens with much more magma, such as
  volcanic, have not been measured.

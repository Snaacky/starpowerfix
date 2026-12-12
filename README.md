# starpowerfix
BepInEx plugin for Stage Tour that fixes unintentional automated activations and button click sluggishness

## Bug
Some guitar controllers send the star power button through the game's tilt input handling. A quick release can be ignored, leaving the game thinking the button is still held. This can make later presses feel unresponsive or trigger star power automatically when the meter fills. This plugin handles those digital inputs as normal star power button presses, so releases register correctly without changing meter requirements or adding a timing buffer.

## Install
The install instructions assume you have not installed BepInEx before. If you have, skip around in the instructions as needed.

1. Download [BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793+dbc82f0.zip](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip) and extract into the root of your Stage Tour folder
2. Run the game once and close it
3. Open your newly generated `BepInEx` folder in the root of your Stage Tour folder
4. If you don't have a `unity-libs` folder within:
   * Create a new folder within the `BepInxEx` folder called `unity-libs`
   * Download [6000.3.19.zip](https://unity.bepinex.dev/libraries/6000.3.19.zip)
   * Put the .zip in the `unity-libs` folder **without** extracting it
5. Download the latest release from [Releases](https://github.com/Snaacky/starpowerfix/releases)
6. Extract the folder into `BepInEx\plugins\`

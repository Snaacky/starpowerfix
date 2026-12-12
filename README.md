# starpowerfix
BepInEx plugin for Stage Tour that fixes unintentional automated activations and button click sluggishness

# Bug
Some guitar controllers send the star power button through the game's tilt input handling. A quick release can be ignored, leaving the game thinking the button is still held. This can make later presses feel unresponsive or trigger star power automatically when the meter fills. This plugin handles those digital inputs as normal star power button presses, so releases register correctly without changing meter requirements or adding a timing buffer.
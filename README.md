# Echo Crew

A mixed reality puzzle for PICO where your only teammate is you, ten seconds ago.

Each room has more pressure pads than you have hands. You record a short loop of your hand movements,
rewind, and the recording plays back as a ghost that keeps holding its pad while you go for the next one.

## Built so far
- Core loop recorder: samples hand positions over time and replays them with interpolation
- Pressure pad solve check for live hand plus ghosts
- Unity component that records a tracked transform and drives ghost copies
- Pinch and fingertip tracking through XR Hands on the PICO Unity SDK
- Console tests for the core logic (`dotnet run --project tests`)

## Not built yet
Scene setup, levels, art, sound, and an emulator run.

Track: Unity. Licence: MIT.

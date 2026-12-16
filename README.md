# PlatformerLab

A 2D platformer made in Unity (6.6, `6000.6.3f1`) as a semester project. The game has three scenes that connect in a loop:

**MovementLab** → (door) → **World1** → (door after the pole) → **World2**

## World1 changes

- Touching the pole at the end of World1 plays a sound once, instead of ending the game.
- The door after the pole now loads **World2** using the existing `Door` script (a trigger plus the scene name).

## World2

- A new scene, more than 200 tiles wide, built with a tile set from the **Pixel Platformer Farm Expansion**.
- Looping background music from kenney.nl.
- **Three enemy types**, each with its own sprites, animation and movement:
  - **Patroller** (from World1): walks along the ground and turns at edges and walls.
  - **Bat**: flies back and forth in a straight line while bobbing up and down. Stomp worth 150 points.
  - **Hopper**: waits, then hops forward, turning at walls and gaps. Stomp worth 200 points.
- **Three collectible types**, each worth a different number of points:
  - **Coin**: 10 points
  - **Diamond**: 25 points
  - **Key**: 50 points
- The level ends at a pole that shows **Level complete!**

Enemies can be stomped from above (the player bounces and scores points); touching them from the side ends the game.

## Kenney packs used

All assets are by [Kenney](https://kenney.nl) and released under CC0.

- **Pixel Platformer**: player, enemy and collectible sprites (bat, hopper, key, diamond, coin), and the World1 tile set
- **Pixel Platformer Farm Expansion**: World2 tile set and decor
- **[Music Jingles](https://kenney.nl/assets/music-jingles)**: looping background music of World2 (`jingles_STEEL13`), the diamond pickup sound (`jingles_PIZZI16`), the key pickup sound (`jingles_SAX03`), and the win/lose jingles
- **Interface Sounds** and **Impact Sounds**: coin pickup, pole and stomp sound effects

## Scripts (`Assets/Scripts`)

| Script | Purpose |
| --- | --- |
| `Door` | Loads the scene named in the Inspector when the player enters the trigger |
| `Goal` | The end pole: plays a sound once, or (with *Ends Level* ticked) shows "Level complete!" |
| `GameManager` | Score, game over, level complete and restart |
| `AudioManager` | Plays sound effects |
| `CameraFollow` | Smooth camera follow with left and right level limits |
| `PatrolController` | Patroller enemy movement and stomp |
| `BatController` | Bat enemy movement and stomp |
| `HopperController` | Hopper enemy movement and stomp |
| `Coin` | Collectible pickup (also used for the key and the diamond, with different points) |

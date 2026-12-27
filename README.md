# All Inmates Unity Co-op Toolkit

A small Unity 6 package for escape rooms where each player solves a separate panel. Version 0.1.0 includes a C# round model and a local Unity component. No network transport, game assets or Steam integration are included.

## Try a four-tile panel

1. Extract the package outside your project. In Unity Package Manager, install from disk and select package.json.
2. Add MosaicPanel to an empty GameObject. Create four UI buttons and a cube representing the door.
3. Connect each button's On Click event to MosaicPanel.Press(int) with its tile number, 1 through 4.
4. Connect On Opened to the cube's GameObject.SetActive(bool) with the checkbox off. Enter Play mode.
5. Press 1, 3, 2, 4. The door should stay closed. Press 1, 2, 3, 4. The cube should disappear.

## Host integration

Use one CellRound per session. All players share an answer sequence and have independent progress.

```cs
var round = new AllInmates.Coop.CellRound(4, 1, 2, 3, 4);
var result = round.Press(0, 1); // first player's first tile
```

Derive the slot from the authenticated connection on the host. Check panel ownership and interaction distance before Press. A wrong known tile resets only that slot. Unknown tiles and invalid slots return Invalid. Open each door on Opened and use AllOpen for a group objective. Construct a fresh round to replay. The local MosaicPanel runs a separate solo round. Use CellRound directly when integrating a network transport.

## Tests

Install Unity Test Framework. Add "com.faorm.coop-toolkit" to the top-level testables array in Packages/manifest.json. Run CellRoundTests in Test Runner under EditMode. The suite covers solo play, four independent slots, invalid input and player limits.

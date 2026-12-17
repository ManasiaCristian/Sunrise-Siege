# Sunrise Siege

A first-person action game made in Unity. You defend a small island made of hexagon tiles against waves of skeletons.

## The game

- **The siege:** You arrive at night, climb the cliff and activate the altar. Night turns into sunrise, a barrier closes around the arena, and seven waves of skeletons rise out of the ground.
- **Combat:** A magic wand fires homing fireballs and runs on a mana bar that refills over time. An axe on a cooldown handles close range: a mid-air swing finishes off wounded enemies in one blow, and every axe kill triggers a short slow-motion moment and refunds most of the cooldown.
- **Enemies:** Warriors, mages, crossbow archers (who show a warning marker while aiming) and necromancers who summon minions. Each one is driven by its own state machine.
- **Look:** Custom toon shaders made in Shader Graph, a stylized water shader with shoreline foam and refraction, and an animated fireball shader.

## Hex level builder

The island was built with a custom Unity editor tool (**Tools → Hex Grid Placer**):

- Pick tiles and decorations from a thumbnail palette.
- A live preview snaps to the hex grid, and one click places the piece.
- Rotate tiles in 60° steps. Placing a tile on top of another stacks it automatically, which makes it quick to build cliffs and height.
- Every placement supports Undo.

## Controls

| Action | Key |
| --- | --- |
| Move | W A S D |
| Look | Mouse |
| Jump | Space |
| Sprint | Left Shift |
| Shoot wand | Left click |
| Axe | E |
| Interact | F |
| Pause | Esc |

## Opening the project

1. Install [Git LFS](https://git-lfs.com) before cloning. The baked lighting data is stored with it.
2. Open the project with **Unity 6000.2.0b3** (Universal Render Pipeline).
3. Open `Assets/Scenes/Menu.unity` and press Play.

The day and night sky comes from the free **Simple Sky** package on the Unity Asset Store. Its license doesn't allow sharing it in a public repository, so it isn't included here. Import it from the Asset Store to restore the sky.

## Credits

- 3D models: [KayKit](https://kaylousberg.com) by Kay Lousberg (CC0)
- Music: Cosmin Mirza
- State machine library: [UnityHFSM](https://github.com/Inspiaaa/UnityHFSM) by Inspiaaa (MIT)
- Outline shader helpers: [UnityURPToonLitShaderExample](https://github.com/ColinLeung-NiloCat/UnityURPToonLitShaderExample) by ColinLeung-NiloCat (MIT)
- Font: Press Start 2P (SIL Open Font License)

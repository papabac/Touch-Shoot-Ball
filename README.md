# Touch Shoot Ball

**Control. Aim. Shoot!**

## About the Game

Touch Shoot Ball is a 3D first-person football shooting game developed using Unity. The game challenges the player's ball control, reaction time, aiming, and shooting accuracy through five progressively challenging stages.

Players receive footballs from different launch directions and attempt to score a required number of goals within a limited amount of time. As the game progresses, moving obstacles such as a goalkeeper and defender are introduced to increase the difficulty.

The main objective is to successfully complete all five stages and achieve victory.

## Game Information

| Category | Description |
|---|---|
| Game Title | Touch Shoot Ball |
| Genre | Sports / First-Person Challenge |
| Platform | Windows PC |
| Game Engine | Unity 6.3 LTS |
| Programming Language | C# |
| Game Mode | Single-player |
| Gameplay Duration | 5 minutes for a successful playthrough |
| Input | Keyboard and Mouse |

## Gameplay Features

- First-person player movement and camera controls.
- Physics-based football movement and shooting.
- Multiple football launch directions.
- Five progressively challenging stages.
- Moving goalkeeper and defender obstacles.
- Goal scoring and countdown timers.
- Adjustable mouse sensitivity and music volume.
- Automatically saved player settings.
- Background music.
- Pause, restart, victory, and defeat functionality.

## Controls

| Input | Action |
|---|---|
| W, A, S, D | Player movement |
| Mouse | Camera movement and aiming |
| Left Mouse Button | Kick the football |
| Spacebar | Jump |
| ESC | Pause or resume the game |

## How to Play

1. Select Play from the Main Menu.
2. Receive the football launched onto the field.
3. Move toward the football and aim at the goal.
4. Press the left mouse button to kick the football.
5. Reach the required number of goals before the stage timer expires.
6. Successfully complete all five stages to win the game.

If the individual ball timer expires, another football is launched. If the stage timer expires before the required number of goals is reached, the player loses.

## Stage Progression

| Stage | Gameplay Challenge |
|---|---|
| Stage 1 | Single launch direction and an open goal |
| Stage 2 | Random left and right launch directions |
| Stage 3 | Multiple launch directions and a moving goalkeeper |
| Stage 4 | Multiple launch directions and a moving defender |
| Stage 5 | Multiple launch directions with both the goalkeeper and defender |

Each stage lasts 60 seconds. Players must meet the required goal target to advance to the next stage. Reaching the target early allows players to continue scoring until the stage ends.

## Winning and Losing

The player achieves victory by successfully completing all five stages. Failure to reach the required number of goals in any stage results in defeat.

The result screen displays the final score and provides options to play again or return to the Main Menu.

## User Interface

- Main Menu
- Settings Menu
- Exit Confirmation Modal
- Gameplay Heads-Up Display (HUD)
- Pause Menu
- Victory Screen
- Defeat Screen

## Unity Features Implemented

| Unity Feature | Implementation |
|---|---|
| Lighting | Directional lighting for the football environment |
| Materials | Grass, football, field, and environmental materials |
| Physics | Rigidbody-based football movement and kicking forces |
| Collision Detection | Football collisions, moving obstacles, and goal detection |
| PlayerPrefs | Saving mouse sensitivity and music volume |
| Raycasting | Sphere casting for football kick detection |
| Audio | Background music and adjustable volume |
| Scriptable Objects | Individual stage configurations |
| Scene Management | Navigation between Main Menu and Football Gameplay |
| Coroutines | Delayed football respawning |
| Camera Controls | Custom first-person mouse look system |

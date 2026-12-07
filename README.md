# GDIM 31 Final: 3D
## Devlogs
### Milestone 1

The google drawing link: https://docs.google.com/drawings/d/1-2IHIaQdiXLRiDRT_hTV2GmxWNk5YMZFsmzGb04frVw/edit?usp=sharing

My part: UI Manager





The problem: player can not jump

I found that In "Player" console always shows that "_isGrounded = false". The operation to find it is to add a debug in the Update method inside the Player class. Thus, I successfully found it and fix it.

### Milestone 2
<img width="861" height="822" alt="image" src="https://github.com/user-attachments/assets/25b7474c-b6d3-4f74-85a5-e2120933cf4a" />

One technical issue was that the Gecko NPC (NavMeshAgent) did not move. In NPC.cs, Update() was missing _navAgent.SetDestination(GetPositionAwayFromPlayer()); adding this call let the agent run away from the player. Another issue was that all items scored 1 point, so I fixed GameController.cs to weight them as _commonPoints + _uncommonPoints * 2 + _rarePoints * 3 in UpdatePointsText() and EndGame().

## Playtesting Reports
### Milestone 1
#### Report 1

https://donghul8-code.itch.io/final-3d-milestone1

all required is fulled, but two personal two suggestions: The map can be made more attractive, and an UI for real-time score display can be added on it.

#### Report 2

https://zukangz.itch.io/final2d

personal sugguestions: Time is too long for us to finished the game. The point UI are not clear also.

### Milestone 2
#### Report 1

https://donghul8-code.itch.io/final-3d-milestone2

The requirements is all finished by him: My suggestion: the color of the house is disappeared and the environment is not so attractive. 

#### Report 2

https://zukangz.itch.io/final2d

personal sugguestions: Time is too long for us to finished the game. The point UI are not clear also.

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)

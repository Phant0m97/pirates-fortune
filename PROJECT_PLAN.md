# Pirate's Fortune — project review and first milestone

## Project assessment

At initial inspection, the workspace contained only empty `outputs/` and `work/` folders. There was no engine project, source code, assets, tests, or existing implementation to assess or preserve. A .NET SDK is available, but no Unity editor or Unity assemblies are installed, so the game cannot be built or rendered in this environment.

## Recommended engine and architecture

Use **Unity 6.7 LTS with URP** for a stylized 3D PC game. URP gives a practical path to authored lighting, shadows, shader-driven ocean effects, and performance controls; Unity also documents Netcode for GameObjects for smaller sessions. Start with single-player systems that work without networking. Later, put gameplay authority on the host and synchronize only the shared state needed for co-op. Keep world regions as separate scenes or additive chunks, and make characters, outfits, ships, quests, and items data-driven.

Organize runtime code by feature (`Character`, `World`, `Ships`, `Combat`, `Quests`, `UI`, `Audio`, `Networking`) and keep authored meshes/materials in matching art folders. Build character identity from custom meshes, layered clothing, face components, and a consistent rig; avoid assembling the final cast from stock primitives. Establish the look with a small handcrafted island before considering world streaming or multiplayer.

## Visual direction

- **Environment and ships:** use the tropical island reference for large faceted cliff faces, warm sand, lush layered canopy shapes, clear turquoise shallows, deeper blue polygonal waves, bright sunlight, and carefully composed distant landforms. Give ships a shaped plank hull, raised bow and stern, decks, rails, multiple masts, cloth sails, and visible rigging. Ships carry the player between islands; there is no naval combat.
- **Characters:** use the separate pirate portrait for the character direction: expressive large eyes, rounded head and torso forms, long narrow limbs, clear silhouettes, layered tailored clothing, and cohesive exaggerated proportions. Design original pirates with shared proportions and varied outfits; keep this style distinct from the environment’s faceted forms.
- **Presentation:** use warm key light, soft sky fill, readable shadows, restrained atmospheric depth, and water color changes from pale aqua at shore to saturated blue offshore.

## Development roadmap

1. **Visual Foundation:** one tropical island, shoreline and animated ocean, one detailed transport ship, a player pirate, two NPC silhouettes, a small settlement, and a playable walk/sail/explore loop. Review the rendered result against both references before adding content.
2. **Playable single-player slice:** first-person exploration, camera options, sword combat, interactions, one quest, inventory, treasure, and save/load.
3. **Island travel and progression:** ship ownership, docking, upgrades, a few authored islands, treasure maps, and progression.
4. **Content systems:** settlements, NPC behaviors, enemy archetypes, regional environments, quests, and audio.
5. **Co-op:** add 2–8 player sessions after the single-player loop is stable; test authority, shared quests, persistence, and reconnect behavior.
6. **Release readiness:** performance, accessibility/settings, controller support, polish, and Steam integration.

## First milestone to implement

Create a **playable visual showcase** on one tropical island. The quality gate is the character and environment presentation: inspect a real rendered build, revise anything that reads as generic primitives or generic low-poly art, and only then expand gameplay or world size. The Unity project scaffold and an early playable single-player slice have now been added. Generated people, island forms, ship, and water are blockout/look-development assets, not final art; the milestone is not visually approved.

## References checked

- [Unity Netcode for GameObjects overview](https://docs.unity.com/multiplayer/netcode/netcode) describes NGO as suitable for smaller player counts and less complex game logic.
- [Unity 6.7 LTS release](https://unity.com/releases/editor/whats-new/6000.7.0f1) is the selected baseline for this new project.
- [Godot high-level multiplayer documentation](https://docs.godotengine.org/en/stable/tutorials/networking/high_level_multiplayer.html) confirms Godot also has a viable high-level multiplayer API; the recommendation above favors Unity's broader 3D production workflow for this art-heavy target.


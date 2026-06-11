# AI Tower Defense Asset Generator

Generated Unity-ready content package based on the fantasy forest reference map.

## Contents

- StyleGuide.json: global art rules injected into every prompt.
- TowerCatalog.json: complete tower schema for all 8 towers.
- Prompts/*.prompt.txt: master and tier image prompts as JSON objects.
- Prefabs/*.prefab.json: JSON prefab definitions with base, rotating turret, attack point, projectile spawn point, upgrade, ability, and stats components.
- Upgrades/*_Upgrades.json: four-level upgrade definitions.
- VFX/*_VFX.json: projectile, hit, upgrade, and ability VFX prompts.
- Videos/*_Ability.video.prompt.txt: 4-second gameplay showcase prompts.
- References/Fantasy forest Context.png: copied master visual reference when available.

All generated prompts include the shared style guide and map-specific visual language.

# Tower Defense Asset Generator

This folder contains generated tower definitions and the Unity build pipeline that converts them into playable assets.

## Generated Input

Source JSON and prompts live in:

```text
Assets/TowerDefenseAssetGenerator/Generated/
```

Legacy output from the PowerShell generator is also supported at:

```text
Assets/Generated/TowerDefenseAssetGenerator/
```

Drop generated tower images here when available:

```text
Assets/TowerDefenseAssetGenerator/Generated/Images/{TowerName}/
```

Supported file names:

- `Ranger_Tier1.png`
- `RangerTower_Tier1.png`
- `Ranger_Tier1_base.png`
- `Ranger_Tier1_turret.png`

If images are missing, the builder creates placeholder sprites so prefabs remain usable.

## Build In Unity

1. Open the project in Unity.
2. Run **Tower Defense → Build All Generated Assets**.

Or from the command line when Unity is closed:

```bat
Tools\BuildTowerDefenseAssets.cmd
```

## Build Output

The builder creates:

- 32 tower prefabs in `Assets/Prefabs/Towers/`
- 8 projectile prefabs in `Assets/Prefabs/Projectiles/`
- VFX prefabs in `Assets/Prefabs/VFX/`
- ScriptableObjects in `Assets/ScriptableObjects/`
- Animator controllers in `Assets/Animations/`
- `Assets/Resources/TowerCatalog.asset`
- Validation report at `Assets/TowerDefenseAssetGenerator/Generated/BuildReport.json`

## Regenerate Prompt Package

```bat
Tools\GenerateTowerDefenseAssetPackage.cmd
```

This refreshes prompts, prefab JSON, upgrades, VFX prompts, and video prompts under `Assets/TowerDefenseAssetGenerator/Generated/`.

## Create Level 01 Scene

1. Run **Tower Defense → Build All Generated Assets** (if tower prefabs are missing).
2. Run **Tower Defense → Create Level 01 Scene**.

This creates `Assets/Scenes/Level01_ForestPath.unity` using the fantasy forest reference map as the background, 15 build pads, an enemy path from the gate to the portal, and three test waves.

Press Play and click a blue build pad to place a Ranger Tower.

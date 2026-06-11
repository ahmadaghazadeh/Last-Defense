param(
    [string]$OutputRoot = "Assets/TowerDefenseAssetGenerator/Generated",
    [string]$ReferenceImage = "F:/Projects/Games/Resourses/Fantasy forest Context.png"
)

$ErrorActionPreference = "Stop"

$scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectRoot = Split-Path -Parent $scriptRoot

$styleGuide = @(
    "Fantasy forest kingdom",
    "Stylized hand-painted environment",
    "Kingdom Rush inspired",
    "Top-down perspective",
    "Slight isometric angle",
    "Clean readable silhouettes",
    "Vibrant colors",
    "Green forest palette",
    "Stone and wood materials",
    "High readability for gameplay",
    "Cartoon realism",
    "Mobile game friendly",
    "Unity compatible",
    "Consistent scale",
    "Magical fantasy atmosphere",
    "Detailed but optimized",
    "Game-ready asset",
    "Transparent background when generating towers",
    "Separate base and turret whenever possible"
)

$globalPrompt = "Use the supplied fantasy forest tower defense map as the master visual reference: winding tan dirt roads, circular stone build pads, bright green grass, pine forest borders, cliffs, rivers, waterfalls, wooden bridges, blue magical portal, medieval stone gate, blue banners, soft daylight, premium hand-painted mobile game art. Match its top-down slight-isometric camera, scale, color palette, readable silhouettes, stone/wood material language, and magical kingdom atmosphere."

$towerData = @(
    @{
        key="RangerTower"; name="Ranger Tower"; role="Single Target DPS"; attackType="Arrow"; damage=18; range=7.5; attackSpeed=1.25; ability="Rain of Arrows";
        projectile="leaf-green fletched magic arrow"; hit="brief golden impact sparks and leaf motes"; upgradeEffect="green wind swirl with tiny feathers"; abilityEffect="hundreds of glowing arrows descending in staggered volleys";
        path=@("Sharpened Fletching", "Eagle Watch", "Sky Volley", "Emerald Huntmaster")
        tiers=@("wooden watch platform with blue cloth pennant", "reinforced timber ranger post with carved railings", "stone-and-wood lookout with brass arrow racks", "tall emerald-roofed ranger keep with enchanted bow turret")
    },
    @{
        key="CannonFortress"; name="Cannon Fortress"; role="Area Damage"; attackType="Explosive Cannonball"; damage=36; range=5.8; attackSpeed=0.55; ability="Earthshaker Blast";
        projectile="iron cannonball with orange ember fuse"; hit="round dust burst, stone chips, warm explosion flash"; upgradeEffect="heavy ground pulse with metal sparks"; abilityEffect="expanding circular shockwave cracking the road edge";
        path=@("Packed Powder", "Reinforced Barrel", "Siege Core", "Mountain Breaker")
        tiers=@("low timber cannon nest on stone pad", "reinforced stone bunker with bronze cannon", "fortified crenellated cannon tower", "massive blue-banner fortress with rune-banded siege cannon")
    },
    @{
        key="ArcaneTower"; name="Arcane Tower"; role="Magic DPS"; attackType="Arcane Bolt"; damage=24; range=6.7; attackSpeed=0.95; ability="Arcane Storm";
        projectile="violet-blue arcane bolt with rune trail"; hit="small starburst of blue-violet magic"; upgradeEffect="floating runes orbiting upward"; abilityEffect="rotating magic projectiles striking multiple enemies";
        path=@("Rune Focus", "Mana Prism", "Spiral Matrix", "Archmage Spire")
        tiers=@("small stone plinth with glowing blue crystal", "arcane turret with two rune fins", "slender mage tower with rotating crystal crown", "ornate blue crystal spire with levitating rune ring")
    },
    @{
        key="FrostTower"; name="Frost Tower"; role="Crowd Control"; attackType="Ice Shard"; damage=14; range=6.2; attackSpeed=0.8; ability="Frozen Domain";
        projectile="pale cyan ice shard with snowy trail"; hit="frost burst and frozen ground decal"; upgradeEffect="ice crystals growing around the base"; abilityEffect="large circular frozen domain locking enemies in ice";
        path=@("Chilled Stone", "Glacier Lens", "Winter Crown", "Eternal Permafrost")
        tiers=@("icy stone base with small crystal nozzle", "snow-capped turret with blue frost lens", "crystal frost tower with icicle buttresses", "legendary glacier shrine with radiant frozen core")
    },
    @{
        key="InfernoTower"; name="Inferno Tower"; role="Damage Over Time"; attackType="Fire Beam"; damage=10; range=5.9; attackSpeed=3.0; ability="Meteor Rain";
        projectile="continuous orange-red fire beam with heat shimmer"; hit="burning scorch spot and ember spray"; upgradeEffect="vertical flame lick with red sparks"; abilityEffect="multiple meteors striking the battlefield with smoky craters";
        path=@("Kindled Core", "Molten Lens", "Phoenix Furnace", "Solar Inferno")
        tiers=@("charred stone brazier turret", "iron-banded fire tower with glowing coals", "molten furnace turret with dragon-head emitter", "legendary gold-and-obsidian inferno spire")
    },
    @{
        key="VenomTower"; name="Venom Tower"; role="Poison Damage"; attackType="Poison Dart"; damage=12; range=6.1; attackSpeed=1.05; ability="Toxic Cloud";
        projectile="lime-green poison dart with bubbling trail"; hit="small toxic splash and green mist"; upgradeEffect="spiraling green vapor and glowing spores"; abilityEffect="poisonous area cloud lingering above the path";
        path=@("Bitter Resin", "Toxin Reservoir", "Plague Bloom", "Ancient Venomheart")
        tiers=@("wooden alchemist perch with green vial turret", "stone-and-wood dart tower with toxin tank", "mossy venom shrine with rotating blowgun array", "legendary jade serpent turret with bubbling cauldron core")
    },
    @{
        key="ThunderTower"; name="Thunder Tower"; role="Chain Damage"; attackType="Lightning Bolt"; damage=22; range=6.4; attackSpeed=0.7; ability="Storm Chain";
        projectile="blue-white lightning bolt"; hit="electric pop with tiny branching arcs"; upgradeEffect="crackling ring of static over the pad"; abilityEffect="lightning jumps between enemies in bright chain forks";
        path=@("Copper Rods", "Storm Capacitor", "Tempest Crown", "Skybreaker Obelisk")
        tiers=@("stone pedestal with copper lightning rod", "reinforced tower with storm coil turret", "blue-crystal thunder obelisk with metal fins", "legendary storm shrine with levitating charged crown")
    },
    @{
        key="SniperTower"; name="Sniper Tower"; role="Long Range"; attackType="Precision Shot"; damage=72; range=10.5; attackSpeed=0.38; ability="Deadeye Mode";
        projectile="thin golden precision tracer"; hit="sharp star impact and brief target marker"; upgradeEffect="focused golden lens flare and calm wind ring"; abilityEffect="massive critical strike against elite enemies with a focused golden beam";
        path=@("Longbow Optics", "Falcon Scope", "Elite Marksman", "Royal Deadeye")
        tiers=@("narrow wooden archer blind with longbow mount", "tall stone watchtower with scope banner", "elite blue-roofed sniper post with brass sight", "legendary royal marksman tower with glowing eagle lens")
    }
)

$tierNames = @("Basic", "Advanced", "Elite", "Legendary")
$powerMultipliers = @(1.0, 1.25, 1.5, 2.0)

function Save-Json($Path, $Object) {
    $dir = Split-Path -Parent $Path
    if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir | Out-Null }
    $Object | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $Path -Encoding UTF8
}

function Prompt-Object($tower, $tierIndex) {
    $tierLabel = $tierNames[$tierIndex]
    $visual = $tower.tiers[$tierIndex]
    return [ordered]@{
        assetType = "tower_image_prompt"
        tower = $tower.name
        tier = $tierIndex + 1
        tierName = $tierLabel
        referenceImage = $ReferenceImage
        prompt = "$globalPrompt Create the $($tower.name), $tierLabel tier: $visual. Role: $($tower.role). Attack type: $($tower.attackType). The asset must be top-down, slight isometric, transparent background, game-ready, Unity compatible, clean readable silhouette, separated into base object and rotating turret where possible, matching the uploaded map's forest kingdom, stone pads, blue banners, wood, stone, and magical lighting. Show increasing power appropriate to $tierLabel without changing the game's scale."
        negativePrompt = "Do not use sci-fi shapes, realistic dark fantasy, muddy colors, low camera angle, side view, photorealism, modern weapons, cluttered silhouette, oversized proportions, detached from the reference map style, or opaque background."
        styleGuide = $styleGuide
    }
}

if ([System.IO.Path]::IsPathRooted($OutputRoot)) {
    $root = $OutputRoot
} else {
    $root = Join-Path $projectRoot $OutputRoot
}
New-Item -ItemType Directory -Force -Path $root, (Join-Path $root "Prompts"), (Join-Path $root "Prefabs"), (Join-Path $root "Upgrades"), (Join-Path $root "VFX"), (Join-Path $root "Videos"), (Join-Path $root "References") | Out-Null

if (Test-Path -LiteralPath $ReferenceImage) {
    Copy-Item -LiteralPath $ReferenceImage -Destination (Join-Path $root "References/Fantasy forest Context.png") -Force
}

$catalogTowers = @()
foreach ($tower in $towerData) {
    $basePrompt = [ordered]@{
        assetType = "tower_master_prompt"
        tower = $tower.name
        referenceImage = $ReferenceImage
        prompt = "$globalPrompt Create a complete visual design sheet for the $($tower.name). Role: $($tower.role). Attack: $($tower.attackType). Ability: $($tower.ability). Include four visual tiers from Basic to Legendary, transparent background, separated base and rotating turret callouts, projectile spawn point callout, and Unity-ready clean silhouettes."
        styleGuide = $styleGuide
    }
    Save-Json (Join-Path $root "Prompts/$($tower.key).prompt.txt") $basePrompt

    $tiers = @()
    $upgradeLevels = @()
    for ($i = 0; $i -lt 4; $i++) {
        $tierNumber = $i + 1
        $mult = $powerMultipliers[$i]
        $stats = [ordered]@{
            damage = [math]::Round($tower.damage * $mult, 2)
            range = [math]::Round($tower.range * (1 + ($i * 0.06)), 2)
            attackSpeed = [math]::Round($tower.attackSpeed * (1 + ($i * 0.08)), 2)
            powerMultiplier = $mult
        }

        $tierPrompt = Prompt-Object $tower $i
        Save-Json (Join-Path $root "Prompts/$($tower.key)_Tier$tierNumber.prompt.txt") $tierPrompt

        $prefab = [ordered]@{
            assetType = "unity_prefab_definition"
            prefabName = "$($tower.key)_Tier$tierNumber"
            towerName = $tower.name
            tier = $tierNumber
            tierName = $tierNames[$i]
            sourcePrompt = "Assets/TowerDefenseAssetGenerator/Generated/Prompts/$($tower.key)_Tier$tierNumber.prompt.txt"
            components = [ordered]@{
                baseObject = [ordered]@{ name="$($tower.key)_Tier$($tierNumber)_Base"; type="SpriteRenderer"; sortingLayer="Towers"; pivot="center_on_build_pad"; collider="CircleCollider2D"; radius=0.72 }
                rotatingTurret = [ordered]@{ name="$($tower.key)_Tier$($tierNumber)_Turret"; type="Transform"; rotatesTowardTarget=$true; rotationAxis="Z"; childOf="baseObject" }
                attackPoint = [ordered]@{ name="AttackPoint"; localPosition=@(0, 0.38, 0); purpose="aim origin" }
                projectileSpawnPoint = [ordered]@{ name="ProjectileSpawnPoint"; localPosition=@(0, 0.58, 0); projectile=$tower.projectile }
                towerStatsComponent = [ordered]@{ type="TowerStatsComponent"; role=$tower.role; attackType=$tower.attackType; damage=$stats.damage; range=$stats.range; attackSpeed=$stats.attackSpeed }
                upgradeComponent = [ordered]@{ type="TowerUpgradeComponent"; level=$tierNumber; maxLevel=4; nextUpgrade=if ($tierNumber -lt 4) { "$($tower.key)_Tier$($tierNumber + 1)" } else { $null }; upgradePath=$tower.path[$i] }
                abilityComponent = [ordered]@{ type="TowerAbilityComponent"; ability=$tower.ability; cooldown=[math]::Round(24 - ($i * 2.5), 1); effect=$tower.abilityEffect }
            }
            assetSlots = [ordered]@{
                baseSprite = "Assets/Art/Towers/$($tower.key)/Tier$tierNumber/base.png"
                turretSprite = "Assets/Art/Towers/$($tower.key)/Tier$tierNumber/turret.png"
                projectilePrefab = "Assets/Prefabs/Projectiles/$($tower.key)_Projectile.prefab"
                vfxDefinition = "Assets/TowerDefenseAssetGenerator/Generated/VFX/$($tower.key)_VFX.json"
            }
            styleGuide = $styleGuide
        }
        Save-Json (Join-Path $root "Prefabs/$($tower.key)_Tier$tierNumber.prefab.json") $prefab

        $tiers += [ordered]@{
            tier = $tierNumber
            name = $tierNames[$i]
            visualDescription = $tower.tiers[$i]
            stats = $stats
            promptFile = "Prompts/$($tower.key)_Tier$tierNumber.prompt.txt"
            prefabFile = "Prefabs/$($tower.key)_Tier$tierNumber.prefab.json"
        }

        $upgradeLevels += [ordered]@{
            level = $tierNumber
            powerMultiplier = $mult
            visualChanges = $tower.tiers[$i]
            projectileChanges = if ($i -eq 0) { $tower.projectile } else { "$($tower.projectile), tier $tierNumber stronger glow and clearer gameplay trail" }
            effectChanges = if ($i -eq 0) { $tower.hit } else { "$($tower.hit), larger readable impact and tier $tierNumber accent particles" }
            abilityImprovement = "$($tower.ability) gains tier $tierNumber intensity: $($tower.abilityEffect)"
        }
    }

    Save-Json (Join-Path $root "Upgrades/$($tower.key)_Upgrades.json") ([ordered]@{
        tower = $tower.name
        upgradeRule = "Level 1 base, Level 2 +25% power, Level 3 +50% power, Level 4 +100% power"
        levels = $upgradeLevels
    })

    Save-Json (Join-Path $root "VFX/$($tower.key)_VFX.json") ([ordered]@{
        assetType = "tower_vfx_prompts"
        tower = $tower.name
        styleGuide = $styleGuide
        projectile = [ordered]@{ prompt = "$globalPrompt Generate the $($tower.name) projectile VFX: $($tower.projectile), readable at mobile scale, top-down gameplay, transparent background or flipbook sheet, Unity compatible." }
        hitEffect = [ordered]@{ prompt = "$globalPrompt Generate the $($tower.name) hit VFX: $($tower.hit), compact, readable, matching forest road and stone pad colors, Unity compatible flipbook." }
        upgradeEffect = [ordered]@{ prompt = "$globalPrompt Generate the $($tower.name) upgrade VFX: $($tower.upgradeEffect), magical but not screen-filling, clear center on circular stone build pad." }
        abilityEffect = [ordered]@{ prompt = "$globalPrompt Generate the $($tower.name) ability VFX: $($tower.abilityEffect), top-down tower defense readability, stylized hand-painted particles, Unity compatible." }
    })

    Save-Json (Join-Path $root "Videos/$($tower.key)_Ability.video.prompt.txt") ([ordered]@{
        assetType = "ability_showcase_video_prompt"
        tower = $tower.name
        durationSeconds = 4
        prompt = "A fantasy forest tower defense battlefield matching the uploaded reference map: winding tan path, green forest, cliffs, rivers, wooden bridges, circular stone build pads, medieval stone architecture, blue magical accents. The $($tower.name) activates $($tower.ability). Show enemies moving along the path, the tower aiming from a top-down slight-isometric fixed gameplay camera, then $($tower.abilityEffect). Bright readable magical particles, premium hand-painted Kingdom Rush inspired mobile game style, 4-second cinematic gameplay preview."
        styleGuide = $styleGuide
    })

    $catalogTowers += [ordered]@{
        name = $tower.name
        role = $tower.role
        attackType = $tower.attackType
        damage = $tower.damage
        range = $tower.range
        attackSpeed = $tower.attackSpeed
        ability = $tower.ability
        upgradePath = $tower.path
        tiers = $tiers
    }
}

Save-Json (Join-Path $root "StyleGuide.json") ([ordered]@{
    referenceImage = $ReferenceImage
    copiedReference = "Assets/TowerDefenseAssetGenerator/Generated/References/Fantasy forest Context.png"
    globalPrompt = $globalPrompt
    styleGuide = $styleGuide
    hardRules = @(
        "Every generated tower must match the uploaded map.",
        "Use top-down slight-isometric gameplay readability.",
        "Use transparent backgrounds for tower images.",
        "Separate base and rotating turret whenever possible.",
        "Avoid assets that break the fantasy forest kingdom style."
    )
})

Save-Json (Join-Path $root "TowerCatalog.json") ([ordered]@{
    game = "AI Tower Defense Asset Generator"
    targetEngine = "Unity"
    camera = "Top-down slight isometric fixed gameplay camera"
    referenceImage = $ReferenceImage
    styleGuideFile = "StyleGuide.json"
    towers = $catalogTowers
})

$readme = @"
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
"@
$readme | Set-Content -LiteralPath (Join-Path $root "README.md") -Encoding UTF8

Write-Host "Generated tower defense asset package at $root"

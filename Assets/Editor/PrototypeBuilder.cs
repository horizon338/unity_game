using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.U2D;
using UnityEngine.UI;

// Batch-mode builder for plan steps 6-9. Each entry point exits the editor itself.
// SetupBatch:    Tuanjie.exe -batchmode -nographics -projectPath <project> -executeMethod PrototypeBuilder.SetupBatch
// BuildApkBatch: Tuanjie.exe -batchmode -nographics -projectPath <project> -executeMethod PrototypeBuilder.BuildApkBatch
public static class PrototypeBuilder
{
    const string ArtDir = "Assets/Art/Generated";
    const string TileDir = "Assets/Art/Tiles";
    const string PrefabDir = "Assets/Prefabs";
    const string DataDir = "Assets/Data";
    const string BulletEffectDir = "Assets/Art/BulletEffect";
    const string MainMenuPath = "Assets/Scenes/MainMenu.unity";
    const string Stage1Path = "Assets/Scenes/Stage01.unity";
    const string Stage2Path = "Assets/Scenes/Stage02.unity";
    const string Stage3Path = "Assets/Scenes/Stage03.unity";
    const string Stage4Path = "Assets/Scenes/Stage04.unity";
    const string Stage5Path = "Assets/Scenes/Stage05.unity";
    const string ApkRelativePath = "Builds/android/Prototype.apk";

    // Art, prefabs and UI sprites every stage shares; generated once per run.
    sealed class Shared
    {
        public Sprite[] playerFrames;
        public Bullet bulletPrefab;
        public EnemyBullet enemyBulletPrefab;
        public WeaponData weapon;
        public Sprite enemyBarSprite;
        public Sprite shieldSprite;
        public SpriteBurst shieldBreakBurstPrefab;
        public Sprite[] flyingEnemyFrames;
        public Sprite[] helicopterBossFrames;
        public Sprite turretSprite;
        public Sprite cloudSprite;
        public Sprite vignetteSprite;
        public Sprite goalFlagSprite;
        public Sprite muzzleFlashSprite;
        public SpriteBurst deathBurstPrefab;
        public SpriteBurst landDustPrefab;
        public Sprite menuButtonGreen;
        public Sprite menuButtonRed;
        public Sprite menuButtonOrange;
        public Sprite menuButtonPauseSquare;
        public Sprite menuPanel;
        public Sprite joystickBase;
        public Sprite joystickKnob;
        public Sprite fireButtonRound;
        public Sprite jumpButtonRound;
        public Font font;
        public Font cjkFont;
        public Sprite uiCircle;
        public Sprite uiRing;
        public Sprite uiKnob;
        public Sprite uiButton;
        public Sprite uiArrow;
        public Sprite uiBulletIcon;
    }

    // Everything that varies between stages: theme art, palette, layout and spawns.
    sealed class LevelSpec
    {
        public string scenePath;
        public string stageLabel;

        public string groundTileName;
        public string fillTileName;
        public string platformTileName;
        public Sprite[] groundTops;
        public Sprite[] fillTiles;
        public Sprite platformSprite;
        public Sprite pitBackingSprite;
        public Sprite depthShadeSprite;

        public Sprite[] enemyFrames;
        public Sprite skySprite;
        public Sprite mountainSprite;
        public Sprite treelineSprite;
        public Color cameraBackground;
        public Color lightTint;

        public int paintFromX;
        public int paintToX;
        public Vector2Int[] pits;
        public int[][] platforms;
        public Vector3[] enemies; // x, y, patrol distance in z
        public int[] shieldSlots;
        public Vector3[] flyers; // x, y, hover amplitude in z
        public Vector3[] turrets; // x, y; stationary emplacements

        public float playerX;
        public float playerY;
        public float wallLeftX;
        public float wallRightX;
        public float camMinX;
        public float camMaxX;
        public float camMaxY;

        public Sprite goalSprite;
        public Vector3 goalPosition;
        public string nextScene;
        public bool stageClearLabel;
        public bool boss;
        public bool helicopterBoss;

        // Difficulty tuning: later stages fire faster and from further away.
        public float enemyFireInterval = 2.6f;
        public float enemyFireRange = 10f;
        public int enemyHealth = 4;

        public Sprite[] decoSmall;
        public Sprite[] decoBush;
        public Sprite decoRock;
        public Sprite[] decoRocks;
        public Sprite decoPine;
        public int decoSeed;
        public float decoFromX;
        public float decoToX;

        public bool ambientParticles;
        public Sprite ambientSprite;
        public int ambientCount = 90;
        public float ambientSpeedMin = 0.5f;
        public float ambientSpeedMax = 1.5f;
        public float ambientWindX;
        public Color ambientTint = Color.white;
    }

    public static void SetupBatch()
    {
        try
        {
            EnsureScriptClasses();
            ConfigureProject();
            BuildScene();
            Debug.Log("[PrototypeBuilder] SetupBatch finished");
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError("[PrototypeBuilder] SetupBatch failed: " + e);
            EditorApplication.Exit(1);
        }
    }

    public static void BuildApkBatch()
    {
        try
        {
            BuildApk(true, ApkRelativePath);
            Debug.Log("[PrototypeBuilder] BuildApkBatch finished");
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError("[PrototypeBuilder] BuildApkBatch failed: " + e);
            EditorApplication.Exit(1);
        }
    }

    // Release build: no Development Build overlay (the on-screen watermark) and no debugger.
    public static void BuildReleaseApkBatch()
    {
        try
        {
            BuildApk(false, "Builds/android/Prototype-release.apk");
            Debug.Log("[PrototypeBuilder] BuildReleaseApkBatch finished");
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError("[PrototypeBuilder] BuildReleaseApkBatch failed: " + e);
            EditorApplication.Exit(1);
        }
    }

    // Plan step 8: Android player settings for a landscape APK on mid-range phones (64-bit only).
    static void ConfigureProject()
    {
        AddTagIfMissing("Ground");

        PlayerSettings.productName = "Contra Prototype";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.wjp.contra.prototype");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.gcIncremental = true;

        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });

        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MainMenuPath, true),
            new EditorBuildSettingsScene(Stage1Path, true),
            new EditorBuildSettingsScene(Stage2Path, true),
            new EditorBuildSettingsScene(Stage3Path, true),
            new EditorBuildSettingsScene(Stage4Path, true),
            new EditorBuildSettingsScene(Stage5Path, true)
        };
        AssetDatabase.SaveAssets();
    }

    // Plan steps 6-7: placeholder art, data asset, prefabs, both stages and touch UI.
    static void BuildScene()
    {
        Directory.CreateDirectory(ArtDir);
        Directory.CreateDirectory(TileDir);
        Directory.CreateDirectory(PrefabDir);
        Directory.CreateDirectory(DataDir);

        Shared shared = new Shared
        {
            playerFrames = PixelArt.PlayerFrames(),
            bulletPrefab = CreateBulletPrefab(PixelArt.BulletSprite(), LoadBulletEffectFrames()),
            enemyBulletPrefab = CreateEnemyBulletPrefab(PixelArt.EnemyBulletSprite()),
            weapon = CreateWeapon(),
            enemyBarSprite = PixelArt.SolidSprite("enemy_bar", Color.white),
            shieldSprite = PixelArt.ShieldSprite(),
            shieldBreakBurstPrefab = CreateShieldBreakPrefab(),
            flyingEnemyFrames = PixelArt.FlyingEnemyFrames(),
            helicopterBossFrames = PixelArt.HelicopterBossFrames(),
            turretSprite = PixelArt.TurretSprite(),
            cloudSprite = PixelArt.CloudSprite(5001),
            vignetteSprite = PixelArt.VignetteSprite(),
            goalFlagSprite = PixelArt.GoalFlagSprite(),
            menuButtonGreen = LoadUiSprite("Assets/Art/UI/menu_button_green.png"),
            menuButtonRed = LoadUiSprite("Assets/Art/UI/menu_button_red.png"),
            menuButtonOrange = LoadUiSprite("Assets/Art/UI/menu_button_orange.png"),
            menuButtonPauseSquare = LoadUiSprite("Assets/Art/UI/menu_button_pause_square.png"),
            menuPanel = LoadUiSprite("Assets/Art/UI/menu_panel.png"),
            joystickBase = LoadUiSprite("Assets/Art/UI/joystick_base.png"),
            joystickKnob = LoadUiSprite("Assets/Art/UI/joystick_knob.png"),
            fireButtonRound = LoadUiSprite("Assets/Art/UI/button_fire_round.png"),
            jumpButtonRound = LoadUiSprite("Assets/Art/UI/button_jump_round.png"),
            muzzleFlashSprite = PixelArt.MuzzleFlashSprite(),
            deathBurstPrefab = CreateBurstPrefab(),
            landDustPrefab = CreateLandDustPrefab(),
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"),
            cjkFont = LoadCjkFont(),
            uiCircle = PixelArt.UiCircle("ui_circle", 256),
            uiRing = PixelArt.UiRing("ui_ring", 256, 7f),
            uiKnob = PixelArt.UiCircle("ui_knob", 128),
            uiButton = PixelArt.UiRoundedRect("ui_button", 256, 60f),
            uiArrow = PixelArt.UiArrow(),
            uiBulletIcon = PixelArt.UiBulletIcon()
        };

        BuildLevel(Stage1Spec(shared), shared);
        BuildLevel(Stage2Spec(shared), shared);
        BuildLevel(Stage3Spec(shared), shared);
        BuildLevel(Stage4Spec(shared), shared);
        BuildLevel(Stage5Spec(shared), shared);
        BuildMainMenu(shared);

        PixelArt.WritePreview();
    }

    // Level 1: jungle grassland, unchanged layout, now ends with a flag that loads level 2.
    static LevelSpec Stage1Spec(Shared shared)
    {
        return new LevelSpec
        {
            scenePath = Stage1Path,
            stageLabel = "STAGE 1",

            groundTileName = "GroundTop",
            fillTileName = "DirtFill",
            platformTileName = "Platform",
            groundTops = PixelArt.GroundTops(),
            fillTiles = PixelArt.DirtFills(),
            platformSprite = PixelArt.PlatformSprite(),
            pitBackingSprite = PixelArt.SolidSprite("pit_backing", new Color(0.10f, 0.07f, 0.05f, 1f)),
            depthShadeSprite = PixelArt.DepthShadeSprite(),

            enemyFrames = PixelArt.EnemyFrames(),
            skySprite = PixelArt.SkySprite(),
            mountainSprite = PixelArt.MountainSprite(),
            treelineSprite = PixelArt.TreelineSprite(),
            cameraBackground = new Color(0.45f, 0.7f, 0.95f),
            lightTint = Color.white,

            paintFromX = -40,
            paintToX = 199,
            pits = new[]
            {
                new Vector2Int(22, 24),
                new Vector2Int(56, 58),
                new Vector2Int(92, 94),
                new Vector2Int(124, 126),
                new Vector2Int(158, 160)
            },
            platforms = new[]
            {
                new[] { 8, 12, 3 },
                new[] { 30, 34, 4 },
                new[] { 42, 46, 2 },
                new[] { 64, 68, 3 },
                new[] { 84, 88, 2 },
                new[] { 100, 104, 3 },
                new[] { 132, 136, 2 },
                new[] { 136, 140, 3 }
            },
            enemies = new[]
            {
                E(14f, 1.69f, 2f), E(28f, 1.69f, 2f), E(40f, 1.69f, 2f), E(50f, 1.69f, 2f),
                E(62f, 1.69f, 2f), E(76f, 1.69f, 2f), E(88f, 1.69f, 2f), E(100f, 1.69f, 3f),
                E(108f, 1.69f, 2f), E(114f, 1.69f, 2f), E(130f, 1.69f, 2f), E(144f, 1.69f, 2f),
                E(152f, 1.69f, 2f),
                E(10f, 4.69f, 1.5f), E(66f, 4.69f, 1.5f), E(102f, 4.69f, 1.5f), E(138f, 4.69f, 1.5f),
                E(44f, 3.69f, 1.5f), E(86f, 3.69f, 1.5f), E(134f, 3.69f, 1.5f)
            },
            turrets = new[]
            {
                new Vector3(34f, 1.69f, 0f),
                new Vector3(82f, 1.69f, 0f)
            },

            playerX = 0f,
            playerY = 2f,
            wallLeftX = -19f,
            wallRightX = 188f,
            camMinX = -20f,
            camMaxX = 180f,
            camMaxY = 5f,

            enemyFireInterval = 2.6f,
            enemyFireRange = 10f,
            enemyHealth = 4,

            goalSprite = shared.goalFlagSprite,
            goalPosition = new Vector3(185f, 2f, 0f),
            nextScene = "Stage02",
            stageClearLabel = false,
            boss = true,

            decoSmall = LoadGroundDecorSet("weed"),
            decoBush = LoadGroundDecorSet("bush"),
            decoRocks = LoadGroundDecorSet("stone"),
            decoSeed = 2024,
            decoFromX = -38f,
            decoToX = 194f
        };
    }

    // Level 2: snowfield. Snow-capped ground, ice ledges, snowy pines, snowfall and blue-grey troops.
    static LevelSpec Stage2Spec(Shared shared)
    {
        return new LevelSpec
        {
            scenePath = Stage2Path,
            stageLabel = "STAGE 2",

            groundTileName = "SnowGroundTop",
            fillTileName = "SnowFill",
            platformTileName = "IcePlatform",
            groundTops = PixelArt.SnowGroundTops(),
            fillTiles = PixelArt.SnowFills(),
            platformSprite = PixelArt.SnowPlatformSprite(),
            pitBackingSprite = PixelArt.SolidSprite("pit_backing_snow", new Color(0.04f, 0.07f, 0.11f, 1f)),
            depthShadeSprite = PixelArt.SnowDepthShadeSprite(),

            enemyFrames = PixelArt.SnowEnemyFrames(),
            skySprite = PixelArt.SnowSkySprite(),
            mountainSprite = PixelArt.SnowMountainSprite(),
            treelineSprite = PixelArt.PineTreelineSprite(),
            cameraBackground = new Color(0.56f, 0.72f, 0.88f),
            lightTint = new Color(0.88f, 0.94f, 1f),

            paintFromX = -40,
            paintToX = 199,
            pits = new[]
            {
                new Vector2Int(24, 26),
                new Vector2Int(50, 52),
                new Vector2Int(76, 78),
                new Vector2Int(102, 104),
                new Vector2Int(128, 130),
                new Vector2Int(154, 156)
            },
            platforms = new[]
            {
                new[] { 6, 10, 3 },
                new[] { 11, 15, 4 },
                new[] { 30, 34, 2 },
                new[] { 36, 40, 4 },
                new[] { 58, 62, 3 },
                new[] { 63, 67, 4 },
                new[] { 68, 72, 2 },
                new[] { 94, 98, 3 },
                new[] { 110, 114, 2 },
                new[] { 116, 120, 4 },
                new[] { 136, 140, 3 },
                new[] { 146, 150, 2 },
                new[] { 162, 166, 3 },
                new[] { 167, 171, 4 },
                new[] { 180, 184, 2 }
            },
            enemies = new[]
            {
                E(12f, 1.69f, 2f), E(20f, 1.69f, 2f), E(36f, 1.69f, 2f), E(46f, 1.69f, 2f),
                E(56f, 1.69f, 2f), E(66f, 1.69f, 2f), E(82f, 1.69f, 3f), E(92f, 1.69f, 2f),
                E(108f, 1.69f, 2f), E(118f, 1.69f, 2f), E(134f, 1.69f, 2f), E(148f, 1.69f, 2f),
                E(160f, 1.69f, 2f), E(172f, 1.69f, 2f), E(182f, 1.69f, 2f),
                E(8f, 4.69f, 1.5f), E(60f, 4.69f, 1.5f), E(96f, 4.69f, 1.5f), E(138f, 4.69f, 1.5f),
                E(164f, 4.69f, 1.5f),
                E(13f, 5.69f, 1.5f), E(38f, 5.69f, 1.5f), E(65f, 5.69f, 1.5f), E(118f, 5.69f, 1.5f),
                E(169f, 5.69f, 1.5f),
                E(32f, 3.69f, 1.5f), E(70f, 3.69f, 1.5f), E(112f, 3.69f, 1.5f), E(148f, 3.69f, 1.5f),
                E(182f, 3.69f, 1.5f)
            },
            shieldSlots = new[] { 2, 5, 8, 11, 14 },
            turrets = new[]
            {
                new Vector3(86f, 1.69f, 0f),
                new Vector3(142f, 1.69f, 0f)
            },

            playerX = 0f,
            playerY = 2f,
            wallLeftX = -19f,
            wallRightX = 188f,
            camMinX = -20f,
            camMaxX = 180f,
            camMaxY = 5f,

            enemyFireInterval = 2.45f,
            enemyFireRange = 11f,
            enemyHealth = 4,

            goalSprite = shared.goalFlagSprite,
            goalPosition = new Vector3(185f, 2f, 0f),
            nextScene = "Stage03",
            stageClearLabel = false,

            decoSmall = PixelArt.SnowDriftSprites(),
            decoBush = PixelArt.SnowBushSprites(),
            decoRock = PixelArt.IceRockSprite(),
            decoPine = PixelArt.PineSprite(),
            decoSeed = 3117,
            decoFromX = -38f,
            decoToX = 194f,

            ambientParticles = true,
            ambientSprite = PixelArt.SnowflakeSprite(),
            ambientCount = 70,
            ambientSpeedMin = 0.5f,
            ambientSpeedMax = 1.5f,
            ambientWindX = 0f
        };
    }

    // Level 3: desert. Sandstone mesas, dunes with cacti, warm palette and drifting dust.
    static LevelSpec Stage3Spec(Shared shared)
    {
        return new LevelSpec
        {
            scenePath = Stage3Path,
            stageLabel = "STAGE 3",

            groundTileName = "SandGroundTop",
            fillTileName = "SandFill",
            platformTileName = "SandstonePlatform",
            groundTops = PixelArt.SandGroundTops(),
            fillTiles = PixelArt.SandFills(),
            platformSprite = PixelArt.SandstonePlatformSprite(),
            pitBackingSprite = PixelArt.SolidSprite("pit_backing_desert", new Color(0.12f, 0.07f, 0.03f, 1f)),
            depthShadeSprite = PixelArt.DesertDepthShadeSprite(),

            enemyFrames = PixelArt.DesertEnemyFrames(),
            skySprite = PixelArt.DesertSkySprite(),
            mountainSprite = PixelArt.DesertMesaSprite(),
            treelineSprite = PixelArt.DesertTreelineSprite(),
            cameraBackground = new Color(0.80f, 0.72f, 0.55f),
            lightTint = new Color(1f, 0.96f, 0.88f),

            paintFromX = -40,
            paintToX = 199,
            pits = new[]
            {
                new Vector2Int(20, 22),
                new Vector2Int(44, 46),
                new Vector2Int(70, 72),
                new Vector2Int(96, 98),
                new Vector2Int(124, 126),
                new Vector2Int(152, 154)
            },
            platforms = new[]
            {
                new[] { 6, 10, 3 },
                new[] { 12, 16, 4 },
                new[] { 26, 30, 2 },
                new[] { 32, 36, 3 },
                new[] { 50, 54, 2 },
                new[] { 56, 60, 4 },
                new[] { 64, 68, 3 },
                new[] { 78, 82, 2 },
                new[] { 84, 88, 4 },
                new[] { 100, 104, 3 },
                new[] { 106, 110, 2 },
                new[] { 116, 120, 4 },
                new[] { 130, 134, 2 },
                new[] { 136, 140, 3 },
                new[] { 142, 146, 4 },
                new[] { 158, 162, 3 },
                new[] { 168, 172, 2 },
                new[] { 174, 178, 4 }
            },
            enemies = new[]
            {
                E(10f, 1.69f, 2f), E(16f, 1.69f, 2f), E(32f, 1.69f, 2f), E(42f, 1.69f, 2f),
                E(56f, 1.69f, 2f), E(62f, 1.69f, 2f), E(78f, 1.69f, 3f), E(90f, 1.69f, 2f),
                E(104f, 1.69f, 2f), E(114f, 1.69f, 2f), E(130f, 1.69f, 2f), E(144f, 1.69f, 2f),
                E(158f, 1.69f, 2f), E(168f, 1.69f, 2f), E(178f, 1.69f, 2f), E(184f, 1.69f, 2f),
                E(8f, 4.69f, 1.5f), E(34f, 4.69f, 1.5f), E(66f, 4.69f, 1.5f), E(102f, 4.69f, 1.5f),
                E(138f, 4.69f, 1.5f), E(160f, 4.69f, 1.5f),
                E(14f, 5.69f, 1.5f), E(58f, 5.69f, 1.5f), E(86f, 5.69f, 1.5f), E(118f, 5.69f, 1.5f),
                E(144f, 5.69f, 1.5f), E(176f, 5.69f, 1.5f),
                E(28f, 3.69f, 1.5f), E(52f, 3.69f, 1.5f), E(80f, 3.69f, 1.5f), E(108f, 3.69f, 1.5f),
                E(132f, 3.69f, 1.5f), E(170f, 3.69f, 1.5f)
            },
            flyers = new[]
            {
                new Vector3(30f, 4.2f, 1.2f),
                new Vector3(74f, 5.0f, 1.4f),
                new Vector3(112f, 4.4f, 1.1f),
                new Vector3(150f, 5.2f, 1.3f),
                new Vector3(178f, 4.6f, 1.0f)
            },
            turrets = new[]
            {
                new Vector3(48f, 1.69f, 0f),
                new Vector3(122f, 1.69f, 0f)
            },

            playerX = 0f,
            playerY = 2f,
            wallLeftX = -19f,
            wallRightX = 188f,
            camMinX = -20f,
            camMaxX = 180f,
            camMaxY = 5f,

            enemyFireInterval = 2.3f,
            enemyFireRange = 12f,
            enemyHealth = 4,

            goalSprite = shared.goalFlagSprite,
            goalPosition = new Vector3(185f, 2f, 0f),
            nextScene = "Stage04",
            stageClearLabel = false,

            decoSmall = PixelArt.DesertTuftSprites(),
            decoBush = PixelArt.DesertBushSprites(),
            decoRock = PixelArt.SandRockSprite(),
            decoPine = PixelArt.CactusSprite(),
            decoSeed = 4211,
            decoFromX = -38f,
            decoToX = 194f,

            ambientParticles = true,
            ambientSprite = PixelArt.DustSprite(),
            ambientCount = 40,
            ambientSpeedMin = 0.15f,
            ambientSpeedMax = 0.45f,
            ambientWindX = 0.35f
        };
    }

    // Level 4: cave. Dark rock walls, stalactites, glowing crystals and wooden mine platforms.
    static LevelSpec Stage4Spec(Shared shared)
    {
        return new LevelSpec
        {
            scenePath = Stage4Path,
            stageLabel = "STAGE 4",

            groundTileName = "CaveGroundTop",
            fillTileName = "CaveFill",
            platformTileName = "MinePlatform",
            groundTops = PixelArt.CaveGroundTops(),
            fillTiles = PixelArt.CaveFills(),
            platformSprite = PixelArt.CavePlatformSprite(),
            pitBackingSprite = PixelArt.SolidSprite("pit_backing_cave", new Color(0.03f, 0.02f, 0.02f, 1f)),
            depthShadeSprite = PixelArt.CaveDepthShadeSprite(),

            enemyFrames = PixelArt.CaveEnemyFrames(),
            skySprite = PixelArt.CaveSkySprite(),
            mountainSprite = PixelArt.CaveWallSprite(),
            treelineSprite = PixelArt.CaveTreelineSprite(),
            cameraBackground = new Color(0.035f, 0.03f, 0.028f),
            lightTint = new Color(0.78f, 0.80f, 0.86f),

            paintFromX = -40,
            paintToX = 199,
            pits = new[]
            {
                new Vector2Int(18, 20),
                new Vector2Int(42, 44),
                new Vector2Int(66, 68),
                new Vector2Int(92, 94),
                new Vector2Int(118, 120),
                new Vector2Int(144, 146)
            },
            platforms = new[]
            {
                new[] { 6, 10, 3 },
                new[] { 12, 16, 4 },
                new[] { 22, 26, 2 },
                new[] { 30, 34, 3 },
                new[] { 36, 40, 4 },
                new[] { 48, 52, 2 },
                new[] { 54, 58, 3 },
                new[] { 62, 66, 4 },
                new[] { 74, 78, 2 },
                new[] { 80, 84, 3 },
                new[] { 86, 90, 4 },
                new[] { 98, 102, 2 },
                new[] { 104, 108, 3 },
                new[] { 112, 116, 4 },
                new[] { 124, 128, 2 },
                new[] { 130, 134, 3 },
                new[] { 138, 142, 4 },
                new[] { 150, 154, 2 },
                new[] { 156, 160, 3 },
                new[] { 162, 166, 4 },
                new[] { 174, 178, 3 },
                new[] { 180, 184, 2 }
            },
            enemies = new[]
            {
                E(10f, 1.69f, 2f), E(24f, 1.69f, 2f), E(38f, 1.69f, 2f), E(52f, 1.69f, 2f),
                E(64f, 1.69f, 2f), E(76f, 1.69f, 3f), E(100f, 1.69f, 2f), E(110f, 1.69f, 2f),
                E(124f, 1.69f, 2f), E(136f, 1.69f, 2f), E(150f, 1.69f, 2f), E(172f, 1.69f, 2f),
                E(182f, 1.69f, 2f),
                E(8f, 4.69f, 1.5f), E(32f, 4.69f, 1.5f), E(56f, 4.69f, 1.5f), E(82f, 4.69f, 1.5f),
                E(106f, 4.69f, 1.5f), E(132f, 4.69f, 1.5f), E(158f, 4.69f, 1.5f), E(176f, 4.69f, 1.5f),
                E(14f, 5.69f, 1.5f), E(38f, 5.69f, 1.5f), E(64f, 5.69f, 1.5f), E(88f, 5.69f, 1.5f),
                E(114f, 5.69f, 1.5f), E(140f, 5.69f, 1.5f), E(164f, 5.69f, 1.5f),
                E(24f, 3.69f, 1.5f), E(50f, 3.69f, 1.5f), E(76f, 3.69f, 1.5f), E(100f, 3.69f, 1.5f),
                E(126f, 3.69f, 1.5f), E(152f, 3.69f, 1.5f), E(182f, 3.69f, 1.5f)
            },
            turrets = new[]
            {
                new Vector3(46f, 1.69f, 0f),
                new Vector3(96f, 1.69f, 0f)
            },

            playerX = 0f,
            playerY = 2f,
            wallLeftX = -19f,
            wallRightX = 188f,
            camMinX = -20f,
            camMaxX = 180f,
            camMaxY = 5f,

            enemyFireInterval = 2.2f,
            enemyFireRange = 12f,
            enemyHealth = 4,

            goalSprite = shared.goalFlagSprite,
            goalPosition = new Vector3(185f, 2f, 0f),
            nextScene = "Stage05",
            stageClearLabel = false,

            decoSmall = PixelArt.CaveSmallSprites(),
            decoBush = PixelArt.CaveCrystalSprites(),
            decoRock = PixelArt.CaveRockSprite(),
            decoPine = PixelArt.CavePillarSprite(),
            decoSeed = 5211,
            decoFromX = -38f,
            decoToX = 194f,

            ambientParticles = true,
            ambientSprite = PixelArt.DustSprite(),
            ambientCount = 30,
            ambientSpeedMin = 0.15f,
            ambientSpeedMax = 0.4f,
            ambientWindX = 0.05f,
            ambientTint = new Color(0.72f, 0.88f, 1f)
        };
    }

    // Level 5: factory. Steel plates, girders, industrial skyline, crates, barrels and pipes.
    static LevelSpec Stage5Spec(Shared shared)
    {
        return new LevelSpec
        {
            scenePath = Stage5Path,
            stageLabel = "STAGE 5",

            groundTileName = "FactoryGroundTop",
            fillTileName = "FactoryFill",
            platformTileName = "FactoryPlatform",
            groundTops = PixelArt.FactoryGroundTops(),
            fillTiles = PixelArt.FactoryFills(),
            platformSprite = PixelArt.FactoryPlatformSprite(),
            pitBackingSprite = PixelArt.SolidSprite("pit_backing_factory", new Color(0.03f, 0.04f, 0.05f, 1f)),
            depthShadeSprite = PixelArt.FactoryDepthShadeSprite(),

            enemyFrames = PixelArt.FactoryEnemyFrames(),
            skySprite = PixelArt.FactorySkySprite(),
            mountainSprite = PixelArt.FactoryBackdropSprite(),
            treelineSprite = PixelArt.FactoryTreelineSprite(),
            cameraBackground = new Color(0.04f, 0.05f, 0.065f),
            lightTint = new Color(0.96f, 0.98f, 1f),

            paintFromX = -40,
            paintToX = 199,
            pits = new[]
            {
                new Vector2Int(16, 18),
                new Vector2Int(38, 40),
                new Vector2Int(60, 62),
                new Vector2Int(82, 84),
                new Vector2Int(104, 106),
                new Vector2Int(126, 128),
                new Vector2Int(150, 152),
                new Vector2Int(174, 176)
            },
            platforms = new[]
            {
                new[] { 5, 9, 3 },
                new[] { 11, 15, 4 },
                new[] { 22, 26, 2 },
                new[] { 28, 32, 3 },
                new[] { 34, 38, 4 },
                new[] { 46, 50, 2 },
                new[] { 52, 56, 3 },
                new[] { 56, 60, 4 },
                new[] { 68, 72, 2 },
                new[] { 74, 78, 3 },
                new[] { 88, 92, 2 },
                new[] { 94, 98, 3 },
                new[] { 100, 104, 4 },
                new[] { 112, 116, 2 },
                new[] { 118, 122, 3 },
                new[] { 134, 138, 2 },
                new[] { 140, 144, 3 },
                new[] { 146, 150, 4 },
                new[] { 158, 162, 2 },
                new[] { 164, 168, 3 },
                new[] { 180, 184, 3 }
            },
            enemies = new[]
            {
                E(12f, 1.69f, 2f), E(22f, 1.69f, 2f), E(30f, 1.69f, 2f), E(42f, 1.69f, 2f),
                E(50f, 1.69f, 2f), E(58f, 1.69f, 2f), E(78f, 1.69f, 2f), E(88f, 1.69f, 2f),
                E(108f, 1.69f, 2f), E(128f, 1.69f, 2f), E(138f, 1.69f, 2f), E(158f, 1.69f, 2f),
                E(168f, 1.69f, 2f), E(184f, 1.69f, 2f),
                E(7f, 4.69f, 1.5f), E(30f, 4.69f, 1.5f), E(54f, 4.69f, 1.5f), E(76f, 4.69f, 1.5f),
                E(96f, 4.69f, 1.5f), E(120f, 4.69f, 1.5f), E(142f, 4.69f, 1.5f), E(166f, 4.69f, 1.5f),
                E(182f, 4.69f, 1.5f),
                E(13f, 5.69f, 1.5f), E(36f, 5.69f, 1.5f), E(58f, 5.69f, 1.5f), E(102f, 5.69f, 1.5f),
                E(148f, 5.69f, 1.5f),
                E(24f, 3.69f, 1.5f), E(48f, 3.69f, 1.5f), E(70f, 3.69f, 1.5f), E(90f, 3.69f, 1.5f),
                E(114f, 3.69f, 1.5f), E(136f, 3.69f, 1.5f), E(160f, 3.69f, 1.5f)
            },
            turrets = new[]
            {
                new Vector3(66f, 1.69f, 0f),
                new Vector3(132f, 1.69f, 0f)
            },

            playerX = 0f,
            playerY = 2f,
            wallLeftX = -19f,
            wallRightX = 188f,
            camMinX = -20f,
            camMaxX = 180f,
            camMaxY = 5f,

            enemyFireInterval = 2.1f,
            enemyFireRange = 12f,
            enemyHealth = 4,

            goalSprite = shared.goalFlagSprite,
            goalPosition = new Vector3(185f, 2f, 0f),
            nextScene = "",
            stageClearLabel = true,
            helicopterBoss = true,

            decoSmall = PixelArt.FactoryPlateSprites(),
            decoBush = PixelArt.FactoryBarrelSprites(),
            decoRock = PixelArt.FactoryCrateSprites()[0],
            decoPine = PixelArt.FactoryPipeSprite(),
            decoSeed = 6211,
            decoFromX = -38f,
            decoToX = 194f,

            ambientParticles = true,
            ambientSprite = PixelArt.DustSprite(),
            ambientCount = 26,
            ambientSpeedMin = 0.2f,
            ambientSpeedMax = 0.5f,
            ambientWindX = 0.1f,
            ambientTint = new Color(1f, 0.86f, 0.62f)
        };
    }

    static Vector3 E(float x, float y, float patrol)
    {
        return new Vector3(x, y, patrol);
    }

    static void BuildLevel(LevelSpec spec, Shared shared)
    {
        Tile[] groundTiles = new Tile[spec.groundTops.Length];
        for (int i = 0; i < groundTiles.Length; i++) groundTiles[i] = CreateTile(spec.groundTops[i], spec.groundTileName + i);
        Tile[] fillTiles = new Tile[spec.fillTiles.Length];
        for (int i = 0; i < fillTiles.Length; i++) fillTiles[i] = CreateTile(spec.fillTiles[i], spec.fillTileName + i);
        Tile platformTile = CreateTile(spec.platformSprite, spec.platformTileName);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera: orthographic, pixel perfect (16 PPU, 384x216 reference), follows the player.
        Camera cam = UnityEngine.Object.FindObjectOfType<Camera>();
        if (cam == null)
        {
            GameObject camGo = new GameObject("Main Camera", typeof(Camera));
            camGo.tag = "MainCamera";
            cam = camGo.GetComponent<Camera>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 6.75f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = spec.cameraBackground;
        // The camera must sit in front of the z=0 world. A camera created at z=0 is clipped by its near plane.
        cam.transform.position = new Vector3(0f, 2f, -10f);
        cam.transform.rotation = Quaternion.identity;
        PixelPerfectCamera ppc = cam.gameObject.AddComponent<PixelPerfectCamera>();
        ppc.assetsPPU = 16;
        ppc.refResolutionX = 384;
        ppc.refResolutionY = 216;
        ppc.cropFrameX = true;

        // URP 2D: lit sprites render invisible without a 2D light (the 2D template ships with a Global Light 2D).
        GameObject lightGo = new GameObject("Global Light 2D");
        Light2D globalLight = lightGo.AddComponent<Light2D>();
        globalLight.lightType = Light2D.LightType.Global;
        globalLight.intensity = 1f;
        globalLight.color = spec.lightTint;

        CreateBackground(cam, shared, spec);

        // Level: Grid > Ground tilemap.
        GameObject gridGo = new GameObject("Grid");
        gridGo.AddComponent<Grid>();
        GameObject groundGo = new GameObject("Ground");
        groundGo.transform.SetParent(gridGo.transform, false);
        groundGo.tag = "Ground";
        Tilemap tilemap = groundGo.AddComponent<Tilemap>();
        TilemapRenderer tilemapRenderer = groundGo.AddComponent<TilemapRenderer>();
        tilemapRenderer.sortingOrder = 0;
        Rigidbody2D groundBody = groundGo.AddComponent<Rigidbody2D>();
        groundBody.bodyType = RigidbodyType2D.Static;
        // Plain tilemap colliders: the composite path did not produce working colliders on the phone build.
        groundGo.AddComponent<TilemapCollider2D>();

        for (int x = spec.paintFromX; x <= spec.paintToX; x++)
        {
            if (IsPit(spec, x)) continue;
            int variant = (x * 92821 + 7) & 0x7fffffff;
            tilemap.SetTile(new Vector3Int(x, 0, 0), groundTiles[variant % groundTiles.Length]);
            // Fill well below the camera's bottom edge so no sky shows underneath the ground.
            for (int y = -1; y >= -5; y--)
            {
                int hash = variant + (y + 8) * 977;
                tilemap.SetTile(new Vector3Int(x, y, 0), fillTiles[hash % fillTiles.Length]);
            }
        }
        foreach (int[] row in spec.platforms) PaintRow(tilemap, platformTile, row[0], row[1], row[2]);

        CreateDecorations(spec);
        CreateDepthShade(spec);
        CreatePitBacking(spec);

        // Player: run, jump, gun with muzzle and ground check.
        GameObject playerGo = new GameObject("Player");
        playerGo.transform.position = new Vector3(spec.playerX, spec.playerY, 0f);
        SpriteRenderer playerRenderer = playerGo.AddComponent<SpriteRenderer>();
        playerRenderer.sprite = shared.playerFrames[0];
        playerRenderer.sortingOrder = 10;
        Rigidbody2D playerBody = playerGo.AddComponent<Rigidbody2D>();
        playerBody.interpolation = RigidbodyInterpolation2D.Interpolate;
        playerBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        BoxCollider2D playerCollider = playerGo.AddComponent<BoxCollider2D>();
        playerCollider.size = new Vector2(0.8f, 1.4f);
        PlayerController controller = playerGo.AddComponent<PlayerController>();
        controller.jumpSpeed = 14f;
        controller.maxHealth = 5;
        controller.invulnerableTime = 1.2f;
        CharacterAnimator playerAnimator = playerGo.AddComponent<CharacterAnimator>();
        playerAnimator.frames = shared.playerFrames;
        playerAnimator.fps = 10f;
        // Frames 0..4 are the run cycle; 5 is rising and 6 is falling.
        playerAnimator.walkFrameCount = 5;
        playerAnimator.airborneFrame = 5;
        playerAnimator.fallFrame = 6;
        controller.landDust = shared.landDustPrefab;

        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(playerGo.transform, false);
        groundCheck.transform.localPosition = new Vector3(0f, -0.75f, 0f);
        controller.groundCheck = groundCheck.transform;

        GameObject muzzle = new GameObject("Muzzle");
        muzzle.transform.SetParent(playerGo.transform, false);
        // Matches the gun tip in the 16x24 sprite (see PixelArt.PlayerUpper).
        muzzle.transform.localPosition = new Vector3(0.42f, -0.08f, 0f);

        // Muzzle flash lives at the muzzle tip (the muzzle itself mirrors when the player turns).
        GameObject flashGo = new GameObject("MuzzleFlash");
        flashGo.transform.SetParent(muzzle.transform, false);
        flashGo.transform.localPosition = Vector3.zero;
        SpriteRenderer flashRenderer = flashGo.AddComponent<SpriteRenderer>();
        flashRenderer.sprite = shared.muzzleFlashSprite;
        flashRenderer.sortingOrder = 12;
        flashRenderer.enabled = false;
        MuzzleFlash flash = flashGo.AddComponent<MuzzleFlash>();
        flash.flash = flashRenderer;

        Gun gun = playerGo.AddComponent<Gun>();
        gun.weapon = shared.weapon;
        gun.bulletPrefab = shared.bulletPrefab;
        gun.muzzle = muzzle.transform;
        gun.muzzleFlash = flash;
        controller.gun = gun;
        controller.muzzle = muzzle.transform;

        for (int i = 0; i < spec.enemies.Length; i++)
        {
            Vector3 spawn = spec.enemies[i];
            bool shielded = spec.shieldSlots != null && Array.IndexOf(spec.shieldSlots, i) >= 0;
            CreateEnemy(spec.enemyFrames, new Vector3(spawn.x, spawn.y, 0f), spawn.z,
                shared.enemyBulletPrefab, shared.enemyBarSprite, shared.deathBurstPrefab,
                spec.enemyFireInterval, spec.enemyFireRange, spec.enemyHealth, shielded, shared.shieldSprite,
                shared.shieldBreakBurstPrefab);
        }

        if (spec.flyers != null)
        {
            foreach (Vector3 flyer in spec.flyers) CreateFlyingEnemy(shared, flyer);
        }

        if (spec.turrets != null)
        {
            foreach (Vector3 turret in spec.turrets)
                CreateTurret(shared, turret, spec.enemyFireInterval + 0.3f);
        }

        CameraFollow2D follow = cam.gameObject.AddComponent<CameraFollow2D>();
        follow.target = playerGo.transform;
        follow.minX = spec.camMinX;
        follow.maxX = spec.camMaxX;
        follow.maxY = spec.camMaxY;

        // Invisible walls keep the player inside the painted level.
        CreateInvisibleWall(spec.wallLeftX, 8f);
        CreateInvisibleWall(spec.wallRightX, 8f);

        GameObject safeGo = SetupTouchUI(shared, cam, controller, shared.playerFrames[0], spec.stageLabel, playerGo.transform);
        GameObject goalObject = CreateGoal(spec, safeGo.transform, shared);

        if (spec.boss)
        {
            // Boss arena: seal the entrance, gate the goal, and show the boss bar on wake-up.
            GameObject gate = CreateInvisibleWall(182.5f, 8f);
            GameObject arenaWall = CreateInvisibleWall(160f, 8f);
            arenaWall.SetActive(false);
            if (goalObject != null) goalObject.SetActive(false);

            Image bossFill;
            GameObject bossBar = BuildBossBar(shared, safeGo.transform, out bossFill);
            CreateBoss(shared, goalObject, gate, arenaWall, bossBar, bossFill);
        }

        if (spec.helicopterBoss)
        {
            // Final-stage sky arena: the gunship patrols above and unlocks the goal when shot down.
            GameObject gate = CreateInvisibleWall(182.5f, 8f);
            GameObject arenaWall = CreateInvisibleWall(160f, 8f);
            arenaWall.SetActive(false);
            if (goalObject != null) goalObject.SetActive(false);

            Image bossFill;
            GameObject bossBar = BuildBossBar(shared, safeGo.transform, out bossFill, "钢铁旋翼");
            CreateHelicopterBoss(shared, goalObject, gate, arenaWall, bossBar, bossFill);
        }

        if (spec.ambientParticles && spec.ambientSprite != null)
        {
            GameObject ambientGo = new GameObject("AmbientParticles");
            Snowfall snow = ambientGo.AddComponent<Snowfall>();
            snow.flakeSprite = spec.ambientSprite;
            snow.count = spec.ambientCount;
            snow.speedMin = spec.ambientSpeedMin;
            snow.speedMax = spec.ambientSpeedMax;
            snow.windX = spec.ambientWindX;
            snow.tint = spec.ambientTint;
        }

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        new GameObject("GameSetup", typeof(FrameRateSetup), typeof(PhysicsSetup));

        int missing = 0;
        foreach (GameObject root in scene.GetRootGameObjects()) missing += InspectGameObject(root, spec.scenePath);
        if (missing > 0) throw new Exception("Missing scripts in " + spec.scenePath + ": " + missing);

        EditorSceneManager.SaveScene(scene, spec.scenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("[PrototypeBuilder] built " + spec.scenePath);
    }

    static void BuildApk(bool development, string relativePath)
    {
        // Stale MonoScript imports would bake scenes with unbound components into the player.
        EnsureScriptClasses();

        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

        string outputPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", relativePath));
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { MainMenuPath, Stage1Path, Stage2Path, Stage3Path, Stage4Path, Stage5Path },
            locationPathName = outputPath,
            target = BuildTarget.Android,
            options = development
                ? BuildOptions.Development | BuildOptions.AllowDebugging
                : BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        Debug.Log("[PrototypeBuilder] APK development=" + development + " result=" + summary.result
            + " size=" + summary.totalSize + " output=" + outputPath);
        if (summary.result != BuildResult.Succeeded)
        {
            throw new Exception("APK build failed: " + summary.result);
        }
    }

    // Touch UI: Screen Space Overlay canvas, safe-area panel, joystick, two buttons, stage label, FPS label.
    static GameObject SetupTouchUI(Shared shared, Camera cam, PlayerController controller, Sprite portrait,
        string stageLabel, Transform player)
    {
        GameObject canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        Font font = shared.font;

        GameObject safeGo = new GameObject("SafeArea", typeof(RectTransform), typeof(SafeAreaFitter));
        safeGo.transform.SetParent(canvasGo.transform, false);
        StretchFull((RectTransform)safeGo.transform);

        GameObject fpsGo = new GameObject("FPS", typeof(RectTransform), typeof(Text), typeof(FpsCounter));
        fpsGo.transform.SetParent(safeGo.transform, false);
        RectTransform fpsRect = (RectTransform)fpsGo.transform;
        fpsRect.anchorMin = new Vector2(0f, 1f);
        fpsRect.anchorMax = new Vector2(0f, 1f);
        fpsRect.pivot = new Vector2(0f, 1f);
        fpsRect.anchoredPosition = new Vector2(24f, -24f);
        fpsRect.sizeDelta = new Vector2(900f, 260f);
        Text fpsText = fpsGo.GetComponent<Text>();
        fpsText.font = font;
        fpsText.fontSize = 30;
        fpsText.color = Color.yellow;
        fpsText.raycastTarget = false;
        FpsCounter fpsCounter = fpsGo.GetComponent<FpsCounter>();
        fpsCounter.worldCamera = cam;
        fpsCounter.player = player;
        fpsCounter.showDebugInfo = false;

        // Stage label, top centre.
        GameObject stageGo = new GameObject("StageLabel", typeof(RectTransform), typeof(Text), typeof(Shadow));
        stageGo.transform.SetParent(safeGo.transform, false);
        RectTransform stageRect = (RectTransform)stageGo.transform;
        stageRect.anchorMin = new Vector2(0.5f, 1f);
        stageRect.anchorMax = new Vector2(0.5f, 1f);
        stageRect.pivot = new Vector2(0.5f, 1f);
        stageRect.anchoredPosition = new Vector2(0f, -24f);
        stageRect.sizeDelta = new Vector2(600f, 60f);
        Text stageText = stageGo.GetComponent<Text>();
        stageText.font = font;
        stageText.text = stageLabel;
        stageText.fontSize = 34;
        stageText.alignment = TextAnchor.MiddleCenter;
        stageText.color = new Color(1f, 1f, 1f, 0.9f);
        stageText.raycastTarget = false;
        Shadow stageShadow = stageGo.GetComponent<Shadow>();
        stageShadow.effectColor = new Color(0f, 0f, 0f, 0.65f);
        stageShadow.effectDistance = new Vector2(2f, -2f);

        // Player health bar, top-left under the FPS readout: portrait plus a red fill that shrinks left to right.
        GameObject healthGo = new GameObject("HealthBar", typeof(RectTransform), typeof(PlayerHealthBar));
        healthGo.transform.SetParent(safeGo.transform, false);
        RectTransform healthRect = (RectTransform)healthGo.transform;
        healthRect.anchorMin = new Vector2(0f, 1f);
        healthRect.anchorMax = new Vector2(0f, 1f);
        healthRect.pivot = new Vector2(0f, 1f);
        healthRect.anchoredPosition = new Vector2(24f, -86f);
        healthRect.sizeDelta = new Vector2(430f, 44f);

        GameObject portraitGo = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
        portraitGo.transform.SetParent(healthGo.transform, false);
        RectTransform portraitRect = (RectTransform)portraitGo.transform;
        portraitRect.anchorMin = Vector2.zero;
        portraitRect.anchorMax = Vector2.zero;
        portraitRect.pivot = Vector2.zero;
        portraitRect.anchoredPosition = Vector2.zero;
        portraitRect.sizeDelta = new Vector2(36f, 44f);
        Image portraitImage = portraitGo.GetComponent<Image>();
        portraitImage.sprite = portrait;
        portraitImage.preserveAspect = true;
        portraitImage.raycastTarget = false;

        GameObject barBgGo = new GameObject("BarBackground", typeof(RectTransform), typeof(Image));
        barBgGo.transform.SetParent(healthGo.transform, false);
        RectTransform barBgRect = (RectTransform)barBgGo.transform;
        barBgRect.anchorMin = new Vector2(0f, 0f);
        barBgRect.anchorMax = new Vector2(0f, 1f);
        barBgRect.pivot = new Vector2(0f, 0.5f);
        barBgRect.anchoredPosition = new Vector2(44f, 0f);
        barBgRect.sizeDelta = new Vector2(248f, -14f);
        Image barBgImage = barBgGo.GetComponent<Image>();
        barBgImage.sprite = shared.uiButton;
        barBgImage.color = new Color(0.05f, 0.04f, 0.08f, 0.6f);
        barBgImage.raycastTarget = false;

        GameObject healthFillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        healthFillGo.transform.SetParent(barBgGo.transform, false);
        RectTransform healthFillRect = (RectTransform)healthFillGo.transform;
        healthFillRect.anchorMin = Vector2.zero;
        healthFillRect.anchorMax = Vector2.one;
        healthFillRect.offsetMin = new Vector2(5f, 5f);
        healthFillRect.offsetMax = new Vector2(-5f, -5f);
        Image healthFillImage = healthFillGo.GetComponent<Image>();
        healthFillImage.sprite = shared.uiButton;
        healthFillImage.color = new Color(0.92f, 0.28f, 0.20f, 1f);
        healthFillImage.type = Image.Type.Filled;
        healthFillImage.fillMethod = Image.FillMethod.Horizontal;
        healthFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        healthFillImage.fillAmount = 1f;
        healthFillImage.raycastTarget = false;

        // Life count after the bar: one full bar equals one life.
        GameObject livesGo = new GameObject("LivesLabel", typeof(RectTransform), typeof(Text), typeof(Shadow));
        livesGo.transform.SetParent(healthGo.transform, false);
        RectTransform livesRect = (RectTransform)livesGo.transform;
        livesRect.anchorMin = new Vector2(0f, 0.5f);
        livesRect.anchorMax = new Vector2(0f, 0.5f);
        livesRect.pivot = new Vector2(0f, 0.5f);
        livesRect.anchoredPosition = new Vector2(304f, 0f);
        livesRect.sizeDelta = new Vector2(120f, 44f);
        Text livesText = livesGo.GetComponent<Text>();
        livesText.font = font;
        livesText.text = "×3";
        livesText.fontSize = 28;
        livesText.fontStyle = FontStyle.Bold;
        livesText.alignment = TextAnchor.MiddleLeft;
        livesText.color = new Color(1f, 0.9f, 0.55f);
        livesText.raycastTarget = false;
        Shadow livesShadow = livesGo.GetComponent<Shadow>();
        livesShadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
        livesShadow.effectDistance = new Vector2(2f, -2f);

        PlayerHealthBar healthBar = healthGo.GetComponent<PlayerHealthBar>();
        healthBar.player = controller;
        healthBar.fill = healthFillImage;
        healthBar.livesLabel = livesText;

        // Run score, top-left under the health bar.
        GameObject scoreGo = new GameObject("Score", typeof(RectTransform), typeof(Text), typeof(ScoreUI), typeof(Shadow));
        scoreGo.transform.SetParent(safeGo.transform, false);
        RectTransform scoreRect = (RectTransform)scoreGo.transform;
        scoreRect.anchorMin = new Vector2(0f, 1f);
        scoreRect.anchorMax = new Vector2(0f, 1f);
        scoreRect.pivot = new Vector2(0f, 1f);
        scoreRect.anchoredPosition = new Vector2(24f, -142f);
        scoreRect.sizeDelta = new Vector2(620f, 52f);
        Text scoreText = scoreGo.GetComponent<Text>();
        scoreText.font = font;
        scoreText.text = "SCORE  000000";
        scoreText.fontSize = 34;
        scoreText.fontStyle = FontStyle.Bold;
        scoreText.alignment = TextAnchor.MiddleLeft;
        scoreText.color = new Color(1f, 0.84f, 0.30f);
        scoreText.raycastTarget = false;
        Shadow scoreShadow = scoreGo.GetComponent<Shadow>();
        scoreShadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
        scoreShadow.effectDistance = new Vector2(2f, -2f);
        ScoreUI scoreUi = scoreGo.GetComponent<ScoreUI>();
        scoreUi.label = scoreText;

        GameObject stickGo = new GameObject("Stick", typeof(RectTransform), typeof(Image), typeof(OnScreenStick), typeof(DpSize));
        stickGo.transform.SetParent(safeGo.transform, false);
        RectTransform stickRect = (RectTransform)stickGo.transform;
        stickRect.anchorMin = new Vector2(0f, 0f);
        stickRect.anchorMax = new Vector2(0f, 0f);
        stickRect.pivot = new Vector2(0.5f, 0.5f);
        stickRect.anchoredPosition = Vector2.zero;
        Image stickImage = stickGo.GetComponent<Image>();
        stickImage.sprite = shared.joystickBase;
        stickImage.color = Color.white;
        DpSize stickSize = stickGo.GetComponent<DpSize>();
        stickSize.canvas = canvas;
        stickSize.widthDp = 150f;
        stickSize.heightDp = 150f;
        stickSize.offsetDp = new Vector2(99f, 99f);

        GameObject knobGo = new GameObject("Knob", typeof(RectTransform), typeof(Image), typeof(DpSize));
        knobGo.transform.SetParent(stickGo.transform, false);
        RectTransform knobRect = (RectTransform)knobGo.transform;
        knobRect.anchorMin = new Vector2(0.5f, 0.5f);
        knobRect.anchorMax = new Vector2(0.5f, 0.5f);
        knobRect.pivot = new Vector2(0.5f, 0.5f);
        knobRect.anchoredPosition = Vector2.zero;

        Image knobImage = knobGo.GetComponent<Image>();
        knobImage.sprite = shared.joystickKnob;
        knobImage.color = Color.white;
        knobImage.raycastTarget = false;
        DpSize knobSize = knobGo.GetComponent<DpSize>();
        knobSize.canvas = canvas;
        knobSize.widthDp = 60f;
        knobSize.heightDp = 60f;
        stickGo.GetComponent<OnScreenStick>().knob = knobRect;

        // Action buttons, bottom-right, 92 dp each with 10 dp gap (offsets are measured from the bottom-right anchor).
        CreateButton(safeGo.transform, canvas, font, shared.jumpButtonRound, shared.uiArrow, "JumpButton", OnScreenButtonType.Jump, "JUMP",
            Color.white, Color.clear,
            new Vector2(-68f, 68f), 92f, 36f, 30f, 12f, false);
        CreateButton(safeGo.transform, canvas, font, shared.fireButtonRound, shared.uiBulletIcon, "FireButton", OnScreenButtonType.Fire, "FIRE",
            Color.white, Color.clear,
            new Vector2(-170f, 68f), 92f, 46f, 19f, 14f, false);

        // Pause button, top-right (replaces the old AUTO toggle).
        GameObject pauseGo = new GameObject("PauseButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(DpSize));
        pauseGo.transform.SetParent(safeGo.transform, false);
        RectTransform pauseRect = (RectTransform)pauseGo.transform;
        pauseRect.anchorMin = new Vector2(1f, 1f);
        pauseRect.anchorMax = new Vector2(1f, 1f);
        pauseRect.pivot = new Vector2(0.5f, 0.5f);
        pauseRect.anchoredPosition = Vector2.zero;
        Image pauseImage = pauseGo.GetComponent<Image>();
        pauseImage.sprite = shared.menuButtonPauseSquare;
        pauseImage.color = Color.white;
        Button pauseButton = pauseGo.GetComponent<Button>();
        pauseButton.targetGraphic = pauseImage;
        DpSize pauseSize = pauseGo.GetComponent<DpSize>();
        pauseSize.canvas = canvas;
        pauseSize.widthDp = 96f;
        pauseSize.heightDp = 96f;
        pauseSize.offsetDp = new Vector2(-72f, -64f);

        GameObject pauseLabelGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
        pauseLabelGo.transform.SetParent(pauseGo.transform, false);
        StretchFull((RectTransform)pauseLabelGo.transform);
        Text pauseText = pauseLabelGo.GetComponent<Text>();
        pauseText.font = shared.cjkFont;
        pauseText.text = "暂停";
        pauseText.fontSize = 32;
        pauseText.fontStyle = FontStyle.Bold;
        pauseText.alignment = TextAnchor.MiddleCenter;
        pauseText.color = Color.white;
        pauseText.raycastTarget = false;
        Outline pauseOutline = pauseLabelGo.AddComponent<Outline>();
        pauseOutline.effectColor = new Color(0f, 0f, 0f, 0.85f);
        pauseOutline.effectDistance = new Vector2(2f, -2f);

        // Full-screen pause overlay, hidden until the pause button is tapped.
        Button resumeButton;
        Button homeButton;
        // Parent the dialog to the Canvas (not the safe-area panel) so it is centred on screen.
        GameObject pausePanel = BuildPausePanel(canvasGo.transform, shared, out resumeButton, out homeButton);

        GameObject pauseUiGo = new GameObject("PauseUI", typeof(PauseMenuUI));
        pauseUiGo.transform.SetParent(safeGo.transform, false);
        PauseMenuUI pauseUi = pauseUiGo.GetComponent<PauseMenuUI>();
        pauseUi.pauseButton = pauseButton;
        pauseUi.panel = pausePanel;
        pauseUi.resumeButton = resumeButton;
        pauseUi.homeButton = homeButton;

        // Death screen, hidden until the last life is spent.
        GameObject deathPanel = BuildDeathPanel(canvasGo.transform, shared);
        controller.deathScreen = deathPanel.GetComponent<DeathScreenUI>();

        return safeGo;
    }

    static GameObject CreateGoal(LevelSpec spec, Transform uiParent, Shared shared)
    {
        if (spec.goalSprite == null) return null;

        GameObject go = new GameObject("Goal");
        go.transform.position = spec.goalPosition;
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = spec.goalSprite;
        renderer.sortingOrder = 5;

        BoxCollider2D trigger = go.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(1.4f, 3f);

        LevelGoal goal = go.AddComponent<LevelGoal>();
        goal.nextScene = spec.nextScene;
        if (string.IsNullOrEmpty(spec.nextScene) && spec.stageClearLabel)
        {
            Transform canvas = uiParent.parent != null ? uiParent.parent : uiParent;
            goal.clearMessage = CreateSettlementPanel(canvas, shared);
        }

        return go;
    }

    // Final-stage settlement: dim the run, show the accumulated score, and offer replay/home.
    static GameObject CreateSettlementPanel(Transform parent, Shared shared)
    {
        GameObject panel = new GameObject("Settlement", typeof(RectTransform), typeof(Image), typeof(SettlementUI));
        panel.transform.SetParent(parent, false);
        StretchFull((RectTransform)panel.transform);
        Image dim = panel.GetComponent<Image>();
        dim.color = new Color(0.02f, 0.03f, 0.05f, 0.82f);
        dim.raycastTarget = true;

        GameObject card = new GameObject("Card", typeof(RectTransform), typeof(Image));
        card.transform.SetParent(panel.transform, false);
        RectTransform cardRect = (RectTransform)card.transform;
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);
        cardRect.anchoredPosition = Vector2.zero;
        cardRect.sizeDelta = new Vector2(760f, 560f);
        Image cardImage = card.GetComponent<Image>();
        cardImage.sprite = shared.menuPanel;
        cardImage.color = Color.white;
        cardImage.raycastTarget = false;

        CreateMenuText(card.transform, shared.font, "RUN COMPLETE", 52,
            new Color(1f, 0.88f, 0.55f), new Vector2(0f, 185f), new Vector2(650f, 80f), true);
        CreateMenuText(card.transform, shared.cjkFont, "累计得分", 28,
            new Color(1f, 0.95f, 0.82f, 0.9f), new Vector2(0f, 105f), new Vector2(500f, 40f));
        Text scoreText = CreateMenuText(card.transform, shared.font, "000000", 64,
            new Color(1f, 0.84f, 0.30f), new Vector2(0f, 38f), new Vector2(600f, 80f), true);

        Button replayButton = CreateMenuButton(card.transform, shared.cjkFont, shared.menuButtonGreen, "再玩一次",
            new Vector2(0f, -80f), new Vector2(420f, 100f), Color.white);
        Button homeButton = CreateMenuButton(card.transform, shared.cjkFont, shared.menuButtonOrange, "返回主页",
            new Vector2(0f, -200f), new Vector2(420f, 100f), Color.white);

        SettlementUI settlement = panel.GetComponent<SettlementUI>();
        settlement.scoreText = scoreText;
        settlement.replayButton = replayButton;
        settlement.homeButton = homeButton;

        panel.SetActive(false);
        return panel;
    }

    // Hidden overlay shown by the final stage's goal.
    static GameObject CreateClearLabel(Transform parent, Font font)
    {
        GameObject go = new GameObject("ClearMessage", typeof(RectTransform), typeof(Text), typeof(Shadow));
        go.transform.SetParent(parent, false);
        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(1400f, 220f);

        Text text = go.GetComponent<Text>();
        text.font = font;
        text.text = "STAGE CLEAR";
        text.fontSize = 96;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = new Color(1f, 0.9f, 0.4f);
        text.raycastTarget = false;

        Shadow shadow = go.GetComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
        shadow.effectDistance = new Vector2(4f, -4f);

        go.SetActive(false);
        return go;
    }

    static readonly string[] ComponentScripts =
    {
        "Assets/Scripts/Core/CameraFollow2D.cs",
        "Assets/Scripts/Core/FpsCounter.cs",
        "Assets/Scripts/Core/FrameRateSetup.cs",
        "Assets/Scripts/Core/LevelGoal.cs",
        "Assets/Scripts/Core/PhysicsSetup.cs",
        "Assets/Scripts/Combat/Boss.cs",
        "Assets/Scripts/Combat/Bullet.cs",
        "Assets/Scripts/Combat/Enemy.cs",
        "Assets/Scripts/Combat/EnemyBullet.cs",
        "Assets/Scripts/Combat/FlyingEnemy.cs",
        "Assets/Scripts/Combat/Gun.cs",
        "Assets/Scripts/Combat/HelicopterBoss.cs",
        "Assets/Scripts/Combat/MuzzleFlash.cs",
        "Assets/Scripts/Combat/SpriteAnimator.cs",
        "Assets/Scripts/Combat/SpriteBurst.cs",
        "Assets/Scripts/Combat/Turret.cs",
        "Assets/Scripts/Player/CharacterAnimator.cs",
        "Assets/Scripts/Player/PlayerController.cs",
        "Assets/Scripts/UI/DeathScreenUI.cs",
        "Assets/Scripts/UI/DpSize.cs",
        "Assets/Scripts/UI/LevelSelectUI.cs",
        "Assets/Scripts/UI/MainMenuUI.cs",
        "Assets/Scripts/UI/OnScreenAutoFireToggle.cs",
        "Assets/Scripts/UI/OnScreenButton.cs",
        "Assets/Scripts/UI/OnScreenStick.cs",
        "Assets/Scripts/UI/PauseMenuUI.cs",
        "Assets/Scripts/UI/PlayerHealthBar.cs",
        "Assets/Scripts/UI/ScoreUI.cs",
        "Assets/Scripts/UI/SettlementUI.cs",
        "Assets/Scripts/UI/SafeAreaFitter.cs",
        "Assets/Scripts/World/ParallaxLayer.cs",
        "Assets/Scripts/World/Snowfall.cs"
    };

    // Unity can keep a stale MonoScript import whose GetClass() is null even though the type is in
    // the assembly. AddComponent then serialises an unbound component, which breaks the scene in
    // the player. Force-reimport any script in that state before building scenes or the APK.
    static void EnsureScriptClasses()
    {
        foreach (string path in ComponentScripts)
        {
            MonoScript script = AssetDatabase.LoadAssetAtPath<MonoScript>(path);
            if (script == null || script.GetClass() != null) continue;

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            script = AssetDatabase.LoadAssetAtPath<MonoScript>(path);
            if (script == null || script.GetClass() == null)
            {
                throw new Exception("MonoScript class did not resolve after reimport: " + path);
            }
            Debug.Log("[PrototypeBuilder] reimported stale script: " + path);
        }
    }

    // 2x pixel-density ground decorations: imported at 32 PPU so the world size matches the
    // original 16 PPU art while keeping the finer pixel detail.
    static Sprite LoadDecorSprite(string path)
    {
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer == null) throw new Exception("Decor sprite missing at " + path);

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 32f;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;

        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Center;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null) throw new Exception("Decor sprite failed to import: " + path);
        return sprite;
    }

    static Sprite[] LoadGroundDecorSet(string kind)
    {
        const string dir = "Assets/Art/GroundDecor";
        switch (kind)
        {
            case "weed":
                return new[]
                {
                    LoadDecorSprite(dir + "/weed_a_hd.png"),
                    LoadDecorSprite(dir + "/weed_b_hd.png"),
                    LoadDecorSprite(dir + "/weed_c_hd.png")
                };
            case "bush":
                return new[]
                {
                    LoadDecorSprite(dir + "/bush_a_hd.png"),
                    LoadDecorSprite(dir + "/bush_b_hd.png"),
                    LoadDecorSprite(dir + "/bush_c_hd.png")
                };
            default:
                return new[]
                {
                    LoadDecorSprite(dir + "/stone_a_hd.png"),
                    LoadDecorSprite(dir + "/stone_b_hd.png"),
                    LoadDecorSprite(dir + "/stone_c_hd.png")
                };
        }
    }

    // UI sprites (menu buttons) live in Assets/Art/UI and use a smooth bilinear import.
    static Sprite LoadUiSprite(string path)
    {
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer == null) throw new Exception("UI sprite missing at " + path);

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100f;
        importer.filterMode = FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;

        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Center;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null) throw new Exception("UI sprite failed to import: " + path);
        return sprite;
    }

    static Font LoadCjkFont()
    {
        const string path = "Assets/Fonts/NotoSansSC.otf";
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        Font font = AssetDatabase.LoadAssetAtPath<Font>(path);
        if (font == null) throw new Exception("CJK font not found at " + path);
        return font;
    }

    static Text CreateMenuText(Transform parent, Font font, string content, int size, Color color,
        Vector2 position, Vector2 sizeDelta, bool shadow = false,
        TextAnchor alignment = TextAnchor.MiddleCenter)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = sizeDelta;

        Text text = go.GetComponent<Text>();
        text.font = font;
        text.text = content;
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;

        if (shadow)
        {
            Shadow sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.75f);
            sh.effectDistance = new Vector2(3f, -3f);
        }

        return text;
    }

    static Button CreateMenuButton(Transform parent, Font font, Sprite buttonSprite, string label,
        Vector2 position, Vector2 sizeDelta, Color background, int fontSize = 44)
    {
        GameObject go = new GameObject(label + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = sizeDelta;

        Image image = go.GetComponent<Image>();
        image.sprite = buttonSprite;
        image.color = background;

        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;

        GameObject labelGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
        labelGo.transform.SetParent(go.transform, false);
        RectTransform labelRect = (RectTransform)labelGo.transform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        Text text = labelGo.GetComponent<Text>();
        text.font = font;
        text.text = label;
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;

        // Dark outline keeps the label readable on the ornate plates.
        Outline outline = labelGo.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
        outline.effectDistance = new Vector2(2f, -2f);

        return button;
    }

    static Button CreateArrowButton(Transform parent, Shared shared, Vector2 position, float rotationZ)
    {
        GameObject go = new GameObject("ArrowButton", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(110f, 110f);

        Image image = go.GetComponent<Image>();
        image.sprite = shared.uiCircle;
        image.color = new Color(1f, 1f, 1f, 0.14f);

        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;

        GameObject iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
        iconGo.transform.SetParent(go.transform, false);
        RectTransform iconRect = (RectTransform)iconGo.transform;
        iconRect.anchorMin = Vector2.zero;
        iconRect.anchorMax = Vector2.one;
        iconRect.offsetMin = new Vector2(34f, 34f);
        iconRect.offsetMax = new Vector2(-34f, -34f);
        iconRect.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
        Image iconImage = iconGo.GetComponent<Image>();
        iconImage.sprite = shared.uiArrow;
        iconImage.color = new Color(1f, 1f, 1f, 0.9f);
        iconImage.raycastTarget = false;

        return button;
    }

    // Pause overlay shared by every stage. Buttons are wired at runtime by PauseMenuUI.
    static GameObject BuildPausePanel(Transform parent, Shared shared, out Button resumeButton, out Button homeButton)
    {
        GameObject panel = new GameObject("PausePanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        StretchFull((RectTransform)panel.transform);
        Image dim = panel.GetComponent<Image>();
        dim.color = new Color(0.02f, 0.03f, 0.05f, 0.78f);

        GameObject card = new GameObject("Card", typeof(RectTransform), typeof(Image));
        card.transform.SetParent(panel.transform, false);
        RectTransform cardRect = (RectTransform)card.transform;
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);
        cardRect.anchoredPosition = Vector2.zero;
        cardRect.sizeDelta = new Vector2(760f, 560f);
        Image cardImage = card.GetComponent<Image>();
        cardImage.sprite = shared.menuPanel;
        cardImage.color = Color.white;

        CreateMenuText(card.transform, shared.cjkFont, "暂停", 56, new Color(1f, 0.95f, 0.82f),
            new Vector2(0f, 189f), new Vector2(600f, 100f), true);

        resumeButton = CreateMenuButton(card.transform, shared.cjkFont, shared.menuButtonGreen, "继续游戏",
            new Vector2(0f, 10f), new Vector2(460f, 115f), Color.white);
        homeButton = CreateMenuButton(card.transform, shared.cjkFont, shared.menuButtonOrange, "返回主页",
            new Vector2(0f, -140f), new Vector2(460f, 115f), Color.white);

        panel.SetActive(false);
        return panel;
    }

    // Death overlay shown when the last life's health bar is emptied.
    static GameObject BuildDeathPanel(Transform parent, Shared shared)
    {
        GameObject panel = new GameObject("DeathPanel", typeof(RectTransform), typeof(Image), typeof(DeathScreenUI));
        panel.transform.SetParent(parent, false);
        StretchFull((RectTransform)panel.transform);
        Image dim = panel.GetComponent<Image>();
        dim.color = new Color(0.02f, 0.03f, 0.05f, 0.86f);
        dim.raycastTarget = true;

        GameObject card = new GameObject("Card", typeof(RectTransform), typeof(Image));
        card.transform.SetParent(panel.transform, false);
        RectTransform cardRect = (RectTransform)card.transform;
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);
        cardRect.anchoredPosition = Vector2.zero;
        cardRect.sizeDelta = new Vector2(760f, 560f);
        Image cardImage = card.GetComponent<Image>();
        cardImage.sprite = shared.menuPanel;
        cardImage.color = Color.white;
        cardImage.raycastTarget = false;

        CreateMenuText(card.transform, shared.font, "GAME OVER", 60, new Color(1f, 0.45f, 0.35f),
            new Vector2(0f, 180f), new Vector2(650f, 90f), true);
        CreateMenuText(card.transform, shared.cjkFont, "生命耗尽", 28, new Color(1f, 0.95f, 0.82f, 0.9f),
            new Vector2(0f, 108f), new Vector2(500f, 40f));
        Text scoreText = CreateMenuText(card.transform, shared.font, "000000", 40,
            new Color(1f, 0.84f, 0.30f), new Vector2(0f, 45f), new Vector2(600f, 60f), true);

        Button restartButton = CreateMenuButton(card.transform, shared.cjkFont, shared.menuButtonGreen, "重新游戏",
            new Vector2(0f, -70f), new Vector2(460f, 105f), Color.white);
        Button homeButton = CreateMenuButton(card.transform, shared.cjkFont, shared.menuButtonOrange, "返回主页",
            new Vector2(0f, -195f), new Vector2(460f, 105f), Color.white);

        DeathScreenUI death = panel.GetComponent<DeathScreenUI>();
        death.scoreText = scoreText;
        death.restartButton = restartButton;
        death.homeButton = homeButton;

        panel.SetActive(false);
        return panel;
    }

    // Level select overlay: preview card, stage name, page dots and swipe/arrow navigation.
    static GameObject BuildLevelSelectPanel(Transform parent, Shared shared)
    {
        Sprite[] previews =
        {
            PixelArt.LevelPreviewSprite(1),
            PixelArt.LevelPreviewSprite(2),
            PixelArt.LevelPreviewSprite(3),
            PixelArt.LevelPreviewSprite(4),
            PixelArt.LevelPreviewSprite(5)
        };

        GameObject panel = new GameObject("LevelSelectPanel", typeof(RectTransform), typeof(Image), typeof(LevelSelectUI));
        panel.transform.SetParent(parent, false);
        StretchFull((RectTransform)panel.transform);
        Image dim = panel.GetComponent<Image>();
        dim.color = new Color(0.03f, 0.04f, 0.07f, 0.95f);

        CreateMenuText(panel.transform, shared.cjkFont, "选择关卡", 72, Color.white,
            new Vector2(0f, 430f), new Vector2(1000f, 100f), true);

        GameObject frameGo = new GameObject("CardFrame", typeof(RectTransform), typeof(Image));
        frameGo.transform.SetParent(panel.transform, false);
        RectTransform frameRect = (RectTransform)frameGo.transform;
        frameRect.anchorMin = new Vector2(0.5f, 0.5f);
        frameRect.anchorMax = new Vector2(0.5f, 0.5f);
        frameRect.pivot = new Vector2(0.5f, 0.5f);
        frameRect.anchoredPosition = new Vector2(0f, 90f);
        frameRect.sizeDelta = new Vector2(900f, 506f);
        Image frameImage = frameGo.GetComponent<Image>();
        frameImage.sprite = shared.uiButton;
        frameImage.color = new Color(0.12f, 0.15f, 0.22f, 1f);

        GameObject previewGo = new GameObject("Preview", typeof(RectTransform), typeof(Image));
        previewGo.transform.SetParent(frameGo.transform, false);
        RectTransform previewRect = (RectTransform)previewGo.transform;
        previewRect.anchorMin = Vector2.zero;
        previewRect.anchorMax = Vector2.one;
        previewRect.offsetMin = new Vector2(14f, 14f);
        previewRect.offsetMax = new Vector2(-14f, -14f);
        Image previewImage = previewGo.GetComponent<Image>();
        previewImage.preserveAspect = true;
        previewImage.color = Color.white;

        Text nameText = CreateMenuText(panel.transform, shared.cjkFont, "", 56, new Color(1f, 0.92f, 0.7f),
            new Vector2(0f, -240f), new Vector2(1200f, 80f), true);
        Text pageText = CreateMenuText(panel.transform, shared.font, "", 32, new Color(1f, 1f, 1f, 0.75f),
            new Vector2(0f, -305f), new Vector2(600f, 50f));
        CreateMenuText(panel.transform, shared.cjkFont, "左右滑动切换关卡", 26, new Color(1f, 1f, 1f, 0.45f),
            new Vector2(0f, -355f), new Vector2(900f, 50f));

        Button prevButton = CreateArrowButton(panel.transform, shared, new Vector2(-560f, 90f), 90f);
        Button nextButton = CreateArrowButton(panel.transform, shared, new Vector2(560f, 90f), -90f);

        Button startButton = CreateMenuButton(panel.transform, shared.cjkFont, shared.menuButtonGreen, "开始",
            new Vector2(0f, -440f), new Vector2(360f, 90f), Color.white, 40);
        Button backButton = CreateMenuButton(panel.transform, shared.cjkFont, shared.menuButtonOrange, "返回",
            new Vector2(-760f, 430f), new Vector2(280f, 70f), Color.white, 32);

        LevelSelectUI ui = panel.GetComponent<LevelSelectUI>();
        ui.panel = panel;
        ui.previewImage = previewImage;
        ui.levelName = nameText;
        ui.pageLabel = pageText;
        ui.prevButton = prevButton;
        ui.nextButton = nextButton;
        ui.startButton = startButton;
        ui.backButton = backButton;
        ui.sceneNames = new[] { "Stage01", "Stage02", "Stage03", "Stage04", "Stage05" };
        ui.levelTitles = new[]
        {
            "STAGE 1 · 草地",
            "STAGE 2 · 雪地",
            "STAGE 3 · 沙漠",
            "STAGE 4 · 洞穴",
            "STAGE 5 · 工厂"
        };
        ui.previewSprites = previews;

        panel.SetActive(false);
        return panel;
    }

    // Main menu scene: title plus start / level select / quit, with the level select overlay.
    static void BuildMainMenu(Shared shared)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camGo = new GameObject("Main Camera", typeof(Camera));
        camGo.tag = "MainCamera";
        Camera cam = camGo.GetComponent<Camera>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.07f, 0.11f);
        cam.transform.position = new Vector3(0f, 0f, -10f);

        GameObject canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject safeGo = new GameObject("SafeArea", typeof(RectTransform), typeof(SafeAreaFitter));
        safeGo.transform.SetParent(canvasGo.transform, false);
        StretchFull((RectTransform)safeGo.transform);

        GameObject bgGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bgGo.transform.SetParent(safeGo.transform, false);
        StretchFull((RectTransform)bgGo.transform);
        Image bg = bgGo.GetComponent<Image>();
        bg.color = new Color(0.055f, 0.075f, 0.115f, 1f);
        bg.raycastTarget = false;

        CreateMenuText(safeGo.transform, shared.font, "CONTRA", 150, new Color(1f, 0.84f, 0.30f),
            new Vector2(0f, 330f), new Vector2(1600f, 200f), true);
        CreateMenuText(safeGo.transform, shared.cjkFont, "像素横版射击原型", 46, new Color(0.85f, 0.9f, 1f, 0.9f),
            new Vector2(0f, 215f), new Vector2(1200f, 80f), true);

        Button startButton = CreateMenuButton(safeGo.transform, shared.cjkFont, shared.menuButtonGreen, "开始游戏",
            new Vector2(0f, 40f), new Vector2(500f, 120f), Color.white);
        Button selectButton = CreateMenuButton(safeGo.transform, shared.cjkFont, shared.menuButtonRed, "选择关卡",
            new Vector2(0f, -110f), new Vector2(500f, 120f), Color.white);
        Button quitButton = CreateMenuButton(safeGo.transform, shared.cjkFont, shared.menuButtonOrange, "退出游戏",
            new Vector2(0f, -260f), new Vector2(500f, 120f), Color.white);

        GameObject levelPanel = BuildLevelSelectPanel(safeGo.transform, shared);
        LevelSelectUI levelSelect = levelPanel.GetComponent<LevelSelectUI>();

        GameObject menuGo = new GameObject("Menu", typeof(MainMenuUI));
        menuGo.transform.SetParent(canvasGo.transform, false);
        MainMenuUI menu = menuGo.GetComponent<MainMenuUI>();
        menu.startButton = startButton;
        menu.levelSelectButton = selectButton;
        menu.quitButton = quitButton;
        menu.levelSelect = levelSelect;

        CreateMenuText(safeGo.transform, shared.font, "v0.4 prototype", 26, new Color(1f, 1f, 1f, 0.35f),
            new Vector2(0f, -460f), new Vector2(800f, 50f));

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        int missing = 0;
        foreach (GameObject root in scene.GetRootGameObjects()) missing += InspectGameObject(root, MainMenuPath);
        if (missing > 0) throw new Exception("Missing scripts in " + MainMenuPath + ": " + missing);

        EditorSceneManager.SaveScene(scene, MainMenuPath);
        AssetDatabase.SaveAssets();
        Debug.Log("[PrototypeBuilder] built " + MainMenuPath);
    }

    static void CreateButton(Transform parent, Canvas canvas, Font font, Sprite circle, Sprite icon, string name,
        OnScreenButtonType type, string label, Color baseColor, Color innerColor,
        Vector2 offsetDp, float sizeDp, float iconWidthDp, float iconHeightDp, float iconOffsetYDp,
        bool showInner = true)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(OnScreenButton), typeof(DpSize));
        go.transform.SetParent(parent, false);
        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;

        Image image = go.GetComponent<Image>();
        image.sprite = circle;
        image.color = baseColor;

        DpSize dp = go.GetComponent<DpSize>();
        dp.canvas = canvas;
        dp.widthDp = sizeDp;
        dp.heightDp = sizeDp;
        dp.offsetDp = offsetDp;

        OnScreenButton button = go.GetComponent<OnScreenButton>();
        button.type = type;
        button.image = image;

        // Optional lighter inner disc gives simple buttons a raised face.
        if (showInner)
        {
            GameObject innerGo = new GameObject("Inner", typeof(RectTransform), typeof(Image), typeof(DpSize));
            innerGo.transform.SetParent(go.transform, false);
            RectTransform innerRect = (RectTransform)innerGo.transform;
            innerRect.anchorMin = new Vector2(0.5f, 0.5f);
            innerRect.anchorMax = new Vector2(0.5f, 0.5f);
            innerRect.pivot = new Vector2(0.5f, 0.5f);
            Image innerImage = innerGo.GetComponent<Image>();
            innerImage.sprite = circle;
            innerImage.color = innerColor;
            innerImage.raycastTarget = false;
            DpSize innerSize = innerGo.GetComponent<DpSize>();
            innerSize.canvas = canvas;
            innerSize.widthDp = sizeDp - 12f;
            innerSize.heightDp = sizeDp - 12f;
        }

        GameObject iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image), typeof(DpSize));
        iconGo.transform.SetParent(go.transform, false);
        RectTransform iconRect = (RectTransform)iconGo.transform;
        iconRect.anchorMin = new Vector2(0.5f, 0.5f);
        iconRect.anchorMax = new Vector2(0.5f, 0.5f);
        iconRect.pivot = new Vector2(0.5f, 0.5f);
        Image iconImage = iconGo.GetComponent<Image>();
        iconImage.sprite = icon;
        iconImage.color = new Color(1f, 1f, 1f, 0.95f);
        iconImage.raycastTarget = false;
        Shadow iconShadow = iconGo.AddComponent<Shadow>();
        iconShadow.effectColor = new Color(0f, 0f, 0f, 0.6f);
        iconShadow.effectDistance = new Vector2(2f, -2f);
        DpSize iconSize = iconGo.GetComponent<DpSize>();
        iconSize.canvas = canvas;
        iconSize.widthDp = iconWidthDp;
        iconSize.heightDp = iconHeightDp;
        iconSize.offsetDp = new Vector2(0f, iconOffsetYDp);

        GameObject labelGo = new GameObject("Label", typeof(RectTransform), typeof(Text), typeof(DpSize));
        labelGo.transform.SetParent(go.transform, false);
        RectTransform labelRect = (RectTransform)labelGo.transform;
        labelRect.anchorMin = new Vector2(0.5f, 0f);
        labelRect.anchorMax = new Vector2(0.5f, 0f);
        labelRect.pivot = new Vector2(0.5f, 0.5f);
        Text text = labelGo.GetComponent<Text>();
        text.font = font;
        text.text = label;
        text.fontSize = 20;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = new Color(1f, 1f, 1f, 0.92f);
        text.raycastTarget = false;
        Outline labelOutline = labelGo.AddComponent<Outline>();
        labelOutline.effectColor = new Color(0f, 0f, 0f, 0.8f);
        labelOutline.effectDistance = new Vector2(2f, -2f);
        DpSize labelSize = labelGo.GetComponent<DpSize>();
        labelSize.canvas = canvas;
        labelSize.widthDp = sizeDp;
        labelSize.heightDp = 26f;
        labelSize.offsetDp = new Vector2(0f, 14f);

        button.label = text;
    }

    static void CreateEnemy(Sprite[] frames, Vector3 position, float patrol,
        EnemyBullet bulletPrefab, Sprite barSprite, SpriteBurst deathBurst,
        float fireInterval, float fireRange, int health, bool shielded, Sprite shieldSprite,
        SpriteBurst shieldBreakBurst)
    {
        GameObject go = new GameObject("Enemy");
        go.transform.position = position;
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = frames[0];
        renderer.sortingOrder = 9;
        Rigidbody2D body = go.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        // Covers the torso; the sprite is 22 px tall, so the head is at y=0.6875.
        collider.size = new Vector2(0.9f, 1.1f);
        collider.offset = new Vector2(0f, 0.05f);
        Enemy enemy = go.AddComponent<Enemy>();
        enemy.patrolDistance = patrol;
        enemy.maxHealth = health;
        enemy.bulletPrefab = bulletPrefab;
        enemy.deathBurst = deathBurst;
        enemy.fireRange = fireRange;
        enemy.fireInterval = fireInterval;
        CharacterAnimator animator = go.AddComponent<CharacterAnimator>();
        animator.frames = frames;
        animator.fps = 6f;

        GameObject muzzle = new GameObject("Muzzle");
        muzzle.transform.SetParent(go.transform, false);
        muzzle.transform.localPosition = new Vector3(0.4f, -0.02f, 0f);
        enemy.muzzle = muzzle.transform;

        if (shielded && shieldSprite != null)
        {
            GameObject shieldGo = new GameObject("Shield");
            shieldGo.transform.SetParent(go.transform, false);
            shieldGo.transform.localPosition = new Vector3(0.55f, 0.05f, 0f);
            SpriteRenderer shieldRenderer = shieldGo.AddComponent<SpriteRenderer>();
            shieldRenderer.sprite = shieldSprite;
            shieldRenderer.sortingOrder = 10;
            enemy.shielded = true;
            enemy.shieldRenderer = shieldRenderer;
            enemy.shieldBreakBurst = shieldBreakBurst;
        }

        // Health bar above the head. The solid sprite is 0.5 units, hence the 2x scales.
        GameObject barBg = new GameObject("HealthBarBg");
        barBg.transform.SetParent(go.transform, false);
        barBg.transform.localPosition = new Vector3(0f, 0.82f, 0f);
        barBg.transform.localScale = new Vector3(1.96f, 0.26f, 1f);
        SpriteRenderer barBgRenderer = barBg.AddComponent<SpriteRenderer>();
        barBgRenderer.sprite = barSprite;
        barBgRenderer.color = new Color(0.05f, 0.04f, 0.06f, 0.75f);
        barBgRenderer.sortingOrder = 12;

        GameObject barFill = new GameObject("HealthBarFill");
        barFill.transform.SetParent(go.transform, false);
        barFill.transform.localPosition = new Vector3(0f, 0.82f, 0f);
        barFill.transform.localScale = new Vector3(1.8f, 0.18f, 1f);
        SpriteRenderer barFillRenderer = barFill.AddComponent<SpriteRenderer>();
        barFillRenderer.sprite = barSprite;
        barFillRenderer.color = new Color(0.93f, 0.30f, 0.22f, 1f);
        barFillRenderer.sortingOrder = 13;
        enemy.healthFill = barFill.transform;
    }

    // Static collider with no renderer: blocks the player at the ends of the level.
    // Hovering desert trooper. The collider is a trigger so the player passes through it.
    static void CreateFlyingEnemy(Shared shared, Vector3 spawn)
    {
        GameObject go = new GameObject("FlyingEnemy");
        go.transform.position = new Vector3(spawn.x, spawn.y, 0f);
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = shared.flyingEnemyFrames[0];
        renderer.sortingOrder = 9;
        Rigidbody2D body = go.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(1.1f, 1.2f);
        collider.isTrigger = true;

        FlyingEnemy flyer = go.AddComponent<FlyingEnemy>();
        flyer.maxHealth = 3;
        flyer.bulletPrefab = shared.enemyBulletPrefab;
        flyer.deathBurst = shared.deathBurstPrefab;
        flyer.hoverAmplitude = spawn.z > 0f ? spawn.z : 1.2f;
        flyer.SetFrames(shared.flyingEnemyFrames);

        GameObject muzzle = new GameObject("Muzzle");
        muzzle.transform.SetParent(go.transform, false);
        muzzle.transform.localPosition = new Vector3(0.55f, 0f, 0f);
        flyer.muzzle = muzzle.transform;

        // Health bar above the jetpack trooper, matching the ground enemies' read.
        GameObject barBg = new GameObject("HealthBarBg");
        barBg.transform.SetParent(go.transform, false);
        barBg.transform.localPosition = new Vector3(0f, 0.92f, 0f);
        barBg.transform.localScale = new Vector3(1.96f, 0.26f, 1f);
        SpriteRenderer barBgRenderer = barBg.AddComponent<SpriteRenderer>();
        barBgRenderer.sprite = shared.enemyBarSprite;
        barBgRenderer.color = new Color(0.05f, 0.04f, 0.06f, 0.75f);
        barBgRenderer.sortingOrder = 12;

        GameObject barFill = new GameObject("HealthBarFill");
        barFill.transform.SetParent(go.transform, false);
        barFill.transform.localPosition = new Vector3(0f, 0.92f, 0f);
        barFill.transform.localScale = new Vector3(1.8f, 0.18f, 1f);
        SpriteRenderer barFillRenderer = barFill.AddComponent<SpriteRenderer>();
        barFillRenderer.sprite = shared.enemyBarSprite;
        barFillRenderer.color = new Color(0.93f, 0.30f, 0.22f, 1f);
        barFillRenderer.sortingOrder = 13;
        flyer.healthFill = barFill.transform;
    }

    static void CreateTurret(Shared shared, Vector3 spawn, float fireInterval)
    {
        GameObject go = new GameObject("Turret");
        go.transform.position = new Vector3(spawn.x, spawn.y, 0f);
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = shared.turretSprite;
        renderer.sortingOrder = 9;

        Rigidbody2D body = go.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(1.2f, 1.3f);

        Turret turret = go.AddComponent<Turret>();
        turret.maxHealth = 8;
        turret.bulletPrefab = shared.enemyBulletPrefab;
        turret.deathBurst = shared.deathBurstPrefab;
        turret.fireInterval = fireInterval;
        turret.fireRange = 12f;

        GameObject muzzle = new GameObject("Muzzle");
        muzzle.transform.SetParent(go.transform, false);
        muzzle.transform.localPosition = new Vector3(0.72f, 0f, 0f);
        turret.muzzle = muzzle.transform;

        GameObject flashGo = new GameObject("MuzzleFlash");
        flashGo.transform.SetParent(muzzle.transform, false);
        flashGo.transform.localPosition = Vector3.zero;
        SpriteRenderer flashRenderer = flashGo.AddComponent<SpriteRenderer>();
        flashRenderer.sprite = shared.muzzleFlashSprite;
        flashRenderer.sortingOrder = 12;
        flashRenderer.enabled = false;
        MuzzleFlash flash = flashGo.AddComponent<MuzzleFlash>();
        flash.flash = flashRenderer;
        turret.muzzleFlash = flash;

        GameObject barBg = new GameObject("HealthBarBg");
        barBg.transform.SetParent(go.transform, false);
        barBg.transform.localPosition = new Vector3(0f, 0.92f, 0f);
        barBg.transform.localScale = new Vector3(1.96f, 0.26f, 1f);
        SpriteRenderer barBgRenderer = barBg.AddComponent<SpriteRenderer>();
        barBgRenderer.sprite = shared.enemyBarSprite;
        barBgRenderer.color = new Color(0.05f, 0.04f, 0.06f, 0.75f);
        barBgRenderer.sortingOrder = 12;

        GameObject barFill = new GameObject("HealthBarFill");
        barFill.transform.SetParent(go.transform, false);
        barFill.transform.localPosition = new Vector3(0f, 0.92f, 0f);
        barFill.transform.localScale = new Vector3(1.8f, 0.18f, 1f);
        SpriteRenderer barFillRenderer = barFill.AddComponent<SpriteRenderer>();
        barFillRenderer.sprite = shared.enemyBarSprite;
        barFillRenderer.color = new Color(0.93f, 0.30f, 0.22f, 1f);
        barFillRenderer.sortingOrder = 13;
        turret.healthFill = barFill.transform;
    }

    static GameObject CreateInvisibleWall(float x, float centerY)
    {
        GameObject go = new GameObject("Wall");
        go.transform.position = new Vector3(x, centerY, 0f);
        BoxCollider2D wall = go.AddComponent<BoxCollider2D>();
        wall.size = new Vector2(1f, 24f);
        return go;
    }

    // Sky, clouds, mountain range, treeline and a soft vignette.
    static void CreateBackground(Camera cam, Shared shared, LevelSpec spec)
    {
        Sprite skySprite = spec.skySprite;
        GameObject skyGo = new GameObject("Sky");
        skyGo.transform.SetParent(cam.transform, false);
        skyGo.transform.localPosition = new Vector3(0f, 0f, 5f);
        SpriteRenderer skyRenderer = skyGo.AddComponent<SpriteRenderer>();
        skyRenderer.sprite = skySprite;
        skyRenderer.sortingOrder = -1000;
        skyGo.transform.localScale = new Vector3(
            44f / (skySprite.rect.width / 16f),
            15f / (skySprite.rect.height / 16f),
            1f);

        Sprite cloudSprite = shared.cloudSprite;
        GameObject cloudsGo = new GameObject("Clouds");
        ParallaxLayer cloudParallax = cloudsGo.AddComponent<ParallaxLayer>();
        cloudParallax.cameraTransform = cam.transform;
        cloudParallax.factor = 0.92f;
        for (int i = 0; i < 18; i++)
        {
            GameObject cloud = new GameObject("Cloud" + i);
            cloud.transform.SetParent(cloudsGo.transform, false);
            cloud.transform.position = new Vector3(
                -28f + i * 15f + (i * 37) % 7,
                4.6f + (i * 53) % 4 * 0.6f,
                0f);
            cloud.transform.localScale = Vector3.one * (0.9f + (i * 29) % 3 * 0.2f);
            SpriteRenderer cloudRenderer = cloud.AddComponent<SpriteRenderer>();
            cloudRenderer.sprite = cloudSprite;
            cloudRenderer.sortingOrder = -980;
        }

        Sprite mountainSprite = spec.mountainSprite;
        GameObject mountainsGo = new GameObject("Mountains");
        mountainsGo.transform.position = new Vector3(20f, 3f, 0f);
        SpriteRenderer mountainRenderer = mountainsGo.AddComponent<SpriteRenderer>();
        mountainRenderer.sprite = mountainSprite;
        mountainRenderer.sortingOrder = -960;
        ParallaxLayer mountainParallax = mountainsGo.AddComponent<ParallaxLayer>();
        mountainParallax.cameraTransform = cam.transform;
        mountainParallax.factor = 0.85f;

        Sprite treelineSprite = spec.treelineSprite;
        GameObject treelineGo = new GameObject("Treeline");
        treelineGo.transform.position = new Vector3(20f, 3.3f, 0f);
        SpriteRenderer treelineRenderer = treelineGo.AddComponent<SpriteRenderer>();
        treelineRenderer.sprite = treelineSprite;
        treelineRenderer.sortingOrder = -940;
        ParallaxLayer treelineParallax = treelineGo.AddComponent<ParallaxLayer>();
        treelineParallax.cameraTransform = cam.transform;
        treelineParallax.factor = 0.6f;

        Sprite vignetteSprite = shared.vignetteSprite;
        GameObject vignetteGo = new GameObject("Vignette");
        vignetteGo.transform.SetParent(cam.transform, false);
        vignetteGo.transform.localPosition = new Vector3(0f, 0f, 4f);
        SpriteRenderer vignetteRenderer = vignetteGo.AddComponent<SpriteRenderer>();
        vignetteRenderer.sprite = vignetteSprite;
        vignetteRenderer.sortingOrder = 1000;
        vignetteGo.transform.localScale = new Vector3(2.2f, 2.2f, 1f);
    }

    // Dark quad behind the tilemap: pit shafts otherwise show the camera-space sky as a bright column.
    static void CreatePitBacking(LevelSpec spec)
    {
        Sprite solid = spec.pitBackingSprite;
        GameObject go = new GameObject("PitBacking");
        go.transform.position = new Vector3(80f, -2.5f, 0f);
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = solid;
        renderer.sortingOrder = -5;
        go.transform.localScale = new Vector3(
            240f / (solid.rect.width / 16f),
            7f / (solid.rect.height / 16f),
            1f);
    }

    // Darkens the dirt towards the bottom of the screen; one gradient quad avoids per-tile banding.
    static void CreateDepthShade(LevelSpec spec)
    {
        Sprite shade = spec.depthShadeSprite;
        GameObject go = new GameObject("DepthShade");
        go.transform.position = new Vector3(80f, -1.5f, 0f);
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = shade;
        renderer.sortingOrder = 1;
        go.transform.localScale = new Vector3(
            240f / (shade.rect.width / 16f),
            5f / (shade.rect.height / 16f),
            1f);
    }

    // Drifts, bushes, rocks and (on the snow stage) pines along the ground line. No colliders.
    static void CreateDecorations(LevelSpec spec)
    {
        GameObject root = new GameObject("Decorations");
        System.Random rng = new System.Random(spec.decoSeed);

        float x = spec.decoFromX;
        while (x < spec.decoToX)
        {
            if (!IsNearPit(spec, x))
            {
                int roll = rng.Next(100);
                if (roll < 55 && spec.decoSmall.Length > 0)
                {
                    Sprite sprite = spec.decoSmall[rng.Next(spec.decoSmall.Length)];
                    float scale = 0.9f + (float)rng.NextDouble() * 0.6f;
                    PlaceDecoration(root, sprite, new Vector3(x, 1f + sprite.bounds.extents.y * scale, 0f), 2, scale);
                }
                else if (roll < 78 && spec.decoBush.Length > 0)
                {
                    Sprite sprite = spec.decoBush[rng.Next(spec.decoBush.Length)];
                    float scale = 0.9f + (float)rng.NextDouble() * 0.5f;
                    PlaceDecoration(root, sprite, new Vector3(x, 1f + sprite.bounds.extents.y * scale, 0f), 3, scale);
                }
                else if (roll < 92)
                {
                    Sprite rock = PickRock(spec, rng);
                    if (rock != null)
                    {
                        float scale = 0.8f + (float)rng.NextDouble() * 0.7f;
                        PlaceDecoration(root, rock, new Vector3(x, 1f + rock.bounds.extents.y * scale, 0f), 2, scale);
                    }
                }
            }
            x += 1.4f + (float)rng.NextDouble() * 2.2f;
        }

        if (spec.decoPine != null)
        {
            float px = spec.decoFromX + 6f;
            while (px < spec.decoToX)
            {
                if (!IsNearPit(spec, px) && rng.NextDouble() < 0.55)
                {
                    float scale = 0.9f + (float)rng.NextDouble() * 0.5f;
                    PlaceDecoration(root, spec.decoPine,
                        new Vector3(px, 1f + spec.decoPine.bounds.extents.y * scale, 0f), 4, scale);
                }
                px += 10f + (float)rng.NextDouble() * 10f;
            }
        }
    }

    static Sprite PickRock(LevelSpec spec, System.Random rng)
    {
        if (spec.decoRocks != null && spec.decoRocks.Length > 0)
            return spec.decoRocks[rng.Next(spec.decoRocks.Length)];
        return spec.decoRock;
    }

    static void PlaceDecoration(GameObject root, Sprite sprite, Vector3 position, int sortingOrder, float scale)
    {
        GameObject go = new GameObject("Decor");
        go.transform.SetParent(root.transform, true);
        go.transform.position = position;
        go.transform.localScale = new Vector3(scale, scale, 1f);
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = sortingOrder;
    }

    static bool IsPit(LevelSpec spec, int x)
    {
        foreach (Vector2Int pit in spec.pits)
        {
            if (x >= pit.x && x <= pit.y) return true;
        }
        return false;
    }

    // Pits plus a small margin, so decorations never float over a hole.
    static bool IsNearPit(LevelSpec spec, float x)
    {
        foreach (Vector2Int pit in spec.pits)
        {
            if (x >= pit.x - 1.5f && x <= pit.y + 1.5f) return true;
        }
        return false;
    }

    // The player bullet uses the first bullet animation from Assets/Art/BulletEffect (numbered
    // PNG frames exported from the supplied GIF). Returns null when no frames are present.
    static Sprite[] LoadBulletEffectFrames()
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { BulletEffectDir });
        if (guids.Length == 0) return null;

        List<string> paths = new List<string>();
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) paths.Add(path);
        }
        if (paths.Count == 0) return null;
        paths.Sort(StringComparer.Ordinal);

        Sprite[] frames = new Sprite[paths.Count];
        for (int i = 0; i < paths.Count; i++)
        {
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(paths[i]);
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 128f;
                importer.filterMode = FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;

                // Pivot sits on the bullet head so the glow trails behind the hit point.
                TextureImporterSettings settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = new Vector2(0.73f, 0.5f);
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }

            frames[i] = AssetDatabase.LoadAssetAtPath<Sprite>(paths[i]);
        }

        return frames;
    }

    static Bullet CreateBulletPrefab(Sprite sprite, Sprite[] frames)
    {
        GameObject go = new GameObject("Bullet");
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = frames != null && frames.Length > 0 ? frames[0] : sprite;
        renderer.sortingOrder = 11;
        Rigidbody2D body = go.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.bodyType = RigidbodyType2D.Dynamic;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(0.375f, 0.1875f);
        collider.isTrigger = true;
        go.AddComponent<Bullet>();

        if (frames != null && frames.Length > 1)
        {
            SpriteAnimator animator = go.AddComponent<SpriteAnimator>();
            animator.frames = frames;
            animator.fps = 25f;
        }

        string path = PrefabDir + "/Bullet.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        UnityEngine.Object.DestroyImmediate(go);
        return prefab.GetComponent<Bullet>();
    }

    static EnemyBullet CreateEnemyBulletPrefab(Sprite sprite)
    {
        GameObject go = new GameObject("EnemyBullet");
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = 11;
        Rigidbody2D body = go.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.bodyType = RigidbodyType2D.Dynamic;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(0.3f, 0.15f);
        collider.isTrigger = true;
        go.AddComponent<EnemyBullet>();

        string path = PrefabDir + "/EnemyBullet.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        UnityEngine.Object.DestroyImmediate(go);
        return prefab.GetComponent<EnemyBullet>();
    }

    // Top-centre boss health bar, hidden until the boss wakes up.
    static GameObject BuildBossBar(Shared shared, Transform parent, out Image fill, string bossName = "丛林重炮")
    {
        GameObject root = new GameObject("BossBar", typeof(RectTransform));
        root.transform.SetParent(parent, false);
        RectTransform rect = (RectTransform)root.transform;
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -92f);
        rect.sizeDelta = new Vector2(760f, 64f);

        GameObject nameGo = new GameObject("Name", typeof(RectTransform), typeof(Text), typeof(Shadow));
        nameGo.transform.SetParent(root.transform, false);
        RectTransform nameRect = (RectTransform)nameGo.transform;
        nameRect.anchorMin = new Vector2(0.5f, 1f);
        nameRect.anchorMax = new Vector2(0.5f, 1f);
        nameRect.pivot = new Vector2(0.5f, 1f);
        nameRect.anchoredPosition = new Vector2(0f, -2f);
        nameRect.sizeDelta = new Vector2(760f, 30f);
        Text nameText = nameGo.GetComponent<Text>();
        nameText.font = shared.cjkFont;
        nameText.text = bossName;
        nameText.fontSize = 28;
        nameText.fontStyle = FontStyle.Bold;
        nameText.alignment = TextAnchor.MiddleCenter;
        nameText.color = new Color(1f, 0.93f, 0.75f);
        nameText.horizontalOverflow = HorizontalWrapMode.Overflow;
        nameText.verticalOverflow = VerticalWrapMode.Overflow;
        nameText.raycastTarget = false;
        Shadow nameShadow = nameGo.GetComponent<Shadow>();
        nameShadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
        nameShadow.effectDistance = new Vector2(2f, -2f);

        GameObject bgGo = new GameObject("Bg", typeof(RectTransform), typeof(Image));
        bgGo.transform.SetParent(root.transform, false);
        RectTransform bgRect = (RectTransform)bgGo.transform;
        bgRect.anchorMin = new Vector2(0.5f, 1f);
        bgRect.anchorMax = new Vector2(0.5f, 1f);
        bgRect.pivot = new Vector2(0.5f, 1f);
        bgRect.anchoredPosition = new Vector2(0f, -36f);
        bgRect.sizeDelta = new Vector2(720f, 24f);
        Image bgImage = bgGo.GetComponent<Image>();
        bgImage.sprite = shared.uiButton;
        bgImage.color = new Color(0.04f, 0.05f, 0.08f, 0.88f);
        bgImage.raycastTarget = false;

        GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fillGo.transform.SetParent(bgGo.transform, false);
        RectTransform fillRect = (RectTransform)fillGo.transform;
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(4f, 4f);
        fillRect.offsetMax = new Vector2(-4f, -4f);
        fill = fillGo.GetComponent<Image>();
        fill.sprite = shared.uiButton;
        fill.color = new Color(0.92f, 0.25f, 0.18f, 1f);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        fill.fillAmount = 1f;
        fill.raycastTarget = false;

        root.SetActive(false);
        return root;
    }

    static void CreateBoss(Shared shared, GameObject goal, GameObject gate, GameObject arenaWall,
        GameObject healthBarRoot, Image healthFill)
    {
        Sprite[] frames = PixelArt.BossFrames();
        GameObject go = new GameObject("Boss");
        go.transform.position = new Vector3(176f, 2.5625f, 0f);
        go.transform.localScale = new Vector3(1.25f, 1.25f, 1f);

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = frames[0];
        renderer.sortingOrder = 9;

        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(2.4f, 1.8f);
        collider.offset = new Vector2(0f, -0.35f);

        GameObject muzzle = new GameObject("Muzzle");
        muzzle.transform.SetParent(go.transform, false);
        muzzle.transform.localPosition = new Vector3(1.35f, 0.1f, 0f);

        Boss boss = go.AddComponent<Boss>();
        boss.maxHealth = 60;
        boss.bulletPrefab = shared.enemyBulletPrefab;
        boss.muzzle = muzzle.transform;
        boss.idleSprite = frames[0];
        boss.fireSprite = frames[1];
        boss.deathBurst = shared.deathBurstPrefab;
        boss.goal = goal;
        boss.gate = gate;
        boss.arenaWall = arenaWall;
        boss.healthBarRoot = healthBarRoot;
        boss.healthFill = healthFill;
        boss.activationX = 166f;
    }

    static void CreateHelicopterBoss(Shared shared, GameObject goal, GameObject gate, GameObject arenaWall,
        GameObject healthBarRoot, Image healthFill)
    {
        GameObject go = new GameObject("HelicopterBoss");
        go.transform.position = new Vector3(172f, 7.2f, 0f);

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = shared.helicopterBossFrames[0];
        renderer.sortingOrder = 9;

        Rigidbody2D body = go.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(3.4f, 1.8f);
        collider.offset = new Vector2(0f, 0.1f);
        collider.isTrigger = true;

        GameObject muzzle = new GameObject("Muzzle");
        muzzle.transform.SetParent(go.transform, false);
        muzzle.transform.localPosition = new Vector3(1.75f, -0.56f, 0f);

        HelicopterBoss boss = go.AddComponent<HelicopterBoss>();
        boss.maxHealth = 80;
        boss.bulletPrefab = shared.enemyBulletPrefab;
        boss.muzzle = muzzle.transform;
        boss.frames = shared.helicopterBossFrames;
        boss.deathBurst = shared.deathBurstPrefab;
        boss.goal = goal;
        boss.gate = gate;
        boss.arenaWall = arenaWall;
        boss.healthBarRoot = healthBarRoot;
        boss.healthFill = healthFill;
        boss.activationX = 163f;
        boss.centerX = 172f;
        boss.patrolRange = 6f;
        boss.hoverY = 7.2f;
    }

    // Small dust puff used when the player lands.
    static SpriteBurst CreateLandDustPrefab()
    {
        GameObject go = new GameObject("LandDust");
        SpriteBurst burst = go.AddComponent<SpriteBurst>();
        burst.sprite = PixelArt.SolidSprite("dust_puff", Color.white);
        burst.count = 5;
        burst.speedMin = 1.2f;
        burst.speedMax = 2.6f;
        burst.lifetime = 0.35f;
        burst.gravity = -4f;
        burst.shardScale = 0.55f;
        burst.sortingOrder = 9;
        burst.palette = new[] { new Color(0.93f, 0.9f, 0.82f), new Color(0.8f, 0.78f, 0.7f), Color.white };

        string path = PrefabDir + "/LandDust.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        UnityEngine.Object.DestroyImmediate(go);
        return prefab.GetComponent<SpriteBurst>();
    }

    // Smaller blue/grey burst used when a shield soldier's shield breaks.
    static SpriteBurst CreateShieldBreakPrefab()
    {
        GameObject go = new GameObject("ShieldBreakBurst");
        SpriteBurst burst = go.AddComponent<SpriteBurst>();
        burst.sprite = PixelArt.SolidSprite("shield_spark", Color.white);
        burst.count = 7;
        burst.speedMin = 1.8f;
        burst.speedMax = 4f;
        burst.lifetime = 0.38f;
        burst.shardScale = 0.7f;
        burst.sortingOrder = 12;
        burst.palette = new[] { new Color(0.55f, 0.82f, 1f), new Color(0.82f, 0.92f, 1f), Color.white };

        string path = PrefabDir + "/ShieldBreakBurst.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        UnityEngine.Object.DestroyImmediate(go);
        return prefab.GetComponent<SpriteBurst>();
    }

    // Prefab with a short sprite-debris burst, spawned when an enemy dies.
    static SpriteBurst CreateBurstPrefab()
    {
        GameObject go = new GameObject("EnemyDeathBurst");
        SpriteBurst burst = go.AddComponent<SpriteBurst>();
        burst.sprite = PixelArt.SolidSprite("spark", Color.white);
        burst.count = 9;
        burst.speedMin = 2.5f;
        burst.speedMax = 5.5f;
        burst.lifetime = 0.5f;
        burst.palette = new[] { Color.white, new Color(1f, 0.85f, 0.55f), new Color(0.85f, 0.85f, 0.85f) };

        string path = PrefabDir + "/EnemyDeathBurst.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        UnityEngine.Object.DestroyImmediate(go);
        return prefab.GetComponent<SpriteBurst>();
    }

    // Read-only diagnostic: verify the stage-1 boss, arena and goal wiring.
    public static void InspectBossBatch()
    {
        try
        {
            EditorSceneManager.OpenScene(Stage1Path);
            Boss boss = UnityEngine.Object.FindObjectOfType<Boss>(true);
            Debug.Log("[Boss] found=" + (boss != null));
            if (boss != null)
            {
                SpriteRenderer sr = boss.GetComponent<SpriteRenderer>();
                Debug.Log("[Boss] health=" + boss.maxHealth
                    + " activationX=" + boss.activationX
                    + " sprite=" + (sr != null && sr.sprite != null ? sr.sprite.name : "NULL")
                    + " pos=" + boss.transform.position
                    + " scale=" + boss.transform.localScale);
                Debug.Log("[Boss] goal=" + (boss.goal != null)
                    + " goalActive=" + (boss.goal != null && boss.goal.activeSelf)
                    + " gate=" + (boss.gate != null)
                    + " arenaWallActive=" + (boss.arenaWall != null && boss.arenaWall.activeSelf)
                    + " bar=" + (boss.healthBarRoot != null)
                    + " barActive=" + (boss.healthBarRoot != null && boss.healthBarRoot.activeSelf));
            }

            int enemies = 0;
            foreach (Enemy enemy in UnityEngine.Object.FindObjectsOfType<Enemy>(true)) enemies++;
            Debug.Log("[Boss] enemies=" + enemies);
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError("[Boss] inspect failed: " + e);
            EditorApplication.Exit(1);
        }
    }

    // Read-only diagnostic: count the HD ground decorations placed in stage 1.
    public static void InspectDecorBatch()
    {
        try
        {
            EditorSceneManager.OpenScene(Stage1Path);
            var counts = new Dictionary<string, int>();
            foreach (SpriteRenderer sr in UnityEngine.Object.FindObjectsOfType<SpriteRenderer>())
            {
                if (sr.sprite == null) continue;
                string n = sr.sprite.name;
                if (n.StartsWith("weed_") || n.StartsWith("bush_") || n.StartsWith("stone_"))
                {
                    counts.TryGetValue(n, out int c);
                    counts[n] = c + 1;
                }
            }
            foreach (KeyValuePair<string, int> kv in counts)
                Debug.Log("[Decor] " + kv.Key + " x" + kv.Value);
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError("[Decor] inspect failed: " + e);
            EditorApplication.Exit(1);
        }
    }

    // Read-only diagnostic: report the menu button sprites and label styling.
    public static void InspectMenuBatch()
    {
        try
        {
            InspectUiScene(MainMenuPath);
            InspectUiScene(Stage1Path);
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError("[Menu] inspect failed: " + e);
            EditorApplication.Exit(1);
        }
    }

    static void InspectUiScene(string path)
    {
        EditorSceneManager.OpenScene(path);
        Debug.Log("[Menu] scene " + path);
        foreach (Image image in UnityEngine.Object.FindObjectsOfType<Image>(true))
        {
            Debug.Log("[Menu] image '" + image.gameObject.name + "' sprite="
                + (image.sprite != null ? image.sprite.name : "NULL"));
        }
        foreach (Button button in UnityEngine.Object.FindObjectsOfType<Button>(true))
        {
            Text label = button.GetComponentInChildren<Text>();
            Debug.Log("[Menu] button '" + button.gameObject.name + "' label='"
                + (label != null ? label.text : "none") + "' bold="
                + (label != null && label.fontStyle == FontStyle.Bold) + " outline="
                + (label != null && label.GetComponent<Outline>() != null));
        }
    }

    // Read-only diagnostic: open every scene and report components with a missing script.
    public static void InspectBatch()
    {
        try
        {
            CheckMonoScript("Assets/Scripts/Player/PlayerController.cs");
            CheckMonoScript("Assets/Scripts/UI/OnScreenButton.cs");
            CheckMonoScript("Assets/Scripts/UI/DpSize.cs");
            CheckMonoScript("Assets/Scripts/Player/CharacterAnimator.cs");
            CheckMonoScript("Assets/Scripts/Combat/Gun.cs");

            InspectScene(MainMenuPath);
            InspectScene(Stage1Path);
            InspectScene(Stage2Path);
            InspectScene(Stage3Path);
            InspectScene(Stage4Path);
            InspectScene(Stage5Path);
            Debug.Log("[Inspect] done");
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError("[Inspect] failed: " + e);
            EditorApplication.Exit(1);
        }
    }

    // Read-only check for the newly added gameplay pieces: turrets, score HUD, flyer health
    // bars, shield durability and the final settlement overlay.
    public static void InspectFeaturesBatch()
    {
        try
        {
            string[] stages = { Stage1Path, Stage2Path, Stage3Path, Stage4Path, Stage5Path };
            foreach (string path in stages)
            {
                EditorSceneManager.OpenScene(path);
                Turret[] turrets = UnityEngine.Object.FindObjectsOfType<Turret>(true);
                Enemy[] enemies = UnityEngine.Object.FindObjectsOfType<Enemy>(true);
                FlyingEnemy[] flyers = UnityEngine.Object.FindObjectsOfType<FlyingEnemy>(true);
                ScoreUI score = UnityEngine.Object.FindObjectOfType<ScoreUI>(true);
                SettlementUI settlement = UnityEngine.Object.FindObjectOfType<SettlementUI>(true);
                PlayerController player = UnityEngine.Object.FindObjectOfType<PlayerController>(true);
                PlayerHealthBar healthBar = UnityEngine.Object.FindObjectOfType<PlayerHealthBar>(true);
                DeathScreenUI death = UnityEngine.Object.FindObjectOfType<DeathScreenUI>(true);
                HelicopterBoss helicopter = UnityEngine.Object.FindObjectOfType<HelicopterBoss>(true);
                int shielded = 0;
                foreach (Enemy enemy in enemies) if (enemy.shielded) shielded++;
                int flyerBars = 0;
                foreach (FlyingEnemy flyer in flyers) if (flyer.healthFill != null) flyerBars++;
                Debug.Log("[Features] " + path
                    + " turrets=" + turrets.Length
                    + " enemies=" + enemies.Length
                    + " shielded=" + shielded
                    + " flyers=" + flyers.Length
                    + " flyerBars=" + flyerBars
                    + " scoreHud=" + (score != null)
                    + " settlement=" + (settlement != null)
                    + " maxHealth=" + (player != null ? player.maxHealth.ToString() : "?")
                    + " livesLabel=" + (healthBar != null && healthBar.livesLabel != null)
                    + " deathScreen=" + (death != null)
                    + " playerDeathLink=" + (player != null && player.deathScreen != null)
                    + " helicopterBoss=" + (helicopter != null)
                    + " heliGoal=" + (helicopter != null && helicopter.goal != null));
            }
            Debug.Log("[Features] done");
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError("[Features] failed: " + e);
            EditorApplication.Exit(1);
        }
    }

    static void CheckMonoScript(string path)
    {
        MonoScript script = AssetDatabase.LoadAssetAtPath<MonoScript>(path);
        System.Type type = script != null ? script.GetClass() : null;
        Debug.Log("[Script] " + path
            + " asset=" + (script != null)
            + " class=" + (type != null ? type.FullName : "NULL")
            + " guid=" + AssetDatabase.AssetPathToGUID(path));
    }

    static void CheckType(string name)
    {
        foreach (System.Reflection.Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            System.Type[] types;
            try
            {
                types = asm.GetTypes();
            }
            catch (System.Reflection.ReflectionTypeLoadException e)
            {
                types = e.Types;
            }

            foreach (System.Type type in types)
            {
                if (type != null && type.Name == name)
                    Debug.Log("[Type] " + type.FullName + " asm=" + asm.GetName().Name);
            }
        }
    }

    // Diagnostic + repair: force-reimport the scripts whose MonoScript classes fail to resolve.
    public static void RepairBatch()
    {
        try
        {
            CheckType("PlayerController");
            CheckType("OnScreenButton");

            AssetDatabase.ImportAsset("Assets/Scripts/Player/PlayerController.cs", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/Scripts/UI/OnScreenButton.cs", ImportAssetOptions.ForceUpdate);
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

            CheckMonoScript("Assets/Scripts/Player/PlayerController.cs");
            CheckMonoScript("Assets/Scripts/UI/OnScreenButton.cs");
            Debug.Log("[Repair] done");
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError("[Repair] failed: " + e);
            EditorApplication.Exit(1);
        }
    }

    static void InspectScene(string path)
    {
        EditorSceneManager.OpenScene(path);
        int missing = 0;
        foreach (GameObject root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            missing += InspectGameObject(root, path);
        }
        Debug.Log("[Inspect] " + path + " missing=" + missing);
    }

    static int InspectGameObject(GameObject go, string scenePath)
    {
        int missing = 0;
        Component[] comps = go.GetComponents<Component>();
        for (int i = 0; i < comps.Length; i++)
        {
            if (comps[i] == null)
            {
                missing++;
                Debug.LogWarning("[Inspect] missing script on '" + go.name + "' component#" + i + " in " + scenePath);
            }
        }
        foreach (Transform child in go.transform)
        {
            missing += InspectGameObject(child.gameObject, scenePath);
        }
        return missing;
    }

    // Read-only diagnostic: open both stages and report tilemap, sprite and goal wiring.
    public static void VerifyBatch()
    {
        try
        {
            VerifyLevel(MainMenuPath);
            VerifyLevel(Stage1Path);
            VerifyLevel(Stage2Path);
            VerifyLevel(Stage3Path);
            VerifyLevel(Stage4Path);
            VerifyLevel(Stage5Path);
            Debug.Log("[Verify] done");
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError("[Verify] failed: " + e);
            EditorApplication.Exit(1);
        }
    }

    static void VerifyLevel(string path)
    {
        Scene scene = EditorSceneManager.OpenScene(path);

        int spriteCount = 0;
        int missingSprites = 0;
        foreach (SpriteRenderer sr in UnityEngine.Object.FindObjectsOfType<SpriteRenderer>())
        {
            spriteCount++;
            if (sr.sprite == null) missingSprites++;
        }

        Tilemap tilemap = UnityEngine.Object.FindObjectOfType<Tilemap>();
        int tileCount = 0;
        int missingTiles = 0;
        string firstTile = "none";
        if (tilemap != null)
        {
            foreach (Vector3Int pos in tilemap.cellBounds.allPositionsWithin)
            {
                TileBase tile = tilemap.GetTile(pos);
                if (tile == null) continue;
                tileCount++;
                Tile t = tile as Tile;
                if (t == null || t.sprite == null)
                {
                    missingTiles++;
                }
                else if (firstTile == "none")
                {
                    firstTile = t.sprite.name;
                }
            }
        }

        LevelGoal goal = UnityEngine.Object.FindObjectOfType<LevelGoal>();
        Snowfall snow = UnityEngine.Object.FindObjectOfType<Snowfall>();

        Debug.Log("[Verify] " + path
            + " sprites=" + spriteCount
            + " missingSprites=" + missingSprites
            + " tiles=" + tileCount
            + " missingTiles=" + missingTiles
            + " firstTile=" + firstTile
            + " goal=" + (goal != null ? (goal.nextScene.Length > 0 ? goal.nextScene : "clear") : "none")
            + " snowfall=" + (snow != null ? (snow.flakeSprite != null ? snow.flakeSprite.name : "NULL") : "none"));
    }

    // Read-only diagnostic: open the first stage and report every sprite reference and the GUID the editor assigns to its PNG.
    public static void DiagnoseBatch()
    {
        try
        {
            EditorSceneManager.OpenScene(Stage1Path);
            foreach (SpriteRenderer sr in UnityEngine.Object.FindObjectsOfType<SpriteRenderer>())
            {
                string assetPath = sr.sprite == null ? "NULL" : AssetDatabase.GetAssetPath(sr.sprite);
                Debug.Log("[Diag] " + sr.name + " sprite=" + (sr.sprite == null ? "NULL" : sr.sprite.name) + " path=" + assetPath);
            }
            Debug.Log("[Diag] guid(player.png)=" + AssetDatabase.AssetPathToGUID(ArtDir + "/player.png"));
            Debug.Log("[Diag] guid(tile_ground.png)=" + AssetDatabase.AssetPathToGUID(ArtDir + "/tile_ground.png"));
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError("[Diag] failed: " + e);
            EditorApplication.Exit(1);
        }
    }

    static WeaponData CreateWeapon()
    {
        string path = DataDir + "/DefaultWeapon.asset";
        WeaponData weapon = AssetDatabase.LoadAssetAtPath<WeaponData>(path);
        if (weapon == null)
        {
            weapon = ScriptableObject.CreateInstance<WeaponData>();
            AssetDatabase.CreateAsset(weapon, path);
        }
        weapon.fireRate = 8f;
        weapon.bulletSpeed = 12f;
        weapon.bulletLifetime = 1.2f;
        weapon.damage = 1;
        EditorUtility.SetDirty(weapon);
        return weapon;
    }

    static Tile CreateTile(Sprite sprite, string name)
    {
        string path = TileDir + "/" + name + ".asset";
        Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            AssetDatabase.CreateAsset(tile, path);
        }
        tile.sprite = sprite;
        tile.colliderType = Tile.ColliderType.Grid;
        EditorUtility.SetDirty(tile);
        return tile;
    }

    static void PaintRow(Tilemap map, Tile tile, int fromX, int toX, int y)
    {
        for (int x = fromX; x <= toX; x++)
        {
            map.SetTile(new Vector3Int(x, y, 0), tile);
        }
    }

    static void AddTagIfMissing(string tag)
    {
        string[] tags = UnityEditorInternal.InternalEditorUtility.tags;
        if (Array.IndexOf(tags, tag) < 0)
        {
            UnityEditorInternal.InternalEditorUtility.AddTag(tag);
        }
    }

    static void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}

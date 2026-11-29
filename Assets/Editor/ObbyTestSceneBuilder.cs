#if UNITY_EDITOR
using System.Collections.Generic; // ใช้ List
using UnityEditor; // ใช้ AssetDatabase และ SerializedObject
using UnityEditor.Animations; // ใช้ AnimatorController และ BlendTree
using UnityEditor.SceneManagement; // ใช้สร้างและบันทึกฉากใน Editor
using UnityEngine; // ใช้ GameObject, Material, Camera
using UnityEngine.EventSystems; // ใช้ EventSystem ของ UI
using UnityEngine.InputSystem.UI; // ใช้ตัวรับปุ่มของ Input System กับ UI
using UnityEngine.SceneManagement; // ใช้ชนิด Scene
using UnityEngine.UI; // ใช้ Image, Text, Button, CanvasScaler
using WeatherForSale.Core; // ใช้ GameLoopController และ GameLoopConfig
using WeatherForSale.Obby; // ใช้ผู้เล่น จุดเซฟ เส้นชัย และ HUD ของด่าน
using WeatherForSale.Shop; // ใช้ ShopSession และ MapCatalog
using WeatherForSale.Suction; // ใช้ SuctionStage และ SuctionStrings
using WeatherForSale.UI; // ใช้ TouchControls และ UI อื่นๆ

namespace WeatherForSale.EditorTools // กลุ่มเครื่องมือ Editor ของเกม
{
    /// <summary>
    /// Editor-only tool that builds the obby scenes from primitives (platforms, checkpoints, finish, hazard, player,
    /// camera, HUD, panels, touch controls), creates the <see cref="ObbyLevelConfig"/> assets when missing, saves the
    /// scenes and adds them to the Build Settings. Obby_Test.unity is the standalone test level; each map is ONE scene
    /// (Obby_Rainforest, Obby_Valley, Obby_Desert, Obby_Glacier) whose level 1 and 2 are joined by
    /// <see cref="MapLevelBuilder.BuildMerged"/> and end at the in-place suction, with one config and one Shard per map.
    /// Batch: <c>-executeMethod WeatherForSale.EditorTools.ObbyTestSceneBuilder.BuildFromCommandLine</c>.
    /// Implements: story-001 (Files: Assets/Scenes/Obby_Test.unity); story-002 criterion 5.
    /// </summary>
    public static class ObbyTestSceneBuilder // คลาสสร้างฉากด่านกระโดด (obby)
    {
        /// <summary>Size of the small wooden timer plate shared by every obby level and the boss arena.</summary>
        internal static readonly Vector2 TimerPlateSize = new Vector2(250f, 96f); // ขนาดป้ายไม้ของนาฬิกาจับเวลา

        /// <summary>Font size of the timer digits on that plate.</summary>
        internal const int TimerFontSize = 48; // ขนาดตัวเลขเวลา

        private const string ConfigPath = "Assets/Data/ObbyLevelConfig_Level1.asset"; // ค่าปรับแต่งของด่านทดสอบ
        internal const string MaterialFolder = "Assets/Materials/Obby"; // โฟลเดอร์ Material ของด่าน

        // Player character (Meshy model, rigged at 1.4 m, Humanoid) and its clips.
        private const string SamFolder = "Assets/Art/Characters/Sam/"; // โฟลเดอร์ตัวละครแซม
        private const string SamRigPath = SamFolder + "Sam_Rigged.fbx"; // โมเดลแซมที่ใส่กระดูกแล้ว
        private const string SamControllerPath = SamFolder + "Sam.controller"; // Animator Controller ของแซม
        private const float SamHeight = 1.4f; // ความสูงของแซม (เมตร)
        // Jump clip trimmed to frames 6..46 of 56 and sped up to match the ~0.7 s airtime (jumpSpeed 9 / gravity 25).
        private const float JumpFirstFrame = 6f; // เฟรมแรกของท่ากระโดด
        private const float JumpLastFrame = 46f; // เฟรมสุดท้ายของท่ากระโดด
        private const float JumpStateSpeed = 1.8f; // ความเร็วเล่นท่ากระโดด

        // Checkpoint, finish and player colours stay the same on every map so they always read the same.
        private static readonly Color CheckpointColor = new Color(1.00f, 0.85f, 0.20f); // สีจุดเซฟ (เหลือง)
        private static readonly Color FinishColor = new Color(0.90f, 0.20f, 0.80f); // สีเส้นชัย (ชมพูม่วง)
        private static readonly Color PlayerColor = new Color(1.00f, 0.45f, 0.10f); // สีตัวแทนผู้เล่น (ส้ม)

        // Story 003 loop assets (shared with ShopSceneBuilder / SuctionStageBuilder).
        private const string ShopSessionPath = "Assets/Data/Shop/ShopSession.asset"; // ข้อมูลรอบการเล่นของร้าน
        private const string ProgressServicePath = "Assets/Data/ProgressService.asset"; // ตัวเก็บความคืบหน้า
        private const string MapCatalogPath = "Assets/Data/Shop/MapCatalog.asset"; // รายการแมพ
        private const string LoopConfigPath = "Assets/Data/GameLoopConfig.asset"; // ค่าปรับแต่งลูปเกม
        private const string SuctionStringsPath = "Assets/Data/Suction/SuctionStrings.asset"; // ข้อความของการดูด

        /// <summary>The separate suction scene of the first story-003 version; suction now happens in place at the end of level 2.</summary>
        private const string RetiredSuctionScenePath = "Assets/Scenes/Suction.unity"; // ฉากดูดเก่าที่เลิกใช้

        /// <summary>Where Sam stands for the suction: on the finish pad, this far before its centre (the flag pole), metres.</summary>
        private const float SuctionSpotBeforeFinish = 1.2f; // ระยะจุดยืนดูดก่อนถึงกลางเส้นชัย

        /// <summary>Sam faces back along the course (-Z) during suction, so the front camera looks past the finish flag.</summary>
        private const float SuctionSpotYaw = 180f; // ทิศที่แซมหันตอนดูด

        /// <summary>The kill slab reaches this far past each end of the course, metres.</summary>
        private const float HazardMargin = 80f; // ระยะที่แผ่นอันตรายเลยปลายด่าน

        /// <summary>Per-level look: scene, config and the climate colours.</summary>
        private struct ObbyTheme // หน้าตาของแต่ละด่าน
        {
            public string Id, ScenePath, ConfigPath, HazardName; // รหัส ฉาก ไฟล์ค่า และชื่อสิ่งอันตราย
            public Color Platform, Start, Hazard, Sky, Ambient, Sun; // สีแท่น จุดเริ่ม อันตราย ท้องฟ้า แสงรอบ และแดด
            /// <summary>Top of the hazard slab, metres. Deep (e.g. -60) reads as a bottomless chasm; the config kill height still respawns the player first.</summary>
            public float HazardTopY; // ความสูงผิวบนของแผ่นอันตราย
            /// <summary>1 for a map scene (the merged course is the map's one and last level); 0 = the standalone test level, not part of the loop.</summary>
            public int Level; // เลขด่าน (0 = ด่านทดสอบ)
            /// <summary>Mirror the starter stepping-stone layout left-right (only used when there is no real layout).</summary>
            public bool MirrorX; // กลับซ้ายขวาของก้อนหินหรือไม่
            /// <summary>Config a new <see cref="ConfigPath"/> is copied from (null = the test level's).</summary>
            public string SourceConfigPath; // ไฟล์ค่าที่ใช้คัดลอก
            /// <summary>Multiplier applied to levelTimeSeconds when the config is first created.</summary>
            public float TimeFactor; // ตัวคูณเวลาของด่าน

            public ObbyTheme(string id, string scenePath, string configPath, string hazardName, // สร้างธีมด่าน
                Color platform, Color start, Color hazard, Color sky, Color ambient, Color sun, float hazardTopY = -6f, int level = 1) // สีต่างๆ ความสูงอันตราย และเลขด่าน
            {
                Id = id; ScenePath = scenePath; ConfigPath = configPath; HazardName = hazardName; // เก็บชื่อและไฟล์
                Platform = platform; Start = start; Hazard = hazard; Sky = sky; Ambient = ambient; Sun = sun; // เก็บสี
                HazardTopY = hazardTopY; // เก็บความสูงอันตราย
                Level = level; // เก็บเลขด่าน
                MirrorX = false; // ไม่กลับด้าน
                SourceConfigPath = null; // ใช้ค่าของด่านทดสอบ
                TimeFactor = 1f; // เวลาเท่าเดิม
            }

            /// <summary>Map id in MapCatalog ("Rainforest" -> "rainforest").</summary>
            public string MapId => Id.ToLowerInvariant(); // รหัสแมพตัวพิมพ์เล็ก

            /// <summary>Scene name (no folder, no extension), as stored in MapCatalog.sceneName.</summary>
            public string SceneName => System.IO.Path.GetFileNameWithoutExtension(ScenePath); // ชื่อฉากไม่มีโฟลเดอร์และนามสกุล

            /// <summary>The retired per-level scenes of this map (Obby_&lt;Map&gt;_1 / _2): taken out of the Build Settings, left on disk.</summary>
            public string[] RetiredLevelScenePaths => new[] // ฉากแยกด่านเก่าที่เลิกใช้
            {
                "Assets/Scenes/Obby_" + Id + "_1.unity", "Assets/Scenes/Obby_" + Id + "_2.unity", // ฉากด่าน 1 และ 2 เก่า
            };

            /// <summary>The retired per-level configs; a new merged config is copied from the first, with their time limits added up.</summary>
            public string[] LevelPartConfigPaths => new[] // ไฟล์ค่าของด่าน 1 และ 2 เก่า
            {
                "Assets/Data/ObbyLevelConfig_" + Id + "_1.asset", "Assets/Data/ObbyLevelConfig_" + Id + "_2.asset", // ไฟล์ค่าด่าน 1 และ 2
            };
        }

        private static readonly ObbyTheme TestTheme = new ObbyTheme("Test", "Assets/Scenes/Obby_Test.unity", ConfigPath, "Lava", // ธีมด่านทดสอบ (ลาวา)
            new Color(0.72f, 0.74f, 0.80f), new Color(0.20f, 0.60f, 0.70f), new Color(0.90f, 0.15f, 0.10f), // สีแท่น จุดเริ่ม ลาวา
            new Color(0.53f, 0.78f, 0.95f), new Color(0.62f, 0.66f, 0.72f), Color.white, -6f, 0); // สีฟ้า แสงรอบ แดด

        // Scene names must match MapCatalog sceneName (ShopSceneBuilder.Maps). Colours sampled from the map reference paintings.
        private static readonly ObbyTheme[] MapThemes = // ธีมของทั้งสี่แมพ
        {
            new ObbyTheme("Rainforest", "Assets/Scenes/Obby_Rainforest.unity", "Assets/Data/ObbyLevelConfig_Rainforest.asset", "River", // ป่าฝน (แม่น้ำ)
                new Color(0.46f, 0.66f, 0.30f), new Color(0.44f, 0.48f, 0.50f), new Color(0.24f, 0.66f, 0.70f), // สีแท่น จุดเริ่ม แม่น้ำ
                new Color(0.60f, 0.65f, 0.70f), new Color(0.58f, 0.64f, 0.66f), new Color(0.90f, 0.95f, 1.00f)), // ฟ้าหม่นเทา (ฝนตก) แสงรอบ แดด
            new ObbyTheme("Valley", "Assets/Scenes/Obby_Valley.unity", "Assets/Data/ObbyLevelConfig_Valley.asset", "Chasm", // หุบเขา (เหว)
                new Color(0.88f, 0.52f, 0.30f), new Color(0.94f, 0.76f, 0.46f), new Color(0.80f, 0.78f, 0.88f), // สีแท่น จุดเริ่ม เหว
                new Color(0.45f, 0.72f, 0.98f), new Color(0.72f, 0.66f, 0.64f), new Color(1.00f, 0.95f, 0.86f), -60f), // สีฟ้า แสงรอบ แดด เหวลึก
            new ObbyTheme("Desert", "Assets/Scenes/Obby_Desert.unity", "Assets/Data/ObbyLevelConfig_Desert.asset", "Quicksand", // ทะเลทราย (ทรายดูด)
                new Color(0.96f, 0.80f, 0.46f), new Color(0.82f, 0.52f, 0.38f), new Color(0.80f, 0.56f, 0.26f), // สีแท่น จุดเริ่ม ทรายดูด
                new Color(0.45f, 0.72f, 0.98f), new Color(0.80f, 0.72f, 0.60f), new Color(1.00f, 0.95f, 0.80f)), // สีฟ้า แสงรอบ แดด
            new ObbyTheme("Glacier", "Assets/Scenes/Obby_Glacier.unity", "Assets/Data/ObbyLevelConfig_Glacier.asset", "IceWater", // ธารน้ำแข็ง (น้ำเย็น)
                new Color(0.94f, 0.97f, 1.00f), new Color(0.56f, 0.62f, 0.70f), new Color(0.14f, 0.32f, 0.52f), // สีแท่น จุดเริ่ม น้ำเย็น
                new Color(0.50f, 0.75f, 0.98f), new Color(0.72f, 0.78f, 0.88f), new Color(1.00f, 0.98f, 0.92f)), // สีฟ้า แสงรอบ แดด
        };

        internal struct PlatformSpec // ขนาดและตำแหน่งของแท่นหนึ่งแท่น
        {
            public string Name; // ชื่อแท่น
            public float X, TopY, Z, SizeX, SizeZ; // ตำแหน่ง ความสูงผิวบน และขนาด

            public PlatformSpec(string name, float x, float topY, float z, float sizeX, float sizeZ) // สร้างข้อมูลแท่น
            {
                Name = name; X = x; TopY = topY; Z = z; SizeX = sizeX; SizeZ = sizeZ; // เก็บค่าทั้งหมด
            }
        }

        // Starter stepping stones: gaps at most 3 m, rises at most 0.5 m (the jump clears about 4 m).
        private static readonly PlatformSpec[] Stones = // ก้อนหินสำหรับกระโดดในด่านทดสอบ
        {
            new PlatformSpec("Stone_A", 0f, 0f, 7f, 3f, 3f), // หิน A
            new PlatformSpec("Stone_B", 0f, 0.5f, 12f, 2.5f, 2.5f), // หิน B
            new PlatformSpec("Stone_C", 3.5f, 1f, 15.5f, 2.5f, 2.5f), // หิน C
            new PlatformSpec("Stone_D", 7.5f, 1f, 15.5f, 2.5f, 2.5f), // หิน D
            new PlatformSpec("Stone_E", 12.5f, 1.5f, 22f, 2f, 2f), // หิน E
            new PlatformSpec("Stone_F", 12.5f, 2f, 27f, 2f, 2f), // หิน F
            new PlatformSpec("Stone_G", 8.5f, 2.5f, 29.5f, 2f, 2f), // หิน G
            new PlatformSpec("Stone_H", 4.5f, 3f, 29.5f, 2f, 2f), // หิน H
            new PlatformSpec("Stone_I", 0f, 3.5f, 35.5f, 2f, 2f), // หิน I
            new PlatformSpec("Stone_J", -3.5f, 4f, 38.5f, 2f, 2f), // หิน J
            new PlatformSpec("Stone_K", -3.5f, 4.5f, 43f, 2f, 2f), // หิน K
            new PlatformSpec("Stone_L", 0f, 5f, 46f, 2f, 2f), // หิน L
            new PlatformSpec("Stone_M", 3.5f, 5.5f, 46f, 2f, 2f), // หิน M
        };

        /// <summary>Menu entry: builds and saves the obby test scene.</summary>
        [MenuItem("Weather For Sale/Build Obby Test Scene")] // เมนูสร้างฉากด่านทดสอบ
        public static void BuildFromMenu() // สร้างด่านทดสอบจากเมนู
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; // ผู้ใช้ยกเลิกการบันทึกฉากเดิม
            Build(TestTheme); // สร้างด่านทดสอบ
        }

        /// <summary>Menu entry: builds one obby scene per map and adds them to the Build Settings.</summary>
        /// <summary>
        /// หน้าโหลดหลังกด Next ที่ Stage Complete (โหมด Story): แบบเดียวกับตอนวาปเข้าแมพ (แซมวิ่ง) ข้อความ "Returning to the shop..."
        /// ลบของเดิมก่อนสร้างใหม่ แล้วผูกเข้า <see cref="GameLoopController"/>
        /// </summary>
        internal static void AddReturnLoading(Canvas canvas, GameLoopController loop) // สร้างหน้าโหลดกลับร้าน
        {
            if (canvas == null || loop == null) return; // ไม่มี Canvas หรือลูปเกม
            foreach (string old in new[] { "ReturnLoading", "SamLoading" }) // ของเดิม
            {
                Transform t = canvas.transform.Find(old); // หาของเดิม
                if (t != null) Object.DestroyImmediate(t.gameObject); // ลบ
            }
            GameObject oldStage = GameObject.Find("LoadingStage"); // เวทีเดิม (ถ้าเปิดอยู่)
            if (oldStage != null) Object.DestroyImmediate(oldStage); // ลบ
            foreach (GameObject go in canvas.gameObject.scene.GetRootGameObjects()) if (go.name == "LoadingStage") Object.DestroyImmediate(go); // ลบเวทีเดิมที่ปิดอยู่
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); // ฟอนต์พื้นฐาน
            LoadingScreen screen = ShopSceneBuilder.BuildSamLoading(canvas.transform, font, "Returning to the shop..."); // หน้าโหลดแซมวิ่ง
            SetRefs(loop, ("returnLoading", screen)); // ผูกเข้าลูปเกม
            SetString(loop, "returnLoadingLabel", "Returning to the shop..."); // ข้อความใต้แซม
        }

        /// <summary>ใส่หน้าโหลดกลับร้านให้ฉากแมพที่มีอยู่แล้ว โดยไม่ต้องสร้างฉากใหม่ทั้งหมด</summary>
        [MenuItem("Weather For Sale/Add Return-to-Shop Loading to Map Scenes")] // เมนูใส่หน้าโหลดกลับร้าน
        public static void AddReturnLoadingToMapScenes() // ใส่หน้าโหลดให้ทุกฉากแมพ
        {
            foreach (string name in new[] { "Obby_Rainforest", "Obby_Valley", "Obby_Desert", "Obby_Glacier" }) // ทุกแมพ
            {
                var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/" + name + ".unity"); // เปิดฉาก
                GameLoopController loop = Object.FindAnyObjectByType<GameLoopController>(); // ลูปเกม
                GameObject canvasGo = GameObject.Find("ObbyCanvas"); // Canvas ของด่าน
                if (loop == null || canvasGo == null) { Debug.LogWarning("[ObbyTestSceneBuilder] " + name + ": no GameLoop or ObbyCanvas."); continue; } // ไม่ครบก็ข้าม
                AddReturnLoading(canvasGo.GetComponent<Canvas>(), loop); // ใส่หน้าโหลด
                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene); // จดว่าแก้แล้ว
                UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene); // บันทึกฉาก
                Debug.Log("[ObbyTestSceneBuilder] Return-to-shop loading added to " + name + "."); // บันทึก
            }
        }

        [MenuItem("Weather For Sale/Build Map Obby Scenes")] // เมนูสร้างฉากของทุกแมพ
        public static void BuildMapsFromMenu() // สร้างทุกแมพจากเมนู
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; // ผู้ใช้ยกเลิกการบันทึกฉากเดิม
            BuildMaps(); // สร้างทุกแมพ
        }

        /// <summary>
        /// Builds one obby scene per map (level 1 and 2 merged) with the <see cref="WeatherForSale.Core.GameLoopController"/>
        /// and the in-place suction (<see cref="SuctionStageBuilder"/>). Also callable from batch mode. The scenes are
        /// appended to the Build Settings (the Shop stays scene 0); the retired per-level scenes and the retired Suction
        /// scene are taken out. MapCatalog scene names and GameLoopConfig.levelsPerMap (1) are brought in line.
        /// </summary>
        public static void BuildMaps() // สร้างฉากของทุกแมพ
        {
            foreach (ObbyTheme theme in MapThemes) // วนทุกแมพ
            {
                foreach (string retired in theme.RetiredLevelScenePaths) RemoveFromBuildSettings(retired); // เอาฉากเก่าออกจาก Build Settings
            }
            foreach (ObbyTheme theme in MapThemes) Build(theme); // สร้างฉากของแต่ละแมพ
            RemoveFromBuildSettings(RetiredSuctionScenePath); // เอาฉากดูดเก่าออก
            SyncLoopAssets(); // ปรับข้อมูลลูปเกมให้ตรง
        }

        /// <summary>Points every MapCatalog entry at its map's merged scene and sets one obby level per map.</summary>
        private static void SyncLoopAssets() // ปรับรายการแมพและค่าลูปเกม
        {
            MapCatalog catalog = AssetDatabase.LoadAssetAtPath<MapCatalog>(MapCatalogPath); // โหลดรายการแมพ
            if (catalog != null && catalog.maps != null) // มีรายการแมพ
            {
                foreach (MapEntry entry in catalog.maps) // วนทุกแมพในรายการ
                {
                    if (entry == null) continue; // ข้ามช่องว่าง
                    foreach (ObbyTheme theme in MapThemes) // หาธีมที่ตรงกัน
                    {
                        if (theme.MapId == entry.id) entry.sceneName = theme.SceneName; // ชี้ไปที่ฉากที่รวมแล้ว
                    }
                }
                EditorUtility.SetDirty(catalog); // บอกว่าไฟล์เปลี่ยน
            }
            else // ไม่มีรายการแมพ
            {
                Debug.LogWarning("[ObbyTestSceneBuilder] " + MapCatalogPath + " not found; run Build Shop Scene, then Build Map Obby Scenes again."); // เตือนให้สร้างร้านก่อน
            }

            GameLoopConfig loopConfig = GetOrCreateAsset<GameLoopConfig>(LoopConfigPath); // โหลดหรือสร้างค่าลูปเกม
            loopConfig.levelsPerMap = 1; // แต่ละแมพมีด่านเดียว (ด่านที่รวมแล้ว)
            EditorUtility.SetDirty(loopConfig); // บอกว่าไฟล์เปลี่ยน
            AssetDatabase.SaveAssets(); // บันทึกไฟล์
        }

        /// <summary>Batch-mode entry point for <see cref="BuildMaps"/> (<c>-executeMethod</c>). Exits non-zero on failure.</summary>
        public static void BuildMapsFromCommandLine() => RunOrExit(BuildMaps); // สร้างทุกแมพจากคำสั่ง

        /// <summary>Batch-mode entry point (<c>-executeMethod</c>). Exits non-zero on failure.</summary>
        public static void BuildFromCommandLine() => RunOrExit(() => Build(TestTheme)); // สร้างด่านทดสอบจากคำสั่ง

        private static void RunOrExit(System.Action build) // รันงานสร้าง ถ้าพังให้ปิด Unity พร้อมรหัสผิดพลาด
        {
            try // ลองรัน
            {
                build(); // รันงานสร้าง
            }
            catch (System.Exception e) // เกิดข้อผิดพลาด
            {
                Debug.LogException(e); // แสดงข้อผิดพลาด
                EditorApplication.Exit(1); // ปิดพร้อมรหัส 1
            }
        }

        private static void Build(ObbyTheme theme) // สร้างฉากด่านหนึ่งฉาก
        {
            EnsureFolder("Assets/Data"); // สร้างโฟลเดอร์ Data
            EnsureFolder("Assets/Data/Shop"); // สร้างโฟลเดอร์ Shop
            EnsureFolder("Assets/Data/Suction"); // สร้างโฟลเดอร์ Suction
            EnsureFolder("Assets/Scenes"); // สร้างโฟลเดอร์ Scenes
            EnsureFolder("Assets/Materials"); // สร้างโฟลเดอร์ Materials
            EnsureFolder(MaterialFolder); // สร้างโฟลเดอร์ Material ของด่าน

            // NewScene(Single) unloads unused assets, so every asset is loaded AFTER it (else they become null).
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // ฉากเปล่าใหม่

            ObbyLevelConfig config = GetOrCreateConfig(theme.ConfigPath, theme.SourceConfigPath, theme.TimeFactor, // โหลดหรือสร้างค่าปรับแต่งด่าน
                theme.Level > 0 ? theme.LevelPartConfigPaths : null); // แมพจริงรวมค่าจากด่าน 1 และ 2 เก่า
            float mirror = theme.MirrorX ? -1f : 1f; // ตัวคูณกลับซ้ายขวา

            string prefix = theme.Id == TestTheme.Id ? "Obby_" : "Obby_" + theme.Id + "_"; // คำนำหน้าชื่อ Material
            Material platformMat = GetOrCreateMaterial(prefix + "Platform", theme.Platform); // Material แท่น
            Material startMat = GetOrCreateMaterial(prefix + "Start", theme.Start); // Material จุดเริ่ม
            Material checkpointMat = GetOrCreateMaterial("Obby_Checkpoint", CheckpointColor); // Material จุดเซฟ
            Material finishMat = GetOrCreateMaterial("Obby_Finish", FinishColor); // Material เส้นชัย
            Material lavaMat = GetOrCreateMaterial(prefix + theme.HazardName, theme.Hazard); // Material สิ่งอันตราย
            Material playerMat = GetOrCreateMaterial("Obby_Player", PlayerColor); // Material ตัวแทนผู้เล่น
            Material whiteMat = GetOrCreateMaterial("Obby_White", Color.white); // Material สีขาว

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; // แสงรอบตัวแบบสีเดียว
            RenderSettings.ambientLight = theme.Ambient; // สีแสงรอบตัว

            // Light
            GameObject lightGo = new GameObject("Directional Light"); // แสงแดด
            Light light = lightGo.AddComponent<Light>(); // เพิ่มไฟ
            light.type = LightType.Directional; // ไฟแบบทิศทาง
            light.intensity = 1.1f; // ความสว่าง
            light.color = theme.Sun; // สีแดด
            light.shadows = LightShadows.Soft; // เงาขอบนุ่ม (มือถือจะใช้เงาแข็ง)
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f); // มุมแสงแดด

            // Level geometry
            GameObject levelRoot = new GameObject("Level"); // รากของฉากด่าน

            GameObject startPlatform = CreatePlatform("StartPad", new PlatformSpec("StartPad", 0f, 0f, 0f, 6f, 6f), startMat, levelRoot.transform); // แท่นจุดเริ่ม

            // Story 004: a map scene is its level 1 and level 2 merged; anything without a layout keeps the starter stones.
            MapLevelBuilder.Result layout = null; // ผลการสร้างด่านจริง (ถ้ามี)
            var layoutInputs = new MapLevelBuilder.Inputs // ข้อมูลที่ส่งให้ตัวสร้างด่าน
            {
                Root = levelRoot.transform, // รากของด่าน
                PlatformMaterial = platformMat, // Material แท่น
                StartMaterial = startMat, // Material จุดเริ่ม
                CheckpointMaterial = checkpointMat, // Material จุดเซฟ
                FinishMaterial = finishMat, // Material เส้นชัย
                WhiteMaterial = whiteMat, // Material สีขาว
            };
            if (theme.Level > 0 && MapLevelBuilder.HasMergedLayout(theme.Id)) // แมพที่มีด่านรวม
                layout = MapLevelBuilder.BuildMerged(theme.Id, layoutInputs); // สร้างด่านรวม
            else if (MapLevelBuilder.HasLayout(theme.Id, theme.Level)) // มีด่านเดี่ยว
                layout = MapLevelBuilder.Build(theme.Id, theme.Level, layoutInputs); // สร้างด่านเดี่ยว

            Checkpoint[] checkpoints; // จุดเซฟทั้งหมด
            FinishTrigger finish; // เส้นชัย
            Vector3 finishTop; // กลางผิวบนของแท่นเส้นชัย
            float hazardTopY = theme.HazardTopY; // ความสูงผิวอันตราย
            float suctionSpotYaw = SuctionSpotYaw; // ทิศตอนดูด
            if (layout != null) // มีด่านจริง
            {
                suctionSpotYaw = layout.SuctionSpotYaw; // ใช้ทิศจากด่าน
                checkpoints = layout.Checkpoints.ToArray(); // จุดเซฟจากด่าน
                finish = layout.Finish; // เส้นชัยจากด่าน
                finishTop = layout.FinishTop; // ผิวบนเส้นชัยจากด่าน
                hazardTopY = layout.HazardTopY; // ความสูงอันตรายจากด่าน
            }
            else // ไม่มีด่านจริง ใช้ก้อนหินเริ่มต้น
            {
                foreach (PlatformSpec spec in Stones) // วนทุกก้อนหิน
                {
                    PlatformSpec placed = spec; // คัดลอกข้อมูล
                    placed.X *= mirror; // กลับซ้ายขวาถ้าต้องการ
                    CreatePlatform(spec.Name, placed, platformMat, levelRoot.transform); // สร้างก้อนหิน
                }

                Checkpoint cp1 = CreateCheckpoint("Checkpoint_1", new PlatformSpec("Checkpoint_1", 12.5f * mirror, 1f, 15.5f, 5f, 5f), checkpointMat, levelRoot.transform); // จุดเซฟที่ 1
                Checkpoint cp2 = CreateCheckpoint("Checkpoint_2", new PlatformSpec("Checkpoint_2", 0f, 3f, 29.5f, 5f, 5f), checkpointMat, levelRoot.transform); // จุดเซฟที่ 2
                finish = CreateFinish(new PlatformSpec("FinishPad", 9f * mirror, 5.5f, 46f, 5f, 5f), finishMat, whiteMat, levelRoot.transform); // เส้นชัย
                checkpoints = new[] { cp1, cp2 }; // รวมจุดเซฟ
                finishTop = new Vector3(9f * mirror, 5.5f, 46f); // ผิวบนเส้นชัย
            }

            // Hazard (lava, river, chasm, quicksand or ice water): a trigger slab well below the platforms.
            GameObject lava = GameObject.CreatePrimitive(PrimitiveType.Cube); // แผ่นอันตราย
            lava.name = theme.HazardName + "_KillVolume"; // ตั้งชื่อ
            lava.transform.SetParent(levelRoot.transform, false); // ใส่ไว้ใต้รากด่าน
            float hazardSize = hazardTopY < -20f ? 700f : 200f; // เหวลึกต้องกว้างถึงขอบฟ้า
            if (layout != null) // มีด่านจริง
            {
                Bounds course = layout.CourseBounds; // ขอบเขตของด่าน
                lava.transform.position = new Vector3(course.center.x, hazardTopY - 5f, course.center.z); // วางกลางด่าน
                hazardSize = Mathf.Max(hazardSize, Mathf.Max(course.size.x, course.size.z) + HazardMargin * 2f); // ให้ใหญ่เลยปลายด่าน
            }
            else // ด่านทดสอบ
            {
                lava.transform.position = new Vector3(5f * mirror, hazardTopY - 5f, 25f); // วางใต้ก้อนหิน
            }
            lava.transform.localScale = new Vector3(hazardSize, 10f, hazardSize); // ขนาดแผ่นอันตราย
            lava.GetComponent<MeshRenderer>().sharedMaterial = lavaMat; // ใส่ Material
            lava.GetComponent<BoxCollider>().isTrigger = true; // ให้ทะลุได้แต่ตรวจการชน
            KillVolume killVolume = lava.AddComponent<KillVolume>(); // ตกแล้วตาย
            KillVolume upperKillVolume = null; // แผ่นอันตรายชั้นบน (ถ้ามี)
            if (layout != null && layout.Level2Lift > 0f) // ด่าน 2 ถูกยกสูงขึ้น
            {
                // A second slab at level 2's raised height, from where it begins to past its far end.
                GameObject upper = Object.Instantiate(lava, lava.transform.parent); // คัดลอกแผ่นอันตราย
                upper.name = theme.HazardName + "_KillVolume_Level2"; // ตั้งชื่อ
                float startZ = layout.Level2StartZ; // จุดเริ่มด่าน 2
                float endZ = layout.CourseBounds.max.z + HazardMargin; // เลยปลายด่าน
                upper.transform.position = new Vector3(lava.transform.position.x, lava.transform.position.y + layout.Level2Lift, (startZ + endZ) * 0.5f); // วางสูงขึ้นตามด่าน 2
                upper.transform.localScale = new Vector3(hazardSize, 10f, Mathf.Max(1f, endZ - startZ)); // ยาวตั้งแต่ต้นถึงปลายด่าน 2
                upperKillVolume = upper.GetComponent<KillVolume>(); // เก็บไว้ผูก
            }

            // Spawn point
            GameObject startPoint = new GameObject("StartPoint"); // จุดเกิด
            startPoint.transform.SetParent(levelRoot.transform, false); // ใส่ไว้ใต้รากด่าน
            startPoint.transform.position = new Vector3(0f, 0f, -1f); // ตำแหน่งจุดเกิด

            // Camera
            GameObject camGo = new GameObject("Main Camera"); // กล้องหลัก
            camGo.tag = "MainCamera"; // แท็กกล้องหลัก
            Camera cam = camGo.AddComponent<Camera>(); // เพิ่มกล้อง
            cam.clearFlags = CameraClearFlags.SolidColor; // พื้นหลังสีเดียว
            cam.backgroundColor = theme.Sky; // สีท้องฟ้า
            cam.nearClipPlane = 0.1f; // ระยะใกล้สุดที่เห็น
            cam.farClipPlane = hazardTopY < -20f ? 450f : 250f; // ระยะไกลสุด (เหวลึกเห็นไกลกว่า)
            camGo.AddComponent<AudioListener>(); // ตัวรับเสียง
            ThirdPersonCamera thirdPersonCamera = camGo.AddComponent<ThirdPersonCamera>(); // กล้องตามหลังผู้เล่น
            StoryTimeOfDay timeOfDay = new GameObject("TimeOfDay").AddComponent<StoryTimeOfDay>(); // เวลาของวันตามลูกค้า (เช้า กลางวัน บ่าย เย็น)
            SetRefs(timeOfDay, ("session", GetOrCreateAsset<ShopSession>(ShopSessionPath)), ("modeState", FrontEndSceneBuilder.GetOrCreateModeState()), ("sun", light), ("viewCamera", cam)); // ผูกข้อมูลรอบเล่น แดด และกล้อง
            if (theme.Id == "Rainforest") SetProperty(timeOfDay, "keepSkyColour", p => p.boolValue = true); // ป่าฝนฟ้าหม่นเทาทั้งวัน

            // Player
            GameObject playerGo = new GameObject("Player"); // ผู้เล่น
            playerGo.transform.position = startPoint.transform.position + Vector3.up * config.respawnHeightOffset; // เกิดเหนือจุดเกิด
            CharacterController cc = playerGo.AddComponent<CharacterController>(); // ตัวควบคุมการเดิน
            cc.height = SamHeight; // ความสูง
            cc.radius = 0.3f; // รัศมี
            cc.center = new Vector3(0f, SamHeight * 0.5f, 0f); // จุดกลางลำตัว
            cc.stepOffset = 0.3f; // ก้าวขึ้นขั้นได้สูงสุด
            cc.slopeLimit = 50f; // เดินขึ้นเนินได้ชันสุด
            // A kinematic Rigidbody guarantees trigger callbacks reach the checkpoint / finish / hazard volumes.
            Rigidbody body = playerGo.AddComponent<Rigidbody>(); // เพิ่ม Rigidbody
            body.isKinematic = true; // ไม่ให้ฟิสิกส์ขยับ
            body.useGravity = false; // ไม่ใช้แรงโน้มถ่วงของฟิสิกส์
            PlayerController player = playerGo.AddComponent<PlayerController>(); // สคริปต์ควบคุมผู้เล่น

            AddPlayerVisual(playerGo, player, playerMat, whiteMat); // ใส่โมเดลแซม

            SetRefs(player, ("config", config), ("cameraReference", camGo.transform)); // ผูกค่าให้ผู้เล่น
            SetRefs(thirdPersonCamera, ("config", config), ("target", playerGo.transform)); // ผูกค่าให้กล้อง
            camGo.transform.position = playerGo.transform.position + new Vector3(0f, 4f, -7f); // วางกล้องหลังผู้เล่น
            camGo.transform.LookAt(playerGo.transform.position + Vector3.up * 1.5f); // หันกล้องมองผู้เล่น

            // Level manager
            GameObject managerGo = new GameObject("LevelManager"); // ตัวจัดการด่าน
            ObbyLevelManager manager = managerGo.AddComponent<ObbyLevelManager>(); // เพิ่มสคริปต์จัดการด่าน
            SetRefs(manager, // ผูกค่าให้ตัวจัดการด่าน
                ("config", config), // ค่าปรับแต่ง
                ("player", player), // ผู้เล่น
                ("playerCamera", thirdPersonCamera), // กล้อง
                ("startPoint", startPoint.transform), // จุดเกิด
                ("finish", finish)); // เส้นชัย
            var checkpointRefs = new List<Object>(checkpoints); // รายการจุดเซฟ
            var killRefs = new List<Object> { killVolume }; // แผ่นอันตรายหลัก แล้วตามด้วยกับดักทั้งหมด
            if (upperKillVolume != null) killRefs.Add(upperKillVolume); // แผ่นอันตรายชั้นบน
            if (layout != null) killRefs.AddRange(layout.Hazards); // กับดักของด่าน
            SetRefArray(manager, "checkpoints", checkpointRefs.ToArray()); // ผูกจุดเซฟ
            SetRefArray(manager, "killVolumes", killRefs.ToArray()); // ผูกสิ่งอันตราย

            // EventSystem (Input System UI module)
            GameObject esGo = new GameObject("EventSystem"); // ระบบรับการกด UI
            EventSystem eventSystem = esGo.AddComponent<EventSystem>(); // เพิ่ม EventSystem
            eventSystem.pixelDragThreshold = 1; // ให้การลากจอยสติ๊กตอบสนองทันที
            InputSystemUIInputModule uiModule = esGo.AddComponent<InputSystemUIInputModule>(); // ตัวรับปุ่มของ Input System
            if (uiModule.actionsAsset == null) uiModule.AssignDefaultActions(); // ใช้ปุ่มเริ่มต้นถ้ายังไม่มี

            bool inLoop = theme.Level > 0; // ด่านนี้อยู่ในลูปเกมไหม
            bool hasSuction = inLoop; // ฉากแมพจบด้วยการดูดในที่
            ObbyUiRefs ui = BuildUi(manager, config, player, thirdPersonCamera, inLoop, hasSuction); // สร้าง UI
            Button completeButton = hasSuction ? null : ui.CompleteButton; // ปุ่มไปต่อ (ไม่มีถ้ามีการดูด)

            // Story 003: map levels are part of the shop -> level -> suction loop.
            if (inLoop) // อยู่ในลูปเกม
            {
                GameObject loopGo = new GameObject("GameLoop"); // ตัวควบคุมลูปเกม
                GameLoopController loop = loopGo.AddComponent<GameLoopController>(); // เพิ่มสคริปต์ลูปเกม
                SetRefs(loop, // ผูกค่าให้ลูปเกม
                    ("config", GetOrCreateAsset<GameLoopConfig>(LoopConfigPath)), // ค่าลูปเกม
                    ("session", GetOrCreateAsset<ShopSession>(ShopSessionPath)), // ข้อมูลรอบการเล่น
                    ("progress", GetOrCreateAsset<WeatherForSale.Progress.ProgressService>(ProgressServicePath)), // ความคืบหน้า
                    ("modeState", FrontEndSceneBuilder.GetOrCreateModeState()), // โหมดเกม
                    ("catalog", LoadAssetOrWarn<MapCatalog>(MapCatalogPath)), // รายการแมพ
                    ("strings", GetOrCreateAsset<SuctionStrings>(SuctionStringsPath)), // ข้อความ
                    ("level", manager), // ตัวจัดการด่าน
                    ("nextButton", completeButton), // ปุ่มไปต่อ
                    ("nextButtonLabel", completeButton != null ? completeButton.GetComponentInChildren<Text>(true) : null)); // ข้อความบนปุ่มไปต่อ
                SetInt(loop, "levelIndex", theme.Level); // เลขด่าน
                SetString(loop, "sceneMapId", theme.MapId); // รหัสแมพ
                AddReturnLoading(ui.Canvas.GetComponent<Canvas>(), loop); // หน้าโหลด "กำลังกลับร้าน" หลัง Stage Complete

                if (hasSuction) // มีการดูดท้ายด่าน
                {
                    SuctionStage stage = SuctionStageBuilder.Build(new SuctionStageBuilder.StageInputs // สร้างด่านดูด
                    {
                        Canvas = ui.Canvas, // Canvas ของด่าน
                        SpotPosition = new Vector3(finishTop.x, finishTop.y, finishTop.z - SuctionSpotBeforeFinish), // บนแท่นเส้นชัย
                        SpotYaw = suctionSpotYaw, // ทิศตอนดูด
                        MapId = theme.MapId, // รหัสแมพ
                        Player = player, // ผู้เล่น
                        FollowCamera = thirdPersonCamera, // กล้องตามตัว
                        ViewCamera = camGo.transform, // กล้องฉาก
                        Loop = loop, // ลูปเกม
                        HideDuringSuction = ui.HideDuringSuction, // HUD ที่ซ่อนตอนดูด
                    });
                    SetRefs(loop, ("suctionStage", stage)); // ผูกด่านดูดให้ลูปเกม
                }
            }

            EditorSceneManager.MarkSceneDirty(scene); // บอกว่าฉากเปลี่ยน
            EditorSceneManager.SaveScene(scene, theme.ScenePath); // บันทึกฉาก
            AddToBuildSettings(theme.ScenePath); // ใส่ฉากใน Build Settings
            AssetDatabase.SaveAssets(); // บันทึกไฟล์ทั้งหมด
            AssetDatabase.Refresh(); // รีเฟรชไฟล์

            Debug.Log("[ObbyTestSceneBuilder] Built " + theme.ScenePath + " with config " + theme.ConfigPath // แจ้งว่าสร้างเสร็จ
                      + " (startPad=" + startPlatform.name + ")."); // พร้อมชื่อแท่นเริ่ม
        }

        // ------------------------------------------------------------------ level pieces

        internal static GameObject CreatePlatform(string name, PlatformSpec spec, Material material, Transform parent) // สร้างแท่นกล่อง
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube); // กล่อง
            go.name = name; // ตั้งชื่อ
            go.transform.SetParent(parent, false); // ใส่ไว้ใต้พ่อ
            go.transform.position = new Vector3(spec.X, spec.TopY - 0.5f, spec.Z); // ให้ผิวบนอยู่ที่ TopY
            go.transform.localScale = new Vector3(spec.SizeX, 1f, spec.SizeZ); // ขนาดแท่น หนา 1 เมตร
            go.GetComponent<MeshRenderer>().sharedMaterial = material; // ใส่ Material
            return go; // คืนแท่น
        }

        private static GameObject CreateTriggerChild(string name, GameObject platform, PlatformSpec spec) // สร้างกล่องตรวจจับเหนือแท่น
        {
            GameObject trigger = new GameObject(name + "_Trigger"); // วัตถุตรวจจับ
            trigger.transform.SetParent(platform.transform, false); // ใส่ไว้ใต้แท่น
            trigger.transform.position = new Vector3(spec.X, spec.TopY, spec.Z); // วางที่ผิวบนแท่น
            trigger.transform.rotation = Quaternion.identity; // ไม่หมุน

            BoxCollider box = trigger.AddComponent<BoxCollider>(); // กล่องชน
            box.isTrigger = true; // ใช้ตรวจจับอย่างเดียว
            // Slightly smaller than the pad, 3 m tall above the surface (compensates the parent's scale).
            Vector3 parentScale = platform.transform.localScale; // ขนาดของแท่นพ่อ
            box.size = new Vector3((spec.SizeX - 0.4f) / parentScale.x, 3f / parentScale.y, (spec.SizeZ - 0.4f) / parentScale.z); // ขนาดกล่องตรวจจับ
            box.center = new Vector3(0f, 1.5f / parentScale.y, 0f); // อยู่เหนือผิวแท่น
            return trigger; // คืนวัตถุตรวจจับ
        }

        internal static Checkpoint CreateCheckpoint(string name, PlatformSpec spec, Material material, Transform parent) // สร้างแท่นจุดเซฟ
        {
            GameObject platform = CreatePlatform(name, spec, material, parent); // แท่น
            GameObject trigger = CreateTriggerChild(name, platform, spec); // กล่องตรวจจับ
            Checkpoint checkpoint = trigger.AddComponent<Checkpoint>(); // สคริปต์จุดเซฟ
            SetRefs(checkpoint, ("tintRenderer", platform.GetComponent<MeshRenderer>())); // แท่นที่เปลี่ยนสีเมื่อเซฟ
            return checkpoint; // คืนจุดเซฟ
        }

        internal static FinishTrigger CreateFinish(PlatformSpec spec, Material padMaterial, Material whiteMat, Transform parent) // สร้างแท่นเส้นชัยพร้อมธง
        {
            GameObject platform = CreatePlatform("FinishPad", spec, padMaterial, parent); // แท่น
            GameObject trigger = CreateTriggerChild("FinishPad", platform, spec); // กล่องตรวจจับ
            FinishTrigger finish = trigger.AddComponent<FinishTrigger>(); // สคริปต์เส้นชัย

            // Simple flag so the goal is visible from a distance.
            CreateVisual(PrimitiveType.Cylinder, "FinishPole", parent, new Vector3(spec.X, spec.TopY + 2.5f, spec.Z), new Vector3(0.2f, 2.5f, 0.2f), whiteMat, true); // เสาธง
            CreateVisual(PrimitiveType.Cube, "FinishFlag", parent, new Vector3(spec.X + 0.8f, spec.TopY + 4.2f, spec.Z), new Vector3(1.4f, 0.9f, 0.1f), padMaterial, true); // ผืนธง
            return finish; // คืนเส้นชัย
        }

        /// <summary>A primitive for looks only (collider removed), placed at a world or local position.</summary>
        private static GameObject CreateVisual(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Material material, bool world) // สร้างรูปทรงไว้ดูอย่างเดียว
        {
            GameObject go = GameObject.CreatePrimitive(type); // รูปทรงพื้นฐาน
            go.name = name; // ตั้งชื่อ
            Object.DestroyImmediate(go.GetComponent<Collider>()); // เอาตัวชนออก
            go.transform.SetParent(parent, false); // ใส่ไว้ใต้พ่อ
            if (world) go.transform.position = position; // วางตำแหน่งในโลก
            else go.transform.localPosition = position; // วางตำแหน่งเทียบกับพ่อ
            go.transform.localScale = scale; // ขนาด
            go.GetComponent<MeshRenderer>().sharedMaterial = material; // ใส่ Material
            return go; // คืนวัตถุ
        }

        // ------------------------------------------------------------------ UI

        /// <summary>Pieces of the obby UI the loop and the suction stage need.</summary>
        private struct ObbyUiRefs // ชิ้น UI ที่ลูปเกมและการดูดต้องใช้
        {
            public Transform Canvas; // Canvas ของด่าน
            public Button CompleteButton; // ปุ่มบนหน้าผ่านด่าน
            public GameObject[] HideDuringSuction; // HUD ที่ซ่อนตอนดูด
        }

        /// <summary>A sprite from the game UI sheet (Assets/Art/UI/Sheet/NAME.png), or null.</summary>
        internal const string JoystickRingPath = "Assets/Art/UI/Controls/JoystickRing.png"; // วงนอกจอยใสสีทอง
        internal const string JoystickThumbPath = "Assets/Art/UI/Controls/JoystickThumb.png"; // หัวจอยใสสีทอง

        internal static Sprite LoadSheetSprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Sheet/" + name + ".png"); // โหลด Sprite จากชีต UI

        /// <summary>
        /// Builds the HUD, touch controls and panels. When <paramref name="inLoop"/> is true the Level Complete panel's
        /// button is left for the GameLoopController (Next) instead of the HUD's restart. When <paramref name="hasSuction"/>
        /// is true the Level Complete panel is not shown at all (the suction starts in place instead).
        /// </summary>
        private static ObbyUiRefs BuildUi(ObbyLevelManager manager, ObbyLevelConfig config, PlayerController player, ThirdPersonCamera cam, bool inLoop, bool hasSuction) // สร้าง UI ของด่าน
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); // ฟอนต์พื้นฐาน
            Sprite knobSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd"); // Sprite วงกลมพื้นฐาน

            GameObject canvasGo = new GameObject("ObbyCanvas", typeof(RectTransform)); // Canvas ของด่าน
            Canvas canvas = canvasGo.AddComponent<Canvas>(); // เพิ่ม Canvas
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; // วาดทับจอ
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>(); // ปรับขนาดตามจอ
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; // ย่อขยายตามขนาดจอ
            scaler.referenceResolution = new Vector2(1920f, 1080f); // ความละเอียดอ้างอิง
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; // เทียบความกว้างหรือสูง
            scaler.matchWidthOrHeight = 0.5f; // เทียบทั้งสองอย่างเท่ากัน
            canvasGo.AddComponent<GraphicRaycaster>(); // รับการคลิก UI
            ObbyHud hud = canvasGo.AddComponent<ObbyHud>(); // สคริปต์ HUD

            // --- Touch controls (drawn first = behind the HUD and panels)
            RectTransform pad = CreateRect("TouchControls", canvasGo.transform); // ปุ่มสัมผัส
            Stretch(pad); // เต็มจอ
            Image padImage = pad.gameObject.AddComponent<Image>(); // พื้นรับการแตะ
            padImage.color = new Color(0f, 0f, 0f, 0f); // โปร่งใส
            padImage.raycastTarget = false; // TouchControls เปิดเองบนเครื่องจอสัมผัส
            TouchControls touch = pad.gameObject.AddComponent<TouchControls>(); // สคริปต์ปุ่มสัมผัส

            RectTransform visuals = CreateRect("Visuals", pad); // ภาพของปุ่มสัมผัส
            Stretch(visuals); // เต็มจอ
            visuals.gameObject.SetActive(false); // ซ่อนไว้ ขึ้นเองเฉพาะเครื่องจอสัมผัส

            RectTransform stickBase = CreateRect("StickBase", visuals); // ฐานจอยสติ๊ก
            Place(stickBase, Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(240f, 260f), new Vector2(260f, 260f)); // มุมซ้ายล่าง ตรงข้ามปุ่มกระโดด
            // UI v2 controls from the sheet; the built-in knob when missing.
            Sprite baseSprite = AssetDatabase.LoadAssetAtPath<Sprite>(JoystickRingPath), stickSprite = AssetDatabase.LoadAssetAtPath<Sprite>(JoystickThumbPath); // วงจอยใสสีทอง (กรอบนอกอยู่กับที่ หัวจอยตามนิ้ว)
            Sprite jumpSprite = LoadSheetSprite("JumpBtn"), jumpPressed = LoadSheetSprite("JumpBtnPressed"); // ภาพปุ่มกระโดดปกติและตอนกด
            AddControlImage(stickBase, baseSprite, knobSprite, 1f, 0.25f); // ภาพฐานจอย (ความใสอยู่ในภาพแล้ว)

            RectTransform stickKnob = CreateRect("StickKnob", stickBase); // หัวจอยสติ๊ก
            SetCentered(stickKnob, new Vector2(130f, 130f)); // ขนาดหัวจอย
            AddControlImage(stickKnob, stickSprite, knobSprite, 1f, 0.6f); // ภาพหัวจอย (ความใสอยู่ในภาพแล้ว)

            RectTransform jump = CreateRect("JumpButton", visuals); // ปุ่มกระโดด
            Place(jump, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(-240f, 260f), new Vector2(240f, 240f)); // มุมขวาล่าง
            Image jumpImg = AddControlImage(jump, jumpSprite, knobSprite, 0.7f, 0.4f); // ภาพปุ่มกระโดด
            if (jumpSprite == null) // ไม่มีภาพปุ่ม
            {
                Text jumpLabel = CreateText("Label", jump, font, "JUMP", 48, TextAnchor.MiddleCenter, Color.white); // เขียนคำว่า JUMP แทน
                Stretch(jumpLabel.rectTransform); // เต็มปุ่ม
            }

            SetRefs(touch, // ผูกค่าให้ปุ่มสัมผัส
                ("player", player), // ผู้เล่น
                ("playerCamera", cam), // กล้อง
                ("visualsRoot", visuals.gameObject), // รากของภาพ
                ("stickBase", stickBase), // ฐานจอย
                ("stickKnob", stickKnob), // หัวจอย
                ("jumpButton", jump), // ปุ่มกระโดด
                ("jumpImage", jumpImg), // ภาพปุ่มกระโดด
                ("jumpPressedSprite", jumpPressed)); // ภาพตอนกดปุ่มกระโดด

            // --- HUD: small wooden timer plate (the same plate as the boss arena).
            RectTransform timerPlate = CreateRect("TimerPlate", canvasGo.transform); // ป้ายนาฬิกา
            Place(timerPlate, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -12f), TimerPlateSize); // กลางบนจอ
            Image timerPlateImage = timerPlate.gameObject.AddComponent<Image>(); // ภาพป้ายไม้
            timerPlateImage.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Sheet/CapsuleWood.png"); // Sprite ป้ายไม้แคปซูล
            timerPlateImage.type = Image.Type.Sliced; // ยืดแบบ 9-slice
            timerPlateImage.raycastTarget = false; // ไม่รับคลิก
            Text timerText = CreateText("TimerText", timerPlate, font, "0:00", TimerFontSize, TextAnchor.MiddleCenter, Color.white); // ตัวเลขเวลา
            Stretch(timerText.rectTransform); // เต็มป้าย
            timerText.fontStyle = FontStyle.Bold; // ตัวหนา
            timerText.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(2f, -2f); // เงาตัวอักษร

            Text checkpointPopup = CreateText("CheckpointPopup", canvasGo.transform, font, "Checkpoint!", 60, TextAnchor.UpperCenter, new Color(1f, 0.92f, 0.35f)); // ข้อความเด้งเมื่อถึงจุดเซฟ
            Place(checkpointPopup.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -124f), new Vector2(700f, 90f)); // ใต้นาฬิกา
            checkpointPopup.fontStyle = FontStyle.Bold; // ตัวหนา
            checkpointPopup.gameObject.AddComponent<Outline>().effectDistance = new Vector2(3f, -3f); // ขอบตัวอักษร

            // Top-right: the top-left corner holds the menu button (the same one as the shop).
            Text fallsText = CreateText("FallsText", canvasGo.transform, font, "Falls: 0", 44, TextAnchor.UpperRight, Color.white); // จำนวนครั้งที่ตก
            Place(fallsText.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-32f, -32f), new Vector2(500f, 70f)); // มุมขวาบน
            fallsText.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(2f, -2f); // เงาตัวอักษร

            // --- Glide control hint (bottom centre, only while gliding): a round key badge and a label per row
            RectTransform glideHint = CreateRect("GlideHint", canvasGo.transform); // คำแนะนำปุ่มตอนร่อน
            Place(glideHint, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(520f, 150f)); // กลางล่างจอ
            Text ascendKey = GlideHintRow(glideHint, "Ascend", font, knobSprite, 75f, out Text ascendLabel); // แถวปุ่มบินขึ้น
            Text descendKey = GlideHintRow(glideHint, "Descend", font, knobSprite, 0f, out Text descendLabel); // แถวปุ่มบินลง
            GlideControlsHint hint = glideHint.gameObject.AddComponent<GlideControlsHint>(); // สคริปต์คำแนะนำ
            var hintRoot = CreateRect("Rows", glideHint); // รากของแถวทั้งหมด
            Stretch(hintRoot); // เต็มกล่อง
            foreach (Transform row in new[] { ascendKey.transform.parent.parent, descendKey.transform.parent.parent }) row.SetParent(hintRoot, false); // ย้ายแถวเข้าไปในราก
            SetRefs(hint, ("player", player), ("root", hintRoot.gameObject), ("ascendKey", ascendKey), ("ascendLabel", ascendLabel), // ผูกค่าแถวบินขึ้น
                ("descendKey", descendKey), ("descendLabel", descendLabel)); // ผูกค่าแถวบินลง

            // --- Game Over panel
            RectTransform gameOver = CreatePanel("GameOverPanel", canvasGo.transform, null, new Color(0f, 0f, 0f, 0.6f)); // หน้าจอแพ้ (พื้นมืด)
            RectTransform goCard = CreateRect("Card", gameOver); // การ์ดไม้แบบเดียวกับหน้าบอส
            PlaceCentered(goCard, Vector2.zero, new Vector2(1000f, 617f)); // กลางจอ สัดส่วนเท่ารูป
            goCard.gameObject.AddComponent<Image>().sprite = LoadSheetSprite("PanelSmall"); // รูปกรอบไม้
            Text goTitle = CreateText("Title", goCard, font, "Game Over", 110, TextAnchor.MiddleCenter, new Color(1f, 0.4f, 0.35f)); // หัวข้อ Game Over
            PlaceCentered(goTitle.rectTransform, new Vector2(0f, 76f), new Vector2(860f, 160f)); // กลางพื้นที่เหนือปุ่ม
            goTitle.fontStyle = FontStyle.Bold; // ตัวหนา
            Button goButton = CreateWoodButton("RestartButton", goCard, font, "Try Again", new Vector2(0f, -114f)); // ปุ่มเริ่มใหม่ (ด่านปกติมีปุ่มเดียว)
            ((RectTransform)goButton.transform).sizeDelta = new Vector2(560f, 140f); // ขนาดเท่าปุ่มหน้าบอส
            gameOver.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- Level complete panel
            RectTransform complete = CreatePanel("LevelCompletePanel", canvasGo.transform, null, new Color(0f, 0f, 0f, 0.6f)); // หน้าจอผ่านด่าน (พื้นมืด)
            RectTransform cCard = CreateRect("Card", complete); // การ์ดไม้แบบเดียวกับหน้าบอส
            PlaceCentered(cCard, Vector2.zero, new Vector2(1000f, 617f)); // กลางจอ สัดส่วนเท่ารูป
            cCard.gameObject.AddComponent<Image>().sprite = LoadSheetSprite("PanelSmall"); // รูปกรอบไม้
            Text cTitle = CreateText("Title", cCard, font, "Level Complete!", 96, TextAnchor.MiddleCenter, new Color(0.35f, 0.7f, 0.3f)); // หัวข้อผ่านด่าน
            PlaceCentered(cTitle.rectTransform, new Vector2(0f, 110f), new Vector2(860f, 140f)); // ด้านบนของการ์ด
            cTitle.fontStyle = FontStyle.Bold; // ตัวหนา
            Text cSummary = CreateText("Summary", cCard, font, "", 48, TextAnchor.MiddleCenter, new Color(0.30f, 0.20f, 0.12f)); // สรุปผล สีน้ำตาลเข้ม
            PlaceCentered(cSummary.rectTransform, new Vector2(0f, -10f), new Vector2(820f, 120f)); // กลางการ์ด
            Button cButton = CreateWoodButton("PlayAgainButton", cCard, font, "Play Again", new Vector2(0f, -160f)); // ปุ่มเล่นอีกครั้ง
            ((RectTransform)cButton.transform).sizeDelta = new Vector2(560f, 140f); // ขนาดเท่าปุ่มหน้าบอส
            complete.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            SetRefs(hud, // ผูกค่าให้ HUD
                ("level", manager), // ตัวจัดการด่าน
                ("config", config), // ค่าปรับแต่ง
                ("timerText", timerText), // ตัวเลขเวลา
                ("checkpointPopupText", checkpointPopup), // ข้อความจุดเซฟ
                ("fallsText", fallsText), // จำนวนครั้งที่ตก
                ("gameOverPanel", gameOver.gameObject), // หน้าจอแพ้
                ("gameOverRestartButton", goButton), // ปุ่มเริ่มใหม่
                ("completePanel", hasSuction ? null : complete.gameObject), // หน้าผ่านด่าน (ไม่ใช้ถ้ามีการดูด)
                ("completeSummaryText", cSummary), // สรุปผล
                ("completeRestartButton", inLoop ? null : cButton)); // ปุ่มเล่นอีกครั้ง (ไม่ใช้ในลูปเกม)
            if (inLoop) cButton.gameObject.name = "NextButton"; // ในลูปเกมเป็นปุ่มถัดไป (ข้อความตั้งตอนเล่น)
            ShopSceneBuilder.AddPauseMenu(canvasGo.transform); // ปุ่มเมนูมุมซ้ายบนเหมือนในร้าน
            return new ObbyUiRefs // คืนชิ้น UI ที่ต้องใช้
            {
                Canvas = canvasGo.transform, // Canvas
                CompleteButton = cButton, // ปุ่มผ่านด่าน
                HideDuringSuction = new[] { timerPlate.gameObject, fallsText.gameObject, pad.gameObject }, // ไม่มีเวลาจำกัดตอนดูด
            };
        }

        /// <summary>Sets a touch-control image: the sheet sprite at <paramref name="alpha"/>, else the fallback at <paramref name="fallbackAlpha"/>.</summary>
        private static Image AddControlImage(RectTransform rt, Sprite sprite, Sprite fallback, float alpha, float fallbackAlpha) // ใส่ภาพของปุ่มสัมผัส
        {
            Image img = rt.gameObject.AddComponent<Image>(); // เพิ่ม Image
            img.sprite = sprite != null ? sprite : fallback; // ใช้ภาพจากชีตหรือภาพสำรอง
            img.color = new Color(1f, 1f, 1f, sprite != null ? alpha : fallbackAlpha); // ความโปร่งตามภาพที่ใช้
            img.preserveAspect = true; // คงสัดส่วน
            img.raycastTarget = false; // ไม่รับคลิก
            return img; // คืนภาพ
        }

        /// <summary>Anchors at <paramref name="anchor"/> with the given pivot, position and size.</summary>
        private static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size) // วาง UI ตามจุดยึดที่ระบุ
        {
            rt.anchorMin = rt.anchorMax = anchor; // จุดยึด
            rt.pivot = pivot; // จุดหมุน
            rt.anchoredPosition = position; // ตำแหน่ง
            rt.sizeDelta = size; // ขนาด
        }

        /// <summary>
        /// One glide hint row at <paramref name="y"/> (from the hint's bottom): a white round badge holding the key
        /// (dark text) and a white outlined label to its right. Returns the key text; the label comes out.
        /// </summary>
        private static Text GlideHintRow(RectTransform hint, string name, Font font, Sprite circle, float y, out Text label) // สร้างแถวคำแนะนำการร่อน
        {
            RectTransform row = CreateRect(name + "Row", hint); // แถว
            Place(row, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, y), new Vector2(520f, 66f)); // วางตามความสูงที่กำหนด

            RectTransform badge = CreateRect("Badge", row); // วงกลมใส่ปุ่ม
            Place(badge, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(60f, 0f), new Vector2(62f, 62f)); // ชิดซ้ายของแถว
            Image ring = badge.gameObject.AddComponent<Image>(); // ภาพวงกลม
            ring.sprite = circle; // Sprite วงกลม
            ring.color = new Color(1f, 1f, 1f, 0.95f); // สีขาว
            ring.raycastTarget = false; // ไม่รับคลิก
            Text key = CreateText("Key", badge, font, "", 34, TextAnchor.MiddleCenter, new Color(0.18f, 0.12f, 0.08f)); // ชื่อปุ่ม (ตัวอักษรเข้ม)
            Stretch(key.rectTransform); // เต็มวงกลม
            key.rectTransform.offsetMin = new Vector2(6f, 6f); // เว้นขอบล่างซ้าย
            key.rectTransform.offsetMax = new Vector2(-6f, -6f); // เว้นขอบบนขวา
            key.fontStyle = FontStyle.Bold; // ตัวหนา
            key.resizeTextMinSize = 12; // ขนาดเล็กสุด
            key.resizeTextMaxSize = 34; // ขนาดใหญ่สุด

            label = CreateText("Label", row, font, "", 38, TextAnchor.MiddleLeft, Color.white); // คำอธิบายปุ่ม
            Place(label.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(136f, 0f), new Vector2(380f, 60f)); // ทางขวาของวงกลม
            label.fontStyle = FontStyle.Bold; // ตัวหนา
            Outline outline = label.gameObject.AddComponent<Outline>(); // ขอบตัวอักษร
            outline.effectColor = new Color(0.12f, 0.08f, 0.05f, 0.9f); // สีขอบเข้ม
            outline.effectDistance = new Vector2(2f, -2f); // ความหนาขอบ
            return key; // คืนข้อความชื่อปุ่ม
        }

        internal static RectTransform CreateRect(string name, Transform parent) // สร้างวัตถุ UI เปล่า
        {
            GameObject go = new GameObject(name, typeof(RectTransform)); // วัตถุที่มี RectTransform
            go.transform.SetParent(parent, false); // ใส่ไว้ใต้พ่อ
            return (RectTransform)go.transform; // คืน RectTransform
        }

        internal static void Stretch(RectTransform rt) // ยืดให้เต็มพ่อ
        {
            rt.anchorMin = Vector2.zero; // ยึดมุมซ้ายล่าง
            rt.anchorMax = Vector2.one; // ยึดมุมขวาบน
            rt.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            rt.offsetMin = Vector2.zero; // ไม่เว้นขอบ
            rt.offsetMax = Vector2.zero; // ไม่เว้นขอบ
        }

        internal static void SetCentered(RectTransform rt, Vector2 size) // วางกลางพ่อด้วยขนาดที่กำหนด
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); // ยึดกลาง
            rt.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            rt.sizeDelta = size; // ขนาด
            rt.anchoredPosition = Vector2.zero; // อยู่ตรงกลาง
        }

        internal static void PlaceCentered(RectTransform rt, Vector2 position, Vector2 size) // วางกลางพ่อแล้วเลื่อนไป
        {
            SetCentered(rt, size); // วางกลางก่อน
            rt.anchoredPosition = position; // เลื่อนไปตำแหน่งที่ต้องการ
        }

        internal static Text CreateText(string name, Transform parent, Font font, string content, int size, TextAnchor anchor, Color color) // สร้างข้อความ
        {
            RectTransform rt = CreateRect(name, parent); // วัตถุใหม่
            Text text = rt.gameObject.AddComponent<Text>(); // เพิ่ม Text
            text.font = font; // ฟอนต์
            text.text = content; // ข้อความ
            text.fontSize = size; // ขนาดตัวอักษร
            text.alignment = anchor; // การจัดวาง
            text.color = color; // สี
            text.horizontalOverflow = HorizontalWrapMode.Overflow; // ล้นแนวนอนได้
            text.verticalOverflow = VerticalWrapMode.Overflow; // ล้นแนวตั้งได้
            text.raycastTarget = false; // ไม่รับคลิก
            return text; // คืนข้อความ
        }

        internal static RectTransform CreatePanel(string name, Transform parent, Sprite sprite, Color color) // สร้างแผงเต็มจอ
        {
            RectTransform rt = CreateRect(name, parent); // วัตถุใหม่
            Stretch(rt); // เต็มจอ
            Image img = rt.gameObject.AddComponent<Image>(); // เพิ่มภาพ
            img.sprite = sprite; // Sprite
            img.type = Image.Type.Sliced; // ยืดแบบ 9-slice
            img.color = color; // สี
            img.raycastTarget = true; // กันการแตะด้านหลังขณะแผงเปิด
            return rt; // คืนแผง
        }

        /// <summary>ปุ่มไม้ขอบทอง ตัวอักษรครีมขอบน้ำตาล (แบบหน้าผลบอส) ขนาด 400 x 130</summary>
        private static Button CreateWoodButton(string name, Transform parent, Font font, string label, Vector2 position) // สร้างปุ่มไม้
        {
            Button button = CreateButton(name, parent, LoadSheetSprite("BtnWoodA"), font, label, position, new Vector2(400f, 130f)); // ปุ่มพื้นฐาน
            var img = (Image)button.targetGraphic; // รูปของปุ่ม
            img.color = Color.white; // สีจริงของรูป
            img.pixelsPerUnitMultiplier = 0.57f; // ขอบหนาพอดีกับขนาดปุ่ม
            Text text = button.GetComponentInChildren<Text>(); // ข้อความบนปุ่ม
            text.color = new Color(1f, 0.95f, 0.78f); // สีครีม
            text.fontStyle = FontStyle.Bold; // ตัวหนา
            text.gameObject.AddComponent<Outline>().effectColor = new Color(0.36f, 0.18f, 0.07f, 1f); // ขอบสีน้ำตาล
            return button; // คืนปุ่ม
        }

        internal static Button CreateButton(string name, Transform parent, Sprite sprite, Font font, string label, Vector2 position, Vector2 size) // สร้างปุ่มมีข้อความ
        {
            RectTransform rt = CreateRect(name, parent); // วัตถุใหม่
            PlaceCentered(rt, position, size); // วางตำแหน่งและขนาด
            Image img = rt.gameObject.AddComponent<Image>(); // ภาพปุ่ม
            img.sprite = sprite; // Sprite
            img.type = Image.Type.Sliced; // ยืดแบบ 9-slice
            img.color = new Color(0.95f, 0.95f, 0.95f, 1f); // สีขาวนวล
            Button button = rt.gameObject.AddComponent<Button>(); // เพิ่มปุ่ม
            button.targetGraphic = img; // ภาพที่เปลี่ยนสีตอนกด
            Text text = CreateText("Label", rt, font, label, 56, TextAnchor.MiddleCenter, new Color(0.1f, 0.1f, 0.1f)); // ข้อความบนปุ่ม
            Stretch(text.rectTransform); // เต็มปุ่ม
            return button; // คืนปุ่ม
        }

        // ------------------------------------------------------------------ player visual

        /// <summary>
        /// Puts the rigged Sam model under the player with an Animator Controller (idle/walk/run blend + jump) driven by
        /// <see cref="PlayerAnimator"/>. Falls back to a capsule + facing marker when the Sam assets are missing.
        /// </summary>
        internal static void AddPlayerVisual(GameObject playerGo, PlayerController player, Material playerMat, Material whiteMat) // ใส่โมเดลแซมให้ผู้เล่น
        {
            GameObject samModel = AssetDatabase.LoadAssetAtPath<GameObject>(SamRigPath); // โหลดโมเดลแซม
            AnimatorController controller = samModel != null ? GetOrCreateSamController() : null; // สร้าง Animator Controller
            if (samModel == null || controller == null) // ไม่มีโมเดลหรือท่าทาง
            {
                Debug.LogWarning("[ObbyTestSceneBuilder] Sam model or clips missing under " + SamFolder + " — using the placeholder capsule."); // เตือนว่าใช้แคปซูลแทน
                AddPlaceholderBody(playerGo, playerMat, whiteMat); // ใส่ตัวแทนแคปซูล
                return; // จบ
            }

            var sam = (GameObject)PrefabUtility.InstantiatePrefab(samModel, playerGo.transform); // วางโมเดลแซมใต้ผู้เล่น
            sam.name = "Sam"; // ตั้งชื่อ
            // Rig root sits at the feet; drop it by the skin width so the feet touch the ground.
            CharacterController cc = playerGo.GetComponent<CharacterController>(); // ตัวควบคุมการเดิน
            sam.transform.localPosition = new Vector3(0f, cc != null ? -cc.skinWidth : 0f, 0f); // ลดลงเท่าความหนาผิว
            sam.transform.localRotation = Quaternion.identity; // ไม่หมุน
            Animator animator = sam.GetComponent<Animator>(); // หา Animator
            if (animator == null) animator = sam.AddComponent<Animator>(); // ไม่มีก็เพิ่ม
            animator.runtimeAnimatorController = controller; // ใส่ Controller
            animator.applyRootMotion = false; // ไม่ให้ท่าทางขยับตัวเอง
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate; // ขยับตลอดแม้อยู่นอกจอ

            sam.AddComponent<GlideHandsIK>(); // วางมือบนคานเครื่องร่อนตอนร่อน

            PlayerAnimator driver = playerGo.AddComponent<PlayerAnimator>(); // สคริปต์ส่งค่าให้ Animator
            SetRefs(driver, ("player", player), ("animator", animator)); // ผูกผู้เล่นและ Animator
        }

        private static void AddPlaceholderBody(GameObject playerGo, Material playerMat, Material whiteMat) // ตัวแทนแคปซูลเมื่อไม่มีโมเดล
        {
            CreateVisual(PrimitiveType.Capsule, "Body", playerGo.transform, new Vector3(0f, SamHeight * 0.5f, 0f), new Vector3(0.6f, SamHeight * 0.5f, 0.6f), playerMat, false); // ลำตัวแคปซูล
            CreateVisual(PrimitiveType.Cube, "FacingMarker", playerGo.transform, new Vector3(0f, SamHeight * 0.75f, 0.28f), new Vector3(0.25f, 0.2f, 0.3f), whiteMat, false); // จมูกบอกทิศที่หัน
        }

        /// <summary>
        /// Builds (or rebuilds) Sam.controller: a Locomotion blend tree on "Speed" (0 idle, 0.35 walk, 1 run) and a Jump
        /// state entered by the "Jump" trigger or by falling, left on landing. Returns null when any clip is missing.
        /// </summary>
        private static AnimatorController GetOrCreateSamController() // สร้าง Animator Controller ของแซม
        {
            TrimJumpClip(); // ตัดท่ากระโดดให้สั้นลง
            AnimationClip idle = LoadClip("Sam_Idle.fbx"); // ท่ายืน
            AnimationClip walk = LoadClip("Sam_Walk.fbx"); // ท่าเดิน
            AnimationClip run = LoadClip("Sam_Run.fbx"); // ท่าวิ่ง
            AnimationClip jump = LoadClip("Sam_Jump.fbx"); // ท่ากระโดด
            if (idle == null || walk == null || run == null || jump == null) return null; // ขาดท่าใดท่าหนึ่ง

            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(SamControllerPath) != null) // มีไฟล์เก่า
                AssetDatabase.DeleteAsset(SamControllerPath); // ลบทิ้ง สร้างใหม่ทุกครั้ง
            AnimatorController ac = AnimatorController.CreateAnimatorControllerAtPath(SamControllerPath); // สร้าง Controller ใหม่
            ac.AddParameter("Speed", AnimatorControllerParameterType.Float); // ความเร็ว
            ac.AddParameter("Grounded", AnimatorControllerParameterType.Bool); // ยืนบนพื้นไหม
            ac.AddParameter("VerticalSpeed", AnimatorControllerParameterType.Float); // ความเร็วแนวดิ่ง
            ac.AddParameter("Jump", AnimatorControllerParameterType.Trigger); // สั่งกระโดด

            AnimatorStateMachine sm = ac.layers[0].stateMachine; // State Machine ชั้นแรก
            AnimatorState locomotion = ac.CreateBlendTreeInController("Locomotion", out BlendTree tree, 0); // สถานะเคลื่อนที่
            tree.blendParameter = "Speed"; // ผสมท่าตามความเร็ว
            tree.useAutomaticThresholds = false; // กำหนดจุดผสมเอง
            tree.AddChild(idle, 0f); // ยืนที่ความเร็ว 0
            tree.AddChild(walk, 0.35f); // เดินที่ 0.35
            tree.AddChild(run, 1f); // วิ่งที่ 1
            sm.defaultState = locomotion; // สถานะเริ่มต้น

            AnimatorState jumpState = sm.AddState("Jump"); // สถานะกระโดด
            jumpState.motion = jump; // ใช้ท่ากระโดด
            jumpState.speed = JumpStateSpeed; // ความเร็วเล่น

            AddTransition(locomotion, jumpState, 0.05f, (AnimatorConditionMode.If, 0f, "Jump")); // เข้ากระโดดเมื่อกดกระโดด
            AddTransition(locomotion, jumpState, 0.15f, (AnimatorConditionMode.IfNot, 0f, "Grounded"), (AnimatorConditionMode.Less, -4f, "VerticalSpeed")); // เข้ากระโดดเมื่อตกจากที่สูง
            AddTransition(jumpState, locomotion, 0.1f, (AnimatorConditionMode.If, 0f, "Grounded"), (AnimatorConditionMode.Less, 0f, "VerticalSpeed")); // กลับมาเดินเมื่อลงพื้น

            // IK pass on the base layer: GlideHandsIK puts Sam's hands on the glider bar.
            AnimatorControllerLayer[] layers = ac.layers; // ชั้นทั้งหมด
            layers[0].iKPass = true; // เปิด IK ชั้นแรก
            ac.layers = layers; // ใส่ค่ากลับ

            EditorUtility.SetDirty(ac); // บอกว่าไฟล์เปลี่ยน
            AssetDatabase.SaveAssets(); // บันทึกไฟล์
            return ac; // คืน Controller
        }

        private static void AddTransition(AnimatorState from, AnimatorState to, float duration, params (AnimatorConditionMode mode, float threshold, string parameter)[] conditions) // เพิ่มการเปลี่ยนท่าแบบไม่รอจบท่า
        {
            AnimatorStateTransition t = from.AddTransition(to); // การเปลี่ยนสถานะ
            t.hasExitTime = false; // เปลี่ยนทันที ไม่รอจบท่า
            t.duration = duration; // เวลาผสมท่า
            foreach (var c in conditions) t.AddCondition(c.mode, c.threshold, c.parameter); // ใส่เงื่อนไขทั้งหมด
        }

        private static void TrimJumpClip() // ตัดช่วงท่ากระโดดในไฟล์นำเข้า
        {
            var importer = AssetImporter.GetAtPath(SamFolder + "Sam_Jump.fbx") as ModelImporter; // ตัวนำเข้าโมเดลท่ากระโดด
            if (importer == null) return; // ไม่มีไฟล์
            ModelImporterClipAnimation[] clips = importer.clipAnimations; // ท่าที่ตั้งไว้
            if (clips.Length == 0) clips = importer.defaultClipAnimations; // ไม่มีก็ใช้ค่าเริ่มต้น
            if (clips.Length == 0) return; // ไม่มีท่าเลย
            if (Mathf.Approximately(clips[0].firstFrame, JumpFirstFrame) && Mathf.Approximately(clips[0].lastFrame, JumpLastFrame)) return; // ตัดไว้แล้ว
            clips[0].firstFrame = JumpFirstFrame; // เฟรมแรก
            clips[0].lastFrame = JumpLastFrame; // เฟรมสุดท้าย
            clips[0].loopTime = false; // ไม่เล่นวน
            importer.clipAnimations = clips; // ใส่ค่ากลับ
            importer.SaveAndReimport(); // นำเข้าใหม่
        }

        private static AnimationClip LoadClip(string file) // โหลดท่าทางจากไฟล์ของแซม
        {
            foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(SamFolder + file)) // วนทุกอย่างในไฟล์
            {
                if (o is AnimationClip clip && !clip.name.StartsWith("__preview")) return clip; // คืนท่าที่ไม่ใช่ตัวพรีวิว
            }
            return null; // ไม่เจอท่า
        }

        // ------------------------------------------------------------------ assets / settings

        /// <summary>
        /// Loads the config at <paramref name="path"/> (designer tuning is kept), or creates it. A merged map config
        /// (<paramref name="mergeParts"/> = the map's old level 1 and 2 configs) starts as a copy of the first part with
        /// levelTimeSeconds = the sum of the parts' time limits.
        /// </summary>
        private static ObbyLevelConfig GetOrCreateConfig(string path, string sourcePath, float timeFactor, string[] mergeParts = null) // โหลดหรือสร้างค่าปรับแต่งด่าน
        {
            ObbyLevelConfig config = AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(path); // โหลดไฟล์เดิม
            if (config != null) return config; // มีแล้วใช้ของเดิม (เก็บค่าที่ดีไซเนอร์ปรับ)

            if (mergeParts != null && mergeParts.Length > 0 // มีไฟล์ค่าเก่าให้รวม
                && AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(mergeParts[0]) != null // ไฟล์แรกมีอยู่จริง
                && AssetDatabase.CopyAsset(mergeParts[0], path)) // คัดลอกไฟล์แรกสำเร็จ
            {
                float total = 0f; // เวลารวม
                foreach (string part in mergeParts) // วนทุกไฟล์เก่า
                {
                    ObbyLevelConfig partConfig = AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(part); // โหลดไฟล์
                    if (partConfig != null) total += partConfig.levelTimeSeconds; // บวกเวลา
                }
                ObbyLevelConfig merged = AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(path); // โหลดไฟล์ที่คัดลอก
                if (merged != null && total > 0f) // มีเวลารวม
                {
                    merged.levelTimeSeconds = total; // ใช้เวลารวม
                    EditorUtility.SetDirty(merged); // บอกว่าไฟล์เปลี่ยน
                    AssetDatabase.SaveAssets(); // บันทึกไฟล์
                }
                Debug.Log("[ObbyTestSceneBuilder] Created " + path + " from " + string.Join(" + ", mergeParts) // แจ้งว่ารวมไฟล์แล้ว
                          + " (levelTimeSeconds " + total + ")."); // พร้อมเวลารวม
                return merged; // คืนไฟล์ที่รวมแล้ว
            }

            // Otherwise start as a copy of the source (default: the tuned test level's) with the time scaled.
            string source = string.IsNullOrEmpty(sourcePath) ? ConfigPath : sourcePath; // ไฟล์ต้นแบบ
            if (path != source && AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(source) != null // มีไฟล์ต้นแบบ
                && AssetDatabase.CopyAsset(source, path)) // คัดลอกสำเร็จ
            {
                ObbyLevelConfig copy = AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(path); // โหลดไฟล์ที่คัดลอก
                if (copy != null && !Mathf.Approximately(timeFactor, 1f)) // ต้องปรับเวลา
                {
                    copy.levelTimeSeconds = Mathf.Max(1f, Mathf.Round(copy.levelTimeSeconds * timeFactor)); // คูณเวลาแล้วปัดเศษ
                    EditorUtility.SetDirty(copy); // บอกว่าไฟล์เปลี่ยน
                    AssetDatabase.SaveAssets(); // บันทึกไฟล์
                }
                return copy; // คืนไฟล์ที่คัดลอก
            }

            config = ScriptableObject.CreateInstance<ObbyLevelConfig>(); // สร้างค่าใหม่
            AssetDatabase.CreateAsset(config, path); // บันทึกเป็นไฟล์
            AssetDatabase.SaveAssets(); // บันทึกไฟล์
            return config; // คืนค่าใหม่
        }

        internal static Material GetOrCreateMaterial(string name, Color color) // โหลดหรือสร้าง Material สีเดียว
        {
            string path = MaterialFolder + "/" + name + ".mat"; // ที่อยู่ไฟล์
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path); // โหลดไฟล์เดิม
            if (mat == null) // ยังไม่มี
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit"); // Shader URP Lit
                mat = new Material(shader); // สร้าง Material
                AssetDatabase.CreateAsset(mat, path); // บันทึกเป็นไฟล์
            }
            mat.SetColor("_BaseColor", color); // ใส่สี
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.1f); // ผิวด้าน
            EditorUtility.SetDirty(mat); // บอกว่าไฟล์เปลี่ยน
            return mat; // คืน Material
        }

        internal static void EnsureFolder(string path) // สร้างโฟลเดอร์ถ้ายังไม่มี
        {
            if (AssetDatabase.IsValidFolder(path)) return; // มีแล้วก็จบ
            int slash = path.LastIndexOf('/'); // ตำแหน่ง / สุดท้าย
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1)); // สร้างโฟลเดอร์ในโฟลเดอร์แม่
        }

        private static void RemoveFromBuildSettings(string scenePath) // เอาฉากออกจาก Build Settings
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes); // รายการฉากปัจจุบัน
            if (scenes.RemoveAll(s => s.path == scenePath) > 0) EditorBuildSettings.scenes = scenes.ToArray(); // ลบแล้วบันทึกถ้ามี
        }

        internal static void AddToBuildSettings(string scenePath) // ใส่ฉากใน Build Settings
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes); // รายการฉากปัจจุบัน
            if (scenes.Exists(s => s.path == scenePath)) return; // มีแล้วก็จบ
            scenes.Add(new EditorBuildSettingsScene(scenePath, true)); // ต่อท้าย (ร้านยังเป็นฉาก 0)
            EditorBuildSettings.scenes = scenes.ToArray(); // บันทึกรายการ
        }

        // ------------------------------------------------------------------ serialization helpers

        internal static void SetRefs(Object target, params (string field, Object value)[] values) // ใส่ค่าอ้างอิงให้ฟิลด์ที่บันทึกได้
        {
            SerializedObject so = new SerializedObject(target); // เปิดค่าที่บันทึกของวัตถุ
            foreach ((string field, Object value) in values) // วนทุกคู่ ชื่อฟิลด์-ค่า
            {
                SerializedProperty prop = so.FindProperty(field); // หาฟิลด์
                if (prop == null) // ไม่เจอฟิลด์
                {
                    Debug.LogError("[ObbyTestSceneBuilder] Missing serialized field '" + field + "' on " + target.GetType().Name); // แจ้งข้อผิดพลาด
                    continue; // ข้ามไป
                }
                prop.objectReferenceValue = value; // ใส่ค่า
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }

        private static T GetOrCreateAsset<T>(string path) where T : ScriptableObject // โหลดหรือสร้างไฟล์ข้อมูล
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path); // โหลดไฟล์เดิม
            if (asset != null) return asset; // มีแล้วใช้ของเดิม
            asset = ScriptableObject.CreateInstance<T>(); // สร้างใหม่
            AssetDatabase.CreateAsset(asset, path); // บันทึกเป็นไฟล์
            return asset; // คืนไฟล์
        }

        private static T LoadAssetOrWarn<T>(string path) where T : Object // โหลดไฟล์ ถ้าไม่มีให้เตือน
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path); // โหลดไฟล์
            if (asset == null) Debug.LogWarning("[ObbyTestSceneBuilder] " + path + " not found; run Build Shop Scene first."); // เตือนให้สร้างร้านก่อน
            return asset; // คืนไฟล์
        }

        private static void SetInt(Object target, string field, int value) => SetProperty(target, field, p => p.intValue = value); // ใส่ค่าจำนวนเต็ม

        private static void SetString(Object target, string field, string value) => SetProperty(target, field, p => p.stringValue = value); // ใส่ค่าข้อความ

        private static void SetProperty(Object target, string field, System.Action<SerializedProperty> set) // หาฟิลด์แล้วใส่ค่า
        {
            SerializedObject so = new SerializedObject(target); // เปิดค่าที่บันทึกของวัตถุ
            SerializedProperty prop = so.FindProperty(field); // หาฟิลด์
            if (prop == null) { Debug.LogError("[ObbyTestSceneBuilder] Missing serialized field '" + field + "' on " + target.GetType().Name); return; } // ไม่เจอฟิลด์ก็แจ้งแล้วจบ
            set(prop); // ใส่ค่า
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }

        internal static void SetRefArray(Object target, string field, Object[] values) // ใส่รายการอ้างอิงให้ฟิลด์อาร์เรย์
        {
            SerializedObject so = new SerializedObject(target); // เปิดค่าที่บันทึกของวัตถุ
            SerializedProperty prop = so.FindProperty(field); // หาฟิลด์อาร์เรย์
            prop.arraySize = values.Length; // ตั้งขนาดอาร์เรย์
            for (int i = 0; i < values.Length; i++) // วนทุกช่อง
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i]; // ใส่ค่าแต่ละช่อง
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }
    }
}
#endif

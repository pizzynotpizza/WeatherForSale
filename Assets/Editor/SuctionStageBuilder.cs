#if UNITY_EDITOR
using UnityEditor; // ใช้ AssetDatabase และ SerializedObject
using UnityEngine; // ใช้ GameObject, Material, ParticleSystem
using UnityEngine.Rendering; // ใช้ BlendMode, CullMode, ShadowCastingMode
using UnityEngine.UI; // ใช้ Image, Text, Button, Outline
using WeatherForSale.Core; // ใช้ GameLoopController
using WeatherForSale.Obby; // ใช้ PlayerController, ThirdPersonCamera
using WeatherForSale.Suction; // ใช้ SuctionStage, SuctionMinigame, SuctionConfig
using WeatherForSale.UI; // ใช้หน้าจอ WeatherCollected และ StageComplete

namespace WeatherForSale.EditorTools // กลุ่มเครื่องมือ Editor ของเกม
{
    /// <summary>
    /// Editor-only helper used by <see cref="ObbyTestSceneBuilder"/> for every map's level-2 scene: adds the in-place
    /// suction stage (SuctionSpot, weather orb, two streak particle systems, <see cref="SuctionStage"/> and
    /// <see cref="SuctionMinigame"/>) and its UI on the obby canvas (key prompt, gauge, tap button, Weather Collected
    /// and Complete screens). Creates SuctionConfig, SuctionStrings and the orb / streak materials when missing
    /// (designer tuning is kept). Implements: story-003 change request (suction in place at the end of level 2).
    /// </summary>
    public static class SuctionStageBuilder // คลาสสร้างด่านดูดสภาพอากาศท้ายเลเวล 2
    {
        private const string DataFolder = "Assets/Data/Suction"; // โฟลเดอร์ข้อมูลของการดูด
        private const string ConfigPath = DataFolder + "/SuctionConfig.asset"; // ไฟล์ค่าปรับแต่งการดูด
        private const string StringsPath = DataFolder + "/SuctionStrings.asset"; // ไฟล์ข้อความของการดูด
        private const string MaterialFolder = "Assets/Materials/Suction"; // โฟลเดอร์ Material ของการดูด
        private const string OrbMaterialPath = MaterialFolder + "/Suction_Orb.mat"; // Material ลูกแก้วสภาพอากาศ
        private const string StreakMaterialPath = MaterialFolder + "/Suction_Streak.mat"; // Material เส้นแสงที่ถูกดูด
        private const string BottlePrefabPath = "Assets/Art/Props/Bottle/Bottle.prefab"; // Prefab ขวดต้นฉบับ
        private const string OpenBottlePrefabPath = "Assets/Art/Props/Bottle/Bottle_Open.prefab"; // Prefab ขวดเปิดจุก
        private const string OpenBottleMeshPath = "Assets/Art/Props/Bottle/Bottle_Open_Mesh.asset"; // Mesh ขวดเปิดจุก
        /// <summary>The cork is the top of the model: triangles above this fraction of its height (model +Z is up) are removed.</summary>
        private const float CorkStartFraction = 0.875f; // ส่วนบนของขวดที่ถือเป็นจุก

        private const string Sheet = "Assets/Art/UI/Sheet/"; // โฟลเดอร์ภาพ UI ของเกม
        private const string WoodPanelPath = Sheet + "PanelLarge.png"; // ภาพแผ่นไม้ใหญ่
        private const string HeaderPath = Sheet + "RibbonBlue.png"; // ภาพป้ายหัวข้อ
        private const string RoundWoodPath = Sheet + "RoundWood.png"; // ภาพปุ่มกลมไม้
        private const string RoundCreamPath = Sheet + "KeyCap.png"; // ภาพปุ่มกดสีครีม
        private const string ButtonBluePath = Sheet + "BtnBlueA.png"; // ภาพปุ่มสีเขียวใบไม้ (ชื่อไฟล์เก่า)
        private const string BarBackgroundPath = "Assets/Art/UI/Boss/PlayerFrame.png"; // ภาพกรอบหลอดเกจ
        private const string BarFillPath = "Assets/Art/UI/Boss/PlayerFillGreen.png"; // ภาพเนื้อหลอดเกจสีเขียว
        private const string IconStarPath = Sheet + "IconStar.png"; // ไอคอนดาว
        private const string IconStopwatchPath = Sheet + "IconStopwatch.png"; // ไอคอนนาฬิกาจับเวลา
        private const string IconGemPath = Sheet + "IconShard.png"; // ไอคอนเศษคริสตัล

        private static readonly Color DarkBrownText = new Color(0.30f, 0.17f, 0.09f); // สีตัวอักษรน้ำตาลเข้ม
        private static readonly Color OutlineColor = new Color(0.2f, 0.12f, 0.06f, 0.9f); // สีขอบตัวอักษร

        /// <summary>Starting per-map orb and streak colours for a newly created SuctionConfig; tune in the asset.</summary>
        private static readonly (string id, Color orb, Color streak)[] MapColours = // สีเริ่มต้นของลูกแก้วและเส้นแสงแต่ละแมพ
        {
            ("rainforest", new Color(0.30f, 0.78f, 0.62f, 0.55f), new Color(0.75f, 1.00f, 0.90f, 0.85f)), // ป่าฝน
            ("valley", new Color(0.85f, 0.88f, 1.00f, 0.50f), new Color(1.00f, 1.00f, 1.00f, 0.85f)), // หุบเขา
            ("desert", new Color(1.00f, 0.78f, 0.30f, 0.55f), new Color(1.00f, 0.93f, 0.60f, 0.85f)), // ทะเลทราย
            ("glacier", new Color(0.70f, 0.88f, 1.00f, 0.55f), new Color(0.90f, 0.97f, 1.00f, 0.85f)), // ธารน้ำแข็ง
        };

        private sealed class UiSprites // รวม Sprite ที่ UI การดูดใช้
        {
            public Sprite WoodPanel, Header, RoundWood, RoundCream, ButtonBlue, BarBackground, BarFill, Star, Stopwatch, Gem; // Sprite แต่ละชิ้น
        }

        /// <summary>What the level-2 scene hands over to build the stage.</summary>
        public struct StageInputs // ข้อมูลจากฉากเลเวล 2 ที่ใช้สร้างด่านดูด
        {
            /// <summary>Obby canvas the suction UI is added to.</summary>
            public Transform Canvas; // Canvas ที่จะใส่ UI
            /// <summary>Where Sam stands during suction (on the finish pad).</summary>
            public Vector3 SpotPosition; // จุดที่แซมยืนตอนดูด
            /// <summary>Way Sam faces during suction, degrees.</summary>
            public float SpotYaw; // ทิศที่แซมหันตอนดูด
            /// <summary>The scene's map id (colours the weather shown before the suction starts).</summary>
            public string MapId; // รหัสแมพของฉาก
            /// <summary>The player.</summary>
            public PlayerController Player; // ตัวผู้เล่น
            /// <summary>The follow camera component (disabled during suction).</summary>
            public ThirdPersonCamera FollowCamera; // กล้องตามตัว (ปิดตอนดูด)
            /// <summary>The scene camera's transform.</summary>
            public Transform ViewCamera; // Transform ของกล้องฉาก
            /// <summary>The scene's loop controller.</summary>
            public GameLoopController Loop; // ตัวควบคุมลูปเกมของฉาก
            /// <summary>Obby HUD pieces hidden during suction.</summary>
            public GameObject[] HideDuringSuction; // HUD ที่ซ่อนตอนดูด
        }

        /// <summary>Builds the stage into the open scene and returns its <see cref="SuctionStage"/>.</summary>
        public static SuctionStage Build(StageInputs inputs) // สร้างด่านดูดลงในฉากที่เปิดอยู่
        {
            EnsureFolder("Assets/Data"); // สร้างโฟลเดอร์ Data
            EnsureFolder(DataFolder); // สร้างโฟลเดอร์ข้อมูลการดูด
            EnsureFolder("Assets/Materials"); // สร้างโฟลเดอร์ Materials
            EnsureFolder(MaterialFolder); // สร้างโฟลเดอร์ Material การดูด

            SuctionConfig config = GetOrCreateConfig(); // โหลดหรือสร้างค่าปรับแต่ง
            SuctionStrings strings = GetOrCreateAsset<SuctionStrings>(StringsPath); // โหลดหรือสร้างข้อความ
            Material orbMaterial = GetOrCreateOrbMaterial(); // Material ลูกแก้ว
            Material streakMaterial = GetOrCreateStreakMaterial(); // Material เส้นแสง
            GameObject bottlePrefab = GetOrCreateOpenBottlePrefab(); // Prefab ขวดเปิดจุก
            if (bottlePrefab == null) Debug.LogWarning("[SuctionStageBuilder] Bottle prefab not found: " + BottlePrefabPath); // เตือนเมื่อไม่มีขวด

            // --- 3D
            GameObject root = new GameObject("SuctionStage"); // วัตถุรากของด่านดูด
            GameObject spot = new GameObject("SuctionSpot"); // จุดยืนตอนดูด
            spot.transform.SetParent(root.transform, false); // ใส่ไว้ใต้ราก
            spot.transform.SetPositionAndRotation(inputs.SpotPosition, Quaternion.Euler(0f, inputs.SpotYaw, 0f)); // วางตำแหน่งและทิศ

            GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere); // ลูกแก้วสภาพอากาศ (ทรงกลม)
            orb.name = "WeatherOrb"; // ตั้งชื่อ
            Object.DestroyImmediate(orb.GetComponent<Collider>()); // ไม่ต้องชนได้
            orb.transform.SetParent(root.transform, false); // ใส่ไว้ใต้ราก
            MeshRenderer orbRenderer = orb.GetComponent<MeshRenderer>(); // ตัววาดลูกแก้ว
            orbRenderer.sharedMaterial = orbMaterial; // ใส่ Material ลูกแก้ว
            orbRenderer.shadowCastingMode = ShadowCastingMode.Off; // ไม่มีเงา
            orbRenderer.receiveShadows = false; // ไม่รับเงา
            // Meshy orb for this map replaces the tinted sphere, centred so localScale = diameter still applies.
            MeshyPropBaker.PropMesh orbModel = OrbModelFor(inputs.MapId); // โมเดลลูกแก้วของแมพนี้
            if (orbModel != null) // มีโมเดลจาก Meshy
            {
                MeshyPropBaker.PlaceProp(orbModel, "OrbModel", orb.transform, new Vector3(0f, -orbModel.Size.y * 0.5f, 0f), // วางโมเดลให้กลางอยู่ที่ลูกแก้ว
                    new Vector3(0f, orbModel.Size.y, 0f)).GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off; // ขนาดเท่าเดิมและไม่มีเงา
                orbRenderer.enabled = false; // ซ่อนทรงกลมเดิม
                orbRenderer = null; // โมเดลใช้สีของตัวเอง ไม่ต้องย้อมสี
            }
            orb.SetActive(false); // ซ่อนลูกแก้วจนกว่าจะเริ่มดูด

            ParticleSystem surround = CreateStreaks("Streaks_Surround", root.transform, streakMaterial, config); // เส้นแสงรอบตัว
            ParticleSystem fromOrb = CreateStreaks("Streaks_FromOrb", root.transform, streakMaterial, config); // เส้นแสงจากลูกแก้ว

            SuctionStage stage = root.AddComponent<SuctionStage>(); // ตัวควบคุมด่านดูด
            SuctionMinigame minigame = root.AddComponent<SuctionMinigame>(); // มินิเกมกดรัว

            // --- UI
            UiSprites sprites = LoadUiSprites(); // โหลด Sprite ของ UI
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); // ฟอนต์พื้นฐานของ Unity
            BuildUi(inputs.Canvas, font, sprites, config, strings, inputs.Loop, minigame); // สร้าง UI ทั้งหมด
            SetRefs(minigame, // ผูกค่าให้มินิเกม
                ("avoidTarget", inputs.Player != null ? inputs.Player.transform : null), // ปุ่มต้องหลบตัวผู้เล่น
                ("avoidCamera", inputs.ViewCamera != null ? inputs.ViewCamera.GetComponent<Camera>() : null)); // กล้องที่ใช้คำนวณการหลบ

            SetRefs(stage, // ผูกค่าให้ด่านดูด
                ("config", config), ("minigame", minigame), // ค่าปรับแต่งและมินิเกม
                ("player", inputs.Player), ("followCamera", inputs.FollowCamera), ("viewCamera", inputs.ViewCamera), // ผู้เล่นและกล้อง
                ("spot", spot.transform), ("bottlePrefab", bottlePrefab), // จุดยืนและขวด
                ("orb", orb.transform), ("orbRenderer", orbRenderer), // ลูกแก้ว
                ("surroundStreaks", surround), ("orbStreaks", fromOrb)); // เส้นแสงทั้งสองชุด
            var stageSo = new SerializedObject(stage); // เปิดค่าที่บันทึกของด่านดูด
            stageSo.FindProperty("sceneMapId").stringValue = inputs.MapId ?? ""; // ใส่รหัสแมพ
            stageSo.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
            SetRefArray(stage, "hideDuringSuction", inputs.HideDuringSuction ?? new GameObject[0]); // ใส่รายการ HUD ที่ต้องซ่อน
            return stage; // คืนด่านดูด
        }

        /// <summary>The Meshy weather orb for a map id (Rainforest rain, Valley wind, Desert sun, Glacier snow), or null.</summary>
        private static MeshyPropBaker.PropMesh OrbModelFor(string mapId) // เลือกโมเดลลูกแก้วตามแมพ
        {
            string name = (mapId ?? "").ToLowerInvariant() switch // แปลงรหัสแมพเป็นชื่อโมเดล
            {
                "rainforest" => "OrbRain", // ป่าฝนใช้ลูกแก้วฝน
                "valley" => "OrbWind", // หุบเขาใช้ลูกแก้วลม
                "desert" => "OrbSun", // ทะเลทรายใช้ลูกแก้วแดด
                "glacier" => "OrbSnow", // ธารน้ำแข็งใช้ลูกแก้วหิมะ
                _ => null, // แมพอื่นไม่มี
            };
            return name == null ? null : MeshyPropBaker.BakeProp("WeatherOrbs", name, MeshyPropBaker.ZUp); // อบโมเดลหรือคืน null
        }

        // ------------------------------------------------------------------ particles

        internal static ParticleSystem CreateStreaks(string name, Transform parent, Material material, SuctionConfig config) // สร้างระบบอนุภาคเส้นแสง
        {
            GameObject go = new GameObject(name); // วัตถุใหม่
            go.transform.SetParent(parent, false); // ใส่ไว้ใต้พ่อ
            ParticleSystem ps = go.AddComponent<ParticleSystem>(); // เพิ่มระบบอนุภาค
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); // หยุดไว้ก่อน

            ParticleSystem.MainModule main = ps.main; // ค่าหลักของอนุภาค
            main.playOnAwake = false; // ไม่เล่นเองตอนเริ่ม
            main.loop = true; // เล่นวน
            main.duration = 1f; // รอบละ 1 วินาที
            main.startSpeed = 0f; // ไม่มีความเร็วเริ่มต้น
            main.startSize = config.streakWidth; // ความกว้างเส้นจากค่าปรับแต่ง
            main.maxParticles = config.streakMaxParticles; // จำนวนอนุภาคสูงสุด
            main.simulationSpace = ParticleSystemSimulationSpace.Local; // เคลื่อนที่ตามพ่อ

            ParticleSystem.EmissionModule emission = ps.emission; // ค่าการปล่อยอนุภาค
            emission.rateOverTime = 0f; // SuctionStage ตั้งอัตราเองตอนเริ่ม

            ParticleSystem.ShapeModule shape = ps.shape; // รูปทรงจุดปล่อย
            shape.shapeType = ParticleSystemShapeType.Sphere; // ปล่อยจากทรงกลม
            shape.radiusThickness = 0f; // ปล่อยจากผิวทรงกลมเท่านั้น

            // Fade in as they leave, a little dimmer as they reach the bottle.
            ParticleSystem.ColorOverLifetimeModule colour = ps.colorOverLifetime; // สีตามอายุ
            colour.enabled = true; // เปิดใช้
            var gradient = new Gradient(); // ไล่ระดับความโปร่ง
            gradient.SetKeys( // ตั้งจุดสีและความโปร่ง
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, // สีขาวตลอด
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0.2f, 1f) }); // ค่อยๆ ชัดแล้วจางตอนท้าย
            colour.color = new ParticleSystem.MinMaxGradient(gradient); // ใช้ไล่ระดับนี้

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>(); // ตัววาดอนุภาค
            renderer.renderMode = ParticleSystemRenderMode.Stretch; // ยืดเป็นเส้นตามความเร็ว
            renderer.velocityScale = 0.12f; // ยืดตามความเร็ว
            renderer.lengthScale = 2.5f; // ความยาวเส้น
            renderer.sharedMaterial = material; // ใส่ Material
            renderer.shadowCastingMode = ShadowCastingMode.Off; // ไม่มีเงา
            renderer.receiveShadows = false; // ไม่รับเงา
            return ps; // คืนระบบอนุภาค
        }

        // ------------------------------------------------------------------ UI

        private static void BuildUi(Transform canvas, Font font, UiSprites sprites, SuctionConfig config, SuctionStrings strings, // สร้าง UI ของการดูด
            GameLoopController loop, SuctionMinigame minigame) // รับลูปเกมและมินิเกมมาผูก
        {
            // --- HUD root (hidden until the suction begins)
            RectTransform hud = CreateRect("SuctionHud", canvas); // ราก HUD การดูด
            Stretch(hud); // เต็มจอ

            // PC prompt: key cap + "Press W!" in one container that SuctionMinigame moves around the screen.
            RectTransform keyArea = CreateRect("KeyArea", hud); // พื้นที่ที่ป้ายปุ่มขยับได้
            Stretch(keyArea); // เต็มจอ
            RectTransform keyPrompt = CreateRect("KeyPrompt", keyArea); // กล่องป้ายกดปุ่ม
            PlaceCentered(keyPrompt, new Vector2(0f, -200f), new Vector2(500f, 172f)); // ขนาดพอดีข้างแซม
            RectTransform keyCap = CreateRect("KeyCap", keyPrompt); // ภาพปุ่มคีย์บอร์ด
            PlaceCorner(keyCap, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(161f, 172f)); // ชิดซ้าย
            AddImage(keyCap, sprites.RoundWood, Color.white, false, false).preserveAspect = true; // ภาพปุ่มกลมไม้ คงสัดส่วน
            Text keyText = CreateBoldText("Key", keyCap, font, "W", 64, TextAnchor.MiddleCenter, Color.white, new Vector2(0f, 3f), new Vector2(110f, 110f)); // ตัวอักษร W กลางปุ่ม
            AddOutline(keyText, false); // ขอบตัวอักษร

            Text prompt = CreateText("Prompt", keyPrompt, font, "", 78, TextAnchor.MiddleLeft, Color.white); // ข้อความ "กด W!"
            PlaceCorner(prompt.rectTransform, new Vector2(0f, 0.5f), new Vector2(176f, 0f), new Vector2(324f, 110f)); // วางข้างปุ่ม
            prompt.fontStyle = FontStyle.Bold; // ตัวหนา
            AddOutline(prompt, true); // ขอบตัวอักษรหนา

            Text title = CreateText("Title", hud, font, strings.collectTitle, 84, TextAnchor.MiddleCenter, Color.white); // หัวข้อ "เก็บสภาพอากาศ!"
            PlaceCorner(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -36f), new Vector2(1400f, 120f)); // กลางบนจอ
            title.fontStyle = FontStyle.Bold; // ตัวหนา
            AddOutline(title, true); // ขอบตัวอักษรหนา

            // Gauge, top centre under the title (no percent: the fill says it)
            RectTransform bar = CreateRect("GaugeBar", hud); // หลอดเกจ
            PlaceCorner(bar, new Vector2(0.5f, 1f), new Vector2(0f, -165f), new Vector2(990f, 99f)); // ใต้หัวข้อ
            AddImage(bar, sprites.BarBackground, Color.white, true, false); // ภาพกรอบหลอด
            RectTransform fillArea = CreateRect("FillArea", bar); // พื้นที่เนื้อหลอด
            Stretch(fillArea); // เต็มกรอบ
            fillArea.offsetMin = new Vector2(12f, 12f); // เว้นขอบล่างซ้าย
            fillArea.offsetMax = new Vector2(-12f, -12f); // เว้นขอบบนขวา
            RectTransform fill = CreateRect("Fill", fillArea); // เนื้อหลอด
            fill.anchorMin = Vector2.zero; // ยึดซ้ายล่าง
            fill.anchorMax = new Vector2(0f, 1f); // SuctionMinigame ปรับ anchorMax.x ตามเกจ 0..1
            fill.pivot = new Vector2(0f, 0.5f); // จุดหมุนชิดซ้าย
            fill.offsetMin = Vector2.zero; // ไม่มีระยะเว้น
            fill.offsetMax = Vector2.zero; // ไม่มีระยะเว้น
            AddImage(fill, sprites.BarFill, Color.white, true, false); // ภาพเนื้อหลอดสีเขียว

            // Touch tap button (positioned at runtime inside the safe margins of TapArea)
            RectTransform tapArea = CreateRect("TapArea", hud); // พื้นที่ปุ่มแตะ
            Stretch(tapArea); // เต็มจอ
            RectTransform tap = CreateRect("TapButton", tapArea); // ปุ่มแตะบนมือถือ
            PlaceCentered(tap, Vector2.zero, new Vector2(config.tapButtonSize, config.tapButtonSize)); // ขนาดจากค่าปรับแต่ง
            Image tapImage = AddImage(tap, sprites.RoundCream, Color.white, false, true); // ภาพปุ่มกลมสีครีม
            tapImage.preserveAspect = true; // คงสัดส่วน
            Button tapButton = tap.gameObject.AddComponent<Button>(); // ใช้แค่เปลี่ยนสีตอนกด การรับกดอยู่ใน SuctionMinigame
            tapButton.targetGraphic = tapImage; // ภาพที่เปลี่ยนสี
            Navigation nav = tapButton.navigation; // การเลื่อนโฟกัส
            nav.mode = Navigation.Mode.None; // ปิดการเลื่อนโฟกัส
            tapButton.navigation = nav; // ใส่ค่ากลับ
            Text tapLabel = CreateText("Label", tap, font, strings.tapButtonLabel, 64, TextAnchor.MiddleCenter, DarkBrownText); // ข้อความบนปุ่มแตะ
            Stretch(tapLabel.rectTransform); // เต็มปุ่ม
            tapLabel.rectTransform.offsetMin = new Vector2(0f, 16f); // ยกขึ้นเล็กน้อย
            tapLabel.fontStyle = FontStyle.Bold; // ตัวหนา
            tap.gameObject.SetActive(false); // ซ่อนปุ่มแตะไว้ก่อน
            hud.gameObject.SetActive(false); // ซ่อน HUD จนกว่าจะเริ่มดูด

            // --- Weather Collected screen
            RectTransform collectedHost = CreateRect("WeatherCollected", canvas); // หน้าจอเก็บสภาพอากาศได้แล้ว
            Stretch(collectedHost); // เต็มจอ
            WeatherCollectedScreen collected = collectedHost.gameObject.AddComponent<WeatherCollectedScreen>(); // สคริปต์หน้าจอ
            RectTransform collectedRoot = CreateOverlay("Root", collectedHost, 0.55f); // ชั้นมืดด้านหลัง
            RectTransform collectedCard = CreateCard("Card", collectedRoot, sprites.WoodPanel, new Vector2(0f, -20f), new Vector2(900f, 860f)); // การ์ดไม้
            Text cTitle = CreateHeader(collectedCard, sprites.Header, font, strings.weatherCollectedTitle); // ป้ายหัวข้อ
            Image cBottleImage = CreateFittedImage("Bottle", collectedCard, null, new Vector2(0f, 55f), new Vector2(340f, 380f)); // ภาพขวด (ใส่ตอนเล่น)
            Text cMapName = CreateBoldText("MapName", collectedCard, font, "", 56, TextAnchor.MiddleCenter, DarkBrownText, new Vector2(0f, -180f), new Vector2(800f, 80f)); // ชื่อแมพ
            Button continueButton = CreateTextButton("ContinueButton", collectedCard, sprites.ButtonBlue, font, strings.continueLabel, // ปุ่มไปต่อ
                new Vector2(0f, -285f), new Vector2(400f, 120f), Color.white, out Text continueLabel); // สูงขึ้น ไม่ชนขอบล่างของกรอบ
            SetRefs(collected, ("root", collectedRoot.gameObject), ("titleText", cTitle), ("bottleImage", cBottleImage), // ผูกค่าหน้าจอ
                ("mapNameText", cMapName), ("continueButton", continueButton), ("continueLabel", continueLabel)); // ผูกชื่อแมพและปุ่ม
            collectedRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- Complete screen
            RectTransform completeHost = CreateRect("StageComplete", canvas); // หน้าจอผ่านด่าน
            Stretch(completeHost); // เต็มจอ
            StageCompletePanel complete = completeHost.gameObject.AddComponent<StageCompletePanel>(); // สคริปต์หน้าจอ
            RectTransform completeRoot = CreateOverlay("Root", completeHost, 0.55f); // ชั้นมืดด้านหลัง
            RectTransform card = CreateCard("Card", completeRoot, sprites.WoodPanel, new Vector2(0f, -20f), new Vector2(1000f, 860f)); // การ์ดไม้
            Text sTitle = CreateHeader(card, sprites.Header, font, strings.stageCompleteTitle); // ป้ายหัวข้อ

            var stars = new Object[3]; // ภาพดาวสามดวง
            float[] starX = { -210f, 0f, 210f }; // ตำแหน่งแนวนอนของดาว
            float[] starY = { 127f, 147f, 127f }; // ดาวกลางสูงกว่าเล็กน้อย
            for (int i = 0; i < 3; i++) // สร้างดาวทีละดวง
            {
                stars[i] = CreateFittedImage("Star_" + (i + 1), card, sprites.Star, new Vector2(starX[i], starY[i]), new Vector2(160f, 160f)); // ภาพดาว
            }

            CreateStatRow(card, font, "Time", sprites.Stopwatch, strings.timeLabel, "00:00", -60f, out Text timeLabel, out Text timeValue); // แถวเวลาที่ใช้
            Image gemIcon = CreateStatRow(card, font, "KeyItem", sprites.Gem, strings.keyItemLabel, "0/1", -170f, out Text keyLabel, out Text keyValue); // แถวของสำคัญที่เก็บได้

            Button nextButton = CreateTextButton("NextButton", card, sprites.ButtonBlue, font, strings.nextLabel, // ปุ่มถัดไป
                new Vector2(0f, -290f), new Vector2(400f, 120f), Color.white, out Text nextLabel); // สูงขึ้น ไม่ชนขอบล่างของกรอบ
            SetRefs(complete, ("root", completeRoot.gameObject), ("titleText", sTitle), // ผูกค่าหน้าจอผ่านด่าน
                ("timeLabelText", timeLabel), ("timeValueText", timeValue), // ผูกแถวเวลา
                ("keyItemLabelText", keyLabel), ("keyItemValueText", keyValue), ("keyItemIcon", gemIcon), // ผูกแถวของสำคัญ
                ("nextButton", nextButton), ("nextLabel", nextLabel)); // ผูกปุ่มถัดไป
            SetRefArray(complete, "starImages", stars); // ผูกภาพดาว
            completeRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- wire the minigame
            SetRefs(minigame, // ผูกค่าให้มินิเกม
                ("config", config), ("strings", strings), ("loop", loop), ("hudRoot", hud.gameObject), // ค่าปรับแต่ง ข้อความ ลูป และ HUD
                ("gaugeFill", fill), // เนื้อหลอดเกจ
                ("keyPromptRoot", keyPrompt.gameObject), ("keyCapText", keyText), ("promptText", prompt), ("titleText", title), // ป้ายกดปุ่มและหัวข้อ
                ("tapButton", tap), ("tapButtonLabel", tapLabel), // ปุ่มแตะ
                ("collectedScreen", collected), ("completePanel", complete)); // หน้าจอทั้งสอง
        }

        /// <summary>One "icon, label, value" row of the Complete card at height <paramref name="y"/>; returns the icon.</summary>
        private static Image CreateStatRow(RectTransform card, Font font, string name, Sprite icon, string labelText, string valueText, // สร้างแถว ไอคอน-ชื่อ-ค่า
            float y, out Text label, out Text value) // ความสูงของแถวและข้อความที่คืน
        {
            Image img = CreateFittedImage(name + "Icon", card, icon, new Vector2(-330f, y), new Vector2(96f, 96f)); // ไอคอนซ้ายสุด
            label = CreateBoldText(name + "Label", card, font, labelText, 48, TextAnchor.MiddleLeft, DarkBrownText, new Vector2(-30f, y), new Vector2(480f, 80f)); // ชื่อแถว
            value = CreateBoldText(name + "Value", card, font, valueText, 52, TextAnchor.MiddleRight, DarkBrownText, new Vector2(250f, y), new Vector2(300f, 80f)); // ค่าของแถว
            return img; // คืนไอคอน
        }

        private static Text CreateHeader(RectTransform card, Sprite headerSprite, Font font, string title) // สร้างป้ายหัวข้อบนการ์ด
        {
            RectTransform header = CreateRect("Header", card); // วัตถุป้าย
            PlaceCentered(header, new Vector2(0f, 420f), HeaderSize); // วางบนสุดของการ์ด
            AddImage(header, headerSprite, Color.white, false, false); // ภาพป้าย
            // White with a dark outline, kept inside the ribbon's flat face; long titles shrink to fit.
            Text text = CreateText("Title", header, font, title, 50, TextAnchor.MiddleCenter, Color.white); // ข้อความหัวข้อ
            Stretch(text.rectTransform); // เต็มป้าย
            PlaceOnHeaderFace(text.rectTransform); // ให้อยู่ในหน้าป้าย
            text.fontStyle = FontStyle.Bold; // ตัวหนา
            text.resizeTextForBestFit = true; // ย่อตัวอักษรให้พอดี
            text.resizeTextMinSize = 28; // ขนาดเล็กสุด
            text.resizeTextMaxSize = 50; // ขนาดใหญ่สุด
            AddOutline(text, true); // ขอบตัวอักษรหนา
            return text; // คืนข้อความ
        }

        /// <summary>Header signboard size: the v2 sprite's aspect (1200 x 369).</summary>
        internal static readonly Vector2 HeaderSize = new Vector2(760f, 234f); // ขนาดป้ายหัวข้อ

        /// <summary>Fits a title inside the header signboard's flat navy face (x 99-1101, y 143-298 of 1200 x 369).</summary>
        internal static void PlaceOnHeaderFace(RectTransform rt) // จัดข้อความให้อยู่ในหน้าป้าย
        {
            Stretch(rt); // เต็มป้ายก่อน
            rt.offsetMin = new Vector2(HeaderSize.x * 110f / 1200f, HeaderSize.y * (369f - 292f) / 369f); // เว้นขอบซ้ายและล่าง
            rt.offsetMax = new Vector2(-HeaderSize.x * 110f / 1200f, -HeaderSize.y * 150f / 369f); // เว้นขอบขวาและบน
        }

        /// <summary>A centred image that keeps its sprite's aspect.</summary>
        private static Image CreateFittedImage(string name, Transform parent, Sprite sprite, Vector2 position, Vector2 size) // สร้างภาพกลางที่คงสัดส่วน
        {
            RectTransform rt = CreateRect(name, parent); // วัตถุใหม่
            PlaceCentered(rt, position, size); // วางตำแหน่งและขนาด
            Image img = AddImage(rt, sprite, Color.white, false, false); // ใส่ภาพ
            img.preserveAspect = true; // คงสัดส่วน
            return img; // คืนภาพ
        }

        private static Text CreateBoldText(string name, Transform parent, Font font, string content, int fontSize, TextAnchor anchor, Color color, // สร้างข้อความตัวหนาวางกลาง
            Vector2 position, Vector2 size) // ตำแหน่งและขนาด
        {
            Text text = CreateText(name, parent, font, content, fontSize, anchor, color); // สร้างข้อความ
            PlaceCentered(text.rectTransform, position, size); // วางตำแหน่ง
            text.fontStyle = FontStyle.Bold; // ตัวหนา
            return text; // คืนข้อความ
        }

        private static void AddOutline(Text text, bool thick) // ใส่ขอบสีเข้มให้ตัวอักษร
        {
            Outline outline = text.gameObject.AddComponent<Outline>(); // เพิ่มขอบ
            outline.effectColor = OutlineColor; // สีขอบ
            if (thick) outline.effectDistance = new Vector2(3f, -3f); // ขอบหนาขึ้น
        }

        private static Button CreateTextButton(string name, Transform parent, Sprite sprite, Font font, string labelText, // สร้างปุ่มมีข้อความ
            Vector2 position, Vector2 size, Color textColor, out Text label) // ตำแหน่ง ขนาด สีตัวอักษร และข้อความที่คืน
        {
            RectTransform rt = CreateRect(name, parent); // วัตถุปุ่ม
            PlaceCentered(rt, position, size); // วางตำแหน่งและขนาด
            Image img = AddImage(rt, sprite, Color.white, true, true); // ภาพปุ่ม
            Button button = rt.gameObject.AddComponent<Button>(); // เพิ่มปุ่ม
            button.targetGraphic = img; // ภาพที่เปลี่ยนสีตอนกด
            ColorBlock colors = button.colors; // สีของปุ่มแต่ละสถานะ
            colors.disabledColor = new Color(0.75f, 0.75f, 0.75f, 1f); // สีตอนกดไม่ได้
            button.colors = colors; // ใส่ค่ากลับ
            label = CreateText("Label", rt, font, labelText, 52, TextAnchor.MiddleCenter, textColor); // ข้อความบนปุ่ม
            Stretch(label.rectTransform); // เต็มปุ่ม
            label.rectTransform.offsetMin = new Vector2(0f, 10f); // ยกขึ้นเพราะภาพปุ่มมีขอบล่าง
            label.fontStyle = FontStyle.Bold; // ตัวหนา
            return button; // คืนปุ่ม
        }

        /// <summary>Full-screen dim layer that also blocks clicks behind it.</summary>
        private static RectTransform CreateOverlay(string name, Transform parent, float alpha) // ชั้นมืดเต็มจอที่กันการคลิก
        {
            RectTransform rt = CreateRect(name, parent); // วัตถุใหม่
            Stretch(rt); // เต็มจอ
            AddImage(rt, null, new Color(0f, 0f, 0f, alpha), false, true); // สีดำโปร่งและรับคลิก
            return rt; // คืนชั้นมืด
        }

        private static RectTransform CreateCard(string name, Transform parent, Sprite sprite, Vector2 position, Vector2 size) // สร้างการ์ดพื้นหลัง
        {
            RectTransform rt = CreateRect(name, parent); // วัตถุใหม่
            PlaceCentered(rt, position, size); // วางตำแหน่งและขนาด
            AddImage(rt, sprite, Color.white, true, true); // ภาพการ์ด
            return rt; // คืนการ์ด
        }

        private static Image AddImage(RectTransform rt, Sprite sprite, Color color, bool sliced, bool raycast) // เพิ่มภาพให้วัตถุ UI
        {
            Image img = rt.gameObject.AddComponent<Image>(); // เพิ่ม Image
            img.sprite = sprite; // ใส่ Sprite
            img.color = color; // ใส่สี
            img.type = sliced && sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple; // ใช้ 9-slice เมื่อมีขอบ
            img.raycastTarget = raycast; // รับคลิกหรือไม่
            return img; // คืนภาพ
        }

        private static RectTransform CreateRect(string name, Transform parent) // สร้างวัตถุ UI เปล่า
        {
            GameObject go = new GameObject(name, typeof(RectTransform)); // วัตถุที่มี RectTransform
            go.transform.SetParent(parent, false); // ใส่ไว้ใต้พ่อ
            return (RectTransform)go.transform; // คืน RectTransform
        }

        private static void Stretch(RectTransform rt) // ยืดให้เต็มพ่อ
        {
            rt.anchorMin = Vector2.zero; // ยึดมุมซ้ายล่าง
            rt.anchorMax = Vector2.one; // ยึดมุมขวาบน
            rt.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            rt.offsetMin = Vector2.zero; // ไม่เว้นขอบ
            rt.offsetMax = Vector2.zero; // ไม่เว้นขอบ
        }

        private static void PlaceCentered(RectTransform rt, Vector2 position, Vector2 size) // วางกลางพ่อพร้อมเลื่อนและขนาด
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); // ยึดกลาง
            rt.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            rt.sizeDelta = size; // ขนาด
            rt.anchoredPosition = position; // ตำแหน่ง
        }

        /// <summary>Anchored and pivoted at a screen corner (<paramref name="corner"/> 0/1 per axis), offset inward by <paramref name="offset"/>.</summary>
        private static void PlaceCorner(RectTransform rt, Vector2 corner, Vector2 offset, Vector2 size) // วางชิดมุมหรือขอบ
        {
            rt.anchorMin = rt.anchorMax = corner; // ยึดที่มุม
            rt.pivot = corner; // จุดหมุนที่มุม
            rt.sizeDelta = size; // ขนาด
            rt.anchoredPosition = offset; // ระยะเลื่อนจากมุม
        }

        private static Text CreateText(string name, Transform parent, Font font, string content, int size, TextAnchor anchor, Color color) // สร้างข้อความ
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

        // ------------------------------------------------------------------ assets

        internal static SuctionConfig GetOrCreateConfig() // โหลดหรือสร้างค่าปรับแต่งการดูด
        {
            SuctionConfig config = AssetDatabase.LoadAssetAtPath<SuctionConfig>(ConfigPath); // โหลดไฟล์เดิม
            if (config != null) return config; // มีแล้วใช้ของเดิม (เก็บค่าที่ดีไซเนอร์ปรับ)

            config = ScriptableObject.CreateInstance<SuctionConfig>(); // สร้างใหม่
            config.maps = new SuctionMapSettings[MapColours.Length]; // ช่องค่าของแต่ละแมพ
            for (int i = 0; i < MapColours.Length; i++) // วนทุกแมพ
            {
                config.maps[i] = new SuctionMapSettings { mapId = MapColours[i].id, orbColor = MapColours[i].orb, streakColor = MapColours[i].streak }; // ใส่สีเริ่มต้น
            }
            AssetDatabase.CreateAsset(config, ConfigPath); // บันทึกเป็นไฟล์
            return config; // คืนค่าปรับแต่ง
        }

        private static T GetOrCreateAsset<T>(string path) where T : ScriptableObject // โหลดหรือสร้างไฟล์ข้อมูล
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path); // โหลดไฟล์เดิม
            if (asset != null) return asset; // มีแล้วใช้ของเดิม
            asset = ScriptableObject.CreateInstance<T>(); // สร้างใหม่
            AssetDatabase.CreateAsset(asset, path); // บันทึกเป็นไฟล์
            return asset; // คืนไฟล์
        }

        /// <summary>
        /// The empty bottle Sam holds is open: a copy of Bottle.prefab whose mesh has the cork removed
        /// (every triangle above <see cref="CorkStartFraction"/> of the model's height). The original model
        /// and prefab are not changed. Returns the original when the copy cannot be made.
        /// </summary>
        internal static GameObject GetOrCreateOpenBottlePrefab() // โหลดหรือสร้างขวดเปิดจุก
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(OpenBottlePrefabPath); // หาขวดเปิดจุกเดิม
            if (existing != null) return existing; // มีแล้วใช้เลย
            var original = AssetDatabase.LoadAssetAtPath<GameObject>(BottlePrefabPath); // โหลดขวดต้นฉบับ
            if (original == null) return null; // ไม่มีขวดเลย
            MeshFilter sourceFilter = original.GetComponentInChildren<MeshFilter>(true); // หา Mesh ของขวด
            if (sourceFilter == null || sourceFilter.sharedMesh == null) return original; // ไม่มี Mesh ใช้ต้นฉบับ

            Mesh source = sourceFilter.sharedMesh; // Mesh ต้นฉบับ
            Vector3[] vertices = source.vertices; // จุดของ Mesh
            int[] triangles = source.triangles; // สามเหลี่ยมของ Mesh
            float bottom = source.bounds.min.z, top = source.bounds.max.z; // ก้นขวดและปากขวด
            float cut = bottom + (top - bottom) * CorkStartFraction; // ความสูงที่จุกเริ่ม
            var kept = new System.Collections.Generic.List<int>(triangles.Length); // สามเหลี่ยมที่เก็บไว้
            for (int t = 0; t < triangles.Length; t += 3) // วนทีละสามเหลี่ยม
            {
                float centreZ = (vertices[triangles[t]].z + vertices[triangles[t + 1]].z + vertices[triangles[t + 2]].z) / 3f; // ความสูงกลางสามเหลี่ยม
                if (centreZ >= cut) continue; // เป็นจุก ตัดทิ้ง
                kept.Add(triangles[t]); kept.Add(triangles[t + 1]); kept.Add(triangles[t + 2]); // เก็บสามเหลี่ยมนี้
            }

            var open = Object.Instantiate(source); // คัดลอก Mesh
            open.name = "Bottle_Open"; // ตั้งชื่อ
            open.subMeshCount = 1; // ใช้ชิ้นย่อยเดียว
            open.SetTriangles(kept, 0); // ใส่สามเหลี่ยมที่ไม่มีจุก
            open.RecalculateBounds(); // คำนวณกล่องครอบใหม่
            AssetDatabase.CreateAsset(open, OpenBottleMeshPath); // บันทึก Mesh

            GameObject copy = (GameObject)PrefabUtility.InstantiatePrefab(original); // วางขวดต้นฉบับชั่วคราว
            PrefabUtility.UnpackPrefabInstance(copy, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction); // แยกออกจาก Prefab เดิม
            copy.GetComponentInChildren<MeshFilter>(true).sharedMesh = open; // เปลี่ยนเป็น Mesh ไม่มีจุก
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(copy, OpenBottlePrefabPath); // บันทึกเป็น Prefab ใหม่
            Object.DestroyImmediate(copy); // ลบของชั่วคราว
            Debug.Log("[SuctionStageBuilder] Made the open bottle (" + (triangles.Length - kept.Count) / 3 + " cork triangles removed): " + OpenBottlePrefabPath); // แจ้งว่าสร้างเสร็จ
            return saved != null ? saved : original; // คืนขวดใหม่หรือต้นฉบับ
        }

        /// <summary>URP Lit, transparent, glossy: the see-through weather orb. Its colour is set per map at runtime.</summary>
        private static Material GetOrCreateOrbMaterial() // Material ลูกแก้วใสเงา
        {
            Material mat = GetOrCreateMaterial(OrbMaterialPath, "Universal Render Pipeline/Lit"); // โหลดหรือสร้าง
            MakeTransparent(mat, false); // ทำให้โปร่งใสแบบปกติ
            mat.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.55f)); // สีขาวโปร่งครึ่งหนึ่ง
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.85f); // ผิวมันวาว
            EditorUtility.SetDirty(mat); // บอกว่าไฟล์เปลี่ยน
            return mat; // คืน Material
        }

        /// <summary>URP Particles/Unlit, additive, untextured: thin glowing streaks (colour comes from the particles).</summary>
        internal static Material GetOrCreateStreakMaterial() // Material เส้นแสงเรืองแบบบวกแสง
        {
            Material mat = GetOrCreateMaterial(StreakMaterialPath, "Universal Render Pipeline/Particles/Unlit"); // โหลดหรือสร้าง
            MakeTransparent(mat, true); // ทำให้โปร่งใสแบบบวกแสง
            mat.SetColor("_BaseColor", Color.white); // สีขาว (สีจริงมาจากอนุภาค)
            EditorUtility.SetDirty(mat); // บอกว่าไฟล์เปลี่ยน
            return mat; // คืน Material
        }

        private static Material GetOrCreateMaterial(string path, string shaderName) // โหลดหรือสร้าง Material ด้วย Shader ที่ระบุ
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path); // โหลดไฟล์เดิม
            if (mat != null) return mat; // มีแล้วใช้เลย
            Shader shader = Shader.Find(shaderName); // หา Shader
            if (shader == null) // ไม่เจอ Shader
            {
                Debug.LogWarning("[SuctionStageBuilder] Shader not found: " + shaderName + " (is URP installed?)"); // เตือนว่าอาจไม่มี URP
                shader = Shader.Find("Sprites/Default"); // ใช้ Shader สำรอง
            }
            mat = new Material(shader); // สร้าง Material
            AssetDatabase.CreateAsset(mat, path); // บันทึกเป็นไฟล์
            return mat; // คืน Material
        }

        /// <summary>Sets URP's transparent surface options from script (what the material inspector would set).</summary>
        private static void MakeTransparent(Material mat, bool additive) // ตั้งค่าโปร่งใสของ URP
        {
            SetFloatIfPresent(mat, "_Surface", 1f); // ผิวแบบโปร่งใส
            SetFloatIfPresent(mat, "_Blend", additive ? 2f : 0f); // 2 = บวกแสง, 0 = อัลฟาปกติ
            SetFloatIfPresent(mat, "_SrcBlend", (float)BlendMode.SrcAlpha); // ผสมสีต้นทางตามอัลฟา
            SetFloatIfPresent(mat, "_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha); // ผสมสีปลายทาง
            SetFloatIfPresent(mat, "_SrcBlendAlpha", (float)BlendMode.One); // ผสมอัลฟาต้นทาง
            SetFloatIfPresent(mat, "_DstBlendAlpha", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha); // ผสมอัลฟาปลายทาง
            SetFloatIfPresent(mat, "_ZWrite", 0f); // ไม่เขียนความลึก
            SetFloatIfPresent(mat, "_AlphaClip", 0f); // ไม่ตัดอัลฟา
            SetFloatIfPresent(mat, "_Cull", (float)CullMode.Back); // ไม่วาดด้านหลัง
            mat.SetOverrideTag("RenderType", "Transparent"); // แท็กว่าโปร่งใส
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); // เปิดโหมดโปร่งใสใน Shader
            mat.DisableKeyword("_ALPHATEST_ON"); // ปิดการตัดอัลฟา
            mat.renderQueue = (int)RenderQueue.Transparent; // วาดในคิวของโปร่งใส
        }

        private static void SetFloatIfPresent(Material mat, string property, float value) // ตั้งค่าเมื่อ Material มีค่านั้น
        {
            if (mat.HasProperty(property)) mat.SetFloat(property, value); // มีค่าก็ตั้ง
        }

        private static UiSprites LoadUiSprites() => new UiSprites // โหลด Sprite ทั้งหมดของ UI
        {
            WoodPanel = LoadSprite(WoodPanelPath), // แผ่นไม้ใหญ่
            Header = LoadSprite(HeaderPath), // ป้ายหัวข้อ
            RoundWood = LoadSprite(RoundWoodPath), // ปุ่มกลมไม้
            RoundCream = LoadSprite(RoundCreamPath), // ปุ่มกลมครีม
            ButtonBlue = LoadSprite(ButtonBluePath), // ปุ่มสีเขียว
            BarBackground = LoadSprite(BarBackgroundPath), // กรอบหลอดเกจ
            BarFill = LoadSprite(BarFillPath), // เนื้อหลอดเกจ
            Star = LoadSprite(IconStarPath), // ไอคอนดาว
            Stopwatch = LoadSprite(IconStopwatchPath), // ไอคอนนาฬิกา
            Gem = LoadSprite(IconGemPath), // ไอคอนคริสตัล
        };

        /// <summary>Loads a UI sprite. All of them live under Assets/Art/UI/, whose import settings (borders) UiSheetImporter owns.</summary>
        private static Sprite LoadSprite(string path) // โหลด Sprite จากไฟล์
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path); // โหลด Sprite
            if (sprite == null) Debug.LogWarning("[SuctionStageBuilder] Sprite not found: " + path); // เตือนเมื่อไม่เจอ
            return sprite; // คืน Sprite
        }

        private static void EnsureFolder(string path) // สร้างโฟลเดอร์ถ้ายังไม่มี
        {
            if (AssetDatabase.IsValidFolder(path)) return; // มีแล้วก็จบ
            int slash = path.LastIndexOf('/'); // ตำแหน่ง / สุดท้าย
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1)); // สร้างโฟลเดอร์ในโฟลเดอร์แม่
        }

        // ------------------------------------------------------------------ serialization helpers

        private static void SetRefs(Object target, params (string field, Object value)[] values) // ใส่ค่าอ้างอิงให้ฟิลด์ที่บันทึกได้
        {
            SerializedObject so = new SerializedObject(target); // เปิดค่าที่บันทึกของวัตถุ
            foreach ((string field, Object value) in values) // วนทุกคู่ ชื่อฟิลด์-ค่า
            {
                SerializedProperty prop = so.FindProperty(field); // หาฟิลด์
                if (prop == null) // ไม่เจอฟิลด์
                {
                    Debug.LogError("[SuctionStageBuilder] Missing serialized field '" + field + "' on " + target.GetType().Name); // แจ้งข้อผิดพลาด
                    continue; // ข้ามไป
                }
                prop.objectReferenceValue = value; // ใส่ค่า
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }

        private static void SetRefArray(Object target, string field, Object[] values) // ใส่รายการอ้างอิงให้ฟิลด์อาร์เรย์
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

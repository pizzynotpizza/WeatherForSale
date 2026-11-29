#if UNITY_EDITOR
using System.Collections.Generic; // ใช้ List
using System.IO; // ใช้อ่าน/เขียนไฟล์รูป
using UnityEditor; // เครื่องมือของ Editor
using UnityEditor.SceneManagement; // สร้างและบันทึกฉาก
using UnityEngine; // API หลักของ Unity
using UnityEngine.EventSystems; // EventSystem ของ UI
using UnityEngine.InputSystem.UI; // โมดูลรับเมาส์/ทัชของ Input System
using UnityEngine.Rendering; // ตั้งค่าเงาและแสงรอบข้าง
using UnityEngine.SceneManagement; // ชนิด Scene
using UnityEngine.UI; // Canvas, Image, Text, Button
using WeatherForSale.Shop; // คลาสของร้านค้า
using WeatherForSale.UI; // คลาส UI ของเกม

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor
{
    /// <summary>
    /// Editor-only tool that builds the first-person shop scene: crops the map and bottle art into sprites,
    /// creates the shop data assets, places the counter props, customer points, a placeholder shop shell,
    /// town dressing and the full UI (Dialog, map panel, Achievement book, Pause, Loading, End of day), then saves
    /// Assets/Scenes/Shop.unity and puts it first in Build Settings.
    /// Refuses to run when Shop.unity already exists (the scene is hand-arranged).
    /// Batch: <c>-executeMethod WeatherForSale.EditorTools.ShopSceneBuilder.BuildFromCommandLine</c>.
    /// Implements: story-002 (Files: Assets/Scenes/Shop.unity).
    /// </summary>
    public static class ShopSceneBuilder // ตัวสร้างฉากร้านค้า
    {
        private const string ScenePath = "Assets/Scenes/Shop.unity"; // ที่เก็บฉากร้าน
        private const string DataFolder = "Assets/Data/Shop"; // โฟลเดอร์ข้อมูลร้าน
        private const string MaterialFolder = "Assets/Materials/Shop"; // โฟลเดอร์วัสดุของร้าน
        private const string MapsFolder = "Assets/Art/UI/Maps"; // โฟลเดอร์รูปแผนที่
        private const string BottlesFolder = "Assets/Art/UI/Bottles"; // โฟลเดอร์รูปขวด
        private const string PropsFolder = "Assets/Art/Props/"; // โฟลเดอร์พร็อพบนเคาน์เตอร์
        private const string CharactersFolder = "Assets/Art/Characters/"; // โฟลเดอร์ตัวละคร
        private const string Sheet = "Assets/Art/UI/Sheet/"; // ชีต UI ของเกม (ตัดจาก design/ref)
        private const string KayKitFolder = "Assets/ThirdParty/KayKit_Forest_Nature_Pack_1.0_EXTRA/Assets/fbx(unity)/Color1/"; // โมเดลต้นไม้ KayKit
        private const string MapBoardSource = "Docs/Reference/props/MapBoard/MapBoard_Front.png"; // รูปต้นฉบับกระดานแผนที่
        private const string BottleSource = "Docs/Reference/All Bottle.png"; // รูปต้นฉบับขวดทั้งหมด
        private static string MapSceneName(string displayName) => "Obby_" + displayName; // ชื่อฉากด่านของแต่ละแผนที่

        // กล้อง: สายตาของ Sam หลังเคาน์เตอร์ (เด็กสูงราว 1.4 ม.)
        private const float EyeHeight = 1.25f; // ความสูงสายตา
        private const float CameraBehindCounter = 0.55f; // ระยะกล้องหลังขอบเคาน์เตอร์ (ม.)
        private const float CameraPitch = 8f; // องศาก้มกล้อง
        private const float CameraFov = 60f; // มุมมองกล้อง
        private const float CustomerBeyondCounter = 1.0f; // ลูกค้ายืนห่างหน้าเคาน์เตอร์ (ม.)
        private const float CustomerSlideOffset = 4.5f; // ระยะด้านข้างที่ลูกค้าเดินเข้า/ออก
        private const float MapBoardYaw = 200f; // 180 = หันหาผู้เล่น, +20 = เอียงเข้าด้านใน
        // ตำแหน่งบนเคาน์เตอร์ (หน่วยเมตรของเคาน์เตอร์; +X ขวา, +Z ไปทางลูกค้า) ตามที่ผู้ใช้จัดไว้ 2026-11-23
        private static readonly Vector3 MapBoardPos = new Vector3(0.602f, 0.009f, -0.232f); // ตำแหน่งกระดานแผนที่
        private const float MapBoardScale = 0.713f; // ขนาดกระดานแผนที่
        private static readonly Vector3 CrystalBallPos = new Vector3(-0.75f, 0f, -0.24f); // ตำแหน่งลูกแก้ว
        private const float CrystalBallScale = 0.7f; // ขนาดลูกแก้ว
        private const float CrystalBallYaw = 135f; // หมุนลูกแก้วเข้าหากลางเคาน์เตอร์
        private static readonly Vector3 BottlePos = new Vector3(-0.05f, 0f, -0.2f); // ตำแหน่งขวด
        private static readonly Vector3 BookPos = new Vector3(-0.48f, 0f, -0.28f); // ตำแหน่งสมุดความสำเร็จ
        private const float BookYaw = 20f; // มุมหมุนสมุด
        private const float CounterYaw = 0f; // ด้านหน้าเคาน์เตอร์หันไปทางลูกค้า
        private const float CustomerFaceYaw = 180f; // หมุนลูกค้าให้หันหาผู้เล่น

        private static readonly Color SkyColor = new Color(0.55f, 0.78f, 0.96f); // สีท้องฟ้า
        private static readonly Color FloorColor = new Color(0.55f, 0.36f, 0.22f); // สีพื้น
        private static readonly Color WallColor = new Color(0.86f, 0.74f, 0.56f); // สีผนัง
        private static readonly Color BeamColor = new Color(0.42f, 0.26f, 0.15f); // สีคานไม้
        private static readonly Color AwningBlue = new Color(0.20f, 0.33f, 0.68f); // สีน้ำเงินของกันสาด
        private static readonly Color AwningWhite = new Color(0.96f, 0.95f, 0.90f); // สีขาวของกันสาด
        private static readonly Color StreetColor = new Color(0.78f, 0.72f, 0.62f); // สีถนน
        private static readonly Color BookCoverColor = new Color(0.18f, 0.27f, 0.58f); // สีปกสมุด
        private static readonly Color BookPageColor = new Color(0.98f, 0.93f, 0.80f); // สีหน้ากระดาษ
        private static readonly Color GoldColor = new Color(0.95f, 0.72f, 0.20f); // สีทอง
        private static readonly Color DarkBrownText = new Color(0.30f, 0.17f, 0.09f); // สีตัวอักษรน้ำตาลเข้ม
        private static readonly Color LanternColor = new Color(1f, 0.72f, 0.42f); // สีไฟตะเกียง

        // ------------------------------------------------------------------ crops

        private struct CropRegion // ช่องที่จะตัดจากรูปต้นฉบับ
        {
            public string Name; // ชื่อไฟล์ที่ได้
            public float X0, Y0, X1, Y1; // สัดส่วนของรูป (มุมซ้ายบนเป็นจุดเริ่ม)

            public CropRegion(string name, float x0, float y0, float x1, float y1) // สร้างช่องตัด
            {
                Name = name; X0 = x0; Y0 = y0; X1 = x1; Y1 = y1; // เก็บค่าทั้งหมด
            }
        }

        // รูปในหน้าเลือกแผนที่ (สัดส่วน 1.6:1) เล็กกว่าช่องและต่ำลงนิด ไม่ชนหัวข้อและกรอบ
        internal static readonly Vector2 MapPictureSize = new Vector2(480f, 300f); // ขนาดรูปแผนที่

        // MapSelectBoard.png บนการ์ดเลือกแผนที่ และตำแหน่งที่วาดแต่ละแผนที่ไว้ (หน่วยของการ์ด)
        internal static readonly Vector2 MapBoardArtCentre = new Vector2(0f, -55f); // จุดกลางรูปกระดาน
        internal static readonly Vector2 MapBoardArtSize = new Vector2(1147f, 740f); // ขนาดรูปกระดาน

        internal static Rect PaintedMapRect(string mapId) // กรอบของแผนที่ที่วาดบนกระดาน
        {
            switch (mapId) // เลือกตามรหัสแผนที่
            {
                case "rainforest": return new Rect(-264f, 106f, 493f, 292f); // ป่าฝน ซ้ายบน
                case "valley": return new Rect(261f, 102f, 497f, 300f); // หุบเขา ขวาบน
                case "desert": return new Rect(-266f, -226f, 497f, 311f); // ทะเลทราย ซ้ายล่าง
                case "glacier": return new Rect(265f, -220f, 504f, 330f); // ธารน้ำแข็ง ขวาล่าง
                default: return new Rect(0f, 0f, 480f, 300f); // ค่าเริ่มต้น
            }
        }
        internal static readonly Vector2 MapPictureNudge = new Vector2(0f, -18f); // เลื่อนรูปลงเล็กน้อย

        /// <summary>
        /// Gives the counter bottle one generated model per weather (Props/Bottles/Bottle{Rain,Wind,Sun,Snow}.fbx),
        /// as tall as the old model, plus a <see cref="CounterBottleVariants"/> that shows the one for the map just
        /// played. The old model stays as the fallback; the click collider stays on the bottle. Safe to run again.
        /// </summary>
        public static void AddCounterBottleVariants(GameObject bottle, ShopSession session) // ใส่ขวดแยกตามสภาพอากาศ
        {
            Transform old = bottle.transform.Find("Models"); // หาชุดโมเดลเก่า
            if (old != null) Object.DestroyImmediate(old.gameObject); // ลบของเก่าก่อน
            var fallback = new List<Renderer>(); // Renderer ของขวดเดิม
            var bounds = new Bounds(bottle.transform.position, Vector3.zero); // กรอบรวมของขวดเดิม
            bool any = false; // เจอ Renderer หรือยัง
            foreach (Renderer r in bottle.GetComponentsInChildren<Renderer>(true)) // วนทุก Renderer
            {
                fallback.Add(r); // เก็บไว้เป็นตัวสำรอง
                if (!any) { bounds = r.bounds; any = true; } else bounds.Encapsulate(r.bounds); // ขยายกรอบรวม
            }
            float height = any ? Mathf.Max(0.05f, bounds.size.y) : 0.3f; // ความสูงของขวดเดิม
            Vector3 bottomWorld = any ? new Vector3(bounds.center.x, bounds.min.y, bounds.center.z) : bottle.transform.position; // จุดก้นขวด

            var models = new GameObject("Models").transform; // กลุ่มโมเดลใหม่
            models.SetParent(bottle.transform, false); // ใส่ไว้ใต้ขวด
            Vector3 ls = bottle.transform.lossyScale; // สเกลจริงของขวด
            models.localScale = new Vector3(1f / ls.x, 1f / ls.y, 1f / ls.z); // หักสเกลออกให้ลูกใช้หน่วยเมตร
            models.position = bottomWorld; // วางที่ก้นขวด
            models.rotation = Quaternion.identity; // ไม่หมุน

            string[,] map = { { "rainforest", "BottleRain" }, { "valley", "BottleWind" }, { "desert", "BottleSun" }, { "glacier", "BottleSnow" } }; // แผนที่ -> โมเดลขวด
            var variants = new List<CounterBottleVariants.Variant>(); // รายการขวดที่สร้างได้
            for (int i = 0; i < map.GetLength(0); i++) // วนทุกแผนที่
            {
                MeshyPropBaker.PropMesh prop = MeshyPropBaker.BakeProp("Bottles", map[i, 1], MeshyPropBaker.ZUpFacingCamera); // โหลดโมเดลขวด
                if (prop == null) { Debug.LogWarning("[ShopSceneBuilder] Missing bottle model " + map[i, 1]); continue; } // ไม่มีโมเดลก็ข้าม
                GameObject go = MeshyPropBaker.PlaceProp(prop, map[i, 1], models, Vector3.zero, new Vector3(0f, height, 0f)); // วางขวดสูงเท่าเดิม
                go.SetActive(false); // ซ่อนไว้ก่อน
                variants.Add(new CounterBottleVariants.Variant { mapId = map[i, 0], model = go }); // จดคู่แผนที่กับขวด
            }
            if (variants.Count == 0) { Object.DestroyImmediate(models.gameObject); return; } // ไม่มีสักขวดก็เลิก

            GameObject fallbackRoot = null; // ขวดเดิมใช้เป็นตัวสำรอง
            foreach (Renderer r in fallback) // วน Renderer เดิม
            {
                if (r.gameObject == bottle) { r.enabled = false; continue; } // Renderer บนตัวขวดเอง ซ่อนถาวร
                fallbackRoot ??= r.gameObject; // ใช้ตัวแรกที่เจอเป็นตัวสำรอง
            }
            var comp = bottle.GetComponent<CounterBottleVariants>() ?? bottle.AddComponent<CounterBottleVariants>(); // หาหรือเพิ่มคอมโพเนนต์
            var so = new SerializedObject(comp); // เปิดค่าที่บันทึกได้
            so.FindProperty("session").objectReferenceValue = session; // ผูกข้อมูลรอบเล่น
            so.FindProperty("fallback").objectReferenceValue = fallbackRoot; // ผูกขวดสำรอง
            SerializedProperty list = so.FindProperty("variants"); // รายการขวด
            list.arraySize = variants.Count; // ตั้งจำนวน
            for (int i = 0; i < variants.Count; i++) // ใส่ทีละขวด
            {
                SerializedProperty element = list.GetArrayElementAtIndex(i); // ช่องที่ i
                element.FindPropertyRelative("mapId").stringValue = variants[i].mapId; // รหัสแผนที่
                element.FindPropertyRelative("model").objectReferenceValue = variants[i].model; // โมเดลขวด
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }

        internal const string PausePrefabPath = "Assets/Prefabs/UI/PauseMenu.prefab"; // ที่เก็บ prefab เมนูหยุด

        /// <summary>Saves the shop's menu button + Pause panel as a prefab so every gameplay scene gets the same one.</summary>
        internal static void SavePausePrefab(GameObject pauseHost) // บันทึกเมนูหยุดเป็น prefab
        {
            EnsureFolder("Assets/Prefabs"); // สร้างโฟลเดอร์ถ้ายังไม่มี
            EnsureFolder("Assets/Prefabs/UI"); // สร้างโฟลเดอร์ย่อย UI
            PrefabUtility.SaveAsPrefabAsset(pauseHost, PausePrefabPath); // บันทึก prefab
        }

        /// <summary>
        /// Adds the shared menu button + Pause panel (<see cref="PausePrefabPath"/>) on top of a gameplay canvas.
        /// Logs a warning and does nothing when the prefab is missing (build the Shop scene first).
        /// Usage: <c>ShopSceneBuilder.AddPauseMenu(canvasGo.transform);</c>
        /// </summary>
        public static void AddPauseMenu(Transform canvas) // ใส่เมนูหยุดลงใน Canvas ของด่าน
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PausePrefabPath); // โหลด prefab เมนูหยุด
            if (prefab == null) // ยังไม่มี prefab
            {
                Debug.LogWarning("[ShopSceneBuilder] " + PausePrefabPath + " missing; build the Shop scene first for the gameplay menu button."); // เตือนให้สร้างฉากร้านก่อน
                return; // ไม่ทำอะไรต่อ
            }
            var pause = (GameObject)PrefabUtility.InstantiatePrefab(prefab, canvas); // วางเมนูหยุดลง Canvas
            var rt = (RectTransform)pause.transform; // ตำแหน่งแบบ UI
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; // ยืดเต็มจอ
            rt.offsetMin = rt.offsetMax = Vector2.zero; // ไม่มีขอบเว้น
            rt.SetAsLastSibling(); // อยู่บนสุด เหนือ HUD และปุ่มสัมผัส
        }

        private static readonly CropRegion[] MapCrops = // ช่องตัดแผนที่จาก MapBoard_Front.png
        {
            new CropRegion("Map_Rainforest", 0.175f, 0.345f, 0.505f, 0.545f), // ป่าฝน
            new CropRegion("Map_Glacier", 0.505f, 0.345f, 0.825f, 0.545f), // ธารน้ำแข็ง
            new CropRegion("Map_Valley", 0.175f, 0.525f, 0.505f, 0.735f), // หุบเขา
            new CropRegion("Map_Desert", 0.475f, 0.515f, 0.825f, 0.725f), // ทะเลทราย
        };

        // All Bottle.png (1536 x 1024): แถว 1 คอลัมน์ 3 คือฝน; แถว 2 คือ ลม แดด หิมะ
        private static readonly CropRegion[] BottleCrops = // ช่องตัดขวด
        {
            new CropRegion("Bottle_Rain", 1015f / 1536f, 8f / 1024f, 1440f / 1536f, 496f / 1024f), // ขวดฝน
            new CropRegion("Bottle_Wind", 8f / 1536f, 510f / 1024f, 403f / 1536f, 1000f / 1024f), // ขวดลม
            new CropRegion("Bottle_Sun", 403f / 1536f, 510f / 1024f, 781f / 1536f, 1000f / 1024f), // ขวดแดด
            new CropRegion("Bottle_Snow", 781f / 1536f, 510f / 1024f, 1158f / 1536f, 1000f / 1024f), // ขวดหิมะ
        };

        // ------------------------------------------------------------------ data

        private struct MapSpec // ข้อมูลตั้งต้นของแผนที่
        {
            public string Id, DisplayName, Thumbnail, Bottle; // รหัส ชื่อ รูป และขวด
            public Vector2 GridPosition; // ตำแหน่งในตาราง (ใช้เมื่อไม่มีรูปกระดาน)

            public MapSpec(string id, string displayName, string thumbnail, string bottle, Vector2 grid) // สร้างข้อมูลแผนที่
            {
                Id = id; DisplayName = displayName; Thumbnail = thumbnail; Bottle = bottle; GridPosition = grid; // เก็บค่าทั้งหมด
            }
        }

        private static readonly MapSpec[] Maps = // แผนที่ทั้งสี่
        {
            new MapSpec("rainforest", "Rainforest", "MapArt_Rainforest", "Bottle_Rain", new Vector2(-300f, 190f)), // ป่าฝน
            new MapSpec("valley", "Valley", "MapArt_Valley", "Bottle_Wind", new Vector2(300f, 190f)), // หุบเขา
            new MapSpec("desert", "Desert", "MapArt_Desert", "Bottle_Sun", new Vector2(-300f, -210f)), // ทะเลทราย
            new MapSpec("glacier", "Glacier", "MapArt_Glacier", "Bottle_Snow", new Vector2(300f, -210f)), // ธารน้ำแข็ง
        };

        private struct CustomerSpec // ข้อมูลตั้งต้นของลูกค้า
        {
            public string Name, Folder, Weather, MapId, Problem, Thanks; // ชื่อ โฟลเดอร์ อากาศ แผนที่ ปัญหา คำขอบคุณ
            public string[][] Hints; // คำใบ้สามระดับ: คลุมเครือ แคบลง ชัดเจน

            public CustomerSpec(string name, string folder, string weather, string mapId, string problem, string[][] hints, string thanks) // สร้างข้อมูลลูกค้า
            {
                Name = name; Folder = folder; Weather = weather; MapId = mapId; Problem = problem; Hints = hints; Thanks = thanks; // เก็บค่าทั้งหมด
            }
        }

        // ประโยคปัญหามาจาก design/game-brief.md; คำใบ้ไม่เอ่ยชื่ออากาศหรือแผนที่ตรงๆ
        private static readonly CustomerSpec[] Customers = // ลูกค้าทั้งสี่คน
        {
            new CustomerSpec("Bob", "Bob", "rain", "rainforest", // Bob ต้องการฝน
                "My garden's gone bone-dry and nothing will grow. Got anything that'll make it lush and green again?", // ปัญหาของ Bob
                new[] // คำใบ้ของ Bob
                {
                    new[] // ระดับคลุมเครือ
                    {
                        "My plants look up at the sky every morning, waiting for a drink that never comes.", // คำใบ้ 1
                        "Even my watering can gave up. The whole garden needs a good soaking from above.", // คำใบ้ 2
                        "The soil cracks when I step on it. Everything in this town is dry as a biscuit.", // คำใบ้ 3
                    },
                    new[] // ระดับแคบลง
                    {
                        "My grandpa grew up somewhere so damp his clothes never dried and the trees grew taller than houses.", // คำใบ้ 1
                        "He said you could hear frogs sing from dawn until dusk, and moss grew on everything, even the roofs.", // คำใบ้ 2
                        "Where he lived, the air felt like a warm towel, and the leaves were as big as umbrellas.", // คำใบ้ 3
                    },
                    new[] // ระดับชัดเจน
                    {
                        "He said the sky opened up like a bucket every day at three.", // คำใบ้ 1
                        "Look for the place with a tall, thundering white ribbon of water pouring off a cliff.", // คำใบ้ 2
                        "It's the greenest corner of your map, with giant leaves and a river snaking through.", // คำใบ้ 3
                        "Grandpa's postcard showed palm trees, a roaring waterfall and a sky full of grey clouds. That's the place!", // คำใบ้ 4
                    },
                },
                "Rain at last! My garden will be lush and green again. Thank you!"), // คำขอบคุณของ Bob
            new CustomerSpec("Sprout", "Sprout", "wind", "valley", // Sprout ต้องการลม
                "My kite just won't fly! I need something to lift it back up into the sky!", // ปัญหาของ Sprout
                new[] // คำใบ้ของ Sprout
                {
                    new[] // ระดับคลุมเครือ
                    {
                        "The air here is so still, my kite just flops on the grass.", // คำใบ้ 1
                        "I ran all the way down the street and it still wouldn't lift. It needs something to push it up!", // คำใบ้ 2
                        "Even the flags in town hang down like wet socks. Nothing moves at all.", // คำใบ้ 3
                    },
                    new[] // ระดับแคบลง
                    {
                        "Grandpa says there's a place where tall orange rocks stand in rows, and the air rushes between them so hard your hat flies off.", // คำใบ้ 1
                        "He says the air squeezes through the gaps between the cliffs there and comes out whistling like a kettle.", // คำใบ้ 2
                        "His kite once flew so high there it took him a whole afternoon to reel it back in!", // คำใบ้ 3
                    },
                    new[] // ระดับชัดเจน
                    {
                        "Look for tall red rock towers and a big stone arch, with a river winding between them.", // คำใบ้ 1
                        "On your map there are white swirly lines curling between the cliffs. That's air that never sits still!", // คำใบ้ 2
                        "Grandpa says you can't even see the bottom there, just soft fluffy mist far below the rock towers.", // คำใบ้ 3
                        "On your map it's the top-right corner, where white wind streaks swirl around the red rock towers.", // คำใบ้ 4
                    },
                },
                "Whoosh! Look at my kite go! Thank you so much!"), // คำขอบคุณของ Sprout
            new CustomerSpec("Auntie Skye", "AuntieSkye", "sun", "desert", // Auntie Skye ต้องการแดด
                "My laundry's been soaking wet for three whole days! Do you know how hard that makes my life?", // ปัญหาของ Auntie Skye
                new[] // คำใบ้ของ Auntie Skye
                {
                    new[] // ระดับคลุมเครือ
                    {
                        "If only something warm and bright would beam down on my clothesline for a few hours.", // คำใบ้ 1
                        "Three days of grey drizzle and my socks still squelch. I'd give anything for some toasty weather.", // คำใบ้ 2
                        "Even my towels have started growing little green fuzzies. Ew!", // คำใบ้ 3
                    },
                    new[] // ระดับแคบลง
                    {
                        "I'd love a place so hot and dry that a puddle vanishes before you can step in it.", // คำใบ้ 1
                        "A friend told me about somewhere that hasn't seen a cloud in years. Their laundry dries before they finish hanging it!", // คำใบ้ 2
                        "Lizards nap on the rocks there, and the ground is so warm you could bake bread on it.", // คำใบ้ 3
                    },
                    new[] // ระดับชัดเจน
                    {
                        "Somewhere the clouds forget to visit, where the heat and dust have carved stones into giant arches.", // คำใบ้ 1
                        "Look for the big stone arch standing alone in the orange land on your map.", // คำใบ้ 2
                        "Golden hills, spiky green plants with pink flowers, and a sky that's always blue. That's what my friend described.", // คำใบ้ 3
                        "The brightest, driest corner of your map. That's where my laundry's dream lives!", // คำใบ้ 4
                    },
                },
                "Sunshine in a bottle! My laundry will be dry by lunchtime. You're a lifesaver!"), // คำขอบคุณของ Auntie Skye
            new CustomerSpec("Granny Ruby", "GrannyRuby", "snow", "glacier", // Granny Ruby ต้องการหิมะ
                "My grandchild wants to feel real winter cold just once. In all my years, I've never seen snow either.", // ปัญหาของ Granny Ruby
                new[] // คำใบ้ของ Granny Ruby
                {
                    new[] // ระดับคลุมเครือ
                    {
                        "Something soft and white that floats down and makes the whole town quiet... that's all we wish for.", // คำใบ้ 1
                        "My grandchild keeps asking what it feels like when the sky sends down little white feathers.", // คำใบ้ 2
                        "I have knitted three woolly scarves and never once had a reason to wear them.", // คำใบ้ 3
                    },
                    new[] // ระดับแคบลง
                    {
                        "When I was a girl, I heard of peaks so cold that what lands on them never melts, not even in summer.", // คำใบ้ 1
                        "Travellers say the mountains there glitter blue and white, and the air bites your nose.", // คำใบ้ 2
                        "They say your breath turns into little clouds the moment you speak there.", // คำใบ้ 3
                    },
                    new[] // ระดับชัดเจน
                    {
                        "My grandchild wants to build a little man with a carrot nose. Only the coldest, highest place will do.", // คำใบ้ 1
                        "Look for the tallest pointy mountains on your map, the ones with pale blue tops.", // คำใบ้ 2
                        "Pine trees wearing thick white coats, and tall cliffs that sparkle in the light.", // คำใบ้ 3
                        "On your map it's the bottom-right corner, with snowy mountains and a frozen blue lake.", // คำใบ้ 4
                    },
                },
                "Real snow... My grandchild will be so happy. Thank you, dear."), // คำขอบคุณของ Granny Ruby
        };

        // ------------------------------------------------------------------ dressing

        private struct DressingSpec // ต้นไม้ตกแต่งหนึ่งต้น
        {
            public string File; // ชื่อไฟล์โมเดล
            public float X, Z, Yaw; // ตำแหน่งและมุมหมุน

            public DressingSpec(string file, float x, float z, float yaw) // สร้างข้อมูลต้นไม้
            {
                File = file; X = x; Z = z; Yaw = yaw; // เก็บค่าทั้งหมด
            }
        }

        // ต้นไม้ KayKit สองต้นข้ามถนน (น้อยๆ เพื่อประหยัดงบ WebGL)
        private static readonly DressingSpec[] Nature = // รายการต้นไม้
        {
            new DressingSpec("Tree_2_B_Color1", -13f, 19f, 40f), // ต้นไม้ซ้าย
            new DressingSpec("Tree_4_A_Color1", 13.5f, 18f, 200f), // ต้นไม้ขวา
        };

        // ------------------------------------------------------------------ UI sprites (game UI sheet)

        private const string WoodPanelPath = Sheet + "PanelLarge.png"; // แผ่นป้ายใหญ่
        private const string DialogFramePath = Sheet + "DialogFrame.png"; // กรอบกล่องข้อความ
        private const string HeaderPath = Sheet + "RibbonBlue.png"; // ริบบิ้นหัวข้อ
        private const string LabelPath = Sheet + "CapsuleWood.png"; // ป้ายแคปซูลไม้
        private const string RoundWoodPath = Sheet + "RoundWood.png"; // ปุ่มไม้กลม
        private const string KnobPath = Sheet + "KeyCap.png"; // ปุ่มเลื่อนของสไลเดอร์
        private const string ButtonBluePath = Sheet + "BtnBlueA.png"; // ปุ่มสีเขียวใบไม้ (ชื่อไฟล์จากชีตเก่า)
        private const string ButtonWoodPath = Sheet + "BtnWoodA.png"; // ปุ่มไม้
        private const string BookPath = Sheet + "BookOpen.png"; // รูปสมุดเปิด
        private const string BarBackgroundPath = "Assets/Art/UI/Boss/PlayerFrame.png"; // พื้นหลังแถบ
        private const string BarFillPath = "Assets/Art/UI/Boss/PlayerFillGreen.png"; // ไส้แถบสีเขียว
        private const string ArrowPath = Sheet + "IconBack.png"; // ลูกศรไปต่อ
        private const string IconMenuPath = Sheet + "IconMenu.png"; // ไอคอนเมนู
        private const string IconClosePath = Sheet + "IconClose.png"; // ไอคอนปิด
        private const string IconLockPath = Sheet + "IconLock.png"; // ไอคอนกุญแจล็อก
        private const string IconTrophyPath = Sheet + "IconTrophy.png"; // ไอคอนถ้วยรางวัล

        private sealed class UiSprites // รวม Sprite ของ UI
        {
            public Sprite WoodPanel, DialogFrame, Header, Label, RoundWood, Knob, ButtonBlue, ButtonWood, Book, // Sprite ชุดแรก
                BarBackground, BarFill, Arrow, IconMenu, IconClose, IconLock, IconTrophy; // Sprite ชุดที่สอง
        }

        // ------------------------------------------------------------------ entry points

        // Shop.unity ผู้ใช้จัดเองแล้ว: ห้ามเขียนทับ ถ้าจะสร้างใหม่ให้ลบหรือเปลี่ยนชื่อฉากก่อน
        private static bool SceneLocked() // ฉากร้านมีอยู่แล้วหรือไม่
        {
            if (!File.Exists(ScenePath)) return false; // ยังไม่มีฉาก สร้างได้
            Debug.LogWarning("[ShopSceneBuilder] " + ScenePath + " already exists and is hand-arranged; not rebuilding it. " // เตือนว่าไม่สร้างทับ
                             + "Delete or rename the scene first to build a new one."); // บอกวิธีสร้างใหม่
            return true; // ล็อกอยู่
        }

        /// <summary>Menu entry: builds and saves the shop scene (only when Shop.unity is missing).</summary>
        [MenuItem("Weather For Sale/Build Shop Scene (only when Shop.unity is missing)")] // เมนูใน Editor
        public static void BuildFromMenu() // สร้างจากเมนู
        {
            if (SceneLocked()) return; // มีฉากแล้วไม่สร้าง
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; // ผู้ใช้ยกเลิกการบันทึก
            Build(); // สร้างฉาก
        }

        /// <summary>Batch-mode entry point (<c>-executeMethod</c>). Exits non-zero on failure.</summary>
        public static void BuildFromCommandLine() // สร้างจากคอมมานด์ไลน์
        {
            if (SceneLocked()) return; // มีฉากแล้วไม่สร้าง
            try // ดักข้อผิดพลาดระหว่างสร้าง
            {
                Build(); // สร้างฉาก
            }
            catch (System.Exception e) // เกิดข้อผิดพลาด
            {
                Debug.LogException(e); // แสดงข้อผิดพลาด
                EditorApplication.Exit(1); // ปิดพร้อมรหัสล้มเหลว
            }
        }

        private static void Build() // สร้างฉากร้านทั้งหมด
        {
            foreach (string folder in new[] { "Assets/Data", DataFolder, "Assets/Scenes", "Assets/Materials", MaterialFolder, // โฟลเดอร์ที่ต้องมี
                         "Assets/Art", "Assets/Art/UI", MapsFolder, BottlesFolder }) // (ตามลำดับเดิม)
                EnsureFolder(folder); // สร้างโฟลเดอร์ถ้ายังไม่มี

            // เขียนรูปที่ตัดก่อน NewScene ได้ เพราะยังไม่ถือ reference ใดๆ
            CropImage(MapBoardSource, MapsFolder, MapCrops); // ตัดรูปแผนที่
            CropImage(BottleSource, BottlesFolder, BottleCrops); // ตัดรูปขวด

            // NewScene ล้าง asset ที่ไม่ใช้ จึงต้องโหลด asset ทั้งหมดหลังจากนี้
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // เปิดฉากว่างใหม่

            // --- ข้อมูล
            ShopUiConfig uiConfig = GetOrCreateAsset<ShopUiConfig>(DataFolder + "/ShopUiConfig.asset"); // ค่าตั้ง UI
            ShopStrings strings = GetOrCreateAsset<ShopStrings>(DataFolder + "/ShopStrings.asset"); // ข้อความในร้าน
            ShopAudioSettings audioSettings = GetOrCreateAsset<ShopAudioSettings>(DataFolder + "/ShopAudioSettings.asset"); // ค่าตั้งเสียง
            ShopSession session = GetOrCreateAsset<ShopSession>(DataFolder + "/ShopSession.asset"); // ข้อมูลรอบเล่น
            MapCatalog catalog = GetOrCreateMapCatalog(); // รายการแผนที่
            CustomerRoster roster = GetOrCreateRoster(); // รายชื่อลูกค้า
            UiSprites sprites = LoadUiSprites(); // โหลด Sprite ของ UI

            // --- สภาพแวดล้อมและแสง
            SetupLighting(); // ตั้งแสง
            GameObject world = new GameObject("World"); // กลุ่มของในฉาก
            GameObject counter = PlacePrefab(PropsFolder + "Counter/Counter.prefab", Vector3.zero, CounterYaw, world.transform); // วางเคาน์เตอร์
            Bounds counterBounds = counter != null ? WorldBounds(counter) : new Bounds(new Vector3(0f, 0.49f, 0f), new Vector3(2.8f, 0.98f, 1.1f)); // ขนาดเคาน์เตอร์ (มีค่าสำรอง)
            float top = counterBounds.max.y; // ความสูงผิวเคาน์เตอร์
            float frontZ = counterBounds.max.z; // ขอบหน้า
            float backZ = counterBounds.min.z; // ขอบหลัง

            BuildShell(world.transform, frontZ, backZ); // สร้างตัวร้าน
            BuildNature(world.transform); // วางต้นไม้
            BuildTown(world.transform); // วางเมือง

            // --- ของบนเคาน์เตอร์
            GameObject props = new GameObject("CounterProps"); // กลุ่มของบนเคาน์เตอร์
            props.transform.SetParent(world.transform, false); // ใส่ไว้ใน World
            GameObject crystalBall = PlacePrefab(PropsFolder + "CrystalBall/CrystalBall.prefab", CrystalBallPos + Vector3.up * top, CrystalBallYaw, props.transform); // วางลูกแก้ว
            if (crystalBall != null) crystalBall.transform.localScale = Vector3.one * CrystalBallScale; // ปรับขนาดลูกแก้ว

            GameObject mapBoard = PlacePrefab(PropsFolder + "MapBoard/MapBoard.prefab", MapBoardPos + Vector3.up * top, MapBoardYaw, props.transform); // วางกระดานแผนที่
            if (mapBoard != null) mapBoard.transform.localScale = Vector3.one * MapBoardScale; // ปรับขนาดก่อนใส่ collider
            BoxCollider mapCollider = mapBoard != null ? AddFittedCollider(mapBoard, 1.05f) : null; // กล่องคลิกของกระดาน

            GameObject bottle = PlacePrefab(PropsFolder + "Bottle/Bottle.prefab", BottlePos + Vector3.up * top, 0f, props.transform); // วางขวด
            BoxCollider bottleCollider = bottle != null ? AddFittedCollider(bottle, 1.6f) : null; // กล่องคลิกของขวด (ใหญ่ขึ้น)
            if (bottle != null) // มีขวด
            {
                AddCounterBottleVariants(bottle, session); // ใส่ขวดตามสภาพอากาศ
                bottle.SetActive(false); // ซ่อนไว้จนกว่าจะได้ขวด
            }

            GameObject book = BuildBookStandIn(props.transform, BookPos + Vector3.up * top, BookYaw); // สร้างสมุดความสำเร็จ
            BoxCollider bookCollider = book.GetComponent<BoxCollider>(); // กล่องคลิกของสมุด

            PlacePrefab(PropsFolder + "Bookshelf/Bookshelf.prefab", new Vector3(-1.75f, 0f, -0.1f), 90f, world.transform); // วางชั้นหนังสือ

            // --- กล้อง
            GameObject camGo = new GameObject("Main Camera"); // วัตถุกล้องหลัก
            camGo.tag = "MainCamera"; // ติดแท็กกล้องหลัก
            Camera cam = camGo.AddComponent<Camera>(); // เพิ่มกล้อง
            cam.clearFlags = CameraClearFlags.SolidColor; // พื้นหลังสีเดียว
            cam.backgroundColor = SkyColor; // สีท้องฟ้า
            cam.fieldOfView = CameraFov; // มุมมอง
            cam.nearClipPlane = 0.05f; // ระยะใกล้สุด
            cam.farClipPlane = 120f; // ระยะไกลสุด
            camGo.AddComponent<AudioListener>(); // ตัวรับเสียง
            camGo.transform.SetPositionAndRotation(new Vector3(0f, EyeHeight, backZ - CameraBehindCounter), Quaternion.Euler(CameraPitch, 0f, 0f)); // วางกล้องหลังเคาน์เตอร์

            // --- ลูกค้า
            GameObject customersGo = new GameObject("Customers"); // กลุ่มลูกค้า
            float standZ = frontZ + CustomerBeyondCounter; // แนวที่ลูกค้ายืน
            Transform stand = CreatePoint("StandPoint", customersGo.transform, new Vector3(0f, 0f, standZ)); // จุดยืนหน้าเคาน์เตอร์
            Transform enter = CreatePoint("EnterFrom", customersGo.transform, new Vector3(CustomerSlideOffset, 0f, standZ)); // จุดเดินเข้า
            Transform exit = CreatePoint("ExitTo", customersGo.transform, new Vector3(-CustomerSlideOffset, 0f, standZ)); // จุดเดินออก
            CustomerController customerController = customersGo.AddComponent<CustomerController>(); // ตัวควบคุมลูกค้า
            SetRefs(customerController, // ผูกค่าให้ตัวควบคุมลูกค้า
                ("config", uiConfig), ("settings", audioSettings), // ค่าตั้ง UI และเสียง
                ("standPoint", stand), ("enterFrom", enter), ("exitTo", exit)); // จุดต่างๆ
            SetFloat(customerController, "faceCounterYaw", CustomerFaceYaw); // มุมหันหน้าหาผู้เล่น

            // --- EventSystem (Input System: เมาส์ + ทัช)
            GameObject esGo = new GameObject("EventSystem"); // วัตถุ EventSystem
            esGo.AddComponent<EventSystem>(); // เพิ่ม EventSystem
            InputSystemUIInputModule uiModule = esGo.AddComponent<InputSystemUIInputModule>(); // โมดูลรับอินพุต UI
            if (uiModule.actionsAsset == null) uiModule.AssignDefaultActions(); // ใช้ปุ่มเริ่มต้นถ้ายังไม่มี

            // --- ระบบต่างๆ
            GameObject systems = new GameObject("ShopSystems"); // กลุ่มระบบของร้าน
            ShopPointerInput pointer = systems.AddComponent<ShopPointerInput>(); // ระบบคลิกของในร้าน
            SetRefs(pointer, ("viewCamera", cam), ("config", uiConfig)); // ผูกกล้องและค่าตั้ง
            SetPointerTargets(pointer, // ตั้งของที่คลิกได้
                (ShopClickTarget.MapBoard, mapCollider, mapBoard != null ? mapBoard.transform : null), // กระดานแผนที่
                (ShopClickTarget.Bottle, bottleCollider, bottle != null ? bottle.transform : null), // ขวด
                (ShopClickTarget.AchievementBook, bookCollider, book.transform)); // สมุดความสำเร็จ
            ShopFlowController flow = systems.AddComponent<ShopFlowController>(); // ตัวคุมลำดับเหตุการณ์ในร้าน
            ShopDebugInput debugInput = systems.AddComponent<ShopDebugInput>(); // ปุ่มลัดดีบัก
            SetRefs(debugInput, ("session", session), ("flow", flow)); // ผูกค่าให้ดีบัก

            BuildUi(flow, pointer, customerController, bottle, catalog, roster, session, strings, uiConfig, audioSettings, sprites); // สร้าง UI ทั้งหมด

            EditorSceneManager.MarkSceneDirty(scene); // ทำเครื่องหมายว่าฉากเปลี่ยน
            EditorSceneManager.SaveScene(scene, ScenePath); // บันทึกฉาก
            AppendToBuildSettings(ScenePath); // ใส่ฉากใน Build Settings
            AssetDatabase.SaveAssets(); // บันทึก asset
            AssetDatabase.Refresh(); // รีเฟรชโปรเจกต์

            Debug.Log("[ShopSceneBuilder] Built " + ScenePath + " (counter top " + top.ToString("0.00") // แจ้งว่าสร้างเสร็จ
                      + " m, front z " + frontZ.ToString("0.00") + ", back z " + backZ.ToString("0.00") + ")."); // พร้อมขนาดเคาน์เตอร์
        }

        // ------------------------------------------------------------------ data assets

        private static T GetOrCreateAsset<T>(string path) where T : ScriptableObject // โหลดหรือสร้าง asset ข้อมูล
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path); // ลองโหลดก่อน
            if (asset != null) return asset; // มีแล้วใช้ของเดิม (เก็บค่าที่ปรับไว้)
            asset = ScriptableObject.CreateInstance<T>(); // สร้างใหม่
            AssetDatabase.CreateAsset(asset, path); // บันทึกเป็นไฟล์
            return asset; // คืนค่า
        }

        private static MapCatalog GetOrCreateMapCatalog() // โหลดหรือสร้างรายการแผนที่
        {
            string path = DataFolder + "/MapCatalog.asset"; // ที่เก็บรายการแผนที่
            MapCatalog catalog = AssetDatabase.LoadAssetAtPath<MapCatalog>(path); // ลองโหลด
            if (catalog == null) // ยังไม่มี
            {
                catalog = ScriptableObject.CreateInstance<MapCatalog>(); // สร้างใหม่
                catalog.maps = new MapEntry[Maps.Length]; // ช่องตามจำนวนแผนที่
                for (int i = 0; i < Maps.Length; i++) // ใส่ทีละแผนที่
                {
                    catalog.maps[i] = new MapEntry // ข้อมูลแผนที่หนึ่งอัน
                    {
                        id = Maps[i].Id, // รหัส
                        displayName = Maps[i].DisplayName, // ชื่อที่แสดง
                        sceneName = MapSceneName(Maps[i].DisplayName), // ชื่อฉากด่าน
                    };
                }
                catalog.minLoadingSeconds = 5f; // เวลาโหลดขั้นต่ำ
                AssetDatabase.CreateAsset(catalog, path); // บันทึกเป็นไฟล์
            }

            // ผูก Sprite ใหม่ทุกครั้งที่สร้าง จะได้ใช้รูปล่าสุดเสมอ
            foreach (MapEntry entry in catalog.maps) // วนทุกแผนที่ในรายการ
            {
                if (entry == null) continue; // ข้ามช่องว่าง
                foreach (MapSpec spec in Maps) // หาข้อมูลตั้งต้นที่ตรงกัน
                {
                    if (spec.Id != entry.id) continue; // ไม่ตรงก็ข้าม
                    if (entry.thumbnail == null || entry.thumbnail.name.StartsWith("Map_")) entry.thumbnail = LoadSprite(MapsFolder + "/" + spec.Thumbnail + ".png", Vector4.zero); // เปลี่ยนรูปตัดเก่าเป็นรูปวาด
                    if (entry.bottleSprite == null) entry.bottleSprite = LoadSprite(BottlesFolder + "/" + spec.Bottle + ".png", Vector4.zero); // ใส่รูปขวดถ้ายังไม่มี
                }
            }
            EditorUtility.SetDirty(catalog); // ทำเครื่องหมายว่าเปลี่ยน
            return catalog; // คืนรายการแผนที่
        }

        private static CustomerRoster GetOrCreateRoster() // โหลดหรือสร้างรายชื่อลูกค้า
        {
            var list = new List<CustomerData>(); // ข้อมูลลูกค้าทั้งหมด
            foreach (CustomerSpec spec in Customers) // วนทีละลูกค้า
            {
                string path = DataFolder + "/Customer_" + spec.Folder + ".asset"; // ที่เก็บข้อมูลลูกค้า
                CustomerData data = AssetDatabase.LoadAssetAtPath<CustomerData>(path); // ลองโหลด
                if (data == null) // ยังไม่มี
                {
                    data = ScriptableObject.CreateInstance<CustomerData>(); // สร้างใหม่
                    data.displayName = spec.Name; // ชื่อ
                    data.weatherWord = spec.Weather; // อากาศที่ต้องการ
                    data.correctMapId = spec.MapId; // แผนที่ที่ถูก
                    data.problemLine = spec.Problem; // ประโยคปัญหา
                    data.hintsVague = (string[])spec.Hints[0].Clone(); // คำใบ้คลุมเครือ
                    data.hintsNarrow = (string[])spec.Hints[1].Clone(); // คำใบ้แคบลง
                    data.hintsClear = (string[])spec.Hints[2].Clone(); // คำใบ้ชัดเจน
                    data.thankYouLine = spec.Thanks; // คำขอบคุณ
                    AssetDatabase.CreateAsset(data, path); // บันทึกเป็นไฟล์
                }
                if (data.prefab == null) // ยังไม่มีโมเดล
                {
                    data.prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CharactersFolder + spec.Folder + "/" + spec.Folder + ".prefab"); // โหลดโมเดลลูกค้า
                    if (data.prefab == null) Debug.LogWarning("[ShopSceneBuilder] Missing customer prefab for " + spec.Name); // เตือนถ้าไม่เจอ
                }
                EditorUtility.SetDirty(data); // ทำเครื่องหมายว่าเปลี่ยน
                list.Add(data); // เพิ่มเข้ารายการ
            }

            string rosterPath = DataFolder + "/CustomerRoster.asset"; // ที่เก็บรายชื่อลูกค้า
            CustomerRoster roster = AssetDatabase.LoadAssetAtPath<CustomerRoster>(rosterPath); // ลองโหลด
            if (roster == null) // ยังไม่มี
            {
                roster = ScriptableObject.CreateInstance<CustomerRoster>(); // สร้างใหม่
                roster.customers = list.ToArray(); // ใส่ลูกค้าทั้งหมด
                AssetDatabase.CreateAsset(roster, rosterPath); // บันทึกเป็นไฟล์
            }
            else if (roster.Count == 0) // มีแต่ว่าง
            {
                roster.customers = list.ToArray(); // ใส่ลูกค้าทั้งหมด
            }
            EditorUtility.SetDirty(roster); // ทำเครื่องหมายว่าเปลี่ยน
            return roster; // คืนรายชื่อ
        }

        // ------------------------------------------------------------------ image crops / sprites

        private static string ProjectRoot => Directory.GetParent(Application.dataPath).FullName; // โฟลเดอร์รากของโปรเจกต์

        private static void CropImage(string sourceRelative, string outFolder, CropRegion[] regions) // ตัดรูปเป็นชิ้นๆ
        {
            string full = Path.Combine(ProjectRoot, sourceRelative); // ที่อยู่เต็มของรูปต้นฉบับ
            if (!File.Exists(full)) // ไม่เจอรูป
            {
                Debug.LogWarning("[ShopSceneBuilder] Source image not found: " + full); // เตือน
                return; // เลิก
            }
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false); // เท็กซ์เจอร์ชั่วคราว
            if (!source.LoadImage(File.ReadAllBytes(full))) // อ่านรูปไม่ได้
            {
                Debug.LogWarning("[ShopSceneBuilder] Could not decode " + full); // เตือน
                Object.DestroyImmediate(source); // ทิ้งเท็กซ์เจอร์
                return; // เลิก
            }
            int width = source.width; // ความกว้างรูป
            int height = source.height; // ความสูงรูป

            foreach (CropRegion region in regions) // ตัดทีละช่อง
            {
                int x0 = Mathf.Clamp(Mathf.RoundToInt(region.X0 * width), 0, width - 1); // ขอบซ้าย
                int x1 = Mathf.Clamp(Mathf.RoundToInt(region.X1 * width), x0 + 1, width); // ขอบขวา
                int top0 = Mathf.Clamp(Mathf.RoundToInt(region.Y0 * height), 0, height - 1); // ขอบบน
                int top1 = Mathf.Clamp(Mathf.RoundToInt(region.Y1 * height), top0 + 1, height); // ขอบล่าง
                int w = x1 - x0; // ความกว้างชิ้น
                int h = top1 - top0; // ความสูงชิ้น
                int yFromBottom = height - top1; // Texture2D นับแถวจากล่าง

                var crop = new Texture2D(w, h, TextureFormat.RGBA32, false); // เท็กซ์เจอร์ของชิ้นที่ตัด
                crop.SetPixels(source.GetPixels(x0, yFromBottom, w, h)); // คัดลอกพิกเซล
                crop.Apply(); // ยืนยันพิกเซล
                string assetPath = outFolder + "/" + region.Name + ".png"; // ที่เก็บไฟล์ชิ้นนี้
                File.WriteAllBytes(Path.Combine(ProjectRoot, assetPath), crop.EncodeToPNG()); // เขียนเป็น PNG
                Object.DestroyImmediate(crop); // ทิ้งเท็กซ์เจอร์ชั่วคราว

                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate); // นำเข้าไฟล์ใหม่
                ConfigureSprite(assetPath, Vector4.zero); // ตั้งเป็น Sprite
            }
            Object.DestroyImmediate(source); // ทิ้งรูปต้นฉบับในหน่วยความจำ
        }

        private static void ConfigureSprite(string path, Vector4 border) // ตั้งค่านำเข้าเป็น Sprite
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter; // ตัวนำเข้ารูป
            if (importer == null) return; // ไม่ใช่รูปก็เลิก

            bool changed = false; // มีค่าเปลี่ยนไหม
            if (importer.textureType != TextureImporterType.Sprite) { importer.textureType = TextureImporterType.Sprite; changed = true; } // เป็น Sprite
            if (importer.spriteImportMode != SpriteImportMode.Single) { importer.spriteImportMode = SpriteImportMode.Single; changed = true; } // Sprite เดี่ยว
            if (importer.mipmapEnabled) { importer.mipmapEnabled = false; changed = true; } // ปิด mipmap
            if (!importer.alphaIsTransparency) { importer.alphaIsTransparency = true; changed = true; } // ใช้ alpha เป็นความโปร่งใส
            if (importer.spriteBorder != border) { importer.spriteBorder = border; changed = true; } // ขอบ 9-slice

            var settings = new TextureImporterSettings(); // ค่าตั้งละเอียด
            importer.ReadTextureSettings(settings); // อ่านค่าปัจจุบัน
            if (settings.spriteMeshType != SpriteMeshType.FullRect) // ยังไม่ใช่สี่เหลี่ยมเต็ม
            {
                settings.spriteMeshType = SpriteMeshType.FullRect; // จำเป็นสำหรับ 9-slice
                importer.SetTextureSettings(settings); // ใช้ค่าใหม่
                changed = true; // มีการเปลี่ยน
            }
            if (changed) importer.SaveAndReimport(); // นำเข้าใหม่เมื่อมีค่าเปลี่ยน
        }

        private static Sprite LoadSprite(string path, Vector4 border) // โหลด Sprite
        {
            if (!path.StartsWith("Assets/Art/UI/")) ConfigureSprite(path, border); // ชีต UI ใช้ขอบจาก UiSheetImporter อยู่แล้ว
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path); // โหลด Sprite
            if (sprite == null) Debug.LogWarning("[ShopSceneBuilder] Sprite not found: " + path); // เตือนถ้าไม่เจอ
            return sprite; // คืนค่า
        }

        private static UiSprites LoadUiSprites() => new UiSprites // โหลด Sprite ของ UI ทั้งชุด
        {
            WoodPanel = LoadSprite(WoodPanelPath, new Vector4(48f, 48f, 48f, 48f)), // แผ่นป้ายใหญ่
            DialogFrame = LoadSprite(DialogFramePath, Vector4.zero), // กรอบข้อความ
            Header = LoadSprite(HeaderPath, Vector4.zero), // ริบบิ้นหัวข้อ
            Label = LoadSprite(LabelPath, Vector4.zero), // ป้ายแคปซูล
            RoundWood = LoadSprite(RoundWoodPath, Vector4.zero), // ปุ่มไม้กลม
            Knob = LoadSprite(KnobPath, Vector4.zero), // ปุ่มสไลเดอร์
            ButtonBlue = LoadSprite(ButtonBluePath, new Vector4(50f, 50f, 50f, 50f)), // ปุ่มเขียว
            ButtonWood = LoadSprite(ButtonWoodPath, new Vector4(50f, 50f, 50f, 50f)), // ปุ่มไม้
            Book = LoadSprite(BookPath, Vector4.zero), // สมุด
            BarBackground = LoadSprite(BarBackgroundPath, new Vector4(32f, 0f, 32f, 0f)), // พื้นหลังแถบ
            BarFill = LoadSprite(BarFillPath, new Vector4(32f, 0f, 32f, 0f)), // ไส้แถบ
            Arrow = LoadSprite(ArrowPath, Vector4.zero), // ลูกศร
            IconMenu = LoadSprite(IconMenuPath, Vector4.zero), // ไอคอนเมนู
            IconClose = LoadSprite(IconClosePath, Vector4.zero), // ไอคอนปิด
            IconLock = LoadSprite(IconLockPath, Vector4.zero), // ไอคอนล็อก
            IconTrophy = LoadSprite(IconTrophyPath, Vector4.zero), // ไอคอนถ้วย
        };

        // ------------------------------------------------------------------ world

        private static void SetupLighting() // ตั้งแสงของฉาก
        {
            RenderSettings.ambientMode = AmbientMode.Flat; // แสงรอบข้างสีเดียว
            RenderSettings.ambientLight = new Color(0.64f, 0.57f, 0.50f); // สีแสงรอบข้าง
            RenderSettings.fog = true; // เปิดหมอก
            RenderSettings.fogMode = FogMode.Linear; // หมอกแบบเส้นตรง
            RenderSettings.fogColor = SkyColor; // สีหมอกเท่าท้องฟ้า
            RenderSettings.fogStartDistance = 25f; // หมอกเริ่มที่ระยะนี้
            RenderSettings.fogEndDistance = 90f; // หมอกทึบสุดที่ระยะนี้

            // แดดอุ่นจากด้านหลังผู้เล่น ให้หน้าลูกค้าสว่าง
            GameObject sunGo = new GameObject("Sun"); // วัตถุดวงอาทิตย์
            Light sun = sunGo.AddComponent<Light>(); // เพิ่มแสง
            sun.type = LightType.Directional; // แสงทิศทาง
            sun.color = new Color(1f, 0.9f, 0.75f); // สีแดดอุ่น
            sun.intensity = 1.3f; // ความแรง
            sun.shadows = LightShadows.Soft; // เงานุ่ม
            sunGo.transform.rotation = Quaternion.Euler(35f, 20f, 0f); // ทิศของแดด

            CreatePointLight("LanternLight_L", new Vector3(-1.5f, 2.1f, 0.4f)); // ตะเกียงซ้ายในร้าน
            CreatePointLight("LanternLight_R", new Vector3(1.5f, 2.1f, 0.4f)); // ตะเกียงขวาในร้าน
        }

        private static void CreatePointLight(string name, Vector3 position) // สร้างไฟตะเกียง
        {
            GameObject go = new GameObject(name); // วัตถุไฟ
            go.transform.position = position; // ตำแหน่ง
            Light light = go.AddComponent<Light>(); // เพิ่มแสง
            light.type = LightType.Point; // แสงจุด
            light.color = LanternColor; // สีตะเกียง
            light.intensity = 2f; // ความแรง
            light.range = 4.5f; // ระยะส่อง
            light.shadows = LightShadows.None; // ไม่มีเงา
        }

        /// <summary>Placeholder shop building: floor, walls, ceiling, front posts, header beam, striped awning, street.</summary>
        private static void BuildShell(Transform parent, float frontZ, float backZ) // สร้างตัวร้านชั่วคราว
        {
            Material floor = GetOrCreateMaterial("Shop_Floor", FloorColor); // วัสดุพื้น
            Material wall = GetOrCreateMaterial("Shop_Wall", WallColor); // วัสดุผนัง
            Material beam = GetOrCreateMaterial("Shop_Beam", BeamColor); // วัสดุคาน
            Material blue = GetOrCreateMaterial("Shop_AwningBlue", AwningBlue); // วัสดุกันสาดน้ำเงิน
            Material white = GetOrCreateMaterial("Shop_AwningWhite", AwningWhite); // วัสดุกันสาดขาว
            Material street = GetOrCreateMaterial("Shop_Street", StreetColor); // วัสดุถนน

            GameObject shell = new GameObject("ShopShell_Placeholder"); // กลุ่มตัวร้าน
            shell.transform.SetParent(parent, false); // ใส่ใน World
            Transform t = shell.transform; // ชื่อย่อ

            float shopFront = frontZ + 0.25f; // ด้านหน้าร้าน
            float shopBack = backZ - 1.9f; // ด้านหลังร้าน
            float depth = shopFront - shopBack; // ความลึกร้าน
            float midZ = (shopFront + shopBack) * 0.5f; // กึ่งกลางความลึก
            const float halfWidth = 2.2f; // ครึ่งความกว้างร้าน
            const float height = 2.8f; // ความสูงร้าน

            Box("Floor", t, new Vector3(0f, -0.05f, midZ), new Vector3(halfWidth * 2f, 0.1f, depth), floor); // พื้น
            Box("BackWall", t, new Vector3(0f, height * 0.5f, shopBack), new Vector3(halfWidth * 2f, height, 0.15f), wall); // ผนังหลัง
            Box("SideWall_L", t, new Vector3(-halfWidth, height * 0.5f, midZ), new Vector3(0.15f, height, depth), wall); // ผนังซ้าย
            Box("SideWall_R", t, new Vector3(halfWidth, height * 0.5f, midZ), new Vector3(0.15f, height, depth), wall); // ผนังขวา
            Box("Ceiling", t, new Vector3(0f, height, midZ), new Vector3(halfWidth * 2f, 0.1f, depth), beam); // เพดาน
            Box("FrontPost_L", t, new Vector3(-halfWidth + 0.15f, height * 0.5f, shopFront), new Vector3(0.25f, height, 0.25f), beam); // เสาหน้าซ้าย
            Box("FrontPost_R", t, new Vector3(halfWidth - 0.15f, height * 0.5f, shopFront), new Vector3(0.25f, height, 0.25f), beam); // เสาหน้าขวา
            Box("HeaderBeam", t, new Vector3(0f, height - 0.15f, shopFront), new Vector3(halfWidth * 2f, 0.3f, 0.3f), beam); // คานหน้าร้าน

            // กันสาดลายน้ำเงินขาวเอียงลงหาถนน กว้างถึงขอบจอและยกสูงไม่บังถนน
            const int stripes = 12; // จำนวนแถบ
            const float awningHalfWidth = 4.1f; // ครึ่งความกว้างกันสาด
            const float awningLift = 0.2f; // ยกกันสาดขึ้น
            float stripeWidth = awningHalfWidth * 2f / stripes; // ความกว้างแต่ละแถบ
            const float awningLength = 1.3f; // ความยาวกันสาด
            const float awningDrop = 0.5f; // ระยะที่เอียงลง
            float pitch = Mathf.Atan2(awningDrop, awningLength) * Mathf.Rad2Deg; // มุมเอียง
            Vector3 awningCentre = new Vector3(0f, height - 0.3f - awningDrop * 0.5f + awningLift, shopFront + awningLength * 0.5f); // จุดกลางกันสาด
            for (int i = 0; i < stripes; i++) // สร้างทีละแถบ
            {
                float x = -awningHalfWidth + stripeWidth * (i + 0.5f); // ตำแหน่ง X ของแถบ
                GameObject stripe = Box("AwningStripe_" + i, t, new Vector3(x, awningCentre.y, awningCentre.z), // แถบกันสาด
                    new Vector3(stripeWidth, 0.04f, Mathf.Sqrt(awningLength * awningLength + awningDrop * awningDrop)), // ขนาดตามความยาวเอียง
                    i % 2 == 0 ? blue : white); // สลับสีน้ำเงินขาว
                stripe.transform.rotation = Quaternion.Euler(pitch, 0f, 0f); // เอียงลง
            }

            // ถนน: ใช้ลายหินปูทุก 4 ม. ถ้ามีไฟล์ ไม่งั้นใช้สีเรียบ
            Texture2D cobble = AssetDatabase.LoadAssetAtPath<Texture2D>(CobblestonePath); // โหลดลายหินปู
            if (cobble != null) // มีลายหิน
            {
                street = GetOrCreateMaterial("Shop_Cobblestone", Color.white); // วัสดุหินปู
                street.SetTexture("_BaseMap", cobble); // ใส่ลาย
                street.SetTextureScale("_BaseMap", new Vector2(60f / CobbleTileMetres, 40f / CobbleTileMetres)); // ให้ลายซ้ำตามขนาดถนน
                EditorUtility.SetDirty(street); // ทำเครื่องหมายว่าเปลี่ยน
            }
            Box("Street", t, new Vector3(0f, -0.06f, shopFront + 20f), new Vector3(60f, 0.1f, 40f), street); // พื้นถนน
        }

        private const string CobblestonePath = "Assets/Art/Shop/ShopPaving.png"; // ลายหินปูลานเมือง (Meshy)
        /// <summary>One cobblestone texture repeat on the street, metres.</summary>
        private const float CobbleTileMetres = 4f; // ลายซ้ำทุก 4 เมตร

        private static GameObject Cube(string name, Transform parent, Vector3 size, Material material) // สร้างกล่องไม่มี collider
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube); // สร้างลูกบาศก์
            go.name = name; // ตั้งชื่อ
            Object.DestroyImmediate(go.GetComponent<Collider>()); // เอา collider ออก
            go.transform.SetParent(parent, false); // ใส่ใต้พ่อ
            go.transform.localScale = size; // ขนาด
            go.GetComponent<MeshRenderer>().sharedMaterial = material; // ใส่วัสดุ
            return go; // คืนค่า
        }

        private static GameObject Box(string name, Transform parent, Vector3 position, Vector3 size, Material material) // กล่องของตัวร้าน (ไม่ทอดเงา)
        {
            GameObject go = Cube(name, parent, size, material); // สร้างกล่อง
            go.transform.position = position; // ตำแหน่งในโลก
            MeshRenderer renderer = go.GetComponent<MeshRenderer>(); // ตัววาด
            renderer.shadowCastingMode = ShadowCastingMode.Off; // ไม่ทอดเงา
            renderer.receiveShadows = true; // รับเงาได้
            return go; // คืนค่า
        }

        private static void BuildNature(Transform parent) // วางต้นไม้ KayKit
        {
            GameObject root = new GameObject("Nature"); // กลุ่มต้นไม้
            root.transform.SetParent(parent, false); // ใส่ใน World
            Material kaykit = GetOrCreateKayKitMaterial(); // วัสดุ KayKit

            foreach (DressingSpec spec in Nature) // วางทีละต้น
            {
                GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(KayKitFolder + spec.File + ".fbx"); // โหลดโมเดล
                if (model == null) // ไม่เจอโมเดล
                {
                    Debug.LogWarning("[ShopSceneBuilder] KayKit model not found: " + spec.File); // เตือน
                    continue; // ข้าม
                }
                var go = (GameObject)PrefabUtility.InstantiatePrefab(model); // วางโมเดล
                go.transform.SetParent(root.transform, false); // ใส่ในกลุ่ม
                go.transform.SetPositionAndRotation(new Vector3(spec.X, 0f, spec.Z), Quaternion.Euler(0f, spec.Yaw, 0f)); // ตำแหน่งและมุม
                if (kaykit == null) continue; // ไม่มีวัสดุใหม่ ใช้ของเดิม
                foreach (Renderer r in go.GetComponentsInChildren<Renderer>()) // วนทุกตัววาด
                {
                    var mats = new Material[r.sharedMaterials.Length]; // วัสดุชุดใหม่
                    for (int i = 0; i < mats.Length; i++) mats[i] = kaykit; // ใช้วัสดุ KayKit ทุกช่อง
                    r.sharedMaterials = mats; // ใส่วัสดุ
                }
            }
        }

        private static Material GetOrCreateKayKitMaterial() // วัสดุลายของ KayKit
        {
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(KayKitFolder + "forest_texture.png"); // โหลดลาย
            if (texture == null) return null; // ไม่มีลาย ใช้วัสดุเดิมของ FBX
            Material mat = GetOrCreateMaterial("Shop_KayKitNature", Color.white); // วัสดุสีขาว
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", texture); // ใส่ลาย
            EditorUtility.SetDirty(mat); // ทำเครื่องหมายว่าเปลี่ยน
            return mat; // คืนค่า
        }

        /// <summary>
        /// The storybook town across the square, seen over the counter: a fountain, lamps, flower barrels and market
        /// stalls near the shop, blue-roofed houses round the square and castle towers behind (missing models are skipped).
        /// </summary>
        private static void BuildTown(Transform parent) // วางเมืองนิทาน
        {
            TownDressing.Piece[] pieces = // ชิ้นส่วนเมือง
            {
                new TownDressing.Piece("Fountain", 0.5f, 0f, 19f, 180f, 3.8f), // น้ำพุกลางลาน
                new TownDressing.Piece("StreetLamp", -3.4f, 0f, 10.5f, 200f, 3.4f), // เสาไฟ
                new TownDressing.Piece("StreetLamp", 3.6f, 0f, 11f, 160f, 3.4f), // เสาไฟ
                new TownDressing.Piece("FlowerBarrel", -2.3f, 0f, 9.5f, 0f, 0.9f), // ถังดอกไม้
                new TownDressing.Piece("FlowerBarrel", 2.6f, 0f, 10f, 60f, 0.9f), // ถังดอกไม้
                new TownDressing.Piece("MarketStall", -5.6f, 0f, 14f, 155f, 2.8f), // แผงตลาด
                new TownDressing.Piece("MarketStall", 6f, 0f, 14.5f, 205f, 2.8f), // แผงตลาด
                new TownDressing.Piece("FlowerBarrel", -4.2f, 0f, 15.5f, 30f, 0.9f), // ถังดอกไม้
                new TownDressing.Piece("FlowerBarrel", 4.6f, 0f, 16f, 200f, 0.9f), // ถังดอกไม้
                new TownDressing.Piece("StreetLamp", -8.5f, 0f, 18f, 170f, 3.6f), // เสาไฟ
                new TownDressing.Piece("StreetLamp", 9f, 0f, 18.5f, 190f, 3.6f), // เสาไฟ
                new TownDressing.Piece("TownHouseA", -19f, 0f, 24f, 165f, 9f), // บ้าน
                new TownDressing.Piece("TownHouseB", -9.5f, 0f, 27f, 180f, 12f), // บ้าน
                new TownDressing.Piece("TownHouseA", 1f, 0f, 29f, 180f, 9.5f), // บ้าน
                new TownDressing.Piece("TownHouseB", 11f, 0f, 26.5f, 185f, 12.5f), // บ้าน
                new TownDressing.Piece("TownHouseA", 20f, 0f, 23f, 200f, 9f), // บ้าน
                new TownDressing.Piece("TownHouseB", -21f, 0f, 11f, 100f, 11f), // บ้าน
                new TownDressing.Piece("TownHouseA", 21.5f, 0f, 12f, 260f, 9f), // บ้าน
                new TownDressing.Piece("CastleTower", -13f, 0f, 44f, 180f, 24f), // หอคอยปราสาท
                new TownDressing.Piece("CastleTower", 15f, 0f, 48f, 180f, 28f), // หอคอยปราสาท
                new TownDressing.Piece("CastleTower", 2f, 0f, 60f, 180f, 34f), // หอคอยปราสาท
            };
            TownDressing.Place(parent, "Town", pieces); // วางทั้งหมดใต้กลุ่ม Town
        }

        /// <summary>The Achievement book on the counter (the user kept this stand-in): blue cover, cream pages, gold star.</summary>
        private static GameObject BuildBookStandIn(Transform parent, Vector3 position, float yaw) // สร้างสมุดความสำเร็จ
        {
            Material cover = GetOrCreateMaterial("Shop_BookCover", BookCoverColor); // วัสดุปก
            Material pages = GetOrCreateMaterial("Shop_BookPages", BookPageColor); // วัสดุหน้ากระดาษ
            Material gold = GetOrCreateMaterial("Shop_Gold", GoldColor); // วัสดุทอง

            GameObject book = new GameObject("AchievementBook_Placeholder"); // วัตถุสมุด
            book.transform.SetParent(parent, false); // ใส่ในกลุ่มของบนเคาน์เตอร์
            book.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f)); // ตำแหน่งและมุม

            BookPart("BackCover", book.transform, new Vector3(0f, 0.006f, 0f), new Vector3(0.26f, 0.012f, 0.2f), cover); // ปกหลัง
            BookPart("Pages", book.transform, new Vector3(0.004f, 0.027f, 0f), new Vector3(0.25f, 0.03f, 0.19f), pages); // หน้ากระดาษ
            BookPart("FrontCover", book.transform, new Vector3(0f, 0.048f, 0f), new Vector3(0.26f, 0.012f, 0.2f), cover); // ปกหน้า
            GameObject star = BookPart("Star", book.transform, new Vector3(0f, 0.056f, 0f), new Vector3(0.05f, 0.004f, 0.05f), gold); // ดาวทอง
            star.transform.localRotation = Quaternion.Euler(0f, 45f, 0f); // หมุนดาว 45 องศา

            BoxCollider box = book.AddComponent<BoxCollider>(); // กล่องคลิก
            box.center = new Vector3(0f, 0.04f, 0f); // จุดกลางกล่อง
            box.size = new Vector3(0.32f, 0.1f, 0.26f); // ใหญ่กว่าสมุดนิดหน่อยให้แตะง่าย
            return book; // คืนสมุด
        }

        private static GameObject BookPart(string name, Transform parent, Vector3 localPosition, Vector3 size, Material material) // ชิ้นส่วนของสมุด
        {
            GameObject go = Cube(name, parent, size, material); // สร้างกล่อง
            go.transform.localPosition = localPosition; // ตำแหน่งในสมุด
            return go; // คืนค่า
        }

        private static GameObject PlacePrefab(string path, Vector3 position, float yaw, Transform parent) // วาง prefab
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path); // โหลด prefab
            if (prefab == null) // ไม่เจอ
            {
                Debug.LogWarning("[ShopSceneBuilder] Prefab not found: " + path); // เตือน
                return null; // คืนว่าง
            }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab); // วางลงฉาก
            go.transform.SetParent(parent, false); // ใส่ใต้พ่อ
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f)); // ตำแหน่งและมุม
            return go; // คืนค่า
        }

        private static Bounds WorldBounds(GameObject go) // กรอบรวมของทุกตัววาด
        {
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true); // หาตัววาดทั้งหมด
            if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.one * 0.2f); // ไม่มีก็ใช้กล่องเล็ก
            Bounds bounds = renderers[0].bounds; // เริ่มจากตัวแรก
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds); // รวมตัวที่เหลือ
            return bounds; // คืนกรอบ
        }

        /// <summary>Adds a BoxCollider on the root that wraps all child renderers, scaled by <paramref name="padding"/>.</summary>
        private static BoxCollider AddFittedCollider(GameObject go, float padding) // ใส่ collider ครอบพอดี
        {
            Quaternion rotation = go.transform.rotation; // จำมุมเดิม
            go.transform.rotation = Quaternion.identity; // วัดแบบไม่หมุน
            Bounds bounds = WorldBounds(go); // วัดกรอบ
            go.transform.rotation = rotation; // คืนมุมเดิม

            Vector3 scale = go.transform.lossyScale; // สเกลจริง
            BoxCollider box = go.AddComponent<BoxCollider>(); // เพิ่ม collider
            Vector3 offset = bounds.center - go.transform.position; // ระยะจากจุดหมุนถึงกลางกรอบ
            box.center = new Vector3(offset.x / scale.x, offset.y / scale.y, offset.z / scale.z); // จุดกลางในหน่วยของวัตถุ
            Vector3 size = bounds.size * padding; // ขนาดรวมระยะเผื่อ
            box.size = new Vector3(size.x / scale.x, size.y / scale.y, size.z / scale.z); // ขนาดในหน่วยของวัตถุ
            return box; // คืนค่า
        }

        private static Transform CreatePoint(string name, Transform parent, Vector3 position) // สร้างจุดอ้างอิง
        {
            GameObject go = new GameObject(name); // วัตถุว่าง
            go.transform.SetParent(parent, false); // ใส่ใต้พ่อ
            go.transform.position = position; // ตำแหน่ง
            return go.transform; // คืนตำแหน่ง
        }

        // ------------------------------------------------------------------ UI

        private static void BuildUi(ShopFlowController flow, ShopPointerInput pointer, CustomerController customers, GameObject bottle, // สร้าง UI ทั้งหมดของร้าน
            MapCatalog catalog, CustomerRoster roster, ShopSession session, ShopStrings strings, ShopUiConfig uiConfig, // ข้อมูลที่ต้องผูก
            ShopAudioSettings audioSettings, UiSprites sprites) // ค่าตั้งเสียงและ Sprite
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); // ฟอนต์พื้นฐาน

            GameObject canvasGo = new GameObject("ShopCanvas", typeof(RectTransform)); // วัตถุ Canvas
            Canvas canvas = canvasGo.AddComponent<Canvas>(); // เพิ่ม Canvas
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; // วาดทับหน้าจอ
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>(); // ตัวปรับขนาดตามจอ
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; // ปรับตามขนาดจอ
            scaler.referenceResolution = new Vector2(1920f, 1080f); // ความละเอียดอ้างอิง
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; // เทียบกว้างหรือสูง
            scaler.matchWidthOrHeight = 0.5f; // เทียบครึ่งๆ
            canvasGo.AddComponent<GraphicRaycaster>(); // รับการคลิก UI
            Transform c = canvasGo.transform; // ชื่อย่อของ Canvas

            // --- ข้อความแนะนำ (กลางบน)
            Text prompt = CreateText("Prompt", c, font, strings.idlePrompt, 40, TextAnchor.MiddleCenter, Color.white); // ข้อความแนะนำ
            prompt.rectTransform.anchorMin = prompt.rectTransform.anchorMax = new Vector2(0.5f, 1f); // ยึดกลางบน
            prompt.rectTransform.pivot = new Vector2(0.5f, 1f); // จุดหมุนกลางบน
            prompt.rectTransform.anchoredPosition = new Vector2(0f, -48f); // เลื่อนลงจากขอบบน
            prompt.rectTransform.sizeDelta = new Vector2(1300f, 70f); // ขนาดกล่อง
            prompt.fontStyle = FontStyle.Bold; // ตัวหนา
            prompt.gameObject.AddComponent<Outline>().effectColor = new Color(0.2f, 0.12f, 0.06f, 0.9f); // ขอบตัวอักษรสีเข้ม
            prompt.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- กล่องข้อความ (ล่าง)
            RectTransform dialogRt = CreateRect("DialogBox", c); // กล่องข้อความ
            dialogRt.anchorMin = dialogRt.anchorMax = new Vector2(0.5f, 0f); // ยึดกลางล่าง
            dialogRt.pivot = new Vector2(0.5f, 0f); // จุดหมุนกลางล่าง
            dialogRt.anchoredPosition = new Vector2(0f, 24f); // ยกจากขอบล่าง
            dialogRt.sizeDelta = new Vector2(1560f, 240f); // ขนาดกล่อง
            AddImage(dialogRt, sprites.DialogFrame != null ? sprites.DialogFrame : sprites.WoodPanel, Color.white, true, true); // กรอบกล่อง (สำรองเป็นแผ่นไม้)
            Text dialogText = CreateText("Body", dialogRt, font, "", 42, TextAnchor.UpperLeft, DarkBrownText); // ตัวข้อความ
            Stretch(dialogText.rectTransform); // ยืดเต็มกล่อง
            dialogText.rectTransform.offsetMin = new Vector2(64f, 36f); // เว้นขอบซ้ายล่าง
            dialogText.rectTransform.offsetMax = new Vector2(-64f, -36f); // เว้นขอบขวาบน
            dialogText.horizontalOverflow = HorizontalWrapMode.Wrap; // ตัดบรรทัดอัตโนมัติ
            dialogText.supportRichText = true; // รองรับ rich text
            RectTransform arrow = CreateRect("ContinueArrow", dialogRt); // ลูกศรไปต่อ
            arrow.anchorMin = arrow.anchorMax = new Vector2(1f, 0f); // ยึดมุมขวาล่าง
            arrow.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            arrow.anchoredPosition = new Vector2(-56f, 36f); // ตำแหน่งลูกศร
            arrow.sizeDelta = new Vector2(64f, 40f); // ขนาดลูกศร
            AddImage(arrow, sprites.Arrow, Color.white, false, false); // รูปลูกศร
            DialogBox dialog = dialogRt.gameObject.AddComponent<DialogBox>(); // ตัวควบคุมกล่องข้อความ
            SetRefs(dialog, ("config", uiConfig), ("strings", strings), ("root", dialogRt.gameObject), // ผูกค่ากล่องข้อความ
                ("bodyText", dialogText), ("continueIndicator", arrow.gameObject)); // ข้อความและลูกศร
            dialogRt.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- หน้าจบวัน
            RectTransform endRoot = CreateOverlay("EndOfDayPanel", c, 0.55f); // ฉากหลังมืดของหน้าจบวัน
            RectTransform endCard = CreateCard("Card", endRoot, sprites.WoodPanel, new Vector2(0f, 0f), new Vector2(900f, 380f)); // การ์ดไม้
            Text endTitle = CreateText("Title", endCard, font, strings.endOfDayTitle, 80, TextAnchor.MiddleCenter, DarkBrownText); // หัวข้อ
            PlaceCentered(endTitle.rectTransform, new Vector2(0f, 70f), new Vector2(820f, 110f)); // ตำแหน่งหัวข้อ
            endTitle.fontStyle = FontStyle.Bold; // ตัวหนา
            Text endBody = CreateText("Body", endCard, font, strings.endOfDayBody, 44, TextAnchor.MiddleCenter, DarkBrownText); // เนื้อความ
            PlaceCentered(endBody.rectTransform, new Vector2(0f, -60f), new Vector2(820f, 90f)); // ตำแหน่งเนื้อความ
            endRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- หน้าเลือกแผนที่
            RectTransform mapHost = CreateRect("MapSelect", c); // ที่อยู่ของหน้าเลือกแผนที่
            Stretch(mapHost); // ยืดเต็มจอ
            MapSelectPanel mapPanel = mapHost.gameObject.AddComponent<MapSelectPanel>(); // ตัวควบคุมหน้าเลือกแผนที่
            RectTransform mapRoot = CreateOverlay("MapPanelRoot", mapHost, 0.7f); // ฉากหลังมืด
            RectTransform mapCard = CreateCard("Card", mapRoot, sprites.WoodPanel, new Vector2(0f, -10f), new Vector2(1360f, 960f)); // การ์ดใหญ่
            // แผนที่สี่อันวาดบนกระดาษแผ่นเดียว ปุ่มเป็นพื้นที่ใสวางทับรูป
            Sprite boardArt = LoadSprite(MapsFolder + "/MapSelectBoard.png", Vector4.zero); // รูปกระดานแผนที่
            if (boardArt != null) // มีรูปกระดาน
            {
                RectTransform artRt = CreateRect("BoardArt", mapCard); // รูปกระดาน
                PlaceCentered(artRt, MapBoardArtCentre, MapBoardArtSize); // ตำแหน่งและขนาด
                AddImage(artRt, boardArt, Color.white, false, true).raycastTarget = false; // ไม่รับคลิก
            }
            RectTransform mapHeader = CreateRect("Header", mapCard); // ริบบิ้นหัวข้อ
            PlaceCentered(mapHeader, new Vector2(0f, 450f), SuctionStageBuilder.HeaderSize); // ตำแหน่งริบบิ้น
            AddImage(mapHeader, sprites.Header, Color.white, false, false); // รูปริบบิ้น
            // ตัวขาวขอบเข้มบนหน้าแบนของริบบิ้น ชื่อยาวจะย่อให้พอดี
            Text mapTitle = CreateText("Title", mapHeader, font, strings.mapPanelTitle, 50, TextAnchor.MiddleCenter, Color.white); // หัวข้อ
            Stretch(mapTitle.rectTransform); // ยืดเต็มริบบิ้น
            SuctionStageBuilder.PlaceOnHeaderFace(mapTitle.rectTransform); // วางบนหน้าแบนของริบบิ้น
            mapTitle.fontStyle = FontStyle.Bold; // ตัวหนา
            mapTitle.resizeTextForBestFit = true; // ย่อขยายให้พอดี
            mapTitle.resizeTextMinSize = 28; // ขนาดเล็กสุด
            mapTitle.resizeTextMaxSize = 50; // ขนาดใหญ่สุด
            Outline mapTitleOutline = mapTitle.gameObject.AddComponent<Outline>(); // ขอบตัวอักษร
            mapTitleOutline.effectColor = new Color(0.2f, 0.12f, 0.06f, 0.9f); // สีขอบ
            mapTitleOutline.effectDistance = new Vector2(3f, -3f); // ความหนาขอบ

            var mapButtons = new Object[Maps.Length]; // ปุ่มแผนที่
            var mapImages = new Object[Maps.Length]; // รูปแผนที่
            var mapLabels = new Object[Maps.Length]; // ป้ายชื่อแผนที่
            for (int i = 0; i < Maps.Length; i++) // สร้างทีละแผนที่
            {
                MapSpec spec = Maps[i]; // ข้อมูลแผนที่
                MapEntry entry = catalog.Count > i ? catalog.maps[i] : null; // ข้อมูลในรายการ (ถ้ามี)
                RectTransform buttonRt = CreateRect("Map_" + spec.DisplayName, mapCard); // พื้นที่ปุ่ม
                Rect painted = boardArt != null ? PaintedMapRect(spec.Id) : new Rect(spec.GridPosition + MapPictureNudge, MapPictureSize); // กรอบของปุ่ม
                PlaceCentered(buttonRt, painted.position, painted.size); // วางปุ่ม
                // บนรูปกระดานให้รูปใส (เห็นภาพวาด) ถ้าไม่มีรูปกระดานจึงโชว์รูปย่อ
                Image picture = AddImage(buttonRt, entry != null ? entry.thumbnail : null, boardArt != null ? new Color(1f, 1f, 1f, 0f) : Color.white, false, true); // รูปของปุ่ม
                Button button = buttonRt.gameObject.AddComponent<Button>(); // ปุ่ม
                button.targetGraphic = picture; // รูปที่เปลี่ยนสีตอนกด
                ColorBlock colors = button.colors; // ชุดสีของปุ่ม
                colors.highlightedColor = new Color(1f, 0.95f, 0.8f); // สีตอนชี้
                colors.pressedColor = new Color(0.85f, 0.8f, 0.7f); // สีตอนกด
                colors.selectedColor = Color.white; // สีตอนเลือก
                button.colors = colors; // ใช้ชุดสี

                RectTransform labelRt = CreateRect("Label", buttonRt); // ป้ายชื่อ
                PlaceCentered(labelRt, new Vector2(0f, -painted.height * 0.5f + 52f), new Vector2(330f, 84f)); // ใกล้ขอบล่างของภาพ
                AddImage(labelRt, sprites.Label, Color.white, false, false); // รูปแคปซูลไม้
                Text label = CreateText("Text", labelRt, font, spec.DisplayName, 44, TextAnchor.MiddleCenter, DarkBrownText); // ชื่อแผนที่
                Stretch(label.rectTransform); // ยืดเต็มป้าย
                label.rectTransform.offsetMin = new Vector2(36f, 6f); // อยู่ในแคปซูล ไม่ชนหมุด
                label.rectTransform.offsetMax = new Vector2(-36f, -6f); // เว้นขอบขวาบน
                label.fontStyle = FontStyle.Bold; // ตัวหนา
                label.resizeTextForBestFit = true; // ย่อขยายให้พอดี
                label.resizeTextMinSize = 26; // ขนาดเล็กสุด
                label.resizeTextMaxSize = 44; // ขนาดใหญ่สุด

                mapButtons[i] = button; // เก็บปุ่ม
                mapImages[i] = picture; // เก็บรูป
                mapLabels[i] = label; // เก็บป้าย
            }
            Button mapClose = CreateIconButton("CloseButton", mapCard, sprites.IconClose, new Vector2(640f, 440f), new Vector2(110f, 110f)); // ปุ่มปิด
            SetRefs(mapPanel, ("catalog", catalog), ("strings", strings), ("root", mapRoot.gameObject), // ผูกค่าหน้าเลือกแผนที่
                ("titleText", mapTitle), ("closeButton", mapClose)); // หัวข้อและปุ่มปิด
            SetRefArray(mapPanel, "mapButtons", mapButtons); // ผูกปุ่ม
            SetRefArray(mapPanel, "mapImages", mapImages); // ผูกรูป
            SetRefArray(mapPanel, "mapLabels", mapLabels); // ผูกป้าย
            mapRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- สมุดความสำเร็จ
            RectTransform bookHost = CreateRect("AchievementBook", c); // ที่อยู่ของสมุด
            Stretch(bookHost); // ยืดเต็มจอ
            AchievementBookPanel bookPanel = bookHost.gameObject.AddComponent<AchievementBookPanel>(); // ตัวควบคุมสมุด
            RectTransform bookRoot = CreateOverlay("BookRoot", bookHost, 0.7f); // ฉากหลังมืด
            RectTransform bookImage = CreateRect("Book", bookRoot); // รูปสมุด
            PlaceCentered(bookImage, Vector2.zero, new Vector2(1400f, 753f)); // ตำแหน่งและขนาด
            AddImage(bookImage, sprites.Book, Color.white, false, true).preserveAspect = true; // คงสัดส่วนรูป
            Text bookTitle = CreateText("Title", bookImage, font, strings.achievementsTitle, 64, TextAnchor.MiddleCenter, DarkBrownText); // หัวข้อสมุด
            PlaceCentered(bookTitle.rectTransform, new Vector2(-290f, 190f), new Vector2(480f, 100f)); // กลางหน้าซ้าย
            bookTitle.fontStyle = FontStyle.Bold; // ตัวหนา
            RectTransform trophy = CreateRect("Trophy", bookImage); // ถ้วยรางวัล
            PlaceCentered(trophy, new Vector2(-290f, -50f), new Vector2(220f, 220f)); // ตำแหน่งถ้วย
            AddImage(trophy, sprites.IconTrophy, Color.white, false, false).preserveAspect = true; // รูปถ้วย

            var rowLabels = new Object[4]; // ข้อความแต่ละแถว
            var rowLocks = new Object[4]; // กุญแจแต่ละแถว
            AchievementId[] ids = { AchievementId.Die10Times, AchievementId.Earn12Stars, AchievementId.NormalEnding, AchievementId.TrueEnding }; // ความสำเร็จทั้งสี่
            for (int i = 0; i < ids.Length; i++) // สร้างทีละแถว
            {
                float y = 200f - i * 105f; // ตำแหน่งแถว (แถวสุดท้ายไม่ชนที่คั่นหนังสือ)
                RectTransform lockRt = CreateRect("Lock_" + i, bookImage); // กุญแจ
                PlaceCentered(lockRt, new Vector2(110f, y), new Vector2(72f, 72f)); // ตำแหน่งกุญแจ
                AddImage(lockRt, sprites.IconLock, Color.white, false, false).preserveAspect = true; // รูปกุญแจ
                Text row = CreateText("Row_" + i, bookImage, font, strings.AchievementLabel(ids[i]), 44, TextAnchor.MiddleLeft, new Color(DarkBrownText.r, DarkBrownText.g, DarkBrownText.b, 0.55f)); // ชื่อความสำเร็จ (จางไว้)
                PlaceCentered(row.rectTransform, new Vector2(350f, y), new Vector2(380f, 80f)); // ตำแหน่งข้อความ
                rowLabels[i] = row; // เก็บข้อความ
                rowLocks[i] = lockRt.gameObject; // เก็บกุญแจ
            }
            Button bookClose = CreateIconButton("CloseButton", bookImage, sprites.IconClose, new Vector2(650f, 330f), new Vector2(100f, 100f)); // ปุ่มปิด
            SetRefs(bookPanel, ("strings", strings), ("root", bookRoot.gameObject), ("titleText", bookTitle), ("closeButton", bookClose)); // ผูกค่าสมุด
            SetRefArray(bookPanel, "rowLabels", rowLabels); // ผูกข้อความ
            SetRefArray(bookPanel, "rowLocks", rowLocks); // ผูกกุญแจ
            bookRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- เมนูหยุด (ปุ่มซ้ายบน + แผง)
            RectTransform pauseHost = CreateRect("Pause", c); // ที่อยู่ของเมนูหยุด
            Stretch(pauseHost); // ยืดเต็มจอ
            PauseMenu pauseMenu = pauseHost.gameObject.AddComponent<PauseMenu>(); // ตัวควบคุมเมนูหยุด
            RectTransform menuRt = CreateRect("MenuButton", pauseHost); // ปุ่มเมนู
            menuRt.anchorMin = menuRt.anchorMax = new Vector2(0f, 1f); // ยึดมุมซ้ายบน
            menuRt.pivot = new Vector2(0f, 1f); // จุดหมุนซ้ายบน
            menuRt.anchoredPosition = new Vector2(32f, -32f); // เว้นจากมุม
            menuRt.sizeDelta = new Vector2(120f, 136f); // ขนาดปุ่ม
            // UI v2: Sprite เดียวที่มีขีดเมนูในตัว ถ้าไม่มีใช้ปุ่มกลม + ไอคอนแบบเก่า
            Sprite menuSprite = AssetDatabase.LoadAssetAtPath<Sprite>(Sheet + "MenuButton.png"); // รูปปุ่มเมนูใหม่
            Image menuImg = AddImage(menuRt, menuSprite != null ? menuSprite : sprites.RoundWood, Color.white, false, true); // รูปปุ่ม
            menuImg.preserveAspect = true; // คงสัดส่วน
            Button menuButton = menuRt.gameObject.AddComponent<Button>(); // ปุ่ม
            menuButton.targetGraphic = menuImg; // รูปที่เปลี่ยนสีตอนกด
            if (menuSprite == null) // ไม่มีรูปใหม่
            {
                RectTransform menuIcon = CreateRect("Icon", menuRt); // ไอคอนเมนู
                PlaceCentered(menuIcon, new Vector2(0f, 8f), new Vector2(72f, 72f)); // ตำแหน่งไอคอน
                AddImage(menuIcon, sprites.IconMenu, Color.white, false, false).preserveAspect = true; // รูปไอคอน
            }

            RectTransform pauseRoot = CreateOverlay("PauseRoot", pauseHost, 0.7f); // ฉากหลังมืด
            RectTransform pauseCard = CreateCard("Card", pauseRoot, sprites.WoodPanel, Vector2.zero, new Vector2(900f, 700f)); // การ์ดเมนูหยุด เว้นขอบมากขึ้น
            Text pauseTitle = CreateText("Title", pauseCard, font, strings.pauseTitle, 72, TextAnchor.MiddleCenter, DarkBrownText); // หัวข้อ
            PlaceCentered(pauseTitle.rectTransform, new Vector2(0f, 190f), new Vector2(760f, 90f)); // ใต้ตราบนแผง
            pauseTitle.fontStyle = FontStyle.Bold; // ตัวหนา
            Slider allSlider = CreateVolumeRow("All", pauseCard, font, sprites, strings.volumeAllLabel, 95f, out Text allLabel); // แถบเสียงรวม
            Slider musicSlider = CreateVolumeRow("Music", pauseCard, font, sprites, strings.volumeMusicLabel, 5f, out Text musicLabel); // แถบเสียงเพลง
            Slider sfxSlider = CreateVolumeRow("SFX", pauseCard, font, sprites, strings.volumeSfxLabel, -85f, out Text sfxLabel); // แถบเสียงเอฟเฟกต์
            Button backButton = CreateTextButton("BackButton", pauseCard, sprites.ButtonBlue, font, strings.backLabel, new Vector2(-250f, -210f), new Vector2(250f, 90f), Color.white, out Text backLabel); // ปุ่มกลับเข้าเกม
            Button retryButton = CreateTextButton("RetryButton", pauseCard, sprites.ButtonWood, font, "Retry", new Vector2(0f, -210f), new Vector2(250f, 90f), DarkBrownText, out _); // เริ่มด่านใหม่
            Button titleMenuButton = CreateTextButton("MenuButton", pauseCard, sprites.ButtonWood, font, strings.menuLabel, new Vector2(250f, -210f), new Vector2(250f, 90f), DarkBrownText, out Text titleMenuLabel); // ปุ่มไปหน้าเมนู
            retryButton.gameObject.SetActive(false); // แสดงเฉพาะในด่านเล่น
            CanvasGroup titleMenuGroup = titleMenuButton.gameObject.AddComponent<CanvasGroup>(); // กลุ่มสำหรับทำให้จาง
            titleMenuGroup.alpha = 0.45f; // ทำให้จาง
            titleMenuButton.interactable = false; // ปิดไว้ (ฉาก Title มาใน story 006)
            SetRefs(pauseMenu, // ผูกค่าเมนูหยุด
                ("settings", audioSettings), ("config", uiConfig), ("strings", strings), // ค่าตั้งและข้อความ
                ("menuButton", menuButton), ("root", pauseRoot.gameObject), ("titleText", pauseTitle), // ปุ่มเมนู แผง หัวข้อ
                ("allSlider", allSlider), ("musicSlider", musicSlider), ("sfxSlider", sfxSlider), // แถบเสียง
                ("allLabel", allLabel), ("musicLabel", musicLabel), ("sfxLabel", sfxLabel), // ป้ายแถบเสียง
                ("backButton", backButton), ("backLabel", backLabel), ("retryButton", retryButton), ("retrySprite", LoadSprite("Assets/Art/UI/Sheet/BtnGrey.png", new Vector4(50f, 50f, 50f, 50f))), // ปุ่มกลับและเริ่มใหม่ (Retry ปุ่มเทาย้อมฟ้า)
                ("titleMenuButton", titleMenuButton), ("titleMenuLabel", titleMenuLabel), ("titleMenuGroup", titleMenuGroup)); // ปุ่มไปเมนู
            pauseRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน
            SavePausePrefab(pauseHost.gameObject); // บันทึกเป็น prefab ให้ฉากอื่นใช้

            // --- หน้าโหลด (บนสุด)
            RectTransform loadingHost = CreateRect("Loading", c); // ที่อยู่ของหน้าโหลด
            Stretch(loadingHost); // ยืดเต็มจอ
            LoadingScreen loading = loadingHost.gameObject.AddComponent<LoadingScreen>(); // ตัวควบคุมหน้าโหลด
            RectTransform loadingRoot = CreateRect("LoadingRoot", loadingHost); // แผงหน้าโหลด
            Stretch(loadingRoot); // ยืดเต็มจอ
            AddImage(loadingRoot, null, Color.black, false, true); // พื้นดำ
            // Sam วิ่งอยู่กับที่บนเวทีนอกจอ กล้องของเวทีวาดลง RenderTexture ที่แสดงตรงนี้
            RenderTexture samTexture = GetOrCreateLoadingTexture(); // เท็กซ์เจอร์ภาพ Sam
            GameObject samStage = BuildLoadingStage(samTexture, out Animator samAnimator); // สร้างเวที Sam
            GameObject loadingLight = new GameObject("StageLight");
            loadingLight.transform.SetParent(samStage.transform, false);
            loadingLight.transform.localRotation = Quaternion.Euler(35f, -30f, 0f);
            Light neutralLight = loadingLight.AddComponent<Light>();
            neutralLight.type = LightType.Directional;
            neutralLight.color = Color.white;
            neutralLight.intensity = 1.2f; // แสงเดียวกับหน้า Loading จากเมนู
            RectTransform samRt = CreateRect("SamRunning", loadingRoot); // พื้นที่ภาพ Sam
            PlaceCentered(samRt, new Vector2(0f, 150f), new Vector2(580f, 580f)); // ตำแหน่งและขนาด
            RawImage samImage = samRt.gameObject.AddComponent<RawImage>(); // ภาพดิบ
            samImage.texture = samTexture; // ใส่เท็กซ์เจอร์
            samImage.raycastTarget = false; // ไม่รับคลิก
            Text mapName = CreateText("MapName", loadingRoot, font, "", 84, TextAnchor.MiddleCenter, new Color(1f, 0.8f, 0.3f)); // ชื่อแผนที่
            PlaceCentered(mapName.rectTransform, new Vector2(0f, -205f), new Vector2(1200f, 120f)); // ตำแหน่งชื่อแผนที่
            mapName.fontStyle = FontStyle.Bold; // ตัวหนา
            Text loadingText = CreateText("LoadingText", loadingRoot, font, strings.loadingLabel, 52, TextAnchor.MiddleCenter, Color.white); // ข้อความกำลังโหลด
            PlaceCentered(loadingText.rectTransform, new Vector2(0f, -305f), new Vector2(800f, 80f)); // ตำแหน่งข้อความ
            SetRefs(loading, ("config", uiConfig), ("settings", audioSettings), ("strings", strings), // ผูกค่าหน้าโหลด
                ("root", loadingRoot.gameObject), ("samStage", samStage), ("samAnimator", samAnimator), ("mapNameText", mapName), ("loadingText", loadingText)); // แผง เวที และข้อความ
            loadingRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน
            SetRefs(pauseMenu, ("loadingScreen", loading)); // เมนูหยุดใช้หน้าโหลดตอนออก

            // --- ผูกตัวคุมลำดับเหตุการณ์
            var progress = GetOrCreateAsset<WeatherForSale.Progress.ProgressService>("Assets/Data/ProgressService.asset"); // ข้อมูลความคืบหน้า
            SetRefs(flow, // ผูกค่าตัวคุมร้าน
                ("roster", roster), ("catalog", catalog), ("session", session), ("strings", strings), // ข้อมูล
                ("customers", customers), ("pointer", pointer), ("bottleOnCounter", bottle), // ลูกค้า การคลิก ขวด
                ("dialog", dialog), ("mapPanel", mapPanel), ("loadingScreen", loading), // หน้าต่างต่างๆ
                ("achievementBook", bookPanel), ("pauseMenu", pauseMenu), ("promptText", prompt), // สมุด เมนู ข้อความแนะนำ
                ("endOfDayPanel", endRoot.gameObject), ("endOfDayTitle", endTitle), ("endOfDayBody", endBody), // หน้าจบวัน
                ("progress", progress)); // ความคืบหน้า

            // โหมดเนื้อเรื่อง (story 006): ลูกค้าคนสุดท้ายพาไปสู่ตอนจบ
            var story = flow.gameObject.AddComponent<WeatherForSale.Story.StoryModeController>(); // ตัวคุมโหมดเนื้อเรื่อง
            SetRefs(story, ("flow", flow), ("state", FrontEndSceneBuilder.GetOrCreateModeState()), // ผูกตัวคุมร้านและสถานะโหมด
                ("progress", progress), // ความคืบหน้า
                ("strings", FrontEndSceneBuilder.GetOrCreateStrings()), ("customers", customers), ("dialog", dialog), // ข้อความ ลูกค้า กล่องข้อความ
                ("uncleJohn", GetOrCreateUncleJohn())); // ลุงจอห์น

            // ท้องฟ้าหม่นลงทุกครั้งที่ขายให้ลูกค้า (story 006)
            var mood = flow.gameObject.AddComponent<ShopSkyMood>(); // ตัวเปลี่ยนสีท้องฟ้า
            GameObject mainCam = GameObject.Find("Main Camera"); // หากล้องหลัก
            GameObject sunGo = GameObject.Find("Sun"); // หาดวงอาทิตย์
            SetRefs(mood, ("session", session), ("flow", flow), ("viewCamera", mainCam != null ? mainCam.GetComponent<Camera>() : null), // ผูกข้อมูลและกล้อง
                ("sun", sunGo != null ? sunGo.GetComponent<Light>() : null)); // ผูกแสงแดด
        }

        /// <summary>Uncle John as a CustomerData (his model; the Story controller walks him to the counter).</summary>
        private static CustomerData GetOrCreateUncleJohn() // โหลดหรือสร้างข้อมูลลุงจอห์น
        {
            const string path = "Assets/Data/Shop/Customer_UncleJohn.asset"; // ที่เก็บข้อมูล
            var data = AssetDatabase.LoadAssetAtPath<CustomerData>(path); // ลองโหลด
            if (data == null) // ยังไม่มี
            {
                data = ScriptableObject.CreateInstance<CustomerData>(); // สร้างใหม่
                AssetDatabase.CreateAsset(data, path); // บันทึกเป็นไฟล์
            }
            data.displayName = "Uncle John"; // ชื่อ
            data.prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Characters/UncleJohn/UncleJohn.prefab"); // โมเดล
            EditorUtility.SetDirty(data); // ทำเครื่องหมายว่าเปลี่ยน
            return data; // คืนค่า
        }

        private static Slider CreateVolumeRow(string name, Transform parent, Font font, UiSprites sprites, string labelText, float y, out Text label) // สร้างแถวปรับเสียง
        {
            label = CreateText(name + "Label", parent, font, labelText, 48, TextAnchor.MiddleLeft, DarkBrownText); // ป้ายชื่อ
            PlaceCentered(label.rectTransform, new Vector2(-265f, y), new Vector2(200f, 80f)); // ไม่ชนกรอบ
            label.fontStyle = FontStyle.Bold; // ตัวหนา

            RectTransform sliderRt = CreateRect(name + "Slider", parent); // สไลเดอร์
            PlaceCentered(sliderRt, new Vector2(110f, y), new Vector2(540f, 56f)); // ตำแหน่งและขนาด

            RectTransform background = CreateRect("Background", sliderRt); // พื้นหลังแถบ
            Stretch(background); // ยืดเต็ม
            AddImage(background, sprites.BarBackground, Color.white, true, true); // แตะ/ลากที่แถบได้ ไม่ใช่แค่ปุ่ม

            RectTransform fillArea = CreateRect("Fill Area", sliderRt); // พื้นที่ไส้แถบ
            Stretch(fillArea); // ยืดเต็ม
            fillArea.offsetMin = new Vector2(14f, 9f); // เว้นขอบมนไม่ให้ไส้ล้น
            fillArea.offsetMax = new Vector2(-14f, -9f); // เว้นขอบอีกด้าน
            RectTransform fill = CreateRect("Fill", fillArea); // ไส้แถบ
            Stretch(fill); // ยืดเต็ม
            AddImage(fill, sprites.BarFill, Color.white, true, false); // รูปไส้แถบ

            RectTransform handleArea = CreateRect("Handle Slide Area", sliderRt); // พื้นที่เลื่อนปุ่ม
            Stretch(handleArea); // ยืดเต็ม
            handleArea.offsetMin = new Vector2(28f, 0f); // เว้นซ้าย
            handleArea.offsetMax = new Vector2(-28f, 0f); // เว้นขวา
            RectTransform handle = CreateRect("Handle", handleArea); // ปุ่มเลื่อน
            handle.sizeDelta = new Vector2(64f, 56f); // ขนาดปุ่ม
            Image handleImage = AddImage(handle, sprites.Knob, Color.white, false, true); // รูปปุ่ม
            handleImage.preserveAspect = true; // คงสัดส่วน

            Slider slider = sliderRt.gameObject.AddComponent<Slider>(); // เพิ่มสไลเดอร์
            slider.fillRect = fill; // ไส้แถบ
            slider.handleRect = handle; // ปุ่มเลื่อน
            slider.targetGraphic = handleImage; // รูปที่เปลี่ยนสี
            slider.direction = Slider.Direction.LeftToRight; // ซ้ายไปขวา
            slider.minValue = 0f; // ค่าต่ำสุด
            slider.maxValue = 100f; // ค่าสูงสุด
            slider.wholeNumbers = true; // จำนวนเต็ม
            slider.value = 100f; // เริ่มที่เต็ม
            return slider; // คืนสไลเดอร์
        }

        private static Button CreateTextButton(string name, Transform parent, Sprite sprite, Font font, string labelText, // สร้างปุ่มมีข้อความ
            Vector2 position, Vector2 size, Color textColor, out Text label) // ตำแหน่ง ขนาด สี และป้ายที่ได้
        {
            RectTransform rt = CreateRect(name, parent); // พื้นที่ปุ่ม
            PlaceCentered(rt, position, size); // วางปุ่ม
            Image img = AddImage(rt, sprite, Color.white, true, true); // รูปปุ่ม
            Button button = rt.gameObject.AddComponent<Button>(); // ปุ่ม
            button.targetGraphic = img; // รูปที่เปลี่ยนสี
            ColorBlock colors = button.colors; // ชุดสี
            colors.disabledColor = new Color(0.75f, 0.75f, 0.75f, 1f); // สีตอนปิดใช้
            button.colors = colors; // ใช้ชุดสี
            label = CreateText("Label", rt, font, labelText, 52, TextAnchor.MiddleCenter, textColor); // ข้อความบนปุ่ม
            Stretch(label.rectTransform); // ยืดเต็มปุ่ม
            label.rectTransform.offsetMin = new Vector2(0f, 10f); // เว้นขอบล่างของรูปปุ่ม
            label.fontStyle = FontStyle.Bold; // ตัวหนา
            return button; // คืนปุ่ม
        }

        private static Button CreateIconButton(string name, Transform parent, Sprite sprite, Vector2 position, Vector2 size) // สร้างปุ่มไอคอน
        {
            RectTransform rt = CreateRect(name, parent); // พื้นที่ปุ่ม
            PlaceCentered(rt, position, size); // วางปุ่ม
            Image img = AddImage(rt, sprite, Color.white, false, true); // รูปไอคอน
            img.preserveAspect = true; // คงสัดส่วน
            Button button = rt.gameObject.AddComponent<Button>(); // ปุ่ม
            button.targetGraphic = img; // รูปที่เปลี่ยนสี
            return button; // คืนปุ่ม
        }

        /// <summary>Full-screen dim layer that also blocks clicks to the 3D scene behind it.</summary>
        private static RectTransform CreateOverlay(string name, Transform parent, float alpha) // ฉากหลังมืดเต็มจอ
        {
            RectTransform rt = CreateRect(name, parent); // พื้นที่
            Stretch(rt); // ยืดเต็มจอ
            AddImage(rt, null, new Color(0f, 0f, 0f, alpha), false, true); // สีดำโปร่งและบังคลิก
            return rt; // คืนค่า
        }

        private static RectTransform CreateCard(string name, Transform parent, Sprite sprite, Vector2 position, Vector2 size) // สร้างการ์ด
        {
            RectTransform rt = CreateRect(name, parent); // พื้นที่
            PlaceCentered(rt, position, size); // วางการ์ด
            AddImage(rt, sprite, Color.white, true, true); // รูปการ์ด
            return rt; // คืนค่า
        }

        private static Image AddImage(RectTransform rt, Sprite sprite, Color color, bool sliced, bool raycast) // เพิ่มรูป
        {
            Image img = rt.gameObject.AddComponent<Image>(); // เพิ่ม Image
            img.sprite = sprite; // ใส่ Sprite
            img.color = color; // สี
            img.type = sliced && sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple; // 9-slice เมื่อมีขอบ
            img.raycastTarget = raycast; // รับคลิกไหม
            return img; // คืนค่า
        }

        private static RectTransform CreateRect(string name, Transform parent) // สร้างวัตถุ UI ว่าง
        {
            GameObject go = new GameObject(name, typeof(RectTransform)); // วัตถุมี RectTransform
            go.transform.SetParent(parent, false); // ใส่ใต้พ่อ
            return (RectTransform)go.transform; // คืนค่า
        }

        private static void Stretch(RectTransform rt) // ยืดเต็มพ่อ
        {
            rt.anchorMin = Vector2.zero; // ยึดมุมซ้ายล่าง
            rt.anchorMax = Vector2.one; // ยึดมุมขวาบน
            rt.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            rt.offsetMin = Vector2.zero; // ไม่เว้นขอบ
            rt.offsetMax = Vector2.zero; // ไม่เว้นขอบ
        }

        private static void PlaceCentered(RectTransform rt, Vector2 position, Vector2 size) // วางโดยยึดกลางพ่อ
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); // ยึดกลาง
            rt.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            rt.sizeDelta = size; // ขนาด
            rt.anchoredPosition = position; // ตำแหน่ง
        }

        private static Text CreateText(string name, Transform parent, Font font, string content, int size, TextAnchor anchor, Color color) // สร้างข้อความ
        {
            RectTransform rt = CreateRect(name, parent); // พื้นที่
            Text text = rt.gameObject.AddComponent<Text>(); // เพิ่ม Text
            text.font = font; // ฟอนต์
            text.text = content; // ข้อความ
            text.fontSize = size; // ขนาดตัวอักษร
            text.alignment = anchor; // การจัดวาง
            text.color = color; // สี
            text.horizontalOverflow = HorizontalWrapMode.Overflow; // ล้นแนวนอนได้
            text.verticalOverflow = VerticalWrapMode.Overflow; // ล้นแนวตั้งได้
            text.raycastTarget = false; // ไม่รับคลิก
            return text; // คืนค่า
        }

        // ------------------------------------------------------------------ assets / settings

        private static Material GetOrCreateMaterial(string name, Color color) // โหลดหรือสร้างวัสดุสี
        {
            string path = MaterialFolder + "/" + name + ".mat"; // ที่เก็บวัสดุ
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path); // ลองโหลด
            if (mat == null) // ยังไม่มี
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); // สร้างด้วย URP Lit
                AssetDatabase.CreateAsset(mat, path); // บันทึกเป็นไฟล์
            }
            mat.SetColor("_BaseColor", color); // ตั้งสี
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.15f); // ความเงาต่ำ
            EditorUtility.SetDirty(mat); // ทำเครื่องหมายว่าเปลี่ยน
            return mat; // คืนค่า
        }

        private static void EnsureFolder(string path) // สร้างโฟลเดอร์ถ้ายังไม่มี
        {
            if (AssetDatabase.IsValidFolder(path)) return; // มีแล้ว
            int slash = path.LastIndexOf('/'); // ตำแหน่ง / ตัวสุดท้าย
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1)); // สร้างโฟลเดอร์
        }

        /// <summary>Puts the scene first in Build Settings (the game starts in the shop) and drops the template SampleScene.</summary>
        private static void AppendToBuildSettings(string scenePath) // ใส่ฉากใน Build Settings
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes); // รายการฉากเดิม
            scenes.RemoveAll(s => s.path == scenePath || s.path == "Assets/Scenes/SampleScene.unity"); // เอาฉากนี้และ SampleScene ออก
            scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true)); // ใส่ฉากร้านเป็นลำดับแรก
            EditorBuildSettings.scenes = scenes.ToArray(); // บันทึกรายการ
        }

        // ------------------------------------------------------------------ loading screen: Sam on a stage

        /// <summary>
        /// หน้าโหลดแบบเดียวกับตอนวาปเข้าแมพ (พื้นดำ แซมวิ่งบน RenderTexture) แต่ไม่มีชื่อแมพ ข้อความเป็น <paramref name="label"/>
        /// ใช้ในหน้าแรก (ก่อนคัตซีน) และฉากแมพ (กลับร้าน) เวทีของแซมมีไฟของตัวเอง เปิดเฉพาะตอนหน้าโหลดโชว์
        /// </summary>
        internal static LoadingScreen BuildSamLoading(Transform parent, Font font, string label) // สร้างหน้าโหลดแซมวิ่ง
        {
            RectTransform host = CreateRect("SamLoading", parent); // ที่อยู่ของหน้าโหลด
            Stretch(host); // ยืดเต็มจอ
            LoadingScreen loading = host.gameObject.AddComponent<LoadingScreen>(); // ตัวควบคุมหน้าโหลด
            RectTransform root = CreateRect("LoadingRoot", host); // แผงหน้าโหลด
            Stretch(root); // ยืดเต็มจอ
            AddImage(root, null, Color.black, false, true); // พื้นดำ กันคลิกทะลุ
            RenderTexture samTexture = GetOrCreateLoadingTexture(); // เท็กซ์เจอร์ภาพ Sam
            GameObject stage = BuildLoadingStage(samTexture, out Animator samAnimator); // สร้างเวที Sam
            GameObject lightGo = new GameObject("StageLight"); // ไฟของเวที (ฉากนี้อาจไม่มีดวงอาทิตย์)
            lightGo.transform.SetParent(stage.transform, false); // ใส่ในเวที
            lightGo.transform.localRotation = Quaternion.Euler(35f, -30f, 0f); // ส่องเฉียงจากหน้า
            Light light = lightGo.AddComponent<Light>(); // เพิ่มไฟ
            light.type = LightType.Directional; // ไฟทิศทาง
            light.intensity = 1.2f; // ความสว่าง
            RectTransform samRt = CreateRect("SamRunning", root); // พื้นที่ภาพ Sam
            PlaceCentered(samRt, new Vector2(0f, 150f), new Vector2(580f, 580f)); // ตำแหน่งเดียวกับหน้าโหลดแมพ
            RawImage samImage = samRt.gameObject.AddComponent<RawImage>(); // ภาพดิบ
            samImage.texture = samTexture; // ใส่เท็กซ์เจอร์
            samImage.raycastTarget = false; // ไม่รับคลิก
            Text mapName = CreateText("MapName", root, font, "", 84, TextAnchor.MiddleCenter, new Color(1f, 0.8f, 0.3f)); // ชื่อแมพ (ซ่อนในโหมดข้อความ)
            PlaceCentered(mapName.rectTransform, new Vector2(0f, -205f), new Vector2(1200f, 120f)); // ตำแหน่งชื่อแมพ
            mapName.gameObject.SetActive(false); // ไม่ใช้ชื่อแมพ
            Text loadingText = CreateText("LoadingText", root, font, label, 96, TextAnchor.MiddleCenter, Color.white); // ข้อความใต้แซม (ตัวใหญ่)
            PlaceCentered(loadingText.rectTransform, new Vector2(0f, -250f), new Vector2(1600f, 140f)); // ใต้แซม
            loadingText.fontStyle = FontStyle.Bold; // ตัวหนา
            Outline loadingOutline = loadingText.gameObject.AddComponent<Outline>(); // ขอบตัวอักษร
            loadingOutline.effectColor = new Color(0f, 0f, 0f, 0.8f); // ขอบดำ
            loadingOutline.effectDistance = new Vector2(3f, -3f); // ความหนาขอบ
            SetRefs(loading, // ผูกค่าหน้าโหลด
                ("config", AssetDatabase.LoadAssetAtPath<ShopUiConfig>(DataFolder + "/ShopUiConfig.asset")), // ความเร็ววิ่ง
                ("settings", AssetDatabase.LoadAssetAtPath<ShopAudioSettings>(DataFolder + "/ShopAudioSettings.asset")), // ลดการเคลื่อนไหว
                ("root", root.gameObject), ("samStage", stage), ("samAnimator", samAnimator), ("mapNameText", mapName), ("loadingText", loadingText)); // แผง เวที และข้อความ
            root.gameObject.SetActive(false); // ซ่อนไว้ก่อน
            host.SetAsLastSibling(); // อยู่บนสุด
            return loading; // คืนหน้าโหลด
        }

        private const string LoadingTexturePath = "Assets/Art/UI/LoadingSam.renderTexture"; // ที่เก็บ RenderTexture
        private const string SamRigPath = CharactersFolder + "Sam/Sam_Rigged.fbx"; // โมเดล Sam ที่มีกระดูก
        private const string SamControllerPath = CharactersFolder + "Sam/Sam.controller"; // ตัวคุมแอนิเมชัน Sam

        private static RenderTexture GetOrCreateLoadingTexture() // โหลดหรือสร้าง RenderTexture
        {
            RenderTexture rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(LoadingTexturePath); // ลองโหลด
            if (rt != null) return rt; // มีแล้ว
            rt = new RenderTexture(512, 512, 16, RenderTextureFormat.ARGB32) { antiAliasing = 4, name = "LoadingSam" }; // RGBA ให้รอบตัว Sam โปร่งใส
            AssetDatabase.CreateAsset(rt, LoadingTexturePath); // บันทึกเป็นไฟล์
            return rt; // คืนค่า
        }

        /// <summary>
        /// Builds the stage far below the shop (the stage camera's short far plane keeps the shop out of its
        /// picture): Sam in the rig, turned to face screen-left, and a side-on camera. The shop's sun lights him.
        /// </summary>
        private static GameObject BuildLoadingStage(RenderTexture target, out Animator animator) // สร้างเวที Sam วิ่ง
        {
            animator = null; // ค่าเริ่มต้น
            GameObject stage = new GameObject("LoadingStage"); // วัตถุเวที
            stage.transform.position = new Vector3(0f, -500f, 0f); // ไว้ใต้ร้านไกลๆ

            GameObject samPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SamRigPath); // โหลดโมเดล Sam
            RuntimeAnimatorController controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(SamControllerPath); // โหลดตัวคุมแอนิเมชัน
            if (samPrefab == null || controller == null) // ขาดอย่างใดอย่างหนึ่ง
            {
                Debug.LogWarning("[ShopSceneBuilder] Sam model or controller missing: Loading screen has no runner."); // เตือน
            }
            else // มีครบทั้งโมเดลและตัวคุม
            {
                GameObject sam = (GameObject)PrefabUtility.InstantiatePrefab(samPrefab, stage.transform); // วาง Sam บนเวที
                sam.name = "Sam"; // ตั้งชื่อ
                sam.transform.localPosition = Vector3.zero; // กลางเวที
                sam.transform.localRotation = Quaternion.Euler(0f, -90f, 0f); // หันไปทางซ้ายจอ (มุมข้าง)
                animator = sam.GetComponent<Animator>(); // หา Animator
                if (animator == null) animator = sam.AddComponent<Animator>(); // ไม่มีก็เพิ่ม
                animator.runtimeAnimatorController = controller; // ใส่ตัวคุมแอนิเมชัน
                animator.applyRootMotion = false; // วิ่งอยู่กับที่
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate; // เล่นตลอดแม้มองไม่เห็น
            }

            GameObject camGo = new GameObject("StageCamera"); // กล้องเวที
            camGo.transform.SetParent(stage.transform, false); // ใส่ในเวที
            camGo.transform.localPosition = new Vector3(0f, 0.72f, -3.2f); // ตำแหน่งกล้อง
            camGo.transform.localRotation = Quaternion.identity; // มองไปทาง +Z
            Camera cam = camGo.AddComponent<Camera>(); // เพิ่มกล้อง
            cam.clearFlags = CameraClearFlags.SolidColor; // พื้นหลังสีเดียว
            cam.backgroundColor = new Color(0f, 0f, 0f, 0f); // พื้นหลังโปร่งใส
            cam.fieldOfView = 30f; // มุมมองแคบ
            cam.nearClipPlane = 0.3f; // ระยะใกล้สุด
            cam.farClipPlane = 8f; // ระยะไกลสุดสั้น ไม่เห็นร้าน
            cam.targetTexture = target; // วาดลง RenderTexture
            stage.SetActive(false); // ปิดไว้จนกว่าจะโหลด
            return stage; // คืนเวที
        }

        // ------------------------------------------------------------------ serialization helpers

        private static SerializedProperty FindField(SerializedObject so, Object target, string field) // หาช่องที่บันทึกได้ (แจ้งถ้าไม่เจอ)
        {
            SerializedProperty prop = so.FindProperty(field); // หาช่องตามชื่อ
            if (prop == null) Debug.LogError("[ShopSceneBuilder] Missing serialized field '" + field + "' on " + target.GetType().Name); // แจ้งชื่อที่ไม่เจอ
            return prop; // คืนค่า
        }

        private static void SetRefs(Object target, params (string field, Object value)[] values) // ผูก reference หลายช่อง
        {
            SerializedObject so = new SerializedObject(target); // เปิดค่าที่บันทึกได้
            foreach ((string field, Object value) in values) // วนทีละช่อง
            {
                SerializedProperty prop = FindField(so, target, field); // หาช่อง
                if (prop != null) prop.objectReferenceValue = value; // ใส่ค่าเมื่อเจอ
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }

        private static void SetFloat(Object target, string field, float value) // ตั้งค่าทศนิยมหนึ่งช่อง
        {
            SerializedObject so = new SerializedObject(target); // เปิดค่าที่บันทึกได้
            SerializedProperty prop = FindField(so, target, field); // หาช่อง
            if (prop == null) return; // ไม่เจอก็เลิก
            prop.floatValue = value; // ใส่ค่า
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }

        private static void SetRefArray(Object target, string field, Object[] values) // ผูก reference แบบอาร์เรย์
        {
            SerializedObject so = new SerializedObject(target); // เปิดค่าที่บันทึกได้
            SerializedProperty prop = so.FindProperty(field); // หาช่องอาร์เรย์
            prop.arraySize = values.Length; // ตั้งจำนวน
            for (int i = 0; i < values.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i]; // ใส่ทีละช่อง
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }

        private static void SetPointerTargets(ShopPointerInput pointer, params (ShopClickTarget id, Collider collider, Transform visual)[] targets) // ตั้งของที่คลิกได้
        {
            SerializedObject so = new SerializedObject(pointer); // เปิดค่าที่บันทึกได้
            SerializedProperty array = so.FindProperty("targets"); // รายการเป้าหมาย
            array.arraySize = targets.Length; // ตั้งจำนวน
            for (int i = 0; i < targets.Length; i++) // ใส่ทีละเป้าหมาย
            {
                SerializedProperty element = array.GetArrayElementAtIndex(i); // ช่องที่ i
                element.FindPropertyRelative("id").enumValueIndex = (int)targets[i].id; // ชนิดเป้าหมาย
                element.FindPropertyRelative("collider").objectReferenceValue = targets[i].collider; // collider ที่คลิก
                element.FindPropertyRelative("visual").objectReferenceValue = targets[i].visual; // วัตถุที่แสดงผล
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }
    }
}
#endif

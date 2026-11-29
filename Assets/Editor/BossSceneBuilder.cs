using UnityEditor; // ใช้ API ของ Editor (AssetDatabase, MenuItem)
using UnityEditor.SceneManagement; // ใช้สร้างและบันทึกฉาก
using UnityEngine; // API หลักของ Unity
using UnityEngine.EventSystems; // EventSystem สำหรับ UI
using UnityEngine.InputSystem.UI; // โมดูลรับ input ของ UI แบบ Input System
using UnityEngine.UI; // คอมโพเนนต์ UI (Image, Text, Button)
using WeatherForSale.Boss; // ระบบบอส Tempest
using WeatherForSale.Obby; // ผู้เล่นและกล้องจากด่าน obby
using WeatherForSale.Suction; // ระบบดูดสภาพอากาศ
using WeatherForSale.UI; // ปุ่มสัมผัสและ UI ร่วม

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor ของเกม
{
    /// <summary>
    /// สร้างฉาก Assets/Scenes/Boss_Tempest.unity: ลานบอสเหนือท้องฟ้าพายุ, Sam, Tempest, ขวดสีม่วง,
    /// HUD บอส, ปุ่มสัมผัส และไฟล์ BossConfig กับท่าโจมตี (ไฟล์ที่มีอยู่แล้วเก็บค่าที่จูนไว้).
    /// เมนู: Weather For Sale / Build Boss Scene. (story-008)
    /// </summary>
    public static class BossSceneBuilder // คลาสสร้างฉากบอส
    {
        private const string ScenePath = "Assets/Scenes/Boss_Tempest.unity"; // ที่เก็บไฟล์ฉากบอส
        private const string DataFolder = "Assets/Data/Boss"; // โฟลเดอร์ข้อมูลบอส
        private const string ConfigPath = DataFolder + "/BossConfig.asset"; // ไฟล์ค่าตั้งบอส
        private const string PlayerConfigPath = DataFolder + "/BossPlayerConfig.asset"; // ค่าตั้งผู้เล่นในฉากบอส
        private const string SourcePlayerConfig = "Assets/Data/ObbyLevelConfig_Valley.asset"; // ต้นแบบค่าผู้เล่นที่จะคัดลอก
        private const string MaterialFolder = "Assets/Materials/Boss"; // โฟลเดอร์วัสดุของบอส
        private const string TempestPrefab = "Assets/Art/Characters/Tempest/Tempest.prefab"; // โมเดลบอส Tempest
        private const string BottlePrefab = "Assets/Art/Props/Bottle/Bottle.prefab"; // โมเดลขวดสำรอง
        private const string Sheet = "Assets/Art/UI/Sheet/"; // โฟลเดอร์รูป UI หลัก
        private const float BossHeightMetres = 13f; // ความสูงบอส (เมตร)

        // สีคืนพายุ (ฉาก "Tempest ปรากฏตัว")
        private static readonly Color StormAmbient = new Color(0.34f, 0.27f, 0.46f); // แสงรอบข้างสีม่วง
        private static readonly Color StormMoon = new Color(0.66f, 0.55f, 0.92f); // แสงจันทร์ม่วงอ่อน
        private static readonly Color StormFog = new Color(0.20f, 0.12f, 0.30f); // สีหมอกม่วงเข้ม
        private const string StormSkyPath = "Assets/Art/Boss/StormSky.png"; // รูปท้องฟ้าพายุ
        private const string ArenaPavingPath = "Assets/Art/Boss/ArenaPaving.png"; // รูปพื้นหินปูถนน
        /// <summary>ระยะที่ลายพื้นหินซ้ำหนึ่งรอบบนลาน (เมตร).</summary>
        private const float PavingTileMetres = 5f; // ลายหินซ้ำทุก 5 เมตร

        /// <summary>ดาวพิเศษของด่านลับ (รูปเต็ม).</summary>
        internal const string SecretStarPath = "Assets/Art/UI/Story/StarSecret.png"; // รูปดาวลับแบบได้แล้ว
        /// <summary>ดาวพิเศษของด่านลับ (รูปว่าง).</summary>
        internal const string SecretStarEmptyPath = "Assets/Art/UI/Story/StarSecretEmpty.png"; // รูปดาวลับแบบยังไม่ได้

        private static Mesh arenaDisc; // mesh จานกลมที่ใช้ร่วมกันหลายชิ้น

        /// <summary>เมนู: สร้างและบันทึกฉากบอส.</summary>
        [MenuItem("Weather For Sale/Build Boss Scene")] // เพิ่มเมนูใน Editor
        public static void BuildFromMenu() // เรียกจากเมนู
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; // ถามให้บันทึกฉากเดิมก่อน ถ้ายกเลิกก็หยุด
            Build(); // สร้างฉาก
        }

        /// <summary>ทางเข้าแบบ batch (-executeMethod). ออกด้วยรหัส 1 ถ้าล้มเหลว.</summary>
        public static void BuildFromCommandLine() // เรียกจาก command line
        {
            try { Build(); } // ลองสร้างฉาก
            catch (System.Exception e) // ถ้าเกิดข้อผิดพลาด
            {
                Debug.LogException(e); // พิมพ์ข้อผิดพลาด
                EditorApplication.Exit(1); // ปิด Unity พร้อมรหัสล้มเหลว
            }
        }

        private static void Build() // สร้างฉากบอสทั้งหมด
        {
            foreach (string folder in new[] { "Assets/Data", DataFolder, "Assets/Materials", MaterialFolder, "Assets/Scenes" }) // โฟลเดอร์ที่ต้องมี
                ObbyTestSceneBuilder.EnsureFolder(folder); // สร้างโฟลเดอร์ถ้ายังไม่มี
            AssetDatabase.Refresh(); // ให้ Unity เห็นโฟลเดอร์ใหม่

            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // เปิดฉากว่างใหม่

            arenaDisc = GetOrCreateDiscMesh(); // เตรียม mesh จานกลม
            BossConfig config = CreateConfigAssets(); // เตรียมค่าตั้งบอส
            ObbyLevelConfig playerConfig = GetOrCopyPlayerConfig(); // เตรียมค่าตั้งผู้เล่น
            Material skyMat = GetOrCreateSkyMaterial(); // วัสดุท้องฟ้าพายุหมุน
            Material playerMat = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_Player", new Color(1f, 0.45f, 0.1f)); // วัสดุสีส้มของผู้เล่น
            Material whiteMat = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_White", Color.white); // วัสดุสีขาว

            // คืนพายุเหนือจัตุรัสเมือง: แสงม่วง จันทร์ม่วงสลัว หมอกม่วงกลืนเมืองไกล
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; // แสงรอบข้างสีเดียว
            RenderSettings.ambientLight = StormAmbient; // สีแสงรอบข้าง
            RenderSettings.fog = true; // เปิดหมอก
            RenderSettings.fogMode = FogMode.Linear; // หมอกเพิ่มแบบเส้นตรง
            RenderSettings.fogColor = StormFog; // สีหมอก
            RenderSettings.fogStartDistance = 45f; // หมอกเริ่มที่ 45 เมตร
            RenderSettings.fogEndDistance = 190f; // หมอกทึบสุดที่ 190 เมตร

            // --- แสงและท้องฟ้า
            var lightGo = new GameObject("Directional Light"); // วัตถุแสงหลัก
            lightGo.transform.rotation = Quaternion.Euler(52f, -30f, 0f); // มุมของแสง
            var sun = lightGo.AddComponent<Light>(); // ใส่คอมโพเนนต์แสง
            sun.type = LightType.Directional; // แสงทิศทางแบบดวงจันทร์
            sun.color = StormMoon; // สีแสงจันทร์
            sun.intensity = 0.8f; // ความสว่าง
            sun.shadows = LightShadows.Soft; // เงานุ่ม

            var skyRoot = new GameObject("Sky"); // ตัวแม่ของท้องฟ้า
            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere); // ทรงกลมท้องฟ้า
            sphere.name = "SkySphere"; // ตั้งชื่อ
            sphere.transform.SetParent(skyRoot.transform, false); // ไว้ใต้ Sky
            sphere.transform.localScale = Vector3.one * 600f; // ขยายให้ครอบทั้งฉาก
            Object.DestroyImmediate(sphere.GetComponent<Collider>()); // ลบ collider ออก (แค่ภาพ)
            var sphereRenderer = sphere.GetComponent<MeshRenderer>(); // ตัววาดทรงกลม
            sphereRenderer.sharedMaterial = skyMat; // ใส่วัสดุท้องฟ้า
            sphereRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // ไม่ทอดเงา
            sphereRenderer.receiveShadows = false; // ไม่รับเงา
            var sky = skyRoot.AddComponent<BossSky>(); // สคริปต์ควบคุมท้องฟ้าบอส
            ObbyTestSceneBuilder.SetRefs(sky, ("skyRenderer", sphereRenderer), ("sun", sun)); // ผูกตัววาดและแสง
            var skySo = new SerializedObject(sky); // เปิดค่าที่ serialize ของท้องฟ้า
            SerializedProperty stormSunProp = skySo.FindProperty("stormSun"); // หาช่องสีแสงตอนพายุ
            if (stormSunProp != null) { stormSunProp.colorValue = StormMoon; skySo.ApplyModifiedPropertiesWithoutUndo(); } // ตั้งเป็นสีจันทร์พายุ

            // --- ลาน (ผิวบนที่ y = 0) และจัตุรัสเมืองรอบ ๆ
            BuildArena(config.arenaRadius); // สร้างลานต่อสู้
            BuildStormTown(config.arenaRadius); // สร้างเมืองรอบลาน
            var center = new GameObject("ArenaCenter").transform; // จุดกลางลาน (อยู่ที่ 0,0,0)
            var start = new GameObject("PlayerStart").transform; // จุดเกิดผู้เล่น
            start.position = new Vector3(0f, 0.25f, -config.arenaRadius * 0.3f); // วางค่อนไปทางใต้ของลาน

            // --- กล้อง
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" }; // กล้องหลัก
            var cam = camGo.AddComponent<Camera>(); // ใส่คอมโพเนนต์กล้อง
            cam.clearFlags = CameraClearFlags.SolidColor; // พื้นหลังสีเรียบ
            cam.backgroundColor = Color.black; // พื้นหลังดำ
            cam.nearClipPlane = 0.3f; // ระยะใกล้มากขึ้น ลวดลายพื้นจะได้ไม่กะพริบ
            cam.farClipPlane = 800f; // มองได้ไกล 800 เมตร
            camGo.AddComponent<AudioListener>(); // ตัวรับเสียง
            var thirdPerson = camGo.AddComponent<ThirdPersonCamera>(); // กล้องบุคคลที่สาม

            // --- ผู้เล่น
            var playerGo = new GameObject("Player"); // วัตถุผู้เล่น
            playerGo.transform.position = start.position; // วางที่จุดเกิด
            var cc = playerGo.AddComponent<CharacterController>(); // ตัวควบคุมการเดิน
            cc.height = 1.7f; // สูง 1.7 เมตร
            cc.radius = 0.3f; // รัศมีตัว
            cc.center = new Vector3(0f, 0.85f, 0f); // จุดกลางลำตัว
            cc.stepOffset = 0.3f; // ก้าวขึ้นขั้นได้สูงสุด
            cc.slopeLimit = 50f; // เดินขึ้นทางลาดได้ถึง 50 องศา
            var body = playerGo.AddComponent<Rigidbody>(); // Rigidbody ไว้ชนของ
            body.isKinematic = true; // ไม่ให้ฟิสิกส์ดันตัว
            body.useGravity = false; // ไม่ใช้แรงโน้มถ่วงของ Rigidbody
            var player = playerGo.AddComponent<PlayerController>(); // สคริปต์ควบคุมผู้เล่น
            ObbyTestSceneBuilder.AddPlayerVisual(playerGo, player, playerMat, whiteMat); // ใส่โมเดล Sam
            ObbyTestSceneBuilder.SetRefs(player, ("config", playerConfig), ("cameraReference", camGo.transform)); // ผูกค่าตั้งและกล้อง
            ObbyTestSceneBuilder.SetRefs(thirdPerson, ("config", playerConfig), ("target", playerGo.transform)); // ให้กล้องตามผู้เล่น
            camGo.transform.position = playerGo.transform.position + new Vector3(0f, 4f, -7f); // วางกล้องหลังผู้เล่น
            camGo.transform.LookAt(playerGo.transform.position + Vector3.up * 1.5f); // หันกล้องมองผู้เล่น

            // --- ขวด (ซ่อนจนกว่าจะดูดบอส)
            var bottleRoot = new GameObject("PurpleBottle"); // ตัวแม่ของขวดม่วง
            bottleRoot.transform.position = new Vector3(3.2f, 0f, start.position.z + 1.5f); // วางข้างจุดเกิด
            MeshyPropBaker.PropMesh purpleBottle = MeshyPropBaker.BakeProp("Bottles", "BottlePurple", MeshyPropBaker.ZUpFacingCamera); // โหลดโมเดลขวดม่วงจาก Meshy
            GameObject bottleAsset = purpleBottle != null ? null : AssetDatabase.LoadAssetAtPath<GameObject>(BottlePrefab); // ถ้าไม่มี ใช้ขวดสำรอง
            if (purpleBottle != null) // มีโมเดล Meshy
                MeshyPropBaker.PlaceProp(purpleBottle, "BottlePurple", bottleRoot.transform, Vector3.zero, new Vector3(0f, 1.0f, 0f)); // วางขวดสูงราว 1 เมตร
            else if (bottleAsset != null) // ใช้ขวดสำรอง
            {
                var b = (GameObject)PrefabUtility.InstantiatePrefab(bottleAsset, bottleRoot.transform); // สร้างขวดจาก prefab
                b.transform.localPosition = Vector3.zero; // วางกลางตัวแม่
                bottleRoot.transform.localScale = Vector3.one * 1.8f; // ขยายขวด
            }
            var glowGo = new GameObject("PurpleGlow"); // แสงเรืองของขวด
            glowGo.transform.SetParent(bottleRoot.transform, false); // ไว้ใต้ขวด
            glowGo.transform.localPosition = Vector3.up * 0.6f; // ยกขึ้นกลางขวด
            PointLight(glowGo, new Color(0.7f, 0.35f, 1f), 3f, 6f); // แสงจุดสีม่วง

            // --- บอส
            var bossRoot = new GameObject("Tempest"); // ตัวแม่ของบอส
            bossRoot.transform.position = new Vector3(0f, config.bossHoverHeight, 0f); // ลอยเหนือกลางลาน
            Transform visual; // ตัวโมเดลที่มองเห็น
            GameObject tempestAsset = AssetDatabase.LoadAssetAtPath<GameObject>(TempestPrefab); // โหลดโมเดล Tempest
            if (tempestAsset != null) // มีโมเดล
            {
                var t = (GameObject)PrefabUtility.InstantiatePrefab(tempestAsset, bossRoot.transform); // สร้างโมเดลใต้ตัวแม่
                t.name = "TempestModel"; // ตั้งชื่อ
                t.transform.localPosition = Vector3.zero; // วางกลาง
                FitHeight(t, BossHeightMetres); // ย่อขยายให้สูง 13 เมตร
                CentreOn(t, bossRoot.transform.position); // จัดให้อยู่กลางตัวแม่
                visual = t.transform; // ใช้เป็นตัวมองเห็น
            }
            else // ไม่มีโมเดล
            {
                Debug.LogWarning("[BossSceneBuilder] " + TempestPrefab + " not found; using a grey sphere for the boss."); // เตือนว่าใช้ลูกบอลแทน
                GameObject s = GameObject.CreatePrimitive(PrimitiveType.Sphere); // ลูกบอลสีเทาแทนบอส
                s.transform.SetParent(bossRoot.transform, false); // ไว้ใต้ตัวแม่
                s.transform.localScale = Vector3.one * 3f; // ขนาด 3 เมตร
                Object.DestroyImmediate(s.GetComponent<Collider>()); // ลบ collider
                visual = s.transform; // ใช้เป็นตัวมองเห็น
            }
            var boss = bossRoot.AddComponent<TempestBoss>(); // สคริปต์บอส
            var suctionPoint = new GameObject("SuctionPoint").transform; // จุดที่ถูกดูด
            suctionPoint.SetParent(bossRoot.transform, false); // ไว้ใต้บอส
            suctionPoint.localPosition = new Vector3(0f, -BossHeightMetres * 0.2f, 0f); // ต่ำกว่ากลางตัวเล็กน้อย

            // --- ท่าดูด: ท่า Sam และเส้นลมแบบเดียวกับในแผนที่ แต่เล็งไปที่บอส
            SuctionStage pose = BuildSuctionPose(player, thirdPerson, camGo.transform); // สร้างฉากย่อยท่าดูด

            // --- UI
            UiRefs ui = BuildUi(config, player, thirdPerson); // สร้าง UI ทั้งหมด

            var suction = bossRoot.AddComponent<BossSuction>(); // สคริปต์ดูดบอส
            ObbyTestSceneBuilder.SetRefs(suction, // ผูกค่าของระบบดูด
                ("config", config), ("suctionConfig", SuctionStageBuilder.GetOrCreateConfig()), ("root", ui.SuctionRoot), ("gaugeFill", ui.SuctionFill), // ค่าตั้งและเกจ
                ("titleText", ui.SuctionTitle), ("keyPromptRoot", ui.KeyPromptRoot), ("keyCapText", ui.KeyCapText), // ข้อความและปุ่มกด
                ("promptText", ui.PromptText), ("tapButton", ui.TapButton), ("tapLabel", ui.TapLabel), // ปุ่มแตะบนมือถือ
                ("pose", pose), ("player", player), ("target", suctionPoint)); // ท่าดูด ผู้เล่น และเป้า
            ObbyTestSceneBuilder.SetRefs(boss, ("config", config), ("visual", visual), ("suction", suction), ("absorbTarget", bottleRoot.transform)); // ผูกค่าของบอส

            // --- ตัวควบคุมการต่อสู้
            GameObject crystalPrefab = GetOrCreateCrystalPrefab(); // prefab คริสตัลพายุ
            var fightGo = new GameObject("BossFight"); // วัตถุควบคุมการต่อสู้
            var fight = fightGo.AddComponent<BossFightController>(); // สคริปต์คุมการต่อสู้
            ObbyTestSceneBuilder.SetRefs(fight, // ผูกค่าการต่อสู้
                ("config", config), ("player", player), ("boss", boss), ("sky", sky), // ค่าตั้ง ผู้เล่น บอส ท้องฟ้า
                ("arenaCenter", center), ("playerStart", start), ("bottle", bottleRoot), ("crystalPrefab", crystalPrefab), ("suction", suction)); // จุดต่าง ๆ และไอเทม
            ObbyTestSceneBuilder.SetRefs(ui.Hud, ("fight", fight), ("boss", boss)); // ให้ HUD รู้จักการต่อสู้และบอส
            // หลังผนึกบอส: โหมด Story ไปฉากจบจริง, Freeplay กลับหน้าเลือกด่าน
            var exit = fightGo.AddComponent<WeatherForSale.Story.BossFlowExit>(); // สคริปต์ออกจากฉากบอส
            ObbyTestSceneBuilder.SetRefs(exit, ("fight", fight), ("state", FrontEndSceneBuilder.GetOrCreateModeState())); // ผูกการต่อสู้และโหมดเกม

            // --- EventSystem
            var es = new GameObject("EventSystem"); // วัตถุรับ input ของ UI
            var eventSystem = es.AddComponent<EventSystem>(); // ใส่ EventSystem
            eventSystem.pixelDragThreshold = 1; // เริ่มลากหลังขยับ 1 พิกเซล
            var module = es.AddComponent<InputSystemUIInputModule>(); // โมดูล input ใหม่
            if (module.actionsAsset == null) module.AssignDefaultActions(); // ใช้ปุ่มมาตรฐานถ้ายังไม่มี

            EditorSceneManager.MarkSceneDirty(scene); // บอกว่าฉากมีการแก้
            EditorSceneManager.SaveScene(scene, ScenePath); // บันทึกฉาก
            ObbyTestSceneBuilder.AddToBuildSettings(ScenePath); // ใส่ฉากใน Build Settings
            AssetDatabase.SaveAssets(); // บันทึกไฟล์ทั้งหมด
            AssetDatabase.Refresh(); // รีเฟรชฐานข้อมูลไฟล์
            Debug.Log("[BossSceneBuilder] Built " + ScenePath); // แจ้งว่าสร้างเสร็จ
        }

        // ------------------------------------------------------------------ assets

        private static Mesh GetOrCreateDiscMesh() // โหลดหรือสร้าง mesh จานกลม
        {
            const string path = DataFolder + "/ArenaDiscUV.asset"; // mesh มี UV เพื่อให้ลายพื้นแสดง
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path); // ลองโหลด
            if (mesh != null) return mesh; // มีแล้วใช้เลย
            mesh = BossShapes.BuildDisc(BossShapes.Segments); // สร้างจานกลมใหม่
            AssetDatabase.CreateAsset(mesh, path); // บันทึกเป็นไฟล์
            return mesh; // ส่งกลับ
        }

        /// <summary>
        /// คริสตัลพายุ: คริสตัลม่วงหกเหลี่ยม (หรือโมเดล Meshy), วัสดุเรืองแสง, แสงม่วง และลำแสงจาง ๆ ให้เห็นจากทั่วลาน.
        /// </summary>
        private static GameObject GetOrCreateCrystalPrefab() // โหลดหรือสร้าง prefab คริสตัล
        {
            const string folder = "Assets/Art/Props/Boss"; // โฟลเดอร์ของ prefab
            MeshyPropBaker.PropMesh crystalModel = MeshyPropBaker.BakeProp("Crystal", "ShardCrystal", MeshyPropBaker.ZUp); // โมเดลคริสตัลจาก Meshy
            string prefabPath = folder + (crystalModel != null ? "/StormCrystal_Meshy.prefab" : "/StormCrystal.prefab"); // เลือกชื่อไฟล์ตามโมเดลที่มี
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath); // ลองโหลด prefab เดิม
            if (existing != null) return existing; // มีแล้วใช้เลย
            ObbyTestSceneBuilder.EnsureFolder("Assets/Art"); // สร้างโฟลเดอร์ Art
            ObbyTestSceneBuilder.EnsureFolder("Assets/Art/Props"); // สร้างโฟลเดอร์ Props
            ObbyTestSceneBuilder.EnsureFolder(folder); // สร้างโฟลเดอร์ Boss

            var mesh = BuildCrystalMesh(6, 0.5f, 1.15f, 0.55f); // สร้าง mesh คริสตัล 6 ด้าน
            AssetDatabase.CreateAsset(mesh, folder + "/StormCrystal_Mesh.asset"); // บันทึก mesh
            Material mat = Mat("Boss_Crystal", new Color(0.62f, 0.32f, 1f), 1.6f); // วัสดุม่วงเรืองแสง
            var beamMat = AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder + "/Boss_CrystalBeam.mat"); // วัสดุลำแสง
            if (beamMat == null) // ยังไม่มี
            {
                beamMat = new Material(Shader.Find("Sprites/Default")) { color = new Color(0.7f, 0.45f, 1f, 0.22f) }; // ลำแสงม่วงโปร่ง
                AssetDatabase.CreateAsset(beamMat, MaterialFolder + "/Boss_CrystalBeam.mat"); // บันทึกวัสดุ
            }

            var root = new GameObject("StormCrystal"); // ตัวแม่คริสตัล
            var body = new GameObject("Crystal", typeof(MeshFilter), typeof(MeshRenderer)); // ตัวคริสตัล
            body.transform.SetParent(root.transform, false); // ไว้ใต้ตัวแม่
            body.transform.localScale = Vector3.one * 1.3f; // ขยาย 1.3 เท่า
            body.GetComponent<MeshFilter>().sharedMesh = mesh; // ใส่ mesh
            body.GetComponent<MeshRenderer>().sharedMaterial = mat; // ใส่วัสดุ
            if (crystalModel != null) // มีโมเดล Meshy
            {
                body.SetActive(false); // ซ่อนคริสตัลที่สร้างจากโค้ด
                MeshyPropBaker.PlaceProp(crystalModel, "CrystalModel", root.transform, new Vector3(0f, -1.5f, 0f), new Vector3(0f, 3f, 0f)); // วางโมเดลสูงราว 3 เมตร
            }

            var lightGo = new GameObject("Glow"); // แสงเรืองของคริสตัล
            lightGo.transform.SetParent(root.transform, false); // ไว้ใต้ตัวแม่
            PointLight(lightGo, new Color(0.75f, 0.5f, 1f), 4f, 9f); // แสงจุดสีม่วง

            GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder); // ลำแสงทรงกระบอก
            beam.name = "Beam"; // ตั้งชื่อ
            beam.GetComponent<MeshFilter>().sharedMesh = arenaDisc; // ใช้ mesh จานกลมแทน
            Object.DestroyImmediate(beam.GetComponent<Collider>()); // ลบ collider
            beam.transform.SetParent(root.transform, false); // ไว้ใต้ตัวแม่
            beam.transform.localPosition = new Vector3(0f, 5f, 0f); // ยกขึ้น 5 เมตร
            beam.transform.localScale = new Vector3(1.1f, 6f, 1.1f); // ลำแสงสูงยาว
            var beamRenderer = beam.GetComponent<MeshRenderer>(); // ตัววาดลำแสง
            beamRenderer.sharedMaterial = beamMat; // ใส่วัสดุลำแสง
            beamRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // ไม่ทอดเงา

            root.AddComponent<SphereCollider>(); // collider ให้ผู้เล่นเก็บได้
            root.AddComponent<SuctionBoostItem>(); // สคริปต์ไอเทมเพิ่มแรงดูด
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath); // บันทึกเป็น prefab
            Object.DestroyImmediate(root); // ลบตัวชั่วคราวในฉาก
            return prefab; // ส่งกลับ prefab
        }

        /// <summary>ปิรามิดคู่แบบผิวเรียบ: มี <paramref name="sides"/> มุม, สูงครึ่งหนึ่ง <paramref name="halfHeight"/>.</summary>
        private static Mesh BuildCrystalMesh(int sides, float radius, float halfHeight, float shoulder) // สร้าง mesh คริสตัล
        {
            var verts = new System.Collections.Generic.List<Vector3>(); // รายการจุดยอด
            var tris = new System.Collections.Generic.List<int>(); // รายการสามเหลี่ยม
            Vector3 top = Vector3.up * halfHeight, bottom = Vector3.down * halfHeight; // ยอดบนและยอดล่าง
            var ring = new Vector3[sides]; // จุดรอบวงกลางคริสตัล
            for (int i = 0; i < sides; i++) // วนทุกมุม
            {
                float a = 2f * Mathf.PI * i / sides; // มุมของจุดนี้
                ring[i] = new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius); // ตำแหน่งบนวง
            }
            void Tri(Vector3 a, Vector3 b, Vector3 c) // เพิ่มสามเหลี่ยมหนึ่งหน้า
            {
                bool outward = Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3f) >= 0f; // เช็กว่าหน้าหันออกนอกไหม
                int i = verts.Count; // ลำดับจุดแรกของหน้านี้
                verts.Add(a); verts.Add(outward ? b : c); verts.Add(outward ? c : b); // ใส่จุดให้หน้าหันออก
                tris.Add(i); tris.Add(i + 1); tris.Add(i + 2); // ใส่สามเหลี่ยม
            }
            float lift = halfHeight * shoulder * 0.4f; // ความสูงของไหล่ จากกลางคริสตัล
            for (int i = 0; i < sides; i++) // วนแต่ละด้าน
            {
                int j = (i + 1) % sides; // มุมถัดไป
                Vector3 a = ring[i] + Vector3.up * lift, b = ring[j] + Vector3.up * lift; // ขอบไหล่บน
                Vector3 a2 = ring[i] - Vector3.up * lift, b2 = ring[j] - Vector3.up * lift; // ขอบไหล่ล่าง
                Tri(top, b, a); // หน้าเหลี่ยมด้านบน
                Tri(a, b, b2); // แถบกลาง สามเหลี่ยมบน
                Tri(a, b2, a2); // แถบกลาง สามเหลี่ยมล่าง
                Tri(bottom, a2, b2); // หน้าเหลี่ยมด้านล่าง
            }
            var mesh = new Mesh { name = "StormCrystal" }; // mesh ใหม่
            mesh.SetVertices(verts); // ใส่จุดยอด
            mesh.SetTriangles(tris, 0); // ใส่สามเหลี่ยม
            mesh.RecalculateNormals(); // คำนวณทิศผิว
            mesh.RecalculateBounds(); // คำนวณขอบเขต
            return mesh; // ส่งกลับ
        }

        private static BossConfig CreateConfigAssets() // โหลดหรือสร้างค่าตั้งบอสและท่าโจมตี
        {
            var config = AssetDatabase.LoadAssetAtPath<BossConfig>(ConfigPath); // ลองโหลดค่าตั้งเดิม
            if (config == null) // ยังไม่มี
            {
                config = ScriptableObject.CreateInstance<BossConfig>(); // สร้างใหม่
                AssetDatabase.CreateAsset(config, ConfigPath); // บันทึกเป็นไฟล์
            }
            if (config.patterns == null || config.patterns.Length == 0) // ยังไม่มีท่าโจมตี
            {
                config.patterns = new BossAttackPattern[] // ใส่ท่าเริ่มต้นสามท่า
                {
                    GetOrCreatePattern<LightningStrikePattern>("Pattern_Lightning", "Lightning"), // ฟ้าผ่า
                    GetOrCreatePattern<WindSweepPattern>("Pattern_WindSweep", "Wind sweep"), // ลมกวาด
                    GetOrCreatePattern<HailRingPattern>("Pattern_HailRing", "Hail rings"), // วงลูกเห็บ
                };
                EditorUtility.SetDirty(config); // บอกว่าไฟล์ถูกแก้
            }
            // เฟส 1 ใช้ท่าเดียว: วงฟ้าผ่า (อ่านง่ายที่สุด)
            if (config.phase1Patterns == null || config.phase1Patterns.Length == 0) // ยังไม่ได้ตั้งท่าเฟส 1
            {
                foreach (BossAttackPattern existing in config.patterns) // หาท่าฟ้าผ่า
                    if (existing is LightningStrikePattern) { config.phase1Patterns = new[] { existing }; EditorUtility.SetDirty(config); } // ใช้เป็นท่าเฟส 1
            }
            bool hasCharge = false; // มีท่าพุ่งชนหรือยัง
            foreach (BossAttackPattern existing in config.patterns) hasCharge |= existing is ChargeDashPattern; // ตรวจทุกท่า
            if (!hasCharge) // ยังไม่มีท่าพุ่งชน
            {
                var list = new System.Collections.Generic.List<BossAttackPattern>(config.patterns) // คัดลอกท่าเดิม
                {
                    GetOrCreatePattern<ChargeDashPattern>("Pattern_ChargeDash", "Charge!"), // เพิ่มท่าพุ่งชน
                };
                config.patterns = list.ToArray(); // บันทึกรายการใหม่
                EditorUtility.SetDirty(config); // บอกว่าไฟล์ถูกแก้
            }
            AssetDatabase.SaveAssets(); // บันทึกไฟล์
            return config; // ส่งกลับค่าตั้ง
        }

        private static T GetOrCreatePattern<T>(string file, string displayName) where T : BossAttackPattern // โหลดหรือสร้างไฟล์ท่าโจมตี
        {
            string path = DataFolder + "/" + file + ".asset"; // ที่อยู่ไฟล์ท่า
            var pattern = AssetDatabase.LoadAssetAtPath<T>(path); // ลองโหลด
            if (pattern != null) return pattern; // มีแล้วใช้เลย
            pattern = ScriptableObject.CreateInstance<T>(); // สร้างใหม่
            pattern.displayName = displayName; // ตั้งชื่อที่แสดง
            AssetDatabase.CreateAsset(pattern, path); // บันทึกเป็นไฟล์
            return pattern; // ส่งกลับ
        }

        private static ObbyLevelConfig GetOrCopyPlayerConfig() // โหลดหรือคัดลอกค่าตั้งผู้เล่น
        {
            var cfg = AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(PlayerConfigPath); // ลองโหลดของเดิม
            if (cfg != null) return cfg; // มีแล้วใช้เลย
            if (!AssetDatabase.CopyAsset(SourcePlayerConfig, PlayerConfigPath)) // คัดลอกจากด่าน Valley ไม่สำเร็จ
            {
                cfg = ScriptableObject.CreateInstance<ObbyLevelConfig>(); // สร้างค่าตั้งเปล่า
                AssetDatabase.CreateAsset(cfg, PlayerConfigPath); // บันทึกเป็นไฟล์
                return cfg; // ส่งกลับ
            }
            AssetDatabase.Refresh(); // ให้ Unity เห็นไฟล์ที่คัดลอก
            cfg = AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(PlayerConfigPath); // โหลดไฟล์ที่คัดลอก
            cfg.moveSpeed = 7f; // เดินเร็วขึ้นเพราะลานกว้าง
            // ลานบอสเปิดโล่ง: กล้องสูงและถอยห่างกว่าด่าน obby
            cfg.cameraDistance = 10f; // ระยะกล้องปกติ
            cfg.cameraMaxDistance = 22f; // ระยะกล้องไกลสุด
            cfg.cameraStartPitch = 14f; // มุมก้มเริ่มต้น
            cfg.cameraMinPitch = 0f; // มุมก้มต่ำสุด
            cfg.cameraMaxPitch = 70f; // มุมก้มสูงสุด
            EditorUtility.SetDirty(cfg); // บอกว่าไฟล์ถูกแก้
            return cfg; // ส่งกลับ
        }

        private static Material GetOrCreateSkyMaterial() // โหลดหรือสร้างวัสดุท้องฟ้า
        {
            const string path = MaterialFolder + "/Boss_Sky.mat"; // ที่อยู่วัสดุ
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path); // ลองโหลด
            if (mat == null) // ยังไม่มี
            {
                Shader shader = Shader.Find("WeatherForSale/BossSkySwirl"); // หา shader ท้องฟ้าหมุน
                if (shader == null) Debug.LogError("[BossSceneBuilder] Shader WeatherForSale/BossSkySwirl not found."); // แจ้งถ้าไม่เจอ
                mat = new Material(shader); // สร้างวัสดุ
                AssetDatabase.CreateAsset(mat, path); // บันทึกเป็นไฟล์
            }
            Texture2D storm = LoadTexture(StormSkyPath, TextureWrapMode.Mirror); // รูปพายุ สะท้อนที่ขอบไม่ให้เห็นรอยต่อ
            if (storm != null) mat.SetTexture("_StormTex", storm); // ใส่รูปลงวัสดุ
            EditorUtility.SetDirty(mat); // บอกว่าไฟล์ถูกแก้
            return mat; // ส่งกลับ
        }

        private static Texture2D LoadTexture(string path, TextureWrapMode wrap) // โหลด texture และตั้งโหมดขอบ
        {
            if (AssetImporter.GetAtPath(path) is TextureImporter importer && importer.wrapMode != wrap) // ถ้าโหมดขอบยังไม่ตรง
            {
                importer.wrapMode = wrap; // ตั้งโหมดขอบ
                importer.SaveAndReimport(); // นำเข้าใหม่
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path); // ส่งกลับ texture
        }

        /// <summary>
        /// จัตุรัสเมืองรอบลาน: โคมไฟบนขอบลาน (ไม่มี collider), บ้านหลังคาฟ้าวงรอบด้านล่าง, หอคอยปราสาทไกลในหมอก
        /// และพื้นถนนมืดลึกใต้ขอบ (ไม่มี collider: ตกลงไปยังแพ้เหมือนเดิม).
        /// </summary>
        private static void BuildStormTown(float radius) // สร้างเมืองรอบลาน
        {
            var pieces = new System.Collections.Generic.List<TownDressing.Piece>(); // รายการของตกแต่ง
            const int lamps = 10; // จำนวนโคมไฟ
            for (int i = 0; i < lamps; i++) // วางโคมไฟรอบลาน
            {
                float a = (i + 0.5f) * Mathf.PI * 2f / lamps; // มุมของโคมนี้
                float r = radius + 0.45f; // บนขอบทอง
                pieces.Add(new TownDressing.Piece("StreetLamp", Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r, a * Mathf.Rad2Deg + 180f, 4.2f)); // โคมสูง 4.2 เมตร
            }
            const float groundY = -9f; // ระดับพื้นเมืองด้านล่าง
            string[] houses = { "TownHouseA", "TownHouseB", "TownHouseA", "MarketStall", "TownHouseB", "TownHouseA", "TownHouseB", "Fountain" }; // ลำดับแบบบ้าน
            const int houseCount = 16; // จำนวนบ้าน
            for (int i = 0; i < houseCount; i++) // วางบ้านเป็นวง
            {
                float a = i * Mathf.PI * 2f / houseCount + 0.12f; // มุมของบ้านนี้
                string model = houses[i % houses.Length]; // แบบบ้าน
                bool tall = model == "TownHouseA" || model == "TownHouseB"; // เป็นบ้านสูงไหม
                float r = tall ? 40f + (i % 3) * 3f : 33f; // ระยะจากกลางลาน
                float h = model == "TownHouseB" ? 22f : model == "TownHouseA" ? 17f : model == "Fountain" ? 6f : 5f; // ความสูงตามแบบ
                pieces.Add(new TownDressing.Piece(model, Mathf.Sin(a) * r, groundY, Mathf.Cos(a) * r, a * Mathf.Rad2Deg + 180f, h)); // หันหน้าเข้าลาน
            }
            float[] towerAngles = { 20f, 95f, 160f, 230f, 300f }; // มุมของหอคอย
            for (int i = 0; i < towerAngles.Length; i++) // วางหอคอย
            {
                float a = towerAngles[i] * Mathf.Deg2Rad; // แปลงเป็นเรเดียน
                float r = 70f + (i % 2) * 14f; // ระยะไกลสลับกัน
                pieces.Add(new TownDressing.Piece("CastleTower", Mathf.Sin(a) * r, groundY, Mathf.Cos(a) * r, towerAngles[i] + 180f, 38f + (i % 3) * 6f)); // หอคอยสูงต่างกัน
            }
            GameObject town = TownDressing.Place(null, "StormTown", pieces.ToArray(), lampLights: 5, lampLightIntensity: 3f, lampLightRange: 11f); // วางทุกชิ้น พร้อมไฟโคม 5 ดวง

            // พื้นถนนเปียกไกลใต้ขอบจัตุรัส (แค่ภาพ)
            Material paving = PavingMaterial("Boss_TownGround", 240f / 8f); // วัสดุหินปูถนน
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cylinder); // จานพื้นเมือง
            ground.name = "TownGround"; // ตั้งชื่อ
            Object.DestroyImmediate(ground.GetComponent<Collider>()); // ลบ collider
            ground.GetComponent<MeshFilter>().sharedMesh = arenaDisc; // ใช้ mesh จานกลม
            ground.transform.SetParent(town.transform, false); // ไว้ใต้เมือง
            ground.transform.localPosition = new Vector3(0f, groundY - 0.05f, 0f); // วางที่ระดับพื้นเมือง
            ground.transform.localScale = new Vector3(240f, 0.05f, 240f); // กว้าง 240 เมตร บางมาก
            ground.GetComponent<MeshRenderer>().sharedMaterial = paving; // ใส่วัสดุ
        }

        /// <summary>วัสดุหินปูถนนเปียกยามค่ำ ลายซ้ำ <paramref name="tiles"/> ครั้งบนจานหนึ่งหน่วย.</summary>
        private static Material PavingMaterial(string name, float tiles) // สร้างวัสดุพื้นหิน
        {
            Material mat = ObbyTestSceneBuilder.GetOrCreateMaterial(name, Color.white); // วัสดุสีขาว
            Texture2D tex = LoadTexture(ArenaPavingPath, TextureWrapMode.Repeat); // รูปหินแบบซ้ำลาย
            if (tex != null) // มีรูป
            {
                mat.SetTexture("_BaseMap", tex); // ใส่รูป
                mat.SetTextureScale("_BaseMap", new Vector2(tiles, tiles)); // จำนวนครั้งที่ลายซ้ำ
                if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.55f); // เงาวาวเหมือนเปียกฝน
            }
            EditorUtility.SetDirty(mat); // บอกว่าไฟล์ถูกแก้
            return mat; // ส่งกลับ
        }

        /// <summary>ขอบเขตรวมของทุก Renderer ในโมเดล; false ถ้าไม่มี Renderer.</summary>
        private static bool TryGetBounds(GameObject model, out Bounds bounds) // หาขอบเขตรวมของโมเดล
        {
            var renderers = model.GetComponentsInChildren<Renderer>(); // ตัววาดทั้งหมด
            bounds = renderers.Length > 0 ? renderers[0].bounds : default; // เริ่มจากตัวแรก
            foreach (Renderer r in renderers) bounds.Encapsulate(r.bounds); // รวมทุกตัว
            return renderers.Length > 0; // มีตัววาดหรือไม่
        }

        private static void FitHeight(GameObject model, float height) // ย่อขยายโมเดลให้สูงตามที่ต้องการ
        {
            if (TryGetBounds(model, out Bounds b) && b.size.y > 0.001f) model.transform.localScale *= height / b.size.y; // ปรับสเกลตามความสูงจริง
        }

        private static void CentreOn(GameObject model, Vector3 worldCentre) // เลื่อนโมเดลให้อยู่กลางจุดที่กำหนด
        {
            if (TryGetBounds(model, out Bounds b)) model.transform.position += worldCentre - b.center; // เลื่อนจุดกลางให้ตรง
        }

        private static SuctionStage BuildSuctionPose(PlayerController player, ThirdPersonCamera followCamera, Transform viewCamera) // สร้างฉากย่อยท่าดูด
        {
            SuctionConfig suctionConfig = SuctionStageBuilder.GetOrCreateConfig(); // ค่าตั้งการดูด
            var root = new GameObject("SuctionPose"); // ตัวแม่ของท่าดูด
            Material streakMat = SuctionStageBuilder.GetOrCreateStreakMaterial(); // วัสดุเส้นลม
            ParticleSystem surround = SuctionStageBuilder.CreateStreaks("Streaks_Surround", root.transform, streakMat, suctionConfig); // เส้นลมรอบตัว
            ParticleSystem fromBoss = SuctionStageBuilder.CreateStreaks("Streaks_FromBoss", root.transform, streakMat, suctionConfig); // เส้นลมจากบอส
            GameObject bottlePrefab = SuctionStageBuilder.GetOrCreateOpenBottlePrefab(); // ขวดเปิดฝา
            var stage = root.AddComponent<SuctionStage>(); // สคริปต์ท่าดูด
            ObbyTestSceneBuilder.SetRefs(stage, // ผูกค่าท่าดูด
                ("config", suctionConfig), ("player", player), ("followCamera", followCamera), ("viewCamera", viewCamera), // ค่าตั้ง ผู้เล่น กล้อง
                ("bottlePrefab", bottlePrefab), ("surroundStreaks", surround), ("orbStreaks", fromBoss)); // ขวดและเส้นลม
            return stage; // ส่งกลับ
        }

        private static Material Mat(string name, Color color, float emission = 0f) // โหลดหรือสร้างวัสดุ (เรืองแสงได้)
        {
            Material m = ObbyTestSceneBuilder.GetOrCreateMaterial(name, color); // วัสดุสีที่กำหนด
            if (emission > 0f) // ต้องเรืองแสง
            {
                m.EnableKeyword("_EMISSION"); // เปิดการเรืองแสง
                m.SetColor("_EmissionColor", color * emission); // สีและความแรงของแสง
                EditorUtility.SetDirty(m); // บอกว่าไฟล์ถูกแก้
            }
            return m; // ส่งกลับ
        }

        private static Light PointLight(GameObject go, Color color, float intensity, float range) // ใส่แสงจุดให้วัตถุ
        {
            var light = go.AddComponent<Light>(); // ใส่คอมโพเนนต์แสง
            light.type = LightType.Point; // แสงจุด
            light.color = color; // สีแสง
            light.intensity = intensity; // ความสว่าง
            light.range = range; // ระยะแสง
            return light; // ส่งกลับ
        }

        /// <summary>
        /// ลานหินลอยฟ้า: พื้นหินมีวงลายทอง, ขอบเปิดมีขอบทอง, ฐานหินเรียบด้านล่าง (ทำจาก primitive ทั้งหมด).
        /// </summary>
        private static void BuildArena(float radius) // สร้างลานต่อสู้
        {
            // พื้น: หินปูถนนเปียกของจัตุรัส ถ้าไม่มีรูปใช้สีหินเดิม
            Material stone = AssetDatabase.LoadAssetAtPath<Texture2D>(ArenaPavingPath) != null // มีรูปพื้นหินไหม
                ? PavingMaterial("Boss_Paving", radius * 2f / PavingTileMetres) // ใช้ลายหินปูถนน
                : Mat("Boss_StoneV3", new Color(0.80f, 0.74f, 0.64f)); // ใช้สีหินเรียบ
            Material stoneDark = Mat("Boss_StoneDarkV3", new Color(0.62f, 0.57f, 0.52f)); // หินสีเข้ม
            Material gold = Mat("Boss_Gold", new Color(0.98f, 0.76f, 0.26f)); // สีทอง
            Mat("Boss_Lantern", new Color(1f, 0.85f, 0.45f), 2.2f); // วัสดุโคมเรืองแสง (สร้างเก็บไว้)

            var arena = new GameObject("Arena"); // ตัวแม่ของลาน
            float d = radius * 2f; // เส้นผ่านศูนย์กลางลาน

            // พื้นจานเดียว (collider เดียว) วงลายเป็นแหวนแบนสูงกว่าพื้น 2 ซม. ไม่ให้เท้า Sam จม
            Disc("Floor", arena.transform, 0f, d, 0.6f, stone, true); // พื้นลาน มี collider
            Inlay("BandDark", arena.transform, radius * 0.90f, radius * 0.94f, stoneDark); // แถบหินเข้มรอบนอก
            Inlay("BandGold", arena.transform, radius * 0.885f, radius * 0.90f, gold); // แถบทองรอบนอก
            Inlay("MidGold", arena.transform, radius * 0.585f, radius * 0.60f, gold); // วงทองกลาง
            Inlay("CentreGold", arena.transform, radius * 0.31f, radius * 0.34f, gold); // วงทองใจกลาง

            // ฐานหินหนาใต้พื้น
            Cylinder("Base", arena.transform, new Vector3(0f, -1.9f, 0f), new Vector3(d * 0.98f, 1.3f, d * 0.98f), stoneDark, false); // ฐานหิน ไม่มี collider

            // ไม่มีกำแพง: Sam ตกขอบได้ ขอบทองเริ่มพอดีขอบพื้น จะได้ไม่กะพริบซ้อนกับผิวพื้น
            Ring("EdgeLip", arena.transform, radius, radius + 0.9f, 0.5f, -0.48f, gold); // ขอบทองรอบลาน
        }

        /// <summary>วงลายบนพื้น: แหวนแบนที่ผิวบนสูงกว่าพื้น 2 ซม.</summary>
        private static void Inlay(string name, Transform parent, float inner, float outer, Material mat) // สร้างวงลายบนพื้น
        {
            Mesh mesh = RingMesh(DataFolder + "/Inlay_" + name + ".asset", inner, outer, 0.04f); // mesh แหวนหนา 4 ซม.
            RingObject(name, parent, -0.02f, mesh, mat); // ล่างจมลง 2 ซม. บนโผล่ 2 ซม.
        }

        private static void Ring(string name, Transform parent, float inner, float outer, float height, float y, Material mat) // สร้างขอบวงแหวน
        {
            Mesh mesh = RingMesh(DataFolder + "/ArenaLip.asset", inner, outer, height); // mesh แหวนขอบลาน
            RingObject(name, parent, y, mesh, mat); // วางที่ระดับ y
        }

        private static Mesh RingMesh(string path, float inner, float outer, float height) // สร้าง mesh แหวนใหม่ทับไฟล์เดิม
        {
            AssetDatabase.DeleteAsset(path); // ลบไฟล์เก่า
            Mesh mesh = BossShapes.BuildRing(inner, outer, height, 0f, 0f, 128); // สร้างแหวน 128 ส่วน
            AssetDatabase.CreateAsset(mesh, path); // บันทึกเป็นไฟล์
            return mesh; // ส่งกลับ
        }

        private static void RingObject(string name, Transform parent, float y, Mesh mesh, Material mat) // สร้างวัตถุจาก mesh แหวน
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)); // วัตถุใหม่
            go.transform.SetParent(parent, false); // ไว้ใต้ตัวแม่
            go.transform.localPosition = new Vector3(0f, y, 0f); // ระดับความสูง
            go.GetComponent<MeshFilter>().sharedMesh = mesh; // ใส่ mesh
            go.GetComponent<MeshRenderer>().sharedMaterial = mat; // ใส่วัสดุ
        }

        private static void Disc(string name, Transform parent, float y, float diameter, float thickness, Material mat, bool collider) // สร้างจานที่ผิวบนอยู่ที่ y
            => Cylinder(name, parent, new Vector3(0f, y - thickness * 0.5f, 0f), new Vector3(diameter, thickness * 0.5f, diameter), mat, collider); // ทรงกระบอกแบน

        private static GameObject Cylinder(string name, Transform parent, Vector3 position, Vector3 scale, Material mat, bool collider) // สร้างทรงกระบอกกลม
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder); // ทรงกระบอก
            go.name = name; // ตั้งชื่อ
            go.GetComponent<MeshFilter>().sharedMesh = arenaDisc; // ใช้จานหลายเหลี่ยมให้กลมเนียน
            go.transform.SetParent(parent, false); // ไว้ใต้ตัวแม่
            go.transform.localPosition = position; // ตำแหน่ง
            go.transform.localScale = scale; // ขนาด
            go.GetComponent<MeshRenderer>().sharedMaterial = mat; // ใส่วัสดุ
            Object.DestroyImmediate(go.GetComponent<Collider>()); // ลบ capsule collider ที่รูปทรงผิด
            if (collider) go.AddComponent<MeshCollider>().sharedMesh = arenaDisc; // ใส่ collider ตามรูปจาน
            return go; // ส่งกลับ
        }

        // ------------------------------------------------------------------ UI

        private sealed class UiRefs // ที่เก็บ UI ที่สคริปต์อื่นต้องใช้
        {
            public BossHud Hud; // HUD บอส
            public GameObject SuctionRoot, KeyPromptRoot; // กลุ่ม UI ดูด และกลุ่มปุ่มกด
            public Image SuctionFill; // แถบเกจการดูด
            public Text SuctionTitle, KeyCapText, PromptText, TapLabel; // ข้อความต่าง ๆ ตอนดูด
            public RectTransform TapButton; // ปุ่มแตะบนมือถือ
        }

        private static Sprite S(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Sheet + name + ".png"); // โหลดรูปจากชีต UI
        private static Sprite B(string name) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Boss/" + name + ".png"); // โหลดรูป UI บอส

        /// <summary>rect ลูกที่ครอบสัดส่วน (xMin, yMin, xMax, yMax) ของตัวแม่.</summary>
        private static RectTransform FractionRect(string name, RectTransform parent, Vector4 f) // สร้าง rect ตามสัดส่วน
        {
            RectTransform rt = ObbyTestSceneBuilder.CreateRect(name, parent); // rect ใหม่
            rt.anchorMin = new Vector2(f.x, f.y); // มุมล่างซ้าย
            rt.anchorMax = new Vector2(f.z, f.w); // มุมบนขวา
            rt.offsetMin = rt.offsetMax = Vector2.zero; // ไม่เว้นขอบ
            return rt; // ส่งกลับ
        }

        private static Image ImageStretch(string name, RectTransform parent, Sprite sprite, Image.Type type) // รูปเต็มตัวแม่
        {
            RectTransform rt = ObbyTestSceneBuilder.CreateRect(name, parent); // rect ใหม่
            ObbyTestSceneBuilder.Stretch(rt); // ยืดเต็มตัวแม่
            var img = rt.gameObject.AddComponent<Image>(); // ใส่ Image
            img.sprite = sprite; // รูป
            img.type = type; // แบบการวาด
            img.raycastTarget = false; // ไม่รับการคลิก
            return img; // ส่งกลับ
        }

        /// <summary>ตัวหนาพร้อมขอบ Outline ระยะ <paramref name="distance"/>.</summary>
        private static Outline BoldOutline(Text text, float distance) // ทำตัวหนาและใส่ขอบ
        {
            text.fontStyle = FontStyle.Bold; // ตัวหนา
            var outline = text.gameObject.AddComponent<Outline>(); // ใส่ขอบตัวอักษร
            outline.effectDistance = new Vector2(distance, -distance); // ระยะขอบ
            return outline; // ส่งกลับ
        }

        private static UiRefs BuildUi(BossConfig config, PlayerController player, ThirdPersonCamera cam) // สร้าง UI ทั้งหมดของฉากบอส
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); // ฟอนต์พื้นฐาน
            var refs = new UiRefs(); // ที่เก็บ UI

            var canvasGo = new GameObject("BossCanvas", typeof(RectTransform)); // Canvas หลัก
            var canvas = canvasGo.AddComponent<Canvas>(); // ใส่ Canvas
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; // วาดทับหน้าจอ
            var scaler = canvasGo.AddComponent<CanvasScaler>(); // ปรับขนาดตามจอ
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; // ย่อขยายตามขนาดจอ
            scaler.referenceResolution = new Vector2(1920f, 1080f); // ความละเอียดอ้างอิง
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; // เทียบกว้างหรือสูง
            scaler.matchWidthOrHeight = 0.5f; // เทียบกว้างกับสูงเท่า ๆ กัน
            canvasGo.AddComponent<GraphicRaycaster>(); // รับการคลิก UI
            refs.Hud = canvasGo.AddComponent<BossHud>(); // สคริปต์ HUD บอส
            Transform root = canvasGo.transform; // ตัวแม่ของ UI

            // --- ปุ่มสัมผัส (อยู่หลังสุด)
            BuildTouchControls(root, font, player, cam); // สร้างจอยและปุ่มกระโดด

            // --- แฟลชเต็มจอ
            Image hurt = FullScreenImage("HurtFlash", root); // แฟลชตอนโดนตี
            Image white = FullScreenImage("WhiteFlash", root); // แฟลชขาว

            // --- ป้ายนาฬิกา (บนกลาง) แบบเดียวกับทุกด่าน obby
            RectTransform plate = ImageRect("TimerPlate", root, S("CapsuleWood"), Image.Type.Sliced, new Vector2(0.5f, 1f), new Vector2(0f, -12f), ObbyTestSceneBuilder.TimerPlateSize); // ป้ายไม้
            Text timer = ObbyTestSceneBuilder.CreateText("TimerText", plate, font, "3:00", ObbyTestSceneBuilder.TimerFontSize, TextAnchor.MiddleCenter, Color.white); // ตัวเลขเวลา
            ObbyTestSceneBuilder.Stretch(timer.rectTransform); // ยืดเต็มป้าย
            timer.fontStyle = FontStyle.Bold; // ตัวหนา
            timer.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(2f, -2f); // เงาตัวอักษร

            Text banner = ObbyTestSceneBuilder.CreateText("Banner", root, font, "", 56, TextAnchor.MiddleCenter, new Color(1f, 0.92f, 0.4f)); // ข้อความประกาศสีเหลือง
            Anchor(banner.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -290f), new Vector2(1500f, 90f)); // วางกลางบน
            BoldOutline(banner, 3f); // ตัวหนามีขอบ

            // --- HP บอส: บนกลาง ใต้ป้ายนาฬิกา ชั้นว่าง/รอย/เต็มอยู่ในร่องของกรอบ
            const float barW = 600f; // ความกว้างแถบ
            const float barH = barW * 162f / 1327f; // ความสูงตามสัดส่วนรูป
            const float barTop = -172f; // ระยะจากขอบบน
            RectTransform bar = ImageRect("BossBar", root, B("BossFrame"), Image.Type.Simple, new Vector2(0.5f, 1f), new Vector2(0f, barTop), new Vector2(barW, barH)); // กรอบแถบ HP
            Vector4 channel = new Vector4(0.0535f, 0.21f, 0.991f, 0.747f); // สัดส่วนร่องในกรอบ
            RectTransform channelRect = FractionRect("Channel", bar, channel); // ร่องแถบ
            ImageStretch("Empty", channelRect, B("BossEmpty"), Image.Type.Simple); // พื้นแถบว่าง
            Image bossTrail = ImageStretch("Trail", channelRect, B("BossFillYellow"), Image.Type.Filled); // รอย HP ที่ลดช้า
            bossTrail.fillMethod = Image.FillMethod.Horizontal; // เติมแนวนอน
            Image bossFill = ImageStretch("Fill", channelRect, B("BossFillPurple"), Image.Type.Filled); // HP ปัจจุบันสีม่วง
            bossFill.fillMethod = Image.FillMethod.Horizontal; // เติมแนวนอน
            for (int i = 1; i < config.bossMaxHp; i++) // ขีดแบ่งทุกหน่วย HP
            {
                float f = (float)i / config.bossMaxHp; // ตำแหน่งขีดตามสัดส่วน
                RectTransform tick = ObbyTestSceneBuilder.CreateRect("Tick" + i, channelRect); // rect ขีด
                tick.anchorMin = new Vector2(f, -0.1f); // ล่างเกินร่องเล็กน้อย
                tick.anchorMax = new Vector2(f, 1.1f); // บนเกินร่องเล็กน้อย
                tick.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
                tick.sizeDelta = new Vector2(14f, 0f); // กว้าง 14
                tick.anchoredPosition = Vector2.zero; // ไม่เลื่อน
                var tickImg = tick.gameObject.AddComponent<Image>(); // ใส่ Image
                tickImg.sprite = B("Tick1"); // รูปขีด
                tickImg.raycastTarget = false; // ไม่รับการคลิก
            }
            // ตราบอสบนปลายซ้ายของแถบ: กรอบหินม่วงช่องลับ มี Tempest ข้างใน
            Sprite slotFrame = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Story/SecretSlotFrame.png"); // กรอบช่องลับ
            Sprite tempestFace = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Story/Portrait_Tempest.png"); // หน้า Tempest
            if (slotFrame != null && tempestFace != null) // มีรูปครบ
            {
                RectTransform emblem = ImageRect("BossEmblem", root, slotFrame, Image.Type.Simple, new Vector2(0.5f, 1f), new Vector2(-barW * 0.5f + 20f, barTop - barH * 0.5f), new Vector2(124f, 124f), Color.white, new Vector2(0.5f, 0.5f)); // ทับปลายกลมของแถบ
                emblem.GetComponent<Image>().preserveAspect = true; // รักษาสัดส่วนรูป
                RectTransform face = ImageRect("Tempest", emblem, tempestFace, Image.Type.Simple, new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), new Vector2(78f, 70f)); // หน้า Tempest ในกรอบ
                face.GetComponent<Image>().preserveAspect = true; // รักษาสัดส่วนรูป
            }
            else // ไม่มีรูป ใช้ตราสำรอง
                ImageRect("BossEmblem", root, B("Emblem"), Image.Type.Simple, new Vector2(0.5f, 1f), new Vector2(-barW * 0.5f + 14f, barTop - barH * 0.5f), new Vector2(112f, 113f), Color.white, new Vector2(0.5f, 0.5f)); // ตราบอสเดิม
            // ชื่อบอส: ข้อความระหว่างนาฬิกากับแถบ
            Text bossName = ObbyTestSceneBuilder.CreateText("BossName", root, font, config.bossName, 52, TextAnchor.MiddleCenter, new Color(1f, 0.95f, 0.8f)); // ชื่อบอส
            Anchor(bossName.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -112f), new Vector2(600f, 58f)); // วางบนกลาง
            BoldOutline(bossName, 2f); // ตัวหนามีขอบ

            // --- HUD การดูด
            RectTransform suctionHud = ObbyTestSceneBuilder.CreateRect("SuctionHud", root); // กลุ่ม UI ดูด
            ObbyTestSceneBuilder.Stretch(suctionHud); // ยืดเต็มจอ
            refs.SuctionRoot = suctionHud.gameObject; // เก็บไว้ให้ระบบดูด
            Sprite gaugeSprite = S("GaugeCloud"); // รูปเกจก้อนเมฆ
            ImageRect("GaugeBack", suctionHud, gaugeSprite, Image.Type.Simple, new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(480f, 109f), new Color(0.4f, 0.4f, 0.4f, 1f)); // พื้นเกจสีเทา
            RectTransform gFill = ImageRect("GaugeFill", suctionHud, gaugeSprite, Image.Type.Filled, new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(480f, 109f), Color.white); // เกจที่เติม
            refs.SuctionFill = gFill.GetComponent<Image>(); // เก็บไว้ให้ระบบดูด
            refs.SuctionFill.fillMethod = Image.FillMethod.Horizontal; // เติมแนวนอน
            refs.SuctionFill.fillAmount = 0f; // เริ่มว่าง
            refs.SuctionTitle = ObbyTestSceneBuilder.CreateText("Title", suctionHud, font, "", 42, TextAnchor.MiddleCenter, new Color(0.85f, 0.65f, 1f)); // หัวข้อการดูด
            Anchor(refs.SuctionTitle.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 190f), new Vector2(1200f, 64f)); // วางเหนือเกจ
            BoldOutline(refs.SuctionTitle, 3f); // ตัวหนามีขอบ

            RectTransform keyRoot = ObbyTestSceneBuilder.CreateRect("KeyPrompt", suctionHud); // กลุ่มปุ่มกด
            Anchor(keyRoot, new Vector2(0.5f, 0f), new Vector2(520f, 260f), new Vector2(400f, 250f)); // อยู่ด้านข้าง ไม่บัง Sam หรือบอส
            refs.KeyPromptRoot = keyRoot.gameObject; // เก็บไว้ให้ระบบดูด
            RectTransform cap = ImageRect("KeyCap", keyRoot, S("KeyCap"), Image.Type.Simple, new Vector2(0.5f, 0.5f), new Vector2(0f, 30f), new Vector2(140f, 136f)); // รูปปุ่มคีย์บอร์ด
            refs.KeyCapText = ObbyTestSceneBuilder.CreateText("Letter", cap, font, "F", 78, TextAnchor.MiddleCenter, new Color(0.25f, 0.15f, 0.1f)); // ตัวอักษร F บนปุ่ม
            ObbyTestSceneBuilder.Stretch(refs.KeyCapText.rectTransform); // ยืดเต็มปุ่ม
            refs.KeyCapText.fontStyle = FontStyle.Bold; // ตัวหนา
            refs.PromptText = ObbyTestSceneBuilder.CreateText("Prompt", keyRoot, font, "Press F!", 44, TextAnchor.MiddleCenter, Color.white); // ข้อความบอกให้กด F
            Anchor(refs.PromptText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -70f), new Vector2(500f, 60f)); // ใต้ปุ่ม
            BoldOutline(refs.PromptText, 3f); // ตัวหนามีขอบ

            RectTransform tap = ImageRect("TapButton", suctionHud, S("TapBtn"), Image.Type.Simple, new Vector2(0.5f, 0f), new Vector2(430f, 340f), new Vector2(190f, 178f)); // ปุ่มแตะบนมือถือ
            tap.GetComponent<Image>().raycastTarget = true; // ให้รับการแตะ
            refs.TapButton = tap; // เก็บไว้ให้ระบบดูด
            refs.TapLabel = ObbyTestSceneBuilder.CreateText("Label", tap, font, "TAP!", 44, TextAnchor.MiddleCenter, Color.white); // ข้อความบนปุ่มแตะ
            ObbyTestSceneBuilder.Stretch(refs.TapLabel.rectTransform); // ยืดเต็มปุ่ม
            BoldOutline(refs.TapLabel, 2f); // ตัวหนามีขอบ
            tap.gameObject.SetActive(false); // ซ่อนปุ่มแตะไว้ก่อน
            suctionHud.gameObject.SetActive(false); // ซ่อน UI ดูดไว้ก่อน

            // --- หน้าผลลัพธ์
            RectTransform result = ObbyTestSceneBuilder.CreatePanel("ResultPanel", root, null, new Color(0f, 0f, 0f, 0.6f)); // พื้นมืดทับจอ
            RectTransform card = ImageRect("Card", result, S("PanelLarge"), Image.Type.Sliced, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1000f, 700f)); // การ์ดผลลัพธ์
            Text resultTitle = ObbyTestSceneBuilder.CreateText("Title", card, font, "Game Over", 110, TextAnchor.MiddleCenter, new Color(1f, 0.4f, 0.35f)); // หัวข้อผลลัพธ์
            Anchor(resultTitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 140f), new Vector2(760f, 150f)); // อยู่ในขอบกรอบ
            resultTitle.resizeTextForBestFit = true; // ย่อตัวอักษรให้พอดีชื่อยาว
            resultTitle.resizeTextMinSize = 60; // ขนาดเล็กสุด
            resultTitle.resizeTextMaxSize = 96; // ขนาดใหญ่สุด
            // ดาวสามดวงของด่านลับ ติดตามเวลาที่ชนะ
            Sprite secretStarSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SecretStarPath); // รูปดาวลับเต็ม
            Sprite secretStarEmptySprite = AssetDatabase.LoadAssetAtPath<Sprite>(SecretStarEmptyPath); // รูปดาวลับว่าง
            RectTransform specialStar = ObbyTestSceneBuilder.CreateRect("SpecialStars", card); // กลุ่มดาว
            Anchor(specialStar, new Vector2(0.5f, 0.5f), new Vector2(0f, -35f), new Vector2(480f, 150f)); // กลางการ์ด เลื่อนลงห่างจากหัวข้อ
            var starImages = new Object[3]; // รูปดาวสามดวง
            for (int i = 0; i < 3; i++) // สร้างดาวแต่ละดวง
            {
                RectTransform one = ImageRect("Star_" + i, specialStar, secretStarSprite != null ? secretStarSprite : S("StarBig"), Image.Type.Simple, // ดาวหนึ่งดวง
                    new Vector2(0.5f, 0.5f), new Vector2(-150f + i * 150f, i == 1 ? 12f : 0f), new Vector2(140f, 140f)); // ดวงกลางสูงกว่าเล็กน้อย
                var img = one.GetComponent<Image>(); // รูปของดาว
                img.preserveAspect = true; // รักษาสัดส่วน
                starImages[i] = img; // เก็บไว้
            }
            BoldOutline(resultTitle, 3f); // หัวข้อตัวหนามีขอบ
            // ปุ่มผลลัพธ์: ปุ่มไม้ขอบทอง ตัวอักษรครีมขอบน้ำตาล
            RectTransform btnRect = ImageRect("ResultButton", card, S("BtnWoodA"), Image.Type.Sliced, new Vector2(0.5f, 0.5f), new Vector2(0f, -205f), new Vector2(560f, 150f)); // ปุ่มไม้
            var btnImage = btnRect.GetComponent<Image>(); // รูปของปุ่ม
            btnImage.raycastTarget = true; // ให้รับการคลิก
            btnImage.pixelsPerUnitMultiplier = 0.57f; // ปุ่มถูกยืด ขอบจึงวาดหนาขึ้นตาม
            var button = btnRect.gameObject.AddComponent<Button>(); // ใส่ Button
            button.targetGraphic = btnImage; // รูปที่เปลี่ยนสีตอนกด
            ColorBlock colours = button.colors; // ชุดสีของปุ่ม
            colours.normalColor = Color.white; // สีปกติ
            colours.highlightedColor = new Color(1.12f, 1.08f, 1f, 1f); // สีตอนชี้
            colours.pressedColor = new Color(0.82f, 0.78f, 0.74f, 1f); // สีตอนกด
            colours.selectedColor = Color.white; // สีตอนถูกเลือก
            button.colors = colours; // ใส่ชุดสีกลับ
            Text btnLabel = ObbyTestSceneBuilder.CreateText("Label", btnRect, font, config.restartLabel, 64, TextAnchor.MiddleCenter, new Color(1f, 0.95f, 0.78f)); // ข้อความบนปุ่ม
            ObbyTestSceneBuilder.Stretch(btnLabel.rectTransform); // ยืดเต็มปุ่ม
            BoldOutline(btnLabel, 3f).effectColor = new Color(0.36f, 0.18f, 0.07f, 1f); // ตัวหนา ขอบสีน้ำตาล
            result.gameObject.SetActive(false); // ซ่อนหน้าผลลัพธ์ไว้ก่อน

            // หน้าแพ้บอส: ภาพเต็มจอ (แซมเอื้อมหยิบขวดใต้ Tempest) กับปุ่ม Try Again (ไม้ส้ม) และ Quit (ฟ้า)
            RectTransform gameOverScreen = ImageRect("GameOverScreen", root, AssetDatabase.LoadAssetAtPath<Sprite>(BossGameOverPicturePath), Image.Type.Simple, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero); // ภาพเต็มจอ
            ObbyTestSceneBuilder.Stretch(gameOverScreen); // ยืดเต็มจอ
            gameOverScreen.GetComponent<Image>().raycastTarget = true; // กันคลิกทะลุไปข้างหลัง
            Button retry = PictureButton("TryAgainButton", gameOverScreen, font, "Try Again", S("BtnWoodA"), new Color(1f, 0.95f, 0.78f), new Color(0.36f, 0.18f, 0.07f), new Vector2(-280f, 90f)); // ปุ่มลองใหม่ สีไม้
            Button quit = PictureButton("QuitButton", gameOverScreen, font, "Quit", S("BtnBlueA"), Color.white, new Color(0.08f, 0.16f, 0.40f), new Vector2(280f, 90f)); // ปุ่มยอมแพ้ สีฟ้า
            gameOverScreen.gameObject.SetActive(false); // ซ่อนไว้จนแพ้

            // ฉากจบแย่หลังกด Quit: ภาพเมืองพัง แล้วจอดำข้อความ Bad Ending
            RectTransform badEnding = ObbyTestSceneBuilder.CreateRect("BadEndingScreen", root); // รากของฉากจบแย่
            ObbyTestSceneBuilder.Stretch(badEnding); // เต็มจอ
            RectTransform badPicture = ImageRect("Picture", badEnding, AssetDatabase.LoadAssetAtPath<Sprite>(BadEndingPicturePath), Image.Type.Simple, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero); // ภาพเมืองพัง
            ObbyTestSceneBuilder.Stretch(badPicture); // ยืดเต็มจอ
            badPicture.GetComponent<Image>().raycastTarget = true; // กันคลิกทะลุ
            RectTransform badBlack = ImageRect("Black", badEnding, null, Image.Type.Simple, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, Color.black); // จอดำ
            ObbyTestSceneBuilder.Stretch(badBlack); // ยืดเต็มจอ
            badBlack.GetComponent<Image>().raycastTarget = true; // กันคลิกทะลุ
            Text badText = ObbyTestSceneBuilder.CreateText("Text", badBlack, font, "Bad Ending", 130, TextAnchor.MiddleCenter, new Color(0.85f, 0.25f, 0.30f)); // ข้อความ Bad Ending สีแดง
            ObbyTestSceneBuilder.Stretch(badText.rectTransform); // เต็มจอ
            badText.fontStyle = FontStyle.Bold; // ตัวหนา
            badBlack.gameObject.SetActive(false); // จอดำขึ้นหลังภาพ
            badEnding.gameObject.SetActive(false); // ซ่อนทั้งฉากไว้ก่อน

            ObbyTestSceneBuilder.SetRefs(refs.Hud, // ผูก UI เข้ากับ HUD
                ("bossFill", bossFill), ("bossTrail", bossTrail), ("bossNameText", bossName), // แถบ HP และชื่อบอส
                ("timerText", timer), ("bannerText", banner), ("hurtFlash", hurt), ("whiteFlash", white), // เวลา ประกาศ แฟลช
                ("resultPanel", result.gameObject), ("resultTitle", resultTitle), ("resultButton", button), ("resultButtonLabel", btnLabel), // หน้าผลลัพธ์ (ชนะ)
                ("gameOverScreen", gameOverScreen.gameObject), ("gameOverRetryButton", retry), ("gameOverQuitButton", quit), // หน้าแพ้แบบภาพเต็มจอ
                ("badEndingScreen", badEnding.gameObject), ("badEndingPicture", badPicture.gameObject), ("badEndingBlack", badBlack.gameObject), // ฉากจบแย่
                ("specialStar", specialStar), ("secretStarFull", secretStarSprite), ("secretStarEmpty", secretStarEmptySprite), ("progress", AssetDatabase.LoadAssetAtPath<WeatherForSale.Progress.ProgressService>("Assets/Data/ProgressService.asset"))); // ดาวลับและความคืบหน้า
            ObbyTestSceneBuilder.SetRefArray(refs.Hud, "secretStars", starImages); // ผูกรูปดาวทั้งสาม
            specialStar.gameObject.SetActive(false); // ซ่อนดาวไว้ก่อน
            ShopSceneBuilder.AddPauseMenu(canvasGo.transform); // ปุ่มเมนูมุมซ้ายบน เหมือนในร้าน
            return refs; // ส่งกลับ UI ที่สร้าง
        }

        private static void BuildTouchControls(Transform root, Font font, PlayerController player, ThirdPersonCamera cam) // สร้างปุ่มสัมผัสบนมือถือ
        {
            RectTransform pad = ObbyTestSceneBuilder.CreateRect("TouchControls", root); // พื้นที่รับการสัมผัส
            ObbyTestSceneBuilder.Stretch(pad); // ยืดเต็มจอ
            var padImage = pad.gameObject.AddComponent<Image>(); // Image โปร่งใสไว้รับการแตะ
            padImage.color = new Color(0f, 0f, 0f, 0f); // โปร่งใสทั้งหมด
            padImage.raycastTarget = false; // TouchControls จะเปิดเองบนเครื่องที่มีจอสัมผัส
            var touch = pad.gameObject.AddComponent<TouchControls>(); // สคริปต์ปุ่มสัมผัส

            RectTransform visuals = ObbyTestSceneBuilder.CreateRect("Visuals", pad); // กลุ่มภาพของปุ่ม
            ObbyTestSceneBuilder.Stretch(visuals); // ยืดเต็มจอ
            visuals.gameObject.SetActive(false); // ซ่อนไว้ ขึ้นเองเฉพาะเครื่องจอสัมผัส

            RectTransform stickBase = ObbyTestSceneBuilder.CreateRect("StickBase", visuals); // ฐานจอยสติ๊ก
            Anchor(stickBase, Vector2.zero, new Vector2(240f, 260f), new Vector2(260f, 260f), new Vector2(0.5f, 0.5f)); // มุมซ้ายล่าง ตรงข้ามปุ่มกระโดด
            ControlImage(stickBase, "JoystickBase", 1f).sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ObbyTestSceneBuilder.JoystickRingPath); // วงนอกจอยใสสีทอง

            RectTransform knob = ObbyTestSceneBuilder.CreateRect("StickKnob", stickBase); // ปุ่มจอยที่ขยับได้
            ObbyTestSceneBuilder.SetCentered(knob, new Vector2(130f, 130f)); // ขนาด 130
            ControlImage(knob, "JoystickFull", 1f).sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ObbyTestSceneBuilder.JoystickThumbPath); // หัวจอยใสสีทอง

            RectTransform jump = ObbyTestSceneBuilder.CreateRect("JumpButton", visuals); // ปุ่มกระโดด
            jump.anchorMin = jump.anchorMax = new Vector2(1f, 0f); // ยึดมุมขวาล่าง
            jump.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            jump.anchoredPosition = new Vector2(-240f, 260f); // ห่างจากมุม
            jump.sizeDelta = new Vector2(240f, 224f); // ขนาดปุ่ม
            Image jumpImg = ControlImage(jump, "JumpBtn", 0.7f); // รูปปุ่มกระโดด

            ObbyTestSceneBuilder.SetRefs(touch, // ผูกค่าปุ่มสัมผัส
                ("player", player), ("playerCamera", cam), ("visualsRoot", visuals.gameObject), // ผู้เล่น กล้อง กลุ่มภาพ
                ("stickBase", stickBase), ("stickKnob", knob), ("jumpButton", jump), // จอยและปุ่มกระโดด
                ("jumpImage", jumpImg), ("jumpPressedSprite", S("JumpBtnPressed"))); // รูปปุ่มตอนกด
        }

        private static Image ControlImage(RectTransform rt, string sprite, float alpha) // ใส่รูปปุ่มสัมผัสแบบโปร่งเล็กน้อย
        {
            var img = rt.gameObject.AddComponent<Image>(); // ใส่ Image
            img.sprite = S(sprite); // รูปจากชีต
            img.color = new Color(1f, 1f, 1f, alpha); // ความโปร่ง
            img.preserveAspect = true; // รักษาสัดส่วน
            img.raycastTarget = false; // ไม่รับการคลิกโดยตรง
            return img; // ส่งกลับ
        }

        private static Image FullScreenImage(string name, Transform parent) // รูปใสเต็มจอสำหรับแฟลช
        {
            RectTransform rt = ObbyTestSceneBuilder.CreateRect(name, parent); // rect ใหม่
            ObbyTestSceneBuilder.Stretch(rt); // ยืดเต็มจอ
            var img = rt.gameObject.AddComponent<Image>(); // ใส่ Image
            img.color = Color.clear; // เริ่มแบบใส
            img.raycastTarget = false; // ไม่รับการคลิก
            return img; // ส่งกลับ
        }

        private static void Anchor(RectTransform rt, Vector2 anchor, Vector2 position, Vector2 size, Vector2? pivot = null) // ตั้งจุดยึด ตำแหน่ง ขนาด
        {
            rt.anchorMin = rt.anchorMax = anchor; // จุดยึด
            rt.pivot = pivot ?? new Vector2(0.5f, anchor.y == 1f ? 1f : anchor.y == 0f ? 0f : 0.5f); // จุดหมุนตามขอบที่ยึด
            rt.anchoredPosition = position; // ตำแหน่ง
            rt.sizeDelta = size; // ขนาด
        }

        private const string BossGameOverPicturePath = "Assets/Art/UI/Story/Cutscenes/BossGameOver.png"; // ภาพหน้าแพ้บอส
        private const string BadEndingPicturePath = "Assets/Art/UI/Story/Cutscenes/BadEnding.png"; // ภาพฉากจบแย่

        /// <summary>ปุ่มรูปจากชีต UI ขนาด 480 x 140 ยึดกลางล่างของจอ ข้อความตัวหนามีขอบ</summary>
        private static Button PictureButton(string name, Transform parent, Font font, string label, Sprite sprite, Color textColour, Color outlineColour, Vector2 bottomOffset) // สร้างปุ่มรูป
        {
            RectTransform rt = ImageRect(name, parent, sprite, Image.Type.Sliced, new Vector2(0.5f, 0f), bottomOffset, new Vector2(480f, 140f)); // ปุ่มชิดล่างกลาง
            var img = rt.GetComponent<Image>(); // รูปของปุ่ม
            img.raycastTarget = true; // ให้กดได้
            img.pixelsPerUnitMultiplier = 0.57f; // ขอบหนาพอดีกับขนาดปุ่ม
            var button = rt.gameObject.AddComponent<Button>(); // ใส่ Button
            button.targetGraphic = img; // รูปที่เปลี่ยนสีตอนกด
            Text text = ObbyTestSceneBuilder.CreateText("Label", rt, font, label, 64, TextAnchor.MiddleCenter, textColour); // ข้อความบนปุ่ม
            ObbyTestSceneBuilder.Stretch(text.rectTransform); // เต็มปุ่ม
            BoldOutline(text, 3f).effectColor = outlineColour; // ตัวหนา มีขอบ
            return button; // ส่งปุ่มกลับ
        }

        private static RectTransform ImageRect(string name, Transform parent, Sprite sprite, Image.Type type, Vector2 anchor, Vector2 position, Vector2 size, Color? color = null, Vector2? pivot = null) // สร้าง rect พร้อมรูป
        {
            RectTransform rt = ObbyTestSceneBuilder.CreateRect(name, parent); // rect ใหม่
            Anchor(rt, anchor, position, size, pivot); // วางตำแหน่ง
            var img = rt.gameObject.AddComponent<Image>(); // ใส่ Image
            img.sprite = sprite; // รูป
            img.type = type; // แบบการวาด
            img.color = color ?? Color.white; // สี (ค่าเริ่มต้นขาว)
            img.raycastTarget = false; // ไม่รับการคลิก
            return rt; // ส่งกลับ
        }
    }
}

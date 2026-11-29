using System.Collections.Generic; // ใช้ List
using UnityEditor; // API ของ Editor (AssetDatabase, MenuItem)
using UnityEditor.SceneManagement; // สร้างและบันทึกฉาก
using UnityEngine; // API หลักของ Unity
using UnityEngine.EventSystems; // EventSystem สำหรับ UI
using UnityEngine.InputSystem.UI; // โมดูล input ของ UI แบบ Input System
using UnityEngine.UI; // คอมโพเนนต์ UI (Image, Text, Button, Slider)
using WeatherForSale.Freeplay; // หน้าเลือกด่าน
using WeatherForSale.Progress; // ระบบบันทึกความคืบหน้า
using WeatherForSale.Shop; // ข้อมูลร้านและรายการแผนที่
using WeatherForSale.Story; // หน้าแรก คัตซีน และโหมดเกม
using WeatherForSale.Suction; // ค่าตั้งการดูดและป้ายหัวข้อ
using WeatherForSale.UI; // สมุดความสำเร็จ

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor ของเกม
{
    /// <summary>
    /// สร้างฉากหน้าเกมของ story 006/007: Title (ปก, Start, Settings, สมุดความสำเร็จ, Mode Select, Options),
    /// Cutscene (ภาพนิ่ง + บทพูด, Skip, Story Complete) และ LevelSelect (แผนที่ Freeplay รอบช่องลับ "???").
    /// สร้าง GameModeState, FrontEndStrings และ CutsceneData สี่ไฟล์ถ้ายังไม่มี (ข้อความที่แก้แล้วจะถูกเก็บไว้)
    /// และให้ Title อยู่ลำดับแรกใน Build Settings. รูปคัตซีนหาจากชื่อไฟล์ใน Assets/Art/UI/Story/Cutscenes
    /// (เช่น Opening_1.png); สไลด์ที่ไม่มีรูปจะแสดงเป็นสีพื้น.
    /// </summary>
    public static class FrontEndSceneBuilder // คลาสสร้างฉากหน้าเกม
    {
        private const string Sheet = "Assets/Art/UI/Sheet/"; // โฟลเดอร์รูป UI หลัก
        private const string StoryArt = "Assets/Art/UI/Story/"; // โฟลเดอร์รูปของโหมดเรื่องราว
        private const string CutsceneArt = StoryArt + "Cutscenes/"; // โฟลเดอร์รูปคัตซีน
        private const string DataFolder = "Assets/Data/Story"; // โฟลเดอร์ข้อมูลเรื่องราว
        internal const string ModeStatePath = DataFolder + "/GameModeState.asset"; // ไฟล์สถานะโหมดเกม
        private const string StringsPath = DataFolder + "/FrontEndStrings.asset"; // ไฟล์ข้อความหน้าเกม
        private const string TitleScene = "Assets/Scenes/Title.unity"; // ฉากหน้าแรก
        private const string CutsceneScene = "Assets/Scenes/Cutscene.unity"; // ฉากคัตซีน
        private const string LevelSelectScene = "Assets/Scenes/LevelSelect.unity"; // ฉากเลือกด่าน
        private const string ProgressPath = "Assets/Data/ProgressService.asset"; // ไฟล์ความคืบหน้า
        private const string SessionPath = "Assets/Data/Shop/ShopSession.asset"; // ไฟล์รอบการเล่นของร้าน

        private static readonly Color DarkBrown = new Color(0.33f, 0.2f, 0.12f); // สีตัวอักษรน้ำตาลเข้ม
        private static readonly Color Outline = new Color(0.2f, 0.12f, 0.06f, 0.9f); // สีขอบตัวอักษร

        /// <summary>เมนู: สร้างฉาก Title, Cutscene และ Level Select.</summary>
        /// <summary>เปลี่ยนหน้าโหลดของหน้าแรกเป็นแบบแซมวิ่ง โดยไม่สร้างฉาก Title ใหม่ทั้งหมด</summary>
        [MenuItem("Weather For Sale/Update Title Loading (Sam running)")] // เมนูอัปเดตหน้าโหลดหน้าแรก
        public static void UpdateTitleLoading() // อัปเดตหน้าโหลดของหน้าแรก
        {
            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Title.unity"); // เปิดฉาก
            TitleScreen title = Object.FindAnyObjectByType<TitleScreen>(); // สคริปต์หน้าแรก
            Canvas canvas = Object.FindAnyObjectByType<Canvas>(); // Canvas ของหน้าแรก
            if (title == null || canvas == null) { Debug.LogWarning("[FrontEndSceneBuilder] Title has no TitleScreen or Canvas."); return; } // ไม่ครบ
            foreach (string old in new[] { "Loading", "SamLoading" }) { Transform t = canvas.transform.Find(old); if (t != null) Object.DestroyImmediate(t.gameObject); } // ลบหน้าโหลดเดิม
            foreach (GameObject go in scene.GetRootGameObjects()) if (go.name == "LoadingStage") Object.DestroyImmediate(go); // ลบเวทีเดิม
            LoadingScreen screen = ShopSceneBuilder.BuildSamLoading(canvas.transform, LegacyFont(), "Loading..."); // หน้าโหลดแซมวิ่ง
            SetRefs(title, ("loadingScreen", screen)); // ผูกเข้าหน้าแรก
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene); // จดว่าแก้แล้ว
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene); // บันทึก
        }

        [MenuItem("Weather For Sale/Build Front End Scenes (Title, Cutscene, Level Select)")] // เพิ่มเมนูใน Editor
        public static void BuildFromMenu() // เรียกจากเมนู
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; // ถามให้บันทึกฉากเดิม ถ้ายกเลิกก็หยุด
            BuildAll(); // สร้างทุกฉาก
        }

        /// <summary>ทางเข้าแบบ batch / script: สร้างทั้งสามฉาก.</summary>
        public static void BuildFromCommandLine() => BuildAll(); // เรียกจาก command line

        private static void BuildAll() // สร้างทุกฉากหน้าเกม
        {
            ImportArt(); // ตั้งค่ารูปให้เป็น Sprite
            BuildTitle(); // ฉากหน้าแรก
            BuildCutscene(); // ฉากคัตซีน
            BuildLevelSelect(); // ฉากเลือกด่าน
            FixBuildSettings(); // จัดลำดับฉากใน Build Settings
            AssetDatabase.SaveAssets(); // บันทึกไฟล์ทั้งหมด
            Debug.Log("[FrontEndSceneBuilder] Built Title, Cutscene and LevelSelect."); // แจ้งว่าสร้างเสร็จ
        }

        // ------------------------------------------------------------------ assets

        /// <summary>ไฟล์สถานะ Story / Freeplay ที่ใช้ร่วมกัน (สร้างเมื่อยังไม่มี).</summary>
        internal static GameModeState GetOrCreateModeState() => GetOrCreate<GameModeState>(ModeStatePath); // โหลดหรือสร้างสถานะโหมดเกม

        /// <summary>ไฟล์ข้อความหน้าเกม (สร้างเมื่อยังไม่มี).</summary>
        internal static FrontEndStrings GetOrCreateStrings() // โหลดหรือสร้างไฟล์ข้อความ
        {
            FrontEndStrings strings = GetOrCreate<FrontEndStrings>(StringsPath); // โหลดหรือสร้าง
            if (strings.secretLockedHint == "See the True Ending to unlock" || strings.secretLockedHint == "See the Secret Ending to unlock") // ข้อความคำใบ้แบบเก่า
                strings.secretLockedHint = "Get the Secret Ending to unlock"; // อัปเดตเป็นข้อความใหม่
            if (strings.secretUnlockedLabel == "Tempest") strings.secretUnlockedLabel = "Secret Boss"; // อัปเดตชื่อช่องลับแบบเก่า
            EditorUtility.SetDirty(strings); // บอกว่าไฟล์ถูกแก้
            return strings; // ส่งกลับ
        }

        private static T GetOrCreate<T>(string path) where T : ScriptableObject // โหลดหรือสร้าง ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path); // ลองโหลด
            if (asset != null) return asset; // มีแล้วใช้เลย
            ObbyTestSceneBuilder.EnsureFolder("Assets/Data"); // สร้างโฟลเดอร์ Data
            ObbyTestSceneBuilder.EnsureFolder(DataFolder); // สร้างโฟลเดอร์ Story
            asset = ScriptableObject.CreateInstance<T>(); // สร้างใหม่
            AssetDatabase.CreateAsset(asset, path); // บันทึกเป็นไฟล์
            return asset; // ส่งกลับ
        }

        private static void ImportArt() // ตั้งค่ารูปในโฟลเดอร์ Story ให้เป็น Sprite ไม่บีบอัด
        {
            ObbyTestSceneBuilder.EnsureFolder("Assets/Art/UI/Story"); // สร้างโฟลเดอร์ Story
            ObbyTestSceneBuilder.EnsureFolder("Assets/Art/UI/Story/Cutscenes"); // สร้างโฟลเดอร์ Cutscenes
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art/UI/Story" })) // วนทุกรูป
            {
                string path = AssetDatabase.GUIDToAssetPath(guid); // ที่อยู่ไฟล์
                if (AssetImporter.GetAtPath(path) is not TextureImporter importer) continue; // ข้ามถ้าไม่ใช่รูป
                if (importer.textureType == TextureImporterType.Sprite && importer.textureCompression == TextureImporterCompression.Uncompressed) continue; // ตั้งไว้แล้ว ข้าม
                importer.textureType = TextureImporterType.Sprite; // ใช้เป็น Sprite
                importer.spriteImportMode = SpriteImportMode.Single; // Sprite เดี่ยว
                importer.mipmapEnabled = false; // ไม่ใช้ mipmap
                importer.alphaIsTransparency = true; // ใช้ช่องอัลฟาเป็นความโปร่ง
                importer.maxTextureSize = 2048; // ขนาดสูงสุด 2048
                importer.textureCompression = TextureImporterCompression.Uncompressed; // ไม่บีบอัด ภาพคมชัด
                importer.SaveAndReimport(); // นำเข้าใหม่
            }
        }

        private static Sprite S(string sheetName) => AssetDatabase.LoadAssetAtPath<Sprite>(Sheet + sheetName + ".png"); // โหลดรูปจากชีต UI
        private static Sprite Story(string file) => AssetDatabase.LoadAssetAtPath<Sprite>(StoryArt + file); // โหลดรูปโหมดเรื่องราว
        private static Font LegacyFont() => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); // ฟอนต์พื้นฐาน
        private static ProgressService Progress() => AssetDatabase.LoadAssetAtPath<ProgressService>(ProgressPath); // โหลดไฟล์ความคืบหน้า
        private static ShopSession Session() => AssetDatabase.LoadAssetAtPath<ShopSession>(SessionPath); // โหลดไฟล์รอบการเล่น

        // ------------------------------------------------------------------ Title

        private static void BuildTitle() // สร้างฉากหน้าแรก
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // ฉากว่างใหม่
            NewCamera(new Color(0.55f, 0.78f, 0.98f)); // กล้องพื้นหลังฟ้า
            Font font = LegacyFont(); // ฟอนต์
            RectTransform c = NewCanvas("TitleCanvas"); // Canvas หลัก
            FrontEndStrings strings = GetOrCreateStrings(); // ข้อความหน้าเกม
            var shopStrings = AssetDatabase.LoadAssetAtPath<ShopStrings>("Assets/Data/Shop/ShopStrings.asset"); // ข้อความของร้าน

            // ปก (โลโก้อยู่ในรูปแล้ว)
            RectTransform cover = Rect("Cover", c); // rect ปก
            Stretch(cover); // ยืดเต็มจอ
            Img(cover, Story("Cover.jpg"), Color.white, false); // รูปปกเกม

            Button start = SpriteButton("StartButton", c, AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Button_Start.png"), // ปุ่มเริ่มเกม
                new Vector2(0.5f, 0f), new Vector2(0f, 300f), new Vector2(440f, 170f)); // ใต้ลูกแก้วบนปก
            Button titleQuit = SpriteButton("TitleQuitButton", c, AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Button_Quit.png"), // ปุ่มออกเกม
                new Vector2(0.5f, 0f), new Vector2(0f, 128f), new Vector2(380f, 140f)); // เหนือขอบล่างราว 58 px
            Button settings = RoundIconButton("SettingsButton", c, S("IconGear"), new Vector2(0f, 0f), new Vector2(110f, 110f)); // ปุ่มตั้งค่ามุมซ้ายล่าง
            Button achievements = RoundIconButton("AchievementButton", c, S("IconBook"), new Vector2(1f, 0f), new Vector2(-110f, 110f)); // ปุ่มสมุดความสำเร็จมุมขวาล่าง

            // --- Mode Select: การ์ดรูปสองใบ (Story / Stage) ชื่อโหมดบนป้ายแคปซูล
            RectTransform modeRoot = Overlay("ModeSelect", c); // พื้นมืดของหน้าเลือกโหมด
            RectTransform modeCard = Rect("Cards", modeRoot); // กลุ่มการ์ด
            Place(modeCard, new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(1200f, 900f)); // กลางจอ
            Text modeTitle = Header(modeCard, font, new Vector2(0f, 410f)); // ป้ายหัวข้อเหนือการ์ด
            Button story = ModeCardButton("StoryButton", modeCard, Story("ModeCard_Story.png"), font, new Vector2(-290f, -70f), out Text storyLabel); // การ์ดโหมดเรื่องราว
            Button stage = ModeCardButton("StageButton", modeCard, Story("ModeCard_Stage.png"), font, new Vector2(290f, -70f), out Text stageLabel); // การ์ดโหมดเลือกด่าน
            CanvasGroup stageGroup = stage.gameObject.AddComponent<CanvasGroup>(); // ไว้ทำให้การ์ดจางตอนล็อก
            RectTransform stageLock = Rect("Lock", stage.transform); // ไอคอนกุญแจ
            Place(stageLock, new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(150f, 150f)); // ทับเมฆ "?"
            Img(stageLock, S("IconLock"), Color.white, false).preserveAspect = true; // รูปกุญแจ
            Text stageLocked = Txt("LockedText", modeCard, font, "", 34, TextAnchor.MiddleCenter, Color.white); // ข้อความบอกว่าล็อก
            Place(stageLocked.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(290f, -458f), new Vector2(620f, 50f)); // ใต้การ์ด Stage
            AddOutline(stageLocked, Outline); // ขอบตัวอักษร
            Button modeClose = IconButton("CloseButton", modeCard, S("IconClose"), new Vector2(560f, 300f), new Vector2(100f, 100f)); // ปุ่มปิด เหนือมุมขวาบนการ์ด
            modeRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- Options
            RectTransform optionRoot = Overlay("Options", c); // พื้นมืดของหน้าตั้งค่า
            RectTransform optionCard = Card(optionRoot, Vector2.zero, new Vector2(980f, 760f)); // การ์ดตั้งค่า
            Text optionTitle = Txt("Title", optionCard, font, "", 72, TextAnchor.MiddleCenter, DarkBrown); // หัวข้อหน้าตั้งค่า
            optionTitle.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(optionTitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 185f), new Vector2(800f, 100f)); // ด้านบนการ์ด
            Slider all = VolumeRow("All", optionCard, font, 85f, out Text allLabel); // แถบเสียงรวม
            Slider music = VolumeRow("Music", optionCard, font, -20f, out Text musicLabel); // แถบเสียงเพลง
            Slider sfx = VolumeRow("SFX", optionCard, font, -125f, out Text sfxLabel); // แถบเสียงเอฟเฟกต์
            // ปุ่ม Back ซ้าย และ Reset Data ขวา (หน้าแรกมีปุ่ม Quit ของตัวเอง)
            Button back = TextButton("BackButton", optionCard, S("BtnBlueA"), font, new Vector2(-195f, -238f), new Vector2(360f, 110f), Color.white, out Text backLabel); // ปุ่มกลับ
            optionRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            AchievementBookPanel book = BuildBook(c, font, shopStrings); // สมุดความสำเร็จ

            // หน้าโหลดก่อนคัตซีนเปิดเรื่อง: แบบเดียวกับตอนวาปเข้าแมพ (แซมวิ่ง) มีแค่คำว่า Loading
            LoadingScreen storyLoading = ShopSceneBuilder.BuildSamLoading(c, font, "Loading..."); // หน้าโหลด (อยู่บนสุด)

            var title = new GameObject("TitleScreen").AddComponent<TitleScreen>(); // สคริปต์หน้าแรก
            SetRefs(title, // ผูกค่าทั้งหมดของหน้าแรก
                ("state", GetOrCreateModeState()), // สถานะโหมดเกม
                ("session", Session()), // รอบการเล่น
                ("loadingScreen", storyLoading), // หน้าโหลดก่อนคัตซีน
                ("progress", Progress()), // ความคืบหน้า
                ("audioSettings", AssetDatabase.LoadAssetAtPath<ShopAudioSettings>("Assets/Data/Shop/ShopAudioSettings.asset")), // ค่าเสียง
                ("strings", strings), // ข้อความ
                ("startButton", start), ("titleQuitButton", titleQuit), ("settingsButton", settings), ("achievementButton", achievements), ("achievementBook", book), // ปุ่มหน้าแรก
                ("modeRoot", modeRoot.gameObject), ("modeTitle", modeTitle), ("storyButton", story), ("storyLabel", storyLabel), // หน้าเลือกโหมด
                ("stageButton", stage), ("stageLabel", stageLabel), ("stageGroup", stageGroup), ("stageCardImage", stage.targetGraphic), ("stageLockIcon", stageLock.gameObject), ("stageLockedText", stageLocked), ("modeCloseButton", modeClose), // การ์ด Stage
                ("optionRoot", optionRoot.gameObject), ("optionTitle", optionTitle), ("allSlider", all), ("musicSlider", music), ("sfxSlider", sfx), // หน้าตั้งค่า
                ("allLabel", allLabel), ("musicLabel", musicLabel), ("sfxLabel", sfxLabel), // ป้ายแถบเสียง
                ("optionBackButton", back), ("optionBackLabel", backLabel)); // ปุ่มกลับ
            AddResetData(c, optionCard, title, font, strings); // ปุ่ม Reset Data + Popup ยืนยัน
            // ใส่ข้อความไว้เลย ให้ฉากใน Editor อ่านถูก
            storyLabel.text = strings.storyModeLabel; stageLabel.text = strings.stageModeLabel; modeTitle.text = strings.modeTitle; // ข้อความหน้าเลือกโหมด
            stageLocked.text = strings.stageLockedText; optionTitle.text = strings.optionTitle; backLabel.text = strings.backLabel; // ข้อความล็อกและหน้าตั้งค่า

            NewEventSystem(); // ตัวรับ input ของ UI
            Save(scene, TitleScene); // บันทึกฉาก
        }

        /// <summary>ปุ่ม Reset Data ข้าง Back ในหน้า Options และ Popup ยืนยันก่อนล้างเซฟ (ลบของเดิมก่อนสร้างใหม่)</summary>
        private static void AddResetData(RectTransform canvas, RectTransform optionCard, TitleScreen title, Font font, FrontEndStrings strings) // สร้างปุ่มล้างข้อมูล
        {
            foreach (Transform old in new[] { optionCard.Find("ResetButton"), canvas.Find("ResetConfirm") }) if (old != null) Object.DestroyImmediate(old.gameObject); // ลบของเดิม
            Button reset = TextButton("ResetButton", optionCard, S("BtnWoodA"), font, new Vector2(195f, -238f), new Vector2(360f, 110f), Color.white, out Text resetLabel); // ปุ่มล้างข้อมูล ข้าง Back
            resetLabel.text = strings.resetLabel; // ข้อความปุ่ม
            resetLabel.resizeTextForBestFit = true; resetLabel.resizeTextMinSize = 30; resetLabel.resizeTextMaxSize = 46; // ย่อตัวอักษรให้มีที่ว่างในปุ่ม
            resetLabel.rectTransform.offsetMin = new Vector2(36f, 0f); resetLabel.rectTransform.offsetMax = new Vector2(-36f, 0f); // เว้นขอบซ้ายขวาไม่ชนหมุด
            RectTransform confirm = Overlay("ResetConfirm", canvas); // พื้นมืดของ Popup (อยู่บนหน้าตั้งค่า)
            RectTransform card = Card(confirm, Vector2.zero, new Vector2(980f, 760f)); // การ์ด Popup ขนาดเท่าหน้าตั้งค่า (ทับพอดี)
            Text head = Txt("Title", card, font, strings.resetConfirmTitle, 64, TextAnchor.MiddleCenter, DarkBrown); // หัวข้อ
            head.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(head.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 130f), new Vector2(800f, 100f)); // หัวข้อ+ข้อความรวมกันอยู่กลางระหว่างขอบบนกรอบกับปุ่ม
            Text body = Txt("Body", card, font, strings.resetConfirmBody, 38, TextAnchor.MiddleCenter, DarkBrown); // ข้อความเตือน
            Place(body.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(720f, 120f)); // ใต้หัวข้อ เว้นระยะเท่ากันถึงปุ่ม
            Button no = TextButton("NoButton", card, S("BtnBlueA"), font, new Vector2(-195f, -220f), new Vector2(360f, 110f), Color.white, out Text noLabel); // ปุ่มยกเลิก (ซ้าย)
            Button yes = TextButton("YesButton", card, S("BtnWoodA"), font, new Vector2(195f, -220f), new Vector2(360f, 110f), Color.white, out Text yesLabel); // ปุ่มยืนยัน (ขวา)
            noLabel.text = strings.resetNoLabel; yesLabel.text = strings.resetYesLabel; // ข้อความปุ่ม
            confirm.gameObject.SetActive(false); // ซ่อนจนกด Reset Data
            SetRefs(title, ("resetButton", reset), ("resetLabel", resetLabel), ("resetConfirmRoot", confirm.gameObject), ("resetConfirmTitle", head), ("resetConfirmBody", body), // ผูกปุ่มและ Popup
                ("resetYesButton", yes), ("resetYesLabel", yesLabel), ("resetNoButton", no), ("resetNoLabel", noLabel)); // ปุ่มยืนยันและยกเลิก
        }

        /// <summary>ใส่ปุ่ม Reset Data และ Popup ยืนยันให้ฉาก Title ที่มีอยู่แล้ว โดยไม่สร้างฉากใหม่ทั้งหมด</summary>
        [MenuItem("Weather For Sale/Add Reset Data Button to Title")] // เมนูใส่ปุ่มล้างข้อมูล
        public static void AddResetDataToTitle() // ใส่ปุ่มล้างข้อมูลในฉาก Title
        {
            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Title.unity"); // เปิดฉาก
            TitleScreen title = Object.FindAnyObjectByType<TitleScreen>(); // สคริปต์หน้าแรก
            Canvas canvas = Object.FindAnyObjectByType<Canvas>(); // Canvas ของหน้าแรก
            Transform back = null; // ปุ่ม Back ของหน้าตั้งค่า
            foreach (Button b in canvas.GetComponentsInChildren<Button>(true)) if (b.name == "BackButton" && b.transform.parent.parent.name == "Options") back = b.transform; // หา Back ใน Options
            if (title == null || back == null) { Debug.LogWarning("[FrontEndSceneBuilder] Title has no TitleScreen or Options Back button."); return; } // ไม่ครบ
            ((RectTransform)back).anchoredPosition = new Vector2(-195f, -238f); // ย้าย Back ไปซ้าย ยกพ้นขอบล่าง
            ((RectTransform)back).sizeDelta = new Vector2(360f, 110f); // ขนาดเท่าปุ่ม Reset Data
            AddResetData((RectTransform)canvas.transform, (RectTransform)back.parent, title, LegacyFont(), AssetDatabase.LoadAssetAtPath<FrontEndStrings>("Assets/Data/Story/FrontEndStrings.asset")); // สร้างปุ่มและ Popup
            Transform loading = canvas.transform.Find("SamLoading"); if (loading != null) loading.SetAsLastSibling(); // หน้าโหลดอยู่บนสุดเสมอ
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene); // จดว่าแก้แล้ว
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene); // บันทึก
        }

        private static AchievementBookPanel BuildBook(RectTransform c, Font font, ShopStrings strings) // สร้างสมุดความสำเร็จ
        {
            RectTransform host = Rect("AchievementBook", c); // ตัวแม่ของสมุด
            Stretch(host); // ยืดเต็มจอ
            var panel = host.gameObject.AddComponent<AchievementBookPanel>(); // สคริปต์สมุด
            RectTransform root = Overlay("BookRoot", host); // พื้นมืด
            RectTransform book = Rect("Book", root); // รูปสมุดเปิด
            Place(book, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1400f, 753f)); // กลางจอ
            Img(book, S("BookOpen"), Color.white, true).preserveAspect = true; // รูปสมุด
            Text title = Txt("Title", book, font, strings != null ? strings.achievementsTitle : "Achievements", 64, TextAnchor.MiddleCenter, DarkBrown); // หัวข้อหน้าซ้าย
            title.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-290f, 190f), new Vector2(480f, 100f)); // บนหน้าซ้าย
            RectTransform trophy = Rect("Trophy", book); // ถ้วยรางวัล
            Place(trophy, new Vector2(0.5f, 0.5f), new Vector2(-290f, -50f), new Vector2(220f, 220f)); // กลางหน้าซ้าย
            Img(trophy, S("IconTrophy"), Color.white, false).preserveAspect = true; // รูปถ้วย
            var labels = new Object[4]; // ข้อความความสำเร็จสี่ข้อ
            var locks = new Object[4]; // กุญแจสี่อัน
            AchievementId[] ids = { AchievementId.Die10Times, AchievementId.Earn12Stars, AchievementId.NormalEnding, AchievementId.TrueEnding }; // ลำดับความสำเร็จ
            for (int i = 0; i < 4; i++) // สร้างแต่ละแถว
            {
                float y = 200f - i * 105f; // ความสูงของแถว
                RectTransform lockRt = Rect("Lock_" + i, book); // ไอคอนกุญแจ
                Place(lockRt, new Vector2(0.5f, 0.5f), new Vector2(110f, y), new Vector2(72f, 72f)); // ซ้ายของหน้าขวา
                Img(lockRt, S("IconLock"), Color.white, false).preserveAspect = true; // รูปกุญแจ
                Text row = Txt("Row_" + i, book, font, strings != null ? strings.AchievementLabel(ids[i]) : ids[i].ToString(), 44, TextAnchor.MiddleLeft, // ชื่อความสำเร็จ
                    new Color(DarkBrown.r, DarkBrown.g, DarkBrown.b, 0.55f)); // สีน้ำตาลจาง (ยังไม่ปลดล็อก)
                Place(row.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(350f, y), new Vector2(380f, 80f)); // ข้างกุญแจ
                labels[i] = row; // เก็บข้อความ
                locks[i] = lockRt.gameObject; // เก็บกุญแจ
            }
            Button close = IconButton("CloseButton", book, S("IconClose"), new Vector2(650f, 330f), new Vector2(100f, 100f)); // ปุ่มปิดมุมขวาบน
            SetRefs(panel, ("strings", strings), ("root", root.gameObject), ("titleText", title), ("closeButton", close)); // ผูกค่าสมุด
            SetArray(panel, "rowLabels", labels); // ผูกข้อความทุกแถว
            SetArray(panel, "rowLocks", locks); // ผูกกุญแจทุกแถว
            root.gameObject.SetActive(false); // ซ่อนไว้ก่อน
            return panel; // ส่งกลับ
        }

        // ------------------------------------------------------------------ Cutscene

        private static void BuildCutscene() // สร้างฉากคัตซีน
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // ฉากว่างใหม่
            NewCamera(Color.black); // กล้องพื้นหลังดำ
            Font font = LegacyFont(); // ฟอนต์
            RectTransform c = NewCanvas("CutsceneCanvas"); // Canvas หลัก
            FrontEndStrings strings = GetOrCreateStrings(); // ข้อความหน้าเกม

            RectTransform bgHost = Rect("Picture", c); // ภาพพื้นหลังคัตซีน
            Stretch(bgHost); // ยืดเต็มจอ
            bgHost.offsetMin = new Vector2(-30f, -30f); // เกินขอบนิดหน่อย ตอนจอสั่นจะไม่เห็นขอบ
            bgHost.offsetMax = new Vector2(30f, 30f); // เกินขอบอีกด้าน
            Image bg = Img(bgHost, null, Color.black, false); // รูปพื้นหลัง

            RectTransform left = Rect("PortraitLeft", c); // ภาพตัวละครด้านซ้าย
            Place(left, new Vector2(0f, 0f), new Vector2(360f, 600f), new Vector2(600f, 600f)); // ครึ่งตัว ส่วนจางอยู่หลังกล่องข้อความ
            Image leftImg = Img(left, null, Color.white, false); // รูปตัวละครซ้าย
            leftImg.raycastTarget = false; // ไม่รับการคลิก
            RectTransform right = Rect("PortraitRight", c); // ภาพตัวละครด้านขวา
            Place(right, new Vector2(1f, 0f), new Vector2(-360f, 600f), new Vector2(600f, 600f)); // มุมขวาล่าง
            Image rightImg = Img(right, null, Color.white, false); // รูปตัวละครขวา
            rightImg.raycastTarget = false; // ไม่รับการคลิก

            RectTransform box = Rect("TextBox", c); // กล่องข้อความ
            Place(box, new Vector2(0.5f, 0f), new Vector2(0f, 170f), new Vector2(1620f, 290f)); // ด้านล่างจอ
            Img(box, S("DialogFrame"), Color.white, true).raycastTarget = false; // กรอบกล่องข้อความ
            Text speaker = Txt("Speaker", box, font, "", 44, TextAnchor.UpperLeft, DarkBrown); // ชื่อคนพูด
            speaker.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(speaker.rectTransform, new Vector2(0f, 1f), new Vector2(360f, -78f), new Vector2(600f, 56f)); // ในกรอบ
            Text body = Txt("Body", box, font, "", 42, TextAnchor.UpperLeft, DarkBrown); // บทพูด
            Stretch(body.rectTransform); // ยืดเต็มกล่อง
            body.rectTransform.offsetMin = new Vector2(64f, 50f); // เว้นขอบซ้ายล่าง
            body.rectTransform.offsetMax = new Vector2(-64f, -112f); // เว้นขอบขวาบน
            Text hint = Txt("ContinueHint", box, font, "", 30, TextAnchor.LowerRight, new Color(DarkBrown.r, DarkBrown.g, DarkBrown.b, 0.6f)); // คำใบ้ให้กดต่อ
            Stretch(hint.rectTransform); // ยืดเต็มกล่อง
            hint.rectTransform.offsetMin = new Vector2(70f, 40f); // เว้นขอบซ้ายล่าง
            hint.rectTransform.offsetMax = new Vector2(-70f, -40f); // เว้นขอบขวาบน

            Text big = Txt("BigText", c, font, "", 66, TextAnchor.MiddleCenter, Color.white); // ข้อความใหญ่กลางจอ
            Stretch(big.rectTransform); // ยืดเต็มจอ
            big.rectTransform.offsetMin = new Vector2(160f, 0f); // เว้นขอบซ้าย
            big.rectTransform.offsetMax = new Vector2(-160f, 0f); // เว้นขอบขวา
            big.lineSpacing = 1.3f; // ระยะห่างบรรทัด
            big.fontStyle = FontStyle.Bold; // ตัวหนา
            big.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            RectTransform flashRt = Rect("Flash", c); // แฟลชฟ้าผ่า
            Stretch(flashRt); // ยืดเต็มจอ
            Image flash = Img(flashRt, null, new Color(1f, 1f, 1f, 0f), false); // สีขาวใส
            flash.raycastTarget = false; // ไม่รับการคลิก

            // Skip: ตัวอักษรขาวขอบดำ ไม่มีรูปปุ่ม
            Text skipLabel = Txt("SkipButton", c, font, "Skip", 52, TextAnchor.MiddleRight, Color.white); // ข้อความ Skip
            skipLabel.fontStyle = FontStyle.Bold; // ตัวหนา
            skipLabel.raycastTarget = true; // ให้กดได้
            Place(skipLabel.rectTransform, new Vector2(1f, 1f), new Vector2(-150f, -70f), new Vector2(220f, 80f)); // มุมขวาบน
            AddOutline(skipLabel, Color.black).effectDistance = new Vector2(3f, -3f); // ขอบดำหนา
            var skip = skipLabel.gameObject.AddComponent<Button>(); // ทำให้เป็นปุ่ม
            skip.targetGraphic = skipLabel; // ตัวอักษรเปลี่ยนสีตอนกด

            // Story Complete (หลังฉากจบจริง)
            RectTransform completeRoot = Overlay("StoryComplete", c); // พื้นมืดหน้าสรุป
            RectTransform card = Card(completeRoot, Vector2.zero, new Vector2(900f, 700f)); // การ์ดสรุป
            Text completeTitle = Header(card, font, new Vector2(0f, 330f)); // ป้ายหัวข้อ
            Text starsValue = ResultRow(card, font, S("IconStar"), strings.starsLabel, 120f); // แถวจำนวนดาว
            Text secretValue = ResultRow(card, font, Story("StarSecret.png"), strings.secretStarsLabel, 10f); // แถวดาวลับ
            Text timeValue = ResultRow(card, font, S("IconStopwatch"), strings.timeLabel, -100f); // แถวเวลา
            Button menu = TextButton("MenuButton", card, S("BtnBlueA"), font, new Vector2(0f, -245f), new Vector2(380f, 116f), Color.white, out Text menuLabel); // ปุ่มกลับเมนู
            completeRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            var player = new GameObject("CutscenePlayer").AddComponent<CutscenePlayer>(); // สคริปต์เล่นคัตซีน
            SetRefs(player, // ผูกค่าทั้งหมดของคัตซีน
                ("state", GetOrCreateModeState()), // สถานะโหมดเกม
                ("progress", Progress()), // ความคืบหน้า
                ("strings", strings), // ข้อความ
                ("background", bg), ("backgroundRect", bgHost), ("portraitLeft", leftImg), ("portraitRight", rightImg), // ภาพพื้นหลังและตัวละคร
                ("textBox", box.gameObject), ("speakerText", speaker), ("bodyText", body), ("bigText", big), ("continueHint", hint), // กล่องข้อความ
                ("flash", flash), ("skipButton", skip), ("skipLabel", skipLabel), // แฟลชและปุ่มข้าม
                ("completeRoot", completeRoot.gameObject), ("completeTitle", completeTitle), ("starsText", starsValue), ("secretStarsText", secretValue), ("timeText", timeValue), // หน้าสรุป
                ("menuButton", menu), ("menuLabel", menuLabel)); // ปุ่มเมนู
            SetArray(player, "cutscenes", BuildCutsceneAssets()); // ผูกคัตซีนทั้งสี่

            NewEventSystem(); // ตัวรับ input ของ UI
            Save(scene, CutsceneScene); // บันทึกฉาก
        }

        private static Text ResultRow(RectTransform card, Font font, Sprite icon, string label, float y) // สร้างแถวสรุป (ไอคอน ชื่อ ค่า)
        {
            RectTransform iconRt = Rect("Icon_" + label, card); // ไอคอน
            Place(iconRt, new Vector2(0.5f, 0.5f), new Vector2(-280f, y), new Vector2(96f, 96f)); // ซ้ายสุด
            Img(iconRt, icon, Color.white, false).preserveAspect = true; // รูปไอคอน
            Text name = Txt("Label_" + label, card, font, label, 52, TextAnchor.MiddleLeft, DarkBrown); // ชื่อแถว
            name.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(name.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-50f, y), new Vector2(340f, 90f)); // ข้างไอคอน
            Text value = Txt("Value_" + label, card, font, "", 56, TextAnchor.MiddleRight, DarkBrown); // ค่าของแถว
            value.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(value.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(195f, y), new Vector2(260f, 90f)); // ขอบขวาห่างกรอบ 75 px
            return value; // ส่งกลับช่องค่า
        }

        // สีพื้นของสไลด์คัตซีน (ข้อความเป็นภาษาอังกฤษ ภาษาของเกม). รูป: Assets/Art/UI/Story/Cutscenes/<Id>_<n>.png
        private static readonly Color Dawn = new Color(1f, 0.85f, 0.65f), Day = new Color(0.62f, 0.82f, 0.98f), // รุ่งเช้า กลางวัน
            Shop = new Color(0.86f, 0.66f, 0.42f), Dusk = new Color(0.95f, 0.62f, 0.45f), Storm = new Color(0.25f, 0.18f, 0.35f), // ในร้าน เย็น พายุ
            Grey = new Color(0.6f, 0.64f, 0.7f), Clear = new Color(0.55f, 0.85f, 1f); // ฟ้าหม่น ฟ้าใส

        private static Object[] BuildCutsceneAssets() // สร้างไฟล์คัตซีนทั้งสี่
        {
            // ตัวละครที่พูดแสดงครึ่งตัว
            Sprite sam = Story("Portrait_Sam_Half.png"), john = Story("Portrait_UncleJohn_Half.png"), tempest = Story("Portrait_Tempest.png"); // รูปตัวละคร
            var list = new List<Object> // รายการคัตซีน
            {
                Cutscene(CutsceneId.Opening, false, EndingKind.Normal, CutsceneNext.Shop, new[] // ฉากเปิดเรื่อง แล้วไปร้าน
                {
                    Slide(Dawn, null, false, "", "Sunrise spills over the rooftops. Sam bolts awake. Today feels different, as if the sky itself is holding its breath."), // สไลด์ 1
                    Slide(Dawn, sam, false, "Sam", "Red jacket? Check. Lucky goggles? Check. Whatever today throws at me, I'm ready for it!"), // สไลด์ 2
                    Slide(Day, null, false, "", "Down the cobbled street to Uncle John's Weather for Sale, the only shop in town that sells sunshine by the bottle."), // สไลด์ 3
                    Slide(Shop, sam, false, "Sam", "Uncle John? ...Hello? The lamps are lit, the bell rang... but nobody's here."), // สไลด์ 4
                    Slide(Shop, john, true, "A note on the counter", "Sam, I'm away for the day. The shop is yours. Every customer will tell you the weather they need: find it, bottle it, bring it home. I'm counting on you! - Uncle John"), // สไลด์ 5 จดหมายของลุงจอห์น
                    Slide(Shop, sam, false, "Sam", "The whole shop... on my own? Okay. Deep breath. Today, I'm the keeper of the weather!"), // สไลด์ 6
                }),
                // หลังบทพูดของลุงจอห์นในร้าน
                Cutscene(CutsceneId.NormalEnding, true, EndingKind.Normal, CutsceneNext.Title, new[] // ฉากจบปกติ แล้วกลับหน้าแรก
                {
                    Slide(Dusk, john, true, "Uncle John", "Not one customer left empty-handed. Sam... you were born for this. Will you open up with me again tomorrow?"), // สไลด์ 1
                    Slide(Dusk, sam, false, "Sam", "Every single day, Uncle John! Rain, snow, sun or wind - just say the word!"), // สไลด์ 2
                    Slide(Grey, null, false, "", "But high above the rooftops, the sky stays a dull, heavy grey... as if something out there is still waiting."), // สไลด์ 3
                    BigSlide("Normal Ending"), // ข้อความใหญ่ฉากจบปกติ
                    BigSlide("There's something you missed...\n\nCollect all 4 Shards"), // คำใบ้ให้เก็บเศษคริสตัล
                }),
                // หลังบทพูดของลุงจอห์นในร้าน เมื่อมีเศษครบสี่ชิ้น
                Cutscene(CutsceneId.TrueIntro, false, EndingKind.True, CutsceneNext.Boss, new[] // ก่อนสู้บอส แล้วไปฉากบอส
                {
                    Slide(Storm, null, false, "", "CRACK! Thunder splits the sky in two. In a single heartbeat, the whole town is swallowed by darkness.", flash: true, shake: true), // สไลด์ 1 ฟ้าผ่า
                    Slide(Storm, tempest, true, "Tempest", "WHO dares bottle MY weather?! Every drop of rain, every gust of wind - it all belongs to ME!", flash: true, shake: true), // สไลด์ 2 Tempest ปรากฏ
                    Slide(Storm, null, false, "", "Rain, snow, scorching heat and howling wind tear through the streets. People run for cover as the storm goes wild.", shake: true), // สไลด์ 3
                    Slide(Storm, null, false, "", "Then Sam's bag begins to glow. The four Shards rise into the sky... and fuse into a shining purple bottle!"), // สไลด์ 4
                    Slide(Storm, john, true, "Uncle John", "Sam! That bottle is the only thing strong enough to hold a storm like this. Catch him!"), // สไลด์ 5
                    Slide(Storm, sam, false, "Sam", "Hey, storm! You want your weather back? Come and get it - because I'm bottling YOU!", shake: true), // สไลด์ 6
                }),
                // หลัง "Boss Sealed"
                Cutscene(CutsceneId.TrueEnding, true, EndingKind.True, CutsceneNext.CompleteScreen, new[] // ฉากจบจริง แล้วไปหน้าสรุป
                {
                    Slide(Storm, null, false, "", "With one last roar, Tempest spirals into the bottle. The glass flashes every colour of the rainbow - and the cork slams shut. POP!"), // สไลด์ 1
                    Slide(Storm, tempest, true, "Tempest", "Hmph... Fine. You win, little shopkeeper. I'll stay in here... for now."), // สไลด์ 2
                    Slide(Clear, null, false, "", "The clouds tear open. Sunlight pours over the town, and a rainbow stretches from one end of the sky to the other."), // สไลด์ 3
                    Slide(Clear, john, true, "Uncle John", "Sam... you didn't just run the shop. You saved the whole town. I've never been prouder of you."), // สไลด์ 4
                    Slide(Clear, sam, false, "Sam", "Then let's make it official - Weather for Sale is OPEN for business!"), // สไลด์ 5
                    BigSlide("Secret Ending"), // ข้อความใหญ่ฉากจบลับ
                }),
            };
            return list.ToArray(); // ส่งกลับเป็นอาร์เรย์
        }

        /// <summary>สไลด์ (นับจาก 1) ที่รูป CGI ไม่มีคนพูดอยู่: Opening 5 เป็นภาพจดหมายของลุงจอห์น.</summary>
        private static readonly (CutsceneId, int)[] SpeakerNotInPicture = { (CutsceneId.Opening, 5) }; // รายการสไลด์ที่ต้องโชว์ภาพตัวละครทับ

        private static CutsceneSlide Slide(Color colour, Sprite portrait, bool right, string speaker, string text, bool flash = false, bool shake = false) // สร้างสไลด์ปกติ
            => new CutsceneSlide { backgroundColor = colour, portrait = portrait, portraitRight = right, speaker = speaker, text = text, flash = flash, shake = shake }; // ค่าของสไลด์

        private static CutsceneSlide BigSlide(string text) // สร้างสไลด์ข้อความใหญ่พื้นดำ
            => new CutsceneSlide { backgroundColor = Color.black, text = text, bigCentredText = true }; // ค่าของสไลด์

        private static CutsceneData Cutscene(CutsceneId id, bool recordsEnding, EndingKind ending, CutsceneNext next, CutsceneSlide[] slides) // โหลดหรือสร้างไฟล์คัตซีน
        {
            CutsceneData data = GetOrCreate<CutsceneData>(DataFolder + "/Cutscene_" + id + ".asset"); // โหลดหรือสร้างไฟล์
            if (data.slides == null || data.slides.Length == 0) // ใหม่หรือว่าง: ใส่ค่าเริ่มต้น
            {
                data.id = id; // รหัสคัตซีน
                data.slides = slides; // สไลด์ทั้งหมด
                data.recordsEnding = recordsEnding; // บันทึกว่าได้ฉากจบไหม
                data.ending = ending; // ชนิดฉากจบ
                data.next = next; // ไปไหนต่อ
            }
            // รูปหาจากชื่อไฟล์; ไฟล์ที่แก้แล้วเก็บข้อความเดิม ตัวละครแสดงครึ่งตัว
            for (int i = 0; i < data.slides.Length; i++) // วนทุกสไลด์
            {
                Sprite portrait = data.slides[i].portrait; // รูปตัวละครปัจจุบัน
                if (portrait != null && (portrait.name == "Portrait_Sam" || portrait.name == "Portrait_UncleJohn")) // ถ้าเป็นรูปเต็มตัวแบบเก่า
                    data.slides[i].portrait = Story(portrait.name + "_Half.png"); // เปลี่ยนเป็นรูปครึ่งตัว
                Sprite picture = AssetDatabase.LoadAssetAtPath<Sprite>(CutsceneArt + id + "_" + (i + 1) + ".png"); // หารูปพื้นหลังของสไลด์
                if (picture != null) data.slides[i].background = picture; // มีรูปก็ใส่
            }
            // สไลด์ CGI ที่ไม่มีคนพูดในรูป ให้แสดงรูปครึ่งตัวทับ
            foreach ((CutsceneId slideOf, int slideNumber) in SpeakerNotInPicture) // วนรายการ
                if (slideOf == id && slideNumber <= data.slides.Length && data.slides[slideNumber - 1].portrait != null) // ตรงคัตซีนนี้และมีรูปตัวละคร
                    data.slides[slideNumber - 1].portraitOverPicture = true; // แสดงตัวละครทับภาพ
            EditorUtility.SetDirty(data); // บอกว่าไฟล์ถูกแก้
            AssetDatabase.SaveAssetIfDirty(data); // บันทึกทันที กันโดนโหลดใหม่เป็นค่าว่าง
            return data; // ส่งกลับ
        }

        // ------------------------------------------------------------------ Level Select

        private static void BuildLevelSelect() // สร้างฉากเลือกด่าน
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // ฉากว่างใหม่
            NewCamera(new Color(0.55f, 0.78f, 0.98f)); // กล้องพื้นหลังฟ้า
            Font font = LegacyFont(); // ฟอนต์
            RectTransform c = NewCanvas("LevelSelectCanvas"); // Canvas หลัก
            FrontEndStrings strings = GetOrCreateStrings(); // ข้อความหน้าเกม
            var catalog = AssetDatabase.LoadAssetAtPath<MapCatalog>("Assets/Data/Shop/MapCatalog.asset"); // รายการแผนที่

            RectTransform bgRt = Rect("Background", c); // พื้นหลัง
            Stretch(bgRt); // ยืดเต็มจอ
            Sprite tableArt = Story("LevelSelectBG.png"); // รูปโต๊ะแผนที่ (การ์ดแผนที่วางบนกระดาษ)
            Img(bgRt, tableArt != null ? tableArt : Story("Cover.jpg"), tableArt != null ? Color.white : new Color(0.55f, 0.55f, 0.6f), false); // ไม่มีรูปใช้ปกสีหม่นแทน

            RectTransform board = Rect("Board", c); // ตัวแม่ไว้จัดวางเท่านั้น
            Place(board, new Vector2(0.5f, 0.5f), new Vector2(0f, -30f), new Vector2(1640f, 920f)); // ต่ำกว่ากลางจอ 30
            Text title = Header(board, font, new Vector2(0f, 440f)); // ป้ายหัวข้อ ขอบบนห่างจอ 15 px

            // แผนที่สี่ใบวาดอยู่บนกระดาษ (LevelSelectBG.png 1920x1080): ปุ่มเป็นพื้นที่ใสทับแผนที่ ดาวด้านบน ชื่อบนแคปซูลด้านล่าง
            // หน่วย canvas จากกลาง (board ต่ำลง 30); ลำดับ: rainforest, valley, desert, glacier
            Rect[] painted = // ตำแหน่งแผนที่บนภาพ
            {
                new Rect(-326f, 220f, 610f, 320f), // ซ้ายบน: ป่าฝนและน้ำตก
                new Rect(300f, 236f, 580f, 310f), // ขวาบน: หุบเขาแดงในลม (valley)
                new Rect(-330f, -84f, 620f, 330f), // ซ้ายล่าง: ซุ้มหินทะเลทราย (สูงเท่าธารน้ำแข็ง ชื่อและดาวจะตรงกัน)
                new Rect(354f, -84f, 690f, 330f), // ขวาล่าง: ธารน้ำแข็ง
            };
            int count = catalog != null ? Mathf.Min(4, catalog.Count) : 0; // จำนวนแผนที่ (สูงสุด 4)
            var buttons = new Object[count]; // ปุ่มแผนที่
            var names = new Object[count]; // ชื่อแผนที่
            var stars = new Object[count * 3]; // ดาวแผนที่ละ 3 ดวง
            for (int i = 0; i < count; i++) // สร้างแต่ละแผนที่
            {
                MapEntry map = catalog.maps[i]; // ข้อมูลแผนที่
                RectTransform cardRt = Rect("Map_" + map.id, board); // พื้นที่ปุ่ม
                Place(cardRt, new Vector2(0.5f, 0.5f), painted[i].position, painted[i].size); // ทับแผนที่ที่วาดไว้
                Image hit = Img(cardRt, null, new Color(1f, 1f, 1f, 0f), false); // ใส: ภาพวาดคือรูปแผนที่
                var button = cardRt.gameObject.AddComponent<Button>(); // ทำให้เป็นปุ่ม
                button.targetGraphic = hit; // รูปของปุ่ม
                button.transition = Selectable.Transition.None; // ไม่เปลี่ยนสีตอนกด
                RectTransform labelRt = Rect("Label", cardRt); // ป้ายชื่อ
                Place(labelRt, new Vector2(0.5f, 0f), new Vector2(0f, 48f), new Vector2(320f, 80f)); // ยกขึ้นจากขอบล่างแผนที่
                Img(labelRt, S("CapsuleWood"), Color.white, false).raycastTarget = false; // แคปซูลไม้
                Text name = Txt("Name", labelRt, font, map.displayName, 40, TextAnchor.MiddleCenter, DarkBrown); // ชื่อแผนที่
                Stretch(name.rectTransform); // ยืดเต็มแคปซูล
                name.rectTransform.offsetMin = new Vector2(40f, 8f); // อยู่ในแคปซูล ไม่ทับหมุด
                name.rectTransform.offsetMax = new Vector2(-40f, -8f); // เว้นขอบอีกด้าน
                name.resizeTextForBestFit = true; // ย่อให้พอดี
                name.resizeTextMinSize = 24; // ขนาดเล็กสุด
                name.resizeTextMaxSize = 40; // ขนาดใหญ่สุด
                name.fontStyle = FontStyle.Bold; // ตัวหนา
                for (int s = 0; s < 3; s++) // ดาวสามดวง
                {
                    RectTransform star = Rect("Star_" + s, cardRt); // rect ดาว
                    Place(star, new Vector2(0.5f, 1f), new Vector2(-80f + s * 80f, -110f), new Vector2(76f, 76f)); // ต่ำจากขอบบน ไม่ทับป้ายหัวข้อ
                    Image starImg = Img(star, S("StarSmallEmpty"), Color.white, false); // รูปดาวว่าง
                    starImg.preserveAspect = true; // รักษาสัดส่วน
                    starImg.raycastTarget = false; // ไม่รับการคลิก
                    stars[i * 3 + s] = starImg; // เก็บดาว
                }
                buttons[i] = button; // เก็บปุ่ม
                names[i] = name; // เก็บชื่อ
            }

            // ช่องลับบนเข็มทิศกลางภาพ: ปุ่มกลม มี Tempest อยู่ข้างใน; คำใบ้อยู่ใต้แผนที่
            RectTransform secret = Rect("Secret", board); // ช่องลับ
            Place(secret, new Vector2(0.5f, 0.5f), new Vector2(0f, 90f), new Vector2(220f, 220f)); // กลางกระดาน
            Sprite secretFrame = Story("SecretSlotFrame.png"); // กรอบช่องลับ
            Image secretBg = Img(secret, secretFrame != null ? secretFrame : S("RoundWood"), Color.white, false); // ไม่มีกรอบใช้ปุ่มไม้กลมแทน
            secretBg.preserveAspect = true; // รักษาสัดส่วน
            var secretButton = secret.gameObject.AddComponent<Button>(); // ทำให้เป็นปุ่ม
            secretButton.targetGraphic = secretBg; // รูปของปุ่ม
            // Tempest สีเต็มในวงกรอบ (ไม่มีกุญแจ: "???" และคำใบ้บอกว่าล็อก)
            RectTransform tempestRt = Rect("Tempest", secret); // rect รูป Tempest
            Place(tempestRt, new Vector2(0.5f, 0.5f), new Vector2(0f, 8f), new Vector2(140f, 124f)); // ในวงกรอบ
            Image tempestImg = Img(tempestRt, Story("Portrait_Tempest.png"), Color.white, false); // รูป Tempest
            tempestImg.preserveAspect = true; // รักษาสัดส่วน
            tempestImg.raycastTarget = false; // ไม่รับการคลิก
            Text secretHint = Txt("Hint", board, font, strings.secretLockedHint, 28, TextAnchor.UpperCenter, Color.white); // คำใบ้ตอนกดช่องที่ล็อก
            Place(secretHint.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -318f), new Vector2(520f, 44f)); // ใต้แผนที่
            AddOutline(secretHint, Outline); // ขอบตัวอักษร
            secretHint.gameObject.SetActive(false); // โชว์ครู่เดียวตอนกดช่องที่ล็อก

            Button back = RoundIconButton("BackButton", c, S("IconBack"), new Vector2(0f, 1f), new Vector2(100f, -100f)); // ปุ่มกลับมุมซ้ายบน

            // รายละเอียดแผนที่
            RectTransform detail = Overlay("Details", c); // พื้นมืดหน้ารายละเอียด
            RectTransform dCard = Card(detail, Vector2.zero, new Vector2(900f, 760f)); // การ์ดรายละเอียด
            Text dName = Header(dCard, font, new Vector2(0f, 360f)); // ป้ายชื่อแผนที่
            var dStars = new Object[3]; // ดาวใหญ่สามดวง
            for (int s = 0; s < 3; s++) // สร้างดาวแต่ละดวง
            {
                RectTransform star = Rect("Star_" + s, dCard); // rect ดาว
                Place(star, new Vector2(0.5f, 0.5f), new Vector2(-150f + s * 150f, s == 1 ? 175f : 158f), new Vector2(120f, 120f)); // ดวงกลางสูงกว่า ไม่ทับป้าย
                Image img = Img(star, S("StarBigEmpty"), Color.white, false); // รูปดาวว่าง
                img.preserveAspect = true; // รักษาสัดส่วน
                dStars[s] = img; // เก็บดาว
            }
            var lines = new Object[3]; // ข้อความเงื่อนไขดาว
            for (int s = 0; s < 3; s++) // สร้างแต่ละบรรทัด
            {
                Text line = Txt("StarLine_" + s, dCard, font, "", 40, TextAnchor.MiddleCenter, DarkBrown); // บรรทัดเงื่อนไข
                Place(line.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 48f - s * 56f), new Vector2(700f, 54f)); // เรียงลงมา
                lines[s] = line; // เก็บบรรทัด
            }
            RectTransform shardIcon = Rect("ShardIcon", dCard); // ไอคอนเศษคริสตัล
            Place(shardIcon, new Vector2(0.5f, 0.5f), new Vector2(-120f, -140f), new Vector2(76f, 76f)); // ใต้ข้อความ
            Image shardImg = Img(shardIcon, S("IconShardEmpty"), Color.white, false); // รูปเศษว่าง
            shardImg.preserveAspect = true; // รักษาสัดส่วน
            Text shardText = Txt("ShardText", dCard, font, "", 46, TextAnchor.MiddleLeft, DarkBrown); // ข้อความเศษคริสตัล
            shardText.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(shardText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(90f, -140f), new Vector2(320f, 70f)); // ข้างไอคอน
            Button dStart = TextButton("StartButton", dCard, S("BtnBlueA"), font, new Vector2(0f, -268f), new Vector2(400f, 116f), Color.white, out Text dStartLabel); // ปุ่มเริ่มด่าน
            Button dClose = IconButton("CloseButton", dCard, S("IconClose"), new Vector2(455f, 300f), new Vector2(96f, 96f)); // ปุ่มปิด ข้างป้ายชื่อ
            detail.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            var select = new GameObject("LevelSelect").AddComponent<LevelSelect>(); // สคริปต์หน้าเลือกด่าน
            SetRefs(select, // ผูกค่าทั้งหมดของหน้าเลือกด่าน
                ("state", GetOrCreateModeState()), // สถานะโหมดเกม
                ("session", Session()), // รอบการเล่น
                ("progress", Progress()), // ความคืบหน้า
                ("catalog", catalog), ("suctionConfig", AssetDatabase.LoadAssetAtPath<SuctionConfig>("Assets/Data/Suction/SuctionConfig.asset")), // รายการแผนที่และค่าดูด
                ("strings", strings), // ข้อความ
                ("starFull", S("StarSmall")), ("starEmpty", S("StarSmallEmpty")), ("shardFull", S("IconShard")), ("shardEmpty", S("IconShardEmpty")), // รูปดาวและเศษ
                ("title", title), ("secretButton", secretButton), ("secretLabel", null), ("secretLock", null), // ช่องลับ (ไม่มีชื่อและกุญแจ)
                ("secretPicture", tempestImg), ("secretHint", secretHint), // รูปและคำใบ้ช่องลับ
                ("bossConfig", AssetDatabase.LoadAssetAtPath<WeatherForSale.Boss.BossConfig>("Assets/Data/Boss/BossConfig.asset")), // ค่าตั้งบอส
                ("secretStarFull", Story("StarSecret.png")), ("secretStarEmpty", Story("StarSecretEmpty.png")), ("backButton", back), // ดาวลับและปุ่มกลับ
                ("detailRoot", detail.gameObject), ("detailName", dName), ("detailShardIcon", shardImg), ("detailShardText", shardText), // หน้ารายละเอียด
                ("detailStart", dStart), ("detailStartLabel", dStartLabel), ("detailClose", dClose)); // ปุ่มในหน้ารายละเอียด
            SetArray(select, "mapButtons", buttons); // ผูกปุ่มแผนที่
            SetArray(select, "mapPictures", new Object[0]); // แผนที่วาดอยู่บนพื้นหลังแล้ว
            SetArray(select, "mapNames", names); // ผูกชื่อแผนที่
            SetArray(select, "mapStars", stars); // ผูกดาวแผนที่
            SetArray(select, "detailStars", dStars); // ผูกดาวหน้ารายละเอียด
            SetArray(select, "detailStarLines", lines); // ผูกบรรทัดเงื่อนไข
            title.text = strings.levelSelectTitle; // ข้อความหัวข้อ
            dStartLabel.text = strings.startLabel; // ข้อความปุ่มเริ่ม

            NewEventSystem(); // ตัวรับ input ของ UI
            Save(scene, LevelSelectScene); // บันทึกฉาก
        }

        // ------------------------------------------------------------------ build settings

        private static void FixBuildSettings() // จัดลำดับฉากใน Build Settings
        {
            var scenes = new List<EditorBuildSettingsScene>(); // รายการฉากใหม่
            void Add(string path) { if (System.IO.File.Exists(path) && !scenes.Exists(s => s.path == path)) scenes.Add(new EditorBuildSettingsScene(path, true)); } // เพิ่มฉากที่มีอยู่จริงและยังไม่ซ้ำ
            Add(TitleScene); // หน้าแรกเป็นลำดับแรก
            Add(CutsceneScene); // คัตซีน
            Add("Assets/Scenes/Shop.unity"); // ร้าน
            Add(LevelSelectScene); // เลือกด่าน
            foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes) Add(s.path); // เก็บฉากแผนที่และบอสเดิม ตัดที่หายไป
            EditorBuildSettings.scenes = scenes.ToArray(); // บันทึกรายการ
        }

        // ------------------------------------------------------------------ helpers

        private static void Save(UnityEngine.SceneManagement.Scene scene, string path) // บันทึกฉาก
        {
            EditorSceneManager.MarkSceneDirty(scene); // บอกว่าฉากถูกแก้
            EditorSceneManager.SaveScene(scene, path); // บันทึกลงไฟล์
        }

        private static Camera NewCamera(Color background) // สร้างกล้องหลัก
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" }; // วัตถุกล้อง
            var cam = go.AddComponent<Camera>(); // ใส่กล้อง
            cam.clearFlags = CameraClearFlags.SolidColor; // พื้นหลังสีเรียบ
            cam.backgroundColor = background; // สีพื้นหลัง
            go.AddComponent<AudioListener>(); // ตัวรับเสียง
            return cam; // ส่งกลับ
        }

        private static RectTransform NewCanvas(string name) // สร้าง Canvas ที่ย่อขยายตามจอ
        {
            var go = new GameObject(name, typeof(RectTransform)); // วัตถุ Canvas
            var canvas = go.AddComponent<Canvas>(); // ใส่ Canvas
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; // วาดทับหน้าจอ
            var scaler = go.AddComponent<CanvasScaler>(); // ปรับขนาดตามจอ
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; // ย่อขยายตามขนาดจอ
            scaler.referenceResolution = new Vector2(1920f, 1080f); // ความละเอียดอ้างอิง
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; // เทียบกว้างหรือสูง
            scaler.matchWidthOrHeight = 0.5f; // เทียบเท่า ๆ กัน
            go.AddComponent<GraphicRaycaster>(); // รับการคลิก UI
            return (RectTransform)go.transform; // ส่งกลับ
        }

        private static void NewEventSystem() // สร้าง EventSystem
        {
            var go = new GameObject("EventSystem"); // วัตถุ EventSystem
            go.AddComponent<EventSystem>(); // ใส่ EventSystem
            var module = go.AddComponent<InputSystemUIInputModule>(); // โมดูล input ใหม่
            if (module.actionsAsset == null) module.AssignDefaultActions(); // ใช้ปุ่มมาตรฐานถ้ายังไม่มี
        }

        private static RectTransform Rect(string name, Transform parent) // สร้าง RectTransform ลูก
        {
            var go = new GameObject(name, typeof(RectTransform)); // วัตถุใหม่
            go.transform.SetParent(parent, false); // ไว้ใต้ตัวแม่
            return (RectTransform)go.transform; // ส่งกลับ
        }

        private static void Stretch(RectTransform rt) // ยืดเต็มตัวแม่
        {
            rt.anchorMin = Vector2.zero; // มุมล่างซ้าย
            rt.anchorMax = Vector2.one; // มุมบนขวา
            rt.offsetMin = rt.offsetMax = Vector2.zero; // ไม่เว้นขอบ
        }

        private static void Place(RectTransform rt, Vector2 anchor, Vector2 position, Vector2 size) // วางตำแหน่งและขนาด (จุดหมุนกลาง)
        {
            rt.anchorMin = rt.anchorMax = anchor; // จุดยึด
            rt.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            rt.anchoredPosition = position; // ตำแหน่ง
            rt.sizeDelta = size; // ขนาด
        }

        private static Image Img(RectTransform rt, Sprite sprite, Color colour, bool sliced) // ใส่รูปให้ rect
        {
            var img = rt.gameObject.AddComponent<Image>(); // ใส่ Image
            img.sprite = sprite; // รูป
            img.color = colour; // สี
            if (sliced && sprite != null && sprite.border != Vector4.zero) img.type = Image.Type.Sliced; // ตัด 9 ช่องถ้ารูปมีขอบ
            return img; // ส่งกลับ
        }

        private static Text Txt(string name, Transform parent, Font font, string text, int size, TextAnchor anchor, Color colour) // สร้างข้อความ
        {
            RectTransform rt = Rect(name, parent); // rect ใหม่
            var t = rt.gameObject.AddComponent<Text>(); // ใส่ Text
            t.font = font; // ฟอนต์
            t.text = text; // ข้อความ
            t.fontSize = size; // ขนาด
            t.alignment = anchor; // การจัดวาง
            t.color = colour; // สี
            t.horizontalOverflow = HorizontalWrapMode.Wrap; // ขึ้นบรรทัดใหม่เมื่อยาว
            t.verticalOverflow = VerticalWrapMode.Overflow; // ล้นแนวตั้งได้
            t.raycastTarget = false; // ไม่รับการคลิก
            return t; // ส่งกลับ
        }

        private static UnityEngine.UI.Outline AddOutline(Text text, Color colour) // ใส่ขอบตัวอักษร
        {
            var outline = text.gameObject.AddComponent<UnityEngine.UI.Outline>(); // ใส่ Outline
            outline.effectColor = colour; // สีขอบ
            return outline; // ส่งกลับ
        }

        private static RectTransform Overlay(string name, RectTransform parent) // พื้นดำโปร่งเต็มจอ
        {
            RectTransform rt = Rect(name, parent); // rect ใหม่
            Stretch(rt); // ยืดเต็มจอ
            Img(rt, null, new Color(0f, 0f, 0f, 0.7f), false); // สีดำโปร่ง 70%
            return rt; // ส่งกลับ
        }

        private static RectTransform Card(RectTransform parent, Vector2 position, Vector2 size) // การ์ดแผ่นใหญ่
        {
            RectTransform rt = Rect("Card", parent); // rect ใหม่
            Place(rt, new Vector2(0.5f, 0.5f), position, size); // วางตำแหน่ง
            Img(rt, S("PanelLarge"), Color.white, true); // รูปแผ่นการ์ด
            return rt; // ส่งกลับ
        }

        /// <summary>ป้ายหัวข้อสีกรมท่า มีข้อความขาวขอบเข้มบนหน้าป้าย.</summary>
        private static Text Header(RectTransform card, Font font, Vector2 position) // สร้างป้ายหัวข้อ
        {
            RectTransform header = Rect("Header", card); // rect ป้าย
            Place(header, new Vector2(0.5f, 0.5f), position, SuctionStageBuilder.HeaderSize); // วางตำแหน่ง
            Img(header, S("RibbonBlue"), Color.white, false); // รูปป้ายสีน้ำเงิน
            Text text = Txt("Title", header, font, "", 50, TextAnchor.MiddleCenter, Color.white); // ข้อความหัวข้อ
            SuctionStageBuilder.PlaceOnHeaderFace(text.rectTransform); // วางบนหน้าป้าย
            text.fontStyle = FontStyle.Bold; // ตัวหนา
            text.resizeTextForBestFit = true; // ย่อให้พอดี
            text.resizeTextMinSize = 28; // ขนาดเล็กสุด
            text.resizeTextMaxSize = 50; // ขนาดใหญ่สุด
            AddOutline(text, Outline).effectDistance = new Vector2(3f, -3f); // ขอบหนา 3
            return text; // ส่งกลับ
        }

        private static Button TextButton(string name, Transform parent, Sprite sprite, Font font, Vector2 position, Vector2 size, Color textColour, out Text label) // ปุ่มรูปพร้อมข้อความ
        {
            RectTransform rt = Rect(name, parent); // rect ใหม่
            Place(rt, new Vector2(0.5f, 0.5f), position, size); // วางตำแหน่ง
            Image img = Img(rt, sprite, Color.white, true); // รูปปุ่ม
            var button = rt.gameObject.AddComponent<Button>(); // ใส่ Button
            button.targetGraphic = img; // รูปที่เปลี่ยนสีตอนกด
            label = Txt("Label", rt, font, "", 50, TextAnchor.MiddleCenter, textColour); // ข้อความบนปุ่ม
            Stretch(label.rectTransform); // ยืดเต็มปุ่ม
            label.fontStyle = FontStyle.Bold; // ตัวหนา
            if (textColour == Color.white) AddOutline(label, Outline).effectDistance = new Vector2(2f, -2f); // ตัวขาวใส่ขอบเข้ม
            return button; // ส่งกลับ
        }

        /// <summary>การ์ดรูปใน Mode Select (รูป 720 x 998) มีชื่อโหมดบนแคปซูลไม้ใกล้ขอบล่าง.</summary>
        private static Button ModeCardButton(string name, Transform parent, Sprite card, Font font, Vector2 position, out Text label) // สร้างการ์ดเลือกโหมด
        {
            Button button = SpriteButton(name, parent, card, new Vector2(0.5f, 0.5f), position, new Vector2(520f, 720f)); // ปุ่มรูปการ์ด
            RectTransform capsule = Rect("Capsule", button.transform); // แคปซูลชื่อ
            Place(capsule, new Vector2(0.5f, 0f), new Vector2(0f, 95f), new Vector2(380f, 110f)); // ใกล้ขอบล่าง
            Image capsuleImg = Img(capsule, S("CapsuleWood"), Color.white, false); // รูปแคปซูลไม้
            capsuleImg.raycastTarget = false; // ไม่รับการคลิก
            label = Txt("Label", capsule, font, "", 48, TextAnchor.MiddleCenter, DarkBrown); // ชื่อโหมด
            Stretch(label.rectTransform); // ยืดเต็มแคปซูล
            label.rectTransform.offsetMin = new Vector2(40f, 8f); // เว้นขอบซ้ายล่าง
            label.rectTransform.offsetMax = new Vector2(-40f, -8f); // เว้นขอบขวาบน
            label.fontStyle = FontStyle.Bold; // ตัวหนา
            label.raycastTarget = false; // ไม่รับการคลิก
            return button; // ส่งกลับ
        }

        private static Button SpriteButton(string name, Transform parent, Sprite sprite, Vector2 anchor, Vector2 position, Vector2 size) // ปุ่มรูปภาพล้วน
        {
            RectTransform rt = Rect(name, parent); // rect ใหม่
            Place(rt, anchor, position, size); // วางตำแหน่ง
            Image img = Img(rt, sprite, Color.white, false); // รูปปุ่ม
            img.preserveAspect = true; // รักษาสัดส่วน
            var button = rt.gameObject.AddComponent<Button>(); // ใส่ Button
            button.targetGraphic = img; // รูปที่เปลี่ยนสีตอนกด
            return button; // ส่งกลับ
        }

        private static Button IconButton(string name, Transform parent, Sprite icon, Vector2 position, Vector2 size) // ปุ่มไอคอนยึดกลาง
            => SpriteButton(name, parent, icon, new Vector2(0.5f, 0.5f), position, size); // ใช้ปุ่มรูปภาพ

        /// <summary>ปุ่มกลมสีส้ม (ปุ่มไม้ v2) มีไอคอนบนปุ่ม ที่มุมจอ.</summary>
        private static Button RoundIconButton(string name, Transform parent, Sprite icon, Vector2 anchor, Vector2 position) // สร้างปุ่มกลมมีไอคอน
        {
            Button b = SpriteButton(name, parent, S("RoundWood"), anchor, position, new Vector2(150f, 150f)); // ปุ่มไม้กลม
            RectTransform iconRt = Rect("Icon", b.transform); // rect ไอคอน
            Place(iconRt, new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), new Vector2(86f, 86f)); // กลางปุ่ม
            Image img = Img(iconRt, icon, Color.white, false); // รูปไอคอน
            img.preserveAspect = true; // รักษาสัดส่วน
            img.raycastTarget = false; // ไม่รับการคลิก
            return b; // ส่งกลับ
        }

        private static Slider VolumeRow(string name, RectTransform card, Font font, float y, out Text label) // สร้างแถวปรับเสียง
        {
            label = Txt(name + "Label", card, font, name, 48, TextAnchor.MiddleLeft, DarkBrown); // ชื่อแถว
            label.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-265f, y), new Vector2(200f, 80f)); // ด้านซ้าย
            RectTransform sliderRt = Rect(name + "Slider", card); // rect แถบเลื่อน
            Place(sliderRt, new Vector2(0.5f, 0.5f), new Vector2(110f, y), new Vector2(540f, 56f)); // ด้านขวา
            RectTransform background = Rect("Background", sliderRt); // พื้นแถบ
            Stretch(background); // ยืดเต็มแถบ
            Img(background, AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Boss/PlayerFrame.png"), Color.white, true); // รูปกรอบแถบ
            RectTransform fillArea = Rect("Fill Area", sliderRt); // พื้นที่เติม
            Stretch(fillArea); // ยืดเต็มแถบ
            fillArea.offsetMin = new Vector2(14f, 9f); // เว้นขอบซ้ายล่าง
            fillArea.offsetMax = new Vector2(-14f, -9f); // เว้นขอบขวาบน
            RectTransform fill = Rect("Fill", fillArea); // ส่วนที่เติม
            Stretch(fill); // ยืดเต็มพื้นที่
            Img(fill, AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Boss/PlayerFillGreen.png"), Color.white, true); // รูปแถบเขียว
            RectTransform handleArea = Rect("Handle Slide Area", sliderRt); // พื้นที่เลื่อนปุ่มจับ
            Stretch(handleArea); // ยืดเต็มแถบ
            handleArea.offsetMin = new Vector2(28f, 0f); // เว้นขอบซ้าย
            handleArea.offsetMax = new Vector2(-28f, 0f); // เว้นขอบขวา
            RectTransform handle = Rect("Handle", handleArea); // ปุ่มจับ
            handle.sizeDelta = new Vector2(64f, 64f); // ขนาดปุ่มจับ
            Image handleImg = Img(handle, S("RoundWood"), Color.white, false); // รูปปุ่มไม้กลม
            handleImg.preserveAspect = true; // รักษาสัดส่วน
            var slider = sliderRt.gameObject.AddComponent<Slider>(); // ใส่ Slider
            slider.fillRect = fill; // ส่วนที่เติม
            slider.handleRect = handle; // ปุ่มจับ
            slider.targetGraphic = handleImg; // รูปที่เปลี่ยนสีตอนกด
            slider.minValue = 0f; // ค่าต่ำสุด
            slider.maxValue = 100f; // ค่าสูงสุด
            slider.wholeNumbers = true; // ใช้เลขจำนวนเต็ม
            slider.value = 100f; // เริ่มที่เสียงเต็ม
            return slider; // ส่งกลับ
        }

        private static void SetRefs(Object target, params (string field, Object value)[] refs) // ผูกค่าอ้างอิงหลายช่องตามชื่อ
        {
            var so = new SerializedObject(target); // เปิดค่าที่ serialize
            foreach (var (field, value) in refs) // วนทุกคู่
            {
                SerializedProperty p = so.FindProperty(field); // หาช่องตามชื่อ
                if (p == null) { Debug.LogWarning("[FrontEndSceneBuilder] No field '" + field + "' on " + target.GetType().Name); continue; } // ไม่เจอก็เตือนแล้วข้าม
                p.objectReferenceValue = value; // ใส่ค่า
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกการแก้
        }

        private static void SetArray(Object target, string field, Object[] values) // ผูกอาร์เรย์อ้างอิงตามชื่อ
        {
            var so = new SerializedObject(target); // เปิดค่าที่ serialize
            SerializedProperty p = so.FindProperty(field); // หาช่องตามชื่อ
            if (p == null) { Debug.LogWarning("[FrontEndSceneBuilder] No field '" + field + "' on " + target.GetType().Name); return; } // ไม่เจอก็เตือนแล้วหยุด
            p.arraySize = values.Length; // ตั้งขนาดอาร์เรย์
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i]; // ใส่ค่าทีละช่อง
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกการแก้
        }
    }
}

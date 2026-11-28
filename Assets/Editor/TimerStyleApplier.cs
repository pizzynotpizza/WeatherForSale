using UnityEditor; // เครื่องมือของ Editor
using UnityEditor.SceneManagement; // เปิดและบันทึกฉาก
using UnityEngine; // API หลักของ Unity
using UnityEngine.UI; // Text, Image, Shadow
using WeatherForSale.Suction; // SuctionStage

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor
{
    /// <summary>
    /// Gives the timer of every existing obby scene the small wooden plate of the boss arena, in place (no course is
    /// rebuilt). New builds get the same plate from <see cref="ObbyTestSceneBuilder"/>.
    /// </summary>
    public static class TimerStyleApplier // ใส่ป้ายไม้ให้ตัวจับเวลา
    {
        /// <summary>Menu entry.</summary>
        [MenuItem("Weather For Sale/Apply Small Timer To Obby Scenes")] // เมนูใน Editor
        public static void Apply() // ใส่ป้ายให้ทุกฉากด่าน
        {
            Sprite plateSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Sheet/CapsuleWood.png"); // รูปป้ายไม้
            foreach (string guid in AssetDatabase.FindAssets("t:Scene Obby_", new[] { "Assets/Scenes" })) // หาฉากด่านทั้งหมด
            {
                string path = AssetDatabase.GUIDToAssetPath(guid); // ที่อยู่ฉาก
                if (!path.Contains("/Obby_")) continue; // ไม่ใช่ฉากด่านก็ข้าม
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single); // เปิดฉาก
                Text timer = null; // ตัวจับเวลาที่หาเจอ
                foreach (Text t in Object.FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None)) // วนทุกข้อความ
                {
                    if (t.name == "TimerText") { timer = t; break; } // เจอตัวจับเวลาแล้วหยุด
                }
                if (timer == null) { Debug.LogWarning("[TimerStyleApplier] No TimerText in " + path); continue; } // ไม่มีตัวจับเวลา
                if (timer.transform.parent != null && timer.transform.parent.name == "TimerPlate") { Debug.Log("[TimerStyleApplier] " + path + " already styled."); continue; } // ใส่ป้ายไปแล้ว

                var plateGo = new GameObject("TimerPlate", typeof(RectTransform), typeof(Image)); // ป้ายไม้
                plateGo.transform.SetParent(timer.transform.parent, false); // อยู่ใน Canvas เดียวกับตัวจับเวลา
                plateGo.transform.SetSiblingIndex(timer.transform.GetSiblingIndex()); // ลำดับเดียวกับตัวจับเวลา
                var plate = (RectTransform)plateGo.transform; // ตำแหน่งแบบ UI
                plate.anchorMin = plate.anchorMax = new Vector2(0.5f, 1f); // ยึดกลางบน
                plate.pivot = new Vector2(0.5f, 1f); // จุดหมุนกลางบน
                plate.anchoredPosition = new Vector2(0f, -12f); // ห่างขอบบนเล็กน้อย
                plate.sizeDelta = ObbyTestSceneBuilder.TimerPlateSize; // ขนาดป้าย
                var image = plateGo.GetComponent<Image>(); // รูปของป้าย
                image.sprite = plateSprite; // ใส่รูปไม้
                image.type = Image.Type.Sliced; // ยืดแบบ 9-slice
                image.raycastTarget = false; // ไม่รับคลิก

                var rt = timer.rectTransform; // ตำแหน่งตัวจับเวลา
                rt.SetParent(plate, false); // ย้ายเข้าไปในป้าย
                rt.anchorMin = Vector2.zero; // ยึดมุมซ้ายล่าง
                rt.anchorMax = Vector2.one; // ยึดมุมขวาบน
                rt.offsetMin = rt.offsetMax = Vector2.zero; // ยืดเต็มป้าย
                timer.fontSize = ObbyTestSceneBuilder.TimerFontSize; // ขนาดตัวอักษร
                timer.alignment = TextAnchor.MiddleCenter; // จัดกึ่งกลาง
                timer.fontStyle = FontStyle.Bold; // ตัวหนา
                var shadow = timer.GetComponent<Shadow>(); // เงาตัวอักษร
                if (shadow != null) shadow.effectDistance = new Vector2(2f, -2f); // ระยะเงา

                // ตอนดูดตัวจับเวลาถูกซ่อน ตอนนี้ต้องซ่อนทั้งป้ายแทน
                foreach (SuctionStage stage in Object.FindObjectsByType<SuctionStage>(FindObjectsInactive.Include, FindObjectsSortMode.None)) // วนทุกช่วงดูด
                {
                    var so = new SerializedObject(stage); // เปิดค่าที่บันทึกได้
                    SerializedProperty list = so.FindProperty("hideDuringSuction"); // รายการที่ซ่อนตอนดูด
                    for (int i = 0; i < list.arraySize; i++) // วนทุกช่อง
                    {
                        SerializedProperty item = list.GetArrayElementAtIndex(i); // ช่องที่ i
                        if (item.objectReferenceValue == timer.gameObject) item.objectReferenceValue = plateGo; // เปลี่ยนตัวจับเวลาเป็นป้าย
                    }
                    so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
                }
                EditorSceneManager.MarkSceneDirty(scene); // ทำเครื่องหมายว่าฉากเปลี่ยน
                EditorSceneManager.SaveScene(scene); // บันทึกฉาก
                Debug.Log("[TimerStyleApplier] Styled " + path); // แจ้งผล
            }
        }
    }
}

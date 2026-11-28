using System; // ใช้ Action, Serializable, NonSerialized
using System.Collections.Generic; // ใช้ List
using UnityEngine; // ใช้ MonoBehaviour, Physics, Renderer
using UnityEngine.EventSystems; // ใช้ตรวจว่าเมาส์อยู่บน UI ไหม
using UnityEngine.InputSystem; // ใช้ Pointer ของ Input System

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>ของ 3D บนเคาน์เตอร์ที่ผู้เล่นคลิกหรือแตะได้</summary>
    public enum ShopClickTarget // ชนิดของที่กดได้
    {
        /// <summary>กระดานแผนที่: เปิดหน้าต่างเลือกแผนที่</summary>
        MapBoard, // กระดานแผนที่
        /// <summary>ขวดที่เต็ม: ส่งให้ลูกค้า</summary>
        Bottle, // ขวด
        /// <summary>สมุดความสำเร็จ</summary>
        AchievementBook, // สมุดความสำเร็จ
    }

    /// <summary>
    /// เลือกของ 3D บนเคาน์เตอร์ด้วยเมาส์และการแตะผ่าน <see cref="Pointer.current"/> และ raycast ฟิสิกส์
    /// ไม่สนตอนชี้บน UI คลิกนับตอนปล่อยบนของชิ้นเดียวกับที่กด ของที่ชี้ (เมาส์) หรือกดอยู่ (จอสัมผัส) จะขยายเล็กน้อยและสีอุ่นขึ้น
    /// ตัวคุมร้านเป็นคนเลือกว่าของไหนกดได้ (story-002 ข้อ 3, 7, 9)
    /// </summary>
    public sealed class ShopPointerInput : MonoBehaviour // ตัวรับการคลิกของบนเคาน์เตอร์
    {
        /// <summary>ของที่กดได้หนึ่งชิ้น: collider และส่วนที่แสดงเอฟเฟกต์ชี้</summary>
        [Serializable] // ให้ Unity บันทึกค่าได้
        public sealed class Target // ข้อมูลของที่กดได้
        {
            /// <summary>ของชิ้นนี้คืออะไร</summary>
            public ShopClickTarget id; // ชนิดของ
            /// <summary>collider ที่รังสีจากเมาส์ชน</summary>
            public Collider collider; // collider สำหรับตรวจการชี้
            /// <summary>Transform ที่ขยายตอนชี้ (ปกติคือตัวแม่ของของ)</summary>
            public Transform visual; // ส่วนที่ขยายและเปลี่ยนสี

            [NonSerialized] public bool enabled; // ตอนนี้กดได้ไหม
            [NonSerialized] public Vector3 baseScale; // ขนาดเดิม
            [NonSerialized] public float highlight; // ระดับเอฟเฟกต์ชี้ 0-1
            [NonSerialized] public Renderer[] renderers; // renderer ทั้งหมดของของชิ้นนี้
            [NonSerialized] public Color[] baseColors; // สีเดิมของแต่ละ renderer
        }

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // id ของสีหลักใน shader

        [SerializeField] private Camera viewCamera; // กล้องที่ใช้ยิงรังสี
        [SerializeField] private ShopUiConfig config; // ค่าตั้งเอฟเฟกต์ชี้
        [SerializeField] private Target[] targets = Array.Empty<Target>(); // ของที่กดได้ทั้งหมด
        [SerializeField, Min(0.1f), Tooltip("Longest pointer ray, metres.")] // คำอธิบายใน Inspector
        private float maxRayDistance = 30f; // ระยะรังสีไกลสุด
        [SerializeField, Min(0f), Tooltip("Ignore a second click within this many seconds (guards against a browser sending touch and emulated mouse for one tap).")] // คำอธิบายใน Inspector
        private float repeatGuardSeconds = 0.25f; // กันคลิกซ้ำในเวลาสั้นๆ

        private readonly List<RaycastResult> uiHits = new List<RaycastResult>(8); // ผลการชน UI ใช้ซ้ำทุกเฟรม
        private PointerEventData uiPointerData; // ข้อมูลตัวชี้สำหรับเช็ค UI
        private EventSystem uiPointerDataOwner; // EventSystem ที่ข้อมูลข้างบนสร้างมาให้
        private MaterialPropertyBlock block; // ใช้เปลี่ยนสีโดยไม่สร้าง material ใหม่
        private Target pressedTarget; // ของที่กดค้างไว้
        private float lastClickTime = -10f; // เวลาคลิกล่าสุด

        /// <summary>ยิงเมื่อคลิกหรือแตะของที่กดได้</summary>
        public event Action<ShopClickTarget> Clicked; // เหตุการณ์คลิกของ

        private void Awake() // ตอนเริ่ม เก็บขนาดและสีเดิม
        {
            block = new MaterialPropertyBlock(); // สร้าง property block ครั้งเดียว
            foreach (Target target in targets) // ไล่ทุกของ
            {
                if (target == null) continue; // ข้ามช่องว่าง
                if (target.visual == null && target.collider != null) target.visual = target.collider.transform; // ไม่ได้ใส่ visual ใช้ตัวของ collider
                if (target.visual == null) continue; // ไม่มีอะไรให้แสดงเอฟเฟกต์
                target.baseScale = target.visual.localScale; // จำขนาดเดิม
                target.renderers = target.visual.GetComponentsInChildren<Renderer>(true); // หา renderer ทั้งหมด
                target.baseColors = new Color[target.renderers.Length]; // เตรียมที่เก็บสีเดิม
                for (int i = 0; i < target.renderers.Length; i++) // ไล่ทุก renderer
                {
                    Material mat = target.renderers[i].sharedMaterial; // material ที่ใช้อยู่
                    target.baseColors[i] = mat != null && mat.HasProperty(BaseColorId) ? mat.GetColor(BaseColorId) : Color.white; // จำสีเดิม ไม่มีใช้สีขาว
                }
            }
        }

        /// <summary>เปิดหรือปิดการคลิก (และเอฟเฟกต์ชี้) ของของหนึ่งชิ้น</summary>
        public void SetEnabled(ShopClickTarget id, bool isEnabled) // ตั้งว่าของชิ้นไหนกดได้
        {
            foreach (Target target in targets) // ไล่ทุกของ
            {
                if (target != null && target.id == id) target.enabled = isEnabled; // ตั้งค่าของที่ชนิดตรง
            }
        }

        private void Update() // ตรวจตัวชี้ทุกเฟรม
        {
            Target hovered = null; // ของที่ถูกชี้อยู่
            Pointer pointer = Pointer.current; // เมาส์/ปากกา/นิ้วที่ใช้ล่าสุด

            if (pointer != null && viewCamera != null) // มีตัวชี้และกล้อง
            {
                bool isTouch = pointer is Touchscreen; // เป็นจอสัมผัสไหม
                Vector2 position = pointer.position.ReadValue(); // ตำแหน่งบนจอ
                if (!IsOverUi(position)) hovered = RaycastTarget(position); // ไม่อยู่บน UI ค่อยยิงรังสีหาของ

                if (pointer.press.wasPressedThisFrame) pressedTarget = hovered; // เริ่มกด จำของที่กด
                if (pointer.press.wasReleasedThisFrame) // ปล่อยนิ้ว/ปุ่ม
                {
                    if (pressedTarget != null && pressedTarget == hovered && pressedTarget.enabled // ปล่อยบนของเดิมที่กดได้
                        && Time.unscaledTime - lastClickTime >= repeatGuardSeconds) // และไม่ใช่คลิกซ้ำเร็วเกินไป
                    {
                        lastClickTime = Time.unscaledTime; // จำเวลาคลิก
                        Clicked?.Invoke(pressedTarget.id); // แจ้งว่าคลิกของชิ้นนี้
                    }
                    pressedTarget = null; // ล้างของที่กด
                }
                if (isTouch && !pointer.press.isPressed) hovered = null; // จอสัมผัสไม่มีการชี้ ไฮไลต์เฉพาะตอนนิ้วแตะอยู่
            }

            float step = config != null ? config.hoverEaseSpeed * Time.unscaledDeltaTime : 1f; // ความเร็วเปลี่ยนเอฟเฟกต์ในเฟรมนี้
            foreach (Target target in targets) // ไล่ทุกของ
            {
                if (target == null || target.visual == null) continue; // ข้ามของที่ไม่มีภาพ
                float goal = target == hovered && target.enabled ? 1f : 0f; // เป้าหมาย ไฮไลต์หรือไม่
                if (Mathf.Approximately(goal, target.highlight)) continue; // ถึงเป้าแล้ว ไม่ต้องทำ
                target.highlight = Mathf.MoveTowards(target.highlight, goal, step); // ค่อยๆ เปลี่ยนเข้าหาเป้า
                ApplyHighlight(target); // วาดเอฟเฟกต์
            }
        }

        private Target RaycastTarget(Vector2 screenPosition) // ยิงรังสีหาของที่กดได้
        {
            Ray ray = viewCamera.ScreenPointToRay(screenPosition); // รังสีจากกล้องผ่านจุดบนจอ
            if (!Physics.Raycast(ray, out RaycastHit hit, maxRayDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide)) return null; // ไม่ชนอะไร
            foreach (Target target in targets) // ไล่หาว่าชนของชิ้นไหน
            {
                if (target != null && target.collider == hit.collider && target.enabled) return target; // ชนของที่กดได้
            }
            return null; // ชนของอื่น
        }

        private bool IsOverUi(Vector2 screenPosition) // ตัวชี้อยู่บน UI ไหม
        {
            EventSystem eventSystem = EventSystem.current; // ระบบ UI ปัจจุบัน
            if (eventSystem == null) return false; // ไม่มีระบบ UI
            if (uiPointerData == null || uiPointerDataOwner != eventSystem) // ยังไม่มีข้อมูล หรือ EventSystem เปลี่ยน
            {
                uiPointerData = new PointerEventData(eventSystem); // สร้างข้อมูลตัวชี้ใหม่
                uiPointerDataOwner = eventSystem; // จำว่าสร้างให้ระบบไหน
            }
            uiPointerData.position = screenPosition; // ตั้งตำแหน่ง
            uiHits.Clear(); // ล้างผลเก่า
            eventSystem.RaycastAll(uiPointerData, uiHits); // ตรวจการชน UI
            return uiHits.Count > 0; // ชน UI อย่างน้อยหนึ่งชิ้น
        }

        private void ApplyHighlight(Target target) // วาดเอฟเฟกต์ขยายและสี
        {
            float scale = config != null ? config.hoverScale : 1f; // ขนาดที่ขยาย
            Color tint = config != null ? config.hoverTint : Color.white; // สีที่คูณเพิ่ม
            target.visual.localScale = target.baseScale * Mathf.Lerp(1f, scale, target.highlight); // ขยายตามระดับไฮไลต์

            for (int i = 0; i < target.renderers.Length; i++) // ไล่ทุก renderer
            {
                Renderer r = target.renderers[i]; // renderer ตัวนี้
                if (r == null) continue; // ถูกลบไปแล้ว
                if (target.highlight <= 0f) // ไม่ไฮไลต์แล้ว
                {
                    r.SetPropertyBlock(null); // คืนสีเดิม
                    continue; // ไปตัวต่อไป
                }
                Color baseColor = target.baseColors[i]; // สีเดิม
                Color lit = new Color(baseColor.r * tint.r, baseColor.g * tint.g, baseColor.b * tint.b, baseColor.a); // สีตอนไฮไลต์เต็ม
                block.Clear(); // ล้างค่าเก่า
                block.SetColor(BaseColorId, Color.LerpUnclamped(baseColor, lit, target.highlight)); // ผสมสีตามระดับไฮไลต์
                r.SetPropertyBlock(block); // ใช้สีใหม่
            }
        }
    }
}

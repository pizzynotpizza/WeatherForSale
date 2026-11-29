using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.EventSystems; // ใช้อีเวนต์การแตะของ UI
using UnityEngine.InputSystem; // ใช้ Touchscreen
using UnityEngine.InputSystem.UI; // ใช้ ExtendedPointerEventData
using UnityEngine.UI; // ใช้ Image
using WeatherForSale.Obby; // ใช้ PlayerController และ ThirdPersonCamera

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// ปุ่มสัมผัสบนจอ: จอยสติ๊กลอย (ครึ่งซ้าย) ปุ่มกระโดด (ขวา) และพื้นที่หมุนกล้อง (ที่เหลือของครึ่งขวา
    /// นิ้วที่สองตรงนั้นเปลี่ยนเป็นการบีบซูม) อยู่บน Image ใสเต็มจอตัวเดียวที่รับการแตะ และแยกแต่ละนิ้วตามจุดที่แตะ
    /// จึงใช้หลายนิ้วพร้อมกันได้ โชว์เฉพาะเครื่องที่มีจอสัมผัส (<c>Touchscreen.current != null</c>)
    /// ป้อนค่าเข้า <see cref="PlayerController"/> ตัวเดียวกับคีย์บอร์ด (story-001 ข้อ 1)
    /// </summary>
    [RequireComponent(typeof(Image))] // ต้องมี Image สำหรับรับการแตะ
    public sealed class TouchControls : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler // ปุ่มสัมผัสบนจอ
    {
        private const int NoPointer = int.MinValue; // ค่าว่าไม่มีนิ้ว

        [Header("Targets")] // หัวข้อ: เป้าหมาย
        [SerializeField] private PlayerController player; // ตัวผู้เล่น
        [SerializeField] private ThirdPersonCamera playerCamera; // กล้องผู้เล่น

        [Header("Visuals (children; shown only on touch devices)")] // หัวข้อ: ภาพปุ่ม
        [SerializeField] private GameObject visualsRoot; // กลุ่มภาพปุ่มทั้งหมด
        [SerializeField, Tooltip("Stick base image, moved to where the thumb lands.")] // คำอธิบายใน Inspector
        private RectTransform stickBase; // ฐานจอยสติ๊ก
        [SerializeField, Tooltip("Stick knob image, a child of the base.")] // คำอธิบายใน Inspector
        private RectTransform stickKnob; // หัวจอยสติ๊ก
        [SerializeField, Tooltip("Jump button; a press inside this rect triggers a jump.")] // คำอธิบายใน Inspector
        private RectTransform jumpButton; // ปุ่มกระโดด
        [SerializeField, Tooltip("Jump button image; shows the pressed sprite while held (optional).")] // คำอธิบายใน Inspector
        private Image jumpImage; // รูปปุ่มกระโดด
        [SerializeField, Tooltip("Jump button sprite while it is held (optional).")] // คำอธิบายใน Inspector
        private Sprite jumpPressedSprite; // รูปปุ่มกระโดดตอนกดค้าง
        [SerializeField, Tooltip("Fixed spot of the stick, from the bottom-left corner (mirrors the jump button on the right).")] // คำอธิบายใน Inspector
        private Vector2 stickRestPosition = new Vector2(240f, 260f); // จอยอยู่กับที่มุมซ้ายล่าง

        [Header("Layout (canvas units)")] // หัวข้อ: ขนาด
        [SerializeField, Min(1f), Tooltip("Thumb travel that gives full stick deflection.")] // คำอธิบายใน Inspector
        private float stickRadius = 110f; // ระยะลากสุดของจอยสติ๊ก
        [SerializeField, Range(0f, 0.9f), Tooltip("Fraction of stick travel ignored near the centre.")] // คำอธิบายใน Inspector
        private float stickDeadZone = 0.12f; // ช่วงกลางที่ไม่นับ

        [Header("Testing")] // หัวข้อ: ทดสอบ
        [SerializeField, Tooltip("Show and accept mouse input too, for testing in the editor without a touch screen.")] // คำอธิบายใน Inspector
        private bool forceVisible; // บังคับโชว์เพื่อทดสอบด้วยเมาส์

        private RectTransform rect; // พื้นที่ของตัวนี้
        private Image raycastImage; // Image ที่รับการแตะ
        private bool visible; // โชว์อยู่ไหม

        private Sprite jumpNormalSprite; // รูปปุ่มกระโดดปกติ
        private int stickPointer = NoPointer; // นิ้วที่คุมจอยสติ๊ก
        private int jumpPointer = NoPointer; // นิ้วที่กดกระโดด
        private int lookPointer = NoPointer; // นิ้วที่หมุนกล้อง
        private int pinchPointer = NoPointer; // นิ้วที่สองสำหรับบีบซูม
        private Vector2 lookPosition; // ตำแหน่งนิ้วหมุนกล้อง
        private Vector2 pinchPosition; // ตำแหน่งนิ้วบีบซูม
        private Vector2 stickOrigin; // จุดที่เริ่มแตะจอยสติ๊ก

        private void Awake() // ตอนสร้าง
        {
            rect = (RectTransform)transform; // เก็บพื้นที่
            raycastImage = GetComponent<Image>(); // เก็บ Image
            ResetStickVisual(); // วางจอยสติ๊กที่จุดพัก
            SetVisible(false); // เริ่มต้นซ่อน
        }

        private void Update() // เรียกทุกเฟรม
        {
            bool shouldShow = forceVisible || Touchscreen.current != null; // มีจอสัมผัสไหม (เช็กทุกเฟรมเผื่อต่อทีหลัง)
            if (shouldShow != visible) SetVisible(shouldShow); // เปลี่ยนสถานะโชว์
        }

        private void OnDisable() => ReleaseAll(); // ปิดใช้แล้วปล่อยทุกนิ้ว

        private void SetVisible(bool show) // โชว์หรือซ่อนปุ่ม
        {
            visible = show; // จำสถานะ
            if (visualsRoot != null) visualsRoot.SetActive(show); // โชว์/ซ่อนภาพ
            raycastImage.raycastTarget = show; // รับการแตะเฉพาะตอนโชว์
            if (!show) ReleaseAll(); // ซ่อนแล้วปล่อยทุกนิ้ว
        }

        private bool Accepts(PointerEventData eventData) // รับการแตะนี้ไหม
        {
            if (forceVisible) return true; // โหมดทดสอบรับทุกอย่าง
            return eventData is not ExtendedPointerEventData extended || extended.pointerType == UIPointerType.Touch; // ไม่รับเมาส์บนเครื่องลูกผสม รับแค่นิ้ว
        }

        /// <inheritdoc />
        public void OnPointerDown(PointerEventData eventData) // เมื่อนิ้วแตะลง
        {
            if (!visible || !Accepts(eventData)) return; // ไม่โชว์หรือไม่รับก็ข้าม

            int id = eventData.pointerId; // รหัสนิ้ว
            Camera cam = eventData.pressEventCamera; // กล้องของ UI

            if (jumpButton != null && jumpPointer == NoPointer // มีปุ่มกระโดดและยังว่าง
                && RectTransformUtility.RectangleContainsScreenPoint(jumpButton, eventData.position, cam)) // และแตะโดนปุ่ม
            {
                jumpPointer = id; // จำนิ้วกระโดด
                player.RequestJump(); // สั่งกระโดด
                player.SetVirtualJumpHeld(true); // กดค้าง: ตอนร่อนจะบินขึ้น
                SetJumpPressed(true); // เปลี่ยนรูปเป็นกด
                return; // จบ
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, cam, out Vector2 local); // แปลงจุดแตะเป็นพิกัดในพื้นที่

            if (local.x < 0f && stickPointer == NoPointer) // ครึ่งซ้ายและจอยว่าง
            {
                stickPointer = id; // จำนิ้วจอย
                stickOrigin = stickBase != null ? (Vector2)rect.InverseTransformPoint(stickBase.position) : local; // จุดกลางจอย (ฐานอยู่กับที่)
                if (stickKnob != null) stickKnob.anchoredPosition = Vector2.zero; // หัวจอยอยู่กลาง
            }
            else if (local.x >= 0f && lookPointer == NoPointer) // ครึ่งขวาและยังไม่มีนิ้วหมุนกล้อง
            {
                lookPointer = id; // จำนิ้วหมุนกล้อง
                lookPosition = eventData.position; // จำตำแหน่ง
            }
            else if (local.x >= 0f && pinchPointer == NoPointer) // ครึ่งขวานิ้วที่สอง
            {
                pinchPointer = id; // จำนิ้วบีบซูม
                pinchPosition = eventData.position; // จำตำแหน่ง
            }
        }

        /// <inheritdoc />
        public void OnDrag(PointerEventData eventData) // เมื่อลากนิ้ว
        {
            int id = eventData.pointerId; // รหัสนิ้ว

            if (id == stickPointer) // นิ้วจอยสติ๊ก
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle( // แปลงจุดเป็นพิกัดในพื้นที่
                    rect, eventData.position, eventData.pressEventCamera, out Vector2 local); // ผลลัพธ์อยู่ใน local

                Vector2 offset = Vector2.ClampMagnitude(local - stickOrigin, stickRadius); // ระยะลากไม่เกินรัศมี
                if (stickKnob != null) stickKnob.anchoredPosition = offset; // ขยับหัวจอย

                Vector2 value = offset / stickRadius; // ค่าจอย 0-1
                float magnitude = value.magnitude; // ความแรง
                if (magnitude < stickDeadZone) value = Vector2.zero; // อยู่ในช่วงกลางนับเป็น 0
                else value *= (magnitude - stickDeadZone) / (1f - stickDeadZone) / magnitude; // ปรับให้ไล่จาก 0 ที่ขอบ dead zone ถึง 1
                player.SetVirtualMove(value); // ส่งค่าเดินให้ผู้เล่น
            }
            else if (id == lookPointer || id == pinchPointer) // นิ้วกล้อง
            {
                if (pinchPointer == NoPointer) // นิ้วเดียว: หมุนกล้อง
                {
                    lookPosition = eventData.position; // จำตำแหน่ง
                    if (playerCamera != null) playerCamera.AddTouchLook(eventData.delta); // หมุนกล้องตามการลาก
                    return; // จบ
                }

                float before = Vector2.Distance(lookPosition, pinchPosition); // ระยะห่างสองนิ้วก่อนขยับ
                if (id == lookPointer) lookPosition = eventData.position; // อัปเดตนิ้วแรก
                else pinchPosition = eventData.position; // อัปเดตนิ้วที่สอง
                if (playerCamera != null) playerCamera.AddPinchZoom(Vector2.Distance(lookPosition, pinchPosition) - before); // ซูมตามระยะที่เปลี่ยน
            }
        }

        /// <inheritdoc />
        public void OnPointerUp(PointerEventData eventData) // เมื่อยกนิ้ว
        {
            int id = eventData.pointerId; // รหัสนิ้ว

            if (id == stickPointer) // ยกนิ้วจอย
            {
                stickPointer = NoPointer; // ปล่อยจอย
                player.SetVirtualMove(Vector2.zero); // หยุดเดิน
                ResetStickVisual(); // วางจอยกลับจุดพัก
            }
            else if (id == jumpPointer) // ยกนิ้วกระโดด
            {
                jumpPointer = NoPointer; // ปล่อยปุ่มกระโดด
                player.SetVirtualJumpHeld(false); // เลิกกดค้าง
                SetJumpPressed(false); // รูปปุ่มกลับปกติ
            }
            else if (id == lookPointer) // ยกนิ้วกล้องแรก
            {
                lookPointer = pinchPointer; // นิ้วที่เหลือกลายเป็นนิ้วหมุนกล้อง
                lookPosition = pinchPosition; // ใช้ตำแหน่งนิ้วที่เหลือ
                pinchPointer = NoPointer; // ไม่มีนิ้วบีบแล้ว
            }
            else if (id == pinchPointer) // ยกนิ้วบีบ
            {
                pinchPointer = NoPointer; // ไม่มีนิ้วบีบแล้ว
            }
        }

        private void ReleaseAll() // ปล่อยทุกนิ้ว
        {
            stickPointer = NoPointer; // ปล่อยจอย
            jumpPointer = NoPointer; // ปล่อยกระโดด
            lookPointer = NoPointer; // ปล่อยกล้อง
            pinchPointer = NoPointer; // ปล่อยบีบซูม
            if (player != null) // มีผู้เล่น
            {
                player.SetVirtualMove(Vector2.zero); // หยุดเดิน
                player.SetVirtualJumpHeld(false); // เลิกกดกระโดด
            }
            ResetStickVisual(); // วางจอยกลับจุดพัก
            SetJumpPressed(false); // รูปปุ่มกลับปกติ
        }

        private void SetJumpPressed(bool pressed) // เปลี่ยนรูปปุ่มกระโดด
        {
            if (jumpImage == null || jumpPressedSprite == null) return; // ไม่มีรูปก็ข้าม
            if (jumpNormalSprite == null) jumpNormalSprite = jumpImage.sprite; // จำรูปปกติครั้งแรก
            jumpImage.sprite = pressed ? jumpPressedSprite : jumpNormalSprite; // ใช้รูปตามสถานะ
        }

        private void ResetStickVisual() // วางจอยที่จุดพัก
        {
            if (stickBase != null) stickBase.anchoredPosition = stickRestPosition; // ฐานจอยกลับจุดพัก
            if (stickKnob != null) stickKnob.anchoredPosition = Vector2.zero; // หัวจอยกลับกลาง
        }
    }
}

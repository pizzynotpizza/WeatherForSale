using UnityEngine; // ใช้คลาสของ Unity
using UnityEngine.InputSystem; // ใช้อ่านเมาส์และจอย
using UnityEngine.Rendering; // ใช้ ShadowCastingMode

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// กล้องบุคคลที่สามแบบโคจร. PC: กดเมาส์ขวาค้างแล้วลาก (หรือจอยขวา), ล้อเมาส์ซูม. มือถือ: ป้อนผ่าน
    /// <see cref="AddTouchLook"/> และ <see cref="AddPinchZoom"/>. ค่าทั้งหมดมาจาก <see cref="ObbyLevelConfig"/>.
    /// ซูมใกล้กว่า <c>firstPersonEnterDistance</c> จะเป็นมุมมองบุคคลที่หนึ่ง (ซ่อนโมเดล เหลือเงา).
    /// Implements: story-001 criterion 1.
    /// </summary>
    public sealed class ThirdPersonCamera : MonoBehaviour // กล้องบุคคลที่สาม
    {
        [SerializeField, Tooltip("Tunable camera values.")] // ค่าตั้งกล้อง
        private ObbyLevelConfig config; // ไฟล์ตั้งค่าด่าน

        [SerializeField, Tooltip("The transform to follow (the player).")] // เป้าหมายที่ตาม
        private Transform target; // ผู้เล่นที่กล้องตาม

        private float yaw; // มุมหันซ้ายขวา
        private float pitch; // มุมก้มเงย
        private Vector3 smoothedPivot; // จุดหมุนที่ทำให้นุ่มแล้ว
        private float targetDistance; // ระยะซูมเป้าหมาย
        private float currentDistance; // ระยะซูมปัจจุบัน
        private bool distanceSet; // ตั้งระยะเริ่มแล้วหรือยัง
        private bool initialised; // ตั้งค่าเริ่มแล้วหรือยัง
        private Renderer[] playerRenderers = System.Array.Empty<Renderer>(); // Renderer ของโมเดลผู้เล่น
        private bool modelHidden; // ตอนนี้ซ่อนโมเดลอยู่ไหม

        /// <summary>true ขณะอยู่ในมุมมองบุคคลที่หนึ่ง (ซูมเข้าสุด)</summary>
        public bool IsFirstPerson => distanceSet && targetDistance <= 0f; // ซูมถึงศูนย์คือบุคคลที่หนึ่ง

        /// <summary>ระยะกล้องถึงจุดหมุนตอนนี้ (เมตร)</summary>
        public float Distance => currentDistance; // ระยะปัจจุบัน

        /// <summary>มุมหันแนวนอนของกล้อง (องศา)</summary>
        public float Yaw => yaw; // มุมหันปัจจุบัน

        /// <summary>หันกล้องไปทาง yaw ที่กำหนดทันที เช่นหลังเกิดใหม่</summary>
        public void SetYaw(float yawDegrees) => yaw = yawDegrees; // ตั้งมุมหัน

        private bool autoFollow; // กำลังตามอัตโนมัติ (ตอนร่อน) ไหม
        private float autoFollowYaw; // มุมหันเป้าหมายตอนตามอัตโนมัติ
        private float autoFollowPitch; // มุมก้มเป้าหมายตอนตามอัตโนมัติ
        private float autoFollowSharpness; // ความไวตอนตามอัตโนมัติ
        private float savedTargetDistance; // ระยะซูมก่อนเริ่มตามอัตโนมัติ

        /// <summary>true ขณะ <see cref="BeginAutoFollow"/> ทำงานอยู่</summary>
        public bool IsAutoFollowing => autoFollow; // กำลังตามอัตโนมัติไหม

        /// <summary>
        /// เริ่มตามอัตโนมัติ (ใช้ตอนร่อน): ค่อย ๆ หมุนกล้องเข้าหามุมที่กำหนดด้วย <paramref name="sharpness"/> ต่อวินาที
        /// และถอยไปที่ <paramref name="distance"/> เมตร. เมาส์/จอยยังใช้ได้. <see cref="EndAutoFollow"/> คืนการซูมเดิม.
        /// </summary>
        public void BeginAutoFollow(float yawDegrees, float pitchDegrees, float distance, float sharpness) // เริ่มตามอัตโนมัติ
        {
            if (config == null) return; // ไม่มีค่าตั้งก็ข้าม
            EnsureDistance(); // ตั้งระยะเริ่มถ้ายังไม่ตั้ง
            if (!autoFollow) savedTargetDistance = targetDistance; // จำระยะเดิมครั้งแรก
            autoFollow = true; // เปิดโหมดตามอัตโนมัติ
            autoFollowYaw = yawDegrees; // มุมหันเป้าหมาย
            autoFollowPitch = pitchDegrees; // มุมก้มเป้าหมาย
            autoFollowSharpness = Mathf.Max(0.01f, sharpness); // ความไว (กันศูนย์)
            targetDistance = Mathf.Max(0f, distance); // ระยะเป้าหมาย
        }

        /// <summary>จบการตามอัตโนมัติและคืนระยะซูมเดิม ถ้าไม่ได้ทำงานก็ไม่ทำอะไร</summary>
        public void EndAutoFollow() // จบการตามอัตโนมัติ
        {
            if (!autoFollow) return; // ไม่ได้ตามอยู่ก็ข้าม
            autoFollow = false; // ปิดโหมด
            targetDistance = savedTargetDistance; // คืนระยะเดิม
        }

        /// <summary>เพิ่มการลากนิ้ว (พิกเซล) เข้าไปในมุมกล้อง</summary>
        public void AddTouchLook(Vector2 deltaPixels) // หมุนกล้องด้วยนิ้ว
        {
            if (config == null) return; // ไม่มีค่าตั้งก็ข้าม
            ApplyLook(deltaPixels * config.touchLookSensitivity); // แปลงพิกเซลเป็นองศา
        }

        /// <summary>ซูมตามเมตรที่กำหนด: บวก = ถอยออก, ลบ = เข้าใกล้</summary>
        public void AddZoom(float metres) // ซูมกล้อง
        {
            if (config == null) return; // ไม่มีค่าตั้งก็ข้าม
            EnsureDistance(); // ตั้งระยะเริ่มถ้ายังไม่ตั้ง
            float min = Mathf.Max(0f, Mathf.Min(config.cameraMinDistance, config.cameraMaxDistance)); // ระยะต่ำสุด
            float max = Mathf.Max(config.cameraMinDistance, config.cameraMaxDistance); // ระยะสูงสุด
            float next = Mathf.Clamp(targetDistance + metres, min, max); // ระยะใหม่ในขอบเขต
            if (next < config.firstPersonEnterDistance) next = metres < 0f ? 0f : Mathf.Min(config.firstPersonEnterDistance, max); // ต่ำกว่าเกณฑ์ให้ดีดเข้าบุคคลที่หนึ่งหรือออก
            targetDistance = next; // ตั้งระยะเป้าหมาย
        }

        private void EnsureDistance() // ตั้งระยะเริ่มต้นครั้งเดียว
        {
            if (distanceSet) return; // ตั้งแล้วก็ข้าม
            distanceSet = true; // บันทึกว่าตั้งแล้ว
            targetDistance = config.cameraDistance; // ใช้ระยะเริ่มจากค่าตั้ง
        }

        /// <summary>
        /// เพิ่มการบีบสองนิ้ว: <paramref name="spreadPixels"/> คือระยะห่างนิ้วที่เพิ่มในเฟรมนี้ (ลบเมื่อหุบ).
        /// กางนิ้ว = ซูมเข้า, หุบนิ้ว = ซูมออก.
        /// </summary>
        public void AddPinchZoom(float spreadPixels) // ซูมด้วยสองนิ้ว
        {
            if (config == null || Screen.height <= 0) return; // ไม่มีค่าตั้งหรือจอผิดปกติก็ข้าม
            AddZoom(-spreadPixels / Screen.height * config.pinchZoomPerScreen); // แปลงพิกเซลเป็นเมตร
        }

        private void ApplyLook(Vector2 deltaDegrees) // หมุนกล้องตามองศา
        {
            yaw += deltaDegrees.x; // หันซ้ายขวา
            float minPitch = IsFirstPerson ? config.firstPersonMinPitch : config.cameraMinPitch; // มุมเงยต่ำสุดตามโหมด
            pitch = Mathf.Clamp(pitch - deltaDegrees.y, minPitch, config.cameraMaxPitch); // ก้มเงยในขอบเขต
        }

        private void LateUpdate() // หลัง Update ทุกเฟรม
        {
            if (config == null || target == null) return; // ขาดของก็ข้าม

            if (!initialised) // ตั้งค่าครั้งแรก
            {
                initialised = true; // บันทึกว่าตั้งแล้ว
                yaw = target.eulerAngles.y; // หันตามผู้เล่น
                pitch = config.cameraStartPitch; // มุมก้มเริ่มต้น
                smoothedPivot = target.position + Vector3.up * config.cameraPivotHeight; // จุดหมุนเริ่มต้น
                EnsureDistance(); // ตั้งระยะเริ่ม
                currentDistance = targetDistance; // เริ่มที่ระยะเป้าหมายเลย
                playerRenderers = target.GetComponentsInChildren<Renderer>(true); // เก็บ Renderer ของผู้เล่น
            }

            float dt = Time.deltaTime; // เวลาของเฟรมนี้

            Mouse mouse = Mouse.current; // เมาส์ปัจจุบัน
            if (mouse != null && mouse.rightButton.isPressed) ApplyLook(mouse.delta.ReadValue() * config.mouseLookSensitivity); // กดขวาค้างแล้วหมุนกล้อง

            if (mouse != null) // ล้อเมาส์ (นับตามเครื่องหมายเพราะแต่ละเบราว์เซอร์ให้ค่าต่างกัน)
            {
                float scroll = mouse.scroll.ReadValue().y; // ค่าล้อเมาส์
                if (scroll != 0f) AddZoom(-Mathf.Sign(scroll) * config.scrollZoomStep); // ซูมทีละขั้น
            }

            Gamepad pad = Gamepad.current; // จอยปัจจุบัน
            if (pad != null) ApplyLook(pad.rightStick.ReadValue() * (config.gamepadLookSpeed * dt)); // หมุนกล้องด้วยจอยขวา

            if (autoFollow) // ตามอัตโนมัติตอนร่อน
            {
                float ease = 1f - Mathf.Exp(-autoFollowSharpness * dt); // สัดส่วนการเข้าหา
                yaw = Mathf.LerpAngle(yaw, autoFollowYaw, ease); // หันเข้าหาเป้า
                pitch = Mathf.Lerp(pitch, autoFollowPitch, ease); // ก้มเข้าหาเป้า
            }

            currentDistance = Mathf.Lerp(currentDistance, targetDistance, 1f - Mathf.Exp(-config.zoomSharpness * dt)); // ค่อย ๆ ซูมเข้าหาเป้า
            if (Mathf.Abs(currentDistance - targetDistance) < 0.001f) currentDistance = targetDistance; // ใกล้มากแล้วก็ให้เท่ากันเลย

            float eyeBlend = config.firstPersonEnterDistance > 0f // จุดหมุนขยับจากไหล่ไประดับตาช่วงท้ายของการซูม
                ? 1f - Mathf.Clamp01(currentDistance / config.firstPersonEnterDistance) // ยิ่งใกล้ยิ่งเข้าระดับตา
                : (currentDistance <= 0f ? 1f : 0f); // ไม่มีเกณฑ์ก็ใช้ระดับตาเมื่อระยะศูนย์
            float pivotHeight = Mathf.Lerp(config.cameraPivotHeight, config.firstPersonEyeHeight, eyeBlend); // ความสูงจุดหมุน
            SetModelHidden(currentDistance < config.firstPersonHideDistance); // ซ่อนโมเดลเมื่อใกล้มาก
            if (!IsFirstPerson && pitch < config.cameraMinPitch) pitch = config.cameraMinPitch; // ออกจากบุคคลที่หนึ่งให้มุมเงยกลับในขอบเขต

            Vector3 desiredPivot = target.position + Vector3.up * pivotHeight; // จุดหมุนที่ต้องการ
            float t = 1f - Mathf.Exp(-config.cameraFollowSharpness * dt); // สัดส่วนการตาม
            smoothedPivot = new Vector3(desiredPivot.x, Mathf.Lerp(smoothedPivot.y, desiredPivot.y, t), desiredPivot.z); // ตามแนวราบทันที ทำให้นุ่มแค่ความสูง

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f); // มุมกล้อง
            transform.SetPositionAndRotation(smoothedPivot - rotation * Vector3.forward * currentDistance, rotation); // วางกล้องหลังจุดหมุน
        }

        private void OnDisable() => SetModelHidden(false); // ปิดกล้องแล้วแสดงโมเดลคืน

        private void SetModelHidden(bool hide) // ซ่อน/แสดงโมเดลผู้เล่น (เก็บเงาไว้)
        {
            if (hide == modelHidden) return; // ค่าเดิมก็ข้าม
            modelHidden = hide; // จำค่าใหม่
            foreach (Renderer r in playerRenderers) // วนทุก Renderer
            {
                if (r != null) r.shadowCastingMode = hide ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On; // เหลือแค่เงาหรือแสดงปกติ
            }
        }
    }
}

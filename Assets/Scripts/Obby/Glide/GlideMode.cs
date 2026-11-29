using System; // ใช้ Action สำหรับ event
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// การร่อนของผู้เล่น. ถูกเพิ่มโดย <see cref="GlideZone"/> แรกที่ผู้เล่นเข้าไป แล้วใช้ซ้ำ. ขณะร่อน การเดิน/กระโดด/
    /// แรงโน้มถ่วงของ <see cref="PlayerController"/> ถูกพักไว้ และคอมโพเนนต์นี้ขยับ <see cref="CharacterController"/> เอง:
    /// บินไปหน้าอัตโนมัติ, A/D เลี้ยว, W (หรือกดกระโดดค้าง) ไต่ (ไม่เกินเพดาน), S ดิ่ง, ไม่กดก็ร่วงช้า ๆ.
    /// จบเมื่อแตะพื้น, เข้า <see cref="GlideLandingZone"/>, ชนด้านข้าง หรือเกิดใหม่ (<see cref="PlayerController.TeleportTo"/>).
    /// อินพุตมาจาก <see cref="PlayerController.MoveInput"/>. Implements: story-004 Valley 1 "Canyon glide".
    /// </summary>
    [RequireComponent(typeof(PlayerController))] // ต้องมีตัวควบคุมผู้เล่น
    [RequireComponent(typeof(CharacterController))] // ต้องมี CharacterController
    public sealed class GlideMode : MonoBehaviour // โหมดร่อน
    {
        /// <summary>มุมเชิดของเครื่องร่อนต่อความเร็วแนวตั้ง 1 m/s (องศา, จำกัดด้วยค่าสูงสุดของโซน)</summary>
        private const float PitchDegreesPerSpeed = 4f; // องศาต่อความเร็วแนวตั้ง

        private PlayerController player; // ตัวควบคุมผู้เล่น
        private CharacterController motor; // ตัวขยับตัวละคร
        private ThirdPersonCamera followCamera; // กล้องที่ตาม
        private ObbyLevelManager levelManager; // ตัวคุม checkpoint และการเกิดใหม่
        private GlideZone zone; // โซนที่เริ่มร่อน (เก็บค่าปรับ)
        private Transform glider; // โมเดลเครื่องร่อน

        private Vector3 forward = Vector3.forward; // ทิศบินไปข้างหน้า
        private Vector3 right = Vector3.right; // ทิศขวาของการบิน
        private float ceilingY; // ความสูงเพดาน
        private float forwardSpeed; // ความเร็วไปหน้า
        private float sideSpeed; // ความเร็วด้านข้าง
        private float verticalSpeed; // ความเร็วแนวตั้ง
        private float updraftSpeed; // ความเร็วลมยกของเฟรมนี้
        private float updraftAcceleration; // ความเร่งลมยกของเฟรมนี้

        /// <summary>true ขณะกำลังร่อน</summary>
        public bool RequiresPad => zone != null && zone.LandingApron != null && zone.LandingPad != null; // ช่วงร่อนนี้ต้องลงบนแท่นเท่านั้นไหม

        public bool IsGliding { get; private set; } // กำลังร่อนไหม

        /// <summary>ความเร็วร่อนในโลก (ศูนย์เมื่อไม่ได้ร่อน)</summary>
        public Vector3 Velocity => IsGliding ? forward * forwardSpeed + right * sideSpeed + Vector3.up * verticalSpeed : Vector3.zero; // รวมความเร็วทุกแกน

        /// <summary>โมเดลเครื่องร่อนขณะร่อน (จุดกำเนิดอยู่กลางเสาจับ แกน X ไปทางเสา) ไม่งั้น null</summary>
        public Transform Glider => IsGliding ? glider : null; // ส่งเครื่องร่อนเฉพาะตอนร่อน

        /// <summary>ความสูงเท้าที่ร่อนขึ้นไม่เกิน</summary>
        public float CeilingY => ceilingY; // เพดานของการร่อนนี้

        /// <summary>เกิดเมื่อเริ่มร่อน</summary>
        public event Action GlideStarted; // แจ้งว่าเริ่มร่อน

        /// <summary>เกิดเมื่อจบการร่อน; true ถ้าจบด้วยการลงจอด</summary>
        public event Action<bool> GlideEnded; // แจ้งว่าจบการร่อน

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            player = GetComponent<PlayerController>(); // เก็บตัวควบคุม
            motor = GetComponent<CharacterController>(); // เก็บตัวขยับ
            levelManager = FindFirstObjectByType<ObbyLevelManager>(); // หา checkpoint manager ของฉาก
        }

        private void OnEnable() // เปิดใช้งาน
        {
            if (player != null) player.Teleported += OnTeleported; // ฟังตอนผู้เล่นถูกย้าย
            if (levelManager != null) levelManager.CheckpointReached += OnCheckpointReached; // จบร่อนทุกครั้งที่ผ่าน checkpoint
        }

        private void OnDisable() // ปิดใช้งาน
        {
            if (player != null) player.Teleported -= OnTeleported; // เลิกฟัง
            if (levelManager != null) levelManager.CheckpointReached -= OnCheckpointReached; // เลิกฟัง checkpoint
            End(false); // หยุดร่อน
        }

        /// <summary>เริ่มร่อนด้วยค่าของ <paramref name="from"/>. ไม่ทำงานถ้าร่อนอยู่หรือควบคุมไม่ได้. คืน true เมื่อเริ่มได้</summary>
        public bool Begin(GlideZone from) // เริ่มร่อน
        {
            if (IsGliding || from == null || player == null || !player.ControlEnabled) return false; // เริ่มไม่ได้

            zone = from; // จำโซน
            forward = from.transform.forward; // ทิศของโซน
            forward.y = 0f; // ตัดแนวตั้งออก
            if (forward.sqrMagnitude < 0.0001f) forward = Vector3.forward; // กันทิศเป็นศูนย์
            forward.Normalize(); // ทำให้ยาว 1
            right = new Vector3(forward.z, 0f, -forward.x); // ทิศขวาตั้งฉาก
            ceilingY = from.CeilingY; // ตั้งเพดาน

            Vector3 v = player.Velocity; // ความเร็วผู้เล่นตอนเข้า
            forwardSpeed = Mathf.Clamp(Vector3.Dot(v, forward), from.EntryForwardSpeed, Mathf.Max(from.EntryForwardSpeed, from.DiveForwardSpeed)); // ความเร็วไปหน้าเริ่มต้น
            sideSpeed = Mathf.Clamp(Vector3.Dot(v, right), -from.SteerSpeed, from.SteerSpeed); // ความเร็วข้างเริ่มต้น
            verticalSpeed = Mathf.Clamp(v.y, -from.DiveSpeed, from.MaxEntryClimbSpeed); // ความเร็วแนวตั้งเริ่มต้น
            ClearUpdraft(); // ล้างลมยก

            player.SuspendMovement(); // พักการเดินปกติ
            IsGliding = true; // เริ่มร่อน
            WeatherForSale.Audio.GameAudio.PlayGlide(); // เสียงลมตอนกางเครื่องร่อน
            AttachGlider(from.GliderVisual, from.GliderOffset); // แสดงเครื่องร่อน

            if (followCamera == null && Camera.main != null) Camera.main.TryGetComponent(out followCamera); // หากล้องหลัก
            if (followCamera != null) // มีกล้องก็ให้ตามอัตโนมัติ
            {
                float yaw = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg; // มุมของทิศบิน
                followCamera.BeginAutoFollow(yaw, from.CameraPitch, from.CameraDistance, from.CameraSharpness); // เริ่มให้กล้องตาม
            }

            GlideStarted?.Invoke(); // แจ้งว่าเริ่มร่อน
            return true; // เริ่มสำเร็จ
        }

        /// <summary>
        /// จบการร่อนและคืนการควบคุมให้ <see cref="PlayerController"/>. ลงจอดจะเก็บความเร็วแนวราบบางส่วน
        /// (<see cref="GlideZone.LandingSpeedKeep"/>); ชนจะตกตรงลง. ไม่ได้ร่อนก็ไม่ทำอะไร.
        /// </summary>
        public void End(bool landed) // จบการร่อน
        {
            if (!IsGliding) return; // ไม่ได้ร่อนก็ข้าม
            IsGliding = false; // หยุดร่อน

            Vector3 horizontal = forward * forwardSpeed + right * sideSpeed; // ความเร็วแนวราบ
            float keep = zone != null ? zone.LandingSpeedKeep : 0.5f; // สัดส่วนที่เก็บ
            Vector3 handover = (landed ? horizontal * keep : Vector3.zero) + Vector3.up * Mathf.Min(verticalSpeed, 0f); // ความเร็วที่ส่งต่อ
            if (player != null && player.MovementSuspended) player.ResumeMovement(handover); // คืนการเดิน (หลังเกิดใหม่ถูกคืนไปแล้ว)

            if (glider != null) // มีเครื่องร่อน
            {
                glider.localRotation = Quaternion.identity; // รีเซ็ตมุม
                glider.gameObject.SetActive(false); // ซ่อน
            }
            if (followCamera != null) followCamera.EndAutoFollow(); // กล้องกลับปกติ

            zone = null; // ลืมโซน
            forwardSpeed = 0f; // ล้างความเร็วไปหน้า
            sideSpeed = 0f; // ล้างความเร็วข้าง
            verticalSpeed = 0f; // ล้างความเร็วแนวตั้ง
            ClearUpdraft(); // ล้างลมยก
            GlideEnded?.Invoke(landed); // แจ้งว่าจบการร่อน
        }

        /// <summary>
        /// ยกเครื่องร่อนเฉพาะการอัปเดตครั้งถัดไป (เสาลม): ต้องเรียกทุกเฟรม. ความเร็วแนวตั้งถูกดึงเข้าหา
        /// <paramref name="upSpeed"/> ด้วย <paramref name="acceleration"/>. เพดานยังชนะเสมอ.
        /// </summary>
        public void AddUpdraft(float upSpeed, float acceleration) // เพิ่มลมยก
        {
            if (!IsGliding) return; // ไม่ได้ร่อนก็ข้าม
            updraftSpeed = Mathf.Max(updraftSpeed, upSpeed); // ใช้ค่าที่แรงที่สุด
            updraftAcceleration = Mathf.Max(updraftAcceleration, acceleration); // ใช้ความเร่งที่สูงที่สุด
        }

        private void ClearUpdraft() // ล้างลมยก
        {
            updraftSpeed = 0f; // ไม่มีลมยก
            updraftAcceleration = 0f; // ไม่มีความเร่งลม
        }

        private void OnTeleported() => End(false); // ถูกย้าย (เกิดใหม่) ก็หยุดร่อน

        private void OnCheckpointReached(Checkpoint checkpoint) // บินถึง checkpoint แล้วจบร่อน
        {
            if (IsGliding) End(true); // หยุดบินและคืนการควบคุมให้เดินต่อ
        }

        private void Update() // ทุกเฟรม
        {
            if (!IsGliding) return; // ไม่ได้ร่อนก็ข้าม
            if (zone == null) // โซนหาย
            {
                End(false); // หยุดร่อน
                return; // จบ
            }

            float dt = Time.deltaTime; // เวลาของเฟรมนี้
            if (dt <= 0f) return; // เกมหยุดอยู่ก็ข้าม

            if (!player.ControlEnabled) // ด่านจบ: ลอยนิ่งรอเปลี่ยนฉาก
            {
                player.ReportSuspendedVelocity(Vector3.zero); // แจ้งว่าไม่เคลื่อนที่
                ClearUpdraft(); // ล้างลมยก
                return; // จบ
            }

            Vector2 input = player.MoveInput; // อินพุตการเคลื่อนที่

            sideSpeed = Mathf.MoveTowards(sideSpeed, input.x * zone.SteerSpeed, zone.SteerAcceleration * dt); // A/D เลี้ยวซ้ายขวา

            float y = transform.position.y; // ความสูงตอนนี้
            float climbRoom = Mathf.Clamp01((ceilingY - y) / Mathf.Max(0.01f, zone.CeilingSoftBand)); // ใกล้เพดานแรงไต่ยิ่งน้อย
            float lift = !WeatherForSale.UI.DeviceKind.IsTouchDevice && player.JumpHeld ? 1f : input.y; // กดกระโดดค้างเท่ากับไต่เต็มที่
            float targetVertical = lift >= 0f // ความเร็วแนวตั้งเป้าหมาย
                ? Mathf.Lerp(-zone.SinkSpeed, zone.ClimbSpeed * 1.1f * climbRoom, Mathf.Sqrt(lift)) // ไต่ขึ้น
                : Mathf.Lerp(-zone.SinkSpeed, -zone.DiveSpeed, -lift); // ดิ่งลง
            float verticalAccel = zone.VerticalAcceleration; // ความเร่งแนวตั้ง
            if (updraftSpeed > 0f) // อยู่ในเสาลม
            {
                targetVertical = Mathf.Max(targetVertical, updraftSpeed); // ลมดันขึ้น
                verticalAccel = Mathf.Max(verticalAccel, updraftAcceleration); // ใช้ความเร่งที่แรงกว่า
            }
            if (y > ceilingY) targetVertical = Mathf.Min(targetVertical, -zone.CeilingPushSpeed); // เหนือเพดานถูกกดลง
            ClearUpdraft(); // ลมยกใช้แค่เฟรมเดียว
            verticalSpeed = Mathf.MoveTowards(verticalSpeed, targetVertical, verticalAccel * dt); // ปรับความเร็วแนวตั้ง

            float climbBlend = Mathf.Clamp01(verticalSpeed / Mathf.Max(0.01f, zone.ClimbSpeed)); // ไต่มากแค่ไหน
            float diveBlend = Mathf.Clamp01((-verticalSpeed - zone.SinkSpeed) / Mathf.Max(0.01f, zone.DiveSpeed - zone.SinkSpeed)); // ดิ่งมากแค่ไหน
            float targetForward = zone.CruiseSpeed // ความเร็วไปหน้าเป้าหมาย
                                  + (zone.ClimbForwardSpeed - zone.CruiseSpeed) * climbBlend // ไต่แล้วช้าลง
                                  + (zone.DiveForwardSpeed - zone.CruiseSpeed) * diveBlend; // ดิ่งแล้วเร็วขึ้น
            forwardSpeed = Mathf.MoveTowards(forwardSpeed, targetForward, zone.ForwardAcceleration * dt); // ปรับความเร็วไปหน้า

            Vector3 velocity = forward * forwardSpeed + right * sideSpeed + Vector3.up * verticalSpeed; // ความเร็วรวม
            CollisionFlags flags = motor.Move(velocity * dt); // ขยับตัวละคร
            if (!IsGliding) return; // ระหว่างขยับอาจจบการร่อนไปแล้ว

            if (RequiresPad) // ร่อนช่วงสุดท้าย: ห้ามบินออกนอกด่าน
            {
                Bounds apron = zone.LandingApron.bounds; // ขอบเขตพื้นก่อนเส้นชัย
                Bounds pad = zone.LandingPad.bounds; // ขอบเขตแท่นเส้นชัย
                Vector3 p = transform.position; // ตำแหน่งผู้เล่น
                bool onCourse = p.x >= apron.min.x && p.x <= apron.max.x; // อยู่ในแนวกว้างของด่าน
                bool atLanding = p.z >= apron.min.z && p.z <= pad.max.z && onCourse; // อยู่เหนือจุดลงจอด
                if (p.z > pad.max.z || (p.z >= apron.min.z && !onCourse) // เลยเส้นชัย หรือออกข้างด่าน
                    || ((flags & CollisionFlags.Sides) != 0) // หรือชนกำแพงด้านข้าง
                    || ((flags & CollisionFlags.Below) != 0 && (!atLanding || p.y < apron.max.y - motor.skinWidth))) // หรือลงพื้นที่ไม่ใช่แท่น
                {
                    End(false); // หยุดร่อน
                    FindFirstObjectByType<ObbyLevelManager>()?.OnPlayerFell(); // นับเป็นตก กลับเช็กพอยต์
                    return; // จบเฟรมนี้
                }
            }
            player.ReportSuspendedVelocity(velocity); // แจ้งความเร็วให้ผู้เล่น
            Face(velocity, dt); // หันตัวตามทิศบิน
            PoseGlider(); // เอียงเครื่องร่อน

            if ((flags & CollisionFlags.Below) != 0) // แตะพื้นด้านล่าง
            {
                End(true); // ลงจอด
                return; // จบ
            }
            if ((flags & CollisionFlags.Sides) != 0) End(false); // ชนผนังด้านข้าง: ร่วงลง
        }

        private void Face(Vector3 velocity, float dt) // หันตัวผู้เล่นตามทิศบิน
        {
            var flat = new Vector3(velocity.x, 0f, velocity.z); // ทิศแนวราบ
            if (flat.sqrMagnitude < 0.01f) return; // ช้ามากก็ไม่หัน
            Quaternion target = Quaternion.LookRotation(flat, Vector3.up); // มุมที่ต้องการ
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, zone.TurnSpeedDegrees * dt); // ค่อย ๆ หัน
        }

        private void PoseGlider() // เอียงและเชิดเครื่องร่อน
        {
            if (glider == null) return; // ไม่มีเครื่องร่อนก็ข้าม
            float steer = zone.SteerSpeed > 0.01f ? sideSpeed / zone.SteerSpeed : 0f; // สัดส่วนการเลี้ยว
            float roll = -steer * zone.MaxBankDegrees; // มุมเอียง
            float pitch = Mathf.Clamp(-verticalSpeed * PitchDegreesPerSpeed, -zone.MaxPitchDegrees, zone.MaxPitchDegrees); // มุมเชิด
            glider.localRotation = Quaternion.Euler(pitch, 0f, roll); // ตั้งมุมเครื่องร่อน
        }

        private void AttachGlider(Transform visual, Vector3 offset) // ติดเครื่องร่อนเข้ากับผู้เล่น
        {
            if (glider != null && glider != visual) glider.gameObject.SetActive(false); // ซ่อนอันเก่าถ้าเปลี่ยน
            glider = visual; // ใช้อันใหม่
            if (glider == null) return; // ไม่มีโมเดลก็จบ
            glider.SetParent(transform, false); // ให้เป็นลูกของผู้เล่น
            glider.localPosition = offset; // วางตำแหน่ง
            glider.localRotation = Quaternion.identity; // รีเซ็ตมุม
            glider.gameObject.SetActive(true); // แสดง
        }
    }
}

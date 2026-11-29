using UnityEngine; // ใช้คลาสของ Unity
using UnityEngine.InputSystem; // ใช้ระบบอินพุตใหม่

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ตัวควบคุมผู้เล่นบุคคลที่สามของ obby: เดินและกระโดดตามทิศกล้องบน <see cref="CharacterController"/>.
    /// อ่านคีย์บอร์ด/จอยผ่าน Input System และรับอินพุตเสมือน (ทัชสกรีน) ผ่าน <see cref="SetVirtualMove"/>
    /// และ <see cref="RequestJump"/> จึงใช้ตัวควบคุมเดียวกัน. Implements: design/game-brief.md Controls, story-001 criterion 1.
    /// </summary>
    [RequireComponent(typeof(CharacterController))] // ต้องมี CharacterController
    public sealed class PlayerController : MonoBehaviour // ตัวควบคุมผู้เล่น
    {
        [SerializeField, Tooltip("Tunable movement values.")] // ค่าการเคลื่อนที่
        private ObbyLevelConfig config; // ไฟล์ตั้งค่าด่าน

        [SerializeField, Tooltip("Camera whose yaw defines 'forward'. Only its horizontal facing is used.")] // กล้องที่กำหนดทิศหน้า
        private Transform cameraReference; // กล้องอ้างอิง

        [SerializeField, Min(0f), Tooltip("Safety limit, metres per frame: if the surface under the player moves further than this in one frame (a platform snapping back), the carry is skipped.")] // ระยะพาสูงสุด
        private float maxCarryDistance = 2f; // ถ้าแท่นขยับเกินนี้ในเฟรมเดียวจะไม่พาไป

        [SerializeField, Range(0f, 1f), Tooltip("A contact counts as ground when its normal points up at least this much (1 = flat floor only).")] // เกณฑ์พื้น
        private float groundNormalMinY = 0.5f; // normal ชี้ขึ้นอย่างน้อยเท่านี้ถึงนับว่าพื้น

        [Header("Slippery slopes")] // หมวดเนินลื่น
        [SerializeField, Min(0f), Tooltip("Multiplier on the downhill pull on a tilted slippery surface. The pull is gravity projected on the slope, times (1 - Traction). 0 = no sliding.")] // แรงดึงลงเนิน
        private float slideGravityScale = 1f; // ตัวคูณแรงไถลลงเนิน

        [SerializeField, Min(0.1f), Tooltip("Drag on the slide, per second. Standing still, the player slides down at (downhill pull / drag); running uphill nets moveSpeed minus that.")] // แรงต้านการไถล
        private float slideDrag = 2f; // แรงต้านต่อวินาที

        [SerializeField, Range(0f, 45f), Tooltip("Surfaces tilted less than this many degrees count as flat (no slide).")] // มุมขั้นต่ำ
        private float slideMinAngle = 3f; // เอียงน้อยกว่านี้นับว่าเรียบ

        private const float SlopeProbeHeight = 0.5f; // ยิง ray จากเหนือเท้าเท่านี้
        private const float SlopeProbeDepth = 0.4f; // ยิงลงต่ำกว่าเท้าเท่านี้

        private CharacterController characterController; // ตัวขยับตัวละคร
        private InputAction moveAction; // action เดิน
        private InputAction jumpAction; // action กระโดด

        private Vector2 virtualMove; // ค่าจอยบนจอ
        private bool virtualJumpHeld; // ปุ่มกระโดดบนจอถูกกดค้างไหม
        private float horizontalSpeedX; // ความเร็วแกน X
        private float horizontalSpeedZ; // ความเร็วแกน Z
        private float verticalSpeed; // ความเร็วแนวตั้ง
        private float timeSinceGrounded = float.MaxValue; // เวลาตั้งแต่ออกจากพื้น
        private float jumpBufferRemaining; // เวลาที่ยังจำปุ่มกระโดดอยู่

        private RideableSurface surface; // พื้นที่ยืนอยู่ตอนนี้
        private Transform carrier; // transform ของพื้นที่พาไป
        private Vector3 carrierLocalPoint; // ตำแหน่งผู้เล่นในพิกัดของพื้น
        private RideableSurface groundSurfaceHit; // พื้นที่ชนในการขยับครั้งนี้
        private Collider lastGroundCollider; // collider พื้นล่าสุด (cache)
        private RideableSurface lastGroundSurface; // RideableSurface ของ collider ล่าสุด
        private Vector3 externalVelocity; // แรงผลักภายนอกของเฟรมนี้ (ลม)
        private float pendingLiftAcceleration; // แรงยกของเฟรมนี้ (ช่องลม)
        private float pendingLiftMaxSpeed; // ความเร็วขึ้นสูงสุดของแรงยก

        private Vector3 slideVelocity; // ความเร็วไถลลงเนินลื่น (ศูนย์บนพื้นอื่น)

        /// <summary><see cref="RideableSurface"/> ที่ยืนอยู่ หรือ null (พื้นนิ่งหรือลอยอยู่)</summary>
        public RideableSurface CurrentSurface => surface; // พื้นปัจจุบัน

        /// <summary>false = ไม่รับอินพุตและยืนนิ่ง (แพ้ / ผ่านด่าน)</summary>
        public bool ControlEnabled { get; set; } = true; // ควบคุมได้ไหม

        /// <summary>true ถ้าแตะพื้นตอนจบการอัปเดตล่าสุด</summary>
        public bool IsGrounded { get; private set; } // อยู่บนพื้นไหม

        /// <summary>ความเร็วในโลก (m/s) จากการอัปเดตล่าสุด (การเดินเอง + การไถล)</summary>
        public Vector3 Velocity => new Vector3(horizontalSpeedX + slideVelocity.x, verticalSpeed, horizontalSpeedZ + slideVelocity.z); // ความเร็วรวม

        /// <summary>ความเร็วสูงสุดจาก config ใช้ปรับ <see cref="Velocity"/> สำหรับแอนิเมชัน</summary>
        public float MaxMoveSpeed => config != null ? config.moveSpeed : 1f; // ความเร็ววิ่งสูงสุด

        /// <summary>เกิดในเฟรมที่เริ่มกระโดดจริง</summary>
        public event System.Action Jumped; // แจ้งว่ากระโดด

        /// <summary>true ขณะคอมโพเนนต์อื่น (<see cref="GlideMode"/>) ขยับผู้เล่นอยู่. ดู <see cref="SuspendMovement"/> / <see cref="ResumeMovement"/></summary>
        public bool MovementSuspended { get; private set; } // การเดินถูกพักไหม

        /// <summary>เกิดตอนจบ <see cref="TeleportTo"/> (เกิดใหม่) ทุกครั้ง</summary>
        public event System.Action Teleported; // แจ้งว่าถูกย้าย

        /// <summary>อินพุตเดินปัจจุบัน (WASD, ลูกศร, จอยซ้าย + จอยบนจอ): x = ขวา, y = หน้า, ยาว 0..1. ศูนย์เมื่อควบคุมไม่ได้</summary>
        public Vector2 MoveInput => !ControlEnabled || moveAction == null ? Vector2.zero : Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>() + virtualMove, 1f); // รวมอินพุตทุกแหล่ง

        /// <summary>true ขณะกดปุ่มกระโดด (คีย์/จอย/บนจอ) ค้าง; false เมื่อควบคุมไม่ได้</summary>
        public bool JumpHeld => ControlEnabled && ((jumpAction != null && jumpAction.IsPressed()) || virtualJumpHeld); // กดกระโดดค้างไหม

        /// <summary>ตั้งว่าปุ่มกระโดดบนจอถูกกดค้างไหม</summary>
        public void SetVirtualJumpHeld(bool held) => virtualJumpHeld = held; // จำสถานะปุ่มบนจอ

        /// <summary>ส่งการเคลื่อนที่ให้คอมโพเนนต์อื่นจนกว่า <see cref="ResumeMovement"/> (หรือเกิดใหม่): ออกจากพื้นและนับว่าลอย</summary>
        public void SuspendMovement() // พักการเดิน
        {
            if (MovementSuspended) return; // พักอยู่แล้วก็ข้าม
            MovementSuspended = true; // บันทึกว่าพัก
            SetSurface(null); // ออกจากพื้น
            IsGrounded = false; // นับว่าลอย
            slideVelocity = Vector3.zero; // ล้างการไถล
            externalVelocity = Vector3.zero; // ล้างแรงผลัก
            timeSinceGrounded = float.MaxValue; // ไม่มี coyote time
            jumpBufferRemaining = 0f; // ล้างปุ่มกระโดดที่จำไว้
        }

        /// <summary>รับการเคลื่อนที่กลับหลัง <see cref="SuspendMovement"/> เริ่มจาก <paramref name="velocity"/> (m/s)</summary>
        public void ResumeMovement(Vector3 velocity) // คืนการเดิน
        {
            MovementSuspended = false; // เลิกพัก
            SetSpeeds(velocity); // ตั้งความเร็วเริ่ม
            timeSinceGrounded = float.MaxValue; // ห้ามกระโดด coyote ออกจากการร่อน
            jumpBufferRemaining = 0f; // ล้างปุ่มกระโดดที่จำไว้
        }

        /// <summary>ขณะพักการเดิน ตั้งค่าที่ <see cref="Velocity"/> รายงาน (ใช้กับแอนิเมชัน)</summary>
        public void ReportSuspendedVelocity(Vector3 velocity) // รายงานความเร็วตอนพัก
        {
            if (MovementSuspended) SetSpeeds(velocity); // ตั้งเฉพาะตอนพักอยู่
        }

        private void SetSpeeds(Vector3 velocity) // ตั้งความเร็วทั้งสามแกน
        {
            horizontalSpeedX = velocity.x; // แกน X
            horizontalSpeedZ = velocity.z; // แกน Z
            verticalSpeed = velocity.y; // แนวตั้ง
        }

        /// <summary>ใส่ config และกล้องเมื่อสร้างผู้เล่นจากโค้ด (ไม่จำเป็นถ้าตั้งใน Inspector แล้ว)</summary>
        public void Initialize(ObbyLevelConfig levelConfig, Transform cameraTransform) // ตั้งค่าจากโค้ด
        {
            config = levelConfig; // ตั้ง config
            cameraReference = cameraTransform; // ตั้งกล้อง
        }

        /// <summary>ตั้งค่าจอยบนจอ (x = ขวา, y = หน้า, ยาว 0..1). ส่งศูนย์เมื่อปล่อย</summary>
        public void SetVirtualMove(Vector2 value) => virtualMove = Vector2.ClampMagnitude(value, 1f); // จำค่าจอยบนจอ

        /// <summary>สั่งกระโดดเหมือนเพิ่งกดปุ่ม (ปุ่มบนจอ)</summary>
        public void RequestJump() // ขอกระโดด
        {
            if (config != null) jumpBufferRemaining = config.jumpBufferTime; // จำปุ่มกระโดดไว้
        }

        /// <summary>
        /// เปลี่ยนความเร็วทันที (แท่นเด้ง). แนวราบบวกเพิ่มเข้าไป; แนวตั้งที่ไม่ใช่ศูนย์แทนที่ความเร็วเดิม
        /// และถ้าขึ้นจะยกผู้เล่นออกจากพื้นโดยไม่มี coyote time.
        /// </summary>
        public void Launch(Vector3 velocity) // ดีดผู้เล่น
        {
            horizontalSpeedX += velocity.x; // เพิ่มความเร็ว X
            horizontalSpeedZ += velocity.z; // เพิ่มความเร็ว Z
            if (Mathf.Approximately(velocity.y, 0f)) return; // ไม่มีแนวตั้งก็จบ

            verticalSpeed = velocity.y; // แทนที่ความเร็วแนวตั้ง
            if (velocity.y > 0f) // ดีดขึ้น
            {
                IsGrounded = false; // ออกจากพื้น
                timeSinceGrounded = float.MaxValue; // ไม่มี coyote time
                jumpBufferRemaining = 0f; // ล้างปุ่มกระโดด
                Jumped?.Invoke(); // เล่นท่ากระโดดตอนเด้งด้วย
            }
        }

        /// <summary>เพิ่มความเร็วลอย (m/s) สำหรับการขยับครั้งถัดไปเท่านั้น: เรียกทุกเฟรมขณะมีผล (ลม). ไม่เปลี่ยนความเร็วของผู้เล่นเอง</summary>
        public void AddExternalVelocity(Vector3 velocity) => externalVelocity += velocity; // สะสมแรงผลัก

        /// <summary>
        /// เพิ่มความเร่งขึ้นสำหรับการอัปเดตครั้งถัดไปเท่านั้น (ช่องลม): เรียกทุกเฟรม. บวกบนแรงโน้มถ่วง จึงต้องมากกว่า
        /// แรงโน้มถ่วงถึงจะยก; ไม่ดันความเร็วขึ้นเกิน <paramref name="maxUpSpeed"/>.
        /// </summary>
        public void AddLift(float acceleration, float maxUpSpeed) // เพิ่มแรงยก
        {
            pendingLiftAcceleration = Mathf.Max(pendingLiftAcceleration, acceleration); // ใช้ค่าที่แรงที่สุด
            pendingLiftMaxSpeed = Mathf.Max(pendingLiftMaxSpeed, maxUpSpeed); // ใช้เพดานที่สูงที่สุด
        }

        /// <summary>ย้ายผู้เล่นไปตำแหน่งและทิศที่กำหนดทันที ล้างโมเมนตัมทั้งหมด. ใช้ตอนเกิดใหม่ ไม่แตะตัวจับเวลา</summary>
        public void TeleportTo(Vector3 position, float yawDegrees) // วาร์ปผู้เล่น
        {
            SetSurface(null); // ออกจากพื้น
            externalVelocity = Vector3.zero; // ล้างแรงผลัก
            slideVelocity = Vector3.zero; // ล้างการไถล

            characterController.enabled = false; // ปิดก่อน เพราะ CharacterController จะทับการย้าย transform
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yawDegrees, 0f)); // ย้ายและหมุน
            characterController.enabled = true; // เปิดกลับ

            horizontalSpeedX = 0f; // ล้างความเร็ว X
            horizontalSpeedZ = 0f; // ล้างความเร็ว Z
            verticalSpeed = 0f; // ล้างความเร็วแนวตั้ง
            jumpBufferRemaining = 0f; // ล้างปุ่มกระโดด
            timeSinceGrounded = float.MaxValue; // ไม่มี coyote time

            MovementSuspended = false; // เกิดใหม่จบโหมดภายนอก (ร่อน) เสมอ
            Teleported?.Invoke(); // แจ้งว่าถูกย้าย
        }

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            characterController = GetComponent<CharacterController>(); // เก็บ CharacterController

            moveAction = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2"); // สร้าง action เดิน
            moveAction.AddCompositeBinding("2DVector") // ผูกปุ่ม WASD
                .With("Up", "<Keyboard>/w") // W ขึ้น
                .With("Down", "<Keyboard>/s") // S ลง
                .With("Left", "<Keyboard>/a") // A ซ้าย
                .With("Right", "<Keyboard>/d"); // D ขวา
            moveAction.AddCompositeBinding("2DVector") // ผูกปุ่มลูกศร
                .With("Up", "<Keyboard>/upArrow") // ลูกศรขึ้น
                .With("Down", "<Keyboard>/downArrow") // ลูกศรลง
                .With("Left", "<Keyboard>/leftArrow") // ลูกศรซ้าย
                .With("Right", "<Keyboard>/rightArrow"); // ลูกศรขวา
            moveAction.AddBinding("<Gamepad>/leftStick"); // จอยซ้าย

            jumpAction = new InputAction("Jump", InputActionType.Button); // สร้าง action กระโดด
            jumpAction.AddBinding("<Keyboard>/space"); // ปุ่ม Space
            jumpAction.AddBinding("<Gamepad>/buttonSouth"); // ปุ่มล่างของจอย
        }

        private void OnEnable() // เปิดใช้งาน
        {
            moveAction.Enable(); // เปิดอินพุตเดิน
            jumpAction.Enable(); // เปิดอินพุตกระโดด
        }

        private void OnDisable() // ปิดใช้งาน
        {
            SetSurface(null); // ออกจากพื้น
            moveAction.Disable(); // ปิดอินพุตเดิน
            jumpAction.Disable(); // ปิดอินพุตกระโดด
        }

        private void OnControllerColliderHit(ControllerColliderHit hit) // ชนอะไรระหว่างขยับ
        {
            if (hit.normal.y < groundNormalMinY)
            {
                Vector3 horizontalMotion = Vector3.ProjectOnPlane(hit.moveDirection, Vector3.up);
                if (horizontalMotion.sqrMagnitude > 0.01f)
                    WeatherForSale.Audio.GameAudio.PlayObstacleHit(hit.point); // กระแทกด้านข้าง ไม่ใช้ความเร็วตกลงมาตัดสิน
                return; // ไม่ใช่พื้น
            }

            Collider ground = hit.collider; // collider ที่เหยียบ
            if (ground != lastGroundCollider) // เปลี่ยน collider ใหม่
            {
                lastGroundCollider = ground; // จำ collider
                lastGroundSurface = ground != null ? ground.GetComponentInParent<RideableSurface>() : null; // หา RideableSurface ครั้งเดียว
            }
            if (lastGroundSurface != null) groundSurfaceHit = lastGroundSurface; // บันทึกพื้นที่เหยียบ
        }

        /// <summary>เปลี่ยนพื้นที่ขี่อยู่ แจ้งพื้นเก่าและใหม่ แล้วจำจุดพาใหม่</summary>
        private void SetSurface(RideableSurface next) // ตั้งพื้นที่ยืน
        {
            if (next != surface) // เปลี่ยนพื้น
            {
                RideableSurface previous = surface; // พื้นเก่า
                surface = next; // พื้นใหม่
                if (previous != null) previous.SetRider(null); // บอกพื้นเก่าว่าออกแล้ว
                if (next != null) next.SetRider(this); // บอกพื้นใหม่ว่ามาแล้ว
            }

            carrier = surface != null ? surface.transform : null; // transform ที่พาไป
            if (carrier != null) carrierLocalPoint = carrier.InverseTransformPoint(transform.position); // จำตำแหน่งในพิกัดพื้น
        }

        /// <summary>
        /// normal ของพื้นใต้ผู้เล่น ถ้าเป็นพื้นเดียวกับที่ยืนและเอียงระหว่าง <see cref="slideMinAngle"/> กับขีดจำกัดที่เดินได้.
        /// ใช้ ray (ไม่ใช่ contact normal) จึงยืนขอบแท่นแล้วไม่นับเป็นเนิน.
        /// </summary>
        private bool TryGetSlopeNormal(out Vector3 normal) // หา normal ของเนิน
        {
            normal = Vector3.up; // ค่าเริ่มต้นคือพื้นเรียบ
            Vector3 origin = transform.position + Vector3.up * SlopeProbeHeight; // จุดยิงอยู่ในแคปซูล (ray ไม่ชนตัวเอง)
            if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, SlopeProbeHeight + SlopeProbeDepth, // ยิง ray ลง
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return false; // ไม่โดนอะไรก็ไม่ใช่เนิน

            RideableSurface hitSurface = hit.collider == lastGroundCollider ? lastGroundSurface : hit.collider.GetComponentInParent<RideableSurface>(); // พื้นที่ ray โดน
            if (hitSurface != surface) return false; // ไม่ใช่พื้นที่ยืนอยู่
            if (hit.normal.y < groundNormalMinY || hit.normal.y > Mathf.Cos(slideMinAngle * Mathf.Deg2Rad)) return false; // ชันเกินหรือเรียบเกิน
            normal = hit.normal; // ส่ง normal ของเนิน
            return true; // เป็นเนิน
        }

        private void OnDestroy() // ถูกทำลาย
        {
            moveAction?.Dispose(); // คืนทรัพยากร action เดิน
            jumpAction?.Dispose(); // คืนทรัพยากร action กระโดด
        }

        private void Update() // ทุกเฟรม
        {
            if (config == null) return; // ไม่มีค่าตั้งก็ข้าม

            if (MovementSuspended) // คอมโพเนนต์อื่น (ร่อน) ขยับอยู่: ทิ้งแรงรายเฟรมไม่ให้สะสม
            {
                externalVelocity = Vector3.zero; // ล้างแรงผลัก
                pendingLiftAcceleration = 0f; // ล้างแรงยก
                pendingLiftMaxSpeed = 0f; // ล้างเพดานแรงยก
                jumpBufferRemaining = 0f; // ล้างปุ่มกระโดด
                return; // จบเฟรม
            }

            float dt = Time.deltaTime; // เวลาของเฟรมนี้

            Vector2 input = Vector2.zero; // อินพุตเดิน
            if (ControlEnabled) // ควบคุมได้
            {
                input = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>() + virtualMove, 1f); // รวมคีย์บอร์ด/จอย/จอยบนจอ
                if (jumpAction.WasPressedThisFrame()) jumpBufferRemaining = config.jumpBufferTime; // จำการกดกระโดด
            }
            else jumpBufferRemaining = 0f; // ควบคุมไม่ได้ก็ล้างปุ่มกระโดด

            Vector3 moveDir = Vector3.zero; // ทิศเดินแนวราบตามกล้อง
            if (input.sqrMagnitude > 0.0001f) // มีอินพุต
            {
                Vector3 forward = cameraReference != null ? cameraReference.forward : transform.forward; // ทิศหน้าของกล้อง
                forward.y = 0f; // ตัดแนวตั้ง
                if (forward.sqrMagnitude < 0.0001f) forward = Vector3.forward; // กันทิศเป็นศูนย์
                forward.Normalize(); // ทำให้ยาว 1
                Vector3 right = new Vector3(forward.z, 0f, -forward.x); // ทิศขวา
                moveDir = forward * input.y + right * input.x; // ทิศเดินรวม
            }

            float slopeStick = 0f; // แรงกดเพิ่มบนเนิน
            if (IsGrounded && surface != null && surface.Traction < 1f && TryGetSlopeNormal(out Vector3 slopeNormal)) // อยู่บนเนินลื่น: แรงโน้มถ่วงดึงลงเนิน
            {
                float pull = config.gravity * slideGravityScale * (1f - surface.Traction) * slopeNormal.y; // แรงดึงลงเนิน
                slideVelocity += new Vector3(slopeNormal.x, 0f, slopeNormal.z) * (pull * dt); // เร่งการไถล
                slideVelocity -= slideVelocity * Mathf.Min(1f, slideDrag * dt); // แรงต้านจำกัดความเร็วไถล

                Vector3 downhill = new Vector3(slopeNormal.x, 0f, slopeNormal.z); // ทิศลงเนิน
                float tilt = downhill.magnitude; // ความชัน
                if (tilt > 0.0001f) // เอียงจริง
                {
                    float downhillSpeed = Vector3.Dot(new Vector3(horizontalSpeedX, 0f, horizontalSpeedZ) + slideVelocity, downhill / tilt); // ความเร็วลงเนิน
                    slopeStick = Mathf.Max(0f, downhillSpeed) * (tilt / Mathf.Max(0.05f, slopeNormal.y)); // กดลงแรงขึ้นตอนวิ่งลงเนิน
                }
            }
            else if (IsGrounded && slideVelocity.sqrMagnitude > 0f) // ออกจากเนินมาพื้นอื่น
            {
                horizontalSpeedX += slideVelocity.x; // ส่งการไถลเข้าความเร็วปกติ
                horizontalSpeedZ += slideVelocity.z; // ส่งการไถลเข้าความเร็วปกติ
                slideVelocity = Vector3.zero; // ล้างการไถล
            }

            float grip = IsGrounded && surface != null ? surface.Traction : 1f; // การยึดเกาะ (น้ำแข็งน้อย)
            float accel = config.groundAcceleration * (IsGrounded ? grip : config.airControl); // ความเร่ง (กลางอากาศน้อยกว่า)
            float maxDelta = accel * dt; // เปลี่ยนความเร็วได้สูงสุดในเฟรมนี้
            float targetX = moveDir.x * config.moveSpeed; // ความเร็ว X เป้าหมาย
            float targetZ = moveDir.z * config.moveSpeed; // ความเร็ว Z เป้าหมาย
            float dx = targetX - horizontalSpeedX; // ส่วนต่าง X
            float dz = targetZ - horizontalSpeedZ; // ส่วนต่าง Z
            float deltaLen = Mathf.Sqrt(dx * dx + dz * dz); // ขนาดส่วนต่าง
            if (deltaLen <= maxDelta || deltaLen < 0.0001f) // ถึงเป้าได้ในเฟรมนี้
            {
                horizontalSpeedX = targetX; // ตั้งเท่าเป้า
                horizontalSpeedZ = targetZ; // ตั้งเท่าเป้า
            }
            else // ยังไม่ถึง
            {
                float k = maxDelta / deltaLen; // สัดส่วนที่ขยับได้
                horizontalSpeedX += dx * k; // เข้าหาเป้า X
                horizontalSpeedZ += dz * k; // เข้าหาเป้า Z
            }

            if (IsGrounded) timeSinceGrounded = 0f; // อยู่บนพื้นรีเซ็ตเวลา
            else timeSinceGrounded += dt; // ลอยอยู่นับเวลา

            jumpBufferRemaining -= dt; // ลดเวลาจำปุ่มกระโดด
            bool canJump = timeSinceGrounded <= config.coyoteTime; // ยังอยู่ใน coyote time ไหม
            if (jumpBufferRemaining > 0f && canJump) // กระโดดได้
            {
                verticalSpeed = config.jumpSpeed; // ความเร็วกระโดด
                jumpBufferRemaining = 0f; // ใช้ปุ่มแล้ว
                timeSinceGrounded = float.MaxValue; // ใช้ coyote แล้ว: ห้ามกระโดดซ้อน
                Jumped?.Invoke(); // แจ้งว่ากระโดด
            }
            else if (IsGrounded && verticalSpeed <= 0f) verticalSpeed = -(config.groundedStickSpeed + slopeStick); // อยู่บนพื้น: กดติดพื้น
            else verticalSpeed = Mathf.Max(verticalSpeed - config.gravity * dt, -config.maxFallSpeed); // ลอยอยู่: ตกตามแรงโน้มถ่วง

            if (pendingLiftAcceleration > 0f) // มีแรงยกจากช่องลม
            {
                if (IsGrounded && verticalSpeed < 0f) verticalSpeed = 0f; // ยกออกจากพื้น
                if (verticalSpeed < pendingLiftMaxSpeed) verticalSpeed = Mathf.Min(verticalSpeed + pendingLiftAcceleration * dt, pendingLiftMaxSpeed); // เร่งขึ้นไม่เกินเพดาน
                pendingLiftAcceleration = 0f; // ใช้แล้วล้าง
                pendingLiftMaxSpeed = 0f; // ใช้แล้วล้าง
            }

            Vector3 carry = Vector3.zero; // ระยะที่พื้นพาไป
            if (IsGrounded && surface != null && carrier != null) // ยืนบนพื้นที่เคลื่อนที่
            {
                Physics.SyncTransforms(); // ให้ฟิสิกส์เห็นแท่นในตำแหน่งที่วาด
                carry = carrier.TransformPoint(carrierLocalPoint) - transform.position; // ระยะที่พื้นขยับตั้งแต่เฟรมก่อน
                carry += surface.SurfaceVelocity * dt; // บวกการไหลของผิว
                if (carry.sqrMagnitude > maxCarryDistance * maxCarryDistance) carry = Vector3.zero; // ขยับไกลเกินไม่พา
            }

            Vector3 velocity = new Vector3(horizontalSpeedX + slideVelocity.x, verticalSpeed, horizontalSpeedZ + slideVelocity.z); // ความเร็วรวม
            Vector3 motion = (velocity + externalVelocity) * dt + carry; // ระยะที่จะขยับเฟรมนี้
            externalVelocity = Vector3.zero; // แรงผลักใช้ครั้งเดียว
            groundSurfaceHit = null; // ล้างพื้นที่ชนก่อนขยับ
            characterController.Move(motion); // ขยับตัวละคร
            IsGrounded = characterController.isGrounded; // อัปเดตสถานะพื้น
            SetSurface(IsGrounded ? groundSurfaceHit : null); // ตั้งพื้นที่ยืน

            if ((characterController.collisionFlags & CollisionFlags.Above) != 0 && verticalSpeed > 0f) verticalSpeed = 0f; // ชนเพดานหยุดขึ้น

            if (moveDir.sqrMagnitude > 0.0001f) // มีทิศเดิน
            {
                Quaternion target = Quaternion.LookRotation(moveDir, Vector3.up); // มุมที่ต้องการ
                transform.rotation = Quaternion.RotateTowards(transform.rotation, target, config.turnSpeed * dt); // หันตามทิศเดิน
            }
        }
    }
}

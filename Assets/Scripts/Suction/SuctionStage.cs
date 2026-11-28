using UnityEngine; // ใช้ MonoBehaviour, Transform, ParticleSystem
using UnityEngine.Rendering; // ใช้ ShadowCastingMode
using WeatherForSale.Obby; // ใช้ PlayerController, ThirdPersonCamera, GlideMode

namespace WeatherForSale.Suction // กลุ่มโค้ดของมินิเกมดูดอากาศ
{
    /// <summary>
    /// ฉากดูดอากาศที่ท้ายด่าน (ส่วน 3D ส่วน UI และการกดอยู่ที่ <see cref="SuctionMinigame"/>) <see cref="Begin"/> จะหยุดแซมที่ SuctionSpot
    /// หมุนกล้องมาด้านหน้า แสดงลูกบอลอากาศสีของแผนที่ ให้แซมถือขวดเปล่าสองมือชี้ไปที่ลูกบอล และปล่อยเส้นดูดไหลเข้าขวด
    /// แซมทำท่าดึง (ขากางยัน ตัวเอนหลังออกจากลูกบอล สั่นเพราะออกแรง แขนจับขวดด้วย IK สองข้อ) ซ้อนบนท่ายืนใน LateUpdate
    /// เกจเพิ่มลูกบอลก็เล็กลง เต็มแล้วลูกบอลหายและเส้นหยุด ค่าทั้งหมดมาจาก <see cref="SuctionConfig"/>
    /// ตำแหน่งอยู่ในพิกัดของ spot (+X ขวาของแซม, +Z ทิศที่แซมหัน)
    /// </summary>
    public sealed class SuctionStage : MonoBehaviour // ตัวคุมฉากดูดส่วน 3D
    {
        [SerializeField] private SuctionConfig config; // ค่าตั้งมินิเกม
        [SerializeField] private SuctionMinigame minigame; // มินิเกมส่วน UI
        [SerializeField, Tooltip("Map id of this scene: colours the weather that waits before the suction starts.")] // คำอธิบายใน Inspector
        private string sceneMapId = ""; // แผนที่ของ scene ใช้ลงสีลูกบอลก่อนเริ่ม

        [Header("Player and camera")] // หัวข้อใน Inspector
        [SerializeField] private PlayerController player; // ตัวแซม
        [SerializeField, Tooltip("Follow camera; disabled during suction.")] private ThirdPersonCamera followCamera; // กล้องตามตัว ปิดตอนดูด
        [SerializeField, Tooltip("The camera that is moved to Sam's front.")] private Transform viewCamera; // กล้องที่ย้ายมาหน้าแซม
        [SerializeField, Tooltip("Where Sam stands during suction; its forward is the way he faces.")] private Transform spot; // จุดที่แซมยืนตอนดูด

        [Header("Props")] // หัวข้อใน Inspector
        [SerializeField, Tooltip("Bottle prefab (Assets/Art/Props/Bottle/Bottle.prefab).")] private GameObject bottlePrefab; // prefab ขวด
        [SerializeField, Tooltip("The weather orb (sphere, translucent material); hidden until Begin.")] private Transform orb; // ลูกบอลอากาศ
        [SerializeField] private Renderer orbRenderer; // renderer ของลูกบอล
        [SerializeField, Tooltip("Streaks from all around, flowing into the bottle.")] private ParticleSystem surroundStreaks; // เส้นจากรอบๆ ไหลเข้าขวด
        [SerializeField, Tooltip("Streaks leaving the orb toward the bottle.")] private ParticleSystem orbStreaks; // เส้นจากลูกบอลไหลเข้าขวด

        [Header("HUD")] // หัวข้อใน Inspector
        [SerializeField, Tooltip("Obby HUD pieces hidden during suction (timer, falls, touch controls).")] // คำอธิบายใน Inspector
        private GameObject[] hideDuringSuction = System.Array.Empty<GameObject>(); // HUD ที่ซ่อนตอนดูด

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // id ของสีหลักใน shader
        private const float BossCameraBack = 6.5f; // ระยะกล้องหลังแซมตอนดูดบอส (เมตร)
        private const float BossCameraUp = 3.2f; // ความสูงกล้องเหนือเท้าตอนดูดบอส (เมตร)

        private bool running; // กำลังดูดอยู่ไหม
        private bool finished; // ดูดเสร็จแล้วหรือยัง
        private Transform orbFollow; // ตอนสู้บอส: สิ่งที่ถูกดูด (แทนตำแหน่งลูกบอลคงที่)
        private bool moveCamera = true; // ย้ายกล้องไหม
        private bool useBossCamera; // ใช้มุมกล้องของบอสไหม
        private Vector3 bossCameraPosition; // ตำแหน่งกล้องตอนดูดบอส
        private Quaternion bossCameraRotation; // ทิศกล้องตอนดูดบอส
        private Color? bossStreakColor; // สีเส้นตอนดูดบอส
        private Color? heldBottleTint; // สีขวดตอนสู้บอส
        private float bossTargetRadius; // รัศมีกลุ่มเส้นรอบบอส
        private Vector3 idleOrbPosition; // ตำแหน่งลูกบอลที่ลอยรอก่อนเริ่ม
        private float cameraBlend; // ความคืบหน้าการย้ายกล้อง 0-1
        private Vector3 cameraFromPosition; // ตำแหน่งกล้องเริ่มต้น
        private Quaternion cameraFromRotation; // ทิศกล้องเริ่มต้น
        private Vector3 cameraToPosition; // ตำแหน่งกล้องปลายทาง
        private Quaternion cameraToRotation; // ทิศกล้องปลายทาง
        private Vector3 bottlePosition; // ปากขวด จุดที่เส้นไหลเข้า
        private Vector3 gripPosition; // กลางขวดระหว่างสองมือ
        private Vector3 orbPosition; // ตำแหน่งลูกบอล
        private Transform heldBottle; // ขวดที่แซมถือ
        private Quaternion frameRotation; // ทิศของ spot
        private float frameYaw; // มุมหันของ spot
        private Vector3 frameRight; // ทิศขวาของ spot
        private Vector3 frameForward; // ทิศหน้าของ spot
        private float orbSide; // -1 ลูกบอลอยู่ซ้ายแซม, +1 อยู่ขวา
        private float poseWeight; // น้ำหนักท่าดึง 0-1
        private float spotGroundY; // ความสูงพื้นที่แซมยืน
        private bool feetLocked; // ล็อกเท้าไว้กับพื้นแล้วหรือยัง
        private float hipSink; // สะโพกลดลงเท่าไรให้เท้าถึงพื้น
        private Vector3 lockedLeftFoot, lockedRightFoot; // ตำแหน่งเท้าที่ล็อกไว้
        private Quaternion lockedLeftFootRotation, lockedRightFootRotation; // ทิศเท้าที่ล็อกไว้
        private float poseTime; // เวลาสำหรับคำนวณการโยกและสั่น
        private float yank; // 0-1 กระตุกเมื่อกดถูก แล้วค่อยๆ จาง
        private float lastGauge; // ค่าเกจเฟรมก่อน
        private float pullAmount; // 0-1 แซมเอนหลังมากแค่ไหนในเฟรมนี้ (ดึงขวดเข้า)
        private MaterialPropertyBlock block; // ใช้เปลี่ยนสีลูกบอล

        private Transform hips, spine, chest, leftUpperLeg, rightUpperLeg, leftLowerLeg, rightLowerLeg, leftFoot, rightFoot; // กระดูกลำตัวและขา (null ถ้าไม่ใช่ Humanoid)
        private Transform leftUpperArm, leftLowerArm, leftHand, rightUpperArm, rightLowerArm, rightHand; // กระดูกแขน

        /// <summary>true ระหว่าง <see cref="Begin"/> จนจบรอบ</summary>
        public bool IsRunning => running; // กำลังดูดอยู่ไหม

        /// <summary>ตำแหน่งปากขวดที่ถือ (จุดที่เส้นไหลเข้า) ตามขวดตอนแซมโยก</summary>
        public Vector3 BottleMouth => bottlePosition; // อ่านตำแหน่งปากขวด

        /// <summary>
        /// ใช้ตอนสู้บอส: แซมอยู่ที่เดิม หันหน้าหา <paramref name="target"/> แล้วทำท่าดึงพร้อมขวด เส้นไหลจากเป้าเข้าขวด
        /// เรียก <see cref="End"/> เมื่อดูดจบ ไม่ทำอะไรถ้ากำลังดูดอยู่
        /// </summary>
        /// <param name="target">สิ่งที่ถูกดูด (บอสที่เหนื่อย) ตามทุกเฟรม</param>
        /// <param name="streakColor">สีของเส้น</param>
        /// <param name="targetRadius">รัศมีกลุ่มเส้นที่ออกจากเป้า (เมตร)</param>
        public void BeginFacing(Transform target, Color streakColor, float targetRadius, Color? bottleColour = null) // เริ่มดูดแบบหันหาเป้า
        {
            heldBottleTint = bottleColour; // จำสีขวด
            if (running || config == null || player == null || target == null) return; // ดูดอยู่แล้วหรือข้อมูลไม่ครบ
            Vector3 flat = target.position - player.transform.position; // ทิศไปหาเป้า
            flat.y = 0f; // ไม่สนความสูง
            float yaw = flat.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(flat).eulerAngles.y : player.transform.eulerAngles.y; // มุมหันหาเป้า
            if (spot == null) spot = new GameObject("SuctionSpot").transform; // ไม่มี spot ก็สร้างใหม่
            spot.SetPositionAndRotation(player.transform.position, Quaternion.Euler(0f, yaw, 0f)); // วาง spot ที่ตัวแซม
            orbFollow = target; // ให้ตามเป้า
            moveCamera = followCamera != null && viewCamera != null; // ย้ายกล้องไปหลังแซม กันกล้องจมในตัวบอสยักษ์
            if (moveCamera) // มีกล้องให้ย้าย
            {
                Vector3 toBoss = flat.sqrMagnitude > 0.0001f ? flat.normalized : player.transform.forward; // ทิศไปหาบอส
                bossCameraPosition = player.transform.position - toBoss * BossCameraBack + Vector3.up * BossCameraUp; // กล้องอยู่หลังและเหนือแซม
                Vector3 look = Vector3.Lerp(player.transform.position + Vector3.up * 1.4f, target.position, 0.55f); // จุดมองระหว่างแซมกับบอส
                bossCameraRotation = Quaternion.LookRotation(look - bossCameraPosition, Vector3.up); // หันกล้องไปที่จุดนั้น
                useBossCamera = true; // ใช้มุมกล้องบอส
            }
            bossStreakColor = streakColor; // จำสีเส้น
            bossTargetRadius = Mathf.Max(0.1f, targetRadius); // รัศมีอย่างน้อย 0.1
            Begin(null); // เริ่มดูด
        }

        /// <summary>นับการกดหนึ่งครั้งสำหรับท่ากระตุก เมื่อไม่มีมินิเกมคุมเกจ (สู้บอส)</summary>
        public void NotifyPull() => yank = 1f; // กระตุกเต็มที่

        /// <summary>จบการดูดที่เริ่มด้วย <see cref="BeginFacing"/>: ขวดหาย เส้นหยุด และแอนิเมชันของแซมกลับมา</summary>
        public void End() // จบการดูด
        {
            if (!running) return; // ไม่ได้ดูดอยู่
            running = false; // หยุดดูด
            finished = true; // จบแล้ว
            StopStreaks(false); // หยุดปล่อยเส้น
            if (heldBottle != null) Destroy(heldBottle.gameObject); // ลบขวด
            heldBottle = null; // ไม่มีขวดแล้ว
            if (orb != null) orb.gameObject.SetActive(false); // ซ่อนลูกบอล
            orbFollow = null; // เลิกตามเป้า
            moveCamera = true; // กลับค่าเดิม
            heldBottleTint = null; // ล้างสีขวด
            if (useBossCamera && followCamera != null) followCamera.enabled = true; // กลับไปกล้องตามตัวปกติ
            useBossCamera = false; // เลิกใช้มุมกล้องบอส
        }

        private void Awake() // ตอนเริ่ม
        {
            if (orb != null) orb.gameObject.SetActive(false); // ซ่อนลูกบอล
            StopStreaks(true); // หยุดและล้างเส้น
        }

        private void Start() // ให้ลูกบอลลอยรอเป็นเป้าหมายที่มองเห็น
        {
            if (config == null || !config.orbVisibleBeforeSuction || orb == null || spot == null || running) return; // ไม่ต้องแสดงก่อนเริ่ม
            idleOrbPosition = spot.TransformPoint(config.orbLocalPosition); // ตำแหน่งลูกบอล
            orb.position = idleOrbPosition; // วางลูกบอล
            orb.localScale = Vector3.one * config.orbStartDiameter; // ขนาดเริ่มต้น
            ApplyOrbColour(config.ForMap(sceneMapId).orbColor); // ลงสีตามแผนที่
            orb.gameObject.SetActive(true); // แสดงลูกบอล
        }

        private void Update() // ลอยขึ้นลงตอนรอ
        {
            if (running || orb == null || !orb.gameObject.activeSelf || config == null) return; // ลอยเฉพาะตอนรอ
            orb.position = idleOrbPosition + Vector3.up * (Mathf.Sin(Time.time * config.orbIdleBobHz * 2f * Mathf.PI) * config.orbIdleBob); // ขยับตามคลื่น sin
        }

        private void ApplyOrbColour(Color colour) // ลงสีลูกบอล
        {
            if (orbRenderer == null) return; // ไม่มี renderer
            block ??= new MaterialPropertyBlock(); // สร้าง block ครั้งเดียว
            orbRenderer.GetPropertyBlock(block); // อ่านค่าเดิม
            block.SetColor(BaseColorId, colour); // ตั้งสี
            orbRenderer.SetPropertyBlock(block); // ใช้สีใหม่
        }

        /// <summary>เริ่มดูดที่ <paramref name="mapId"/> (สีจากค่าตั้ง) เรียกเมื่อด่านจบ (ผู้เล่นคุมไม่ได้แล้ว) ไม่ทำอะไรถ้าเริ่มแล้ว</summary>
        public void Begin(string mapId) // เริ่มฉากดูด
        {
            if (running || config == null) return; // เริ่มแล้วหรือไม่มีค่าตั้ง
            running = true; // กำลังดูด
            finished = false; // ยังไม่จบ
            SuctionMapSettings look = config.ForMap(mapId); // ค่าสีของแผนที่

            foreach (GameObject go in hideDuringSuction) // ไล่ HUD ที่ต้องซ่อน
            {
                if (go != null) go.SetActive(false); // ซ่อน
            }

            Transform frame = spot != null ? spot : (player != null ? player.transform : transform); // จุดอ้างอิงของฉาก
            if (player != null) // มีตัวแซม
            {
                player.ControlEnabled = false; // หยุดการควบคุม
                player.SetVirtualMove(Vector2.zero); // ล้างการเดิน
                player.TeleportTo(frame.position, frame.eulerAngles.y); // ย้ายแซมไปยืนที่ spot
            }

            if (player != null && orbFollow == null) // ดูดในแผนที่ แซมอาจข้ามเส้นชัยกลางอากาศ
            {
                var glide = player.GetComponent<GlideMode>(); // โหมดร่อน
                if (glide != null && glide.IsGliding) glide.End(true); // หยุดร่อน
                Animator animator = player.GetComponentInChildren<Animator>(); // animator ของแซม
                if (animator != null) // มี animator
                {
                    animator.Rebind(); // รีเซ็ตเป็นท่ายืน
                    animator.Update(0f); // อัปเดตท่าทันที
                }
            }

            if (followCamera != null && moveCamera) followCamera.enabled = false; // หยุดกล้องตามตัว
            if (viewCamera != null && moveCamera) // ย้ายกล้อง
            {
                cameraFromPosition = viewCamera.position; // จำตำแหน่งเริ่ม
                cameraFromRotation = viewCamera.rotation; // จำทิศเริ่ม
                if (useBossCamera) // ดูดบอส
                {
                    cameraToPosition = bossCameraPosition; // ไปตำแหน่งกล้องบอส
                    cameraToRotation = bossCameraRotation; // หันตามมุมบอส
                }
                else // ดูดในแผนที่
                {
                    cameraToPosition = frame.TransformPoint(config.cameraLocalPosition); // ตำแหน่งหน้าแซม
                    Vector3 look3 = frame.TransformPoint(config.cameraLookLocal) - cameraToPosition; // ทิศที่กล้องมอง
                    cameraToRotation = look3.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(look3, Vector3.up) : viewCamera.rotation; // หันกล้อง
                }
                cameraBlend = config.cameraMoveSeconds > 0f ? 0f : 1f; // ไม่มีเวลาเคลื่อนก็ไปถึงทันที
                ApplyCamera(); // วางกล้อง
            }

            frameYaw = frame.eulerAngles.y; // มุมหันของฉาก
            spotGroundY = frame.position.y; // ความสูงพื้น
            feetLocked = false; // ยังไม่ล็อกเท้า
            hipSink = 0f; // สะโพกยังไม่ลด
            frameRotation = Quaternion.Euler(0f, frameYaw, 0f); // ทิศของฉาก
            frameRight = frameRotation * Vector3.right; // ทิศขวา
            frameForward = frameRotation * Vector3.forward; // ทิศหน้า
            orbPosition = orbFollow != null ? orbFollow.position : frame.TransformPoint(config.orbLocalPosition); // ตำแหน่งลูกบอลหรือเป้า
            orbSide = frame.InverseTransformPoint(orbPosition).x < 0f ? -1f : 1f; // ลูกบอลอยู่ซ้ายหรือขวา
            FindBones(); // หากระดูก
            poseWeight = 0f; // เริ่มท่าดึงจากศูนย์
            poseTime = 0f; // เริ่มนับเวลา
            yank = 0f; // ไม่กระตุก
            lastGauge = 0f; // เกจเริ่มที่ศูนย์
            SpawnBottle(); // สร้างขวด

            Color streakColour = bossStreakColor ?? look.streakColor; // สีเส้น
            float orbRadius = orbFollow != null ? bossTargetRadius : config.orbStartDiameter * 0.5f; // รัศมีที่เส้นออก
            if (orb != null && orbFollow == null) // ดูดในแผนที่
            {
                orb.position = orbPosition; // วางลูกบอล
                orb.localScale = Vector3.one * config.orbStartDiameter; // ขนาดเริ่ม
                orb.gameObject.SetActive(true); // แสดงลูกบอล
            }
            if (orbFollow == null) ApplyOrbColour(look.orbColor); // ลงสีลูกบอล

            float surroundLife = config.streakSurroundRadius / config.streakSpeed; // อายุของเส้นรอบๆ
            SetupStreaks(surroundStreaks, Vector3.zero, config.streakSurroundRadius, config.streakSurroundRate, surroundLife, streakColour); // ตั้งเส้นรอบๆ
            float orbDistance = Vector3.Distance(orbPosition, bottlePosition); // ระยะลูกบอลถึงขวด
            SetupStreaks(orbStreaks, orbPosition - bottlePosition, orbRadius, config.streakOrbRate, // ตั้งเส้นจากลูกบอล
                Mathf.Max(0.1f, orbDistance / config.streakSpeed), streakColour); // อายุพอให้ถึงขวด

            if (minigame != null) minigame.Begin(); // เริ่มมินิเกม UI
        }

        private void LateUpdate() // ซ้อนท่าดึงบนแอนิเมชันทุกเฟรม
        {
            if (!running) return; // ไม่ได้ดูด

            if (orbFollow != null) orbPosition = orbFollow.position; // ตามตำแหน่งบอส
            KeepFacing(); // หันหน้าตาม spot
            poseWeight = Mathf.Min(1f, poseWeight + Time.deltaTime / config.poseBlendSeconds); // ค่อยๆ เข้าท่าดึง
            poseTime += Time.deltaTime; // นับเวลา
            UpdateYank(); // อัปเดตการกระตุก
            ApplyBodyPose(); // ท่าลำตัวและขา
            PlaceBottle(); // วางขวด
            ApplyArms(); // แขนจับขวด
            FollowBottleWithStreaks(); // เส้นตามปากขวด

            if (cameraBlend < 1f && viewCamera != null) // กล้องยังเคลื่อนไม่เสร็จ
            {
                cameraBlend = Mathf.Min(1f, cameraBlend + Time.deltaTime / config.cameraMoveSeconds); // เพิ่มความคืบหน้า
                ApplyCamera(); // วางกล้อง
            }

            if (finished || minigame == null) return; // จบแล้วหรือไม่มีมินิเกม
            if (minigame.Phase == SuctionPhase.Collecting) // กำลังดูด
            {
                float t = minigame.Gauge.Normalized; // ค่าเกจ
                if (orb != null) orb.localScale = Vector3.one * Mathf.Lerp(config.orbStartDiameter, config.orbEndDiameter, t); // ลูกบอลเล็กลงตามเกจ
            }
            else if (minigame.Phase != SuctionPhase.Idle) // เกจเต็ม อากาศเข้าขวดแล้ว
            {
                finished = true; // จบ
                if (orb != null) orb.gameObject.SetActive(false); // ซ่อนลูกบอล
                StopStreaks(false); // หยุดเส้น
            }
        }

        private void ApplyCamera() // วางกล้องตามความคืบหน้า
        {
            float s = Mathf.SmoothStep(0f, 1f, cameraBlend); // ทำให้เริ่มและจบนุ่ม
            viewCamera.SetPositionAndRotation( // ตั้งตำแหน่งและทิศกล้อง
                Vector3.Lerp(cameraFromPosition, cameraToPosition, s), // ตำแหน่งระหว่างต้นกับปลาย
                Quaternion.Slerp(cameraFromRotation, cameraToRotation, s)); // ทิศระหว่างต้นกับปลาย
        }

        private void SpawnBottle() // สร้างขวดในมือแซม
        {
            if (bottlePrefab != null) // มี prefab ขวด
            {
                GameObject bottle = Instantiate(bottlePrefab); // สร้างขวด
                bottle.name = "HeldBottle"; // ตั้งชื่อ
                foreach (Collider c in bottle.GetComponentsInChildren<Collider>()) Destroy(c); // ลบ collider กันชนตัวแซม
                foreach (Renderer r in bottle.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.On; // ให้มีเงา
                bottle.transform.localScale = bottlePrefab.transform.localScale * config.bottleScale; // ขยายขวด
                heldBottle = bottle.transform; // จำขวด
                if (heldBottleTint.HasValue) TintBottle(bottle, heldBottleTint.Value); // ขวดม่วงเรืองแสงเฉพาะตอนสู้บอส
            }
            PlaceBottle(); // วางขวด
        }

        /// <summary>ลงสีขวดที่ถือ (ขวดม่วงตอนสู้บอส) และให้เรืองแสงเบาๆ</summary>
        private static void TintBottle(GameObject bottle, Color colour) // ลงสีและใส่แสงให้ขวด
        {
            var block = new MaterialPropertyBlock(); // block สำหรับสีขวด
            block.SetColor(BaseColorId, colour); // สีหลัก
            block.SetColor("_Color", colour); // สีสำหรับ shader แบบเก่า
            block.SetColor("_EmissionColor", colour * 0.8f); // สีเรืองแสง
            foreach (Renderer r in bottle.GetComponentsInChildren<Renderer>()) r.SetPropertyBlock(block); // ใช้กับทุก renderer
            var glowGo = new GameObject("BottleGlow"); // วัตถุแสง
            glowGo.transform.SetParent(bottle.transform, false); // ติดกับขวด
            glowGo.transform.localPosition = Vector3.up * 0.2f; // อยู่เหนือขวดเล็กน้อย
            var glow = glowGo.AddComponent<Light>(); // เพิ่มแสง
            glow.type = LightType.Point; // แสงแบบจุด
            glow.color = colour; // สีแสง
            glow.intensity = 2.2f; // ความสว่าง
            glow.range = 4f; // ระยะแสง
        }

        private void FindBones() // หากระดูก Humanoid ของแซม
        {
            Animator animator = player != null ? player.GetComponentInChildren<Animator>() : null; // animator ของแซม
            if (animator == null || !animator.isHuman) return; // ไม่ใช่ Humanoid ไม่มีท่า (ขวดยังแสดง)
            hips = animator.GetBoneTransform(HumanBodyBones.Hips); // สะโพก
            spine = animator.GetBoneTransform(HumanBodyBones.Spine); // กระดูกสันหลัง
            chest = animator.GetBoneTransform(HumanBodyBones.Chest); // หน้าอก
            leftUpperLeg = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg); // ต้นขาซ้าย
            rightUpperLeg = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg); // ต้นขาขวา
            leftLowerLeg = animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg); // หน้าแข้งซ้าย
            rightLowerLeg = animator.GetBoneTransform(HumanBodyBones.RightLowerLeg); // หน้าแข้งขวา
            leftFoot = animator.GetBoneTransform(HumanBodyBones.LeftFoot); // เท้าซ้าย
            rightFoot = animator.GetBoneTransform(HumanBodyBones.RightFoot); // เท้าขวา
            leftUpperArm = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm); // ต้นแขนซ้าย
            leftLowerArm = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm); // แขนล่างซ้าย
            leftHand = animator.GetBoneTransform(HumanBodyBones.LeftHand); // มือซ้าย
            rightUpperArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm); // ต้นแขนขวา
            rightLowerArm = animator.GetBoneTransform(HumanBodyBones.RightLowerArm); // แขนล่างขวา
            rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand); // มือขวา
        }

        /// <summary>ให้แซมหันตาม spot เสมอ ไม่ว่าอะไรจะหมุนเขา</summary>
        private void KeepFacing() { if (player != null) player.transform.rotation = frameRotation; } // ล็อกทิศตัวแซม

        /// <summary>ขากางยัน (ขาหน้าไปทางลูกบอล) ตัวเอนหลังและออกด้านข้าง และสั่น</summary>
        private void ApplyBodyPose() // ท่าลำตัวและขา
        {
            float w = Mathf.SmoothStep(0f, 1f, poseWeight); // น้ำหนักท่าแบบนุ่ม
            float phase = poseTime * config.poseShakeHz * 2f * Mathf.PI; // เฟสการสั่น
            float shake = (Mathf.Sin(phase) + 0.5f * Mathf.Sin(phase * 1.7f + 1.3f)) * config.poseShakeDegrees; // มุมสั่นจากสองคลื่นผสม

            if (hips != null && leftUpperArm != null && rightUpperArm != null) // ท่ายืนหันเฉียง หมุนตัวให้ตรงกล้อง
            {
                Vector3 shoulders = Vector3.ProjectOnPlane(rightUpperArm.position - leftUpperArm.position, Vector3.up); // แนวไหล่
                if (shoulders.sqrMagnitude > 0.0001f) Rotate(hips, Vector3.up, Vector3.SignedAngle(shoulders, frameRight, Vector3.up)); // หมุนสะโพกให้ไหล่ขนานทิศขวา
            }

            float groundY = player != null ? player.transform.position.y : transform.position.y; // ความสูงพื้นของแอนิเมชัน
            float leftAnkle = leftFoot != null ? Mathf.Max(0f, leftFoot.position.y - groundY) : 0f; // ความสูงข้อเท้าซ้ายก่อนกางขา
            float rightAnkle = rightFoot != null ? Mathf.Max(0f, rightFoot.position.y - groundY) : 0f; // ความสูงข้อเท้าขวาก่อนกางขา

            Transform frontLeg = orbSide < 0f ? leftUpperLeg : rightUpperLeg; // ขาที่อยู่ฝั่งลูกบอล
            Transform backLeg = orbSide < 0f ? rightUpperLeg : leftUpperLeg; // ขาอีกข้าง
            Rotate(leftUpperLeg, frameForward, -config.poseLegSpreadDegrees * w); // กางขาซ้าย
            Rotate(rightUpperLeg, frameForward, config.poseLegSpreadDegrees * w); // กางขาขวา
            Rotate(frontLeg, frameRight, -config.poseLegStrideDegrees * w); // ขาหน้าก้าวไปหน้า
            Rotate(backLeg, frameRight, config.poseLegStrideDegrees * w); // ขาหลังถอยไปหลัง

            float heave = Mathf.Sin(poseTime * config.poseHeaveHz * 2f * Mathf.PI); // โยกช้าๆ แบบชักเย่อ
            float lean = config.poseLeanBackDegrees + heave * config.poseHeaveDegrees + yank * config.poseYankDegrees + shake; // มุมเอนรวม
            float maxLean = config.poseLeanBackDegrees + config.poseHeaveDegrees + config.poseYankDegrees; // มุมเอนสูงสุด
            pullAmount = maxLean > 0f ? Mathf.Clamp01((lean - (config.poseLeanBackDegrees - config.poseHeaveDegrees)) / (maxLean - (config.poseLeanBackDegrees - config.poseHeaveDegrees))) * w : 0f; // ดึงมากแค่ไหน 0-1

            bool feet = leftFoot != null && rightFoot != null; // มีเท้าทั้งสองไหม
            Vector3 leftFootPosition = feet ? leftFoot.position : Vector3.zero; // จำตำแหน่งเท้าซ้ายก่อนเอนตัว
            Vector3 rightFootPosition = feet ? rightFoot.position : Vector3.zero; // จำตำแหน่งเท้าขวาก่อนเอนตัว
            leftFootPosition.y = spotGroundY + leftAnkle; // วางเท้าซ้ายบนพื้นจริง
            rightFootPosition.y = spotGroundY + rightAnkle; // วางเท้าขวาบนพื้นจริง
            Quaternion leftFootRotation = feet ? leftFoot.rotation : Quaternion.identity; // ทิศเท้าซ้าย
            Quaternion rightFootRotation = feet ? rightFoot.rotation : Quaternion.identity; // ทิศเท้าขวา

            if (feet) // เข้าท่าเต็มแล้วล็อกเท้าไว้ ไม่ให้ขยับตามแอนิเมชัน
            {
                if (feetLocked) // ล็อกไว้แล้ว
                {
                    leftFootPosition = lockedLeftFoot; // ใช้ตำแหน่งที่ล็อก
                    rightFootPosition = lockedRightFoot; // ใช้ตำแหน่งที่ล็อก
                    leftFootRotation = lockedLeftFootRotation; // ใช้ทิศที่ล็อก
                    rightFootRotation = lockedRightFootRotation; // ใช้ทิศที่ล็อก
                }
                else if (poseWeight >= 1f) // เพิ่งเข้าท่าเต็ม
                {
                    feetLocked = true; // ล็อก
                    lockedLeftFoot = leftFootPosition; // จำตำแหน่งเท้าซ้าย
                    lockedRightFoot = rightFootPosition; // จำตำแหน่งเท้าขวา
                    lockedLeftFootRotation = leftFootRotation; // จำทิศเท้าซ้าย
                    lockedRightFootRotation = rightFootRotation; // จำทิศเท้าขวา
                }
            }

            float bodyShare = Mathf.Clamp01(config.poseBodyShare); // สัดส่วนการเอนทั้งตัวรอบข้อเท้า
            float side = orbSide * config.poseLeanSideDegrees * w; // มุมเอนข้างออกจากลูกบอล
            if (hips != null && feet) // เอนทั้งตัวรอบเท้า
            {
                Vector3 pivot = (leftFootPosition + rightFootPosition) * 0.5f; // จุดหมุนกลางเท้า
                Quaternion rock = Quaternion.AngleAxis(-lean * w * bodyShare, frameRight) // เอนหลัง
                                  * Quaternion.AngleAxis(side * bodyShare, frameForward); // คูณกับเอนข้าง
                hips.SetPositionAndRotation(pivot + rock * (hips.position - pivot), rock * hips.rotation); // หมุนสะโพกรอบจุดหมุน
            }
            else // ไม่มีเท้าหรือสะโพก
            {
                bodyShare = 0f; // งอหลังอย่างเดียว
            }
            float back = -lean * w * (1f - bodyShare) * 0.5f; // มุมงอหลังต่อกระดูกหนึ่งชิ้น
            float bend = side * (1f - bodyShare) * 0.5f; // มุมงอข้างต่อกระดูกหนึ่งชิ้น
            Rotate(spine, frameRight, back); // งอสันหลังไปหลัง
            Rotate(spine, frameForward, bend); // งอสันหลังด้านข้าง
            Rotate(chest, frameRight, back); // งออกไปหลัง
            Rotate(chest, frameForward, bend); // งออกด้านข้าง

            if (feet) // งอขาให้เท้ากลับไปที่เดิม เข่าชี้หน้า
            {
                hipSink = Mathf.Min(config.poseMaxHipSink, Mathf.Max(hipSink, // ลดสะโพกเท่าที่จำเป็น ลดลงอย่างเดียว ไม่เกินค่าสูงสุด
                    LegShortfall(leftUpperLeg, leftLowerLeg, leftFoot, leftFootPosition), // ขาซ้ายขาดเท่าไร
                    LegShortfall(rightUpperLeg, rightLowerLeg, rightFoot, rightFootPosition))); // ขาขวาขาดเท่าไร
                if (hipSink > 0f && hips != null) hips.position += Vector3.down * hipSink; // ลดสะโพก

                Vector3 leftGoal = ReachableFoot(leftUpperLeg, leftLowerLeg, leftFoot, leftFootPosition); // ตำแหน่งเท้าซ้ายที่ขาถึง
                Vector3 rightGoal = ReachableFoot(rightUpperLeg, rightLowerLeg, rightFoot, rightFootPosition); // ตำแหน่งเท้าขวาที่ขาถึง
                SolveLimb(leftUpperLeg, leftLowerLeg, leftFoot, leftGoal, frameForward - frameRight * 0.3f, 1f); // งอขาซ้าย
                SolveLimb(rightUpperLeg, rightLowerLeg, rightFoot, rightGoal, frameForward + frameRight * 0.3f, 1f); // งอขาขวา
                leftFoot.rotation = leftFootRotation; // เท้าซ้ายแบนเหมือนเดิม
                rightFoot.rotation = rightFootRotation; // เท้าขวาแบนเหมือนเดิม
            }
        }

        /// <summary>สะโพกต้องต่ำลงเท่าไรให้ขานี้ถึง <paramref name="goal"/> ที่ 96% ของความยาวเต็ม (0 ถ้าถึงแล้ว) ประมาณแนวตั้งอย่างเดียว</summary>
        private static float LegShortfall(Transform upper, Transform lower, Transform foot, Vector3 goal) // คำนวณระยะที่ขาขาด
        {
            if (upper == null || lower == null || foot == null) return 0f; // ไม่มีกระดูก
            float length = (lower.position - upper.position).magnitude + (foot.position - lower.position).magnitude; // ความยาวขา
            float reach = length * 0.96f; // ระยะที่ยื่นถึง
            Vector3 toGoal = goal - upper.position; // ทิศไปหาเป้า
            float horizontal = new Vector2(toGoal.x, toGoal.z).magnitude; // ระยะแนวนอน
            if (horizontal >= reach || toGoal.magnitude <= reach) return 0f; // ถึงแล้ว หรือไกลเกินแก้ด้วยการลดสะโพก
            float verticalAllowed = Mathf.Sqrt(reach * reach - horizontal * horizontal); // ระยะแนวตั้งที่ขาถึง
            return Mathf.Max(0f, -toGoal.y - verticalAllowed); // ส่วนที่ขาด
        }

        /// <summary>ตำแหน่งเท้าที่ล็อก เลื่อนแนวนอนเข้าหาสะโพก (ความสูงเดิม) เมื่อขาสั้นเกินไป เท้าจึงยังอยู่บนพื้น</summary>
        private static Vector3 ReachableFoot(Transform upper, Transform lower, Transform foot, Vector3 goal) // หาตำแหน่งเท้าที่ขาถึง
        {
            float reach = ((lower.position - upper.position).magnitude + (foot.position - lower.position).magnitude) * 0.98f; // ระยะที่ยื่นถึง
            Vector3 toGoal = goal - upper.position; // ทิศไปหาเป้า
            if (toGoal.magnitude <= reach) return goal; // ถึงอยู่แล้ว
            float horizontalMax = Mathf.Sqrt(Mathf.Max(0f, reach * reach - toGoal.y * toGoal.y)); // ระยะแนวนอนมากสุดที่ถึง
            Vector2 horizontal = new Vector2(toGoal.x, toGoal.z); // ทิศแนวนอน
            if (horizontal.sqrMagnitude < 0.000001f) return goal; // อยู่ใต้สะโพกพอดี
            horizontal = horizontal.normalized * horizontalMax; // หดให้พอดีระยะ
            return new Vector3(upper.position.x + horizontal.x, goal.y, upper.position.z + horizontal.y); // ตำแหน่งเท้าใหม่
        }

        /// <summary>ขวดยื่นออกจากอกไปทางลูกบอล เอียงให้ปากชี้ไปหา</summary>
        private void PlaceBottle() // วางขวด
        {
            Transform body = chest != null ? chest : spine; // กระดูกที่ใช้อ้างอิง
            Vector3 chestPosition = body != null ? body.position // ตำแหน่งอก
                : (player != null ? player.transform.position : transform.position) + Vector3.up * 0.9f; // ไม่มีกระดูกใช้ความสูงประมาณ
            Vector3 toOrb = orbPosition - chestPosition; // ทิศไปหาลูกบอล
            toOrb = toOrb.sqrMagnitude > 0.0001f ? toOrb.normalized : frameForward; // ทำเป็นเวกเตอร์หนึ่งหน่วย

            float reach = Mathf.Max(0f, config.bottleHoldDistance - pullAmount * config.poseBottlePull); // ระยะยื่นขวด ลดลงตอนดึง
            gripPosition = chestPosition + toOrb * reach + Vector3.down * config.bottleHoldDrop; // จุดจับขวด
            Quaternion tilt = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, toOrb), config.bottleTiltToOrb); // เอียงขวดเข้าหาลูกบอล
            Quaternion rotation = tilt * frameRotation * Quaternion.Euler(config.bottleLocalEuler); // ทิศขวดรวม
            Vector3 axis = rotation * Vector3.up; // แกนของขวด
            bottlePosition = gripPosition + axis * config.bottleGripHeight; // ตำแหน่งปากขวด
            if (heldBottle != null) heldBottle.SetPositionAndRotation(gripPosition - axis * config.bottleGripHeight, rotation); // วางขวด
        }

        /// <summary>ทุกครั้งที่เกจเพิ่ม (กดถูก) แซมกระตุกไปหลัง แล้วค่อยๆ จาง</summary>
        private void UpdateYank() // อัปเดตการกระตุก
        {
            yank = Mathf.Max(0f, yank - config.poseYankFade * Time.deltaTime * yank - 0.5f * Time.deltaTime); // ค่อยๆ ลดลง
            if (minigame == null || minigame.Gauge == null) return; // ไม่มีเกจ
            float g = minigame.Gauge.Normalized; // ค่าเกจตอนนี้
            if (g > lastGauge + 0.0001f) yank = 1f; // เกจเพิ่ม กระตุกเต็มที่
            lastGauge = g; // จำค่าเกจ
        }

        /// <summary>มือทั้งสองจับข้างขวด ศอกกางออกและชี้ลง</summary>
        private void ApplyArms() // ท่าแขน
        {
            float w = Mathf.SmoothStep(0f, 1f, poseWeight); // น้ำหนักท่าแบบนุ่ม
            Vector3 axis = heldBottle != null ? heldBottle.up : Vector3.up; // แกนขวด
            Vector3 side = Vector3.ProjectOnPlane(frameRight, axis); // ทิศข้างของขวด
            side = side.sqrMagnitude > 0.0001f ? side.normalized : frameRight; // ทำเป็นเวกเตอร์หนึ่งหน่วย
            SolveLimb(leftUpperArm, leftLowerArm, leftHand, gripPosition - side * config.bottleGripHalfWidth, // มือซ้ายจับข้างซ้ายขวด
                -frameRight * 0.7f + Vector3.down * 0.7f - frameForward * 0.2f, w); // ศอกซ้ายชี้ออกและลง
            SolveLimb(rightUpperArm, rightLowerArm, rightHand, gripPosition + side * config.bottleGripHalfWidth, // มือขวาจับข้างขวาขวด
                frameRight * 0.7f + Vector3.down * 0.7f - frameForward * 0.2f, w); // ศอกขวาชี้ออกและลง
        }

        /// <summary>
        /// IK สองข้อ: งอแขนขาให้ปลายถึง <paramref name="goal"/> (ผสมด้วย <paramref name="weight"/>) ข้อกลางงอไปทาง <paramref name="poleHint"/>
        /// </summary>
        private void SolveLimb(Transform upper, Transform lower, Transform hand, Vector3 goal, Vector3 poleHint, float weight) // แก้ IK สองข้อ
        {
            if (upper == null || lower == null || hand == null || weight <= 0f) return; // ไม่มีกระดูกหรือไม่มีน้ำหนัก
            Vector3 a = upper.position; // ข้อต้น
            Vector3 b = lower.position; // ข้อกลาง
            Vector3 c = hand.position; // ปลาย
            Vector3 target = Vector3.Lerp(c, goal, weight); // เป้าที่ผสมแล้ว
            float upperLength = (b - a).magnitude; // ความยาวท่อนบน
            float lowerLength = (c - b).magnitude; // ความยาวท่อนล่าง
            if (upperLength < 0.001f || lowerLength < 0.001f) return; // กระดูกสั้นเกินไป

            Vector3 toTarget = target - a; // ทิศไปหาเป้า
            float distance = Mathf.Clamp(toTarget.magnitude, 0.01f, (upperLength + lowerLength) * 0.999f); // ระยะที่ใช้ได้จริง
            Vector3 dir = toTarget.sqrMagnitude > 0.000001f ? toTarget.normalized : frameForward; // ทิศหนึ่งหน่วย
            Vector3 pole = Vector3.ProjectOnPlane(poleHint, dir); // ทิศที่ข้อกลางงอไป
            pole = pole.sqrMagnitude > 0.0001f ? pole.normalized : Vector3.down; // ทำเป็นเวกเตอร์หนึ่งหน่วย

            float cos = Mathf.Clamp((upperLength * upperLength + distance * distance - lowerLength * lowerLength) // กฎโคไซน์หามุมข้อต้น
                                    / (2f * upperLength * distance), -1f, 1f); // หารและจำกัดช่วง
            float sin = Mathf.Sqrt(1f - cos * cos); // ค่า sin ของมุมเดียวกัน
            Vector3 elbow = a + dir * upperLength * cos + pole * upperLength * sin; // ตำแหน่งข้อกลางใหม่

            upper.rotation = Quaternion.FromToRotation(b - a, elbow - a) * upper.rotation; // หมุนท่อนบนไปหาข้อกลางใหม่
            b = lower.position; // ตำแหน่งข้อกลางหลังหมุน
            c = hand.position; // ตำแหน่งปลายหลังหมุน
            lower.rotation = Quaternion.FromToRotation(c - b, a + dir * distance - b) * lower.rotation; // หมุนท่อนล่างไปหาเป้า
        }

        private static void Rotate(Transform bone, Vector3 worldAxis, float degrees) // หมุนกระดูกรอบแกนโลก
        {
            if (bone != null) bone.rotation = Quaternion.AngleAxis(degrees, worldAxis) * bone.rotation; // หมุนเพิ่ม
        }

        /// <summary>ขวดสั่นตามแซม ตัวปล่อยเส้นจึงตามปากขวด</summary>
        private void FollowBottleWithStreaks() // ย้ายตัวปล่อยเส้นตามขวด
        {
            if (finished) return; // จบแล้ว
            if (surroundStreaks != null) surroundStreaks.transform.position = bottlePosition; // เส้นรอบๆ ตามปากขวด
            if (orbStreaks != null) // มีเส้นจากลูกบอล
            {
                orbStreaks.transform.position = bottlePosition; // ตามปากขวด
                ParticleSystem.ShapeModule shape = orbStreaks.shape; // รูปทรงจุดปล่อย
                shape.position = orbPosition - bottlePosition; // จุดปล่อยอยู่ที่ลูกบอล
            }
        }

        /// <summary>
        /// ตั้งตัวปล่อยหนึ่งตัวให้ไหลเข้าขวด: อนุภาคเกิดบนผิวทรงกลมรัศมี <paramref name="radius"/> รอบ <paramref name="localCentre"/>
        /// (เทียบกับขวด) ถูกดึงเข้าขวดด้วยความเร็วแนวรัศมีติดลบ และหายไปประมาณตอนถึง
        /// </summary>
        private void SetupStreaks(ParticleSystem system, Vector3 localCentre, float radius, float rate, float lifetime, Color color) // ตั้งค่าเส้นดูด
        {
            if (system == null) return; // ไม่มีระบบอนุภาค
            system.transform.SetPositionAndRotation(bottlePosition, Quaternion.identity); // วางที่ปากขวด

            ParticleSystem.MainModule main = system.main; // ค่าหลัก
            main.startLifetime = lifetime * 0.95f; // อายุอนุภาค
            main.startSpeed = 0f; // ไม่มีความเร็วตั้งต้น
            main.startSize = config.streakWidth; // ขนาดเส้น
            main.startColor = color; // สีเส้น
            main.maxParticles = config.streakMaxParticles; // จำนวนสูงสุด
            main.simulationSpace = ParticleSystemSimulationSpace.Local; // เคลื่อนตามตัวปล่อย

            ParticleSystem.ShapeModule shape = system.shape; // รูปทรงจุดปล่อย
            shape.shapeType = ParticleSystemShapeType.Sphere; // ทรงกลม
            shape.radius = Mathf.Max(0.01f, radius); // รัศมี
            shape.radiusThickness = 0f; // ปล่อยจากผิวเท่านั้น
            shape.position = localCentre; // จุดศูนย์กลาง

            ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime; // ความเร็วตลอดอายุ
            velocity.enabled = true; // เปิดใช้
            velocity.space = ParticleSystemSimulationSpace.Local; // พิกัดของตัวปล่อย
            velocity.radial = new ParticleSystem.MinMaxCurve(-config.streakSpeed); // ดึงเข้าหาศูนย์กลาง

            ParticleSystem.EmissionModule emission = system.emission; // การปล่อย
            emission.enabled = true; // เปิดใช้
            emission.rateOverTime = rate; // จำนวนต่อวินาที

            system.Play(true); // เริ่มปล่อย
        }

        private void StopStreaks(bool clear) // หยุดเส้นดูด
        {
            ParticleSystemStopBehavior how = clear ? ParticleSystemStopBehavior.StopEmittingAndClear : ParticleSystemStopBehavior.StopEmitting; // ล้างทันทีหรือปล่อยให้หมดเอง
            if (surroundStreaks != null) surroundStreaks.Stop(true, how); // หยุดเส้นรอบๆ
            if (orbStreaks != null) orbStreaks.Stop(true, how); // หยุดเส้นจากลูกบอล
        }
    }
}

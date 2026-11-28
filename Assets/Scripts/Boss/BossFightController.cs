using System; // ใช้ Action สำหรับ event
using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using System.Collections.Generic; // ใช้ List
using UnityEngine; // API หลักของ Unity
using UnityEngine.Rendering; // ใช้ ShadowCastingMode
using UnityEngine.SceneManagement; // ใช้โหลดฉากใหม่
using WeatherForSale.Obby; // ใช้ PlayerController

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>ผลจบของการสู้บอส.</summary>
    public enum BossResult // ผลการสู้
    {
        /// <summary>ผนึกบอสในขวดม่วงได้.</summary>
        Won, // ชนะ
        /// <summary>ผู้เล่นแพ้ (ตกสนาม).</summary>
        PlayerDown, // ผู้เล่นแพ้
        /// <summary>หมดเวลา.</summary>
        TimeUp, // หมดเวลา
    }

    /// <summary>
    /// คุมการสู้ Tempest หนึ่งครั้ง: เวลา, การผลักผู้เล่น (ไม่มีเลือด ตกสนามคือแพ้), ผลแพ้ชนะ และรูปที่ท่าโจมตีสร้าง
    /// (เป็น <see cref="IBossArena"/> ของท่า). Story Mode และ Freeplay ใช้ฉากเดียวกันโดยฟัง <see cref="Finished"/>
    /// และ <see cref="ContinueRequested"/>; ถ้าไม่มีใครฟัง ปุ่ม Continue จะโหลดสนามใหม่. Implements: story-008 criteria 1, 3, 4, 7, 8.
    /// </summary>
    public sealed class BossFightController : MonoBehaviour, IBossArena // ตัวคุมการสู้บอสและสนาม
    {
        [SerializeField] private BossConfig config; // ค่าตั้งการสู้บอส
        [SerializeField] private PlayerController player; // ตัวผู้เล่น
        [SerializeField] private TempestBoss boss; // ตัวบอส
        [SerializeField] private BossSky sky; // ท้องฟ้าฉากบอส
        [SerializeField, Tooltip("Floor centre; its position is the middle of the arena floor surface.")] private Transform arenaCenter; // จุดกลางพื้นสนาม
        [SerializeField, Tooltip("Where the player starts and returns to after falling off.")] private Transform playerStart; // จุดเริ่มของผู้เล่น
        [SerializeField, Tooltip("The Storm Crystal prefab dropped after a suction in the later phases.")] private GameObject crystalPrefab; // prefab คริสตัล
        [SerializeField] private BossSuction suction; // ระบบดูด
        [SerializeField, Tooltip("Purple bottle on the floor; hidden until the boss is drawn in.")] private GameObject bottle; // ขวดม่วงบนพื้น
        [SerializeField, Tooltip("Start the fight when the scene starts. Off when a caller starts it with StartFight.")] private bool autoStart = true; // เริ่มสู้เองตอนเปิดฉาก

        private readonly List<GameObject> shapes = new List<GameObject>(); // รูปที่สร้างไว้ทั้งหมด
        private readonly List<Coroutine> routines = new List<Coroutine>(); // coroutine เสริมของท่า
        private Material shapeMaterial; // material ร่วมของรูปทุกอัน
        private bool running; // การสู้กำลังเดิน
        private bool finished; // การสู้จบแล้ว
        private float immuneUntil; // เวลาที่หมดอมตะ
        private GameObject crystal; // คริสตัลที่อยู่ในฉาก

        /// <summary>เวลาที่เหลือ (วินาที).</summary>
        public float TimeRemaining { get; private set; } // เวลาที่เหลือ

        /// <summary>เวลาที่ใช้ไปแล้ว (ใช้ตัดสินดาวลับ).</summary>
        public float SecondsUsed => config != null ? config.fightSeconds - TimeRemaining : 0f; // เวลาที่ใช้ไป

        /// <summary>ดาวลับ (1-3) ที่ได้; 0 ถ้าไม่ชนะ.</summary>
        public int SecretStars => Result == BossResult.Won && config != null ? config.SecretStarsFor(SecondsUsed) : 0; // ดาวลับที่ได้

        /// <summary>ผลการสู้ หรือ null ระหว่างสู้.</summary>
        public BossResult? Result { get; private set; } // ผลการสู้

        /// <summary>เรียกครั้งเดียวพร้อมผล (สำหรับ Won หลังแอนิเมชันชนะ).</summary>
        public event Action<BossResult> Finished; // แจ้งจบการสู้

        /// <summary>เรียกเมื่อกด Continue บนหน้าชนะ. ไม่มีผู้ฟัง: โหลดสนามใหม่.</summary>
        public event Action ContinueRequested; // แจ้งกดไปต่อ

        /// <summary>เรียกเมื่อ Sam โดนผลัก.</summary>
        public event Action PlayerHit; // แจ้งผู้เล่นโดน

        /// <summary>เรียกเมื่อเก็บคริสตัล.</summary>
        public event Action CrystalCollected; // แจ้งเก็บคริสตัล

        /// <summary>เรียกทุกครั้งที่ <see cref="Flash"/>.</summary>
        public event Action Flashed; // แจ้งแฟลช

        /// <summary>config ที่ใช้อยู่.</summary>
        public BossConfig Config => config; // อ่าน config

        /// <inheritdoc />
        public Vector3 Center => arenaCenter != null ? arenaCenter.position : Vector3.zero; // จุดกลางสนาม

        /// <inheritdoc />
        public float Radius => config != null ? config.arenaRadius : 14f; // รัศมีสนาม

        /// <inheritdoc />
        public Transform Player => player != null ? player.transform : null; // transform ผู้เล่น

        /// <inheritdoc />
        public float WarningHeight => 0.12f; // ความสูงรูปเตือนเหนือพื้น

        /// <inheritdoc />
        public Transform Boss => boss != null ? boss.transform : null; // transform บอส

        /// <inheritdoc />
        public float BossRestHeight => boss != null ? boss.RestHeight : (config != null ? config.bossHoverHeight : 0f); // ความสูงพักของบอส

        /// <inheritdoc />
        public void SetBossHeight(float centreHeight) // ตั้งความสูงบอส
        {
            if (boss != null) boss.SetTargetHeight(centreHeight); // ส่งต่อให้บอส
        }

        /// <inheritdoc />
        public void SetBossMoving(bool moving) // บอกว่าท่าขยับบอสเอง
        {
            if (boss != null) boss.attackMovesBoss = moving; // ส่งต่อให้บอส
        }

        private void Awake() // เตรียมตอนสร้าง
        {
            shapeMaterial = new Material(Shader.Find("Sprites/Default")); // material โปร่งใสของรูป
            if (bottle != null) bottle.SetActive(false); // ซ่อนขวดไว้ก่อน
            TimeRemaining = config.fightSeconds; // ตั้งเวลาเต็ม
        }

        private void OnEnable() // ผูก event ของบอส
        {
            boss.DefeatStarted += OnBossDefeatStarted; // ฟังเริ่มแพ้
            boss.Defeated += OnBossDefeated; // ฟังแพ้เสร็จ
            boss.ItemDropped += OnItemDropped; // ฟังดรอปคริสตัล
        }

        private void OnDisable() // ยกเลิก event ของบอส
        {
            boss.DefeatStarted -= OnBossDefeatStarted; // เลิกฟังเริ่มแพ้
            boss.Defeated -= OnBossDefeated; // เลิกฟังแพ้เสร็จ
            boss.ItemDropped -= OnItemDropped; // เลิกฟังดรอปคริสตัล
        }

        private void Start() // เริ่มฉาก
        {
            boss.Initialize(this); // ให้สนามแก่บอส
            if (autoStart) StartFight(); // เริ่มสู้อัตโนมัติ
        }

        /// <summary>เริ่มนาฬิกาและบอส. ไม่ทำอะไรถ้าเริ่มแล้วหรือจบแล้ว.</summary>
        public void StartFight() // เริ่มการสู้
        {
            if (running || finished) return; // เริ่มแล้วหรือจบแล้ว ข้าม
            running = true; // เริ่มเดินเวลา
            boss.Begin(); // บอสเริ่มโจมตี
        }

        private void Update() // ทำงานทุกเฟรม
        {
            if (!running) return; // ไม่ได้สู้ ข้าม
            TimeRemaining = Mathf.Max(0f, TimeRemaining - Time.deltaTime); // ลดเวลา
            if (TimeRemaining <= 0f) { Finish(BossResult.TimeUp); return; } // หมดเวลา แพ้
            if (player.transform.position.y < Center.y - config.fallDeathDepth) Finish(BossResult.PlayerDown); // ตกขอบสนาม แพ้
        }

        /// <summary>โหลดสนามใหม่ (Try Again ตอน Game Over).</summary>
        public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().name); // โหลดฉากเดิมใหม่

        /// <summary>Continue บนหน้าชนะ: บอกผู้ฟัง หรือโหลดใหม่ถ้าไม่มีใครฟัง.</summary>
        public void Continue() // กดไปต่อ
        {
            if (ContinueRequested != null) ContinueRequested.Invoke(); // มีผู้ฟัง ให้ผู้ฟังจัดการ
            else Restart(); // ไม่มี โหลดใหม่
        }

        private void OnItemDropped() // บอสดรอปคริสตัล
        {
            if (crystalPrefab == null || suction == null) return; // ไม่มี prefab หรือระบบดูด ข้าม
            ClearCrystal(); // ลบคริสตัลเก่า
            Vector2 ring = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(config.itemDropRadius * 0.6f, config.itemDropRadius); // จุดสุ่มรอบกลางสนาม
            Vector3 spot = Center + new Vector3(ring.x, 1.3f, ring.y); // ตำแหน่งลอยเหนือพื้น
            crystal = Instantiate(crystalPrefab, spot, Quaternion.identity, transform); // สร้างคริสตัล
            var item = crystal.GetComponent<SuctionBoostItem>(); // หยิบสคริปต์คริสตัล
            if (item != null) item.Collected += OnCrystalCollected; // ฟังตอนเก็บ
        }

        private void OnCrystalCollected() // ผู้เล่นเก็บคริสตัล
        {
            suction.Boost(); // บูสต์การดูดครั้งหน้า
            CrystalCollected?.Invoke(); // แจ้งเก็บคริสตัล
        }

        private void ClearCrystal() // ลบคริสตัลในฉาก
        {
            if (crystal != null) Destroy(crystal); // ทำลายคริสตัล
            crystal = null; // ล้างตัวอ้างอิง
        }

        private void OnBossDefeatStarted() // บอสเริ่มแพ้
        {
            ClearShapes(); // ลบรูปโจมตีทั้งหมด
            ClearCrystal(); // ลบคริสตัล
        }

        private void OnBossDefeated() => StartCoroutine(WinSequence()); // บอสหายไป เริ่มฉากชนะ

        private IEnumerator WinSequence() // ลำดับฉากชนะ
        {
            running = false; // หยุดนาฬิกา
            player.ControlEnabled = false; // ปิดการควบคุม
            yield return new WaitForSeconds(0.6f); // ขวดดูดพายุส่วนสุดท้าย
            if (suction != null) suction.ReleasePose(); // เก็บขวด
            player.ControlEnabled = false; // ปิดการควบคุมอีกครั้ง (ReleasePose เปิดคืน)
            if (sky != null) // มีท้องฟ้า
            {
                sky.Calm(); // ฟ้าสงบ
                if (config.rainbowOnWin) sky.ShowRainbow(player.transform.position, player.transform.forward); // รุ้งขึ้นหน้า Sam
            }
            yield return new WaitForSeconds(3f); // ให้ดูฉากชนะ
            Result = BossResult.Won; // บันทึกผลชนะ
            finished = true; // จบการสู้
            Finished?.Invoke(BossResult.Won); // แจ้งชนะ
        }

        private void Finish(BossResult result) // จบการสู้แบบแพ้
        {
            if (finished) return; // จบไปแล้ว ข้าม
            finished = true; // จำว่าจบ
            running = false; // หยุดนาฬิกา
            Result = result; // บันทึกผล
            boss.Stop(); // หยุดบอส
            StopAllRoutines(); // หยุด coroutine ของท่า
            ClearShapes(); // ลบรูปทั้งหมด
            ClearCrystal(); // ลบคริสตัล
            player.ControlEnabled = false; // ปิดการควบคุม
            Finished?.Invoke(result); // แจ้งผล
        }

        /// <inheritdoc />
        public Coroutine StartRoutine(IEnumerator routine) // เริ่ม coroutine เสริมของท่า
        {
            Coroutine c = StartCoroutine(routine); // เริ่ม coroutine
            routines.Add(c); // จำไว้เพื่อหยุดทีหลัง
            return c; // คืนให้ผู้เรียก
        }

        /// <inheritdoc />
        public GameObject SpawnDisc(Vector3 center, float radius, Color color) // สร้างแผ่นวงกลม
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder); // เริ่มจาก cylinder
            go.name = "BossDisc"; // ตั้งชื่อ
            go.GetComponent<MeshFilter>().sharedMesh = BossShapes.Disc; // ใช้ mesh กลมเนียนแทน
            go.transform.SetParent(transform, false); // ผูกกับตัวคุม
            go.transform.position = center; // วางตำแหน่ง
            go.transform.localScale = new Vector3(radius * 2f, 0.01f, radius * 2f); // แผ่นบางตามรัศมี
            return Track(go, color); // ตั้งสีและจำไว้
        }

        /// <inheritdoc />
        public GameObject SpawnBox(Vector3 center, Vector3 size, Quaternion rotation, Color color) // สร้างกล่อง
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube); // เริ่มจาก cube
            go.name = "BossBox"; // ตั้งชื่อ
            go.transform.SetParent(transform, false); // ผูกกับตัวคุม
            go.transform.SetPositionAndRotation(center, rotation); // วางตำแหน่งและหมุน
            go.transform.localScale = size; // ตั้งขนาด
            return Track(go, color); // ตั้งสีและจำไว้
        }

        /// <inheritdoc />
        public void Release(GameObject shape) // ลบรูปหนึ่งอัน
        {
            if (shape == null) return; // ไม่มีรูป ข้าม
            shapes.Remove(shape); // เอาออกจากรายการ
            Destroy(shape); // ทำลายรูป
        }

        /// <inheritdoc />
        public void HitPlayer(Vector3 pushDirection, float pushSpeed) // ผลักผู้เล่นกระเด็น
        {
            if (!running || Time.time < immuneUntil) return; // ไม่ได้สู้หรือยังอมตะ ข้าม
            immuneUntil = Time.time + config.hitImmuneSeconds; // เริ่มช่วงอมตะ
            PlayerHit?.Invoke(); // แจ้งผู้เล่นโดน

            pushDirection.y = 0f; // ผลักแนวราบ
            if (pushDirection.sqrMagnitude > 0.0001f && pushSpeed > 0f) // มีทิศและแรง
                player.Launch(pushDirection.normalized * pushSpeed + Vector3.up * (pushSpeed * 0.3f)); // ดีดผู้เล่นออกและขึ้นเล็กน้อย
        }

        /// <inheritdoc />
        public GameObject SpawnMesh(Mesh mesh, Vector3 position, Color color) // สร้างรูปจาก mesh
        {
            var go = new GameObject("BossMeshShape", typeof(MeshFilter), typeof(MeshRenderer), typeof(OwnedMesh)); // object พร้อม component
            go.transform.SetParent(transform, false); // ผูกกับตัวคุม
            go.transform.position = position; // วางตำแหน่ง
            go.GetComponent<MeshFilter>().sharedMesh = mesh; // ใส่ mesh
            go.GetComponent<OwnedMesh>().mesh = mesh; // ให้ลบ mesh พร้อมรูป
            return Track(go, color); // ตั้งสีและจำไว้
        }

        /// <inheritdoc />
        public void Flash() // แฟลชฟ้าผ่า
        {
            if (sky != null) sky.Flash(); // แฟลชแสงฟ้า
            Flashed?.Invoke(); // แจ้งแฟลช (HUD)
        }

        private GameObject Track(GameObject go, Color color) // ตั้งค่าการแสดงผลของรูปและจำไว้
        {
            Collider col = go.GetComponent<Collider>(); // หา collider
            if (col != null) DestroyImmediate(col); // ลบทิ้ง รูปห้ามขวางผู้เล่น
            var r = go.GetComponent<Renderer>(); // หยิบ renderer
            r.sharedMaterial = shapeMaterial; // ใช้ material ร่วม
            r.shadowCastingMode = ShadowCastingMode.Off; // ไม่ทำเงา
            r.receiveShadows = false; // ไม่รับเงา
            var block = new MaterialPropertyBlock(); // บล็อกค่า material
            block.SetColor("_Color", color); // ใส่สี
            r.SetPropertyBlock(block); // ส่งให้ renderer
            shapes.Add(go); // จำไว้เพื่อลบตอนจบ
            return go; // คืนรูป
        }

        private void StopAllRoutines() // หยุด coroutine เสริมทั้งหมด
        {
            foreach (Coroutine c in routines) // วนทุกตัว
                if (c != null) StopCoroutine(c); // หยุดตัวที่ยังมี
            routines.Clear(); // ล้างรายการ
        }

        private void ClearShapes() // ลบรูปทั้งหมด
        {
            foreach (GameObject go in shapes) // วนทุกรูป
                if (go != null) Destroy(go); // ทำลายรูปที่ยังอยู่
            shapes.Clear(); // ล้างรายการ
        }
    }

    /// <summary>ทำลาย mesh ที่สร้างขึ้นพร้อมกับรูป.</summary>
    public sealed class OwnedMesh : MonoBehaviour // ตัวช่วยลบ mesh
    {
        /// <summary>mesh ที่จะทำลาย.</summary>
        public Mesh mesh; // mesh ของรูปนี้

        private void OnDestroy() // เมื่อรูปถูกทำลาย
        {
            if (mesh != null) Destroy(mesh); // ทำลาย mesh ด้วย
        }
    }
}

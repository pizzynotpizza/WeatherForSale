using System; // ใช้ Action และ Array
using UnityEngine; // ใช้คลาสของ Unity
using UnityEngine.SceneManagement; // ใช้โหลดฉากใหม่

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>ช่วงสถานะของด่าน obby</summary>
    public enum ObbyLevelState // สถานะของด่าน
    {
        /// <summary>เวลาเดิน ผู้เล่นควบคุมได้</summary>
        Playing, // กำลังเล่น
        /// <summary>ถึงเส้นชัยก่อนหมดเวลา</summary>
        Completed, // ผ่านด่าน
        /// <summary>หมดเวลาก่อนถึงเส้นชัย</summary>
        GameOver, // แพ้
    }

    /// <summary>
    /// คุมกติกาของด่าน: ตัวจับเวลา, เช็คพอยต์, การเกิดใหม่, จำนวนครั้งที่ตก และสถานะ Playing / Completed / GameOver.
    /// ต่อกันด้วย reference ที่ serialize (ไม่ใช้ singleton); UI ฟังแค่ event. สถานะจบเป็นค่าสุดท้ายจนกว่า
    /// <see cref="RestartLevel"/> จะโหลดฉากใหม่. Implements: story-001 criteria 2-6.
    /// </summary>
    public sealed class ObbyLevelManager : MonoBehaviour // ตัวจัดการด่าน
    {
        [SerializeField] private ObbyLevelConfig config; // ค่าตั้งของด่าน
        [SerializeField] private PlayerController player; // ผู้เล่น
        [SerializeField] private ThirdPersonCamera playerCamera; // กล้องผู้เล่น
        [SerializeField, Tooltip("Initial spawn point, used until a checkpoint is touched.")] // จุดเกิดแรก
        private Transform startPoint; // จุดเริ่มต้นก่อนแตะเช็คพอยต์
        [SerializeField] private Checkpoint[] checkpoints = Array.Empty<Checkpoint>(); // เช็คพอยต์ทั้งหมด
        [SerializeField] private FinishTrigger finish; // เส้นชัย
        [SerializeField] private KillVolume[] killVolumes = Array.Empty<KillVolume>(); // พื้นที่ตายทั้งหมด

        private LevelTimer timer; // ตัวจับเวลาด่าน
        [SerializeField, Tooltip("After a respawn, more hazard touches within this many seconds are ignored (one hit = one fall).")] // เวลากันโดนซ้ำ
        private float respawnGraceSeconds = 0.3f; // ช่วงไม่นับการโดนซ้ำหลังเกิดใหม่

        private float lastRespawnTime = float.NegativeInfinity; // เวลาที่เกิดใหม่ล่าสุด
        private Vector3 respawnPosition; // ตำแหน่งเกิดใหม่ปัจจุบัน
        private float respawnYaw; // ทิศหันตอนเกิดใหม่

        /// <summary>เกิดทุกครั้งที่ <see cref="State"/> เปลี่ยน</summary>
        public event Action<ObbyLevelState> StateChanged; // แจ้งสถานะเปลี่ยน

        /// <summary>เกิดหลังเกิดใหม่ทุกครั้ง พร้อมจำนวนครั้งที่ตกรวม (story 005 ฟังอยู่)</summary>
        public event Action<int> DeathCountChanged; // แจ้งจำนวนครั้งที่ตาย

        /// <summary>เกิดเมื่อเช็คพอยต์กลายเป็นจุดเกิดใหม่</summary>
        public event Action<Checkpoint> CheckpointReached; // แจ้งทุกครั้งที่ผ่าน checkpoint
        public event Action<Checkpoint> CheckpointActivatedFirstTime; // แจ้งเฉพาะการเปิดใช้ครั้งแรก

        /// <summary>สถานะปัจจุบันของด่าน</summary>
        public ObbyLevelState State { get; private set; } = ObbyLevelState.Playing; // เริ่มที่กำลังเล่น

        /// <summary>จำนวนครั้งที่ตก (เกิดใหม่) ในรอบนี้ ทั้งจาก killHeight และ <see cref="KillVolume"/></summary>
        public int DeathCount { get; private set; } // จำนวนครั้งที่ตาย

        /// <summary>ตัวจับเวลาของด่าน</summary>
        public LevelTimer Timer => timer; // ส่งตัวจับเวลาออกไป

        /// <summary>วินาทีที่เหลือ</summary>
        public float RemainingSeconds => timer.Remaining; // เวลาที่เหลือ

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            timer = new LevelTimer(config.levelTimeSeconds); // สร้างตัวจับเวลา
            timer.Expired += OnTimerExpired; // ฟังตอนหมดเวลา

            Transform spawn = startPoint != null ? startPoint : player.transform; // ใช้จุดเริ่มหรือตำแหน่งผู้เล่น
            respawnPosition = spawn.position; // ตำแหน่งเกิดแรก
            respawnYaw = spawn.eulerAngles.y; // ทิศหันแรก
        }

        private void OnEnable() => Subscribe(true); // เริ่มฟัง event

        private void OnDisable() => Subscribe(false); // เลิกฟัง event

        private void Subscribe(bool on) // ผูก/ถอด event ของเช็คพอยต์ พื้นที่ตาย และเส้นชัย
        {
            foreach (Checkpoint checkpoint in checkpoints) // วนเช็คพอยต์
            {
                if (checkpoint == null) continue; // ข้ามช่องว่าง
                if (on) checkpoint.Touched += OnCheckpointTouched; // ผูก
                else checkpoint.Touched -= OnCheckpointTouched; // ถอด
            }
            foreach (KillVolume volume in killVolumes) // วนพื้นที่ตาย
            {
                if (volume == null) continue; // ข้ามช่องว่าง
                if (on) volume.PlayerEntered += OnKillVolumeEntered; // ผูก
                else volume.PlayerEntered -= OnKillVolumeEntered; // ถอด
            }
            if (finish == null) return; // ไม่มีเส้นชัยก็จบ
            if (on) finish.Reached += OnFinishReached; // ผูกเส้นชัย
            else finish.Reached -= OnFinishReached; // ถอดเส้นชัย
        }

        private void OnDestroy() // ถูกทำลาย
        {
            if (timer != null) timer.Expired -= OnTimerExpired; // เลิกฟังตัวจับเวลา
        }

        private void Start() => timer.Start(); // เริ่มนับเวลา

        private void Update() // ทุกเฟรม
        {
            if (State != ObbyLevelState.Playing) return; // ไม่ได้เล่นอยู่ก็ข้าม

            timer.Tick(Time.deltaTime); // เดินเวลา

            if (State == ObbyLevelState.Playing && player.transform.position.y < config.killHeight) Respawn(); // ยังเล่นอยู่และตกต่ำเกินก็เกิดใหม่
        }

        /// <summary>โหลดฉากปัจจุบันใหม่ เริ่มด่านจากต้น</summary>
        public void RestartLevel() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // โหลดฉากเดิมใหม่

        private void OnCheckpointTouched(Checkpoint checkpoint) // ผู้เล่นแตะเช็คพอยต์
        {
            if (State != ObbyLevelState.Playing) return; // ไม่ได้เล่นอยู่ก็ข้าม

            bool firstVisit = !checkpoint.IsActivated;
            respawnPosition = checkpoint.RespawnPosition; // ตั้งจุดเกิดใหม่
            respawnYaw = checkpoint.RespawnYaw; // ตั้งทิศหัน

            foreach (Checkpoint other in checkpoints) // อัปเดตสีทุกเช็คพอยต์
            {
                if (other != null) other.SetCurrent(other == checkpoint); // อันที่แตะเป็นอันปัจจุบัน
            }
            CheckpointReached?.Invoke(checkpoint); // แจ้งทุกครั้งเพื่อให้ Glide หยุดที่จุด
            if (firstVisit) CheckpointActivatedFirstTime?.Invoke(checkpoint); // popup เฉพาะการเปิดใช้ครั้งแรก
        }

        public void OnPlayerFell() // ผู้เล่นโดนพื้นที่ตาย
        {
            if (State != ObbyLevelState.Playing || Time.time < lastRespawnTime + respawnGraceSeconds) return; // โดนหลาย trigger พร้อมกันนับครั้งเดียว
            Respawn(); // เกิดใหม่
        }

        private void OnKillVolumeEntered(KillVolume volume)
        {
            if (State != ObbyLevelState.Playing || Time.time < lastRespawnTime + respawnGraceSeconds) return;
            LastRespawnWasImpact = volume != null && !volume.IsFallSurface;
            Respawn();
        }

        public bool LastRespawnWasImpact { get; private set; }

        private void Respawn() // ให้ผู้เล่นเกิดใหม่ (ไม่แตะตัวจับเวลา)
        {
            player.TeleportTo(respawnPosition + Vector3.up * config.respawnHeightOffset, respawnYaw); // ย้ายผู้เล่นไปจุดเกิด
            if (playerCamera != null) playerCamera.SetYaw(respawnYaw); // หมุนกล้องตาม

            lastRespawnTime = Time.time; // จำเวลาเกิดใหม่
            DeathCount++; // นับการตาย
            DeathCountChanged?.Invoke(DeathCount); // แจ้งจำนวนครั้งที่ตาย
            LastRespawnWasImpact = false;
        }

        private void OnFinishReached() // ถึงเส้นชัย
        {
            if (State != ObbyLevelState.Playing) return; // ไม่ได้เล่นอยู่ก็ข้าม
            timer.Stop(); // หยุดเวลา
            SetState(ObbyLevelState.Completed); // ผ่านด่าน
        }

        private void OnTimerExpired() // หมดเวลา
        {
            if (State != ObbyLevelState.Playing) return; // ไม่ได้เล่นอยู่ก็ข้าม
            SetState(ObbyLevelState.GameOver); // แพ้
        }

        private void SetState(ObbyLevelState newState) // เปลี่ยนสถานะ
        {
            State = newState; // ตั้งสถานะใหม่
            player.ControlEnabled = newState == ObbyLevelState.Playing; // ควบคุมได้เฉพาะตอนเล่น
            player.SetVirtualMove(Vector2.zero); // ล้างปุ่มเดินบนจอ
            StateChanged?.Invoke(newState); // แจ้งสถานะเปลี่ยน
        }
    }
}

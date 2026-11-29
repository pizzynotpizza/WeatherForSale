using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// trigger เริ่มร่อนที่อยู่เลยขอบหน้าผา: ผู้เล่นที่เดิน/กระโดดออกมาเข้าโซนนี้จะเริ่มร่อน (<see cref="GlideMode"/>,
    /// เพิ่มให้ผู้เล่นตอนใช้ครั้งแรก). โซนเก็บค่าปรับของการร่อน จึงปรับแต่ละช่วงแยกกันได้. บินตามทิศ forward
    /// ของ transform และไม่สูงเกิน <see cref="CeilingY"/>. Implements: story-004 Valley 1.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class GlideZone : MonoBehaviour // โซนเริ่มร่อน
    {
        [SerializeField] private Collider landingApron, landingPad; // พื้นก่อนเส้นชัยและแท่นเส้นชัยของช่วงร่อนสุดท้าย
        public Collider LandingApron => landingApron; // พื้นก่อนเส้นชัย
        public Collider LandingPad => landingPad; // แท่นเส้นชัย
        [Header("Ceiling")] // หมวดเพดาน
        [SerializeField, Tooltip("Glide ceiling (feet height) above this zone's origin, metres. W stops climbing as it gets near; above it the air pushes the glider down.")] // ความสูงเพดาน
        private float ceilingHeight = 2.5f; // เพดานเหนือจุดกำเนิดโซน
        [SerializeField, Min(0.01f), Tooltip("W's climb fades to zero over this many metres below the ceiling.")] // ช่วงลดแรงไต่
        private float ceilingSoftBand = 1.0f; // ช่วงที่แรงไต่ค่อย ๆ หมด
        [SerializeField, Min(0f), Tooltip("Sink speed forced above the ceiling, metres per second (W is ignored up there).")] // ความเร็วกดลง
        private float ceilingPushSpeed = 2.5f; // กดลงเมื่อสูงเกินเพดาน

        [Header("Forward (automatic)")] // หมวดบินไปข้างหน้า
        [SerializeField, Min(0f), Tooltip("Forward speed in level flight, metres per second.")] // ความเร็วบินระดับ
        private float cruiseSpeed = 8f; // ความเร็วปกติ
        [SerializeField, Min(0f), Tooltip("Forward speed while climbing at full climb rate (climbing trades speed for height).")] // ความเร็วตอนไต่
        private float climbForwardSpeed = 7f; // ไต่แล้วช้าลง
        [SerializeField, Min(0f), Tooltip("Forward speed while diving at full dive rate.")] // ความเร็วตอนดิ่ง
        private float diveForwardSpeed = 9.5f; // ดิ่งแล้วเร็วขึ้น
        [SerializeField, Min(0f), Tooltip("Lowest forward speed right after launch (a walk-off is slower than the glide), metres per second.")] // ความเร็วเริ่มต่ำสุด
        private float entryForwardSpeed = 7f; // ความเร็วต่ำสุดตอนเริ่ม
        [SerializeField, Min(0.01f), Tooltip("How quickly the forward speed follows its target, metres per second squared.")] // ความเร่งไปข้างหน้า
        private float forwardAcceleration = 4f; // เข้าหาความเร็วเป้าเร็วแค่ไหน

        [Header("Steering (A / D)")] // หมวดเลี้ยว
        [SerializeField, Min(0f), Tooltip("Top sideways speed, metres per second.")] // ความเร็วด้านข้างสูงสุด
        private float steerSpeed = 6f; // ความเร็วเลี้ยว
        [SerializeField, Min(0.01f), Tooltip("Sideways acceleration, metres per second squared.")] // ความเร่งด้านข้าง
        private float steerAcceleration = 16f; // ความเร่งเลี้ยว

        [Header("Height (W = up, S = down)")] // หมวดความสูง
        [SerializeField, Min(0f), Tooltip("Constant gentle sink with no vertical input, metres per second.")] // ความเร็วร่วงปกติ
        private float sinkSpeed = 1.1f; // ร่วงช้า ๆ เมื่อไม่กด
        [SerializeField, Min(0f), Tooltip("Climb rate holding W (net, below the ceiling band), metres per second.")] // ความเร็วไต่
        private float climbSpeed = 2.6f; // กด W ไต่ขึ้น
        [SerializeField, Min(0f), Tooltip("Dive rate holding S, metres per second.")] // ความเร็วดิ่ง
        private float diveSpeed = 5f; // กด S ดิ่งลง
        [SerializeField, Min(0.01f), Tooltip("How quickly the vertical speed follows its target, metres per second squared.")] // ความเร่งแนวตั้ง
        private float verticalAcceleration = 7f; // เข้าหาความเร็วแนวตั้งเร็วแค่ไหน
        [SerializeField, Min(0f), Tooltip("Upward speed kept from a jump when the glide starts, metres per second.")] // ความเร็วขึ้นที่เก็บไว้
        private float maxEntryClimbSpeed = 1.5f; // เก็บแรงกระโดดได้สูงสุด

        [Header("Landing / turning")] // หมวดลงจอดและหันตัว
        [SerializeField, Range(0f, 1f), Tooltip("Fraction of the horizontal glide speed kept when the glide ends on a landing ledge.")] // ความเร็วที่เก็บตอนลง
        private float landingSpeedKeep = 0.5f; // สัดส่วนความเร็วหลังลงจอด
        [SerializeField, Min(0f), Tooltip("How fast the player turns to face the flight direction, degrees per second.")] // ความเร็วหันตัว
        private float turnSpeedDegrees = 360f; // องศาต่อวินาที

        [Header("Glider visual")] // หมวดโมเดลเครื่องร่อน
        [SerializeField, Tooltip("Glider model shown on the player's back while gliding (visual only, no colliders). Shared between zones.")] // โมเดลเครื่องร่อน
        private Transform gliderVisual; // เครื่องร่อนที่แสดง
        [SerializeField, Tooltip("Glider origin (between its two handle poles, at grip height) on the player, local metres (player origin is at the feet): Sam's hands raised up and out.")] // ตำแหน่งเครื่องร่อน
        private Vector3 gliderOffset = new Vector3(0f, 1.26f, 0.08f); // ตำแหน่งบนตัวผู้เล่น
        [SerializeField, Range(0f, 60f), Tooltip("Glider roll at full steering, degrees.")] // มุมเอียงสูงสุด
        private float maxBankDegrees = 25f; // เอียงตอนเลี้ยวสุด
        [SerializeField, Range(0f, 45f), Tooltip("Largest glider pitch (nose up climbing, nose down diving), degrees.")] // มุมเชิดสูงสุด
        private float maxPitchDegrees = 15f; // เชิด/ก้มหัวสูงสุด

        [Header("Camera")] // หมวดกล้อง
        [SerializeField, Min(0.5f), Tooltip("Camera distance behind the player while gliding, metres.")] // ระยะกล้อง
        private float cameraDistance = 6f; // กล้องอยู่หลังผู้เล่น
        [SerializeField, Range(-20f, 60f), Tooltip("Camera pitch while gliding, degrees (low, so the canyon ahead is in view).")] // มุมกล้อง
        private float cameraPitch = 10f; // มุมก้มกล้องตอนร่อน
        [SerializeField, Min(0.1f), Tooltip("How quickly the camera eases behind the glider (per second).")] // ความไวกล้อง
        private float cameraSharpness = 3f; // กล้องตามเร็วแค่ไหน

        /// <summary>ความสูงโลก (เท้า) ที่ร่อนขึ้นไม่เกิน</summary>
        public float CeilingY => transform.position.y + ceilingHeight; // เพดานในพิกัดโลก
        /// <summary>ช่วงลดแรงไต่ใต้เพดาน (เมตร)</summary>
        public float CeilingSoftBand => ceilingSoftBand; // ช่วงลดแรงไต่
        /// <summary>ความเร็วกดลงเหนือเพดาน (m/s)</summary>
        public float CeilingPushSpeed => ceilingPushSpeed; // แรงกดลง
        /// <summary>ความเร็วบินระดับ (m/s)</summary>
        public float CruiseSpeed => cruiseSpeed; // ความเร็วปกติ
        /// <summary>ความเร็วไปหน้าตอนไต่สุด (m/s)</summary>
        public float ClimbForwardSpeed => climbForwardSpeed; // ความเร็วตอนไต่
        /// <summary>ความเร็วไปหน้าตอนดิ่งสุด (m/s)</summary>
        public float DiveForwardSpeed => diveForwardSpeed; // ความเร็วตอนดิ่ง
        /// <summary>ความเร็วไปหน้าต่ำสุดตอนเริ่ม (m/s)</summary>
        public float EntryForwardSpeed => entryForwardSpeed; // ความเร็วเริ่ม
        /// <summary>ความเร่งไปข้างหน้า (m/s²)</summary>
        public float ForwardAcceleration => forwardAcceleration; // ความเร่งไปหน้า
        /// <summary>ความเร็วด้านข้างสูงสุด (m/s)</summary>
        public float SteerSpeed => steerSpeed; // ความเร็วเลี้ยว
        /// <summary>ความเร่งด้านข้าง (m/s²)</summary>
        public float SteerAcceleration => steerAcceleration; // ความเร่งเลี้ยว
        /// <summary>ความเร็วร่วงเมื่อไม่กด (m/s)</summary>
        public float SinkSpeed => sinkSpeed; // ความเร็วร่วง
        /// <summary>ความเร็วไต่เมื่อกด W (m/s)</summary>
        public float ClimbSpeed => climbSpeed; // ความเร็วไต่
        /// <summary>ความเร็วดิ่งเมื่อกด S (m/s)</summary>
        public float DiveSpeed => diveSpeed; // ความเร็วดิ่ง
        /// <summary>ความเร่งแนวตั้ง (m/s²)</summary>
        public float VerticalAcceleration => verticalAcceleration; // ความเร่งแนวตั้ง
        /// <summary>ความเร็วขึ้นที่เก็บจากการกระโดดตอนเริ่ม (m/s)</summary>
        public float MaxEntryClimbSpeed => maxEntryClimbSpeed; // แรงกระโดดที่เก็บ
        /// <summary>สัดส่วนความเร็วแนวราบที่เก็บตอนลงจอด</summary>
        public float LandingSpeedKeep => landingSpeedKeep; // ความเร็วหลังลง
        /// <summary>ความเร็วหันเข้าทิศบิน (องศา/วินาที)</summary>
        public float TurnSpeedDegrees => turnSpeedDegrees; // ความเร็วหันตัว
        /// <summary>โมเดลเครื่องร่อนที่จะแสดง หรือ null</summary>
        public Transform GliderVisual => gliderVisual; // โมเดลเครื่องร่อน
        /// <summary>ตำแหน่งเครื่องร่อนบนผู้เล่น (local)</summary>
        public Vector3 GliderOffset => gliderOffset; // ตำแหน่งเครื่องร่อน
        /// <summary>มุมเอียงตอนเลี้ยวสุด (องศา)</summary>
        public float MaxBankDegrees => maxBankDegrees; // มุมเอียงสูงสุด
        /// <summary>มุมเชิดสูงสุด (องศา)</summary>
        public float MaxPitchDegrees => maxPitchDegrees; // มุมเชิดสูงสุด
        /// <summary>ระยะกล้องตอนร่อน (เมตร)</summary>
        public float CameraDistance => cameraDistance; // ระยะกล้อง
        /// <summary>มุมกล้องตอนร่อน (องศา)</summary>
        public float CameraPitch => cameraPitch; // มุมกล้อง
        /// <summary>ความไวกล้องตอนร่อน (ต่อวินาที)</summary>
        public float CameraSharpness => cameraSharpness; // ความไวกล้อง

        private void OnTriggerEnter(Collider other) => TryStart(other); // เข้ามาแล้วลองเริ่มร่อน

        private void OnTriggerStay(Collider other) => TryStart(other); // ยังอยู่ข้างในก็ลองซ้ำ

        private void TryStart(Collider other) // เริ่มร่อนถ้าผู้เล่นลอยอยู่
        {
            PlayerController player = other.GetComponentInParent<PlayerController>(); // หาผู้เล่น
            if (player == null || player.MovementSuspended || player.IsGrounded || !player.ControlEnabled) return; // ต้องลอยอยู่และควบคุมได้
            if (!player.TryGetComponent(out GlideMode glide)) glide = player.gameObject.AddComponent<GlideMode>(); // ไม่มี GlideMode ก็เพิ่ม
            glide.Begin(this); // เริ่มร่อนด้วยค่าของโซนนี้
        }
    }
}

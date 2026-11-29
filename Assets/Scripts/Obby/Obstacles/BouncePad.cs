using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ดีดผู้เล่นขึ้นเมื่อลงมาเหยียบ (เห็ดเด้ง, สปริง). ต้องมี <see cref="RideableSurface"/> บน GameObject เดียวกัน.
    /// Implements: story-004, Rainforest 1 "bounce mushrooms" (เห็ดเด้งส่งตัวสูง).
    /// </summary>
    [RequireComponent(typeof(RideableSurface))] // ต้องมีพื้นที่เหยียบได้
    public sealed class BouncePad : MonoBehaviour // แท่นเด้ง
    {
        [SerializeField, Tooltip("World-space velocity given to the player on landing, metres per second. Y sets the height: apex = y^2 / (2 * gravity).")] // ความเร็วที่ดีด
        private Vector3 launchVelocity = new Vector3(0f, 15f, 0f); // ความเร็วดีดผู้เล่น

        [SerializeField, Min(0f), Tooltip("Seconds after a launch during which the pad ignores new landings.")] // เวลาพัก
        private float cooldownSeconds = 0.3f; // เวลาก่อนดีดได้อีก

        [SerializeField, Tooltip("Visual squashed while launching (optional). Scaled around its own origin.")] // ภาพที่ยุบ
        private Transform squashTarget; // โมเดลที่ยุบตอนดีด

        [SerializeField, Range(0.2f, 1f), Tooltip("Vertical scale of the visual at the deepest point of the squash (1 = no squash).")] // ยุบลึกสุด
        private float squashScaleY = 0.65f; // สเกลแนวตั้งตอนยุบสุด

        [SerializeField, Min(0.01f), Tooltip("Duration of the squash-and-recover animation, seconds.")] // ระยะเวลายุบ
        private float squashSeconds = 0.3f; // เวลายุบและคืนรูป

        private RideableSurface surface; // พื้นที่ผู้เล่นเหยียบ
        private Vector3 baseScale = Vector3.one; // สเกลเดิมของโมเดล
        private float nextAllowedTime; // เวลาที่ดีดได้อีกครั้ง
        private float squashTimer; // เวลาที่เหลือของแอนิเมชันยุบ

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            surface = GetComponent<RideableSurface>(); // เก็บพื้นผิวไว้
            if (squashTarget != null) baseScale = squashTarget.localScale; // จำสเกลเดิม
        }

        private void OnEnable() => surface.RiderLanded += OnRiderLanded; // ฟังตอนผู้เล่นลงมา

        private void OnDisable() => surface.RiderLanded -= OnRiderLanded; // เลิกฟัง

        private void OnRiderLanded(PlayerController player) // ผู้เล่นลงมาเหยียบ
        {
            if (Time.time < nextAllowedTime) return; // ยังติดเวลาพัก
            nextAllowedTime = Time.time + cooldownSeconds; // ตั้งเวลาพักใหม่
            squashTimer = squashSeconds; // เริ่มแอนิเมชันยุบ
            player.Launch(launchVelocity); // ดีดผู้เล่น
            WeatherForSale.Audio.GameAudio.PlayBounce(); // เสียงดึ๋ง
        }

        private void Update() // ทุกเฟรม
        {
            if (squashTarget == null || squashTimer <= 0f) return; // ไม่มีอะไรต้องยุบ

            squashTimer = Mathf.Max(0f, squashTimer - Time.deltaTime); // นับเวลาลง
            float progress = 1f - squashTimer / squashSeconds; // ความคืบหน้า 0 ถึง 1
            float squash = Mathf.Sin(progress * Mathf.PI); // ยุบ 0 -> 1 -> 0
            float shrink = (1f - squashScaleY) * squash; // ยุบลงเท่าไร
            squashTarget.localScale = new Vector3(baseScale.x * (1f + shrink * 0.5f), baseScale.y * (1f - shrink), baseScale.z * (1f + shrink * 0.5f)); // แบนลงและบานออกข้าง
            if (squashTimer <= 0f) squashTarget.localScale = baseScale; // จบแล้วคืนสเกลเดิม
        }
    }
}

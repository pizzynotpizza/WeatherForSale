using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ส่งสถานะจาก <see cref="PlayerController"/> ไปยัง Animator: "Speed" 0..1 (ยืน → เดิน → วิ่ง),
    /// "Grounded", "VerticalSpeed" และ trigger "Jump" ตอนเริ่มกระโดด. เป็นภาพอย่างเดียว ไม่ขยับผู้เล่น.
    /// </summary>
    public sealed class PlayerAnimator : MonoBehaviour // ตัวคุมแอนิเมชันผู้เล่น
    {
        private static readonly int SpeedId = Animator.StringToHash("Speed"); // id พารามิเตอร์ความเร็ว
        private static readonly int GroundedId = Animator.StringToHash("Grounded"); // id พารามิเตอร์อยู่บนพื้น
        private static readonly int VerticalSpeedId = Animator.StringToHash("VerticalSpeed"); // id ความเร็วแนวตั้ง
        private static readonly int JumpId = Animator.StringToHash("Jump"); // id trigger กระโดด

        [SerializeField, Tooltip("Movement source.")] // แหล่งการเคลื่อนที่
        private PlayerController player; // ตัวควบคุมผู้เล่น

        [SerializeField, Tooltip("Animator on the character model (child of the player).")] // Animator ของโมเดล
        private Animator animator; // Animator ที่จะสั่ง

        [SerializeField, Tooltip("How quickly the Speed parameter follows the real speed (higher = snappier).")] // ความไวของ Speed
        private float speedDamping = 12f; // ยิ่งสูงยิ่งตามไว

        private float smoothedSpeed; // ความเร็วที่ทำให้นุ่มแล้ว
        private GlideMode glide; // โหมดร่อน (เพิ่มตอนร่อนครั้งแรก)

        private void OnEnable() // เปิดใช้งาน
        {
            if (player != null) player.Jumped += OnJumped; // ฟังตอนกระโดด
        }

        private void OnDisable() // ปิดใช้งาน
        {
            if (player != null) player.Jumped -= OnJumped; // เลิกฟัง
        }

        private void Update() // ทุกเฟรม
        {
            if (player == null || animator == null) return; // ขาดของก็ข้าม

            if (glide == null) player.TryGetComponent(out glide); // หา GlideMode (ถูกเพิ่มตอนร่อนครั้งแรก)
            if (glide != null && glide.IsGliding) // กำลังร่อน: ค้างท่ายืน ให้ GlideHandsIK ยกแขน
            {
                smoothedSpeed = 0f; // รีเซ็ตความเร็ว
                animator.SetFloat(SpeedId, 0f); // ไม่เล่นท่าเดิน
                animator.SetBool(GroundedId, true); // ทำเหมือนอยู่บนพื้น
                animator.SetFloat(VerticalSpeedId, 0f); // ไม่มีความเร็วแนวตั้ง
                return; // จบเฟรมนี้
            }

            Vector3 v = player.Velocity; // ความเร็วผู้เล่น
            float horizontal = new Vector2(v.x, v.z).magnitude / Mathf.Max(0.01f, player.MaxMoveSpeed); // ความเร็วแนวราบเทียบกับสูงสุด
            smoothedSpeed = Mathf.Lerp(smoothedSpeed, Mathf.Clamp01(horizontal), 1f - Mathf.Exp(-speedDamping * Time.deltaTime)); // ทำให้นุ่มแบบไม่ขึ้นกับเฟรม

            animator.SetFloat(SpeedId, smoothedSpeed); // ส่งความเร็ว
            animator.SetBool(GroundedId, player.IsGrounded); // ส่งสถานะอยู่บนพื้น
            animator.SetFloat(VerticalSpeedId, v.y); // ส่งความเร็วแนวตั้ง
        }

        private void OnJumped() // ผู้เล่นกระโดด
        {
            if (animator == null) return; // ไม่มี Animator ก็ข้าม
            if (animator.GetCurrentAnimatorStateInfo(0).shortNameHash == JumpId) animator.Play(JumpId, 0, 0f); // อยู่ท่า Jump แล้ว (ตกลงบนเห็ด): เริ่มท่ากางแขนใหม่
            else animator.SetTrigger(JumpId); // เล่นท่ากระโดด
        }
    }
}

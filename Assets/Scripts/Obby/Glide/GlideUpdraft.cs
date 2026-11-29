using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// เสาลมพัดขึ้นสำหรับคนร่อน: ขณะผู้เล่นที่ร่อนอยู่ในขอบเขต จะถูกยก (<see cref="GlideMode.AddUpdraft"/>).
    /// แรงยกหยุดที่ด้านบนของกล่อง จึงไม่ควรสูงกว่าเพดานร่อน. ไม่มีผลกับคนเดิน. เช็คด้วย bounds ทุกเฟรม
    /// (ไม่ใช้ trigger exit) จึงไม่ค้างแรงยกหลังเกิดใหม่. Implements: story-004 Valley 1.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class GlideUpdraft : MonoBehaviour // เสาลมสำหรับการร่อน
    {
        [SerializeField, Min(0f), Tooltip("Upward speed the column pulls the glider toward, metres per second.")] // ความเร็วขึ้นเป้าหมาย
        private float liftSpeed = 8f; // ความเร็วที่ลมดึงขึ้น

        [SerializeField, Min(0f), Tooltip("How quickly the glider's vertical speed reaches the lift, metres per second squared.")] // ความเร่งเข้าหาเป้า
        private float liftAcceleration = 20f; // เร่งความเร็วแนวตั้งเร็วแค่ไหน

        [SerializeField, Tooltip("Height above the player's feet tested against the column, metres (about the body centre).")] // ความสูงจุดเช็ค
        private float probeHeight = 0.7f; // จุดกลางตัวที่ใช้เช็ค

        private Collider column; // collider ของเสาลม
        private PlayerController player; // ผู้เล่นที่เคยเข้ามา
        private GlideMode glide; // โหมดร่อนของผู้เล่น

        private void Awake() => column = GetComponent<Collider>(); // เก็บ collider ไว้ใช้

        private void OnTriggerEnter(Collider other) // มีอะไรเข้ามา
        {
            PlayerController entered = other.GetComponentInParent<PlayerController>(); // หาผู้เล่น
            if (entered != null) player = entered; // จำผู้เล่นไว้
        }

        private void Update() // ทุกเฟรม
        {
            if (player == null) return; // ยังไม่มีผู้เล่นก็ข้าม
            if (glide == null && !player.TryGetComponent(out glide)) return; // หา GlideMode ไม่เจอก็ข้าม
            if (!glide.IsGliding) return; // ไม่ได้ร่อนก็ข้าม
            if (!column.bounds.Contains(player.transform.position + Vector3.up * probeHeight)) return; // อยู่นอกเสาลมก็ข้าม
            glide.AddUpdraft(liftSpeed, liftAcceleration); // ยกผู้เล่นขึ้น
            WeatherForSale.Audio.GameAudio.NotifyLift(); // เสียงลมเป่าขณะเสาลมยกตัว
        }
    }
}

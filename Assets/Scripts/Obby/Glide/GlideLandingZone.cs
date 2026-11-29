using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// อากาศเหนือขอบที่ลงจอด: ผู้เล่นที่ร่อนเข้ามาจะหยุดร่อน (<see cref="GlideMode.End"/> แบบลงจอด)
    /// แล้วตกลงบนขอบตามปกติ. ให้สูงเกินเพดานร่อนเพื่อไม่ให้บินข้ามได้. Implements: story-004 Valley 1.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class GlideLandingZone : MonoBehaviour // โซนลงจอดจากการร่อน
    {
        private void OnTriggerEnter(Collider other) => TryLand(other); // เข้ามาแล้วลองให้ลงจอด

        private void OnTriggerStay(Collider other) => TryLand(other); // ยังอยู่ข้างในก็ลองซ้ำ

        private static void TryLand(Collider other) // หยุดร่อนถ้าผู้เล่นกำลังร่อน
        {
            PlayerController player = other.GetComponentInParent<PlayerController>(); // หาผู้เล่น
            if (player == null || !player.TryGetComponent(out GlideMode glide) || !glide.IsGliding) return; // ไม่ได้ร่อนก็ข้าม
            if (!glide.RequiresPad) glide.End(true); // จบการร่อนแบบลงจอด
        }
    }
}

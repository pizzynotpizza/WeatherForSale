using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// พื้นลื่น: ขณะยืนอยู่ ความเร่งบนพื้นของผู้เล่นคูณด้วย <c>traction</c> ทำให้ไถลไปตามโมเมนตัม.
    /// เป็น <see cref="RideableSurface"/> จึงวางคู่กับ <see cref="CollapsingPlatform"/> ได้. บนพื้นเอียง
    /// <see cref="PlayerController"/> จะดึงผู้เล่นลงเนินตามแรงโน้มถ่วง x (1 - traction). Implements: story-004 Glacier 1, 2.
    /// </summary>
    public sealed class IceSurface : RideableSurface // พื้นน้ำแข็ง
    {
        [SerializeField, Range(0.02f, 1f), Tooltip("Multiplier on the player's ground acceleration (1 = normal ground). Smaller = more slippery.")] // ค่าการยึดเกาะ
        private float traction = 0.12f; // น้อย = ลื่นมาก

        /// <inheritdoc />
        public override float Traction => traction; // ส่งค่าการยึดเกาะให้ผู้เล่น
    }
}

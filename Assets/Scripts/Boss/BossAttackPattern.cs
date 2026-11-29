using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// ท่าโจมตีหนึ่งแบบของบอส (เป็น asset). <see cref="TempestBoss"/> เล่นท่าใน <see cref="BossConfig"/> ทีละท่า
    /// ท่าใหม่ = subclass ใหม่ + asset ใหม่ โดยไม่ต้องแก้บอส. ทุกท่าแสดงรูปเตือนนาน <see cref="telegraphSeconds"/> ก่อนโดน.
    /// Implements: story-008 criterion 2.
    /// </summary>
    public abstract class BossAttackPattern : ScriptableObject // คลาสแม่ของท่าโจมตีทุกท่า
    {
        [Tooltip("Name shown in the corner banner while the pattern runs.")] // คำอธิบายใน Inspector
        public string displayName = "Attack"; // ชื่อท่าที่โชว์บนป้ายมุมจอ

        [Min(0.1f), Tooltip("Seconds the warning shape shows before the hit lands, at difficulty 1.")] // คำอธิบายใน Inspector
        public float telegraphSeconds = 1.2f; // เวลาแสดงรูปเตือนก่อนโดนตี

        [Min(0f), Tooltip("Speed the player is thrown away at when hit, metres per second. Near the arena edge it throws Sam off.")] // คำอธิบายใน Inspector
        public float knockback = 22f; // ความแรงที่ผู้เล่นกระเด็นเมื่อโดน

        /// <summary>ทิศแนวราบจาก <paramref name="origin"/> ไปหาผู้เล่น; สุ่มทิศถ้าอยู่ตำแหน่งเดียวกัน.</summary>
        protected static Vector3 Away(IBossArena arena, Vector3 origin) // หาทิศผลักผู้เล่นออกจากจุดกำเนิด
        {
            Vector3 d = arena.Player.position - origin; // เวกเตอร์จากจุดกำเนิดไปผู้เล่น
            d.y = 0f; // ตัดแกนตั้งออก ให้เหลือแนวราบ
            if (d.sqrMagnitude >= 0.01f) return d.normalized; // ถ้าห่างพอ ใช้ทิศนั้นเลย
            Vector2 r = Random.insideUnitCircle.normalized; // ทับกันอยู่ สุ่มทิศใหม่
            return new Vector3(r.x, 0f, r.y); // แปลงทิศสุ่มเป็น 3D แนวราบ
        }

        /// <summary>เล่นท่าโจมตี; yield จนจบทั้งหมด (โดนครั้งสุดท้ายแล้วและลบรูปแล้ว).</summary>
        /// <param name="arena">สนามที่ใช้สร้างรูปและทำร้ายผู้เล่น.</param>
        /// <param name="difficulty">1 ในรอบแรก สูงขึ้นในรอบหลัง (โดนถี่ขึ้น เตือนสั้นลง).</param>
        public abstract IEnumerator Run(IBossArena arena, float difficulty); // ท่าลูกต้องเขียนการโจมตีเอง

        /// <summary>เวลาเตือนที่ <paramref name="difficulty"/>: สั้นลงทุกรอบ แต่ไม่ต่ำกว่า 0.45 วินาที.</summary>
        protected float Telegraph(float difficulty) => Mathf.Max(0.45f, telegraphSeconds / Mathf.Max(1f, difficulty)); // คำนวณเวลาเตือนตามความยาก
    }
}

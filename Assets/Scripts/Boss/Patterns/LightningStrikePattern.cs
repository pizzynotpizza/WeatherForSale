using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using System.Collections.Generic; // ใช้ List
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// ฟ้าผ่าเป็นจุด: วงแดงขึ้นบนพื้นและค่อยๆ เต็ม แล้วสายฟ้าลงในวง. ออกจากวงก่อนเต็ม.
    /// สายฟ้าไล่ผู้เล่น (ส่วนใหญ่ลงที่หรือใกล้ผู้เล่น) และวงไม่ทับกันจึงมีที่หนีเสมอ. โดนแล้วกระเด็น ใกล้ขอบคือตก.
    /// </summary>
    [CreateAssetMenu(fileName = "Pattern_Lightning", menuName = "Weather For Sale/Boss/Lightning Strike")] // เพิ่มเมนูสร้าง asset
    public sealed class LightningStrikePattern : BossAttackPattern // ท่าฟ้าผ่า
    {
        [Min(1), Tooltip("Strikes in a volley at difficulty 1.")] // คำอธิบายใน Inspector
        public int strikes = 4; // จำนวนฟ้าผ่าต่อชุด

        [Min(0.1f), Tooltip("Seconds between the start of two strikes.")] // คำอธิบายใน Inspector
        public float intervalSeconds = 0.6f; // เวลาระหว่างฟ้าผ่าแต่ละครั้ง

        [Min(0.5f), Tooltip("Radius of the hit circle, metres.")] // คำอธิบายใน Inspector
        public float strikeRadius = 2.6f; // รัศมีวงที่โดน

        [Range(0f, 1f), Tooltip("Chance that a strike lands right on the player (the rest land near the player).")] // คำอธิบายใน Inspector
        public float onPlayerChance = 0.6f; // โอกาสผ่าตรงตัวผู้เล่น

        [Min(0f), Tooltip("How far from the player the other strikes may land, metres.")] // คำอธิบายใน Inspector
        public float scatterRadius = 7f; // ระยะกระจายรอบผู้เล่น

        [Min(0f), Tooltip("Extra gap kept between two circles that are on screen together, metres.")] // คำอธิบายใน Inspector
        public float circleGap = 0.6f; // ช่องว่างกันวงทับกัน

        /// <inheritdoc />
        public override IEnumerator Run(IBossArena arena, float difficulty) // เล่นท่าฟ้าผ่า
        {
            int count = Mathf.RoundToInt(strikes + (difficulty - 1f) * 2f); // จำนวนฟ้าผ่าตามความยาก
            float warning = Telegraph(difficulty); // เวลาเตือน
            var active = new List<Vector3>(); // จุดกลางวงที่ยังไม่ผ่า
            Coroutine last = null; // ฟ้าผ่าล่าสุดที่เริ่มไป
            for (int i = 0; i < count; i++) // เริ่มทีละครั้ง
            {
                if (TryPickSpot(arena, active, i == 0, out Vector3 spot)) // หาจุดว่างได้
                    last = arena.StartRoutine(Strike(arena, spot, warning, active)); // เริ่มฟ้าผ่าคู่ขนาน
                yield return new WaitForSeconds(intervalSeconds / Mathf.Sqrt(difficulty)); // รอก่อนครั้งถัดไป
            }
            if (last != null) yield return last; // รอครั้งสุดท้ายจบ
            while (active.Count > 0) yield return null; // รอจนทุกวงผ่าเสร็จ
        }

        private bool TryPickSpot(IBossArena arena, List<Vector3> active, bool forcePlayer, out Vector3 spot) // หาจุดผ่าที่ไม่ทับวงอื่น
        {
            float minDistance = strikeRadius * 2f + circleGap; // ระยะห่างขั้นต่ำระหว่างวง
            for (int attempt = 0; attempt < 14; attempt++) // ลองสุ่มหลายครั้ง
            {
                Vector3 p = arena.Player.position; // เริ่มจากตำแหน่งผู้เล่น
                bool onPlayer = forcePlayer || (attempt < 4 && Random.value < onPlayerChance); // ผ่าตรงตัวหรือไม่
                if (!onPlayer) // ไม่ตรงตัว สุ่มจุดรอบๆ
                {
                    Vector2 jitter = Random.insideUnitCircle.normalized * Random.Range(strikeRadius * 1.5f, scatterRadius); // ระยะเยื้องแบบสุ่ม
                    p += new Vector3(jitter.x, 0f, jitter.y); // เลื่อนจุดออกไป
                }
                p = ClampToArena(arena, p); // ไม่ให้ออกนอกสนาม
                if (IsFree(active, p, minDistance)) { spot = p; return true; } // จุดว่าง ใช้ได้
            }
            spot = default; // หาไม่ได้
            return false; // ข้ามครั้งนี้
        }

        private static bool IsFree(List<Vector3> active, Vector3 p, float minDistance) // ตรวจว่าจุดนี้ไม่ใกล้วงอื่น
        {
            foreach (Vector3 other in active) // เทียบกับทุกวงที่ยังอยู่
            {
                Vector3 d = other - p; // ระยะถึงวงนั้น
                d.y = 0f; // ดูแนวราบเท่านั้น
                if (d.magnitude < minDistance) return false; // ใกล้เกิน ไม่ว่าง
            }
            return true; // ว่าง
        }

        private IEnumerator Strike(IBossArena arena, Vector3 target, float warning, List<Vector3> active) // ลำดับฟ้าผ่าหนึ่งครั้ง
        {
            active.Add(target); // จองจุดนี้ไว้
            Vector3 floor = new Vector3(target.x, arena.Center.y + arena.WarningHeight, target.z); // จุดวางวงบนพื้น
            GameObject outline = arena.SpawnDisc(floor, strikeRadius, new Color(1f, 0.05f, 0.05f, 0.65f)); // วงขอบแดง
            GameObject fill = arena.SpawnDisc(floor + Vector3.up * 0.03f, 0.05f, new Color(1f, 0.35f, 0.2f, 0.95f)); // วงในที่ค่อยๆ ขยาย
            GameObject column = arena.SpawnDisc(floor + Vector3.up * 4f, strikeRadius, new Color(1f, 0.15f, 0.1f, 0.16f)); // เสาแสงจางให้เห็นจากไกล
            column.transform.localScale = new Vector3(strikeRadius * 2f, 4f, strikeRadius * 2f); // ยืดเสาให้สูง
            for (float t = 0f; t < warning; t += Time.deltaTime) // ช่วงเตือน
            {
                float k = Mathf.Clamp01(t / warning); // ความคืบหน้าการเตือน
                SetDiscRadius(fill, Mathf.Lerp(0.05f, strikeRadius, k)); // ขยายวงใน
                SetAlpha(outline, 0.55f + 0.35f * Mathf.Abs(Mathf.Sin(t * (6f + 14f * k)))); // ขอบกะพริบเร็วขึ้น
                yield return null; // รอเฟรมถัดไป
            }
            arena.Release(fill); // ลบวงใน
            arena.Release(column); // ลบเสาแสง

            arena.Flash(); // แฟลชฟ้าผ่า
            WeatherForSale.Audio.GameAudio.PlayBossAttack("Thunder"); // เสียงฟ้าผ่า
            GameObject bolt = arena.SpawnBox(floor + Vector3.up * 10f, new Vector3(0.5f, 20f, 0.5f), Quaternion.identity, new Color(0.9f, 0.96f, 1f, 0.95f)); // แท่งสายฟ้า
            Vector3 flat = arena.Player.position - floor; // ผู้เล่นเทียบจุดผ่า
            flat.y = 0f; // ดูแนวราบเท่านั้น
            if (flat.magnitude <= strikeRadius) arena.HitPlayer(Away(arena, floor), knockback); // อยู่ในวง โดนผลัก
            yield return new WaitForSeconds(0.18f); // สายฟ้าค้างไว้แป๊บ
            arena.Release(bolt); // ลบสายฟ้า
            arena.Release(outline); // ลบวงขอบ
            active.Remove(target); // ปล่อยจุดนี้
        }

        private static Vector3 ClampToArena(IBossArena arena, Vector3 p) // ดึงจุดกลับเข้าสนาม
        {
            Vector3 d = p - arena.Center; // ระยะจากกลางสนาม
            d.y = 0f; // ดูแนวราบเท่านั้น
            float max = arena.Radius - 1f; // ระยะไกลสุดที่ยอม
            if (d.magnitude > max) d = d.normalized * max; // เกินขอบ ดึงกลับ
            return arena.Center + d; // จุดที่อยู่ในสนาม
        }

        private static void SetDiscRadius(GameObject disc, float radius) // ปรับรัศมีแผ่นกลม
        {
            if (disc != null) disc.transform.localScale = new Vector3(radius * 2f, disc.transform.localScale.y, radius * 2f); // สเกล X/Z ตามรัศมี
        }

        private static void SetAlpha(GameObject shape, float alpha) // ปรับความทึบวงแดง
        {
            var r = shape != null ? shape.GetComponent<Renderer>() : null; // หยิบ renderer ถ้ามีรูป
            if (r == null) return; // ไม่มี renderer ข้าม
            var block = new MaterialPropertyBlock(); // บล็อกค่า material
            block.SetColor("_Color", new Color(1f, 0.05f, 0.05f, alpha)); // สีแดงกับความทึบใหม่
            r.SetPropertyBlock(block); // ส่งให้ renderer
        }
    }
}

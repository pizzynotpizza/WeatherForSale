using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// ลูกเห็บตกเป็นวงรอบบอสทีละวง. วงสีฟ้าแบนบนพื้นเตือนก่อน แล้วตกลงมาเป็นกำแพงเตี้ย.
    /// ยืนในช่องว่างระหว่างวง, ในวงแรก หรือกระโดดข้ามกำแพง. ถ้าโดนจะกระเด็นออกหรือเข้าห่างจากวง.
    /// </summary>
    [CreateAssetMenu(fileName = "Pattern_HailRing", menuName = "Weather For Sale/Boss/Hail Ring")] // เพิ่มเมนูสร้าง asset
    public sealed class HailRingPattern : BossAttackPattern // ท่าวงลูกเห็บ
    {
        [Min(1), Tooltip("Rings per volley at difficulty 1.")] // คำอธิบายใน Inspector
        public int rings = 3; // จำนวนวงต่อชุด

        [Min(1f), Tooltip("Distance between two rings, metres.")] // คำอธิบายใน Inspector
        public float ringSpacing = 6.5f; // ระยะห่างระหว่างวง

        [Min(1f), Tooltip("Radius of the first ring, metres.")] // คำอธิบายใน Inspector
        public float firstRingRadius = 6f; // รัศมีวงแรก

        [Min(0.5f), Tooltip("Width of one ring, metres. The lane between two rings is the spacing minus this.")] // คำอธิบายใน Inspector
        public float ringWidth = 3f; // ความกว้างของวง

        [Min(0.3f), Tooltip("Height of the dropped ring, metres. A jump clears it.")] // คำอธิบายใน Inspector
        public float wallHeight = 1.2f; // ความสูงกำแพงลูกเห็บ

        [Range(0f, 120f), Tooltip("Width of a gap in the ring, degrees. 0 = a full, closed ring.")] // คำอธิบายใน Inspector
        public float gapDegrees = 0f; // ความกว้างช่องว่างในวง (องศา)

        [Min(0.1f), Tooltip("Seconds between the start of two rings.")] // คำอธิบายใน Inspector
        public float ringIntervalSeconds = 1.0f; // เวลาระหว่างการเริ่มแต่ละวง

        /// <inheritdoc />
        public override IEnumerator Run(IBossArena arena, float difficulty) // เล่นท่าวงลูกเห็บ
        {
            int count = Mathf.Min(Mathf.RoundToInt(rings + (difficulty - 1f)), 4); // จำนวนวงตามความยาก สูงสุด 4
            float warning = Telegraph(difficulty); // เวลาเตือน
            Coroutine last = null; // วงสุดท้ายที่เริ่มไป
            for (int i = 0; i < count; i++) // เริ่มทีละวง
            {
                float radius = firstRingRadius + ringSpacing * i; // รัศมีของวงนี้
                if (radius + ringWidth * 0.5f > arena.Radius + 1f) break; // วงใหญ่เกินสนาม หยุด
                last = arena.StartRoutine(Ring(arena, radius, Random.Range(0f, 360f), warning)); // เริ่มวงนี้คู่ขนาน
                yield return new WaitForSeconds(ringIntervalSeconds / Mathf.Sqrt(difficulty)); // รอก่อนวงถัดไป
            }
            if (last != null) yield return last; // รอวงสุดท้ายจบ
        }

        private IEnumerator Ring(IBossArena arena, float radius, float gapCentre, float warning) // ลำดับของวงหนึ่งวง
        {
            float inner = radius - ringWidth * 0.5f, outer = radius + ringWidth * 0.5f; // ขอบในและขอบนอก
            Vector3 floor = arena.Center + Vector3.up * arena.WarningHeight; // ความสูงวางรูปเตือน

            GameObject flat = arena.SpawnMesh(BossShapes.BuildRing(inner, outer, 0.04f, gapCentre, gapDegrees, 96), floor, new Color(0.25f, 0.7f, 1f, 0.6f)); // วงเตือนแบนบนพื้น
            for (float t = 0f; t < warning; t += Time.deltaTime) // ช่วงเตือน
            {
                float k = Mathf.Clamp01(t / warning); // ความคืบหน้าการเตือน
                SetAlpha(flat, 0.45f + 0.4f * Mathf.Abs(Mathf.Sin(t * (5f + 14f * k)))); // กะพริบเร็วขึ้นเรื่อยๆ
                yield return null; // รอเฟรมถัดไป
            }
            arena.Release(flat); // ลบวงเตือน

            arena.Flash(); // แฟลชตอนลูกเห็บตก
            WeatherForSale.Audio.GameAudio.PlayBossAttack("BossHail"); // เสียงลูกเห็บกระแทก
            GameObject wall = arena.SpawnMesh(BossShapes.BuildRing(inner, outer, wallHeight, gapCentre, gapDegrees, 96), arena.Center + Vector3.up * 0.1f, new Color(0.75f, 0.95f, 1f, 0.85f)); // กำแพงลูกเห็บ
            Vector3 rel = arena.Player.position - arena.Center; // ผู้เล่นเทียบกลางสนาม
            Vector3 flatRel = new Vector3(rel.x, 0f, rel.z); // ตำแหน่งแนวราบ
            float dist = flatRel.magnitude; // ระยะจากกลางสนาม
            bool inside = dist >= inner && dist <= outer; // อยู่ในแนววงหรือไม่
            if (inside && gapDegrees > 0f) // มีช่องว่าง ตรวจว่ายืนในช่อง
            {
                float angle = Mathf.Atan2(flatRel.x, flatRel.z) * Mathf.Rad2Deg; // มุมของผู้เล่น
                if (Mathf.Abs(Mathf.DeltaAngle(angle, gapCentre)) < gapDegrees * 0.5f) inside = false; // อยู่ในช่องว่าง ไม่โดน
            }
            if (inside && rel.y < wallHeight) // อยู่ในวงและไม่ได้กระโดดข้าม
            {
                Vector3 outward = dist > 0.01f ? flatRel.normalized : Vector3.forward; // ทิศชี้ออกจากกลาง
                arena.HitPlayer(dist >= radius ? outward : -outward, knockback); // ผลักไปฝั่งที่ใกล้กว่า
            }
            yield return new WaitForSeconds(0.3f); // กำแพงค้างไว้ครู่หนึ่ง
            arena.Release(wall); // ลบกำแพง
        }

        private static void SetAlpha(GameObject shape, float alpha) // ปรับความทึบวงเตือน
        {
            var r = shape != null ? shape.GetComponent<Renderer>() : null; // หยิบ renderer ถ้ามีรูป
            if (r == null) return; // ไม่มี renderer ข้าม
            var block = new MaterialPropertyBlock(); // บล็อกค่า material
            block.SetColor("_Color", new Color(0.25f, 0.7f, 1f, alpha)); // สีฟ้ากับความทึบใหม่
            r.SetPropertyBlock(block); // ส่งให้ renderer
        }
    }
}

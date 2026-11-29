using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// กำแพงลมกวาดข้ามสนาม. แถบบนพื้นบอกจุดเริ่มและทิศ; กระโดดข้ามเมื่อมาถึง (กำแพงเตี้ย).
    /// </summary>
    [CreateAssetMenu(fileName = "Pattern_WindSweep", menuName = "Weather For Sale/Boss/Wind Sweep")] // เพิ่มเมนูสร้าง asset
    public sealed class WindSweepPattern : BossAttackPattern // ท่ากำแพงลม
    {
        [Min(1), Tooltip("Sweeps in a row at difficulty 1.")] // คำอธิบายใน Inspector
        public int sweeps = 1; // จำนวนรอบกวาดต่อชุด

        [Min(1f), Tooltip("Seconds a sweep needs to cross the arena.")] // คำอธิบายใน Inspector
        public float crossSeconds = 3.4f; // เวลาข้ามสนามหนึ่งครั้ง

        [Min(0.2f), Tooltip("Thickness of the wall along its way, metres.")] // คำอธิบายใน Inspector
        public float thickness = 1.2f; // ความหนากำแพง

        [Min(0.3f), Tooltip("Height of the wall, metres. The player is safe with feet higher than this.")] // คำอธิบายใน Inspector
        public float height = 0.9f; // ความสูงกำแพง

        /// <inheritdoc />
        public override IEnumerator Run(IBossArena arena, float difficulty) // เล่นท่ากำแพงลม
        {
            int count = Mathf.RoundToInt(sweeps + (difficulty - 1f) * 0.8f); // จำนวนรอบตามความยาก
            float warning = Telegraph(difficulty); // เวลาเตือน
            float cross = Mathf.Max(1.6f, crossSeconds / Mathf.Sqrt(difficulty)); // เวลาข้ามตามความยาก
            for (int i = 0; i < count; i++) // กวาดทีละรอบ
                yield return Sweep(arena, Random.Range(0f, 360f), warning, cross); // กวาดจากทิศสุ่ม
        }

        private IEnumerator Sweep(IBossArena arena, float angleDegrees, float warning, float cross) // ลำดับกวาดหนึ่งรอบ
        {
            Quaternion rot = Quaternion.Euler(0f, angleDegrees, 0f); // การหมุนของกำแพง
            Vector3 dir = rot * Vector3.forward; // ทิศที่กำแพงเคลื่อน
            float reach = arena.Radius + thickness; // ระยะเริ่ม/จบจากกลางสนาม
            float width = arena.Radius * 2.4f; // ความยาวกำแพง
            Vector3 floor = arena.Center + Vector3.up * arena.WarningHeight; // ระดับวางแถบเตือน
            Color blue = new Color(0.55f, 0.9f, 1f, 0.8f); // สีฟ้าของลม

            GameObject start = arena.SpawnBox(floor - dir * reach, new Vector3(width, 0.05f, thickness), rot, blue); // แถบเตือนที่ขอบเริ่ม
            for (float t = 0f; t < warning; t += Time.deltaTime) // ช่วงเตือน
            {
                SetAlpha(start, 0.55f + 0.4f * Mathf.Abs(Mathf.Sin(t * 10f))); // แถบกะพริบ
                yield return null; // รอเฟรมถัดไป
            }
            arena.Release(start); // ลบแถบเตือน

            WeatherForSale.Audio.GameAudio.PlayBossAttack("BossWind"); // เสียงกำแพงลมพัด
            GameObject wall = arena.SpawnBox(floor - dir * reach + Vector3.up * (height * 0.5f), new Vector3(width, height, thickness), rot, blue); // กำแพงลม
            for (float t = 0f; t < cross; t += Time.deltaTime) // ช่วงกำแพงเคลื่อน
            {
                float along = Mathf.Lerp(-reach, reach, t / cross); // ตำแหน่งกำแพงตามทาง
                Vector3 pos = arena.Center + dir * along; // ตำแหน่งในโลก
                wall.transform.position = new Vector3(pos.x, arena.Center.y + height * 0.5f, pos.z); // ย้ายกำแพง

                Vector3 rel = arena.Player.position - arena.Center; // ผู้เล่นเทียบกลางสนาม
                float playerAlong = Vector3.Dot(new Vector3(rel.x, 0f, rel.z), dir); // ตำแหน่งผู้เล่นตามทาง
                bool inside = Mathf.Abs(playerAlong - along) < thickness * 0.5f + 0.3f; // ผู้เล่นอยู่ในกำแพง
                bool low = arena.Player.position.y < arena.Center.y + height; // ผู้เล่นไม่ได้กระโดดพ้น
                if (inside && low) arena.HitPlayer(dir, knockback); // โดนลมผลัก
                yield return null; // รอเฟรมถัดไป
            }
            arena.Release(wall); // ลบกำแพง
        }

        private static void SetAlpha(GameObject box, float alpha) // ปรับความทึบแถบเตือน
        {
            var r = box != null ? box.GetComponent<Renderer>() : null; // หยิบ renderer ถ้ามีรูป
            if (r == null) return; // ไม่มี renderer ข้าม
            var block = new MaterialPropertyBlock(); // บล็อกค่า material
            block.SetColor("_Color", new Color(0.55f, 0.9f, 1f, alpha)); // สีฟ้ากับความทึบใหม่
            r.SetPropertyBlock(block); // ส่งให้ renderer
        }
    }
}

using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// บอสกระโดดออกไปนอกขอบสนาม ลอยชาร์จพลังหลายวินาที แล้วลงพื้นและพุ่งตรงข้ามสนาม.
    /// แถบแดงบนพื้นบอกเลนตลอด: ช่วงแรกตามผู้เล่น ช่วงท้ายล็อกไว้ให้มีเวลาหลบ. ใครอยู่ในเลนตอนบอสผ่านจะโดนเหวี่ยงไปด้านข้าง.
    /// </summary>
    [CreateAssetMenu(fileName = "Pattern_ChargeDash", menuName = "Weather For Sale/Boss/Charge Dash")] // เพิ่มเมนูสร้าง asset
    public sealed class ChargeDashPattern : BossAttackPattern // ท่าพุ่งชาร์จ
    {
        [Min(1f), Tooltip("Seconds of charging (the warning strip is on screen) before the dive, at difficulty 1.")] // คำอธิบายใน Inspector
        public float chargeSeconds = 5f; // เวลาชาร์จก่อนพุ่ง

        [Min(0.3f), Tooltip("Last seconds of the charge in which the strip no longer follows the player.")] // คำอธิบายใน Inspector
        public float lockedSeconds = 1.6f; // ช่วงท้ายที่เลนล็อกไม่ตามผู้เล่น

        [Min(1f), Tooltip("Half the width of the lane, metres (about the boss's body).")] // คำอธิบายใน Inspector
        public float laneHalfWidth = 4f; // ครึ่งความกว้างเลน

        [Min(5f), Tooltip("Speed of the dive, metres per second.")] // คำอธิบายใน Inspector
        public float dashSpeed = 52f; // ความเร็วพุ่ง

        [Min(0f), Tooltip("How far outside the arena edge the boss lands, metres.")] // คำอธิบายใน Inspector
        public float startOutside = 4f; // ระยะนอกขอบสนามที่บอสลง

        [Min(0.1f), Tooltip("Seconds the boss takes to drop from the sky to the floor before it dashes.")] // คำอธิบายใน Inspector
        public float landSeconds = 0.8f; // เวลาที่บอสตกลงพื้น

        [Min(0f), Tooltip("Seconds the boss stays on the floor, shaking, after landing and before the dash.")] // คำอธิบายใน Inspector
        public float landedPauseSeconds = 0.4f; // เวลาสั่นค้างหลังลงพื้น

        [Min(0f), Tooltip("Seconds the boss needs to get back to the middle after the dive.")] // คำอธิบายใน Inspector
        public float recoverSeconds = 1.2f; // เวลากลับกลางสนามหลังพุ่ง

        /// <inheritdoc />
        public override IEnumerator Run(IBossArena arena, float difficulty) // เล่นท่าพุ่งชาร์จ
        {
            float charge = Mathf.Max(3f, chargeSeconds / Mathf.Sqrt(difficulty)); // เวลาชาร์จตามความยาก
            float locked = Mathf.Min(lockedSeconds, charge * 0.5f); // ช่วงล็อกไม่เกินครึ่งเวลาชาร์จ
            Transform boss = arena.Boss; // ตัวบอส
            arena.SetBossMoving(true); // บอกสนามว่าท่านี้ขยับบอสเอง
            float floorY = arena.Center.y; // ความสูงพื้น
            float edge = arena.Radius + startOutside; // ระยะจากกลางถึงจุดเริ่มพุ่ง
            float bossY = floorY + arena.BossRestHeight; // ความสูงบอสระหว่างท่า

            Vector3 dir = Flat(arena.Player.position - boss.position, Vector3.forward); // ทิศเริ่มของเลน (ไปหาผู้เล่น)
            float length = edge + arena.Radius + startOutside; // ความยาวเลนทั้งหมด
            Vector3 laneFloor = arena.Center + Vector3.up * arena.WarningHeight; // จุดวางแถบเตือนตั้งต้น
            Color red = new Color(1f, 0.1f, 0.08f, 0.45f); // สีแถบเลน
            GameObject lane = arena.SpawnBox(laneFloor, new Vector3(laneHalfWidth * 2f, 0.04f, length), Quaternion.LookRotation(dir), red); // แถบแดงของเลน
            GameObject rim = arena.SpawnBox(laneFloor + Vector3.up * 0.02f, new Vector3(laneHalfWidth * 2f + 0.6f, 0.03f, length + 0.6f), Quaternion.LookRotation(dir), new Color(1f, 0.1f, 0.08f, 0.35f)); // ขอบแถบเลน

            bool chargeSoundPlayed = false; // เล่นเสียงชาร์จแล้วหรือยัง
            for (float t = 0f; t < charge; t += Time.deltaTime) // ช่วงชาร์จ
            {
                bool lockedNow = t >= charge - locked; // เข้าช่วงล็อกแล้วหรือยัง
                if (lockedNow && !chargeSoundPlayed) { chargeSoundPlayed = true; WeatherForSale.Audio.GameAudio.PlayBossAttack("BossCharge"); } // เสียงชาร์จพลังลมก่อนพุ่ง
                if (!lockedNow) // ยังไม่ล็อก เลนหมุนตามผู้เล่น
                {
                    Vector3 want = Flat(arena.Player.position - (arena.Center - dir * edge), dir); // ทิศจากจุดเริ่มผ่านผู้เล่น
                    dir = Vector3.Slerp(dir, want, 1f - Mathf.Exp(-3f * Time.deltaTime)).normalized; // ค่อยๆ หมุนเลนเข้าหา
                }
                Vector3 startPoint = arena.Center - dir * edge; // จุดเริ่มพุ่งปัจจุบัน
                PlaceLane(lane, startPoint, dir, length, floorY + arena.WarningHeight); // วางแถบเลนใหม่
                PlaceLane(rim, startPoint, dir, length + 0.6f, floorY + arena.WarningHeight + 0.02f); // วางขอบเลนใหม่
                float k = Mathf.Clamp01(t / charge); // ความคืบหน้าของการชาร์จ
                float blink = lockedNow ? 0.6f + 0.35f * Mathf.Abs(Mathf.Sin(t * 16f)) : 0.40f + 0.15f * k; // ความทึบแถบ กะพริบตอนล็อก
                SetColor(lane, new Color(1f, lockedNow ? 0.08f : 0.2f, 0.08f, blink)); // เปลี่ยนสีแถบเลน

                Vector3 hover = new Vector3(startPoint.x, bossY, startPoint.z); // จุดที่บอสลอยรอ
                boss.position = Vector3.Lerp(boss.position, hover, 1f - Mathf.Exp(-2.2f * Time.deltaTime)) // บอสลอยไปจุดเริ่ม
                                + new Vector3(Mathf.Sin(t * 45f), Mathf.Cos(t * 38f), Mathf.Sin(t * 31f)) * (0.04f + 0.12f * k); // สั่นแรงขึ้นตามการชาร์จ
                yield return null; // รอเฟรมถัดไป
            }

            Vector3 origin = arena.Center - dir * edge; // จุดเริ่มพุ่งสุดท้าย
            Vector3 landFrom = boss.position; // ตำแหน่งก่อนตก
            Vector3 landTo = new Vector3(origin.x, bossY, origin.z); // ตำแหน่งที่ลงพื้น
            for (float t = 0f; t < landSeconds; t += Time.deltaTime) // ช่วงตกลงพื้น
            {
                float k = Mathf.Clamp01(t / landSeconds); // ความคืบหน้าการตก
                boss.position = Vector3.Lerp(landFrom, landTo, k * k); // ตกเร็วขึ้นเรื่อยๆ
                yield return null; // รอเฟรมถัดไป
            }
            boss.position = landTo; // วางบอสที่จุดลงพอดี
            arena.Flash(); // แฟลชตอนกระแทกพื้น
            for (float t = 0f; t < landedPauseSeconds; t += Time.deltaTime) // ช่วงสั่นค้างบนพื้น
            {
                boss.position = landTo + new Vector3(Mathf.Sin(t * 60f), 0f, Mathf.Cos(t * 53f)) * 0.15f; // สั่นเล็กน้อย
                yield return null; // รอเฟรมถัดไป
            }

            float duration = length / dashSpeed; // เวลาที่ใช้พุ่งทั้งเลน
            Vector3 right = Vector3.Cross(Vector3.up, dir); // ทิศขวาของเลน
            bool hit = false; // โดนผู้เล่นไปแล้วหรือยัง
            WeatherForSale.Audio.GameAudio.PlayBossAttack("BossDash"); // เสียงพุ่ง
            for (float t = 0f; t < duration; t += Time.deltaTime) // ช่วงพุ่ง
            {
                Vector3 pos = origin + dir * (length * Mathf.Clamp01(t / duration)); // ตำแหน่งตามระยะที่พุ่งไป
                boss.position = new Vector3(pos.x, bossY, pos.z); // ย้ายบอสไปตามเลน
                if (!hit) // ยังไม่โดน ตรวจการชน
                {
                    Vector3 rel = arena.Player.position - boss.position; // ผู้เล่นเทียบกับบอส
                    rel.y = 0f; // ดูแนวราบเท่านั้น
                    float along = Vector3.Dot(rel, dir); // ระยะตามแนวเลน
                    float across = Vector3.Dot(rel, right); // ระยะขวางเลน
                    if (Mathf.Abs(across) < laneHalfWidth && along > -laneHalfWidth && along < laneHalfWidth) // ผู้เล่นอยู่ในตัวบอส
                    {
                        hit = true; // จำว่าโดนแล้ว
                        Vector3 side = across >= 0f ? right : -right; // เหวี่ยงไปฝั่งที่ผู้เล่นอยู่
                        WeatherForSale.Audio.GameAudio.PlayBossAttack("BossDashImpact"); // เสียงกระแทกเมื่อพุ่งชนผู้เล่น
                        arena.HitPlayer(side + dir * 0.4f, knockback * 1.3f); // ผลักผู้เล่นแรงกว่าปกติ
                    }
                }
                yield return null; // รอเฟรมถัดไป
            }
            arena.Release(lane); // ลบแถบเลน
            arena.Release(rim); // ลบขอบเลน

            arena.SetBossMoving(false); // ปล่อยบอสลอยกลับกลาง
            yield return new WaitForSeconds(recoverSeconds); // รอบอสกลับที่
        }

        private static Vector3 Flat(Vector3 v, Vector3 fallback) // ทำเวกเตอร์เป็นทิศแนวราบ
        {
            v.y = 0f; // ตัดแกนตั้ง
            return v.sqrMagnitude > 0.01f ? v.normalized : new Vector3(fallback.x, 0f, fallback.z).normalized; // สั้นเกินใช้ทิศสำรอง
        }

        private static void PlaceLane(GameObject strip, Vector3 start, Vector3 dir, float length, float y) // วางแถบเลนตามทิศ
        {
            if (strip == null) return; // แถบถูกลบแล้ว ข้าม
            Vector3 centre = start + dir * (length * 0.5f); // กึ่งกลางของแถบ
            strip.transform.SetPositionAndRotation(new Vector3(centre.x, y, centre.z), Quaternion.LookRotation(dir)); // ตั้งตำแหน่งและหมุน
        }

        private static void SetColor(GameObject shape, Color c) // เปลี่ยนสีรูปผ่าน property block
        {
            var r = shape != null ? shape.GetComponent<Renderer>() : null; // หยิบ renderer ถ้ามีรูป
            if (r == null) return; // ไม่มี renderer ข้าม
            var block = new MaterialPropertyBlock(); // บล็อกค่า material
            block.SetColor("_Color", c); // ใส่สีใหม่
            r.SetPropertyBlock(block); // ส่งให้ renderer
        }
    }
}

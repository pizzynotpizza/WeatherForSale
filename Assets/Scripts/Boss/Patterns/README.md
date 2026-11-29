# รูปแบบการโจมตีของบอส (`Assets/Scripts/Boss/Patterns`)

> ท่าโจมตีแต่ละแบบเป็น ScriptableObject ปรับความเร็ว จำนวน และระยะเตือนได้

**ไฟล์ในโฟลเดอร์นี้:** 4 script · 449 บรรทัด

## สารบัญ

1. [ตารางสรุป script](#ตารางสรุป-script)
2. [รายละเอียดแต่ละ script](#รายละเอียดแต่ละ-script)
3. [โค้ดทั้งหมด](#โค้ดทั้งหมด)

## ตารางสรุป script

| Script | ใช้ทำอะไรในเกม | ทำงานยังไง (ฟังก์ชันหลัก) | ค่าที่ตั้งได้ใน Inspector | บรรทัด |
|---|---|---|---|---|
| [ChargeDashPattern.cs](#chargedashpatterncs) | บอสกระโดดออกไปนอกขอบสนาม ลอยชาร์จพลังหลายวินาที แล้วลงพื้นและพุ่งตรงข้ามสนาม. แถบแดงบนพื้นบอกเลนตลอด: ช่วงแรกตามผู้เล่น ช่วงท้ายล็อกไว้ให้มีเวลาหลบ. ใครอยู่ในเลนตอนบอสผ่านจะโดนเหวี่ยงไปด้านข้าง. | `Run` | `chargeSeconds`, `lockedSeconds`, `laneHalfWidth`, `dashSpeed`, `startOutside`, `landSeconds`, `landedPauseSeconds`, `recoverSeconds` | 145 |
| [HailRingPattern.cs](#hailringpatterncs) | ลูกเห็บตกเป็นวงรอบบอสทีละวง. วงสีฟ้าแบนบนพื้นเตือนก่อน แล้วตกลงมาเป็นกำแพงเตี้ย. ยืนในช่องว่างระหว่างวง, ในวงแรก หรือกระโดดข้ามกำแพง. ถ้าโดนจะกระเด็นออกหรือเข้าห่างจากวง. | `Run` | `rings`, `ringSpacing`, `firstRingRadius`, `ringWidth`, `wallHeight`, `gapDegrees`, `ringIntervalSeconds` | 94 |
| [LightningStrikePattern.cs](#lightningstrikepatterncs) | ฟ้าผ่าเป็นจุด: วงแดงขึ้นบนพื้นและค่อยๆ เต็ม แล้วสายฟ้าลงในวง. ออกจากวงก่อนเต็ม. สายฟ้าไล่ผู้เล่น (ส่วนใหญ่ลงที่หรือใกล้ผู้เล่น) และวงไม่ทับกันจึงมีที่หนีเสมอ. โดนแล้วกระเด็น ใกล้ขอบคือตก. | `Run` | `strikes`, `intervalSeconds`, `strikeRadius`, `onPlayerChance`, `scatterRadius`, `circleGap` | 132 |
| [WindSweepPattern.cs](#windsweeppatterncs) | กำแพงลมกวาดข้ามสนาม. แถบบนพื้นบอกจุดเริ่มและทิศ; กระโดดข้ามเมื่อมาถึง (กำแพงเตี้ย). | `Run` | `sweeps`, `crossSeconds`, `thickness`, `height` | 78 |

## รายละเอียดแต่ละ script

### ChargeDashPattern.cs

- **class `ChargeDashPattern`** — บอสกระโดดออกไปนอกขอบสนาม ลอยชาร์จพลังหลายวินาที แล้วลงพื้นและพุ่งตรงข้ามสนาม. แถบแดงบนพื้นบอกเลนตลอด: ช่วงแรกตามผู้เล่น ช่วงท้ายล็อกไว้ให้มีเวลาหลบ. ใครอยู่ในเลนตอนบอสผ่านจะโดนเหวี่ยงไปด้านข้าง.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `chargeSeconds` | `float` | `5f` | เวลาชาร์จก่อนพุ่ง |
| `lockedSeconds` | `float` | `1.6f` | ช่วงท้ายที่เลนล็อกไม่ตามผู้เล่น |
| `laneHalfWidth` | `float` | `4f` | ครึ่งความกว้างเลน |
| `dashSpeed` | `float` | `52f` | ความเร็วพุ่ง |
| `startOutside` | `float` | `4f` | ระยะนอกขอบสนามที่บอสลง |
| `landSeconds` | `float` | `0.8f` | เวลาที่บอสตกลงพื้น |
| `landedPauseSeconds` | `float` | `0.4f` | เวลาสั่นค้างหลังลงพื้น |
| `recoverSeconds` | `float` | `1.2f` | เวลากลับกลางสนามหลังพุ่ง |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Run` | public | เล่นท่าพุ่งชาร์จ |
| `Flat` | private | ทำเวกเตอร์เป็นทิศแนวราบ |
| `PlaceLane` | private | วางแถบเลนตามทิศ |
| `SetColor` | private | เปลี่ยนสีรูปผ่าน property block |

**เงื่อนไขที่ใช้ในการทำงาน**

- ยังไม่ล็อก เลนหมุนตามผู้เล่น
- ยังไม่โดน ตรวจการชน
- ผู้เล่นอยู่ในตัวบอส
- แถบถูกลบแล้ว ข้าม
- ไม่มี renderer ข้าม

### HailRingPattern.cs

- **class `HailRingPattern`** — ลูกเห็บตกเป็นวงรอบบอสทีละวง. วงสีฟ้าแบนบนพื้นเตือนก่อน แล้วตกลงมาเป็นกำแพงเตี้ย. ยืนในช่องว่างระหว่างวง, ในวงแรก หรือกระโดดข้ามกำแพง. ถ้าโดนจะกระเด็นออกหรือเข้าห่างจากวง.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `rings` | `int` | `3` | จำนวนวงต่อชุด |
| `ringSpacing` | `float` | `6.5f` | ระยะห่างระหว่างวง |
| `firstRingRadius` | `float` | `6f` | รัศมีวงแรก |
| `ringWidth` | `float` | `3f` | ความกว้างของวง |
| `wallHeight` | `float` | `1.2f` | ความสูงกำแพงลูกเห็บ |
| `gapDegrees` | `float` | `0f` | ความกว้างช่องว่างในวง (องศา) |
| `ringIntervalSeconds` | `float` | `1.0f` | เวลาระหว่างการเริ่มแต่ละวง |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Run` | public | เล่นท่าวงลูกเห็บ |
| `Ring` | private | ลำดับของวงหนึ่งวง |
| `SetAlpha` | private | ปรับความทึบวงเตือน |

**เงื่อนไขที่ใช้ในการทำงาน**

- วงใหญ่เกินสนาม หยุด
- รอวงสุดท้ายจบ
- มีช่องว่าง ตรวจว่ายืนในช่อง
- อยู่ในช่องว่าง ไม่โดน
- อยู่ในวงและไม่ได้กระโดดข้าม
- ไม่มี renderer ข้าม

### LightningStrikePattern.cs

- **class `LightningStrikePattern`** — ฟ้าผ่าเป็นจุด: วงแดงขึ้นบนพื้นและค่อยๆ เต็ม แล้วสายฟ้าลงในวง. ออกจากวงก่อนเต็ม. สายฟ้าไล่ผู้เล่น (ส่วนใหญ่ลงที่หรือใกล้ผู้เล่น) และวงไม่ทับกันจึงมีที่หนีเสมอ. โดนแล้วกระเด็น ใกล้ขอบคือตก.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `strikes` | `int` | `4` | จำนวนฟ้าผ่าต่อชุด |
| `intervalSeconds` | `float` | `0.6f` | เวลาระหว่างฟ้าผ่าแต่ละครั้ง |
| `strikeRadius` | `float` | `2.6f` | รัศมีวงที่โดน |
| `onPlayerChance` | `float` | `0.6f` | โอกาสผ่าตรงตัวผู้เล่น |
| `scatterRadius` | `float` | `7f` | ระยะกระจายรอบผู้เล่น |
| `circleGap` | `float` | `0.6f` | ช่องว่างกันวงทับกัน |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Run` | public | เล่นท่าฟ้าผ่า |
| `TryPickSpot` | private | หาจุดผ่าที่ไม่ทับวงอื่น |
| `IsFree` | private | ตรวจว่าจุดนี้ไม่ใกล้วงอื่น |
| `Strike` | private | ลำดับฟ้าผ่าหนึ่งครั้ง |
| `ClampToArena` | private | ดึงจุดกลับเข้าสนาม |
| `SetDiscRadius` | private | ปรับรัศมีแผ่นกลม |
| `SetAlpha` | private | ปรับความทึบวงแดง |

**เงื่อนไขที่ใช้ในการทำงาน**

- หาจุดว่างได้
- รอครั้งสุดท้ายจบ
- รอจนทุกวงผ่าเสร็จ
- ไม่ตรงตัว สุ่มจุดรอบๆ
- จุดว่าง ใช้ได้
- ใกล้เกิน ไม่ว่าง
- อยู่ในวง โดนผลัก
- เกินขอบ ดึงกลับ
- สเกล X/Z ตามรัศมี
- ไม่มี renderer ข้าม

### WindSweepPattern.cs

- **class `WindSweepPattern`** — กำแพงลมกวาดข้ามสนาม. แถบบนพื้นบอกจุดเริ่มและทิศ; กระโดดข้ามเมื่อมาถึง (กำแพงเตี้ย).

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `sweeps` | `int` | `1` | จำนวนรอบกวาดต่อชุด |
| `crossSeconds` | `float` | `3.4f` | เวลาข้ามสนามหนึ่งครั้ง |
| `thickness` | `float` | `1.2f` | ความหนากำแพง |
| `height` | `float` | `0.9f` | ความสูงกำแพง |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Run` | public | เล่นท่ากำแพงลม |
| `Sweep` | private | ลำดับกวาดหนึ่งรอบ |
| `SetAlpha` | private | ปรับความทึบแถบเตือน |

**เงื่อนไขที่ใช้ในการทำงาน**

- โดนลมผลัก
- ไม่มี renderer ข้าม

## โค้ดทั้งหมด

โค้ดเต็มของทุก script ในโฟลเดอร์นี้ ทุกบรรทัดมีคำอธิบายภาษาไทยท้ายบรรทัด (`// ...`)

<details>
<summary><b>ChargeDashPattern.cs</b> (145 บรรทัด)</summary>

```csharp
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

            for (float t = 0f; t < charge; t += Time.deltaTime) // ช่วงชาร์จ
            {
                bool lockedNow = t >= charge - locked; // เข้าช่วงล็อกแล้วหรือยัง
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
            WeatherForSale.Audio.GameAudio.PlayBossAttack("BossCharge"); // เสียงบอสกระแทกพื้น
            for (float t = 0f; t < landedPauseSeconds; t += Time.deltaTime) // ช่วงสั่นค้างบนพื้น
            {
                boss.position = landTo + new Vector3(Mathf.Sin(t * 60f), 0f, Mathf.Cos(t * 53f)) * 0.15f; // สั่นเล็กน้อย
                yield return null; // รอเฟรมถัดไป
            }

            float duration = length / dashSpeed; // เวลาที่ใช้พุ่งทั้งเลน
            Vector3 right = Vector3.Cross(Vector3.up, dir); // ทิศขวาของเลน
            bool hit = false; // โดนผู้เล่นไปแล้วหรือยัง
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
```

</details>

<details>
<summary><b>HailRingPattern.cs</b> (94 บรรทัด)</summary>

```csharp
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
```

</details>

<details>
<summary><b>LightningStrikePattern.cs</b> (132 บรรทัด)</summary>

```csharp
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
```

</details>

<details>
<summary><b>WindSweepPattern.cs</b> (78 บรรทัด)</summary>

```csharp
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
```

</details>


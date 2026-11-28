using System; // ใช้ Func, Math, Random
using System.Collections.Generic; // ใช้ List

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// คำใบ้ของลูกค้าคนปัจจุบันแบ่งเป็นระดับ (กว้าง แคบ ชัด) เลือกแผนที่ผิดครั้งแรกใช้ระดับ 1 ครั้งที่สองระดับ 2
    /// ครั้งที่สามขึ้นไประดับ 3 ในแต่ละระดับสุ่มแบบไม่ซ้ำจนกว่าจะใช้ครบ เป็น C# ล้วน (ส่งตัวสุ่มเข้ามาได้) จึงทดสอบได้โดยไม่ต้องมี scene
    /// (story-002 ข้อ 4)
    /// </summary>
    public sealed class HintSystem // ระบบเลือกคำใบ้
    {
        private readonly Func<int, int> nextIndex; // ฟังก์ชันสุ่มเลขช่วง [0, n)
        private string[][] tiers = Array.Empty<string[]>(); // คำใบ้ทุกระดับของลูกค้าคนนี้
        private List<int>[] pool = Array.Empty<List<int>>(); // ลำดับคำใบ้ที่ยังไม่ได้ใช้ในแต่ละระดับ

        /// <param name="randomIndex">คืนเลขสุ่มใน [0, n) ถ้าไม่ส่งมาจะใช้ <see cref="System.Random"/></param>
        public HintSystem(Func<int, int> randomIndex = null) // สร้างระบบคำใบ้
        {
            var rng = new Random(); // ตัวสุ่มเริ่มต้น
            nextIndex = randomIndex ?? (n => rng.Next(n)); // ใช้ตัวสุ่มที่ส่งมา หรือตัวเริ่มต้น
        }

        /// <summary>จำนวนครั้งที่เลือกผิดตั้งแต่ <see cref="Begin"/> ลบหนึ่ง (-1 ถ้ายังไม่ผิดเลย)</summary>
        public int Level { get; private set; } = -1; // ระดับคำใบ้ล่าสุด

        /// <summary>จำนวนระดับคำใบ้ของลูกค้าคนนี้</summary>
        public int LevelCount => tiers.Length; // นับระดับคำใบ้

        /// <summary>เริ่มใหม่สำหรับลูกค้าคนใหม่ด้วย <paramref name="hintTiers"/> (กว้างไปชัด)</summary>
        public void Begin(string[][] hintTiers) // รีเซ็ตสำหรับลูกค้าใหม่
        {
            tiers = hintTiers ?? Array.Empty<string[]>(); // เก็บคำใบ้ ถ้าไม่มีใช้อาเรย์ว่าง
            pool = new List<int>[tiers.Length]; // ล้างรายการคำใบ้ที่ใช้แล้ว
            Level = -1; // ยังไม่ได้เลือกผิด
        }

        /// <summary>บันทึกการเลือกผิดหนึ่งครั้งและคืนคำใบ้ที่จะแสดง หรือ null ถ้าลูกค้าไม่มีคำใบ้</summary>
        public string RegisterWrongChoice() // เลือกผิดแล้วขอคำใบ้
        {
            if (tiers.Length == 0) return null; // ไม่มีคำใบ้เลย
            Level++; // เลือกผิดเพิ่มอีกครั้ง
            int tier = Math.Min(Level, tiers.Length - 1); // ระดับที่ใช้ ไม่เกินระดับสุดท้าย
            string[] hints = tiers[tier]; // คำใบ้ของระดับนั้น
            if (hints == null || hints.Length == 0) return null; // ระดับนี้ว่าง

            if (pool[tier] == null || pool[tier].Count == 0) // ใช้ครบแล้วหรือยังไม่เคยเริ่ม
            {
                pool[tier] = new List<int>(hints.Length); // สร้างรายการใหม่
                for (int i = 0; i < hints.Length; i++) pool[tier].Add(i); // ใส่ทุกคำใบ้กลับเข้าไป
            }
            int pick = nextIndex(pool[tier].Count); // สุ่มตำแหน่งในรายการ
            int hintIndex = pool[tier][pick]; // คำใบ้ที่สุ่มได้
            pool[tier].RemoveAt(pick); // เอาออกเพื่อไม่ให้ซ้ำ
            return hints[hintIndex]; // คืนข้อความคำใบ้
        }
    }
}

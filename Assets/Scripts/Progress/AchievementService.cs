using System; // ใช้ [Serializable]
using System.Collections.Generic; // ใช้ List
using UnityEngine; // ใช้ [Min]
using WeatherForSale.Shop; // ใช้ AchievementId

namespace WeatherForSale.Progress // กลุ่มโค้ดระบบเซฟความคืบหน้า
{
    /// <summary>เกณฑ์ของ achievement แบบนับจำนวน (ตั้งค่าใน asset ProgressService)</summary>
    [Serializable] // ให้ Unity เซฟค่านี้ใน asset ได้
    public sealed class AchievementRules // ชุดเกณฑ์ปลดล็อก achievement
    {
        /// <summary>จำนวนครั้งที่ต้องตายเพื่อได้ <see cref="AchievementId.Die10Times"/></summary>
        [Min(1)] public int deathsNeeded = 10; // ต้องตายกี่ครั้งถึงปลดล็อก

        /// <summary>จำนวนดาวรวมที่ต้องได้เพื่อ <see cref="AchievementId.Earn12Stars"/></summary>
        [Min(1)] public int starsNeeded = 12; // ต้องเก็บดาวรวมกี่ดวงถึงปลดล็อก
    }

    /// <summary>
    /// ตรรกะ achievement ล้วนๆ บน <see cref="ProgressData"/>: เงื่อนไขไหนครบ และอันไหนเพิ่งปลดล็อก
    /// achievement ไม่มีวันปลดล็อกซ้ำ (story-005 ข้อ 5 และ 6)
    /// </summary>
    public sealed class AchievementService // ตัวตรวจและปลดล็อก achievement
    {
        /// <summary>achievement ทั้งหมด เรียงตามลำดับในสมุด</summary>
        public static readonly AchievementId[] All = // รายการ achievement ตามลำดับในสมุด
        {
            AchievementId.Die10Times, // ตาย 10 ครั้ง
            AchievementId.Earn12Stars, // เก็บดาวครบ 12 ดวง
            AchievementId.NormalEnding, // ดูฉากจบปกติ
            AchievementId.TrueEnding, // ดูฉากจบจริง
        };

        private readonly AchievementRules rules; // เกณฑ์ที่ใช้ตรวจ

        /// <summary>สร้างตัวตรวจด้วย <paramref name="rules"/> (ใช้ค่าเริ่มต้นถ้าเป็น null)</summary>
        public AchievementService(AchievementRules rules) => this.rules = rules ?? new AchievementRules(); // เก็บเกณฑ์ ถ้าไม่มีใช้ค่าเริ่มต้น

        /// <summary>true เมื่อ <paramref name="data"/> บันทึกว่า <paramref name="id"/> ปลดล็อกแล้ว</summary>
        public static bool IsUnlocked(ProgressData data, AchievementId id) => // เช็กว่าปลดล็อกแล้วหรือยัง
            data?.achievements?.Contains(id.ToString()) == true; // มีชื่อ achievement นี้อยู่ในเซฟไหม

        /// <summary>true เมื่อเงื่อนไขของ <paramref name="id"/> เป็นจริงสำหรับ <paramref name="data"/></summary>
        public bool IsConditionMet(ProgressData data, AchievementId id) // เช็กว่าเงื่อนไขครบหรือยัง
        {
            if (data == null) return false; // ไม่มีข้อมูลถือว่าไม่ครบ
            switch (id) // แยกตามชนิด achievement
            {
                case AchievementId.Die10Times: return data.totalDeaths >= rules.deathsNeeded; // ตายครบจำนวนหรือยัง
                case AchievementId.Earn12Stars: return data.TotalStars >= rules.starsNeeded; // ดาวรวมครบหรือยัง
                case AchievementId.NormalEnding: return data.normalEndingSeen; // เคยดูฉากจบปกติไหม
                case AchievementId.TrueEnding: return data.trueEndingSeen; // เคยดูฉากจบจริงไหม
                default: return false; // ชนิดอื่นถือว่าไม่ครบ
            }
        }

        /// <summary>
        /// ปลดล็อกใน <paramref name="data"/> ทุก achievement ที่เงื่อนไขครบและยังไม่ปลดล็อก
        /// คืนเฉพาะอันที่เพิ่งปลดล็อก (ว่างถ้าไม่มี)
        /// </summary>
        public List<AchievementId> Evaluate(ProgressData data) // ตรวจและปลดล็อกอันใหม่
        {
            var newlyUnlocked = new List<AchievementId>(); // รายการที่เพิ่งปลดล็อก
            if (data == null) return newlyUnlocked; // ไม่มีข้อมูลก็คืนรายการว่าง
            data.FillMissing(); // เติมลิสต์ที่หายไปให้ครบก่อน
            foreach (AchievementId id in All) // ไล่ทุก achievement
            {
                if (IsUnlocked(data, id) || !IsConditionMet(data, id)) continue; // ข้ามถ้าได้แล้วหรือยังไม่ครบ
                data.achievements.Add(id.ToString()); // บันทึกว่าปลดล็อกแล้ว
                newlyUnlocked.Add(id); // ใส่ในรายการที่เพิ่งได้
            }
            return newlyUnlocked; // ส่งรายการที่เพิ่งปลดล็อกกลับไป
        }
    }
}

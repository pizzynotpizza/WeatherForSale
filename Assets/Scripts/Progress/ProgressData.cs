using System; // ใช้ [Serializable]
using System.Collections.Generic; // ใช้ List

namespace WeatherForSale.Progress // กลุ่มโค้ดระบบเซฟความคืบหน้า
{
    /// <summary>ดาวที่ดีที่สุดของหนึ่งแมพ</summary>
    [Serializable] // ให้ JsonUtility เซฟได้
    public sealed class MapStars // ดาวของแมพหนึ่ง
    {
        /// <summary>รหัสแมพ (MapEntry.id) เช่น "rainforest"</summary>
        public string mapId = ""; // รหัสแมพ

        /// <summary>ดาวที่ดีที่สุดของแมพ 0-3</summary>
        public int stars; // จำนวนดาว
    }

    /// <summary>
    /// ทุกอย่างที่เกมจำไว้ระหว่างการเล่น เซฟเป็น JSON ก้อนเดียว (JsonUtility)
    /// ลิสต์เก็บรหัสเป็นข้อความ ไม่ใช่เลข enum เพื่อให้เรียง enum ใหม่แล้วเซฟไม่เพี้ยน (story-005 ข้อ 1)
    /// </summary>
    [Serializable] // ให้ JsonUtility เซฟได้
    public sealed class ProgressData // ข้อมูลเซฟทั้งหมด
    {
        /// <summary>เวอร์ชันรูปแบบเซฟที่บิลด์นี้เขียน</summary>
        public const int CurrentVersion = 1; // เวอร์ชันเซฟปัจจุบัน

        /// <summary>เวอร์ชันรูปแบบเซฟของข้อมูลนี้</summary>
        public int version = CurrentVersion; // เวอร์ชันของเซฟนี้

        /// <summary>รหัสแมพที่เก็บ Shard สีม่วงแล้ว</summary>
        public List<string> shardMaps = new List<string>(); // แมพที่เก็บ Shard แล้ว

        /// <summary>ดาวที่ดีที่สุดของแต่ละแมพ</summary>
        public List<MapStars> bestStars = new List<MapStars>(); // ดาวดีที่สุดรายแมพ

        /// <summary>true เมื่อเคยดูฉากจบปกติ</summary>
        public bool normalEndingSeen; // เคยดูฉากจบปกติ

        /// <summary>true เมื่อเคยดูฉากจบจริง</summary>
        public bool trueEndingSeen; // เคยดูฉากจบจริง

        /// <summary>achievement ที่ปลดล็อกแล้ว เก็บตามชื่อ <see cref="WeatherForSale.Shop.AchievementId"/></summary>
        public List<string> achievements = new List<string>(); // achievement ที่ได้แล้ว

        /// <summary>จำนวนตาย/ตกรวมทุกรอบที่เคยเล่น</summary>
        public int totalDeaths; // ตายรวมทั้งหมด

        /// <summary>รหัสแมพที่เคยผ่านอย่างน้อยหนึ่งครั้ง</summary>
        public List<string> unlockedMaps = new List<string>(); // แมพที่เคยผ่าน

        /// <summary>ธงบอสลับ (story 006/007 เป็นคนตั้งและอ่าน)</summary>
        public bool secretBossUnlocked; // ปลดล็อกบอสลับแล้วไหม

        /// <summary>ดาวลับที่ดีที่สุด (0-3) จากการผนึก Tempest ตามเวลา</summary>
        public int secretStars; // ดาวลับที่ดีที่สุด

        /// <summary>ผลรวมดาวที่ดีที่สุดของทุกแมพ</summary>
        public int TotalStars // ดาวรวมทุกแมพ
        {
            get // คำนวณตอนอ่าน
            {
                int total = 0; // ตัวนับผลรวม
                foreach (MapStars entry in bestStars) // ไล่ทุกแมพ
                    if (entry != null) total += entry.stars; // บวกดาวของแมพนั้น
                return total; // คืนผลรวม
            }
        }

        /// <summary>ดาวที่ดีที่สุดของ <paramref name="mapId"/> เป็น 0 ถ้ายังไม่เคยผ่าน</summary>
        public int BestStars(string mapId) => FindStars(mapId)?.stars ?? 0; // หาดาวของแมพ ไม่เจอให้ 0

        /// <summary>ข้อมูลดาวของ <paramref name="mapId"/> หรือ null</summary>
        public MapStars FindStars(string mapId) // หาข้อมูลดาวของแมพ
        {
            foreach (MapStars entry in bestStars) // ไล่ทุกแมพ
                if (entry != null && entry.mapId == mapId) return entry; // เจอแมพที่ตรงกัน
            return null; // ไม่เจอ
        }

        /// <summary>เปลี่ยนลิสต์ที่เป็น null (หายจาก JSON เก่าหรือแก้มือ) ให้เป็นลิสต์ว่าง</summary>
        public void FillMissing() // ซ่อมข้อมูลที่ขาดหาย
        {
            shardMaps ??= new List<string>(); // ลิสต์ Shard หายก็สร้างใหม่
            bestStars ??= new List<MapStars>(); // ลิสต์ดาวหายก็สร้างใหม่
            achievements ??= new List<string>(); // ลิสต์ achievement หายก็สร้างใหม่
            unlockedMaps ??= new List<string>(); // ลิสต์แมพที่ผ่านหายก็สร้างใหม่
            if (totalDeaths < 0) totalDeaths = 0; // จำนวนตายติดลบให้เป็น 0
        }
    }
}

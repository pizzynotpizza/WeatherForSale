using System.Collections.Generic; // ใช้ List
using NUnit.Framework; // ใช้ระบบเทสต์ NUnit
using UnityEngine; // ใช้ ScriptableObject และ Object
using WeatherForSale.Progress; // โค้ดที่จะเทสต์
using WeatherForSale.Shop; // ใช้ AchievementId

namespace WeatherForSale.Tests.Progress // กลุ่มเทสต์ระบบเซฟ
{
    /// <summary>Story 005: เงื่อนไข achievement, ไม่ปลดล็อกซ้ำ, เซฟแล้วโหลดกลับ, ข้อมูลเสีย</summary>
    public sealed class AchievementServiceTests // ชุดเทสต์ achievement
    {
        private sealed class MemoryStore : IProgressStore // ที่เก็บเซฟปลอมในหน่วยความจำ
        {
            public string Json; // JSON ที่เก็บไว้
            public int Saves; // นับจำนวนครั้งที่เซฟ
            public string Load() => Json; // คืน JSON ที่เก็บไว้
            public void Save(string json) { Json = json; Saves++; } // เก็บ JSON และนับครั้ง
        }

        private static AchievementRules Rules() => new AchievementRules { deathsNeeded = 10, starsNeeded = 12 }; // เกณฑ์มาตรฐานของเทสต์

        private ProgressService service; // ตัวจัดการเซฟที่เทสต์
        private MemoryStore store; // ที่เก็บปลอม
        private List<AchievementId> unlocked; // achievement ที่อีเวนต์แจ้งมา

        [SetUp] // เตรียมก่อนทุกเทสต์
        public void SetUp() // เตรียมของใหม่ทุกเทสต์
        {
            service = ScriptableObject.CreateInstance<ProgressService>(); // สร้าง ProgressService ใหม่
            store = new MemoryStore(); // สร้างที่เก็บปลอม
            service.UseStore(store); // ให้ใช้ที่เก็บปลอม
            unlocked = new List<AchievementId>(); // รายการที่ปลดล็อก
            service.AchievementUnlocked += unlocked.Add; // จดทุกครั้งที่ปลดล็อก
        }

        [TearDown] // เก็บกวาดหลังทุกเทสต์
        public void TearDown() => Object.DestroyImmediate(service); // ทำลาย ProgressService

        [Test] // เทสต์: ตาย 9 ครั้งยังไม่ได้
        public void Evaluate_NineDeaths_DoesNotUnlockDie10() // ตาย 9 ครั้ง ไม่ปลดล็อก
        {
            var data = new ProgressData { totalDeaths = 9 }; // ข้อมูลตาย 9 ครั้ง
            Assert.IsEmpty(new AchievementService(Rules()).Evaluate(data)); // ต้องไม่ได้อะไรเลย
        }

        [Test] // เทสต์: ตาย 10 ครั้งได้
        public void Evaluate_TenDeaths_UnlocksDie10() // ตาย 10 ครั้ง ปลดล็อก
        {
            var data = new ProgressData { totalDeaths = 10 }; // ข้อมูลตาย 10 ครั้ง
            CollectionAssert.AreEqual(new[] { AchievementId.Die10Times }, new AchievementService(Rules()).Evaluate(data)); // ต้องได้ Die10Times
        }

        [Test] // เทสต์: ดาวครบ 12 ได้
        public void Evaluate_TwelveStars_UnlocksEarn12Stars() // ดาว 12 ดวง ปลดล็อก
        {
            var data = new ProgressData(); // ข้อมูลว่าง
            foreach (string map in new[] { "a", "b", "c", "d" }) data.bestStars.Add(new MapStars { mapId = map, stars = 3 }); // สี่แมพ แมพละ 3 ดาว
            CollectionAssert.AreEqual(new[] { AchievementId.Earn12Stars }, new AchievementService(Rules()).Evaluate(data)); // ต้องได้ Earn12Stars
        }

        [Test] // เทสต์: ดูฉากจบทั้งสอง
        public void Evaluate_EndingsSeen_UnlockBothEndingAchievements() // ดูทั้งสองฉากจบ ได้ทั้งสอง
        {
            var data = new ProgressData { normalEndingSeen = true, trueEndingSeen = true }; // ดูครบทั้งสองฉากจบ
            CollectionAssert.AreEqual(new[] { AchievementId.NormalEnding, AchievementId.TrueEnding }, // ต้องได้ทั้งสองตามลำดับ
                new AchievementService(Rules()).Evaluate(data)); // ผลการตรวจ
        }

        [Test] // เทสต์: ไม่ปลดล็อกซ้ำ
        public void Evaluate_SecondTime_DoesNotUnlockAgain() // ตรวจรอบสองไม่ได้ซ้ำ
        {
            var data = new ProgressData { totalDeaths = 12 }; // ตาย 12 ครั้ง
            var achievements = new AchievementService(Rules()); // ตัวตรวจ
            achievements.Evaluate(data); // ตรวจรอบแรก
            Assert.IsEmpty(achievements.Evaluate(data)); // รอบสองต้องว่าง
            Assert.AreEqual(1, data.achievements.Count); // มีบันทึกแค่อันเดียว
        }

        [Test] // เทสต์: อีเวนต์ปลดล็อกครั้งเดียว
        public void RecordDeaths_ReachingThreshold_RaisesUnlockOnce() // ถึงเกณฑ์แล้วแจ้งครั้งเดียว
        {
            service.RecordDeaths(9); // ตาย 9 ครั้ง
            Assert.IsEmpty(unlocked); // ยังไม่ได้
            service.RecordDeaths(1); // ตายเพิ่มจนครบ 10
            service.RecordDeaths(5); // ตายเพิ่มอีก
            CollectionAssert.AreEqual(new[] { AchievementId.Die10Times }, unlocked); // แจ้งแค่ครั้งเดียว
            Assert.IsTrue(service.IsUnlocked(AchievementId.Die10Times)); // บันทึกว่าได้แล้ว
        }

        [Test] // เทสต์: เก็บดาวที่ดีที่สุด
        public void RecordMapCleared_KeepsBestStars() // ผ่านแมพซ้ำ เก็บดาวสูงสุด
        {
            service.RecordMapCleared("valley", 3); // ผ่านได้ 3 ดาว
            service.RecordMapCleared("valley", 1); // ผ่านอีกได้ 1 ดาว
            Assert.AreEqual(3, service.Data.BestStars("valley")); // ต้องยังเป็น 3
            CollectionAssert.Contains(service.Data.unlockedMaps, "valley"); // แมพอยู่ในรายการที่ผ่าน
        }

        [Test] // เทสต์: ฉากจบจริงได้แค่อันเดียว
        public void RecordEnding_True_UnlocksTrueEndingOnly() // ดูฉากจบจริง ได้แค่ TrueEnding
        {
            service.RecordEnding(EndingKind.True); // บันทึกฉากจบจริง
            CollectionAssert.AreEqual(new[] { AchievementId.TrueEnding }, unlocked); // ได้แค่ TrueEnding
        }

        [Test] // เทสต์: เซฟแล้วโหลดกลับ
        public void Save_ThenReloadFromSameStore_KeepsProgress() // เซฟแล้วโหลดใหม่ข้อมูลยังอยู่
        {
            service.RecordDeaths(10); // ตาย 10 ครั้ง
            service.RecordShard("glacier"); // เก็บ Shard ของ glacier
            service.RecordMapCleared("desert", 2); // ผ่าน desert ได้ 2 ดาว
            service.SetSecretBossUnlocked(true); // ปลดล็อกบอสลับ

            var reloaded = ScriptableObject.CreateInstance<ProgressService>(); // ตัวใหม่สำหรับโหลด
            reloaded.UseStore(new MemoryStore { Json = store.Json }); // ใช้ JSON เดียวกัน
            ProgressData data = reloaded.Data; // โหลดข้อมูล
            Assert.AreEqual(10, data.totalDeaths); // จำนวนตายถูก
            CollectionAssert.Contains(data.shardMaps, "glacier"); // Shard ยังอยู่
            Assert.AreEqual(2, data.BestStars("desert")); // ดาวยังถูก
            Assert.IsTrue(data.secretBossUnlocked); // ธงบอสลับยังอยู่
            Assert.IsTrue(reloaded.IsUnlocked(AchievementId.Die10Times)); // achievement ยังอยู่
            Assert.AreEqual(ProgressData.CurrentVersion, data.version); // เวอร์ชันเป็นปัจจุบัน
            Object.DestroyImmediate(reloaded); // ทำลายตัวที่โหลด
        }

        [TestCase(null)] // กรณีไม่มีข้อมูล
        [TestCase("")] // กรณีข้อความว่าง
        [TestCase("{not json")] // กรณี JSON เสีย
        [TestCase("{\"totalDeaths\":3}")] // กรณี JSON ไม่ครบ
        public void Parse_EmptyOrDamaged_GivesUsableDefaults(string json) // ข้อมูลเสียต้องได้ค่าที่ใช้ได้
        {
            ProgressData data = ProgressService.Parse(json); // แปลงข้อมูล
            Assert.IsNotNull(data.shardMaps); // ลิสต์ Shard ต้องไม่ null
            Assert.IsNotNull(data.bestStars); // ลิสต์ดาวต้องไม่ null
            Assert.IsNotNull(data.achievements); // ลิสต์ achievement ต้องไม่ null
            Assert.IsNotNull(data.unlockedMaps); // ลิสต์แมพต้องไม่ null
        }

        [Test] // เทสต์: ที่เก็บเสียเริ่มใหม่
        public void Load_DamagedStore_StartsFresh() // เซฟขยะต้องเริ่มใหม่
        {
            service.UseStore(new MemoryStore { Json = "garbage" }); // ใส่ข้อมูลขยะ
            Assert.AreEqual(0, service.Data.totalDeaths); // จำนวนตายเป็น 0
            Assert.IsFalse(service.IsUnlocked(AchievementId.TrueEnding)); // ยังไม่ได้ achievement
        }
    }
}

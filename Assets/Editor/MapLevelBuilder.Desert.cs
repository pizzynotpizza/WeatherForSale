#if UNITY_EDITOR
using System.Collections.Generic; // ใช้ List
using UnityEditor; // ใช้ AssetDatabase
using UnityEngine; // API หลักของ Unity
using UnityEngine.Rendering; // ใช้ ShadowCastingMode, IndexFormat
using WeatherForSale.Obby; // คอมโพเนนต์อุปสรรคของ obby

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor ของเกม
{
    /// <summary>
    /// Layout ทะเลทราย (story 004): ด่าน 1 "Cacti and stone pillars" (กระบองเพชรกับเสาไฟ) และด่าน 2
    /// "Quicksand pits" (บ่อทรายดูด). เส้นทางวิ่งไปทาง +Z จากแท่นเริ่มที่จุดกำเนิด เหนือทรายดูดสีทอง (พื้นตาย);
    /// แท่นเป็นเนิน KayKit ชุดสี 5 (ยอดทรายทอง).
    /// ด่าน 1: หุบผาลูกหญ้ากลิ้ง, แผ่นจม, ทางแคบคดเคี้ยวผ่านกระบองเพชรในพายุทราย, geyser ทราย, ประตูหมุน, สะพานหินถล่ม.
    /// ด่าน 2: แผ่นจม, แพทราย, แผ่นยาวกับลูกหญ้ากลิ้ง, ขอบแคบในพายุทราย, ทางคดเคี้ยวกระบองเพชร.
    /// ระยะที่ใช้วาง (moveSpeed 6, jumpSpeed 9, gravity 25): กระโดดราบได้ราว 4 ม., สูงสุด 1.6 ม.
    /// ช่องว่างทางหลัก 0.9 - 2.75 ม. สูงขึ้น 0 - 0.4 ม.; ทางลับไป Shard ใช้ช่อง 3.35 - 3.46 ม.
    /// </summary>
    internal static partial class MapLevelBuilder // ส่วนทะเลทรายของคลาส partial
    {
        /// <summary>ผิวทรายดูด (ด้านบนของพื้นตาย).</summary>
        private const float SandTopY = -2f; // ความสูงผิวทรายดูด

        // ---- ค่าปรับความยาก (story 004). พิกัดอยู่ในตัวสร้างด่าน; เวลาเฉพาะชิ้นเขียนไว้ตรงที่เรียก.

        /// <summary>ความเร็วลอยกลับของแผ่นจมหลังผู้เล่นลงจากแผ่น (ม./วิ).</summary>
        private const float DesertSinkRiseSpeed = 1.0f; // ความเร็วลอยกลับ
        /// <summary>ด่าน 2 แผ่นจมช่วงแรกและแผ่นสุดท้าย: แผ่นสูง 2 ม. จมมิดใน ~1.7 วิ.</summary>
        private const float DesertSinkChainSpeed = 1.2f; // ความเร็วจมแบบเร็ว
        /// <summary>แผ่นยาวที่มีลูกหญ้ากลิ้ง: จมช้า ~6.5 วิ.</summary>
        private const float DesertSinkLongSpeed = 0.55f; // ความเร็วจมแบบช้า
        /// <summary>แผ่นจมในทางลับ (ด่าน 2) เร็วกว่าทางหลัก.</summary>
        private const float DesertSinkSecretSpeed = 1.4f; // ความเร็วจมทางลับ

        /// <summary>วินาทีที่หินถล่มใช้ร่วงลงใต้ทราย.</summary>
        private const float DesertCrumbleFallSeconds = 0.5f; // เวลาร่วง
        /// <summary>วินาทีที่หายไปก่อนลอยกลับ.</summary>
        private const float DesertCrumbleGoneSeconds = 2.5f; // เวลาหายไป
        /// <summary>วินาทีที่ใช้ลอยกลับขึ้นมา.</summary>
        private const float DesertCrumbleReturnSeconds = 1.0f; // เวลาลอยกลับ
        /// <summary>ความแรงสั่นสูงสุดตอนเตือนก่อนถล่ม (เมตร).</summary>
        private const float DesertCrumbleShakeAmplitude = 0.07f; // ระยะสั่น

        /// <summary>หุบผาด่าน 1: ครึ่งความกว้างทางเดิน (กว้าง 2.4 ม.).</summary>
        private const float DesertCanyonPathHalfWidth = 1.2f; // ครึ่งความกว้างทาง
        /// <summary>หุบผาด่าน 1: ขอบในของเนินทราย (มีคูทรายดูด 2 ม. ทั้งสองข้าง), |x| เมตร.</summary>
        private const float DesertCanyonBankInnerX = 3.2f; // ขอบในของเนิน
        /// <summary>หุบผาด่าน 1: ขอบนอกของเนินทราย, |x| เมตร.</summary>
        private const float DesertCanyonBankOuterX = 13.0f; // ขอบนอกของเนิน
        /// <summary>หุบผาด่าน 1: ยอดเนิน สูงกว่าทาง 2.4 ม. (เกินระยะกระโดด 1.6 ม.) จึงอ้อมไม่ได้.</summary>
        private const float DesertCanyonBankTopY = 2.4f; // ความสูงยอดเนิน
        /// <summary>ลูกหญ้ากลิ้งโผล่และหายที่ระยะ |x| นี้ ต่ำกว่ายอดเนิน (ซ่อนหลังเนิน).</summary>
        private const float DesertCanyonHideX = 14.6f; // ระยะซ่อนลูกหญ้า
        /// <summary>ศูนย์กลางลูกที่ซ่อนอยู่ต่ำกว่ายอดเนินเท่านี้ (เมตร).</summary>
        private const float DesertCanyonHideDepth = 1.4f; // ความลึกตอนซ่อน
        /// <summary>ความสูงเด้งเพิ่มของลูกหญ้าจากทางขึ้นเนินฝั่งตรงข้าม (เมตร).</summary>
        private const float DesertCanyonHopHeight = 0.8f; // ความสูงเด้ง
        /// <summary>เวลาพักระหว่างรอบของลูกหญ้าในหุบ (วินาที).</summary>
        private const float DesertCanyonRollDelay = 0.3f; // เวลาพักต่อรอบ

        /// <summary>ทางแคบกระบองเพชร: ส่วนต่อทางซ้อนกันเท่านี้ (เมตร).</summary>
        private const float DesertWeaveOverlap = 0.4f; // ระยะซ้อนของทาง
        /// <summary>ทางแคบ: กระบองเพชรห่างจากเส้นกลางทางเท่านี้ (เมตร) บังคับให้ต้องเบี่ยงหลบอย่างน้อย 0.54 ม.</summary>
        private const float DesertWeaveCactusOffset = 0.3f; // ระยะเยื้องของกระบองเพชร
        /// <summary>ทางแคบ: ขนาดกระบองเพชร (แบบเตี้ย สูง 1.5 ม.).</summary>
        private const float DesertWeaveCactusScale = 0.85f; // ขนาดกระบองเพชร
        /// <summary>ทางแคบ: ระยะห่างกระบองเพชรตามแนวทาง (เมตร).</summary>
        private const float DesertWeaveCactusSpacing = 2.2f; // ระยะห่างกระบองเพชร
        /// <summary>ส่วนทางสลับความสูงเท่านี้ ไม่ให้ยอดเนินที่ซ้อนกันกระพริบ.</summary>
        private const float DesertWeaveTopStagger = 0.02f; // ความต่างความสูงกันกระพริบ

        /// <summary>พายุทรายด่าน 1 เหนือทางคดเคี้ยว: ดันเบา ๆ ไป +X (ม./วิ; วิ่งได้ 6).</summary>
        private const float DesertSandstorm1Wind = 1.4f; // แรงลมด่าน 1
        private const float DesertSandstorm1OnSeconds = 1.2f; // เวลาลมพัดด่าน 1
        private const float DesertSandstorm1OffSeconds = 2.0f; // เวลาลมสงบด่าน 1
        /// <summary>พายุทรายด่าน 2 เหนือขอบแคบแรก: ดันไป -X (ม./วิ).</summary>
        private const float DesertSandstorm2Wind = 2.6f; // แรงลมด่าน 2
        private const float DesertSandstorm2OnSeconds = 1.2f; // เวลาลมพัดด่าน 2
        private const float DesertSandstorm2OffSeconds = 1.6f; // เวลาลมสงบด่าน 2
        /// <summary>จำนวนเส้นทรายปลิวในโซนพายุ.</summary>
        private const int DesertSandstormStreakCount = 16; // จำนวนเส้นทราย

        /// <summary>รอบของ geyser ทราย (สงบ + เตือน + พุ่ง) วินาที.</summary>
        private const float DesertGeyserPeriod = 3.0f; // รอบ geyser
        /// <summary>เวลาสั่นเตือนก่อนพุ่ง (วินาที).</summary>
        private const float DesertGeyserWarning = 0.9f; // เวลาเตือน
        /// <summary>เวลาพุ่ง (วินาที) ใครยืนบนปากช่องตอนนี้จะถูกดีดขึ้น.</summary>
        private const float DesertGeyserErupt = 0.6f; // เวลาพุ่ง
        /// <summary>ความเร็วดีดขึ้น (ม./วิ): สูงสุด 14^2 / 50 = 3.9 ม. ข้ามความสูง 3.2 ม. ได้.</summary>
        private const float DesertGeyserLaunchSpeed = 14f; // ความเร็วดีด
        /// <summary>ความสูงเสาทรายตอนพุ่งเต็มที่ (เมตร).</summary>
        private const float DesertGeyserColumnHeight = 4.5f; // ความสูงเสาทราย

        /// <summary>ประตูหมุน: ความยาวแขนปลายถึงปลาย (รัศมี 3.2 ม.).</summary>
        private const float DesertTurnstileArmLength = 6.4f; // ความยาวแขน
        /// <summary>ประตูหมุน: ความกว้างแขน (เมตร).</summary>
        private const float DesertTurnstileArmWidth = 1.4f; // ความกว้างแขน
        /// <summary>ประตูหมุน: ความเร็ว องศา/วินาที (แขนตรงกับทางทุก 2.5 วิ).</summary>
        private const float DesertTurnstileDegreesPerSecond = 36f; // ความเร็วหมุน
        /// <summary>ความหนาแขนประตูหมุน (เมตร).</summary>
        private const float DesertTurnstileThickness = 0.5f; // ความหนาแขน

        /// <summary>สะพานถล่ม: วินาทีจากเหยียบครั้งแรกจนช่วงนั้นถล่ม (ต้องวิ่ง ห้ามหยุด).</summary>
        private const float DesertBridgeStandSeconds = 0.35f; // เวลาก่อนถล่ม
        /// <summary>สะพานถล่ม: ความยาวแต่ละช่วงตามทาง (เมตร).</summary>
        private const float DesertBridgeSpanLength = 1.5f; // ความยาวช่วงสะพาน
        /// <summary>สะพานถล่ม: ความกว้าง (เมตร).</summary>
        private const float DesertBridgeWidth = 1.6f; // ความกว้างสะพาน
        /// <summary>สะพานถล่ม: ความหนาแต่ละช่วง (เมตร).</summary>
        private const float DesertBridgeThickness = 0.6f; // ความหนาสะพาน
        /// <summary>ช่องที่วาดระหว่างช่วง (collider ชิดกัน).</summary>
        private const float DesertBridgeJoint = 0.06f; // ร่องระหว่างช่วง

        /// <summary>ความหนา collider ที่เหยียบได้ของแพทราย (ตัวที่วาดยาวลงไปในทราย).</summary>
        private const float DesertFerryColliderDepth = 0.8f; // ความหนา collider แพ

        /// <summary>ก้นของตัวหินใต้แท่น อยู่ใต้ทรายนิดหน่อย.</summary>
        private const float DesertBottomY = -4f; // ระดับก้นแท่น

        private const float DesertFogDensity = 0.004f; // ความหนาหมอก
        private static readonly Color DesertFogColor = new Color(0.45f, 0.72f, 0.98f); // สีหมอกฟ้า

        /// <summary>ความหนาแผ่นจมลอย (เมตร).</summary>
        private const float SinkSlabThickness = 1.2f; // ความหนาแผ่นจม

        /// <summary>รัศมีภาพลูกหญ้ากลิ้ง และรัศมีชน (เล็กกว่าเล็กน้อย).</summary>
        private const float TumbleweedRadius = 0.6f; // รัศมีภาพลูกหญ้า
        private const float TumbleweedHitRadius = 0.5f; // รัศมีชนลูกหญ้า

        private const float CactusTrunkRadius = 0.38f; // รัศมีลำต้นกระบองเพชร
        private const float CactusArmRadius = 0.2f; // รัศมีแขนกระบองเพชร
        /// <summary>กล่องชนกระบองเพชรเล็กกว่าที่วาดเท่านี้ทุกด้าน (เมตร).</summary>
        private const float CactusHitInset = 0.06f; // ระยะหดกล่องชน

        private const string DesertArtFolder = "Assets/Art/Props/Desert"; // โฟลเดอร์งานศิลป์ทะเลทราย
        private const string QuicksandMeshPath = DesertArtFolder + "/QuicksandRipples.asset"; // ไฟล์ mesh ระลอกทราย

        private sealed class DesertMats // ชุดวัสดุของทะเลทราย
        {
            // สี palette KayKit: ยอดหญ้าเขียวเป็นทอง ตัวหินเทาเป็นแดงส้ม เนินเป็นทรายอ่อน.
            public readonly Material PadSand = PaletteMat("Obby_DS_PaletteSand", new Color(1.55f, 0.85f, 0.50f)); // ทรายของแท่น
            public readonly Material Dune = PaletteMat("Obby_DS_PaletteDune", new Color(1.90f, 1.15f, 0.60f)); // ทรายเนิน
            public readonly Material RedRock = PaletteMat("Obby_DS_PaletteRedRock", new Color(1.45f, 0.55f, 0.38f)); // หินแดง
            public readonly Material Dry = PaletteMat("Obby_DS_PaletteDry", new Color(1.60f, 0.90f, 0.30f)); // พุ่มไม้แห้ง
            public readonly Material Pillar = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_DS_RockBody", new Color(0.85f, 0.45f, 0.25f)); // ตัวเสาหิน
            public readonly Material Cactus = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_DS_Cactus", new Color(0.28f, 0.62f, 0.30f)); // กระบองเพชรเขียว
            public readonly Material Flower = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_DS_CactusFlower", new Color(1.00f, 0.45f, 0.65f)); // กลีบดอกชมพู
            public readonly Material FlowerCenter = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_DS_CactusFlowerCenter", new Color(1.00f, 0.85f, 0.20f)); // เกสรเหลือง
            public readonly Material Sand = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_DS_QuicksandRipples", new Color(0.93f, 0.73f, 0.36f)); // ทรายดูด
            public readonly Material Shard = GlowMat("Obby_DS_Shard", new Color(0.62f, 0.22f, 1.00f), 2.2f); // Shard ม่วงเรืองแสง
            /// <summary>รอยแตกสีเข้ม (ปากช่อง geyser, ปลายแขนประตูหมุน, รอยร้าวสะพาน).</summary>
            public readonly Material Crack = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_DS_Crack", new Color(0.42f, 0.20f, 0.10f)); // รอยแตก
            /// <summary>เส้นทรายโปร่งแสงของพายุ (และเสาทราย/ฝุ่นของ geyser).</summary>
            public readonly Material SandStreak = AirMat("Obby_DS_SandStreak", new Color(0.98f, 0.84f, 0.56f, 0.7f)); // ทรายโปร่งแสง
            /// <summary>หินทรายสีอ่อนบนผิวเดินของประตูหมุนและสะพาน.</summary>
            public readonly Material Sandstone = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_DS_Sandstone", new Color(0.95f, 0.74f, 0.46f)); // หินทราย
        }

        private static void PrepareDesert(Context c, DesertMats m) // ตั้งค่าร่วมของด่านทะเลทราย
        {
            c.Result.HazardTopY = SandTopY; // พื้นตายคือผิวทราย
            // แท่นใช้ชุดสี 5 ของ KayKit (ยอดทรายทอง) สีเดิม ไม่ย้อม.
            c.PadMaterial = null; // ไม่แทนวัสดุ
            c.PadColorSet = 5; // ชุดสีทรายทอง
            RenderSettings.fog = true; // เปิดหมอก
            RenderSettings.fogMode = FogMode.ExponentialSquared; // แบบหมอก
            RenderSettings.fogColor = DesertFogColor; // สีหมอก
            RenderSettings.fogDensity = DesertFogDensity; // ความหนาหมอก
            QuicksandSurface(c, m); // วาดผิวทรายดูด
        }

        // ------------------------------------------------------------------ ด่าน 1: Cacti and stone pillars

        private static void BuildDesert1(Context c) // สร้างทะเลทราย ด่าน 1
        {
            var m = new DesertMats(); // เตรียมวัสดุ
            PrepareDesert(c, m); // ตั้งค่าร่วม
            StartIsland(c, 6f, 6f, DesertBottomY); // เนินแท่นเริ่ม
            Material pad = c.In.PlatformMaterial; // วัสดุแท่น

            // A (z 4.5 - 19): หุบผาลูกหญ้ากลิ้ง. ทาง 2.4 ม. ระหว่างเนินสองข้างสูงกว่า 2.4 ม. มีคูทรายดูด 2 ม.
            // สี่แนว แนวละสามลูก สลับทิศและความเร็ว: ลูกข้ามเนิน ตกลงหุบ ข้ามทาง เด้งขึ้นเนินอีกฝั่งแล้วหายไป.
            Slab(c, "Path_A", 0f, 0f, 11.75f, DesertCanyonPathHalfWidth * 2f, 14.5f, pad, m.Pillar, DesertBottomY); // ทางในหุบ z 4.5 - 19
            float bankWidth = DesertCanyonBankOuterX - DesertCanyonBankInnerX; // ความกว้างเนิน
            float bankX = (DesertCanyonBankInnerX + DesertCanyonBankOuterX) * 0.5f; // กึ่งกลางเนิน
            Slab(c, "Bank_AL", -bankX, DesertCanyonBankTopY, 11.75f, bankWidth, 15.5f, pad, m.Pillar, DesertBottomY); // เนินซ้าย
            Slab(c, "Bank_AR", bankX, DesertCanyonBankTopY, 11.75f, bankWidth, 15.5f, pad, m.Pillar, DesertBottomY);  // เนินขวา
            DesertTumbleweedLane(c, m, "Tumbleweed_A1", 6.8f, 1f, 5.0f, 3, 0.0f);    // มาจากซ้าย
            DesertTumbleweedLane(c, m, "Tumbleweed_A2", 10.2f, -1f, 6.0f, 3, 0.9f);  // มาจากขวา เร็วสุด
            DesertTumbleweedLane(c, m, "Tumbleweed_A3", 13.6f, 1f, 4.5f, 3, 1.7f);   // มาจากซ้าย ช้าสุด
            DesertTumbleweedLane(c, m, "Tumbleweed_A4", 17.0f, -1f, 5.5f, 3, 0.4f);  // มาจากขวา
            DesertCanyonDressing(c, m); // ตกแต่งเนินในหุบ

            // B (z 20.5 - 33.5): แผ่นทรายกว้างสองแผ่นที่จมเมื่อยืน ห่าง 1 ม. สูงขึ้น 0.5 ม. แล้ว checkpoint 1.
            SinkSlab(c, m, "Sink_B1", 0f, 0.6f, 23.5f, 2.6f, 6.0f, DesertSinkLongSpeed);     // แผ่นจม z 20.5 - 26.5
            SinkSlab(c, m, "Sink_B2", 0f, 1.1f, 30.5f, 2.6f, 6.0f, DesertSinkLongSpeed);     // แผ่นจม z 27.5 - 33.5
            AddCheckpoint(c, "Checkpoint_1", 0f, 1.4f, 36.6f, 5f, m.Pillar, DesertBottomY); // checkpoint 1

            // C (z 40.1 - 61.5): ทางแคบ 1.8 ม. คดสามช่วง กระบองเพชรเก้าต้นสลับข้าง และพายุทรายเบา ๆ ช่วงกลาง.
            DesertCactusWeave(c, m, "Ledge_C", 1.4f, 40.1f, 1.8f, new[] { 0f, 0.6f, 0f }, 7.4f, 3); // ทางคดเคี้ยว
            DesertSandstorm(c, m, "Sandstorm_C", new Vector3(0.6f, 1.4f + 1.75f, 50.8f), new Vector3(6f, 3.5f, 7.4f), // โซนพายุทราย
                new Vector3(DesertSandstorm1Wind, 0f, 0f), DesertSandstorm1OnSeconds, DesertSandstorm1OffSeconds, 0f, 5101); // ลม +X จังหวะเปิดปิด

            // D (z 62.4 - 71.1): geyser ทรายพุ่งทุก 3 วิ ดีดขึ้น 3.9 ม.: ทางเดียวขึ้น checkpoint 2 ที่สูงกว่า 3.0 ม.
            DesertGeyser(c, m, "Geyser_D", 0f, 1.4f, 63.6f, 2.4f, 0.0f); // geyser ทางหลัก
            AddCheckpoint(c, "Checkpoint_2", 0f, 4.4f, 68.6f, 5f, m.Pillar, DesertBottomY);          // checkpoint 2 z 66.1 - 71.1

            // E (z 71.5 - 95.3): ประตูหมุนพาไปที่ลง แล้วสะพานหิน 14 ม. ที่ถล่มทีละช่วงหลังเหยียบ 0.35 วิ มีตอม่อกลางทาง.
            DesertTurnstile(c, m, "Turnstile_E", 0f, 4.4f, 74.7f, 0f);                               // ประตูหมุน กวาด z 71.5 - 77.9
            Slab(c, "Pad_E1", 0f, 4.4f, 79.8f, 4f, 3f, pad, m.Pillar, DesertBottomY);                // ที่ลง z 78.3 - 81.3
            float spanZ = 81.3f + DesertBridgeSpanLength * 0.5f; // กลางช่วงสะพานแรก
            for (int i = 0; i < 4; i++, spanZ += DesertBridgeSpanLength) // สะพานครึ่งแรก
                DesertBridgeSpan(c, m, "Bridge_E" + (i + 1), 0f, 4.4f, spanZ, i % 2 == 0 ? 6f : -6f);  // ช่วง z 81.3 - 87.3 เอียงสลับ
            Slab(c, "Bridge_Pier", 0f, 4.4f, 88.3f, DesertBridgeWidth, 2.0f, pad, m.Pillar, DesertBottomY); // ตอม่อแข็ง z 87.3 - 89.3
            spanZ = 89.3f + DesertBridgeSpanLength * 0.5f; // กลางช่วงแรกของครึ่งหลัง
            for (int i = 4; i < 8; i++, spanZ += DesertBridgeSpanLength) // สะพานครึ่งหลัง
                DesertBridgeSpan(c, m, "Bridge_E" + (i + 1), 0f, 4.4f, spanZ, i % 2 == 0 ? 6f : -6f);  // ช่วง z 89.3 - 95.3 เอียงสลับ
            AddFinish(c, 0f, 4.4f, 98.3f, 6f, 6f, m.Pillar, DesertBottomY);                          // เส้นชัย z 95.3 - 101.3

            // ทางลับจาก checkpoint 2 ไป +X: กระโดด 3.4 ม. ไป geyser เล็ก (จังหวะต่างจากตัวหลัก) ดีดขึ้นเสา Shard.
            DesertGeyser(c, m, "Secret_Geyser", 6.5f, 4.4f, 68.6f, 1.2f, 1.5f);                      // geyser ลับ x 5.9 - 7.1
            Slab(c, "Secret_Top", 9.9f, 7.6f, 68.6f, 1.2f, 1.2f, pad, m.Pillar, DesertBottomY);      // เสา Shard x 9.3 - 10.5
            AddShard(c, c.MapId, new Vector3(9.9f, 8.7f, 68.6f), m.Shard, 0.4f, 0.8f); // Shard ที่ซ่อนไว้

            RockArch(c, m, 0f, 27f, 7f, 10f);      // ซุ้มหินเหนือแผ่นจม
            RockArch(c, m, 0f, 63.6f, 5f, 13f);    // ซุ้มหินเหนือ geyser (สูงกว่าจุดดีดสุด)
            RockArch(c, m, 0f, 88.3f, 5f, 12f);    // ซุ้มหินเหนือตอม่อสะพาน
            RockArch(c, m, 19f, 92f, 5.5f, 9f);    // ซุ้มหินข้างสะพาน
            DesertScenery(c, m, -15f, 118f, 5001); // ฉากทะเลทรายสองข้าง
        }

        // ------------------------------------------------------------------ ด่าน 2: Quicksand pits

        private static void BuildDesert2(Context c) // สร้างทะเลทราย ด่าน 2
        {
            var m = new DesertMats(); // เตรียมวัสดุ
            PrepareDesert(c, m); // ตั้งค่าร่วม
            StartIsland(c, 6f, 6f, DesertBottomY); // เนินแท่นเริ่ม
            Material pad = c.In.PlatformMaterial; // วัสดุแท่น

            // A (z 4.8 - 25): แผ่นจมห้าแผ่น (1.2 ม./วิ) กว้าง 2.4 -> 2.0 ม. มีกระบองเพชรบนสองแผ่นให้ต้องเลี้ยวหลบ.
            SinkSlab(c, m, "Sink_A1", 0.0f, 0.0f, 6.0f, 2.4f, 2.4f, DesertSinkChainSpeed); // แผ่นจม 1
            GameObject a2 = SinkSlab(c, m, "Sink_A2", 1.2f, 0.2f, 10.5f, 2.2f, 2.2f, DesertSinkChainSpeed); // แผ่นจม 2
            Cactus(c, m, "Cactus_A2", a2.transform, 1.25f, 0.2f, 10.9f, 1, 0.8f, 0f, true);    // กระบองเพชร ผ่านทางซ้าย
            SinkSlab(c, m, "Sink_A3", -0.6f, 0.4f, 15.0f, 2.2f, 2.2f, DesertSinkChainSpeed); // แผ่นจม 3
            GameObject a4 = SinkSlab(c, m, "Sink_A4", 0.8f, 0.6f, 19.5f, 2.0f, 2.0f, DesertSinkChainSpeed); // แผ่นจม 4
            Cactus(c, m, "Cactus_A4", a4.transform, 0.2f, 0.6f, 19.9f, 1, 0.8f, 180f, true);   // กระบองเพชร ผ่านทางขวา
            SinkSlab(c, m, "Sink_A5", -0.4f, 0.8f, 24.0f, 2.0f, 2.0f, DesertSinkChainSpeed); // แผ่นจม 5
            AddCheckpoint(c, "Checkpoint_1", 0f, 1.0f, 29.8f, 5f, m.Pillar, DesertBottomY); // checkpoint 1

            // B (z 34.5 - 59.2): แพทรายสามลำ (1 กับ 2 ไปซ้ายขวาสลับจังหวะ, 3 ไปหน้าหลัง) แล้วแผ่นจมยาว
            // ที่มีลูกหญ้ากลิ้งสองแนวมาหาผู้เล่น (ต้องกระโดดข้าม). Checkpoint 2 อยู่ข้าง +X ของแผ่น.
            DesertSandFerry(c, m, "Ferry_1", 0f, 1.0f, 35.6f, 2.2f, new Vector3(2.0f, 0f, 0f), 4.0f, 0.0f); // แพ 1 ซ้ายขวา
            DesertSandFerry(c, m, "Ferry_2", 0f, 1.2f, 40.1f, 2.2f, new Vector3(2.0f, 0f, 0f), 4.0f, 2.0f); // แพ 2 ซ้ายขวาสลับจังหวะ
            DesertSandFerry(c, m, "Ferry_3", 0f, 1.4f, 45.6f, 2.2f, new Vector3(0f, 0f, 1.2f), 3.0f, 0.0f); // แพ 3 หน้าหลัง
            GameObject longSlab = SinkSlab(c, m, "Sink_Long", 0f, 1.6f, 54.15f, 2.4f, 10.1f, DesertSinkLongSpeed); // แผ่นจมยาว z 49.1 - 59.2
            // ลูกหญ้ามาจากหลังเนินท้ายแผ่น (ซ่อนจนข้ามยอด) กลิ้งตามแผ่นแล้วตกลงทรายที่หัวแผ่น: ไม่โผล่หรือหายบนแผ่น.
            DesertSlabDune(c, m, "Sink_Long_Dune", 0f, 1.6f, 59.2f); // เนินทรายท้ายแผ่น
            DesertSlabTumbleweed(c, m, "Tumbleweed_L", -0.6f, 1.6f, 59.2f, 49.1f, 5.0f, 1.0f, 0.0f, longSlab.transform); // ลูกหญ้าแนวซ้าย
            DesertSlabTumbleweed(c, m, "Tumbleweed_R", 0.6f, 1.6f, 59.2f, 49.1f, 6.0f, 1.3f, 1.4f, longSlab.transform); // ลูกหญ้าแนวขวา
            AddCheckpoint(c, "Checkpoint_2", 5.0f, 1.6f, 55.0f, 5f, m.Pillar, DesertBottomY);    // checkpoint 2 x 2.5 - 7.5

            // C (z 59.5 - 84): ขอบแคบ 1 ม. ในพายุทราย (ดัน -X), ทางแคบ 1.6 ม. คดสองช่วงผ่านกระบองเพชรสี่ต้น,
            // แผ่นจมกว้าง และแผ่นจมสุดท้ายที่มีกระบองเพชร.
            Slab(c, "Ledge_C1", 4.4f, 1.8f, 62.5f, 1.0f, 6.0f, pad, m.Pillar, DesertBottomY);   // ขอบแคบ z 59.5 - 65.5
            DesertSandstorm(c, m, "Sandstorm_C1", new Vector3(4.4f, 1.8f + 1.75f, 62.5f), new Vector3(5f, 3.5f, 7f), // โซนพายุทราย
                new Vector3(-DesertSandstorm2Wind, 0f, 0f), DesertSandstorm2OnSeconds, DesertSandstorm2OffSeconds, 0f, 5201); // ลม -X จังหวะเปิดปิด
            DesertCactusWeave(c, m, "Ledge_C2", 2.0f, 66.9f, 1.6f, new[] { 2.6f, 2.2f }, 4.6f, 2);     // ทางคดเคี้ยว z 66.9 - 75.7
            SinkSlab(c, m, "Sink_C3", 0.8f, 2.3f, 78.55f, 2.2f, 3.5f, DesertSinkChainSpeed);           // แผ่นจมกว้าง z 76.8 - 80.3
            GameObject last = SinkSlab(c, m, "Sink_D1", 0.2f, 2.6f, 82.7f, 2.4f, 2.4f, DesertSinkChainSpeed);  // แผ่นจมสุดท้าย z 81.5 - 83.9
            Cactus(c, m, "Cactus_D1", last.transform, -0.4f, 2.6f, 83.0f, 1, 0.8f, 180f, true);         // กระบองเพชร ผ่านทางขวา

            // เส้นชัย: พื้น 9 x 11 ม. ขั้นบันไดและแท่นสภาพอากาศ เว้นที่โล่งไว้เล่นมินิเกมดูด.
            AddFinish(c, 0.2f, 2.6f, 91.8f, 9f, 11f, m.Pillar, DesertBottomY, weatherDais: true); // แท่นสภาพอากาศ

            // ทางลับจาก checkpoint 2 ไป +X แล้วกลับ: แผ่นจมเร็วเล็กสองแผ่นกับเสา Shard นิ่ง ช่องห่าง 3.37 - 3.46 ม.
            SinkSlab(c, m, "Secret_1", 11.55f, 1.8f, 55.5f, 1.3f, 1.3f, DesertSinkSecretSpeed); // แผ่นจมลับ 1
            SinkSlab(c, m, "Secret_2", 15.6f, 2.0f, 52.1f, 1.3f, 1.3f, DesertSinkSecretSpeed); // แผ่นจมลับ 2
            Slab(c, "Secret_3", 14.0f, 2.2f, 47.5f, 1.2f, 1.2f, pad, m.Pillar, DesertBottomY); // เสา Shard
            AddShard(c, c.MapId, new Vector3(14.0f, 3.3f, 47.5f), m.Shard, 0.4f, 0.8f); // Shard ที่ซ่อนไว้

            RockArch(c, m, 0f, 47.5f, 7f, 11f);  // ซุ้มหินเหนือแพ 3 และแผ่นยาว
            RockArch(c, m, 2.0f, 67f, 6f, 12f);  // ซุ้มหินเหนือขอบแคบ
            RockArch(c, m, -20f, 88f, 5.5f, 9f); // ซุ้มหินข้างแผ่นสุดท้าย
            DesertScenery(c, m, -15f, 112f, 5002); // ฉากทะเลทรายสองข้าง
        }

        // ------------------------------------------------------------------ helper ทะเลทราย

        /// <summary>GameObject เปล่าใต้ Course ที่ตำแหน่งโลก <paramref name="position"/>.</summary>
        private static GameObject DesertRoot(Context c, string name, Vector3 position) // สร้างจุดแม่ของอุปสรรค
        {
            GameObject go = NewLevelRoot(name, c.Course).gameObject; // วัตถุใหม่ใต้ Course
            go.transform.position = position; // วางตำแหน่ง
            return go; // ส่งกลับ
        }

        /// <summary>BoxCollider ที่ผิวบนอยู่ระดับ pivot ของ <paramref name="root"/> (ตัวกล่องอยู่ข้างล่าง).</summary>
        private static BoxCollider DesertTopBox(GameObject root, Vector3 size) // collider ผิวเหยียบ
        {
            var box = root.AddComponent<BoxCollider>(); // ใส่ BoxCollider
            box.size = size; // ขนาดกล่อง
            box.center = new Vector3(0f, -size.y * 0.5f, 0f); // เลื่อนลงให้ผิวบนอยู่ที่ pivot
            return box; // ส่งกลับ
        }

        /// <summary>ตัวที่วาดของแท่นสี่เหลี่ยม: เนินหญ้า ถ้าไม่มีโมเดลใช้ทรงกระบอกหินแทน.</summary>
        private static void DesertBody(Context c, DesertMats m, string name, Transform visual, float x, float topY, float z, float size, float bottomY) // ภาพตัวแท่น
        {
            if (GrassIsland(c, name + "_Island", x, topY, z, size, size, bottomY, null, visual) != null) return; // ได้เนินแล้วจบ
            float height = topY - bottomY; // ความสูงตัวแท่น
            Prim(PrimitiveType.Cylinder, "Body", visual, new Vector3(0f, -height * 0.5f, 0f), // ทรงกระบอกแทน
                new Vector3(size, height * 0.5f, size), m.Pillar); // ขนาดและสีหิน
        }

        /// <summary>แปลงรายการจุดโลกเป็น waypoint เทียบกับจุดแรก (ไม่รวมจุดแรก).</summary>
        private static Vector3[] RelativeWaypoints(List<Vector3> points) // จุดสัมพัทธ์ของเส้นทางกลิ้ง
        {
            var waypoints = new Vector3[points.Count - 1]; // อาร์เรย์ waypoint
            for (int i = 1; i < points.Count; i++) waypoints[i - 1] = points[i] - points[0]; // เทียบกับจุดเริ่ม
            return waypoints; // ส่งกลับ
        }

        // ------------------------------------------------------------------ ตัวสร้างแต่ละช่วง

        /// <summary>
        /// หนึ่งแนวของหุบลูกหญ้าด่าน 1 ที่ <paramref name="z"/>: <paramref name="count"/> ลูกเว้นเวลาเท่า ๆ กันบนเส้นทางหักเดียวกัน
        /// (waypoint ของ <see cref="RollingHazard"/>): โผล่หลังเนินต้นทาง ข้ามยอด ตกลงหุบ ข้ามทาง เด้งขึ้นเนินอีกฝั่งแล้วหาย.
        /// <paramref name="direction"/> +1 กลิ้งไป +X (จากเนินซ้าย), -1 ไป -X.
        /// </summary>
        private static void DesertTumbleweedLane(Context c, DesertMats m, string name, float z, float direction, float speed, int count, float phaseOffset) // แนวลูกหญ้าในหุบ
        {
            float s = direction < 0f ? -1f : 1f; // ทิศ +1 / -1
            float r = TumbleweedRadius; // รัศมีลูก
            float crest = DesertCanyonBankTopY + r;                 // ศูนย์ลูกตอนกลิ้งบนยอดเนิน
            float hidden = DesertCanyonBankTopY - DesertCanyonHideDepth + r; // ศูนย์ลูกตอนซ่อนหลังเนิน
            float bankEdge = DesertCanyonBankInnerX + 0.3f;         // ศูนย์ลูกที่ขอบในของเนิน
            float lip = DesertCanyonPathHalfWidth + 0.3f;           // ศูนย์ลูกพ้นขอบทางนิดหน่อย

            var points = new List<Vector3> // จุดของเส้นทางกลิ้ง
            {
                new Vector3(-s * DesertCanyonHideX, hidden, z), // ซ่อนหลังเนินต้นทาง
                new Vector3(-s * DesertCanyonBankOuterX, crest, z), // ขึ้นยอดเนิน
                new Vector3(-s * bankEdge, crest, z), // ถึงขอบในของเนิน
            };
            for (int i = 1; i <= 3; i++) // ตกจากเนินลงหุบ (เร่งความเร็ว)
            {
                float f = i / 3f; // สัดส่วนช่วงตก
                points.Add(new Vector3(-s * Mathf.Lerp(bankEdge, lip, f), crest - (crest - r) * f * f, z)); // จุดโค้งตก
            }
            points.Add(new Vector3(s * lip, r, z)); // ข้ามทางไปขอบอีกฝั่ง
            for (int i = 1; i <= 4; i++) // เด้งขึ้นเนินอีกฝั่ง (กระโดดข้ามคู)
            {
                float f = i / 4f; // สัดส่วนช่วงเด้ง
                points.Add(new Vector3(s * Mathf.Lerp(lip, bankEdge + 0.3f, f), r + (crest - r) * f + DesertCanyonHopHeight * 4f * f * (1f - f), z)); // จุดโค้งเด้ง
            }
            points.Add(new Vector3(s * DesertCanyonBankOuterX, crest, z)); // กลิ้งข้ามยอดเนิน
            points.Add(new Vector3(s * DesertCanyonHideX, hidden, z)); // หายหลังเนินปลายทาง

            Vector3 home = points[0]; // จุดเริ่ม
            Vector3[] waypoints = RelativeWaypoints(points); // waypoint เทียบจุดเริ่ม
            float runLength = 0f; // ความยาวเส้นทางรวม
            for (int i = 1; i < points.Count; i++) runLength += Vector3.Distance(points[i - 1], points[i]); // รวมระยะทุกช่วง
            float cycle = runLength / speed + DesertCanyonRollDelay; // เวลาหนึ่งรอบ
            for (int i = 0; i < count; i++) // สร้างทีละลูก
            {
                Tumbleweed(c, m, name + "_" + (i + 1), home.x, home.y - r, z, waypoints[waypoints.Length - 1], speed, DesertCanyonRollDelay, // ลูกหญ้าแต่ละลูก
                    phaseOffset + cycle * i / count, null, waypoints); // เว้นจังหวะเท่า ๆ กัน
            }
        }

        /// <summary>ของตกแต่งบนเนินในหุบ: หินแดงระหว่างแนวและพุ่มไม้แห้ง (ไม่มี collider).</summary>
        private static void DesertCanyonDressing(Context c, DesertMats m) // ตกแต่งหุบ
        {
            // หินวางระหว่างแนว (แนวที่ z 6.8 / 10.2 / 13.6 / 17.0) ไม่ขวางทางลูก (+-0.6 ม.).
            float[] rockX = { -7.5f, -10.5f, -6.0f, 6.5f, 9.5f, 7.8f }; // ตำแหน่ง X ของหิน
            float[] rockZ = { 8.5f, 11.9f, 15.3f, 8.5f, 11.9f, 15.3f }; // ตำแหน่ง Z ของหิน
            for (int i = 0; i < rockX.Length; i++) // วางหินทีละก้อน
            {
                PlaceModel("Rock_1_K", new Vector3(rockX[i], DesertCanyonBankTopY - 0.3f, rockZ[i]), new Vector3(0f, 40f + i * 67f, 0f), // หินแดงบนเนิน
                    new Vector3(0.42f, 0.45f, 0.4f), m.RedRock, c.Scenery); // ขนาดและสี
            }
            // พุ่มไม้ที่ปลายเนิน นอกแนวลูกหญ้า.
            float[] bushX = { -5.0f, -9.0f, -11.5f, 5.0f, 8.5f, 11.5f }; // ตำแหน่ง X ของพุ่ม
            float[] bushZ = { 5.0f, 18.6f, 5.2f, 18.6f, 5.0f, 18.8f }; // ตำแหน่ง Z ของพุ่ม
            for (int i = 0; i < bushX.Length; i++) // วางพุ่มทีละต้น
            {
                PlaceModel("Bush_3_A", new Vector3(bushX[i], DesertCanyonBankTopY, bushZ[i]), new Vector3(0f, i * 53f, 0f), Vector3.one * 1.3f, // พุ่มไม้
                    null, c.Scenery, 5); // พุ่มแห้งสีทอง
            }
        }

        /// <summary>
        /// ทางแคบคดเป็นช่วงตรง (ยาว <paramref name="segmentLength"/> กลางที่ <paramref name="centersX"/> ซ้อนกัน
        /// <see cref="DesertWeaveOverlap"/>) มีกระบองเพชรอันตราย <paramref name="cactiPerSegment"/> ต้นต่อช่วง สลับข้างเส้นกลาง
        /// ให้ผู้เล่นต้องซิกแซก. ต้นแรกอยู่ฝั่ง +X. ความสูงช่วงสลับกัน <see cref="DesertWeaveTopStagger"/>.
        /// </summary>
        private static void DesertCactusWeave(Context c, DesertMats m, string name, float topY, float zStart, float width, // ชื่อ ความสูง จุดเริ่ม ความกว้าง
            float[] centersX, float segmentLength, int cactiPerSegment) // กลางแต่ละช่วง ความยาวช่วง จำนวนกระบองเพชร
        {
            float step = segmentLength - DesertWeaveOverlap; // ระยะระหว่างช่วง
            int cactus = 0; // นับกระบองเพชร
            for (int k = 0; k < centersX.Length; k++) // ทีละช่วง
            {
                float cz = zStart + segmentLength * 0.5f + step * k; // Z กลางช่วง
                float top = topY + (k % 2 == 1 ? DesertWeaveTopStagger : 0f); // สลับความสูงกันกระพริบ
                Slab(c, name + "_" + (k + 1), centersX[k], top, cz, width, segmentLength, c.In.PlatformMaterial, m.Pillar, DesertBottomY); // แท่นช่วงนี้
                for (int j = 0; j < cactiPerSegment; j++, cactus++) // กระบองเพชรในช่วง
                {
                    float side = cactus % 2 == 0 ? 1f : -1f; // สลับข้าง
                    float z = cz + (j - (cactiPerSegment - 1) * 0.5f) * DesertWeaveCactusSpacing; // Z ของต้นนี้
                    Cactus(c, m, name + "_Cactus_" + (cactus + 1), c.Course, centersX[k] + side * DesertWeaveCactusOffset, top, z, // วางกระบองเพชร
                        1, DesertWeaveCactusScale, side > 0f ? 0f : 180f, true); // แบบเตี้ย หันแขนออกนอกทาง
                }
            }
        }

        /// <summary>
        /// Geyser ทราย (<see cref="DesertSandGeyser"/>): แท่นทรายมีวงปากช่องสีเข้ม สั่นและพ่นฝุ่น แล้วพุ่งเสาทราย
        /// ดีดผู้เล่นขึ้น <see cref="DesertGeyserLaunchSpeed"/> ม./วิ ทุก <see cref="DesertGeyserPeriod"/> วิ
        /// (<paramref name="phaseSeconds"/> เลื่อนจังหวะ). Collider ยาวลงถึงทรายให้ด้านข้างแข็ง.
        /// </summary>
        private static DesertSandGeyser DesertGeyser(Context c, DesertMats m, string name, float x, float topY, float z, float size, float phaseSeconds) // สร้าง geyser
        {
            GameObject root = DesertRoot(c, name, new Vector3(x, topY, z)); // จุดแม่ของ geyser
            float depth = Mathf.Max(0.6f, topY - SandTopY); // ความลึก collider ถึงทราย
            DesertTopBox(root, new Vector3(size, depth, size)); // collider แท่น

            Transform visual = NewLevelRoot("Visual", root.transform); // กลุ่มภาพ (สั่นตอนเตือน)
            DesertBody(c, m, name, visual, x, topY, z, size, DesertBottomY); // ตัวแท่น
            // ปากช่อง: วงสีเข้มกับทรายร่วนตรงกลาง ให้รู้ว่าเป็น geyser ก่อนพุ่ง.
            Prim(PrimitiveType.Cylinder, "VentRing", visual, new Vector3(0f, 0.02f, 0f), new Vector3(size * 0.62f, 0.02f, size * 0.62f), m.Crack); // วงปากช่อง
            Prim(PrimitiveType.Cylinder, "VentSand", visual, new Vector3(0f, 0.035f, 0f), new Vector3(size * 0.42f, 0.02f, size * 0.42f), m.Sand); // ทรายกลางช่อง

            // เสาทราย: pivot ที่ปากช่อง ทรงกระบอกสูง 1 หน่วย ขยายเต็มความสูง (สคริปต์ scale แกน Y จาก 0).
            Transform column = NewLevelRoot("Column", root.transform); // กลุ่มเสาทราย
            Prim(PrimitiveType.Cylinder, "SandColumn", column, new Vector3(0f, 0.5f, 0f), new Vector3(size * 0.45f, 0.5f, size * 0.45f), m.SandStreak); // ตัวเสาทราย
            column.localScale = new Vector3(1f, DesertGeyserColumnHeight, 1f); // ความสูงเต็มที่
            GameObject puff = Prim(PrimitiveType.Sphere, "SandPuff", root.transform, new Vector3(0f, 0.12f, 0f), // ฝุ่นเตือน
                new Vector3(size * 0.65f, 0.45f, size * 0.65f), m.SandStreak); // ขนาดฝุ่น

            root.AddComponent<RideableSurface>(); // ให้ยืนบนได้
            var geyser = root.AddComponent<DesertSandGeyser>(); // สคริปต์ geyser
            SetFields(geyser, // ตั้งค่า geyser
                ("periodSeconds", DesertGeyserPeriod), // รอบเวลา
                ("warningSeconds", DesertGeyserWarning), // เวลาเตือน
                ("eruptSeconds", DesertGeyserErupt), // เวลาพุ่ง
                ("phaseSeconds", phaseSeconds), // เลื่อนจังหวะ
                ("launchVelocity", new Vector3(0f, DesertGeyserLaunchSpeed, 0f)), // ความเร็วดีดขึ้น
                ("column", column), // เสาทราย
                ("warningPuff", puff.transform), // ฝุ่นเตือน
                ("rumbleVisual", visual)); // ส่วนที่สั่น
            return geyser; // ส่งกลับ
        }

        /// <summary>
        /// ประตูหมุนหินทรายเหนือทรายดูด: แขนไขว้สองแขน (<see cref="DesertTurnstileArmLength"/>) หมุนรอบเสาตั้ง
        /// (<see cref="Spinner"/>); ผู้เล่นยืนบนแขน (<see cref="RideableSurface"/> พาไป) แล้วก้าวลงเมื่อแขนตรงกับแท่นถัดไป.
        /// ปลายแขนสีเข้ม. เสาข้างล่างเป็นฉาก.
        /// </summary>
        private static GameObject DesertTurnstile(Context c, DesertMats m, string name, float x, float topY, float z, float phaseDegrees) // สร้างประตูหมุน
        {
            GameObject root = DesertRoot(c, name, new Vector3(x, topY, z)); // จุดแม่ของประตูหมุน

            const float t = DesertTurnstileThickness; // ความหนาแขน
            const float length = DesertTurnstileArmLength; // ความยาวแขน
            const float width = DesertTurnstileArmWidth; // ความกว้างแขน
            for (int i = 0; i < 2; i++) // แขนแนว X และแนว Z
            {
                bool alongX = i == 0; // แขนแรกตามแกน X
                Prim(PrimitiveType.Cube, alongX ? "Arm_X" : "Arm_Z", root.transform, new Vector3(0f, -t * 0.5f, 0f), // ตัวแขน (มี collider)
                    alongX ? new Vector3(length, t, width) : new Vector3(width, t, length), m.Pillar, default, true); // ขนาดแขน
                Prim(PrimitiveType.Cube, "Top", root.transform, new Vector3(0f, 0.01f, 0f), // ผิวหินทรายบนแขน
                    alongX ? new Vector3(length - 0.1f, 0.03f, width - 0.25f) : new Vector3(width - 0.25f, 0.03f, length - 0.1f), m.Sandstone); // ขนาดผิว
                for (int s = -1; s <= 1; s += 2) // ปลายแขนสองข้าง
                {
                    float tip = s * (length * 0.5f - 0.25f); // ตำแหน่งปลาย
                    Prim(PrimitiveType.Cube, "Tip", root.transform, alongX ? new Vector3(tip, 0.02f, 0f) : new Vector3(0f, 0.02f, tip), // แถบปลายแขน
                        alongX ? new Vector3(0.4f, 0.04f, width - 0.1f) : new Vector3(width - 0.1f, 0.04f, 0.4f), m.Crack); // ขนาดแถบสีเข้ม
                }
            }
            Prim(PrimitiveType.Cylinder, "Hub", root.transform, new Vector3(0f, 0.03f, 0f), new Vector3(1.7f, 0.03f, 1.7f), m.Crack); // ดุมกลาง

            float postTop = topY - t; // ยอดเสา
            float postBottom = SandTopY - 0.3f; // ก้นเสาใต้ทราย
            Prim(PrimitiveType.Cylinder, name + "_Post", c.Scenery, new Vector3(x, (postTop + postBottom) * 0.5f, z), // เสาแกน (ฉาก)
                new Vector3(1.0f, (postTop - postBottom) * 0.5f, 1.0f), m.Pillar); // ขนาดเสา

            root.AddComponent<RideableSurface>(); // พาผู้เล่นหมุนไปด้วย
            var spinner = root.AddComponent<Spinner>(); // สคริปต์หมุน
            SetFields(spinner, ("axis", Vector3.up), ("degreesPerSecond", DesertTurnstileDegreesPerSecond), ("phaseDegrees", phaseDegrees)); // แกน ความเร็ว มุมเริ่ม
            return root; // ส่งกลับ
        }

        /// <summary>
        /// หนึ่งช่วงของสะพานหินทรายถล่ม (<see cref="CollapsingPlatform"/>): ถล่มหลังเหยียบครั้งแรก
        /// <see cref="DesertBridgeStandSeconds"/> วิ (อยู่หรือไม่ก็ตาม) ร่วงลงทรายเอียง <paramref name="tiltDegrees"/> แล้วลอยกลับ.
        /// ช่วงที่ต่อกันจะถล่มตามหลังผู้เล่นที่วิ่ง. รอยร้าวด้านบนบอกว่าจะถล่ม.
        /// </summary>
        private static GameObject DesertBridgeSpan(Context c, DesertMats m, string name, float x, float topY, float z, float tiltDegrees) // สร้างช่วงสะพาน
        {
            GameObject root = DesertRoot(c, name, new Vector3(x, topY, z)); // จุดแม่ของช่วงสะพาน
            const float t = DesertBridgeThickness; // ความหนาช่วง
            DesertTopBox(root, new Vector3(DesertBridgeWidth, t, DesertBridgeSpanLength)); // collider ช่วงสะพาน

            Transform visual = NewLevelRoot("Visual", root.transform); // กลุ่มภาพ (ร่วงและสั่น)
            float drawnLength = DesertBridgeSpanLength - DesertBridgeJoint; // ความยาวที่วาด (เว้นร่อง)
            Prim(PrimitiveType.Cube, "Block", visual, new Vector3(0f, -t * 0.5f, 0f), new Vector3(DesertBridgeWidth, t, drawnLength), m.Pillar); // ก้อนหิน
            Prim(PrimitiveType.Cube, "Top", visual, new Vector3(0f, 0.01f, 0f), // ผิวหินทราย
                new Vector3(DesertBridgeWidth - 0.12f, 0.03f, drawnLength - 0.12f), m.Sandstone); // ขนาดผิว
            Prim(PrimitiveType.Cube, "Crack", visual, new Vector3(-0.15f, 0.03f, 0.1f), new Vector3(0.06f, 0.03f, 1.0f), m.Crack, new Vector3(0f, 28f, 0f)); // รอยร้าว 1
            Prim(PrimitiveType.Cube, "Crack", visual, new Vector3(0.25f, 0.03f, -0.2f), new Vector3(0.06f, 0.03f, 0.7f), m.Crack, new Vector3(0f, -55f, 0f)); // รอยร้าว 2

            root.AddComponent<RideableSurface>(); // ให้ยืนบนได้
            var platform = root.AddComponent<CollapsingPlatform>(); // สคริปต์แท่นถล่ม
            SetFields(platform, // ตั้งค่าแท่นถล่ม
                ("standSeconds", DesertBridgeStandSeconds), // เวลาก่อนถล่ม
                ("requireContinuousStand", false), // นับต่อแม้ลงจากแท่น
                ("visual", visual), // ส่วนที่ขยับ
                ("shakeAmplitude", DesertCrumbleShakeAmplitude), // ความแรงสั่น
                ("fallSeconds", DesertCrumbleFallSeconds), // เวลาร่วง
                ("fallDistance", topY - SandTopY + 1.5f), // ระยะร่วงลงใต้ทราย
                ("tiltDegrees", tiltDegrees), // มุมเอียงตอนร่วง
                ("goneSeconds", DesertCrumbleGoneSeconds), // เวลาหายไป
                ("returnSeconds", DesertCrumbleReturnSeconds)); // เวลาลอยกลับ
            return root; // ส่งกลับ
        }

        // ------------------------------------------------------------------ ตัวสร้างอุปสรรค

        /// <summary>แผ่นหินลอยที่จมเมื่อผู้เล่นยืนและลอยกลับเมื่อลง (<see cref="SinkingPlatform"/>). จมใต้ทรายแล้วผู้เล่นเกิดใหม่.</summary>
        private static GameObject SinkSlab(Context c, DesertMats m, string name, float x, float topY, float z, float sizeX, float sizeZ, float sinkSpeed) // สร้างแผ่นจม
        {
            GameObject root = DesertRoot(c, name, new Vector3(x, topY, z)); // จุดแม่ของแผ่น
            DesertTopBox(root, new Vector3(sizeX, SinkSlabThickness, sizeZ)); // collider แผ่น

            Transform visual = NewLevelRoot("Visual", root.transform); // กลุ่มภาพ
            if (GrassIsland(c, name + "_Island", x, topY, z, sizeX, sizeZ, topY - SinkSlabThickness, null, visual) == null) // ไม่มีโมเดลเนิน
            {
                Prim(PrimitiveType.Cylinder, "Slab", visual, new Vector3(0f, -SinkSlabThickness * 0.5f, 0f), // ทรงกระบอกแทน
                    new Vector3(sizeX, SinkSlabThickness * 0.5f, sizeZ), m.Pillar); // ขนาดแผ่น
            }

            root.AddComponent<RideableSurface>(); // ให้ยืนบนได้
            var sinking = root.AddComponent<SinkingPlatform>(); // สคริปต์แผ่นจม
            SetFields(sinking, ("sinkSpeed", sinkSpeed), ("riseSpeed", DesertSinkRiseSpeed), ("maxDepth", topY - SandTopY + 3f)); // ความเร็วจม/ลอย และความลึกสุด
            return root; // ส่งกลับ
        }

        // เนินทรายท้ายแผ่นที่ลูกหญ้ากลิ้งข้ามมา (เมตร).
        private const float SlabDuneRise = 1.0f;       // ยอดเนินสูงกว่าผิวแผ่น
        private const float SlabDuneDepth = 5.0f;      // ความยาวตาม Z
        private const float SlabDuneWidth = 4.4f;      // ความกว้างตาม X
        private const float SlabDuneGap = 0.5f;        // ระยะจากท้ายแผ่นถึงตีนเนิน

        /// <summary>
        /// เนินทรายโค้งโผล่จากทรายดูดเลยท้ายแผ่น (<paramref name="farZ"/>, แผ่นวิ่งไป -Z) ยอดสูงกว่าผิวแผ่น
        /// <see cref="SlabDuneRise"/>. ภาพอย่างเดียว: ลูกหญ้าซ่อนหลังมันแล้วกลิ้งข้ามลงแผ่น.
        /// </summary>
        private static void DesertSlabDune(Context c, DesertMats m, string name, float x, float slabTopY, float farZ) // สร้างเนินท้ายแผ่น
        {
            float crestY = slabTopY + SlabDuneRise; // ความสูงยอดเนิน
            float halfHeight = (crestY - SandTopY) + 1f;   // ยาวลงไปใต้ทราย 1 ม.
            Prim(PrimitiveType.Sphere, name, c.Course, new Vector3(x, crestY - halfHeight, farZ + SlabDuneGap + SlabDuneDepth * 0.5f), // ทรงรีเป็นเนิน
                new Vector3(SlabDuneWidth, halfHeight * 2f, SlabDuneDepth), m.Sandstone); // สีเรียบ (palette เป็นลายบนทรงกลม)
        }

        /// <summary>
        /// ลูกหญ้าของแผ่นจม (ไป -Z): เริ่มซ่อนในเนินท้ายแผ่น (<see cref="DesertSlabDune"/>) ข้ามยอดลงแผ่นที่ <paramref name="farZ"/>,
        /// กลิ้งตามแผ่นถึง <paramref name="nearZ"/> แล้วตกจากหัวแผ่นจมลงทรายดูด.
        /// </summary>
        private static void DesertSlabTumbleweed(Context c, DesertMats m, string name, float x, float slabTopY, float farZ, float nearZ, // ตำแหน่งและช่วงแผ่น
            float speed, float restartDelay, float phase, Transform slab) // ความเร็ว เวลาพัก จังหวะ และแผ่นแม่
        {
            float r = TumbleweedRadius; // รัศมีลูก
            float duneZ = farZ + SlabDuneGap + SlabDuneDepth * 0.5f; // Z กลางเนิน
            var points = new List<Vector3> // จุดของเส้นทางกลิ้ง
            {
                new Vector3(x, slabTopY - 1.8f + r, duneZ + 1.2f),            // ซ่อนในหลังเนิน ต่ำกว่ายอด
                new Vector3(x, slabTopY + SlabDuneRise + r, duneZ),           // ข้ามยอดเนิน
                new Vector3(x, slabTopY + 0.35f + r, farZ + 0.3f),            // ลงด้านหน้าเนิน
                new Vector3(x, slabTopY + r, farZ - 0.4f),                    // ขึ้นแผ่น
                new Vector3(x, slabTopY + r, nearZ + 0.3f),                   // กลิ้งตลอดแผ่น
                new Vector3(x, slabTopY + r - 0.5f, nearZ - 0.4f),            // ตกจากหัวแผ่น
                new Vector3(x, SandTopY - r - 0.3f, nearZ - 0.9f),            // จมลงทรายดูด
            };
            Vector3 home = points[0]; // จุดเริ่ม
            Vector3[] waypoints = RelativeWaypoints(points); // waypoint เทียบจุดเริ่ม
            Tumbleweed(c, m, name, home.x, home.y - r, home.z, waypoints[waypoints.Length - 1], speed, restartDelay, phase, slab, waypoints); // สร้างลูกหญ้า
        }

        /// <summary>
        /// ลูกหญ้ากลิ้งตาม <paramref name="travel"/> (เมตรจากจุดเริ่ม ทิศแนวราบใดก็ได้) แล้วเริ่มใหม่หลังพัก
        /// (<see cref="RollingHazard"/>); โดนแล้วผู้เล่นเกิดใหม่. ผูกกับแท่น (แผ่นจม) ให้ขยับตามได้. ถ้ามี
        /// <paramref name="waypoints"/> (เทียบจุดเริ่ม ในพื้นที่ของแม่) จะกลิ้งตามเส้นหักนั้นแทน. ตัวแทน: พุ่มไม้ KayKit ไขว้สามพุ่ม.
        /// </summary>
        private static GameObject Tumbleweed(Context c, DesertMats m, string name, float x, float surfaceY, float z, // ชื่อและตำแหน่งพื้น
            Vector3 travel, float speed, float restartDelay, float phase, Transform parent, Vector3[] waypoints = null) // การเคลื่อนที่ แม่ และ waypoint
        {
            Vector3 center = new Vector3(x, surfaceY + TumbleweedRadius, z); // ศูนย์กลางลูก
            GameObject root = DesertRoot(c, name, center); // จุดแม่ของลูก

            var hit = root.AddComponent<SphereCollider>(); // ทรงกลมชน
            hit.isTrigger = true; // เป็น trigger
            hit.radius = TumbleweedHitRadius; // รัศมีชน
            c.Result.Hazards.Add(root.AddComponent<KillVolume>()); // โดนแล้วตาย เพิ่มเข้ารายการกับดัก

            Transform spin = NewLevelRoot("Spin", root.transform); // กลุ่มภาพที่หมุน

            // Bush_3_A กว้าง ~1 ม. สูง 0.5 ม.; ไขว้สามพุ่มได้ลูกกว้าง ~1.2 ม.
            const float bushScale = 1.2f; // ขนาดพุ่ม
            const float halfHeight = 0.25f * bushScale; // ครึ่งความสูงพุ่ม
            MeshyPropBaker.PropMesh weed = MeshyPropBaker.BakeProp("Desert", "Tumbleweed", MeshyPropBaker.ZUp); // โมเดล Meshy ลูกหญ้า
            GameObject a = weed != null // มีโมเดล Meshy ไหม
                ? MeshyPropBaker.PlaceProp(weed, "Ball", spin, Vector3.down * TumbleweedRadius, Vector3.one * (TumbleweedRadius * 2f)) // ใช้โมเดล Meshy
                : PlaceModel("Bush_3_A", center + Vector3.down * halfHeight, Vector3.zero, Vector3.one * bushScale, null, spin, 5); // ไม่มีก็ใช้พุ่มแห้งสีทอง
            if (weed == null && a == null) // ไม่มีทั้งสองโมเดล
            {
                Prim(PrimitiveType.Sphere, "Ball", spin, Vector3.zero, Vector3.one * (TumbleweedRadius * 2f), m.Dry); // ใช้ทรงกลมแทน
            }
            else if (weed == null) // ใช้พุ่มไม้เป็นตัวแทน
            {
                // ไขว้อีกสองพุ่มรอบพุ่มแรกให้เป็นลูก.
                PlaceModel("Bush_3_A", center + new Vector3(0f, 0f, -halfHeight), new Vector3(90f, 0f, 0f), Vector3.one * bushScale, null, spin, 5); // พุ่มที่สอง
                PlaceModel("Bush_3_A", center + new Vector3(halfHeight, 0f, 0f), new Vector3(0f, 0f, 90f), Vector3.one * bushScale, null, spin, 5); // พุ่มที่สาม
            }

            // กลิ้งไปทิศ d ลูกจะหมุนรอบแกน up x d (ไป -Z: (-1,0,0); ไป +X: (0,0,-1)).
            Vector3 flat = new Vector3(travel.x, 0f, travel.z); // ทิศแนวราบ
            Vector3 rollDirection = flat.sqrMagnitude > 0.0001f ? flat.normalized : Vector3.back; // ทิศกลิ้ง (ค่าเริ่มต้น -Z)
            var roll = root.AddComponent<RollingHazard>(); // สคริปต์กลิ้ง
            SetFields(roll, // ตั้งค่าการกลิ้ง
                ("travel", travel), // ระยะเดินทาง
                ("speed", speed), // ความเร็ว
                ("restartDelaySeconds", restartDelay), // เวลาพัก
                ("phaseSeconds", phase), // เลื่อนจังหวะ
                ("spinVisual", spin), // ส่วนที่หมุน
                ("spinAxis", Vector3.Cross(Vector3.up, rollDirection)), // แกนหมุน
                ("rollRadius", TumbleweedRadius)); // รัศมีกลิ้ง
            // เส้นหัก (แนวในหุบ) ใช้แทน travel; แกนหมุนจะเปลี่ยนตามแต่ละช่วง.
            if (waypoints != null && waypoints.Length > 0) SetFields(roll, ("waypoints", waypoints)); // ใส่ waypoint ถ้ามี

            if (parent != null) root.transform.SetParent(parent, true); // ผูกกับแท่นแม่ให้ขยับตาม
            return root; // ส่งกลับ
        }

        /// <summary>
        /// แพทราย: ก้อนหินทรายสี่เหลี่ยมไถไปมาในทรายดูด (<see cref="PlatformMover"/> แบบ sine รอบจุดเริ่ม) พาผู้เล่นไปด้วย
        /// (<see cref="RideableSurface"/>). ไม่จม. Collider ที่เหยียบคือด้านบน <see cref="DesertFerryColliderDepth"/> ม.
        /// </summary>
        private static GameObject DesertSandFerry(Context c, DesertMats m, string name, float x, float topY, float z, float size, // ชื่อ ตำแหน่ง ขนาด
            Vector3 travel, float periodSeconds, float phaseSeconds) // ระยะเคลื่อนที่ รอบเวลา และจังหวะ
        {
            GameObject root = DesertRoot(c, name, new Vector3(x, topY, z)); // จุดแม่ของแพ
            DesertTopBox(root, new Vector3(size, DesertFerryColliderDepth, size)); // collider แพ

            Transform visual = NewLevelRoot("Visual", root.transform); // กลุ่มภาพ
            DesertBody(c, m, name, visual, x, topY, z, size, SandTopY - 0.4f); // ตัวแพยาวลงใต้ทรายนิดหน่อย

            root.AddComponent<RideableSurface>(); // พาผู้เล่นไปด้วย
            var mover = root.AddComponent<PlatformMover>(); // สคริปต์เคลื่อนที่
            SetFields(mover, ("travel", travel), ("periodSeconds", periodSeconds), ("phaseSeconds", phaseSeconds)); // ระยะ รอบ และจังหวะ
            return root; // ส่งกลับ
        }

        /// <summary>
        /// พายุทราย: กล่อง trigger (<see cref="WindGust"/>) ดันผู้เล่นตามแกน X ขณะพัด (จังหวะเปิด/ปิดตามเวลาจริง) และแสดง
        /// เส้นทรายปลิวเฉพาะตอนพัด (<see cref="StreakDrift"/>) ให้อ่านจังหวะได้ก่อนเดินเข้า. เดินต้านลมได้ (วิ่ง 6).
        /// </summary>
        private static WindGust DesertSandstorm(Context c, DesertMats m, string name, Vector3 center, Vector3 size, Vector3 wind, // ชื่อ ตำแหน่ง ขนาด ลม
            float onSeconds, float offSeconds, float phaseSeconds, int seed) // จังหวะเปิดปิด และ seed สุ่ม
        {
            GameObject root = DesertRoot(c, name, center); // จุดแม่ของโซนพายุ
            var zone = root.AddComponent<BoxCollider>(); // กล่องโซน
            zone.isTrigger = true; // เป็น trigger
            zone.size = size; // ขนาดโซน

            // เส้นทรายวางตามแกน X ไม่เลื่อน X (StreakDrift เลื่อนและวนกลับตาม X).
            GameObject streakRoot = NewLevelRoot("SandStreaks", root.transform).gameObject; // กลุ่มเส้นทราย
            var rng = new System.Random(seed); // ตัวสุ่มคงที่
            float R() => (float)rng.NextDouble(); // สุ่ม 0-1
            for (int i = 0; i < DesertSandstormStreakCount; i++) // สร้างเส้นทรายทีละเส้น
            {
                var position = new Vector3(0f, (R() - 0.5f) * size.y * 0.8f, (R() - 0.5f) * size.z * 0.9f); // ตำแหน่งสุ่มในโซน
                float halfLength = 0.5f + R() * 0.5f; // ครึ่งความยาวสุ่ม
                Prim(PrimitiveType.Cylinder, "Streak", streakRoot.transform, position, new Vector3(0.07f, halfLength, 0.07f), // ทรงกระบอกบาง
                    m.SandStreak, new Vector3(0f, 0f, 90f)); // หมุนให้นอนตามแกน X
            }
            var drift = streakRoot.AddComponent<StreakDrift>(); // สคริปต์เลื่อนเส้นทราย
            SetFields(drift, ("localDirection", new Vector3(wind.x < 0f ? -1f : 1f, 0f, 0f)), ("speed", 13f), ("loopLength", size.x)); // ทิศ ความเร็ว ระยะวน

            var gust = root.AddComponent<WindGust>(); // สคริปต์ลม
            SetFields(gust, ("windVelocity", wind), ("onSeconds", onSeconds), ("offSeconds", offSeconds), // แรงลมและจังหวะ
                ("phaseSeconds", phaseSeconds), ("streaks", drift)); // เลื่อนจังหวะ และเส้นทรายที่ใช้
            return gust; // ส่งกลับ
        }

        // ------------------------------------------------------------------ กระบองเพชร

        private struct CactusArm // ข้อมูลแขนกระบองเพชร
        {
            public float Side, BaseY, Reach, Rise; // ข้าง ความสูงโคน ระยะยื่น ความสูงตั้ง

            public CactusArm(float side, float baseY, float reach, float rise) // สร้างข้อมูลแขน
            {
                Side = side; BaseY = baseY; Reach = reach; Rise = rise; // เก็บค่า
            }
        }

        private struct CactusDesign // แบบของกระบองเพชร
        {
            public string MeshName; // ชื่อ mesh
            public float Height; // ความสูงลำต้น
            public CactusArm[] Arms; // แขนทั้งหมด
        }

        // แบบ 0: สูง สองแขน. แบบ 1: เตี้ย หนึ่งแขน (แขนไป +X; หันด้วย yaw).
        private static readonly CactusDesign[] CactusDesigns = // รายการแบบกระบองเพชร
        {
            new CactusDesign { MeshName = "CactusTall", Height = 2.4f, Arms = new[] { new CactusArm(1f, 1.0f, 0.95f, 0.9f), new CactusArm(-1f, 1.4f, 0.8f, 0.7f) } }, // แบบสูงสองแขน
            new CactusDesign { MeshName = "CactusShort", Height = 1.8f, Arms = new[] { new CactusArm(1f, 0.8f, 0.8f, 0.6f) } }, // แบบเตี้ยหนึ่งแขน
        };

        /// <summary>
        /// กระบองเพชร low-poly: ลำต้นและแขนเป็นร่อง (mesh asset ร่วม flat shaded) มีดอกชมพูที่ปลาย.
        /// ถ้า <paramref name="hazard"/> กล่องชน (เล็กกว่าที่วาดนิดหน่อย) เป็น trigger ให้ผู้เล่นเกิดใหม่; ไม่งั้นเป็นฉาก.
        /// </summary>
        private static GameObject Cactus(Context c, DesertMats m, string name, Transform parent, float x, float groundY, float z, // ชื่อ แม่ ตำแหน่ง
            int design, float scale, float yaw, bool hazard) // แบบ ขนาด มุมหัน และเป็นอันตรายไหม
        {
            CactusDesign d = CactusDesigns[design]; // แบบที่ใช้
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(parent, false); // ใส่ใต้แม่
            root.transform.SetPositionAndRotation(new Vector3(x, groundY, z), Quaternion.Euler(0f, yaw, 0f)); // วางและหัน

            // กระบองเพชร Meshy (มีดอก) ยืดให้เท่าความสูงและช่วงแขนของแบบ ให้กล่องชนตรงกับภาพ; ไม่มีก็ใช้ mesh ที่สร้างเอง.
            MeshyPropBaker.PropMesh model = MeshyPropBaker.BakeProp("Desert", "Cactus", MeshyPropBaker.ZUp); // โมเดล Meshy
            if (model != null) // มีโมเดล Meshy
            {
                float reach = CactusTrunkRadius; // ช่วงกว้างครึ่งหนึ่ง
                foreach (CactusArm arm in d.Arms) reach = Mathf.Max(reach, arm.Reach + CactusArmRadius); // หาแขนที่ยื่นไกลสุด
                MeshyPropBaker.PlaceProp(model, "Body", root.transform, Vector3.zero, // วางโมเดล
                    new Vector3(reach * 2f * scale, (d.Height + CactusTrunkRadius) * scale, 0f)); // ขนาดตามแบบ
            }
            else // ใช้ mesh ที่สร้างเอง
            {
                GameObject body = NewLevelRoot("Body", root.transform).gameObject; // วัตถุลำต้น
                body.transform.localScale = Vector3.one * scale; // ขนาด
                body.AddComponent<MeshFilter>().sharedMesh = CactusMesh(d); // ใส่ mesh
                var meshRenderer = body.AddComponent<MeshRenderer>(); // renderer
                meshRenderer.sharedMaterial = m.Cactus; // สีเขียว
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off; // ไม่ทอดเงา

                AddCactusFlower(root.transform, m, new Vector3(0f, (d.Height + CactusTrunkRadius * 0.55f) * scale, 0f), 0.5f * scale); // ดอกบนยอด
                foreach (CactusArm arm in d.Arms) // ดอกที่ปลายแขน
                {
                    AddCactusFlower(root.transform, m, // ดอกเล็ก
                        new Vector3(arm.Side * arm.Reach * scale, (arm.BaseY + arm.Rise + CactusArmRadius * 0.55f) * scale, 0f), 0.32f * scale); // ตำแหน่งปลายแขน
                }
            }
            if (!hazard) return root; // เป็นฉากก็จบ

            // กล่องชน เล็กกว่าที่วาดนิดหน่อย.
            var trunk = root.AddComponent<CapsuleCollider>(); // แคปซูลลำต้น
            trunk.isTrigger = true; // เป็น trigger
            trunk.direction = 1; // แนวตั้ง (แกน Y)
            trunk.radius = (CactusTrunkRadius - CactusHitInset) * scale; // รัศมีชน
            trunk.height = (d.Height + 0.2f) * scale; // ความสูงชน
            trunk.center = new Vector3(0f, trunk.height * 0.5f, 0f); // ตั้งบนพื้น
            float armHit = (CactusArmRadius - CactusHitInset) * 2f * scale; // ความหนากล่องแขน
            foreach (CactusArm arm in d.Arms) // กล่องชนของแต่ละแขน
            {
                var across = root.AddComponent<BoxCollider>(); // ช่วงแขนแนวนอน
                across.isTrigger = true; // เป็น trigger
                across.size = new Vector3(arm.Reach * scale, armHit, armHit); // ขนาด
                across.center = new Vector3(arm.Side * arm.Reach * 0.5f * scale, arm.BaseY * scale, 0f); // ตำแหน่ง

                var up = root.AddComponent<BoxCollider>(); // ช่วงแขนแนวตั้ง
                up.isTrigger = true; // เป็น trigger
                up.size = new Vector3(armHit, (arm.Rise + CactusArmRadius) * scale, armHit); // ขนาด
                up.center = new Vector3(arm.Side * arm.Reach * scale, (arm.BaseY + (arm.Rise + CactusArmRadius) * 0.5f) * scale, 0f); // ตำแหน่ง
            }
            c.Result.Hazards.Add(root.AddComponent<KillVolume>()); // โดนแล้วตาย เพิ่มเข้ารายการกับดัก
            return root; // ส่งกลับ
        }

        private static void AddCactusFlower(Transform parent, DesertMats m, Vector3 position, float size) // สร้างดอกกระบองเพชร
        {
            Prim(PrimitiveType.Cylinder, "FlowerPetals", parent, position, new Vector3(size, 0.05f * size, size), m.Flower); // กลีบดอก
            Prim(PrimitiveType.Cylinder, "FlowerCenter", parent, position + new Vector3(0f, 0.04f * size, 0f), // เกสร
                new Vector3(size * 0.4f, 0.04f * size, size * 0.4f), m.FlowerCenter); // ขนาดเกสร
        }

        /// <summary>
        /// mesh กระบองเพชรของแบบหนึ่ง: ลำต้น 8 เหลี่ยมเป็นร่อง ยอดแหลม และแขน (ท่อแนวนอน + ท่อแนวตั้ง).
        /// Flat shaded ไม่ใช้ vertex ร่วม. บันทึกเป็น asset ครั้งเดียว.
        /// </summary>
        private static Mesh CactusMesh(CactusDesign design) // หา/สร้าง mesh กระบองเพชร
        {
            string path = DesertArtFolder + "/" + design.MeshName + ".asset"; // path ไฟล์ mesh
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path); // โหลดของเดิม
            if (existing != null) return existing; // มีแล้วใช้เลย

            var vertices = new List<Vector3>(); // จุดยอด
            var triangles = new List<int>(); // สามเหลี่ยม
            AddTube(vertices, triangles, Vector3.zero, new Vector3(0f, design.Height, 0f), CactusTrunkRadius, CactusTrunkRadius * 0.92f, false, true); // ลำต้นมียอดแหลม
            foreach (CactusArm arm in design.Arms) // ทีละแขน
            {
                float tipX = arm.Side * arm.Reach; // X ปลายแขน
                AddTube(vertices, triangles, new Vector3(0f, arm.BaseY, 0f), new Vector3(tipX, arm.BaseY, 0f), CactusArmRadius, CactusArmRadius, false, false); // ท่อแนวนอน
                AddTube(vertices, triangles, new Vector3(tipX, arm.BaseY - CactusArmRadius, 0f), new Vector3(tipX, arm.BaseY + arm.Rise, 0f), // ท่อแนวตั้ง
                    CactusArmRadius, CactusArmRadius * 0.92f, true, true); // ปิดทั้งสองปลาย
            }

            var mesh = new Mesh { name = design.MeshName }; // mesh ใหม่
            mesh.SetVertices(vertices); // ใส่จุดยอด
            mesh.SetTriangles(triangles, 0); // ใส่สามเหลี่ยม
            mesh.RecalculateNormals(); // คำนวณ normal
            mesh.RecalculateBounds(); // คำนวณขอบเขต
            EnsureDesertFolder(); // เตรียมโฟลเดอร์
            AssetDatabase.CreateAsset(mesh, path); // บันทึกเป็น asset
            return mesh; // ส่งกลับ
        }

        private static void EnsureDesertFolder() // สร้างโฟลเดอร์งานศิลป์ทะเลทรายถ้ายังไม่มี
        {
            if (!AssetDatabase.IsValidFolder("Assets/Art")) AssetDatabase.CreateFolder("Assets", "Art"); // โฟลเดอร์ Art
            if (!AssetDatabase.IsValidFolder("Assets/Art/Props")) AssetDatabase.CreateFolder("Assets/Art", "Props"); // โฟลเดอร์ Props
            if (!AssetDatabase.IsValidFolder(DesertArtFolder)) AssetDatabase.CreateFolder("Assets/Art/Props", "Desert"); // โฟลเดอร์ Desert
        }

        /// <summary>ท่อ 8 เหลี่ยมเป็นร่องจาก <paramref name="a"/> ถึง <paramref name="b"/> ปิดปลายด้วยยอดแหลมได้ทั้งสองข้าง.</summary>
        private static void AddTube(List<Vector3> vertices, List<int> triangles, Vector3 a, Vector3 b, float radiusA, float radiusB, bool capStart, bool capEnd) // สร้างท่อ
        {
            const int sides = 8; // จำนวนเหลี่ยม
            Vector3 axis = (b - a).normalized; // แกนท่อ
            Vector3 reference = Mathf.Abs(axis.y) < 0.99f ? Vector3.up : Vector3.right; // แกนอ้างอิงที่ไม่ขนาน
            Vector3 u = Vector3.Cross(axis, reference).normalized; // แกนตั้งฉากที่ 1
            Vector3 w = Vector3.Cross(axis, u); // แกนตั้งฉากที่ 2

            var ringA = new Vector3[sides]; // วงต้นท่อ
            var ringB = new Vector3[sides]; // วงปลายท่อ
            for (int j = 0; j < sides; j++) // ทีละเหลี่ยม
            {
                float angle = j * Mathf.PI * 2f / sides; // มุมรอบท่อ
                float rib = j % 2 == 0 ? 1f : 0.8f; // รัศมีสลับ = ร่อง
                Vector3 dir = u * Mathf.Cos(angle) + w * Mathf.Sin(angle); // ทิศออกจากแกน
                ringA[j] = a + dir * radiusA * rib; // จุดวงต้น
                ringB[j] = b + dir * radiusB * rib; // จุดวงปลาย
            }

            Vector3 apexEnd = b + axis * radiusB * 0.7f; // ยอดแหลมปลาย
            Vector3 apexStart = a - axis * radiusA * 0.7f; // ยอดแหลมต้น
            for (int j = 0; j < sides; j++) // สร้างผิวทีละเหลี่ยม
            {
                int k = (j + 1) % sides; // เหลี่ยมถัดไป
                AddOutwardTriangle(vertices, triangles, ringA[j], ringB[j], ringB[k], a, axis); // ผิวข้างครึ่งแรก
                AddOutwardTriangle(vertices, triangles, ringA[j], ringB[k], ringA[k], a, axis); // ผิวข้างครึ่งหลัง
                if (capEnd) AddOutwardTriangle(vertices, triangles, ringB[j], apexEnd, ringB[k], a, axis); // ฝาปลาย
                if (capStart) AddOutwardTriangle(vertices, triangles, ringA[j], apexStart, ringA[k], a, axis); // ฝาต้น
            }
        }

        /// <summary>เพิ่มสามเหลี่ยมหนึ่งรูป (vertex ของตัวเอง, flat shading) กลับด้านถ้าจำเป็นให้หันออกจากแกน.</summary>
        private static void AddOutwardTriangle(List<Vector3> vertices, List<int> triangles, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 axisOrigin, Vector3 axis) // เพิ่มสามเหลี่ยมหันออก
        {
            Vector3 centroid = (p0 + p1 + p2) / 3f; // จุดกลางสามเหลี่ยม
            Vector3 onAxis = axisOrigin + axis * Vector3.Dot(centroid - axisOrigin, axis); // จุดบนแกนที่ใกล้สุด
            Vector3 normal = Vector3.Cross(p1 - p0, p2 - p0); // normal ของสามเหลี่ยม
            if (Vector3.Dot(normal, centroid - onAxis) < 0f) (p1, p2) = (p2, p1); // หันเข้าก็สลับจุด
            int i = vertices.Count; // ดัชนีเริ่ม
            vertices.Add(p0); vertices.Add(p1); vertices.Add(p2); // เพิ่มจุดยอด
            triangles.Add(i); triangles.Add(i + 1); triangles.Add(i + 2); // เพิ่มสามเหลี่ยม
        }

        // ------------------------------------------------------------------ ทรายดูด ซุ้มหิน และฉาก

        /// <summary>ทรายดูดเป็นระลอกสีทองเหนือพื้นตายนิดหน่อย: mesh คลื่น flat shaded (สร้างครั้งเดียว). ภาพอย่างเดียว.</summary>
        private static void QuicksandSurface(Context c, DesertMats m) // วาดผิวทรายดูด
        {
            Mesh mesh = QuicksandMesh(); // mesh ระลอกทราย
            GameObject go = NewLevelRoot("QuicksandRipples", c.Scenery).gameObject; // วัตถุใต้ Scenery
            go.transform.position = new Vector3(0f, SandTopY + 0.05f, 0f); // สูงกว่าผิวทรายนิดหน่อย
            go.AddComponent<MeshFilter>().sharedMesh = mesh; // ใส่ mesh
            var meshRenderer = go.AddComponent<MeshRenderer>(); // renderer
            meshRenderer.sharedMaterial = m.Sand; // วัสดุทราย
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off; // ไม่ทอดเงา
        }

        private static Mesh QuicksandMesh() // หา/สร้าง mesh ระลอกทราย
        {
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(QuicksandMeshPath); // โหลดของเดิม
            if (existing != null) return existing; // มีแล้วใช้เลย

            const float cell = 2f, xMin = -36f, zMin = -10f; // ขนาดช่องและมุมเริ่ม
            const int cellsX = 36, cellsZ = 70; // จำนวนช่อง
            var vertices = new List<Vector3>(cellsX * cellsZ * 6); // จุดยอด
            var triangles = new List<int>(cellsX * cellsZ * 6); // สามเหลี่ยม
            for (int i = 0; i < cellsX; i++) // ทีละแถว X
            {
                for (int k = 0; k < cellsZ; k++) // ทีละแถว Z
                {
                    float x0 = xMin + i * cell, x1 = x0 + cell, z0 = zMin + k * cell, z1 = z0 + cell; // มุมของช่อง
                    Vector3 p00 = new Vector3(x0, SandRipple(x0, z0), z0); // มุมซ้ายล่าง
                    Vector3 p10 = new Vector3(x1, SandRipple(x1, z0), z0); // มุมขวาล่าง
                    Vector3 p01 = new Vector3(x0, SandRipple(x0, z1), z1); // มุมซ้ายบน
                    Vector3 p11 = new Vector3(x1, SandRipple(x1, z1), z1); // มุมขวาบน
                    int b = vertices.Count; // ดัชนีเริ่ม
                    vertices.Add(p00); vertices.Add(p01); vertices.Add(p11); // สามเหลี่ยมแรก
                    vertices.Add(p00); vertices.Add(p11); vertices.Add(p10); // สามเหลี่ยมที่สอง
                    for (int n = 0; n < 6; n++) triangles.Add(b + n); // ดัชนีทั้งหกจุด
                }
            }

            var mesh = new Mesh { name = "QuicksandRipples" }; // mesh ใหม่
            mesh.indexFormat = vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16; // จุดเยอะใช้ดัชนี 32 บิต
            mesh.SetVertices(vertices); // ใส่จุดยอด
            mesh.SetTriangles(triangles, 0); // ใส่สามเหลี่ยม
            mesh.RecalculateNormals(); // ไม่ใช้จุดร่วม = flat shaded
            mesh.RecalculateBounds(); // คำนวณขอบเขต
            EnsureDesertFolder(); // เตรียมโฟลเดอร์
            AssetDatabase.CreateAsset(mesh, QuicksandMeshPath); // บันทึกเป็น asset
            return mesh; // ส่งกลับ
        }

        /// <summary>ความสูงระลอกทรายที่จุดหนึ่ง (ประมาณ +-0.09 ม.).</summary>
        private static float SandRipple(float x, float z) => // ความสูงระลอก
            0.06f * (Mathf.Sin(z * 1.15f + Mathf.Sin(x * 0.3f) * 1.8f) + 0.5f * Mathf.Sin(x * 0.45f + z * 0.3f)); // คลื่น sine สองชั้น

        /// <summary>
        /// ซุ้มหินธรรมชาติจากหิน KayKit (หินสูงสองก้อนกับหินพาดกว้าง สีหินแดง): ภาพอย่างเดียว.
        /// <paramref name="halfSpan"/> คือครึ่งความกว้างช่อง, <paramref name="height"/> คือความสูงเสาเหนือทราย.
        /// </summary>
        private static void RockArch(Context c, DesertMats m, float centerX, float z, float halfSpan, float height) // สร้างซุ้มหิน
        {
            float baseY = SandTopY - 0.4f; // ฐานจมใต้ทรายนิดหน่อย
            for (int s = -1; s <= 1; s += 2) // เสาซ้ายและขวา
            {
                PlaceModel("Rock_4_H", new Vector3(centerX + s * halfSpan, baseY, z), new Vector3(0f, s > 0 ? 20f : 200f, 0f), // หินสูงเป็นเสา
                    new Vector3(2.6f, (height + 0.4f) / 3.7f, 2.6f), m.RedRock, c.Scenery); // ยืดให้ได้ความสูง
            }
            // Rock_1_K กว้าง ~3.7 ม. สูง 3.6 ม.: ยืดพาดช่องแล้วจมลงบนยอดเสา.
            float capWidth = halfSpan * 2f + 4f; // ความกว้างหินพาด
            PlaceModel("Rock_1_K", new Vector3(centerX, baseY + height - 1.4f, z), Vector3.zero, // หินพาดด้านบน
                new Vector3(capWidth / 3.7f, 0.9f, 2.0f), m.RedRock, c.Scenery); // ขนาดหินพาด
        }

        /// <summary>
        /// เนินทรายและหน้าผาแดงสองข้าง มีต้นไม้แห้ง พุ่มไม้ และกระบองเพชรประดับบนเนิน
        /// (ภาพอย่างเดียว ไม่มีเงา). ผลเหมือนเดิมทุกครั้งสำหรับ <paramref name="seed"/> เดียวกัน.
        /// </summary>
        private static void DesertScenery(Context c, DesertMats m, float zMin, float zMax, int seed) // สร้างฉากทะเลทราย
        {
            var rng = new System.Random(seed); // ตัวสุ่มคงที่
            float R() => (float)rng.NextDouble(); // สุ่ม 0-1
            string[] trees = { "Tree_Bare_1_A", "Tree_Bare_1_B", "Tree_Bare_2_A", "Tree_Bare_2_B" }; // ต้นไม้แห้ง
            string[] cliffs = { "Rock_1_J", "Rock_1_K", "Rock_1_L", "Rock_1_M", "Rock_5_H" }; // หินหน้าผา
            string[] boulders = { "Rock_5_G", "Rock_5_F", "Rock_5_E", "Rock_1_H", "Rock_1_I" }; // ก้อนหินใหญ่

            for (float z = zMin; z <= zMax; z += 16f) // ทุก 16 ม. ตามทาง
            {
                for (int s = 0; s < 2; s++) // สองข้างทาง
                {
                    float side = s == 0 ? -1f : 1f; // ซ้ายหรือขวา

                    // เนินทราย: ขอบในที่ |x| >= 19 ไม่ทับทางลับ (|x| ถึง 17.4).
                    float sizeX = 14f + R() * 8f; // ความกว้างเนิน
                    float sizeZ = 14f + R() * 4f; // ความยาวเนิน
                    float topY = 1.0f + R() * 3.5f; // ความสูงเนิน
                    float cx = side * (19f + sizeX * 0.5f + R() * 4f); // X กลางเนิน
                    float cz = z + R() * 4f; // Z กลางเนิน
                    // ชุดสีทรายทอง KayKit เดียวกับแท่น (PadColorSet 5) ไม่ย้อม.
                    GrassIsland(c, "Dune_" + (side < 0f ? "L_" : "R_") + z, cx, topY, cz, sizeX, sizeZ, SandTopY - 1f, null, c.Scenery); // วางเนิน

                    // สิ่งมีชีวิตแห้ง ๆ บนเนิน.
                    PlaceModel(trees[rng.Next(trees.Length)], // ต้นไม้แห้งสุ่มแบบ
                        new Vector3(cx + (R() - 0.5f) * sizeX * 0.6f, topY, cz + (R() - 0.5f) * sizeZ * 0.6f), // ตำแหน่งสุ่มบนเนิน
                        new Vector3(0f, R() * 360f, 0f), Vector3.one * (1.2f + R() * 0.6f), null, c.Scenery); // มุมและขนาดสุ่ม สีไม้เดิม
                    for (int i = 0; i < 2; i++) // พุ่มไม้สองพุ่ม
                    {
                        PlaceModel("Bush_3_A", // พุ่มไม้
                            new Vector3(cx + (R() - 0.5f) * sizeX * 0.7f, topY, cz + (R() - 0.5f) * sizeZ * 0.7f), // ตำแหน่งสุ่มบนเนิน
                            new Vector3(0f, R() * 360f, 0f), Vector3.one * (1.2f + R() * 0.8f), null, c.Scenery, 5); // พุ่มแห้งสีทอง
                    }
                    Cactus(c, m, "DecorCactus", c.Scenery, cx + (R() - 0.5f) * sizeX * 0.5f, topY, cz + (R() - 0.5f) * sizeZ * 0.5f, // กระบองเพชรประดับ
                        rng.Next(2), 1.2f + R() * 0.6f, R() * 360f, false); // แบบ ขนาด มุมสุ่ม ไม่อันตราย

                    // หน้าผาแดงหลังเนิน.
                    PlaceModel(cliffs[rng.Next(cliffs.Length)], // หินหน้าผาสุ่มแบบ
                        new Vector3(side * (38f + R() * 8f), SandTopY - 2f, z + R() * 6f), // ตำแหน่งไกลจากทาง
                        new Vector3(0f, R() * 360f, 0f), Vector3.one * (4.5f + R() * 1.5f), m.RedRock, c.Scenery); // มุม ขนาด สีหินแดง

                    // ก้อนหินจมทรายครึ่งก้อนข้างทาง.
                    PlaceModel(boulders[rng.Next(boulders.Length)], // ก้อนหินสุ่มแบบ
                        new Vector3(side * (8f + R() * 4f), SandTopY - 0.5f, z + R() * 8f), // ตำแหน่งใกล้ทาง
                        new Vector3(0f, R() * 360f, 0f), Vector3.one * (2.0f + R() * 1.0f), m.RedRock, c.Scenery); // มุม ขนาด สีหินแดง
                }
            }
        }
    }
}
#endif

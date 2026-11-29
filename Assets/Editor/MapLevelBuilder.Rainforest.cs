#if UNITY_EDITOR
using System; // namespace ระบบพื้นฐาน
using UnityEditor; // API ฝั่ง Editor (AssetDatabase ฯลฯ)
using UnityEngine; // API หลักของ Unity
using WeatherForSale.Obby; // ใช้ component สิ่งกีดขวางของ obby

namespace WeatherForSale.EditorTools // กลุ่มเครื่องมือ Editor
{
    /// <summary>
    /// ด่านป่าฝน (story 004): ด่าน 1 "Mushroom Path" (ทางเห็ดเด้ง: เห็ดเฉพาะช่วงแรก แล้วใบไม้ยักษ์ห้อย แล้วหินมอสแคบและหินลอยขึ้นลง)
    /// และด่าน 2 "Logs and Vines" (ท่อนไม้กับเถาวัลย์). เส้นทางวิ่งตาม +Z จากแท่นเริ่มที่จุดกำเนิด.
    /// Rainbell และเถาวัลย์ห้อยลงจากเรือนยอด (ไม่มีลำต้นบนเส้นทาง). ทุกช่วงผสมกลไกสองอย่างขึ้นไป, แท่นปลอดภัยเล็ก
    /// และ checkpoint อยู่หลังส่วนที่ยากที่สุดของแต่ละช่วง.
    /// ระยะกระโดด (moveSpeed 6, jumpSpeed 9, gravity 25, ลอย 0.72 วินาที): ราบ ~4.3 m, ขึ้น 0.5 m ~3.9 m,
    /// ขึ้น 0.85 m ~3.6 m, ลง 1.2 m ~5 m. ช่องทางหลัก 1.9 - 2.9 m, ขึ้นไม่เกิน 0.85 m ยกเว้นจากเห็ดเด้ง
    /// (ดีด 15 m/s: สูงสุด 4.5 m, ลอย 1.2 วินาที, ไปข้างหน้า ~5.7 m). ทางลับไป Shard แท่นเล็กกว่าและช่อง 2.6 - 3.3 m จึงยากกว่า.
    /// </summary>
    internal static partial class MapLevelBuilder // ตัวสร้างด่าน (ส่วนป่าฝน)
    {
        // ---- ค่าจัดวางด่าน (เมตร / วินาที); ค่าตอนเล่นอยู่ใน field ของ component สิ่งกีดขวาง

        /// <summary>ผิวน้ำ (บนสุดของแผ่นตาย). เห็ดลอยเหนือมัน 1.5 - 3 m.</summary>
        private const float RiverTopY = -2.5f; // ความสูงผิวแม่น้ำ

        /// <summary>ความกว้างโมเดลหัว Rainbell ที่แกว่ง (ทรงกลมโดนคือ BellHitRadius).</summary>
        private const float RainbellHeadWidth = 1.15f; // ขนาดหัว Rainbell
        /// <summary>ความกว้างต้น Rainbell ที่ขึ้นริมตลิ่ง (ตกแต่งเท่านั้น).</summary>
        private const float RainbellPlantWidth = 1.8f; // ขนาดต้น Rainbell ริมตลิ่ง

        // ---- Rainbell ที่แกว่ง (แกว่งซ้ายขวาขวางทางทั้งหมด)
        /// <summary>ความยาวก้านจากจุดหมุนถึงดอก.</summary>
        private const float BellStemLength = 3.5f; // ความยาวก้านดอก
        /// <summary>ศูนย์กลางทรงกลมโดนอยู่ต่ำกว่าจุดกำเนิดดอกเท่านี้ (หัว Meshy ห้อยต่ำ).</summary>
        private const float BellHitDrop = 0.1f; // ระยะเลื่อนลงของทรงกลมโดน
        /// <summary>ความสูงศูนย์กลางทรงกลมโดนเหนือพื้นที่เฝ้า: คลุม 0.18 - 1.42 m, Sam สูง 1.4 m.</summary>
        private const float BellHitHeightOverFloor = 0.8f; // ความสูงทรงกลมโดนเหนือพื้น
        /// <summary>มุมแกว่งด่าน 1: 45 องศา กวาดข้างละ 2.5 m.</summary>
        private const float BellSwingDegrees = 45f; // มุมแกว่งด่าน 1
        /// <summary>ด่าน 1 ดอกที่ขวางการลอยจากเห็ดเด้งแรก (ผ่านกลางทุก 1.1 วินาที).</summary>
        private const float BounceBellPeriod = 2.2f; // คาบแกว่งดอกช่วงใบไม้
        /// <summary>ด่าน 1 ดอกเหนือหินช่วง C2 (ผ่านกลางทุก 1.2 วินาที).</summary>
        private const float CapBellPeriod = 2.4f; // คาบแกว่งดอกช่วงหิน
        /// <summary>ด่าน 1 ดอกขวางการกระโดดสุดท้ายเข้าเส้นชัย (ผ่านกลางทุก 1.0 วินาที).</summary>
        private const float FinishBellPeriod = 2.0f; // คาบแกว่งดอกก่อนเส้นชัย
        /// <summary>มุมแกว่งด่าน 2: 40 องศา กวาดข้างละ 2.25 m.</summary>
        private const float LogsLevelBellSwingDegrees = 40f; // มุมแกว่งด่าน 2
        /// <summary>ด่าน 2 ดอกเหนือท่อนไม้ที่สาม (ผ่านกลางทุก 1.5 วินาที).</summary>
        private const float LogBellPeriod = 5.0f; // คาบแกว่งดอกช่วงท่อนไม้ (ช้าลง)
        /// <summary>ด่าน 2 ดอกขวางการปีนระหว่างกิ่ง 4 กับ 5 (ผ่านกลางทุก 1.2 วินาที).</summary>
        private const float ClimbBellPeriod = 2.4f; // คาบแกว่งดอกช่วงปีน
        /// <summary>ด่าน 2 ความสูงจุดโดนของดอกช่วงปีนเหนือกิ่งก่อนหน้า (ขวางวิถีกระโดด).</summary>
        private const float ClimbBellHeightOverBranch = 1.2f; // ความสูงดอกเหนือกิ่ง

        // ---- ด่าน 1 ช่วง B: ใบไม้ยักษ์ห้อย (x, top, z); ยุบลงเมื่อยืน
        private static readonly (float x, float top, float z)[] LeafSteps = // ตำแหน่งใบไม้แต่ละใบ
        {
            (0f, 5.0f, 43.4f), (1.3f, 5.5f, 47.8f), (-1.3f, 6.0f, 52.2f), (0.6f, 6.4f, 56.6f), // ใบ 1-4
        };
        private const float LeafSize = 2.6f; // ความกว้างใบ (เดินได้ 2.2 m)
        private const float LeafSinkSpeed = 0.9f; // ความเร็วยุบตอนยืน (m/s)
        private const float LeafRiseSpeed = 1.2f; // ความเร็วเด้งกลับ (m/s)
        private const float LeafMaxDroop = 1.6f; // ยุบลึกสุด (เมตร)

        // ---- ด่าน 1 ช่วง C: หินมอสแคบ (x, top, z) แล้วหินลอยขึ้นไปเส้นชัย
        private static readonly (float x, float top, float z)[] StoneSteps = // ตำแหน่งหินแต่ละก้อน
        {
            (1.4f, 7.0f, 67.0f), (-0.6f, 7.3f, 70.8f), (1.2f, 7.6f, 74.6f), (-0.4f, 7.9f, 78.4f), (1.0f, 8.2f, 82.6f), // หิน 1-5
        };
        private const float StoneSize = 1.8f; // ขนาดหิน
        private const float ElevatorSize = 2.2f; // ขนาดหินลอย
        private const float ElevatorMidTop = 9.2f; // ความสูงกลางของหินลอย (ขึ้นลง 7.8 - 10.6, เส้นชัย 10.2)
        private const float ElevatorTravel = 1.4f; // ระยะขึ้นลงของหินลอย
        private const float ElevatorPeriod = 4.4f; // คาบขึ้นลงของหินลอย

        /// <summary>ทางลับด่าน 1: ขนาดใบไม้/หิน (เดินได้ 1.4 m).</summary>
        private const float SecretLeafSize = 1.8f; // ขนาดใบทางลับ
        /// <summary>ทางลับด่าน 1: ระยะขึ้นลงของหินมอสจากกึ่งกลาง.</summary>
        private const float SecretStoneTravel = 0.6f; // ระยะขึ้นลงหินทางลับ
        /// <summary>ทางลับด่าน 1: เวลาขึ้นลงหนึ่งรอบของหินมอส.</summary>
        private const float SecretStonePeriod = 3.2f; // คาบหินทางลับ

        // ---- ด่าน 2 เถาวัลย์ต่อกันสามเส้น ไม่มีที่ลงระหว่างกัน. เส้นติดกันแกว่งสวนกัน (ห่างครึ่งคาบ)
        // ปลายสุดของเส้นหนึ่งพบปลายใกล้ของเส้นถัดไปห่าง 2.4 m: กระโดดในช่วง ~0.6 วินาทีสุดท้ายก่อนนั้น
        private const float VineLength = 6.0f; // ความยาวเชือก (แกว่งไปข้างละ 3.18 m)
        private const float VineSwingDegrees = 32f; // มุมแกว่งเถาวัลย์
        private const float VinePeriod = 3.6f; // คาบแกว่งไปกลับ (เท่ากันทั้งสามเส้น)
        private const float VineExtremeTopY = 0.7f; // ความสูงที่เหยียบตอนปลายแกว่ง (ตรงกลางต่ำลง 0.9 m)

        // ---- ด่าน 2 ปีนต้นไม้: เจ็ดกิ่งบนต้นแยกกัน ซิกแซกซ้ายขวา
        private const int ClimbBranches = 7; // จำนวนกิ่งปีน
        private const float ClimbRise = 0.85f; // แต่ละกิ่งสูงกว่าก่อนหน้าเท่านี้
        private const float ClimbStartZ = 60.4f; // กิ่งแรก (Checkpoint_2 จบที่ z 58.4)
        private const float ClimbSpacingZ = 2.3f; // ระยะห่างกิ่งตามแกน Z
        private const int ClimbBellBranch = 3; // Rainbell แกว่งระหว่างกิ่งนี้ (index) กับกิ่งถัดไป
        private const float ClimbBellSpacingZ = 3.0f; // ช่องกว้างขึ้นตรงนั้น ให้คนรอบนกิ่งพ้นดอก
        private const float ClimbBranchWidth = 0.9f; // ความกว้างกิ่ง (collider ลึก 0.72 m ต้องลงแม่น)
        private const float ClimbBranchX = 1.3f; // กึ่งกลางกิ่ง ซ้ายหรือขวาของเส้นทาง
        private const float ClimbTrunkX = 3.3f; // ลำต้น อยู่นอกเส้นทาง
        private const float ClimbCrownWidth = 3.4f; // ความกว้างพุ่มบนยอดต้นปีน

        /// <summary>กิ่งปีนที่ผุ (หักหลังยืนนาน RottenBranchStandSeconds).</summary>
        private static readonly bool[] ClimbRotten = { false, true, true, false, true, true, false }; // กิ่งไหนผุ

        /// <summary>
        /// ด่าน 2 เลนท่อนไม้เปิด: ท่อนไม้ขวางแม่น้ำที่ลอยไปมาด้านข้าง (PlatformMover) ด้วยความเร็วและทิศต่างกัน
        /// ขณะกลิ้ง (RollingSurface ดันผู้ขี่ตาม Z). driftX / driftPeriod คือการแกว่งข้าง; roll* คือแรงดันผิว.
        /// </summary>
        private static readonly (float z, float driftX, float driftPeriod, float driftPhase, float rollPeak, float rollPeriod, float rollPhase)[] RainforestLogLane = // ค่าท่อนไม้แต่ละท่อน
        {
            (5.6f, 2.0f, 4.4f, 0.0f, 2.0f, 3.4f, 0.0f), // ท่อน 1
            (8.9f, 2.4f, 3.6f, 1.8f, 2.4f, 3.0f, 1.5f), // ท่อน 2
            (12.2f, 1.8f, 5.2f, 0.7f, 2.6f, 2.8f, 0.4f), // ท่อน 3 (Rainbell แกว่งเหนือท่อนนี้)
            (15.5f, 2.6f, 4.0f, 2.0f, 2.2f, 3.6f, 2.2f), // ท่อน 4
            (18.8f, 2.2f, 3.2f, 0.4f, 2.8f, 2.6f, 1.0f), // ท่อน 5
        };

        // ตลิ่งหญ้าสองข้างแม่น้ำ ใต้ต้นไม้และหน้าผาฉาก (ตกแต่งเท่านั้น)
        private const float BankInnerX = 16.5f; // ขอบในของตลิ่ง (พ้นทางลับที่ถึง x = -16)
        private const float BankWidth = 28f; // ความกว้างตลิ่งออกไปถึงหน้าผา
        private const float BankTopY = -2.1f; // ผิวตลิ่งเหนือแม่น้ำนิดเดียว
        private const float BankBottomY = -6f; // ก้นตลิ่ง

        /// <summary>ก้นเสาหินใต้แท่น (ต่ำกว่าน้ำนิดหน่อย).</summary>
        private const float PillarBottomY = -4f; // ความลึกก้นเสาหิน

        private const float MistDensity = 0.016f; // ความหนาหมอก
        private static readonly Color MistColor = new Color(0.60f, 0.65f, 0.70f); // สีหมอกเทาฝนตก กลืนกับท้องฟ้า

        /// <summary>ความสูงโดมของหมวกเห็ดยักษ์.</summary>
        private const float MushroomCapHeight = 0.8f; // ความสูงหมวกเห็ด

        /// <summary>ด้านของกล่องที่เดินได้ เป็นสัดส่วนของเส้นผ่านศูนย์กลางหมวก (โดมแบนแค่ตรงกลาง).</summary>
        private const float MushroomWalkFraction = 0.74f; // สัดส่วนพื้นที่เดินได้บนหมวก

        private const float MushroomColliderThickness = 0.4f; // ความหนา collider เห็ด
        private const float MushroomStemLength = 1.4f; // ความยาวก้านเห็ด

        /// <summary>ความเร็วดีดขึ้นของเห็ดเด้ง (สูงสุด = v^2 / 2g = 4.5 m ที่ gravity 25).</summary>
        private const float BounceLaunchSpeed = 15f; // แรงดีดเห็ดเด้ง

        /// <summary>วินาทีจากก้าวแรกจนเห็ดถล่ม.</summary>
        private const float MushroomCollapseSeconds = 0.6f; // เวลาก่อนเห็ดถล่ม

        /// <summary>วินาทีที่เห็ดหายก่อนลอยกลับ (สั้น ให้ลองใหม่ไม่ต้องรอนาน).</summary>
        private const float MushroomGoneSeconds = 2.0f; // เวลาที่เห็ดหายไป

        /// <summary>วินาทีที่ยืนบนกิ่งผุได้ (ต่อเนื่อง) ก่อนหัก.</summary>
        private const float RottenBranchStandSeconds = 0.6f; // เวลายืนบนกิ่งผุก่อนหัก

        /// <summary>รัศมีทรงกลมโดนของ Rainbell (ตรงกับ mesh ดอก).</summary>
        private const float BellHitRadius = 0.62f; // รัศมีจุดโดนของดอก

        // ------------------------------------------------------------------ materials

        private enum MushroomKind { Static, Bounce, Collapse } // ชนิดเห็ด: นิ่ง เด้ง ถล่ม

        private sealed class RainforestMats // ชุด material ของป่าฝน
        {
            public readonly Material CapStatic = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_CapStatic", new Color(0.84f, 0.28f, 0.24f)); // หมวกเห็ดนิ่ง สีแดง
            public readonly Material CapBounce = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_CapBounce", new Color(1.00f, 0.62f, 0.12f)); // หมวกเห็ดเด้ง สีส้ม
            public readonly Material CapCollapse = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_CapCollapse", new Color(0.80f, 0.74f, 0.50f)); // หมวกเห็ดถล่ม สีซีด
            public readonly Material Stem = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_Stem", new Color(0.93f, 0.88f, 0.76f)); // ก้านเห็ด
            public readonly Material Spot = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_Spot", new Color(0.98f, 0.95f, 0.88f)); // จุดบนหมวกเห็ด
            public readonly Material Bark = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_Bark", new Color(0.40f, 0.28f, 0.18f)); // เปลือกไม้
            public readonly Material Rotten = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_RottenWood", new Color(0.70f, 0.64f, 0.52f)); // ไม้ผุ
            public readonly Material RotSpot = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_RotSpot", new Color(0.22f, 0.17f, 0.12f)); // จุดผุ
            public readonly Material Log = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_Log", new Color(0.45f, 0.28f, 0.15f)); // เปลือกท่อนไม้ลอย
            public readonly Material LogEnd = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_LogEnd", new Color(0.80f, 0.60f, 0.38f)); // หน้าตัดท่อนไม้
            public readonly Material LogRing = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_LogRing", new Color(0.60f, 0.39f, 0.21f)); // วงปีท่อนไม้
            public readonly Material LogStub = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_LogStub", new Color(0.34f, 0.21f, 0.11f)); // ตอกิ่งบนท่อนไม้
            public readonly Material Vine = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_Vine", new Color(0.24f, 0.60f, 0.26f)); // เถาวัลย์
            public readonly Material Knot = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_VineKnot", new Color(0.45f, 0.32f, 0.20f)); // ปมที่เหยียบ
            public readonly Material Bell = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_RainbellBlue", new Color(0.36f, 0.52f, 0.96f)); // ดอก Rainbell สีฟ้า
            public readonly Material BellRim = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_RainbellRim", new Color(0.80f, 0.86f, 1.00f)); // ขอบดอก Rainbell
            public readonly Material Pillar = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_PillarRock", new Color(0.46f, 0.52f, 0.50f)); // เสาหิน
            public readonly Material Shard = GlowMat("Obby_RF_Shard", new Color(0.62f, 0.22f, 1.00f), 2.2f); // Shard เรืองแสงม่วง
            public readonly Material ModelCapBounce = MushroomVariant("Orange", 0.075f, 1.0f, 1.05f); // โมเดลเห็ดเด้งย้อมส้ม
            public readonly Material ModelCapCollapse = MushroomVariant("Pale", 0.10f, 0.35f, 1.15f); // โมเดลเห็ดถล่มย้อมซีด
            public readonly Material PaletteTree = PaletteMat("Obby_RF_PaletteTree", new Color(0.86f, 1.00f, 0.90f)); // สีต้นไม้ฉาก
            public readonly Material PaletteRock = PaletteMat("Obby_RF_PaletteMossRock", new Color(0.68f, 0.78f, 0.72f)); // สีหินมอสฉาก
        }

        private static void PrepareRainforest(Context c) // ตั้งน้ำและหมอกของป่าฝน
        {
            c.Result.HazardTopY = RiverTopY; // ระดับน้ำที่ตกแล้วตาย
            RenderSettings.fog = true; // เปิดหมอก
            RenderSettings.fogMode = FogMode.ExponentialSquared; // แบบหมอก
            RenderSettings.fogColor = MistColor; // สีหมอก
            RenderSettings.fogDensity = MistDensity; // ความหนาหมอก
        }

        // ------------------------------------------------------------------ level 1: Mushroom Path

        private static void BuildRainforest1(Context c) // สร้างด่าน 1 ทางเห็ด
        {
            var m = new RainforestMats(); // เตรียม material
            PrepareRainforest(c); // ตั้งน้ำและหมอก
            StartIsland(c, 6f, 6f, PillarBottomY); // เกาะจุดเริ่ม

            // A: เห็ดนิ่งหนึ่งดอก แล้วเห็ดถล่มสี่ดอกซิกแซกขึ้น (0.6 วินาที: กระโดดต่อ), เห็ดเด้งดีดขึ้นเห็ดสูงที่ถล่มเหมือนกัน แล้ว checkpoint
            Mushroom(c, m, "Mushroom_A1", 0f, 0.2f, 6.6f, 2.4f, 2.4f, MushroomKind.Static); // เห็ดนิ่งดอกแรก
            for (int i = 0; i < 4; i++) // เห็ดถล่มสี่ดอก
            {
                float side = i % 2 == 0 ? 1f : -1f; // สลับซ้ายขวา
                Mushroom(c, m, "Mushroom_A" + (i + 2) + "_Collapse", side * 1.2f, 0.45f + 0.25f * i, 10.6f + 4.0f * i, // ตำแหน่งสูงขึ้นทีละนิด
                    2.4f, 2.4f, MushroomKind.Collapse); // ขนาดและชนิดถล่ม
            }
            Mushroom(c, m, "Mushroom_A6_Bounce", 0f, 1.2f, 26.8f, 2.8f, 2.8f, MushroomKind.Bounce); // เห็ดเด้ง
            Mushroom(c, m, "Mushroom_A7_HighCollapse", 0f, 4.4f, 32.2f, 2.8f, 2.8f, MushroomKind.Collapse); // เห็ดสูงที่ถล่ม
            AddCheckpoint(c, "Checkpoint_1", 0f, 4.6f, 37.8f, 4f, m.Pillar, PillarBottomY); // checkpoint 1

            // B (ไม่มีเห็ดแล้ว): ใบไม้ยักษ์สี่ใบบนก้านสูง ยุบเมื่อยืน (รอนานจะสูงเกินกระโดด). Rainbell แกว่งขวางใบที่สอง
            for (int i = 0; i < LeafSteps.Length; i++) // สร้างใบไม้ทุกใบ
            {
                (float x, float top, float z) leaf = LeafSteps[i]; // ตำแหน่งใบนี้
                DroopLeaf(c, m, "Leaf_B" + (i + 1), leaf.x, leaf.top, leaf.z, LeafSize); // ใบไม้ห้อย
            }
            RainbellAt(c, m, "Rainbell_B", new Vector3(LeafSteps[1].x, LeafSteps[1].top + BellHitHeightOverFloor, LeafSteps[1].z), // ดอกเหนือใบที่สอง
                BellSwingDegrees, BounceBellPeriod, 0f, 4.7f); // มุม คาบ เฟส ระยะลำต้น
            AddCheckpoint(c, "Checkpoint_2", 0f, 6.8f, 62.3f, 4f, m.Pillar, PillarBottomY); // checkpoint 2

            // C (ความแม่น): เสาหินมอสแคบซิกแซกขึ้น Rainbell ขวางก้อนที่สองและก้อนสุดท้าย แล้วหินลอยขึ้นลงไปเส้นชัย
            for (int i = 0; i < StoneSteps.Length; i++) // สร้างหินทุกก้อน
            {
                (float x, float top, float z) stone = StoneSteps[i]; // ตำแหน่งหินนี้
                Slab(c, "Stone_C" + (i + 1), stone.x, stone.top, stone.z, StoneSize, StoneSize, c.PadMaterial, m.Pillar, PillarBottomY); // แท่นหิน
            }
            RainbellAt(c, m, "Rainbell_C2", new Vector3(StoneSteps[1].x, StoneSteps[1].top + BellHitHeightOverFloor, StoneSteps[1].z), // ดอกเหนือหินที่สอง
                BellSwingDegrees, CapBellPeriod, 0.6f, -4.7f); // มุม คาบ เฟส ระยะลำต้น
            (float x, float top, float z) lastStone = StoneSteps[StoneSteps.Length - 1]; // หินก้อนสุดท้าย
            RainbellAt(c, m, "Rainbell_Finish", new Vector3(lastStone.x, lastStone.top + BellHitHeightOverFloor, lastStone.z), // ดอกเหนือหินสุดท้าย
                BellSwingDegrees, FinishBellPeriod, 0.3f, 4.7f); // มุม คาบ เฟส ระยะลำต้น
            RisingStone(c, m, "Stone_Lift", 0.4f, ElevatorMidTop, 87.4f, ElevatorSize, ElevatorTravel, ElevatorPeriod); // หินลอยขึ้นลง
            AddFinish(c, 0f, 10.2f, 93.0f, 6f, 7f, m.Pillar, PillarBottomY); // เส้นชัย

            // ทางลับจาก checkpoint 1 ไปทาง -X: ใบเล็ก ช่อง 2.4 - 3.3 m สูงขึ้นทีละนิด หินมอสขึ้นลง แล้วใบที่มี Shard
            DroopLeaf(c, m, "Secret_1_Leaf", -5.8f, 4.9f, 38.4f, SecretLeafSize); // ใบลับ 1
            DroopLeaf(c, m, "Secret_2_Leaf", -9.6f, 5.3f, 36.4f, SecretLeafSize); // ใบลับ 2
            RisingStone(c, m, "Secret_3_Stone", -13.2f, 5.6f, 38.4f, SecretLeafSize, SecretStoneTravel, SecretStonePeriod); // หินลับขึ้นลง
            DroopLeaf(c, m, "Secret_4_Leaf", -13.6f, 6.0f, 42.6f, SecretLeafSize); // ใบลับ 4
            AddShard(c, c.MapId, new Vector3(-13.6f, 7.1f, 42.6f), m.Shard, 0.4f, 0.8f); // Shard ลับ

            RainforestScenery(c, m, -12f, 105f, 1001); // ฉากรอบด่าน
        }

        // ------------------------------------------------------------------ level 2: Logs and Vines

        private static void BuildRainforest2(Context c) // สร้างด่าน 2 ท่อนไม้กับเถาวัลย์
        {
            var m = new RainforestMats(); // เตรียม material
            PrepareRainforest(c); // ตั้งน้ำและหมอก
            StartIsland(c, 6f, 6f, PillarBottomY); // เกาะจุดเริ่ม

            // A: ท่อนไม้ห้าท่อนขวางแม่น้ำ ลอยไปมาด้านข้างคนละความเร็ว ขณะกลิ้ง. Rainbell แกว่งเหนือท่อนที่สาม
            for (int i = 0; i < RainforestLogLane.Length; i++) // สร้างท่อนไม้ทุกท่อน
            {
                var log = RainforestLogLane[i]; // ค่าท่อนนี้
                RollingLog(c, m, "Log_" + (i + 1), 0f, 0f, log.z, 3.4f, 1.8f, // ตำแหน่งและขนาด
                    peakSpeed: log.rollPeak, period: log.rollPeriod, phase: log.rollPhase, // การกลิ้ง
                    travel: new Vector3(log.driftX, 0f, 0f), travelPeriod: log.driftPeriod, travelPhase: log.driftPhase); // การลอยข้าง
            }
            RainbellAt(c, m, "Rainbell_LogLane", new Vector3(0f, BellHitHeightOverFloor, RainforestLogLane[2].z), LogsLevelBellSwingDegrees, LogBellPeriod, 0f, 4.7f); // ดอกเหนือท่อนที่สาม
            AddCheckpoint(c, "Checkpoint_1", 0f, 0.4f, 23.6f, 4f, m.Pillar, PillarBottomY); // checkpoint 1

            // B: เถาวัลย์สามเส้นต่อกันไม่มีที่ลง (ติดกันแกว่งสวน). ขึ้นเส้น 1 ปลายใกล้ ไปปลายไกล แล้วกระโดดไปเส้น 2 ตอนมันมาปลายใกล้
            SwingingVine(c, m, "Vine_1", 0f, 31.2f, VineExtremeTopY, VineLength, VineSwingDegrees, VinePeriod, 0f, -4.7f); // เถาวัลย์ 1
            SwingingVine(c, m, "Vine_2", 0f, 39.95f, VineExtremeTopY, VineLength, VineSwingDegrees, VinePeriod, VinePeriod * 0.5f, 4.7f); // เถาวัลย์ 2 (แกว่งสวน)
            SwingingVine(c, m, "Vine_3", 0f, 48.7f, VineExtremeTopY, VineLength, VineSwingDegrees, VinePeriod, 0f, -4.7f); // เถาวัลย์ 3
            const float checkpoint2Top = 0.6f; // ความสูง checkpoint 2
            AddCheckpoint(c, "Checkpoint_2", 0f, checkpoint2Top, 56.4f, 4f, m.Pillar, PillarBottomY); // checkpoint 2

            // C: กระโดดปีนเจ็ดต้น ซิกแซก สูงขึ้น 0.85 m ทุกครั้ง; สี่กิ่งผุ และ Rainbell แกว่งหลังกิ่งที่ 4
            float z = ClimbStartZ, topY = checkpoint2Top; // ตำแหน่ง Z และความสูงปัจจุบัน
            float bellZ = 0f, bellBranchTop = 0f; // ตำแหน่งดอกช่วงปีน
            for (int k = 0; k < ClimbBranches; k++) // สร้างกิ่งทีละกิ่ง
            {
                if (k > 0) z += k == ClimbBellBranch + 1 ? ClimbBellSpacingZ : ClimbSpacingZ; // ขยับไปข้างหน้า (กว้างขึ้นหลังกิ่งดอก)
                topY = checkpoint2Top + ClimbRise * (k + 1); // ความสูงกิ่งนี้
                float side = k % 2 == 0 ? 1f : -1f; // สลับซ้ายขวา
                bool rotten = ClimbRotten[k]; // กิ่งนี้ผุไหม
                ClimbTree(c, m, "ClimbTree_" + (k + 1), side * ClimbTrunkX, z, topY + 2.4f); // ต้นไม้ของกิ่งนี้
                GameObject branch = Branch(c, "Climb_" + (k + 1) + (rotten ? "_Rotten" : ""), new Vector3(side * ClimbBranchX, topY, z), // สร้างกิ่ง
                    side > 0f ? Vector3.left : Vector3.right, 3.0f, ClimbBranchWidth, 0.7f, rotten ? m.Rotten : m.Bark); // ทิศ ขนาด และ material
                if (rotten) MakeRotten(branch, m, topY); // ทำให้กิ่งผุหักได้
                if (k == ClimbBellBranch) // กิ่งที่ดอกแกว่งถัดไป
                {
                    bellZ = z + ClimbBellSpacingZ * 0.5f; // ดอกอยู่กลางช่อง
                    bellBranchTop = topY; // จำความสูงกิ่ง
                }
            }
            RainbellAt(c, m, "Rainbell_Climb", new Vector3(0f, bellBranchTop + ClimbBellHeightOverBranch, bellZ), // ดอกช่วงปีน
                LogsLevelBellSwingDegrees, ClimbBellPeriod, 0f, 5.2f); // มุม คาบ เฟส ระยะลำต้น

            // D: ลงบนกิ่งผุสามกิ่ง (ลง 1.2 m ทีละกิ่ง) แล้วท่อนไม้ลอยข้าง ท่อนไม้กลิ้งเร็ว แล้วดาดฟ้า
            for (int i = 0; i < 3; i++) // กิ่งลงสามกิ่ง
            {
                float side = i % 2 == 0 ? -1f : 1f; // สลับซ้ายขวา
                float descentTop = topY - 1.2f * (i + 1); // ความสูงต่ำลงทีละ 1.2 m
                float descentZ = 77.8f + 2.9f * i; // ตำแหน่ง Z ของกิ่ง
                ClimbTree(c, m, "DescentTree_" + (i + 1), side * ClimbTrunkX, descentZ, descentTop + 2.4f); // ต้นไม้ของกิ่ง
                GameObject branch = Branch(c, "Descent_" + (i + 1) + "_Rotten", new Vector3(side * ClimbBranchX, descentTop, descentZ), // สร้างกิ่ง
                    side > 0f ? Vector3.left : Vector3.right, 3.2f, 1.2f, 0.7f, m.Rotten); // ทิศ ขนาด ไม้ผุ
                MakeRotten(branch, m, descentTop); // ให้กิ่งหักได้
            }
            RollingLog(c, m, "Log_6_Drifting", 0f, 0.4f, 87.3f, 3.4f, 1.8f, peakSpeed: 2.4f, period: 3.0f, phase: 0f, // ท่อนไม้ลอยข้าง
                travel: new Vector3(2.2f, 0f, 0f), travelPeriod: 4.0f, travelPhase: 0f); // ระยะและคาบลอยข้าง
            RollingLog(c, m, "Log_7_Fast", 0f, 0.4f, 90.6f, 3.4f, 1.8f, peakSpeed: 3.6f, period: 2.6f, phase: 1.3f, // ท่อนไม้กลิ้งเร็ว
                travel: new Vector3(0f, 0.08f, 0f), travelPeriod: 2.6f, travelPhase: 1.1f); // กระเพื่อมขึ้นลงเล็กน้อย

            // ดาดฟ้าและพื้นเส้นชัย 9 x 9 พร้อมแท่น: ไม่มีอะไรในระยะ 9 m (ใช้ดูดตรงนั้น)
            Slab(c, "Deck", 0f, 0.6f, 95.5f, 6f, 5f, c.In.PlatformMaterial, m.Pillar, PillarBottomY); // ดาดฟ้า
            AddFinish(c, 0f, 0.6f, 102.5f, 9f, 9f, m.Pillar, PillarBottomY, weatherDais: true); // เส้นชัยพร้อมแท่นอากาศ

            // ทางลับจากกิ่งปีนที่ 4 ไปทาง -X: ตอผุแคบสามตอ ห่าง 2.8 - 3.2 m สูงขึ้น 0.3 - 0.4 m. Shard ซ่อนที่ปลาย
            const float stubLength = 1.8f, stubWidth = 1.0f; // ขนาดตอ
            (float x, float top, float z)[] stubs = { (-5.8f, 4.3f, 64.9f), (-9.9f, 4.7f, 62.5f), (-13.9f, 5.1f, 64.9f) }; // ตำแหน่งตอทั้งสาม
            for (int i = 0; i < stubs.Length; i++) // สร้างทีละตอ
            {
                var s = stubs[i]; // ตอนี้
                RainforestStubTrunk(c, m, "Secret_" + (i + 1) + "_Trunk", s.x - stubLength * 0.5f - 0.3f, s.z, s.top); // ลำต้นใต้ตอ
                MakeRotten(Branch(c, "Secret_" + (i + 1), new Vector3(s.x, s.top, s.z), Vector3.right, stubLength, stubWidth, 0.75f, m.Rotten), m, s.top); // ตอผุที่หักได้
            }
            AddShard(c, c.MapId, new Vector3(-13.9f, 6.2f, 64.9f), m.Shard, 0.4f, 0.8f); // Shard ลับ

            RainforestScenery(c, m, -12f, 112f, 2002); // ฉากรอบด่าน
        }

        /// <summary>
        /// ใบไม้ยักษ์บนก้านสูงจากแม่น้ำ: แท่นกว้าง <paramref name="size"/> ที่ยุบเมื่อยืน (<see cref="SinkingPlatform"/>)
        /// แล้วเด้งกลับ. ใช้ใบบัว Meshy ถ้ามี ไม่งั้นแผ่นกลมเขียว. ก้านขยับตามใบ.
        /// </summary>
        private static GameObject DroopLeaf(Context c, RainforestMats m, string name, float x, float topY, float z, float size) // สร้างใบไม้ห้อย
        {
            var root = new GameObject(name); // object หลักของใบ
            root.transform.SetParent(c.Course, false); // ใส่ในเส้นทาง
            root.transform.position = new Vector3(x, topY, z); // วางตำแหน่ง
            var box = root.AddComponent<BoxCollider>(); // collider ที่เหยียบ
            float walk = size - 0.4f; // ขนาดที่เดินได้
            box.size = new Vector3(walk, 0.3f, walk); // ขนาด collider
            box.center = new Vector3(0f, -0.15f, 0f); // ให้ผิวบนตรงกับ topY

            float stalkHeight = topY - (RiverTopY - 1f); // ความสูงก้านจากใต้น้ำ
            Prim(PrimitiveType.Cylinder, "Stalk", root.transform, new Vector3(0f, -0.2f - stalkHeight * 0.5f, 0f), // ก้านใบ
                new Vector3(0.28f, stalkHeight * 0.5f, 0.28f), m.Vine); // ขนาดและสีก้าน
            MeshyPropBaker.PropMesh leaf = MeshyPropBaker.BakeProp("Rainforest/LilyPad", "LilyPad", MeshyPropBaker.ZUp); // โหลดโมเดลใบบัว
            if (leaf != null) // มีโมเดล
                MeshyPropBaker.PlaceProp(leaf, "Leaf", root.transform, new Vector3(0f, -0.25f, 0f), new Vector3(size, 0f, size), new Vector3(0f, (x * 47f) % 360f, 0f)); // วางใบบัวหมุนตาม x
            else // ไม่มีโมเดล
                Prim(PrimitiveType.Cylinder, "Leaf", root.transform, new Vector3(0f, -0.1f, 0f), new Vector3(size, 0.1f, size), m.Vine); // ใช้แผ่นกลมเขียวแทน

            root.AddComponent<RideableSurface>(); // ให้ผู้เล่นขยับตาม
            var sinking = root.AddComponent<SinkingPlatform>(); // ระบบยุบ
            SetFields(sinking, ("sinkSpeed", LeafSinkSpeed), ("riseSpeed", LeafRiseSpeed), ("maxDepth", LeafMaxDroop)); // ตั้งค่าการยุบ
            return root; // คืนใบไม้
        }

        /// <summary>
        /// หินมอสที่ขึ้นลง (<see cref="PlatformMover"/> แนวตั้งแบบ sine) รอบ <paramref name="midTop"/> ระยะ <paramref name="travel"/>
        /// พาผู้เล่นไปด้วย (ลุคหินหัวหญ้า).
        /// </summary>
        private static GameObject RisingStone(Context c, RainforestMats m, string name, float x, float midTop, float z, float size, // สร้างหินขึ้นลง
            float travel, float period) // ระยะและคาบ
        {
            var root = new GameObject(name); // object หลักของหิน
            root.transform.SetParent(c.Course, false); // ใส่ในเส้นทาง
            root.transform.position = new Vector3(x, midTop, z); // วางที่ความสูงกลาง
            var box = root.AddComponent<BoxCollider>(); // collider ที่เหยียบ
            box.size = new Vector3(size, 0.6f, size); // ขนาด collider
            box.center = new Vector3(0f, -0.3f, 0f); // ให้ผิวบนตรงกับจุดวาง
            var visual = new GameObject("Visual"); // object หน้าตา
            visual.transform.SetParent(root.transform, false); // ใส่ใต้หิน
            if (GrassIsland(c, name + "_Island", x, midTop, z, size, size, midTop - 2.2f, null, visual.transform) == null) // ลองใช้เกาะหญ้า
                Prim(PrimitiveType.Cylinder, "Rock", visual.transform, new Vector3(0f, -1.1f, 0f), new Vector3(size, 1.1f, size), m.Pillar); // ไม่มีก็ใช้หินทรงกระบอก
            root.AddComponent<RideableSurface>(); // ให้ผู้เล่นขยับตาม
            var mover = root.AddComponent<PlatformMover>(); // ระบบเคลื่อนที่
            SetFields(mover, ("travel", new Vector3(0f, travel, 0f)), ("periodSeconds", period), ("phaseSeconds", 0f)); // ตั้งการขึ้นลง
            return root; // คืนหิน
        }

        /// <summary>ลำต้นเปลือกไม้จากแม่น้ำขึ้นมาเหนือตอกิ่งเล็กน้อย (ตกแต่ง ไม่มีพุ่ม กล้องจะไม่ถูกบัง).</summary>
        private static void RainforestStubTrunk(Context c, RainforestMats m, string name, float x, float z, float stubTop) // สร้างลำต้นใต้ตอ
        {
            float bottom = RiverTopY - 1f; // ก้นลำต้นใต้น้ำ
            float height = stubTop + 0.6f - bottom; // ความสูงลำต้น
            Prim(PrimitiveType.Cylinder, name, c.Scenery, new Vector3(x, bottom + height * 0.5f, z), // ลำต้น
                new Vector3(0.6f, height * 0.5f, 0.6f), m.Bark); // ขนาดและสีเปลือก
        }

        // ------------------------------------------------------------------ obstacle builders

        // โมเดล Meshy ที่ทำจากแผ่นภาพ Rainforest ของผู้ใช้ (Docs/Reference/Rainforest Fantasy Game Asset Sheet.png)
        private const string MushroomPrefabPath = "Assets/Art/Props/Rainforest/Mushroom/Mushroom.prefab"; // prefab เห็ด
        private const string MushroomFolder = "Assets/Art/Props/Rainforest/Mushroom/"; // โฟลเดอร์เห็ด
        private const string RainbellHeadPrefabPath = "Assets/Art/Props/Rainforest/Rainbell/RainbellHead.prefab"; // prefab หัว Rainbell
        private const string RainbellPlantPrefabPath = "Assets/Art/Props/Rainforest/Rainbell/Rainbell.prefab"; // prefab ต้น Rainbell
        /// <summary>โดมของโมเดลจมต่ำกว่าผิวที่เดินได้เท่านี้ (ยอดโดมสูงกว่าขอบ).</summary>
        private const float MushroomModelSink = 0.12f; // ระยะจมของโมเดลเห็ด

        /// <summary>
        /// material ของโมเดลเห็ดที่ย้อมหมวกแดงใหม่ (hue / saturation / brightness) ให้เห็ดเด้งและเห็ดถล่มดูต่างกัน.
        /// texture ย้อมทำครั้งเดียวจากต้นฉบับ. คืน null ถ้าไม่มี material ต้นฉบับ (ใช้สีสำรองแทน).
        /// </summary>
        private static Material MushroomVariant(string variant, float hue, float satScale, float valScale) // สร้าง material เห็ดย้อมสี
        {
            string matPath = MushroomFolder + "Mushroom_" + variant + "_Mat.mat"; // path ของ material ใหม่
            var existing = AssetDatabase.LoadAssetAtPath<Material>(matPath); // ลองโหลดที่มีอยู่
            if (existing != null) return existing; // มีแล้ว ใช้เลย
            var baseMat = AssetDatabase.LoadAssetAtPath<Material>(MushroomFolder + "Mushroom_Mat.mat"); // material ต้นฉบับ
            if (baseMat == null) return null; // ไม่มีต้นฉบับ คืน null

            string texPath = MushroomFolder + "Mushroom_BaseColor_" + variant + ".png"; // path texture ใหม่
            if (!System.IO.File.Exists(texPath)) // ยังไม่มี texture ย้อม
            {
                var tex = new Texture2D(2, 2); // texture ชั่วคราว
                tex.LoadImage(System.IO.File.ReadAllBytes(MushroomFolder + "Mushroom_BaseColor.png")); // โหลดภาพต้นฉบับ
                Color[] px = tex.GetPixels(); // อ่านทุกพิกเซล
                for (int i = 0; i < px.Length; i++) // วนทุกพิกเซล
                {
                    Color.RGBToHSV(px[i], out float h, out float s, out float v); // แปลงเป็น HSV
                    bool red = (h < 0.05f || h > 0.93f) && s > 0.35f; // เป็นสีแดงของหมวกไหม
                    if (!red) continue; // ไม่ใช่สีแดง ข้าม
                    Color shifted = Color.HSVToRGB(hue, Mathf.Clamp01(s * satScale), Mathf.Clamp01(v * valScale)); // สีใหม่
                    shifted.a = px[i].a; // คงความโปร่งใสเดิม
                    px[i] = shifted; // ใส่สีใหม่
                }
                tex.SetPixels(px); // เขียนพิกเซลกลับ
                System.IO.File.WriteAllBytes(texPath, tex.EncodeToPNG()); // บันทึกเป็น PNG
                UnityEngine.Object.DestroyImmediate(tex); // ลบ texture ชั่วคราว
                AssetDatabase.ImportAsset(texPath); // นำเข้า texture ใหม่
                if (AssetImporter.GetAtPath(texPath) is TextureImporter ti) { ti.maxTextureSize = 1024; ti.SaveAndReimport(); } // จำกัดขนาด 1024
            }
            var mat = new Material(baseMat) { name = "Mushroom_" + variant + "_Mat" }; // สำเนา material
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texPath)); // ใส่ texture ย้อม
            AssetDatabase.CreateAsset(mat, matPath); // บันทึก material เป็น asset
            return mat; // คืน material ใหม่
        }

        /// <summary>
        /// เห็ดยักษ์ลอยน้ำ: โมเดล Meshy (แดง=นิ่ง, ส้ม=เด้ง, ซีด=ถล่ม) หรือทรงกลม + ทรงกระบอก + จุดครีมแทน.
        /// collider เป็นกล่องแบนตรงกับยอดโดม.
        /// </summary>
        private static GameObject Mushroom(Context c, RainforestMats m, string name, float x, float topY, float z, // สร้างเห็ด
            float sizeX, float sizeZ, MushroomKind kind) // ขนาดและชนิด
        {
            var root = new GameObject(name); // object หลักของเห็ด
            root.transform.SetParent(c.Course, false); // ใส่ในเส้นทาง
            root.transform.position = new Vector3(x, topY, z); // วางตำแหน่ง

            var box = root.AddComponent<BoxCollider>(); // collider ที่เหยียบ
            box.size = new Vector3(sizeX * MushroomWalkFraction, MushroomColliderThickness, sizeZ * MushroomWalkFraction); // ขนาดเฉพาะส่วนแบน
            box.center = new Vector3(0f, -MushroomColliderThickness * 0.5f, 0f); // ผิวบนตรงกับ topY

            var visual = new GameObject("Visual"); // object หน้าตา
            visual.transform.SetParent(root.transform, false); // ใส่ใต้เห็ด

            Material modelMaterial = kind == MushroomKind.Bounce ? m.ModelCapBounce : kind == MushroomKind.Collapse ? m.ModelCapCollapse : null; // สีโมเดลตามชนิด
            GameObject model = PlacePrefab(MushroomPrefabPath, visual.transform, Vector3.zero, Mathf.Max(sizeX, sizeZ), // วางโมเดลเห็ด
                modelMaterial, (x * 53f + z * 31f) % 360f); // material และมุมหมุน
            if (model != null) // มีโมเดล
            {
                Bounds mb = RendererBounds(model); // ขอบเขตโมเดล
                model.transform.position += new Vector3(x, topY + MushroomModelSink - mb.max.y, z); // ให้ยอดโดมตรงผิวเดิน
            }
            else // ไม่มีโมเดล ใช้รูปทรงพื้นฐาน
            {
                Material capMaterial = kind == MushroomKind.Bounce ? m.CapBounce : kind == MushroomKind.Collapse ? m.CapCollapse : m.CapStatic; // สีหมวกตามชนิด
                float h = MushroomCapHeight; // ความสูงหมวก
                Prim(PrimitiveType.Sphere, "Cap", visual.transform, new Vector3(0f, -h * 0.5f, 0f), new Vector3(sizeX, h, sizeZ), capMaterial); // หมวกทรงกลมแบน

                float minSize = Mathf.Min(sizeX, sizeZ); // ด้านที่สั้นกว่า
                Prim(PrimitiveType.Cylinder, "Stem", visual.transform, new Vector3(0f, -h * 0.6f - MushroomStemLength * 0.5f, 0f), // ก้านเห็ด
                    new Vector3(minSize * 0.38f, MushroomStemLength * 0.5f, minSize * 0.38f), m.Stem); // ขนาดก้าน

                int spots = kind == MushroomKind.Bounce ? 5 : 4; // จำนวนจุดบนหมวก
                float spotDiameter = 0.2f * minSize; // ขนาดจุด
                for (int i = 0; i < spots; i++) // วางทีละจุด
                {
                    float angle = (i * (360f / spots) + 25f * (i % 2)) * Mathf.Deg2Rad; // มุมของจุด
                    float rho = 0.5f + 0.06f * (i % 2); // สัดส่วนของรัศมีหมวก
                    float px = Mathf.Cos(angle) * rho * sizeX * 0.5f; // ตำแหน่ง X
                    float pz = Mathf.Sin(angle) * rho * sizeZ * 0.5f; // ตำแหน่ง Z
                    float py = -h * 0.5f + h * 0.5f * Mathf.Sqrt(1f - rho * rho) + 0.015f; // ความสูงบนผิวโดม
                    Prim(PrimitiveType.Cylinder, "Spot", visual.transform, new Vector3(px, py, pz), // จุดครีม
                        new Vector3(spotDiameter, 0.01f, spotDiameter), m.Spot); // ขนาดและสีจุด
                }
            }

            if (kind == MushroomKind.Bounce) // เห็ดเด้ง
            {
                root.AddComponent<RideableSurface>(); // ให้ผู้เล่นขยับตาม
                var pad = root.AddComponent<BouncePad>(); // ระบบดีด
                SetFields(pad, ("launchVelocity", new Vector3(0f, BounceLaunchSpeed, 0f)), ("squashTarget", visual.transform)); // แรงดีดและส่วนที่ยุบ
            }
            else if (kind == MushroomKind.Collapse) // เห็ดถล่ม
            {
                root.AddComponent<RideableSurface>(); // ให้ผู้เล่นขยับตาม
                var platform = root.AddComponent<CollapsingPlatform>(); // ระบบถล่ม
                SetFields(platform, // ตั้งค่าการถล่ม
                    ("standSeconds", MushroomCollapseSeconds), // เวลาก่อนถล่ม
                    ("requireContinuousStand", false), // ไม่ต้องยืนต่อเนื่อง
                    ("visual", visual.transform), // ส่วนที่ตกลงไป
                    ("fallDistance", topY - RiverTopY + 1.5f), // ตกลงใต้น้ำ
                    ("goneSeconds", MushroomGoneSeconds), // เวลาที่หายไป
                    ("returnSeconds", 1.2f)); // เวลาลอยกลับ
            }
            return root; // คืนเห็ด
        }

        private const string LogMeshPath = "Assets/Art/Props/Log/LogBark.asset"; // path mesh เปลือกท่อนไม้

        /// <summary>
        /// ลำต้นท่อนไม้หน่วย (ยาว 1 ตาม X, เส้นผ่านศูนย์กลาง ~1): ปริซึม 10 ด้าน 4 ช่วง มีสันเปลือกสลับ
        /// และรัศมีสุ่มแบบมี seed เล็กน้อย, flat shading (ลุค low-poly). บันทึกเป็น asset ครั้งเดียวใช้ทุกท่อน.
        /// </summary>
        private static Mesh LogBarkMesh() // สร้างหรือโหลด mesh ท่อนไม้
        {
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(LogMeshPath); // ลองโหลดที่มีอยู่
            if (existing != null) return existing; // มีแล้ว ใช้เลย

            const int sides = 10, segments = 4; // จำนวนด้านและช่วง
            var rng = new System.Random(77); // สุ่มแบบ seed คงที่
            var radius = new float[segments + 1, sides]; // รัศมีของแต่ละจุด
            for (int i = 0; i <= segments; i++) // วนทุกวง
            {
                for (int j = 0; j < sides; j++) // วนทุกด้าน
                {
                    float ridge = j % 2 == 0 ? 1f : 0.92f; // สันนูนสลับร่อง
                    radius[i, j] = 0.5f * ridge * (0.95f + 0.07f * (float)rng.NextDouble()); // รัศมีพร้อมสุ่มเล็กน้อย
                }
            }

            var vertices = new System.Collections.Generic.List<Vector3>(); // รายการจุดยอด
            var triangles = new System.Collections.Generic.List<int>(); // รายการสามเหลี่ยม
            for (int i = 0; i < segments; i++) // วนทุกช่วงตามยาว
            {
                float x0 = -0.5f + (float)i / segments, x1 = -0.5f + (float)(i + 1) / segments; // ขอบซ้ายขวาของช่วง
                for (int j = 0; j < sides; j++) // วนทุกด้าน
                {
                    int k = (j + 1) % sides; // ด้านถัดไป
                    float a0 = j * Mathf.PI * 2f / sides, a1 = k * Mathf.PI * 2f / sides; // มุมของสองด้าน
                    Vector3 p00 = new Vector3(x0, Mathf.Cos(a0) * radius[i, j], Mathf.Sin(a0) * radius[i, j]); // มุมสี่เหลี่ยม 1
                    Vector3 p01 = new Vector3(x0, Mathf.Cos(a1) * radius[i, k], Mathf.Sin(a1) * radius[i, k]); // มุมสี่เหลี่ยม 2
                    Vector3 p10 = new Vector3(x1, Mathf.Cos(a0) * radius[i + 1, j], Mathf.Sin(a0) * radius[i + 1, j]); // มุมสี่เหลี่ยม 3
                    Vector3 p11 = new Vector3(x1, Mathf.Cos(a1) * radius[i + 1, k], Mathf.Sin(a1) * radius[i + 1, k]); // มุมสี่เหลี่ยม 4
                    int b = vertices.Count; // ดัชนีจุดแรกของสี่เหลี่ยมนี้
                    vertices.Add(p00); vertices.Add(p10); vertices.Add(p11); vertices.Add(p01); // ใส่สี่จุด (ไม่แชร์ = flat shading)
                    triangles.Add(b); triangles.Add(b + 2); triangles.Add(b + 1); // สามเหลี่ยมแรก
                    triangles.Add(b); triangles.Add(b + 3); triangles.Add(b + 2); // สามเหลี่ยมที่สอง
                }
            }

            var mesh = new Mesh { name = "LogBark" }; // สร้าง mesh
            mesh.SetVertices(vertices); // ใส่จุดยอด
            mesh.SetTriangles(triangles, 0); // ใส่สามเหลี่ยม
            mesh.RecalculateNormals(); // จุดไม่แชร์กัน จึงได้ flat shading
            mesh.RecalculateBounds(); // คำนวณกรอบ

            if (!AssetDatabase.IsValidFolder("Assets/Art/Props/Log")) AssetDatabase.CreateFolder("Assets/Art/Props", "Log"); // สร้างโฟลเดอร์ถ้ายังไม่มี
            AssetDatabase.CreateAsset(mesh, LogMeshPath); // บันทึก mesh
            return mesh; // คืน mesh
        }

        /// <summary>
        /// ท่อนไม้นอนตาม X ที่ผิวกลิ้ง (ดันผู้ขี่ตาม Z, ดู RollingSurface) และเคลื่อนทั้งท่อนตาม <paramref name="travel"/>
        /// (PlatformMover sine): Y เล็กๆ = กระเพื่อม, X = ลอยไปมาขวางทาง. travel ศูนย์ = ไม่มี mover.
        /// </summary>
        private static GameObject RollingLog(Context c, RainforestMats m, string name, float x, float topY, float z, // สร้างท่อนไม้กลิ้ง
            float length, float diameter, float peakSpeed, float period, float phase, // ขนาดและการกลิ้ง
            Vector3 travel, float travelPeriod, float travelPhase) // การเคลื่อนทั้งท่อน
        {
            var root = new GameObject(name); // object หลักของท่อนไม้
            root.transform.SetParent(c.Course, false); // ใส่ในเส้นทาง
            root.transform.position = new Vector3(x, topY, z); // วางตำแหน่ง

            var box = root.AddComponent<BoxCollider>(); // แถบแบนที่เดินได้บนท่อนกลม
            box.size = new Vector3(length * 0.9f, 0.4f, diameter * 0.62f); // ขนาด collider
            box.center = new Vector3(0f, -0.2f, 0f); // ผิวบนตรงกับ topY

            float radius = diameter * 0.5f; // รัศมีท่อนไม้
            var roll = new GameObject("RollVisual"); // ส่วนที่หมุน
            roll.transform.SetParent(root.transform, false); // ใส่ใต้ท่อนไม้
            roll.transform.localPosition = new Vector3(0f, -radius, 0f); // แกนหมุนอยู่กลางท่อน

            MeshyPropBaker.PropMesh meshyLog = LogModel(); // โมเดลท่อนไม้ Meshy
            if (meshyLog != null) // มีโมเดล ยืดให้พอดีความยาวและเส้นผ่านศูนย์กลาง
            {
                MeshyPropBaker.PlaceProp(meshyLog, "Log", roll.transform, new Vector3(0f, -radius, 0f), new Vector3(length, diameter, diameter)) // วางโมเดล
                    .GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // ปิดเงา
                return FinishRollingLog(root, roll, radius, peakSpeed, period, phase, travel, travelPeriod, travelPhase); // ใส่ระบบกลิ้งแล้วคืน
            }

            var trunk = new GameObject("Trunk"); // สำรอง: ลำต้นเหลี่ยม low-poly
            trunk.transform.SetParent(roll.transform, false); // ใส่ใต้ส่วนหมุน
            trunk.transform.localScale = new Vector3(length, diameter, diameter); // ขนาดลำต้น
            trunk.AddComponent<MeshFilter>().sharedMesh = LogBarkMesh(); // ใช้ mesh เปลือกไม้
            var trunkRenderer = trunk.AddComponent<MeshRenderer>(); // renderer ลำต้น
            trunkRenderer.sharedMaterial = m.Log; // สีเปลือก
            trunkRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // ปิดเงา

            for (int e = -1; e <= 1; e += 2) // หน้าตัดทั้งสองปลาย
            {
                float ex = e * length * 0.5f; // ตำแหน่งปลาย
                Prim(PrimitiveType.Cylinder, "EndWood", roll.transform, new Vector3(ex, 0f, 0f), new Vector3(diameter * 0.86f, 0.02f, diameter * 0.86f), m.LogEnd, new Vector3(0f, 0f, 90f)); // เนื้อไม้หน้าตัด
                Prim(PrimitiveType.Cylinder, "EndRing", roll.transform, new Vector3(ex + e * 0.006f, 0f, 0f), new Vector3(diameter * 0.58f, 0.02f, diameter * 0.58f), m.LogRing, new Vector3(0f, 0f, 90f)); // วงปีเข้ม
                Prim(PrimitiveType.Cylinder, "EndCore", roll.transform, new Vector3(ex + e * 0.012f, 0f, 0f), new Vector3(diameter * 0.40f, 0.02f, diameter * 0.40f), m.LogEnd, new Vector3(0f, 0f, 90f)); // แกนสว่าง
                Prim(PrimitiveType.Cylinder, "EndPith", roll.transform, new Vector3(ex + e * 0.018f, 0f, 0f), new Vector3(diameter * 0.14f, 0.02f, diameter * 0.14f), m.LogRing, new Vector3(0f, 0f, 90f)); // ไส้กลาง
            }
            float[] stubAngles = { 70f, 200f, 300f }; // มุมของตอกิ่ง
            float[] stubX = { -0.3f, 0.1f, 0.35f }; // ตำแหน่งตอกิ่งตามยาว
            for (int i = 0; i < stubAngles.Length; i++) // วางตอกิ่งทีละอัน
            {
                float a = stubAngles[i] * Mathf.Deg2Rad; // มุมเป็นเรเดียน
                Vector3 radial = new Vector3(0f, Mathf.Cos(a), Mathf.Sin(a)); // ทิศออกจากแกน
                Prim(PrimitiveType.Cylinder, "Stub", roll.transform, new Vector3(stubX[i] * length, 0f, 0f) + radial * (radius + 0.05f), // ตอกิ่งบนผิว
                    new Vector3(0.24f, 0.16f, 0.24f), m.LogStub, new Vector3(stubAngles[i], 0f, 0f)); // ขนาด สี และมุม
            }

            return FinishRollingLog(root, roll, radius, peakSpeed, period, phase, travel, travelPeriod, travelPhase); // ใส่ระบบกลิ้งแล้วคืน
        }

        /// <summary>โมเดลท่อนไม้ Meshy (Rainforest/LogV2) ที่ bake ให้ความยาวอยู่แกน X หรือ null.</summary>
        private static MeshyPropBaker.PropMesh LogModel() // โหลดโมเดลท่อนไม้
        {
            MeshyPropBaker.PropMesh log = MeshyPropBaker.BakeProp("Rainforest/LogV2", "LogV2", MeshyPropBaker.ZUp); // bake ตามปกติ
            if (log == null || log.Size.x >= log.Size.z) return log; // ไม่มีหรือยาวตาม X แล้ว คืนเลย
            return MeshyPropBaker.BakeProp("Rainforest/LogV2", "LogV2", MeshyPropBaker.ZUp + new Vector3(0f, 90f, 0f)); // หมุน 90 องศาให้ยาวตาม X
        }

        private static GameObject FinishRollingLog(GameObject root, GameObject roll, float radius, float peakSpeed, float period, float phase, // ใส่ระบบกลิ้งและเคลื่อนที่
            Vector3 travel, float travelPeriod, float travelPhase) // การเคลื่อนทั้งท่อน
        {
            var surface = root.AddComponent<RollingSurface>(); // ผิวกลิ้ง
            SetFields(surface, // ตั้งค่าการกลิ้ง
                ("driveDirection", Vector3.forward), // ดันตามแกน Z
                ("peakSurfaceSpeed", peakSpeed), // ความเร็วผิวสูงสุด
                ("periodSeconds", period), // คาบกลิ้งไปกลับ
                ("phaseSeconds", phase), // เฟสเริ่ม
                ("rollVisual", null), // ไม่หมุนภาพขอนไม้ แต่ยังคงแรงผิวกลิ้งสำหรับผู้เล่น
                ("rollAxis", Vector3.right), // แกนหมุน
                ("rollRadius", radius)); // รัศมีหมุน

            if (travel.sqrMagnitude > 0f) // มีการเคลื่อนทั้งท่อน
            {
                var mover = root.AddComponent<PlatformMover>(); // ระบบเคลื่อนที่
                SetFields(mover, ("travel", travel), ("periodSeconds", travelPeriod), ("phaseSeconds", travelPhase)); // ตั้งค่าการเคลื่อน
            }
            return root; // คืนท่อนไม้
        }

        /// <summary>
        /// เถาวัลย์แกว่ง: เชือกจากกิ่งด้านบนลงมาถึงที่เหยียบกลมที่ผู้เล่นขี่. ที่เหยียบแกว่งตาม Z และตั้งตรงเสมอ.
        /// <paramref name="extremeTopY"/> คือความสูงผิวที่เหยียบตอนปลายแกว่งทั้งสองข้าง.
        /// </summary>
        private static void SwingingVine(Context c, RainforestMats m, string name, float x, float z, float extremeTopY, // สร้างเถาวัลย์แกว่ง
            float length, float amplitudeDegrees, float period, float phase, float trunkOffsetX) // ความยาว มุม คาบ เฟส
        {
            float restTop = extremeTopY - length * (1f - Mathf.Cos(amplitudeDegrees * Mathf.Deg2Rad)); // ความสูงที่เหยียบตอนอยู่ตรงกลาง
            var pivotPosition = new Vector3(x, restTop + length, z); // จุดหมุนด้านบน

            var pivot = new GameObject(name + "_Pivot"); // object จุดหมุน
            pivot.transform.SetParent(c.Course, false); // ใส่ในเส้นทาง
            pivot.transform.position = pivotPosition; // วางจุดหมุน
            MeshyPropBaker.PropMesh vineModel = MeshyPropBaker.BakeProp("Rainforest/Vine", "Vine", MeshyPropBaker.ZUp); // โหลดโมเดลเถาวัลย์
            if (vineModel != null) // มีโมเดล
                MeshyPropBaker.PlaceProp(vineModel, "Rope", pivot.transform, new Vector3(0f, -length, 0f), new Vector3(0.7f, length, 0.7f)); // วางเชือกเถาวัลย์
            else // ไม่มีโมเดล
                Prim(PrimitiveType.Cylinder, "Rope", pivot.transform, new Vector3(0f, -length * 0.5f, 0f), new Vector3(0.14f, length * 0.5f, 0.14f), m.Vine); // ใช้ทรงกระบอกแทน

            var knot = new GameObject("Foothold"); // ที่เหยียบ
            knot.transform.SetParent(pivot.transform, false); // ใส่ใต้จุดหมุน
            knot.transform.localPosition = new Vector3(0f, -length, 0f); // ปลายเชือก
            var box = knot.AddComponent<BoxCollider>(); // collider ที่เหยียบ
            box.size = new Vector3(1.3f, 0.3f, 1.3f); // ขนาด collider
            box.center = new Vector3(0f, -0.15f, 0f); // ผิวบนตรงกับปลายเชือก
            Prim(PrimitiveType.Cylinder, "Disc", knot.transform, new Vector3(0f, -0.12f, 0f), new Vector3(1.5f, 0.12f, 1.5f), m.Knot); // แผ่นที่เหยียบ
            Prim(PrimitiveType.Sphere, "Bulb", knot.transform, new Vector3(0f, -0.4f, 0f), new Vector3(0.7f, 0.5f, 0.7f), m.Vine); // ปุ่มใต้แผ่น
            knot.AddComponent<RideableSurface>(); // ให้ผู้เล่นขยับตาม

            var swing = pivot.AddComponent<PendulumSwing>(); // ระบบแกว่ง
            SetFields(swing, // ตั้งค่าการแกว่ง
                ("swingAxis", Vector3.right), // แกว่งรอบแกน X (ไปตาม Z)
                ("amplitudeDegrees", amplitudeDegrees), // มุมแกว่ง
                ("periodSeconds", period), // คาบ
                ("phaseSeconds", phase), // เฟส
                ("keepUpright", knot.transform)); // ให้ที่เหยียบตั้งตรง

            HangFrame(c, m, name, pivotPosition, trunkOffsetX); // เถาวัลย์ห้อยจากเรือนยอด
        }

        /// <summary>
        /// ดอก Rainbell แกว่งเหนือทาง: ก้านกับดอกสีฟ้าที่ trigger ส่งผู้เล่นกลับจุดเกิด. แกว่งซ้ายขวาขวางทาง.
        /// </summary>
        private static void RainbellFlower(Context c, RainforestMats m, string name, Vector3 pivotPosition, float stemLength, // สร้างดอก Rainbell
            float amplitudeDegrees, float period, float phase, float trunkOffsetX) // มุม คาบ เฟส
        {
            var pivot = new GameObject(name + "_Pivot"); // object จุดหมุน
            pivot.transform.SetParent(c.Course, false); // ใส่ในเส้นทาง
            pivot.transform.position = pivotPosition; // วางจุดหมุน
            Prim(PrimitiveType.Cylinder, "Stem", pivot.transform, new Vector3(0f, -stemLength * 0.5f, 0f), new Vector3(0.12f, stemLength * 0.5f, 0.12f), m.Vine); // ก้านดอก

            var bell = new GameObject("Bell"); // object ดอก
            bell.transform.SetParent(pivot.transform, false); // ใส่ใต้จุดหมุน
            bell.transform.localPosition = new Vector3(0f, -stemLength, 0f); // ปลายก้าน
            var hit = bell.AddComponent<SphereCollider>(); // ทรงกลมโดน
            hit.isTrigger = true; // เป็น trigger
            hit.radius = BellHitRadius; // รัศมีโดน
            KillVolume trap = bell.AddComponent<KillVolume>(); // โดนแล้วกลับจุดเกิด
            c.Result.Hazards.Add(trap); // บันทึกเป็นอันตรายของด่าน
            if (PlacePrefab(RainbellHeadPrefabPath, bell.transform, bell.transform.position + Vector3.up * 0.55f, RainbellHeadWidth, // วางหัว Rainbell Meshy
                    hangFromTop: true) != null) // ห้อยจากด้านบน
            {
                hit.center = new Vector3(0f, -BellHitDrop, 0f); // เลื่อนจุดโดนลงตามโมเดล
            }
            else // ไม่มีโมเดล ใช้รูปทรงพื้นฐาน
            {
                Prim(PrimitiveType.Sphere, "Dome", bell.transform, new Vector3(0f, 0.1f, 0f), new Vector3(1.1f, 1.0f, 1.1f), m.Bell); // โดมดอก
                Prim(PrimitiveType.Cylinder, "Rim", bell.transform, new Vector3(0f, -0.38f, 0f), new Vector3(1.4f, 0.05f, 1.4f), m.BellRim); // ขอบดอก
                Prim(PrimitiveType.Sphere, "Clapper", bell.transform, new Vector3(0f, -0.5f, 0f), new Vector3(0.28f, 0.28f, 0.28f), c.In.WhiteMaterial); // ลูกตุ้มในดอก
            }

            var swing = pivot.AddComponent<PendulumSwing>(); // ระบบแกว่ง
            SetFields(swing, // ตั้งค่าการแกว่ง
                ("swingAxis", Vector3.forward), // แกว่งรอบแกน Z (ซ้ายขวา)
                ("amplitudeDegrees", amplitudeDegrees), // มุมแกว่ง
                ("periodSeconds", period), // คาบ
                ("phaseSeconds", phase)); // เฟส

            HangFrame(c, m, name, pivotPosition, trunkOffsetX); // เถาวัลย์ห้อยจากเรือนยอด
        }

        /// <summary>
        /// Rainbell แกว่ง (ก้าน BellStemLength) วางตามตำแหน่งทรงกลมโดนตอนนิ่ง <paramref name="hitCentre"/>.
        /// จุดหมุนอยู่เหนือมัน.
        /// </summary>
        private static void RainbellAt(Context c, RainforestMats m, string name, Vector3 hitCentre, float amplitudeDegrees, // วาง Rainbell ตามจุดโดน
            float period, float phase, float trunkOffsetX) // คาบ เฟส ระยะลำต้น
        {
            Vector3 pivot = hitCentre + Vector3.up * (BellHitDrop + BellStemLength); // คำนวณจุดหมุนด้านบน
            RainbellFlower(c, m, name, pivot, BellStemLength, amplitudeDegrees, period, phase, trunkOffsetX); // สร้างดอก
        }

        /// <summary>ความสูงเถาวัลย์ที่จุดหมุนห้อยอยู่ (หายเข้าไปในหมอกเรือนยอด).</summary>
        private const float HangVineHeight = 10f; // ความยาวเถาวัลย์ห้อย

        /// <summary>
        /// เถาวัลย์ห้อยจากเรือนยอดลงมาถึงจุดหมุน ให้จุดหมุนมีที่แขวนโดยไม่มีลำต้นบนทาง. ตกแต่งเท่านั้น.
        /// <paramref name="trunkOffsetX"/> เก็บไว้ตามผังของผู้เรียก; ตอนนี้ไม่มีอะไรตั้งข้างทาง.
        /// </summary>
        private static void HangFrame(Context c, RainforestMats m, string name, Vector3 pivotPosition, float trunkOffsetX) // สร้างเถาวัลย์ห้อย
        {
            MeshyPropBaker.PropMesh vine = MeshyPropBaker.BakeProp("Rainforest/Vine", "Vine", MeshyPropBaker.ZUp); // โหลดโมเดลเถาวัลย์
            if (vine != null) // มีโมเดล
                MeshyPropBaker.PlaceProp(vine, name + "_HangVine", c.Scenery, pivotPosition, new Vector3(0.7f, HangVineHeight, 0.7f)); // วางเถาวัลย์ขึ้นไปด้านบน
            else // ไม่มีโมเดล
                Prim(PrimitiveType.Cylinder, name + "_HangVine", c.Scenery, pivotPosition + Vector3.up * (HangVineHeight * 0.5f), // ใช้ทรงกระบอกแทน
                    new Vector3(0.14f, HangVineHeight * 0.5f, 0.14f), m.Vine); // ขนาดและสี
        }

        /// <summary>ต้นปีน: ลำต้นเปลือกไม้จากแม่น้ำถึง <paramref name="topY"/> มีพุ่ม KayKit บนยอด (ตกแต่งเท่านั้น).</summary>
        private static void ClimbTree(Context c, RainforestMats m, string name, float x, float z, float topY) // สร้างต้นปีน
        {
            float bottom = RiverTopY - 1f; // ก้นลำต้นใต้น้ำ
            float height = topY - bottom; // ความสูงลำต้น
            Prim(PrimitiveType.Cylinder, name + "_Trunk", c.Scenery, new Vector3(x, bottom + height * 0.5f, z), // ลำต้น
                new Vector3(0.9f, height * 0.5f, 0.9f), m.Bark); // ขนาดและสีเปลือก
            GameObject crown = PlaceModel("Bush_1_A", new Vector3(x, topY, z), new Vector3(0f, (z * 47f) % 360f, 0f), Vector3.one, m.PaletteTree, c.Scenery); // พุ่มบนยอด
            if (crown == null) return; // ไม่มีโมเดลพุ่ม จบ
            Bounds b = RendererBounds(crown); // ขอบเขตพุ่ม
            if (b.size.x > 0.01f) crown.transform.localScale = Vector3.one * (ClimbCrownWidth / b.size.x); // ปรับขนาดให้กว้างตามกำหนด
            b = RendererBounds(crown); // วัดขอบเขตใหม่
            crown.transform.position += new Vector3(x - b.center.x, topY - b.min.y - 0.6f, z - b.center.z); // จัดพุ่มให้อยู่กลางยอดลำต้น
        }

        /// <summary>
        /// กิ่งแนวนอนที่กึ่งกลางผิวบนอยู่ที่ <paramref name="topCenter"/> ทอดไปตาม <paramref name="direction"/>.
        /// ใช้โมเดล Meshy (กิ่งผุใช้โมเดลกิ่งผุ) ไม่งั้นทรงกระบอกแบน.
        /// </summary>
        private static GameObject Branch(Context c, string name, Vector3 topCenter, Vector3 direction, float visualLength, // สร้างกิ่ง
            float width, float colliderLengthFraction, Material material) // ความกว้าง สัดส่วน collider และ material
        {
            var root = new GameObject(name); // object หลักของกิ่ง
            root.transform.SetParent(c.Course, false); // ใส่ในเส้นทาง
            root.transform.SetPositionAndRotation(topCenter, Quaternion.LookRotation(direction, Vector3.up)); // วางและหันตามทิศกิ่ง

            var box = root.AddComponent<BoxCollider>(); // collider ที่เหยียบ
            box.size = new Vector3(width * 0.8f, 0.3f, visualLength * colliderLengthFraction); // ขนาด collider
            box.center = new Vector3(0f, -0.15f, 0f); // ผิวบนตรงกับ topCenter

            var visual = new GameObject("Visual"); // object หน้าตา
            visual.transform.SetParent(root.transform, false); // ใส่ใต้กิ่ง
            bool rotten = material != null && material.name.Contains("Rotten"); // เป็นกิ่งผุไหม
            MeshyPropBaker.PropMesh limb = rotten ? RottenBranchModel() : MeshyPropBaker.BakeProp("Rainforest/Branch", "Branch", MeshyPropBaker.ZUp); // เลือกโมเดลกิ่ง
            if (limb != null) // มีโมเดล
            {
                const float limbDepth = 0.8f; // ความหนาโมเดลกิ่ง
                bool alongX = limb.Size.x >= limb.Size.z; // ด้านยาวของโมเดลอยู่ตาม X ไหม
                MeshyPropBaker.PlaceProp(limb, "Limb", visual.transform, new Vector3(0f, -limbDepth, 0f), // วางโมเดลใต้ผิวเดิน
                    alongX ? new Vector3(visualLength, limbDepth, width) : new Vector3(width, limbDepth, visualLength), // ขนาดตามแนวโมเดล
                    alongX ? new Vector3(0f, 90f, 0f) : Vector3.zero); // หมุน 90 องศาถ้ายาวตาม X
            }
            else // ไม่มีโมเดล
            {
                Prim(PrimitiveType.Cylinder, "Limb", visual.transform, new Vector3(0f, -0.25f, 0f), // ทรงกระบอกแกนตามกิ่ง หนา 0.5 m
                    new Vector3(width, visualLength * 0.5f, 0.5f), material, // ขนาดและ material
                    Quaternion.LookRotation(Vector3.up, Vector3.forward).eulerAngles); // หมุนให้นอนตาม Z
            }
            return root; // คืนกิ่ง
        }

        /// <summary>โมเดลกิ่งผุ Meshy (Rainforest/RottenBranch) หรือ null ถ้ายังไม่ได้ดาวน์โหลด.</summary>
        private static MeshyPropBaker.PropMesh RottenBranchModel() // โหลดโมเดลกิ่งผุ
            => MeshyPropBaker.BakeProp("Rainforest/RottenBranch", "RottenBranch", MeshyPropBaker.ZUp); // bake โมเดลกิ่งผุ

        /// <summary>ทำให้กิ่งเป็นกิ่งผุ: ไม้ซีดมีจุดผุ หักเมื่อยืนนานเกิน.</summary>
        private static void MakeRotten(GameObject branch, RainforestMats m, float topY) // ทำกิ่งให้ผุหักได้
        {
            Transform visual = branch.transform.Find("Visual"); // ส่วนหน้าตาของกิ่ง
            if (RottenBranchModel() == null) // ไม่มีโมเดลกิ่งผุ ใส่จุดผุแทน
            {
                Prim(PrimitiveType.Cylinder, "RotSpotA", visual, new Vector3(0.1f, 0.012f, -0.45f), new Vector3(0.32f, 0.012f, 0.32f), m.RotSpot); // จุดผุ A
                Prim(PrimitiveType.Cylinder, "RotSpotB", visual, new Vector3(-0.12f, 0.012f, 0.4f), new Vector3(0.28f, 0.012f, 0.28f), m.RotSpot); // จุดผุ B
            }

            branch.AddComponent<RideableSurface>(); // ให้ผู้เล่นขยับตาม
            var platform = branch.AddComponent<CollapsingPlatform>(); // ระบบหัก
            SetFields(platform, // ตั้งค่าการหัก
                ("standSeconds", RottenBranchStandSeconds), // เวลายืนก่อนหัก
                ("requireContinuousStand", true), // ต้องยืนต่อเนื่อง
                ("visual", visual), // ส่วนที่ตก
                ("shakeAmplitude", 0.05f), // ความแรงสั่น
                ("fallSeconds", 0.5f), // เวลาตก
                ("fallDistance", topY - RiverTopY + 1.5f), // ตกลงใต้น้ำ
                ("tiltDegrees", 25f), // เอียงตอนตก
                ("returnSeconds", 1.2f)); // เวลากลับคืน
        }

        // ------------------------------------------------------------------ scenery

        /// <summary>
        /// หน้าผามอส ต้นไม้ยักษ์ และหินในแม่น้ำสองฝั่ง (ตกแต่ง material ร่วม ไม่มีเงา). ผลเหมือนเดิมทุกครั้งตาม <paramref name="seed"/>.
        /// </summary>
        private static void RainforestScenery(Context c, RainforestMats m, float zMin, float zMax, int seed) // สร้างฉากรอบด่าน
        {
            var rng = new System.Random(seed); // สุ่มแบบ seed คงที่
            string[] trees = { "Tree_4_C", "Tree_5_F", "Tree_7_C", "Tree_2_E", "Tree_6_C" }; // โมเดลต้นไม้
            string[] cliffs = { "Rock_1_J", "Rock_1_K", "Rock_1_L", "Rock_1_M", "Rock_5_H" }; // โมเดลหน้าผา
            string[] boulders = { "Rock_5_G", "Rock_5_F", "Rock_5_E", "Rock_1_H", "Rock_1_I" }; // โมเดลหินก้อน

            for (float z = zMin; z <= zMax; z += 12f) // วางทุก 12 m ตามทาง
            {
                for (int s = 0; s < 2; s++) // สองฝั่ง
                {
                    float side = s == 0 ? -1f : 1f; // ซ้ายหรือขวา

                    GrassIsland(c, "Bank_" + (side < 0f ? "L_" : "R_") + z, side * (BankInnerX + BankWidth * 0.5f), BankTopY, // ตลิ่งหญ้า
                        z + 6f, BankWidth, 12.2f, BankBottomY); // ตำแหน่ง Z ขนาด และก้น

                    PlacePrefab(RainbellPlantPrefabPath, c.Scenery, // ต้น Rainbell ริมน้ำ
                        new Vector3(side * (BankInnerX + 1.5f + (float)rng.NextDouble() * 2f), BankTopY, z + 3f + (float)rng.NextDouble() * 4f), // ตำแหน่งสุ่มริมตลิ่ง
                        RainbellPlantWidth, null, side < 0f ? 0f : 180f); // ขนาดและหันเข้าทาง

                    PlaceModel(trees[rng.Next(trees.Length)], // ต้นไม้ยักษ์ห่างจากทาง
                        new Vector3(side * (19f + (float)rng.NextDouble() * 8f), -3f, z + (float)rng.NextDouble() * 6f), // ตำแหน่งสุ่ม
                        new Vector3(0f, (float)rng.NextDouble() * 360f, 0f), Vector3.one * (2.0f + (float)rng.NextDouble() * 0.8f), // หมุนและขนาดสุ่ม
                        m.PaletteTree, c.Scenery); // สีและที่เก็บ

                    PlaceModel(cliffs[rng.Next(cliffs.Length)], // หน้าผามอสด้านหลัง
                        new Vector3(side * (34f + (float)rng.NextDouble() * 8f), -5f, z + (float)rng.NextDouble() * 6f), // ตำแหน่งสุ่ม
                        new Vector3(0f, (float)rng.NextDouble() * 360f, 0f), Vector3.one * (4.5f + (float)rng.NextDouble() * 1.5f), // หมุนและขนาดสุ่ม
                        m.PaletteRock, c.Scenery); // สีและที่เก็บ

                    PlaceModel(boulders[rng.Next(boulders.Length)], // หินโผล่จากแม่น้ำข้างทาง
                        new Vector3(side * (8f + (float)rng.NextDouble() * 5f), RiverTopY - 0.6f, z + (float)rng.NextDouble() * 8f), // ตำแหน่งสุ่ม
                        new Vector3(0f, (float)rng.NextDouble() * 360f, 0f), Vector3.one * (2.5f + (float)rng.NextDouble() * 1.0f), // หมุนและขนาดสุ่ม
                        m.PaletteRock, c.Scenery); // สีและที่เก็บ
                }
            }
        }
    }
}
#endif

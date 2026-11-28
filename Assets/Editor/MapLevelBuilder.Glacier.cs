#if UNITY_EDITOR
using UnityEditor; // ใช้ EditorUtility ตอนแก้ material
using UnityEngine; // API หลักของ Unity
using WeatherForSale.Obby; // คอมโพเนนต์ของด่าน obby (IceSurface, RollingHazard ฯลฯ)

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor ของเกม
{
    /// <summary>
    /// Glacier layouts (story 004): level 1 "Slippery ice sheets" (แผ่นน้ำแข็งลื่น) and level 2 "Avalanche slope"
    /// (เนินหิมะถล่ม). Course runs along +Z from the start pad over icy water. Ice pads get a glossy cap and an
    /// <see cref="IceSurface"/>. Reach used for placement (moveSpeed 6, jumpSpeed 9, gravity 25): about 4.3 m flat,
    /// 3.9 m with a 0.5 m rise. Main-path gaps 2.0 - 3.3 m; hidden-Shard branches 3.3 - 3.5 m.
    /// </summary>
    internal static partial class MapLevelBuilder // ตัวสร้างด่าน (แบ่งไฟล์ตามแผนที่)
    {
        /// <summary>Surface of the icy water (top of the kill slab).</summary>
        private const float GlacierWaterY = -3f; // ความสูงผิวน้ำเย็น (ตกแล้วตาย)
        /// <summary>Bottom of pads' rock bodies, just under the water.</summary>
        private const float GlacierBottomY = -5f; // ก้นตัวหินของแท่น อยู่ใต้น้ำ
        private const float GlacierFogDensity = 0.007f; // ความหนาของหมอก
        private static readonly Color GlacierFogColor = new Color(0.82f, 0.90f, 0.97f); // สีหมอกฟ้าอ่อน
        /// <summary>Thickness of a cracked ice slab, metres.</summary>
        private const float CrackedIceThickness = 1.0f; // ความหนาแผ่นน้ำแข็งร้าว

        // ---- snowballs
        /// <summary>Small snowball visual radius and its smaller hit radius, metres.</summary>
        private const float SnowballRadius = 0.6f; // รัศมีที่เห็นของก้อนหิมะเล็ก
        private const float SnowballHitRadius = 0.5f; // รัศมีชนของก้อนหิมะเล็ก (เล็กกว่าที่เห็น)
        /// <summary>Avalanche ball: hit 0.8 + player 0.3 = 1.1 m vs 2 m lanes, so no safe seam between lanes.</summary>
        private const float AvalancheRadius = 0.9f; // รัศมีที่เห็นของก้อนหิมะถล่ม
        private const float AvalancheHitRadius = 0.8f; // รัศมีชนของก้อนหิมะถล่ม
        /// <summary>Ball centre rides this far above its radius over the ground.</summary>
        private const float BallLift = 0.03f; // ยกลูกบอลเหนือพื้นนิดหน่อย กันเฉี่ยวพื้น
        /// <summary>Blocker sweep is this much thinner than the ball and stops <see cref="BallBlockerGap"/> early.</summary>
        private const float BallProbeInset = 0.05f; // ตัวตรวจสิ่งกีดขวางเล็กกว่าลูกบอลเท่านี้
        private const float BallBlockerGap = 0.15f; // หยุดก่อนถึงก้อนหินเท่านี้ ไม่ให้ทับกัน
        /// <summary>Seconds the snow puff shows where a ball appears / ends.</summary>
        private const float SnowPuffSeconds = 0.4f; // เวลาที่ฝุ่นหิมะแสดงตอนลูกบอลเกิด/หาย
        /// <summary>Grip of every ice pad and cracked slab is scaled by this (play-test: more slippery).</summary>
        private const float IceGripScale = 0.3f; // ตัวคูณความเกาะพื้นน้ำแข็ง (น้อย = ลื่นขึ้น)
        /// <summary>Snowball-lane pads: pad width (x) and spacing between ball lanes (z), metres.</summary>
        private const float LanePadWidth = 3f; // ความกว้างแท่นที่มีเลนก้อนหิมะ
        private const float LaneSpacing = 2f; // ระยะห่างระหว่างเลนก้อนหิมะ
        /// <summary>Snowy chute beside a lane pad: run out, rise, width, thickness (metres).</summary>
        private const float ChuteRun = 3.6f; // รางหิมะยื่นออกจากขอบแท่นเท่านี้
        private const float ChuteRise = 1.4f; // รางหิมะสูงขึ้นเท่านี้
        private const float ChuteWidth = 1.6f; // ความกว้างรางหิมะ
        private const float ChuteThickness = 0.5f; // ความหนารางหิมะ

        // ---- level 2 snow ramp (a smooth tilted slab)
        /// <summary>
        /// Ramp tilt and grip: downhill pull 25 x sin x cos x (1 - traction) = 5.5 m/s^2, a 2.75 m/s slide when
        /// standing; full uphill input climbs at 3.25 m/s; own acceleration 45 x 0.12 = 5.4 m/s^2.
        /// </summary>
        private const float RampAngleDeg = 15f; // มุมเอียงของทางลาดหิมะ (องศา)
        private const float RampTraction = 0.06f; // ความเกาะพื้นบนทางลาด (ลื่นมาก)
        /// <summary>Foot of the ramp: far edge of checkpoint 1 (z) and its top (y).</summary>
        private const float RampFootZ = 47f; // ตำแหน่ง z ของตีนทางลาด
        private const float RampFootY = 1f; // ความสูงของตีนทางลาด
        /// <summary>Horizontal length, width (5 lanes at x -4, -2, 0, 2, 4) and slab thickness, metres.</summary>
        private const float RampLength = 34f; // ความยาวทางลาด (แนวนอน)
        private const float RampWidth = 12f; // ความกว้างทางลาด
        private const float RampThickness = 1.5f; // ความหนาแผ่นทางลาด
        /// <summary>Length of each rock block drawn under the ramp slab (visual only).</summary>
        private const float RampBodySegment = 2.5f; // ความยาวก้อนหินแต่ละท่อนใต้ทางลาด
        /// <summary>Avalanche balls appear this far up the ramp (horizontal metres from the foot).</summary>
        private const float RampSpawnD = 32.6f; // ก้อนหิมะถล่มเกิดที่ระยะนี้จากตีนทางลาด
        /// <summary>A ball with no boulder in its lane ends here, at the foot.</summary>
        private const float RampBallEndD = 0.2f; // ก้อนหิมะจบที่ระยะนี้ถ้าไม่มีหินขวาง

        // ---- cover boulders on the ramp
        /// <summary>Boulder footprint across (one lane) and along the slope, metres.</summary>
        private const float BoulderWidth = 2.0f; // ความกว้างก้อนหินกำบัง (หนึ่งเลน)
        private const float BoulderDepth = 1.8f; // ความลึกก้อนหินตามแนวลาด
        /// <summary>Collider top above the uphill ground: over the 1.6 m jump apex, so it cannot be jumped.</summary>
        private const float BoulderClearHeight = 2.6f; // หินสูงกว่าพื้นด้านบนเท่านี้ กระโดดข้ามไม่ได้
        /// <summary>How far the boulder sinks below the downhill ground.</summary>
        private const float BoulderSink = 0.3f; // หินจมลงใต้พื้นด้านล่างเท่านี้

        // ---- drifting icebergs
        /// <summary>Thickness of an iceberg's walkable collider, metres.</summary>
        private const float FloeColliderThickness = 0.8f; // ความหนา collider ของภูเขาน้ำแข็งลอย
        /// <summary>Grip on an iceberg's top.</summary>
        private const float FloeTraction = 0.05f; // ความเกาะพื้นบนภูเขาน้ำแข็ง (ลื่น)

        private sealed class GlacierMats // ชุด material ของแผนที่ธารน้ำแข็ง
        {
            public readonly Material PadRock = RecolouredPaletteMat("Obby_GL_PaletteRock", "snow", new Color(0.95f, 0.97f, 1.0f), new Color(1.05f, 1.08f, 1.18f)); // หินแท่น เปลี่ยนหญ้าเขียวเป็นหิมะขาว
            public readonly Material SnowRock = PaletteMat("Obby_GL_PaletteSnowRock", new Color(1.50f, 1.55f, 1.75f)); // หินหิมะของฉากหลัง
            public readonly Material Boulder = PaletteMat("Obby_GL_PaletteBoulder", new Color(1.10f, 1.10f, 1.25f)); // ก้อนหินกำบังบนทางลาด
            public readonly Material Pine = RecolouredPaletteMat("Obby_GL_PalettePine", "frost", new Color(0.78f, 0.90f, 0.86f), Color.white); // ต้นสนมีน้ำค้างแข็ง
            public readonly Material Pillar = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_GL_RockBody", new Color(0.62f, 0.68f, 0.76f)); // ตัวเสาหินของแท่น
            public readonly Material SnowCap = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_GL_SnowCap", new Color(0.96f, 0.98f, 1.00f)); // หิมะคลุมด้านบน
            public readonly Material IceCap = IceMat("Obby_GL_IceCap", new Color(0.70f, 0.87f, 0.97f)); // ผิวน้ำแข็งฟ้าเงา
            public readonly Material Crack = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_GL_IceCrack", new Color(0.20f, 0.40f, 0.62f)); // เส้นรอยร้าวสีน้ำเงินเข้ม
            public readonly Material Snowball = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_GL_Snowball", new Color(0.97f, 0.98f, 1.00f)); // ก้อนหิมะ
            public readonly Material Shard = GlowMat("Obby_GL_Shard", new Color(0.62f, 0.22f, 1.00f), 2.2f); // ชาร์ดเรืองแสงสีม่วง
        }

        /// <summary>A glossy pale-blue ice material.</summary>
        private static Material IceMat(string name, Color color) // สร้าง material น้ำแข็งเงา
        {
            Material mat = ObbyTestSceneBuilder.GetOrCreateMaterial(name, color); // หา/สร้าง material สีที่ให้
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.85f); // ทำให้ผิวเงา
            EditorUtility.SetDirty(mat); // บอก Unity ให้บันทึก material
            return mat; // ส่ง material กลับ
        }

        private static void PrepareGlacier(Context c, GlacierMats m) // ตั้งค่าร่วมของด่านธารน้ำแข็ง
        {
            c.Result.HazardTopY = GlacierWaterY; // ต่ำกว่าผิวน้ำ = ตาย
            c.PadMaterial = m.PadRock; // แท่นใช้หินหิมะ
            c.PadColorSet = 1; // ใช้ชุดสีแท่นแบบที่ 1
            c.PadCapMaterial = null; // ไม่มีฝาครอบ (หิมะอยู่ในพาเลตแล้ว)
            RenderSettings.fog = true; // เปิดหมอก
            RenderSettings.fogMode = FogMode.ExponentialSquared; // หมอกแบบหนาขึ้นเร็วตามระยะ
            RenderSettings.fogColor = GlacierFogColor; // สีหมอก
            RenderSettings.fogDensity = GlacierFogDensity; // ความหนาหมอก
        }

        // ------------------------------------------------------------------ level 1: Slippery ice sheets

        private static void BuildGlacier1(Context c) // สร้างด่าน 1: แผ่นน้ำแข็งลื่น
        {
            var m = new GlacierMats(); // เตรียม material
            PrepareGlacier(c, m); // ตั้งหมอกและค่าร่วม
            StartIsland(c, 6f, 6f, GlacierBottomY); // แท่นเริ่มต้น 6x6

            // A: ice sheet swept by snowballs, then three cracked slabs (break 0.4 s after the first step).
            SnowballLanePad(c, m, "Ice_A1", 0.3f, 5.0f, 9f, 5.0f, 1.4f, 0.12f);          // แท่นน้ำแข็งมีก้อนหิมะกลิ้ง z 5 - 14
            CrackedIceSlab(c, m, "Cracked_A1", 1.0f, 0.6f, 17.3f, 2.2f, 2.2f, 0.4f);        // แผ่นร้าว ช่องว่าง 2.2
            CrackedIceSlab(c, m, "Cracked_A2", -1.0f, 0.9f, 21.9f, 2.2f, 2.2f, 0.4f);       // แผ่นร้าว ช่องว่าง 2.4
            CrackedIceSlab(c, m, "Cracked_A3", 1.0f, 1.2f, 26.5f, 2.2f, 2.2f, 0.4f);        // แผ่นร้าว ช่องว่าง 2.4
            AddCheckpoint(c, "Checkpoint_1", 0f, 1.4f, 31.6f, 4f, m.Pillar, GlacierBottomY); // จุดเซฟ 1 z 29.6 - 33.6

            // B (precision): two narrow causeways, a wide slippery pad, a cracked slab, two icebergs in opposite phase.
            IcePad(c, m, "Causeway_B1", 0f, 1.4f, 38.6f, 1.2f, 6f, 0.10f, m.IceCap);        // ทางน้ำแข็งแคบ z 35.6 - 41.6
            IcePad(c, m, "Causeway_B2", 1.5f, 1.6f, 47.6f, 1.2f, 6f, 0.10f, m.IceCap);      // ทางแคบเยื้องข้าง กระโดดเฉียง 3.3 m
            IcePad(c, m, "Ice_B3", 0.6f, 1.9f, 55.0f, 2.4f, 4.0f, 0.10f, m.IceCap);      // แท่นลื่นกว้าง z 53 - 57
            CrackedIceSlab(c, m, "Cracked_B4", -0.4f, 2.2f, 61.0f, 2.2f, 2.2f, 0.4f);       // แผ่นร้าว ช่องว่าง 2.9
            IceFloe(c, m, "Floe_B1", 0f, 2.5f, 66.0f, 2.6f, 2.6f, 1.8f, 6f, 0f);           // ภูเขาน้ำแข็งลอยซ้ายขวา ±1.8
            IceFloe(c, m, "Floe_B2", 0f, 2.5f, 71.6f, 2.6f, 2.6f, 1.8f, 6f, 3f);           // ภูเขาน้ำแข็งลอย จังหวะตรงข้าม
            AddCheckpoint(c, "Checkpoint_2", 0f, 2.8f, 77.0f, 4f, m.Pillar, GlacierBottomY); // จุดเซฟ 2 z 75 - 79

            // C: faster snowball sheet, two cracked slabs (0.35 s), a narrow strip after a 3.3 m gap, the finish.
            SnowballLanePad(c, m, "Ice_C1", 2.8f, 81.0f, 6f, 5.5f, 1.2f, 0.10f);         // แท่นก้อนหิมะเร็วขึ้น z 81 - 87
            CrackedIceSlab(c, m, "Cracked_C2", 0f, 3.1f, 90.4f, 2f, 2f, 0.35f);             // แผ่นร้าว ช่องว่าง 2.4
            CrackedIceSlab(c, m, "Cracked_C3", 1.2f, 3.4f, 94.8f, 2f, 2f, 0.35f);           // แผ่นร้าว ช่องว่าง 2.4
            IcePad(c, m, "Ice_C4", 1.2f, 3.4f, 100.6f, 1.4f, 3f, 0.10f, m.IceCap);          // แถบน้ำแข็งแคบ ช่องว่าง 3.3
            AddFinish(c, 0f, 3.4f, 107.6f, 5f, 5f, m.Pillar, GlacierBottomY);               // แท่นเส้นชัย ช่องว่าง 3.0

            // Secret branch off checkpoint 2 toward -X: tiny slippery tops, 3.0 - 3.5 m gaps rising 0.4 m. Shard at the end.
            IcePad(c, m, "Secret_1", -6.1f, 3.2f, 76.2f, 1.2f, 1.2f, 0.12f, m.IceCap); // ทางลับ: แท่นน้ำแข็งจิ๋ว 1
            IcePad(c, m, "Secret_2", -10.3f, 3.6f, 77.9f, 1.1f, 1.1f, 0.12f, m.IceCap); // ทางลับ: แท่นน้ำแข็งจิ๋ว 2
            CrackedIceSlab(c, m, "Secret_3", -14.5f, 4.0f, 76.3f, 1.4f, 1.4f, 0.35f); // ทางลับ: แผ่นร้าวสุดท้าย
            AddShard(c, c.MapId, new Vector3(-14.5f, 5.1f, 76.3f), m.Shard, 0.4f, 0.8f); // ชาร์ดลับปลายทาง

            GlacierScenery(c, m, -15f, 125f, 6001); // ฉากรอบด่าน (seed 6001)
        }

        // ------------------------------------------------------------------ level 2: Avalanche slope

        private static void BuildGlacier2(Context c) // สร้างด่าน 2: เนินหิมะถล่ม
        {
            var m = new GlacierMats(); // เตรียม material
            PrepareGlacier(c, m); // ตั้งหมอกและค่าร่วม
            StartIsland(c, 6f, 6f, GlacierBottomY); // แท่นเริ่มต้น 6x6

            // A: an iceberg, cracked slabs, a snowball sheet, then checkpoint 1 at the foot of the ramp.
            IceFloe(c, m, "Floe_A1", 0f, 0.3f, 6.8f, 2.6f, 2.6f, 1.8f, 5f, 0f);            // ภูเขาน้ำแข็งลอย ±1.8
            CrackedIceSlab(c, m, "Cracked_A2", -1.0f, 0.6f, 11.8f, 2.2f, 2.2f, 0.4f);       // แผ่นร้าว ช่องว่าง 2.6
            CrackedIceSlab(c, m, "Cracked_A3", 1.0f, 0.9f, 16.3f, 2.2f, 2.2f, 0.4f);        // แผ่นร้าว ช่องว่าง 2.3
            IcePad(c, m, "Causeway_A4", 1.0f, 0.9f, 22.3f, 1.4f, 5f, 0.10f, m.IceCap);       // ทางน้ำแข็งแคบ z 19.8 - 24.8
            IceFloe(c, m, "Floe_A5", 0f, 1.0f, 28.0f, 2.4f, 2.4f, 1.8f, 5f, 2.5f);           // ภูเขาน้ำแข็งลอย ±1.8
            CrackedIceSlab(c, m, "Cracked_A6", -1.0f, 1.0f, 32.6f, 2.2f, 2.2f, 0.4f);       // แผ่นร้าว z 31.5 - 33.7
            SnowballLanePad(c, m, "Ice_A7", RampFootY, 36f, 5f, 5.5f, 1.6f, 0.10f);      // แท่นก้อนหิมะกลิ้ง z 36 - 41
            AddCheckpoint(c, "Checkpoint_1", 0f, RampFootY, RampFootZ - 2f, 4f, m.Pillar, GlacierBottomY); // จุดเซฟ 1 ที่ตีนทางลาด

            // B: the 15 degree avalanche ramp, five ball lanes (x -4 A .. 4 E). A ball stops at the first boulder
            // in its lane, so only the strip below a boulder is safe. Boulders zigzag: C, D, B, C, E, A.
            SnowRamp(c, m); // ทางลาดหิมะลื่น
            CoverBoulder(c, m, "Boulder_R1_C", 0f, 4.0f, "Rock_1_H", 0f); // หินกำบังแถว 1 เลน C
            CoverBoulder(c, m, "Boulder_R2_D", 2f, 9.0f, "Rock_1_I", 90f); // หินกำบังแถว 2 เลน D
            CoverBoulder(c, m, "Boulder_R3_B", -2f, 14.0f, "Rock_1_H", 180f); // หินกำบังแถว 3 เลน B
            CoverBoulder(c, m, "Boulder_R4_C", 0f, 19.0f, "Rock_1_I", 270f); // หินกำบังแถว 4 เลน C
            CoverBoulder(c, m, "Boulder_R5_E", 4f, 24.0f, "Rock_1_H", 90f); // หินกำบังแถว 5 เลน E
            CoverBoulder(c, m, "Boulder_R6_A", -4f, 29.0f, "Rock_1_I", 0f); // หินกำบังแถว 6 เลน A

            // One ball per lane on its own rhythm; a ball meeting a boulder rolls round it into the next lane.
            RampSnowball(c, m, "Avalanche_A", -4f, 6f, 4.6f, 0f); // ก้อนหิมะถล่มเลน A
            RampSnowball(c, m, "Avalanche_B", -2f, 5.5f, 5.2f, -2.3f); // ก้อนหิมะถล่มเลน B
            RampSnowball(c, m, "Avalanche_C", 0f, 6f, 5.5f, -4.1f); // ก้อนหิมะถล่มเลน C
            RampSnowball(c, m, "Avalanche_D", 2f, 6.5f, 4.2f, -1.2f); // ก้อนหิมะถล่มเลน D
            RampSnowball(c, m, "Avalanche_E", 4f, 5.5f, 4.9f, -5.6f); // ก้อนหิมะถล่มเลน E

            float topY = RampSurfaceY(RampLength); // ความสูงบนสุดของทางลาด
            float topZ = RampZ(RampLength); // ตำแหน่ง z บนสุดของทางลาด (65)
            Slab(c, "Ramp_Top", 0f, topY, topZ + 0.75f, RampWidth, 1.5f, c.In.PlatformMaterial, m.Pillar, GlacierBottomY); // ลานบนยอดทางลาด
            AddCheckpoint(c, "Checkpoint_2", 0f, topY, topZ + 3.5f, 4f, m.Pillar, GlacierBottomY);                       // จุดเซฟ 2 บนยอด

            // C: causeway, iceberg, two cracked slabs (0.35 s), a tiny very slippery pad, the finish deck and dais.
            IcePad(c, m, "Causeway_C1", 0f, topY, topZ + 10f, 1.4f, 5f, 0.10f, m.IceCap);   // ทางน้ำแข็งแคบ
            IceFloe(c, m, "Floe_C2", 0f, topY, topZ + 16f, 2.4f, 2.4f, 1.8f, 5f, 1.2f);    // ภูเขาน้ำแข็งลอย ±1.8
            CrackedIceSlab(c, m, "Cracked_C3", 0f, topY + 0.3f, topZ + 21f, 2f, 2f, 0.35f);   // แผ่นร้าว
            CrackedIceSlab(c, m, "Cracked_C4", 1.0f, topY + 0.6f, topZ + 25.4f, 2f, 2f, 0.35f); // แผ่นร้าว
            IcePad(c, m, "Ice_C5", 0f, topY + 0.6f, topZ + 30f, 2.5f, 2.5f, 0.08f, m.IceCap); // แท่นจิ๋วลื่นมาก
            AddFinish(c, 0f, topY + 0.6f, topZ + 39f, 9f, 10f, m.Pillar, GlacierBottomY, weatherDais: true); // เส้นชัยพร้อมแท่นสภาพอากาศ

            // Secret branch off checkpoint 2 toward +X: 3.3 - 3.4 m gaps rising 0.4 m. Shard at the end.
            CrackedIceSlab(c, m, "Secret_1", 6.1f, topY + 0.4f, topZ + 5.0f, 1.4f, 1.4f, 0.35f); // ทางลับ: แผ่นร้าว 1
            CrackedIceSlab(c, m, "Secret_2", 10.85f, topY + 0.8f, topZ + 6.8f, 1.3f, 1.3f, 0.35f); // ทางลับ: แผ่นร้าว 2
            IcePad(c, m, "Secret_3", 15.4f, topY + 1.2f, topZ + 5.0f, 1.2f, 1.2f, 0.12f, m.IceCap); // ทางลับ: แท่นน้ำแข็งจิ๋ว
            AddShard(c, c.MapId, new Vector3(15.4f, topY + 2.3f, topZ + 5.0f), m.Shard, 0.4f, 0.8f); // ชาร์ดลับปลายทาง

            GlacierScenery(c, m, -15f, 135f, 6002); // ฉากรอบด่าน (seed 6002)
        }

        // ------------------------------------------------------------------ obstacle builders

        /// <summary>A slippery pad: a normal pad with <paramref name="cap"/> on top and an <see cref="IceSurface"/>.</summary>
        private static GameObject IcePad(Context c, GlacierMats m, string name, float x, float topY, float z, float sizeX, float sizeZ, // สร้างแท่นน้ำแข็งลื่น (พารามิเตอร์ต่อบรรทัดถัดไป)
            float traction, Material cap) // สร้างแท่นน้ำแข็งลื่น
        {
            Material previous = c.PadCapMaterial; // จำฝาครอบเดิมไว้
            c.PadCapMaterial = cap; // ใช้ฝาน้ำแข็งชั่วคราว
            GameObject pad = Slab(c, name, x, topY, z, sizeX, sizeZ, c.In.PlatformMaterial, m.Pillar, GlacierBottomY); // สร้างแท่นปกติ
            c.PadCapMaterial = previous; // คืนฝาครอบเดิม
            var ice = pad.AddComponent<IceSurface>(); // ทำให้ลื่น
            SetFields(ice, ("traction", traction * IceGripScale)); // ตั้งความเกาะพื้น
            return pad; // ส่งแท่นกลับ
        }

        /// <summary>
        /// A cracked ice slab: slippery, with crack lines on top; gives way after being stepped on
        /// (<see cref="CollapsingPlatform"/>: shakes, falls into the water, comes back after 3 s).
        /// </summary>
        private static GameObject CrackedIceSlab(Context c, GlacierMats m, string name, float x, float topY, float z, float sizeX, float sizeZ, float standSeconds) // สร้างแผ่นน้ำแข็งร้าว
        {
            var root = new GameObject(name); // วัตถุหลักของแผ่น
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = new Vector3(x, topY, z); // วางที่ผิวบน

            var box = root.AddComponent<BoxCollider>(); // พื้นที่ยืนได้
            box.size = new Vector3(sizeX, CrackedIceThickness, sizeZ); // ขนาดพื้น
            box.center = new Vector3(0f, -CrackedIceThickness * 0.5f, 0f); // ให้ผิวบนอยู่ที่ topY

            var visual = new GameObject("Visual"); // ส่วนที่มองเห็น (สั่นและตก)
            visual.transform.SetParent(root.transform, false); // ติดกับแผ่น
            Material previous = c.PadCapMaterial; // จำฝาครอบเดิม
            c.PadCapMaterial = m.IceCap; // ใช้ฝาน้ำแข็ง
            GameObject island = GrassIsland(c, name + "_Island", x, topY, z, sizeX, sizeZ, topY - CrackedIceThickness, null, visual.transform); // โมเดลก้อนหิน
            c.PadCapMaterial = previous; // คืนฝาครอบเดิม
            if (island == null) // ถ้าไม่มีโมเดล
            {
                Prim(PrimitiveType.Cylinder, "Slab", visual.transform, new Vector3(0f, -CrackedIceThickness * 0.5f, 0f), // ใช้ทรงกระบอกแทนโมเดล
                    new Vector3(sizeX, CrackedIceThickness * 0.5f, sizeZ), m.IceCap); // ใช้ทรงกระบอกแทน
            }

            // Crack lines on top: a fixed pattern scaled to the slab.
            float[] angles = { 20f, 75f, 125f, 160f, 50f }; // มุมของแต่ละรอยร้าว
            float[] offsetX = { -0.25f, 0.2f, -0.05f, 0.3f, -0.3f }; // ตำแหน่ง x (สัดส่วนของขนาด)
            float[] offsetZ = { 0.15f, -0.2f, 0.3f, 0.0f, -0.3f }; // ตำแหน่ง z (สัดส่วนของขนาด)
            float[] lengths = { 0.8f, 0.6f, 0.9f, 0.5f, 0.7f }; // ความยาวรอยร้าว (สัดส่วน)
            float minSize = Mathf.Min(sizeX, sizeZ); // ด้านที่สั้นกว่า
            for (int i = 0; i < angles.Length; i++) // วาดทีละรอย
            {
                Prim(PrimitiveType.Cube, "Crack", visual.transform, new Vector3(offsetX[i] * sizeX, 0.06f, offsetZ[i] * sizeZ), // วาดรอยร้าวเป็นแท่งบาง
                    new Vector3(0.07f, 0.03f, lengths[i] * minSize), m.Crack, new Vector3(0f, angles[i], 0f)); // แท่งบางสีเข้ม
            }

            var ice = root.AddComponent<IceSurface>(); // ทำให้ลื่น
            SetFields(ice, ("traction", 0.25f * IceGripScale)); // ตั้งความเกาะพื้น
            var platform = root.AddComponent<CollapsingPlatform>(); // ทำให้แตกและตกได้
            SetFields(platform, // ตั้งค่าการแตกของแผ่น
                ("standSeconds", standSeconds), // ยืนได้นานเท่านี้ก่อนแตก
                ("requireContinuousStand", false), // แตะครั้งเดียวก็นับเวลา
                ("visual", visual.transform), // ส่วนที่สั่นและตก
                ("shakeAmplitude", 0.05f), // แรงสั่นเตือน
                ("fallSeconds", 0.4f), // เวลาที่ตก
                ("fallDistance", topY - GlacierWaterY + 1.5f), // ตกลงไปใต้น้ำ
                ("goneSeconds", 3f), // หายไป 3 วินาที
                ("returnSeconds", 1.2f)); // เวลาลอยกลับขึ้นมา
            return root; // ส่งแผ่นกลับ
        }

        /// <summary>
        /// A drifting iceberg sliding side to side (<see cref="PlatformMover"/>, <paramref name="driftX"/> each way)
        /// with a slippery top (<see cref="IceSurface"/>, which also carries the rider).
        /// </summary>
        private static GameObject IceFloe(Context c, GlacierMats m, string name, float x, float topY, float z, float sizeX, float sizeZ, // สร้างภูเขาน้ำแข็งลอย (พารามิเตอร์ต่อบรรทัดถัดไป)
            float driftX, float periodSeconds, float phaseSeconds) // สร้างภูเขาน้ำแข็งลอย
        {
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = new Vector3(x, topY, z); // วางที่ผิวบน

            var box = root.AddComponent<BoxCollider>(); // พื้นที่ยืนได้
            box.size = new Vector3(sizeX, FloeColliderThickness, sizeZ); // ขนาดพื้น
            box.center = new Vector3(0f, -FloeColliderThickness * 0.5f, 0f); // ให้ผิวบนอยู่ที่ topY

            var visual = new GameObject("Visual"); // ส่วนที่มองเห็น
            visual.transform.SetParent(root.transform, false); // ติดกับภูเขาน้ำแข็ง
            float bottomY = GlacierWaterY - 1f; // ก้นอยู่ใต้น้ำ 1 m
            Material previous = c.PadCapMaterial; // จำฝาครอบเดิม
            c.PadCapMaterial = null; // ไม่ใส่ฝาครอบ
            GameObject berg = GrassIsland(c, name + "_Berg", x, topY, z, sizeX, sizeZ, bottomY, m.IceCap, visual.transform); // โมเดลก้อนน้ำแข็ง
            c.PadCapMaterial = previous; // คืนฝาครอบเดิม
            if (berg == null) // ถ้าไม่มีโมเดล
            {
                float height = topY - bottomY; // ความสูงทั้งก้อน
                Prim(PrimitiveType.Cube, "Berg", visual.transform, new Vector3(0f, -height * 0.5f, 0f), new Vector3(sizeX, height, sizeZ), m.IceCap); // ใช้กล่องแทน
            }

            var ice = root.AddComponent<IceSurface>(); // ผิวลื่น
            SetFields(ice, ("traction", FloeTraction)); // ตั้งความเกาะพื้น
            var mover = root.AddComponent<PlatformMover>(); // ให้เลื่อนไปมา
            SetFields(mover, ("travel", new Vector3(driftX, 0f, 0f)), ("periodSeconds", periodSeconds), ("phaseSeconds", phaseSeconds)); // เลื่อนซ้ายขวาตามจังหวะ
            return root; // ส่งกลับ
        }

        // ---- the level 2 ramp

        private static float RampTan => Mathf.Tan(RampAngleDeg * Mathf.Deg2Rad); // ค่า tan ของมุมทางลาด

        /// <summary>Unit normal of the ramp surface (tilted back toward -Z).</summary>
        private static Vector3 RampNormal => Quaternion.Euler(-RampAngleDeg, 0f, 0f) * Vector3.up; // ทิศตั้งฉากกับผิวทางลาด

        /// <summary>Unit direction straight up the ramp surface (+Z and up).</summary>
        private static Vector3 RampUphill => Quaternion.Euler(-RampAngleDeg, 0f, 0f) * Vector3.forward; // ทิศขึ้นเนิน

        /// <summary>Height of the ramp surface at <paramref name="d"/> horizontal metres from the foot.</summary>
        private static float RampSurfaceY(float d) => RampFootY + d * RampTan; // ความสูงผิวทางลาดที่ระยะ d

        /// <summary>World z at <paramref name="d"/> horizontal metres from the foot.</summary>
        private static float RampZ(float d) => RampFootZ + d; // ตำแหน่ง z ที่ระยะ d

        /// <summary>
        /// The smooth snow ramp: one tilted box (collider + snow look) with a slippery <see cref="IceSurface"/>,
        /// over rock blocks down to the water (visual only).
        /// </summary>
        private static void SnowRamp(Context c, GlacierMats m) // สร้างทางลาดหิมะ
        {
            float slopeLength = RampLength / Mathf.Cos(RampAngleDeg * Mathf.Deg2Rad); // ความยาวตามแนวเอียง
            Vector3 topMiddle = new Vector3(0f, RampSurfaceY(RampLength * 0.5f), RampZ(RampLength * 0.5f)); // จุดกลางผิวบน
            Vector3 center = topMiddle - RampNormal * (RampThickness * 0.5f); // จุดกลางของแผ่น
            GameObject ramp = Prim(PrimitiveType.Cube, "SnowRamp", c.Course, center, new Vector3(RampWidth, RampThickness, slopeLength), // สร้างแผ่นทางลาดเอียง
                m.SnowCap, new Vector3(-RampAngleDeg, 0f, 0f), keepCollider: true); // แผ่นเอียงที่เดินได้
            ramp.GetComponent<MeshRenderer>().receiveShadows = true; // ให้รับเงา
            var ice = ramp.AddComponent<IceSurface>(); // ทำให้ลื่น
            SetFields(ice, ("traction", RampTraction)); // ตั้งความเกาะพื้น

            // Rock body: block tops sit 0.3 m under the surface at their downhill end, so no gap shows.
            int index = 0; // ลำดับก้อนหิน
            for (float d0 = 0f; d0 < RampLength - 0.01f; d0 += RampBodySegment) // ไล่ตามความยาวทางลาด
            {
                float segment = Mathf.Min(RampBodySegment, RampLength - d0); // ความยาวท่อนนี้
                GrassIsland(c, "SnowRamp_Body_" + (++index), 0f, RampSurfaceY(d0) - 0.3f, RampZ(d0 + segment * 0.5f), // ก้อนหินท่อนนี้ใต้ทางลาด
                    RampWidth - 0.6f, segment, GlacierBottomY); // ก้อนหินใต้ทางลาด
            }
        }

        /// <summary>
        /// A cover boulder on lane <paramref name="x"/> at <paramref name="d"/> metres from the foot: a solid box
        /// <see cref="BoulderClearHeight"/> above the uphill ground (cannot be jumped), a KayKit rock fitted to it and
        /// a snow cap. Snowballs stop at its uphill face; the player hides below it.
        /// </summary>
        private static void CoverBoulder(Context c, GlacierMats m, string name, float x, float d, string model, float yaw) // สร้างหินกำบัง
        {
            float bottom = RampSurfaceY(d - BoulderDepth * 0.5f) - BoulderSink; // ก้นหิน (จมใต้พื้นด้านล่าง)
            float top = RampSurfaceY(d + BoulderDepth * 0.5f) + BoulderClearHeight; // ยอดหิน (สูงเกินกระโดด)
            float height = top - bottom; // ความสูงหิน (3.38 m)
            float z = RampZ(d); // ตำแหน่ง z

            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = new Vector3(x, bottom, z); // วางที่ก้นหิน
            var box = root.AddComponent<BoxCollider>(); // ตัวกันชน
            box.size = new Vector3(BoulderWidth, height, BoulderDepth); // ขนาดตัวกันชน
            box.center = new Vector3(0f, height * 0.5f, 0f); // ยกขึ้นครึ่งหนึ่ง

            Vector3 size = new Vector3(BoulderWidth, height, BoulderDepth); // ขนาดโมเดลที่ต้องการ
            if (FitModel(model, new Vector3(x, bottom, z), size, yaw, m.Boulder, root.transform) == null) // ใส่โมเดลหิน
                Prim(PrimitiveType.Cube, "Rock", root.transform, new Vector3(0f, height * 0.5f, 0f), size, m.Boulder); // ไม่มีโมเดล ใช้กล่องแทน
            Prim(PrimitiveType.Sphere, "SnowCap", root.transform, new Vector3(0f, height - 0.1f, 0f), // ใส่หิมะบนยอดหิน
                new Vector3(BoulderWidth * 0.8f, 0.5f, BoulderDepth * 0.8f), m.SnowCap); // หิมะบนยอด
        }

        /// <summary>
        /// Places a KayKit model (visual only) stretched to fill <paramref name="size"/> standing on
        /// <paramref name="bottomCenter"/>. <paramref name="yaw"/> must be a multiple of 90. Null when the model is missing.
        /// </summary>
        private static GameObject FitModel(string model, Vector3 bottomCenter, Vector3 size, float yaw, Material material, Transform parent) // วางโมเดลให้พอดีกล่อง
        {
            GameObject go = PlaceModel(model, bottomCenter, new Vector3(0f, yaw, 0f), Vector3.one, material, parent); // วางโมเดลขนาดเดิม
            if (go == null) return null; // ไม่มีโมเดล
            Bounds b = RendererBounds(go); // ขอบเขตโมเดล
            if (b.size.x < 0.01f || b.size.y < 0.01f || b.size.z < 0.01f) return go; // โมเดลแบนเกิน ไม่ยืด

            int quarter = ((Mathf.RoundToInt(yaw / 90f) % 4) + 4) % 4; // หมุนกี่ครั้งละ 90 องศา
            float sx = size.x / b.size.x, sy = size.y / b.size.y, sz = size.z / b.size.z; // ตัวคูณยืดแต่ละแกน
            go.transform.localScale = quarter % 2 == 1 ? new Vector3(sz, sy, sx) : new Vector3(sx, sy, sz); // หมุน 90/270 สลับแกน x กับ z
            b = RendererBounds(go); // วัดขอบเขตใหม่
            go.transform.position += new Vector3(bottomCenter.x - b.center.x, bottomCenter.y - b.min.y, bottomCenter.z - b.center.z); // เลื่อนให้ตรงตำแหน่ง
            return go; // ส่งโมเดลกลับ
        }

        /// <summary>
        /// An avalanche ball in lane <paramref name="x"/>: appears near the top, rolls down the slope and ends at the
        /// first boulder in its lane (run-time sweep, see <see cref="RollingHazard"/>) or at the foot; then restarts.
        /// </summary>
        private static void RampSnowball(Context c, GlacierMats m, string name, float x, float speed, float restartDelay, float phase) // สร้างก้อนหิมะถล่มบนทางลาด
        {
            Vector3 surfacePoint = new Vector3(x, RampSurfaceY(RampSpawnD), RampZ(RampSpawnD)); // จุดบนผิวที่เกิด
            Vector3 start = surfacePoint + RampNormal * (AvalancheRadius + BallLift); // ยกจุดศูนย์กลางขึ้นจากผิว
            float slopeDistance = (RampSpawnD - RampBallEndD) / Mathf.Cos(RampAngleDeg * Mathf.Deg2Rad); // ระยะกลิ้งตามแนวเอียง
            GameObject ball = Snowball(c, m, name, start, -RampUphill * slopeDistance, RampNormal, AvalancheRadius, AvalancheHitRadius, // สร้างก้อนหิมะกลิ้งลงทางลาด
                speed, restartDelay, phase, true); // สร้างก้อนหิมะที่หยุดเมื่อเจอสิ่งกีดขวาง
            SetFields(ball.GetComponent<RollingHazard>(), // ตั้งค่าการกลิ้งอ้อมหิน
                ("deflectAtBlockers", true), // เจอหินแล้วกลิ้งอ้อม
                ("deflectAxis", Vector3.right), // อ้อมไปทางแกน x
                ("deflectPreferSign", x < 0f ? 1f : -1f), // เลนนอกอ้อมเข้าหากลาง
                ("deflectLimit", RampWidth * 0.5f - AvalancheRadius), // ไม่ให้ตกขอบทางลาด
                ("groundNormal", RampNormal)); // พื้นคือผิวทางลาด
        }

        /// <summary>
        /// A narrow ice pad (<see cref="LanePadWidth"/> wide, on x 0) from <paramref name="zStart"/> along
        /// <paramref name="length"/>, with a snowball lane every <see cref="LaneSpacing"/>, chutes alternating sides.
        /// </summary>
        private static void SnowballLanePad(Context c, GlacierMats m, string name, float topY, float zStart, float length, // สร้างแท่นที่มีเลนก้อนหิมะ (พารามิเตอร์ต่อบรรทัดถัดไป)
            float speed, float restartDelay, float traction) // สร้างแท่นน้ำแข็งที่มีเลนก้อนหิมะ
        {
            IcePad(c, m, name, 0f, topY, zStart + length * 0.5f, LanePadWidth, length, traction, m.IceCap); // แท่นน้ำแข็ง
            float inner = LanePadWidth * 0.5f - 0.6f; // ปลายเส้นทางห่างขอบแท่น 0.6 m
            int lane = 0; // ลำดับเลน
            for (float z = zStart + 1f; z <= zStart + length - 0.9f; z += LaneSpacing, lane++) // เลนทุก ๆ 2 m
            {
                float side = lane % 2 == 0 ? -1f : 1f; // สลับฝั่งรางทุกเลน
                SweepSnowball(c, m, name + "_Lane" + lane, topY, z, side * inner, -side * inner, speed, restartDelay, -lane * 0.75f); // ก้อนหิมะเลนนี้ (เหลื่อมเวลากัน)
            }
        }

        /// <summary>
        /// A one-way snowball: from the top of a snowy chute on the <paramref name="fromX"/> side, across the pad at
        /// <paramref name="z"/>, off the far edge into the water (puff), then the next one starts.
        /// </summary>
        private static void SweepSnowball(Context c, GlacierMats m, string name, float surfaceY, float z, float fromX, float toX, // สร้างก้อนหิมะกลิ้งข้ามแท่น (พารามิเตอร์ต่อบรรทัดถัดไป)
            float speed, float restartDelay, float phase) // สร้างก้อนหิมะกลิ้งข้ามแท่น
        {
            float dir = Mathf.Sign(toX - fromX); // ทิศที่กลิ้ง (+1 หรือ -1)
            float edgeFrom = fromX - dir * 0.6f; // ขอบแท่นฝั่งเริ่ม
            float edgeTo = toX + dir * 0.6f; // ขอบแท่นฝั่งปลาย
            float rest = SnowballRadius + BallLift; // ความสูงจุดศูนย์กลางเหนือพื้น

            // The chute: a tilted snow slab from the pad edge up and out, on a rock post.
            float angle = Mathf.Atan2(ChuteRise, ChuteRun) * Mathf.Rad2Deg; // มุมเอียงของราง
            float slabLength = Mathf.Sqrt(ChuteRise * ChuteRise + ChuteRun * ChuteRun); // ความยาวรางตามแนวเอียง
            Quaternion tilt = Quaternion.Euler(0f, 0f, -dir * angle); // การหมุนของราง
            Vector3 normal = tilt * Vector3.up; // ทิศตั้งฉากกับผิวราง
            Vector3 topMiddle = new Vector3(edgeFrom - dir * ChuteRun * 0.5f, surfaceY + ChuteRise * 0.5f, z); // จุดกลางผิวราง
            Prim(PrimitiveType.Cube, name + "_Chute", c.Course, topMiddle - normal * (ChuteThickness * 0.5f), // สร้างรางหิมะเอียง
                new Vector3(slabLength, ChuteThickness, ChuteWidth), m.SnowCap, new Vector3(0f, 0f, -dir * angle), keepCollider: true); // แผ่นรางหิมะ
            float postX = edgeFrom - dir * (ChuteRun - 0.5f); // ตำแหน่งเสาค้ำราง
            float postTop = surfaceY + ChuteRise - 0.4f; // ยอดเสาค้ำ
            Prim(PrimitiveType.Cube, name + "_ChutePost", c.Course, new Vector3(postX, (postTop + GlacierWaterY - 1f) * 0.5f, z), // สร้างเสาค้ำราง
                new Vector3(0.9f, postTop - (GlacierWaterY - 1f), ChuteWidth * 0.8f), m.Pillar); // เสาหินค้ำราง

            // Path: chute top -> pad edge -> across -> just past the far edge -> into the water.
            Vector3 start = new Vector3(edgeFrom - dir * (ChuteRun - 0.3f), surfaceY + ChuteRise * ((ChuteRun - 0.3f) / ChuteRun), z) + normal * rest; // จุดเริ่มบนราง
            Vector3 atEdge = new Vector3(edgeFrom, surfaceY + rest, z); // ถึงขอบแท่น
            Vector3 farEdge = new Vector3(edgeTo + dir * 0.4f, surfaceY + rest, z); // เลยขอบฝั่งตรงข้าม
            Vector3 inWater = new Vector3(edgeTo + dir * 1.6f, GlacierWaterY + 0.2f, z); // ตกลงน้ำ
            GameObject ball = Snowball(c, m, name, start, inWater - start, Vector3.up, SnowballRadius, SnowballHitRadius, // สร้างก้อนหิมะตามเส้นทาง
                speed, restartDelay, phase, false); // สร้างก้อนหิมะ
            SetFields(ball.GetComponent<RollingHazard>(), // ตั้งเส้นทางของก้อนหิมะ
                ("waypoints", new[] { atEdge - start, farEdge - start, inWater - start }), // จุดผ่านตามเส้นทาง
                ("groundNormal", Vector3.up)); // พื้นเรียบแนวนอน
        }

        /// <summary>
        /// A rolling snowball (<see cref="RollingHazard"/> + trigger <see cref="KillVolume"/>) from <paramref name="start"/>
        /// along <paramref name="travel"/>, then pauses and restarts. With <paramref name="stopAtBlockers"/> it ends at the
        /// first solid collider in the way. A snow puff marks where it appears and ends.
        /// </summary>
        private static GameObject Snowball(Context c, GlacierMats m, string name, Vector3 start, Vector3 travel, Vector3 groundNormal, // สร้างก้อนหิมะกลิ้ง (พารามิเตอร์ต่อบรรทัดถัดไป)
            float radius, float hitRadius, float speed, float restartDelay, float phase, bool stopAtBlockers) // สร้างก้อนหิมะกลิ้ง
        {
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = start; // วางที่จุดเริ่ม

            var hit = root.AddComponent<SphereCollider>(); // พื้นที่ชน
            hit.isTrigger = true; // ชนแบบ trigger
            hit.radius = hitRadius; // รัศมีชน
            c.Result.Hazards.Add(root.AddComponent<KillVolume>()); // โดนแล้วตาย

            var spin = new GameObject("Spin"); // ส่วนที่หมุนตอนกลิ้ง
            spin.transform.SetParent(root.transform, false); // ติดกับลูกบอล
            MeshyPropBaker.PropMesh snow = MeshyPropBaker.BakeProp("Glacier", "Snowball", MeshyPropBaker.ZUp); // โมเดลก้อนหิมะจาก Meshy
            if (snow != null) // มีโมเดล
            {
                MeshyPropBaker.PlaceProp(snow, "Ball", spin.transform, Vector3.down * radius, Vector3.one * (radius * 2f)); // วางโมเดลขนาดพอดี
            }
            else // ไม่มีโมเดล ใช้ทรงกลมขาวกับจุดสีเข้ม
            {
                Prim(PrimitiveType.Sphere, "Ball", spin.transform, Vector3.zero, Vector3.one * (radius * 2f), m.Snowball); // ลูกบอลขาว
                float k = radius / 0.65f; // ตัวคูณขนาดจุด
                Prim(PrimitiveType.Cylinder, "Fleck", spin.transform, new Vector3(0f, 0.65f, 0.1f) * k, new Vector3(0.22f, 0.02f, 0.22f) * k, m.Crack); // จุดที่ 1
                Prim(PrimitiveType.Cylinder, "Fleck", spin.transform, new Vector3(0.45f, -0.3f, 0.3f) * k, new Vector3(0.18f, 0.02f, 0.18f) * k, m.Crack, new Vector3(0f, 0f, -60f)); // จุดที่ 2
                Prim(PrimitiveType.Cylinder, "Fleck", spin.transform, new Vector3(-0.4f, 0.1f, -0.4f) * k, new Vector3(0.18f, 0.02f, 0.18f) * k, m.Crack, new Vector3(30f, 0f, 70f)); // จุดที่ 3
            }

            Transform puff = SnowPuff(c, m, name + "_Puff", start, radius); // ฝุ่นหิมะตอนเกิด/หาย

            Vector3 axis = Vector3.Cross(groundNormal, travel.normalized); // แกนหมุนแบบกลิ้งไม่ไถล
            if (axis.sqrMagnitude < 0.0001f) axis = Vector3.right; // กันแกนเป็นศูนย์

            var roll = root.AddComponent<RollingHazard>(); // ตัวควบคุมการกลิ้ง
            SetFields(roll, // ตั้งค่าตัวควบคุมการกลิ้ง
                ("travel", travel), // ระยะทางที่กลิ้ง
                ("speed", speed), // ความเร็ว
                ("restartDelaySeconds", restartDelay), // พักก่อนเริ่มใหม่
                ("phaseSeconds", phase), // เหลื่อมเวลาเริ่ม
                ("spinVisual", spin.transform), // ส่วนที่หมุน
                ("spinAxis", axis.normalized), // แกนหมุน
                ("rollRadius", radius), // รัศมีสำหรับคำนวณการหมุน
                ("stopAtBlockers", stopAtBlockers), // หยุดเมื่อเจอสิ่งกีดขวางไหม
                ("blockerProbeRadius", radius - BallProbeInset), // รัศมีตรวจสิ่งกีดขวาง
                ("blockerGap", BallBlockerGap), // หยุดห่างสิ่งกีดขวางเท่านี้
                ("burstVisual", puff), // ฝุ่นหิมะ
                ("burstSeconds", SnowPuffSeconds), // เวลาแสดงฝุ่น
                ("burstAtStart", true)); // แสดงฝุ่นตอนเกิดด้วย
            return root; // ส่งกลับ
        }

        /// <summary>A small cluster of white spheres used as the snowball's puff; RollingHazard moves and scales it.</summary>
        private static Transform SnowPuff(Context c, GlacierMats m, string name, Vector3 position, float radius) // สร้างฝุ่นหิมะ
        {
            var root = new GameObject(name); // วัตถุหลักของฝุ่น
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = position; // วางที่ตำแหน่งที่ให้
            Vector3[] offsets = // ตำแหน่งก้อนฝุ่นแต่ละก้อน
            {
                Vector3.zero, new Vector3(0.6f, 0.15f, 0f), new Vector3(-0.6f, 0.1f, 0.1f), // ตำแหน่งก้อนฝุ่น 1-3
                new Vector3(0.1f, 0.25f, 0.6f), new Vector3(-0.1f, 0.05f, -0.6f), // ตำแหน่งก้อนฝุ่น 4-5
            };
            float[] sizes = { 1.2f, 0.75f, 0.7f, 0.75f, 0.65f }; // ขนาดก้อนฝุ่นแต่ละก้อน
            for (int i = 0; i < offsets.Length; i++) // สร้างทีละก้อน
            {
                Prim(PrimitiveType.Sphere, "Puff", root.transform, offsets[i] * radius, Vector3.one * (sizes[i] * radius), m.SnowCap); // ทรงกลมขาว
            }
            return root.transform; // ส่งกลับ
        }

        // ------------------------------------------------------------------ scenery

        /// <summary>
        /// Snowy banks, cliffs, peaks, pines and floating ice chunks (visual only, no shadows).
        /// Deterministic for a given <paramref name="seed"/>.
        /// </summary>
        private static void GlacierScenery(Context c, GlacierMats m, float zMin, float zMax, int seed) // สร้างฉากรอบด่านธารน้ำแข็ง
        {
            var rng = new System.Random(seed); // สุ่มแบบได้ผลเดิมทุกครั้ง
            string[] pines = { "Tree_4_A", "Tree_4_B", "Tree_4_C", "Tree_5_B" }; // โมเดลต้นสน
            string[] cliffs = { "Rock_1_J", "Rock_1_K", "Rock_1_L", "Rock_1_M" }; // โมเดลหน้าผา
            string[] peaks = { "Rock_4_D", "Rock_4_H", "Rock_4_C", "Rock_4_G" }; // โมเดลยอดเขาแหลม

            for (float z = zMin; z <= zMax; z += 16f) // ทุก 16 m ตามเส้นทาง
            {
                for (int s = 0; s < 2; s++) // ฝั่งซ้ายและขวา
                {
                    float side = s == 0 ? -1f : 1f; // -1 ซ้าย, +1 ขวา

                    // Snowy bank: inner edge at |x| >= 21, clear of the secret branches.
                    float sizeX = 14f + (float)rng.NextDouble() * 8f; // ความกว้างตลิ่ง
                    float sizeZ = 14f + (float)rng.NextDouble() * 4f; // ความยาวตลิ่ง
                    float topY = 0.5f + (float)rng.NextDouble() * 4.0f; // ความสูงตลิ่ง
                    float cx = side * (21f + sizeX * 0.5f + (float)rng.NextDouble() * 4f); // ตำแหน่ง x ของตลิ่ง
                    float cz = z + (float)rng.NextDouble() * 4f; // ตำแหน่ง z ของตลิ่ง
                    GrassIsland(c, "Bank_" + (side < 0f ? "L_" : "R_") + z, cx, topY, cz, sizeX, sizeZ, GlacierWaterY - 1f, m.PadRock, c.Scenery); // ตลิ่งหิมะ

                    int pineCount = 2 + rng.Next(2); // จำนวนต้นสน 2-3 ต้น
                    for (int i = 0; i < pineCount; i++) // วางต้นสนบนตลิ่ง
                    {
                        PlaceModel(pines[rng.Next(pines.Length)], // วางต้นสนแบบสุ่ม
                            new Vector3(cx + ((float)rng.NextDouble() - 0.5f) * sizeX * 0.7f, topY, cz + ((float)rng.NextDouble() - 0.5f) * sizeZ * 0.7f), // ตำแหน่งสุ่มบนตลิ่ง
                            new Vector3(0f, (float)rng.NextDouble() * 360f, 0f), Vector3.one * (1.5f + (float)rng.NextDouble() * 0.9f), m.Pine, c.Scenery); // ต้นสนสุ่มตำแหน่ง มุม ขนาด
                    }

                    // A cliff face and a sharp peak behind.
                    PlaceModel(cliffs[rng.Next(cliffs.Length)], // วางหน้าผาแบบสุ่ม
                        new Vector3(side * (36f + (float)rng.NextDouble() * 6f), GlacierWaterY - 2f, z + (float)rng.NextDouble() * 6f), // ตำแหน่งหน้าผาไกลออกไป
                        new Vector3(0f, (float)rng.NextDouble() * 360f, 0f), Vector3.one * (4.5f + (float)rng.NextDouble() * 1.5f), m.SnowRock, c.Scenery); // หน้าผาหิน
                    PlaceModel(peaks[rng.Next(peaks.Length)], // วางยอดเขาแบบสุ่ม
                        new Vector3(side * (48f + (float)rng.NextDouble() * 14f), GlacierWaterY - 2f, z + (float)rng.NextDouble() * 10f), // ตำแหน่งยอดเขาไกลกว่าหน้าผา
                        new Vector3(0f, (float)rng.NextDouble() * 360f, 0f), new Vector3(7f, 6f + (float)rng.NextDouble() * 3f, 7f), m.SnowRock, c.Scenery); // ยอดเขาแหลมด้านหลัง
                }
            }

            // Floating ice chunks on the water, away from the course line.
            for (int i = 0; i < 26; i++) // ก้อนน้ำแข็งลอย 26 ก้อน
            {
                float side = rng.Next(2) == 0 ? -1f : 1f; // สุ่มฝั่ง
                float x = side * (5f + (float)rng.NextDouble() * 24f); // ตำแหน่ง x ห่างเส้นทาง
                float z = zMin + (float)rng.NextDouble() * (zMax - zMin); // ตำแหน่ง z
                float radius = 1.0f + (float)rng.NextDouble() * 2.2f; // ขนาดก้อน
                Prim(PrimitiveType.Cylinder, "IceChunk", c.Scenery, new Vector3(x, GlacierWaterY + 0.02f, z), // สร้างก้อนน้ำแข็งลอยบนน้ำ
                    new Vector3(radius * 2f, 0.18f, radius * 1.6f), m.IceCap, // ขนาดและ material ของก้อนน้ำแข็ง
                    new Vector3(((float)rng.NextDouble() - 0.5f) * 8f, (float)rng.NextDouble() * 180f, ((float)rng.NextDouble() - 0.5f) * 8f)); // แผ่นน้ำแข็งเอียงเล็กน้อย
            }
        }
    }
}
#endif

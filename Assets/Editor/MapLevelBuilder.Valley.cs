using System.Collections.Generic; // ใช้ List
#if UNITY_EDITOR
using UnityEditor; // ใช้ API ของ Editor
using UnityEngine; // API หลักของ Unity
using WeatherForSale.Obby; // คอมโพเนนต์ของด่าน obby

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor ของเกม
{
    /// <summary>
    /// Valley layouts (story 004), both along +Z from the start pad at the origin.
    /// Level 1 "Canyon glide": glide (GlideZone / GlideMode) through a walled canyon in three legs split by two
    /// landing ledges, past hawks, arches, an overhang and spires; Shard in a side alcove. Walls, rock and river kill.
    /// Level 2 "Fans and wind vents" (ใบพัดและช่องลม): mesa pillars over a cloud chasm, fans, vents and two
    /// swinging bridge pairs. Reach used (moveSpeed 6, jumpSpeed 9, gravity 25): 4.3 m flat, 4.0 m with +0.5 m,
    /// 3.5 m with +1.0 m. Rule: no kill trigger (fan blade) inside a wind zone or vent column.
    /// </summary>
    internal static partial class MapLevelBuilder // ตัวสร้างด่าน (แบ่งไฟล์ตามแผนที่)
    {
        /// <summary>Bottom of the mesa pillars, just inside the cloud slab (its top is at -60).</summary>
        private const float ValleyBottomY = -61f; // ก้นเสาหินเมซา อยู่ในชั้นเมฆ

        private const float ValleyFogDensity = 0.009f; // ความหนาของหมอก
        private static readonly Color ValleyFogColor = new Color(0.86f, 0.90f, 0.98f); // สีหมอกฟ้าอมขาว

        /// <summary>Walkable box side of a floating rock as a fraction of its footprint.</summary>
        private const float FloatingRockWalkFraction = 0.75f; // สัดส่วนพื้นที่ยืนได้ของหินลอย

        /// <summary>Thickness of a floating rock's hill block, metres.</summary>
        private const float FloatingRockThickness = 1.8f; // ความหนาของหินลอย

        /// <summary>Columns of wind vents lift for this long above their grate (metres).</summary>
        private const float VentColumnWidth = 2.2f; // ความกว้างเสาลมของช่องลม

        /// <summary>Side of the Valley checkpoint pads, metres (was 5; smaller safe pads for the difficulty pass).</summary>
        private const float ValleyCheckpointSize = 4f; // ขนาดแท่นจุดเซฟในหุบเขา

        // ---- crumbling rocks (CollapsingPlatform) ----

        /// <summary>Seconds a secret-branch crumbling rock holds (shorter than the main path).</summary>
        private const float ValleySecretCrumbleStandSeconds = 0.7f; // เวลาที่หินร่วนทางลับยืนได้ก่อนพัง

        /// <summary>How far a crumbling rock drops before it vanishes, metres.</summary>
        private const float ValleyCrumbleFallDistance = 9f; // ระยะที่หินร่วนตกลงก่อนหาย

        /// <summary>Seconds a crumbled rock stays gone before it rises back.</summary>
        private const float ValleyCrumbleGoneSeconds = 2.5f; // เวลาที่หินร่วนหายไปก่อนกลับ

        /// <summary>Seconds a crumbled rock takes to rise back into place.</summary>
        private const float ValleyCrumbleReturnSeconds = 1.0f; // เวลาที่หินร่วนลอยกลับที่เดิม

        /// <summary>Peak shake of a crumbling rock's visual during its warning, metres (bigger than the mushroom default so it reads at a distance).</summary>
        private const float ValleyCrumbleShake = 0.09f; // แรงสั่นเตือนของหินร่วน

        /// <summary>Degrees a crumbling rock's visual tilts while it falls away.</summary>
        private const float ValleyCrumbleTiltDegrees = 18f; // มุมเอียงตอนหินร่วนตก

        // ---- fans ----

        /// <summary>Gap between a giant fan's blade tip and its support tower, metres (keeps the blades out of the tower).</summary>
        private const float ValleyFanTowerClearance = 1.1f; // ระยะห่างปลายใบพัดกับเสาค้ำ

        /// <summary>Sweeper (flat fan on a raft): height of the blades' underside above the deck, metres.</summary>
        private const float ValleySweeperBladeBottom = 0.2f; // ความสูงใต้ใบพัดกวาดเหนือพื้นแพ

        /// <summary>Sweeper blade thickness, metres (top at 0.5 m: a normal jump, apex 1.6 m, clears it).</summary>
        private const float ValleySweeperBladeThickness = 0.3f; // ความหนาใบพัดกวาด (กระโดดข้ามได้)

        /// <summary>Sweeper blade width (across the direction it sweeps), metres.</summary>
        private const float ValleySweeperBladeWidth = 0.35f; // ความกว้างใบพัดกวาด

        /// <summary>Radius of the sweeper's central post; the blades start here, metres.</summary>
        private const float ValleySweeperHubRadius = 0.2f; // รัศมีแกนกลางของใบพัดกวาด

        // ---- bridges ----

        /// <summary>Length of one bridge plank along the deck, metres. A missing plank pair is a 1.2 m hole you must hop.</summary>
        private const float ValleyPlankLength = 0.6f; // ความยาวแผ่นไม้สะพานหนึ่งแผ่น
        /// <summary>Swing of each bridge section, degrees (steady): reach about 2.7 m on the 12 m ropes.</summary>
        private const float Valley2PairSwingDegrees = 13f; // มุมแกว่งของสะพานแต่ละท่อน
        /// <summary>Gap left between the two sections of a zone when they meet, metres (they never overlap).</summary>
        private const float Valley2PairMeetGap = 0.15f; // ช่องว่างตอนสะพานสองท่อนแกว่งมาชนกัน
        /// <summary>Meshy bridge plank drawn this tall (board plus its rope posts), metres.</summary>
        private const float ValleyPlankModelHeight = 0.5f; // ความสูงโมเดลแผ่นไม้สะพาน
        /// <summary>Height of the board's top above the plank model's bottom, metres (it sits on the deck surface).</summary>
        private const float ValleyPlankModelBoardTop = 0.27f; // ความสูงผิวไม้จากก้นโมเดล

        // ---- level 2 tuning ----

        /// <summary>Level 2 bridge gust speed, m/s (decks are 2.2 m wide).</summary>
        private const float Valley2BridgeGustSpeed = 1.5f; // ความเร็วลมบนสะพาน (เดิม 3.4 แรงเกินไป)
        /// <summary>Level 2 bridges: rope length (metres). Longer ropes = a longer, slower arc.</summary>
        private const float Valley2BridgeRope = 12f; // ความยาวเชือกสะพาน
        /// <summary>Level 2 bridges: deck end to pad edge at the widest swing, metres (the deck never touches a pad).</summary>
        private const float Valley2BridgeClearance = 0.7f; // ระยะห่างปลายสะพานกับขอบแท่นตอนแกว่งสุด
        /// <summary>Level 2 bridges: deck width, metres.</summary>
        private const float Valley2BridgeDeckWidth = 2.2f; // ความกว้างพื้นสะพาน
        /// <summary>Level 2: the static rock between the two bridges (Z depth; 2.6 m wide), metres.</summary>
        private const float Valley2MidRockSize = 2.6f; // ความลึกหินนิ่งระหว่างสองสะพาน
        /// <summary>Level 2: finish deck centre past the vent-3 landing centre, metres (deck starts 2.2 m past the vent column).</summary>
        private const float Valley2FinishAfterLanding = 7.8f; // ระยะจากจุดลงช่องลม 3 ถึงเส้นชัย
        /// <summary>
        /// Bridge 1 swing: amplitude 10 - 18 deg drifting over 9.7 s, average period 4.0 s sped up / slowed by a
        /// 0.5 rad wobble over 6.1 s (single swings about 3 - 6 s). Boarding gap at the smallest swing 2.3 m.
        /// </summary>
        private static readonly BridgeSwing Valley2Bridge1Swing = new BridgeSwing(14f, 4f, 4.0f, 9.7f, 0.5f, 6.1f, 0f); // ค่าแกว่งของสะพาน 1
        /// <summary>
        /// Bridge 2 swing: amplitude 12 - 18 deg over 8.3 s, average period 4.6 s with a 0.4 rad wobble over 7.7 s
        /// (single swings about 3.7 - 6 s), 1.3 s offset. Boarding gap at the smallest swing 1.9 m.
        /// </summary>
        private static readonly BridgeSwing Valley2Bridge2Swing = new BridgeSwing(15f, 3f, 4.6f, 8.3f, 0.4f, 7.7f, 1.3f); // ค่าแกว่งของสะพาน 2

        /// <summary>Tuning of an <see cref="IrregularSwing"/> bridge (degrees, seconds, radians).</summary>
        private readonly struct BridgeSwing // ค่าการแกว่งของสะพาน
        {
            public readonly float BaseAmplitude, AmplitudeVariation, Period, AmplitudePeriod, Wobble, WobblePeriod, Phase; // ค่าแอมพลิจูด คาบ การส่าย และเฟส

            public BridgeSwing(float baseAmplitude, float amplitudeVariation, float period, float amplitudePeriod, // ตัวสร้างค่าการแกว่ง
                float wobble, float wobblePeriod, float phase) // พารามิเตอร์การส่ายและเฟส
            {
                BaseAmplitude = baseAmplitude; // แอมพลิจูดพื้นฐาน
                AmplitudeVariation = amplitudeVariation; // แอมพลิจูดที่เปลี่ยนได้
                Period = period; // คาบการแกว่ง
                AmplitudePeriod = amplitudePeriod; // คาบที่แอมพลิจูดเปลี่ยน
                Wobble = wobble; // ขนาดการส่ายจังหวะ
                WobblePeriod = wobblePeriod; // คาบของการส่าย
                Phase = phase; // เฟสเริ่มต้น
            }

            /// <summary>Widest swing, degrees.</summary>
            public float MaxAmplitude => BaseAmplitude + Mathf.Abs(AmplitudeVariation); // มุมแกว่งกว้างสุด
        }

        // ---- level 1: canyon glide ----

        /// <summary>Canyon floor (river bed) height, metres. The river kill slab's top is <see cref="GlideFloorKillTop"/>.</summary>
        private const float GlideFloorY = -12f; // ความสูงพื้นหุบเขา (ท้องแม่น้ำ)
        private const float GlideFloorKillTop = -11.8f; // ยอดแผ่นตายเหนือแม่น้ำ
        /// <summary>Top of the canyon walls, metres (far above every glide ceiling: no flying over).</summary>
        private const float GlideWallTopY = 24f; // ยอดกำแพงหุบเขา (บินข้ามไม่ได้)
        private const float GlideWallThickness = 6f; // ความหนากำแพงหุบเขา
        /// <summary>Canyon walls are built in blocks this long along Z, metres.</summary>
        private const float GlideWallSegment = 3f; // ความยาวกำแพงแต่ละท่อน
        /// <summary>Kill triggers sit this far inside the visible rock faces, metres (a graze is forgiven).</summary>
        private const float GlideKillInset = 0.2f; // ระยะที่ตัวตายอยู่ลึกเข้าไปในหิน (เฉี่ยวได้)
        // A darker strata band on every wall block, above any head height.
        private const float GlideWallBandY = 7f, GlideWallBandHeight = 1.2f, GlideWallBandProtrude = 0.15f, GlideWallBandDepth = 0.5f; // ความสูงและขนาดแถบชั้นหินสีเข้ม
        /// <summary>The canyon runs from behind the start pad to the far edge of the finish pad (level 2 joins on there when merged).</summary>
        private const float GlideCourseStartZ = -9f, GlideCourseEndZ = 177f; // จุดเริ่มและจุดจบของหุบเขา
        /// <summary>Glide ceiling (feet) above each launch edge, metres.</summary>
        private const float GlideCeilingAboveLaunch = 2.5f; // เพดานร่อนเหนือขอบจุดกระโดด
        /// <summary>Landing zones reach this far above the leg's ceiling, metres.</summary>
        private const float GlideLandingHeadroom = 2f; // โซนลงจอดสูงเกินเพดานเท่านี้
        /// <summary>Landing ledge pads (checkpoint / finish) are this square, metres; an apron of <see cref="GlideApronLength"/> lies in front.</summary>
        private const float GlideLedgeSize = 6f; // ขนาดแท่นลงจอด
        private const float GlideApronLength = 4f; // ความยาวลานหน้าแท่นลงจอด
        // Launch trigger: starts this far past the edge, this deep, from this far below to this far above the pad top.
        private const float GlideLaunchGap = 0.4f, GlideLaunchDepth = 3.6f, GlideLaunchBelow = 6f, GlideLaunchAbove = 3f; // ขนาดและตำแหน่งตัวเริ่มร่อน
        private const float GlideRiverWidth = 3.2f; // ความกว้างแม่น้ำ
        /// <summary>Hawk kill box (wingspan, height, length), metres; the model's wings reach 2.6 m.</summary>
        private static readonly Vector3 HawkHitbox = new Vector3(1.5f, 0.45f, 0.8f); // ขนาดกล่องชนของเหยี่ยว

        /// <summary>A canyon control point: centre X and the half-widths to the left / right wall faces at Z.</summary>
        private readonly struct CanyonPoint // จุดควบคุมรูปร่างหุบเขา
        {
            public readonly float Z, X, HalfLeft, HalfRight; // ตำแหน่ง z, กึ่งกลาง x และครึ่งความกว้างซ้ายขวา

            public CanyonPoint(float z, float x, float halfLeft, float halfRight) // ตัวสร้างจุดควบคุม
            {
                Z = z; X = x; HalfLeft = halfLeft; HalfRight = halfRight; // เก็บค่าทั้งหมด
            }
        }

        /// <summary>
        /// Level 1 canyon (interpolated linearly between points, sampled per wall block). Pinches: z 27 - 36
        /// (half-width 3.8), 105.5 - 111 and 149 - 156 (3.4). Side alcove on the left z 78 - 93 (5 m deep).
        /// Ledges: z 46 - 58 and 117 - 129 (half-width 4.5).
        /// </summary>
        private static readonly CanyonPoint[] Valley1Canyon = // จุดควบคุมหุบเขาด่าน 1
        {
            new CanyonPoint(-9f, 0f, 5f, 5f), // หลังแท่นเริ่ม
            new CanyonPoint(4f, 0f, 5f, 5f), // ปากหุบเขา
            new CanyonPoint(10f, 1f, 7f, 7f), // หุบเขากว้างขึ้น
            new CanyonPoint(22f, 2.5f, 7f, 7f), // ก่อนช่องแคบ 1
            new CanyonPoint(27f, 2f, 3.8f, 3.8f), // ช่องแคบ 1 เริ่ม
            new CanyonPoint(36f, 1f, 3.8f, 3.8f), // ช่องแคบ 1 จบ
            new CanyonPoint(41f, -0.5f, 6f, 6f), // กว้างขึ้นก่อนแท่นลงจอด 1
            new CanyonPoint(46f, -2f, 4.5f, 4.5f), // แท่นลงจอด 1 เริ่ม
            new CanyonPoint(58f, -2f, 4.5f, 4.5f), // แท่นลงจอด 1 จบ
            new CanyonPoint(64f, -0.5f, 6f, 6f), // ช่วงร่อนที่ 2
            new CanyonPoint(74f, 2f, 6.5f, 6.5f), // ก่อนซอกหลบด้านซ้าย
            new CanyonPoint(77.9f, 2f, 6f, 6f), // ก่อนซอกหลบทันที
            new CanyonPoint(78f, 2f, 11f, 6f), // ซอกหลบซ้ายลึก 5 m เริ่ม
            new CanyonPoint(92.9f, 1.4f, 11f, 6f), // ซอกหลบซ้ายจบ
            new CanyonPoint(93f, 1.4f, 6f, 6f), // หลังซอกหลบ
            new CanyonPoint(103f, 0.5f, 6f, 6f), // ก่อนช่องแคบ 2
            new CanyonPoint(105.5f, 0f, 3.4f, 3.4f), // ช่องแคบ 2 เริ่ม
            new CanyonPoint(111f, 0f, 3.4f, 3.4f), // ช่องแคบ 2 จบ
            new CanyonPoint(117f, -1f, 4.5f, 4.5f), // แท่นลงจอด 2 เริ่ม
            new CanyonPoint(129f, -1f, 4.5f, 4.5f), // แท่นลงจอด 2 จบ
            new CanyonPoint(134f, 0f, 6.5f, 6.5f), // ช่วงร่อนที่ 3
            new CanyonPoint(144f, 2f, 6.5f, 6.5f), // ก่อนช่องแคบ 3
            new CanyonPoint(149f, 2f, 3.4f, 3.4f), // ช่องแคบ 3 เริ่ม
            new CanyonPoint(156f, 1f, 3.4f, 3.4f), // ช่องแคบ 3 จบ
            new CanyonPoint(160f, 0f, 6f, 6f), // กว้างขึ้นก่อนเส้นชัย
            new CanyonPoint(166f, 0f, 4.5f, 4.5f), // แท่นเส้นชัยเริ่ม
            new CanyonPoint(177f, 0f, 4.5f, 4.5f), // ปลายหุบเขา
        };

        private sealed class ValleyMats // ชุด material ของหุบเขา
        {
            // The KayKit hills / rocks keep their palette; this tint turns the green grass top golden-orange and the grey rock body orange.
            public readonly Material PadRock = PaletteMat("Obby_VY_PaletteSandstone", new Color(1.7f, 1.0f, 0.42f)); // หินแท่นสีหินทรายส้มทอง
            // Crumbling rocks: darker, redder sandstone so they read as different before you step on them.
            public readonly Material CrumbleRock = PaletteMat("Obby_VY_PaletteCrumble", new Color(1.15f, 0.52f, 0.34f)); // หินร่วนสีแดงเข้มกว่า ดูออกว่าจะพัง
            public readonly Material DryTree = PaletteMat("Obby_VY_PaletteDryTree", new Color(0.95f, 1.0f, 0.55f)); // ต้นไม้แห้ง
            public readonly Material Pillar = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_Sandstone", new Color(0.85f, 0.50f, 0.30f)); // เสาหินทราย
            public readonly Material Tower = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_TowerRock", new Color(0.72f, 0.42f, 0.26f)); // เสาค้ำใบพัดและสะพาน
            public readonly Material FanBlade = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_FanBlade", new Color(0.93f, 0.95f, 1.00f)); // ใบพัดสีขาว
            public readonly Material FanHub = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_FanHub", new Color(0.45f, 0.30f, 0.22f)); // แกนใบพัด
            public readonly Material Plank = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_Plank", new Color(0.78f, 0.56f, 0.34f)); // แผ่นไม้สะพาน
            public readonly Material Rope = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_Rope", new Color(0.92f, 0.86f, 0.68f)); // เชือกสะพาน
            public readonly Material VentDark = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_VentGrate", new Color(0.16f, 0.14f, 0.18f)); // ตะแกรงช่องลมสีเข้ม
            public readonly Material VentRim = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_VentRim", new Color(0.95f, 0.90f, 0.80f)); // ขอบช่องลม
            public readonly Material Air = AirMat("Obby_VY_AirColumn", new Color(0.85f, 0.95f, 1.00f, 0.22f)); // เสาลมโปร่งแสง
            public readonly Material Streak = AirMat("Obby_VY_WindStreak", new Color(1f, 1f, 1f, 0.75f)); // เส้นลมสีขาว
            public readonly Material Shard = GlowMat("Obby_VY_Shard", new Color(0.62f, 0.22f, 1.00f), 2.2f); // ชาร์ดเรืองแสงสีม่วง
            // Level 1 glide canyon.
            public readonly Material CanyonWall = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_CanyonWall", new Color(0.82f, 0.48f, 0.29f)); // กำแพงหุบเขา
            public readonly Material CanyonBand = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_CanyonBand", new Color(0.62f, 0.35f, 0.23f)); // แถบชั้นหินสีเข้ม
            public readonly Material ArchRock = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_ArchRock", new Color(0.70f, 0.40f, 0.25f)); // หินซุ้มโค้งและเสาหิน
            public readonly Material RiverBed = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_RiverBed", new Color(0.42f, 0.30f, 0.22f)); // ท้องแม่น้ำ
            public readonly Material River = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_River", new Color(0.30f, 0.62f, 0.72f)); // น้ำในแม่น้ำ
            public readonly Material HawkBrown = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_HawkBrown", new Color(0.30f, 0.19f, 0.12f)); // ตัวเหยี่ยวสีน้ำตาล
            public readonly Material HawkWhite = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_HawkWhite", new Color(0.97f, 0.95f, 0.90f)); // ส่วนสีขาวของเหยี่ยว
            public readonly Material HawkBeak = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_HawkBeak", new Color(0.98f, 0.76f, 0.22f)); // ปากเหยี่ยวสีเหลือง
            public readonly Material GliderLeaf = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_GliderLeaf", new Color(0.90f, 0.97f, 0.74f)); // ผ้าใบเครื่องร่อน
            public readonly Material GliderFrame = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_GliderFrame", new Color(0.66f, 0.50f, 0.32f)); // โครงไม้เครื่องร่อน
        }

        private static void PrepareValley(Context c, ValleyMats m) // ตั้งค่าร่วมของด่านหุบเขา
        {
            c.Result.HazardTopY = -60f; // ต่ำกว่านี้ = ตาย
            c.PadMaterial = m.PadRock; // แท่นใช้หินทราย
            RenderSettings.fog = true; // เปิดหมอก
            RenderSettings.fogMode = FogMode.ExponentialSquared; // หมอกแบบหนาขึ้นเร็วตามระยะ
            RenderSettings.fogColor = ValleyFogColor; // สีหมอก
            RenderSettings.fogDensity = ValleyFogDensity; // ความหนาหมอก
        }

        // ------------------------------------------------------------------ level 1: Canyon glide
        // Glide (GlideZone defaults): forward 8 m/s (7 climbing, 9.5 diving), A/D 6 m/s, sink 1.1, W +2.6, S -5,
        // ceiling 2.5 m above each launch edge. Heights below are feet heights.

        private static void BuildValley1(Context c) // สร้างด่าน 1: ร่อนผ่านหุบเขา
        {
            var m = new ValleyMats(); // เตรียม material
            PrepareValley(c, m); // ตั้งหมอกและค่าร่วม
            StartIsland(c, 6f, 6f, GlideFloorY); // แท่นเริ่มต้นบนหน้าผา
            GameObject glider = GliderVisual(c, m); // เครื่องร่อนของ Sam
            CanyonWalls(c, m, Valley1Canyon); // กำแพงหุบเขาสองข้าง
            CanyonFloor(c, m, Valley1Canyon); // พื้นแม่น้ำและแผ่นตาย

            // Leg 1 (launch top 0, ceiling 2.5): a tilted loop patrol, a pinch under a stone arch (underside 0.8:
            // dive to feet <= -0.4), then a figure-8 pair at two heights before the first ledge (top -2: climb back).
            GlideLaunch(c, m, "Launch_1", 0f, 0f, 3f, glider); // จุดเริ่มร่อนช่วง 1
            AddHawk(c, m, "Hawk_1_Loop", new Vector3(2.5f, 0f, 21f), HawkPattern.Loop, new Vector3(4.5f, 1.5f, 2.5f), 4.2f, 0f); // เหยี่ยวบินวนเอียง
            // Extra hawks (user: more to dodge): a sweep right after launch.
            AddHawkInCanyon(c, m, "Hawk_1_SweepEarly", 12f, 0f, -1.4f, HawkPattern.Sweep, new Vector3(4.0f, 0.4f, 0.8f), 2.8f, 0.4f); // เหยี่ยวกวาดหลังกระโดดทันที
            StoneArch(c, m, Valley1Canyon, "Arch_1", 31.5f, 3f, 0.8f, 9f); // ซุ้มหินโค้งให้มุดลอด
            AddHawk(c, m, "Hawk_1_PairLow", new Vector3(-0.35f, -3.2f, 40.5f), HawkPattern.FigureEight, new Vector3(3.0f, 0.5f, 2.0f), 4.4f, 0f); // เหยี่ยวเลข 8 ตัวล่าง
            AddHawk(c, m, "Hawk_1_PairHigh", new Vector3(-0.35f, 0.6f, 40.5f), HawkPattern.FigureEight, new Vector3(3.0f, 0.5f, 2.0f), 4.4f, 2.2f); // เหยี่ยวเลข 8 ตัวบน
            GlideLedge(c, m, Valley1Canyon, "Checkpoint_1", -2f, -2f, 54f, -2f + GlideCeilingAboveLaunch, false); // แท่นลงจอดจุดเซฟ 1 (ลาน z 47-51, แท่น 51-57)

            // Leg 2 (launch top -2, ceiling 0.5): a hawk diving across the path, the Shard alcove on the left
            // (z 78 - 93, Shard low at y -7 behind a circling hawk; climb back by gliding up), then a pinch with a
            // rock overhang from the right: thread the 2 m slot on the left, or dive under it (feet <= -2.6).
            float ceiling2 = -2f + GlideCeilingAboveLaunch; // เพดานร่อนช่วง 2
            GlideLaunch(c, m, "Launch_2", -2f, -2f, 57f, glider); // จุดเริ่มร่อนช่วง 2
            AddHawkInCanyon(c, m, "Hawk_2_SweepEarly", 63f, 0f, -3.4f, HawkPattern.Sweep, new Vector3(4.0f, 0.4f, 0.8f), 2.6f, 1.1f); // เหยี่ยวกวาดต้นช่วง 2
            AddHawk(c, m, "Hawk_2_Dive", new Vector3(1.0f, -2.0f, 70f), HawkPattern.Dive, new Vector3(4.5f, 2.3f, -5f), 3.4f, 0f, 0.45f, 6f); // เหยี่ยวพุ่งข้ามทาง
            SampleCanyon(Valley1Canyon, 84f, out float alcoveX, out _, out _); // หากึ่งกลางหุบเขาที่ซอกหลบ
            AddHawk(c, m, "Hawk_2_AlcoveGuard", new Vector3(alcoveX - 6.2f, -6.6f, 84f), HawkPattern.Loop, new Vector3(1.5f, 0f, 3.2f), 3.0f, 0.6f); // เหยี่ยวเฝ้าชาร์ดในซอกหลบ
            AddShard(c, c.MapId, new Vector3(alcoveX - 8.5f, -7.0f, 84f), m.Shard, 0.4f, 0.8f); // ชาร์ดลับในซอกหลบ
            // No updraft here (play-test): climb back from the alcove with W / hold Jump while gliding.
            SampleCanyon(Valley1Canyon, 108.25f, out float shelfX, out _, out float shelfRight); // หาตำแหน่งช่องแคบที่มีหินยื่น
            AddHawkInCanyon(c, m, "Hawk_2_EightMid", 99f, 0.3f, -2.8f, HawkPattern.FigureEight, new Vector3(3.2f, 0.6f, 2.0f), 4.0f, 0.9f); // เหยี่ยวเลข 8 กลางช่วง
            RockSlab(c, m, "Overhang_2", shelfX - 1.4f, shelfX + shelfRight + 1f, 108.25f, 2.5f, -1.0f, 8f); // หินยื่นจากผนังขวา
            AddHawkInCanyon(c, m, "Hawk_2_SweepLate", 115f, 0f, -3.2f, HawkPattern.Sweep, new Vector3(3.8f, 0.3f, 0.8f), 2.6f, 0.2f); // เหยี่ยวกวาดท้ายช่วง 2
            GlideLedge(c, m, Valley1Canyon, "Checkpoint_2", -1f, -1f, 125f, ceiling2, false); // แท่นลงจอดจุดเซฟ 2 (ลาน z 118-122, แท่น 122-128)

            // Leg 3 (launch top -1, ceiling 1.5): a stacked pair sweeping across in opposite phase (pick a height),
            // a tall rock spire mid-canyon and a low one by the right wall, a pinch under an arch (underside 0:
            // feet <= -1.2), a last diving hawk, then the finish ledge (top 0).
            float ceiling3 = -1f + GlideCeilingAboveLaunch; // เพดานร่อนช่วง 3
            GlideLaunch(c, m, "Launch_3", -1f, -1f, 128f, glider); // จุดเริ่มร่อนช่วง 3
            AddHawk(c, m, "Hawk_3_SweepLow", new Vector3(0.6f, -3.4f, 137f), HawkPattern.Sweep, new Vector3(4.2f, 0.3f, 0.8f), 3.0f, 0f); // เหยี่ยวกวาดตัวล่าง
            AddHawk(c, m, "Hawk_3_SweepHigh", new Vector3(0.6f, 0.4f, 137f), HawkPattern.Sweep, new Vector3(4.2f, 0.3f, 0.8f), 3.0f, 1.5f); // เหยี่ยวกวาดตัวบน (จังหวะตรงข้าม)
            AddHawkInCanyon(c, m, "Hawk_3_LoopMid", 132f, -0.5f, -2.2f, HawkPattern.Loop, new Vector3(3.6f, 1.2f, 2.0f), 3.8f, 1.3f); // เหยี่ยววนกลางช่วง
            RockSpire(c, m, "Spire_3a", 2.0f, 144f, 1.0f, 6f); // เสาหินสูงกลางหุบเขา
            RockSpire(c, m, "Spire_3b", 4.6f, 147.5f, 1.0f, -2.5f); // เสาหินเตี้ยข้างผนังขวา
            StoneArch(c, m, Valley1Canyon, "Arch_3", 152.5f, 3f, 0.0f, 9f); // ซุ้มหินโค้งต่ำ
            AddHawk(c, m, "Hawk_3_Dive", new Vector3(0f, -1.2f, 162f), HawkPattern.Dive, new Vector3(4.0f, 2.0f, -4.5f), 3.2f, 0.7f, 0.45f, 6f); // เหยี่ยวพุ่งตัวสุดท้าย
            GlideLedge(c, m, Valley1Canyon, "FinishPad", 0f, 0f, 174f, ceiling3, true); // แท่นเส้นชัย (ลาน z 167-171, เส้นชัย 171-177)
            SetFields(c.Course.Find("Launch_3").GetComponent<GlideZone>(), // ช่วงร่อนสุดท้าย: ผูกจุดลงจอด
                ("landingApron", c.Course.Find("FinishPad_Apron").GetComponent<Collider>()), // พื้นก่อนเส้นชัย
                ("landingPad", c.Course.Find("FinishPad").GetComponent<Collider>())); // แท่นเส้นชัย

            ValleyScenery(c, m, -20f, 180f, 4001, false); // ฉากรอบด่าน ไม่มีเส้นลม
            int hidden = CullSceneryBehindCanyonWalls(c); // ลบฉากที่ถูกกำแพงบัง
            if (hidden > 0) Debug.Log("[MapLevelBuilder] valley 1: removed " + hidden + " scenery piece(s) beside the canyon (out of sight while gliding)."); // แจ้งจำนวนที่ลบใน Console
        }

        /// <summary>
        /// The canyon walls hide everything beside them, so this removes each scenery piece along the canyon (or up to
        /// <see cref="BehindStartReach"/> before it) lying outside the walls. Saves draw calls. Returns the number removed.
        /// </summary>
        private static int CullSceneryBehindCanyonWalls(Context c) // ลบฉากที่อยู่หลังกำแพงหุบเขา
        {
            Transform group = c.Course.Find("CanyonWalls"); // หากลุ่มกำแพง
            if (group == null || c.Scenery == null) return 0; // ไม่มีกำแพงหรือฉาก ไม่ต้องทำ
            var walls = new List<Bounds>(); // ขอบเขตของกำแพงทั้งหมด
            foreach (Transform w in group) // ไล่ทุกชิ้นในกลุ่มกำแพง
            {
                if (!(w.name.StartsWith("Wall_L_") || w.name.StartsWith("Wall_R_")) || w.name.EndsWith("_Band")) continue; // เอาเฉพาะกำแพงซ้ายขวา ไม่เอาแถบ
                if (w.TryGetComponent(out Renderer wr)) walls.Add(wr.bounds); // เก็บขอบเขตกำแพง
            }
            if (walls.Count == 0) return 0; // ไม่มีกำแพง ไม่ต้องทำ
            float zMin = float.MaxValue, zMax = float.MinValue; // ช่วง z ของกำแพง
            foreach (Bounds w in walls) { zMin = Mathf.Min(zMin, w.min.z); zMax = Mathf.Max(zMax, w.max.z); } // หาช่วง z ต่ำสุดและสูงสุด

            var doomed = new List<GameObject>(); // รายการฉากที่จะลบ
            foreach (Transform piece in c.Scenery) // ไล่ทุกชิ้นฉาก
            {
                Renderer[] rs = piece.GetComponentsInChildren<Renderer>(true); // Renderer ทั้งหมดของชิ้นนี้
                if (rs.Length == 0) continue; // ไม่มีอะไรให้เห็น ข้าม
                Bounds b = rs[0].bounds; // เริ่มขอบเขตจาก Renderer แรก
                for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds); // รวมขอบเขตทุก Renderer
                // Also the big mesas behind the start pad, which the canyon's mouth hides the same way.
                if (b.center.z < zMin - BehindStartReach || b.center.z > zMax) continue; // อยู่นอกช่วงหุบเขา ข้าม
                if (OutsideWalls(b, walls, Mathf.Clamp(b.center.z, zMin, zMax))) doomed.Add(piece.gameObject); // อยู่นอกกำแพง ใส่รายการลบ
            }
            foreach (GameObject go in doomed) Object.DestroyImmediate(go); // ลบทิ้ง
            return doomed.Count; // คืนจำนวนที่ลบ
        }

        private const float BehindStartReach = 30f; // ลบฉากหลังแท่นเริ่มได้ไกลเท่านี้

        private static bool OutsideWalls(Bounds o, List<Bounds> walls, float atZ) // เช็กว่าชิ้นฉากอยู่นอกกำแพงไหม
        {
            bool left = o.center.x < 0f; // ชิ้นอยู่ฝั่งซ้ายไหม
            float near = left ? -o.max.x : o.min.x; // ด้านของชิ้นที่ใกล้เส้นกลางหุบเขา
            float innerAtZ = float.MaxValue; // ผิวในของกำแพงที่ใกล้สุด
            foreach (Bounds w in walls) // ไล่ทุกกำแพง
            {
                if ((w.center.x < 0f) != left || atZ < w.min.z - 1f || atZ > w.max.z + 1f) continue; // ข้ามกำแพงคนละฝั่งหรือคนละช่วง z
                innerAtZ = Mathf.Min(innerAtZ, left ? -w.max.x : w.min.x); // เก็บผิวในที่ใกล้เส้นกลางสุด
            }
            return innerAtZ < float.MaxValue && near >= innerAtZ + 0.3f; // นอกกำแพงถ้าเลยผิวในเกิน 0.3 m
        }

        // ------------------------------------------------------------------ level 2: Fans and wind vents

        private static void BuildValley2(Context c) // สร้างด่าน 2: ใบพัดและช่องลม
        {
            var m = new ValleyMats(); // เตรียม material
            PrepareValley(c, m); // ตั้งหมอกและค่าร่วม
            StartIsland(c, 6f, 6f, ValleyBottomY); // แท่นเริ่มต้น

            // A "Fan alley": a 1.8 m ledge with two counter-rotating fans 4.8 m apart, a sliding raft with a flat
            // sweeper fan on its deck (jump its bar while the raft slides), then a 2 m ledge with two more fans
            // only 3.2 m apart.
            Slab(c, "Ledge_A", 0f, 0.0f, 9.6f, 1.8f, 11.0f, c.In.PlatformMaterial, m.Pillar, ValleyBottomY); // หิ้งแคบ z 4.1-15.1 ช่องว่าง 1.1
            GiantFan(c, m, "Fan_1", 0f, 0.0f, 7.2f, 4.2f, 2, 60f, 0f, 1f); // ใบพัดยักษ์ 1
            GiantFan(c, m, "Fan_2", 0f, 0.0f, 12.0f, 4.2f, 2, -70f, 60f, -1f); // ใบพัดยักษ์ 2 (หมุนสวน)
            ValleySweeperRaft(c, m, "Raft_A", 0f, 0.3f, 18.8f, 3.2f, new Vector3(1.4f, 0f, 0f), 4.4f, 0f, 1.5f, 2, 125f); // แพเลื่อนมีใบพัดกวาด z 17.6-20 ช่องว่าง 2.5
            Slab(c, "Ledge_C", 0f, 0.8f, 26.0f, 2.0f, 7.0f, c.In.PlatformMaterial, m.Pillar, ValleyBottomY); // หิ้ง C z 22.5-29.5 ช่องว่าง 2.5 สูงขึ้น 0.5
            GiantFan(c, m, "Fan_3", 0f, 0.8f, 24.4f, 4.0f, 2, 78f, 30f, 1f); // ใบพัดยักษ์ 3
            GiantFan(c, m, "Fan_4", 0f, 0.8f, 27.6f, 3.6f, 2, -66f, 0f, -1f); // ใบพัดยักษ์ 4 (ใกล้กันกว่า)
            AddCheckpoint(c, "Checkpoint_1", 0f, 1.0f, 33.6f, ValleyCheckpointSize, m.Pillar, ValleyBottomY); // จุดเซฟ 1 ช่องว่าง 2.1

            // B "Vent chain": vent 1 lifts you (hover at its top), drift across a fan whose lowest blades sweep the
            // air between the vents into vent 2's column, then vent 2 drops you onto a 1.8 m ledge right into the
            // sweep of fan 6 (time the exit) and past fan 7.
            Slab(c, "Ledge_V1", 0f, 1.0f, 39.4f, 2.4f, 4.0f, c.In.PlatformMaterial, m.Pillar, ValleyBottomY); // หิ้งช่องลม 1 z 37.4-41.4 ช่องว่าง 1.8
            Vent(c, m, "Vent_1", 0f, 1.0f, 40.2f, 3.8f); // ช่องลม 1 เสาลม z 39.1-41.3 สูงถึง 4.8
            GiantFan(c, m, "Fan_5", 0f, 4.2f, 43.0f, 3.0f, 2, 52f, 0f, 1f); // ใบพัดกลางอากาศ แกน y 7.4 กวาด y 4.4-10.4
            Slab(c, "VentPad_2", 0f, 4.2f, 45.6f, 2.0f, 2.0f, c.In.PlatformMaterial, m.Pillar, ValleyBottomY); // แท่นช่องลม 2 z 44.6-46.6
            Vent(c, m, "Vent_2", 0f, 4.2f, 45.6f, 3.4f); // ช่องลม 2 เสาลม z 44.5-46.7 สูงถึง 7.6
            Slab(c, "Ledge_D", 0f, 7.2f, 52.4f, 1.8f, 7.0f, c.In.PlatformMaterial, m.Pillar, ValleyBottomY); // หิ้ง D z 48.9-55.9 ห่างเสาลม 2.2
            GiantFan(c, m, "Fan_6", 0f, 7.2f, 49.8f, 4.0f, 2, 64f, 0f, -1f); // ใบพัดยักษ์ 6 (จังหวะออกจากลม)
            GiantFan(c, m, "Fan_7", 0f, 7.2f, 53.8f, 4.0f, 2, -72f, 50f, 1f); // ใบพัดยักษ์ 7
            AddCheckpoint(c, "Checkpoint_2", 0f, 7.4f, 59.8f, ValleyCheckpointSize, m.Pillar, ValleyBottomY); // จุดเซฟ 2 ช่องว่าง 1.9

            // C "Broken bridges": two long (9.6 m) suspension bridges with an irregular swing (amplitude and tempo
            // drift, so you read each swing instead of counting beats) and a static rock between them, decks 2.2 m
            // wide with 1.2 m holes, under a +X gust. Every swing reaches its current amplitude at both ends, so a
            // boarding hop (2.3 m or less at the smallest swing, 0.7 m at the widest) comes once per swing (3 - 6 s).
            // Positions follow from the geometry; values in comments are for the tuning above.
            const float bridgeTop = 7.6f; // ความสูงพื้นสะพานตอนแกว่งสุด (เท่ายอดหิน/จุดลง)
            const string bridge1Planks = "XXXX..XXX..XXXXX"; // 16 แผ่น มีรู 1.2 m สองรู
            const string bridge2Planks = "XXX..XX..XX..XXX"; // 16 แผ่น มีรู 1.2 m สามรู
            float cp2FarEdge = 59.8f + ValleyCheckpointSize * 0.5f; // ขอบไกลของจุดเซฟ 2 (61.8)
            float deck1 = bridge1Planks.Length * ValleyPlankLength; // ความยาวสะพาน 1 (9.6)
            float reach1 = Valley2BridgeRope * Mathf.Sin(Valley2Bridge1Swing.MaxAmplitude * Mathf.Deg2Rad); // ระยะแกว่งสุดของสะพาน 1 (3.71)
            float bridge1Z = cp2FarEdge + Valley2BridgeClearance + deck1 * 0.5f + reach1; // ตำแหน่งกลางสะพาน 1 (71.0)
            float midNear = bridge1Z + reach1 + deck1 * 0.5f + Valley2BridgeClearance; // ขอบใกล้ของหินกลาง (80.2)
            float deck2 = bridge2Planks.Length * ValleyPlankLength; // ความยาวสะพาน 2
            float reach2 = Valley2BridgeRope * Mathf.Sin(Valley2Bridge2Swing.MaxAmplitude * Mathf.Deg2Rad); // ระยะแกว่งสุดของสะพาน 2
            float bridge2Z = midNear + Valley2MidRockSize + Valley2BridgeClearance + deck2 * 0.5f + reach2; // ตำแหน่งกลางสะพาน 2 (92.0)
            float landNear = bridge2Z + reach2 + deck2 * 0.5f + Valley2BridgeClearance; // ขอบใกล้ของจุดลง (101.2)
            float landZ = landNear + 1.5f; // กลางจุดลง 3x3 (102.7)

            SwingPairBridge(c, m, "Bridge_1", 0f, cp2FarEdge, midNear, bridgeTop, Valley2BridgeRope, Valley2Bridge1Swing.Period, 0f, Valley2BridgeDeckWidth); // สะพานแกว่งคู่ที่ 1
            Slab(c, "Bridge_MidRock", 0f, bridgeTop, midNear + Valley2MidRockSize * 0.5f, 2.6f, Valley2MidRockSize, // หินนิ่งระหว่างสองสะพาน
                c.In.PlatformMaterial, m.Pillar, ValleyBottomY); // หินกลาง z 80.2-82.8
            SwingPairBridge(c, m, "Bridge_2", 0f, midNear + Valley2MidRockSize, landNear, bridgeTop, Valley2BridgeRope, Valley2Bridge2Swing.Period, 1.3f, Valley2BridgeDeckWidth); // สะพานแกว่งคู่ที่ 2
            float windStart = cp2FarEdge + 1f, windEnd = landNear - 1.2f; // ช่วงที่มีลม z 62.8-100
            WindZone(c, m, "Wind_Bridges", new Vector3(0f, 9.0f, (windStart + windEnd) * 0.5f), new Vector3(12f, 8f, windEnd - windStart), // โซนลมพัดทาง +X เหนือสะพาน
                new Vector3(Valley2BridgeGustSpeed, 0f, 0f), 1.0f, 2.2f, 0.4f, 3011); // ความแรงลมและจังหวะเปิดปิด
            Slab(c, "Landing_L", 0f, 7.6f, landZ, 3.0f, 3.0f, c.In.PlatformMaterial, m.Pillar, ValleyBottomY); // แท่นลงหลังสะพาน
            Vent(c, m, "Vent_3", 0f, 7.6f, landZ, 3.6f); // ช่องลม 3 เสาลมสูงถึง 11.2

            // Finish: deck (2.2 m past the vent column), step and weather dais; nothing stands beyond it, so the
            // suction has open air around it.
            AddFinish(c, 0f, 10.6f, landZ + Valley2FinishAfterLanding, 6f, 9f, m.Pillar, ValleyBottomY, weatherDais: true); // เส้นชัยพร้อมแท่นสภาพอากาศ z 106-115

            // Secret branch off checkpoint 2 toward -X: a crumbling rock, a rock sliding along Z (across the jump)
            // and a bobbing rock, all small, 3.4 m gaps. Hidden Shard at the end.
            // (play-test: the Shard was too hard to find) two still rocks with short hops, in plain view of checkpoint 2.
            ValleyMovingRock(c, m, "Secret_1", -5.0f, 7.6f, 59.8f, 2.4f, Vector3.zero, 1f, 0f, 0f); // ทางลับ: หินนิ่ง 1 ช่องว่าง 1.8
            ValleyMovingRock(c, m, "Secret_2", -8.8f, 7.8f, 59.8f, 2.4f, Vector3.zero, 1f, 0f, 0f); // ทางลับ: หินนิ่ง 2 ช่องว่าง 1.4
            AddShard(c, c.MapId, new Vector3(-8.8f, 9.0f, 59.8f), m.Shard, 0.4f, 0.8f); // ชาร์ดลับบนหินก้อนที่ 2

            ValleyScenery(c, m, -20f, 130f, 4002); // ฉากรอบด่าน (seed 4002)
        }

        // ------------------------------------------------------------------ obstacle builders

        /// <summary>
        /// A floating rock platform that bobs up and down and turns slowly around Y (see
        /// <see cref="ValleyMovingRock"/>). A zero <paramref name="bobAmplitude"/> gives a rock that only spins.
        /// </summary>
        private static GameObject FloatingRock(Context c, ValleyMats m, string name, float x, float topY, float z, float size, // หินลอยขึ้นลงและหมุน
            float bobAmplitude, float bobPeriod, float bobPhase, float spinDegreesPerSecond) // ค่าการลอยและหมุน
            => ValleyMovingRock(c, m, name, x, topY, z, size, new Vector3(0f, bobAmplitude, 0f), bobPeriod, bobPhase, spinDegreesPerSecond); // ใช้หินเคลื่อนที่โดยเลื่อนแนวตั้ง

        /// <summary>
        /// A floating rock platform that moves back and forth (sine wave, <paramref name="travel"/> = peak offset
        /// from its home position, any direction: a bob, a sideways slider, a ferry along Z, a lift) and may turn
        /// around Y. The player is carried (RideableSurface), rotation included.
        /// Stand-in model: KayKit hill + inverted rock spire (no floating-island model; see report).
        /// </summary>
        private static GameObject ValleyMovingRock(Context c, ValleyMats m, string name, float x, float topY, float z, float size, // หินลอยที่เลื่อนไปมาและหมุนได้
            Vector3 travel, float period, float phase, float spinDegreesPerSecond) // ระยะเลื่อน คาบ เฟส และความเร็วหมุน
        {
            GameObject root = ValleyRockBody(c, m, name, x, topY, z, size, m.PadRock); // สร้างตัวหิน
            root.AddComponent<RideableSurface>(); // พาผู้เล่นไปด้วย
            if (travel.sqrMagnitude > 0.000001f) // มีระยะเลื่อนไหม
            {
                var mover = root.AddComponent<PlatformMover>(); // ตัวเลื่อนแท่น
                SetFields(mover, ("travel", travel), ("periodSeconds", period), ("phaseSeconds", phase)); // ตั้งระยะ คาบ และเฟส
            }
            if (!Mathf.Approximately(spinDegreesPerSecond, 0f)) // มีการหมุนไหม
            {
                var spinner = root.AddComponent<Spinner>(); // ตัวหมุน
                SetFields(spinner, ("axis", Vector3.up), ("degreesPerSecond", spinDegreesPerSecond), ("phaseDegrees", phase * 40f)); // หมุนรอบแกน Y
            }
            return root; // ส่งหินกลับ
        }

        /// <summary>
        /// A crumbling rock: a static floating rock in darker, redder sandstone that shakes once stepped on and
        /// falls away <paramref name="standSeconds"/> later (whether or not you are still on it), then rises back
        /// (<see cref="CollapsingPlatform"/>).
        /// </summary>
        private static GameObject ValleyCrumbleRock(Context c, ValleyMats m, string name, float x, float topY, float z, float size, float standSeconds) // สร้างหินร่วนที่พังได้
        {
            GameObject root = ValleyRockBody(c, m, name, x, topY, z, size, m.CrumbleRock); // ตัวหินสีแดง
            root.AddComponent<RideableSurface>(); // พาผู้เล่นไปด้วย
            var platform = root.AddComponent<CollapsingPlatform>(); // ทำให้พังและกลับมาได้
            SetFields(platform, // ตั้งค่าการพัง
                ("standSeconds", standSeconds), // ยืนได้นานเท่านี้
                ("requireContinuousStand", false), // แตะครั้งเดียวก็นับเวลา
                ("visual", root.transform.Find("Visual")), // ส่วนที่สั่นและตก
                ("shakeAmplitude", ValleyCrumbleShake), // แรงสั่นเตือน
                ("fallDistance", ValleyCrumbleFallDistance), // ระยะที่ตก
                ("tiltDegrees", ValleyCrumbleTiltDegrees), // มุมเอียงตอนตก
                ("goneSeconds", ValleyCrumbleGoneSeconds), // เวลาที่หายไป
                ("returnSeconds", ValleyCrumbleReturnSeconds)); // เวลาที่ลอยกลับ
            return root; // ส่งหินกลับ
        }

        /// <summary>
        /// The body shared by all floating rocks: a root at the walkable top centre with a box collider
        /// (<see cref="FloatingRockWalkFraction"/> of the footprint) and a "Visual" child holding a hill block
        /// and an inverted rock spire, both in <paramref name="material"/>.
        /// </summary>
        private static GameObject ValleyRockBody(Context c, ValleyMats m, string name, float x, float topY, float z, float size, Material material) // สร้างตัวหินลอยพื้นฐาน
        {
            var root = new GameObject(name); // วัตถุหลักที่ผิวบน
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = new Vector3(x, topY, z); // วางตำแหน่ง

            var box = root.AddComponent<BoxCollider>(); // พื้นที่ยืนได้
            box.size = new Vector3(size * FloatingRockWalkFraction, 0.5f, size * FloatingRockWalkFraction); // ขนาดพื้นเล็กกว่าตัวหิน
            box.center = new Vector3(0f, -0.25f, 0f); // ให้ผิวบนอยู่ที่ topY

            var visual = new GameObject("Visual"); // ส่วนที่มองเห็น
            visual.transform.SetParent(root.transform, false); // ติดกับหิน
            // Meshy floating island (grassy top, rock point below) for the plain rocks; crumbling rocks keep their
            // redder tint so they still read as the ones that fall.
            MeshyPropBaker.PropMesh islandModel = material == m.PadRock ? MeshyPropBaker.BakeProp("Valley/Island", "FloatingIsland", MeshyPropBaker.ZUp) : null; // หินปกติใช้โมเดลเกาะลอยจาก Meshy
            if (islandModel != null) // มีโมเดล
            {
                float height = Mathf.Max(FloatingRockThickness * 1.6f, size * 0.9f); // ความสูงโมเดลเกาะ
                MeshyPropBaker.PlaceProp(islandModel, "Island", visual.transform, Vector3.down * height, new Vector3(size, height, size)); // วางโมเดลเกาะใต้ผิวบน
                return root; // เสร็จแล้ว
            }
            GameObject island = GrassIsland(c, name + "_Island", x, topY, z, size, size, topY - FloatingRockThickness, material, visual.transform); // ไม่มีโมเดล ใช้เนินหิน KayKit
            if (island == null) // ไม่มีเนินหินด้วย
            {
                Prim(PrimitiveType.Sphere, "Rock", visual.transform, new Vector3(0f, -FloatingRockThickness * 0.5f, 0f), // ใช้ทรงกลมแทน
                    new Vector3(size, FloatingRockThickness, size), m.Pillar); // ขนาดทรงกลม
            }
            PlaceModel("Rock_4_F", new Vector3(x, topY - FloatingRockThickness + 0.1f, z), new Vector3(180f, 0f, 0f), // หินแหลมกลับหัวใต้เกาะ
                Vector3.one * (size * 0.28f), material, visual.transform); // ขนาดหินแหลม
            return root; // ส่งหินกลับ
        }

        /// <summary>The Meshy single fan blade (length along model X, flat along Y), or null to use the stand-in paddles.</summary>
        private static MeshyPropBaker.PropMesh FanBladeModel() => MeshyPropBaker.BakeProp("Valley/Fan", "FanPaddle", MeshyPropBaker.ZUp); // โมเดลใบพัด Meshy (null = ใช้ของแทน)

        /// <summary>
        /// A sliding raft (floating rock moving by <paramref name="travel"/>, sine) with a flat sweeper fan: a rotor
        /// spinning around Y with <paramref name="blades"/> low blades (kill triggers, 0.2 - 0.5 m above the deck) out to
        /// <paramref name="sweepRadius"/>. Jump the bar as it comes round.
        /// </summary>
        private static GameObject ValleySweeperRaft(Context c, ValleyMats m, string name, float x, float topY, float z, float size, // สร้างแพเลื่อนมีใบพัดกวาด
            Vector3 travel, float period, float phase, float sweepRadius, int blades, float degreesPerSecond) // ค่าการเลื่อนและใบพัด
        {
            GameObject raft = ValleyMovingRock(c, m, name, x, topY, z, size, travel, period, phase, 0f); // ตัวแพคือหินเคลื่อนที่

            var rotor = new GameObject(name + "_Sweeper"); // ตัวหมุนใบพัด
            rotor.transform.SetParent(raft.transform, false); // ติดกับแพ
            rotor.transform.localPosition = Vector3.zero; // อยู่กลางแพ
            Prim(PrimitiveType.Cylinder, "Post", rotor.transform, new Vector3(0f, 0.45f, 0f), // เสากลาง
                new Vector3(ValleySweeperHubRadius * 2f, 0.45f, ValleySweeperHubRadius * 2f), m.FanHub); // ขนาดเสากลาง

            float span = sweepRadius - ValleySweeperHubRadius; // ความยาวใบพัด
            float bladeY = ValleySweeperBladeBottom + ValleySweeperBladeThickness * 0.5f; // ความสูงกลางใบพัด
            var mid = new Vector3(ValleySweeperHubRadius + span * 0.5f, bladeY, 0f); // จุดกลางใบพัด
            MeshyPropBaker.PropMesh bladeModel = FanBladeModel(); // โมเดลใบพัด
            for (int i = 0; i < blades; i++) // สร้างทีละใบ
            {
                var blade = new GameObject("Blade_" + (i + 1)); // ใบพัดหนึ่งใบ
                blade.transform.SetParent(rotor.transform, false); // ติดกับตัวหมุน
                blade.transform.localRotation = Quaternion.AngleAxis(360f / blades * i, Vector3.up); // หมุนใบให้กระจายรอบวง
                // Meshy blade: its length (model X) along the arm, flat (model Y) up, width (model Z) across.
                if (bladeModel != null) // มีโมเดล Meshy
                    MeshyPropBaker.PlaceProp(bladeModel, "Paddle", blade.transform, mid + Vector3.down * (ValleySweeperBladeThickness * 0.5f), // วางโมเดลใบพัด
                        new Vector3(span, ValleySweeperBladeThickness, ValleySweeperBladeWidth)); // ขนาดใบพัด
                else // ไม่มีโมเดล
                    Prim(PrimitiveType.Cube, "Paddle", blade.transform, mid, // ใช้กล่องแทน
                        new Vector3(span, ValleySweeperBladeThickness, ValleySweeperBladeWidth), m.FanBlade); // ขนาดกล่อง

                var hit = blade.AddComponent<BoxCollider>(); // พื้นที่ชน
                hit.isTrigger = true; // ชนแบบ trigger
                hit.size = new Vector3(span, ValleySweeperBladeThickness, ValleySweeperBladeWidth); // ขนาดพื้นที่ชน
                hit.center = mid; // ตรงกลางใบ
                c.Result.Hazards.Add(blade.AddComponent<KillVolume>()); // โดนแล้วตาย
            }

            var spinner = rotor.AddComponent<Spinner>(); // ตัวหมุน
            SetFields(spinner, ("axis", Vector3.up), ("degreesPerSecond", degreesPerSecond), ("phaseDegrees", 0f)); // หมุนรอบแกน Y
            return raft; // ส่งแพกลับ
        }

        /// <summary>
        /// A wind zone: a trigger box that pushes the player sideways while it blows (on/off rhythm) and shows
        /// white streaks only while it blows.
        /// </summary>
        private static void WindZone(Context c, ValleyMats m, string name, Vector3 center, Vector3 size, Vector3 wind, // สร้างโซนลมพัด
            float onSeconds, float offSeconds, float phaseSeconds, int seed) // จังหวะเปิดปิดลมและ seed
        {
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = center; // วางตำแหน่ง
            var zone = root.AddComponent<BoxCollider>(); // พื้นที่ลม
            zone.isTrigger = true; // ชนแบบ trigger
            zone.size = size; // ขนาดโซนลม

            var streakRoot = new GameObject("Streaks"); // กลุ่มเส้นลม
            streakRoot.transform.SetParent(root.transform, false); // ติดกับโซนลม
            var rng = new System.Random(seed); // สุ่มแบบได้ผลเดิมทุกครั้ง
            for (int i = 0; i < 14; i++) // เส้นลม 14 เส้น
            {
                var position = new Vector3(0f, ((float)rng.NextDouble() - 0.5f) * size.y * 0.8f, ((float)rng.NextDouble() - 0.5f) * size.z * 0.9f); // ตำแหน่งสุ่มในโซน
                Prim(PrimitiveType.Cylinder, "Streak", streakRoot.transform, position, new Vector3(0.05f, 0.9f, 0.05f), m.Streak, new Vector3(0f, 0f, 90f)); // แท่งบางสีขาววางนอน
            }
            var drift = streakRoot.AddComponent<StreakDrift>(); // ให้เส้นลมเลื่อนไปตามทิศลม
            SetFields(drift, ("localDirection", new Vector3(Mathf.Sign(wind.x), 0f, 0f)), ("speed", 14f), ("loopLength", size.x)); // ทิศ ความเร็ว และระยะวน

            var gust = root.AddComponent<WindGust>(); // ตัวลมกระโชก
            SetFields(gust, ("windVelocity", wind), ("onSeconds", onSeconds), ("offSeconds", offSeconds), // ความแรงและจังหวะลม
                ("phaseSeconds", phaseSeconds), ("streaks", drift)); // เฟสและเส้นลมที่โชว์ตอนลมพัด
        }

        /// <summary>
        /// A giant fan standing across a narrow ledge: blades turn in the XY plane at the ledge's z, hub high
        /// enough that the lowest blade tip nearly touches the ledge, so a blade passing the bottom blocks the way.
        /// <paramref name="ledgeTopY"/> may also be a height in mid-air (a fan sweeping the air between vents).
        /// Each blade is a kill trigger. Stand-in model: ellipsoid paddles + cylinders (no fan model; see report).
        /// </summary>
        private static void GiantFan(Context c, ValleyMats m, string name, float x, float ledgeTopY, float z, float bladeLength, // สร้างใบพัดยักษ์ขวางทาง
            int blades, float degreesPerSecond, float phaseDegrees, float towerSide) // จำนวนใบ ความเร็วหมุน เฟส และฝั่งเสา
        {
            float hubY = ledgeTopY + 0.2f + bladeLength; // ความสูงแกน (ปลายใบเกือบแตะพื้น)
            var rotor = new GameObject(name + "_Rotor"); // ตัวหมุนใบพัด
            rotor.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            rotor.transform.position = new Vector3(x, hubY, z); // วางที่แกน

            Prim(PrimitiveType.Cylinder, "Hub", rotor.transform, Vector3.zero, new Vector3(1.1f, 0.25f, 1.1f), m.FanHub, new Vector3(90f, 0f, 0f)); // ดุมใบพัด
            const float hubRadius = 0.6f; // รัศมีดุม
            float bladeSpan = bladeLength - hubRadius; // ความยาวใบนอกดุม
            for (int i = 0; i < blades; i++) // สร้างทีละใบ
            {
                var blade = new GameObject("Blade_" + (i + 1)); // ใบพัดหนึ่งใบ
                blade.transform.SetParent(rotor.transform, false); // ติดกับตัวหมุน
                blade.transform.localRotation = Quaternion.AngleAxis(360f / blades * i, Vector3.forward); // หมุนใบให้กระจายรอบวง
                Vector3 mid = new Vector3(0f, -(hubRadius + bladeSpan * 0.5f), 0f); // จุดกลางใบ (ชี้ลง)
                // Meshy blade turned so its length (model X) runs down the arm, its width (model Z) across and
                // its flat side (model Y) faces the camera axis Z; else an ellipsoid paddle.
                MeshyPropBaker.PropMesh bladeModel = FanBladeModel(); // โมเดลใบพัด
                if (bladeModel != null) // มีโมเดล Meshy
                    MeshyPropBaker.PlaceProp(bladeModel, "Paddle", blade.transform, mid + Vector3.back * 0.09f, // วางโมเดลใบพัด
                        new Vector3(bladeSpan, 0.18f, 0.9f), Quaternion.LookRotation(Vector3.right, Vector3.forward).eulerAngles); // ขนาดและการหมุนของโมเดล
                else // ไม่มีโมเดล
                    Prim(PrimitiveType.Sphere, "Paddle", blade.transform, mid, new Vector3(0.9f, bladeSpan, 0.18f), m.FanBlade); // ใช้ทรงรีแทน

                var hit = blade.AddComponent<BoxCollider>(); // พื้นที่ชน
                hit.isTrigger = true; // ชนแบบ trigger
                hit.size = new Vector3(0.8f, bladeSpan, 0.5f); // ขนาดพื้นที่ชน
                hit.center = mid; // ตรงกลางใบ
                c.Result.Hazards.Add(blade.AddComponent<KillVolume>()); // โดนแล้วตาย
            }

            var spinner = rotor.AddComponent<Spinner>(); // ตัวหมุน
            SetFields(spinner, ("axis", Vector3.forward), ("degreesPerSecond", degreesPerSecond), ("phaseDegrees", phaseDegrees)); // หมุนรอบแกน Z

            // Support: a sandstone tower beside the ledge (clear of the blade tips), a strut behind the blade
            // plane and a short axle to the hub. Visual only.
            float towerOffset = bladeLength + ValleyFanTowerClearance; // ระยะจากแกนถึงเสาค้ำ
            float towerX = x + towerSide * towerOffset; // ตำแหน่ง x ของเสาค้ำ
            float towerTop = hubY + 1.0f; // ยอดเสาค้ำ
            float towerHeight = towerTop - ValleyBottomY; // ความสูงเสาค้ำ
            Prim(PrimitiveType.Cylinder, name + "_Tower", c.Scenery, new Vector3(towerX, ValleyBottomY + towerHeight * 0.5f, z + 0.8f), // เสาค้ำหินทราย (ฉากอย่างเดียว)
                new Vector3(1.8f, towerHeight * 0.5f, 1.8f), m.Tower); // ขนาดเสาค้ำ
            Prim(PrimitiveType.Cylinder, name + "_Strut", c.Scenery, new Vector3(x + towerSide * towerOffset * 0.5f, hubY, z + 0.8f), // คานยื่นจากเสาถึงแกน
                new Vector3(0.45f, towerOffset * 0.5f, 0.45f), m.Tower, new Vector3(0f, 0f, 90f)); // ขนาดคานวางนอน
            Prim(PrimitiveType.Cylinder, name + "_Axle", c.Scenery, new Vector3(x, hubY, z + 0.4f), // เพลาสั้นถึงดุม
                new Vector3(0.3f, 0.45f, 0.3f), m.FanHub, new Vector3(90f, 0f, 0f)); // ขนาดเพลา
        }

        /// <summary>
        /// A wind vent: a dark grate flush with the ground, a translucent air column and upward streaks,
        /// with an <see cref="UpdraftVent"/> trigger over it.
        /// </summary>
        private static void Vent(Context c, ValleyMats m, string name, float x, float floorY, float z, float columnHeight) // สร้างช่องลมพุ่งขึ้น
        {
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = new Vector3(x, floorY, z); // วางที่พื้น

            var zone = root.AddComponent<BoxCollider>(); // พื้นที่เสาลม
            zone.isTrigger = true; // ชนแบบ trigger
            zone.size = new Vector3(VentColumnWidth, columnHeight, VentColumnWidth); // ขนาดเสาลม
            zone.center = new Vector3(0f, columnHeight * 0.5f, 0f); // ยกขึ้นครึ่งความสูง

            Prim(PrimitiveType.Cylinder, "Rim", root.transform, new Vector3(0f, 0.03f, 0f), new Vector3(2.1f, 0.03f, 2.1f), m.VentRim); // ขอบช่องลม
            Prim(PrimitiveType.Cylinder, "Grate", root.transform, new Vector3(0f, 0.06f, 0f), new Vector3(1.7f, 0.03f, 1.7f), m.VentDark); // ตะแกรงสีเข้ม
            Prim(PrimitiveType.Cylinder, "AirColumn", root.transform, new Vector3(0f, columnHeight * 0.5f, 0f), // เสาลมโปร่งแสง
                new Vector3(VentColumnWidth * 0.9f, columnHeight * 0.5f, VentColumnWidth * 0.9f), m.Air); // ขนาดเสาลม

            var streakRoot = new GameObject("Streaks"); // กลุ่มเส้นลม
            streakRoot.transform.SetParent(root.transform, false); // ติดกับช่องลม
            var rng = new System.Random(5000 + (int)(z * 10f)); // seed ตามตำแหน่ง z
            for (int i = 0; i < 8; i++) // เส้นลม 8 เส้น
            {
                float angle = (float)rng.NextDouble() * Mathf.PI * 2f; // มุมสุ่ม
                float radius = 0.2f + (float)rng.NextDouble() * 0.7f; // รัศมีสุ่ม
                Prim(PrimitiveType.Cylinder, "Streak", streakRoot.transform, // แท่งเส้นลมตั้งตรง
                    new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius), new Vector3(0.05f, 0.5f, 0.05f), m.Streak); // ตำแหน่งวงกลมและขนาด
            }
            var drift = streakRoot.AddComponent<StreakDrift>(); // ให้เส้นลมลอยขึ้น
            SetFields(drift, ("localDirection", Vector3.up), ("speed", 6f), ("loopLength", columnHeight)); // ทิศขึ้น ความเร็ว ระยะวน
            streakRoot.transform.localPosition = new Vector3(0f, columnHeight * 0.5f, 0f); // วางกลางเสาลม

            root.AddComponent<UpdraftVent>(); // แรงยกค่าเริ่มต้น (55 m/s^2 สูงสุด 8.5 m/s)
        }

        /// <summary>
        /// A bridge zone from <paramref name="zStart"/> to <paramref name="zEnd"/>: two deck sections on ropes swinging
        /// along Z exactly half a swing apart. At one extreme each is a short hop from its fixed edge; at the other they
        /// meet <see cref="Valley2PairMeetGap"/> apart (never overlapping). <paramref name="extremeTopY"/> is the deck
        /// height at the widest swing.
        /// </summary>
        private static void SwingPairBridge(Context c, ValleyMats m, string name, float x, float zStart, float zEnd, float extremeTopY, // สร้างสะพานแกว่งคู่
            float rope, float period, float phase, float deckWidth) // เชือก คาบ เฟส ความกว้าง
        {
            float reach = rope * Mathf.Sin(Valley2PairSwingDegrees * Mathf.Deg2Rad); // ระยะแกว่งสุดตามแนว z
            float clearance = Valley2BridgeClearance; // ระยะห่างจากขอบแท่น
            float section = (zEnd - zStart - 2f * clearance - 4f * reach - Valley2PairMeetGap) * 0.5f; // ความยาวสะพานแต่ละท่อน
            float restTop = extremeTopY - rope * (1f - Mathf.Cos(Valley2PairSwingDegrees * Mathf.Deg2Rad)); // ความสูงพื้นตอนหยุดนิ่ง
            float half = deckWidth * 0.5f; // ครึ่งความกว้าง
            MeshyPropBaker.PropMesh plankModel = MeshyPropBaker.BakeProp("Valley/Plank", "BridgePlank", MeshyPropBaker.ZUp); // โมเดลแผ่นไม้จาก Meshy
            float[] pivots = { zStart + clearance + reach + section * 0.5f, zEnd - clearance - reach - section * 0.5f }; // ตำแหน่งจุดแขวนของสองท่อน
            for (int k = 0; k < 2; k++) // สร้างสองท่อน
            {
                var pivot = new GameObject(name + "_Pivot_" + (k + 1)); // จุดแขวนเชือก
                pivot.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
                pivot.transform.position = new Vector3(x, restTop + rope, pivots[k]); // วางเหนือพื้นสะพาน
                for (int s = -1; s <= 1; s += 2) // เชือกซ้ายและขวา
                    Prim(PrimitiveType.Cylinder, "Rope", pivot.transform, new Vector3(s * half, -rope * 0.5f, 0f), new Vector3(0.1f, rope * 0.5f, 0.1f), m.Rope); // เส้นเชือก

                var deck = new GameObject("Deck"); // พื้นสะพาน
                deck.transform.SetParent(pivot.transform, false); // ห้อยจากจุดแขวน
                deck.transform.localPosition = new Vector3(0f, -rope, 0f); // ปลายเชือก
                var box = deck.AddComponent<BoxCollider>(); // พื้นที่ยืนได้
                box.size = new Vector3(deckWidth, 0.3f, section); // ขนาดพื้น
                box.center = new Vector3(0f, -0.15f, 0f); // ให้ผิวบนอยู่ที่ระดับพื้น
                if (plankModel != null) // มีโมเดลแผ่นไม้
                    MeshyPropBaker.PlaceProp(plankModel, "Planks", deck.transform, new Vector3(0f, -ValleyPlankModelBoardTop, 0f), // วางโมเดลแผ่นไม้
                        new Vector3(deckWidth, ValleyPlankModelHeight, section)); // ขนาดโมเดล
                else // ไม่มีโมเดล
                    Prim(PrimitiveType.Cube, "Planks", deck.transform, new Vector3(0f, -0.06f, 0f), new Vector3(deckWidth - 0.05f, 0.12f, section - 0.06f), m.Plank); // ใช้กล่องแทน
                for (int s = -1; s <= 1; s += 2) // ราวจับซ้ายและขวา
                    Prim(PrimitiveType.Cylinder, "Rail", deck.transform, new Vector3(s * half, 0.7f, 0f), new Vector3(0.07f, section * 0.5f, 0.07f), m.Rope, new Vector3(90f, 0f, 0f)); // ราวจับวางนอน
                deck.AddComponent<RideableSurface>(); // พาผู้เล่นไปด้วย

                // Steady swing (no amplitude drift, no wobble) so the pair stays exactly opposite.
                var swing = pivot.AddComponent<PendulumSwing>(); // ตัวแกว่งลูกตุ้ม
                SetFields(swing, // ตั้งค่าการแกว่ง
                    ("swingAxis", Vector3.right), // แกว่งรอบแกน x
                    ("amplitudeDegrees", Valley2PairSwingDegrees), // มุมแกว่งคงที่
                    ("periodSeconds", period), // คาบการแกว่ง
                    ("phaseSeconds", phase + k * period * 0.5f), // ท่อนที่สองห่างครึ่งรอบ
                    ("keepUpright", deck.transform)); // พื้นตั้งตรงเสมอ

                // Towers either side and the beam the ropes hang from (visual only).
                float towerX = half + 1.8f; // ระยะเสาจากกลางสะพาน
                float beamY = restTop + rope + 0.3f; // ความสูงคาน
                float towerHeight = beamY + 0.4f - ValleyBottomY; // ความสูงเสา
                for (int s = -1; s <= 1; s += 2) // เสาซ้ายและขวา
                    Prim(PrimitiveType.Cylinder, name + "_Tower_" + (k + 1), c.Scenery, new Vector3(x + s * towerX, ValleyBottomY + towerHeight * 0.5f, pivots[k]), // เสาค้ำ (ฉากอย่างเดียว)
                        new Vector3(1.6f, towerHeight * 0.5f, 1.6f), m.Tower); // ขนาดเสา
                Prim(PrimitiveType.Cylinder, name + "_Beam_" + (k + 1), c.Scenery, new Vector3(x, beamY, pivots[k]), new Vector3(0.5f, towerX, 0.5f), m.Tower, new Vector3(0f, 0f, 90f)); // คานที่แขวนเชือก
            }
        }

        // ------------------------------------------------------------------ level 1 glide builders

        /// <summary>Canyon centre X and wall half-widths at <paramref name="z"/>, interpolated linearly between control points.</summary>
        private static void SampleCanyon(CanyonPoint[] path, float z, out float centreX, out float halfLeft, out float halfRight) // หากึ่งกลางและความกว้างหุบเขาที่ z
        {
            CanyonPoint a = path[0], b = path[path.Length - 1]; // จุดแรกและจุดสุดท้าย
            if (z <= a.Z) { centreX = a.X; halfLeft = a.HalfLeft; halfRight = a.HalfRight; return; } // ก่อนจุดแรก ใช้ค่าจุดแรก
            if (z >= b.Z) { centreX = b.X; halfLeft = b.HalfLeft; halfRight = b.HalfRight; return; } // เลยจุดสุดท้าย ใช้ค่าจุดสุดท้าย
            for (int i = 1; i < path.Length; i++) // หาช่วงที่ z อยู่
            {
                if (z > path[i].Z) continue; // ยังไม่ถึง ไปจุดถัดไป
                a = path[i - 1]; // จุดต้นช่วง
                b = path[i]; // จุดปลายช่วง
                break; // เจอแล้ว หยุด
            }
            float t = (z - a.Z) / Mathf.Max(0.0001f, b.Z - a.Z); // สัดส่วนในช่วง
            centreX = Mathf.Lerp(a.X, b.X, t); // เฉลี่ยกึ่งกลาง
            halfLeft = Mathf.Lerp(a.HalfLeft, b.HalfLeft, t); // เฉลี่ยความกว้างซ้าย
            halfRight = Mathf.Lerp(a.HalfRight, b.HalfRight, t); // เฉลี่ยความกว้างขวา
        }

        /// <summary>A kill trigger box (world centre and size) registered as a level hazard.</summary>
        private static KillVolume HazardBox(Context c, string name, Vector3 centre, Vector3 size, Transform parent = null) // สร้างกล่องตาย
        {
            var go = new GameObject(name); // วัตถุใหม่
            go.transform.SetParent(parent != null ? parent : c.Course, false); // ใส่ใต้ parent หรือด่าน
            go.transform.position = centre; // วางตำแหน่ง
            var box = go.AddComponent<BoxCollider>(); // พื้นที่ชน
            box.isTrigger = true; // ชนแบบ trigger
            box.size = new Vector3(Mathf.Max(0.05f, size.x), Mathf.Max(0.05f, size.y), Mathf.Max(0.05f, size.z)); // ขนาดอย่างน้อย 0.05
            KillVolume kill = go.AddComponent<KillVolume>(); // โดนแล้วตาย
            c.Result.Hazards.Add(kill); // ลงทะเบียนเป็นอันตราย
            return kill; // ส่งกลับ
        }

        /// <summary>
        /// Both canyon walls, block by block along Z: a sandstone cube with a darker strata band, and a kill
        /// trigger <see cref="GlideKillInset"/> inside the inner face. A back wall closes the canyon behind the start.
        /// The canyon ends at the finish pad's far edge (level 2 continues there in the merged scene).
        /// </summary>
        private static void CanyonWalls(Context c, ValleyMats m, CanyonPoint[] path) // สร้างกำแพงหุบเขาสองข้าง
        {
            var group = new GameObject("CanyonWalls").transform; // กลุ่มกำแพง
            group.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            int index = 0; // ลำดับท่อน
            for (float z0 = GlideCourseStartZ; z0 < GlideCourseEndZ - 0.01f; z0 += GlideWallSegment, index++) // ไล่ทีละท่อนตามแนว z
            {
                float z1 = Mathf.Min(z0 + GlideWallSegment, GlideCourseEndZ); // ปลายท่อนนี้
                SampleCanyon(path, (z0 + z1) * 0.5f, out float cx, out float halfLeft, out float halfRight); // ความกว้างหุบเขาที่กลางท่อน
                WallBlock(c, m, group, "Wall_L_" + index, cx - halfLeft - GlideWallThickness, cx - halfLeft, z0, z1, -1f); // กำแพงซ้าย
                WallBlock(c, m, group, "Wall_R_" + index, cx + halfRight, cx + halfRight + GlideWallThickness, z0, z1, 1f); // กำแพงขวา
            }
            float height = GlideWallTopY - GlideFloorY + 0.5f; // ความสูงกำแพงหลัง
            Prim(PrimitiveType.Cube, "Wall_Back", group, new Vector3(0f, GlideFloorY - 0.5f + height * 0.5f, GlideCourseStartZ - 1.5f), // กำแพงปิดหลังแท่นเริ่ม
                new Vector3(24f, height, 3f), m.CanyonWall); // ขนาดกำแพงหลัง
        }

        /// <summary>One wall block from <paramref name="xMin"/> to <paramref name="xMax"/>; <paramref name="side"/> is -1 (left wall) or +1 (right wall).</summary>
        private static void WallBlock(Context c, ValleyMats m, Transform parent, string name, float xMin, float xMax, float z0, float z1, float side) // สร้างกำแพงหนึ่งท่อน
        {
            float yMin = GlideFloorY - 0.5f; // ก้นกำแพง
            var centre = new Vector3((xMin + xMax) * 0.5f, (yMin + GlideWallTopY) * 0.5f, (z0 + z1) * 0.5f); // จุดกลางกำแพง
            var size = new Vector3(xMax - xMin, GlideWallTopY - yMin, z1 - z0); // ขนาดกำแพง
            Prim(PrimitiveType.Cube, name, parent, centre, size, m.CanyonWall); // ก้อนกำแพง

            float inner = side < 0f ? xMax : xMin; // ผิวด้านในของกำแพง
            float bandX = inner - side * (GlideWallBandProtrude - GlideWallBandDepth) * 0.5f; // ตำแหน่งแถบชั้นหิน
            Prim(PrimitiveType.Cube, name + "_Band", parent, new Vector3(bandX, GlideWallBandY, centre.z), // แถบชั้นหินสีเข้ม
                new Vector3(GlideWallBandDepth + GlideWallBandProtrude, GlideWallBandHeight, size.z + 0.02f), m.CanyonBand); // ขนาดแถบ

            HazardBox(c, name + "_Kill", centre, new Vector3(size.x - 2f * GlideKillInset, size.y, size.z), parent); // กล่องตายลึกเข้าไปในหิน
        }

        /// <summary>The river bed and river ribbon along the canyon, and the kill slab just above the floor.</summary>
        private static void CanyonFloor(Context c, ValleyMats m, CanyonPoint[] path) // สร้างพื้นแม่น้ำ
        {
            var group = new GameObject("CanyonFloor").transform; // กลุ่มพื้น
            group.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            float length = GlideCourseEndZ - GlideCourseStartZ; // ความยาวหุบเขา
            float midZ = (GlideCourseStartZ + GlideCourseEndZ) * 0.5f; // กลางหุบเขา
            Prim(PrimitiveType.Cube, "RiverBed", group, new Vector3(0f, GlideFloorY - 0.5f, midZ), new Vector3(50f, 1f, length), m.RiverBed); // ท้องแม่น้ำ
            int index = 0; // ลำดับท่อน
            for (float z0 = GlideCourseStartZ; z0 < GlideCourseEndZ - 0.01f; z0 += GlideWallSegment, index++) // ไล่ทีละท่อน
            {
                float z1 = Mathf.Min(z0 + GlideWallSegment, GlideCourseEndZ); // ปลายท่อนนี้
                SampleCanyon(path, (z0 + z1) * 0.5f, out float cx, out float halfLeft, out float halfRight); // ความกว้างหุบเขาที่กลางท่อน
                Prim(PrimitiveType.Cube, "River_" + index, group, new Vector3(cx + (halfRight - halfLeft) * 0.5f, GlideFloorY + 0.03f, (z0 + z1) * 0.5f), // แม่น้ำกลางหุบเขา
                    new Vector3(GlideRiverWidth, 0.06f, z1 - z0 + 0.05f), m.River); // ขนาดแม่น้ำท่อนนี้
            }
            float killBottom = GlideFloorY - 6f; // ก้นกล่องตาย
            HazardBox(c, "RiverKill", new Vector3(0f, (GlideFloorKillTop + killBottom) * 0.5f, midZ), // แผ่นตายเหนือพื้นแม่น้ำ
                new Vector3(60f, GlideFloorKillTop - killBottom, length), group); // ขนาดแผ่นตาย
        }

        /// <summary>
        /// A rock slab hanging in the canyon (arch lintel, overhang): visual cube with a mesa cap on top, and a
        /// kill trigger <see cref="GlideKillInset"/> inside its underside and front / back faces.
        /// </summary>
        private static void RockSlab(Context c, ValleyMats m, string name, float xMin, float xMax, float z, float thickness, float bottomY, float topY) // สร้างแผ่นหินแขวน (ซุ้ม/หินยื่น)
        {
            var centre = new Vector3((xMin + xMax) * 0.5f, (bottomY + topY) * 0.5f, z); // จุดกลาง
            var size = new Vector3(xMax - xMin, topY - bottomY, thickness); // ขนาด
            Prim(PrimitiveType.Cube, name, c.Course, centre, size, m.ArchRock); // ก้อนหิน
            HazardBox(c, name + "_Kill", centre, new Vector3(size.x, size.y - 2f * GlideKillInset, size.z - 2f * GlideKillInset)); // กล่องตายลึกเข้าไปในหิน
            GrassIsland(c, name + "_Cap", centre.x, topY + 0.6f, z, size.x, thickness + 0.4f, topY - 0.8f, m.PadRock); // เนินหินบนยอด
        }

        /// <summary>A stone arch spanning the canyon at <paramref name="z"/> (its ends sink 1 m into the walls); fly under it.</summary>
        private static void StoneArch(Context c, ValleyMats m, CanyonPoint[] path, string name, float z, float thickness, float undersideY, float topY) // สร้างซุ้มหินโค้งข้ามหุบเขา
        {
            SampleCanyon(path, z, out float cx, out float halfLeft, out float halfRight); // ความกว้างหุบเขาที่ z
            RockSlab(c, m, name, cx - halfLeft - 1f, cx + halfRight + 1f, z, thickness, undersideY, topY); // แผ่นหินปลายฝังในกำแพง 1 m
        }

        /// <summary>A rock spire rising from the river bed to <paramref name="topY"/> (capsule kill trigger, a small rock tip on top).</summary>
        private static void RockSpire(Context c, ValleyMats m, string name, float x, float z, float radius, float topY) // สร้างเสาหินจากพื้นแม่น้ำ
        {
            float height = topY - GlideFloorY; // ความสูงเสา
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = new Vector3(x, GlideFloorY + height * 0.5f, z); // วางกลางเสา
            Prim(PrimitiveType.Cylinder, "Column", root.transform, Vector3.zero, new Vector3(radius * 2f, height * 0.5f, radius * 2f), m.ArchRock); // ตัวเสา
            var capsule = root.AddComponent<CapsuleCollider>(); // พื้นที่ชนรูปแคปซูล
            capsule.isTrigger = true; // ชนแบบ trigger
            capsule.direction = 1; // แกนตั้ง (Y)
            capsule.radius = Mathf.Max(0.1f, radius - GlideKillInset); // รัศมีเล็กกว่าเสา
            capsule.height = Mathf.Max(capsule.radius * 2f, height - GlideKillInset); // ความสูงแคปซูล
            c.Result.Hazards.Add(root.AddComponent<KillVolume>()); // โดนแล้วตาย
            PlaceModel("Rock_4_C", new Vector3(x, topY - 0.4f, z), new Vector3(0f, x * 37f, 0f), Vector3.one * (radius * 0.45f), m.PadRock, c.Scenery); // หินแหลมบนยอด (ฉาก)
        }

        /// <summary>
        /// A landing ledge: a solid apron then the checkpoint (or the level 1 finish) pad, both
        /// <see cref="GlideLedgeSize"/> wide; a kill trigger in the rock under their 1 m solid tops; and a
        /// <see cref="GlideLandingZone"/> over them, the full canyon width, from the top up past the leg's
        /// ceiling, so every glide that reaches the ledge ends there.
        /// </summary>
        private static void GlideLedge(Context c, ValleyMats m, CanyonPoint[] path, string name, float x, float topY, float padCentreZ, // สร้างแท่นลงจอดหลังร่อน
            float legCeilingY, bool finish) // เพดานช่วงร่อนและเป็นเส้นชัยไหม
        {
            float half = GlideLedgeSize * 0.5f; // ครึ่งขนาดแท่น
            float padNear = padCentreZ - half, padFar = padCentreZ + half, apronStart = padNear - GlideApronLength; // ขอบใกล้ ขอบไกล และต้นลาน
            Slab(c, name + "_Apron", x, topY, (apronStart + padNear) * 0.5f, GlideLedgeSize, GlideApronLength, c.In.PlatformMaterial, m.Pillar, GlideFloorY); // ลานหน้าแท่น
            if (finish) AddFinish(c, x, topY, padCentreZ, GlideLedgeSize, GlideLedgeSize, m.Pillar, GlideFloorY); // เส้นชัย
            else AddCheckpoint(c, name, x, topY, padCentreZ, GlideLedgeSize, m.Pillar, GlideFloorY); // หรือจุดเซฟ

            float bodyTop = topY - 1.05f; // ยอดตัวหินใต้แท่น
            HazardBox(c, name + "_RockKill", new Vector3(x, (GlideFloorY + bodyTop) * 0.5f, (apronStart + padFar) * 0.5f), // กล่องตายในหินใต้แท่น
                new Vector3(GlideLedgeSize - 2f * GlideKillInset, bodyTop - GlideFloorY, padFar - apronStart - 2f * GlideKillInset)); // ขนาดกล่องตาย

            SampleCanyon(path, (apronStart + padFar) * 0.5f, out float cx, out float halfLeft, out float halfRight); // ความกว้างหุบเขาที่แท่น
            float bottom = topY + 0.05f, top = legCeilingY + GlideLandingHeadroom; // ก้นและยอดโซนลงจอด
            var landing = new GameObject(name + "_GlideLanding"); // โซนลงจอด
            landing.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            landing.transform.position = new Vector3(cx + (halfRight - halfLeft) * 0.5f, (bottom + top) * 0.5f, (apronStart + padFar) * 0.5f); // วางกลางหุบเขาเหนือแท่น
            var box = landing.AddComponent<BoxCollider>(); // พื้นที่โซน
            box.isTrigger = true; // ชนแบบ trigger
            box.size = new Vector3(halfLeft + halfRight - 2f * GlideKillInset, top - bottom, padFar - apronStart); // กว้างเต็มหุบเขา
            landing.AddComponent<GlideLandingZone>(); // จบการร่อนเมื่อเข้าโซน
        }

        /// <summary>
        /// A launch past a pad's +Z edge at <paramref name="edgeZ"/>: a <see cref="GlideZone"/> trigger in the air
        /// just beyond the edge (ceiling <see cref="GlideCeilingAboveLaunch"/> above the pad top), a pale lip on
        /// the edge and white streaks drifting forward as the cue.
        /// </summary>
        private static void GlideLaunch(Context c, ValleyMats m, string name, float x, float topY, float edgeZ, GameObject glider) // สร้างจุดเริ่มร่อนที่ขอบแท่น
        {
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = new Vector3(x, topY, edgeZ); // วางที่ขอบแท่น
            float width = GlideLedgeSize + 1f; // ความกว้างโซน
            var box = root.AddComponent<BoxCollider>(); // พื้นที่โซนร่อน
            box.isTrigger = true; // ชนแบบ trigger
            box.size = new Vector3(width, GlideLaunchBelow + GlideLaunchAbove, GlideLaunchDepth); // ขนาดโซน
            box.center = new Vector3(0f, (GlideLaunchAbove - GlideLaunchBelow) * 0.5f, GlideLaunchGap + GlideLaunchDepth * 0.5f); // อยู่เลยขอบแท่นออกไป
            var zone = root.AddComponent<GlideZone>(); // โซนเริ่มร่อน
            SetFields(zone, ("ceilingHeight", GlideCeilingAboveLaunch), ("gliderVisual", glider.transform)); // เพดานและเครื่องร่อนที่โชว์

            Prim(PrimitiveType.Cube, "LaunchLip", root.transform, new Vector3(0f, 0.02f, -0.25f), new Vector3(GlideLedgeSize - 0.4f, 0.04f, 0.4f), m.VentRim); // ขอบสีอ่อนบอกจุดกระโดด
            var streaks = new GameObject("Streaks"); // กลุ่มเส้นลม
            streaks.transform.SetParent(root.transform, false); // ติดกับจุดเริ่มร่อน
            streaks.transform.localPosition = new Vector3(0f, 1f, GlideLaunchGap + 5f); // อยู่ข้างหน้าขอบ
            var rng = new System.Random(7000 + (int)(edgeZ * 10f)); // seed ตามตำแหน่งขอบ
            for (int i = 0; i < 8; i++) // เส้นลม 8 เส้น
            {
                var local = new Vector3(((float)rng.NextDouble() - 0.5f) * width, ((float)rng.NextDouble() - 0.3f) * 3f, 0f); // ตำแหน่งสุ่ม
                Prim(PrimitiveType.Cylinder, "Streak", streaks.transform, local, new Vector3(0.05f, 0.7f, 0.05f), m.Streak, new Vector3(90f, 0f, 0f)); // แท่งเส้นลมชี้ไปข้างหน้า
            }
            var drift = streaks.AddComponent<StreakDrift>(); // ให้เส้นลมเลื่อนไปข้างหน้า
            SetFields(drift, ("localDirection", Vector3.forward), ("speed", 9f), ("loopLength", 10f)); // ทิศ ความเร็ว ระยะวน
        }

        /// <summary>A hawk centred on the canyon's middle at <paramref name="z"/> (plus <paramref name="offsetX"/>), at height <paramref name="y"/>.</summary>
        private static Hawk AddHawkInCanyon(Context c, ValleyMats m, string name, float z, float offsetX, float y, HawkPattern pattern, Vector3 radii, // สร้างเหยี่ยวกลางหุบเขาที่ z
            float period, float phase) // คาบและเฟส
        {
            SampleCanyon(Valley1Canyon, z, out float centreX, out _, out _); // หากึ่งกลางหุบเขา
            return AddHawk(c, m, name, new Vector3(centreX + offsetX, y, z), pattern, radii, period, phase); // สร้างเหยี่ยว
        }

        /// <summary>
        /// A hawk (Meshy model, else a primitive stand-in), wingspan 2.6 m, flying <paramref name="pattern"/> around
        /// <paramref name="centre"/>. Its kill box (<see cref="HawkHitbox"/>) is smaller than the model.
        /// </summary>
        private static Hawk AddHawk(Context c, ValleyMats m, string name, Vector3 centre, HawkPattern pattern, Vector3 radii, float period, float phase, // สร้างเหยี่ยว
            float diveFraction = 0.45f, float returnLift = 6f) // สัดส่วนการพุ่งและความสูงตอนกลับ
        {
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = centre; // วางที่จุดศูนย์กลางการบิน
            var box = root.AddComponent<BoxCollider>(); // พื้นที่ชน
            box.isTrigger = true; // ชนแบบ trigger
            box.size = HawkHitbox; // ขนาดเล็กกว่าโมเดล
            c.Result.Hazards.Add(root.AddComponent<KillVolume>()); // โดนแล้วตาย

            var visual = new GameObject("Visual").transform; // ส่วนที่มองเห็น
            visual.SetParent(root.transform, false); // ติดกับเหยี่ยว
            Transform[] wings = new Transform[2]; // ปีกซ้ายและขวา
            MeshyPropBaker.HawkParts meshy = MeshyHawk(); // โมเดลเหยี่ยวจาก Meshy
            if (meshy != null) // มีโมเดล
            {
                // Meshy hawk: body plus two wing meshes hinged at the shoulders (Hawk flaps them).
                MeshyPropBaker.AddMeshChild("Body", visual, meshy.Body, meshy.Material, Vector3.zero); // ลำตัว
                wings[0] = MeshyPropBaker.AddMeshChild("Wing_L", visual, meshy.LeftWing, meshy.Material, meshy.LeftHinge).transform; // ปีกซ้าย (หมุนที่ไหล่)
                wings[1] = MeshyPropBaker.AddMeshChild("Wing_R", visual, meshy.RightWing, meshy.Material, meshy.RightHinge).transform; // ปีกขวา (หมุนที่ไหล่)
            }
            else // ไม่มีโมเดล ประกอบจากรูปทรง
            {
                Prim(PrimitiveType.Sphere, "Body", visual, Vector3.zero, new Vector3(0.42f, 0.36f, 1.0f), m.HawkBrown); // ลำตัวสีน้ำตาล
                Prim(PrimitiveType.Sphere, "Chest", visual, new Vector3(0f, -0.06f, 0.18f), new Vector3(0.34f, 0.28f, 0.5f), m.HawkWhite); // อกสีขาว
                Prim(PrimitiveType.Sphere, "Head", visual, new Vector3(0f, 0.08f, 0.55f), new Vector3(0.3f, 0.28f, 0.32f), m.HawkWhite); // หัวสีขาว
                Prim(PrimitiveType.Cube, "Beak", visual, new Vector3(0f, 0.04f, 0.74f), new Vector3(0.08f, 0.08f, 0.16f), m.HawkBeak); // ปากสีเหลือง
                Prim(PrimitiveType.Cube, "Tail", visual, new Vector3(0f, 0.02f, -0.62f), new Vector3(0.42f, 0.05f, 0.36f), m.HawkBrown); // หาง
                Prim(PrimitiveType.Cube, "TailTip", visual, new Vector3(0f, 0.02f, -0.83f), new Vector3(0.44f, 0.05f, 0.08f), m.HawkWhite); // ปลายหางสีขาว

                for (int s = 0; s < 2; s++) // สร้างปีกสองข้าง
                {
                    float side = s == 0 ? -1f : 1f; // -1 ซ้าย, +1 ขวา
                    var wing = new GameObject(s == 0 ? "Wing_L" : "Wing_R").transform; // ข้อต่อปีก
                    wing.SetParent(visual, false); // ติดกับตัว
                    wing.localPosition = new Vector3(side * 0.12f, 0.08f, 0.05f); // ตำแหน่งไหล่
                    Prim(PrimitiveType.Sphere, "Feathers", wing, new Vector3(side * 0.62f, 0f, 0f), new Vector3(1.25f, 0.07f, 0.6f), m.HawkBrown); // ขนปีก
                    Prim(PrimitiveType.Sphere, "Tip", wing, new Vector3(side * 1.15f, 0f, -0.05f), new Vector3(0.4f, 0.06f, 0.42f), m.HawkWhite); // ปลายปีกสีขาว
                    wings[s] = wing; // เก็บปีกไว้
                }
            }

            var hawk = root.AddComponent<Hawk>(); // ตัวควบคุมการบินของเหยี่ยว
            SetFields(hawk, // ตั้งค่าการบิน
                ("pattern", (int)pattern), // รูปแบบการบิน
                ("radii", radii), // รัศมีการบิน
                ("periodSeconds", period), // คาบ
                ("phaseSeconds", phase), // เฟส
                ("diveFraction", diveFraction), // สัดส่วนช่วงพุ่ง
                ("returnLift", returnLift), // ความสูงตอนบินกลับ
                ("leftWing", wings[0]), // ปีกซ้ายที่กระพือ
                ("rightWing", wings[1])); // ปีกขวาที่กระพือ
            return hawk; // ส่งเหยี่ยวกลับ
        }

        // Glider frame for Sam (metres, glider space: origin between the handle poles at grip height, +Z forward).
        private const float GliderGripHalfWidth = 0.32f; // ระยะเสาจับจากกลางหัว Sam
        private const float GliderWingAboveGrip = 0.45f; // ปีกอยู่เหนือมือจับ (พ้นหัว Sam)
        private const float GliderWingAhead = 0.1f; // ปีกยื่นไปข้างหน้ามือจับ
        private const float GliderPoleRadius = 0.022f; // รัศมีเสาจับ
        private const float GliderBraceRadius = 0.016f; // รัศมีไม้ค้ำ

        /// <summary>A wooden rod (cylinder, no collider) from <paramref name="a"/> to <paramref name="b"/>, local to <paramref name="parent"/>.</summary>
        private static void Strut(Transform parent, string name, Vector3 a, Vector3 b, float radius, Material material) // สร้างไม้เส้นจาก a ถึง b
        {
            Vector3 d = b - a; // เวกเตอร์จาก a ไป b
            Quaternion rot = Quaternion.FromToRotation(Vector3.up, d.normalized); // หมุนทรงกระบอกให้ชี้ตาม
            Prim(PrimitiveType.Cylinder, name, parent, (a + b) * 0.5f, new Vector3(radius * 2f, d.magnitude * 0.5f, radius * 2f), material, rot.eulerAngles); // ทรงกระบอกไม่มี collider
        }

        private static MeshyPropBaker.HawkParts cachedHawk; // เหยี่ยวที่ bake ไว้แล้ว
        private static int cachedHawkFrame = -1; // เฟรมที่ bake

        /// <summary>The baked Meshy hawk, baked once per build (null when the model is missing).</summary>
        private static MeshyPropBaker.HawkParts MeshyHawk() // คืนโมเดลเหยี่ยว (bake ครั้งเดียวต่อการสร้าง)
        {
            int frame = Time.frameCount; // เฟรมปัจจุบัน
            if (cachedHawk == null || cachedHawkFrame != frame || cachedHawk.Body == null) // ยังไม่มีหรือเก่าแล้ว
            {
                cachedHawk = MeshyPropBaker.BakeHawk(); // bake ใหม่
                cachedHawkFrame = frame; // จำเฟรม
            }
            return cachedHawk; // ส่งกลับ
        }

        /// <summary>
        /// The glider shown on Sam's back while gliding (original stand-in: a broad pale leaf canopy with a
        /// pointed tip, a spine and veins, on a short strut). Built inactive; GlideMode attaches and shows it.
        /// Visual only, no colliders.
        /// </summary>
        private static GameObject GliderVisual(Context c, ValleyMats m) // สร้างเครื่องร่อนบนหลัง Sam
        {
            var root = new GameObject("GliderVisual"); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            Transform t = root.transform; // ตัวย่อ transform
            MeshyPropBaker.GliderParts meshy = MeshyPropBaker.BakeGlider(); // โมเดลปีกจาก Meshy
            if (meshy != null) // มีโมเดล
            {
                // Meshy wing on a frame made for Sam (short arms, big head): the origin is the middle between the two
                // handle poles, at grip height; GlideMode puts it at Sam's raised hands. Each pole runs from just under
                // the wing down past the grip, with braces up to the keel ahead of and behind the head. Nothing
                // crosses over the head. Visual only, no colliders.
                MeshyPropBaker.AddMeshChild("Wing", t, meshy.Mesh, meshy.Material, new Vector3(0f, GliderWingAboveGrip, GliderWingAhead)); // ปีกเหนือมือจับ
                float keelY = GliderWingAboveGrip + 0.02f; // ความสูงกระดูกงู
                for (int s = -1; s <= 1; s += 2) // ฝั่งซ้ายและขวา
                {
                    var grip = new Vector3(s * GliderGripHalfWidth, 0f, 0f); // ตำแหน่งมือจับ
                    string side = s < 0 ? "_L" : "_R"; // ชื่อฝั่ง
                    Strut(t, "Pole" + side, grip + Vector3.down * 0.12f, new Vector3(s * 0.2f, keelY, 0f), GliderPoleRadius, m.GliderFrame); // เสาจับขึ้นถึงปีก
                    Strut(t, "BraceFront" + side, grip + Vector3.down * 0.12f, new Vector3(0f, keelY, 0.55f), GliderBraceRadius, m.GliderFrame); // ไม้ค้ำหน้า
                    Strut(t, "BraceBack" + side, grip + Vector3.down * 0.12f, new Vector3(0f, keelY, -0.4f), GliderBraceRadius, m.GliderFrame); // ไม้ค้ำหลัง
                    Prim(PrimitiveType.Sphere, "Handle" + side, t, grip, new Vector3(0.07f, 0.13f, 0.07f), m.GliderFrame); // ด้ามจับ
                }
                Strut(t, "Keel", new Vector3(0f, keelY, -0.45f), new Vector3(0f, keelY, 0.6f), GliderBraceRadius, m.GliderFrame); // กระดูกงูใต้ปีก
                root.SetActive(false); // ซ่อนไว้ก่อน GlideMode จะเปิด
                return root; // ส่งกลับ
            }
            Prim(PrimitiveType.Cylinder, "Strut", t, new Vector3(0f, 0.12f, 0f), new Vector3(0.05f, 0.12f, 0.05f), m.GliderFrame); // ไม่มีโมเดล: เสาสั้น
            Prim(PrimitiveType.Cube, "Grip", t, Vector3.zero, new Vector3(0.5f, 0.04f, 0.04f), m.GliderFrame); // มือจับ
            Prim(PrimitiveType.Sphere, "Canopy", t, new Vector3(0f, 0.27f, 0f), new Vector3(2.2f, 0.06f, 0.95f), m.GliderLeaf); // ใบไม้ใหญ่
            Prim(PrimitiveType.Sphere, "Tip", t, new Vector3(0f, 0.28f, 0.5f), new Vector3(0.55f, 0.05f, 0.6f), m.GliderLeaf); // ปลายแหลม
            Prim(PrimitiveType.Cube, "Spine", t, new Vector3(0f, 0.31f, 0.05f), new Vector3(0.05f, 0.04f, 1.25f), m.GliderFrame); // ก้านกลาง
            for (int s = -1; s <= 1; s += 2) // เส้นใบซ้ายและขวา
            {
                Prim(PrimitiveType.Cube, "Vein", t, new Vector3(s * 0.45f, 0.31f, 0.02f), new Vector3(0.03f, 0.03f, 1.0f), m.GliderFrame, new Vector3(0f, s * 55f, 0f)); // เส้นใบ
            }
            root.SetActive(false); // ซ่อนไว้ก่อน
            return root; // ส่งกลับ
        }

        // ------------------------------------------------------------------ scenery

        /// <summary>
        /// Tall flat-topped sandstone mesas on both sides of the canyon with small dry trees and bushes on top,
        /// a second row of taller ones behind, and white wind streaks drifting through. Visual only,
        /// shared tinted materials, no shadows. Deterministic for a given <paramref name="seed"/>.
        /// <paramref name="ambientStreaks"/> false leaves out the drifting streaks (the walled glide canyon).
        /// </summary>
        private static void ValleyScenery(Context c, ValleyMats m, float zMin, float zMax, int seed, bool ambientStreaks = true) // สร้างฉากเมซารอบหุบเขา
        {
            var rng = new System.Random(seed); // สุ่มแบบได้ผลเดิมทุกครั้ง
            string[] plants = { "Tree_1_A", "Tree_2_A", "Tree_3_A", "Tree_4_A", "Bush_3_A", "Bush_2_A" }; // โมเดลต้นไม้และพุ่มไม้

            for (float z = zMin; z <= zMax; z += 20f) // ทุก 20 m ตามเส้นทาง
            {
                for (int s = 0; s < 2; s++) // ฝั่งซ้ายและขวา
                {
                    float side = s == 0 ? -1f : 1f; // -1 ซ้าย, +1 ขวา

                    // Near mesa: inner edge at |x| >= 24, clear of the secret branches (|x| up to 16.7).
                    float sizeX = 14f + (float)rng.NextDouble() * 8f; // ความกว้างเมซา
                    float sizeZ = 16f + (float)rng.NextDouble() * 6f; // ความยาวเมซา
                    float topY = 8f + (float)rng.NextDouble() * 26f; // ความสูงเมซา
                    float cx = side * (24f + sizeX * 0.5f + (float)rng.NextDouble() * 8f); // ตำแหน่ง x (ห่างทางลับ)
                    float cz = z + (float)rng.NextDouble() * 6f; // ตำแหน่ง z
                    GrassIsland(c, "Mesa_" + (side < 0f ? "L_" : "R_") + z, cx, topY, cz, sizeX, sizeZ, ValleyBottomY, m.PadRock, c.Scenery); // เมซาใกล้

                    int plantCount = 3 + rng.Next(3); // จำนวนต้นไม้ 3-5
                    for (int i = 0; i < plantCount; i++) // วางต้นไม้บนเมซา
                    {
                        Vector3 position = new Vector3(cx + ((float)rng.NextDouble() - 0.5f) * sizeX * 0.6f, topY, // ตำแหน่งสุ่มบนยอด
                            cz + ((float)rng.NextDouble() - 0.5f) * sizeZ * 0.6f); // ตำแหน่ง z สุ่ม
                        PlaceModel(plants[rng.Next(plants.Length)], position, new Vector3(0f, (float)rng.NextDouble() * 360f, 0f), // ต้นไม้แห้งมุมสุ่ม
                            Vector3.one * (1.2f + (float)rng.NextDouble() * 0.6f), m.DryTree, c.Scenery); // ขนาดสุ่ม
                    }

                    // Far mesa, taller, no plants (it fades into the mist).
                    float farX = side * (62f + (float)rng.NextDouble() * 20f); // ตำแหน่ง x เมซาไกล
                    float farTop = 24f + (float)rng.NextDouble() * 24f; // ความสูงเมซาไกล
                    float farSize = 20f + (float)rng.NextDouble() * 10f; // ขนาดเมซาไกล
                    if (Mathf.RoundToInt(z / 20f) % 2 == 0) // ทุกสองช่วง ลดจำนวน triangle
                    {
                        GrassIsland(c, "FarMesa_" + (side < 0f ? "L_" : "R_") + z, farX, farTop, cz + 8f, farSize, 22f, ValleyBottomY, m.PadRock, c.Scenery); // เมซาไกล (จางในหมอก)
                    }

                    // Ambient white wind streaks drifting across the canyon.
                    if (!ambientStreaks) continue; // ไม่เอาเส้นลมก็ข้าม
                    var group = new GameObject("AmbientStreaks"); // กลุ่มเส้นลมลอย
                    group.transform.SetParent(c.Scenery, false); // ใส่ในฉาก
                    group.transform.position = new Vector3(side * (10f + (float)rng.NextDouble() * 8f), -2f + (float)rng.NextDouble() * 14f, cz); // ตำแหน่งสุ่ม
                    for (int i = 0; i < 5; i++) // เส้นลม 5 เส้น
                    {
                        var local = new Vector3(0f, ((float)rng.NextDouble() - 0.5f) * 6f, ((float)rng.NextDouble() - 0.5f) * 14f); // ตำแหน่งสุ่มในกลุ่ม
                        Prim(PrimitiveType.Cylinder, "Streak", group.transform, local, new Vector3(0.06f, 1.2f, 0.06f), m.Streak, new Vector3(0f, 0f, 90f)); // แท่งเส้นลมวางนอน
                    }
                    var drift = group.AddComponent<StreakDrift>(); // ให้เส้นลมเลื่อน
                    SetFields(drift, ("localDirection", Vector3.right), ("speed", 9f), ("loopLength", 40f)); // ทิศ ความเร็ว ระยะวน
                }
            }
        }
    }
}
#endif

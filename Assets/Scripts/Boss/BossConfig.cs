using System; // ใช้ Array.Empty
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// ค่าปรับแต่งทั้งหมดของการสู้ Tempest: เวลา, HP บอส, ช่วงอมตะหลังโดน, รอบการโจมตี, ช่วงบอสเหนื่อย,
    /// การดูด และข้อความบนจอ. ท่าโจมตีเป็น asset แยกที่ลิสต์ไว้ที่นี่.
    /// Implements: story-008 criterion 9.
    /// </summary>
    [CreateAssetMenu(fileName = "BossConfig", menuName = "Weather For Sale/Boss/Boss Config")] // เพิ่มเมนูสร้าง asset
    public sealed class BossConfig : ScriptableObject // asset เก็บค่าการต่อสู้บอส
    {
        [Header("Player")] // หัวข้อใน Inspector: ผู้เล่น
        [Min(0f), Tooltip("Seconds after a hit when the player cannot be thrown again (so overlapping attacks do not chain-throw Sam).")] public float hitImmuneSeconds = 0.6f; // เวลาอมตะหลังโดนตี
        [Min(1f), Tooltip("How far below the arena floor Sam may fall before he is lost, metres.")] public float fallDeathDepth = 4f; // ตกลึกเท่านี้ใต้พื้นถือว่าแพ้

        [Header("Fight")] // หัวข้อใน Inspector: การต่อสู้
        [Tooltip("Name shown on the boss bar.")] public string bossName = "Tempest"; // ชื่อบอสบนแถบ HP
        [Min(1f), Tooltip("Seconds to win before it is Game Over (3 minutes).")] public float fightSeconds = 180f; // เวลาจำกัดของการสู้
        [Min(1), Tooltip("Boss hit points. One successful suction takes one; the phases follow from the HP left.")] public int bossMaxHp = 5; // HP สูงสุดของบอส
        [Min(0f), Tooltip("Seconds of intro before the first attack.")] public float introSeconds = 2.5f; // เวลาเปิดตัวก่อนโจมตีแรก

        [Header("Phases (decided by the boss HP left)")] // หัวข้อใน Inspector: เฟส
        [Min(1), Tooltip("Phase 2 starts when the boss HP is this or lower.")] public int phase2AtHp = 4; // HP ที่เริ่มเฟส 2
        [Min(1), Tooltip("Phase 3 starts when the boss HP is this or lower.")] public int phase3AtHp = 2; // HP ที่เริ่มเฟส 3
        [Tooltip("Phase 1 plays only these patterns (one attack to start with).")] public BossAttackPattern[] phase1Patterns = Array.Empty<BossAttackPattern>(); // ท่าที่ใช้ในเฟส 1
        [Tooltip("Phases 2 and 3 play all of these patterns, once each per round, in random order.")] public BossAttackPattern[] patterns = Array.Empty<BossAttackPattern>(); // ท่าทั้งหมดของเฟส 2-3
        [Tooltip("How many attacks one round plays in phase 1, 2 and 3 (picked at random from the pool, so rounds differ). Keeps all 5 suctions inside the 3-minute clock.")] public int[] attacksPerRound = { 1, 2, 3 }; // จำนวนท่าต่อรอบในแต่ละเฟส
        [Tooltip("Difficulty of phase 1, 2 and 3: more hits, shorter warnings and shorter pauses.")] public float[] phaseDifficulty = { 1f, 1.5f, 2.2f }; // ความยากของแต่ละเฟส
        [Min(0f), Tooltip("Pause between two attacks at difficulty 1, seconds (divided by the difficulty).")] public float pauseBetweenAttacks = 1.0f; // เวลาพักระหว่างท่า
        [Min(0.5f), Tooltip("Seconds the boss clutches its head after a successful suction.")] public float painSeconds = 2.2f; // เวลาบอสเจ็บหลังโดนดูด

        [Header("Storm Crystal (dropped from this phase on, after every successful suction)")] // หัวข้อใน Inspector: คริสตัล
        [Range(1, 3), Tooltip("Phase from which a successful suction drops the crystal.")] public int dropFromPhase = 3; // เฟสที่เริ่มดรอปคริสตัล
        [Min(1f), Tooltip("The crystal lands this far from the middle of the arena, metres.")] public float itemDropRadius = 9f; // ระยะจากกลางสนามที่คริสตัลตก
        [Min(1f), Tooltip("Extra gain multiplier of the next suction after picking the crystal up.")] public float boostGainMultiplier = 1.8f; // ตัวคูณแรงดูดเมื่อมีคริสตัล
        [Min(0f), Tooltip("Extra seconds of the next suction after picking the crystal up (and no gauge decay).")] public float boostExtraSeconds = 5f; // เวลาดูดเพิ่มเมื่อมีคริสตัล

        [Header("Tired window")] // หัวข้อใน Inspector: ช่วงบอสเหนื่อย
        [Min(0f), Tooltip("Seconds the boss sinks and shows the tired signal before the suction opens.")] public float tiredWarnSeconds = 0.9f; // เวลาเตือนก่อนเปิดให้ดูด
        [Min(1f), Tooltip("Seconds the player has to fill the gauge before the boss recovers.")] public float suctionSeconds = 12f; // เวลาที่ให้ดูดจนเต็ม

        [Header("Suction (keys, gauge size and steps come from the map SuctionConfig)")] // หัวข้อใน Inspector: การดูด
        [Min(0.1f), Tooltip("How much more one press adds than in the map suction. The boss suction is meant to be easier.")] public float suctionGainMultiplier = 2.2f; // ตัวคูณแรงดูดต่อการกด
        [Min(0f), Tooltip("How much of the map suction's gauge decay applies here (0 = none, 1 = the same).")] public float suctionDecayMultiplier = 0.3f; // ตัวคูณการลดของเกจ
        [Min(0.5f), Tooltip("Radius of the cloud of streaks that leave the boss, metres.")] public float suctionStreakRadius = 4f; // รัศมีเส้นดูดรอบบอส
        [Tooltip("Colour of the suction streaks.")] public Color suctionStreakColor = new Color(0.8f, 0.5f, 1f, 0.9f); // สีเส้นดูด
        [Tooltip("Colour of the bottle Sam holds in the boss fight (the purple bottle).")] public Color bottleColour = new Color(0.72f, 0.45f, 1f, 1f); // สีขวดม่วงของ Sam

        [Header("Arena")] // หัวข้อใน Inspector: สนาม
        [Min(4f), Tooltip("Walkable radius of the arena floor, metres.")] public float arenaRadius = 22f; // รัศมีพื้นสนามที่เดินได้
        [Tooltip("Show a rainbow in the arena when the boss is sealed (off: the sky only clears).")] public bool rainbowOnWin; // โชว์รุ้งตอนชนะหรือไม่

        [Header("Secret stars (by the time the fight took)")] // หัวข้อใน Inspector: ดาวลับ
        [Min(1f), Tooltip("Seal Tempest within this many seconds for 3 secret stars.")] public float threeStarSeconds = 100f; // ชนะภายในเวลานี้ได้ 3 ดาว
        [Min(1f), Tooltip("Seal Tempest within this many seconds for 2 secret stars; any win gets 1.")] public float twoStarSeconds = 140f; // ชนะภายในเวลานี้ได้ 2 ดาว

        /// <summary>ดาวลับ (1-3) ของการชนะที่ใช้เวลา <paramref name="seconds"/>.</summary>
        public int SecretStarsFor(float seconds) => seconds <= threeStarSeconds ? 3 : seconds <= twoStarSeconds ? 2 : 1; // คำนวณดาวจากเวลาที่ใช้
        [Min(0f), Tooltip("Height of the boss body centre above the floor while it attacks, metres (the charge's low height: the 13 m body floats just off the floor, the whole of it on screen; the fight keeps this height).")] public float bossHoverHeight = 6.5f; // ความสูงบอสตอนโจมตี
        [Min(0f), Tooltip("Height of the boss body centre above the floor while it is tired, metres (low enough to reach with the bottle).")] public float bossTiredHeight = 6.5f; // ความสูงบอสตอนเหนื่อย

        [Header("Text")] // หัวข้อใน Inspector: ข้อความ
        public string introBanner = "Tempest is coming!"; // ป้ายตอนเปิดตัว
        public string tiredBanner = "Tempest is tired! Collect it!"; // ป้ายตอนบอสเหนื่อย
        public string recoveredBanner = "It got away!"; // ป้ายตอนบอสหลุด
        public string phase2Banner = "Tempest is angry!"; // ป้ายเข้าเฟส 2
        public string phase3Banner = "Tempest is furious!"; // ป้ายเข้าเฟส 3
        public string itemBanner = "Storm Crystal! The next suction is easier."; // ป้ายตอนเก็บคริสตัล
        public string boostedTitle = "Boosted! Collect the Tempest!"; // หัวข้อตอนดูดแบบบูสต์
        public string promptFormat = "Press {0}!"; // รูปแบบข้อความบอกปุ่ม
        public string tapLabel = "TAP!"; // ข้อความให้กดรัว
        public string collectingTitle = "Collect the Tempest!"; // หัวข้อตอนดูด
        public string gameOverTitle = "Game Over"; // หัวข้อตอนแพ้
        public string timeUpTitle = "Time's Up!"; // หัวข้อตอนหมดเวลา
        public string restartLabel = "Try Again"; // ปุ่มเล่นใหม่
        public string victoryTitle = "Boss Sealed!"; // หัวข้อตอนชนะ
        public string victoryButton = "Continue"; // ปุ่มไปต่อหลังชนะ
    }
}

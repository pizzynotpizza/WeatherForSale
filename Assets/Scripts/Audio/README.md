# ระบบเสียง (`Assets/Scripts/Audio`)

> เพลงประจำฉาก เสียงบรรยากาศ และเสียงเอฟเฟกต์ของทั้งเกม

**ไฟล์ในโฟลเดอร์นี้:** 1 script · 223 บรรทัด

## สารบัญ

1. [ตารางสรุป script](#ตารางสรุป-script)
2. [รายละเอียดแต่ละ script](#รายละเอียดแต่ละ-script)
3. [โค้ดทั้งหมด](#โค้ดทั้งหมด)

## ตารางสรุป script

| Script | ใช้ทำอะไรในเกม | ทำงานยังไง (ฟังก์ชันหลัก) | ค่าที่ตั้งได้ใน Inspector | บรรทัด |
|---|---|---|---|---|
| [GameAudio.cs](#gameaudiocs) | ระบบเสียงกลางของทั้งเกม: เพลงประจำฉาก เสียงบรรยากาศ (ฝน ลม พายุหิมะ) และเสียงเอฟเฟกต์ สร้างตัวเองตอนเปิดเกมและอยู่ข้ามทุกฉาก (DontDestroyOnLoad) ไฟล์เสียงอยู่ใน Resources/Audio | `PlayPage`, `PlayCollect`, `PlayConfirm`, `PlayError`, `PlayCustomerArrive`, `PlayDialog`, `PlaySkip`, `PlayEnding`, `PlayBossAttack`, `PlayVoice`, `PlayBounce`, `PlayPause`, `PlaySuckPress`, `PlaySuckDone`, `PlayGlide`, | - | 223 |

## รายละเอียดแต่ละ script

### GameAudio.cs

- **class `GameAudio`** — ระบบเสียงกลางของทั้งเกม: เพลงประจำฉาก เสียงบรรยากาศ (ฝน ลม พายุหิมะ) และเสียงเอฟเฟกต์ สร้างตัวเองตอนเปิดเกมและอยู่ข้ามทุกฉาก (DontDestroyOnLoad) ไฟล์เสียงอยู่ใน Resources/Audio
- **class `GameAudioButton`** — ใส่เสียงคลิกให้ปุ่มอัตโนมัติ

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Bootstrap` | private | สร้างตัวเล่นเสียงตอนเปิดเกม |
| `Awake` | private | ตอนสร้าง: เตรียมช่องเสียงและโหลดเอฟเฟกต์ |
| `Source` | private | สร้างช่องเสียงหนึ่งช่อง |
| `Clip` | private | โหลดเสียงจาก Resources/Audio |
| `OnDestroy` | private | ตอนถูกลบ |
| `OnSceneLoaded` | private | เปลี่ยนฉาก: เลือกเพลงและผูกเสียงกับเหตุการณ์ |
| `Update` | private | ทุกเฟรม: เสียงเดินและเสียงดูด |
| `AddButtonSounds` | private | ใส่เสียงคลิกให้ทุกปุ่มที่ยังไม่มี |
| `SetLoop` | private | เปลี่ยนเสียงวนซ้ำของช่องหนึ่ง |
| `Play` | private | เล่นเอฟเฟกต์หนึ่งครั้ง |
| `PlayStatic` | private | เล่นเสียงจากที่อื่นในเกม |
| `PlayPage` | public | เสียงพลิกหน้า (คัตซีน) |
| `PlayCollect` | public | เสียงเก็บอากาศ / ของ |
| `PlayConfirm` | public | เสียงยืนยัน |
| `PlayError` | public | เสียงผิด / โดนตี |
| `PlayCustomerArrive` | public | เสียงลูกค้าเดินเข้าร้าน |
| `PlayDialog` | public | เสียงกดไปประโยคถัดไปในกล่องข้อความ/คัตซีน |
| `PlaySkip` | public | เสียงปุ่ม Skip |
| `PlayEnding` | public | เสียงฉากจบ |
| `PlayBossAttack` | public | เสียงท่าโจมตีบอส: Thunder (ฟ้าผ่า), BossHail, BossWind, BossCharge |
| `PlayVoice` | public | เสียงพูดสั้นๆ ตอนตัวละครขึ้นบทสนทนา: เสียงเดียวกันแต่ระดับเสียงต่างกันตามชื่อ |
| `PlayBounce` | public | เสียงดึ๋งตอนเด้งเห็ด/แท่นเด้ง |
| `PlayPause` | public | เสียงเปิดหน้า Paused |
| `PlaySuckPress` | public | เสียงกดถูกตอนดูดอากาศ |
| `PlaySuckDone` | public | เสียงดูดอากาศเข้าขวดสำเร็จ |
| `PlayGlide` | public | เสียงลมตอนเริ่มร่อน |
| `PlayButton` | internal | กดปุ่ม |
| `SetMusicVolume` | public | ความดังเพลง 0-1 (จากหน้าตั้งค่า) |
| `SetSfxVolume` | public | ความดังเอฟเฟกต์ 0-1 (เสียงบรรยากาศปรับตามด้วย) |
| `OnEnable` | private | เปิด: ผูกเสียง |
| `OnDisable` | private | ปิด: ถอดเสียง |

**เงื่อนไขที่ใช้ในการทำงาน**

- มีแล้วไม่สร้างซ้ำ
- มีตัวอื่นแล้วลบตัวนี้
- ไม่ใช่ตัวหลักก็ข้าม
- เลือกตามชื่อฉาก
- มีบอส
- บอสโดนดูด/โดนตี
- กระโดด (รวมเด้งเห็ด)
- ทุก 1 วินาที ใส่เสียงให้ปุ่มที่เพิ่งสร้าง
- เริ่มดูด: เปิดเสียงลมดูด
- ดูดเสร็จ: ปิด
- ยิ่งดูดนานเสียงยิ่งแหลมขึ้น
- ไม่มีผู้เล่น ลอยอยู่ หรือหยุดเกม ไม่มีเสียงเดิน
- ยืนนิ่ง
- ยังไม่ถึงก้าว
- เล่นเสียงก้าวเบาๆ
- ใส่เสียงคลิกถ้ายังไม่มี
- เพลงเดิมเล่นต่อไม่ต้องเริ่มใหม่
- ฉากนี้ไม่มีเสียงในช่องนี้
- เล่น
- ยังไม่มีระบบเสียง

## โค้ดทั้งหมด

โค้ดเต็มของทุก script ในโฟลเดอร์นี้ ทุกบรรทัดมีคำอธิบายภาษาไทยท้ายบรรทัด (`// ...`)

<details>
<summary><b>GameAudio.cs</b> (223 บรรทัด)</summary>

```csharp
using System.Collections; // ใช้ IEnumerator สำหรับโหลดเพลงแบบ coroutine
using UnityEngine; // ใช้ MonoBehaviour, AudioSource, Resources
using UnityEngine.SceneManagement; // ใช้ฟังตอนเปลี่ยนฉาก
using UnityEngine.UI; // ใช้ Button
using WeatherForSale.Boss; // ใช้เหตุการณ์ของการสู้บอส
using WeatherForSale.Obby; // ใช้เหตุการณ์ของด่าน obby
using WeatherForSale.Suction; // ใช้สถานะมินิเกมดูด
using WeatherForSale.UI; // ใช้ UI ของเกม

namespace WeatherForSale.Audio // กลุ่มโค้ดเสียง
{
    /// <summary>
    /// ระบบเสียงกลางของทั้งเกม: เพลงประจำฉาก เสียงบรรยากาศ (ฝน ลม พายุหิมะ) และเสียงเอฟเฟกต์
    /// สร้างตัวเองตอนเปิดเกมและอยู่ข้ามทุกฉาก (DontDestroyOnLoad) ไฟล์เสียงอยู่ใน Resources/Audio
    /// </summary>
    public sealed class GameAudio : MonoBehaviour // ตัวเล่นเสียงกลาง
    {
        private const float MusicBase = 0.3f, WeatherBase = 0.12f; // ความดังสูงสุดของเพลงและเสียงบรรยากาศ
        private static GameAudio instance; // ตัวเดียวของทั้งเกม
        private AudioSource music, sfx, weather, suck, voice; // ช่องเพลง เอฟเฟกต์ บรรยากาศ และเสียงดูด
        private AudioClip milestone, win, page, click, confirm, error, collect, arrive, dialog, skip, jump, lose, ending, bounce, hit, bossHurt, glide, pause, achievement, suckPress, suckDone, shardClip; // เสียงเอฟเฟกต์ทั้งหมด
        private float buttonScan; // เวลาถึงรอบหาปุ่มใหม่
        private readonly AudioClip[] steps = new AudioClip[4]; // เสียงเดิน 4 แบบสลับกัน
        private PlayerController player; // ผู้เล่นในฉาก (ไว้เล่นเสียงเดิน)
        private SuctionMinigame suction; // มินิเกมดูดในฉาก
        private LoadingScreen loadingScreen;
        private bool loadingWasVisible;
        private float stepTimer; // เวลาถึงก้าวถัดไป
        private int stepIndex; // ก้าวที่เท่าไร

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] // เรียกเองก่อนฉากแรกโหลด
        private static void Bootstrap() // สร้างตัวเล่นเสียงตอนเปิดเกม
        {
            if (instance != null) return; // มีแล้วไม่สร้างซ้ำ
            var host = new GameObject("GameAudio"); // วัตถุเปล่าไว้ถือเสียง
            DontDestroyOnLoad(host); // อยู่ข้ามทุกฉาก
            instance = host.AddComponent<GameAudio>(); // ใส่สคริปต์นี้
        }

        private void Awake() // ตอนสร้าง: เตรียมช่องเสียงและโหลดเอฟเฟกต์
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; } // มีตัวอื่นแล้วลบตัวนี้
            instance = this; // จำตัวนี้ไว้
            music = Source(true, MusicBase * 0.73f); // ช่องเพลง วนซ้ำ (0.22)
            sfx = Source(false, 0.6f); // ช่องเอฟเฟกต์
            sfx.ignoreListenerPause = true; // เสียงปุ่มยังดังตอนหยุดเกม
            weather = Source(true, WeatherBase); // ช่องบรรยากาศ วนซ้ำ
            suck = Source(true, 0.5f); suck.clip = Clip("Suction"); // ช่องเสียงดูด วนซ้ำ
            voice = Source(false, 0.5f); voice.clip = Clip("Voice"); // ช่องเสียงพูดของตัวละคร
            milestone = Clip("Checkpoint"); win = Clip("Victory"); // เสียงเช็กพอยต์ ชนะ
            page = Clip("PageTurn"); click = Clip("UiClick"); confirm = Clip("Confirm"); // เสียงพลิกหน้า กดปุ่ม ยืนยัน
            error = Clip("Error"); collect = Clip("WeatherCollect"); arrive = Clip("CustomerArrive"); // เสียงผิด เก็บของ ลูกค้ามา
            dialog = Clip("Dialog"); skip = Clip("Skip"); jump = Clip("Jump"); // เสียงกล่องข้อความ ข้าม กระโดด
            lose = Clip("GameOver"); ending = Clip("Ending"); // เสียงแพ้ และเสียงฉากจบ
            bounce = Clip("Bounce"); hit = Clip("Hit"); bossHurt = Clip("BossHurt"); glide = Clip("Glide"); // เด้ง โดนตี บอสเจ็บ ร่อน
            pause = Clip("PauseOpen"); achievement = Clip("Achievement"); suckPress = Clip("SuckPress"); suckDone = Clip("SuckDone"); shardClip = Clip("Shard"); // หยุดเกม ได้รางวัล ดูด เก็บ Shard
            WeatherForSale.Progress.ProgressService.AnyAchievementUnlocked += _ => Play(achievement); // ปลดล็อก achievement
            for (int i = 0; i < steps.Length; i++) steps[i] = Clip("Step" + i); // เสียงเดิน
            SceneManager.sceneLoaded += OnSceneLoaded; // ฟังทุกครั้งที่เปลี่ยนฉาก
        }

        private AudioSource Source(bool loop, float volume) // สร้างช่องเสียงหนึ่งช่อง
        {
            var s = gameObject.AddComponent<AudioSource>(); // เพิ่ม AudioSource
            s.loop = loop; s.volume = volume; // ตั้งวนซ้ำและความดัง
            return s; // ส่งกลับ
        }

        private static AudioClip Clip(string name) => Resources.Load<AudioClip>("Audio/" + name); // โหลดเสียงจาก Resources/Audio

        private void OnDestroy() // ตอนถูกลบ
        {
            if (instance != this) return; // ไม่ใช่ตัวหลักก็ข้าม
            SceneManager.sceneLoaded -= OnSceneLoaded; // เลิกฟังเปลี่ยนฉาก
            instance = null; // ล้างตัวหลัก
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) // เปลี่ยนฉาก: เลือกเพลงและผูกเสียงกับเหตุการณ์
        {
            string theme = "Adventure", ambience = null; // เพลงปกติ และยังไม่มีเสียงบรรยากาศ
            switch (scene.name) // เลือกตามชื่อฉาก
            {
                case "Shop": theme = "ShopTheme"; break; // ร้าน: เพลงร้าน
                case "Cutscene": theme = "CutsceneTheme"; break; // คัตซีน: เพลงเล่าเรื่อง
                case "Boss_Tempest": theme = "Tempest"; break; // บอส: เพลงสู้บอส
                case "Obby_Glacier": theme = "GlacierTheme"; ambience = "Blizzard"; break; // ธารน้ำแข็ง: เพลงหิมะ + พายุหิมะ
                case "Obby_Rainforest": theme = "ForestTheme"; ambience = "Rain"; break; // ป่าฝน: เพลงป่า + เสียงฝน
                case "Obby_Desert": theme = "DesertTheme"; ambience = "DesertWind"; break; // ทะเลทราย: เพลงทะเลทราย + ลม
                case "Obby_Valley": theme = "ValleyTheme"; ambience = "Wind"; break; // หุบเขา: เพลงสำรวจ + ลม
            }
            StopAllCoroutines(); // หยุดการโหลดเพลงของฉากก่อน
            StartCoroutine(SetLoop(music, theme)); // เปลี่ยนเพลง
            StartCoroutine(SetLoop(weather, ambience)); // เปลี่ยนเสียงบรรยากาศ
            foreach (var level in FindObjectsByType<ObbyLevelManager>(FindObjectsInactive.Include, FindObjectsSortMode.None)) // ด่าน obby ในฉาก
            {
                level.CheckpointReached += _ => Play(milestone); // ถึงเช็กพอยต์
                level.DeathCountChanged += _ => Play(error); // ตก
                level.StateChanged += state => Play(state == ObbyLevelState.Completed ? win : state == ObbyLevelState.GameOver ? lose : null); // ผ่านด่านหรือแพ้
            }
            var boss = FindFirstObjectByType<BossFightController>(); // การสู้บอสในฉาก (ถ้ามี)
            if (boss != null) // มีบอส
            {
                boss.CrystalCollected += () => Play(collect); // เก็บคริสตัล
                boss.PlayerHit += () => Play(hit); // แซมโดนตี
                boss.Finished += result => Play(result == BossResult.Won ? win : lose); // จบการสู้
            }
            var tempest = FindFirstObjectByType<TempestBoss>(); // ตัวบอส (ถ้ามี)
            if (tempest != null) tempest.Hit += () => Play(bossHurt); // บอสโดนดูด/โดนตี
            player = FindFirstObjectByType<PlayerController>(); // ผู้เล่นในฉากนี้ (ถ้ามี)
            if (player != null) player.Jumped += () => Play(jump); // กระโดด (รวมเด้งเห็ด)
            suction = FindFirstObjectByType<SuctionMinigame>(FindObjectsInactive.Include); // มินิเกมดูดในฉากนี้ (ถ้ามี)
            loadingScreen = FindFirstObjectByType<LoadingScreen>(FindObjectsInactive.Include);
            loadingWasVisible = loadingScreen != null && loadingScreen.IsShowing;
            AddButtonSounds(); // ใส่เสียงคลิกให้ทุกปุ่ม
            foreach (ShardPickup shard in FindObjectsByType<ShardPickup>(FindObjectsInactive.Include, FindObjectsSortMode.None)) // Shard ในฉาก
                shard.Collected += _ => Play(shardClip); // เก็บ Shard: เสียงโบนัส
        }

        private void Update() // ทุกเฟรม: เสียงเดินและเสียงดูด
        {
            buttonScan -= Time.unscaledDeltaTime; // นับถอยหลังรอบหาปุ่ม
            if (buttonScan <= 0f) { buttonScan = 1f; AddButtonSounds(); } // ทุก 1 วินาที ใส่เสียงให้ปุ่มที่เพิ่งสร้าง
            bool loading = loadingScreen != null && loadingScreen.IsShowing;
            if (loading != loadingWasVisible)
            {
                AudioListener.pause = loading;
                loadingWasVisible = loading;
            }
            bool sucking = suction != null && suction.Phase == SuctionPhase.Collecting; // กำลังดูดอยู่ไหม
            if (sucking && !suck.isPlaying) suck.Play(); // เริ่มดูด: เปิดเสียงลมดูด
            else if (!sucking && suck.isPlaying) suck.Stop(); // ดูดเสร็จ: ปิด
            if (sucking) suck.pitch = Mathf.Min(1.4f, suck.pitch + Time.deltaTime * 0.05f); else suck.pitch = 0.9f; // ยิ่งดูดนานเสียงยิ่งแหลมขึ้น

            if (player == null || !player.IsGrounded || Time.timeScale == 0f) return; // ไม่มีผู้เล่น ลอยอยู่ หรือหยุดเกม ไม่มีเสียงเดิน
            Vector3 v = player.Velocity; // ความเร็วผู้เล่น
            float speed = new Vector2(v.x, v.z).magnitude; // ความเร็วแนวราบ
            if (speed < 1f) { stepTimer = 0f; return; } // ยืนนิ่ง
            stepTimer -= Time.deltaTime; // นับถอยหลังก้าวถัดไป
            if (stepTimer > 0f) return; // ยังไม่ถึงก้าว
            stepTimer = Mathf.Clamp(2.2f / speed, 0.25f, 0.5f); // วิ่งเร็วก้าวถี่
            stepIndex = (stepIndex + 1) % steps.Length; // สลับเท้า
            if (steps[stepIndex] != null) sfx.PlayOneShot(steps[stepIndex], 0.35f); // เล่นเสียงก้าวเบาๆ
        }

        private static void AddButtonSounds() // ใส่เสียงคลิกให้ทุกปุ่มที่ยังไม่มี
        {
            foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None)) // ทุกปุ่มในฉาก
                if (!button.TryGetComponent<GameAudioButton>(out _)) button.gameObject.AddComponent<GameAudioButton>(); // ใส่เสียงคลิกถ้ายังไม่มี
        }

        private static IEnumerator SetLoop(AudioSource source, string name) // เปลี่ยนเสียงวนซ้ำของช่องหนึ่ง
        {
            if (source.clip != null && source.clip.name == name) yield break; // เพลงเดิมเล่นต่อไม่ต้องเริ่มใหม่
            source.Stop(); source.clip = null; // หยุดเพลงเก่า
            if (name == null) yield break; // ฉากนี้ไม่มีเสียงในช่องนี้
            var request = Resources.LoadAsync<AudioClip>("Audio/" + name); // โหลดแบบไม่ค้างเกม
            yield return request; // รอโหลดเสร็จ
            source.clip = request.asset as AudioClip; // ใส่เพลงใหม่
            if (source.clip != null) source.Play(); // เล่น
        }

        private void Play(AudioClip clip) { if (clip != null) sfx.PlayOneShot(clip); } // เล่นเอฟเฟกต์หนึ่งครั้ง
        private static void PlayStatic(System.Func<GameAudio, AudioClip> pick) { if (instance != null) instance.Play(pick(instance)); } // เล่นเสียงจากที่อื่นในเกม

        /// <summary>เสียงพลิกหน้า (คัตซีน)</summary>
        public static void PlayPage() => PlayStatic(a => a.page); // พลิกหน้า
        /// <summary>เสียงเก็บอากาศ / ของ</summary>
        public static void PlayCollect() => PlayStatic(a => a.collect); // เก็บของ
        /// <summary>เสียงยืนยัน</summary>
        public static void PlayConfirm() => PlayStatic(a => a.confirm); // ยืนยัน
        /// <summary>เสียงผิด / โดนตี</summary>
        public static void PlayError() => PlayStatic(a => a.error); // ผิดพลาด
        /// <summary>เสียงลูกค้าเดินเข้าร้าน</summary>
        public static void PlayCustomerArrive() => PlayStatic(a => a.arrive); // ลูกค้ามา
        /// <summary>เสียงกดไปประโยคถัดไปในกล่องข้อความ/คัตซีน</summary>
        public static void PlayDialog() => PlayStatic(a => a.dialog); // กล่องข้อความ
        /// <summary>เสียงปุ่ม Skip</summary>
        public static void PlaySkip() => PlayStatic(a => a.skip); // ข้าม
        /// <summary>เสียงฉากจบ</summary>
        public static void PlayEnding() => PlayStatic(a => a.ending); // ฉากจบ
        /// <summary>เสียงท่าโจมตีบอส: Thunder (ฟ้าผ่า), BossHail, BossWind, BossCharge</summary>
        public static void PlayBossAttack(string name) { if (instance != null) instance.Play(Clip(name)); } // ท่าบอส
        /// <summary>เสียงพูดสั้นๆ ตอนตัวละครขึ้นบทสนทนา: เสียงเดียวกันแต่ระดับเสียงต่างกันตามชื่อ</summary>
        public static void PlayVoice(string speaker) // เสียงตัวละคร
        {
            if (instance == null || instance.voice.clip == null) return; // ยังไม่มีระบบเสียง
            int hash = 0; foreach (char c in speaker) hash = hash * 31 + c; // แปลงชื่อเป็นตัวเลข (ชื่อเดิมได้เสียงเดิม)
            instance.voice.pitch = 0.75f + (Mathf.Abs(hash) % 9) * 0.08f; // ระดับเสียง 0.75-1.4 ต่อตัวละคร
            instance.voice.Play(); // เล่นครั้งเดียว
        }
        /// <summary>เสียงดึ๋งตอนเด้งเห็ด/แท่นเด้ง</summary>
        public static void PlayBounce() => PlayStatic(a => a.bounce); // เด้ง
        /// <summary>เสียงเปิดหน้า Paused</summary>
        public static void PlayPause() => PlayStatic(a => a.pause); // หยุดเกม
        /// <summary>เสียงกดถูกตอนดูดอากาศ</summary>
        public static void PlaySuckPress() => PlayStatic(a => a.suckPress); // กดดูด
        /// <summary>เสียงดูดอากาศเข้าขวดสำเร็จ</summary>
        public static void PlaySuckDone() => PlayStatic(a => a.suckDone); // ดูดสำเร็จ
        /// <summary>เสียงลมตอนเริ่มร่อน</summary>
        public static void PlayGlide() => PlayStatic(a => a.glide); // ร่อน
        internal static void PlayButton() => PlayStatic(a => a.click); // กดปุ่ม

        /// <summary>ความดังเพลง 0-1 (จากหน้าตั้งค่า)</summary>
        public static void SetMusicVolume(float value) { if (instance != null) instance.music.volume = Mathf.Clamp01(value) * MusicBase; } // ปรับเพลง
        /// <summary>ความดังเอฟเฟกต์ 0-1 (เสียงบรรยากาศปรับตามด้วย)</summary>
        public static void SetSfxVolume(float value) // ปรับเอฟเฟกต์
        {
            if (instance == null) return; // ยังไม่มีระบบเสียง
            instance.sfx.volume = Mathf.Clamp01(value); // ช่องเอฟเฟกต์
            instance.weather.volume = WeatherBase * Mathf.Clamp01(value); // ช่องบรรยากาศ
        }
    }

    /// <summary>ใส่เสียงคลิกให้ปุ่มอัตโนมัติ</summary>
    [DisallowMultipleComponent] // ปุ่มละอันเดียว
    internal sealed class GameAudioButton : MonoBehaviour // ตัวเพิ่มเสียงคลิก
    {
        private Button button; // ปุ่มบนวัตถุนี้
        private void Awake() => button = GetComponent<Button>(); // หาปุ่ม
        private void OnEnable() { if (button != null) button.onClick.AddListener(GameAudio.PlayButton); } // เปิด: ผูกเสียง
        private void OnDisable() { if (button != null) button.onClick.RemoveListener(GameAudio.PlayButton); } // ปิด: ถอดเสียง
    }
}
```

</details>


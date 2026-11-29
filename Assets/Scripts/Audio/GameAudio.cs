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
        private const float MusicBase = 0.38f, WeatherBase = 0.20f, SuctionBase = 0.28f; // เสียงลมดูดเบากว่าเอฟเฟกต์หลักเพื่อไม่ให้กลบเสียงอื่น
        private static GameAudio instance;
        private static GameAudioCatalog catalog;
        private float musicGain = 0.8f, sfxGain = 0.9f, sceneMusicGain = 1f, duckUntil, nextWarning, nextTyping;
        private AudioSource glideLoop;
        private AudioSource liftLoop; // เสียงลมเป่าตอนถูกช่องลมยกตัวขึ้น
        private float liftUntil; // ถูกยกอยู่ถึงเวลาไหน (ช่องลมแจ้งทุกเฟรม)
        private bool tickTock; // สลับเสียงติ๊ก/ต็อกของนาฬิกา
        private string fallKey = "Error"; // เสียงตกของแมพนี้
        private GlideMode glideMode;
        private BossSuction bossSuction;
        private BossFightController fight;
        private ObbyLevelManager currentLevel;
        private readonly System.Collections.Generic.Dictionary<string, float> cooldown = new System.Collections.Generic.Dictionary<string, float>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetAudio() { instance = null; catalog = null; }
 // ตัวเดียวของทั้งเกม
        private AudioSource music, sfx, weather, suck, voice; // ช่องเพลง เอฟเฟกต์ บรรยากาศ และเสียงดูด
        private AudioClip milestone, win, page, click, confirm, error, collect, arrive, dialog, skip, jump, lose, ending, bounce, hit, bossHurt, glide, pause, achievement, suckPress, suckDone, shardClip; // เสียงเอฟเฟกต์ทั้งหมด
        private float buttonScan; // เวลาถึงรอบหาปุ่มใหม่
        private readonly AudioClip[] steps = new AudioClip[4]; // เสียงเดิน 4 แบบสลับกัน
        private PlayerController player; // ผู้เล่นในฉาก (ไว้เล่นเสียงเดิน)
        private SuctionMinigame suction; // มินิเกมดูดในฉาก
        private LoadingScreen loadingScreen;
        private bool loadingWasVisible;
        private float stepTimer; // เวลาถึงก้าวถัดไป
        private Hawk[] hawks;
        private float nextBird;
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
            catalog = Resources.Load<GameAudioCatalog>("GameAudioCatalog");
            music = Source(true, MusicBase * musicGain); // ช่องเพลง วนซ้ำ (0.22)
            sfx = Source(false, 0.84f); // ช่องเอฟเฟกต์
            sfx.ignoreListenerPause = true; // เสียงปุ่มยังดังตอนหยุดเกม
            weather = Source(true, WeatherBase); // ช่องบรรยากาศ วนซ้ำ
            suck = Source(true, SuctionBase * sfxGain); suck.clip = Clip("Suction"); // ช่องเสียงลมดูดแบบวนซ้ำและคุมระดับให้สมดุล
            glideLoop = Source(true, 0f); glideLoop.clip = Clip("Glide");
            liftLoop = Source(true, 0f); liftLoop.clip = Clip("Glide"); liftLoop.pitch = 1.2f; // ลมเป่าขึ้น ใช้ลมเดียวกับร่อนแต่แหลมกว่า
            voice = Source(false, 0.27f); voice.clip = Clip("Voice"); // ช่องเสียงพูดของตัวละคร
            milestone = Clip("Checkpoint") ?? Clip("Achievement"); win = Clip("Victory"); // เสียงเช็กพอยต์สำรองด้วยเสียงรางวัลหากไฟล์หลักหาย
            page = Clip("PageTurn"); click = Clip("UiClick"); confirm = Clip("Confirm"); // เสียงพลิกหน้า กดปุ่ม ยืนยัน
            error = Clip("Error"); collect = Clip("WeatherCollect"); arrive = Clip("CustomerArrive"); // เสียงผิด เก็บของ ลูกค้ามา
            dialog = Clip("Dialog"); skip = Clip("Skip"); jump = Clip("Jump"); // เสียงกล่องข้อความ ข้าม กระโดด
            lose = Clip("GameOver"); ending = Clip("Ending"); // เสียงแพ้ และเสียงฉากจบ
            bounce = Clip("Bounce"); hit = Clip("Hit"); bossHurt = Clip("BossHurt"); glide = Clip("Glide"); // เด้ง โดนตี บอสเจ็บ ร่อน
            pause = Clip("PauseOpen"); achievement = Clip("Achievement"); suckPress = Clip("SuckPress"); suckDone = Clip("SuckDone"); shardClip = Clip("Shard"); // หยุดเกม ได้รางวัล ดูด เก็บ Shard
            WeatherForSale.Progress.ProgressService.AnyAchievementUnlocked += OnAchievement; // ปลดล็อก achievement
            for (int i = 0; i < steps.Length; i++) steps[i] = Clip("Step" + i); // เสียงเดิน
            SceneManager.sceneLoaded += OnSceneLoaded; // ฟังทุกครั้งที่เปลี่ยนฉาก
        }

        private AudioSource Source(bool loop, float volume) // สร้างช่องเสียงหนึ่งช่อง
        {
            var s = gameObject.AddComponent<AudioSource>(); // เพิ่ม AudioSource
            s.loop = loop; s.volume = volume; // ตั้งวนซ้ำและความดัง
            return s; // ส่งกลับ
        }

        private static AudioClip Clip(string name) => catalog != null ? catalog.Get(name) : null; // โหลดเสียงจาก Resources/Audio

        private void OnDestroy() // ตอนถูกลบ
        {
            if (instance != this) return; // ไม่ใช่ตัวหลักก็ข้าม
            SceneManager.sceneLoaded -= OnSceneLoaded;
            WeatherForSale.Progress.ProgressService.AnyAchievementUnlocked -= OnAchievement; // เลิกฟังเปลี่ยนฉาก
            instance = null; // ล้างตัวหลัก
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) // เปลี่ยนฉาก: เลือกเพลงและผูกเสียงกับเหตุการณ์
        {
            if (mode == LoadSceneMode.Additive) return;
            suck.Stop(); voice.Stop(); sfx.Stop(); glideLoop.Stop(); liftLoop.Stop(); liftLoop.volume = 0f; liftUntil = 0f; cooldown.Clear(); nextWarning = 0f;
            fallKey = scene.name == "Obby_Rainforest" || scene.name == "Obby_Glacier" ? "FallWater" : scene.name == "Obby_Desert" ? "FallSand" : "Error"; // ตกน้ำดังจ๋อม ทะเลทรายเหมือนจมทรายดูด
            weather.volume = 0f;
            glideMode = FindFirstObjectByType<GlideMode>();
            hawks = FindObjectsByType<Hawk>(FindObjectsSortMode.None);
            nextBird = Time.time + 4f;
            bossSuction = FindFirstObjectByType<BossSuction>();
            fight = FindFirstObjectByType<BossFightController>();
            currentLevel = FindFirstObjectByType<ObbyLevelManager>();
            var settings = Resources.FindObjectsOfTypeAll<WeatherForSale.Shop.ShopAudioSettings>();
            if (settings.Length > 0) { musicGain = settings[0].musicVolume / 100f; SetSfxVolume(settings[0].sfxVolume / 100f); settings[0].ApplyMaster(); }
            weather.volume = 0f;
            music.volume = 0f;
            string theme = "Adventure", ambience = "Wind"; // เพลงปกติ และยังไม่มีเสียงบรรยากาศ
            sceneMusicGain = 1f; // คืนระดับเพลงก่อนเลือกค่าของฉากใหม่
            switch (scene.name) // เลือกตามชื่อฉาก
            {
                case "Title": ambience = null; break; // หน้าปก: เพลงอย่างเดียว ไม่มีเสียงลมแทรก
                case "Shop": theme = "ShopTheme"; break; // ร้าน: เพลงร้าน
                case "Cutscene": theme = IsTrueIntroCutscene() ? "Tempest" : IsTrueEndingCutscene() ? "EndingTheme" : "CutsceneTheme"; ambience = null; break; // True Intro ใช้เพลงบอสโทนระทึก ส่วนฉากจบและคัตซีนอื่นใช้เพลงเดิม
                case "Boss_Tempest": theme = "Tempest"; break; // บอส: เพลงสู้บอส
                case "Obby_Glacier": theme = "GlacierTheme"; ambience = "Blizzard"; break; // ธารน้ำแข็ง: เพลงหิมะ + พายุหิมะ
                case "Obby_Rainforest": theme = "ForestTheme"; ambience = "Rain"; break; // ป่าฝน: เพลงป่า + เสียงฝน
                case "Obby_Desert": theme = "DesertTheme"; sceneMusicGain = 0.68f; ambience = "DesertWind"; break; // ทะเลทราย: เพลงใหม่เบาลง + ลม
                case "Obby_Valley": theme = "ValleyTheme"; sceneMusicGain = 0.82f; ambience = "Wind"; break; // หุบเขา: เพลงสำรวจที่เบาลง + ลม
            }
            StopAllCoroutines(); // หยุดการโหลดเพลงของฉากก่อน
            StartCoroutine(SetLoop(music, theme)); // เปลี่ยนเพลง
            StartCoroutine(SetLoop(weather, ambience)); // เปลี่ยนเสียงบรรยากาศ
            foreach (var level in FindObjectsByType<ObbyLevelManager>(FindObjectsInactive.Include, FindObjectsSortMode.None)) // ด่าน obby ในฉาก
            {
                level.CheckpointActivatedFirstTime += _ => Play(milestone, 0.92f); // เช็กพอยต์ดังชัดครั้งแรก (ผ่านซ้ำไม่ดังซ้ำ)
                level.DeathCountChanged += _ => Play(level.LastRespawnWasImpact ? Clip("ObstacleHit") : Clip(fallKey) ?? error); // ชนอุปสรรคและตกใช้เสียงต่างกัน
                level.StateChanged += state => { if (state == ObbyLevelState.GameOver) SwitchMusic("GameOverTheme"); }; // แพ้: เปลี่ยนเป็นเพลง Game Over
            }
            var boss = FindFirstObjectByType<BossFightController>(); // การสู้บอสในฉาก (ถ้ามี)
            if (boss != null) // มีบอส
            {
                boss.CrystalCollected += () => Play(collect); // เก็บคริสตัล
                boss.PlayerHit += () => Play(hit); // แซมโดนตี
                boss.Finished += result => // จบการสู้
                {
                    if (result == BossResult.Won) { StopAllCoroutines(); music.Stop(); weather.Stop(); suck.Stop(); glideLoop.Stop(); liftLoop.Stop(); Play(Clip("BossVictory") ?? win); } // ชนะ: เพลงหยุด เหลือแค่เสียงชัยชนะ
                    else SwitchMusic("GameOverTheme"); // แพ้: เพลง Game Over
                };
            }
            var tempest = FindFirstObjectByType<TempestBoss>(); // ตัวบอส (ถ้ามี)
            if (tempest != null) tempest.Hit += () => Play(bossHurt, 0.96f); // บอสโดนดูด/โดนตี
            player = FindFirstObjectByType<PlayerController>(); // ผู้เล่นในฉากนี้ (ถ้ามี)
            if (player != null) player.Jumped += () => Play(jump); // กระโดด (รวมเด้งเห็ด)
            suction = FindFirstObjectByType<SuctionMinigame>(FindObjectsInactive.Include); // มินิเกมดูดในฉากนี้ (ถ้ามี)
            loadingScreen = FindFirstObjectByType<LoadingScreen>(FindObjectsInactive.Include);
            loadingWasVisible = loadingScreen != null && loadingScreen.IsShowing;
            AudioListener.pause = loadingWasVisible; // เคลียร์สถานะพักเสียงที่ค้างจากฉากก่อน โดยยังเงียบถ้าหน้าโหลดแสดงอยู่
            AddButtonSounds(); // ใส่เสียงคลิกให้ทุกปุ่ม
            foreach (ShardPickup shard in FindObjectsByType<ShardPickup>(FindObjectsInactive.Include, FindObjectsSortMode.None)) // Shard ในฉาก
                shard.Collected += _ => Play(shardClip); // เก็บ Shard: เสียงโบนัส
        }

        private void Update() // ทุกเฟรม: เสียงเดินและเสียงดูด
        {
            float dt = Time.unscaledDeltaTime;
            bool loading = loadingScreen != null && loadingScreen.IsShowing;
            if (loading != loadingWasVisible)
            {
                AudioListener.pause = loading;
                if (loading) sfx.Stop(); // เอฟเฟกต์ที่ข้ามการพักเสียงต้องหยุดทันทีตอนหน้าโหลดขึ้น
                loadingWasVisible = loading;
            }
            if (loading) return; // หน้าโหลดไม่มีเสียงแทรก รวมถึงเสียงเดิน เสียงนก และเสียงนับถอยหลัง
            weather.volume = Mathf.MoveTowards(weather.volume, WeatherBase * sfxGain, dt * WeatherBase / 1.5f);
            if (Time.time >= nextBird && player != null && hawks != null)
            {
                nextBird = Time.time + 7f;
                foreach (var hawk in hawks)
                    if (hawk != null && hawk.isActiveAndEnabled && Vector3.Distance(hawk.transform.position, player.transform.position) < 20f)
                    { sfx.PlayOneShot(Clip("Bird"), 0.55f); break; } // เหยี่ยวร้องเมื่ออยู่ใกล้
            }
            music.volume = Mathf.MoveTowards(music.volume, MusicBase * musicGain * sceneMusicGain * (Time.unscaledTime < duckUntil ? 0.52f : 1f), dt * 0.7f);
            bool flying = glideMode != null && glideMode.IsGliding;
            glideLoop.volume = Mathf.MoveTowards(glideLoop.volume, flying ? Mathf.Clamp(glideMode.Velocity.magnitude / 22f, 0.28f, 0.58f) * sfxGain : 0f, Time.deltaTime * 1.5f); // ลมร่อนดังชัดขึ้นตามความเร็ว
            bool lifting = Time.time < liftUntil && Time.timeScale > 0f; // ช่องลมกำลังยกตัว
            liftLoop.volume = Mathf.MoveTowards(liftLoop.volume, lifting ? 0.48f * sfxGain : 0f, Time.unscaledDeltaTime * 2f); // ลมเป่าขึ้นค่อยๆ ดัง/เบา
            if (lifting && !liftLoop.isPlaying && !AudioListener.pause && liftLoop.clip != null) liftLoop.Play();
            if (!lifting && liftLoop.volume == 0f && liftLoop.isPlaying) liftLoop.Stop();
            if (sfxGain == 0f) glideLoop.volume = 0f;
            if (flying && !glideLoop.isPlaying && !AudioListener.pause && glideLoop.clip != null) glideLoop.Play();
            if (!flying && glideLoop.volume == 0f) glideLoop.Stop();
            float remaining = fight != null && !fight.Result.HasValue ? fight.TimeRemaining : currentLevel != null && currentLevel.State == ObbyLevelState.Playing ? currentLevel.RemainingSeconds : float.PositiveInfinity;
            if (remaining > 0f && remaining <= 10f && Time.time >= nextWarning && !AudioListener.pause) // เวลาใกล้หมด: นาฬิกาเดินติ๊กต็อก
            {
                nextWarning = Time.time + (remaining <= 5f ? 0.5f : 1f); // 5 วินาทีสุดท้ายเดินถี่ขึ้น
                tickTock = !tickTock; // สลับติ๊ก/ต็อก
                AudioClip tick = Clip("ClockTick") ?? Clip("Warning");
                if (tick != null) sfx.PlayOneShot(tick, (tickTock ? 0.72f : 0.58f) * (remaining <= 5f ? 1f : 0.8f));
            }
            buttonScan -= Time.unscaledDeltaTime; // นับถอยหลังรอบหาปุ่ม
            if (buttonScan <= 0f) { buttonScan = 1f; AddButtonSounds(); } // ทุก 1 วินาที ใส่เสียงให้ปุ่มที่เพิ่งสร้าง
            bool sucking = (suction != null && suction.Phase == SuctionPhase.Collecting) || (bossSuction != null && bossSuction.IsActive); // กำลังดูดอยู่ไหม
            suck.volume = Mathf.MoveTowards(suck.volume, sucking ? SuctionBase * sfxGain : 0f, Time.unscaledDeltaTime * 1.4f); // ค่อยๆ ดังและจาง ไม่ตัดเสียงลมทันที
            if (sucking && !suck.isPlaying && !AudioListener.pause) suck.Play(); // เริ่มดูด: เปิดเสียงลมดูด
            else if (!sucking && suck.volume <= 0.005f && suck.isPlaying) suck.Stop(); // หยุดหลังเสียงลมจางหมด
            suck.pitch = 1f; // เสียงดูดคงที่ตลอด ไม่ไล่ระดับตามจังหวะการกดหรือหลอด

            if (player == null || !player.IsGrounded || Time.timeScale == 0f) return; // ไม่มีผู้เล่น ลอยอยู่ หรือหยุดเกม ไม่มีเสียงเดิน
            Vector3 v = player.Velocity; // ความเร็วผู้เล่น
            float speed = new Vector2(v.x, v.z).magnitude; // ความเร็วแนวราบ
            if (speed < 1f) { stepTimer = 0f; return; } // ยืนนิ่ง
            stepTimer -= Time.deltaTime; // นับถอยหลังก้าวถัดไป
            if (stepTimer > 0f) return; // ยังไม่ถึงก้าว
            stepTimer = Mathf.Clamp(2.2f / speed, 0.25f, 0.5f); // วิ่งเร็วก้าวถี่
            stepIndex = (stepIndex + 1) % steps.Length; // สลับเท้า
            if (steps[stepIndex] != null) sfx.PlayOneShot(steps[stepIndex], 0.28f); // เล่นเสียงก้าวเบาๆ
        }

        private static void AddButtonSounds() // ใส่เสียงคลิกให้ทุกปุ่มที่ยังไม่มี
        {
            if (SceneManager.GetActiveScene().name == "Cutscene") return; // คัตซีนไม่มีเสียงกด
            foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None)) // ทุกปุ่มในฉาก
            {
                bool suctionButton = false;
                foreach (var minigame in FindObjectsByType<SuctionMinigame>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                    if (minigame.OwnsTapButton(button)) { suctionButton = true; break; }
                if (!suctionButton)
                    foreach (var boss in FindObjectsByType<BossSuction>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                        if (boss.OwnsTapButton(button)) { suctionButton = true; break; }
                if (suctionButton)
                {
                    var clickSound = button.GetComponent<GameAudioButton>();
                    if (clickSound != null) Destroy(clickSound);
                    continue;
                }
                if (!button.TryGetComponent<GameAudioButton>(out _)) button.gameObject.AddComponent<GameAudioButton>(); // ใส่เสียงคลิกให้ปุ่มทั่วไป
            }
        }

        private static IEnumerator SetLoop(AudioSource source, string name) // เปลี่ยนเสียงวนซ้ำของช่องหนึ่ง
        {
            if (name == null) { source.Stop(); source.clip = null; yield break; } // ฉากนี้ไม่มีเสียงในช่องนี้
            var clip = Clip(name);
            if (clip == null) { source.Stop(); source.clip = null; yield break; }
            if (source.clip == clip)
            {
                if (!source.isPlaying) source.Play(); // คลิปเดิมแต่หยุดอยู่ให้เริ่มใหม่
                yield break;
            }
            source.Stop(); source.clip = null; // หยุดเพลงเก่า
            clip.LoadAudioData(); // โหลดแบบไม่ค้างเกม
            float waited = 0f;
            while (clip.loadState == AudioDataLoadState.Loading && waited < 5f) // รอไฟล์โหลดจริง ไม่เดาเพียงหนึ่งเฟรม
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }
            if (clip.loadState == AudioDataLoadState.Failed)
            {
                Debug.LogWarning("[GameAudio] Could not load audio clip '" + name + "'.");
                yield break;
            }
            source.clip = clip; // ใส่เพลงใหม่
            if (source.clip != null) source.Play(); // เล่น
        }

        private void Play(AudioClip clip, float gain = 0.82f)
        {
            if (clip == null || (loadingScreen != null && loadingScreen.IsShowing)) return;
            float now = Time.unscaledTime;
            if (cooldown.TryGetValue(clip.name, out float until) && now < until) return;
            cooldown[clip.name] = now + 0.09f;
            sfx.PlayOneShot(clip, gain);
            duckUntil = now + Mathf.Min(clip.length, 1.2f);
        }
        private void OnAchievement(WeatherForSale.Shop.AchievementId id) => Play(achievement);
        private void SwitchMusic(string name) // เปลี่ยนเพลงกลางฉาก และหยุดเสียงบรรยากาศ
        {
            StopAllCoroutines();
            weather.Stop();
            StartCoroutine(SetLoop(music, name));
        }
        private static bool IsTrueEndingCutscene() // คัตซีนที่กำลังจะเล่นคือฉากจบหลังชนะบอสไหม
        {
            foreach (var state in Resources.FindObjectsOfTypeAll<WeatherForSale.Story.GameModeState>())
                if (state.PendingCutscene == WeatherForSale.Story.CutsceneId.TrueEnding) return true;
            return false;
        }
        private static bool IsTrueIntroCutscene() // คัตซีนเปิดทางไปสู้บอสใช้เพลงบอสเพื่อคุมโทนให้ระทึก
        {
            foreach (var state in Resources.FindObjectsOfTypeAll<WeatherForSale.Story.GameModeState>())
                if (state.PendingCutscene == WeatherForSale.Story.CutsceneId.TrueIntro) return true;
            return false;
        }
        /// <summary>เล่นเสียงตามชื่อใน catalog หนึ่งครั้ง</summary>
        public static void PlayKey(string key) => PlayStatic(a => Clip(key));
        /// <summary>เล่นเสียงของสิ่งในฉาก ดังเมื่อผู้เล่นอยู่ใกล้ และเบาลงตามระยะ (ไกลเกิน range ไม่ดัง)</summary>
        public static void PlayNear(string key, Vector3 position, float range)
        {
            if (instance == null || instance.player == null || AudioListener.pause || (instance.loadingScreen != null && instance.loadingScreen.IsShowing)) return;
            float distance = Vector3.Distance(instance.player.transform.position, position);
            if (distance > range) return;
            AudioClip clip = Clip(key);
            if (clip == null) return;
            float now = Time.unscaledTime;
            if (instance.cooldown.TryGetValue(key, out float until) && now < until) return; // หลายชิ้นพร้อมกันไม่ดังซ้อน
            instance.cooldown[key] = now + (key == "ObstacleHit" ? 0.6f : 0.25f); // เดินชนค้างไม่ให้เสียงกระแทกถี่เกินไป
            instance.sfx.PlayOneShot(clip, Mathf.Lerp(0.82f, 0.12f, distance / range));
        }
        /// <summary>ช่องลมเรียกทุกเฟรมที่กำลังยกผู้เล่น เพื่อเปิดเสียงลมเป่าขึ้น</summary>
        public static void NotifyLift() { if (instance != null) instance.liftUntil = Time.time + 0.15f; }
        /// <summary>เสียงเปิด/ปิดสมุด</summary>
        public static void PlayBook(bool open) => PlayStatic(a => Clip(open ? "BookOpen" : "BookClose"));
        /// <summary>เสียงลูกค้าเดินเข้า (กระดิ่ง + ฝีเท้า) หรือเดินออก</summary>
        public static void PlayCustomer(bool entering) => PlayStatic(a => entering ? a.arrive : Clip("CustomerLeave"));
        public static void PlaySale() => PlayStatic(a => Clip("Sale"));
        public static void PlayUpgrade() => PlayStatic(a => Clip("Upgrade"));
        public static void PlayVictory() => PlayStatic(a => a.win);
        public static void PlayMap(bool open) => PlayStatic(a => Clip(open ? "MapOpen" : "MapClose"));
        public static void PlayTyping()
        {
            if (instance == null || AudioListener.pause || (instance.loadingScreen != null && instance.loadingScreen.IsShowing) || Time.unscaledTime < instance.nextTyping) return;
            instance.nextTyping = Time.unscaledTime + 0.07f;
            AudioClip typing = Clip("Typing") ?? instance.dialog; // เสียงพิมพ์ทีละตัวแบบนุ่ม
            if (typing != null) instance.sfx.PlayOneShot(typing, 0.3f);
        } // เล่นเอฟเฟกต์หนึ่งครั้ง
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
        public static void PlayBossAttack(string name) { if (instance != null) instance.Play(Clip(name), name == "BossDashImpact" ? 0.98f : 0.84f); } // ท่าบอส
        /// <summary>เสียงพูดสั้นๆ ตอนตัวละครขึ้นบทสนทนา: เสียงเดียวกันแต่ระดับเสียงต่างกันตามชื่อ</summary>
        public static void PlayVoice(string speaker) // เสียงตัวละคร
        {
            if (instance == null || instance.voice.clip == null || AudioListener.pause || (instance.loadingScreen != null && instance.loadingScreen.IsShowing)) return; // ยังไม่มีระบบเสียง หรือกำลังโหลด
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
        public static void PlaySuckDone() { if (instance != null) instance.Play(instance.suckDone, 0.88f); } // เสียงจุกขวดหลังดูดครบ
        /// <summary>เสียงลมตอนเริ่มร่อน</summary>
        public static void PlayGlide() => PlayStatic(a => Clip("GlideStart")); // เสียงลมตอนกางร่อน แยกจากเสียงข้าม
        public static void PlayObstacleHit(Vector3 position) => PlayNear("ObstacleHit", position, 2.5f); // ชนสิ่งกีดขวางคนละเสียงกับตก
        public static void SwitchCutsceneMusic(string key) { if (instance != null) instance.SwitchMusic(key); } // เปลี่ยนเพลงระหว่างคัตซีนเมื่อโทนเรื่องเปลี่ยน
        internal static void PlayButton() => PlayStatic(a => a.click); // กดปุ่ม

        /// <summary>ความดังเพลง 0-1 (จากหน้าตั้งค่า)</summary>
        public static void SetMusicVolume(float value) { if (instance != null) instance.musicGain = Mathf.Clamp01(value); } // ปรับเพลง
        /// <summary>ความดังเอฟเฟกต์ 0-1 (เสียงบรรยากาศปรับตามด้วย)</summary>
        public static void SetSfxVolume(float value) // ปรับเอฟเฟกต์
        {
            if (instance == null) return; // ยังไม่มีระบบเสียง
            instance.sfxGain = Mathf.Clamp01(value);
            instance.suck.volume = SuctionBase * instance.sfxGain;
            instance.voice.volume = 0.27f * instance.sfxGain;
            instance.glideLoop.volume = 0f;
            instance.sfx.volume = 0.84f * instance.sfxGain; // ช่องเอฟเฟกต์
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

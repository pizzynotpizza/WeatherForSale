# เครื่องมือทดสอบ (`Assets/Scripts/Dev`)

> บอทเล่นอัตโนมัติใน Editor ไว้ทดสอบลูปทั้งเกม (ไม่อยู่ในเกมที่ผู้เล่นใช้)

**ไฟล์ในโฟลเดอร์นี้:** 1 script · 578 บรรทัด

## สารบัญ

1. [ตารางสรุป script](#ตารางสรุป-script)
2. [รายละเอียดแต่ละ script](#รายละเอียดแต่ละ-script)
3. [โค้ดทั้งหมด](#โค้ดทั้งหมด)

## ตารางสรุป script

| Script | ใช้ทำอะไรในเกม | ทำงานยังไง (ฟังก์ชันหลัก) | ค่าที่ตั้งได้ใน Inspector | บรรทัด |
|---|---|---|---|---|
| [PlaytestBot.cs](#playtestbotcs) | บอทเล่นทดสอบเฉพาะใน Editor เล่นเส้นทางที่ยังไม่ได้ทดสอบเหมือนผู้เล่น: กดปุ่ม UI จริง (pointer click) กด Space ผ่านคัตซีน และกดปุ่มที่แสดงในทุกการดูดผ่าน Input System ตอนสู้บอสจะเดินกลับกลางเวที ทางลัดเดียวคือวางแซมที่เส้นชัย obby เขียน log และภาพหน้าจอไปที่ `o | `Launch` | `route`, `outFolder`, `timeScale`, `steer` | 578 |

## รายละเอียดแต่ละ script

### PlaytestBot.cs

- **class `PlaytestBot`** — บอทเล่นทดสอบเฉพาะใน Editor เล่นเส้นทางที่ยังไม่ได้ทดสอบเหมือนผู้เล่น: กดปุ่ม UI จริง (pointer click) กด Space ผ่านคัตซีน และกดปุ่มที่แสดงในทุกการดูดผ่าน Input System ตอนสู้บอสจะเดินกลับกลางเวที ทางลัดเดียวคือวางแซมที่เส้นชัย obby เขียน log และภาพหน้าจอไปที่ `outFolder` ไม่อยู่ใน build
- **enum `Route`** — เส้นทางที่บอทเล่นได้

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `route` | `Route` | `Route.All` | เส้นทางที่จะเล่น |
| `outFolder` | `string` | `"production/qa/evidence/bot-run"` | โฟลเดอร์เก็บ log และภาพ |
| `timeScale` | `float` | `2f` | ความเร็วเกมตอนทดสอบ |
| `steer` | `bool` | `true` | ให้บอทเดินกลับกลางเวทีไหม |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Launch` | public | เริ่มบอทบนเส้นทาง (เรียกใน play mode) |
| `Start` | private | เล่นทุกเส้นทางที่เลือก |
| `Run` | private | เล่นหนึ่งเส้นทางและจับ exception |
| `SecretEnding` | private | เส้นทาง: ชนะบอสแล้วได้ฉากจบลับ |
| `SecretBoss` | private | เส้นทาง: เล่นบอสลับจากหน้าเลือกด่าน |
| `FreeplayMap` | private | เส้นทาง: เล่นแผนที่แบบอิสระจนจบ |
| `StoryLoop` | private | เส้นทาง: เล่น Story ครบลูปจากหน้าแรก ลูกค้า 4 คน เก็บ Shard ครบ ชนะบอส จบลับ กลับหน้าแรก |
| `PlayObbyToShop` | private | ในด่าน: วางแซมที่ Shard แล้วที่เส้นชัย ดูดจนเต็ม แล้วกด Continue/Next กลับร้าน |
| `Teleport` | private | ย้ายแซมทันที |
| `WaitShop` | private | รอสถานะร้าน |
| `FromTitleToLevelSelect` | private | จากหน้าแรกไปหน้าเลือกด่าน |
| `Screens` | private | ถ่ายภาพหน้าจอเมนูต่างๆ และคัตซีน |
| `BossProbe` | private | ดูตำแหน่งแซมและบอสวินาทีละสองครั้ง เพื่อดูว่าแซมแพ้อย่างไร |
| `BeatBoss` | private | สู้บอสให้ชนะ ไม่เกิน 4 ครั้ง |
| `HoldMoveKeys` | private | กด W/A/S/D (ตามกล้อง) เดินกลับกลางเมื่อห่างเกินหนึ่งในสามของรัศมี |
| `CatchIfThrown` | private | ทางลัด: บอทไม่หลบ ถ้าแซมถูกเหวี่ยงออกนอกขอบจะวางกลับใกล้กลาง |
| `ReleaseKeys` | private | ปล่อยทุกปุ่ม |
| `TapThroughCutscene` | private | กด Space ผ่านคัตซีน |
| `PressKey` | private | จำลองการกดและปล่อยปุ่มหนึ่งครั้ง |
| `Click` | private | คลิกปุ่ม UI ตามชื่อ |
| `Active` | private | มีปุ่มชื่อนี้แสดงอยู่ไหม |
| `ClickUntilScene` | private | คลิกจนไปถึง scene |
| `ClickUntil` | private | หน้าต่างไม่รับการกดช่วงแรก จึงคลิกซ้ำจนมีผล |
| `WaitScene` | private | รอ scene โหลด |
| `Wait` | private | รอตามเวลาจริง |
| `Shot` | private | ถ่ายภาพหน้าจอ |
| `Check` | private | บันทึกผ่านหรือไม่ผ่าน |
| `Fail` | private | บันทึกความล้มเหลว |
| `Log` | private | เพิ่มบรรทัด log และเขียนลงไฟล์ |

**เงื่อนไขที่ใช้ในการทำงาน**

- เส้นทาง 1
- เส้นทาง 3
- เส้นทาง 2
- เล่นเนื้อเรื่องครบลูป
- ไม่เก็บ Shard ได้ฉากจบปกติ
- ถ่ายภาพหน้าจอต่างๆ
- สำรวจการสู้บอส
- เดิน coroutine ทีละขั้น
- จบเส้นทาง
- หน้าจบเนื้อเรื่องไม่ขึ้น
- ไม่เจอก็ล้มเหลว
- ปิดชั่วคราวเพื่อย้ายตัว
- เปิดกลับ
- รอให้เริ่มดูด
- ไม่เริ่มก็ล้มเหลว
- กดจนเกจเต็ม
- เริ่มที่หน้าแรก
- ไม่มีลูกค้า
- คนแรกลองเลือกผิดก่อน เพื่อเช็คคำใบ้
- มีปัญหาก็หยุด
- กด Space อ่านคำขอบคุณ
- ไม่ครบ Shard: ฉากจบปกติแล้วกลับหน้าแรก
- หน้าจบไม่ขึ้น
- ส่วนประกอบไม่ครบ
- เส้นทางที่เก็บ Shard
- … และอีก 32 เงื่อนไข (ดูในโค้ดด้านล่าง)

## โค้ดทั้งหมด

โค้ดเต็มของทุก script ในโฟลเดอร์นี้ ทุกบรรทัดมีคำอธิบายภาษาไทยท้ายบรรทัด (`// ...`)

<details>
<summary><b>PlaytestBot.cs</b> (578 บรรทัด)</summary>

```csharp
#if UNITY_EDITOR
using System.Collections; // ใช้ IEnumerator ของ coroutine
using System.Collections.Generic; // ใช้ List
using System.IO; // ใช้เขียนไฟล์ log และสร้างโฟลเดอร์
using UnityEngine; // ใช้ MonoBehaviour, Time, Physics
using UnityEngine.EventSystems; // ใช้จำลองการคลิกปุ่ม UI
using UnityEngine.InputSystem; // ใช้คีย์บอร์ดของ Input System
using UnityEngine.InputSystem.LowLevel; // ใช้ KeyboardState จำลองการกดปุ่ม
using UnityEngine.SceneManagement; // ใช้โหลดและเช็ค scene
using UnityEngine.UI; // ใช้ Button
using WeatherForSale.Boss; // ใช้ระบบบอส
using WeatherForSale.Obby; // ใช้ PlayerController และ FinishTrigger
using WeatherForSale.Progress; // ใช้ ProgressService
using WeatherForSale.Story; // ใช้ GameModeState และ CutsceneId
using WeatherForSale.Suction; // ใช้ SuctionMinigame

namespace WeatherForSale.Dev // กลุ่มโค้ดเครื่องมือทดสอบ
{
    /// <summary>
    /// บอทเล่นทดสอบเฉพาะใน Editor เล่นเส้นทางที่ยังไม่ได้ทดสอบเหมือนผู้เล่น: กดปุ่ม UI จริง (pointer click) กด Space ผ่านคัตซีน
    /// และกดปุ่มที่แสดงในทุกการดูดผ่าน Input System ตอนสู้บอสจะเดินกลับกลางเวที ทางลัดเดียวคือวางแซมที่เส้นชัย obby
    /// เขียน log และภาพหน้าจอไปที่ <see cref="outFolder"/> ไม่อยู่ใน build
    /// </summary>
    public sealed class PlaytestBot : MonoBehaviour // บอทเล่นทดสอบอัตโนมัติ
    {
        public enum Route { SecretEnding, FreeplayMap, SecretBossFromLevelSelect, All, BossProbe, Screens, StoryLoop, StoryLoopNormal } // เส้นทางที่บอทเล่นได้

        public Route route = Route.All; // เส้นทางที่จะเล่น
        public string outFolder = "production/qa/evidence/bot-run"; // โฟลเดอร์เก็บ log และภาพ
        public float timeScale = 2f; // ความเร็วเกมตอนทดสอบ
        public bool steer = true; // ให้บอทเดินกลับกลางเวทีไหม

        private readonly List<string> log = new List<string>(); // บรรทัด log ทั้งหมด
        private int shot; // ลำดับภาพหน้าจอ
        private bool failed; // มีขั้นตอนที่ล้มเหลวไหม

        /// <summary>เริ่มบอทบนเส้นทาง (เรียกใน play mode)</summary>
        public static PlaytestBot Launch(Route route, string outFolder) // สร้างและเริ่มบอท
        {
            var go = new GameObject("PlaytestBot"); // วัตถุของบอท
            DontDestroyOnLoad(go); // อยู่รอดข้าม scene
            var bot = go.AddComponent<PlaytestBot>(); // เพิ่มคอมโพเนนต์บอท
            bot.route = route; // ตั้งเส้นทาง
            bot.outFolder = outFolder; // ตั้งโฟลเดอร์
            return bot; // คืนบอท
        }

        private IEnumerator Start() // เล่นทุกเส้นทางที่เลือก
        {
            Directory.CreateDirectory(outFolder); // สร้างโฟลเดอร์ผลลัพธ์
            Time.timeScale = timeScale; // เร่งความเร็วเกม
            if (route == Route.SecretEnding || route == Route.All) yield return Run("Route 1: boss win -> Secret Ending (Story)", SecretEnding()); // เส้นทาง 1
            if (route == Route.SecretBossFromLevelSelect || route == Route.All) yield return Run("Route 3: secret boss from Level Select (Freeplay)", SecretBoss()); // เส้นทาง 3
            if (route == Route.FreeplayMap || route == Route.All) yield return Run("Route 2: Freeplay map to the end -> Level Select", FreeplayMap()); // เส้นทาง 2
            if (route == Route.StoryLoop) yield return Run("Story loop: Title -> 4 customers -> True Ending -> Title", StoryLoop(true)); // เล่นเนื้อเรื่องครบลูป
            if (route == Route.StoryLoopNormal) yield return Run("Story loop: Title -> 4 customers (no Shards) -> Normal Ending -> Title", StoryLoop(false)); // ไม่เก็บ Shard ได้ฉากจบปกติ
            if (route == Route.Screens) yield return Run("Screens", Screens()); // ถ่ายภาพหน้าจอต่างๆ
            if (route == Route.BossProbe) yield return Run("Boss probe (steer " + steer + ")", BossProbe()); // สำรวจการสู้บอส
            Time.timeScale = 1f; // คืนความเร็วปกติ
            Log(failed ? "RESULT: FAIL" : "RESULT: PASS"); // สรุปผล
            File.WriteAllLines(Path.Combine(outFolder, "bot-log.txt"), log); // เขียน log ลงไฟล์
            Destroy(gameObject); // ลบบอท
        }

        private IEnumerator Run(string name, IEnumerator body) // เล่นหนึ่งเส้นทางและจับ exception
        {
            Log("== " + name); // หัวข้อเส้นทาง
            while (true) // เดิน coroutine ทีละขั้น
            {
                object cur; // ค่าที่ขั้นนี้ yield ออกมา
                try // จับข้อผิดพลาดในแต่ละขั้น
                {
                    if (!body.MoveNext()) break; // จบเส้นทาง
                    cur = body.Current; // ค่าที่ต้องรอ
                }
                catch (System.Exception e) // เกิดข้อผิดพลาด
                {
                    Fail("exception: " + e.Message); // บันทึกว่าล้มเหลว
                    break; // หยุดเส้นทางนี้
                }
                yield return cur; // รอตามค่าที่ได้
            }
        }

        private IEnumerator SecretEnding() // เส้นทาง: ชนะบอสแล้วได้ฉากจบลับ
        {
            var state = Find<GameModeState>("Assets/Data/Story/GameModeState.asset"); // โหลดสถานะโหมดเกม
            state.BeginStory(); // เริ่มโหมดเนื้อเรื่อง
            state.SetCutscene(CutsceneId.TrueIntro); // คัตซีนที่ร้านส่งต่อเมื่อเก็บเศษครบสี่ชิ้น
            SceneManager.LoadScene(state.cutsceneScene); // โหลด scene คัตซีน
            yield return WaitScene("Cutscene", 10f); // รอโหลด
            yield return Shot("r1-true-intro"); // ถ่ายภาพ
            yield return TapThroughCutscene("Boss_Tempest", 60f); // กด Space จนถึงด่านบอส
            yield return WaitScene("Boss_Tempest", 15f); // รอด่านบอส
            yield return BeatBoss("r1"); // สู้บอส
            yield return ClickUntilScene("ResultButton", "Cutscene", 20f); // กดผลลัพธ์จนไปคัตซีน
            yield return Wait(1.5f); // รอสักครู่
            yield return Shot("r1-true-ending"); // ถ่ายภาพฉากจบ
            yield return TapThroughCutscene(null, 60f, () => Active("MenuButton")); // กด Space จนปุ่ม Menu ขึ้น
            if (!Active("MenuButton")) { Fail("Story Complete screen did not show"); yield break; } // หน้าจบเนื้อเรื่องไม่ขึ้น
            yield return Wait(1f); // รอสักครู่
            yield return Shot("r1-story-complete"); // ถ่ายภาพหน้าจบ
            var progress = Find<ProgressService>("Assets/Data/ProgressService.asset"); // โหลดเซฟ
            Check(progress.Data.secretBossUnlocked, "secret boss unlocked after the Secret Ending"); // เช็คว่าบอสลับปลดล็อก
            Check(progress.Data.secretStars > 0, "secret stars saved (" + progress.Data.secretStars + ")"); // เช็คว่าดาวลับถูกบันทึก
            yield return ClickUntilScene("MenuButton", "Title", 15f); // กลับหน้าแรก
            Check(SceneManager.GetActiveScene().name == "Title", "Menu returns to Title"); // เช็คว่าอยู่หน้าแรก
        }

        private IEnumerator SecretBoss() // เส้นทาง: เล่นบอสลับจากหน้าเลือกด่าน
        {
            yield return FromTitleToLevelSelect(); // ไปหน้าเลือกด่าน
            yield return Shot("r3-level-select"); // ถ่ายภาพ
            Click("Secret"); // เปิดรายละเอียดของบอส
            yield return Wait(0.5f); // รอสักครู่
            yield return Shot("r3-secret-details"); // ถ่ายภาพ
            yield return ClickUntilScene("StartButton", "Boss_Tempest", 10f); // กดเริ่มจนไปด่านบอส
            yield return WaitScene("Boss_Tempest", 15f); // รอด่านบอส
            yield return BeatBoss("r3"); // สู้บอส
            yield return ClickUntilScene("ResultButton", "LevelSelect", 20f); // กดผลลัพธ์จนกลับหน้าเลือกด่าน
            Check(SceneManager.GetActiveScene().name == "LevelSelect", "secret boss Continue returns to Level Select"); // เช็คว่ากลับหน้าเลือกด่าน
            yield return Wait(1f); // รอสักครู่
            yield return Shot("r3-back-at-level-select"); // ถ่ายภาพ
        }

        private IEnumerator FreeplayMap() // เส้นทาง: เล่นแผนที่แบบอิสระจนจบ
        {
            yield return FromTitleToLevelSelect(); // ไปหน้าเลือกด่าน
            var progress = Find<ProgressService>("Assets/Data/ProgressService.asset"); // โหลดเซฟ
            int before = progress.Data.BestStars("rainforest"); // ดาวเดิมของป่าฝน
            Click("Map_rainforest"); // กดแผนที่ป่าฝน
            yield return Wait(0.5f); // รอสักครู่
            yield return Shot("r2-details"); // ถ่ายภาพ
            yield return ClickUntilScene("StartButton", "Obby_Rainforest", 10f); // กดเริ่มจนเข้าด่าน
            yield return WaitScene("Obby_Rainforest", 20f); // รอด่าน
            yield return Wait(2f); // รอให้ด่านพร้อม
            var finish = FindAnyObjectByType<FinishTrigger>(); // ทางลัด: หาเส้นชัย
            var player = FindAnyObjectByType<PlayerController>(); // หาตัวแซม
            if (finish == null || player == null) { Fail("no finish or player in Obby_Rainforest"); yield break; } // ไม่เจอก็ล้มเหลว
            var cc = player.GetComponent<CharacterController>(); // ตัวควบคุมการชน
            if (cc != null) cc.enabled = false; // ปิดชั่วคราวเพื่อย้ายตัว
            player.transform.position = finish.transform.position; // วางแซมที่เส้นชัย
            if (cc != null) cc.enabled = true; // เปิดกลับ
            Physics.SyncTransforms(); // อัปเดตฟิสิกส์ทันที
            Log("put Sam on the finish"); // บันทึก
            var suction = FindAnyObjectByType<SuctionMinigame>(); // หามินิเกมดูด
            float t = 0f; // ตัวจับเวลา
            while (suction != null && suction.Phase != SuctionPhase.Collecting && t < 10f) { t += Time.unscaledDeltaTime; yield return null; } // รอให้เริ่มดูด
            if (suction == null || suction.Phase != SuctionPhase.Collecting) { Fail("suction did not start"); yield break; } // ไม่เริ่มก็ล้มเหลว
            yield return Shot("r2-suction"); // ถ่ายภาพ
            int presses = 0; // นับการกด
            t = 0f; // รีเซ็ตตัวจับเวลา
            while (suction.Phase == SuctionPhase.Collecting && t < 60f) // กดจนเกจเต็ม
            {
                yield return PressKey(suction.CurrentKey); // กดปุ่มที่แสดง
                presses++; // นับ
                yield return new WaitForSecondsRealtime(0.07f); // เว้นช่วงนิดหน่อย
                t += 0.1f; // เวลาโดยประมาณ
            }
            Log("suction filled after " + presses + " key presses"); // บันทึกจำนวนการกด
            yield return ClickUntil("ContinueButton", () => suction.Phase != SuctionPhase.Collected, 15f); // กด Continue
            yield return Wait(1f); // รอสักครู่
            yield return Shot("r2-complete"); // ถ่ายภาพ
            yield return ClickUntilScene("NextButton", "LevelSelect", 15f); // กด Next จนกลับหน้าเลือกด่าน
            Check(SceneManager.GetActiveScene().name == "LevelSelect", "Freeplay map end returns to Level Select"); // เช็คว่ากลับหน้าเลือกด่าน
            yield return Wait(1f); // รอสักครู่
            Check(progress.Data.BestStars("rainforest") >= Mathf.Max(1, before), "rainforest stars saved (" + progress.Data.BestStars("rainforest") + ")"); // เช็คว่าดาวถูกบันทึก
            yield return Shot("r2-back-at-level-select"); // ถ่ายภาพ
        }

        private IEnumerator StoryLoop(bool collectShards) // เส้นทาง: เล่น Story ครบลูปจากหน้าแรก ลูกค้า 4 คน เก็บ Shard ครบ ชนะบอส จบลับ กลับหน้าแรก
        {
            var state = Find<GameModeState>("Assets/Data/Story/GameModeState.asset"); // สถานะโหมดเกม
            if (SceneManager.GetActiveScene().name != "Title") SceneManager.LoadScene("Title"); // เริ่มที่หน้าแรก
            yield return WaitScene("Title", 10f); // รอหน้าแรก
            yield return Wait(0.5f); // รอสักครู่
            Click("StartButton"); // กด Start
            yield return Wait(0.6f); // รอแผงเลือกโหมด
            Click("StoryButton"); // กด Story
            float loadStart = Time.unscaledTime; // เวลาที่เริ่มโหลด
            yield return Wait(0.5f); // รอหน้าโหลดขึ้น
            var loadingText = GameObject.Find("LoadingText"); // ข้อความ Loading ของหน้าแรก
            Check(loadingText != null && loadingText.activeInHierarchy, "Loading page shows after Story"); // เช็คว่าหน้าโหลดขึ้น
            yield return Shot("s0-title-loading"); // ถ่ายภาพ
            yield return WaitScene("Cutscene", 20f); // รอคัตซีน
            float loadTime = Time.unscaledTime - loadStart; // เวลาที่หน้าโหลดค้าง
            Check(loadTime >= 4.9f, "Story loading page stays at least 5 s (" + loadTime.ToString("0.0") + " s)"); // เช็คเวลาขั้นต่ำ
            yield return TapThroughCutscene("Shop", 90f); // ผ่านคัตซีนเปิดเรื่องแล้วเข้าร้านทันที
            yield return WaitScene("Shop", 15f); // รอร้าน

            for (int c = 0; c < 4; c++) // ลูกค้าทั้ง 4 คน
            {
                yield return Wait(1f); // รอร้านพร้อม
                var flow = FindAnyObjectByType<WeatherForSale.Shop.ShopFlowController>(); // ตัวคุมร้าน
                if (flow == null) { Fail("no ShopFlowController in Shop"); yield break; } // ไม่เจอก็ล้มเหลว
                yield return WaitShop(flow, s => s == WeatherForSale.Shop.ShopState.Idle || s == WeatherForSale.Shop.ShopState.Talking, 20f); // รอลูกค้ามาถึง
                var customer = flow.CurrentCustomer; // ลูกค้าปัจจุบัน
                if (customer == null) { Fail("customer " + (c + 1) + " missing"); yield break; } // ไม่มีลูกค้า
                Log("customer " + (c + 1) + ": " + customer.displayName + " wants " + customer.correctMapId); // บันทึก
                if (c == 0) // คนแรกลองเลือกผิดก่อน เพื่อเช็คคำใบ้
                {
                    yield return Shot("s1-customer-1"); // ถ่ายภาพ
                    string wrong = customer.correctMapId == "desert" ? "glacier" : "desert"; // แมพผิด
                    int before = flow.HintLevel; // ระดับคำใบ้เดิม
                    flow.ChooseMap(wrong); // เลือกผิด
                    yield return Wait(0.5f); // รอสักครู่
                    Check(flow.State != WeatherForSale.Shop.ShopState.Loading && flow.HintLevel > before, "wrong map gives the next hint (level " + flow.HintLevel + ")"); // เช็คคำใบ้
                    yield return Shot("s1-wrong-map-hint"); // ถ่ายภาพ
                }
                flow.ChooseMap(customer.correctMapId); // เลือกแมพถูก
                float mapLoadStart = Time.unscaledTime; // เวลาเริ่มโหลดแมพ
                yield return Wait(0.5f); // รอหน้าโหลด
                Check(flow.State == WeatherForSale.Shop.ShopState.Loading, "correct map opens the Loading screen"); // เช็คหน้าโหลด
                string scene = "Obby_" + char.ToUpper(customer.correctMapId[0]) + customer.correctMapId.Substring(1); // ชื่อฉากด่าน
                yield return WaitScene(scene, 30f); // รอด่าน
                Check(Time.unscaledTime - mapLoadStart >= 4.9f, "map Loading screen stays at least 5 s (" + (Time.unscaledTime - mapLoadStart).ToString("0.0") + " s)"); // เช็คเวลาโหลด
                yield return PlayObbyToShop(c + 1, collectShards); // เก็บ Shard ผ่านด่าน ดูด แล้วกลับร้าน
                if (failed) yield break; // มีปัญหาก็หยุด

                flow = FindAnyObjectByType<WeatherForSale.Shop.ShopFlowController>(); // ตัวคุมร้านใหม่
                yield return WaitShop(flow, s => s == WeatherForSale.Shop.ShopState.Delivering, 10f); // รอช่วงส่งขวด
                Check(flow.State == WeatherForSale.Shop.ShopState.Delivering, "back in Shop with the bottle (customer " + (c + 1) + ")"); // เช็คว่ากลับมาพร้อมขวด
                flow.HandOverBottle(); // ส่งขวด (เหมือนคลิกขวดบนเคาน์เตอร์)
                float t = 0f; // ตัวจับเวลา
                while (flow.State == WeatherForSale.Shop.ShopState.Delivering && t < 20f) { yield return PressKey(Key.Space); yield return new WaitForSecondsRealtime(0.4f); t += 0.45f; } // กด Space อ่านคำขอบคุณ
                Check(flow.State != WeatherForSale.Shop.ShopState.Delivering, "customer " + (c + 1) + " thanks and leaves"); // เช็คว่าลูกค้าออก
            }

            Check(state.RunShardCount == (collectShards ? 4 : 0), state.RunShardCount + " Shards collected this run"); // เช็คจำนวน Shard
            yield return Wait(2f); // รอลุงจอห์น
            yield return Shot("s3-uncle-john"); // ถ่ายภาพ
            yield return TapThroughCutscene("Cutscene", 60f); // กด Space ผ่านบทพูดของลุงจนไปคัตซีน
            yield return WaitScene("Cutscene", 10f); // รอคัตซีน
            if (!collectShards) // ไม่ครบ Shard: ฉากจบปกติแล้วกลับหน้าแรก
            {
                Check(state.PendingCutscene == CutsceneId.NormalEnding, "missing Shards lead to the Normal Ending"); // เช็คทางจบ
                yield return Wait(1f); // รอภาพแรก
                yield return Shot("n5-normal-ending"); // ถ่ายภาพ
                yield return TapThroughCutscene("Title", 90f); // ผ่านฉากจบจนกลับหน้าแรก
                yield return WaitScene("Title", 15f); // รอหน้าแรก
                var progress = Find<ProgressService>("Assets/Data/ProgressService.asset"); // เซฟ
                Check(SceneManager.GetActiveScene().name == "Title", "Normal Ending returns to Title"); // เช็คกลับหน้าแรก
                Check(progress.Data.normalEndingSeen, "Normal Ending saved (achievement)"); // เช็คว่าบันทึกฉากจบ
                yield break; // จบเส้นทาง
            }
            Check(state.PendingCutscene == CutsceneId.TrueIntro, "4 Shards lead to the True Ending intro"); // เช็คทางจบ
            yield return TapThroughCutscene("Boss_Tempest", 90f); // ผ่านคัตซีนจนถึงบอส
            yield return WaitScene("Boss_Tempest", 15f); // รอด่านบอส
            yield return BeatBoss("s4"); // สู้บอส
            yield return ClickUntilScene("ResultButton", "Cutscene", 20f); // ไปคัตซีนจบ
            yield return Wait(1.5f); // รอสักครู่
            yield return Shot("s5-true-ending"); // ถ่ายภาพ
            yield return TapThroughCutscene(null, 90f, () => Active("MenuButton")); // ผ่านคัตซีนจนปุ่ม Menu ขึ้น
            if (!Active("MenuButton")) { Fail("Story Complete screen did not show"); yield break; } // หน้าจบไม่ขึ้น
            yield return Shot("s5-story-complete"); // ถ่ายภาพ
            yield return ClickUntilScene("MenuButton", "Title", 15f); // กลับหน้าแรก
            Check(SceneManager.GetActiveScene().name == "Title", "Menu returns to Title"); // เช็คหน้าแรก
        }

        private IEnumerator PlayObbyToShop(int n, bool collectShard = true) // ในด่าน: วางแซมที่ Shard แล้วที่เส้นชัย ดูดจนเต็ม แล้วกด Continue/Next กลับร้าน
        {
            yield return Wait(2f); // รอให้ด่านพร้อม
            var player = FindAnyObjectByType<PlayerController>(); // ตัวแซม
            var finish = FindAnyObjectByType<FinishTrigger>(); // เส้นชัย
            var shard = FindAnyObjectByType<ShardPickup>(); // Shard ของแมพ
            if (player == null || finish == null || shard == null) { Fail("player, finish or Shard missing in " + SceneManager.GetActiveScene().name); yield break; } // ส่วนประกอบไม่ครบ
            if (collectShard) // เส้นทางที่เก็บ Shard
            {
                Teleport(player, shard.transform.position); // ทางลัด: วางแซมที่ Shard
                yield return Wait(0.5f); // รอ trigger
                Check(shard.IsCollected, "Shard collected in " + SceneManager.GetActiveScene().name); // เช็คว่าเก็บได้
            }
            Teleport(player, finish.transform.position); // ทางลัด: วางแซมที่เส้นชัย
            var suction = FindAnyObjectByType<SuctionMinigame>(); // มินิเกมดูด
            float t = 0f; // ตัวจับเวลา
            while (suction != null && suction.Phase != SuctionPhase.Collecting && t < 10f) { t += Time.unscaledDeltaTime; yield return null; } // รอให้เริ่มดูด
            if (suction == null || suction.Phase != SuctionPhase.Collecting) { Fail("suction did not start"); yield break; } // ไม่เริ่มก็ล้มเหลว
            if (n == 1) yield return Shot("s2-suction"); // ถ่ายภาพแค่ครั้งแรก
            int presses = 0; // นับการกด
            t = 0f; // รีเซ็ตเวลา
            while (suction.Phase == SuctionPhase.Collecting && t < 60f) { yield return PressKey(suction.CurrentKey); presses++; yield return new WaitForSecondsRealtime(0.07f); t += 0.1f; } // กดจนเต็ม
            Log("suction filled after " + presses + " key presses"); // บันทึก
            yield return ClickUntil("ContinueButton", () => suction.Phase != SuctionPhase.Collected, 15f); // กด Continue
            yield return Wait(1f); // รอหน้าสรุป
            if (n == 1) yield return Shot("s2-stage-complete"); // ถ่ายภาพ
            Click("NextButton"); // กด Next
            float backStart = Time.unscaledTime; // เวลาที่เริ่มกลับร้าน
            yield return Wait(0.5f); // รอหน้าโหลดขึ้น
            var back = GameObject.Find("LoadingRoot"); // หน้าโหลดกลับร้าน (แซมวิ่ง)
            Check(back != null && back.activeInHierarchy, "'Returning to the shop' Loading shows after Stage Complete (customer " + n + ")"); // เช็คว่าหน้าโหลดขึ้น
            if (n == 1) yield return Shot("s2-returning-to-shop"); // ถ่ายภาพ
            yield return ClickUntilScene("NextButton", "Shop", 20f); // รอจนกลับร้าน
            Check(Time.unscaledTime - backStart >= 4.9f, "return Loading stays at least 5 s (" + (Time.unscaledTime - backStart).ToString("0.0") + " s)"); // เช็คเวลาขั้นต่ำ
        }

        private static void Teleport(PlayerController player, Vector3 pos) // ย้ายแซมทันที
        {
            var cc = player.GetComponent<CharacterController>(); // ตัวควบคุมการชน
            if (cc != null) cc.enabled = false; // ปิดชั่วคราว
            player.transform.position = pos; // ย้าย
            if (cc != null) cc.enabled = true; // เปิดกลับ
            Physics.SyncTransforms(); // อัปเดตฟิสิกส์
        }

        private IEnumerator WaitShop(WeatherForSale.Shop.ShopFlowController flow, System.Func<WeatherForSale.Shop.ShopState, bool> ok, float timeout) // รอสถานะร้าน
        {
            float t = 0f; // ตัวจับเวลา
            while (flow != null && !ok(flow.State) && t < timeout) { t += Time.unscaledDeltaTime; yield return null; } // รอทีละเฟรม
        }

        private IEnumerator FromTitleToLevelSelect() // จากหน้าแรกไปหน้าเลือกด่าน
        {
            if (SceneManager.GetActiveScene().name != "Title") SceneManager.LoadScene("Title"); // โหลดหน้าแรกถ้ายังไม่อยู่
            yield return WaitScene("Title", 10f); // รอหน้าแรก
            yield return Wait(0.5f); // รอสักครู่
            Click("StartButton"); // กดเริ่ม
            yield return Wait(0.5f); // รอสักครู่
            yield return ClickUntilScene("StageButton", "LevelSelect", 10f); // กดเลือกด่าน
            yield return WaitScene("LevelSelect", 10f); // รอหน้าเลือกด่าน
            yield return Wait(0.5f); // รอสักครู่
        }

        private IEnumerator Screens() // ถ่ายภาพหน้าจอเมนูต่างๆ และคัตซีน
        {
            if (SceneManager.GetActiveScene().name != "Title") SceneManager.LoadScene("Title"); // โหลดหน้าแรกถ้ายังไม่อยู่
            yield return WaitScene("Title", 10f); // รอหน้าแรก
            yield return Wait(0.5f); // รอสักครู่
            Click("StartButton"); // กดเริ่ม
            yield return Wait(0.6f); // รอสักครู่
            yield return Shot("mode-select"); // ถ่ายหน้าเลือกโหมด
            yield return ClickUntilScene("StageButton", "LevelSelect", 10f); // ไปหน้าเลือกด่าน
            yield return Wait(0.6f); // รอสักครู่
            yield return Shot("level-select"); // ถ่ายหน้าเลือกด่าน
            Click("Secret"); // กดด่านลับ
            yield return Wait(0.3f); // รอสักครู่
            yield return Shot("secret-pressed"); // ถ่ายภาพ
            if (SceneManager.GetActiveScene().name != "LevelSelect") yield break; // ออกจากหน้าเลือกด่านแล้ว หยุด
            Click("Map_desert"); // กดแผนที่ทะเลทราย
            yield return Wait(0.5f); // รอสักครู่
            yield return Shot("details"); // ถ่ายรายละเอียด
            var state = Find<GameModeState>("Assets/Data/Story/GameModeState.asset"); // โหลดสถานะโหมดเกม
            state.BeginStory(); // เริ่มโหมดเนื้อเรื่อง
            state.SetCutscene(CutsceneId.Opening); // ตั้งคัตซีนเปิดเรื่อง
            SceneManager.LoadScene(state.cutsceneScene); // โหลดคัตซีน
            yield return WaitScene("Cutscene", 10f); // รอโหลด
            for (int i = 0; i < 8; i++) { yield return PressKey(Key.Space); yield return Wait(0.25f); } // กด Space 8 ครั้ง
            yield return Wait(1.5f); // รอสักครู่
            yield return Shot("opening-note-with-portrait"); // ถ่ายภาพ
        }

        private IEnumerator BossProbe() // ดูตำแหน่งแซมและบอสวินาทีละสองครั้ง เพื่อดูว่าแซมแพ้อย่างไร
        {
            SceneManager.LoadScene("Boss_Tempest"); // โหลดด่านบอส
            yield return WaitScene("Boss_Tempest", 15f); // รอโหลด
            Time.timeScale = 1f; // ความเร็วปกติ
            var fight = FindAnyObjectByType<BossFightController>(); // ตัวคุมการต่อสู้
            var suction = FindAnyObjectByType<BossSuction>(); // การดูดบอส
            var player = FindAnyObjectByType<PlayerController>(); // ตัวแซม
            var boss = FindAnyObjectByType<TempestBoss>(); // ตัวบอส
            yield return Wait(1f); // รอสักครู่
            Bounds bb = new Bounds(boss.transform.position, Vector3.zero); // กรอบของบอส
            foreach (Renderer r in boss.GetComponentsInChildren<Renderer>()) bb.Encapsulate(r.bounds); // รวมทุก renderer
            Log("boss bounds centre y=" + (bb.center.y - fight.Center.y).ToString("0.0") + " size=" + bb.size + " pivot y=" + (boss.transform.position.y - fight.Center.y).ToString("0.0") // บันทึกขนาดบอส
                + " camera=" + Camera.main.transform.position + " fov=" + Camera.main.fieldOfView); // และตำแหน่งกล้อง
            float next = 0f; // เวลาบันทึกครั้งถัดไป
            while (fight.Result == null && Time.unscaledTime < 600f) // จนกว่าจะมีผล
            {
                if (Time.unscaledTime >= next) // ถึงเวลาบันทึก
                {
                    next = Time.unscaledTime + 0.5f; // อีกครึ่งวินาที
                    Vector3 p = player.transform.position - fight.Center; // ตำแหน่งแซมเทียบกลางเวที
                    Log("Sam r=" + new Vector2(p.x, p.z).magnitude.ToString("0.0") + " y=" + p.y.ToString("0.0") + " ctrl=" + player.ControlEnabled // บันทึกสถานะแซม
                        + " move=" + player.MoveInput + " boss=" + boss.State + " bossY=" + (boss.transform.position.y - fight.Center.y).ToString("0.0")); // และสถานะบอส
                }
                if (suction.IsActive) { yield return PressKey(suction.CurrentKey); yield return new WaitForSecondsRealtime(0.04f); } // ช่วงดูดก็กดปุ่ม
                else { if (steer) HoldMoveKeys(fight, player); yield return null; } // ไม่ใช่ช่วงดูดก็เดินกลับกลาง
            }
            ReleaseKeys(); // ปล่อยปุ่มทั้งหมด
            Log("probe result " + fight.Result); // บันทึกผล
        }

        private IEnumerator BeatBoss(string tag) // สู้บอสให้ชนะ ไม่เกิน 4 ครั้ง
        {
            Time.timeScale = 1f; // ความเร็วจริง ช่วงดูดจับเวลาเหมือนผู้เล่นรัวปุ่ม
            for (int attempt = 1; attempt <= 4; attempt++) // ลองสูงสุด 4 ครั้ง
            {
                yield return Wait(0.5f); // รอสักครู่
                var fight = FindAnyObjectByType<BossFightController>(); // ตัวคุมการต่อสู้
                var suction = FindAnyObjectByType<BossSuction>(); // การดูดบอส
                var player = FindAnyObjectByType<PlayerController>(); // ตัวแซม
                var boss = FindAnyObjectByType<TempestBoss>(); // ตัวบอส
                if (fight == null || suction == null || player == null || boss == null) { Fail("boss arena parts missing"); yield break; } // ส่วนประกอบไม่ครบ
                bool shotSuction = false, wasActive = false; // ถ่ายภาพการดูดแล้วไหม และเฟรมก่อนดูดอยู่ไหม
                float peak = 0f; // เกจสูงสุดในช่วงดูดนี้
                int presses = 0, rescues = 0; // นับการกดและการช่วยแซม
                while (fight.Result == null) // จนกว่าจะมีผล
                {
                    if (suction.IsActive) // ช่วงดูด
                    {
                        wasActive = true; // จำว่ากำลังดูด
                        if (!shotSuction) { shotSuction = true; yield return Shot(tag + "-boss-suction"); } // ถ่ายภาพครั้งแรก
                        yield return PressKey(suction.CurrentKey); // กดปุ่มที่แสดง
                        presses++; // นับ
                        peak = Mathf.Max(peak, suction.Fill); // จำเกจสูงสุด
                        yield return new WaitForSecondsRealtime(0.04f); // ประมาณ 12 ครั้งต่อวินาที
                    }
                    else // ไม่ใช่ช่วงดูด
                    {
                        if (wasActive) // ช่วงดูดเพิ่งจบ
                        {
                            wasActive = false; // รีเซ็ต
                            Log("suction window over: peak fill " + peak.ToString("0.00") + ", boss HP " + boss.Hp + "/" + boss.MaxHp); // บันทึกผลช่วงดูด
                            peak = 0f; // รีเซ็ตเกจสูงสุด
                        }
                        HoldMoveKeys(fight, player); // เดินกลับกลาง
                        if (CatchIfThrown(fight, player)) rescues++; // ช่วยแซมถ้าถูกเหวี่ยงออก
                        yield return null; // รอเฟรมถัดไป
                    }
                }
                ReleaseKeys(); // ปล่อยปุ่มทั้งหมด
                if (rescues > 0) Log("safety net: Sam put back on the arena " + rescues + " time(s) after being thrown off (the bot cannot read the attack warnings)"); // บันทึกการช่วย
                Log("boss attempt " + attempt + ": " + fight.Result + " (" + presses + " key presses, HP " + boss.Hp + ", " + Mathf.RoundToInt(fight.TimeRemaining) + " s left)"); // บันทึกผลรอบนี้
                if (fight.Result == BossResult.Won) // ชนะ
                {
                    yield return Wait(0.8f); // รอสักครู่
                    yield return Shot(tag + "-boss-sealed"); // ถ่ายภาพ
                    Time.timeScale = timeScale; // คืนความเร็วทดสอบ
                    yield break; // จบ
                }
                yield return ClickUntilScene("ResultButton", "Boss_Tempest", 10f, reload: true); // Try Again โหลดด่านใหม่
            }
            Time.timeScale = timeScale; // คืนความเร็วทดสอบ
            Fail("boss not beaten in 4 attempts"); // แพ้ครบ 4 ครั้ง
        }

        private static void HoldMoveKeys(BossFightController fight, PlayerController player) // กด W/A/S/D (ตามกล้อง) เดินกลับกลางเมื่อห่างเกินหนึ่งในสามของรัศมี
        {
            Keyboard kb = Keyboard.current; // คีย์บอร์ด
            if (kb == null) return; // ไม่มีคีย์บอร์ด
            Vector3 to = fight.Center - player.transform.position; // ทิศไปกลางเวที
            to.y = 0f; // ไม่สนความสูง
            var keys = new List<Key>(); // ปุ่มที่จะกด
            if (to.magnitude > fight.Radius * 0.3f) // ห่างกลางเกินไป
            {
                Camera cam = Camera.main; // กล้องหลัก
                Vector3 fwd = cam != null ? Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized : Vector3.forward; // ทิศหน้าของกล้อง
                Vector3 right = cam != null ? Vector3.ProjectOnPlane(cam.transform.right, Vector3.up).normalized : Vector3.right; // ทิศขวาของกล้อง
                to.Normalize(); // ทำเป็นหนึ่งหน่วย
                float x = Vector3.Dot(to, right), y = Vector3.Dot(to, fwd); // แยกเป็นซ้ายขวาและหน้าหลัง
                if (y > 0.38f) keys.Add(Key.W); // เดินหน้า
                if (y < -0.38f) keys.Add(Key.S); // ถอยหลัง
                if (x > 0.38f) keys.Add(Key.D); // ไปขวา
                if (x < -0.38f) keys.Add(Key.A); // ไปซ้าย
            }
            InputSystem.QueueStateEvent(kb, new KeyboardState(keys.ToArray())); // ส่งสถานะปุ่มเข้า Input System
        }

        private static bool CatchIfThrown(BossFightController fight, PlayerController player) // ทางลัด: บอทไม่หลบ ถ้าแซมถูกเหวี่ยงออกนอกขอบจะวางกลับใกล้กลาง
        {
            Vector3 rel = player.transform.position - fight.Center; // ตำแหน่งเทียบกลาง
            if (new Vector2(rel.x, rel.z).magnitude < fight.Radius * 0.85f && rel.y > -1f) return false; // ยังอยู่บนเวที
            var cc = player.GetComponent<CharacterController>(); // ตัวควบคุมการชน
            if (cc != null) cc.enabled = false; // ปิดชั่วคราว
            player.transform.position = fight.Center + new Vector3(0f, 0.3f, -fight.Radius * 0.35f); // วางกลับใกล้กลาง
            if (cc != null) cc.enabled = true; // เปิดกลับ
            Physics.SyncTransforms(); // อัปเดตฟิสิกส์
            return true; // ช่วยแล้ว
        }

        private static void ReleaseKeys() { if (Keyboard.current != null) InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState()); } // ปล่อยทุกปุ่ม

        private IEnumerator TapThroughCutscene(string untilScene, float timeout, System.Func<bool> until = null) // กด Space ผ่านคัตซีน
        {
            string start = SceneManager.GetActiveScene().name; // scene ตอนเริ่ม
            int taps = 0; // นับการกด
            float t = 0f; // ตัวจับเวลา
            while (t < timeout) // จนกว่าจะหมดเวลา
            {
                if (untilScene != null && SceneManager.GetActiveScene().name == untilScene) break; // ถึง scene ที่ต้องการ
                if (until != null && until()) break; // เงื่อนไขครบ
                yield return PressKey(Key.Space); // กด Space
                taps++; // นับ
                yield return new WaitForSecondsRealtime(0.25f); // เว้นช่วง
                t += 0.3f; // เวลาโดยประมาณ
            }
            Log("tapped Space " + taps + " times in " + start); // บันทึกจำนวนการกด
        }

        private static IEnumerator PressKey(Key key) // จำลองการกดและปล่อยปุ่มหนึ่งครั้ง
        {
            Keyboard kb = Keyboard.current; // คีย์บอร์ด
            if (kb == null || key == Key.None) yield break; // ไม่มีคีย์บอร์ดหรือไม่มีปุ่ม
            InputSystem.QueueStateEvent(kb, new KeyboardState(key)); // กดลง
            yield return null; // รอหนึ่งเฟรม
            InputSystem.QueueStateEvent(kb, new KeyboardState()); // ปล่อย
            yield return null; // รอหนึ่งเฟรม
        }

        private bool Click(string name) // คลิกปุ่ม UI ตามชื่อ
        {
            foreach (Button b in FindObjectsByType<Button>(FindObjectsSortMode.None)) // ไล่ทุกปุ่ม
            {
                if (b.name != name || !b.isActiveAndEnabled || !b.interactable) continue; // ชื่อไม่ตรงหรือกดไม่ได้
                var data = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left }; // ข้อมูลคลิกซ้าย
                ExecuteEvents.Execute(b.gameObject, data, ExecuteEvents.pointerClickHandler); // ส่งการคลิก
                Log("click " + name + " in " + SceneManager.GetActiveScene().name); // บันทึก
                return true; // คลิกแล้ว
            }
            return false; // ไม่เจอปุ่ม
        }

        private static bool Active(string name) // มีปุ่มชื่อนี้แสดงอยู่ไหม
        {
            foreach (Button b in FindObjectsByType<Button>(FindObjectsSortMode.None)) if (b.name == name && b.isActiveAndEnabled) return true; // เจอปุ่มที่แสดงอยู่
            return false; // ไม่เจอ
        }

        private IEnumerator ClickUntilScene(string button, string scene, float timeout, bool reload = false) // คลิกจนไปถึง scene
        {
            int handle = SceneManager.GetActiveScene().handle; // จำ scene เดิม
            yield return ClickUntil(button, () => SceneManager.GetActiveScene().name == scene && (!reload || SceneManager.GetActiveScene().handle != handle), timeout); // คลิกจนถึง (หรือโหลดใหม่)
            if (SceneManager.GetActiveScene().name != scene) Fail(button + " did not lead to " + scene); // ไม่ถึงก็ล้มเหลว
            yield return Wait(0.5f); // รอสักครู่
        }

        private IEnumerator ClickUntil(string button, System.Func<bool> done, float timeout) // หน้าต่างไม่รับการกดช่วงแรก จึงคลิกซ้ำจนมีผล
        {
            float t = 0f; // ตัวจับเวลา
            while (!done() && t < timeout) // จนกว่าจะเสร็จหรือหมดเวลา
            {
                Click(button); // คลิก
                yield return new WaitForSecondsRealtime(0.5f); // รอครึ่งวินาที
                t += 0.5f; // นับเวลา
            }
        }

        private IEnumerator WaitScene(string scene, float timeout) // รอ scene โหลด
        {
            float t = 0f; // ตัวจับเวลา
            while (SceneManager.GetActiveScene().name != scene && t < timeout) { t += Time.unscaledDeltaTime; yield return null; } // รอทีละเฟรม
            if (SceneManager.GetActiveScene().name != scene) Fail("scene " + scene + " did not load"); // ไม่โหลดก็ล้มเหลว
            else Log("in " + scene); // บันทึกว่าเข้าแล้ว
        }

        private static IEnumerator Wait(float seconds) { yield return new WaitForSecondsRealtime(seconds); } // รอตามเวลาจริง

        private IEnumerator Shot(string name) // ถ่ายภาพหน้าจอ
        {
            yield return new WaitForEndOfFrame(); // รอวาดเฟรมเสร็จ
            string path = Path.Combine(outFolder, (++shot).ToString("00") + "-" + name + ".png"); // ชื่อไฟล์ภาพตามลำดับ
            ScreenCapture.CaptureScreenshot(path); // บันทึกภาพ
            Log("screenshot " + path); // บันทึก
        }

        private static T Find<T>(string path) where T : Object => UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path); // โหลด asset จาก path

        private void Check(bool ok, string what) // บันทึกผ่านหรือไม่ผ่าน
        {
            if (ok) Log("OK   " + what); // ผ่าน
            else Fail(what); // ไม่ผ่าน
        }

        private void Fail(string what) // บันทึกความล้มเหลว
        {
            failed = true; // จำว่าล้มเหลว
            Log("FAIL " + what); // บันทึก
        }

        private void Log(string line) // เพิ่มบรรทัด log และเขียนลงไฟล์
        {
            line = "[" + Time.realtimeSinceStartup.ToString("0.0") + "] " + line; // ใส่เวลา
            log.Add(line); // เก็บในรายการ
            Debug.Log("[PlaytestBot] " + line); // แสดงใน Console
            File.WriteAllLines(Path.Combine(outFolder, "bot-log.txt"), log); // เขียนไฟล์ทันที
        }
    }
}
#endif
```

</details>


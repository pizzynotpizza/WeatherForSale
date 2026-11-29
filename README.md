# Weather for Sale

เกม 3D แนว **ร้านค้า + Obby Platformer แข่งเวลา** สร้างด้วย **Unity 6.3 LTS (6000.3.22f1, URP)** และ **C#**
เล่นบน browser ได้ทั้ง PC และมือถือ (WebGL สำหรับ itch.io)

> โปรเจกต์ Final Project รายวิชา MI226 Programming and Scripting Laboratory
> [รายงานปัญหาและสถานะงานที่ผ่านมา](Docs/Report/Development_Issues.md)

---

## 1. Concept

**Sam** เด็กผู้ช่วยร้าน ต้องเฝ้า **ร้านขายสภาพอากาศใส่ขวด** แทน **Uncle John** หนึ่งวัน
ลูกค้าแต่ละคนมาพร้อมปัญหาเรื่องอากาศ ผู้เล่นต้องฟังคำบอกเล่าแล้วเดาเองว่าควรไปเอาอากาศจากแผนที่ไหน
ออกไปผ่านด่าน Obby ให้ทันเวลา แล้วดูดอากาศใส่ขวดกลับมาขายให้ลูกค้า
ระหว่างทางอาจมีของบางอย่างซ่อนอยู่... ลองสังเกตดูดีๆ

| ลูกค้า | ปัญหา |
|---|---|
| Bob | สวนแห้ง ปลูกอะไรก็ไม่ขึ้น |
| Sprout | ว่าวไม่ยอมขึ้น |
| Auntie Skye | ผ้าเปียกมา 3 วัน |
| Granny Ruby | อยากเห็นของบางอย่างสักครั้งในชีวิต |

> เลือกแผนที่ผิดก็ไม่เป็นไร ลูกค้าจะให้คำใบ้เพิ่ม
>
> ในหนึ่งวัน ระบบสุ่มลูกค้า 4 คนจากรายชื่อ โดยไม่ซ้ำกัน ลำดับอาจเปลี่ยนในแต่ละรอบ
## 2. Story

1. **เปิดเรื่อง**: Sam ตื่นมาเจอโน้ตของ Uncle John ฝากดูแลร้านหนึ่งวัน
2. **ในร้าน**: ลูกค้ามาทีละคน ทุกครั้งที่ผ่านด่าน เวลาของวันจะเดินไปหนึ่งช่วง (เช้า → กลางวัน → บ่าย → เย็น)
3. **จบวัน**: Uncle John กลับมา... ตอนจบจะเป็นแบบไหนขึ้นอยู่กับสิ่งที่ผู้เล่นทำระหว่างวัน (มีมากกว่าหนึ่งตอนจบ)

## 3. Gameplay

| ช่วง | สิ่งที่ผู้เล่นทำ |
|---|---|
| **Shop** (มุมมองบุคคลที่ 1) | ฟังลูกค้า → กดกระดานแผนที่บนเคาน์เตอร์ → เลือก 1 ใน 4 แมพ (ผิด = ได้คำใบ้เพิ่ม, ถูก = หน้า Loading) |
| **Obby** (บุคคลที่ 3) | วิ่ง กระโดด ร่อน ผ่านสิ่งกีดขวางของแต่ละแมพให้ทันเวลา ตกน้ำ/เหว = กลับ Checkpoint, หมดเวลา = Game Over |
| **Suction QTE** | ปลายด่านกดปุ่มที่สุ่มขึ้นจอรัวๆ (มือถือ: แตะปุ่มที่ขึ้นตำแหน่งสุ่ม) จนเกจเต็ม → Weather Collected → Stage Complete (ดาว เวลา ของที่เก็บได้) |
| **???** | มีความท้าทายลับรออยู่ สำหรับผู้ที่เล่นได้ครบถ้วน |

**โหมดเกม**
- **Story Mode**: เล่นครบลูปตามเนื้อเรื่อง ทุกครั้งที่กด Start จะเริ่มรอบใหม่
- **Stage Mode**: ปลดล็อกหลังจบ Story ครั้งแรก เลือกเล่นแมพเดียวได้ (มีช่องลับที่ต้องปลดล็อกเพิ่ม)

> ⚠️ ตั้งแต่หัวข้อ 4 เป็นต้นไปเป็นเอกสารเทคนิค มีรายละเอียดที่เปิดเผยเนื้อเรื่องและตอนจบ

**สิ่งที่จำถาวรบนเครื่อง** (localStorage ของ browser คีย์ `weatherforsale.progress` / PlayerPrefs ใน Editor)
Achievement 4 รายการ, ฉากจบที่เคยเห็น, ดาวสูงสุดต่อแมพ, ของที่เก็บได้, จำนวนตกรวม, การปลดล็อก Stage และช่องลับ · บันทึกทันทีทุกครั้งที่มีเหตุการณ์ (ตก ผ่านแมพ เก็บของ จบเรื่อง) ปิดแท็บแล้วเปิดใหม่ยังอยู่ · ทดสอบบน WebGL build จริงแล้ว: ผู้เล่นใหม่ Stage ล็อก → ตก 2 ครั้งเซฟ `totalDeaths: 2` ทันที → เซฟที่เคยจบเรื่องแล้ว ทำให้ Stage ปลดล็อกและดาวแต่ละแมพขึ้นถูกหลังรีโหลด

**ล้างข้อมูลเกม**: หน้าปก → ปุ่มฟันเฟือง (Options) → **Reset Data** (ข้างปุ่ม Back) → Popup ยืนยัน Cancel / Reset — กด Reset แล้วดาว ของที่เก็บ ฉากจบ Achievement จำนวนตก และการปลดล็อกทั้งหมดถูกล้าง เหมือนผู้เล่นใหม่

**รองรับการเล่นบนมือถือ**: ปุ่มสัมผัส (จอยสติ๊ก + ปุ่มกระโดด) ขึ้นเฉพาะมือถือ แท็บเล็ต และ iPad (`DeviceKind.IsTouchDevice`) — PC ไม่เห็นแม้เป็นโน้ตบุ๊กจอสัมผัส

**การควบคุม**

| | PC | มือถือ |
|---|---|---|
| เดิน | WASD / ลูกศร | จอยสติ๊กใสสีทองมุมซ้ายล่าง (กรอบนอกอยู่กับที่ หัวจอยเลื่อนตามนิ้ว) |
| กระโดด / ร่อน | Space (กดค้างกลางอากาศเพื่อร่อน) | ปุ่มกระโดดมุมขวาล่าง |
| มุมกล้อง / ซูม | เมาส์ / ล้อเมาส์ | ปัดจอ / pinch |
| ดูดอากาศ | กดปุ่มที่ขึ้นจอรัวๆ | แตะปุ่มรัวๆ |
| Pause | ปุ่มเมนูมุมซ้ายบน (เกมหยุดจริง: `Time.timeScale = 0` + ปิดเสียง) | เหมือนกัน |

---

## 4. โครงสร้างโปรเจกต์

```
Assets/
├── Scripts/        โค้ดเกม (runtime) แยกตามระบบ
│   ├── Core/       ลูปหลัก ร้าน → obby → ดูด → ร้าน, เวลาของวัน
│   ├── Shop/       ร้าน ลูกค้า บทพูด คำใบ้ เลือกแมพ
│   ├── Obby/       ผู้เล่น กล้อง Checkpoint ตัวจับเวลา สิ่งกีดขวาง การร่อน
│   ├── Suction/    มินิเกมดูดอากาศ QTE
│   ├── Boss/       บอส Tempest และรูปแบบการโจมตี
│   ├── Story/      โหมดเกม คัตซีน ฉากจบ
│   ├── Freeplay/   หน้าเลือกด่าน
│   ├── Progress/   เซฟ Achievement (assembly แยก ทดสอบได้)
│   ├── UI/         HUD, Pause, Title, Loading, ปุ่มสัมผัส
│   └── Dev/        บอททดสอบเล่นอัตโนมัติ (ใช้ใน Editor)
├── Editor/         ตัวสร้างฉากอัตโนมัติ (Scene Builders) และเครื่องมือ build
├── Data/           ScriptableObject ค่าปรับแต่งทั้งหมด (data-driven)
├── Scenes/         9 ฉากใน Build Settings
├── Art/            โมเดล (Meshy AI), Texture, UI Sprite, ภาพคัตซีน
├── Materials/ Prefabs/ Shaders/ Settings/
├── Plugins/WebGL/  LocalStorage.jslib (สะพาน C# ↔ localStorage)
├── ThirdParty/     KayKit Forest Nature Pack (ต้นไม้ หิน พุ่มไม้)
└── Tests/EditMode/ Unit test ระบบ Achievement
Docs/               รายงาน ภาพประกอบ เอกสารโจทย์ ภาพอ้างอิง
```

**ฉาก (Build Settings ตามลำดับ)**: `Title` → `Cutscene` → `Shop` → `LevelSelect` → `Obby_Rainforest` / `Obby_Valley` / `Obby_Desert` / `Obby_Glacier` → `Boss_Tempest`

---

## 5. Script แต่ละตัวทำอะไร

### Core
| Script | หน้าที่ |
|---|---|
| `GameLoopController` | คุมลูปหนึ่งแมพ: ผ่าน obby → เปิด Suction → Weather Collected → Complete → หน้าโหลด "Returning to the shop..." (ขั้นต่ำ 5 วินาที) แล้วกลับร้าน (Story) หรือหน้าเลือกด่าน (Freeplay) บันทึก Shard ดาว และเวลา |
| `GameLoopConfig` | ค่าของลูป เช่น ชื่อฉากร้าน |
| `StoryTimeOfDay` | เปลี่ยนแสงแดด มุมแดด สีท้องฟ้า หมอก ตามลูกค้าคนที่กำลังเล่น (เช้า / กลางวัน / บ่าย / เย็น) · ป่าฝนล็อกฟ้าหม่นเทาแบบฝนตกทั้งวัน (`keepSkyColour`) |

### Shop
| Script | หน้าที่ |
|---|---|
| `ShopFlowController` | ลำดับในร้าน: ลูกค้าเดินเข้า → พูด → เลือกแมพ → ไปด่าน → กลับมาส่งขวด → ลูกค้าถัดไป → จบวัน (event `DayEnded`) |
| `ShopSession` | ScriptableObject ส่งข้อมูลข้ามฉาก: ลูกค้าคนที่เท่าไร แมพที่เลือก เวลา การตายในรอบ |
| `CustomerController` / `CustomerData` / `CustomerRoster` | โมเดลลูกค้าเดินเข้าออก, บทพูด/คำใบ้ของลูกค้าแต่ละคน, รายชื่อลูกค้าตามลำดับ |
| `DialogBox` | กล่องข้อความพิมพ์ทีละตัว กดเพื่อไปต่อ |
| `HintSystem` | เลือกแมพผิด → ให้คำใบ้ที่ชัดขึ้นทีละขั้น |
| `MapCatalog` / `MapSelectPanel` | รายการ 4 แมพ (ฉาก อากาศ ขวด) และหน้าเลือกแมพบนกระดาน |
| `ShopPointerInput` / `ShopDebugInput` | คลิก/แตะวัตถุบนเคาน์เตอร์ (กระดานแผนที่ ขวด สมุด) |
| `ShopSkyMood` | สีท้องฟ้าของร้านตามเวลาของวัน (ลูกค้าคนแรก = ฟ้าอมขาว) และฟ้าตะวันตกดินไล่สีน้ำเงิน-ม่วง-ส้ม (แบบ CGI ฉากจบ) ตอน Uncle John กลับมา |
| `AchievementBookPanel` | สมุด Achievement บนเคาน์เตอร์ |
| `CounterBottleVariants` | เปลี่ยนโมเดลขวดบนเคาน์เตอร์ตามอากาศที่เพิ่งเก็บมา |
| `ShopStrings` / `ShopUiConfig` / `ShopAudioSettings` | ข้อความ ขนาด UI การเคลื่อนไหวที่ลดได้ และเสียงของร้าน |

### Obby
| Script | หน้าที่ |
|---|---|
| `PlayerController` | การเดิน กระโดด (coyote time, jump buffer) แรงโน้มถ่วง พื้นลื่น ทางลาด ยืนบนแท่นที่เคลื่อนที่ |
| `ThirdPersonCamera` | กล้องตามหลัง หมุนด้วยเมาส์/นิ้ว ซูมเข้าจนเป็นมุมบุคคลที่ 1 |
| `PlayerAnimator` | ส่งความเร็ว/สถานะลอยให้ Animator ของ Sam |
| `ObbyLevelManager` / `ObbyLevelConfig` | จุดเกิด การตาย Checkpoint ตัวจับเวลา; ค่าความเร็ว กระโดด เวลาของด่าน (ScriptableObject) |
| `Checkpoint` / `FinishTrigger` / `KillVolume` / `LevelTimer` | จุดเซฟ, เส้นชัย, พื้นที่ตาย, นับเวลาถอยหลัง |
| `Glide/*` | ร่อนด้วยร่ม/ปีก (`GlideMode`), โซนที่ร่อนได้, ลมยก, จุดลงจอด, IK มือจับปีก |
| `Obstacles/*` | สิ่งกีดขวาง: แท่นเคลื่อนที่, แท่นถล่ม, แท่นจม, ลูกตุ้ม, ใบพัด (`Spinner`), ท่อนซุงกลิ้ง, เหยี่ยว, ลมกระโชก, ช่องลม, น้ำพุทราย, แท่นเด้ง, พื้นน้ำแข็ง (`IceSurface`), Shard |

### Suction
| Script | หน้าที่ |
|---|---|
| `SuctionStage` | ฉากดูดอากาศท้ายด่าน: ขวด เส้นลม ลูกบอลอากาศ กล้อง |
| `SuctionMinigame` / `SuctionGauge` | QTE สุ่มปุ่ม (PC) / สุ่มตำแหน่งปุ่ม (มือถือ), เกจ 0–100 ลดเองเมื่อไม่กด |
| `SuctionConfig` / `SuctionStrings` | ค่าความยาก สีอากาศของแต่ละแมพ และข้อความ |

### Boss
| Script | หน้าที่ |
|---|---|
| `BossFightController` | ลำดับการต่อสู้: Intro → โจมตีเป็นรอบ → บอสเหนื่อย → ดูด → แพ้/ชนะ คิดดาวลับ |
| `TempestBoss` | การเคลื่อนที่ เฟส HP และท่าทางของบอส |
| `BossAttackPattern` + `Patterns/*` | รูปแบบโจมตี 4 แบบ (ScriptableObject ปรับได้) |
| `BossSuction` / `SuctionBoostItem` | ดูดบอสด้วยขวดม่วง, ไอเทมเพิ่มพลังดูด |
| `BossSky` / `BossShapes` / `BossConfig` | ท้องฟ้าพายุ → ฟ้าใส, สร้าง mesh ลาน, ค่าทั้งหมดของบอส |

### Story / Freeplay / Progress / UI
| Script | หน้าที่ |
|---|---|
| `GameModeState` | Story หรือ Freeplay, คัตซีนถัดไป, ดาว/เวลา/Shard ของรอบนี้ (ไม่เซฟ เริ่มใหม่ทุกครั้ง) |
| `StoryModeController` | ตอนจบวัน: Uncle John กลับมา → เลือก Normal / Secret Ending จาก Shard ของรอบนี้ |
| `CutscenePlayer` / `CutsceneData` | เล่นภาพคัตซีนทีละภาพ พิมพ์ข้อความ ปุ่ม Skip หน้า Story Complete |
| `BossFlowExit` | หลังสู้บอสไปคัตซีน True Ending (Story) หรือกลับหน้าเลือกด่าน (Freeplay) |
| `LevelSelect` | หน้าเลือกด่าน Freeplay + ช่องบอสลับ |
| `ProgressService` / `ProgressData` | เซฟถาวร (JSON) และ event เมื่อปลด Achievement |
| `LocalStorageProgressStore` / `PlayerPrefsProgressStore` | ที่เก็บเซฟ: WebGL = localStorage, Editor/PC = PlayerPrefs |
| `AchievementService` / `AchievementToast` | เงื่อนไข Achievement และป้ายแจ้งเตือน |
| `PauseMenu` | หยุดเกมจริง, Retry, ปรับเสียง, กลับหน้า Title |
| `TitleScreen` / `LoadingScreen` | หน้าแรก เลือกโหมด ตั้งค่าเสียง ปุ่ม Reset Data (+Popup ยืนยัน → `ProgressService.ResetAll`) · `LoadingScreen` หน้าโหลด Sam วิ่ง ใช้ 3 จุด: ก่อนคัตซีนเปิดเรื่อง, ก่อนเข้าแมพ (มีชื่อแมพ), กลับร้านหลัง Stage Complete (ขั้นต่ำ 5 วินาที) |
| `ObbyHud` / `BossHud` / `StageCompletePanel` / `WeatherCollectedScreen` | HUD และหน้าสรุปต่างๆ · BossHud คุมหน้าแพ้บอสและฉาก Bad Ending |
| `TouchControls` / `DeviceKind` / `GlideControlsHint` / `FpsOverlay` | ปุ่มสัมผัสบนมือถือ (จอยใสสีทองซ้ายล่าง + ปุ่มกระโดด) · `DeviceKind` แยกมือถือ/iPad ออกจาก PC · คำแนะนำการร่อน ตัวนับ FPS |

### Editor (เครื่องมือสร้างเกม)
ฉากทั้งหมดสร้างด้วยโค้ด (ทำซ้ำได้ แก้ตัวเลขแล้ว build ใหม่ได้ทันที) เมนูอยู่ที่ **Weather For Sale** บนแถบเมนู Unity

| Script | หน้าที่ |
|---|---|
| `ObbyTestSceneBuilder` | ฐานของฉาก obby: ผู้เล่น กล้อง แสง HUD และ helper ที่ builder อื่นใช้ร่วมกัน |
| `MapLevelBuilder` (+ `.Rainforest` `.Valley` `.Desert` `.Glacier`) | วางด่านของแต่ละแมพ (2 ช่วงต่อแมพ) สิ่งกีดขวาง ฉากหลัง Shard |
| `SuctionStageBuilder` | ฉากดูดอากาศและหน้าสรุปท้ายด่าน |
| `ShopSceneBuilder` | สร้างฉากร้าน (**ล็อกไว้**: ถ้ามี `Shop.unity` อยู่แล้วจะไม่สร้างทับ เพราะจัดฉากเองด้วยมือ) |
| `BossSceneBuilder` / `TownDressing` | ลานบอส ท้องฟ้าพายุ เมืองรอบลาน |
| `FrontEndSceneBuilder` | Title, Cutscene, LevelSelect |
| `MeshyPropBaker` | แปลงโมเดลจาก Meshy AI เป็น mesh ที่พร้อมวาง |
| `UiSheetImporter` / `TimerStyleApplier` | ตั้งค่า import ของ UI sprite และสไตล์ตัวจับเวลา |
| `WebGlBuilder` | Build WebGL (Brotli, ชื่อเกม "Weather For Sale") แล้ว zip สำหรับ itch.io และเมนูรีเซ็ตเซฟ |

---

## 6. ตั้งค่า / ปรับแก้อะไรได้บ้าง

ค่าเกมเกือบทั้งหมดอยู่ใน **`Assets/Data/`** (ScriptableObject) แก้ใน Inspector ได้โดยไม่ต้องแก้โค้ด

| ไฟล์ | ปรับอะไรได้ |
|---|---|
| `ObbyLevelConfig_<Map>.asset` | ความเร็วเดิน (6), แรงกระโดด (9), แรงโน้มถ่วง (25), เวลาด่าน (`levelTimeSeconds`), เกณฑ์ดาว, ระยะกล้อง, ความไวเมาส์ |
| `Suction/SuctionConfig.asset` | ความเร็วเกจขึ้น/ลง จำนวนปุ่ม QTE สีอากาศแต่ละแมพ |
| `Boss/BossConfig.asset` | HP บอส (5), เวลาสู้ (180 วิ), จำนวนท่าต่อรอบ, เวลาดูด, รัศมีลาน |
| `Boss/Pattern_*.asset` | ความเร็ว จำนวน ระยะเตือน และแรงผลัก (`knockback` = 22) ของแต่ละท่าโจมตี |
| `Shop/Customer_*.asset` | บทพูด คำใบ้ (`hintsClear`) คำขอบคุณ ของลูกค้า |
| `Shop/MapCatalog.asset` | แมพ ↔ ฉาก ↔ อากาศ ↔ ขวด, เวลาหน้า Loading (`minLoadingSeconds` = 5) |
| `Story/Cutscene_*.asset`, `FrontEndStrings.asset` | ภาพและข้อความคัตซีน ข้อความหน้า Title/สรุป |
| `ProgressService.asset` | key ที่ใช้เซฟ (`weatherforsale.progress`) |
| คอมโพเนนต์ `StoryTimeOfDay` ในฉาก obby | สี/ความแรงของช่วงเช้า กลางวัน บ่าย เย็น |
| คอมโพเนนต์ `IceSurface` | ความลื่นของพื้นน้ำแข็ง (`traction` น้อย = ลื่นมาก) |

ค่ารูปร่างด่าน (ตำแหน่งแท่น ระยะกระโดด ความเร็วใบพัด) อยู่ในไฟล์ `Assets/Editor/MapLevelBuilder.*.cs`
แก้แล้วกดเมนู **Weather For Sale → Build Maps** เพื่อสร้างฉากใหม่

---

## 7. วิธีเปิดและรันโปรเจกต์

1. ติดตั้ง **Unity 6000.3.22f1** (มีโมดูล WebGL Build Support) และ **Git LFS**
2. `git lfs install` แล้ว `git clone https://github.com/pizzynotpizza/WeatherForSale.git`
3. เปิดโฟลเดอร์ด้วย Unity Hub → เปิดฉาก `Assets/Scenes/Title.unity` → กด Play
4. รีเซ็ตเซฟ (เหมือนผู้เล่นใหม่): **Weather For Sale → Reset Saved Progress (new player)**
5. Build สำหรับ itch.io: **Weather For Sale → Build WebGL** ได้ไฟล์ `Builds/WeatherForSale_itch.zip`
   อัปโหลดเป็น HTML project, ติ๊ก "This file will be played in the browser", ขนาด 1280×720, เปิด Fullscreen button และ Mobile friendly (แนวนอน)
   - เวลา build (เครื่องนี้): ครั้งแรกที่สลับเป็น WebGL ~61 นาที, ครั้งต่อไป ~13–30 นาที · ขนาด zip ~103 MB (`WebGL.data` 94 MB ต่ำกว่าเพดานไฟล์เดี่ยว 200 MB ของ itch.io)
   - Texture ใน `Assets/Art` ตั้ง Crunch compression เฉพาะ WebGL (ภาพใน Editor/PC ไม่เปลี่ยน) ลด data จาก 273 MB เหลือ 94 MB
   - WebGL ใช้ quality "Mobile": Render Scale 1, ปิด MSAA และ Native RenderPass — ถ้าเปิดไว้ URP ต้องคัดลอกภาพด้วย shader ที่ WebGL ไม่รองรับ ทำให้โมเดล 3D ไม่ขึ้น (เหลือแค่สีฟ้ากับ UI)
   - ปุ่ม Quit บนเว็บ: หยุดเสียง ออกจาก fullscreen แล้วขึ้นหน้า "Thanks for playing" (แท็บปิดตัวเองไม่ได้) · บน PC ปิดโปรแกรมตามปกติ
   - ผลทดสอบ browser ที่บันทึกไว้ (29 พ.ย. 2026) เป็นผลจาก build ก่อนการปรับรอบล่าสุด ไม่ได้ยืนยัน ZIP ที่อยู่ในโฟลเดอร์ Builds ตอนนี้
   - Build ใหม่ครั้งล่าสุดถูกยกเลิกหลังรอ 5 นาที และ ZIP เดิมยังไม่ได้ถูกเขียนทับ: อย่าอัปโหลด ZIP เดิมขึ้น itch.io จนกว่าจะสร้าง build ใหม่สำเร็จ
   - ทดสอบ build จริงในเบราว์เซอร์แล้ว: PC (ไม่มีจอย), มือถือ Android แนวนอน, iPhone, iPad (จอยทอง + ปุ่มกระโดดขึ้น ลากจอยได้), เซฟ/โหลด localStorage, ปุ่ม Quit

**ทดสอบ**: Window → General → Test Runner → EditMode (`AchievementServiceTests`)

**ทดสอบเล่นครบลูปอัตโนมัติ**: เข้า Play mode ที่ฉาก Title แล้วเรียก `PlaytestBot.Launch(PlaytestBot.Route.StoryLoop, "production/qa/evidence/<ชื่อโฟลเดอร์>")` บอทจะกด Start → Story → ผ่าน Loading และคัตซีน → เล่นลูปลูกค้า → เก็บ Shard + ผ่านด่าน + ดูดอากาศ → Loading กลับร้าน → ส่งขวด → ลุงจอห์น → True Intro → ชนะบอส → True Ending → กลับหน้า Title แล้วเขียน `bot-log.txt` และภาพหน้าจอ (ผลล่าสุด 29 พ.ย. 2026: **PASS**, True Ending) · `Route.StoryLoopNormal` เล่นแบบไม่เก็บ Shard → Normal Ending → Title (**PASS**) · หมายเหตุ: ผลบอทนี้เป็นการทดสอบก่อนเปลี่ยนเป็นสุ่มลูกค้า 3 คน จึงยังไม่ยืนยันลูปของระบบสุ่มเวอร์ชันปัจจุบัน · ระหว่างรันบอทให้ตั้ง Input System `backgroundBehavior = IgnoreFocus` ชั่วคราว ไม่งั้นคีย์บอร์ดจำลองจะไม่เข้าเกมถ้า Game view ไม่โฟกัส

---

## 8. เทคโนโลยีและเครื่องมือ

- Unity 6.3 LTS, Universal Render Pipeline, Input System, uGUI, Unity Test Framework
- C# (.NET Standard 2.1), JavaScript `.jslib` สำหรับ localStorage บน WebGL
- โมเดล 3D: Meshy AI (text/image-to-3D) · ภาพคัตซีน/UI: ChatGPT image generation · KayKit Forest Nature Pack (CC0)
- Git + Git LFS (GitHub)

## 9. เครดิตและการใช้ AI

- ทีมผู้พัฒนา: นักศึกษารายวิชา MI226 (ดูรายชื่อในรายงาน)
- KayKit Forest Nature Pack by Kay Lousberg (CC0) — https://kaylousberg.itch.io/
- โมเดลตัวละครและพร็อพสร้างด้วย Meshy AI, ภาพ 2D สร้างด้วย ChatGPT (GPT image) แล้วปรับแต่งเอง
- ใช้ AI ช่วยเขียนและอธิบายโค้ด (Claude) ภายใต้แนวทางของรายวิชา รายละเอียดอยู่ในหัวข้อ AI Disclosure ของรายงาน

## 10. สถานะปัญหาและงานปรับปรุง

มีการปรับระบบตามปัญหาที่พบระหว่างพัฒนา เช่น การควบคุมบนมือถือ การร่อน ทิศทางนก เสียง ปุ่ม Retry และการสุ่มลูกค้า สรุปรายละเอียดว่าแก้อะไรแล้ว ตรวจยืนยันระดับไหน และเรื่องใดยังต้องทำต่อไว้ที่ [รายงานปัญหาและสถานะงานที่ผ่านมา](Docs/Report/Development_Issues.md) รายงานนี้แยกผลทดสอบเดิมออกจากการเปลี่ยนแปลงภายหลัง เพื่อไม่ให้ผลทดสอบเก่าถูกเข้าใจว่าเป็นการยืนยันโค้ดปัจจุบัน


## WebGL และมือถือ

ตัวสร้าง WebGL ใช้เทมเพลต WeatherForSale เพื่อรักษาภาพ 16:9 ภายในหน้าจอและแสดงขอบเมื่อสัดส่วนจอต่างกัน พร้อมจำกัดความละเอียดพิกเซลเพื่อลดภาระ GPU มือถือ Android และ iPad ใช้ปุ่มสัมผัสผ่านการตรวจชนิดอุปกรณ์ของเบราว์เซอร์ เปิดเกมแนวนอนเพื่อพื้นที่เล่นที่เหมาะสม

สร้างผ่านเมนู Weather For Sale / Build WebGL ผลลัพธ์อยู่ที่ Builds/WebGL และไฟล์สำหรับ itch.io อยู่ที่ Builds/WeatherForSale_itch.zip (index.html อยู่ระดับบนสุด) การทำงานและประสิทธิภาพขึ้นอยู่กับอุปกรณ์และเบราว์เซอร์ ควรทดสอบบนเครื่องจริงก่อนเผยแพร่

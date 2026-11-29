# โหมดเนื้อเรื่อง (`Assets/Scripts/Story`)

> สถานะ Story/Freeplay คัตซีน ข้อความหน้าแรก และการเลือกตอนจบจาก Shard ของรอบนี้

**ไฟล์ในโฟลเดอร์นี้:** 6 script · 611 บรรทัด

## สารบัญ

1. [ตารางสรุป script](#ตารางสรุป-script)
2. [รายละเอียดแต่ละ script](#รายละเอียดแต่ละ-script)
3. [โค้ดทั้งหมด](#โค้ดทั้งหมด)

## ตารางสรุป script

| Script | ใช้ทำอะไรในเกม | ทำงานยังไง (ฟังก์ชันหลัก) | ค่าที่ตั้งได้ใน Inspector | บรรทัด |
|---|---|---|---|---|
| [BossFlowExit.cs](#bossflowexitcs) | ในสนาม Tempest: หลัง "Boss Sealed" แล้วกด Continue โหมด Story จะเล่นคัตซีนฉากจบจริง ส่วน Freeplay (บอสลับ) กลับไปหน้าเลือกด่านโดยไม่มีฉากจบ (story-006 ข้อ 7, story-007) | `OnEnable`, `OnDisable`, `OnContinue` | `fight`, `state` | 40 |
| [CutsceneData.cs](#cutscenedatacs) | ภาพนิ่งหนึ่งภาพของคัตซีน: พื้นหลัง รูปตัวละคร (ไม่บังคับ) และข้อความหนึ่งบรรทัด |  | `background`, `backgroundColor`, `portrait`, `portraitRight`, `portraitOverPicture`, `speaker`, `flash`, `shake` … | 58 |
| [CutscenePlayer.cs](#cutsceneplayercs) | เล่นคัตซีนที่ `GameModeState.PendingCutscene` ระบุ: ทีละภาพ พิมพ์ข้อความทีละตัว คลิก แตะ Space หรือ Enter เพื่อพิมพ์ให้จบหรือไปต่อ ปุ่ม Skip ข้ามไปท้าย ตอนจบจะเซฟฉากจบ (และธงบอสลับหลังฉากจบจริง) แล้วโหลดฉากถัดไปหรือโชว์หน้า Story Complete (story-006 ข้อ 3, 6-1 | `Finish` | `state`, `progress`, `cutscenes`, `strings`, `background`, `backgroundRect`, `portraitLeft`, `portraitRight` … | 229 |
| [FrontEndStrings.cs](#frontendstringscs) | ข้อความที่ผู้เล่นเห็นในหน้า Title, เลือกโหมด, Option, เลือกด่าน, คัตซีน และ Story Complete (ภาษาอังกฤษ แก้ใน asset ไม่ใช่ในโค้ด) |  | `modeTitle`, `storyModeLabel`, `stageModeLabel`, `stageLockedText`, `optionTitle`, `volumeAllLabel`, `volumeMusicLabel`, `volumeSfxLabel` … | 65 |
| [GameModeState.cs](#gamemodestatecs) | รอบการเล่นนี้เริ่มจากหน้า Title แบบไหน | `SetSecretStars`, `AddRunShard`, `BeginStory`, `BeginFreeplay`, `SetCutscene`, `AddMapResult` | `titleScene`, `cutsceneScene`, `shopScene`, `levelSelectScene`, `bossScene`, `Mode`, `IsFreeplay`, `PendingCutscene` … | 136 |
| [StoryModeController.cs](#storymodecontrollercs) | ในฉากร้าน โหมด Story: หลังลูกค้าคนที่สี่ออกไป ลุงจอห์นเดินมาที่เคาน์เตอร์และพูดในกล่องข้อความ แล้วเลือกฉากจบจากจำนวน Shard (ครบสี่: ทางลับไปสู้ Tempest, ไม่ครบ: ฉากจบปกติ) แล้วโหลดฉาก Cutscene (story-006 ข้อ 4, 6, 7) | `OnEnable`, `OnDisable`, `OnArrived`, `OnAdvanced`, `OnDayEnded`, `EndOfDay` | `flow`, `state`, `progress`, `strings`, `customers`, `dialog`, `uncleJohn`, `shardsForTrueEnding` … | 83 |

## รายละเอียดแต่ละ script

### BossFlowExit.cs

- **class `BossFlowExit`** — ในสนาม Tempest: หลัง "Boss Sealed" แล้วกด Continue โหมด Story จะเล่นคัตซีนฉากจบจริง ส่วน Freeplay (บอสลับ) กลับไปหน้าเลือกด่านโดยไม่มีฉากจบ (story-006 ข้อ 7, story-007)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `fight` | `BossFightController` | - | ตัวคุมการสู้บอส |
| `state` | `GameModeState` | - | สถานะโหมดเกม |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `OnEnable` | private | ตอนเปิดใช้ |
| `OnDisable` | private | ตอนปิด |
| `OnContinue` | private | เมื่อผู้เล่นกด Continue |

**เงื่อนไขที่ใช้ในการทำงาน**

- ฟังปุ่ม Continue
- เลิกฟังปุ่ม Continue
- ไม่มีสถานะก็ไม่ทำอะไร
- Freeplay กลับหน้าเลือกด่าน
- โหลดฉากถัดไป

### CutsceneData.cs

- **class `CutsceneSlide`** — ภาพนิ่งหนึ่งภาพของคัตซีน: พื้นหลัง รูปตัวละคร (ไม่บังคับ) และข้อความหนึ่งบรรทัด
- **enum `CutsceneNext`** — สิ่งที่เกิดหลังสไลด์สุดท้าย
- **class `CutsceneData`** — คัตซีนในรูปข้อมูล: ภาพนิ่งพร้อมข้อความ สิ่งที่ต้องเซฟตอนจบ และที่ที่จะไปต่อ แก้ใน Inspector ฉาก Cutscene จะเล่นอันที่ `GameModeState.PendingCutscene` ระบุ (story-006 ข้อ 3, 6, 7)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `background` | `Sprite` | - | รูปพื้นหลัง |
| `backgroundColor` | `Color` | `new Color(0.55f, 0.75f, 0.95f)` | สีพื้นหลังเมื่อไม่มีรูป |
| `portrait` | `Sprite` | - | รูปตัวละครข้างกล่องข้อความ |
| `portraitRight` | `bool` | - | วางรูปตัวละครทางขวา |
| `portraitOverPicture` | `bool` | - | โชว์รูปตัวละครทับภาพ CGI |
| `speaker` | `string` | `""` | ชื่อคนพูด |
| `flash` | `bool` | - | แฟลชฟ้าแลบตอนขึ้นสไลด์ |
| `shake` | `bool` | - | ภาพสั่นระหว่างแสดง |
| `bigCentredText` | `bool` | - | ตัวหนังสือใหญ่กลางจอดำ |
| `id` | `CutsceneId` | - | รหัสคัตซีน |
| `slides` | `CutsceneSlide[]` | `Array.Empty<CutsceneSlide>()` | สไลด์ทั้งหมด |
| `recordsEnding` | `bool` | - | จบแล้วบันทึกฉากจบไหม |
| `ending` | `EndingKind` | `EndingKind.Normal` | ฉากจบที่จะบันทึก |
| `next` | `CutsceneNext` | `CutsceneNext.Shop` | ไปไหนต่อหลังจบ |

### CutscenePlayer.cs

- **class `CutscenePlayer`** — เล่นคัตซีนที่ `GameModeState.PendingCutscene` ระบุ: ทีละภาพ พิมพ์ข้อความทีละตัว คลิก แตะ Space หรือ Enter เพื่อพิมพ์ให้จบหรือไปต่อ ปุ่ม Skip ข้ามไปท้าย ตอนจบจะเซฟฉากจบ (และธงบอสลับหลังฉากจบจริง) แล้วโหลดฉากถัดไปหรือโชว์หน้า Story Complete (story-006 ข้อ 3, 6-10)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `state` | `GameModeState` | - | สถานะโหมดเกม |
| `progress` | `ProgressService` | - | ข้อมูลเซฟ |
| `cutscenes` | `CutsceneData[]` | - | คัตซีนทั้งหมด |
| `strings` | `FrontEndStrings` | - | ข้อความในเกม |
| `background` | `Image` | - | รูปพื้นหลัง |
| `backgroundRect` | `RectTransform` | - | ตำแหน่งพื้นหลัง (ใช้ตอนสั่น) |
| `portraitLeft` | `Image` | - | รูปตัวละครฝั่งซ้าย |
| `portraitRight` | `Image` | - | รูปตัวละครฝั่งขวา |
| `textBox` | `GameObject` | - | กล่องข้อความ |
| `speakerText` | `Text` | - | ชื่อคนพูด |
| `bodyText` | `Text` | - | ข้อความในกล่อง |
| `bigText` | `Text` | - | ตัวหนังสือใหญ่กลางจอ |
| `continueHint` | `Text` | - | คำใบ้แตะเพื่อไปต่อ |
| `flash` | `Image` | - | ภาพแฟลชฟ้าแลบ |
| `skipButton` | `Button` | - | ปุ่มข้าม |
| `skipLabel` | `Text` | - | ข้อความปุ่มข้าม |
| `completeRoot` | `GameObject` | - | แผงหน้าจบเนื้อเรื่อง |
| `completeTitle` | `Text` | - | หัวข้อหน้าจบ |
| `starsText` | `Text` | - | ข้อความดาว |
| `timeText` | `Text` | - | ข้อความเวลา |
| `secretStarsText` | `Text` | - | ข้อความดาวลับ |
| `menuButton` | `Button` | - | ปุ่มกลับเมนู |
| `menuLabel` | `Text` | - | ข้อความปุ่มเมนู |
| `lettersPerSecond` | `float` | `45f` | พิมพ์กี่ตัวต่อวินาที |
| `flashSeconds` | `float` | `0.5f` | แฟลชจางกี่วินาที |
| `shakeAmount` | `float` | `10f` | แรงสั่นของภาพ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Start` | private | ตอนเริ่มฉาก |
| `Find` | private | หาคัตซีนตามรหัส |
| `Update` | private | เรียกทุกเฟรม |
| `AdvancePressed` | private | เช็กว่ากดไปต่อไหม |
| `Show` | private | แสดงสไลด์ที่ i |
| `SetBody` | private | ใส่ข้อความของสไลด์ |
| `SetPortrait` | private | ตั้งรูปตัวละคร |
| `Finish` | public | จบคัตซีน (สไลด์สุดท้ายหรือ Skip): เซฟฉากจบ แล้วไปต่อ |
| `ShowComplete` | private | แสดงหน้า Story Complete |
| `GoToTitle` | private | กลับหน้าแรก |
| `Load` | private | โหลดฉาก |

**เงื่อนไขที่ใช้ในการทำงาน**

- ซ่อนหน้าจบไว้ก่อน
- แฟลชเริ่มแบบใส
- ปุ่มข้าม: เสียงข้ามแล้วจบ
- ปุ่มเมนูกลับหน้าแรก
- มีชุดข้อความ
- ใส่ข้อความปุ่มข้าม
- ใส่คำใบ้ไปต่อ
- ใส่ข้อความปุ่มเมนู
- ใส่หัวข้อหน้าจบ
- ไม่มีคัตซีนให้เล่น
- ไม่มีรายการก็ไม่เจอ
- จบแล้วหรือไม่มีข้อมูลก็ไม่ทำอะไร
- ยังพิมพ์ไม่ครบ
- โชว์คำใบ้เมื่อพิมพ์ครบ
- แฟลชยังไม่จางหมด
- มีพื้นหลังให้สั่น
- ผู้เล่นกดไปต่อ
- ไปสไลด์ถัดไป
- กด Space หรือ Enter
- ไม่ได้คลิกหรือแตะ
- เสียงพลิกหน้าเมื่อเปลี่ยนภาพคัตซีน
- มีพื้นหลัง
- โชว์กล่องข้อความถ้าไม่ใช่ตัวใหญ่
- โชว์ตัวใหญ่ถ้าสไลด์สั่ง
- มีช่องชื่อคนพูด
- … และอีก 18 เงื่อนไข (ดูในโค้ดด้านล่าง)

### FrontEndStrings.cs

- **class `FrontEndStrings`** — ข้อความที่ผู้เล่นเห็นในหน้า Title, เลือกโหมด, Option, เลือกด่าน, คัตซีน และ Story Complete (ภาษาอังกฤษ แก้ใน asset ไม่ใช่ในโค้ด)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `modeTitle` | `string` | `"Choose a mode"` | หัวข้อหน้าเลือกโหมด |
| `storyModeLabel` | `string` | `"Story Mode"` | ปุ่มโหมดเนื้อเรื่อง |
| `stageModeLabel` | `string` | `"Stage"` | ปุ่มโหมดเลือกด่าน |
| `stageLockedText` | `string` | `"Unlocks after you clear Story Mode"` | ข้อความตอนโหมดด่านยังล็อก |
| `optionTitle` | `string` | `"Options"` | หัวข้อหน้าตั้งค่า |
| `volumeAllLabel` | `string` | `"All"` | ป้ายเสียงรวม |
| `volumeMusicLabel` | `string` | `"Music"` | ป้ายเสียงเพลง |
| `volumeSfxLabel` | `string` | `"SFX"` | ป้ายเสียงเอฟเฟกต์ |
| `backLabel` | `string` | `"Back"` | ปุ่มย้อนกลับ |
| `quitLabel` | `string` | `"Quit"` | ปุ่มออกเกม |
| `resetLabel` | `string` | `"Reset Data"` | ปุ่มล้างข้อมูลเกมทั้งหมด |
| `resetConfirmTitle` | `string` | `"Reset all data?"` | หัวข้อ Popup ยืนยัน |
| `resetYesLabel` | `string` | `"Reset"` | ปุ่มยืนยันล้าง |
| `resetNoLabel` | `string` | `"Cancel"` | ปุ่มยกเลิก |
| `levelSelectTitle` | `string` | `"Choose a stage"` | หัวข้อหน้าเลือกด่าน |
| `secretLockedLabel` | `string` | `"???"` | ชื่อบอสลับตอนยังล็อก |
| `secretUnlockedLabel` | `string` | `"Secret Boss"` | ชื่อบอสลับตอนปลดล็อก |
| `secretLockedHint` | `string` | `"Get the Secret Ending to unlock"` | คำใบ้ปลดล็อกบอสลับ |
| `startLabel` | `string` | `"Start"` | ปุ่มเริ่ม |
| `shardLabel` | `string` | `"Shard"` | ป้าย Shard |
| `starTimeFormat` | `string` | `"{0}  under {1}"` | รูปแบบบรรทัดดาวกับเวลา |
| `anyFinishText` | `string` | `"any finish"` | ข้อความ "จบแบบไหนก็ได้" |
| `uncleName` | `string` | `"Uncle John"` | ชื่อลุง |
| `skipLabel` | `string` | `"Skip"` | ปุ่มข้าม |
| `continueHint` | `string` | `"Tap to continue"` | คำใบ้แตะเพื่อไปต่อ |
| `normalEndingCard` | `string` | `"Normal Ending"` | ป้ายฉากจบปกติ |
| `secretEndingCard` | `string` | `"Secret Ending"` | ป้ายฉากจบลับ |
| `storyCompleteTitle` | `string` | `"Story Complete!"` | หัวข้อหน้าจบเนื้อเรื่อง |
| `starsLabel` | `string` | `"Stars"` | ป้ายดาว |
| `timeLabel` | `string` | `"Time"` | ป้ายเวลา |
| `secretStarsLabel` | `string` | `"Secret Stars"` | ป้ายดาวลับ |
| `menuLabel` | `string` | `"Menu"` | ปุ่มเมนู |

### GameModeState.cs

- **enum `PlayMode`** — รอบการเล่นนี้เริ่มจากหน้า Title แบบไหน
- **enum `CutsceneId`** — คัตซีนที่ฉาก Cutscene จะเล่นต่อไป
- **class `GameModeState`** — สถานะรอบการเล่นข้ามฉาก: Story หรือ Freeplay, คัตซีนถัดไป และยอดรวมของวันสำหรับหน้า Story Complete เป็น asset ที่ฉากต่างๆ อ้างถึง (ไม่ใช่ singleton) เหมือน ShopSession (story-006, story-007)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `titleScene` | `string` | `"Title"` | ชื่อฉากหน้าแรก |
| `cutsceneScene` | `string` | `"Cutscene"` | ชื่อฉากคัตซีน |
| `shopScene` | `string` | `"Shop"` | ชื่อฉากร้าน |
| `levelSelectScene` | `string` | `"LevelSelect"` | ชื่อฉากเลือกด่าน |
| `bossScene` | `string` | `"Boss_Tempest"` | ชื่อฉากบอส |
| `Mode` | `PlayMode` | `> mode` | โหมดตอนนี้ |
| `IsFreeplay` | `bool` | `> mode == PlayMode.Freeplay` | อยู่โหมดอิสระไหม |
| `PendingCutscene` | `CutsceneId` | `> pendingCutscene` | คัตซีนที่รอเล่น |
| `DayStars` | `int` | `> dayStars` | ดาวรวมของวัน |
| `DaySeconds` | `float` | `> daySeconds` | เวลารวมของวัน |
| `SecretStars` | `int` | `> secretStars` | ดาวลับรอบนี้ |
| `RunShardCount` | `int` | `> runShards.Count` | นับ Shard ของรอบนี้ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `SetSecretStars` | public | จำดาวลับจากการชนะ Tempest รอบนี้ (ไว้โชว์หน้า Story Complete) |
| `AddRunShard` | public | จำว่าเก็บ Shard ของแมพ `mapId` ได้ในรอบนี้ (Freeplay ไม่นับ) |
| `OnEnable` | private | ตอน asset ถูกเปิดใช้ |
| `OnDisable` | private | ตอน asset ถูกปิด |
| `OnPlayModeStateChanged` | private | เมื่อสถานะ Play เปลี่ยน |
| `BeginStory` | public | เริ่มโหมด Story: ล้างยอดของวัน และตั้งคัตซีนเปิดเรื่องเป็นอันถัดไป |
| `BeginFreeplay` | public | เริ่มโหมด Stage (Freeplay) |
| `SetCutscene` | public | ตั้งคัตซีนที่ฉาก Cutscene จะเล่นต่อไป |
| `AddMapResult` | public | บวกผลแมพที่ผ่านเข้ายอดของวัน (Freeplay ไม่นับ) |
| `ResetDay` | private | ล้างยอดของวัน |

**เงื่อนไขที่ใช้ในการทำงาน**

- กด Play ใหม่ก็รีเซ็ตเป็น Story
- ไม่ใช่ Story ไม่นับ
- บวกเวลาถ้ามากกว่า 0

### StoryModeController.cs

- **class `StoryModeController`** — ในฉากร้าน โหมด Story: หลังลูกค้าคนที่สี่ออกไป ลุงจอห์นเดินมาที่เคาน์เตอร์และพูดในกล่องข้อความ แล้วเลือกฉากจบจากจำนวน Shard (ครบสี่: ทางลับไปสู้ Tempest, ไม่ครบ: ฉากจบปกติ) แล้วโหลดฉาก Cutscene (story-006 ข้อ 4, 6, 7)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `flow` | `ShopFlowController` | - | ตัวคุมลำดับร้าน |
| `state` | `GameModeState` | - | สถานะโหมดเกม |
| `progress` | `ProgressService` | - | ข้อมูลเซฟ |
| `strings` | `FrontEndStrings` | - | ข้อความในเกม |
| `customers` | `CustomerController` | - | ตัวคุมลูกค้า |
| `dialog` | `DialogBox` | - | กล่องข้อความ |
| `uncleJohn` | `CustomerData` | - | ข้อมูลลุงจอห์นแบบลูกค้า |
| `shardsForTrueEnding` | `int` | `4` | Shard ที่ต้องมีเพื่อฉากจบลับ |
| `delaySeconds` | `float` | `1.0f` | รอกี่วินาทีก่อนลุงเข้า |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `OnEnable` | private | ตอนเปิดใช้ |
| `OnDisable` | private | ตอนปิด |
| `OnArrived` | private | จดว่าลุงมาถึงแล้ว |
| `OnAdvanced` | private | จดว่ากดข้ามแล้ว |
| `OnDayEnded` | private | เมื่อจบวัน |
| `EndOfDay` | private | ลำดับตอนจบวัน |

**เงื่อนไขที่ใช้ในการทำงาน**

- ฟังตอนจบวัน
- ฟังตอนลูกค้ามาถึง
- ฟังตอนกดข้ามบทพูด
- เลิกฟังจบวัน
- เลิกฟังลูกค้ามาถึง
- เลิกฟังกดข้ามบทพูด
- เริ่มแล้ว ไม่มีสถานะ หรือ Freeplay ก็ข้าม
- มีลุงจอห์นให้เดินเข้ามา
- รอจนมาถึง ไม่เกิน 5 วินาที
- มีบทพูดของลุง
- รอผู้เล่นกดข้าม
- โหลดฉากคัตซีน

## โค้ดทั้งหมด

โค้ดเต็มของทุก script ในโฟลเดอร์นี้ ทุกบรรทัดมีคำอธิบายภาษาไทยท้ายบรรทัด (`// ...`)

<details>
<summary><b>BossFlowExit.cs</b> (40 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.SceneManagement; // ใช้โหลดฉาก
using WeatherForSale.Boss; // ใช้ BossFightController

namespace WeatherForSale.Story // กลุ่มโค้ดโหมดเนื้อเรื่อง
{
    /// <summary>
    /// ในสนาม Tempest: หลัง "Boss Sealed" แล้วกด Continue โหมด Story จะเล่นคัตซีนฉากจบจริง
    /// ส่วน Freeplay (บอสลับ) กลับไปหน้าเลือกด่านโดยไม่มีฉากจบ (story-006 ข้อ 7, story-007)
    /// </summary>
    public sealed class BossFlowExit : MonoBehaviour // ตัวพาออกจากฉากบอส
    {
        [SerializeField] private BossFightController fight; // ตัวคุมการสู้บอส
        [SerializeField] private GameModeState state; // สถานะโหมดเกม

        private void OnEnable() // ตอนเปิดใช้
        {
            if (fight != null) fight.ContinueRequested += OnContinue; // ฟังปุ่ม Continue
        }

        private void OnDisable() // ตอนปิด
        {
            if (fight != null) fight.ContinueRequested -= OnContinue; // เลิกฟังปุ่ม Continue
        }

        private void OnContinue() // เมื่อผู้เล่นกด Continue
        {
            if (state == null) return; // ไม่มีสถานะก็ไม่ทำอะไร
            string scene = state.cutsceneScene; // ปกติไปฉากคัตซีน
            if (state.IsFreeplay) scene = state.levelSelectScene; // Freeplay กลับหน้าเลือกด่าน
            else // โหมด Story
            {
                state.SetSecretStars(fight != null ? fight.SecretStars : 0); // จำดาวลับไว้โชว์หน้า Story Complete
                state.SetCutscene(CutsceneId.TrueEnding); // ตั้งให้เล่นฉากจบจริง
            }
            if (Application.CanStreamedLevelBeLoaded(scene)) SceneManager.LoadScene(scene); // โหลดฉากถัดไป
            else Debug.LogWarning("[BossFlowExit] Scene '" + scene + "' is not in Build Settings."); // เตือนถ้าฉากไม่อยู่ใน Build
        }
    }
}
```

</details>

<details>
<summary><b>CutsceneData.cs</b> (58 บรรทัด)</summary>

```csharp
using System; // ใช้ [Serializable] และ Array
using UnityEngine; // ใช้ ScriptableObject, Sprite
using WeatherForSale.Progress; // ใช้ EndingKind

namespace WeatherForSale.Story // กลุ่มโค้ดโหมดเนื้อเรื่อง
{
    /// <summary>ภาพนิ่งหนึ่งภาพของคัตซีน: พื้นหลัง รูปตัวละคร (ไม่บังคับ) และข้อความหนึ่งบรรทัด</summary>
    [Serializable] // ให้ Unity เซฟใน asset ได้
    public sealed class CutsceneSlide // สไลด์หนึ่งภาพของคัตซีน
    {
        [Tooltip("Background picture; when empty the background colour fills the screen.")] // คำอธิบายใน Inspector
        public Sprite background; // รูปพื้นหลัง
        public Color backgroundColor = new Color(0.55f, 0.75f, 0.95f); // สีพื้นหลังเมื่อไม่มีรูป
        [Tooltip("Character shown beside the text box (optional).")] // คำอธิบายใน Inspector
        public Sprite portrait; // รูปตัวละครข้างกล่องข้อความ
        [Tooltip("Show the portrait on the right instead of the left.")] // คำอธิบายใน Inspector
        public bool portraitRight; // วางรูปตัวละครทางขวา
        [Tooltip("Keep the portrait over the CGI picture: tick it when the speaker is not drawn in the picture.")] // คำอธิบายใน Inspector
        public bool portraitOverPicture; // โชว์รูปตัวละครทับภาพ CGI
        [Tooltip("Speaker name above the text; empty for narration.")] // คำอธิบายใน Inspector
        public string speaker = ""; // ชื่อคนพูด
        [TextArea(2, 4)] public string text = ""; // ข้อความของสไลด์
        [Tooltip("A white lightning flash when the slide appears.")] // คำอธิบายใน Inspector
        public bool flash; // แฟลชฟ้าแลบตอนขึ้นสไลด์
        [Tooltip("The picture shakes while the slide shows (storm, wind).")] // คำอธิบายใน Inspector
        public bool shake; // ภาพสั่นระหว่างแสดง
        [Tooltip("Text in large white letters on black, centred, with no text box (the Normal Ending message).")] // คำอธิบายใน Inspector
        public bool bigCentredText; // ตัวหนังสือใหญ่กลางจอดำ
    }

    /// <summary>สิ่งที่เกิดหลังสไลด์สุดท้าย</summary>
    public enum CutsceneNext // ไปไหนต่อหลังคัตซีน
    {
        /// <summary>โหลดร้าน (เริ่มหรือต่อวันในโหมด Story)</summary>
        Shop, // ไปร้าน
        /// <summary>โหลดสนามบอส Tempest</summary>
        Boss, // ไปสู้บอส
        /// <summary>กลับหน้า Title</summary>
        Title, // กลับหน้าแรก
        /// <summary>แสดงหน้า Story Complete (ดาว เวลา เมนู)</summary>
        CompleteScreen, // ไปหน้าจบเนื้อเรื่อง
    }

    /// <summary>
    /// คัตซีนในรูปข้อมูล: ภาพนิ่งพร้อมข้อความ สิ่งที่ต้องเซฟตอนจบ และที่ที่จะไปต่อ แก้ใน Inspector
    /// ฉาก Cutscene จะเล่นอันที่ <see cref="GameModeState.PendingCutscene"/> ระบุ (story-006 ข้อ 3, 6, 7)
    /// </summary>
    [CreateAssetMenu(menuName = "Weather For Sale/Cutscene", fileName = "Cutscene")] // เมนูสร้าง asset
    public sealed class CutsceneData : ScriptableObject // ข้อมูลคัตซีนหนึ่งเรื่อง
    {
        public CutsceneId id; // รหัสคัตซีน
        public CutsceneSlide[] slides = Array.Empty<CutsceneSlide>(); // สไลด์ทั้งหมด
        [Tooltip("Ending saved to the player's progress when this cutscene finishes (or is skipped); None for others.")] // คำอธิบายใน Inspector
        public bool recordsEnding; // จบแล้วบันทึกฉากจบไหม
        public EndingKind ending = EndingKind.Normal; // ฉากจบที่จะบันทึก
        public CutsceneNext next = CutsceneNext.Shop; // ไปไหนต่อหลังจบ
    }
}
```

</details>

<details>
<summary><b>CutscenePlayer.cs</b> (229 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.InputSystem; // ใช้ Keyboard และ Pointer ของ Input System
using UnityEngine.SceneManagement; // ใช้โหลดฉาก
using UnityEngine.UI; // ใช้ Image, Text, Button
using WeatherForSale.Progress; // ใช้ ProgressService และ EndingKind

namespace WeatherForSale.Story // กลุ่มโค้ดโหมดเนื้อเรื่อง
{
    /// <summary>
    /// เล่นคัตซีนที่ <see cref="GameModeState.PendingCutscene"/> ระบุ: ทีละภาพ พิมพ์ข้อความทีละตัว
    /// คลิก แตะ Space หรือ Enter เพื่อพิมพ์ให้จบหรือไปต่อ ปุ่ม Skip ข้ามไปท้าย ตอนจบจะเซฟฉากจบ
    /// (และธงบอสลับหลังฉากจบจริง) แล้วโหลดฉากถัดไปหรือโชว์หน้า Story Complete (story-006 ข้อ 3, 6-10)
    /// </summary>
    public sealed class CutscenePlayer : MonoBehaviour // ตัวเล่นคัตซีน
    {
        [SerializeField] private GameModeState state; // สถานะโหมดเกม
        [SerializeField] private ProgressService progress; // ข้อมูลเซฟ
        [SerializeField, Tooltip("Every cutscene; the one whose id matches the pending cutscene plays.")] // คำอธิบายใน Inspector
        private CutsceneData[] cutscenes; // คัตซีนทั้งหมด
        [SerializeField] private FrontEndStrings strings; // ข้อความในเกม

        [Header("Slide")] // หัวข้อ: ส่วนประกอบสไลด์
        [SerializeField] private Image background; // รูปพื้นหลัง
        [SerializeField] private RectTransform backgroundRect; // ตำแหน่งพื้นหลัง (ใช้ตอนสั่น)
        [SerializeField] private Image portraitLeft; // รูปตัวละครฝั่งซ้าย
        [SerializeField] private Image portraitRight; // รูปตัวละครฝั่งขวา
        [SerializeField] private GameObject textBox; // กล่องข้อความ
        [SerializeField] private Text speakerText; // ชื่อคนพูด
        [SerializeField] private Text bodyText; // ข้อความในกล่อง
        [SerializeField] private Text bigText; // ตัวหนังสือใหญ่กลางจอ
        [SerializeField] private Text continueHint; // คำใบ้แตะเพื่อไปต่อ
        [SerializeField] private Image flash; // ภาพแฟลชฟ้าแลบ
        [SerializeField] private Button skipButton; // ปุ่มข้าม
        [SerializeField] private Text skipLabel; // ข้อความปุ่มข้าม

        [Header("Story Complete")] // หัวข้อ: หน้าจบเนื้อเรื่อง
        [SerializeField] private GameObject completeRoot; // แผงหน้าจบเนื้อเรื่อง
        [SerializeField] private Text completeTitle; // หัวข้อหน้าจบ
        [SerializeField] private Text starsText; // ข้อความดาว
        [SerializeField] private Text timeText; // ข้อความเวลา
        [SerializeField, Tooltip("Secret stars from the Tempest fight, out of 3.")] private Text secretStarsText; // ข้อความดาวลับ
        [SerializeField] private Button menuButton; // ปุ่มกลับเมนู
        [SerializeField] private Text menuLabel; // ข้อความปุ่มเมนู

        [Header("Feel")] // หัวข้อ: ความรู้สึกตอนเล่น
        [SerializeField, Min(1f), Tooltip("Letters typed per second.")] private float lettersPerSecond = 45f; // พิมพ์กี่ตัวต่อวินาที
        [SerializeField, Min(0.05f), Tooltip("Seconds the lightning flash takes to fade.")] private float flashSeconds = 0.5f; // แฟลชจางกี่วินาที
        [SerializeField, Min(0f), Tooltip("Picture shake strength on stormy slides, canvas units.")] private float shakeAmount = 10f; // แรงสั่นของภาพ

        private CutsceneData data; // คัตซีนที่กำลังเล่น
        private int index = -1; // สไลด์ปัจจุบัน
        private float typed; // จำนวนตัวอักษรที่พิมพ์แล้ว
        private float flashLeft; // เวลาแฟลชที่เหลือ
        private bool finished; // จบคัตซีนแล้วหรือยัง
        private bool loading; // กำลังโหลดฉากอยู่ไหม

        private void Start() // ตอนเริ่มฉาก
        {
            data = Find(state != null ? state.PendingCutscene : CutsceneId.Opening); // หาคัตซีนที่ต้องเล่น
            if (completeRoot != null) completeRoot.SetActive(false); // ซ่อนหน้าจบไว้ก่อน
            if (flash != null) flash.color = new Color(1f, 1f, 1f, 0f); // แฟลชเริ่มแบบใส
            if (skipButton != null) skipButton.onClick.AddListener(() => { WeatherForSale.Audio.GameAudio.PlaySkip(); Finish(); }); // ปุ่มข้าม: เสียงข้ามแล้วจบ
            if (menuButton != null) menuButton.onClick.AddListener(GoToTitle); // ปุ่มเมนูกลับหน้าแรก
            if (strings != null) // มีชุดข้อความ
            {
                if (skipLabel != null) skipLabel.text = strings.skipLabel; // ใส่ข้อความปุ่มข้าม
                if (continueHint != null) continueHint.text = strings.continueHint; // ใส่คำใบ้ไปต่อ
                if (menuLabel != null) menuLabel.text = strings.menuLabel; // ใส่ข้อความปุ่มเมนู
                if (completeTitle != null) completeTitle.text = strings.storyCompleteTitle; // ใส่หัวข้อหน้าจบ
            }
            if (data == null || data.slides == null || data.slides.Length == 0) // ไม่มีคัตซีนให้เล่น
            {
                Debug.LogWarning("[CutscenePlayer] No cutscene for " + (state != null ? state.PendingCutscene.ToString() : "?") + "; skipping."); // เตือนว่าไม่มีคัตซีน
                Finish(); // ข้ามไปจบเลย
                return; // จบ
            }
            Show(0); // เริ่มสไลด์แรก
        }

        private CutsceneData Find(CutsceneId id) // หาคัตซีนตามรหัส
        {
            if (cutscenes == null) return null; // ไม่มีรายการก็ไม่เจอ
            foreach (CutsceneData c in cutscenes) if (c != null && c.id == id) return c; // เจออันที่รหัสตรง
            return null; // ไม่เจอ
        }

        private void Update() // เรียกทุกเฟรม
        {
            if (finished || data == null) return; // จบแล้วหรือไม่มีข้อมูลก็ไม่ทำอะไร
            CutsceneSlide slide = data.slides[index]; // สไลด์ปัจจุบัน
            string full = slide.text ?? ""; // ข้อความเต็มของสไลด์

            if (typed < full.Length) // ยังพิมพ์ไม่ครบ
            {
                typed = Mathf.Min(full.Length, typed + lettersPerSecond * Time.deltaTime); // พิมพ์เพิ่มตามเวลา
                SetBody(slide, full.Substring(0, Mathf.FloorToInt(typed))); // โชว์ส่วนที่พิมพ์แล้ว
            }
            if (continueHint != null) continueHint.enabled = typed >= full.Length; // โชว์คำใบ้เมื่อพิมพ์ครบ

            if (flash != null && flashLeft > 0f) // แฟลชยังไม่จางหมด
            {
                flashLeft -= Time.deltaTime; // ลดเวลาแฟลช
                flash.color = new Color(1f, 1f, 1f, Mathf.Clamp01(flashLeft / flashSeconds) * 0.9f); // ค่อยๆ จางลง
            }
            if (backgroundRect != null) // มีพื้นหลังให้สั่น
            {
                backgroundRect.anchoredPosition = slide.shake && slide.background == null // สั่นเฉพาะสไลด์สีล้วน ภาพ CGI นิ่ง
                    ? new Vector2(Mathf.Sin(Time.time * 41f), Mathf.Cos(Time.time * 37f)) * shakeAmount // ตำแหน่งสั่นไปมา
                    : Vector2.zero; // ไม่สั่นก็อยู่กลาง
            }

            if (AdvancePressed()) // ผู้เล่นกดไปต่อ
            {
                WeatherForSale.Audio.GameAudio.PlayDialog(); // เสียงกดไปต่อ
                if (typed < full.Length) // ยังพิมพ์ไม่ครบ
                {
                    typed = full.Length; // ข้ามไปพิมพ์ครบ
                    SetBody(slide, full); // โชว์ข้อความเต็ม
                }
                else if (index + 1 < data.slides.Length) Show(index + 1); // ไปสไลด์ถัดไป
                else Finish(); // สไลด์สุดท้ายแล้วก็จบ
            }
        }

        private bool AdvancePressed() // เช็กว่ากดไปต่อไหม
        {
            Keyboard k = Keyboard.current; // คีย์บอร์ด
            if (k != null && (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame)) return true; // กด Space หรือ Enter
            Pointer p = Pointer.current; // เมาส์หรือนิ้ว
            if (p == null || !p.press.wasPressedThisFrame) return false; // ไม่ได้คลิกหรือแตะ
            var skipRect = skipButton != null ? skipButton.transform as RectTransform : null; // พื้นที่ปุ่มข้าม
            return skipRect == null || !skipButton.gameObject.activeInHierarchy // ไม่มีปุ่มข้าม หรือปุ่มซ่อนอยู่
                   || !RectTransformUtility.RectangleContainsScreenPoint(skipRect, p.position.ReadValue(), null); // หรือไม่ได้กดโดนปุ่มข้าม
        }

        private void Show(int i) // แสดงสไลด์ที่ i
        {
            if (i > 0) WeatherForSale.Audio.GameAudio.PlayPage(); // เสียงพลิกหน้าเมื่อเปลี่ยนภาพคัตซีน
            index = i; // จำสไลด์ปัจจุบัน
            typed = 0f; // เริ่มพิมพ์ใหม่
            CutsceneSlide slide = data.slides[i]; // ข้อมูลสไลด์
            if (background != null) // มีพื้นหลัง
            {
                background.sprite = slide.background; // ใส่รูปพื้นหลัง
                background.color = slide.background != null ? Color.white : slide.backgroundColor; // มีรูปใช้สีขาว ไม่มีใช้สีพื้น
                background.preserveAspect = false; // ยืดเต็มจอ
            }
            Sprite portrait = slide.background == null || slide.portraitOverPicture ? slide.portrait : null; // รูปตัวละครโชว์เมื่อไม่มี CGI หรือสั่งให้ทับ
            SetPortrait(portraitLeft, !slide.portraitRight ? portrait : null); // ใส่รูปฝั่งซ้าย
            SetPortrait(portraitRight, slide.portraitRight ? portrait : null); // ใส่รูปฝั่งขวา
            if (textBox != null) textBox.SetActive(!slide.bigCentredText); // โชว์กล่องข้อความถ้าไม่ใช่ตัวใหญ่
            if (bigText != null) bigText.gameObject.SetActive(slide.bigCentredText); // โชว์ตัวใหญ่ถ้าสไลด์สั่ง
            if (speakerText != null) // มีช่องชื่อคนพูด
            {
                speakerText.text = slide.speaker ?? ""; // ใส่ชื่อคนพูด
                if (!string.IsNullOrEmpty(slide.speaker)) WeatherForSale.Audio.GameAudio.PlayVoice(slide.speaker); // เสียงพูดสั้นๆ ของตัวละคร
                speakerText.gameObject.SetActive(!string.IsNullOrEmpty(slide.speaker)); // ไม่มีชื่อก็ซ่อน
            }
            SetBody(slide, ""); // ล้างข้อความ
            if (slide.flash && flash != null) flashLeft = flashSeconds; // เริ่มแฟลชถ้าสไลด์สั่ง
        }

        private void SetBody(CutsceneSlide slide, string text) // ใส่ข้อความของสไลด์
        {
            if (slide.bigCentredText) { if (bigText != null) bigText.text = text; } // ใส่ในตัวหนังสือใหญ่
            else if (bodyText != null) bodyText.text = text; // ใส่ในกล่องข้อความ
        }

        private static void SetPortrait(Image image, Sprite sprite) // ตั้งรูปตัวละคร
        {
            if (image == null) return; // ไม่มีช่องรูปก็ข้าม
            image.sprite = sprite; // ใส่รูป
            image.preserveAspect = true; // รักษาสัดส่วนรูป
            image.gameObject.SetActive(sprite != null); // ไม่มีรูปก็ซ่อน
        }

        /// <summary>จบคัตซีน (สไลด์สุดท้ายหรือ Skip): เซฟฉากจบ แล้วไปต่อ</summary>
        public void Finish() // จบคัตซีน
        {
            if (finished) return; // จบไปแล้วไม่ทำซ้ำ
            finished = true; // จดว่าจบแล้ว
            if (skipButton != null) skipButton.gameObject.SetActive(false); // ซ่อนปุ่มข้าม
            if (data != null && data.recordsEnding && progress != null) // คัตซีนนี้ต้องบันทึกฉากจบ
            {
                progress.RecordEnding(data.ending); // บันทึกฉากจบ
                WeatherForSale.Audio.GameAudio.PlayEnding(); // เสียงฉากจบ
                if (data.ending == EndingKind.True) progress.SetSecretBossUnlocked(true); // ฉากจบจริงปลดล็อกบอสลับ
            }

            CutsceneNext next = data != null ? data.next : CutsceneNext.Shop; // ไปไหนต่อ
            switch (next) // แยกตามปลายทาง
            {
                case CutsceneNext.Shop: Load(state != null ? state.shopScene : "Shop"); break; // ไปร้าน
                case CutsceneNext.Boss: Load(state != null ? state.bossScene : "Boss_Tempest"); break; // ไปฉากบอส
                case CutsceneNext.Title: Load(state != null ? state.titleScene : "Title"); break; // กลับหน้าแรก
                case CutsceneNext.CompleteScreen: ShowComplete(); break; // โชว์หน้าจบเนื้อเรื่อง
            }
        }

        private void ShowComplete() // แสดงหน้า Story Complete
        {
            if (textBox != null) textBox.SetActive(false); // ซ่อนกล่องข้อความ
            if (bigText != null) bigText.gameObject.SetActive(false); // ซ่อนตัวหนังสือใหญ่
            SetPortrait(portraitLeft, null); // ซ่อนรูปซ้าย
            SetPortrait(portraitRight, null); // ซ่อนรูปขวา
            if (completeRoot == null) { GoToTitle(); return; } // ไม่มีหน้าจบก็กลับหน้าแรก
            completeRoot.SetActive(true); // โชว์หน้าจบ
            int stars = state != null ? state.DayStars : 0; // ดาวรวมของวัน
            float seconds = state != null ? state.DaySeconds : 0f; // เวลารวมของวัน
            if (starsText != null) starsText.text = stars + " / 12"; // โชว์ดาวจาก 12
            if (secretStarsText != null) secretStarsText.text = (state != null ? state.SecretStars : 0) + " / 3"; // โชว์ดาวลับจาก 3
            if (timeText != null) timeText.text = string.Format("{0:00}:{1:00}", Mathf.FloorToInt(seconds / 60f), Mathf.FloorToInt(seconds % 60f)); // โชว์เวลาแบบ นาที:วินาที
        }

        private void GoToTitle() => Load(state != null ? state.titleScene : "Title"); // กลับหน้าแรก

        private void Load(string scene) // โหลดฉาก
        {
            if (loading) return; // กำลังโหลดอยู่ไม่ซ้ำ
            if (!Application.CanStreamedLevelBeLoaded(scene)) // ฉากไม่อยู่ใน Build
            {
                Debug.LogWarning("[CutscenePlayer] Scene '" + scene + "' is not in Build Settings."); // เตือน
                return; // ไม่โหลด
            }
            loading = true; // จดว่ากำลังโหลด
            SceneManager.LoadScene(scene); // โหลดฉาก
        }
    }
}
```

</details>

<details>
<summary><b>FrontEndStrings.cs</b> (65 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ ScriptableObject

namespace WeatherForSale.Story // กลุ่มโค้ดโหมดเนื้อเรื่อง
{
    /// <summary>
    /// ข้อความที่ผู้เล่นเห็นในหน้า Title, เลือกโหมด, Option, เลือกด่าน, คัตซีน และ Story Complete
    /// (ภาษาอังกฤษ แก้ใน asset ไม่ใช่ในโค้ด)
    /// </summary>
    [CreateAssetMenu(menuName = "Weather For Sale/Front End Strings", fileName = "FrontEndStrings")] // เมนูสร้าง asset
    public sealed class FrontEndStrings : ScriptableObject // ชุดข้อความหน้าเมนู
    {
        [Header("Mode Select")] // หัวข้อ: หน้าเลือกโหมด
        public string modeTitle = "Choose a mode"; // หัวข้อหน้าเลือกโหมด
        public string storyModeLabel = "Story Mode"; // ปุ่มโหมดเนื้อเรื่อง
        public string stageModeLabel = "Stage"; // ปุ่มโหมดเลือกด่าน
        public string stageLockedText = "Unlocks after you clear Story Mode"; // ข้อความตอนโหมดด่านยังล็อก

        [Header("Option")] // หัวข้อ: หน้าตั้งค่า
        public string optionTitle = "Options"; // หัวข้อหน้าตั้งค่า
        public string volumeAllLabel = "All"; // ป้ายเสียงรวม
        public string volumeMusicLabel = "Music"; // ป้ายเสียงเพลง
        public string volumeSfxLabel = "SFX"; // ป้ายเสียงเอฟเฟกต์
        public string backLabel = "Back"; // ปุ่มย้อนกลับ
        public string quitLabel = "Quit"; // ปุ่มออกเกม
        public string resetLabel = "Reset Data"; // ปุ่มล้างข้อมูลเกมทั้งหมด
        public string resetConfirmTitle = "Reset all data?"; // หัวข้อ Popup ยืนยัน
        [TextArea(2, 4)] public string resetConfirmBody = "Stars, Shards, endings and achievements will be erased. This cannot be undone."; // ข้อความเตือนใน Popup
        public string resetYesLabel = "Reset"; // ปุ่มยืนยันล้าง
        public string resetNoLabel = "Cancel"; // ปุ่มยกเลิก

        [Header("Level Select")] // หัวข้อ: หน้าเลือกด่าน
        public string levelSelectTitle = "Choose a stage"; // หัวข้อหน้าเลือกด่าน
        public string secretLockedLabel = "???"; // ชื่อบอสลับตอนยังล็อก
        public string secretUnlockedLabel = "Secret Boss"; // ชื่อบอสลับตอนปลดล็อก
        public string secretLockedHint = "Get the Secret Ending to unlock"; // คำใบ้ปลดล็อกบอสลับ
        public string startLabel = "Start"; // ปุ่มเริ่ม
        public string shardLabel = "Shard"; // ป้าย Shard
        [Tooltip("Star time line: {0} = stars, {1} = time limit m:ss.")] // คำอธิบายใน Inspector
        public string starTimeFormat = "{0}  under {1}"; // รูปแบบบรรทัดดาวกับเวลา
        public string anyFinishText = "any finish"; // ข้อความ "จบแบบไหนก็ได้"

        [Header("Shop, end of the Story day")] // หัวข้อ: ร้านตอนจบวัน
        public string uncleName = "Uncle John"; // ชื่อลุง
        [TextArea(2, 3)] // ช่องพิมพ์หลายบรรทัด
        public string[] uncleReturnLines = // บทพูดของลุงตอนกลับมา
        {
            "I'm back, Sam! The whole way home, people kept stopping me to talk about my amazing nephew.", // บทพูดที่ 1
            "Four customers, four perfect bottles of weather, all in one day? Sam... you're a natural!", // บทพูดที่ 2
        };

        [Header("Cutscene")] // หัวข้อ: คัตซีน
        public string skipLabel = "Skip"; // ปุ่มข้าม
        public string continueHint = "Tap to continue"; // คำใบ้แตะเพื่อไปต่อ
        public string normalEndingCard = "Normal Ending"; // ป้ายฉากจบปกติ
        public string secretEndingCard = "Secret Ending"; // ป้ายฉากจบลับ

        [Header("Story Complete")] // หัวข้อ: หน้าจบเนื้อเรื่อง
        public string storyCompleteTitle = "Story Complete!"; // หัวข้อหน้าจบเนื้อเรื่อง
        public string starsLabel = "Stars"; // ป้ายดาว
        public string timeLabel = "Time"; // ป้ายเวลา
        public string secretStarsLabel = "Secret Stars"; // ป้ายดาวลับ
        [Tooltip("Title of the Tempest details panel on Level Select.")] public string secretBossTitle = "Tempest"; // หัวข้อแผงบอส Tempest
        public string menuLabel = "Menu"; // ปุ่มเมนู
    }
}
```

</details>

<details>
<summary><b>GameModeState.cs</b> (136 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ ScriptableObject
#if UNITY_EDITOR
using UnityEditor; // ใช้ EditorApplication ตอนอยู่ใน Editor
#endif

namespace WeatherForSale.Story // กลุ่มโค้ดโหมดเนื้อเรื่อง
{
    /// <summary>รอบการเล่นนี้เริ่มจากหน้า Title แบบไหน</summary>
    public enum PlayMode // โหมดการเล่น
    {
        /// <summary>โหมด Story: มีคัตซีน ลูกค้าสี่คน และฉากจบ</summary>
        Story, // โหมดเนื้อเรื่อง
        /// <summary>โหมด Stage (Freeplay): เลือกแมพเดียว (หรือบอสลับ) จากหน้าเลือกด่าน ไม่มีคัตซีน</summary>
        Freeplay, // โหมดเล่นอิสระ
    }

    /// <summary>คัตซีนที่ฉาก Cutscene จะเล่นต่อไป</summary>
    public enum CutsceneId // รหัสคัตซีน
    {
        /// <summary>แซมตื่น แต่งตัว เดินไปร้าน และเจอโน้ตของลุงจอห์น</summary>
        Opening, // คัตซีนเปิดเรื่อง
        /// <summary>ขายลูกค้าครบสี่คนแต่ Shard ไม่ครบ</summary>
        NormalEnding, // ฉากจบปกติ
        /// <summary>Shard ครบสี่: Tempest โผล่มาและ Shard กลายเป็นขวดสีม่วง</summary>
        TrueIntro, // เปิดทางฉากจบจริง
        /// <summary>หลังผนึก Tempest: ฟ้าใส สายรุ้ง แล้วไปหน้า Complete</summary>
        TrueEnding, // ฉากจบจริง
    }

    /// <summary>
    /// สถานะรอบการเล่นข้ามฉาก: Story หรือ Freeplay, คัตซีนถัดไป และยอดรวมของวันสำหรับหน้า Story Complete
    /// เป็น asset ที่ฉากต่างๆ อ้างถึง (ไม่ใช่ singleton) เหมือน ShopSession (story-006, story-007)
    /// </summary>
    [CreateAssetMenu(menuName = "Weather For Sale/Game Mode State", fileName = "GameModeState")] // เมนูสร้าง asset
    public sealed class GameModeState : ScriptableObject // สถานะโหมดเกม
    {
        [Header("Scene names (Build Settings)")] // หัวข้อ: ชื่อฉาก
        public string titleScene = "Title"; // ชื่อฉากหน้าแรก
        public string cutsceneScene = "Cutscene"; // ชื่อฉากคัตซีน
        public string shopScene = "Shop"; // ชื่อฉากร้าน
        public string levelSelectScene = "LevelSelect"; // ชื่อฉากเลือกด่าน
        public string bossScene = "Boss_Tempest"; // ชื่อฉากบอส

        [System.NonSerialized] private PlayMode mode = PlayMode.Story; // โหมดตอนนี้
        [System.NonSerialized] private CutsceneId pendingCutscene = CutsceneId.Opening; // คัตซีนที่รอเล่น
        [System.NonSerialized] private int dayStars; // ดาวรวมของวัน
        [System.NonSerialized] private float daySeconds; // เวลารวมของวัน
        [System.NonSerialized] private int secretStars; // ดาวลับจากบอส
        [System.NonSerialized] private readonly System.Collections.Generic.HashSet<string> runShards = new System.Collections.Generic.HashSet<string>(); // แมพที่เก็บ Shard ได้ในรอบ Story นี้

        /// <summary>Story หรือ Freeplay</summary>
        public PlayMode Mode => mode; // โหมดตอนนี้

        /// <summary>true ในโหมด Stage (Freeplay)</summary>
        public bool IsFreeplay => mode == PlayMode.Freeplay; // อยู่โหมดอิสระไหม

        /// <summary>คัตซีนที่ฉาก Cutscene จะเล่น</summary>
        public CutsceneId PendingCutscene => pendingCutscene; // คัตซีนที่รอเล่น

        /// <summary>ดาวที่ได้ตลอดวันในโหมด Story (0-12)</summary>
        public int DayStars => dayStars; // ดาวรวมของวัน

        /// <summary>วินาทีที่ใช้ตลอดวัน (ทุกแมพ obby และการดูด)</summary>
        public float DaySeconds => daySeconds; // เวลารวมของวัน

        /// <summary>ดาวลับ (0-3) จากการสู้ Tempest รอบนี้</summary>
        public int SecretStars => secretStars; // ดาวลับรอบนี้

        /// <summary>จำดาวลับจากการชนะ Tempest รอบนี้ (ไว้โชว์หน้า Story Complete)</summary>
        public void SetSecretStars(int stars) => secretStars = Mathf.Clamp(stars, 0, 3); // เก็บดาวลับ 0-3

        /// <summary>จำนวน Shard ที่เก็บได้ในรอบ Story นี้ (เริ่มใหม่เป็น 0 ทุกครั้งที่กด Start)</summary>
        public int RunShardCount => runShards.Count; // นับ Shard ของรอบนี้

        /// <summary>จำว่าเก็บ Shard ของแมพ <paramref name="mapId"/> ได้ในรอบนี้ (Freeplay ไม่นับ)</summary>
        public void AddRunShard(string mapId) { if (mode == PlayMode.Story && !string.IsNullOrEmpty(mapId)) runShards.Add(mapId); } // เพิ่ม Shard ของรอบ

        private void OnEnable() // ตอน asset ถูกเปิดใช้
        {
            hideFlags |= HideFlags.DontUnloadUnusedAsset; // เก็บสถานะไว้แม้ฉากที่โหลดไม่ได้อ้างถึง
            ResetDay(); // ล้างยอดของวัน
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged; // ถอดก่อนกันผูกซ้ำ
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged; // ฟังตอนกด Play
#endif
        }

        private void OnDisable() // ตอน asset ถูกปิด
        {
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged; // เลิกฟังตอนกด Play
#endif
        }

#if UNITY_EDITOR
        private void OnPlayModeStateChanged(PlayModeStateChange change) // เมื่อสถานะ Play เปลี่ยน
        {
            if (change == PlayModeStateChange.ExitingEditMode) BeginStory(); // กด Play ใหม่ก็รีเซ็ตเป็น Story
        }
#endif

        /// <summary>เริ่มโหมด Story: ล้างยอดของวัน และตั้งคัตซีนเปิดเรื่องเป็นอันถัดไป</summary>
        public void BeginStory() // เริ่มโหมดเนื้อเรื่อง
        {
            mode = PlayMode.Story; // ตั้งเป็นโหมด Story
            pendingCutscene = CutsceneId.Opening; // เล่นคัตซีนเปิดเรื่องก่อน
            ResetDay(); // ล้างยอดของวัน
        }

        /// <summary>เริ่มโหมด Stage (Freeplay)</summary>
        public void BeginFreeplay() // เริ่มโหมดอิสระ
        {
            mode = PlayMode.Freeplay; // ตั้งเป็นโหมดอิสระ
            ResetDay(); // ล้างยอดของวัน
        }

        /// <summary>ตั้งคัตซีนที่ฉาก Cutscene จะเล่นต่อไป</summary>
        public void SetCutscene(CutsceneId id) => pendingCutscene = id; // จำคัตซีนถัดไป

        /// <summary>บวกผลแมพที่ผ่านเข้ายอดของวัน (Freeplay ไม่นับ)</summary>
        public void AddMapResult(int stars, float seconds) // บันทึกผลแมพ
        {
            if (mode != PlayMode.Story) return; // ไม่ใช่ Story ไม่นับ
            dayStars += Mathf.Clamp(stars, 0, 3); // บวกดาว 0-3
            if (seconds > 0f) daySeconds += seconds; // บวกเวลาถ้ามากกว่า 0
        }

        private void ResetDay() // ล้างยอดของวัน
        {
            secretStars = 0; // ล้างดาวลับ
            runShards?.Clear(); // ล้าง Shard ของรอบ
            dayStars = 0; // ล้างดาว
            daySeconds = 0f; // ล้างเวลา
        }
    }
}
```

</details>

<details>
<summary><b>StoryModeController.cs</b> (83 บรรทัด)</summary>

```csharp
using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.SceneManagement; // ใช้โหลดฉาก
using WeatherForSale.Progress; // ใช้ ProgressService
using WeatherForSale.Shop; // ใช้ระบบร้าน ลูกค้า และกล่องข้อความ

namespace WeatherForSale.Story // กลุ่มโค้ดโหมดเนื้อเรื่อง
{
    /// <summary>
    /// ในฉากร้าน โหมด Story: หลังลูกค้าคนที่สี่ออกไป ลุงจอห์นเดินมาที่เคาน์เตอร์และพูดในกล่องข้อความ
    /// แล้วเลือกฉากจบจากจำนวน Shard (ครบสี่: ทางลับไปสู้ Tempest, ไม่ครบ: ฉากจบปกติ) แล้วโหลดฉาก Cutscene
    /// (story-006 ข้อ 4, 6, 7)
    /// </summary>
    public sealed class StoryModeController : MonoBehaviour // ตัวคุมตอนจบวันในโหมด Story
    {
        [SerializeField] private ShopFlowController flow; // ตัวคุมลำดับร้าน
        [SerializeField] private GameModeState state; // สถานะโหมดเกม
        [SerializeField] private ProgressService progress; // ข้อมูลเซฟ
        [SerializeField] private FrontEndStrings strings; // ข้อความในเกม
        [SerializeField] private CustomerController customers; // ตัวคุมลูกค้า
        [SerializeField] private DialogBox dialog; // กล่องข้อความ
        [SerializeField, Tooltip("Uncle John as a customer (model only; his lines are in FrontEndStrings).")] // คำอธิบายใน Inspector
        private CustomerData uncleJohn; // ข้อมูลลุงจอห์นแบบลูกค้า
        [SerializeField, Min(1), Tooltip("Shards needed for the Secret Ending (one per map).")] private int shardsForTrueEnding = 4; // Shard ที่ต้องมีเพื่อฉากจบลับ
        [SerializeField, Min(0f), Tooltip("Seconds of the empty shop before Uncle John walks in.")] private float delaySeconds = 1.0f; // รอกี่วินาทีก่อนลุงเข้า

        private bool started; // เริ่มตอนจบวันแล้วหรือยัง
        private bool arrived; // ลุงมาถึงเคาน์เตอร์แล้วหรือยัง
        private bool advanced; // ผู้เล่นกดข้ามบทพูดแล้วหรือยัง

        private void OnEnable() // ตอนเปิดใช้
        {
            if (flow != null) flow.DayEnded += OnDayEnded; // ฟังตอนจบวัน
            if (customers != null) customers.Arrived += OnArrived; // ฟังตอนลูกค้ามาถึง
            if (dialog != null) dialog.Advanced += OnAdvanced; // ฟังตอนกดข้ามบทพูด
        }

        private void OnDisable() // ตอนปิด
        {
            if (flow != null) flow.DayEnded -= OnDayEnded; // เลิกฟังจบวัน
            if (customers != null) customers.Arrived -= OnArrived; // เลิกฟังลูกค้ามาถึง
            if (dialog != null) dialog.Advanced -= OnAdvanced; // เลิกฟังกดข้ามบทพูด
        }

        private void OnArrived() => arrived = true; // จดว่าลุงมาถึงแล้ว
        private void OnAdvanced() => advanced = true; // จดว่ากดข้ามแล้ว

        private void OnDayEnded() // เมื่อจบวัน
        {
            if (started || state == null || state.IsFreeplay) return; // เริ่มแล้ว ไม่มีสถานะ หรือ Freeplay ก็ข้าม
            started = true; // จดว่าเริ่มแล้ว
            StartCoroutine(EndOfDay()); // เริ่มลำดับตอนจบวัน
        }

        private IEnumerator EndOfDay() // ลำดับตอนจบวัน
        {
            yield return new WaitForSeconds(delaySeconds); // รอร้านว่างสักพัก

            if (customers != null && uncleJohn != null) // มีลุงจอห์นให้เดินเข้ามา
            {
                arrived = false; // รีเซ็ตสถานะมาถึง
                customers.Arrive(uncleJohn); // ให้ลุงเดินมาที่เคาน์เตอร์
                float waited = 0f; // เวลาที่รอไปแล้ว
                while (!arrived && waited < 5f) { waited += Time.deltaTime; yield return null; } // รอจนมาถึง ไม่เกิน 5 วินาที
            }
            if (dialog != null && strings != null && strings.uncleReturnLines != null) // มีบทพูดของลุง
            {
                foreach (string line in strings.uncleReturnLines) // ไล่ทุกบทพูด
                {
                    advanced = false; // รีเซ็ตการกดข้าม
                    dialog.Show(strings.uncleName, line, true); // โชว์บทพูด
                    while (!advanced) yield return null; // รอผู้เล่นกดข้าม
                }
                dialog.Hide(); // ซ่อนกล่องข้อความ
            }

            int shards = state.RunShardCount; // จำนวน Shard ที่เก็บได้ในรอบนี้ (ไม่ใช้ของรอบก่อน)
            state.SetCutscene(shards >= shardsForTrueEnding ? CutsceneId.TrueIntro : CutsceneId.NormalEnding); // ครบไปทางลับ ไม่ครบไปฉากจบปกติ
            if (Application.CanStreamedLevelBeLoaded(state.cutsceneScene)) SceneManager.LoadScene(state.cutsceneScene); // โหลดฉากคัตซีน
            else Debug.LogWarning("[StoryModeController] Scene '" + state.cutsceneScene + "' is not in Build Settings."); // เตือนถ้าฉากไม่อยู่ใน Build
        }
    }
}
```

</details>


# หน้าจอและ HUD (`Assets/Scripts/UI`)

> หน้า Title, Pause, Loading, HUD ของด่านและบอส, หน้าสรุปผล และปุ่มสัมผัสบนมือถือ

**ไฟล์ในโฟลเดอร์นี้:** 11 script · 1,649 บรรทัด

## สารบัญ

1. [ตารางสรุป script](#ตารางสรุป-script)
2. [รายละเอียดแต่ละ script](#รายละเอียดแต่ละ-script)
3. [โค้ดทั้งหมด](#โค้ดทั้งหมด)

## ตารางสรุป script

| Script | ใช้ทำอะไรในเกม | ทำงานยังไง (ฟังก์ชันหลัก) | ค่าที่ตั้งได้ใน Inspector | บรรทัด |
|---|---|---|---|---|
| [BossHud.cs](#bosshudcs) | หน้าจอระหว่างสู้บอส: ชื่อและหลอดเลือดบอส นาฬิกา (บนกลาง) แบนเนอร์เตือน ("Tempest is tired!") แฟลชแดงเมื่อแซมโดนเหวี่ยง แฟลชขาวตอนฟ้าผ่า และแผง Game Over / Boss Sealed ฟังการต่อสู้อย่างเดียว ไม่เปลี่ยนอะไร ยกเว้นผ่านปุ่มในแผง (story-008 ข้อ 3-6) | `OnEnable`, `OnDisable`, `Start`, `Update`, `FadeFlash`, `OnBossHp` | `fight`, `boss`, `bossFill`, `bossTrail`, `trailDelay`, `trailSpeed`, `bossNameText`, `timerText` … | 276 |
| [DeviceKind.cs](#devicekindcs) | บอกว่าเครื่องนี้เป็นมือถือหรือแท็บเล็ต (ควรโชว์จอยสติ๊กและปุ่มกระโดด) หรือเป็น PC (ซ่อน) PC ที่มีจอสัมผัสยังนับเป็น PC; iPad รุ่นใหม่บอกเบราว์เซอร์ว่าเป็น Mac จึงดูว่า "Mac ที่มีจอสัมผัส" = iPad |  | - | 23 |
| [FpsOverlay.cs](#fpsoverlaycs) | ตัวเลข fps เล็กๆ สำหรับทดสอบบนเครื่องจริง สร้างเองตอนเริ่มเกม และโชว์เฉพาะเมื่อ URL ของเว็บบิลด์มีคำว่า fps (เช่น index.html?fps) Editor และผู้เล่นทั่วไปจึงไม่เห็น โชว์ fps เฉลี่ย เฟรมที่ช้าที่สุด และ fps ต่ำสุดที่เคยเจอ (story-001 ข้อ 7) | `Create`, `Update`, `OnGUI` | - | 62 |
| [GlideControlsHint.cs](#glidecontrolshintcs) | คำใบ้ปุ่มเล็กๆ ล่างจอ โชว์เฉพาะตอนร่อน: สองแถวของปุ่มกลมกับคำอธิบาย ("W  Ascend", "S  Descend") บนจอสัมผัสจะเปลี่ยนเป็นปุ่มมือถือ (ใช้เงื่อนไขเดียวกับ `TouchControls`) ข้อความตั้งใน Inspector ได้ แสดงผลอย่างเดียว (story-004, Valley 1) | `Awake`, `Update`, `Set` | `player`, `root`, `ascendKey`, `ascendLabel`, `descendKey`, `descendLabel`, `keyboardAscendKey`, `keyboardAscendLabel` … | 67 |
| [LoadingScreen.cs](#loadingscreencs) | หน้าโหลดเต็มจอหลังเลือกแมพถูก: แซมวิ่งอยู่กับที่ มองจากด้านข้างหันซ้าย เหนือชื่อแมพและ "Loading..." แซมเป็นโมเดล 3D บนเวทีนอกจอที่กล้องเรนเดอร์ลง RenderTexture ให้ RawImage โชว์ เวทีเปิดเฉพาะตอนหน้านี้โชว์ ฉากถัดไปโหลดด้วย `SceneManager.LoadSceneAsync(string,  | `Begin`, `BeginScene`, `ShowLabel`, `Show`, `Hide` | `config`, `settings`, `strings`, `root`, `samStage`, `samAnimator`, `mapNameText`, `loadingText` … | 137 |
| [ObbyHud.cs](#obbyhudcs) | หน้าจอของด่าน obby: เวลาที่เหลือ (โชว์ตลอด) ตัวนับการตก แผง "Level complete" และแผง Game Over พร้อมปุ่มเริ่มใหม่ ฟังอีเวนต์ของ `ObbyLevelManager` อย่างเดียว ตรรกะเกมไม่อ้าง UI (story-001 ข้อ 4 และ 5) | `Start`, `OnDestroy`, `Update`, `RefreshTimer`, `OnCheckpointReached`, `UpdatePopup` | `level`, `config`, `timerText`, `fallsText`, `timerNormalColor`, `gameOverPanel`, `gameOverRestartButton`, `completePanel` … | 136 |
| [PauseMenu.cs](#pausemenucs) | ปุ่มเมนูกลมมุมซ้ายบนและแผง Pause: สไลเดอร์เสียง All / Music / SFX (0-100), Back (ปิด) และ Menu (กลับ Title) All ตั้ง `AudioListener.volume` ส่วน Music กับ SFX เก็บใน `ShopAudioSettings` Menu เป็นสีจางเมื่อฉาก Title ไม่อยู่ใน Build Esc/P เปิดปิดแผง ระหว่างเปิดเ | `Open`, `Close`, `Toggle` | `settings`, `config`, `strings`, `menuButton`, `root`, `titleText`, `allSlider`, `musicSlider` … | 261 |
| [StageCompletePanel.cs](#stagecompletepanelcs) | หน้า Complete หลัง Weather Collected: ดาว 0-3 เวลารวม (mm:ss) Shard 0/1 และปุ่ม Next แสดงผลอย่างเดียว เรียก `NextRequested` แล้วลูปกลับไปร้าน (story-003 ข้อ 7) | `Show`, `Hide` | `root`, `titleText`, `starImages`, `starEarnedColor`, `starMissingColor`, `timeLabelText`, `timeValueText`, `keyItemLabelText` … | 116 |
| [TitleScreen.cs](#titlescreencs) | หน้า Title: ปกเกมพร้อม Start ปุ่ม Settings (ซ้ายล่าง) และสมุด Achievement (ขวาล่าง) Start เปิดหน้าเลือกโหมด: Story Mode (คัตซีนเปิดเรื่องแล้วไปร้าน) หรือ Stage (หน้าเลือกด่าน) ซึ่งล็อกจนผ่าน Story ครั้งแรก Settings เปิด Options: เสียง All / Music / SFX (0-100) | `Start`, `Hook`, `SetupSlider`, `ApplyStrings`, `Set`, `OpenModeSelect` | `state`, `session`, `progress`, `audioSettings`, `strings`, `startButton`, `titleQuitButton`, `settingsButton` … | 231 |
| [TouchControls.cs](#touchcontrolscs) | ปุ่มสัมผัสบนจอ: จอยสติ๊กลอย (ครึ่งซ้าย) ปุ่มกระโดด (ขวา) และพื้นที่หมุนกล้อง (ที่เหลือของครึ่งขวา นิ้วที่สองตรงนั้นเปลี่ยนเป็นการบีบซูม) อยู่บน Image ใสเต็มจอตัวเดียวที่รับการแตะ และแยกแต่ละนิ้วตามจุดที่แตะ จึงใช้หลายนิ้วพร้อมกันได้ โชว์เฉพาะมือถือ แท็บเล็ต แล | `OnPointerDown`, `OnDrag`, `OnPointerUp` | `player`, `playerCamera`, `visualsRoot`, `stickBase`, `stickKnob`, `jumpButton`, `jumpImage`, `jumpPressedSprite` … | 223 |
| [WeatherCollectedScreen.cs](#weathercollectedscreencs) | หน้า "Weather Collected!" เมื่อเกจดูดเต็ม: ขวดของแมพ (จาก `MapCatalog` ส่ายไปมาอยู่กับที่) ชื่อแมพ และปุ่ม Continue แสดงผลอย่างเดียว เรียก `ContinueRequested` แล้วมินิเกมตัดสินว่าจะทำอะไรต่อ (story-003 ข้อ 5) | `Show`, `Hide` | `root`, `titleText`, `bottleImage`, `mapNameText`, `continueButton`, `continueLabel`, `shakeDegrees`, `shakeHz` … | 117 |

## รายละเอียดแต่ละ script

### BossHud.cs

- **class `BossHud`** — หน้าจอระหว่างสู้บอส: ชื่อและหลอดเลือดบอส นาฬิกา (บนกลาง) แบนเนอร์เตือน ("Tempest is tired!") แฟลชแดงเมื่อแซมโดนเหวี่ยง แฟลชขาวตอนฟ้าผ่า และแผง Game Over / Boss Sealed ฟังการต่อสู้อย่างเดียว ไม่เปลี่ยนอะไร ยกเว้นผ่านปุ่มในแผง (story-008 ข้อ 3-6)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `fight` | `BossFightController` | - | ตัวคุมการสู้บอส |
| `boss` | `TempestBoss` | - | บอส Tempest |
| `bossFill` | `Image` | - | ส่วนเติมของหลอดเลือด |
| `bossTrail` | `Image` | - | แถบจางที่ไล่ตามหลังโดนตี |
| `trailDelay` | `float` | `0.5f` | รอกี่วินาทีก่อนแถบจางไล่ตาม |
| `trailSpeed` | `float` | `0.4f` | ความเร็วที่แถบจางไล่ตาม |
| `bossNameText` | `Text` | - | ชื่อบอส |
| `timerText` | `Text` | - | ข้อความเวลา |
| `bannerText` | `Text` | - | ข้อความแบนเนอร์ |
| `hurtFlash` | `Image` | - | แฟลชแดงตอนโดน |
| `whiteFlash` | `Image` | - | แฟลชขาวตอนฟ้าผ่า |
| `resultPanel` | `GameObject` | - | แผงผลลัพธ์ |
| `resultTitle` | `Text` | - | หัวข้อผลลัพธ์ |
| `resultButton` | `Button` | - | ปุ่มในแผงผลลัพธ์ |
| `resultButtonLabel` | `Text` | - | ข้อความปุ่ม |
| `gameOverScreen` | `GameObject` | - | หน้าแพ้แบบภาพเต็มจอ |
| `gameOverRetryButton` | `Button` | - | ปุ่มลองใหม่ |
| `gameOverQuitButton` | `Button` | - | ปุ่มยอมแพ้ |
| `badEndingScreen` | `GameObject` | - | ฉาก Bad Ending |
| `badEndingPicture` | `GameObject` | - | ภาพเมืองพัง |
| `badEndingBlack` | `GameObject` | - | จอดำข้อความ Bad Ending |
| `badEndingPictureSeconds` | `float` | `4f` | เวลาโชว์ภาพเมืองพัง |
| `badEndingTextSeconds` | `float` | `2.5f` | เวลาโชว์จอดำ |
| `titleScene` | `string` | `"Title"` | ฉากหน้าปกเกม |
| `secretStars` | `Image[]` | - | ดาวลับสามดวง |
| `secretStarFull` | `Sprite` | - | รูปดาวลับเต็ม |
| `secretStarEmpty` | `Sprite` | - | รูปดาวลับว่าง |
| `specialStar` | `RectTransform` | - | แถวดาว (โชว์เมื่อชนะ) |
| `progress` | `WeatherForSale.Progress.ProgressService` | - | ข้อมูลเซฟ |
| `starPopSeconds` | `float` | `0.45f` | เวลาเด้งของดาว |
| `titleWithoutStars` | `Vector2` | `new Vector2(0f, 40f)` | ตำแหน่งหัวข้อตอนไม่มีดาว |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `OnEnable` | private | ตอนเปิดใช้: ผูกอีเวนต์ |
| `OnDisable` | private | ตอนปิด: ถอดอีเวนต์ |
| `Start` | private | ตอนเริ่มฉาก |
| `Update` | private | เรียกทุกเฟรม |
| `FadeFlash` | private | ลดความทึบของแฟลช |
| `OnBossHp` | private | เมื่อเลือดบอสเปลี่ยน |
| `OnPlayerHit` | private | เมื่อแซมโดนตี |
| `OnLightning` | private | เมื่อฟ้าผ่า |
| `OnBossState` | private | เมื่อสถานะบอสเปลี่ยน |
| `OnPattern` | private | โชว์ชื่อท่าโจมตี |
| `OnPhaseChanged` | private | โชว์แบนเนอร์เฟสใหม่ |
| `OnCrystalCollected` | private | โชว์แบนเนอร์เก็บคริสตัล |
| `OnSuctionFailed` | private | โชว์แบนเนอร์บอสฟื้น |
| `OnFinished` | private | เมื่อจบการต่อสู้ |
| `LateUpdate` | private | เรียกท้ายเฟรม |
| `OnResultButton` | private | กดปุ่มในแผงผลลัพธ์ |
| `OnRetry` | private | ลองใหม่: โหลดฉากบอสใหม่ |
| `OnQuit` | private | ยอมแพ้: เล่นฉาก Bad Ending แล้วกลับหน้าปก |
| `BadEnding` | private | ภาพเมืองพัง → จอดำ "Bad Ending" → หน้าปก |
| `HideBanner` | private | ซ่อนแบนเนอร์ |
| `ShowBanner` | private | โชว์แบนเนอร์ |
| `BannerRoutine` | private | ลำดับโชว์แล้วจางแบนเนอร์ |

**เงื่อนไขที่ใช้ในการทำงาน**

- ปุ่มผลลัพธ์
- ปุ่มลองใหม่
- ปุ่มยอมแพ้
- ถอดปุ่มผลลัพธ์
- ถอดปุ่มลองใหม่
- ถอดปุ่มยอมแพ้
- ซ่อนแผงผลลัพธ์
- ใส่ชื่อบอส
- ล้างแบนเนอร์
- แฟลชแดงใส
- แฟลชขาวใส
- ไม่มีนาฬิกาก็ข้าม
- วินาทีเปลี่ยน ค่อยสร้างข้อความใหม่ (ไม่สร้างทุกเฟรม)
- ถึงเวลาแถบจางไล่ตาม
- ไม่มีหรือใสแล้วก็ข้าม
- ตั้งหลอดจริง
- เลือดเพิ่มก็ให้แถบจางขึ้นตาม
- แฟลชแดง
- แฟลชขาว
- บอสเหนื่อยโชว์คำเตือน
- ตอนดูดซ่อนแบนเนอร์ (HUD ดูดมีหัวข้อเอง)
- แพ้หรือหมดเวลา: หน้าภาพเต็มจอ
- โชว์แผงผลลัพธ์
- มีหัวข้อ
- ข้อความปุ่มตามผล
- … และอีก 18 เงื่อนไข (ดูในโค้ดด้านล่าง)

### DeviceKind.cs

- **class `DeviceKind`** — บอกว่าเครื่องนี้เป็นมือถือหรือแท็บเล็ต (ควรโชว์จอยสติ๊กและปุ่มกระโดด) หรือเป็น PC (ซ่อน) PC ที่มีจอสัมผัสยังนับเป็น PC; iPad รุ่นใหม่บอกเบราว์เซอร์ว่าเป็น Mac จึงดูว่า "Mac ที่มีจอสัมผัส" = iPad

**เงื่อนไขที่ใช้ในการทำงาน**

- มือถือ / แท็บเล็ต Android / iPhone
- ไม่มีจอสัมผัส = PC

### FpsOverlay.cs

- **class `FpsOverlay`** — ตัวเลข fps เล็กๆ สำหรับทดสอบบนเครื่องจริง สร้างเองตอนเริ่มเกม และโชว์เฉพาะเมื่อ URL ของเว็บบิลด์มีคำว่า fps (เช่น index.html?fps) Editor และผู้เล่นทั่วไปจึงไม่เห็น โชว์ fps เฉลี่ย เฟรมที่ช้าที่สุด และ fps ต่ำสุดที่เคยเจอ (story-001 ข้อ 7)

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Create` | private | สร้างตัวโชว์ fps |
| `Update` | private | เรียกทุกเฟรม |
| `OnGUI` | private | วาด GUI |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่ได้ขอก็ไม่สร้าง
- จำเฟรมช้าสุด
- ยังไม่ครบช่วงก็รอ
- จำ fps ต่ำสุด (ข้ามช่วงเริ่มเกม)

### GlideControlsHint.cs

- **class `GlideControlsHint`** — คำใบ้ปุ่มเล็กๆ ล่างจอ โชว์เฉพาะตอนร่อน: สองแถวของปุ่มกลมกับคำอธิบาย ("W  Ascend", "S  Descend") บนจอสัมผัสจะเปลี่ยนเป็นปุ่มมือถือ (ใช้เงื่อนไขเดียวกับ `TouchControls`) ข้อความตั้งใน Inspector ได้ แสดงผลอย่างเดียว (story-004, Valley 1)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `player` | `PlayerController` | - | ตัวผู้เล่น |
| `root` | `GameObject` | - | กลุ่มคำใบ้ |
| `ascendKey` | `Text` | - | ปุ่มบินขึ้น |
| `ascendLabel` | `Text` | - | คำอธิบายบินขึ้น |
| `descendKey` | `Text` | - | ปุ่มบินลง |
| `descendLabel` | `Text` | - | คำอธิบายบินลง |
| `keyboardAscendKey` | `string` | `"W"` | ปุ่มบินขึ้นบนคีย์บอร์ด |
| `keyboardAscendLabel` | `string` | `"Ascend"` | คำอธิบายบินขึ้นบนคีย์บอร์ด |
| `keyboardDescendKey` | `string` | `"S"` | ปุ่มบินลงบนคีย์บอร์ด |
| `keyboardDescendLabel` | `string` | `"Descend"` | คำอธิบายบินลงบนคีย์บอร์ด |
| `touchAscendKey` | `string` | `"STICK"` | ปุ่มบินขึ้นบนมือถือ |
| `touchAscendLabel` | `string` | `"Push Up to Ascend"` | คำอธิบายบินขึ้นบนมือถือ |
| `touchDescendKey` | `string` | `"STICK"` | ปุ่มบินลงบนมือถือ |
| `touchDescendLabel` | `string` | `"Pull Back to Descend"` | คำอธิบายบินลงบนมือถือ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตอนสร้าง |
| `Update` | private | เรียกทุกเฟรม |
| `Set` | private | ใส่ข้อความ |

**เงื่อนไขที่ใช้ในการทำงาน**

- ซ่อนคำใบ้ไว้ก่อน
- ไม่มีผู้เล่นหรือคำใบ้ก็ข้าม
- หา GlideMode (เพิ่มตอนร่อนครั้งแรก)
- โชว์เมื่อร่อน ซ่อนเมื่อไม่ร่อน
- ไม่ได้ร่อนก็จบ
- โหมดเดิมไม่ต้องเปลี่ยน
- ไม่มีช่องก็ข้าม

### LoadingScreen.cs

- **class `LoadingScreen`** — หน้าโหลดเต็มจอหลังเลือกแมพถูก: แซมวิ่งอยู่กับที่ มองจากด้านข้างหันซ้าย เหนือชื่อแมพและ "Loading..." แซมเป็นโมเดล 3D บนเวทีนอกจอที่กล้องเรนเดอร์ลง RenderTexture ให้ RawImage โชว์ เวทีเปิดเฉพาะตอนหน้านี้โชว์ ฉากถัดไปโหลดด้วย `SceneManager.LoadSceneAsync(string, LoadSceneMode)` และเปิดหลังครบเวลาขั้นต่ำ ถ้าฉากไม่อยู่ใน Build จะเตือน ซ่อนหน้า และเรียก `LoadFailed` แทนการ throw (story-002 ข้อ 5)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `config` | `ShopUiConfig` | - | ค่าตั้ง UI |
| `settings` | `ShopAudioSettings` | - | ค่าตั้งเสียงและการลดการเคลื่อนไหว |
| `strings` | `ShopStrings` | - | ข้อความในเกม |
| `root` | `GameObject` | - | ตัวหน้าจอ |
| `samStage` | `GameObject` | - | เวทีนอกจอของแซม |
| `samAnimator` | `Animator` | - | Animator ของแซม |
| `mapNameText` | `Text` | - | ชื่อแมพ |
| `loadingText` | `Text` | - | ข้อความ Loading |
| `IsShowing` | `bool` | `> root != null && root.activeSelf` | หน้าโหลดโชว์อยู่ไหม |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `LoadFailed` — เรียกเมื่อโหลดฉากเป้าหมายไม่ได้ (ไม่อยู่ใน Build)

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Begin` | public | โชว์หน้าของ `map` และโหลดฉาก โดยค้างหน้าไว้อย่างน้อย `minSeconds` วินาที |
| `BeginScene` | public | หน้าเดียวกัน (แซมวิ่ง) แต่ไม่มีชื่อแมพ มีแค่ `label` แล้วโหลด `sceneName` (เช่นก่อนคัตซีน หรือกลับร้าน) |
| `ShowLabel` | public | โชว์หน้าโดยไม่มีชื่อแมพ ข้อความเป็น `label` สีขาว |
| `Show` | public | โชว์หน้าของ `map` โดยไม่โหลดอะไร (พรีวิว/ถ่ายภาพ) |
| `Hide` | public | ซ่อนหน้าและหยุดการรอโหลดที่ค้างอยู่ |
| `StartRunning` | private | ให้แซมวิ่งอยู่กับที่ |
| `Fail` | private | โหลดไม่สำเร็จ: ซ่อนหน้าและแจ้ง |
| `LoadRoutine` | private | ลำดับการโหลด |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่มีแมพก็ข้าม
- หยุดการโหลดเก่า
- ซ่อนชื่อแมพ
- ข้อความสีขาว
- โชว์หน้าจอ
- เปิดเวทีแซม
- แสดงชื่อแมพ
- ใส่ชื่อแมพ
- ใส่ข้อความ Loading
- มีแมพ: ใช้สีของสภาพอากาศที่จะไป
- สีชื่อแมพ
- สีข้อความ Loading
- หยุดการโหลด
- ซ่อนหน้าจอ
- ปิดเวทีแซม
- ไม่มี Animator ก็ข้าม
- ฉากไม่อยู่ใน Build
- ค้างหน้าให้ครบเวลาขั้นต่ำ
- โหลดไม่ได้
- รอโหลดเสร็จ (หยุดที่ 0.9) และครบเวลาขั้นต่ำ

### ObbyHud.cs

- **class `ObbyHud`** — หน้าจอของด่าน obby: เวลาที่เหลือ (โชว์ตลอด) ตัวนับการตก แผง "Level complete" และแผง Game Over พร้อมปุ่มเริ่มใหม่ ฟังอีเวนต์ของ `ObbyLevelManager` อย่างเดียว ตรรกะเกมไม่อ้าง UI (story-001 ข้อ 4 และ 5)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `level` | `ObbyLevelManager` | - | ตัวคุมด่าน |
| `config` | `ObbyLevelConfig` | - | ค่าตั้งด่าน |
| `timerText` | `Text` | - | ข้อความเวลา |
| `fallsText` | `Text` | - | ข้อความจำนวนตก |
| `timerNormalColor` | `Color` | `Color.white` | สีเวลาปกติ |
| `gameOverPanel` | `GameObject` | - | แผง Game Over |
| `gameOverRestartButton` | `Button` | - | ปุ่มเริ่มใหม่ในแผงแพ้ |
| `completePanel` | `GameObject` | - | แผงผ่านด่าน |
| `completeSummaryText` | `Text` | - | สรุปผลตอนผ่านด่าน |
| `completeRestartButton` | `Button` | - | ปุ่มเริ่มใหม่ในแผงผ่านด่าน |
| `checkpointPopupText` | `Text` | - | ป้ายเด้งตอนถึงเช็กพอยต์ |
| `checkpointPopupMessage` | `string` | `"Checkpoint!"` | ข้อความป้ายเช็กพอยต์ |
| `checkpointPopupSeconds` | `float` | `1.6f` | ป้ายค้างกี่วินาที |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Start` | private | ตอนเริ่มฉาก |
| `OnDestroy` | private | ตอนถูกทำลาย |
| `Update` | private | เรียกทุกเฟรม |
| `RefreshTimer` | private | วาดเวลาใหม่ |
| `OnCheckpointReached` | private | เมื่อถึงเช็กพอยต์ |
| `UpdatePopup` | private | นับถอยหลังป้าย: ตอนแรกเด้งขยายนิดหน่อย แล้วจางในช่วงหนึ่งในสามสุดท้าย |
| `OnDeathCountChanged` | private | เมื่อจำนวนตกเปลี่ยน |
| `OnStateChanged` | private | เมื่อสถานะด่านเปลี่ยน |
| `FormatTime` | private | แปลงวินาทีเป็น m:ss |

**เงื่อนไขที่ใช้ในการทำงาน**

- ลบออก (Retry อยู่ในหน้า Paused แล้ว)
- ซ่อนป้ายไว้ก่อน
- ปุ่มเริ่มใหม่ตอนแพ้
- ปุ่มเริ่มใหม่ตอนผ่าน
- ไม่มีด่านก็ข้าม
- ถอดปุ่มแพ้
- ถอดปุ่มผ่าน
- วินาทีเปลี่ยนหรือบังคับวาด
- สถานะเตือนเปลี่ยนหรือบังคับวาด
- ไม่มีป้ายก็ข้าม
- ไม่มีป้ายหรือหมดเวลาแล้วก็ข้าม
- หมดเวลาซ่อนป้าย
- ใส่ข้อความจำนวนตก
- โชว์แผงแพ้เมื่อ Game Over
- มีฉากดูดก็ไม่โชว์แผงผ่านด่าน
- ผ่านด่านแล้ว

### PauseMenu.cs

- **class `PauseMenu`** — ปุ่มเมนูกลมมุมซ้ายบนและแผง Pause: สไลเดอร์เสียง All / Music / SFX (0-100), Back (ปิด) และ Menu (กลับ Title) All ตั้ง `AudioListener.volume` ส่วน Music กับ SFX เก็บใน `ShopAudioSettings` Menu เป็นสีจางเมื่อฉาก Title ไม่อยู่ใน Build Esc/P เปิดปิดแผง ระหว่างเปิดเกมหยุดจริง (Time.timeScale = 0 และหยุดเสียง) (story-002 ข้อ 6)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `settings` | `ShopAudioSettings` | - | ค่าเสียง |
| `config` | `ShopUiConfig` | - | ค่าตั้ง UI (ชื่อฉาก Title) |
| `strings` | `ShopStrings` | - | ข้อความในเกม |
| `menuButton` | `Button` | - | ปุ่มเปิดแผง |
| `root` | `GameObject` | - | แผงหยุดเกม |
| `titleText` | `Text` | - | หัวข้อแผง |
| `allSlider` | `Slider` | - | สไลเดอร์เสียงรวม |
| `musicSlider` | `Slider` | - | สไลเดอร์เสียงเพลง |
| `sfxSlider` | `Slider` | - | สไลเดอร์เสียงเอฟเฟกต์ |
| `allLabel` | `Text` | - | ป้ายเสียงรวม |
| `musicLabel` | `Text` | - | ป้ายเสียงเพลง |
| `sfxLabel` | `Text` | - | ป้ายเสียงเอฟเฟกต์ |
| `backButton` | `Button` | - | ปุ่มปิดแผง |
| `retryButton` | `Button` | - | เริ่มด่านปัจจุบันใหม่ |
| `retrySprite` | `Sprite` | - | รูปปุ่ม Retry สีฟ้า |
| `backLabel` | `Text` | - | ข้อความปุ่มปิด |
| `titleMenuButton` | `Button` | - | ปุ่มกลับหน้าแรก |
| `titleMenuLabel` | `Text` | - | ข้อความปุ่มกลับหน้าแรก |
| `titleMenuGroup` | `CanvasGroup` | - | กลุ่มที่ใช้ทำปุ่ม Menu ให้จาง |
| `unavailableAlpha` | `float` | `0.45f` | ความจางตอนใช้ไม่ได้ |
| `loadingScreen` | `LoadingScreen` | - | หน้าโหลด |
| `IsOpen` | `bool` | `> root != null && root.activeSelf` | แผงเปิดอยู่ไหม |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `OpenChanged` — เรียกเมื่อแผงเปิดหรือปิด (true = เปิด)

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตอนสร้าง |
| `Start` | private | ตอนเริ่มฉาก |
| `LayoutCard` | private | จัดกรอบ Pause: หัวข้อ / สไลเดอร์ 3 แถว / ปุ่มแถวล่าง |
| `PaintRetry` | private | ทำปุ่ม Retry เป็นสีฟ้า ตัวอักษรขาว ให้ต่างจาก Back และ Menu |
| `Place` | private | วางของในการ์ด |
| `OnDestroy` | private | ตอนถูกทำลาย |
| `Update` | private | เรียกทุกเฟรม |
| `Open` | public | เปิดแผง Pause |
| `Close` | public | ปิดแผง Pause |
| `SetPaused` | private | หยุด (หรือเล่นต่อ) เวลาเกมและเสียง ปุ่มในแผงยังกดได้ตอนหยุด |
| `OnDisable` | private | ตอนปิดใช้หรือออกจากฉาก |
| `ClearUiSelection` | private | ล้างปุ่มที่ถูกเลือก |
| `Toggle` | public | เปิดแผงถ้าปิดอยู่ ปิดถ้าเปิดอยู่ |
| `GoToTitle` | private | กลับหน้าแรก |
| `RetryGameplay` | private | เล่นฉากนี้ใหม่ |
| `ApplyLabels` | private | ใส่ข้อความทั้งหมด |
| `SyncFromSettings` | private | ตั้งสไลเดอร์ตามค่าเสียง |
| `SetupSlider` | private | ตั้งค่าสไลเดอร์ |
| `OnAllChanged` | private | เมื่อเลื่อนเสียงรวม |
| `OnMusicChanged` | private | เมื่อเลื่อนเสียงเพลง |
| `OnSfxChanged` | private | เมื่อเลื่อนเสียงเอฟเฟกต์ |

**เงื่อนไขที่ใช้ในการทำงาน**

- Pause ยังไม่มีปุ่ม Retry: สร้างจากปุ่ม Menu
- เปลี่ยนเป็น Retry
- ไม่เอาความจางที่ติดมาจากปุ่ม Menu
- ปุ่มเมนูเปิดแผง
- ปุ่ม Back ปิดแผง
- กด Retry = เล่นฉากนี้ใหม่
- ปุ่ม Menu กลับหน้าแรก
- โชว์ Retry เฉพาะในด่าน obby
- ใช้ค่าเสียงรวม
- มีค่าเสียงที่เซฟไว้
- กดได้เมื่อมีฉาก
- จางเมื่อใช้ไม่ได้
- ไม่มีการ์ดก็ข้าม
- ป้ายซ้าย
- สไลเดอร์ขวา (เว้นขอบขวา)
- Back ซ้าย
- Retry กลาง กดได้เสมอ
- Menu ขวา
- ปุ่มเทาย้อมสีฟ้า
- ตัวอักษรขาวอ่านชัดบนสีฟ้า
- ไม่ใช่ UI ก็ข้าม
- ถอดปุ่มเมนู
- ถอดปุ่ม Back
- ถอดปุ่ม Retry
- ถอดปุ่ม Menu
- … และอีก 28 เงื่อนไข (ดูในโค้ดด้านล่าง)

### StageCompletePanel.cs

- **class `StageCompletePanel`** — หน้า Complete หลัง Weather Collected: ดาว 0-3 เวลารวม (mm:ss) Shard 0/1 และปุ่ม Next แสดงผลอย่างเดียว เรียก `NextRequested` แล้วลูปกลับไปร้าน (story-003 ข้อ 7)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `root` | `GameObject` | - | ตัวหน้าจอ |
| `titleText` | `Text` | - | หัวข้อ |
| `starImages` | `Image[]` | `Array.Empty<Image>()` | รูปดาวสามดวง |
| `starEarnedColor` | `Color` | `Color.white` | สีดาวที่ได้ |
| `starMissingColor` | `Color` | `new Color(0.25f, 0.2f, 0.18f, 0.35f)` | สีดาวที่ไม่ได้ |
| `timeLabelText` | `Text` | - | ป้ายเวลา |
| `timeValueText` | `Text` | - | ค่าเวลา |
| `keyItemLabelText` | `Text` | - | ป้าย Shard |
| `keyItemValueText` | `Text` | - | ค่า Shard |
| `keyItemIcon` | `Image` | - | ไอคอน Shard |
| `nextButton` | `Button` | - | ปุ่ม Next |
| `nextLabel` | `Text` | - | ข้อความปุ่ม Next |
| `IsShowing` | `bool` | `> root != null && root.activeSelf` | หน้านี้โชว์อยู่ไหม |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `NextRequested` — เรียกเมื่อผู้เล่นกด Next

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตอนสร้าง |
| `OnDestroy` | private | ตอนถูกทำลาย |
| `Show` | public | โชว์ `result` ปุ่ม Next รับการกดหลัง `inputDelaySeconds` วินาที (เวลาจริง) |
| `Hide` | public | ซ่อนหน้านี้ |
| `UnlockAfter` | private | รอแล้วปลดล็อกปุ่ม Next |
| `OnNext` | private | เมื่อกด Next |

**เงื่อนไขที่ใช้ในการทำงาน**

- ผูกปุ่ม Next
- ถอดปุ่ม Next
- มีชุดข้อความ
- ใส่หัวข้อ
- ใส่ป้ายเวลา
- ใส่ค่าเวลา
- ใส่ป้าย Shard
- ใส่ค่า Shard 0/1
- ใส่ข้อความปุ่ม
- สีดาวตามที่ได้
- สีไอคอน Shard
- โชว์หน้า
- หยุดการรอเก่า
- หยุดการรอ
- ซ่อนหน้า
- ไม่มีปุ่มก็จบ
- ยังไม่ครบเวลา
- เลือกปุ่มให้กดด้วยคีย์บอร์ดได้
- หน้าไม่โชว์ก็ข้าม

### TitleScreen.cs

- **class `TitleScreen`** — หน้า Title: ปกเกมพร้อม Start ปุ่ม Settings (ซ้ายล่าง) และสมุด Achievement (ขวาล่าง) Start เปิดหน้าเลือกโหมด: Story Mode (คัตซีนเปิดเรื่องแล้วไปร้าน) หรือ Stage (หน้าเลือกด่าน) ซึ่งล็อกจนผ่าน Story ครั้งแรก Settings เปิด Options: เสียง All / Music / SFX (0-100), Back และ Quit (เว็บ: ปิดเสียงแล้วขึ้นหน้า Thanks for playing) (story-006 ข้อ 1, 2; story-007 ข้อ 1)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `state` | `GameModeState` | - | สถานะโหมดเกม |
| `session` | `ShopSession` | - | ข้อมูลรอบร้าน |
| `progress` | `ProgressService` | - | ข้อมูลเซฟ |
| `audioSettings` | `ShopAudioSettings` | - | ค่าเสียง |
| `strings` | `FrontEndStrings` | - | ข้อความในเกม |
| `startButton` | `Button` | - | ปุ่มเริ่ม |
| `titleQuitButton` | `Button` | - | ปุ่มออกใต้ Start |
| `settingsButton` | `Button` | - | ปุ่มตั้งค่า |
| `achievementButton` | `Button` | - | ปุ่มสมุด achievement |
| `achievementBook` | `AchievementBookPanel` | - | แผงสมุด achievement |
| `modeRoot` | `GameObject` | - | แผงเลือกโหมด |
| `modeTitle` | `Text` | - | หัวข้อเลือกโหมด |
| `storyButton` | `Button` | - | ปุ่มโหมด Story |
| `storyLabel` | `Text` | - | ข้อความปุ่ม Story |
| `stageButton` | `Button` | - | ปุ่มโหมด Stage |
| `stageLabel` | `Text` | - | ข้อความปุ่ม Stage |
| `stageGroup` | `CanvasGroup` | - | กลุ่มปุ่ม Stage (ใช้ทำจาง) |
| `stageCardImage` | `Image` | - | รูปการ์ด Stage |
| `stageLockIcon` | `GameObject` | - | ไอคอนแม่กุญแจ |
| `lockedTint` | `Color` | `new Color(0.38f, 0.38f, 0.42f, 1f)` | สีการ์ดตอนล็อก |
| `stageLockedText` | `Text` | - | ข้อความตอนล็อก |
| `modeCloseButton` | `Button` | - | ปุ่มปิดแผงเลือกโหมด |
| `loadingScreen` | `LoadingScreen` | - | หน้าโหลด |
| `storyLoadingLabel` | `string` | `"Loading..."` | ข้อความหน้าโหลด |
| `storyLoadingSeconds` | `float` | `5f` | เวลาโหลดขั้นต่ำ |
| `resetButton` | `Button` | - | ปุ่มล้างข้อมูล |
| `resetLabel` | `Text` | - | ข้อความปุ่มล้างข้อมูล |
| `resetConfirmRoot` | `GameObject` | - | Popup ยืนยัน |
| `resetConfirmTitle` | `Text` | - | หัวข้อ Popup |
| `resetConfirmBody` | `Text` | - | ข้อความเตือนใน Popup |
| `resetYesButton` | `Button` | - | ปุ่มยืนยันล้าง |
| `resetYesLabel` | `Text` | - | ข้อความปุ่มยืนยัน |
| `resetNoButton` | `Button` | - | ปุ่มยกเลิก |
| `resetNoLabel` | `Text` | - | ข้อความปุ่มยกเลิก |
| `optionRoot` | `GameObject` | - | แผงตั้งค่า |
| `optionTitle` | `Text` | - | หัวข้อแผงตั้งค่า |
| `allSlider` | `Slider` | - | สไลเดอร์เสียงรวม |
| `musicSlider` | `Slider` | - | สไลเดอร์เสียงเพลง |
| `sfxSlider` | `Slider` | - | สไลเดอร์เสียงเอฟเฟกต์ |
| `allLabel` | `Text` | - | ป้ายเสียงรวม |
| `musicLabel` | `Text` | - | ป้ายเสียงเพลง |
| `sfxLabel` | `Text` | - | ป้ายเสียงเอฟเฟกต์ |
| `optionBackButton` | `Button` | - | ปุ่มย้อนกลับ |
| `optionBackLabel` | `Text` | - | ข้อความปุ่มย้อนกลับ |
| `quitButton` | `Button` | - | ปุ่มออกเกม |
| `quitLabel` | `Text` | - | ข้อความปุ่มออกเกม |
| `lockedAlpha` | `float` | `0.5f` | ความจางปุ่ม Stage ตอนล็อก |
| `StageUnlocked` | `bool` | `> progress != null && (progress.Data.nor` | ปลดล็อกโหมด Stage แล้วไหม |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Start` | private | ตอนเริ่มฉาก |
| `Hook` | private | ผูกปุ่มกับคำสั่ง |
| `SetupSlider` | private | ตั้งค่าสไลเดอร์ |
| `ApplyStrings` | private | ใส่ข้อความทั้งหมด |
| `Set` | private | ใส่ข้อความถ้ามีช่อง |
| `OpenModeSelect` | private | เปิดแผงเลือกโหมด |
| `OpenOptions` | private | เปิดแผงตั้งค่า |
| `StartStory` | private | เริ่มโหมด Story |
| `ResetAllData` | private | ล้างเซฟทั้งหมด แล้วกลับเป็นผู้เล่นใหม่ (Stage ล็อก บอสลับล็อก) |
| `QuitGame` | private | ออกเกม: PC ปิดโปรแกรม, เว็บปิดเสียงแล้วขึ้นหน้าขอบคุณ (แท็บปิดตัวเองไม่ได้) |
| `StartStage` | private | เริ่มโหมด Stage |
| `LoadWithScreen` | private | โชว์หน้าโหลดแบบตอนเข้าแมพ (แซมวิ่ง + Loading) แล้วเปิดฉากเมื่อครบเวลา |
| `Load` | private | โหลดฉาก |

**เงื่อนไขที่ใช้ในการทำงาน**

- ซ่อนแผงเลือกโหมด
- ซ่อนแผงตั้งค่า
- ให้สมุดอ่านข้อมูลเซฟ
- ซ่อน Popup ตอนเริ่ม
- ใช้ค่าเสียงรวม
- มีปุ่มก็ผูก
- ไม่มีสไลเดอร์ก็ข้าม
- ไม่มีชุดข้อความก็ข้าม
- ใส่ข้อความ
- ไม่มีแผงก็ข้าม
- การ์ดมืดทึบตอนล็อก
- ไม่มีรูปการ์ดก็ทำปุ่มจาง
- โชว์ข้อความตอนล็อก
- โชว์แม่กุญแจตอนล็อก
- มีค่าเสียง
- ตั้งสไลเดอร์เสียงรวม
- ตั้งสไลเดอร์เสียงเพลง
- ตั้งสไลเดอร์เสียงเอฟเฟกต์
- ไม่มีสถานะก็ข้าม
- ล้างรอบร้าน
- ล้างดาว Shard ฉากจบ achievement
- ล้างรอบร้านที่ค้าง
- ปิด Popup
- ปิดหน้าตั้งค่า กลับหน้าปก
- ยังล็อกก็ข้าม
- … และอีก 4 เงื่อนไข (ดูในโค้ดด้านล่าง)

### TouchControls.cs

- **class `TouchControls`** — ปุ่มสัมผัสบนจอ: จอยสติ๊กลอย (ครึ่งซ้าย) ปุ่มกระโดด (ขวา) และพื้นที่หมุนกล้อง (ที่เหลือของครึ่งขวา นิ้วที่สองตรงนั้นเปลี่ยนเป็นการบีบซูม) อยู่บน Image ใสเต็มจอตัวเดียวที่รับการแตะ และแยกแต่ละนิ้วตามจุดที่แตะ จึงใช้หลายนิ้วพร้อมกันได้ โชว์เฉพาะมือถือ แท็บเล็ต และ iPad (`DeviceKind.IsTouchDevice`) PC ไม่เห็น ป้อนค่าเข้า `PlayerController` ตัวเดียวกับคีย์บอร์ด (story-001 ข้อ 1)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `player` | `PlayerController` | - | ตัวผู้เล่น |
| `playerCamera` | `ThirdPersonCamera` | - | กล้องผู้เล่น |
| `visualsRoot` | `GameObject` | - | กลุ่มภาพปุ่มทั้งหมด |
| `stickBase` | `RectTransform` | - | ฐานจอยสติ๊ก |
| `stickKnob` | `RectTransform` | - | หัวจอยสติ๊ก |
| `jumpButton` | `RectTransform` | - | ปุ่มกระโดด |
| `jumpImage` | `Image` | - | รูปปุ่มกระโดด |
| `jumpPressedSprite` | `Sprite` | - | รูปปุ่มกระโดดตอนกดค้าง |
| `stickRestPosition` | `Vector2` | `new Vector2(240f, 260f)` | จอยอยู่กับที่มุมซ้ายล่าง |
| `stickRadius` | `float` | `110f` | ระยะลากสุดของจอยสติ๊ก |
| `stickDeadZone` | `float` | `0.12f` | ช่วงกลางที่ไม่นับ |
| `forceVisible` | `bool` | - | บังคับโชว์เพื่อทดสอบด้วยเมาส์ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตอนสร้าง |
| `Update` | private | เรียกทุกเฟรม |
| `OnDisable` | private | ปิดใช้แล้วปล่อยทุกนิ้ว |
| `SetVisible` | private | โชว์หรือซ่อนปุ่ม |
| `Accepts` | private | รับการแตะนี้ไหม |
| `OnPointerDown` | public | เมื่อนิ้วแตะลง |
| `OnDrag` | public | เมื่อลากนิ้ว |
| `OnPointerUp` | public | เมื่อยกนิ้ว |
| `ReleaseAll` | private | ปล่อยทุกนิ้ว |
| `SetJumpPressed` | private | เปลี่ยนรูปปุ่มกระโดด |
| `ResetStickVisual` | private | วางจอยที่จุดพัก |

**เงื่อนไขที่ใช้ในการทำงาน**

- เปลี่ยนสถานะโชว์
- โชว์/ซ่อนภาพ
- ซ่อนแล้วปล่อยทุกนิ้ว
- โหมดทดสอบรับทุกอย่าง
- ไม่โชว์หรือไม่รับก็ข้าม
- มีปุ่มกระโดดและยังว่าง
- ครึ่งซ้ายและจอยว่าง
- หัวจอยอยู่กลาง
- ครึ่งขวาและยังไม่มีนิ้วหมุนกล้อง
- ครึ่งขวานิ้วที่สอง
- นิ้วจอยสติ๊ก
- ขยับหัวจอย
- อยู่ในช่วงกลางนับเป็น 0
- นิ้วกล้อง
- นิ้วเดียว: หมุนกล้อง
- หมุนกล้องตามการลาก
- อัปเดตนิ้วแรก
- ซูมตามระยะที่เปลี่ยน
- ยกนิ้วจอย
- ยกนิ้วกระโดด
- ยกนิ้วกล้องแรก
- ยกนิ้วบีบ
- มีผู้เล่น
- ไม่มีรูปก็ข้าม
- จำรูปปกติครั้งแรก
- … และอีก 2 เงื่อนไข (ดูในโค้ดด้านล่าง)

### WeatherCollectedScreen.cs

- **class `WeatherCollectedScreen`** — หน้า "Weather Collected!" เมื่อเกจดูดเต็ม: ขวดของแมพ (จาก `MapCatalog` ส่ายไปมาอยู่กับที่) ชื่อแมพ และปุ่ม Continue แสดงผลอย่างเดียว เรียก `ContinueRequested` แล้วมินิเกมตัดสินว่าจะทำอะไรต่อ (story-003 ข้อ 5)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `root` | `GameObject` | - | ตัวหน้าจอ |
| `titleText` | `Text` | - | หัวข้อ |
| `bottleImage` | `Image` | - | รูปขวด |
| `mapNameText` | `Text` | - | ชื่อแมพ |
| `continueButton` | `Button` | - | ปุ่ม Continue |
| `continueLabel` | `Text` | - | ข้อความปุ่ม Continue |
| `shakeDegrees` | `float` | `12f` | มุมเอียงสูงสุด |
| `shakeHz` | `float` | `2.2f` | ส่ายกี่ครั้งต่อวินาที |
| `shakeSlide` | `float` | `10f` | เลื่อนซ้ายขวาเท่าไร |
| `IsShowing` | `bool` | `> root != null && root.activeSelf` | หน้านี้โชว์อยู่ไหม |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `ContinueRequested` — เรียกเมื่อผู้เล่นกด Continue

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตอนสร้าง |
| `OnDestroy` | private | ตอนถูกทำลาย |
| `Show` | public | โชว์หน้าของ `map` (null = ไม่มีรูปขวด) ปุ่ม Continue รับการกดหลัง `inputDelaySeconds` วินาที (เวลาจริง) |
| `Update` | private | เรียกทุกเฟรม |
| `Hide` | public | ซ่อนหน้านี้ |
| `UnlockAfter` | private | รอแล้วปลดล็อกปุ่ม Continue |
| `OnContinue` | private | เมื่อกด Continue |

**เงื่อนไขที่ใช้ในการทำงาน**

- ผูกปุ่ม Continue
- ถอดปุ่ม Continue
- มีชุดข้อความ
- ใส่หัวข้อ
- ใส่ข้อความปุ่ม
- มีรูปขวด
- ใส่ชื่อแมพ
- โชว์หน้า
- หยุดการรอเก่า
- ไม่โชว์หรือไม่มีขวดก็ข้าม
- ยังไม่จำตำแหน่งเดิม
- หยุดการรอ
- ซ่อนหน้า
- ไม่มีปุ่มก็จบ
- ยังไม่ครบเวลา
- เลือกปุ่มให้คีย์บอร์ด/จอยกดได้
- หน้าไม่โชว์ก็ข้าม

## โค้ดทั้งหมด

โค้ดเต็มของทุก script ในโฟลเดอร์นี้ ทุกบรรทัดมีคำอธิบายภาษาไทยท้ายบรรทัด (`// ...`)

<details>
<summary><b>BossHud.cs</b> (276 บรรทัด)</summary>

```csharp
using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.SceneManagement; // ใช้โหลดหน้าปกเกม
using UnityEngine.UI; // ใช้ Image, Text, Button
using WeatherForSale.Boss; // ใช้ระบบบอส

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// หน้าจอระหว่างสู้บอส: ชื่อและหลอดเลือดบอส นาฬิกา (บนกลาง) แบนเนอร์เตือน ("Tempest is tired!")
    /// แฟลชแดงเมื่อแซมโดนเหวี่ยง แฟลชขาวตอนฟ้าผ่า และแผง Game Over / Boss Sealed
    /// ฟังการต่อสู้อย่างเดียว ไม่เปลี่ยนอะไร ยกเว้นผ่านปุ่มในแผง (story-008 ข้อ 3-6)
    /// </summary>
    public sealed class BossHud : MonoBehaviour // HUD ฉากบอส
    {
        [SerializeField] private BossFightController fight; // ตัวคุมการสู้บอส
        [SerializeField] private TempestBoss boss; // บอส Tempest

        [Header("Boss bar")] // หัวข้อ: หลอดเลือดบอส
        [SerializeField, Tooltip("Boss bar fill (Image type Filled, horizontal).")] private Image bossFill; // ส่วนเติมของหลอดเลือด
        [SerializeField, Tooltip("Pale trail behind the fill that catches up after a hit (Image type Filled, horizontal).")] private Image bossTrail; // แถบจางที่ไล่ตามหลังโดนตี
        [SerializeField, Min(0f), Tooltip("Seconds after a hit before the trail starts to follow.")] private float trailDelay = 0.5f; // รอกี่วินาทีก่อนแถบจางไล่ตาม
        [SerializeField, Min(0.01f), Tooltip("How fast the trail catches up, bar widths per second.")] private float trailSpeed = 0.4f; // ความเร็วที่แถบจางไล่ตาม
        [SerializeField] private Text bossNameText; // ชื่อบอส

        [Header("Clock and banner")] // หัวข้อ: นาฬิกาและแบนเนอร์
        [SerializeField] private Text timerText; // ข้อความเวลา
        [SerializeField] private Text bannerText; // ข้อความแบนเนอร์
        [SerializeField] private Image hurtFlash; // แฟลชแดงตอนโดน
        [SerializeField] private Image whiteFlash; // แฟลชขาวตอนฟ้าผ่า

        [Header("Result panel")] // หัวข้อ: แผงผลลัพธ์
        [SerializeField] private GameObject resultPanel; // แผงผลลัพธ์
        [SerializeField] private Text resultTitle; // หัวข้อผลลัพธ์
        [SerializeField] private Button resultButton; // ปุ่มในแผงผลลัพธ์
        [SerializeField] private Text resultButtonLabel; // ข้อความปุ่ม
        [Header("Game Over (lose): full-screen picture with Try Again and Quit")] // หัวข้อ: หน้าแพ้บอส
        [SerializeField, Tooltip("Full-screen Game Over picture (Sam reaching for the bottle) with its two buttons.")] private GameObject gameOverScreen; // หน้าแพ้แบบภาพเต็มจอ
        [SerializeField, Tooltip("Try Again: restarts the boss fight.")] private Button gameOverRetryButton; // ปุ่มลองใหม่
        [SerializeField, Tooltip("Quit: plays the Bad Ending, then goes back to the title screen.")] private Button gameOverQuitButton; // ปุ่มยอมแพ้
        [Header("Bad Ending (after Quit)")] // หัวข้อ: ฉากจบแย่
        [SerializeField, Tooltip("Root of the Bad Ending: the ruined-town picture, then a black screen with the words.")] private GameObject badEndingScreen; // ฉาก Bad Ending
        [SerializeField, Tooltip("The ruined-town picture shown first.")] private GameObject badEndingPicture; // ภาพเมืองพัง
        [SerializeField, Tooltip("Black screen with the words 'Bad Ending', shown after the picture.")] private GameObject badEndingBlack; // จอดำข้อความ Bad Ending
        [SerializeField, Min(0.5f), Tooltip("Seconds the ruined-town picture stays.")] private float badEndingPictureSeconds = 4f; // เวลาโชว์ภาพเมืองพัง
        [SerializeField, Min(0.5f), Tooltip("Seconds the black 'Bad Ending' screen stays before the title.")] private float badEndingTextSeconds = 2.5f; // เวลาโชว์จอดำ
        [SerializeField, Tooltip("Scene loaded after the Bad Ending.")] private string titleScene = "Title"; // ฉากหน้าปกเกม
        [SerializeField, Tooltip("The three secret stars on the Victory panel, left to right; lit by the fight's time, shown only on a win.")] private Image[] secretStars; // ดาวลับสามดวง
        [SerializeField] private Sprite secretStarFull; // รูปดาวลับเต็ม
        [SerializeField] private Sprite secretStarEmpty; // รูปดาวลับว่าง
        [SerializeField, Tooltip("Row holding the three stars (hidden unless won).")] private RectTransform specialStar; // แถวดาว (โชว์เมื่อชนะ)
        [SerializeField, Tooltip("Saves the best secret stars when the boss is sealed.")] private WeatherForSale.Progress.ProgressService progress; // ข้อมูลเซฟ
        [SerializeField, Min(0.05f), Tooltip("Seconds the special star takes to pop in.")] private float starPopSeconds = 0.45f; // เวลาเด้งของดาว

        private float starPop = -1f; // ความคืบหน้าการเด้งดาว (-1 = ไม่เด้ง)
        private Vector2? titleHome; // ตำแหน่งเดิมของหัวข้อ
        [SerializeField, Tooltip("Title position when no stars show (Game Over / Time Up): the middle of the space above the button.")] // คำอธิบายใน Inspector
        private Vector2 titleWithoutStars = new Vector2(0f, 40f); // ตำแหน่งหัวข้อตอนไม่มีดาว

        private BossResult? shownResult; // ผลที่โชว์อยู่
        private float trailFollowAt; // เวลาที่แถบจางเริ่มไล่
        private Coroutine bannerRoutine; // coroutine ของแบนเนอร์

        private void OnEnable() // ตอนเปิดใช้: ผูกอีเวนต์
        {
            fight.PlayerHit += OnPlayerHit; // แซมโดนตี
            boss.HpChanged += OnBossHp; // เลือดบอสเปลี่ยน
            boss.StateChanged += OnBossState; // สถานะบอสเปลี่ยน
            boss.PatternStarted += OnPattern; // บอสเริ่มท่าโจมตี
            boss.PhaseChanged += OnPhaseChanged; // บอสเปลี่ยนเฟส
            fight.CrystalCollected += OnCrystalCollected; // เก็บคริสตัล
            boss.SuctionFailed += OnSuctionFailed; // ดูดบอสพลาด
            fight.Flashed += OnLightning; // ฟ้าผ่า
            fight.Finished += OnFinished; // จบการต่อสู้
            if (resultButton != null) resultButton.onClick.AddListener(OnResultButton); // ปุ่มผลลัพธ์
            if (gameOverRetryButton != null) gameOverRetryButton.onClick.AddListener(OnRetry); // ปุ่มลองใหม่
            if (gameOverQuitButton != null) gameOverQuitButton.onClick.AddListener(OnQuit); // ปุ่มยอมแพ้
        }

        private void OnDisable() // ตอนปิด: ถอดอีเวนต์
        {
            fight.PlayerHit -= OnPlayerHit; // ถอดแซมโดนตี
            boss.HpChanged -= OnBossHp; // ถอดเลือดบอส
            boss.StateChanged -= OnBossState; // ถอดสถานะบอส
            boss.PatternStarted -= OnPattern; // ถอดท่าโจมตี
            boss.PhaseChanged -= OnPhaseChanged; // ถอดเปลี่ยนเฟส
            fight.CrystalCollected -= OnCrystalCollected; // ถอดเก็บคริสตัล
            boss.SuctionFailed -= OnSuctionFailed; // ถอดดูดพลาด
            fight.Flashed -= OnLightning; // ถอดฟ้าผ่า
            fight.Finished -= OnFinished; // ถอดจบการต่อสู้
            if (resultButton != null) resultButton.onClick.RemoveListener(OnResultButton); // ถอดปุ่มผลลัพธ์
            if (gameOverRetryButton != null) gameOverRetryButton.onClick.RemoveListener(OnRetry); // ถอดปุ่มลองใหม่
            if (gameOverQuitButton != null) gameOverQuitButton.onClick.RemoveListener(OnQuit); // ถอดปุ่มยอมแพ้
        }

        private void Start() // ตอนเริ่มฉาก
        {
            if (resultPanel != null) resultPanel.SetActive(false); // ซ่อนแผงผลลัพธ์
            if (bossNameText != null) bossNameText.text = fight.Config.bossName; // ใส่ชื่อบอส
            if (bannerText != null) bannerText.text = ""; // ล้างแบนเนอร์
            if (hurtFlash != null) hurtFlash.color = Color.clear; // แฟลชแดงใส
            if (whiteFlash != null) whiteFlash.color = Color.clear; // แฟลชขาวใส
            OnBossHp(boss.Hp, boss.MaxHp); // วาดหลอดเลือดเริ่มต้น
            ShowBanner(fight.Config.introBanner, fight.Config.introSeconds); // โชว์แบนเนอร์เปิดฉาก
        }

        private int shownSeconds = -1; // วินาทีที่โชว์บนนาฬิกาอยู่ (-1 = ยังไม่โชว์)

        private void Update() // เรียกทุกเฟรม
        {
            if (timerText == null) return; // ไม่มีนาฬิกาก็ข้าม
            int seconds = Mathf.CeilToInt(fight.TimeRemaining); // เวลาที่เหลือปัดขึ้น
            if (seconds != shownSeconds) // วินาทีเปลี่ยน ค่อยสร้างข้อความใหม่ (ไม่สร้างทุกเฟรม)
            {
                shownSeconds = seconds; // จำวินาทีที่โชว์
                timerText.text = (seconds / 60) + ":" + (seconds % 60).ToString("00"); // โชว์ m:ss
                timerText.color = seconds <= 30 ? new Color(1f, 0.86f, 0.1f) : Color.white; // เหลือไม่เกิน 30 วิเป็นสีเหลือง
            }

            if (bossTrail != null && bossFill != null && Time.time >= trailFollowAt && bossTrail.fillAmount > bossFill.fillAmount) // ถึงเวลาแถบจางไล่ตาม
                bossTrail.fillAmount = Mathf.MoveTowards(bossTrail.fillAmount, bossFill.fillAmount, trailSpeed * Time.deltaTime); // เลื่อนแถบจางลงหาหลอดจริง

            FadeFlash(hurtFlash, 1.6f); // ค่อยๆ จางแฟลชแดง
            FadeFlash(whiteFlash, 6f); // ค่อยๆ จางแฟลชขาว
        }

        private static void FadeFlash(Image flash, float speed) // ลดความทึบของแฟลช
        {
            if (flash == null || flash.color.a <= 0f) return; // ไม่มีหรือใสแล้วก็ข้าม
            Color c = flash.color; // สีปัจจุบัน
            c.a = Mathf.Max(0f, c.a - Time.deltaTime * speed); // ลดความทึบ
            flash.color = c; // ใส่สีกลับ
        }

        private void OnBossHp(int current, int max) // เมื่อเลือดบอสเปลี่ยน
        {
            float fill = max > 0 ? (float)current / max : 0f; // สัดส่วนเลือด
            if (bossFill != null) bossFill.fillAmount = fill; // ตั้งหลอดจริง
            if (bossTrail != null && bossTrail.fillAmount < fill) bossTrail.fillAmount = fill; // เลือดเพิ่มก็ให้แถบจางขึ้นตาม
            trailFollowAt = Time.time + trailDelay; // ตั้งเวลาให้แถบจางเริ่มไล่
        }

        private void OnPlayerHit() // เมื่อแซมโดนตี
        {
            if (hurtFlash != null) hurtFlash.color = new Color(1f, 0.1f, 0.1f, 0.35f); // แฟลชแดง
        }

        private void OnLightning() // เมื่อฟ้าผ่า
        {
            if (whiteFlash != null) whiteFlash.color = new Color(1f, 1f, 1f, 0.55f); // แฟลชขาว
        }

        private void OnBossState(BossState state) // เมื่อสถานะบอสเปลี่ยน
        {
            if (state == BossState.Tired) ShowBanner(fight.Config.tiredBanner, fight.Config.tiredWarnSeconds + 1.5f); // บอสเหนื่อยโชว์คำเตือน
            else if (state == BossState.Suction) HideBanner(); // ตอนดูดซ่อนแบนเนอร์ (HUD ดูดมีหัวข้อเอง)
        }

        private void OnPattern(string patternName) => ShowBanner(patternName + "!", 1.6f); // โชว์ชื่อท่าโจมตี

        private void OnPhaseChanged(int phase) => ShowBanner(phase >= 3 ? fight.Config.phase3Banner : fight.Config.phase2Banner, 2.4f); // โชว์แบนเนอร์เฟสใหม่

        private void OnCrystalCollected() => ShowBanner(fight.Config.itemBanner, 2.4f); // โชว์แบนเนอร์เก็บคริสตัล

        private void OnSuctionFailed() => ShowBanner(fight.Config.recoveredBanner, 1.4f); // โชว์แบนเนอร์บอสฟื้น

        private void OnFinished(BossResult result) // เมื่อจบการต่อสู้
        {
            shownResult = result; // จำผลไว้
            if (result != BossResult.Won && gameOverScreen != null) // แพ้หรือหมดเวลา: หน้าภาพเต็มจอ
            {
                if (bannerText != null) bannerText.text = ""; // ล้างแบนเนอร์
                gameOverScreen.SetActive(true); // โชว์ภาพแซมเอื้อมหยิบขวด พร้อม Try Again / Quit
                gameOverScreen.transform.SetAsLastSibling(); // วาดทับปุ่มเมนูและ HUD
                return; // ไม่ใช้การ์ดผลลัพธ์
            }
            if (resultPanel != null) resultPanel.SetActive(true); // โชว์แผงผลลัพธ์
            BossConfig c = fight.Config; // ค่าตั้งบอส
            bool won = result == BossResult.Won; // ชนะไหม
            if (resultTitle != null) // มีหัวข้อ
            {
                resultTitle.text = won ? c.victoryTitle : result == BossResult.TimeUp ? c.timeUpTitle : c.gameOverTitle; // ข้อความตามผล
                resultTitle.color = won ? new Color(0.55f, 1f, 0.6f) : new Color(1f, 0.4f, 0.35f); // เขียวเมื่อชนะ แดงเมื่อแพ้
            }
            if (resultButtonLabel != null) resultButtonLabel.text = won ? c.victoryButton : c.restartLabel; // ข้อความปุ่มตามผล
            if (bannerText != null) bannerText.text = ""; // ล้างแบนเนอร์
            if (resultTitle != null) // มีหัวข้อ
            {
                titleHome ??= resultTitle.rectTransform.anchoredPosition; // จำตำแหน่งเดิมครั้งแรก
                resultTitle.rectTransform.anchoredPosition = won ? titleHome.Value : titleWithoutStars; // ไม่มีดาวก็ย้ายหัวข้อลง
            }
            if (specialStar != null) // มีแถวดาว
            {
                specialStar.gameObject.SetActive(won); // โชว์ดาวเมื่อชนะ
                specialStar.localScale = Vector3.zero; // เริ่มจากขนาด 0
                starPop = won ? 0f : -1f; // เริ่มเด้งเมื่อชนะ
            }
            int earned = fight.SecretStars; // ดาวลับที่ได้
            for (int i = 0; secretStars != null && i < secretStars.Length; i++) // ไล่ดาวลับ
                if (secretStars[i] != null) secretStars[i].sprite = i < earned ? secretStarFull : secretStarEmpty; // ดาวเต็มหรือว่าง
            if (won && progress != null) progress.RecordSecretStars(earned); // ชนะแล้วเซฟดาวลับ
        }

        private void LateUpdate() // เรียกท้ายเฟรม
        {
            if (starPop < 0f || specialStar == null) return; // ไม่ได้เด้งอยู่ก็ข้าม
            starPop = Mathf.Min(1f, starPop + Time.unscaledDeltaTime / starPopSeconds); // เดินความคืบหน้าการเด้ง
            float s = starPop < 0.7f ? Mathf.Lerp(0f, 1.25f, starPop / 0.7f) : Mathf.Lerp(1.25f, 1f, (starPop - 0.7f) / 0.3f); // ขยายเกินไป 1.25 แล้วหดกลับ 1
            specialStar.localScale = Vector3.one * s; // ตั้งขนาดดาว
            if (starPop >= 1f) starPop = -1f; // เด้งเสร็จแล้ว
        }

        private void OnResultButton() // กดปุ่มในแผงผลลัพธ์
        {
            if (shownResult == BossResult.Won) fight.Continue(); // ชนะไปต่อ
            else fight.Restart(); // แพ้เริ่มใหม่
        }

        private void OnRetry() => fight.Restart(); // ลองใหม่: โหลดฉากบอสใหม่

        private void OnQuit() // ยอมแพ้: เล่นฉาก Bad Ending แล้วกลับหน้าปก
        {
            if (gameOverQuitButton != null) gameOverQuitButton.interactable = false; // กันกดซ้ำ
            if (gameOverRetryButton != null) gameOverRetryButton.interactable = false; // กันกดลองใหม่ระหว่างฉาก
            StartCoroutine(BadEnding()); // เริ่มลำดับฉากจบแย่
        }

        private IEnumerator BadEnding() // ภาพเมืองพัง → จอดำ "Bad Ending" → หน้าปก
        {
            Time.timeScale = 1f; // คืนเวลาปกติเผื่อถูกหยุด
            AudioListener.pause = false; // คืนเสียง
            if (gameOverScreen != null) gameOverScreen.SetActive(false); // ปิดหน้าแพ้
            if (badEndingScreen != null) badEndingScreen.SetActive(true); // เปิดฉากจบแย่
            if (badEndingScreen != null) badEndingScreen.transform.SetAsLastSibling(); // วาดทับทุกอย่าง
            if (badEndingBlack != null) badEndingBlack.SetActive(false); // จอดำยังไม่ขึ้น
            if (badEndingPicture != null) badEndingPicture.SetActive(true); // โชว์ภาพเมืองพัง
            yield return new WaitForSecondsRealtime(badEndingPictureSeconds); // ค้างภาพไว้
            if (badEndingPicture != null) badEndingPicture.SetActive(false); // ปิดภาพ
            if (badEndingBlack != null) badEndingBlack.SetActive(true); // จอดำข้อความ Bad Ending
            yield return new WaitForSecondsRealtime(badEndingTextSeconds); // ค้างข้อความไว้
            if (Application.CanStreamedLevelBeLoaded(titleScene)) SceneManager.LoadScene(titleScene); // กลับหน้าปก
            else Debug.LogWarning("[BossHud] Scene '" + titleScene + "' is not in Build Settings."); // เตือนถ้าไม่มีฉาก
        }

        private void HideBanner() // ซ่อนแบนเนอร์
        {
            if (bannerText == null) return; // ไม่มีแบนเนอร์ก็ข้าม
            if (bannerRoutine != null) StopCoroutine(bannerRoutine); // หยุดแบนเนอร์เก่า
            bannerRoutine = null; // ลืม coroutine
            bannerText.text = ""; // ล้างข้อความ
        }

        private void ShowBanner(string text, float seconds) // โชว์แบนเนอร์
        {
            if (bannerText == null) return; // ไม่มีแบนเนอร์ก็ข้าม
            if (bannerRoutine != null) StopCoroutine(bannerRoutine); // หยุดแบนเนอร์เก่า
            bannerRoutine = StartCoroutine(BannerRoutine(text, seconds)); // เริ่มแบนเนอร์ใหม่
        }

        private IEnumerator BannerRoutine(string text, float seconds) // ลำดับโชว์แล้วจางแบนเนอร์
        {
            bannerText.text = text; // ใส่ข้อความ
            Color c = bannerText.color; // สีปัจจุบัน
            c.a = 1f; // ทึบเต็ม
            bannerText.color = c; // ใส่สี
            yield return new WaitForSeconds(Mathf.Max(0.1f, seconds - 0.4f)); // ค้างไว้ก่อนจาง
            for (float t = 0f; t < 0.4f; t += Time.deltaTime) // จางใน 0.4 วินาที
            {
                c.a = 1f - t / 0.4f; // ลดความทึบ
                bannerText.color = c; // ใส่สี
                yield return null; // รอเฟรมถัดไป
            }
            bannerText.text = ""; // ล้างข้อความ
        }
    }
}
```

</details>

<details>
<summary><b>DeviceKind.cs</b> (23 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ Application และ SystemInfo
using UnityEngine.InputSystem; // ใช้ Touchscreen

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// บอกว่าเครื่องนี้เป็นมือถือหรือแท็บเล็ต (ควรโชว์จอยสติ๊กและปุ่มกระโดด) หรือเป็น PC (ซ่อน)
    /// PC ที่มีจอสัมผัสยังนับเป็น PC; iPad รุ่นใหม่บอกเบราว์เซอร์ว่าเป็น Mac จึงดูว่า "Mac ที่มีจอสัมผัส" = iPad
    /// </summary>
    public static class DeviceKind // ตัวเช็กชนิดเครื่อง
    {
        /// <summary>true บนมือถือ แท็บเล็ต และ iPad; false บน PC และ Mac (รวม PC จอสัมผัส)</summary>
        public static bool IsTouchDevice // เป็นเครื่องจอสัมผัสแบบพกพาไหม
        {
            get // คำนวณตอนอ่าน
            {
                if (Application.isMobilePlatform) return true; // มือถือ / แท็บเล็ต Android / iPhone
                if (Touchscreen.current == null) return false; // ไม่มีจอสัมผัส = PC
                return SystemInfo.operatingSystem.Contains("Mac"); // Mac ไม่มีจอสัมผัส จึงเป็น iPad ที่แจ้งตัวเป็น Mac
            }
        }
    }
}
```

</details>

<details>
<summary><b>FpsOverlay.cs</b> (62 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ MonoBehaviour และ GUI

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// ตัวเลข fps เล็กๆ สำหรับทดสอบบนเครื่องจริง สร้างเองตอนเริ่มเกม และโชว์เฉพาะเมื่อ URL ของเว็บบิลด์มีคำว่า
    /// <c>fps</c> (เช่น <c>index.html?fps</c>) Editor และผู้เล่นทั่วไปจึงไม่เห็น โชว์ fps เฉลี่ย เฟรมที่ช้าที่สุด
    /// และ fps ต่ำสุดที่เคยเจอ (story-001 ข้อ 7)
    /// </summary>
    public sealed class FpsOverlay : MonoBehaviour // ตัวโชว์ fps
    {
        private const float WindowSeconds = 1f; // เฉลี่ยทุก 1 วินาที

        private GUIStyle style; // รูปแบบตัวหนังสือ
        private float windowTime; // เวลาสะสมในช่วงนี้
        private int windowFrames; // จำนวนเฟรมในช่วงนี้
        private float windowWorst; // เฟรมช้าสุดในช่วงนี้
        private float shownFps; // fps ที่โชว์
        private float shownWorstMs; // มิลลิวินาทีเฟรมช้าสุดที่โชว์
        private float lowestFps = float.MaxValue; // fps ต่ำสุดที่เคยเจอ

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] // เรียกเองหลังโหลดฉากแรก
        private static void Create() // สร้างตัวโชว์ fps
        {
            bool wanted = !Application.isEditor // ไม่ใช่ใน Editor
                          && !string.IsNullOrEmpty(Application.absoluteURL) && Application.absoluteURL.Contains("fps"); // และ URL มี ?fps
            if (!wanted) return; // ไม่ได้ขอก็ไม่สร้าง
            var go = new GameObject("FpsOverlay"); // วัตถุใหม่
            DontDestroyOnLoad(go); // อยู่ข้ามฉาก
            go.AddComponent<FpsOverlay>(); // เพิ่มสคริปต์นี้
        }

        private void Update() // เรียกทุกเฟรม
        {
            float dt = Time.unscaledDeltaTime; // เวลาเฟรมนี้ (ไม่สนการหยุดเกม)
            windowTime += dt; // สะสมเวลา
            windowFrames++; // นับเฟรม
            if (dt > windowWorst) windowWorst = dt; // จำเฟรมช้าสุด
            if (windowTime < WindowSeconds) return; // ยังไม่ครบช่วงก็รอ

            shownFps = windowFrames / windowTime; // คำนวณ fps เฉลี่ย
            shownWorstMs = windowWorst * 1000f; // แปลงเป็นมิลลิวินาที
            if (Time.unscaledTime > 3f && shownFps < lowestFps) lowestFps = shownFps; // จำ fps ต่ำสุด (ข้ามช่วงเริ่มเกม)
            windowTime = 0f; // เริ่มช่วงใหม่
            windowFrames = 0; // ล้างตัวนับเฟรม
            windowWorst = 0f; // ล้างเฟรมช้าสุด
        }

        private void OnGUI() // วาด GUI
        {
            style ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold }; // สร้างรูปแบบตัวหนา ครั้งแรก
            style.fontSize = Mathf.Max(16, Screen.height / 36); // ขนาดตัวอักษรตามจอ
            string low = lowestFps == float.MaxValue ? "-" : lowestFps.ToString("0"); // ข้อความ fps ต่ำสุด
            string text = shownFps.ToString("0") + " fps  worst " + shownWorstMs.ToString("0") + " ms  low " + low; // ข้อความที่จะโชว์
            var rect = new Rect(Screen.width * 0.5f - Screen.width * 0.25f, Screen.height - style.fontSize * 2f, Screen.width * 0.5f, style.fontSize * 1.8f); // กรอบล่างกลางจอ
            style.normal.textColor = Color.black; // สีเงาดำ
            GUI.Label(new Rect(rect.x + 2f, rect.y + 2f, rect.width, rect.height), text, style); // วาดเงา
            style.normal.textColor = shownFps < 30f ? new Color(1f, 0.35f, 0.3f) : Color.white; // ต่ำกว่า 30 fps เป็นสีแดง
            GUI.Label(rect, text, style); // วาดตัวหนังสือจริง
        }
    }
}
```

</details>

<details>
<summary><b>GlideControlsHint.cs</b> (67 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.InputSystem; // ใช้ Touchscreen
using UnityEngine.UI; // ใช้ Text
using WeatherForSale.Obby; // ใช้ PlayerController และ GlideMode

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// คำใบ้ปุ่มเล็กๆ ล่างจอ โชว์เฉพาะตอนร่อน: สองแถวของปุ่มกลมกับคำอธิบาย ("W  Ascend", "S  Descend")
    /// บนจอสัมผัสจะเปลี่ยนเป็นปุ่มมือถือ (ใช้เงื่อนไขเดียวกับ <see cref="TouchControls"/>)
    /// ข้อความตั้งใน Inspector ได้ แสดงผลอย่างเดียว (story-004, Valley 1)
    /// </summary>
    public sealed class GlideControlsHint : MonoBehaviour // คำใบ้ปุ่มตอนร่อน
    {
        [SerializeField] private PlayerController player; // ตัวผู้เล่น
        [SerializeField, Tooltip("Shown while gliding, hidden otherwise.")] private GameObject root; // กลุ่มคำใบ้
        [SerializeField] private Text ascendKey; // ปุ่มบินขึ้น
        [SerializeField] private Text ascendLabel; // คำอธิบายบินขึ้น
        [SerializeField] private Text descendKey; // ปุ่มบินลง
        [SerializeField] private Text descendLabel; // คำอธิบายบินลง

        [Header("Keyboard")] // หัวข้อ: คีย์บอร์ด
        [SerializeField] private string keyboardAscendKey = "W"; // ปุ่มบินขึ้นบนคีย์บอร์ด
        [SerializeField] private string keyboardAscendLabel = "Ascend"; // คำอธิบายบินขึ้นบนคีย์บอร์ด
        [SerializeField] private string keyboardDescendKey = "S"; // ปุ่มบินลงบนคีย์บอร์ด
        [SerializeField] private string keyboardDescendLabel = "Descend"; // คำอธิบายบินลงบนคีย์บอร์ด

        [Header("Touch")] // หัวข้อ: จอสัมผัส
        [SerializeField] private string touchAscendKey = "STICK"; // ปุ่มบินขึ้นบนมือถือ
        [SerializeField] private string touchAscendLabel = "Push Up to Ascend"; // คำอธิบายบินขึ้นบนมือถือ
        [SerializeField] private string touchDescendKey = "STICK"; // ปุ่มบินลงบนมือถือ
        [SerializeField] private string touchDescendLabel = "Pull Back to Descend"; // คำอธิบายบินลงบนมือถือ

        private GlideMode glide; // ระบบร่อนของผู้เล่น
        private int shownMode = -1; // โหมดที่โชว์อยู่: 0 คีย์บอร์ด, 1 สัมผัส

        private void Awake() // ตอนสร้าง
        {
            if (root != null) root.SetActive(false); // ซ่อนคำใบ้ไว้ก่อน
        }

        private void Update() // เรียกทุกเฟรม
        {
            if (player == null || root == null) return; // ไม่มีผู้เล่นหรือคำใบ้ก็ข้าม
            if (glide == null) player.TryGetComponent(out glide); // หา GlideMode (เพิ่มตอนร่อนครั้งแรก)
            bool show = glide != null && glide.IsGliding; // กำลังร่อนอยู่ไหม
            if (root.activeSelf != show) root.SetActive(show); // โชว์เมื่อร่อน ซ่อนเมื่อไม่ร่อน
            if (!show) return; // ไม่ได้ร่อนก็จบ

            int mode = DeviceKind.IsTouchDevice ? 1 : 0; // มือถือ/iPad ใช้คำแนะนำแบบแตะ PC ใช้ปุ่มคีย์บอร์ด
            if (mode == shownMode) return; // โหมดเดิมไม่ต้องเปลี่ยน
            shownMode = mode; // จำโหมดใหม่
            bool touch = mode == 1; // เป็นโหมดสัมผัสไหม
            Set(ascendKey, touch ? touchAscendKey : keyboardAscendKey); // ใส่ปุ่มบินขึ้น
            Set(ascendLabel, touch ? touchAscendLabel : keyboardAscendLabel); // ใส่คำอธิบายบินขึ้น
            Set(descendKey, touch ? touchDescendKey : keyboardDescendKey); // ใส่ปุ่มบินลง
            Set(descendLabel, touch ? touchDescendLabel : keyboardDescendLabel); // ใส่คำอธิบายบินลง
        }

        private static void Set(Text text, string value) // ใส่ข้อความ
        {
            if (text == null) return; // ไม่มีช่องก็ข้าม
            text.text = value; // ใส่ข้อความ
            text.resizeTextForBestFit = true; // คำยาวให้ตัวเล็กลงพอดีวงกลม
        }
    }
}
```

</details>

<details>
<summary><b>LoadingScreen.cs</b> (137 บรรทัด)</summary>

```csharp
using System; // ใช้ Action
using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // ใช้ MonoBehaviour, Animator
using UnityEngine.SceneManagement; // ใช้โหลดฉากแบบ async
using UnityEngine.UI; // ใช้ Text
using WeatherForSale.Shop; // ใช้ MapEntry, ShopUiConfig, ShopAudioSettings, ShopStrings

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// หน้าโหลดเต็มจอหลังเลือกแมพถูก: แซมวิ่งอยู่กับที่ มองจากด้านข้างหันซ้าย เหนือชื่อแมพและ "Loading..."
    /// แซมเป็นโมเดล 3D บนเวทีนอกจอที่กล้องเรนเดอร์ลง RenderTexture ให้ RawImage โชว์ เวทีเปิดเฉพาะตอนหน้านี้โชว์
    /// ฉากถัดไปโหลดด้วย <see cref="SceneManager.LoadSceneAsync(string, LoadSceneMode)"/> และเปิดหลังครบเวลาขั้นต่ำ
    /// ถ้าฉากไม่อยู่ใน Build จะเตือน ซ่อนหน้า และเรียก <see cref="LoadFailed"/> แทนการ throw (story-002 ข้อ 5)
    /// </summary>
    public sealed class LoadingScreen : MonoBehaviour // หน้าโหลด
    {
        private static readonly int SpeedId = Animator.StringToHash("Speed"); // รหัสพารามิเตอร์ Speed ของ Animator
        private static readonly int GroundedId = Animator.StringToHash("Grounded"); // รหัสพารามิเตอร์ Grounded ของ Animator

        [SerializeField] private ShopUiConfig config; // ค่าตั้ง UI
        [SerializeField] private ShopAudioSettings settings; // ค่าตั้งเสียงและการลดการเคลื่อนไหว
        [SerializeField] private ShopStrings strings; // ข้อความในเกม
        [SerializeField, Tooltip("Screen root; shown and hidden.")] // คำอธิบายใน Inspector
        private GameObject root; // ตัวหน้าจอ
        [SerializeField, Tooltip("Off-screen stage holding Sam and the camera that renders him; switched on with the screen.")] // คำอธิบายใน Inspector
        private GameObject samStage; // เวทีนอกจอของแซม
        [SerializeField, Tooltip("Animator on Sam (Sam.controller: Speed 1 = run).")] // คำอธิบายใน Inspector
        private Animator samAnimator; // Animator ของแซม
        [SerializeField] private Text mapNameText; // ชื่อแมพ
        [SerializeField] private Text loadingText; // ข้อความ Loading

        private Coroutine routine; // coroutine การโหลด

        /// <summary>เรียกเมื่อโหลดฉากเป้าหมายไม่ได้ (ไม่อยู่ใน Build)</summary>
        public event Action<MapEntry> LoadFailed; // อีเวนต์โหลดไม่สำเร็จ

        /// <summary>true ขณะหน้านี้โชว์อยู่</summary>
        public bool IsShowing => root != null && root.activeSelf; // หน้าโหลดโชว์อยู่ไหม

        /// <summary>โชว์หน้าของ <paramref name="map"/> และโหลดฉาก โดยค้างหน้าไว้อย่างน้อย <paramref name="minSeconds"/> วินาที</summary>
        public void Begin(MapEntry map, float minSeconds) // เริ่มโหลดแมพ
        {
            if (map == null) return; // ไม่มีแมพก็ข้าม
            if (routine != null) StopCoroutine(routine); // หยุดการโหลดเก่า
            Show(map); // โชว์หน้าโหลด
            routine = StartCoroutine(LoadRoutine(map, map.sceneName, Mathf.Max(0f, minSeconds))); // เริ่มโหลด
        }

        /// <summary>หน้าเดียวกัน (แซมวิ่ง) แต่ไม่มีชื่อแมพ มีแค่ <paramref name="label"/> แล้วโหลด <paramref name="sceneName"/> (เช่นก่อนคัตซีน หรือกลับร้าน)</summary>
        public void BeginScene(string sceneName, string label, float minSeconds) // เริ่มโหลดฉากพร้อมข้อความ
        {
            if (routine != null) StopCoroutine(routine); // หยุดการโหลดเก่า
            ShowLabel(label); // โชว์หน้าโหลด
            routine = StartCoroutine(LoadRoutine(null, sceneName, Mathf.Max(0f, minSeconds))); // เริ่มโหลด
        }

        /// <summary>โชว์หน้าโดยไม่มีชื่อแมพ ข้อความเป็น <paramref name="label"/> สีขาว</summary>
        public void ShowLabel(string label) // โชว์หน้าโหลดแบบมีแต่ข้อความ
        {
            if (mapNameText != null) mapNameText.gameObject.SetActive(false); // ซ่อนชื่อแมพ
            if (loadingText != null) { loadingText.text = label; loadingText.color = Color.white; } // ข้อความสีขาว
            if (root != null) root.SetActive(true); // โชว์หน้าจอ
            if (samStage != null) samStage.SetActive(true); // เปิดเวทีแซม
            StartRunning(); // ให้แซมวิ่ง
        }

        /// <summary>โชว์หน้าของ <paramref name="map"/> โดยไม่โหลดอะไร (พรีวิว/ถ่ายภาพ)</summary>
        public void Show(MapEntry map) // โชว์หน้าโหลด
        {
            if (mapNameText != null) mapNameText.gameObject.SetActive(true); // แสดงชื่อแมพ
            if (mapNameText != null && map != null) mapNameText.text = map.displayName; // ใส่ชื่อแมพ
            if (loadingText != null && strings != null) loadingText.text = strings.loadingLabel; // ใส่ข้อความ Loading
            if (map != null) // มีแมพ: ใช้สีของสภาพอากาศที่จะไป
            {
                if (mapNameText != null) mapNameText.color = map.themeColour; // สีชื่อแมพ
                if (loadingText != null) loadingText.color = map.themeColour; // สีข้อความ Loading
            }
            if (root != null) root.SetActive(true); // โชว์หน้าจอ
            if (samStage != null) samStage.SetActive(true); // เปิดเวทีแซม
            StartRunning(); // ให้แซมวิ่ง
        }

        /// <summary>ซ่อนหน้าและหยุดการรอโหลดที่ค้างอยู่</summary>
        public void Hide() // ซ่อนหน้าโหลด
        {
            if (routine != null) StopCoroutine(routine); // หยุดการโหลด
            routine = null; // ลืม coroutine
            if (root != null) root.SetActive(false); // ซ่อนหน้าจอ
            if (samStage != null) samStage.SetActive(false); // ปิดเวทีแซม
        }

        private void StartRunning() // ให้แซมวิ่งอยู่กับที่
        {
            if (samAnimator == null) return; // ไม่มี Animator ก็ข้าม
            samAnimator.updateMode = AnimatorUpdateMode.UnscaledTime; // เล่นแม้เกมหยุด
            samAnimator.SetBool(GroundedId, true); // อยู่บนพื้น
            samAnimator.SetFloat(SpeedId, 1f); // ความเร็ววิ่ง
            bool still = settings != null && settings.reduceMotion; // ผู้เล่นขอลดการเคลื่อนไหวไหม
            samAnimator.speed = still ? 0f : (config != null ? config.loadingRunSpeed : 1f); // ลดการเคลื่อนไหวก็ค้างท่า
            samAnimator.Update(0f); // อัปเดตท่าทันที
        }

        private void Fail(MapEntry map) // โหลดไม่สำเร็จ: ซ่อนหน้าและแจ้ง
        {
            routine = null; // ลืม coroutine
            Hide(); // ซ่อนหน้าโหลด
            LoadFailed?.Invoke(map); // แจ้งว่าโหลดไม่ได้
        }

        private IEnumerator LoadRoutine(MapEntry map, string sceneName, float minSeconds) // ลำดับการโหลด
        {
            float started = Time.unscaledTime; // เวลาที่เริ่ม

            if (string.IsNullOrEmpty(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName)) // ฉากไม่อยู่ใน Build
            {
                Debug.LogWarning("[LoadingScreen] Scene '" + sceneName + "' for map '" + (map != null ? map.id : "-") // เตือนว่าไม่มีฉาก
                                 + "' is not in Build Settings (File > Build Profiles > Scene List). Staying in the shop."); // ข้อความเตือนต่อ
                while (Time.unscaledTime - started < minSeconds) yield return null; // ค้างหน้าให้ครบเวลาขั้นต่ำ
                Fail(map); // ซ่อนและแจ้งล้มเหลว
                yield break; // จบ
            }

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single); // เริ่มโหลดฉากเบื้องหลัง
            if (op == null) // โหลดไม่ได้
            {
                Debug.LogWarning("[LoadingScreen] LoadSceneAsync returned null for '" + sceneName + "'. Staying in the shop."); // เตือน
                Fail(map); // ซ่อนและแจ้งล้มเหลว
                yield break; // จบ
            }
            op.allowSceneActivation = false; // ยังไม่เปิดฉากใหม่

            while (op.progress < 0.9f || Time.unscaledTime - started < minSeconds) yield return null; // รอโหลดเสร็จ (หยุดที่ 0.9) และครบเวลาขั้นต่ำ
            op.allowSceneActivation = true; // เปิดฉากใหม่
        }
    }
}
```

</details>

<details>
<summary><b>ObbyHud.cs</b> (136 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.UI; // ใช้ Text, Button
using WeatherForSale.Obby; // ใช้ ObbyLevelManager และ Checkpoint

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// หน้าจอของด่าน obby: เวลาที่เหลือ (โชว์ตลอด) ตัวนับการตก แผง "Level complete" และแผง Game Over พร้อมปุ่มเริ่มใหม่
    /// ฟังอีเวนต์ของ <see cref="ObbyLevelManager"/> อย่างเดียว ตรรกะเกมไม่อ้าง UI (story-001 ข้อ 4 และ 5)
    /// </summary>
    public sealed class ObbyHud : MonoBehaviour // HUD ด่าน obby
    {
        [SerializeField] private ObbyLevelManager level; // ตัวคุมด่าน
        [SerializeField] private ObbyLevelConfig config; // ค่าตั้งด่าน

        [Header("Always-on HUD")] // หัวข้อ: HUD ที่โชว์ตลอด
        [SerializeField] private Text timerText; // ข้อความเวลา
        [SerializeField] private Text fallsText; // ข้อความจำนวนตก
        [SerializeField] private Color timerNormalColor = Color.white; // สีเวลาปกติ

        [Header("Game Over")] // หัวข้อ: แผงแพ้
        [SerializeField] private GameObject gameOverPanel; // แผง Game Over
        [SerializeField] private Button gameOverRestartButton; // ปุ่มเริ่มใหม่ในแผงแพ้

        [Header("Level complete")] // หัวข้อ: แผงผ่านด่าน
        [SerializeField] private GameObject completePanel; // แผงผ่านด่าน
        [SerializeField] private Text completeSummaryText; // สรุปผลตอนผ่านด่าน
        [SerializeField] private Button completeRestartButton; // ปุ่มเริ่มใหม่ในแผงผ่านด่าน

        [Header("Checkpoint popup")] // หัวข้อ: ป้ายเช็กพอยต์
        [SerializeField, Tooltip("Text under the timer that pops up when a checkpoint is reached.")] // คำอธิบายใน Inspector
        private Text checkpointPopupText; // ป้ายเด้งตอนถึงเช็กพอยต์
        [SerializeField] private string checkpointPopupMessage = "Checkpoint!"; // ข้อความป้ายเช็กพอยต์
        [SerializeField, Min(0.1f), Tooltip("Seconds the popup stays (it fades out over the last third).")] // คำอธิบายใน Inspector
        private float checkpointPopupSeconds = 1.6f; // ป้ายค้างกี่วินาที

        private float popupTimeLeft; // เวลาป้ายที่เหลือ
        private int shownSeconds = -1; // วินาทีที่โชว์อยู่
        private bool shownWarning; // กำลังโชว์สีเตือนไหม
        private bool? hasSuction; // แมพนี้มีฉากดูดต่อท้ายไหม (ตรวจครั้งเดียว)

        private void Start() // ตอนเริ่มฉาก
        {
            Canvas canvas = GetComponentInParent<Canvas>(); // Canvas ของ HUD
            Transform oldRetry = canvas != null ? canvas.transform.Find("GameplayRetryButton") : null; // ปุ่ม Retry มุมขวาบนในฉากเก่า
            if (oldRetry != null) Destroy(oldRetry.gameObject); // ลบออก (Retry อยู่ในหน้า Paused แล้ว)
            level.StateChanged += OnStateChanged; // ฟังสถานะด่าน
            level.DeathCountChanged += OnDeathCountChanged; // ฟังจำนวนตก
            level.CheckpointReached += OnCheckpointReached; // ฟังการถึงเช็กพอยต์
            if (checkpointPopupText != null) checkpointPopupText.gameObject.SetActive(false); // ซ่อนป้ายไว้ก่อน

            if (gameOverRestartButton != null) gameOverRestartButton.onClick.AddListener(level.RestartLevel); // ปุ่มเริ่มใหม่ตอนแพ้
            if (completeRestartButton != null) completeRestartButton.onClick.AddListener(level.RestartLevel); // ปุ่มเริ่มใหม่ตอนผ่าน

            OnDeathCountChanged(level.DeathCount); // วาดจำนวนตกเริ่มต้น
            OnStateChanged(level.State); // วาดสถานะเริ่มต้น
            RefreshTimer(true); // วาดเวลาเริ่มต้น
        }

        private void OnDestroy() // ตอนถูกทำลาย
        {
            if (level == null) return; // ไม่มีด่านก็ข้าม
            level.StateChanged -= OnStateChanged; // เลิกฟังสถานะ
            level.DeathCountChanged -= OnDeathCountChanged; // เลิกฟังจำนวนตก
            level.CheckpointReached -= OnCheckpointReached; // เลิกฟังเช็กพอยต์
            if (gameOverRestartButton != null) gameOverRestartButton.onClick.RemoveListener(level.RestartLevel); // ถอดปุ่มแพ้
            if (completeRestartButton != null) completeRestartButton.onClick.RemoveListener(level.RestartLevel); // ถอดปุ่มผ่าน
        }

        private void Update() // เรียกทุกเฟรม
        {
            RefreshTimer(false); // อัปเดตเวลาถ้าเปลี่ยน
            UpdatePopup(); // อัปเดตป้ายเช็กพอยต์
        }

        private void RefreshTimer(bool force) // วาดเวลาใหม่
        {
            int seconds = Mathf.CeilToInt(level.RemainingSeconds); // ปัดขึ้น จะเป็น 0:00 เมื่อหมดจริงเท่านั้น
            bool warning = level.RemainingSeconds <= config.lowTimeWarningSeconds; // ใกล้หมดเวลาไหม

            if (seconds != shownSeconds || force) // วินาทีเปลี่ยนหรือบังคับวาด
            {
                shownSeconds = seconds; // จำวินาที
                timerText.text = FormatTime(seconds); // ใส่ข้อความเวลา
            }
            if (warning != shownWarning || force) // สถานะเตือนเปลี่ยนหรือบังคับวาด
            {
                shownWarning = warning; // จำสถานะเตือน
                timerText.color = warning ? new Color(1f, 0.86f, 0.1f) : timerNormalColor; // ใกล้หมดเวลาเป็นสีเหลือง อ่านง่ายกว่าแดง
            }
        }

        private void OnCheckpointReached(Checkpoint checkpoint) // เมื่อถึงเช็กพอยต์
        {
            if (checkpointPopupText == null) return; // ไม่มีป้ายก็ข้าม
            checkpointPopupText.text = checkpointPopupMessage; // ใส่ข้อความ
            checkpointPopupText.gameObject.SetActive(true); // โชว์ป้าย
            popupTimeLeft = checkpointPopupSeconds; // ตั้งเวลาป้าย
        }

        /// <summary>นับถอยหลังป้าย: ตอนแรกเด้งขยายนิดหน่อย แล้วจางในช่วงหนึ่งในสามสุดท้าย</summary>
        private void UpdatePopup() // อัปเดตป้ายเช็กพอยต์
        {
            if (checkpointPopupText == null || popupTimeLeft <= 0f) return; // ไม่มีป้ายหรือหมดเวลาแล้วก็ข้าม
            popupTimeLeft -= Time.deltaTime; // นับถอยหลัง
            float t = 1f - popupTimeLeft / checkpointPopupSeconds; // ความคืบหน้า 0-1
            float scale = t < 0.15f ? Mathf.Lerp(1.4f, 1f, t / 0.15f) : 1f; // ช่วงแรกหดจาก 1.4 เหลือ 1
            checkpointPopupText.rectTransform.localScale = Vector3.one * scale; // ตั้งขนาดป้าย
            Color col = checkpointPopupText.color; // สีปัจจุบัน
            col.a = Mathf.Clamp01(popupTimeLeft / (checkpointPopupSeconds / 3f)); // จางในหนึ่งในสามสุดท้าย
            checkpointPopupText.color = col; // ใส่สี
            if (popupTimeLeft <= 0f) checkpointPopupText.gameObject.SetActive(false); // หมดเวลาซ่อนป้าย
        }

        private void OnDeathCountChanged(int count) // เมื่อจำนวนตกเปลี่ยน
        {
            if (fallsText != null) fallsText.text = "Falls: " + count; // ใส่ข้อความจำนวนตก
        }

        private void OnStateChanged(ObbyLevelState state) // เมื่อสถานะด่านเปลี่ยน
        {
            if (gameOverPanel != null) gameOverPanel.SetActive(state == ObbyLevelState.GameOver); // โชว์แผงแพ้เมื่อ Game Over
            hasSuction ??= FindAnyObjectByType<WeatherForSale.Suction.SuctionStage>() != null; // ตรวจว่ามีฉากดูดต่อไหม
            if (completePanel != null) completePanel.SetActive(state == ObbyLevelState.Completed && !hasSuction.Value); // มีฉากดูดก็ไม่โชว์แผงผ่านด่าน

            if (state == ObbyLevelState.Completed && completeSummaryText != null) // ผ่านด่านแล้ว
            {
                completeSummaryText.text = "Time left: " + FormatTime(Mathf.CeilToInt(level.RemainingSeconds)) // เวลาที่เหลือ
                                           + "\nFalls: " + level.DeathCount; // จำนวนตก
            }
            RefreshTimer(true); // วาดเวลาใหม่
        }

        private static string FormatTime(int totalSeconds) => (totalSeconds / 60) + ":" + (totalSeconds % 60 < 10 ? "0" : "") + (totalSeconds % 60); // แปลงวินาทีเป็น m:ss
    }
}
```

</details>

<details>
<summary><b>PauseMenu.cs</b> (261 บรรทัด)</summary>

```csharp
using WeatherForSale.Audio; // ใช้ระบบเสียง GameAudio
using System; // ใช้ Action
using UnityEngine; // ใช้ MonoBehaviour, Time, AudioListener
using UnityEngine.EventSystems; // ใช้ EventSystem
using UnityEngine.InputSystem; // ใช้ Keyboard
using UnityEngine.SceneManagement; // ใช้โหลดฉาก
using UnityEngine.UI; // ใช้ Button, Slider, Text
using WeatherForSale.Shop; // ใช้ ShopAudioSettings, ShopUiConfig, ShopStrings
using WeatherForSale.Obby; // ใช้ ObbyLevelManager

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// ปุ่มเมนูกลมมุมซ้ายบนและแผง Pause: สไลเดอร์เสียง All / Music / SFX (0-100), Back (ปิด) และ Menu (กลับ Title)
    /// All ตั้ง <see cref="AudioListener.volume"/> ส่วน Music กับ SFX เก็บใน <see cref="ShopAudioSettings"/>
    /// Menu เป็นสีจางเมื่อฉาก Title ไม่อยู่ใน Build Esc/P เปิดปิดแผง ระหว่างเปิดเกมหยุดจริง
    /// (Time.timeScale = 0 และหยุดเสียง) (story-002 ข้อ 6)
    /// </summary>
    public sealed class PauseMenu : MonoBehaviour // เมนูหยุดเกม
    {
        [SerializeField] private ShopAudioSettings settings; // ค่าเสียง
        [SerializeField] private ShopUiConfig config; // ค่าตั้ง UI (ชื่อฉาก Title)
        [SerializeField] private ShopStrings strings; // ข้อความในเกม
        [SerializeField, Tooltip("Round button at the top-left that opens the panel.")] // คำอธิบายใน Inspector
        private Button menuButton; // ปุ่มเปิดแผง
        [SerializeField, Tooltip("Panel root (full-screen dim + card); shown and hidden.")] // คำอธิบายใน Inspector
        private GameObject root; // แผงหยุดเกม
        [SerializeField] private Text titleText; // หัวข้อแผง
        [SerializeField] private Slider allSlider; // สไลเดอร์เสียงรวม
        [SerializeField] private Slider musicSlider; // สไลเดอร์เสียงเพลง
        [SerializeField] private Slider sfxSlider; // สไลเดอร์เสียงเอฟเฟกต์
        [SerializeField] private Text allLabel; // ป้ายเสียงรวม
        [SerializeField] private Text musicLabel; // ป้ายเสียงเพลง
        [SerializeField] private Text sfxLabel; // ป้ายเสียงเอฟเฟกต์
        [SerializeField] private Button backButton; // ปุ่มปิดแผง
        [SerializeField] private Button retryButton; // เริ่มด่านปัจจุบันใหม่
        [SerializeField, Tooltip("Grey button sprite (tinted blue) so Retry differs from Back (green) and Menu (wood).")] private Sprite retrySprite; // รูปปุ่ม Retry สีฟ้า
        [SerializeField] private Text backLabel; // ข้อความปุ่มปิด
        [SerializeField] private Button titleMenuButton; // ปุ่มกลับหน้าแรก
        [SerializeField] private Text titleMenuLabel; // ข้อความปุ่มกลับหน้าแรก
        [SerializeField, Tooltip("Greys out the Menu button and its label while it is unavailable.")] // คำอธิบายใน Inspector
        private CanvasGroup titleMenuGroup; // กลุ่มที่ใช้ทำปุ่ม Menu ให้จาง
        [SerializeField, Range(0f, 1f)] private float unavailableAlpha = 0.45f; // ความจางตอนใช้ไม่ได้
        [SerializeField, Tooltip("While this is showing, the panel cannot open and Menu does nothing.")] // คำอธิบายใน Inspector
        private LoadingScreen loadingScreen; // หน้าโหลด

        private bool Blocked => loadingScreen != null && loadingScreen.IsShowing; // หน้าโหลดกำลังโชว์อยู่ไหม

        /// <summary>เรียกเมื่อแผงเปิดหรือปิด (true = เปิด)</summary>
        public event Action<bool> OpenChanged; // อีเวนต์เปิด/ปิดแผง

        /// <summary>true ขณะแผง Pause เปิดอยู่</summary>
        public bool IsOpen => root != null && root.activeSelf; // แผงเปิดอยู่ไหม

        private void Awake() // ตอนสร้าง
        {
            if (retryButton == null && titleMenuButton != null) // Pause ยังไม่มีปุ่ม Retry: สร้างจากปุ่ม Menu
            {
                GameObject retryObject = Instantiate(titleMenuButton.gameObject, titleMenuButton.transform.parent); // คัดลอกปุ่ม Menu
                retryObject.name = "RetryButton"; // ตั้งชื่อปุ่ม
                retryButton = retryObject.GetComponent<Button>(); // จำปุ่มไว้
                RectTransform retryRect = retryObject.GetComponent<RectTransform>(); // กรอบปุ่ม
                retryRect.anchoredPosition = Vector2.zero; // ตำแหน่งจริงตั้งใน LayoutCard
                Text label = retryObject.GetComponentInChildren<Text>(); // ข้อความบนปุ่ม
                if (label != null) label.text = "Retry"; // เปลี่ยนเป็น Retry
                if (retryObject.TryGetComponent(out CanvasGroup group)) Destroy(group); // ไม่เอาความจางที่ติดมาจากปุ่ม Menu
            }
            if (menuButton != null) menuButton.onClick.AddListener(Open); // ปุ่มเมนูเปิดแผง
            if (backButton != null) backButton.onClick.AddListener(Close); // ปุ่ม Back ปิดแผง
            if (retryButton != null) retryButton.onClick.AddListener(RetryGameplay); // กด Retry = เล่นฉากนี้ใหม่
            if (titleMenuButton != null) titleMenuButton.onClick.AddListener(GoToTitle); // ปุ่ม Menu กลับหน้าแรก
            SetupSlider(allSlider, OnAllChanged); // ตั้งสไลเดอร์เสียงรวม
            SetupSlider(musicSlider, OnMusicChanged); // ตั้งสไลเดอร์เสียงเพลง
            SetupSlider(sfxSlider, OnSfxChanged); // ตั้งสไลเดอร์เสียงเอฟเฟกต์
        }

        private void Start() // ตอนเริ่มฉาก
        {
            if (retryButton != null) retryButton.gameObject.SetActive(FindFirstObjectByType<ObbyLevelManager>() != null); // โชว์ Retry เฉพาะในด่าน obby
            LayoutCard(retryButton != null && retryButton.gameObject.activeSelf); // จัดของในกรอบใหม่ไม่ให้ชนกัน
            ApplyLabels(); // ใส่ข้อความ
            SyncFromSettings(); // ตั้งสไลเดอร์ตามค่าเสียง
            if (settings != null) settings.ApplyMaster(); // ใช้ค่าเสียงรวม
            if (settings != null) // มีค่าเสียงที่เซฟไว้
            {
                GameAudio.SetMusicVolume(settings.musicVolume / 100f); // ตั้งเสียงเพลงตามค่าเดิม
                GameAudio.SetSfxVolume(settings.sfxVolume / 100f); // ตั้งเสียงเอฟเฟกต์ตามค่าเดิม
            }

            bool titleAvailable = config != null && !string.IsNullOrEmpty(config.titleSceneName) // มีชื่อฉาก Title
                                  && Application.CanStreamedLevelBeLoaded(config.titleSceneName); // และอยู่ใน Build
            if (titleMenuButton != null) titleMenuButton.interactable = titleAvailable; // กดได้เมื่อมีฉาก
            if (titleMenuGroup != null) titleMenuGroup.alpha = titleAvailable ? 1f : unavailableAlpha; // จางเมื่อใช้ไม่ได้
        }

        private void LayoutCard(bool withRetry) // จัดกรอบ Pause: หัวข้อ / สไลเดอร์ 3 แถว / ปุ่มแถวล่าง
        {
            RectTransform card = root != null ? root.transform.Find("Card") as RectTransform : null; // กรอบการ์ด
            if (card == null) return; // ไม่มีการ์ดก็ข้าม
            card.sizeDelta = new Vector2(1120f, 780f); // กรอบใหญ่ขึ้น เว้นขอบลายไม้และหัวกรอบ
            Place(titleText != null ? titleText.transform : card.Find("Title"), 0f, 205f, 700f, 90f); // หัวข้อใต้ลายหัวกรอบ
            Text[] labels = { allLabel, musicLabel, sfxLabel }; // ป้ายเสียง
            Slider[] sliders = { allSlider, musicSlider, sfxSlider }; // สไลเดอร์เสียง
            for (int i = 0; i < 3; i++) // สามแถว ห่างกัน 110
            {
                float y = 100f - i * 100f; // ความสูงของแถว
                if (labels[i] != null) Place(labels[i].transform, -310f, y, 180f, 70f); // ป้ายซ้าย
                if (sliders[i] != null) Place(sliders[i].transform, 90f, y, 500f, 52f); // สไลเดอร์ขวา (เว้นขอบขวา)
            }
            float gap = withRetry ? 275f : 160f; // ระยะห่างปุ่ม (3 ปุ่ม / 2 ปุ่ม) เว้นช่องระหว่างปุ่ม 35
            if (backButton != null) Place(backButton.transform, -gap, -225f, 250f, 92f); // Back ซ้าย
            if (withRetry) { Place(retryButton.transform, 0f, -225f, 250f, 92f); retryButton.interactable = true; PaintRetry(); } // Retry กลาง กดได้เสมอ
            if (titleMenuButton != null) Place(titleMenuButton.transform, gap, -225f, 250f, 92f); // Menu ขวา
        }

        private void PaintRetry() // ทำปุ่ม Retry เป็นสีฟ้า ตัวอักษรขาว ให้ต่างจาก Back และ Menu
        {
            if (retrySprite != null && retryButton.image != null) { retryButton.image.sprite = retrySprite; retryButton.image.color = new Color(0.45f, 0.72f, 1f); } // ปุ่มเทาย้อมสีฟ้า
            Text label = retryButton.GetComponentInChildren<Text>(); // ข้อความบนปุ่ม
            if (label != null) label.color = Color.white; // ตัวอักษรขาวอ่านชัดบนสีฟ้า
        }

        private static void Place(Transform t, float x, float y, float w, float h) // วางของในการ์ด
        {
            if (!(t is RectTransform rect)) return; // ไม่ใช่ UI ก็ข้าม
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f); // ยึดกลางการ์ด
            rect.anchoredPosition = new Vector2(x, y); // ตำแหน่ง
            rect.sizeDelta = new Vector2(w, h); // ขนาด
        }

        private void OnDestroy() // ตอนถูกทำลาย
        {
            if (menuButton != null) menuButton.onClick.RemoveListener(Open); // ถอดปุ่มเมนู
            if (backButton != null) backButton.onClick.RemoveListener(Close); // ถอดปุ่ม Back
            if (retryButton != null) retryButton.onClick.RemoveListener(RetryGameplay); // ถอดปุ่ม Retry
            if (titleMenuButton != null) titleMenuButton.onClick.RemoveListener(GoToTitle); // ถอดปุ่ม Menu
            if (allSlider != null) allSlider.onValueChanged.RemoveListener(OnAllChanged); // ถอดสไลเดอร์เสียงรวม
            if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(OnMusicChanged); // ถอดสไลเดอร์เสียงเพลง
            if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(OnSfxChanged); // ถอดสไลเดอร์เสียงเอฟเฟกต์
        }

        private void Update() // เรียกทุกเฟรม
        {
            Keyboard keyboard = Keyboard.current; // คีย์บอร์ด
            if (keyboard != null && (keyboard.escapeKey.wasPressedThisFrame || keyboard.pKey.wasPressedThisFrame)) Toggle(); // Esc หรือ P (เบราว์เซอร์มักใช้ Esc ออกจากเต็มจอ)
        }

        /// <summary>เปิดแผง Pause</summary>
        public void Open() // เปิดแผง
        {
            if (IsOpen || Blocked) return; // เปิดอยู่แล้วหรือกำลังโหลดก็ข้าม
            SyncFromSettings(); // ตั้งสไลเดอร์ตามค่าเสียงล่าสุด
            if (root != null) root.SetActive(true); // โชว์แผง
            SetPaused(true); // หยุดเกมจริง: เวลาเกมหยุด เสียงหยุด
            GameAudio.PlayPause(); // เสียงเปิดหน้า Paused
            ClearUiSelection(); // ล้างปุ่มที่ถูกเลือกค้าง
            OpenChanged?.Invoke(true); // แจ้งว่าเปิดแล้ว
        }

        /// <summary>ปิดแผง Pause</summary>
        public void Close() // ปิดแผง
        {
            if (!IsOpen) return; // ปิดอยู่แล้วก็ข้าม
            if (root != null) root.SetActive(false); // ซ่อนแผง
            SetPaused(false); // เล่นต่อ: เวลาเกมกลับเป็นปกติ
            ClearUiSelection(); // ล้างปุ่มที่ถูกเลือกค้าง
            OpenChanged?.Invoke(false); // แจ้งว่าปิดแล้ว
        }

        /// <summary>หยุด (หรือเล่นต่อ) เวลาเกมและเสียง ปุ่มในแผงยังกดได้ตอนหยุด</summary>
        private static void SetPaused(bool paused) // ตั้งสถานะหยุดเกม
        {
            Time.timeScale = paused ? 0f : 1f; // 0 = ทุกอย่างที่ใช้ deltaTime หยุดนิ่ง
            AudioListener.pause = paused; // หยุดเสียงทั้งหมดตอนพัก
        }

        private void OnDisable() // ตอนปิดใช้หรือออกจากฉาก
        {
            if (IsOpen) SetPaused(false); // ออกจากฉากตอนพักอยู่ จะได้ไม่ค้างเวลาเป็น 0
        }

        private static void ClearUiSelection() // ล้างปุ่มที่ถูกเลือก
        {
            EventSystem eventSystem = EventSystem.current; // ระบบ UI ปัจจุบัน
            if (eventSystem != null) eventSystem.SetSelectedGameObject(null); // ไม่ให้ Space/Enter กดปุ่มค้างซ้ำ (ชนกับกล่องข้อความ)
        }

        /// <summary>เปิดแผงถ้าปิดอยู่ ปิดถ้าเปิดอยู่</summary>
        public void Toggle() // สลับเปิด/ปิด
        {
            if (IsOpen) Close(); // เปิดอยู่ก็ปิด
            else Open(); // ปิดอยู่ก็เปิด
        }

        private void GoToTitle() // กลับหน้าแรก
        {
            if (Blocked) return; // กำลังโหลดก็ข้าม
            if (config == null || !Application.CanStreamedLevelBeLoaded(config.titleSceneName)) // ไม่มีฉาก Title ใน Build
            {
                Debug.LogWarning("[PauseMenu] Title scene '" + (config != null ? config.titleSceneName : "?") + "' is not in Build Settings yet (story 006)."); // เตือน
                return; // ไม่โหลด
            }
            SetPaused(false); // กลับหน้า Title ต้องคืนเวลาเกมก่อน
            SceneManager.LoadScene(config.titleSceneName); // โหลดหน้าแรก
        }

        private void RetryGameplay() // เล่นฉากนี้ใหม่
        {
            if (Blocked) return; // ถูกล็อกอยู่ก็ข้าม
            SetPaused(false); // คืนเวลาและเสียง
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // โหลดฉากเดิมใหม่
        }

        private void ApplyLabels() // ใส่ข้อความทั้งหมด
        {
            if (strings == null) return; // ไม่มีชุดข้อความก็ข้าม
            if (titleText != null) titleText.text = strings.pauseTitle; // หัวข้อแผง
            if (allLabel != null) allLabel.text = strings.volumeAllLabel; // ป้ายเสียงรวม
            if (musicLabel != null) musicLabel.text = strings.volumeMusicLabel; // ป้ายเสียงเพลง
            if (sfxLabel != null) sfxLabel.text = strings.volumeSfxLabel; // ป้ายเสียงเอฟเฟกต์
            if (backLabel != null) backLabel.text = strings.backLabel; // ข้อความปุ่ม Back
            if (titleMenuLabel != null) titleMenuLabel.text = strings.menuLabel; // ข้อความปุ่ม Menu
        }

        private void SyncFromSettings() // ตั้งสไลเดอร์ตามค่าเสียง
        {
            if (settings == null) return; // ไม่มีค่าเสียงก็ข้าม
            if (allSlider != null) allSlider.SetValueWithoutNotify(settings.masterVolume); // เสียงรวม
            if (musicSlider != null) musicSlider.SetValueWithoutNotify(settings.musicVolume); // เสียงเพลง
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(settings.sfxVolume); // เสียงเอฟเฟกต์
        }

        private static void SetupSlider(Slider slider, UnityEngine.Events.UnityAction<float> handler) // ตั้งค่าสไลเดอร์
        {
            if (slider == null) return; // ไม่มีสไลเดอร์ก็ข้าม
            slider.minValue = 0f; // ต่ำสุด 0
            slider.maxValue = 100f; // สูงสุด 100
            slider.wholeNumbers = true; // ใช้เลขจำนวนเต็ม
            slider.onValueChanged.AddListener(handler); // ผูกตัวรับค่า
        }

        private void OnAllChanged(float value) // เมื่อเลื่อนเสียงรวม
        {
            if (settings == null) return; // ไม่มีค่าเสียงก็ข้าม
            settings.masterVolume = value; // เก็บค่าเสียงรวม
            settings.ApplyMaster(); // ใช้ค่าเสียงรวมทันที
        }

        private void OnMusicChanged(float value) // เมื่อเลื่อนเสียงเพลง
        {
            if (settings != null) settings.musicVolume = value; // เก็บค่าเสียงเพลง
            GameAudio.SetMusicVolume(value / 100f); // ปรับเสียงเพลงทันที
        }

        private void OnSfxChanged(float value) // เมื่อเลื่อนเสียงเอฟเฟกต์
        {
            if (settings != null) settings.sfxVolume = value; // เก็บค่าเสียงเอฟเฟกต์
            GameAudio.SetSfxVolume(value / 100f); // ปรับเสียงเอฟเฟกต์ทันที
        }
    }
}
```

</details>

<details>
<summary><b>StageCompletePanel.cs</b> (116 บรรทัด)</summary>

```csharp
using System; // ใช้ Action และ Array
using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.EventSystems; // ใช้ EventSystem
using UnityEngine.UI; // ใช้ Text, Image, Button
using WeatherForSale.Suction; // ใช้ SuctionStrings

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>ตัวเลขที่โชว์ในหน้า Complete</summary>
    public readonly struct StageResult // ผลของด่าน
    {
        /// <summary>ดาวที่ได้ 0-3</summary>
        public readonly int Stars; // จำนวนดาว
        /// <summary>เวลารวมเป็นวินาที</summary>
        public readonly float TotalSeconds; // เวลารวม
        /// <summary>true เมื่อเก็บ Shard ของรอบนี้ได้</summary>
        public readonly bool ShardCollected; // เก็บ Shard ได้ไหม

        /// <summary>สร้างผล ดาวถูกจำกัดไว้ 0-3</summary>
        public StageResult(int stars, float totalSeconds, bool shardCollected) // สร้างผลด่าน
        {
            Stars = Mathf.Clamp(stars, 0, 3); // จำกัดดาว 0-3
            TotalSeconds = Mathf.Max(0f, totalSeconds); // เวลาไม่ติดลบ
            ShardCollected = shardCollected; // เก็บสถานะ Shard
        }
    }

    /// <summary>
    /// หน้า Complete หลัง Weather Collected: ดาว 0-3 เวลารวม (mm:ss) Shard 0/1 และปุ่ม Next
    /// แสดงผลอย่างเดียว เรียก <see cref="NextRequested"/> แล้วลูปกลับไปร้าน (story-003 ข้อ 7)
    /// </summary>
    public sealed class StageCompletePanel : MonoBehaviour // แผงผ่านด่าน
    {
        [SerializeField, Tooltip("Screen root; shown and hidden.")] private GameObject root; // ตัวหน้าจอ
        [SerializeField] private Text titleText; // หัวข้อ
        [SerializeField, Tooltip("Three star images, left to right.")] private Image[] starImages = Array.Empty<Image>(); // รูปดาวสามดวง
        [SerializeField] private Color starEarnedColor = Color.white; // สีดาวที่ได้
        [SerializeField] private Color starMissingColor = new Color(0.25f, 0.2f, 0.18f, 0.35f); // สีดาวที่ไม่ได้
        [SerializeField] private Text timeLabelText; // ป้ายเวลา
        [SerializeField] private Text timeValueText; // ค่าเวลา
        [SerializeField] private Text keyItemLabelText; // ป้าย Shard
        [SerializeField] private Text keyItemValueText; // ค่า Shard
        [SerializeField, Tooltip("Shard icon; dimmed when the Shard was not collected.")] private Image keyItemIcon; // ไอคอน Shard
        [SerializeField] private Button nextButton; // ปุ่ม Next
        [SerializeField] private Text nextLabel; // ข้อความปุ่ม Next

        private Coroutine unlockRoutine; // coroutine ปลดล็อกปุ่ม

        /// <summary>เรียกเมื่อผู้เล่นกด Next</summary>
        public event Action NextRequested; // อีเวนต์กด Next

        /// <summary>true ขณะหน้านี้โชว์อยู่</summary>
        public bool IsShowing => root != null && root.activeSelf; // หน้านี้โชว์อยู่ไหม

        private void Awake() // ตอนสร้าง
        {
            if (nextButton != null) nextButton.onClick.AddListener(OnNext); // ผูกปุ่ม Next
        }

        private void OnDestroy() // ตอนถูกทำลาย
        {
            if (nextButton != null) nextButton.onClick.RemoveListener(OnNext); // ถอดปุ่ม Next
        }

        /// <summary>โชว์ <paramref name="result"/> ปุ่ม Next รับการกดหลัง <paramref name="inputDelaySeconds"/> วินาที (เวลาจริง)</summary>
        public void Show(SuctionStrings strings, StageResult result, float inputDelaySeconds) // โชว์หน้าผล
        {
            if (strings != null) // มีชุดข้อความ
            {
                if (titleText != null) titleText.text = strings.stageCompleteTitle; // ใส่หัวข้อ
                if (timeLabelText != null) timeLabelText.text = strings.timeLabel; // ใส่ป้ายเวลา
                if (timeValueText != null) timeValueText.text = strings.FormatTime(result.TotalSeconds); // ใส่ค่าเวลา
                if (keyItemLabelText != null) keyItemLabelText.text = strings.keyItemLabel; // ใส่ป้าย Shard
                if (keyItemValueText != null) keyItemValueText.text = string.Format(strings.keyItemValueFormat, result.ShardCollected ? 1 : 0); // ใส่ค่า Shard 0/1
                if (nextLabel != null) nextLabel.text = strings.nextLabel; // ใส่ข้อความปุ่ม
            }
            for (int i = 0; i < starImages.Length; i++) // ไล่ดาว
                if (starImages[i] != null) starImages[i].color = i < result.Stars ? starEarnedColor : starMissingColor; // สีดาวตามที่ได้
            if (keyItemIcon != null) keyItemIcon.color = result.ShardCollected ? starEarnedColor : starMissingColor; // สีไอคอน Shard
            if (root != null) root.SetActive(true); // โชว์หน้า

            if (unlockRoutine != null) StopCoroutine(unlockRoutine); // หยุดการรอเก่า
            unlockRoutine = StartCoroutine(UnlockAfter(inputDelaySeconds)); // เริ่มรอปลดล็อกปุ่ม
        }

        /// <summary>ซ่อนหน้านี้</summary>
        public void Hide() // ซ่อนหน้า
        {
            if (unlockRoutine != null) StopCoroutine(unlockRoutine); // หยุดการรอ
            unlockRoutine = null; // ลืม coroutine
            if (root != null) root.SetActive(false); // ซ่อนหน้า
        }

        private IEnumerator UnlockAfter(float seconds) // รอแล้วปลดล็อกปุ่ม Next
        {
            if (nextButton == null) yield break; // ไม่มีปุ่มก็จบ
            nextButton.interactable = false; // ล็อกปุ่มไว้ก่อน
            float waited = 0f; // เวลาที่รอแล้ว
            while (waited < seconds) // ยังไม่ครบเวลา
            {
                waited += Time.unscaledDeltaTime; // นับเวลาจริง
                yield return null; // รอเฟรมถัดไป
            }
            nextButton.interactable = true; // ปลดล็อกปุ่ม
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(nextButton.gameObject); // เลือกปุ่มให้กดด้วยคีย์บอร์ดได้
            unlockRoutine = null; // ลืม coroutine
        }

        private void OnNext() // เมื่อกด Next
        {
            if (!IsShowing) return; // หน้าไม่โชว์ก็ข้าม
            NextRequested?.Invoke(); // แจ้งว่าขอไปต่อ
        }
    }
}
```

</details>

<details>
<summary><b>TitleScreen.cs</b> (231 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.SceneManagement; // ใช้โหลดฉาก
using UnityEngine.UI; // ใช้ Button, Slider, Text, Image
using WeatherForSale.Progress; // ใช้ ProgressService
using WeatherForSale.Shop; // ใช้ ShopSession, ShopAudioSettings, AchievementBookPanel
using WeatherForSale.Story; // ใช้ GameModeState, FrontEndStrings

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// หน้า Title: ปกเกมพร้อม Start ปุ่ม Settings (ซ้ายล่าง) และสมุด Achievement (ขวาล่าง)
    /// Start เปิดหน้าเลือกโหมด: Story Mode (คัตซีนเปิดเรื่องแล้วไปร้าน) หรือ Stage (หน้าเลือกด่าน) ซึ่งล็อกจนผ่าน Story ครั้งแรก
    /// Settings เปิด Options: เสียง All / Music / SFX (0-100), Back และ Quit (เว็บ: ปิดเสียงแล้วขึ้นหน้า Thanks for playing) (story-006 ข้อ 1, 2; story-007 ข้อ 1)
    /// </summary>
    public sealed class TitleScreen : MonoBehaviour // หน้าแรกของเกม
    {
        [SerializeField] private GameModeState state; // สถานะโหมดเกม
        [SerializeField] private ShopSession session; // ข้อมูลรอบร้าน
        [SerializeField] private ProgressService progress; // ข้อมูลเซฟ
        [SerializeField] private ShopAudioSettings audioSettings; // ค่าเสียง
        [SerializeField] private FrontEndStrings strings; // ข้อความในเกม

        [Header("Title")] // หัวข้อ: หน้าแรก
        [SerializeField] private Button startButton; // ปุ่มเริ่ม
        [SerializeField, Tooltip("Quit under Start (in a web build it stops the game and shows a thank-you page, since a tab cannot close itself).")] // คำอธิบายใน Inspector
        private Button titleQuitButton; // ปุ่มออกใต้ Start
        [SerializeField] private Button settingsButton; // ปุ่มตั้งค่า
        [SerializeField] private Button achievementButton; // ปุ่มสมุด achievement
        [SerializeField] private AchievementBookPanel achievementBook; // แผงสมุด achievement

        [Header("Mode Select")] // หัวข้อ: เลือกโหมด
        [SerializeField] private GameObject modeRoot; // แผงเลือกโหมด
        [SerializeField] private Text modeTitle; // หัวข้อเลือกโหมด
        [SerializeField] private Button storyButton; // ปุ่มโหมด Story
        [SerializeField] private Text storyLabel; // ข้อความปุ่ม Story
        [SerializeField] private Button stageButton; // ปุ่มโหมด Stage
        [SerializeField] private Text stageLabel; // ข้อความปุ่ม Stage
        [SerializeField] private CanvasGroup stageGroup; // กลุ่มปุ่ม Stage (ใช้ทำจาง)
        [SerializeField, Tooltip("The Stage card picture; darkened (still solid) while Stage is locked.")] private Image stageCardImage; // รูปการ์ด Stage
        [SerializeField, Tooltip("Lock icon on the Stage card; shown only while Stage is locked.")] private GameObject stageLockIcon; // ไอคอนแม่กุญแจ
        [SerializeField, Tooltip("Tint on the locked Stage card: solid, not see-through.")] private Color lockedTint = new Color(0.38f, 0.38f, 0.42f, 1f); // สีการ์ดตอนล็อก
        [SerializeField] private Text stageLockedText; // ข้อความตอนล็อก
        [SerializeField] private Button modeCloseButton; // ปุ่มปิดแผงเลือกโหมด

        [Header("Loading before the opening cutscene")] // หัวข้อ: หน้าโหลดก่อนคัตซีนเปิดเรื่อง
        [SerializeField, Tooltip("Same Loading screen as the map warp (Sam running), shown between Start (Story) and the opening cutscene.")] private LoadingScreen loadingScreen; // หน้าโหลด
        [SerializeField, Tooltip("Text under Sam.")] private string storyLoadingLabel = "Loading..."; // ข้อความหน้าโหลด
        [SerializeField, Min(0f), Tooltip("Seconds the loading page stays at least.")] private float storyLoadingSeconds = 5f; // เวลาโหลดขั้นต่ำ

        [Header("Reset all data (Options)")] // หัวข้อ: ปุ่มล้างข้อมูลในหน้าตั้งค่า
        [SerializeField, Tooltip("Reset Data button next to Back in Options.")] private Button resetButton; // ปุ่มล้างข้อมูล
        [SerializeField] private Text resetLabel; // ข้อความปุ่มล้างข้อมูล
        [SerializeField, Tooltip("Confirm popup shown before the save is erased.")] private GameObject resetConfirmRoot; // Popup ยืนยัน
        [SerializeField] private Text resetConfirmTitle; // หัวข้อ Popup
        [SerializeField] private Text resetConfirmBody; // ข้อความเตือนใน Popup
        [SerializeField] private Button resetYesButton; // ปุ่มยืนยันล้าง
        [SerializeField] private Text resetYesLabel; // ข้อความปุ่มยืนยัน
        [SerializeField] private Button resetNoButton; // ปุ่มยกเลิก
        [SerializeField] private Text resetNoLabel; // ข้อความปุ่มยกเลิก

        [Header("Options")] // หัวข้อ: ตั้งค่า
        [SerializeField] private GameObject optionRoot; // แผงตั้งค่า
        [SerializeField] private Text optionTitle; // หัวข้อแผงตั้งค่า
        [SerializeField] private Slider allSlider; // สไลเดอร์เสียงรวม
        [SerializeField] private Slider musicSlider; // สไลเดอร์เสียงเพลง
        [SerializeField] private Slider sfxSlider; // สไลเดอร์เสียงเอฟเฟกต์
        [SerializeField] private Text allLabel; // ป้ายเสียงรวม
        [SerializeField] private Text musicLabel; // ป้ายเสียงเพลง
        [SerializeField] private Text sfxLabel; // ป้ายเสียงเอฟเฟกต์
        [SerializeField] private Button optionBackButton; // ปุ่มย้อนกลับ
        [SerializeField] private Text optionBackLabel; // ข้อความปุ่มย้อนกลับ
        [SerializeField] private Button quitButton; // ปุ่มออกเกม
        [SerializeField] private Text quitLabel; // ข้อความปุ่มออกเกม

        [SerializeField, Range(0f, 1f), Tooltip("Opacity of the locked Stage button.")] private float lockedAlpha = 0.5f; // ความจางปุ่ม Stage ตอนล็อก

        private bool loading; // กำลังโหลดฉากอยู่ไหม

        /// <summary>true เมื่อผ่าน Story แล้ว (ฉากจบไหนก็ได้) ซึ่งปลดล็อก Stage</summary>
        public bool StageUnlocked => progress != null && (progress.Data.normalEndingSeen || progress.Data.trueEndingSeen); // ปลดล็อกโหมด Stage แล้วไหม

        private void Start() // ตอนเริ่มฉาก
        {
            if (modeRoot != null) modeRoot.SetActive(false); // ซ่อนแผงเลือกโหมด
            if (optionRoot != null) optionRoot.SetActive(false); // ซ่อนแผงตั้งค่า
            if (achievementBook != null && progress != null) achievementBook.SetSource(progress); // ให้สมุดอ่านข้อมูลเซฟ

            Hook(startButton, OpenModeSelect); // Start เปิดเลือกโหมด
            Hook(settingsButton, OpenOptions); // Settings เปิดตั้งค่า
            Hook(achievementButton, () => { if (achievementBook != null) achievementBook.Open(); }); // เปิดสมุด achievement
            Hook(storyButton, StartStory); // เริ่มโหมด Story
            Hook(stageButton, StartStage); // เริ่มโหมด Stage
            Hook(modeCloseButton, () => modeRoot.SetActive(false)); // ปิดแผงเลือกโหมด
            Hook(optionBackButton, () => optionRoot.SetActive(false)); // ปิดแผงตั้งค่า
            Hook(resetButton, () => { if (resetConfirmRoot != null) resetConfirmRoot.SetActive(true); }); // กด Reset Data เปิด Popup ยืนยันก่อน
            Hook(resetNoButton, () => resetConfirmRoot.SetActive(false)); // ยกเลิก ปิด Popup ไม่ลบอะไร
            Hook(resetYesButton, ResetAllData); // ยืนยัน ล้างข้อมูลทั้งหมด
            if (resetConfirmRoot != null) resetConfirmRoot.SetActive(false); // ซ่อน Popup ตอนเริ่ม
            Hook(quitButton, QuitGame); // ออกเกม
            Hook(titleQuitButton, QuitGame); // ออกเกม (ปุ่มใต้ Start)
            SetupSlider(allSlider, v => { if (audioSettings != null) { audioSettings.masterVolume = v; audioSettings.ApplyMaster(); } }); // สไลเดอร์เสียงรวม
            SetupSlider(musicSlider, v => { if (audioSettings != null) audioSettings.musicVolume = v; WeatherForSale.Audio.GameAudio.SetMusicVolume(v / 100f); }); // สไลเดอร์เสียงเพลง
            SetupSlider(sfxSlider, v => { if (audioSettings != null) audioSettings.sfxVolume = v; WeatherForSale.Audio.GameAudio.SetSfxVolume(v / 100f); }); // สไลเดอร์เสียงเอฟเฟกต์
            if (audioSettings != null) audioSettings.ApplyMaster(); // ใช้ค่าเสียงรวม
            ApplyStrings(); // ใส่ข้อความ
        }

        private static void Hook(Button button, UnityEngine.Events.UnityAction action) // ผูกปุ่มกับคำสั่ง
        {
            if (button != null) button.onClick.AddListener(action); // มีปุ่มก็ผูก
        }

        private static void SetupSlider(Slider slider, UnityEngine.Events.UnityAction<float> onChange) // ตั้งค่าสไลเดอร์
        {
            if (slider == null) return; // ไม่มีสไลเดอร์ก็ข้าม
            slider.minValue = 0f; // ต่ำสุด 0
            slider.maxValue = 100f; // สูงสุด 100
            slider.wholeNumbers = true; // ใช้เลขจำนวนเต็ม
            slider.onValueChanged.AddListener(onChange); // ผูกตัวรับค่า
        }

        private void ApplyStrings() // ใส่ข้อความทั้งหมด
        {
            if (strings == null) return; // ไม่มีชุดข้อความก็ข้าม
            Set(modeTitle, strings.modeTitle); // หัวข้อเลือกโหมด
            Set(storyLabel, strings.storyModeLabel); // ปุ่ม Story
            Set(stageLabel, strings.stageModeLabel); // ปุ่ม Stage
            Set(stageLockedText, strings.stageLockedText); // ข้อความตอนล็อก
            Set(optionTitle, strings.optionTitle); // หัวข้อตั้งค่า
            Set(allLabel, strings.volumeAllLabel); // ป้ายเสียงรวม
            Set(musicLabel, strings.volumeMusicLabel); // ป้ายเสียงเพลง
            Set(sfxLabel, strings.volumeSfxLabel); // ป้ายเสียงเอฟเฟกต์
            Set(optionBackLabel, strings.backLabel); // ปุ่มย้อนกลับ
            Set(resetLabel, strings.resetLabel); // ปุ่มล้างข้อมูล
            Set(resetConfirmTitle, strings.resetConfirmTitle); // หัวข้อ Popup
            Set(resetConfirmBody, strings.resetConfirmBody); // ข้อความเตือน
            Set(resetYesLabel, strings.resetYesLabel); // ปุ่มยืนยัน
            Set(resetNoLabel, strings.resetNoLabel); // ปุ่มยกเลิก
            Set(quitLabel, strings.quitLabel); // ปุ่มออก
        }

        private static void Set(Text text, string value) // ใส่ข้อความถ้ามีช่อง
        {
            if (text != null) text.text = value; // ใส่ข้อความ
        }

        private void OpenModeSelect() // เปิดแผงเลือกโหมด
        {
            if (modeRoot == null) return; // ไม่มีแผงก็ข้าม
            bool unlocked = StageUnlocked; // Stage ปลดล็อกไหม
            if (stageCardImage != null) stageCardImage.color = unlocked ? Color.white : lockedTint; // การ์ดมืดทึบตอนล็อก
            else if (stageGroup != null) stageGroup.alpha = unlocked ? 1f : lockedAlpha; // ไม่มีรูปการ์ดก็ทำปุ่มจาง
            if (stageLockedText != null) stageLockedText.gameObject.SetActive(!unlocked); // โชว์ข้อความตอนล็อก
            if (stageLockIcon != null) stageLockIcon.SetActive(!unlocked); // โชว์แม่กุญแจตอนล็อก
            modeRoot.SetActive(true); // โชว์แผง
        }

        private void OpenOptions() // เปิดแผงตั้งค่า
        {
            if (optionRoot == null) return; // ไม่มีแผงก็ข้าม
            if (audioSettings != null) // มีค่าเสียง
            {
                if (allSlider != null) allSlider.SetValueWithoutNotify(audioSettings.masterVolume); // ตั้งสไลเดอร์เสียงรวม
                if (musicSlider != null) musicSlider.SetValueWithoutNotify(audioSettings.musicVolume); // ตั้งสไลเดอร์เสียงเพลง
                if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(audioSettings.sfxVolume); // ตั้งสไลเดอร์เสียงเอฟเฟกต์
            }
            optionRoot.SetActive(true); // โชว์แผง
        }

        private void StartStory() // เริ่มโหมด Story
        {
            if (state == null) return; // ไม่มีสถานะก็ข้าม
            state.BeginStory(); // ตั้งเป็นโหมด Story
            if (session != null) session.ResetSession(); // ล้างรอบร้าน
            LoadWithScreen(state.cutsceneScene); // หน้าโหลด 5 วินาที แล้วไปฉากคัตซีน
        }

        private void ResetAllData() // ล้างเซฟทั้งหมด แล้วกลับเป็นผู้เล่นใหม่ (Stage ล็อก บอสลับล็อก)
        {
            if (progress != null) progress.ResetAll(); // ล้างดาว Shard ฉากจบ achievement
            if (session != null) session.ResetSession(); // ล้างรอบร้านที่ค้าง
            if (resetConfirmRoot != null) resetConfirmRoot.SetActive(false); // ปิด Popup
            if (optionRoot != null) optionRoot.SetActive(false); // ปิดหน้าตั้งค่า กลับหน้าปก
        }

        private static void QuitGame() // ออกเกม: PC ปิดโปรแกรม, เว็บปิดเสียงแล้วขึ้นหน้าขอบคุณ (แท็บปิดตัวเองไม่ได้)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            AudioListener.pause = true; // หยุดเสียงทั้งหมด
            Screen.fullScreen = false; // ออกจากโหมดเต็มจอ
            WFS_QuitPage(); // แทนเกมด้วยหน้า Thanks for playing
#else
            Application.Quit(); // ปิดโปรแกรม (ใน Editor ไม่มีผล)
#endif
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] private static extern void WFS_QuitPage(); // ฟังก์ชันใน LocalStorage.jslib
#endif

        private void StartStage() // เริ่มโหมด Stage
        {
            if (state == null || !StageUnlocked) return; // ยังล็อกก็ข้าม
            state.BeginFreeplay(); // ตั้งเป็นโหมดอิสระ
            if (session != null) session.ResetSession(); // ล้างรอบร้าน
            Load(state.levelSelectScene); // ไปหน้าเลือกด่าน
        }

        private void LoadWithScreen(string scene) // โชว์หน้าโหลดแบบตอนเข้าแมพ (แซมวิ่ง + Loading) แล้วเปิดฉากเมื่อครบเวลา
        {
            if (loading) return; // กำลังโหลดอยู่ไม่ซ้ำ
            if (loadingScreen == null) { Load(scene); return; } // ไม่มีหน้าโหลดก็โหลดตรงๆ
            if (!Application.CanStreamedLevelBeLoaded(scene)) { Debug.LogWarning("[TitleScreen] Scene '" + scene + "' is not in Build Settings."); return; } // ฉากไม่อยู่ใน Build
            loading = true; // จดว่ากำลังโหลด
            if (modeRoot != null) modeRoot.SetActive(false); // ปิดแผงเลือกโหมด
            loadingScreen.BeginScene(scene, storyLoadingLabel, storyLoadingSeconds); // หน้าโหลดพร้อมแซมวิ่ง
        }

        private void Load(string scene) // โหลดฉาก
        {
            if (loading) return; // กำลังโหลดอยู่ไม่ซ้ำ
            if (!Application.CanStreamedLevelBeLoaded(scene)) // ฉากไม่อยู่ใน Build
            {
                Debug.LogWarning("[TitleScreen] Scene '" + scene + "' is not in Build Settings."); // เตือน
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
<summary><b>TouchControls.cs</b> (223 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.EventSystems; // ใช้อีเวนต์การแตะของ UI
using UnityEngine.InputSystem; // ใช้ Touchscreen
using UnityEngine.InputSystem.UI; // ใช้ ExtendedPointerEventData
using UnityEngine.UI; // ใช้ Image
using WeatherForSale.Obby; // ใช้ PlayerController และ ThirdPersonCamera

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// ปุ่มสัมผัสบนจอ: จอยสติ๊กลอย (ครึ่งซ้าย) ปุ่มกระโดด (ขวา) และพื้นที่หมุนกล้อง (ที่เหลือของครึ่งขวา
    /// นิ้วที่สองตรงนั้นเปลี่ยนเป็นการบีบซูม) อยู่บน Image ใสเต็มจอตัวเดียวที่รับการแตะ และแยกแต่ละนิ้วตามจุดที่แตะ
    /// จึงใช้หลายนิ้วพร้อมกันได้ โชว์เฉพาะมือถือ แท็บเล็ต และ iPad (<see cref="DeviceKind.IsTouchDevice"/>) PC ไม่เห็น
    /// ป้อนค่าเข้า <see cref="PlayerController"/> ตัวเดียวกับคีย์บอร์ด (story-001 ข้อ 1)
    /// </summary>
    [RequireComponent(typeof(Image))] // ต้องมี Image สำหรับรับการแตะ
    public sealed class TouchControls : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler // ปุ่มสัมผัสบนจอ
    {
        private const int NoPointer = int.MinValue; // ค่าว่าไม่มีนิ้ว

        [Header("Targets")] // หัวข้อ: เป้าหมาย
        [SerializeField] private PlayerController player; // ตัวผู้เล่น
        [SerializeField] private ThirdPersonCamera playerCamera; // กล้องผู้เล่น

        [Header("Visuals (children; shown only on touch devices)")] // หัวข้อ: ภาพปุ่ม
        [SerializeField] private GameObject visualsRoot; // กลุ่มภาพปุ่มทั้งหมด
        [SerializeField, Tooltip("Stick base image, moved to where the thumb lands.")] // คำอธิบายใน Inspector
        private RectTransform stickBase; // ฐานจอยสติ๊ก
        [SerializeField, Tooltip("Stick knob image, a child of the base.")] // คำอธิบายใน Inspector
        private RectTransform stickKnob; // หัวจอยสติ๊ก
        [SerializeField, Tooltip("Jump button; a press inside this rect triggers a jump.")] // คำอธิบายใน Inspector
        private RectTransform jumpButton; // ปุ่มกระโดด
        [SerializeField, Tooltip("Jump button image; shows the pressed sprite while held (optional).")] // คำอธิบายใน Inspector
        private Image jumpImage; // รูปปุ่มกระโดด
        [SerializeField, Tooltip("Jump button sprite while it is held (optional).")] // คำอธิบายใน Inspector
        private Sprite jumpPressedSprite; // รูปปุ่มกระโดดตอนกดค้าง
        [SerializeField, Tooltip("Fixed spot of the stick, from the bottom-left corner (mirrors the jump button on the right).")] // คำอธิบายใน Inspector
        private Vector2 stickRestPosition = new Vector2(240f, 260f); // จอยอยู่กับที่มุมซ้ายล่าง

        [Header("Layout (canvas units)")] // หัวข้อ: ขนาด
        [SerializeField, Min(1f), Tooltip("Thumb travel that gives full stick deflection.")] // คำอธิบายใน Inspector
        private float stickRadius = 110f; // ระยะลากสุดของจอยสติ๊ก
        [SerializeField, Range(0f, 0.9f), Tooltip("Fraction of stick travel ignored near the centre.")] // คำอธิบายใน Inspector
        private float stickDeadZone = 0.12f; // ช่วงกลางที่ไม่นับ

        [Header("Testing")] // หัวข้อ: ทดสอบ
        [SerializeField, Tooltip("Show and accept mouse input too, for testing in the editor without a touch screen.")] // คำอธิบายใน Inspector
        private bool forceVisible; // บังคับโชว์เพื่อทดสอบด้วยเมาส์

        private RectTransform rect; // พื้นที่ของตัวนี้
        private Image raycastImage; // Image ที่รับการแตะ
        private bool visible; // โชว์อยู่ไหม

        private Sprite jumpNormalSprite; // รูปปุ่มกระโดดปกติ
        private int stickPointer = NoPointer; // นิ้วที่คุมจอยสติ๊ก
        private int jumpPointer = NoPointer; // นิ้วที่กดกระโดด
        private int lookPointer = NoPointer; // นิ้วที่หมุนกล้อง
        private int pinchPointer = NoPointer; // นิ้วที่สองสำหรับบีบซูม
        private Vector2 lookPosition; // ตำแหน่งนิ้วหมุนกล้อง
        private Vector2 pinchPosition; // ตำแหน่งนิ้วบีบซูม
        private Vector2 stickOrigin; // จุดที่เริ่มแตะจอยสติ๊ก

        private void Awake() // ตอนสร้าง
        {
            rect = (RectTransform)transform; // เก็บพื้นที่
            raycastImage = GetComponent<Image>(); // เก็บ Image
            ResetStickVisual(); // วางจอยสติ๊กที่จุดพัก
            SetVisible(false); // เริ่มต้นซ่อน
        }

        private void Update() // เรียกทุกเฟรม
        {
            bool shouldShow = forceVisible || DeviceKind.IsTouchDevice; // มือถือ/iPad โชว์ PC ซ่อน
            if (shouldShow != visible) SetVisible(shouldShow); // เปลี่ยนสถานะโชว์
        }

        private void OnDisable() => ReleaseAll(); // ปิดใช้แล้วปล่อยทุกนิ้ว

        private void SetVisible(bool show) // โชว์หรือซ่อนปุ่ม
        {
            visible = show; // จำสถานะ
            if (visualsRoot != null) visualsRoot.SetActive(show); // โชว์/ซ่อนภาพ
            raycastImage.raycastTarget = show; // รับการแตะเฉพาะตอนโชว์
            if (!show) ReleaseAll(); // ซ่อนแล้วปล่อยทุกนิ้ว
        }

        private bool Accepts(PointerEventData eventData) // รับการแตะนี้ไหม
        {
            if (forceVisible) return true; // โหมดทดสอบรับทุกอย่าง
            return eventData is not ExtendedPointerEventData extended || extended.pointerType == UIPointerType.Touch; // ไม่รับเมาส์บนเครื่องลูกผสม รับแค่นิ้ว
        }

        /// <inheritdoc />
        public void OnPointerDown(PointerEventData eventData) // เมื่อนิ้วแตะลง
        {
            if (!visible || !Accepts(eventData)) return; // ไม่โชว์หรือไม่รับก็ข้าม

            int id = eventData.pointerId; // รหัสนิ้ว
            Camera cam = eventData.pressEventCamera; // กล้องของ UI

            if (jumpButton != null && jumpPointer == NoPointer // มีปุ่มกระโดดและยังว่าง
                && RectTransformUtility.RectangleContainsScreenPoint(jumpButton, eventData.position, cam)) // และแตะโดนปุ่ม
            {
                jumpPointer = id; // จำนิ้วกระโดด
                player.RequestJump(); // สั่งกระโดด
                player.SetVirtualJumpHeld(true); // กดค้าง: ตอนร่อนจะบินขึ้น
                SetJumpPressed(true); // เปลี่ยนรูปเป็นกด
                return; // จบ
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, cam, out Vector2 local); // แปลงจุดแตะเป็นพิกัดในพื้นที่

            if (local.x < 0f && stickPointer == NoPointer) // ครึ่งซ้ายและจอยว่าง
            {
                stickPointer = id; // จำนิ้วจอย
                stickOrigin = stickBase != null ? (Vector2)rect.InverseTransformPoint(stickBase.position) : local; // จุดกลางจอย (ฐานอยู่กับที่)
                if (stickKnob != null) stickKnob.anchoredPosition = Vector2.zero; // หัวจอยอยู่กลาง
            }
            else if (local.x >= 0f && lookPointer == NoPointer) // ครึ่งขวาและยังไม่มีนิ้วหมุนกล้อง
            {
                lookPointer = id; // จำนิ้วหมุนกล้อง
                lookPosition = eventData.position; // จำตำแหน่ง
            }
            else if (local.x >= 0f && pinchPointer == NoPointer) // ครึ่งขวานิ้วที่สอง
            {
                pinchPointer = id; // จำนิ้วบีบซูม
                pinchPosition = eventData.position; // จำตำแหน่ง
            }
        }

        /// <inheritdoc />
        public void OnDrag(PointerEventData eventData) // เมื่อลากนิ้ว
        {
            int id = eventData.pointerId; // รหัสนิ้ว

            if (id == stickPointer) // นิ้วจอยสติ๊ก
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle( // แปลงจุดเป็นพิกัดในพื้นที่
                    rect, eventData.position, eventData.pressEventCamera, out Vector2 local); // ผลลัพธ์อยู่ใน local

                Vector2 offset = Vector2.ClampMagnitude(local - stickOrigin, stickRadius); // ระยะลากไม่เกินรัศมี
                if (stickKnob != null) stickKnob.anchoredPosition = offset; // ขยับหัวจอย

                Vector2 value = offset / stickRadius; // ค่าจอย 0-1
                float magnitude = value.magnitude; // ความแรง
                if (magnitude < stickDeadZone) value = Vector2.zero; // อยู่ในช่วงกลางนับเป็น 0
                else value *= (magnitude - stickDeadZone) / (1f - stickDeadZone) / magnitude; // ปรับให้ไล่จาก 0 ที่ขอบ dead zone ถึง 1
                player.SetVirtualMove(value); // ส่งค่าเดินให้ผู้เล่น
            }
            else if (id == lookPointer || id == pinchPointer) // นิ้วกล้อง
            {
                if (pinchPointer == NoPointer) // นิ้วเดียว: หมุนกล้อง
                {
                    lookPosition = eventData.position; // จำตำแหน่ง
                    if (playerCamera != null) playerCamera.AddTouchLook(eventData.delta); // หมุนกล้องตามการลาก
                    return; // จบ
                }

                float before = Vector2.Distance(lookPosition, pinchPosition); // ระยะห่างสองนิ้วก่อนขยับ
                if (id == lookPointer) lookPosition = eventData.position; // อัปเดตนิ้วแรก
                else pinchPosition = eventData.position; // อัปเดตนิ้วที่สอง
                if (playerCamera != null) playerCamera.AddPinchZoom(Vector2.Distance(lookPosition, pinchPosition) - before); // ซูมตามระยะที่เปลี่ยน
            }
        }

        /// <inheritdoc />
        public void OnPointerUp(PointerEventData eventData) // เมื่อยกนิ้ว
        {
            int id = eventData.pointerId; // รหัสนิ้ว

            if (id == stickPointer) // ยกนิ้วจอย
            {
                stickPointer = NoPointer; // ปล่อยจอย
                player.SetVirtualMove(Vector2.zero); // หยุดเดิน
                ResetStickVisual(); // วางจอยกลับจุดพัก
            }
            else if (id == jumpPointer) // ยกนิ้วกระโดด
            {
                jumpPointer = NoPointer; // ปล่อยปุ่มกระโดด
                player.SetVirtualJumpHeld(false); // เลิกกดค้าง
                SetJumpPressed(false); // รูปปุ่มกลับปกติ
            }
            else if (id == lookPointer) // ยกนิ้วกล้องแรก
            {
                lookPointer = pinchPointer; // นิ้วที่เหลือกลายเป็นนิ้วหมุนกล้อง
                lookPosition = pinchPosition; // ใช้ตำแหน่งนิ้วที่เหลือ
                pinchPointer = NoPointer; // ไม่มีนิ้วบีบแล้ว
            }
            else if (id == pinchPointer) // ยกนิ้วบีบ
            {
                pinchPointer = NoPointer; // ไม่มีนิ้วบีบแล้ว
            }
        }

        private void ReleaseAll() // ปล่อยทุกนิ้ว
        {
            stickPointer = NoPointer; // ปล่อยจอย
            jumpPointer = NoPointer; // ปล่อยกระโดด
            lookPointer = NoPointer; // ปล่อยกล้อง
            pinchPointer = NoPointer; // ปล่อยบีบซูม
            if (player != null) // มีผู้เล่น
            {
                player.SetVirtualMove(Vector2.zero); // หยุดเดิน
                player.SetVirtualJumpHeld(false); // เลิกกดกระโดด
            }
            ResetStickVisual(); // วางจอยกลับจุดพัก
            SetJumpPressed(false); // รูปปุ่มกลับปกติ
        }

        private void SetJumpPressed(bool pressed) // เปลี่ยนรูปปุ่มกระโดด
        {
            if (jumpImage == null || jumpPressedSprite == null) return; // ไม่มีรูปก็ข้าม
            if (jumpNormalSprite == null) jumpNormalSprite = jumpImage.sprite; // จำรูปปกติครั้งแรก
            jumpImage.sprite = pressed ? jumpPressedSprite : jumpNormalSprite; // ใช้รูปตามสถานะ
        }

        private void ResetStickVisual() // วางจอยที่จุดพัก
        {
            if (stickBase != null) stickBase.anchoredPosition = stickRestPosition; // ฐานจอยกลับจุดพัก
            if (stickKnob != null) stickKnob.anchoredPosition = Vector2.zero; // หัวจอยกลับกลาง
        }
    }
}
```

</details>

<details>
<summary><b>WeatherCollectedScreen.cs</b> (117 บรรทัด)</summary>

```csharp
using System; // ใช้ Action
using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.EventSystems; // ใช้ EventSystem
using UnityEngine.UI; // ใช้ Text, Image, Button
using WeatherForSale.Shop; // ใช้ MapEntry, MapCatalog
using WeatherForSale.Suction; // ใช้ SuctionStrings

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// หน้า "Weather Collected!" เมื่อเกจดูดเต็ม: ขวดของแมพ (จาก <see cref="MapCatalog"/> ส่ายไปมาอยู่กับที่)
    /// ชื่อแมพ และปุ่ม Continue แสดงผลอย่างเดียว เรียก <see cref="ContinueRequested"/> แล้วมินิเกมตัดสินว่าจะทำอะไรต่อ (story-003 ข้อ 5)
    /// </summary>
    public sealed class WeatherCollectedScreen : MonoBehaviour // หน้าเก็บสภาพอากาศสำเร็จ
    {
        [SerializeField, Tooltip("Screen root; shown and hidden.")] private GameObject root; // ตัวหน้าจอ
        [SerializeField] private Text titleText; // หัวข้อ
        [SerializeField] private Image bottleImage; // รูปขวด
        [SerializeField] private Text mapNameText; // ชื่อแมพ
        [SerializeField] private Button continueButton; // ปุ่ม Continue
        [SerializeField] private Text continueLabel; // ข้อความปุ่ม Continue

        [Header("Bottle shake")] // หัวข้อ: การส่ายขวด
        [SerializeField, Tooltip("How far the bottle tips each way, degrees. 0 = still.")] private float shakeDegrees = 12f; // มุมเอียงสูงสุด
        [SerializeField, Tooltip("Shakes per second.")] private float shakeHz = 2.2f; // ส่ายกี่ครั้งต่อวินาที
        [SerializeField, Tooltip("Side-to-side slide that goes with the tip, canvas units.")] private float shakeSlide = 10f; // เลื่อนซ้ายขวาเท่าไร

        private Vector2 bottleHome; // ตำแหน่งเดิมของขวด
        private bool bottleHomeKnown; // จำตำแหน่งเดิมแล้วหรือยัง
        private float shakeTime; // เวลาส่ายสะสม

        private Coroutine unlockRoutine; // coroutine ปลดล็อกปุ่ม

        /// <summary>เรียกเมื่อผู้เล่นกด Continue</summary>
        public event Action ContinueRequested; // อีเวนต์กด Continue

        /// <summary>true ขณะหน้านี้โชว์อยู่</summary>
        public bool IsShowing => root != null && root.activeSelf; // หน้านี้โชว์อยู่ไหม

        private void Awake() // ตอนสร้าง
        {
            if (continueButton != null) continueButton.onClick.AddListener(OnContinue); // ผูกปุ่ม Continue
        }

        private void OnDestroy() // ตอนถูกทำลาย
        {
            if (continueButton != null) continueButton.onClick.RemoveListener(OnContinue); // ถอดปุ่ม Continue
        }

        /// <summary>โชว์หน้าของ <paramref name="map"/> (null = ไม่มีรูปขวด) ปุ่ม Continue รับการกดหลัง <paramref name="inputDelaySeconds"/> วินาที (เวลาจริง)</summary>
        public void Show(SuctionStrings strings, MapEntry map, float inputDelaySeconds) // โชว์หน้า
        {
            if (strings != null) // มีชุดข้อความ
            {
                if (titleText != null) titleText.text = strings.weatherCollectedTitle; // ใส่หัวข้อ
                if (continueLabel != null) continueLabel.text = strings.continueLabel; // ใส่ข้อความปุ่ม
            }
            if (bottleImage != null) // มีรูปขวด
            {
                bottleImage.sprite = map != null ? map.bottleSprite : null; // ใส่รูปขวดของแมพ
                bottleImage.enabled = bottleImage.sprite != null; // ไม่มีรูปก็ซ่อน
                bottleImage.preserveAspect = true; // รักษาสัดส่วนรูป
            }
            if (mapNameText != null) mapNameText.text = map != null ? map.displayName : ""; // ใส่ชื่อแมพ
            if (root != null) root.SetActive(true); // โชว์หน้า
            shakeTime = 0f; // เริ่มส่ายใหม่

            if (unlockRoutine != null) StopCoroutine(unlockRoutine); // หยุดการรอเก่า
            unlockRoutine = StartCoroutine(UnlockAfter(inputDelaySeconds)); // เริ่มรอปลดล็อกปุ่ม
        }

        private void Update() // เรียกทุกเฟรม
        {
            if (!IsShowing || bottleImage == null) return; // ไม่โชว์หรือไม่มีขวดก็ข้าม
            RectTransform rt = bottleImage.rectTransform; // ตำแหน่งขวด
            if (!bottleHomeKnown) // ยังไม่จำตำแหน่งเดิม
            {
                bottleHome = rt.anchoredPosition; // จำตำแหน่งเดิม
                bottleHomeKnown = true; // จดว่าจำแล้ว
            }
            shakeTime += Time.unscaledDeltaTime; // นับเวลาจริง
            float wave = Mathf.Sin(shakeTime * shakeHz * 2f * Mathf.PI); // คลื่นส่าย -1 ถึง 1
            rt.localRotation = Quaternion.Euler(0f, 0f, wave * shakeDegrees); // เอียงขวด
            rt.anchoredPosition = bottleHome + new Vector2(-wave * shakeSlide, 0f); // เลื่อนซ้ายขวาตามการเอียง
        }

        /// <summary>ซ่อนหน้านี้</summary>
        public void Hide() // ซ่อนหน้า
        {
            if (unlockRoutine != null) StopCoroutine(unlockRoutine); // หยุดการรอ
            unlockRoutine = null; // ลืม coroutine
            if (root != null) root.SetActive(false); // ซ่อนหน้า
        }

        private IEnumerator UnlockAfter(float seconds) // รอแล้วปลดล็อกปุ่ม Continue
        {
            if (continueButton == null) yield break; // ไม่มีปุ่มก็จบ
            continueButton.interactable = false; // ล็อกปุ่มไว้ก่อน
            float waited = 0f; // เวลาที่รอแล้ว
            while (waited < seconds) // ยังไม่ครบเวลา
            {
                waited += Time.unscaledDeltaTime; // นับเวลาจริง
                yield return null; // รอเฟรมถัดไป
            }
            continueButton.interactable = true; // ปลดล็อกปุ่ม
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(continueButton.gameObject); // เลือกปุ่มให้คีย์บอร์ด/จอยกดได้
            unlockRoutine = null; // ลืม coroutine
        }

        private void OnContinue() // เมื่อกด Continue
        {
            if (!IsShowing) return; // หน้าไม่โชว์ก็ข้าม
            ContinueRequested?.Invoke(); // แจ้งว่าขอไปต่อ
        }
    }
}
```

</details>


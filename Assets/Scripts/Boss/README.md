# บอส Tempest (`Assets/Scripts/Boss`)

> การต่อสู้บอสลับ: บอสโจมตีหลายรูปแบบ ผู้เล่นหลบ แล้วใช้ขวดม่วงดูดตอนบอสเหนื่อยจน HP หมด

**ไฟล์ในโฟลเดอร์นี้:** 9 script · 1,252 บรรทัด · โฟลเดอร์ย่อย: [Patterns](Patterns/README.md)

## สารบัญ

1. [ตารางสรุป script](#ตารางสรุป-script)
2. [รายละเอียดแต่ละ script](#รายละเอียดแต่ละ-script)
3. [โค้ดทั้งหมด](#โค้ดทั้งหมด)

## ตารางสรุป script

| Script | ใช้ทำอะไรในเกม | ทำงานยังไง (ฟังก์ชันหลัก) | ค่าที่ตั้งได้ใน Inspector | บรรทัด |
|---|---|---|---|---|
| [BossAttackPattern.cs](#bossattackpatterncs) | ท่าโจมตีหนึ่งแบบของบอส (เป็น asset). `TempestBoss` เล่นท่าใน `BossConfig` ทีละท่า ท่าใหม่ = subclass ใหม่ + asset ใหม่ โดยไม่ต้องแก้บอส. ทุกท่าแสดงรูปเตือนนาน `telegraphSeconds` ก่อนโดน. Implements: story-008 criterion 2. | `Run` | `displayName`, `telegraphSeconds`, `knockback` | 40 |
| [BossConfig.cs](#bossconfigcs) | ค่าปรับแต่งทั้งหมดของการสู้ Tempest: เวลา, HP บอส, ช่วงอมตะหลังโดน, รอบการโจมตี, ช่วงบอสเหนื่อย, การดูด และข้อความบนจอ. ท่าโจมตีเป็น asset แยกที่ลิสต์ไว้ที่นี่. Implements: story-008 criterion 9. | `SecretStarsFor` | `introBanner`, `tiredBanner`, `recoveredBanner`, `phase2Banner`, `phase3Banner`, `itemBanner`, `boostedTitle`, `promptFormat` … | 81 |
| [BossFightController.cs](#bossfightcontrollercs) | ผลจบของการสู้บอส. | `SetBossHeight`, `SetBossMoving`, `StartFight`, `Restart`, `Continue`, `StartRoutine`, `SpawnDisc`, `SpawnBox`, `Release`, `HitPlayer`, `SpawnMesh`, `Flash` | `config`, `player`, `boss`, `sky`, `arenaCenter`, `playerStart`, `crystalPrefab`, `suction` … | 334 |
| [BossShapes.cs](#bossshapescs) | mesh แผ่นกลมเนียนสำหรับลายพื้นและวงเตือน (cylinder ในตัวมีด้านน้อย วงใหญ่เลยเห็นมุม). ขนาดเท่า cylinder ในตัว (รัศมี 0.5 สูง 2 กึ่งกลาง) จึงใช้สเกลเดียวกันได้. | `BuildRing`, `BuildDisc` | - | 105 |
| [BossSky.cs](#bossskycs) | ท้องฟ้าสนามบอส: ทรงกลมพายุหมุนที่สงบลงเมื่อผนึกบอสได้, แฟลชฟ้าผ่า และรุ้งของ True Ending. การหมุนเป็น shader WeatherForSale/BossSkySwirl. | `Flash`, `Calm`, `ShowRainbow` | `skyRenderer`, `sun`, `calmSeconds`, `stormSun`, `calmSun`, `rainbowDistance`, `rainbowRadius` | 110 |
| [BossSuction.cs](#bosssuctioncs) | การดูดในฉากบอส: ขวดม่วงดูดบอสที่เหนื่อยขณะผู้เล่นกดปุ่มที่โชว์รัวๆ (PC) หรือแตะปุ่ม (จอสัมผัส). ใช้ `SuctionGauge` เดียวกับการดูดในแมพ. Sam ค้างท่าดูด และเกจลดลงเรื่อยๆ ผู้เล่นจึงมีเวลา `BossConfig.suctionSeconds` ให้เต็ม. Implements: story-008 criterion 6. | `Boost`, `Begin`, `End`, `ReleasePose` | `config`, `suctionConfig`, `root`, `gaugeFill`, `titleText`, `keyPromptRoot`, `keyCapText`, `promptText` … | 184 |
| [IBossArena.cs](#ibossarenacs) | สิ่งที่ท่าโจมตีขอจากสนามได้: ตำแหน่งต่างๆ, ที่สร้างรูปเตือน และวิธีทำร้ายผู้เล่น. `BossFightController` เป็นตัว implement; ท่าโจมตีไม่แตะ object ในฉากเอง. |  | - | 61 |
| [SuctionBoostItem.cs](#suctionboostitemcs) | คริสตัลพายุที่บอสดรอปในเฟสหลังหลังดูดสำเร็จ. ลอย หมุน เรืองแสง; Sam เดินชนเพื่อเก็บ แล้วการดูดครั้งถัดไปง่ายขึ้น (แรงขึ้น นานขึ้น เกจไม่ลด). | `Awake`, `Start`, `Update`, `OnTriggerEnter` | `spinDegreesPerSecond`, `bobHeight`, `pickupRadius` | 47 |
| [TempestBoss.cs](#tempestbosscs) | สถานะของการสู้บอส เรียงตามลำดับที่วนผ่าน. | `SetTargetHeight`, `Initialize`, `Begin`, `Stop` | `config`, `visual`, `suction`, `absorbTarget`, `defeatSeconds`, `painAnimator`, `MaxHp`, `Phase` … | 290 |

## รายละเอียดแต่ละ script

### BossAttackPattern.cs

- **class `BossAttackPattern`** — ท่าโจมตีหนึ่งแบบของบอส (เป็น asset). `TempestBoss` เล่นท่าใน `BossConfig` ทีละท่า ท่าใหม่ = subclass ใหม่ + asset ใหม่ โดยไม่ต้องแก้บอส. ทุกท่าแสดงรูปเตือนนาน `telegraphSeconds` ก่อนโดน. Implements: story-008 criterion 2.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `displayName` | `string` | `"Attack"` | ชื่อท่าที่โชว์บนป้ายมุมจอ |
| `telegraphSeconds` | `float` | `1.2f` | เวลาแสดงรูปเตือนก่อนโดนตี |
| `knockback` | `float` | `22f` | ความแรงที่ผู้เล่นกระเด็นเมื่อโดน |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Away` | protected | ทิศแนวราบจาก `origin` ไปหาผู้เล่น; สุ่มทิศถ้าอยู่ตำแหน่งเดียวกัน. |
| `Run` | public | เล่นท่าโจมตี; yield จนจบทั้งหมด (โดนครั้งสุดท้ายแล้วและลบรูปแล้ว). สนามที่ใช้สร้างรูปและทำร้ายผู้เล่น. 1 ในรอบแรก สูงขึ้นในรอบหลัง (โดนถี่ขึ้น เตือนสั้นลง). |
| `Telegraph` | protected | เวลาเตือนที่ `difficulty`: สั้นลงทุกรอบ แต่ไม่ต่ำกว่า 0.45 วินาที. |

**เงื่อนไขที่ใช้ในการทำงาน**

- ถ้าห่างพอ ใช้ทิศนั้นเลย

### BossConfig.cs

- **class `BossConfig`** — ค่าปรับแต่งทั้งหมดของการสู้ Tempest: เวลา, HP บอส, ช่วงอมตะหลังโดน, รอบการโจมตี, ช่วงบอสเหนื่อย, การดูด และข้อความบนจอ. ท่าโจมตีเป็น asset แยกที่ลิสต์ไว้ที่นี่. Implements: story-008 criterion 9.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `introBanner` | `string` | `"Tempest is coming!"` | ป้ายตอนเปิดตัว |
| `tiredBanner` | `string` | `"Tempest is tired! Collect it!"` | ป้ายตอนบอสเหนื่อย |
| `recoveredBanner` | `string` | `"It got away!"` | ป้ายตอนบอสหลุด |
| `phase2Banner` | `string` | `"Tempest is angry!"` | ป้ายเข้าเฟส 2 |
| `phase3Banner` | `string` | `"Tempest is furious!"` | ป้ายเข้าเฟส 3 |
| `itemBanner` | `string` | `"Storm Crystal! The next suction is easi` | ป้ายตอนเก็บคริสตัล |
| `boostedTitle` | `string` | `"Boosted! Collect the Tempest!"` | หัวข้อตอนดูดแบบบูสต์ |
| `promptFormat` | `string` | `"Press {0}!"` | รูปแบบข้อความบอกปุ่ม |
| `tapLabel` | `string` | `"TAP!"` | ข้อความให้กดรัว |
| `collectingTitle` | `string` | `"Collect the Tempest!"` | หัวข้อตอนดูด |
| `gameOverTitle` | `string` | `"Game Over"` | หัวข้อตอนแพ้ |
| `timeUpTitle` | `string` | `"Time's Up!"` | หัวข้อตอนหมดเวลา |
| `restartLabel` | `string` | `"Try Again"` | ปุ่มเล่นใหม่ |
| `victoryTitle` | `string` | `"Boss Sealed!"` | หัวข้อตอนชนะ |
| `victoryButton` | `string` | `"Continue"` | ปุ่มไปต่อหลังชนะ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `SecretStarsFor` | public | ดาวลับ (1-3) ของการชนะที่ใช้เวลา `seconds`. |

### BossFightController.cs

- **enum `BossResult`** — ผลจบของการสู้บอส.
- **class `BossFightController`** — คุมการสู้ Tempest หนึ่งครั้ง: เวลา, การผลักผู้เล่น (ไม่มีเลือด ตกสนามคือแพ้), ผลแพ้ชนะ และรูปที่ท่าโจมตีสร้าง (เป็น `IBossArena` ของท่า). Story Mode และ Freeplay ใช้ฉากเดียวกันโดยฟัง `Finished` และ `ContinueRequested`; ถ้าไม่มีใครฟัง ปุ่ม Continue จะโหลดสนามใหม่. Implements: story-008 criteria 1, 3, 4, 7, 8.
- **class `OwnedMesh`** — ทำลาย mesh ที่สร้างขึ้นพร้อมกับรูป.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `config` | `BossConfig` | - | ค่าตั้งการสู้บอส |
| `player` | `PlayerController` | - | ตัวผู้เล่น |
| `boss` | `TempestBoss` | - | ตัวบอส |
| `sky` | `BossSky` | - | ท้องฟ้าฉากบอส |
| `arenaCenter` | `Transform` | - | จุดกลางพื้นสนาม |
| `playerStart` | `Transform` | - | จุดเริ่มของผู้เล่น |
| `crystalPrefab` | `GameObject` | - | prefab คริสตัล |
| `suction` | `BossSuction` | - | ระบบดูด |
| `bottle` | `GameObject` | - | ขวดม่วงบนพื้น |
| `autoStart` | `bool` | `true` | เริ่มสู้เองตอนเปิดฉาก |
| `SecondsUsed` | `float` | `> config != null ? config.fightSeconds -` | เวลาที่ใช้ไป |
| `SecretStars` | `int` | `> Result == BossResult.Won && config != ` | ดาวลับที่ได้ |
| `Config` | `BossConfig` | `> config` | อ่าน config |
| `Center` | `Vector3` | `> arenaCenter != null ? arenaCenter.posi` | จุดกลางสนาม |
| `Radius` | `float` | `> config != null ? config.arenaRadius : ` | รัศมีสนาม |
| `Player` | `Transform` | `> player != null ? player.transform : nu` | transform ผู้เล่น |
| `WarningHeight` | `float` | `> 0.12f` | ความสูงรูปเตือนเหนือพื้น |
| `Boss` | `Transform` | `> boss != null ? boss.transform : null` | transform บอส |
| `BossRestHeight` | `float` | `> boss != null ? boss.RestHeight : (conf` | ความสูงพักของบอส |
| `mesh` | `Mesh` | - | mesh ของรูปนี้ |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `Finished` — เรียกครั้งเดียวพร้อมผล (สำหรับ Won หลังแอนิเมชันชนะ).
- `ContinueRequested` — เรียกเมื่อกด Continue บนหน้าชนะ. ไม่มีผู้ฟัง: โหลดสนามใหม่.
- `PlayerHit` — เรียกเมื่อ Sam โดนผลัก.
- `CrystalCollected` — เรียกเมื่อเก็บคริสตัล.
- `Flashed` — เรียกทุกครั้งที่ `Flash`.

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `SetBossHeight` | public | ตั้งความสูงบอส |
| `SetBossMoving` | public | บอกว่าท่าขยับบอสเอง |
| `Awake` | private | เตรียมตอนสร้าง |
| `OnEnable` | private | ผูก event ของบอส |
| `OnDisable` | private | ยกเลิก event ของบอส |
| `Start` | private | เริ่มฉาก |
| `StartFight` | public | เริ่มนาฬิกาและบอส. ไม่ทำอะไรถ้าเริ่มแล้วหรือจบแล้ว. |
| `Update` | private | ทำงานทุกเฟรม |
| `Restart` | public | โหลดสนามใหม่ (Try Again ตอน Game Over). |
| `Continue` | public | Continue บนหน้าชนะ: บอกผู้ฟัง หรือโหลดใหม่ถ้าไม่มีใครฟัง. |
| `OnItemDropped` | private | บอสดรอปคริสตัล |
| `OnCrystalCollected` | private | ผู้เล่นเก็บคริสตัล |
| `ClearCrystal` | private | ลบคริสตัลในฉาก |
| `OnBossDefeatStarted` | private | บอสเริ่มแพ้ |
| `OnBossDefeated` | private | บอสหายไป เริ่มฉากชนะ |
| `WinSequence` | private | ลำดับฉากชนะ |
| `Finish` | private | จบการสู้แบบแพ้ |
| `StartRoutine` | public | เริ่ม coroutine เสริมของท่า |
| `SpawnDisc` | public | สร้างแผ่นวงกลม |
| `SpawnBox` | public | สร้างกล่อง |
| `Release` | public | ลบรูปหนึ่งอัน |
| `HitPlayer` | public | ผลักผู้เล่นกระเด็น |
| `SpawnMesh` | public | สร้างรูปจาก mesh |
| `Flash` | public | แฟลชฟ้าผ่า |
| `Track` | private | ตั้งค่าการแสดงผลของรูปและจำไว้ |
| `StopAllRoutines` | private | หยุด coroutine เสริมทั้งหมด |
| `ClearShapes` | private | ลบรูปทั้งหมด |
| `OnDestroy` | private | เมื่อรูปถูกทำลาย |

**เงื่อนไขที่ใช้ในการทำงาน**

- ส่งต่อให้บอส
- ซ่อนขวดไว้ก่อน
- เริ่มสู้อัตโนมัติ
- เริ่มแล้วหรือจบแล้ว ข้าม
- ไม่ได้สู้ ข้าม
- หมดเวลา แพ้
- ตกขอบสนาม แพ้
- มีผู้ฟัง ให้ผู้ฟังจัดการ
- ไม่มี prefab หรือระบบดูด ข้าม
- ฟังตอนเก็บ
- ทำลายคริสตัล
- เก็บขวด
- มีท้องฟ้า
- รุ้งขึ้นหน้า Sam
- จบไปแล้ว ข้าม
- ไม่มีรูป ข้าม
- ไม่ได้สู้หรือยังอมตะ ข้าม
- มีทิศและแรง
- แฟลชแสงฟ้า
- ลบทิ้ง รูปห้ามขวางผู้เล่น
- หยุดตัวที่ยังมี
- ทำลายรูปที่ยังอยู่
- ทำลาย mesh ด้วย

### BossShapes.cs

- **class `BossShapes`** — mesh แผ่นกลมเนียนสำหรับลายพื้นและวงเตือน (cylinder ในตัวมีด้านน้อย วงใหญ่เลยเห็นมุม). ขนาดเท่า cylinder ในตัว (รัศมี 0.5 สูง 2 กึ่งกลาง) จึงใช้สเกลเดียวกันได้.

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `BuildRing` | public | สร้างวงแหวนแบนมีความสูง (บน ล่าง ผนังนอก ผนังใน) รอบจุดกำเนิด. `gapDegrees` มากกว่า 0 เว้นช่องกว้างเท่านั้นที่กึ่งกลาง `gapCentreDegrees` (0 = วงปิดเต็ม). |
| `BuildDisc` | public | สร้าง cylinder มีฝา `segments` ด้าน รัศมี 0.5 สูง 2. UV: ฝาแบน 0..1, ด้านข้างพันรอบหนึ่งรอบ. |

### BossSky.cs

- **class `BossSky`** — ท้องฟ้าสนามบอส: ทรงกลมพายุหมุนที่สงบลงเมื่อผนึกบอสได้, แฟลชฟ้าผ่า และรุ้งของ True Ending. การหมุนเป็น shader WeatherForSale/BossSkySwirl.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `skyRenderer` | `Renderer` | - | renderer ของทรงกลมฟ้า |
| `sun` | `Light` | - | แสงอาทิตย์ของฉาก |
| `calmSeconds` | `float` | `3f` | เวลาที่ฟ้าค่อยๆ สงบ |
| `stormSun` | `Color` | `new Color(0.82f, 0.84f, 0.92f)` | สีแสงตอนพายุ |
| `calmSun` | `Color` | `new Color(1f, 0.95f, 0.8f)` | สีแสงตอนสงบ |
| `rainbowDistance` | `float` | `46f` | ระยะรุ้งข้างหน้า Sam |
| `rainbowRadius` | `float` | `34f` | รัศมีโค้งรุ้ง |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | เตรียมฟ้าและแสงตอนเริ่ม |
| `Flash` | public | แฟลชแสงอาทิตย์สั้นๆ แบบฟ้าผ่า. |
| `Calm` | public | อากาศหยุดคลั่ง: ฟ้าค่อยๆ ใส และแสงอุ่นขึ้น. |
| `ShowRainbow` | public | วาดโค้งรุ้งบนฟ้า (ลุค True Ending). |
| `FlashRoutine` | private | ลำดับแฟลชแสง |
| `CalmRoutine` | private | ลำดับทำให้ฟ้าสงบ |
| `SetCalm` | private | ตั้งระดับความสงบของฟ้าและสีแสง |

**เงื่อนไขที่ใช้ในการทำงาน**

- มี renderer ฟ้า
- มีแสงอาทิตย์
- แฟลชเฉพาะเมื่อมีแสง
- มีรุ้งแล้ว ไม่สร้างซ้ำ
- ส่งค่าให้ shader ฟ้า
- ตั้งสีแสงอาทิตย์

### BossSuction.cs

- **class `BossSuction`** — การดูดในฉากบอส: ขวดม่วงดูดบอสที่เหนื่อยขณะผู้เล่นกดปุ่มที่โชว์รัวๆ (PC) หรือแตะปุ่ม (จอสัมผัส). ใช้ `SuctionGauge` เดียวกับการดูดในแมพ. Sam ค้างท่าดูด และเกจลดลงเรื่อยๆ ผู้เล่นจึงมีเวลา `BossConfig.suctionSeconds` ให้เต็ม. Implements: story-008 criterion 6.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `config` | `BossConfig` | - | ค่าตั้งของการสู้บอส |
| `suctionConfig` | `SuctionConfig` | - | ค่าตั้งการดูดของแมพ |
| `root` | `GameObject` | - | HUD การดูดทั้งหมด |
| `gaugeFill` | `Image` | - | แถบเกจ |
| `titleText` | `Text` | - | หัวข้อ HUD |
| `keyPromptRoot` | `GameObject` | - | กลุ่มบอกปุ่มบน PC |
| `keyCapText` | `Text` | - | ตัวอักษรบนปุ่ม |
| `promptText` | `Text` | - | ข้อความบอกให้กด |
| `tapButton` | `RectTransform` | - | ปุ่มแตะบนมือถือ |
| `tapLabel` | `Text` | - | ข้อความบนปุ่มแตะ |
| `pose` | `SuctionStage` | - | ตัวจัดท่าถือขวด |
| `player` | `PlayerController` | - | ตัวผู้เล่น |
| `target` | `Transform` | - | สิ่งที่ถูกดูด (บอส) |
| `Boosted` | `bool` | `> boosted` | อ่านสถานะบูสต์ |
| `WindowSeconds` | `float` | `> config.suctionSeconds + (boosted ? con` | เวลาดูดรวมโบนัส |
| `CurrentKey` | `Key` | `> currentKey` | อ่านปุ่มปัจจุบัน |
| `IsFull` | `bool` | `> gauge != null && gauge.IsFull` | เกจเต็มแล้วหรือยัง |
| `Fill` | `float` | `> gauge != null ? gauge.Normalized : 0f` | ค่าเกจแบบ 0..1 |
| `BottleMouth` | `Vector3` | `> pose != null && pose.IsRunning ? pose.` | จุดปากขวด |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Boost` | public | ตั้งให้การดูดครั้งหน้าบูสต์ (เก็บคริสตัลแล้ว). |
| `Awake` | private | ตั้งปุ่มแตะและซ่อน HUD |
| `Begin` | public | เริ่มเกจว่างใหม่และโชว์ข้อความบอกปุ่ม. |
| `End` | public | ซ่อน HUD และหยุดรับ input. ถ้า `keepPose` Sam ค้างท่าดูดถือขวด (ดูดครั้งสุดท้าย); เรียก `ReleasePose` ทีหลัง. |
| `ReleasePose` | public | เก็บขวดและคืนการควบคุม Sam ให้ผู้เล่น. |
| `Update` | private | ทำงานทุกเฟรม |
| `OnTapPointerDown` | private | เมื่อแตะปุ่มบนจอ |
| `Pull` | private | เติมเกจหนึ่งครั้งและให้ Sam กระตุกขวด |
| `OnStepReached` | private | เมื่อเกจถึงขั้นใหม่ |
| `DrawKey` | private | สุ่มปุ่มใหม่จากรายการของแมพ ไม่ซ้ำปุ่มเดิมติดกัน. |
| `KeyLabel` | private | ชื่อปุ่มที่โชว์ |
| `Refresh` | private | อัปเดตแถบเกจ |

**เงื่อนไขที่ใช้ในการทำงาน**

- มีปุ่มแตะ
- ไม่มีก็เพิ่มใหม่
- ซ่อน HUD ตอนเริ่ม
- โชว์ HUD
- ตั้งหัวข้อ
- ตั้งข้อความปุ่มแตะ
- โชว์ปุ่มคีย์บอร์ดบน PC
- โชว์ปุ่มแตะบนมือถือ
- สุ่มปุ่มแรก
- Sam ยืนนิ่งหันหาบอสและดึงด้วยขวด
- เริ่มท่าดูดหันหาบอส
- เลิกฟังเกจ
- ซ่อน HUD
- คืนท่าปกติถ้าไม่ต้องค้าง
- จบท่าถือขวด
- คืนการควบคุม
- ไม่ได้ดูด ข้าม
- แตะจอครั้งแรก สลับเป็นโหมดแตะ
- ซ่อนปุ่มคีย์บอร์ด
- โชว์ปุ่มแตะ
- กดถูกปุ่ม เติมเกจ
- ถึงเวลาเปลี่ยนปุ่ม
- ไม่ได้อยู่โหมดแตะ ข้าม
- เล่นท่าดึง
- เปลี่ยนปุ่มบน PC
- … และอีก 5 เงื่อนไข (ดูในโค้ดด้านล่าง)

### IBossArena.cs

- **interface `IBossArena`** — สิ่งที่ท่าโจมตีขอจากสนามได้: ตำแหน่งต่างๆ, ที่สร้างรูปเตือน และวิธีทำร้ายผู้เล่น. `BossFightController` เป็นตัว implement; ท่าโจมตีไม่แตะ object ในฉากเอง.

### SuctionBoostItem.cs

- **class `SuctionBoostItem`** — คริสตัลพายุที่บอสดรอปในเฟสหลังหลังดูดสำเร็จ. ลอย หมุน เรืองแสง; Sam เดินชนเพื่อเก็บ แล้วการดูดครั้งถัดไปง่ายขึ้น (แรงขึ้น นานขึ้น เกจไม่ลด).

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `spinDegreesPerSecond` | `float` | `90f` | ความเร็วหมุน (องศา/วินาที) |
| `bobHeight` | `float` | `0.35f` | ระยะลอยขึ้นลง |
| `pickupRadius` | `float` | `1.8f` | รัศมีที่เก็บได้ |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `Collected` — เรียกครั้งเดียวเมื่อผู้เล่นเก็บคริสตัล.

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตั้งค่า collider ตอนสร้าง |
| `Start` | private | จำตำแหน่งเริ่มต้น |
| `Update` | private | ทำงานทุกเฟรม |
| `OnTriggerEnter` | private | มีอะไรชนเข้ามา |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่ใช่ผู้เล่นหรือเก็บแล้ว ข้าม

### TempestBoss.cs

- **enum `BossState`** — สถานะของการสู้บอส เรียงตามลำดับที่วนผ่าน.
- **class `TempestBoss`** — Tempest บอสลับ. state machine เล็กๆ: Attack(ท่า) -> Tired -> Suction -> Attack ... จน HP เป็น 0 (Defeated). ท่าโจมตีเป็น asset `BossAttackPattern` คลาสนี้จึงไม่รู้จักท่าใดเลย. ดูดสำเร็จลด HP หนึ่ง; หมดเวลาก่อนเต็มบอสฟื้น. Implements: story-008 criteria 2, 5, 6, 7.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `config` | `BossConfig` | - | ค่าตั้งการสู้บอส |
| `visual` | `Transform` | - | โมเดลบอส |
| `suction` | `BossSuction` | - | ระบบดูด |
| `absorbTarget` | `Transform` | - | ขวดบนพื้นที่บอสถูกดูดเข้า |
| `defeatSeconds` | `float` | `2.4f` | เวลาแอนิเมชันแพ้ |
| `painAnimator` | `Animator` | - | animator ท่าเจ็บ (ถ้ามี) |
| `MaxHp` | `int` | `> config != null ? config.bossMaxHp : 1` | HP สูงสุดจาก config |
| `Phase` | `int` | `> PhaseForHp(Hp)` | เฟสปัจจุบัน |
| `attackMovesBoss` | `bool` | - | ท่ากำลังขยับบอสเองหรือไม่ |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `StateChanged` — เรียกทุกครั้งที่สถานะเปลี่ยน.
- `HpChanged` — เรียกพร้อม (hp, max) ทุกครั้งที่ HP เปลี่ยน.
- `PatternStarted` — เรียกพร้อมชื่อท่าเมื่อเริ่มโจมตี.
- `Hit` — เรียกเมื่อดูดสำเร็จและลด HP.
- `PhaseChanged` — เรียกพร้อมเฟสใหม่เมื่อเปลี่ยน (2 หรือ 3).
- `ItemDropped` — เรียกหลังดูดสำเร็จเมื่อบอสดรอปคริสตัล.
- `SuctionFailed` — เรียกเมื่อหมดเวลาดูดก่อนเกจเต็ม.
- `DefeatStarted` — เรียกเมื่อเริ่มแอนิเมชันแพ้ (ขวดโผล่ได้แล้ว).
- `Defeated` — เรียกครั้งเดียวเมื่อบอสหายไป.

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `PhaseForHp` | private | หาเฟสจาก HP |
| `SetTargetHeight` | public | ตั้งความสูงกลางตัวเหนือพื้น (ทุกท่าใหม่รีเซ็ตเป็น `RestHeight`). |
| `Initialize` | public | ให้สนามแก่บอส. เรียกก่อน `Begin`. |
| `Begin` | public | เริ่มวงจรการโจมตี. |
| `Stop` | public | หยุดวงจร (ผู้เล่นแพ้หรือหมดเวลา). บอสอยู่ที่เดิม. |
| `Update` | private | ทำงานทุกเฟรม |
| `Cycle` | private | วงจรการสู้หลัก |
| `Pain` | private | ลำดับบอสเจ็บ |
| `Defeat` | private | ลำดับบอสถูกดูดเข้าขวด |
| `SetState` | private | เปลี่ยนสถานะและแจ้ง |
| `Shuffled` | private | สุ่มลำดับท่า |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่มี config ถือเป็นเฟส 1
- HP ต่ำพอ เฟส 3
- ต่ำเกิน ใช้ค่าจาก config
- มีโมเดล
- เริ่มแล้วหรือยังไม่มีสนาม ข้าม
- หยุด coroutine
- ปิดการดูด
- ตั้งสถานะหยุดถ้ายังไม่แพ้
- ไม่มีสนามหรือแพ้แล้ว ข้าม
- ท่าไม่ได้ขยับบอสเอง ลอยกลับกลาง
- ไม่มี rig: สั่นและบีบแทนท่าเจ็บ
- หันหน้าหาผู้เล่น
- ค่อยๆ หัน
- วนจนบอสแพ้
- ช่องว่าง ข้าม
- ครบจำนวนแล้ว หยุด
- รอจนเต็มหรือหมดเวลา
- ดูดสำเร็จ
- HP หมด
- แจ้งเฟสใหม่
- ดรอปคริสตัลในเฟสหลัง
- เล่นท่าเจ็บถ้ามี rig
- คืนโมเดลเป็นปกติ
- ย่อและหมุนโมเดล
- ซ่อนโมเดล

## โค้ดทั้งหมด

โค้ดเต็มของทุก script ในโฟลเดอร์นี้ ทุกบรรทัดมีคำอธิบายภาษาไทยท้ายบรรทัด (`// ...`)

<details>
<summary><b>BossAttackPattern.cs</b> (40 บรรทัด)</summary>

```csharp
using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// ท่าโจมตีหนึ่งแบบของบอส (เป็น asset). <see cref="TempestBoss"/> เล่นท่าใน <see cref="BossConfig"/> ทีละท่า
    /// ท่าใหม่ = subclass ใหม่ + asset ใหม่ โดยไม่ต้องแก้บอส. ทุกท่าแสดงรูปเตือนนาน <see cref="telegraphSeconds"/> ก่อนโดน.
    /// Implements: story-008 criterion 2.
    /// </summary>
    public abstract class BossAttackPattern : ScriptableObject // คลาสแม่ของท่าโจมตีทุกท่า
    {
        [Tooltip("Name shown in the corner banner while the pattern runs.")] // คำอธิบายใน Inspector
        public string displayName = "Attack"; // ชื่อท่าที่โชว์บนป้ายมุมจอ

        [Min(0.1f), Tooltip("Seconds the warning shape shows before the hit lands, at difficulty 1.")] // คำอธิบายใน Inspector
        public float telegraphSeconds = 1.2f; // เวลาแสดงรูปเตือนก่อนโดนตี

        [Min(0f), Tooltip("Speed the player is thrown away at when hit, metres per second. Near the arena edge it throws Sam off.")] // คำอธิบายใน Inspector
        public float knockback = 22f; // ความแรงที่ผู้เล่นกระเด็นเมื่อโดน

        /// <summary>ทิศแนวราบจาก <paramref name="origin"/> ไปหาผู้เล่น; สุ่มทิศถ้าอยู่ตำแหน่งเดียวกัน.</summary>
        protected static Vector3 Away(IBossArena arena, Vector3 origin) // หาทิศผลักผู้เล่นออกจากจุดกำเนิด
        {
            Vector3 d = arena.Player.position - origin; // เวกเตอร์จากจุดกำเนิดไปผู้เล่น
            d.y = 0f; // ตัดแกนตั้งออก ให้เหลือแนวราบ
            if (d.sqrMagnitude >= 0.01f) return d.normalized; // ถ้าห่างพอ ใช้ทิศนั้นเลย
            Vector2 r = Random.insideUnitCircle.normalized; // ทับกันอยู่ สุ่มทิศใหม่
            return new Vector3(r.x, 0f, r.y); // แปลงทิศสุ่มเป็น 3D แนวราบ
        }

        /// <summary>เล่นท่าโจมตี; yield จนจบทั้งหมด (โดนครั้งสุดท้ายแล้วและลบรูปแล้ว).</summary>
        /// <param name="arena">สนามที่ใช้สร้างรูปและทำร้ายผู้เล่น.</param>
        /// <param name="difficulty">1 ในรอบแรก สูงขึ้นในรอบหลัง (โดนถี่ขึ้น เตือนสั้นลง).</param>
        public abstract IEnumerator Run(IBossArena arena, float difficulty); // ท่าลูกต้องเขียนการโจมตีเอง

        /// <summary>เวลาเตือนที่ <paramref name="difficulty"/>: สั้นลงทุกรอบ แต่ไม่ต่ำกว่า 0.45 วินาที.</summary>
        protected float Telegraph(float difficulty) => Mathf.Max(0.45f, telegraphSeconds / Mathf.Max(1f, difficulty)); // คำนวณเวลาเตือนตามความยาก
    }
}
```

</details>

<details>
<summary><b>BossConfig.cs</b> (81 บรรทัด)</summary>

```csharp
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
```

</details>

<details>
<summary><b>BossFightController.cs</b> (334 บรรทัด)</summary>

```csharp
using System; // ใช้ Action สำหรับ event
using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using System.Collections.Generic; // ใช้ List
using UnityEngine; // API หลักของ Unity
using UnityEngine.Rendering; // ใช้ ShadowCastingMode
using UnityEngine.SceneManagement; // ใช้โหลดฉากใหม่
using WeatherForSale.Obby; // ใช้ PlayerController

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>ผลจบของการสู้บอส.</summary>
    public enum BossResult // ผลการสู้
    {
        /// <summary>ผนึกบอสในขวดม่วงได้.</summary>
        Won, // ชนะ
        /// <summary>ผู้เล่นแพ้ (ตกสนาม).</summary>
        PlayerDown, // ผู้เล่นแพ้
        /// <summary>หมดเวลา.</summary>
        TimeUp, // หมดเวลา
    }

    /// <summary>
    /// คุมการสู้ Tempest หนึ่งครั้ง: เวลา, การผลักผู้เล่น (ไม่มีเลือด ตกสนามคือแพ้), ผลแพ้ชนะ และรูปที่ท่าโจมตีสร้าง
    /// (เป็น <see cref="IBossArena"/> ของท่า). Story Mode และ Freeplay ใช้ฉากเดียวกันโดยฟัง <see cref="Finished"/>
    /// และ <see cref="ContinueRequested"/>; ถ้าไม่มีใครฟัง ปุ่ม Continue จะโหลดสนามใหม่. Implements: story-008 criteria 1, 3, 4, 7, 8.
    /// </summary>
    public sealed class BossFightController : MonoBehaviour, IBossArena // ตัวคุมการสู้บอสและสนาม
    {
        [SerializeField] private BossConfig config; // ค่าตั้งการสู้บอส
        [SerializeField] private PlayerController player; // ตัวผู้เล่น
        [SerializeField] private TempestBoss boss; // ตัวบอส
        [SerializeField] private BossSky sky; // ท้องฟ้าฉากบอส
        [SerializeField, Tooltip("Floor centre; its position is the middle of the arena floor surface.")] private Transform arenaCenter; // จุดกลางพื้นสนาม
        [SerializeField, Tooltip("Where the player starts and returns to after falling off.")] private Transform playerStart; // จุดเริ่มของผู้เล่น
        [SerializeField, Tooltip("The Storm Crystal prefab dropped after a suction in the later phases.")] private GameObject crystalPrefab; // prefab คริสตัล
        [SerializeField] private BossSuction suction; // ระบบดูด
        [SerializeField, Tooltip("Purple bottle on the floor; hidden until the boss is drawn in.")] private GameObject bottle; // ขวดม่วงบนพื้น
        [SerializeField, Tooltip("Start the fight when the scene starts. Off when a caller starts it with StartFight.")] private bool autoStart = true; // เริ่มสู้เองตอนเปิดฉาก

        private readonly List<GameObject> shapes = new List<GameObject>(); // รูปที่สร้างไว้ทั้งหมด
        private readonly List<Coroutine> routines = new List<Coroutine>(); // coroutine เสริมของท่า
        private Material shapeMaterial; // material ร่วมของรูปทุกอัน
        private bool running; // การสู้กำลังเดิน
        private bool finished; // การสู้จบแล้ว
        private float immuneUntil; // เวลาที่หมดอมตะ
        private GameObject crystal; // คริสตัลที่อยู่ในฉาก

        /// <summary>เวลาที่เหลือ (วินาที).</summary>
        public float TimeRemaining { get; private set; } // เวลาที่เหลือ

        /// <summary>เวลาที่ใช้ไปแล้ว (ใช้ตัดสินดาวลับ).</summary>
        public float SecondsUsed => config != null ? config.fightSeconds - TimeRemaining : 0f; // เวลาที่ใช้ไป

        /// <summary>ดาวลับ (1-3) ที่ได้; 0 ถ้าไม่ชนะ.</summary>
        public int SecretStars => Result == BossResult.Won && config != null ? config.SecretStarsFor(SecondsUsed) : 0; // ดาวลับที่ได้

        /// <summary>ผลการสู้ หรือ null ระหว่างสู้.</summary>
        public BossResult? Result { get; private set; } // ผลการสู้

        /// <summary>เรียกครั้งเดียวพร้อมผล (สำหรับ Won หลังแอนิเมชันชนะ).</summary>
        public event Action<BossResult> Finished; // แจ้งจบการสู้

        /// <summary>เรียกเมื่อกด Continue บนหน้าชนะ. ไม่มีผู้ฟัง: โหลดสนามใหม่.</summary>
        public event Action ContinueRequested; // แจ้งกดไปต่อ

        /// <summary>เรียกเมื่อ Sam โดนผลัก.</summary>
        public event Action PlayerHit; // แจ้งผู้เล่นโดน

        /// <summary>เรียกเมื่อเก็บคริสตัล.</summary>
        public event Action CrystalCollected; // แจ้งเก็บคริสตัล

        /// <summary>เรียกทุกครั้งที่ <see cref="Flash"/>.</summary>
        public event Action Flashed; // แจ้งแฟลช

        /// <summary>config ที่ใช้อยู่.</summary>
        public BossConfig Config => config; // อ่าน config

        /// <inheritdoc />
        public Vector3 Center => arenaCenter != null ? arenaCenter.position : Vector3.zero; // จุดกลางสนาม

        /// <inheritdoc />
        public float Radius => config != null ? config.arenaRadius : 14f; // รัศมีสนาม

        /// <inheritdoc />
        public Transform Player => player != null ? player.transform : null; // transform ผู้เล่น

        /// <inheritdoc />
        public float WarningHeight => 0.12f; // ความสูงรูปเตือนเหนือพื้น

        /// <inheritdoc />
        public Transform Boss => boss != null ? boss.transform : null; // transform บอส

        /// <inheritdoc />
        public float BossRestHeight => boss != null ? boss.RestHeight : (config != null ? config.bossHoverHeight : 0f); // ความสูงพักของบอส

        /// <inheritdoc />
        public void SetBossHeight(float centreHeight) // ตั้งความสูงบอส
        {
            if (boss != null) boss.SetTargetHeight(centreHeight); // ส่งต่อให้บอส
        }

        /// <inheritdoc />
        public void SetBossMoving(bool moving) // บอกว่าท่าขยับบอสเอง
        {
            if (boss != null) boss.attackMovesBoss = moving; // ส่งต่อให้บอส
        }

        private void Awake() // เตรียมตอนสร้าง
        {
            shapeMaterial = new Material(Shader.Find("Sprites/Default")); // material โปร่งใสของรูป
            if (bottle != null) bottle.SetActive(false); // ซ่อนขวดไว้ก่อน
            TimeRemaining = config.fightSeconds; // ตั้งเวลาเต็ม
        }

        private void OnEnable() // ผูก event ของบอส
        {
            boss.DefeatStarted += OnBossDefeatStarted; // ฟังเริ่มแพ้
            boss.Defeated += OnBossDefeated; // ฟังแพ้เสร็จ
            boss.ItemDropped += OnItemDropped; // ฟังดรอปคริสตัล
        }

        private void OnDisable() // ยกเลิก event ของบอส
        {
            boss.DefeatStarted -= OnBossDefeatStarted; // เลิกฟังเริ่มแพ้
            boss.Defeated -= OnBossDefeated; // เลิกฟังแพ้เสร็จ
            boss.ItemDropped -= OnItemDropped; // เลิกฟังดรอปคริสตัล
        }

        private void Start() // เริ่มฉาก
        {
            boss.Initialize(this); // ให้สนามแก่บอส
            if (autoStart) StartFight(); // เริ่มสู้อัตโนมัติ
        }

        /// <summary>เริ่มนาฬิกาและบอส. ไม่ทำอะไรถ้าเริ่มแล้วหรือจบแล้ว.</summary>
        public void StartFight() // เริ่มการสู้
        {
            if (running || finished) return; // เริ่มแล้วหรือจบแล้ว ข้าม
            running = true; // เริ่มเดินเวลา
            boss.Begin(); // บอสเริ่มโจมตี
        }

        private void Update() // ทำงานทุกเฟรม
        {
            if (!running) return; // ไม่ได้สู้ ข้าม
            TimeRemaining = Mathf.Max(0f, TimeRemaining - Time.deltaTime); // ลดเวลา
            if (TimeRemaining <= 0f) { Finish(BossResult.TimeUp); return; } // หมดเวลา แพ้
            if (player.transform.position.y < Center.y - config.fallDeathDepth) Finish(BossResult.PlayerDown); // ตกขอบสนาม แพ้
        }

        /// <summary>โหลดสนามใหม่ (Try Again ตอน Game Over).</summary>
        public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().name); // โหลดฉากเดิมใหม่

        /// <summary>Continue บนหน้าชนะ: บอกผู้ฟัง หรือโหลดใหม่ถ้าไม่มีใครฟัง.</summary>
        public void Continue() // กดไปต่อ
        {
            if (ContinueRequested != null) ContinueRequested.Invoke(); // มีผู้ฟัง ให้ผู้ฟังจัดการ
            else Restart(); // ไม่มี โหลดใหม่
        }

        private void OnItemDropped() // บอสดรอปคริสตัล
        {
            if (crystalPrefab == null || suction == null) return; // ไม่มี prefab หรือระบบดูด ข้าม
            ClearCrystal(); // ลบคริสตัลเก่า
            Vector2 ring = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(config.itemDropRadius * 0.6f, config.itemDropRadius); // จุดสุ่มรอบกลางสนาม
            Vector3 spot = Center + new Vector3(ring.x, 1.3f, ring.y); // ตำแหน่งลอยเหนือพื้น
            crystal = Instantiate(crystalPrefab, spot, Quaternion.identity, transform); // สร้างคริสตัล
            var item = crystal.GetComponent<SuctionBoostItem>(); // หยิบสคริปต์คริสตัล
            if (item != null) item.Collected += OnCrystalCollected; // ฟังตอนเก็บ
        }

        private void OnCrystalCollected() // ผู้เล่นเก็บคริสตัล
        {
            suction.Boost(); // บูสต์การดูดครั้งหน้า
            CrystalCollected?.Invoke(); // แจ้งเก็บคริสตัล
        }

        private void ClearCrystal() // ลบคริสตัลในฉาก
        {
            if (crystal != null) Destroy(crystal); // ทำลายคริสตัล
            crystal = null; // ล้างตัวอ้างอิง
        }

        private void OnBossDefeatStarted() // บอสเริ่มแพ้
        {
            ClearShapes(); // ลบรูปโจมตีทั้งหมด
            ClearCrystal(); // ลบคริสตัล
        }

        private void OnBossDefeated() => StartCoroutine(WinSequence()); // บอสหายไป เริ่มฉากชนะ

        private IEnumerator WinSequence() // ลำดับฉากชนะ
        {
            running = false; // หยุดนาฬิกา
            player.ControlEnabled = false; // ปิดการควบคุม
            yield return new WaitForSeconds(0.6f); // ขวดดูดพายุส่วนสุดท้าย
            if (suction != null) suction.ReleasePose(); // เก็บขวด
            player.ControlEnabled = false; // ปิดการควบคุมอีกครั้ง (ReleasePose เปิดคืน)
            if (sky != null) // มีท้องฟ้า
            {
                sky.Calm(); // ฟ้าสงบ
                if (config.rainbowOnWin) sky.ShowRainbow(player.transform.position, player.transform.forward); // รุ้งขึ้นหน้า Sam
            }
            yield return new WaitForSeconds(3f); // ให้ดูฉากชนะ
            Result = BossResult.Won; // บันทึกผลชนะ
            finished = true; // จบการสู้
            Finished?.Invoke(BossResult.Won); // แจ้งชนะ
        }

        private void Finish(BossResult result) // จบการสู้แบบแพ้
        {
            if (finished) return; // จบไปแล้ว ข้าม
            finished = true; // จำว่าจบ
            running = false; // หยุดนาฬิกา
            Result = result; // บันทึกผล
            boss.Stop(); // หยุดบอส
            StopAllRoutines(); // หยุด coroutine ของท่า
            ClearShapes(); // ลบรูปทั้งหมด
            ClearCrystal(); // ลบคริสตัล
            player.ControlEnabled = false; // ปิดการควบคุม
            Finished?.Invoke(result); // แจ้งผล
        }

        /// <inheritdoc />
        public Coroutine StartRoutine(IEnumerator routine) // เริ่ม coroutine เสริมของท่า
        {
            Coroutine c = StartCoroutine(routine); // เริ่ม coroutine
            routines.Add(c); // จำไว้เพื่อหยุดทีหลัง
            return c; // คืนให้ผู้เรียก
        }

        /// <inheritdoc />
        public GameObject SpawnDisc(Vector3 center, float radius, Color color) // สร้างแผ่นวงกลม
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder); // เริ่มจาก cylinder
            go.name = "BossDisc"; // ตั้งชื่อ
            go.GetComponent<MeshFilter>().sharedMesh = BossShapes.Disc; // ใช้ mesh กลมเนียนแทน
            go.transform.SetParent(transform, false); // ผูกกับตัวคุม
            go.transform.position = center; // วางตำแหน่ง
            go.transform.localScale = new Vector3(radius * 2f, 0.01f, radius * 2f); // แผ่นบางตามรัศมี
            return Track(go, color); // ตั้งสีและจำไว้
        }

        /// <inheritdoc />
        public GameObject SpawnBox(Vector3 center, Vector3 size, Quaternion rotation, Color color) // สร้างกล่อง
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube); // เริ่มจาก cube
            go.name = "BossBox"; // ตั้งชื่อ
            go.transform.SetParent(transform, false); // ผูกกับตัวคุม
            go.transform.SetPositionAndRotation(center, rotation); // วางตำแหน่งและหมุน
            go.transform.localScale = size; // ตั้งขนาด
            return Track(go, color); // ตั้งสีและจำไว้
        }

        /// <inheritdoc />
        public void Release(GameObject shape) // ลบรูปหนึ่งอัน
        {
            if (shape == null) return; // ไม่มีรูป ข้าม
            shapes.Remove(shape); // เอาออกจากรายการ
            Destroy(shape); // ทำลายรูป
        }

        /// <inheritdoc />
        public void HitPlayer(Vector3 pushDirection, float pushSpeed) // ผลักผู้เล่นกระเด็น
        {
            if (!running || Time.time < immuneUntil) return; // ไม่ได้สู้หรือยังอมตะ ข้าม
            immuneUntil = Time.time + config.hitImmuneSeconds; // เริ่มช่วงอมตะ
            PlayerHit?.Invoke(); // แจ้งผู้เล่นโดน

            pushDirection.y = 0f; // ผลักแนวราบ
            if (pushDirection.sqrMagnitude > 0.0001f && pushSpeed > 0f) // มีทิศและแรง
                player.Launch(pushDirection.normalized * pushSpeed + Vector3.up * (pushSpeed * 0.3f)); // ดีดผู้เล่นออกและขึ้นเล็กน้อย
        }

        /// <inheritdoc />
        public GameObject SpawnMesh(Mesh mesh, Vector3 position, Color color) // สร้างรูปจาก mesh
        {
            var go = new GameObject("BossMeshShape", typeof(MeshFilter), typeof(MeshRenderer), typeof(OwnedMesh)); // object พร้อม component
            go.transform.SetParent(transform, false); // ผูกกับตัวคุม
            go.transform.position = position; // วางตำแหน่ง
            go.GetComponent<MeshFilter>().sharedMesh = mesh; // ใส่ mesh
            go.GetComponent<OwnedMesh>().mesh = mesh; // ให้ลบ mesh พร้อมรูป
            return Track(go, color); // ตั้งสีและจำไว้
        }

        /// <inheritdoc />
        public void Flash() // แฟลชฟ้าผ่า
        {
            if (sky != null) sky.Flash(); // แฟลชแสงฟ้า
            Flashed?.Invoke(); // แจ้งแฟลช (HUD)
        }

        private GameObject Track(GameObject go, Color color) // ตั้งค่าการแสดงผลของรูปและจำไว้
        {
            Collider col = go.GetComponent<Collider>(); // หา collider
            if (col != null) DestroyImmediate(col); // ลบทิ้ง รูปห้ามขวางผู้เล่น
            var r = go.GetComponent<Renderer>(); // หยิบ renderer
            r.sharedMaterial = shapeMaterial; // ใช้ material ร่วม
            r.shadowCastingMode = ShadowCastingMode.Off; // ไม่ทำเงา
            r.receiveShadows = false; // ไม่รับเงา
            var block = new MaterialPropertyBlock(); // บล็อกค่า material
            block.SetColor("_Color", color); // ใส่สี
            r.SetPropertyBlock(block); // ส่งให้ renderer
            shapes.Add(go); // จำไว้เพื่อลบตอนจบ
            return go; // คืนรูป
        }

        private void StopAllRoutines() // หยุด coroutine เสริมทั้งหมด
        {
            foreach (Coroutine c in routines) // วนทุกตัว
                if (c != null) StopCoroutine(c); // หยุดตัวที่ยังมี
            routines.Clear(); // ล้างรายการ
        }

        private void ClearShapes() // ลบรูปทั้งหมด
        {
            foreach (GameObject go in shapes) // วนทุกรูป
                if (go != null) Destroy(go); // ทำลายรูปที่ยังอยู่
            shapes.Clear(); // ล้างรายการ
        }
    }

    /// <summary>ทำลาย mesh ที่สร้างขึ้นพร้อมกับรูป.</summary>
    public sealed class OwnedMesh : MonoBehaviour // ตัวช่วยลบ mesh
    {
        /// <summary>mesh ที่จะทำลาย.</summary>
        public Mesh mesh; // mesh ของรูปนี้

        private void OnDestroy() // เมื่อรูปถูกทำลาย
        {
            if (mesh != null) Destroy(mesh); // ทำลาย mesh ด้วย
        }
    }
}
```

</details>

<details>
<summary><b>BossShapes.cs</b> (105 บรรทัด)</summary>

```csharp
using System.Collections.Generic; // ใช้ List
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// mesh แผ่นกลมเนียนสำหรับลายพื้นและวงเตือน (cylinder ในตัวมีด้านน้อย วงใหญ่เลยเห็นมุม).
    /// ขนาดเท่า cylinder ในตัว (รัศมี 0.5 สูง 2 กึ่งกลาง) จึงใช้สเกลเดียวกันได้.
    /// </summary>
    public static class BossShapes // ตัวสร้าง mesh รูปทรงของบอส
    {
        private static Mesh disc; // mesh แผ่นกลมที่ใช้ร่วมกัน

        /// <summary>จำนวนด้านของแผ่นกลม.</summary>
        public const int Segments = 96; // จำนวนด้านของวงกลม

        /// <summary>mesh แผ่นกลมที่ใช้ร่วมกัน (สร้างครั้งแรกที่เรียก).</summary>
        public static Mesh Disc => disc != null ? disc : (disc = BuildDisc(Segments)); // คืน mesh ที่มีแล้ว หรือสร้างใหม่

        /// <summary>
        /// สร้างวงแหวนแบนมีความสูง (บน ล่าง ผนังนอก ผนังใน) รอบจุดกำเนิด. <paramref name="gapDegrees"/> มากกว่า 0
        /// เว้นช่องกว้างเท่านั้นที่กึ่งกลาง <paramref name="gapCentreDegrees"/> (0 = วงปิดเต็ม).
        /// </summary>
        public static Mesh BuildRing(float innerRadius, float outerRadius, float height, float gapCentreDegrees, float gapDegrees, int segments) // สร้าง mesh วงแหวน
        {
            float gap = Mathf.Clamp(gapDegrees, 0f, 340f); // จำกัดขนาดช่องว่าง
            float sweep = 360f - gap; // มุมที่วงแหวนกวาด
            float start = gapCentreDegrees + gap * 0.5f; // มุมเริ่มต้นหลังช่องว่าง
            var vertices = new List<Vector3>(); // รายการจุดยอด
            var normals = new List<Vector3>(); // รายการ normal
            var triangles = new List<int>(); // รายการสามเหลี่ยม

            // แถบหนึ่งเส้น (บน/ล่าง/ผนัง) มีจุดสองจุดต่อคอลัมน์
            void Strip(bool outward, float yA, float yB, float rA, float rB, Vector3 normal, bool flip) // สร้างแถบหนึ่งแถบ
            {
                int first = vertices.Count; // ดัชนีจุดแรกของแถบนี้
                for (int i = 0; i <= segments; i++) // วนทุกคอลัมน์
                {
                    float ang = (start + sweep * i / segments) * Mathf.Deg2Rad; // มุมของคอลัมน์นี้
                    var dir = new Vector3(Mathf.Sin(ang), 0f, Mathf.Cos(ang)); // ทิศจากกลางออกไป
                    vertices.Add(dir * rA + Vector3.up * yA); // จุดแรกของคอลัมน์
                    vertices.Add(dir * rB + Vector3.up * yB); // จุดที่สองของคอลัมน์
                    Vector3 n = normal == Vector3.zero ? dir * (outward ? 1f : -1f) : normal; // normal ผนังชี้ออก/เข้า หรือใช้ค่าที่ให้
                    normals.Add(n); normals.Add(n); // ใส่ normal ให้ทั้งสองจุด
                }
                for (int i = 0; i < segments; i++) // วนทุกช่องระหว่างคอลัมน์
                {
                    int a = first + i * 2, b = a + 1, c = a + 2, d = a + 3; // ดัชนีมุมทั้งสี่ของสี่เหลี่ยม
                    triangles.AddRange(flip ? new[] { a, c, b, b, c, d } : new[] { a, b, c, b, d, c }); // สองสามเหลี่ยม กลับด้านถ้า flip
                }
            }

            Strip(true, height, height, innerRadius, outerRadius, Vector3.up, false); // ด้านบน
            Strip(true, 0f, 0f, innerRadius, outerRadius, Vector3.down, true); // ด้านล่าง
            Strip(true, 0f, height, outerRadius, outerRadius, Vector3.zero, true); // ผนังนอก
            Strip(false, 0f, height, innerRadius, innerRadius, Vector3.zero, false); // ผนังใน

            var mesh = new Mesh { name = "BossRing" }; // สร้าง mesh ใหม่
            mesh.SetVertices(vertices); // ใส่จุดยอด
            mesh.SetNormals(normals); // ใส่ normal
            mesh.SetTriangles(triangles, 0); // ใส่สามเหลี่ยม
            mesh.RecalculateBounds(); // คำนวณกรอบใหม่
            return mesh; // คืน mesh วงแหวน
        }

        /// <summary>สร้าง cylinder มีฝา <paramref name="segments"/> ด้าน รัศมี 0.5 สูง 2. UV: ฝาแบน 0..1, ด้านข้างพันรอบหนึ่งรอบ.</summary>
        public static Mesh BuildDisc(int segments) // สร้าง mesh แผ่นกลม
        {
            var vertices = new Vector3[2 + segments * 4]; // จุดกลางสองจุด + วงสี่วง
            var normals = new Vector3[vertices.Length]; // normal ของทุกจุด
            var uvs = new Vector2[vertices.Length]; // UV ของทุกจุด
            uvs[0] = uvs[1] = new Vector2(0.5f, 0.5f); // UV ของจุดกลางฝา
            var triangles = new int[segments * 12]; // 4 สามเหลี่ยมต่อด้าน

            vertices[0] = new Vector3(0f, 1f, 0f); normals[0] = Vector3.up; // จุดกลางฝาบน
            vertices[1] = new Vector3(0f, -1f, 0f); normals[1] = Vector3.down; // จุดกลางฝาล่าง
            int topRing = 2, bottomRing = 2 + segments, sideTop = 2 + segments * 2, sideBottom = 2 + segments * 3; // ดัชนีเริ่มของแต่ละวง
            for (int i = 0; i < segments; i++) // วนทุกด้าน
            {
                float a = 2f * Mathf.PI * i / segments; // มุมของด้านนี้
                float x = Mathf.Cos(a) * 0.5f, z = Mathf.Sin(a) * 0.5f; // ตำแหน่งบนขอบวง
                vertices[topRing + i] = new Vector3(x, 1f, z); normals[topRing + i] = Vector3.up; // จุดขอบฝาบน
                vertices[bottomRing + i] = new Vector3(x, -1f, z); normals[bottomRing + i] = Vector3.down; // จุดขอบฝาล่าง
                var n = new Vector3(x, 0f, z).normalized; // normal ด้านข้างชี้ออก
                vertices[sideTop + i] = new Vector3(x, 1f, z); normals[sideTop + i] = n; // จุดบนของผนังข้าง
                vertices[sideBottom + i] = new Vector3(x, -1f, z); normals[sideBottom + i] = n; // จุดล่างของผนังข้าง
                uvs[topRing + i] = uvs[bottomRing + i] = new Vector2(x + 0.5f, z + 0.5f); // UV ฝาแบบแบน
                uvs[sideTop + i] = new Vector2((float)i / segments, 1f); // UV บนของผนัง
                uvs[sideBottom + i] = new Vector2((float)i / segments, 0f); // UV ล่างของผนัง
            }
            int t = 0; // ตัวนับตำแหน่งในอาร์เรย์สามเหลี่ยม
            for (int i = 0; i < segments; i++) // วนสร้างสามเหลี่ยมทุกด้าน
            {
                int j = (i + 1) % segments; // ด้านถัดไป (วนกลับ 0)
                triangles[t++] = 0; triangles[t++] = topRing + j; triangles[t++] = topRing + i; // พัดฝาบน
                triangles[t++] = 1; triangles[t++] = bottomRing + i; triangles[t++] = bottomRing + j; // พัดฝาล่าง
                triangles[t++] = sideTop + i; triangles[t++] = sideTop + j; triangles[t++] = sideBottom + i; // ครึ่งแรกของผนัง
                triangles[t++] = sideTop + j; triangles[t++] = sideBottom + j; triangles[t++] = sideBottom + i; // ครึ่งหลังของผนัง
            }
            var mesh = new Mesh { name = "BossDisc" + segments, vertices = vertices, normals = normals, uv = uvs, triangles = triangles }; // ประกอบ mesh
            mesh.RecalculateBounds(); // คำนวณกรอบใหม่
            return mesh; // คืน mesh แผ่นกลม
        }
    }
}
```

</details>

<details>
<summary><b>BossSky.cs</b> (110 บรรทัด)</summary>

```csharp
using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// ท้องฟ้าสนามบอส: ทรงกลมพายุหมุนที่สงบลงเมื่อผนึกบอสได้, แฟลชฟ้าผ่า และรุ้งของ True Ending.
    /// การหมุนเป็น shader WeatherForSale/BossSkySwirl.
    /// </summary>
    public sealed class BossSky : MonoBehaviour // ควบคุมท้องฟ้าฉากบอส
    {
        private static readonly int CalmId = Shader.PropertyToID("_Calm"); // id ของค่าความสงบใน shader

        [SerializeField, Tooltip("Renderer of the inside-out sky sphere.")] private Renderer skyRenderer; // renderer ของทรงกลมฟ้า
        [SerializeField] private Light sun; // แสงอาทิตย์ของฉาก
        [SerializeField, Min(0.1f)] private float calmSeconds = 3f; // เวลาที่ฟ้าค่อยๆ สงบ
        [SerializeField] private Color stormSun = new Color(0.82f, 0.84f, 0.92f); // สีแสงตอนพายุ
        [SerializeField] private Color calmSun = new Color(1f, 0.95f, 0.8f); // สีแสงตอนสงบ
        [SerializeField, Min(1f), Tooltip("How far in front of Sam the rainbow stands, metres.")] private float rainbowDistance = 46f; // ระยะรุ้งข้างหน้า Sam
        [SerializeField, Min(1f)] private float rainbowRadius = 34f; // รัศมีโค้งรุ้ง

        private Material skyMaterial; // material ฟ้า (สำเนา)
        private float sunIntensity = 1f; // ความสว่างปกติของแสง
        private GameObject rainbow; // object รุ้งที่สร้างแล้ว

        private void Awake() // เตรียมฟ้าและแสงตอนเริ่ม
        {
            if (skyRenderer != null) // มี renderer ฟ้า
            {
                skyMaterial = skyRenderer.material; // ได้สำเนา material ไม่แก้ asset จริง
                skyMaterial.SetFloat(CalmId, 0f); // เริ่มเป็นพายุเต็มที่
            }
            if (sun != null) // มีแสงอาทิตย์
            {
                sunIntensity = sun.intensity; // จำความสว่างเดิม
                sun.color = stormSun; // ตั้งสีแสงพายุ
            }
        }

        /// <summary>แฟลชแสงอาทิตย์สั้นๆ แบบฟ้าผ่า.</summary>
        public void Flash() // สั่งแฟลชฟ้าผ่า
        {
            if (sun != null) StartCoroutine(FlashRoutine()); // แฟลชเฉพาะเมื่อมีแสง
        }

        /// <summary>อากาศหยุดคลั่ง: ฟ้าค่อยๆ ใส และแสงอุ่นขึ้น.</summary>
        public void Calm() => StartCoroutine(CalmRoutine()); // เริ่มทำให้ฟ้าสงบ

        /// <summary>วาดโค้งรุ้งบนฟ้า (ลุค True Ending).</summary>
        public void ShowRainbow(Vector3 origin, Vector3 forward) // สร้างรุ้งหน้าผู้เล่น
        {
            if (rainbow != null) return; // มีรุ้งแล้ว ไม่สร้างซ้ำ
            forward.y = 0f; // ใช้ทิศแนวราบเท่านั้น
            forward = forward.sqrMagnitude > 0.01f ? forward.normalized : Vector3.forward; // กันทิศศูนย์
            Vector3 right = Vector3.Cross(Vector3.up, forward); // ทิศขวาของรุ้ง
            Vector3 rainbowCentre = origin + forward * rainbowDistance + Vector3.down * 6f; // จุดศูนย์กลางโค้งรุ้ง
            rainbow = new GameObject("Rainbow"); // object แม่ของรุ้ง
            rainbow.transform.SetParent(transform, false); // ผูกกับท้องฟ้า
            Color[] bands = // สีของแต่ละแถบรุ้ง
            {
                new Color(1f, 0.25f, 0.25f), new Color(1f, 0.6f, 0.15f), new Color(1f, 0.95f, 0.3f), // แดง ส้ม เหลือง
                new Color(0.4f, 0.9f, 0.4f), new Color(0.3f, 0.7f, 1f), new Color(0.35f, 0.4f, 1f), new Color(0.7f, 0.4f, 1f), // เขียว ฟ้า คราม ม่วง
            };
            Material mat = new Material(Shader.Find("Sprites/Default")); // material เส้นรุ้งร่วมกัน
            for (int b = 0; b < bands.Length; b++) // สร้างทีละแถบ
            {
                var go = new GameObject("Band" + b); // object ของแถบนี้
                go.transform.SetParent(rainbow.transform, false); // ใส่ใต้รุ้ง
                var line = go.AddComponent<LineRenderer>(); // เส้นสำหรับวาดโค้ง
                line.sharedMaterial = mat; // ใช้ material ร่วม
                line.useWorldSpace = true; // ตำแหน่งเป็นพิกัดโลก
                line.startColor = line.endColor = bands[b]; // ใส่สีแถบ
                line.startWidth = line.endWidth = 1.5f; // ความกว้างแถบ
                line.numCapVertices = 6; // ปลายเส้นมน
                const int points = 40; // จำนวนจุดบนโค้ง
                line.positionCount = points; // ตั้งจำนวนจุด
                float r = rainbowRadius - b * 1.45f; // แถบในเล็กลงทีละนิด
                for (int i = 0; i < points; i++) // วางทุกจุดบนโค้ง
                {
                    float a = Mathf.Lerp(Mathf.PI * 0.08f, Mathf.PI * 0.92f, i / (points - 1f)); // มุมของจุดนี้
                    line.SetPosition(i, rainbowCentre + right * (Mathf.Cos(a) * r) + Vector3.up * (Mathf.Sin(a) * r)); // ตำแหน่งจุดบนครึ่งวงกลม
                }
            }
        }

        private IEnumerator FlashRoutine() // ลำดับแฟลชแสง
        {
            sun.intensity = sunIntensity * 1.8f; // สว่างขึ้นทันที
            yield return new WaitForSeconds(0.09f); // ค้างไว้แป๊บเดียว
            sun.intensity = sunIntensity; // กลับความสว่างเดิม
        }

        private IEnumerator CalmRoutine() // ลำดับทำให้ฟ้าสงบ
        {
            for (float t = 0f; t < calmSeconds; t += Time.deltaTime) // วนจนครบเวลา
            {
                float k = Mathf.SmoothStep(0f, 1f, t / calmSeconds); // ระดับความสงบตามเวลา
                SetCalm(k, Color.Lerp(stormSun, calmSun, k)); // ค่อยๆ เพิ่มความสงบและผสมสีแสง
                yield return null; // รอเฟรมถัดไป
            }
            SetCalm(1f, calmSun); // จบที่สงบเต็มที่
        }

        private void SetCalm(float k, Color sunColour) // ตั้งระดับความสงบของฟ้าและสีแสง
        {
            if (skyMaterial != null) skyMaterial.SetFloat(CalmId, k); // ส่งค่าให้ shader ฟ้า
            if (sun != null) sun.color = sunColour; // ตั้งสีแสงอาทิตย์
        }
    }
}
```

</details>

<details>
<summary><b>BossSuction.cs</b> (184 บรรทัด)</summary>

```csharp
using UnityEngine; // API หลักของ Unity
using UnityEngine.EventSystems; // ใช้ EventTrigger รับการแตะ
using UnityEngine.InputSystem; // ใช้คีย์บอร์ดและจอสัมผัส
using UnityEngine.UI; // ใช้ Image และ Text
using WeatherForSale.Obby; // ใช้ PlayerController
using WeatherForSale.Suction; // ใช้ระบบเกจดูดของแมพ

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// การดูดในฉากบอส: ขวดม่วงดูดบอสที่เหนื่อยขณะผู้เล่นกดปุ่มที่โชว์รัวๆ (PC) หรือแตะปุ่ม (จอสัมผัส).
    /// ใช้ <see cref="SuctionGauge"/> เดียวกับการดูดในแมพ. Sam ค้างท่าดูด และเกจลดลงเรื่อยๆ
    /// ผู้เล่นจึงมีเวลา <see cref="BossConfig.suctionSeconds"/> ให้เต็ม. Implements: story-008 criterion 6.
    /// </summary>
    public sealed class BossSuction : MonoBehaviour // ระบบดูดบอส
    {
        [SerializeField] private BossConfig config; // ค่าตั้งของการสู้บอส
        [SerializeField, Tooltip("The map suction settings: its keys, gauge size, speed, steps and decay are used here too, so the boss suction plays like the normal one.")] private SuctionConfig suctionConfig; // ค่าตั้งการดูดของแมพ
        [SerializeField, Tooltip("Root of the suction HUD; shown only while collecting.")] private GameObject root; // HUD การดูดทั้งหมด
        [SerializeField, Tooltip("Fill bar (Image type Filled, horizontal); follows the gauge 0..1.")] private Image gaugeFill; // แถบเกจ
        [SerializeField] private Text titleText; // หัวข้อ HUD
        [SerializeField, Tooltip("PC: key cap and the \"Press F!\" text.")] private GameObject keyPromptRoot; // กลุ่มบอกปุ่มบน PC
        [SerializeField] private Text keyCapText; // ตัวอักษรบนปุ่ม
        [SerializeField] private Text promptText; // ข้อความบอกให้กด
        [SerializeField, Tooltip("Touch: the button to tap.")] private RectTransform tapButton; // ปุ่มแตะบนมือถือ
        [SerializeField] private Text tapLabel; // ข้อความบนปุ่มแตะ

        [Header("Sam's pose")] // หัวข้อใน Inspector: ท่าของ Sam
        [SerializeField, Tooltip("The suction stage that poses Sam with the bottle (same pose as the map suction).")] private SuctionStage pose; // ตัวจัดท่าถือขวด
        [SerializeField] private PlayerController player; // ตัวผู้เล่น
        [SerializeField, Tooltip("What is drawn into the bottle (the boss).")] private Transform target; // สิ่งที่ถูกดูด (บอส)

        private SuctionGauge gauge; // เกจของรอบนี้
        private float sinceChange; // เวลาตั้งแต่เปลี่ยนปุ่มล่าสุด
        private bool boostPending; // รอบถัดไปจะบูสต์
        private bool boosted; // รอบนี้บูสต์อยู่
        private Key currentKey = Key.None; // ปุ่มที่ต้องกดตอนนี้
        private bool touchMode; // เล่นด้วยจอสัมผัสหรือไม่

        /// <summary>True เมื่อการดูดรอบนี้ (หรือรอบหน้า) ได้บูสต์จากคริสตัล.</summary>
        public bool Boosted => boosted; // อ่านสถานะบูสต์

        /// <summary>เวลาที่ผู้เล่นมีในการดูดรอบนี้ (นานขึ้นเมื่อบูสต์).</summary>
        public float WindowSeconds => config.suctionSeconds + (boosted ? config.boostExtraSeconds : 0f); // เวลาดูดรวมโบนัส

        /// <summary>ตั้งให้การดูดครั้งหน้าบูสต์ (เก็บคริสตัลแล้ว).</summary>
        public void Boost() => boostPending = true; // จองบูสต์ไว้รอบหน้า

        /// <summary>True ขณะที่ผู้เล่นเติมเกจได้.</summary>
        public bool IsActive { get; private set; } // กำลังดูดอยู่หรือไม่

        /// <summary>ปุ่มที่โชว์บน PC (Key.None ในโหมดสัมผัสหรือก่อน Begin ครั้งแรก).</summary>
        public Key CurrentKey => currentKey; // อ่านปุ่มปัจจุบัน

        /// <summary>True เมื่อเกจเต็ม.</summary>
        public bool IsFull => gauge != null && gauge.IsFull; // เกจเต็มแล้วหรือยัง

        /// <summary>ค่าเกจ 0..1 (0 ก่อน <see cref="Begin"/> ครั้งแรก).</summary>
        public float Fill => gauge != null ? gauge.Normalized : 0f; // ค่าเกจแบบ 0..1

        private void Awake() // ตั้งปุ่มแตะและซ่อน HUD
        {
            if (tapButton != null) // มีปุ่มแตะ
            {
                EventTrigger trigger = tapButton.GetComponent<EventTrigger>(); // ใช้ตอนกดลง ไม่ใช่คลิก เพื่อให้แตะรัวนับได้
                if (trigger == null) trigger = tapButton.gameObject.AddComponent<EventTrigger>(); // ไม่มีก็เพิ่มใหม่
                var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown }; // เหตุการณ์กดลง
                entry.callback.AddListener(OnTapPointerDown); // ผูกฟังก์ชันตอนแตะ
                trigger.triggers.Add(entry); // ลงทะเบียนเหตุการณ์
            }
            if (root != null) root.SetActive(false); // ซ่อน HUD ตอนเริ่ม
        }

        /// <summary>เริ่มเกจว่างใหม่และโชว์ข้อความบอกปุ่ม.</summary>
        public void Begin() // เริ่มการดูดรอบใหม่
        {
            boosted = boostPending; // ใช้บูสต์ที่จองไว้
            boostPending = false; // ล้างการจอง
            gauge = new SuctionGauge(suctionConfig.gaugeMax, suctionConfig.stepSize, boosted ? 0f : suctionConfig.decayPerSecond * config.suctionDecayMultiplier); // สร้างเกจ (บูสต์ไม่ลด)
            sinceChange = 0f; // รีเซ็ตตัวจับเวลาเปลี่ยนปุ่ม
            gauge.StepReached += OnStepReached; // ฟังเมื่อถึงขั้นของเกจ
            IsActive = true; // เปิดรับการกด
            touchMode = WeatherForSale.UI.DeviceKind.IsTouchDevice; // มือถือ/iPad ใช้โหมดแตะ PC ใช้คีย์บอร์ด
            if (root != null) root.SetActive(true); // โชว์ HUD
            if (titleText != null) titleText.text = boosted ? config.boostedTitle : config.collectingTitle; // ตั้งหัวข้อ
            if (tapLabel != null) tapLabel.text = config.tapLabel; // ตั้งข้อความปุ่มแตะ
            if (keyPromptRoot != null) keyPromptRoot.SetActive(!touchMode); // โชว์ปุ่มคีย์บอร์ดบน PC
            if (tapButton != null) tapButton.gameObject.SetActive(touchMode); // โชว์ปุ่มแตะบนมือถือ
            if (!touchMode) DrawKey(); // สุ่มปุ่มแรก
            Refresh(); // อัปเดตแถบเกจ

            if (player != null) // Sam ยืนนิ่งหันหาบอสและดึงด้วยขวด
            {
                player.SetVirtualMove(Vector2.zero); // หยุดการเดิน
                player.ControlEnabled = false; // ปิดการควบคุม
            }
            if (pose != null && target != null) pose.BeginFacing(target, config.suctionStreakColor, config.suctionStreakRadius, config.bottleColour); // เริ่มท่าดูดหันหาบอส
        }

        /// <summary>ตำแหน่งปากขวดที่ถือ: บอสถูกดูดเข้าตรงนี้.</summary>
        public Vector3 BottleMouth => pose != null && pose.IsRunning ? pose.BottleMouth : transform.position; // จุดปากขวด

        /// <summary>
        /// ซ่อน HUD และหยุดรับ input. ถ้า <paramref name="keepPose"/> Sam ค้างท่าดูดถือขวด (ดูดครั้งสุดท้าย);
        /// เรียก <see cref="ReleasePose"/> ทีหลัง.
        /// </summary>
        public void End(bool keepPose = false) // จบการดูด
        {
            IsActive = false; // ปิดรับการกด
            if (gauge != null) gauge.StepReached -= OnStepReached; // เลิกฟังเกจ
            if (root != null) root.SetActive(false); // ซ่อน HUD
            if (!keepPose) ReleasePose(); // คืนท่าปกติถ้าไม่ต้องค้าง
        }

        /// <summary>เก็บขวดและคืนการควบคุม Sam ให้ผู้เล่น.</summary>
        public void ReleasePose() // ปล่อยท่าดูด
        {
            if (pose != null) pose.End(); // จบท่าถือขวด
            if (player != null) player.ControlEnabled = true; // คืนการควบคุม
        }

        private void Update() // ทำงานทุกเฟรม
        {
            if (!IsActive || gauge == null) return; // ไม่ได้ดูด ข้าม

            if (!touchMode && Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) // แตะจอครั้งแรก สลับเป็นโหมดแตะ
            {
                touchMode = true; // เปลี่ยนเป็นโหมดแตะ
                if (keyPromptRoot != null) keyPromptRoot.SetActive(false); // ซ่อนปุ่มคีย์บอร์ด
                if (tapButton != null) tapButton.gameObject.SetActive(true); // โชว์ปุ่มแตะ
            }

            Keyboard keyboard = Keyboard.current; // คีย์บอร์ดปัจจุบัน
            if (!touchMode && keyboard != null && currentKey != Key.None && keyboard[currentKey].wasPressedThisFrame) Pull(); // กดถูกปุ่ม เติมเกจ
            gauge.Tick(Time.deltaTime); // ให้เกจลดตามเวลา
            sinceChange += Time.deltaTime; // นับเวลาตั้งแต่เปลี่ยนปุ่ม
            if (!touchMode && suctionConfig.changeEverySeconds > 0f && sinceChange >= suctionConfig.changeEverySeconds) DrawKey(); // ถึงเวลาเปลี่ยนปุ่ม
            Refresh(); // อัปเดตแถบเกจ
        }

        private void OnTapPointerDown(BaseEventData _) // เมื่อแตะปุ่มบนจอ
        {
            if (!IsActive || !touchMode || gauge == null) return; // ไม่ได้อยู่โหมดแตะ ข้าม
            Pull(); // เติมเกจ
            Refresh(); // อัปเดตแถบเกจทันที
        }

        private void Pull() // เติมเกจหนึ่งครั้งและให้ Sam กระตุกขวด
        {
            gauge.Add(suctionConfig.amountPerPress * config.suctionGainMultiplier * (boosted ? config.boostGainMultiplier : 1f)); // เพิ่มค่าเกจ (บูสต์เพิ่มมากขึ้น)
            if (pose != null) pose.NotifyPull(); // เล่นท่าดึง
        }

        private void OnStepReached(int step) // เมื่อเกจถึงขั้นใหม่
        {
            if (!touchMode) DrawKey(); // เปลี่ยนปุ่มบน PC
        }

        /// <summary>สุ่มปุ่มใหม่จากรายการของแมพ ไม่ซ้ำปุ่มเดิมติดกัน.</summary>
        private void DrawKey() // สุ่มปุ่มที่ต้องกด
        {
            sinceChange = 0f; // รีเซ็ตตัวจับเวลา
            Key[] keys = suctionConfig.keys; // รายการปุ่มที่ใช้ได้
            if (keys == null || keys.Length == 0) currentKey = Key.Space; // ไม่มีรายการ ใช้ Space
            else if (keys.Length == 1) currentKey = keys[0]; // มีปุ่มเดียว ใช้ปุ่มนั้น
            else // มีหลายปุ่ม สุ่มไม่ซ้ำ
            {
                Key next; // ปุ่มที่สุ่มได้
                int guard = 0; // กันวนไม่จบ
                do { next = keys[Random.Range(0, keys.Length)]; } while ((next == currentKey || next == Key.None) && ++guard < 16); // สุ่มจนได้ปุ่มใหม่
                currentKey = next; // ใช้ปุ่มใหม่
            }
            if (keyCapText != null) keyCapText.text = KeyLabel(currentKey); // แสดงชื่อปุ่ม
            if (promptText != null) promptText.text = string.Format(config.promptFormat, KeyLabel(currentKey)); // แสดงข้อความ "กด X!"
        }

        private static string KeyLabel(Key key) => key == Key.Space ? "SPACE" : key.ToString(); // ชื่อปุ่มที่โชว์

        private void Refresh() // อัปเดตแถบเกจ
        {
            if (gaugeFill != null) gaugeFill.fillAmount = Mathf.Clamp01(Fill); // ตั้งความยาวแถบ
        }
    }
}
```

</details>

<details>
<summary><b>IBossArena.cs</b> (61 บรรทัด)</summary>

```csharp
using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// สิ่งที่ท่าโจมตีขอจากสนามได้: ตำแหน่งต่างๆ, ที่สร้างรูปเตือน และวิธีทำร้ายผู้เล่น.
    /// <see cref="BossFightController"/> เป็นตัว implement; ท่าโจมตีไม่แตะ object ในฉากเอง.
    /// </summary>
    public interface IBossArena // สัญญาระหว่างท่าโจมตีกับสนาม
    {
        /// <summary>กึ่งกลางพื้นสนาม (ระดับผิวพื้น).</summary>
        Vector3 Center { get; } // จุดกลางสนาม

        /// <summary>รัศมีพื้นที่เดินได้ (เมตร).</summary>
        float Radius { get; } // รัศมีสนาม

        /// <summary>ความสูงเหนือ <see cref="Center"/> ที่รูปเตือนวางอยู่ (เมตร).</summary>
        float WarningHeight { get; } // ความสูงของรูปเตือนเหนือพื้น

        /// <summary>Transform ของผู้เล่น (ตำแหน่งเท้า).</summary>
        Transform Player { get; } // ตัวผู้เล่น

        /// <summary>Transform ของบอส (กลางลำตัว). ท่าขยับบอสด้านข้างได้; มันจะกลับกลางเอง.</summary>
        Transform Boss { get; } // ตัวบอส

        /// <summary>ความสูงพักของบอสตั้งแต่เริ่มสู้; ทุกท่ารักษาค่านี้.</summary>
        float BossRestHeight { get; } // ความสูงปกติของบอส

        /// <summary>ตั้งความสูงกลางตัวบอสเหนือพื้น (บอสค่อยๆ ลอยไป).</summary>
        void SetBossHeight(float centreHeight); // สั่งบอสลอยไปความสูงนี้

        /// <summary>บอกบอสว่าท่าปัจจุบันขยับมันเอง (ท่าพุ่ง) จึงห้ามลอยกลับกลาง.</summary>
        void SetBossMoving(bool moving); // เปิด/ปิดการลอยกลับกลาง

        /// <summary>รัน <paramref name="routine"/> คู่กับท่าที่เรียก; หยุดเมื่อจบการสู้.</summary>
        Coroutine StartRoutine(IEnumerator routine); // เริ่ม coroutine เสริม

        /// <summary>แผ่นวงกลมสีบนพื้น (รูปเตือน/รูปโดน). ลบด้วย <see cref="Release"/> หรือเมื่อจบการสู้.</summary>
        GameObject SpawnDisc(Vector3 center, float radius, Color color); // สร้างแผ่นวงกลม

        /// <summary>กล่องสี (กำแพงลม/สายฟ้า). ลบด้วย <see cref="Release"/> หรือเมื่อจบการสู้.</summary>
        GameObject SpawnBox(Vector3 center, Vector3 size, Quaternion rotation, Color color); // สร้างกล่อง

        /// <summary>รูปที่มี mesh ของตัวเอง (วงลูกเห็บ). mesh ถูกทำลายพร้อมรูป.</summary>
        GameObject SpawnMesh(Mesh mesh, Vector3 position, Color color); // สร้างรูปจาก mesh

        /// <summary>ลบรูปที่สร้างจาก <see cref="SpawnDisc"/>, <see cref="SpawnBox"/> หรือ <see cref="SpawnMesh"/>.</summary>
        void Release(GameObject shape); // ลบรูปออก

        /// <summary>
        /// ผลักผู้เล่นกระเด็นจากการโดน. ไม่มีเลือด: ตกขอบสนามคือแพ้. ไม่สนใจการโดนซ้ำในช่วงสั้นๆ หลังโดน.
        /// </summary>
        /// <param name="pushDirection">ทิศแนวราบที่ผู้เล่นกระเด็น (ไม่ต้อง normalize).</param>
        /// <param name="pushSpeed">ความเร็วกระเด็น (เมตร/วินาที).</param>
        void HitPlayer(Vector3 pushDirection, float pushSpeed); // ทำให้ผู้เล่นกระเด็น

        /// <summary>แฟลชจอขาวสั้นๆ (ฟ้าผ่า).</summary>
        void Flash(); // แฟลชหน้าจอ
    }
}
```

</details>

<details>
<summary><b>SuctionBoostItem.cs</b> (47 บรรทัด)</summary>

```csharp
using System; // ใช้ Action สำหรับ event
using UnityEngine; // API หลักของ Unity
using WeatherForSale.Obby; // ใช้ PlayerController

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// คริสตัลพายุที่บอสดรอปในเฟสหลังหลังดูดสำเร็จ. ลอย หมุน เรืองแสง; Sam เดินชนเพื่อเก็บ
    /// แล้วการดูดครั้งถัดไปง่ายขึ้น (แรงขึ้น นานขึ้น เกจไม่ลด).
    /// </summary>
    [RequireComponent(typeof(SphereCollider))] // ต้องมี SphereCollider เสมอ
    public sealed class SuctionBoostItem : MonoBehaviour // ไอเทมคริสตัลบูสต์การดูด
    {
        [SerializeField, Min(0f), Tooltip("Spin speed, degrees per second.")] private float spinDegreesPerSecond = 90f; // ความเร็วหมุน (องศา/วินาที)
        [SerializeField, Min(0f), Tooltip("Height of the bob, metres.")] private float bobHeight = 0.35f; // ระยะลอยขึ้นลง
        [SerializeField, Min(0.1f), Tooltip("Radius within which Sam picks it up, metres.")] private float pickupRadius = 1.8f; // รัศมีที่เก็บได้

        private Vector3 basePosition; // ตำแหน่งตั้งต้นสำหรับลอยขึ้นลง
        private bool taken; // เก็บไปแล้วหรือยัง

        /// <summary>เรียกครั้งเดียวเมื่อผู้เล่นเก็บคริสตัล.</summary>
        public event Action Collected; // แจ้งเมื่อถูกเก็บ

        private void Awake() // ตั้งค่า collider ตอนสร้าง
        {
            var sphere = GetComponent<SphereCollider>(); // หยิบ collider ทรงกลม
            sphere.isTrigger = true; // ให้เป็น trigger ไม่ชนจริง
            sphere.radius = pickupRadius / Mathf.Max(0.01f, transform.lossyScale.x); // ปรับรัศมีตามสเกลของวัตถุ
        }

        private void Start() => basePosition = transform.position; // จำตำแหน่งเริ่มต้น

        private void Update() // ทำงานทุกเฟรม
        {
            transform.Rotate(0f, spinDegreesPerSecond * Time.deltaTime, 0f, Space.World); // หมุนรอบแกนตั้ง
            transform.position = basePosition + Vector3.up * (Mathf.Sin(Time.time * 2.2f) * bobHeight); // ลอยขึ้นลงแบบคลื่น sine
        }

        private void OnTriggerEnter(Collider other) // มีอะไรชนเข้ามา
        {
            if (taken || other.GetComponentInParent<PlayerController>() == null) return; // ไม่ใช่ผู้เล่นหรือเก็บแล้ว ข้าม
            taken = true; // จำว่าเก็บแล้ว
            Collected?.Invoke(); // แจ้งว่าถูกเก็บ
            Destroy(gameObject); // ลบคริสตัลออกจากฉาก
        }
    }
}
```

</details>

<details>
<summary><b>TempestBoss.cs</b> (290 บรรทัด)</summary>

```csharp
using System; // ใช้ Action สำหรับ event
using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>สถานะของการสู้บอส เรียงตามลำดับที่วนผ่าน.</summary>
    public enum BossState // สถานะบอส
    {
        /// <summary>ยังไม่เริ่ม.</summary>
        Idle, // ยังไม่เริ่ม
        /// <summary>ช่วงเปิดตัว ยังไม่โจมตี.</summary>
        Intro, // ช่วงเปิดตัว
        /// <summary>กำลังเล่นท่าโจมตี.</summary>
        Attack, // กำลังโจมตี
        /// <summary>ลอยต่ำลงและโชว์ว่าเหนื่อย; ต่อไปเปิดให้ดูด.</summary>
        Tired, // บอสเหนื่อย
        /// <summary>ผู้เล่นเติมเกจดูด.</summary>
        Suction, // กำลังดูด
        /// <summary>ดูดสำเร็จ: บอสกุมหัวเจ็บ.</summary>
        Pain, // บอสเจ็บ
        /// <summary>HP เป็น 0: ถูกดูดเข้าขวด.</summary>
        Defeated, // แพ้แล้ว
        /// <summary>การสู้จบ (ผู้เล่นแพ้หรือหมดเวลา).</summary>
        Stopped, // หยุดการสู้
    }

    /// <summary>
    /// Tempest บอสลับ. state machine เล็กๆ: Attack(ท่า) -> Tired -> Suction -> Attack ... จน HP เป็น 0 (Defeated).
    /// ท่าโจมตีเป็น asset <see cref="BossAttackPattern"/> คลาสนี้จึงไม่รู้จักท่าใดเลย. ดูดสำเร็จลด HP หนึ่ง; หมดเวลาก่อนเต็มบอสฟื้น.
    /// Implements: story-008 criteria 2, 5, 6, 7.
    /// </summary>
    public sealed class TempestBoss : MonoBehaviour // ตัวควบคุมบอส Tempest
    {
        [SerializeField] private BossConfig config; // ค่าตั้งการสู้บอส
        [SerializeField, Tooltip("The Tempest model; turns to face the player and bobs.")] private Transform visual; // โมเดลบอส
        [SerializeField] private BossSuction suction; // ระบบดูด
        [SerializeField, Tooltip("Where the boss is drawn to when defeated (the purple bottle).")] private Transform absorbTarget; // ขวดบนพื้นที่บอสถูกดูดเข้า
        [SerializeField, Min(0.2f), Tooltip("Seconds the defeat animation takes.")] private float defeatSeconds = 2.4f; // เวลาแอนิเมชันแพ้
        [SerializeField, Tooltip("Optional rigged model animator. When set, the pain moment triggers \"Pain\"; without one the boss shakes and squashes instead.")] private Animator painAnimator; // animator ท่าเจ็บ (ถ้ามี)

        private IBossArena arena; // สนามที่บอสสู้
        private float targetHeight; // ความสูงเป้าหมายของบอส
        private Vector3 baseScale = Vector3.one; // สเกลเดิมของโมเดล
        private Vector3 baseLocalPosition; // ตำแหน่งจัดกลางของโมเดล (คงไว้ตอนสั่น)
        private Coroutine loop; // coroutine วงจรการโจมตี
        private float painStarted; // เวลาที่เริ่มเจ็บ

        /// <summary>สถานะปัจจุบัน.</summary>
        public BossState State { get; private set; } = BossState.Idle; // สถานะบอสตอนนี้

        /// <summary>HP ปัจจุบัน.</summary>
        public int Hp { get; private set; } // HP ตอนนี้

        /// <summary>HP สูงสุด.</summary>
        public int MaxHp => config != null ? config.bossMaxHp : 1; // HP สูงสุดจาก config

        /// <summary>จำนวนรอบที่จบแล้ว (หนึ่งรอบ = ท่าของเฟส แล้วช่วงเหนื่อย).</summary>
        public int Round { get; private set; } // นับรอบ

        /// <summary>เฟส 1-3 ตาม HP ที่เหลือ (ดู <see cref="BossConfig"/>).</summary>
        public int Phase => PhaseForHp(Hp); // เฟสปัจจุบัน

        /// <summary>เรียกทุกครั้งที่สถานะเปลี่ยน.</summary>
        public event Action<BossState> StateChanged; // แจ้งเปลี่ยนสถานะ

        /// <summary>เรียกพร้อม (hp, max) ทุกครั้งที่ HP เปลี่ยน.</summary>
        public event Action<int, int> HpChanged; // แจ้ง HP เปลี่ยน

        /// <summary>เรียกพร้อมชื่อท่าเมื่อเริ่มโจมตี.</summary>
        public event Action<string> PatternStarted; // แจ้งเริ่มท่า

        /// <summary>เรียกเมื่อดูดสำเร็จและลด HP.</summary>
        public event Action Hit; // แจ้งบอสโดน

        /// <summary>เรียกพร้อมเฟสใหม่เมื่อเปลี่ยน (2 หรือ 3).</summary>
        public event Action<int> PhaseChanged; // แจ้งเปลี่ยนเฟส

        /// <summary>เรียกหลังดูดสำเร็จเมื่อบอสดรอปคริสตัล.</summary>
        public event Action ItemDropped; // แจ้งดรอปคริสตัล

        /// <summary>เรียกเมื่อหมดเวลาดูดก่อนเกจเต็ม.</summary>
        public event Action SuctionFailed; // แจ้งดูดไม่สำเร็จ

        /// <summary>เรียกเมื่อเริ่มแอนิเมชันแพ้ (ขวดโผล่ได้แล้ว).</summary>
        public event Action DefeatStarted; // แจ้งเริ่มแพ้

        /// <summary>เรียกครั้งเดียวเมื่อบอสหายไป.</summary>
        public event Action Defeated; // แจ้งบอสหายไปแล้ว

        private int PhaseForHp(int hp) // หาเฟสจาก HP
        {
            if (config == null) return 1; // ไม่มี config ถือเป็นเฟส 1
            if (hp <= config.phase3AtHp) return 3; // HP ต่ำพอ เฟส 3
            return hp <= config.phase2AtHp ? 2 : 1; // ไม่งั้นเฟส 2 หรือ 1
        }

        /// <summary>ความสูงกลางตัวเหนือพื้นตอนเริ่มสู้ (ที่ฉากวางบอสไว้). ทุกรอบกลับมาที่นี่.</summary>
        public float RestHeight { get; private set; } // ความสูงพักของบอส

        /// <summary>ตั้งความสูงกลางตัวเหนือพื้น (ทุกท่าใหม่รีเซ็ตเป็น <see cref="RestHeight"/>).</summary>
        public void SetTargetHeight(float centreHeight) => targetHeight = centreHeight; // ตั้งความสูงเป้าหมาย

        /// <summary>ให้สนามแก่บอส. เรียกก่อน <see cref="Begin"/>.</summary>
        public void Initialize(IBossArena bossArena) // เตรียมบอสก่อนสู้
        {
            arena = bossArena; // จำสนาม
            Hp = config.bossMaxHp; // HP เต็ม
            RestHeight = transform.position.y - arena.Center.y; // ใช้ความสูงที่ฉากวางไว้ตลอดการสู้
            if (RestHeight < 1f) RestHeight = config.bossHoverHeight; // ต่ำเกิน ใช้ค่าจาก config
            targetHeight = RestHeight; // เริ่มที่ความสูงพัก
            if (visual != null) // มีโมเดล
            {
                baseScale = visual.localScale; // จำสเกลเดิม
                baseLocalPosition = visual.localPosition; // จำตำแหน่งเดิม
            }
            HpChanged?.Invoke(Hp, config.bossMaxHp); // แจ้ง HP เริ่มต้น
        }

        /// <summary>เริ่มวงจรการโจมตี.</summary>
        public void Begin() // เริ่มสู้
        {
            if (loop != null || arena == null) return; // เริ่มแล้วหรือยังไม่มีสนาม ข้าม
            loop = StartCoroutine(Cycle()); // เริ่มวงจร
        }

        /// <summary>หยุดวงจร (ผู้เล่นแพ้หรือหมดเวลา). บอสอยู่ที่เดิม.</summary>
        public void Stop() // หยุดสู้
        {
            if (loop != null) StopCoroutine(loop); // หยุด coroutine
            loop = null; // ล้างตัวอ้างอิง
            if (suction != null) suction.End(); // ปิดการดูด
            if (State != BossState.Defeated) SetState(BossState.Stopped); // ตั้งสถานะหยุดถ้ายังไม่แพ้
        }

        private void Update() // ทำงานทุกเฟรม
        {
            if (arena == null || State == BossState.Defeated) return; // ไม่มีสนามหรือแพ้แล้ว ข้าม
            float bob = Mathf.Sin(Time.time * 1.6f) * 0.25f; // ลอยขึ้นลงเบาๆ
            if (!attackMovesBoss) // ท่าไม่ได้ขยับบอสเอง ลอยกลับกลาง
            {
                Vector3 p = transform.position; // ตำแหน่งปัจจุบัน
                p.y = Mathf.Lerp(p.y, arena.Center.y + targetHeight + bob, 1f - Mathf.Exp(-4f * Time.deltaTime)); // ค่อยๆ ไปความสูงเป้าหมาย
                float side = 1f - Mathf.Exp(-2.5f * Time.deltaTime); // อัตราลอยกลับกลางแนวราบ
                p.x = Mathf.Lerp(p.x, arena.Center.x, side); // ลอยกลับกลางแกน X
                p.z = Mathf.Lerp(p.z, arena.Center.z, side); // ลอยกลับกลางแกน Z
                transform.position = p; // ตั้งตำแหน่งใหม่
            }

            if (State == BossState.Pain && visual != null && painAnimator == null) // ไม่มี rig: สั่นและบีบแทนท่าเจ็บ
            {
                float k = Mathf.Clamp01(1f - (Time.time - painStarted) / config.painSeconds); // ความแรงที่ค่อยๆ ลด
                visual.localPosition = baseLocalPosition + new Vector3(Mathf.Sin(Time.time * 55f), Mathf.Cos(Time.time * 47f) * 0.5f, 0f) * (0.35f * k); // สั่นโมเดล
                visual.localScale = baseScale * (1f - 0.12f * Mathf.Sin(Mathf.Clamp01(1f - k) * Mathf.PI)); // บีบตัวแล้วคืน
            }

            if (visual != null && arena.Player != null) // หันหน้าหาผู้เล่น
            {
                Vector3 to = arena.Player.position - visual.position; // ทิศไปผู้เล่น
                to.y = 0f; // หมุนแนวราบเท่านั้น
                if (to.sqrMagnitude > 0.01f) visual.rotation = Quaternion.Slerp(visual.rotation, Quaternion.LookRotation(to), 1f - Mathf.Exp(-5f * Time.deltaTime)); // ค่อยๆ หัน
            }
        }

        /// <summary>True ขณะที่ท่าโจมตีขยับบอสเอง (ท่าพุ่ง); บอสจะไม่ลอยกลับกลาง.</summary>
        public bool attackMovesBoss; // ท่ากำลังขยับบอสเองหรือไม่

        private IEnumerator Cycle() // วงจรการสู้หลัก
        {
            SetState(BossState.Intro); // เข้าช่วงเปิดตัว
            yield return new WaitForSeconds(config.introSeconds); // รอเปิดตัว

            while (true) // วนจนบอสแพ้
            {
                int phase = Phase; // เฟสของรอบนี้
                float difficulty = config.phaseDifficulty != null && config.phaseDifficulty.Length >= phase ? config.phaseDifficulty[phase - 1] : 1f + 0.7f * (phase - 1); // ความยากของเฟส
                BossAttackPattern[] pool = phase == 1 && config.phase1Patterns != null && config.phase1Patterns.Length > 0 ? config.phase1Patterns : config.patterns; // ชุดท่าของเฟส
                int attacks = config.attacksPerRound != null && config.attacksPerRound.Length >= phase ? Mathf.Max(1, config.attacksPerRound[phase - 1]) : pool.Length; // จำนวนท่าในรอบนี้
                int played = 0; // นับท่าที่เล่นไป
                foreach (BossAttackPattern pattern in Shuffled(pool)) // เล่นท่าแบบสุ่มลำดับ
                {
                    if (pattern == null) continue; // ช่องว่าง ข้าม
                    if (played++ >= attacks) break; // ครบจำนวนแล้ว หยุด
                    targetHeight = RestHeight; // กลับความสูงพัก
                    attackMovesBoss = false; // เริ่มท่าโดยบอสยังลอยเอง
                    SetState(BossState.Attack); // เข้าสถานะโจมตี
                    PatternStarted?.Invoke(pattern.displayName); // แจ้งชื่อท่า
                    WeatherForSale.Audio.GameAudio.PlayBossAttack("BossRoar"); // บอสคำรามก่อนโจมตี
                    yield return StartCoroutine(pattern.Run(arena, difficulty)); // เล่นท่าจนจบ
                    attackMovesBoss = false; // ไม่ค้างสถานะ "ท่าขยับบอส"
                    targetHeight = RestHeight; // กลับความสูงพัก
                    yield return new WaitForSeconds(config.pauseBetweenAttacks / difficulty); // พักก่อนท่าถัดไป
                }

                SetState(BossState.Tired); // บอสเหนื่อย
                targetHeight = RestHeight; // ความสูงเดิม (ขวดเอื้อมถึง)
                yield return new WaitForSeconds(config.tiredWarnSeconds); // เตือนก่อนเปิดดูด

                SetState(BossState.Suction); // เข้าช่วงดูด
                suction.Begin(); // เริ่มเกจดูด
                float left = suction.WindowSeconds; // เวลาที่เหลือ
                while (left > 0f && !suction.IsFull) // รอจนเต็มหรือหมดเวลา
                {
                    left -= Time.deltaTime; // ลดเวลาที่เหลือ
                    yield return null; // รอเฟรมถัดไป
                }
                bool success = suction.IsFull; // ดูดสำเร็จหรือไม่
                bool finalBlow = success && Hp <= 1; // เป็นการดูดครั้งสุดท้ายหรือไม่
                suction.End(finalBlow); // ครั้งสุดท้าย Sam ค้างท่าถือขวด

                if (success) // ดูดสำเร็จ
                {
                    int phaseBefore = Phase; // เฟสก่อนลด HP
                    Hp = Mathf.Max(0, Hp - 1); // ลด HP หนึ่ง
                    HpChanged?.Invoke(Hp, config.bossMaxHp); // แจ้ง HP ใหม่
                    Hit?.Invoke(); // แจ้งบอสโดน
                    if (Hp == 0) // HP หมด
                    {
                        yield return StartCoroutine(Defeat()); // เล่นฉากแพ้
                        loop = null; // จบวงจร
                        yield break; // ออกจาก coroutine
                    }

                    yield return StartCoroutine(Pain()); // บอสเจ็บ
                    if (Phase != phaseBefore) PhaseChanged?.Invoke(Phase); // แจ้งเฟสใหม่
                    if (Phase >= config.dropFromPhase) ItemDropped?.Invoke(); // ดรอปคริสตัลในเฟสหลัง
                    yield return new WaitForSeconds(0.6f); // พักสั้นๆ
                }
                else // ดูดไม่ทัน
                {
                    SuctionFailed?.Invoke(); // แจ้งบอสหลุด
                    yield return new WaitForSeconds(0.8f); // พักสั้นๆ
                }
                Round++; // นับรอบ
            }
        }

        private IEnumerator Pain() // ลำดับบอสเจ็บ
        {
            SetState(BossState.Pain); // เข้าสถานะเจ็บ
            painStarted = Time.time; // จำเวลาเริ่มเจ็บ
            if (painAnimator != null) painAnimator.SetTrigger("Pain"); // เล่นท่าเจ็บถ้ามี rig
            yield return new WaitForSeconds(config.painSeconds); // รอจนหายเจ็บ
            if (visual != null) // คืนโมเดลเป็นปกติ
            {
                visual.localPosition = baseLocalPosition; // คืนตำแหน่งจัดกลาง (ไม่ใช่ศูนย์)
                visual.localScale = baseScale; // คืนสเกลเดิม
            }
        }

        private IEnumerator Defeat() // ลำดับบอสถูกดูดเข้าขวด
        {
            SetState(BossState.Defeated); // เข้าสถานะแพ้
            DefeatStarted?.Invoke(); // แจ้งเริ่มแพ้
            Vector3 from = transform.position; // ตำแหน่งเริ่ม
            for (float t = 0f; t < defeatSeconds; t += Time.deltaTime) // ช่วงถูกดูด
            {
                float k = Mathf.SmoothStep(0f, 1f, t / defeatSeconds); // ความคืบหน้าแบบนุ่ม
                Vector3 to = suction != null && suction.BottleMouth != suction.transform.position ? suction.BottleMouth // ปากขวดในมือ Sam
                    : absorbTarget != null ? absorbTarget.position + Vector3.up * 0.6f : from; // หรือขวดบนพื้น หรือที่เดิม
                transform.position = Vector3.Lerp(from, to, k); // เลื่อนเข้าขวด
                if (visual != null) // ย่อและหมุนโมเดล
                {
                    visual.localScale = baseScale * Mathf.Max(0.02f, 1f - k); // หดเล็กลง
                    visual.Rotate(0f, 540f * Time.deltaTime * k, 0f, Space.World); // หมุนเร็วขึ้น
                }
                yield return null; // รอเฟรมถัดไป
            }
            if (visual != null) visual.gameObject.SetActive(false); // ซ่อนโมเดล
            Defeated?.Invoke(); // แจ้งบอสหายไป
        }

        private void SetState(BossState next) // เปลี่ยนสถานะและแจ้ง
        {
            State = next; // ตั้งสถานะใหม่
            StateChanged?.Invoke(next); // แจ้งผู้ฟัง
        }

        private static BossAttackPattern[] Shuffled(BossAttackPattern[] source) // สุ่มลำดับท่า
        {
            var copy = (BossAttackPattern[])source.Clone(); // สำเนาไม่แก้ของเดิม
            for (int i = copy.Length - 1; i > 0; i--) // สลับแบบ Fisher-Yates
            {
                int j = UnityEngine.Random.Range(0, i + 1); // ตำแหน่งสุ่ม
                (copy[i], copy[j]) = (copy[j], copy[i]); // สลับสองช่อง
            }
            return copy; // คืนชุดที่สุ่มแล้ว
        }
    }
}
```

</details>


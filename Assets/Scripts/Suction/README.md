# มินิเกมดูดอากาศ (`Assets/Scripts/Suction`)

> ท้ายด่าน: กดปุ่มที่สุ่มขึ้นจอรัวๆ (มือถือแตะปุ่มที่ย้ายที่) จนเกจเต็ม แล้วดูดอากาศเข้าขวด

**ไฟล์ในโฟลเดอร์นี้:** 5 script · 1,361 บรรทัด

## สารบัญ

1. [ตารางสรุป script](#ตารางสรุป-script)
2. [รายละเอียดแต่ละ script](#รายละเอียดแต่ละ-script)
3. [โค้ดทั้งหมด](#โค้ดทั้งหมด)

## ตารางสรุป script

| Script | ใช้ทำอะไรในเกม | ทำงานยังไง (ฟังก์ชันหลัก) | ค่าที่ตั้งได้ใน Inspector | บรรทัด |
|---|---|---|---|---|
| [SuctionConfig.cs](#suctionconfigcs) | มินิเกมดูดจะแสดงปุ่มแบบไหน | `ForMap`, `StarsFor`, `CountStars` | `mapId`, `orbColor`, `streakColor`, `keys`, `inputMode`, `cameraLocalPosition`, `cameraLookLocal`, `bottleHoldDrop` … | 246 |
| [SuctionGauge.cs](#suctiongaugecs) | เกจ "Collecting" ของมินิเกมดูด เป็น C# ล้วนจึงทดสอบได้โดยไม่ต้องมี scene ค่าอยู่ช่วง 0..`Max` เริ่มที่ 0 และลดลงเองได้จนกว่าจะเต็ม เต็มแล้วจะค้างไว้ ทุกครั้งที่แตะช่วงใหม่ (ทีละ `StepSize`) จะยิง `StepReached` หนึ่งครั้ง ลดลงแล้วขึ้นใหม่จะไม่ยิงซ้ำ (story-003  | `Add`, `Tick` | `Normalized` | 79 |
| [SuctionMinigame.cs](#suctionminigamecs) | ช่วงของมินิเกมดูด | `Begin` | `config`, `strings`, `loop`, `hudRoot`, `gaugeFill`, `gaugePercentText`, `keyPromptRoot`, `keyCapText` … | 382 |
| [SuctionStage.cs](#suctionstagecs) | ฉากดูดอากาศที่ท้ายด่าน (ส่วน 3D ส่วน UI และการกดอยู่ที่ `SuctionMinigame`) `Begin` จะหยุดแซมที่ SuctionSpot หมุนกล้องมาด้านหน้า แสดงลูกบอลอากาศสีของแผนที่ ให้แซมถือขวดเปล่าสองมือชี้ไปที่ลูกบอล และปล่อยเส้นดูดไหลเข้าขวด แซมทำท่าดึง (ขากางยัน ตัวเอนหลังออกจากลูก | `BeginFacing`, `NotifyPull`, `End`, `Begin` | `config`, `minigame`, `sceneMapId`, `player`, `followCamera`, `viewCamera`, `spot`, `bottlePrefab` … | 607 |
| [SuctionStrings.cs](#suctionstringscs) | ข้อความภาษาอังกฤษทั้งหมดของมินิเกมดูดอากาศ หน้า Weather Collected หน้า Complete และปุ่ม Next ตอนจบด่าน obby โค้ดจึงไม่มีข้อความ UI ฝังอยู่ (story-003) | `FormatTime` | `levelNextLabel`, `gaugePercentFormat`, `keyPromptFormat`, `collectTitle`, `tapButtonLabel`, `weatherCollectedTitle`, `continueLabel`, `stageCompleteTitle` … | 47 |

## รายละเอียดแต่ละ script

### SuctionConfig.cs

- **enum `SuctionInputMode`** — มินิเกมดูดจะแสดงปุ่มแบบไหน
- **class `SuctionMapSettings`** — สีและเกณฑ์ดาวของฉากดูดและหน้า Complete แยกตามแผนที่
- **class `SuctionConfig`** — ค่าที่นักออกแบบปรับได้ของมินิเกมดูด (Quick Time Event) และฉากดูดท้ายด่าน: ปริมาณเกจ การลด ช่วงสุ่มใหม่ ปุ่ม PC ขนาดปุ่มแตะและขอบปลอดภัย ตำแหน่งกล้อง/ขวด/ลูกบอล เส้นดูด และดาวต่อแผนที่ ค่าที่เขียนว่า "spot-local" อยู่ในพิกัดของ SuctionSpot ที่แซมยืน: +X = ขวาของแซม, +Y = ขึ้น, +Z = ทิศที่แซมหัน (story-003 ข้อ 2-7)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `mapId` | `string` | `""` | id ของแผนที่ |
| `orbColor` | `Color` | `new Color(0.35f, 0.80f, 0.75f, 0.55f)` | สีลูกบอลอากาศโปร่งแสง |
| `streakColor` | `Color` | `new Color(0.75f, 1.00f, 0.95f, 0.85f)` | สีเส้นที่ไหลเข้าขวด |
| `keys` | `Key[]` | `{ Key.W, Key.A, Key.S, Key.D }` | ปุ่มที่สุ่มให้กด |
| `inputMode` | `SuctionInputMode` | `SuctionInputMode.Auto` | โหมดการกด |
| `cameraLocalPosition` | `Vector3` | `new Vector3(1.25f, 0.95f, 3.0f)` | ตำแหน่งกล้องหน้าแซม |
| `cameraLookLocal` | `Vector3` | `new Vector3(-0.1f, 1.05f, 0.2f)` | จุดที่กล้องมอง |
| `bottleHoldDrop` | `float` | `0.04f` | ขวดต่ำกว่าหน้าอกเท่าไร |
| `bottleGripHeight` | `float` | `0.1f` | ตำแหน่งที่มือจับบนขวด |
| `bottleLocalEuler` | `Vector3` | `Vector3.zero` | หมุนขวดเพิ่ม |
| `poseLeanBackDegrees` | `float` | `12f` | เอนตัวไปข้างหลัง |
| `poseLeanSideDegrees` | `float` | `10f` | เอนตัวไปด้านข้าง |
| `poseLegSpreadDegrees` | `float` | `14f` | กางขาออก |
| `poseLegStrideDegrees` | `float` | `30f` | ขาหน้าไปหน้า ขาหลังไปหลัง |
| `orbVisibleBeforeSuction` | `bool` | `true` | แสดงลูกบอลอากาศตั้งแต่เริ่มด่าน |
| `orbLocalPosition` | `Vector3` | `new Vector3(0f, 1.5f, 2.6f)` | ตำแหน่งลูกบอลอากาศ |
| `defaultMap` | `SuctionMapSettings` | `new SuctionMapSettings()` | ค่าตั้งสำรองของแผนที่ |
| `maps` | `SuctionMapSettings[]` | `Array.Empty<SuctionMapSettings>()` | ค่าตั้งของแต่ละแผนที่ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `ForMap` | public | ค่าตั้งของ `mapId` หรือ `defaultMap` ถ้าไม่มี |
| `StarsFor` | public | จำนวนดาว (0-3) ของรอบที่ใช้ `totalSeconds` บน `mapId` |
| `CountStars` | public | จำนวนดาว (0-3) ของ `totalSeconds` เทียบกับ `settings` ยิ่งเร็วยิ่งดี |

**เงื่อนไขที่ใช้ในการทำงาน**

- มีรายการและ id
- เจอแผนที่ที่ตรง
- ไม่มีเกณฑ์ ได้ 0 ดาว
- เร็วมาก 3 ดาว
- เร็ว 2 ดาว
- พอใช้ 1 ดาว

### SuctionGauge.cs

- **class `SuctionGauge`** — เกจ "Collecting" ของมินิเกมดูด เป็น C# ล้วนจึงทดสอบได้โดยไม่ต้องมี scene ค่าอยู่ช่วง 0..`Max` เริ่มที่ 0 และลดลงเองได้จนกว่าจะเต็ม เต็มแล้วจะค้างไว้ ทุกครั้งที่แตะช่วงใหม่ (ทีละ `StepSize`) จะยิง `StepReached` หนึ่งครั้ง ลดลงแล้วขึ้นใหม่จะไม่ยิงซ้ำ (story-003 ข้อ 2-6)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `Normalized` | `float` | `> Max > 0f ? Value / Max : 1f` | แปลงเป็น 0-1 สำหรับวาดหลอด |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `StepReached` — ยิงพร้อมเลขช่วง (เริ่มที่ 1) เมื่อถึงช่วงใหม่ (ไม่ยิงตอนเต็ม)
- `Filled` — ยิงครั้งเดียวเมื่อเกจถึง `Max`

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Add` | public | เพิ่ม `amount` (กดถูกหนึ่งครั้ง) ไม่ทำอะไรถ้าค่าไม่เป็นบวกหรือเต็มแล้ว |
| `Tick` | public | ลดค่าตามเวลา `deltaSeconds` ไม่ต่ำกว่า 0 และไม่ทำอะไรเมื่อเต็มแล้ว |

**เงื่อนไขที่ใช้ในการทำงาน**

- เต็มแล้วหรือค่าไม่ถูกต้อง
- ถึงค่าเต็ม
- ไม่มีระบบช่วง
- ยังมีช่วงใหม่ที่ยังไม่แจ้ง
- ไม่ต้องลด

### SuctionMinigame.cs

- **enum `SuctionPhase`** — ช่วงของมินิเกมดูด
- **class `SuctionMinigame`** — Quick Time Event ของการดูด (ส่วน UI และการกด ส่วน 3D อยู่ที่ `SuctionStage`) PC: แสดงปุ่มสุ่มหนึ่งปุ่มจาก `SuctionConfig.keys` กดถูกเท่านั้นที่เพิ่มเกจ จอสัมผัส: ปุ่มแตะอยู่ตำแหน่งสุ่มในขอบปลอดภัย แตะแล้วเพิ่มเกจ (คลิกเมาส์ได้ด้วย) ทุกครั้งที่เกจถึงช่วงใหม่ จะสุ่มปุ่มใหม่ (ไม่ซ้ำติดกัน) หรือย้ายปุ่มแตะ เกจเต็มแล้วขึ้น Weather Collected ต่อด้วยหน้า Complete และ Next กลับร้านผ่าน `GameLoopController` ลำดับสถานะ: Idle -> Collecting (`Begin`) -> Collected (เกจเต็ม) -> Complete (Continue) -> Leaving (Next) (story-003 ข้อ 2-8)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `config` | `SuctionConfig` | - | ค่าตั้งมินิเกม |
| `strings` | `SuctionStrings` | - | ข้อความของมินิเกม |
| `loop` | `GameLoopController` | - | ตัวคุมลูปเกม |
| `hudRoot` | `GameObject` | - | ตัวแม่ของ HUD การดูด |
| `gaugeFill` | `RectTransform` | - | แถบเติมของเกจ |
| `gaugePercentText` | `Text` | - | ตัวเลขเปอร์เซ็นต์ของเกจ |
| `keyPromptRoot` | `GameObject` | - | กลุ่มปุ่มคีย์บอร์ดที่ย้ายไปมา |
| `keyCapText` | `Text` | - | ตัวอักษรบนปุ่มคีย์ |
| `promptText` | `Text` | - | ข้อความ Press W! มุมซ้ายล่าง |
| `titleText` | `Text` | - | หัวข้อด้านบน |
| `tapButton` | `RectTransform` | - | ปุ่มแตะ |
| `tapButtonLabel` | `Text` | - | ข้อความบนปุ่มแตะ |
| `avoidTarget` | `Transform` | - | ตัวแซมที่ปุ่มต้องไม่บัง |
| `avoidCamera` | `Camera` | - | กล้องที่ถ่ายแซมตอนดูด |
| `collectedScreen` | `WeatherCollectedScreen` | - | หน้าดูดอากาศสำเร็จ |
| `completePanel` | `StageCompletePanel` | - | หน้าจบด่าน |
| `Gauge` | `SuctionGauge` | `> gauge` | อ่านเกจ |
| `CurrentKey` | `Key` | `> currentKey` | อ่านปุ่มปัจจุบัน |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตอนเริ่ม |
| `OnDestroy` | private | ตอนถูกทำลาย |
| `Start` | private | ตั้งข้อความและซ่อนหน้าจอตอนเริ่ม |
| `Begin` | public | เริ่มดูด: แสดง HUD และปุ่มแรก ไม่ทำอะไรถ้าไม่ได้อยู่ช่วง Idle |
| `Update` | private | ทำงานทุกเฟรมตอนดูด |
| `OnTapPointerDown` | private | แตะปุ่มแตะ |
| `OnStepReached` | private | ถึงช่วงใหม่แล้วเปลี่ยนปุ่ม |
| `ChangePrompt` | private | PC: ปุ่มใหม่และที่ใหม่ จอสัมผัส: ย้ายปุ่มแตะไปที่ใหม่ |
| `OnFilled` | private | เกจเต็ม |
| `OnContinue` | private | กด Continue |
| `OnNext` | private | กด Next |
| `ApplyMode` | private | ตั้ง UI ตามโหมดการกด |
| `DrawKey` | private | สุ่มปุ่มคีย์บอร์ดใหม่ |
| `UpdatePromptText` | private | อัปเดตข้อความ Press X! |
| `MoveTapButton` | private | ย้ายปุ่มแตะ |
| `MoveKeyPrompt` | private | ย้ายปุ่มคีย์ |
| `MoveWithinMargins` | private | วาง `target` ที่ตำแหน่งสุ่มในขอบปลอดภัย ห่างจากที่เดิมอย่างน้อย minJumpDistance ถ้าทำได้ |
| `AvoidZone` | private | กรอบตัวแซมบนจอในหน่วยของ `area` ขยายด้วย padding คืน false ถ้าไม่มีเป้า/กล้อง หรือแซมอยู่หลังกล้อง |
| `KeepPromptOffSam` | private | กล้องหมุนและแซมโยก ถ้าปุ่มไปบังตัวเขาให้ย้ายออก |
| `RefreshGauge` | private | วาดเกจและตัวเลข |

**เงื่อนไขที่ใช้ในการทำงาน**

- มีปุ่มแตะ
- ไม่มีก็เพิ่ม
- ฟังปุ่ม Continue
- ฟังปุ่ม Next
- มีเกจ
- เลิกฟัง Continue
- เลิกฟัง Next
- ใส่หัวข้อ
- ใส่ข้อความปุ่มแตะ
- ซ่อน HUD จนกว่าจะเริ่ม
- ซ่อนหน้าดูดสำเร็จ
- ซ่อนหน้าจบด่าน
- เริ่มไปแล้ว
- แสดง HUD
- เลือกโหมดการกด
- ไม่ได้ดูดอยู่
- ค้างนานไปก็เปลี่ยนปุ่ม
- โหมดคีย์บอร์ด
- โหมดอัตโนมัติและมีจอสัมผัส
- กดปุ่มที่ถูก
- ยังดูดอยู่ (เกจอาจเพิ่งเต็ม)
- ไม่ได้ดูดหรือไม่ใช่โหมดแตะ
- โหมดแตะ
- ซ่อนปุ่มคีย์
- ซ่อนปุ่มแตะ
- … และอีก 34 เงื่อนไข (ดูในโค้ดด้านล่าง)

### SuctionStage.cs

- **class `SuctionStage`** — ฉากดูดอากาศที่ท้ายด่าน (ส่วน 3D ส่วน UI และการกดอยู่ที่ `SuctionMinigame`) `Begin` จะหยุดแซมที่ SuctionSpot หมุนกล้องมาด้านหน้า แสดงลูกบอลอากาศสีของแผนที่ ให้แซมถือขวดเปล่าสองมือชี้ไปที่ลูกบอล และปล่อยเส้นดูดไหลเข้าขวด แซมทำท่าดึง (ขากางยัน ตัวเอนหลังออกจากลูกบอล สั่นเพราะออกแรง แขนจับขวดด้วย IK สองข้อ) ซ้อนบนท่ายืนใน LateUpdate เกจเพิ่มลูกบอลก็เล็กลง เต็มแล้วลูกบอลหายและเส้นหยุด ค่าทั้งหมดมาจาก `SuctionConfig` ตำแหน่งอยู่ในพิกัดของ spot (+X ขวาของแซม, +Z ทิศที่แซมหัน)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `config` | `SuctionConfig` | - | ค่าตั้งมินิเกม |
| `minigame` | `SuctionMinigame` | - | มินิเกมส่วน UI |
| `sceneMapId` | `string` | `""` | แผนที่ของ scene ใช้ลงสีลูกบอลก่อนเริ่ม |
| `player` | `PlayerController` | - | ตัวแซม |
| `followCamera` | `ThirdPersonCamera` | - | กล้องตามตัว ปิดตอนดูด |
| `viewCamera` | `Transform` | - | กล้องที่ย้ายมาหน้าแซม |
| `spot` | `Transform` | - | จุดที่แซมยืนตอนดูด |
| `bottlePrefab` | `GameObject` | - | prefab ขวด |
| `orb` | `Transform` | - | ลูกบอลอากาศ |
| `orbRenderer` | `Renderer` | - | renderer ของลูกบอล |
| `surroundStreaks` | `ParticleSystem` | - | เส้นจากรอบๆ ไหลเข้าขวด |
| `orbStreaks` | `ParticleSystem` | - | เส้นจากลูกบอลไหลเข้าขวด |
| `hideDuringSuction` | `GameObject[]` | `System.Array.Empty<GameObject>()` | HUD ที่ซ่อนตอนดูด |
| `IsRunning` | `bool` | `> running` | กำลังดูดอยู่ไหม |
| `BottleMouth` | `Vector3` | `> bottlePosition` | อ่านตำแหน่งปากขวด |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `BeginFacing` | public | ใช้ตอนสู้บอส: แซมอยู่ที่เดิม หันหน้าหา `target` แล้วทำท่าดึงพร้อมขวด เส้นไหลจากเป้าเข้าขวด เรียก `End` เมื่อดูดจบ ไม่ทำอะไรถ้ากำลังดูดอยู่  สิ่งที่ถูกดูด (บอสที่เหนื่อย) ตามทุกเฟรม สีของเส้น รัศมีกลุ่มเส้นที่ออกจากเป้า (เมตร) |
| `NotifyPull` | public | นับการกดหนึ่งครั้งสำหรับท่ากระตุก เมื่อไม่มีมินิเกมคุมเกจ (สู้บอส) |
| `End` | public | จบการดูดที่เริ่มด้วย `BeginFacing`: ขวดหาย เส้นหยุด และแอนิเมชันของแซมกลับมา |
| `Awake` | private | ตอนเริ่ม |
| `Start` | private | ให้ลูกบอลลอยรอเป็นเป้าหมายที่มองเห็น |
| `Update` | private | ลอยขึ้นลงตอนรอ |
| `ApplyOrbColour` | private | ลงสีลูกบอล |
| `Begin` | public | เริ่มดูดที่ `mapId` (สีจากค่าตั้ง) เรียกเมื่อด่านจบ (ผู้เล่นคุมไม่ได้แล้ว) ไม่ทำอะไรถ้าเริ่มแล้ว |
| `LateUpdate` | private | ซ้อนท่าดึงบนแอนิเมชันทุกเฟรม |
| `ApplyCamera` | private | วางกล้องตามความคืบหน้า |
| `SpawnBottle` | private | สร้างขวดในมือแซม |
| `TintBottle` | private | ลงสีขวดที่ถือ (ขวดม่วงตอนสู้บอส) และให้เรืองแสงเบาๆ |
| `FindBones` | private | หากระดูก Humanoid ของแซม |
| `KeepFacing` | private | ให้แซมหันตาม spot เสมอ ไม่ว่าอะไรจะหมุนเขา |
| `ApplyBodyPose` | private | ขากางยัน (ขาหน้าไปทางลูกบอล) ตัวเอนหลังและออกด้านข้าง และสั่น |
| `LegShortfall` | private | สะโพกต้องต่ำลงเท่าไรให้ขานี้ถึง `goal` ที่ 96% ของความยาวเต็ม (0 ถ้าถึงแล้ว) ประมาณแนวตั้งอย่างเดียว |
| `ReachableFoot` | private | ตำแหน่งเท้าที่ล็อก เลื่อนแนวนอนเข้าหาสะโพก (ความสูงเดิม) เมื่อขาสั้นเกินไป เท้าจึงยังอยู่บนพื้น |
| `PlaceBottle` | private | ขวดยื่นออกจากอกไปทางลูกบอล เอียงให้ปากชี้ไปหา |
| `UpdateYank` | private | ทุกครั้งที่เกจเพิ่ม (กดถูก) แซมกระตุกไปหลัง แล้วค่อยๆ จาง |
| `ApplyArms` | private | มือทั้งสองจับข้างขวด ศอกกางออกและชี้ลง |
| `SolveLimb` | private | IK สองข้อ: งอแขนขาให้ปลายถึง `goal` (ผสมด้วย `weight`) ข้อกลางงอไปทาง `poleHint` |
| `Rotate` | private | หมุนกระดูกรอบแกนโลก |
| `FollowBottleWithStreaks` | private | ขวดสั่นตามแซม ตัวปล่อยเส้นจึงตามปากขวด |
| `SetupStreaks` | private | ตั้งตัวปล่อยหนึ่งตัวให้ไหลเข้าขวด: อนุภาคเกิดบนผิวทรงกลมรัศมี `radius` รอบ `localCentre` (เทียบกับขวด) ถูกดึงเข้าขวดด้วยความเร็วแนวรัศมีติดลบ และหายไปประมาณตอนถึง |
| `StopStreaks` | private | หยุดเส้นดูด |

**เงื่อนไขที่ใช้ในการทำงาน**

- ดูดอยู่แล้วหรือข้อมูลไม่ครบ
- ไม่มี spot ก็สร้างใหม่
- มีกล้องให้ย้าย
- ไม่ได้ดูดอยู่
- ลบขวด
- ซ่อนลูกบอล
- กลับไปกล้องตามตัวปกติ
- ไม่ต้องแสดงก่อนเริ่ม
- ลอยเฉพาะตอนรอ
- ไม่มี renderer
- เริ่มแล้วหรือไม่มีค่าตั้ง
- ซ่อน
- มีตัวแซม
- ดูดในแผนที่ แซมอาจข้ามเส้นชัยกลางอากาศ
- หยุดร่อน
- มี animator
- หยุดกล้องตามตัว
- ย้ายกล้อง
- ดูดบอส
- ดูดในแผนที่
- ลงสีลูกบอล
- เริ่มมินิเกม UI
- ไม่ได้ดูด
- ตามตำแหน่งบอส
- กล้องยังเคลื่อนไม่เสร็จ
- … และอีก 31 เงื่อนไข (ดูในโค้ดด้านล่าง)

### SuctionStrings.cs

- **class `SuctionStrings`** — ข้อความภาษาอังกฤษทั้งหมดของมินิเกมดูดอากาศ หน้า Weather Collected หน้า Complete และปุ่ม Next ตอนจบด่าน obby โค้ดจึงไม่มีข้อความ UI ฝังอยู่ (story-003)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `levelNextLabel` | `string` | `"Next"` | ป้ายปุ่มไปต่อตอนจบด่าน |
| `gaugePercentFormat` | `string` | `"{0}%"` | รูปแบบตัวเลขเปอร์เซ็นต์บนเกจ |
| `keyPromptFormat` | `string` | `"Press {0}!"` | ข้อความบอกปุ่มที่ต้องกดบน PC |
| `collectTitle` | `string` | `"Collect the Weather!"` | หัวข้อตอนกำลังดูด |
| `tapButtonLabel` | `string` | `"TAP!"` | ป้ายปุ่มแตะบนจอสัมผัส |
| `weatherCollectedTitle` | `string` | `"Weather Collected!"` | หัวข้อเมื่อดูดสำเร็จ |
| `continueLabel` | `string` | `"Continue"` | ป้ายปุ่มไปต่อ |
| `stageCompleteTitle` | `string` | `"Stage Complete!"` | หัวข้อจบด่าน |
| `timeLabel` | `string` | `"Time"` | ป้ายเวลา |
| `timeValueFormat` | `string` | `"{0:00}:{1:00}"` | รูปแบบเวลา นาที:วินาที |
| `keyItemLabel` | `string` | `"Shard"` | ป้ายของสำคัญ (เศษคริสตัล) |
| `keyItemValueFormat` | `string` | `"{0}/1"` | รูปแบบจำนวนเศษที่เก็บได้ |
| `nextLabel` | `string` | `"Next"` | ป้ายปุ่มไปต่อ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `FormatTime` | public | แปลง `totalSeconds` เป็น mm:ss (ปัดลง) |

## โค้ดทั้งหมด

โค้ดเต็มของทุก script ในโฟลเดอร์นี้ ทุกบรรทัดมีคำอธิบายภาษาไทยท้ายบรรทัด (`// ...`)

<details>
<summary><b>SuctionConfig.cs</b> (246 บรรทัด)</summary>

```csharp
using System; // ใช้ Serializable และ Array.Empty
using UnityEngine; // ใช้ ScriptableObject, Color, Vector3
using UnityEngine.InputSystem; // ใช้ Key ของคีย์บอร์ด

namespace WeatherForSale.Suction // กลุ่มโค้ดของมินิเกมดูดอากาศ
{
    /// <summary>มินิเกมดูดจะแสดงปุ่มแบบไหน</summary>
    public enum SuctionInputMode // โหมดการกดของมินิเกม
    {
        /// <summary>ปุ่มแตะถ้ามีจอสัมผัส ไม่อย่างนั้นใช้ปุ่มคีย์บอร์ด แตะจอระหว่างแสดงปุ่มคีย์บอร์ดจะสลับเป็นปุ่มแตะ</summary>
        Auto, // เลือกเองอัตโนมัติ
        /// <summary>ปุ่มคีย์บอร์ดแบบสุ่มเสมอ (PC)</summary>
        Keyboard, // คีย์บอร์ดเสมอ
        /// <summary>ปุ่มแตะเสมอ (มือถือ และคลิกด้วยเมาส์ได้ตอนทดสอบบน PC)</summary>
        Touch, // ปุ่มแตะเสมอ
    }

    /// <summary>สีและเกณฑ์ดาวของฉากดูดและหน้า Complete แยกตามแผนที่</summary>
    [Serializable] // ให้ Unity บันทึกค่าได้
    public sealed class SuctionMapSettings // ค่าตั้งต่อแผนที่
    {
        [Tooltip("MapCatalog id, e.g. \"rainforest\".")] // คำอธิบายใน Inspector
        public string mapId = ""; // id ของแผนที่

        [Tooltip("Colour of the translucent weather orb (alpha = see-through amount).")] // คำอธิบายใน Inspector
        public Color orbColor = new Color(0.35f, 0.80f, 0.75f, 0.55f); // สีลูกบอลอากาศโปร่งแสง

        [Tooltip("Colour of the suction streaks flowing into the bottle.")] // คำอธิบายใน Inspector
        public Color streakColor = new Color(0.75f, 1.00f, 0.95f, 0.85f); // สีเส้นที่ไหลเข้าขวด

        [Tooltip("Total run time (the whole merged obby course + suction), seconds, at or under which the player earns 3 stars.")] // คำอธิบายใน Inspector
        [Min(0f)] public float threeStarSeconds = 120f; // เวลาไม่เกินนี้ได้ 3 ดาว

        [Tooltip("At or under this many seconds: 2 stars.")] // คำอธิบายใน Inspector
        [Min(0f)] public float twoStarSeconds = 180f; // เวลาไม่เกินนี้ได้ 2 ดาว

        [Tooltip("At or under this many seconds: 1 star. Slower runs earn 0 stars.")] // คำอธิบายใน Inspector
        [Min(0f)] public float oneStarSeconds = 270f; // เวลาไม่เกินนี้ได้ 1 ดาว
    }

    /// <summary>
    /// ค่าที่นักออกแบบปรับได้ของมินิเกมดูด (Quick Time Event) และฉากดูดท้ายด่าน: ปริมาณเกจ การลด ช่วงสุ่มใหม่ ปุ่ม PC
    /// ขนาดปุ่มแตะและขอบปลอดภัย ตำแหน่งกล้อง/ขวด/ลูกบอล เส้นดูด และดาวต่อแผนที่
    /// ค่าที่เขียนว่า "spot-local" อยู่ในพิกัดของ SuctionSpot ที่แซมยืน: +X = ขวาของแซม, +Y = ขึ้น, +Z = ทิศที่แซมหัน (story-003 ข้อ 2-7)
    /// </summary>
    [CreateAssetMenu(fileName = "SuctionConfig", menuName = "Weather For Sale/Suction/Suction Config")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class SuctionConfig : ScriptableObject // ไฟล์ตั้งค่ามินิเกมดูด
    {
        [Header("Gauge")] // หัวข้อใน Inspector
        [Tooltip("Gauge top. Reaching it collects the weather.")] // คำอธิบายใน Inspector
        [Min(1f)] public float gaugeMax = 100f; // ค่าเต็มของเกจ

        [Tooltip("Gauge added by one correct key press or tap.")] // คำอธิบายใน Inspector
        [Min(0.01f)] public float amountPerPress = 3.5f; // เกจที่เพิ่มต่อการกดถูกหนึ่งครั้ง

        [Tooltip("Gauge lost per second while not full. 0 = no decay.")] // คำอธิบายใน Inspector
        [Min(0f)] public float decayPerSecond = 7f; // เกจที่ลดต่อวินาที

        [Tooltip("A new key is drawn and the prompt moves each time the gauge reaches another multiple of this (10 = every 10%).")] // คำอธิบายใน Inspector
        [Min(0f)] public float stepSize = 10f; // ทุกกี่หน่วยจะสุ่มปุ่มใหม่

        [Tooltip("The key and its position (or the tap button's position) also change after this many seconds without a change. 0 = only on gauge steps.")] // คำอธิบายใน Inspector
        [Min(0f)] public float changeEverySeconds = 1.5f; // เปลี่ยนปุ่มเองเมื่อค้างนานเกินนี้

        [Header("PC keys")] // หัวข้อใน Inspector
        [Tooltip("Keys the prompt is drawn from (physical key positions). Only the shown key adds gauge; the same key is never drawn twice in a row. W/A/S/D are also the movement keys, but movement is frozen during suction, so they do not clash.")] // คำอธิบายใน Inspector
        public Key[] keys = { Key.W, Key.A, Key.S, Key.D }; // ปุ่มที่สุ่มให้กด

        [Header("Touch")] // หัวข้อใน Inspector
        public SuctionInputMode inputMode = SuctionInputMode.Auto; // โหมดการกด

        [Tooltip("Tap button size in canvas units (reference 1920x1080).")] // คำอธิบายใน Inspector
        [Min(80f)] public float tapButtonSize = 240f; // ขนาดปุ่มแตะ

        [Tooltip("Gap kept between the moving prompt (tap button or key) and the left/right screen edges, canvas units.")] // คำอธิบายใน Inspector
        [Min(0f)] public float safeMarginSides = 100f; // ระยะห่างจากขอบซ้ายขวา

        [Tooltip("Gap kept below the top edge (keeps the button clear of the title and gauge at the top), canvas units.")] // คำอธิบายใน Inspector
        [Min(0f)] public float safeMarginTop = 280f; // ระยะห่างจากขอบบน

        [Tooltip("Gap kept above the bottom edge, canvas units.")] // คำอธิบายใน Inspector
        [Min(0f)] public float safeMarginBottom = 140f; // ระยะห่างจากขอบล่าง

        [Tooltip("A new tap position is at least this far from the old one when possible, canvas units.")] // คำอธิบายใน Inspector
        [Min(0f)] public float minJumpDistance = 300f; // ระยะย้ายปุ่มอย่างน้อย

        [Tooltip("Gap kept between the moving prompt and Sam on screen, canvas units.")] // คำอธิบายใน Inspector
        [Min(0f)] public float promptAvoidPadding = 30f; // ระยะห่างปุ่มจากตัวแซม

        [Tooltip("Sam's height used for his on-screen box (with the bottle held up), metres.")] // คำอธิบายใน Inspector
        [Min(0.1f)] public float avoidTargetHeight = 1.6f; // ความสูงของกรอบตัวแซม

        [Tooltip("Width of Sam's on-screen box as a fraction of its height (wide stance and the bottle out in front).")] // คำอธิบายใน Inspector
        [Min(0.1f)] public float avoidWidthFraction = 0.7f; // ความกว้างกรอบเทียบกับความสูง

        [Header("Screens")] // หัวข้อใน Inspector
        [Tooltip("Seconds before the Continue / Next buttons accept input, so rapid tapping does not skip the screens.")] // คำอธิบายใน Inspector
        [Min(0f)] public float panelInputDelaySeconds = 0.8f; // หน่วงก่อนกดปุ่มไปต่อได้

        [Header("Stage camera (spot-local)")] // หัวข้อใน Inspector
        [Tooltip("Camera position: in front of Sam, a little low and to his right.")] // คำอธิบายใน Inspector
        public Vector3 cameraLocalPosition = new Vector3(1.25f, 0.95f, 3.0f); // ตำแหน่งกล้องหน้าแซม

        [Tooltip("Point the camera looks at. Shifted to the camera's right of Sam so Sam sits left of centre and the orb fits on the right.")] // คำอธิบายใน Inspector
        public Vector3 cameraLookLocal = new Vector3(-0.1f, 1.05f, 0.2f); // จุดที่กล้องมอง

        [Tooltip("Seconds the camera takes to swing from the follow view to the front view.")] // คำอธิบายใน Inspector
        [Min(0f)] public float cameraMoveSeconds = 0.8f; // เวลาที่กล้องหมุนมาด้านหน้า

        [Header("Bottle (held in both hands, pointed at the orb)")] // หัวข้อใน Inspector
        [Tooltip("How far out from Sam's chest, toward the orb, the bottle is held, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float bottleHoldDistance = 0.42f; // ระยะขวดจากหน้าอก

        [Tooltip("How far below the chest bone the bottle is held, metres.")] // คำอธิบายใน Inspector
        public float bottleHoldDrop = 0.04f; // ขวดต่ำกว่าหน้าอกเท่าไร

        [Tooltip("0 = bottle upright, 1 = its mouth points straight at the orb.")] // คำอธิบายใน Inspector
        [Range(0f, 1f)] public float bottleTiltToOrb = 0.6f; // ความเอียงปากขวดเข้าหาลูกบอล

        [Tooltip("Where along the bottle (from its pivot, along its axis) the hands grip, metres.")] // คำอธิบายใน Inspector
        public float bottleGripHeight = 0.1f; // ตำแหน่งที่มือจับบนขวด

        [Tooltip("Half the gap between the two hands on the bottle, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float bottleGripHalfWidth = 0.09f; // ครึ่งระยะห่างระหว่างสองมือ

        [Tooltip("Extra bottle rotation after the tilt, degrees.")] // คำอธิบายใน Inspector
        public Vector3 bottleLocalEuler = Vector3.zero; // หมุนขวดเพิ่ม

        [Tooltip("Bottle scale (the prefab is real size, about 0.2 m).")] // คำอธิบายใน Inspector
        [Min(0.01f)] public float bottleScale = 1.7f; // ขนาดขวด

        [Header("Sam's pulling pose (added on top of his idle animation)")] // หัวข้อใน Inspector
        [Tooltip("Upper body leans back, away from the orb, degrees.")] // คำอธิบายใน Inspector
        public float poseLeanBackDegrees = 12f; // เอนตัวไปข้างหลัง

        [Tooltip("Upper body leans sideways away from the orb, degrees.")] // คำอธิบายใน Inspector
        public float poseLeanSideDegrees = 10f; // เอนตัวไปด้านข้าง

        [Tooltip("Each leg swings outward this much (wide stance), degrees.")] // คำอธิบายใน Inspector
        public float poseLegSpreadDegrees = 14f; // กางขาออก

        [Tooltip("Front leg forward, back leg back (braced stance), degrees.")] // คำอธิบายใน Inspector
        public float poseLegStrideDegrees = 30f; // ขาหน้าไปหน้า ขาหลังไปหลัง

        [Tooltip("Strain shake of the upper body, degrees.")] // คำอธิบายใน Inspector
        [Min(0f)] public float poseShakeDegrees = 1.6f; // ตัวสั่นเพราะออกแรง

        [Tooltip("Strain shake speed, cycles per second.")] // คำอธิบายใน Inspector
        [Min(0f)] public float poseShakeHz = 9f; // ความเร็วการสั่น

        [Tooltip("Tug-of-war heave: extra lean back and forth, degrees either way.")] // คำอธิบายใน Inspector
        [Min(0f)] public float poseHeaveDegrees = 16f; // โยกตัวแบบชักเย่อ

        [Tooltip("Heaves per second.")] // คำอธิบายใน Inspector
        [Min(0f)] public float poseHeaveHz = 1.1f; // ความถี่การโยก

        [Tooltip("Extra lean back on each counted press or tap (a yank), degrees; it fades out.")] // คำอธิบายใน Inspector
        [Min(0f)] public float poseYankDegrees = 10f; // กระตุกตัวไปหลังทุกครั้งที่กดถูก

        [Tooltip("How fast a yank fades, per second (higher = snappier).")] // คำอธิบายใน Inspector
        [Min(0.1f)] public float poseYankFade = 7f; // ความเร็วที่การกระตุกจางหาย

        [Tooltip("The bottle is pulled toward Sam by this much at full lean, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float poseBottlePull = 0.08f; // ขวดถูกดึงเข้าหาตัว

        [Tooltip("Share of the lean done by rocking the whole body about the ankles (feet stay planted); the rest bends the spine. 0..1.")] // คำอธิบายใน Inspector
        [Range(0f, 1f)] public float poseBodyShare = 0.65f; // สัดส่วนการเอนทั้งตัวเทียบกับการงอหลัง

        [Tooltip("Most the hips may drop so the legs reach the planted feet, metres. Past this the feet slide in toward the body instead, so Sam stands with knees a little bent rather than sinking into the ground.")] // คำอธิบายใน Inspector
        [Min(0f)] public float poseMaxHipSink = 0.06f; // สะโพกลดลงได้มากสุด

        [Tooltip("Seconds to blend from the idle pose into the pull.")] // คำอธิบายใน Inspector
        [Min(0.01f)] public float poseBlendSeconds = 0.35f; // เวลาผสมท่ายืนเข้าท่าดึง

        [Header("Weather before the suction")] // หัวข้อใน Inspector
        [Tooltip("Show the weather floating at its place from the start of the level, so the player sees the goal.")] // คำอธิบายใน Inspector
        public bool orbVisibleBeforeSuction = true; // แสดงลูกบอลอากาศตั้งแต่เริ่มด่าน

        [Tooltip("Up-and-down float of the waiting weather, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float orbIdleBob = 0.18f; // ระยะลอยขึ้นลงของลูกบอล

        [Tooltip("Floats per second.")] // คำอธิบายใน Inspector
        [Min(0f)] public float orbIdleBobHz = 0.45f; // ความถี่การลอย

        [Header("Weather orb (spot-local)")] // หัวข้อใน Inspector
        [Tooltip("Orb centre: in front of Sam and to the camera's right.")] // คำอธิบายใน Inspector
        public Vector3 orbLocalPosition = new Vector3(0f, 1.5f, 2.6f); // ตำแหน่งลูกบอลอากาศ

        [Tooltip("Orb diameter at an empty gauge, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float orbStartDiameter = 1.3f; // ขนาดลูกบอลตอนเกจว่าง

        [Tooltip("Orb diameter at a full gauge, metres (it is hidden once full).")] // คำอธิบายใน Inspector
        [Min(0f)] public float orbEndDiameter = 0.1f; // ขนาดลูกบอลตอนเกจเต็ม

        [Header("Suction streaks")] // หัวข้อใน Inspector
        [Tooltip("Radius around the bottle that the surrounding streaks start from, metres.")] // คำอธิบายใน Inspector
        [Min(0.1f)] public float streakSurroundRadius = 2.4f; // รัศมีที่เส้นรอบๆ เริ่มต้น

        [Tooltip("Surrounding streaks per second.")] // คำอธิบายใน Inspector
        [Min(0f)] public float streakSurroundRate = 22f; // จำนวนเส้นรอบๆ ต่อวินาที

        [Tooltip("Streaks per second leaving the orb toward the bottle.")] // คำอธิบายใน Inspector
        [Min(0f)] public float streakOrbRate = 28f; // จำนวนเส้นจากลูกบอลต่อวินาที

        [Tooltip("Speed streaks fly toward the bottle, metres per second.")] // คำอธิบายใน Inspector
        [Min(0.1f)] public float streakSpeed = 4.5f; // ความเร็วเส้นที่พุ่งเข้าขวด

        [Tooltip("Streak width, metres.")] // คำอธิบายใน Inspector
        [Min(0.001f)] public float streakWidth = 0.03f; // ความกว้างเส้น

        [Tooltip("Most streaks alive at once per emitter (keep low for WebGL on mobile).")] // คำอธิบายใน Inspector
        [Min(1)] public int streakMaxParticles = 60; // จำนวนเส้นสูงสุดพร้อมกัน

        [Header("Maps")] // หัวข้อใน Inspector
        [Tooltip("Used for a map missing from the list below.")] // คำอธิบายใน Inspector
        public SuctionMapSettings defaultMap = new SuctionMapSettings(); // ค่าตั้งสำรองของแผนที่

        public SuctionMapSettings[] maps = Array.Empty<SuctionMapSettings>(); // ค่าตั้งของแต่ละแผนที่

        /// <summary>ค่าตั้งของ <paramref name="mapId"/> หรือ <see cref="defaultMap"/> ถ้าไม่มี</summary>
        public SuctionMapSettings ForMap(string mapId) // หาค่าตั้งของแผนที่
        {
            if (maps != null && !string.IsNullOrEmpty(mapId)) // มีรายการและ id
            {
                foreach (SuctionMapSettings settings in maps) // ไล่ทุกแผนที่
                {
                    if (settings != null && settings.mapId == mapId) return settings; // เจอแผนที่ที่ตรง
                }
            }
            return defaultMap ?? new SuctionMapSettings(); // ไม่เจอใช้ค่าสำรอง
        }

        /// <summary>จำนวนดาว (0-3) ของรอบที่ใช้ <paramref name="totalSeconds"/> บน <paramref name="mapId"/></summary>
        public int StarsFor(string mapId, float totalSeconds) => CountStars(ForMap(mapId), totalSeconds); // คิดดาวจากเวลาและแผนที่

        /// <summary>จำนวนดาว (0-3) ของ <paramref name="totalSeconds"/> เทียบกับ <paramref name="settings"/> ยิ่งเร็วยิ่งดี</summary>
        public static int CountStars(SuctionMapSettings settings, float totalSeconds) // นับดาวตามเกณฑ์เวลา
        {
            if (settings == null) return 0; // ไม่มีเกณฑ์ ได้ 0 ดาว
            if (totalSeconds <= settings.threeStarSeconds) return 3; // เร็วมาก 3 ดาว
            if (totalSeconds <= settings.twoStarSeconds) return 2; // เร็ว 2 ดาว
            if (totalSeconds <= settings.oneStarSeconds) return 1; // พอใช้ 1 ดาว
            return 0; // ช้าเกินไป 0 ดาว
        }
    }
}
```

</details>

<details>
<summary><b>SuctionGauge.cs</b> (79 บรรทัด)</summary>

```csharp
using System; // ใช้ Action และ Math

namespace WeatherForSale.Suction // กลุ่มโค้ดของมินิเกมดูดอากาศ
{
    /// <summary>
    /// เกจ "Collecting" ของมินิเกมดูด เป็น C# ล้วนจึงทดสอบได้โดยไม่ต้องมี scene ค่าอยู่ช่วง 0..<see cref="Max"/>
    /// เริ่มที่ 0 และลดลงเองได้จนกว่าจะเต็ม เต็มแล้วจะค้างไว้ ทุกครั้งที่แตะช่วงใหม่ (ทีละ <see cref="StepSize"/>)
    /// จะยิง <see cref="StepReached"/> หนึ่งครั้ง ลดลงแล้วขึ้นใหม่จะไม่ยิงซ้ำ (story-003 ข้อ 2-6)
    /// </summary>
    public sealed class SuctionGauge // เกจการดูดอากาศ
    {
        /// <summary>ยิงพร้อมเลขช่วง (เริ่มที่ 1) เมื่อถึงช่วงใหม่ (ไม่ยิงตอนเต็ม)</summary>
        public event Action<int> StepReached; // เหตุการณ์ถึงช่วงใหม่

        /// <summary>ยิงครั้งเดียวเมื่อเกจถึง <see cref="Max"/></summary>
        public event Action Filled; // เหตุการณ์เกจเต็ม

        /// <summary>ค่าสูงสุดของเกจ (ปกติ 100)</summary>
        public float Max { get; } // ค่าเต็มของเกจ

        /// <summary>ระยะต่อหนึ่งช่วงที่สุ่มปุ่มใหม่ 0 หรือน้อยกว่าคือไม่มีช่วง</summary>
        public float StepSize { get; } // ขนาดของแต่ละช่วง

        /// <summary>ค่าที่ลดลงต่อวินาทีตอนยังไม่เต็ม 0 คือไม่ลด</summary>
        public float DecayPerSecond { get; } // ความเร็วที่เกจลดลง

        /// <summary>ค่าปัจจุบัน อยู่ในช่วง 0..<see cref="Max"/> เสมอ</summary>
        public float Value { get; private set; } // ค่าเกจตอนนี้

        /// <summary>ค่าเป็นสัดส่วน 0..1</summary>
        public float Normalized => Max > 0f ? Value / Max : 1f; // แปลงเป็น 0-1 สำหรับวาดหลอด

        /// <summary>true เมื่อเกจเต็มแล้ว หลังจากนั้นค่าไม่เปลี่ยนอีก</summary>
        public bool IsFull { get; private set; } // เกจเต็มหรือยัง

        /// <summary>ช่วงสูงสุดที่เคยถึง (0 = ยังไม่ถึง)</summary>
        public int HighestStep { get; private set; } // ช่วงสูงสุดที่ผ่านมา

        /// <summary>สร้างเกจเปล่า</summary>
        /// <param name="max">ค่าเต็ม ถ้าน้อยกว่า 1 จะเป็น 1</param>
        /// <param name="stepSize">ขนาดช่วงที่สุ่มปุ่มใหม่ (เช่น 25 คือทุก 25%) 0 = ไม่มีช่วง</param>
        /// <param name="decayPerSecond">ค่าที่ลดต่อวินาที 0 = ไม่ลด</param>
        public SuctionGauge(float max = 100f, float stepSize = 25f, float decayPerSecond = 0f) // สร้างเกจ
        {
            Max = Math.Max(1f, max); // ค่าเต็มอย่างน้อย 1
            StepSize = Math.Max(0f, stepSize); // ขนาดช่วงไม่ติดลบ
            DecayPerSecond = Math.Max(0f, decayPerSecond); // ความเร็วลดไม่ติดลบ
        }

        /// <summary>เพิ่ม <paramref name="amount"/> (กดถูกหนึ่งครั้ง) ไม่ทำอะไรถ้าค่าไม่เป็นบวกหรือเต็มแล้ว</summary>
        public void Add(float amount) // เพิ่มค่าเกจ
        {
            if (IsFull || amount <= 0f) return; // เต็มแล้วหรือค่าไม่ถูกต้อง
            Value = Math.Min(Max, Value + amount); // บวกค่าแต่ไม่เกินค่าเต็ม

            if (Value >= Max) // ถึงค่าเต็ม
            {
                IsFull = true; // จำว่าเต็มแล้ว
                Filled?.Invoke(); // แจ้งว่าเกจเต็ม
                return; // จบ ไม่ต้องเช็คช่วง
            }

            if (StepSize <= 0f) return; // ไม่มีระบบช่วง
            int step = (int)Math.Floor(Value / StepSize); // ช่วงที่ค่าปัจจุบันอยู่
            while (HighestStep < step) // ยังมีช่วงใหม่ที่ยังไม่แจ้ง
            {
                HighestStep++; // ขยับช่วงสูงสุด
                StepReached?.Invoke(HighestStep); // แจ้งว่าถึงช่วงใหม่
            }
        }

        /// <summary>ลดค่าตามเวลา <paramref name="deltaSeconds"/> ไม่ต่ำกว่า 0 และไม่ทำอะไรเมื่อเต็มแล้ว</summary>
        public void Tick(float deltaSeconds) // ลดเกจตามเวลา
        {
            if (IsFull || DecayPerSecond <= 0f || deltaSeconds <= 0f) return; // ไม่ต้องลด
            Value = Math.Max(0f, Value - DecayPerSecond * deltaSeconds); // ลดค่าแต่ไม่ติดลบ
        }
    }
}
```

</details>

<details>
<summary><b>SuctionMinigame.cs</b> (382 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ MonoBehaviour, RectTransform, Random
using UnityEngine.EventSystems; // ใช้ EventTrigger สำหรับปุ่มแตะ
using UnityEngine.InputSystem; // ใช้คีย์บอร์ดและจอสัมผัส
using UnityEngine.UI; // ใช้ Text
using WeatherForSale.Core; // ใช้ GameLoopController
using WeatherForSale.Shop; // ใช้ MapEntry และ ShopSession
using WeatherForSale.UI; // ใช้หน้าจอ Weather Collected และ Complete

namespace WeatherForSale.Suction // กลุ่มโค้ดของมินิเกมดูดอากาศ
{
    /// <summary>ช่วงของมินิเกมดูด</summary>
    public enum SuctionPhase // สถานะของมินิเกม
    {
        /// <summary>ยังไม่เริ่ม (ยังเล่นด่าน obby อยู่)</summary>
        Idle, // ยังไม่เริ่ม
        /// <summary>กำลังเติมเกจ</summary>
        Collecting, // กำลังดูด
        /// <summary>เกจเต็ม หน้า Weather Collected ขึ้นอยู่</summary>
        Collected, // ดูดเสร็จ
        /// <summary>หน้า Complete (ดาว เวลา เศษคริสตัล) ขึ้นอยู่</summary>
        Complete, // แสดงผลจบด่าน
        /// <summary>กด Next แล้ว กำลังโหลดร้าน</summary>
        Leaving, // กำลังกลับร้าน
    }

    /// <summary>
    /// Quick Time Event ของการดูด (ส่วน UI และการกด ส่วน 3D อยู่ที่ <see cref="SuctionStage"/>)
    /// PC: แสดงปุ่มสุ่มหนึ่งปุ่มจาก <see cref="SuctionConfig.keys"/> กดถูกเท่านั้นที่เพิ่มเกจ
    /// จอสัมผัส: ปุ่มแตะอยู่ตำแหน่งสุ่มในขอบปลอดภัย แตะแล้วเพิ่มเกจ (คลิกเมาส์ได้ด้วย) ทุกครั้งที่เกจถึงช่วงใหม่
    /// จะสุ่มปุ่มใหม่ (ไม่ซ้ำติดกัน) หรือย้ายปุ่มแตะ เกจเต็มแล้วขึ้น Weather Collected ต่อด้วยหน้า Complete
    /// และ Next กลับร้านผ่าน <see cref="GameLoopController"/> ลำดับสถานะ: Idle -> Collecting (<see cref="Begin"/>)
    /// -> Collected (เกจเต็ม) -> Complete (Continue) -> Leaving (Next) (story-003 ข้อ 2-8)
    /// </summary>
    public sealed class SuctionMinigame : MonoBehaviour // ตัวคุมมินิเกมดูดส่วน UI
    {
        [SerializeField] private SuctionConfig config; // ค่าตั้งมินิเกม
        [SerializeField] private SuctionStrings strings; // ข้อความของมินิเกม
        [SerializeField] private GameLoopController loop; // ตัวคุมลูปเกม

        [SerializeField, Tooltip("Root of the suction HUD (prompt, gauge, tap area); hidden until Begin.")] // คำอธิบายใน Inspector
        private GameObject hudRoot; // ตัวแม่ของ HUD การดูด

        [Header("Gauge")] // หัวข้อใน Inspector
        [SerializeField, Tooltip("Fill bar; its right anchor follows the gauge (0..1).")] private RectTransform gaugeFill; // แถบเติมของเกจ
        [SerializeField] private Text gaugePercentText; // ตัวเลขเปอร์เซ็นต์ของเกจ

        [Header("Prompt")] // หัวข้อใน Inspector
        [SerializeField, Tooltip("PC only: the key cap and \"Press W!\" together; moved around the screen like the tap button.")] private GameObject keyPromptRoot; // กลุ่มปุ่มคีย์บอร์ดที่ย้ายไปมา
        [SerializeField] private Text keyCapText; // ตัวอักษรบนปุ่มคีย์
        [SerializeField, Tooltip("Big prompt \"Press W!\" at the lower left; PC only.")] private Text promptText; // ข้อความ Press W! มุมซ้ายล่าง
        [SerializeField, Tooltip("\"Collect the Weather!\" at the top centre while collecting.")] private Text titleText; // หัวข้อด้านบน

        [Header("Touch tap button")] // หัวข้อใน Inspector
        [SerializeField] private RectTransform tapButton; // ปุ่มแตะ
        [SerializeField] private Text tapButtonLabel; // ข้อความบนปุ่มแตะ

        [Header("Keep the prompt off Sam")] // หัวข้อใน Inspector
        [SerializeField, Tooltip("Sam (his root, at his feet): the key prompt and tap button never cover him on screen.")] // คำอธิบายใน Inspector
        private Transform avoidTarget; // ตัวแซมที่ปุ่มต้องไม่บัง
        [SerializeField, Tooltip("The camera that shows Sam during the suction.")] // คำอธิบายใน Inspector
        private Camera avoidCamera; // กล้องที่ถ่ายแซมตอนดูด

        [Header("Follow-up screens")] // หัวข้อใน Inspector
        [SerializeField] private WeatherCollectedScreen collectedScreen; // หน้าดูดอากาศสำเร็จ
        [SerializeField] private StageCompletePanel completePanel; // หน้าจบด่าน

        private SuctionGauge gauge; // เกจการดูด
        private Key currentKey = Key.None; // ปุ่มที่ต้องกดตอนนี้
        private bool touchMode; // ใช้ปุ่มแตะอยู่ไหม
        private float collectSeconds; // เวลาที่ใช้ดูด
        private float sinceChange; // เวลาตั้งแต่เปลี่ยนปุ่มครั้งล่าสุด
        private int shownPercent = -1; // เปอร์เซ็นต์ที่แสดงอยู่
        private MapEntry map; // แผนที่ของรอบนี้

        /// <summary>ช่วงปัจจุบัน</summary>
        public SuctionPhase Phase { get; private set; } = SuctionPhase.Idle; // สถานะตอนนี้

        /// <summary>เกจ (อ่านได้ มีแค่คลาสนี้ที่เพิ่มค่า)</summary>
        public SuctionGauge Gauge => gauge; // อ่านเกจ

        /// <summary>ปุ่มที่แสดงบน PC (Key.None ตอนใช้ปุ่มแตะหรือก่อน Begin)</summary>
        public Key CurrentKey => currentKey; // อ่านปุ่มปัจจุบัน

        private void Awake() // ตอนเริ่ม
        {
            gauge = new SuctionGauge(config.gaugeMax, config.stepSize, config.decayPerSecond); // สร้างเกจตามค่าตั้ง
            gauge.StepReached += OnStepReached; // ฟังการถึงช่วงใหม่
            gauge.Filled += OnFilled; // ฟังเกจเต็ม

            if (tapButton != null) // มีปุ่มแตะ
            {
                EventTrigger trigger = tapButton.GetComponent<EventTrigger>(); // ใช้ตอนกดลง (ไม่ใช่คลิก) แตะเร็วๆ จึงนับครบ
                if (trigger == null) trigger = tapButton.gameObject.AddComponent<EventTrigger>(); // ไม่มีก็เพิ่ม
                var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown }; // เหตุการณ์กดลง
                entry.callback.AddListener(OnTapPointerDown); // กดลงแล้วเพิ่มเกจ
                trigger.triggers.Add(entry); // ใส่เข้า trigger
            }
            if (collectedScreen != null) collectedScreen.ContinueRequested += OnContinue; // ฟังปุ่ม Continue
            if (completePanel != null) completePanel.NextRequested += OnNext; // ฟังปุ่ม Next
        }

        private void OnDestroy() // ตอนถูกทำลาย
        {
            if (gauge != null) // มีเกจ
            {
                gauge.StepReached -= OnStepReached; // เลิกฟังช่วงใหม่
                gauge.Filled -= OnFilled; // เลิกฟังเกจเต็ม
            }
            if (collectedScreen != null) collectedScreen.ContinueRequested -= OnContinue; // เลิกฟัง Continue
            if (completePanel != null) completePanel.NextRequested -= OnNext; // เลิกฟัง Next
        }

        private void Start() // ตั้งข้อความและซ่อนหน้าจอตอนเริ่ม
        {
            if (titleText != null) titleText.text = strings.collectTitle; // ใส่หัวข้อ
            if (tapButtonLabel != null) tapButtonLabel.text = strings.tapButtonLabel; // ใส่ข้อความปุ่มแตะ
            if (Phase == SuctionPhase.Idle && hudRoot != null) hudRoot.SetActive(false); // ซ่อน HUD จนกว่าจะเริ่ม
            if (collectedScreen != null && !collectedScreen.IsShowing) collectedScreen.Hide(); // ซ่อนหน้าดูดสำเร็จ
            if (completePanel != null && !completePanel.IsShowing) completePanel.Hide(); // ซ่อนหน้าจบด่าน
        }

        /// <summary>เริ่มดูด: แสดง HUD และปุ่มแรก ไม่ทำอะไรถ้าไม่ได้อยู่ช่วง Idle</summary>
        public void Begin() // เริ่มมินิเกม
        {
            if (Phase != SuctionPhase.Idle) return; // เริ่มไปแล้ว
            Phase = SuctionPhase.Collecting; // เข้าสู่ช่วงดูด
            map = loop != null ? loop.CurrentMap : null; // จำแผนที่ของรอบนี้
            collectSeconds = 0f; // เริ่มนับเวลาดูด

            if (hudRoot != null) hudRoot.SetActive(true); // แสดง HUD
            switch (config.inputMode) // เลือกโหมดการกด
            {
                case SuctionInputMode.Touch: touchMode = true; break; // ปุ่มแตะเสมอ
                case SuctionInputMode.Keyboard: touchMode = false; break; // คีย์บอร์ดเสมอ
                default: touchMode = WeatherForSale.UI.DeviceKind.IsTouchDevice; break; // มือถือ/iPad ใช้ปุ่มแตะ PC ใช้คีย์บอร์ด
            }
            ApplyMode(); // ตั้ง UI ตามโหมด
            RefreshGauge(true); // วาดเกจครั้งแรก
        }

        private void Update() // ทำงานทุกเฟรมตอนดูด
        {
            if (Phase != SuctionPhase.Collecting) return; // ไม่ได้ดูดอยู่

            collectSeconds += Time.deltaTime; // นับเวลาดูด
            sinceChange += Time.deltaTime; // นับเวลาตั้งแต่เปลี่ยนปุ่ม
            if (config.changeEverySeconds > 0f && sinceChange >= config.changeEverySeconds) ChangePrompt(); // ค้างนานไปก็เปลี่ยนปุ่ม

            if (!touchMode) // โหมดคีย์บอร์ด
            {
                if (config.inputMode == SuctionInputMode.Auto && Touchscreen.current != null // โหมดอัตโนมัติและมีจอสัมผัส
                    && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) // และเพิ่งแตะจอ
                {
                    touchMode = true; // สลับเป็นปุ่มแตะ
                    ApplyMode(); // ตั้ง UI ใหม่
                }
                else // ยังใช้คีย์บอร์ด
                {
                    Keyboard keyboard = Keyboard.current; // คีย์บอร์ดที่ต่ออยู่
                    if (keyboard != null && currentKey != Key.None && keyboard[currentKey].wasPressedThisFrame) // กดปุ่มที่ถูก
                    {
                        gauge.Add(config.amountPerPress); // เพิ่มเกจ
                        WeatherForSale.Audio.GameAudio.PlaySuckPress(); // เสียงวิ้งทุกครั้งที่กดถูก
                    }
                }
            }

            if (Phase == SuctionPhase.Collecting) // ยังดูดอยู่ (เกจอาจเพิ่งเต็ม)
            {
                gauge.Tick(Time.deltaTime); // ลดเกจตามเวลา
                KeepPromptOffSam(); // ย้ายปุ่มถ้าไปบังแซม
            }
            RefreshGauge(false); // วาดเกจ
        }

        private void OnTapPointerDown(BaseEventData _) // แตะปุ่มแตะ
        {
            if (Phase != SuctionPhase.Collecting || !touchMode) return; // ไม่ได้ดูดหรือไม่ใช่โหมดแตะ
            gauge.Add(config.amountPerPress); // เพิ่มเกจ
            WeatherForSale.Audio.GameAudio.PlaySuckPress(); // เสียงวิ้งทุกครั้งที่แตะ
            RefreshGauge(false); // วาดเกจ
        }

        private void OnStepReached(int step) { WeatherForSale.Audio.GameAudio.PlayCollect(); ChangePrompt(); } // ถึงช่วงใหม่แล้วเปลี่ยนปุ่ม

        /// <summary>PC: ปุ่มใหม่และที่ใหม่ จอสัมผัส: ย้ายปุ่มแตะไปที่ใหม่</summary>
        private void ChangePrompt() // เปลี่ยนปุ่มที่ต้องกด
        {
            sinceChange = 0f; // เริ่มนับใหม่
            if (touchMode) // โหมดแตะ
            {
                MoveTapButton(); // ย้ายปุ่มแตะ
            }
            else // โหมดคีย์บอร์ด
            {
                DrawKey(); // สุ่มปุ่มใหม่
                MoveKeyPrompt(); // ย้ายปุ่มคีย์
            }
        }

        private void OnFilled() // เกจเต็ม
        {
            WeatherForSale.Audio.GameAudio.PlaySuckDone(); // เสียงวิ้งตอนดูดอากาศเข้าขวดสำเร็จ
            if (Phase != SuctionPhase.Collecting) return; // ไม่ได้ดูดอยู่
            Phase = SuctionPhase.Collected; // ดูดสำเร็จ
            RefreshGauge(true); // วาดเกจเต็ม
            if (keyPromptRoot != null) keyPromptRoot.SetActive(false); // ซ่อนปุ่มคีย์
            if (tapButton != null) tapButton.gameObject.SetActive(false); // ซ่อนปุ่มแตะ
            if (promptText != null) promptText.gameObject.SetActive(false); // ซ่อนข้อความกดปุ่ม
            if (titleText != null) titleText.gameObject.SetActive(false); // ซ่อนหัวข้อ

            if (loop != null) loop.SuctionCollected(collectSeconds); // ไม่จำกัดเวลาแต่บวกเวลาดูดเข้ายอดรวม (มีผลต่อดาว)

            if (collectedScreen != null) collectedScreen.Show(strings, map, config.panelInputDelaySeconds); // แสดงหน้าดูดสำเร็จ
            else OnContinue(); // ไม่มีหน้าจอก็ข้ามไปเลย
        }

        private void OnContinue() // กด Continue
        {
            if (Phase != SuctionPhase.Collected) return; // ไม่ใช่ช่วงดูดสำเร็จ
            Phase = SuctionPhase.Complete; // ไปหน้าจบด่าน
            if (collectedScreen != null) collectedScreen.Hide(); // ซ่อนหน้าดูดสำเร็จ

            ShopSession session = loop != null ? loop.Session : null; // ข้อมูลรอบ
            float total = session != null ? session.RunSeconds : collectSeconds; // เวลารวมของรอบ
            bool shard = session != null && session.RunShardCollected; // เก็บเศษคริสตัลไหม
            int stars = config.StarsFor(map != null ? map.id : null, total); // คิดดาว
            if (loop != null) loop.RecordMapCleared(stars); // บันทึกผล
            if (completePanel != null) completePanel.Show(strings, new StageResult(stars, total, shard), config.panelInputDelaySeconds); // แสดงหน้าจบด่าน
            else OnNext(); // ไม่มีหน้าจอก็ไปต่อเลย
        }

        private void OnNext() // กด Next
        {
            if (Phase != SuctionPhase.Complete) return; // ไม่ใช่ช่วงจบด่าน
            Phase = SuctionPhase.Leaving; // กำลังออก
            if (loop != null) loop.ReturnToShop(); // กลับร้าน
            else Debug.LogWarning("[SuctionMinigame] No GameLoopController assigned; cannot return to the shop."); // เตือนว่ากลับไม่ได้
        }

        private void ApplyMode() // ตั้ง UI ตามโหมดการกด
        {
            if (keyPromptRoot != null) keyPromptRoot.SetActive(!touchMode); // แสดงปุ่มคีย์ในโหมดคีย์บอร์ด
            if (tapButton != null) tapButton.gameObject.SetActive(touchMode); // แสดงปุ่มแตะในโหมดแตะ
            if (touchMode) // โหมดแตะ
            {
                currentKey = Key.None; // ไม่มีปุ่มคีย์
                if (tapButton != null) tapButton.sizeDelta = new Vector2(config.tapButtonSize, config.tapButtonSize); // ตั้งขนาดปุ่มแตะ
                MoveTapButton(); // วางปุ่มแตะ
            }
            else // โหมดคีย์บอร์ด
            {
                DrawKey(); // สุ่มปุ่ม
                MoveKeyPrompt(); // วางปุ่มคีย์
            }
            sinceChange = 0f; // เริ่มนับใหม่
            UpdatePromptText(); // อัปเดตข้อความ
        }

        private void DrawKey() // สุ่มปุ่มคีย์บอร์ดใหม่
        {
            Key[] keys = config.keys; // ปุ่มที่สุ่มได้
            if (keys == null || keys.Length == 0) // ไม่มีปุ่มให้สุ่ม
            {
                Debug.LogWarning("[SuctionMinigame] SuctionConfig has no keys; using Space."); // เตือนและใช้ Space
                currentKey = Key.Space; // ใช้ Space แทน
            }
            else if (keys.Length == 1) // มีปุ่มเดียว
            {
                currentKey = keys[0]; // ใช้ปุ่มนั้น
            }
            else // มีหลายปุ่ม
            {
                Key next; // ปุ่มที่สุ่มได้
                int guard = 0; // กันวนไม่จบ
                do // สุ่มจนได้ปุ่มที่ไม่ซ้ำกับครั้งก่อน
                {
                    next = keys[Random.Range(0, keys.Length)]; // สุ่มหนึ่งปุ่ม
                } while ((next == currentKey || next == Key.None) && ++guard < 16); // ซ้ำหรือว่างก็สุ่มใหม่ ไม่เกิน 16 ครั้ง
                currentKey = next; // ใช้ปุ่มใหม่
            }
            if (keyCapText != null) keyCapText.text = currentKey.ToString(); // แสดงชื่อปุ่ม
            UpdatePromptText(); // อัปเดตข้อความ
        }

        private void UpdatePromptText() // อัปเดตข้อความ Press X!
        {
            if (promptText == null) return; // ไม่มีช่องข้อความ
            promptText.gameObject.SetActive(!touchMode); // โหมดแตะไม่ต้องมีข้อความมุมซ้ายล่าง
            if (!touchMode) promptText.text = string.Format(strings.keyPromptFormat, currentKey.ToString()); // ใส่ชื่อปุ่มในข้อความ
        }

        private void MoveTapButton() { if (tapButton != null) MoveWithinMargins(tapButton); } // ย้ายปุ่มแตะ

        private void MoveKeyPrompt() { if (keyPromptRoot != null) MoveWithinMargins(keyPromptRoot.transform as RectTransform); } // ย้ายปุ่มคีย์

        /// <summary>วาง <paramref name="target"/> ที่ตำแหน่งสุ่มในขอบปลอดภัย ห่างจากที่เดิมอย่างน้อย minJumpDistance ถ้าทำได้</summary>
        private void MoveWithinMargins(RectTransform target) // ย้ายปุ่มไปที่สุ่ม
        {
            if (target == null) return; // ไม่มีปุ่ม
            var area = target.parent as RectTransform; // พื้นที่ของตัวแม่
            if (area == null) return; // ไม่มีพื้นที่

            Rect rect = area.rect; // ขนาดพื้นที่
            Vector2 half = target.rect.size * 0.5f; // ครึ่งขนาดปุ่ม
            float xMin = rect.xMin + config.safeMarginSides + half.x; // ขอบซ้ายที่วางได้
            float xMax = rect.xMax - config.safeMarginSides - half.x; // ขอบขวาที่วางได้
            float yMin = rect.yMin + config.safeMarginBottom + half.y; // ขอบล่างที่วางได้
            float yMax = rect.yMax - config.safeMarginTop - half.y; // ขอบบนที่วางได้
            if (xMin > xMax) xMin = xMax = rect.center.x; // จอเล็กเกินไป ใช้กึ่งกลางแนวนอน
            if (yMin > yMax) yMin = yMax = rect.center.y; // จอเล็กเกินไป ใช้กึ่งกลางแนวตั้ง

            Vector2 centre = rect.center; // จุดกึ่งกลางพื้นที่
            Vector2 old = target.anchoredPosition + centre; // ตำแหน่งเดิม
            bool hasZone = AvoidZone(area, out Rect zone); // กรอบตัวแซมบนจอ
            Vector2 pick = old, fallback = old; // ตำแหน่งที่เลือกและตำแหน่งสำรอง
            bool found = false, fallbackClear = false; // เจอที่ดีหรือยัง และมีที่สำรองที่ไม่บังหรือยัง
            for (int attempt = 0; attempt < 24; attempt++) // ลองสุ่มไม่เกิน 24 ครั้ง
            {
                pick = new Vector2(Random.Range(xMin, xMax), Random.Range(yMin, yMax)); // สุ่มตำแหน่ง
                bool clear = !hasZone || !new Rect(pick - half, half * 2f).Overlaps(zone); // ไม่บังแซม
                if (!clear) continue; // บังแซม ลองใหม่
                if (!fallbackClear) { fallback = pick; fallbackClear = true; } // จำที่แรกที่ไม่บังไว้สำรอง
                if ((pick - old).sqrMagnitude >= config.minJumpDistance * config.minJumpDistance) { found = true; break; } // ห่างพอแล้ว ใช้ที่นี้
            }
            if (!found) pick = fallbackClear ? fallback : pick; // ไม่เจอที่ไกลพอ ใช้ที่สำรอง
            target.anchorMin = target.anchorMax = new Vector2(0.5f, 0.5f); // ยึดกึ่งกลาง
            target.anchoredPosition = pick - centre; // วางปุ่ม
        }

        /// <summary>กรอบตัวแซมบนจอในหน่วยของ <paramref name="area"/> ขยายด้วย padding คืน false ถ้าไม่มีเป้า/กล้อง หรือแซมอยู่หลังกล้อง</summary>
        private bool AvoidZone(RectTransform area, out Rect zone) // คำนวณกรอบที่ปุ่มต้องไม่บัง
        {
            zone = default; // ค่าเริ่มต้น
            if (avoidTarget == null || avoidCamera == null || area == null) return false; // ข้อมูลไม่ครบ
            Vector3 feet = avoidCamera.WorldToScreenPoint(avoidTarget.position); // ตำแหน่งเท้าบนจอ
            Vector3 head = avoidCamera.WorldToScreenPoint(avoidTarget.position + Vector3.up * config.avoidTargetHeight); // ตำแหน่งหัวบนจอ
            if (feet.z <= 0f || head.z <= 0f) return false; // อยู่หลังกล้อง
            Canvas canvas = area.GetComponentInParent<Canvas>(); // canvas ของ UI
            Camera uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null; // กล้องของ canvas (ถ้ามี)
            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, feet, uiCamera, out Vector2 a); // แปลงเท้าเป็นพิกัด UI
            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, head, uiCamera, out Vector2 b); // แปลงหัวเป็นพิกัด UI
            float height = Mathf.Abs(b.y - a.y); // ความสูงของตัวบนจอ
            float halfWidth = height * config.avoidWidthFraction * 0.5f; // ครึ่งความกว้างของกรอบ
            float pad = config.promptAvoidPadding; // ระยะเผื่อ
            float cx = (a.x + b.x) * 0.5f; // จุดกึ่งกลางแนวนอน
            zone = Rect.MinMaxRect(cx - halfWidth - pad, Mathf.Min(a.y, b.y) - pad, cx + halfWidth + pad, Mathf.Max(a.y, b.y) + pad); // สร้างกรอบ
            return true; // มีกรอบ
        }

        /// <summary>กล้องหมุนและแซมโยก ถ้าปุ่มไปบังตัวเขาให้ย้ายออก</summary>
        private void KeepPromptOffSam() // ย้ายปุ่มที่บังแซม
        {
            RectTransform target = touchMode ? tapButton : (keyPromptRoot != null ? keyPromptRoot.transform as RectTransform : null); // ปุ่มที่แสดงอยู่
            if (target == null || !target.gameObject.activeInHierarchy) return; // ไม่มีปุ่มแสดงอยู่
            var area = target.parent as RectTransform; // พื้นที่ของตัวแม่
            if (!AvoidZone(area, out Rect zone)) return; // ไม่มีกรอบตัวแซม
            Vector2 half = target.rect.size * 0.5f; // ครึ่งขนาดปุ่ม
            Vector2 at = target.anchoredPosition + area.rect.center; // ตำแหน่งปุ่มตอนนี้
            if (new Rect(at - half, half * 2f).Overlaps(zone)) MoveWithinMargins(target); // บังอยู่ก็ย้าย
        }

        private void RefreshGauge(bool force) // วาดเกจและตัวเลข
        {
            float t = gauge.Normalized; // ค่าเกจ 0-1
            if (gaugeFill != null) // มีแถบเติม
            {
                Vector2 max = gaugeFill.anchorMax; // ขอบขวาของแถบ
                if (force || !Mathf.Approximately(max.x, t)) // ค่าเปลี่ยนหรือบังคับวาด
                {
                    max.x = t; // ตั้งความยาวตามเกจ
                    gaugeFill.anchorMax = max; // ใช้ค่าใหม่
                }
            }

            int percent = Mathf.Clamp(Mathf.FloorToInt(t * 100f), 0, 100); // เปอร์เซ็นต์เต็ม
            if (!force && percent == shownPercent) return; // ไม่เปลี่ยน ไม่ต้องสร้างข้อความใหม่
            shownPercent = percent; // จำค่าที่แสดง
            if (gaugePercentText != null) gaugePercentText.text = string.Format(strings.gaugePercentFormat, percent); // แสดงเปอร์เซ็นต์
        }
    }
}
```

</details>

<details>
<summary><b>SuctionStage.cs</b> (607 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ MonoBehaviour, Transform, ParticleSystem
using UnityEngine.Rendering; // ใช้ ShadowCastingMode
using WeatherForSale.Obby; // ใช้ PlayerController, ThirdPersonCamera, GlideMode

namespace WeatherForSale.Suction // กลุ่มโค้ดของมินิเกมดูดอากาศ
{
    /// <summary>
    /// ฉากดูดอากาศที่ท้ายด่าน (ส่วน 3D ส่วน UI และการกดอยู่ที่ <see cref="SuctionMinigame"/>) <see cref="Begin"/> จะหยุดแซมที่ SuctionSpot
    /// หมุนกล้องมาด้านหน้า แสดงลูกบอลอากาศสีของแผนที่ ให้แซมถือขวดเปล่าสองมือชี้ไปที่ลูกบอล และปล่อยเส้นดูดไหลเข้าขวด
    /// แซมทำท่าดึง (ขากางยัน ตัวเอนหลังออกจากลูกบอล สั่นเพราะออกแรง แขนจับขวดด้วย IK สองข้อ) ซ้อนบนท่ายืนใน LateUpdate
    /// เกจเพิ่มลูกบอลก็เล็กลง เต็มแล้วลูกบอลหายและเส้นหยุด ค่าทั้งหมดมาจาก <see cref="SuctionConfig"/>
    /// ตำแหน่งอยู่ในพิกัดของ spot (+X ขวาของแซม, +Z ทิศที่แซมหัน)
    /// </summary>
    public sealed class SuctionStage : MonoBehaviour // ตัวคุมฉากดูดส่วน 3D
    {
        [SerializeField] private SuctionConfig config; // ค่าตั้งมินิเกม
        [SerializeField] private SuctionMinigame minigame; // มินิเกมส่วน UI
        [SerializeField, Tooltip("Map id of this scene: colours the weather that waits before the suction starts.")] // คำอธิบายใน Inspector
        private string sceneMapId = ""; // แผนที่ของ scene ใช้ลงสีลูกบอลก่อนเริ่ม

        [Header("Player and camera")] // หัวข้อใน Inspector
        [SerializeField] private PlayerController player; // ตัวแซม
        [SerializeField, Tooltip("Follow camera; disabled during suction.")] private ThirdPersonCamera followCamera; // กล้องตามตัว ปิดตอนดูด
        [SerializeField, Tooltip("The camera that is moved to Sam's front.")] private Transform viewCamera; // กล้องที่ย้ายมาหน้าแซม
        [SerializeField, Tooltip("Where Sam stands during suction; its forward is the way he faces.")] private Transform spot; // จุดที่แซมยืนตอนดูด

        [Header("Props")] // หัวข้อใน Inspector
        [SerializeField, Tooltip("Bottle prefab (Assets/Art/Props/Bottle/Bottle.prefab).")] private GameObject bottlePrefab; // prefab ขวด
        [SerializeField, Tooltip("The weather orb (sphere, translucent material); hidden until Begin.")] private Transform orb; // ลูกบอลอากาศ
        [SerializeField] private Renderer orbRenderer; // renderer ของลูกบอล
        [SerializeField, Tooltip("Streaks from all around, flowing into the bottle.")] private ParticleSystem surroundStreaks; // เส้นจากรอบๆ ไหลเข้าขวด
        [SerializeField, Tooltip("Streaks leaving the orb toward the bottle.")] private ParticleSystem orbStreaks; // เส้นจากลูกบอลไหลเข้าขวด

        [Header("HUD")] // หัวข้อใน Inspector
        [SerializeField, Tooltip("Obby HUD pieces hidden during suction (timer, falls, touch controls).")] // คำอธิบายใน Inspector
        private GameObject[] hideDuringSuction = System.Array.Empty<GameObject>(); // HUD ที่ซ่อนตอนดูด

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // id ของสีหลักใน shader
        private const float BossCameraBack = 6.5f; // ระยะกล้องหลังแซมตอนดูดบอส (เมตร)
        private const float BossCameraUp = 3.2f; // ความสูงกล้องเหนือเท้าตอนดูดบอส (เมตร)

        private bool running; // กำลังดูดอยู่ไหม
        private bool finished; // ดูดเสร็จแล้วหรือยัง
        private Transform orbFollow; // ตอนสู้บอส: สิ่งที่ถูกดูด (แทนตำแหน่งลูกบอลคงที่)
        private bool moveCamera = true; // ย้ายกล้องไหม
        private bool useBossCamera; // ใช้มุมกล้องของบอสไหม
        private Vector3 bossCameraPosition; // ตำแหน่งกล้องตอนดูดบอส
        private Quaternion bossCameraRotation; // ทิศกล้องตอนดูดบอส
        private Color? bossStreakColor; // สีเส้นตอนดูดบอส
        private Color? heldBottleTint; // สีขวดตอนสู้บอส
        private float bossTargetRadius; // รัศมีกลุ่มเส้นรอบบอส
        private Vector3 idleOrbPosition; // ตำแหน่งลูกบอลที่ลอยรอก่อนเริ่ม
        private float cameraBlend; // ความคืบหน้าการย้ายกล้อง 0-1
        private Vector3 cameraFromPosition; // ตำแหน่งกล้องเริ่มต้น
        private Quaternion cameraFromRotation; // ทิศกล้องเริ่มต้น
        private Vector3 cameraToPosition; // ตำแหน่งกล้องปลายทาง
        private Quaternion cameraToRotation; // ทิศกล้องปลายทาง
        private Vector3 bottlePosition; // ปากขวด จุดที่เส้นไหลเข้า
        private Vector3 gripPosition; // กลางขวดระหว่างสองมือ
        private Vector3 orbPosition; // ตำแหน่งลูกบอล
        private Transform heldBottle; // ขวดที่แซมถือ
        private Quaternion frameRotation; // ทิศของ spot
        private float frameYaw; // มุมหันของ spot
        private Vector3 frameRight; // ทิศขวาของ spot
        private Vector3 frameForward; // ทิศหน้าของ spot
        private float orbSide; // -1 ลูกบอลอยู่ซ้ายแซม, +1 อยู่ขวา
        private float poseWeight; // น้ำหนักท่าดึง 0-1
        private float spotGroundY; // ความสูงพื้นที่แซมยืน
        private bool feetLocked; // ล็อกเท้าไว้กับพื้นแล้วหรือยัง
        private float hipSink; // สะโพกลดลงเท่าไรให้เท้าถึงพื้น
        private Vector3 lockedLeftFoot, lockedRightFoot; // ตำแหน่งเท้าที่ล็อกไว้
        private Quaternion lockedLeftFootRotation, lockedRightFootRotation; // ทิศเท้าที่ล็อกไว้
        private float poseTime; // เวลาสำหรับคำนวณการโยกและสั่น
        private float yank; // 0-1 กระตุกเมื่อกดถูก แล้วค่อยๆ จาง
        private float lastGauge; // ค่าเกจเฟรมก่อน
        private float pullAmount; // 0-1 แซมเอนหลังมากแค่ไหนในเฟรมนี้ (ดึงขวดเข้า)
        private MaterialPropertyBlock block; // ใช้เปลี่ยนสีลูกบอล

        private Transform hips, spine, chest, leftUpperLeg, rightUpperLeg, leftLowerLeg, rightLowerLeg, leftFoot, rightFoot; // กระดูกลำตัวและขา (null ถ้าไม่ใช่ Humanoid)
        private Transform leftUpperArm, leftLowerArm, leftHand, rightUpperArm, rightLowerArm, rightHand; // กระดูกแขน

        /// <summary>true ระหว่าง <see cref="Begin"/> จนจบรอบ</summary>
        public bool IsRunning => running; // กำลังดูดอยู่ไหม

        /// <summary>ตำแหน่งปากขวดที่ถือ (จุดที่เส้นไหลเข้า) ตามขวดตอนแซมโยก</summary>
        public Vector3 BottleMouth => bottlePosition; // อ่านตำแหน่งปากขวด

        /// <summary>
        /// ใช้ตอนสู้บอส: แซมอยู่ที่เดิม หันหน้าหา <paramref name="target"/> แล้วทำท่าดึงพร้อมขวด เส้นไหลจากเป้าเข้าขวด
        /// เรียก <see cref="End"/> เมื่อดูดจบ ไม่ทำอะไรถ้ากำลังดูดอยู่
        /// </summary>
        /// <param name="target">สิ่งที่ถูกดูด (บอสที่เหนื่อย) ตามทุกเฟรม</param>
        /// <param name="streakColor">สีของเส้น</param>
        /// <param name="targetRadius">รัศมีกลุ่มเส้นที่ออกจากเป้า (เมตร)</param>
        public void BeginFacing(Transform target, Color streakColor, float targetRadius, Color? bottleColour = null) // เริ่มดูดแบบหันหาเป้า
        {
            heldBottleTint = bottleColour; // จำสีขวด
            if (running || config == null || player == null || target == null) return; // ดูดอยู่แล้วหรือข้อมูลไม่ครบ
            Vector3 flat = target.position - player.transform.position; // ทิศไปหาเป้า
            flat.y = 0f; // ไม่สนความสูง
            float yaw = flat.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(flat).eulerAngles.y : player.transform.eulerAngles.y; // มุมหันหาเป้า
            if (spot == null) spot = new GameObject("SuctionSpot").transform; // ไม่มี spot ก็สร้างใหม่
            spot.SetPositionAndRotation(player.transform.position, Quaternion.Euler(0f, yaw, 0f)); // วาง spot ที่ตัวแซม
            orbFollow = target; // ให้ตามเป้า
            moveCamera = followCamera != null && viewCamera != null; // ย้ายกล้องไปหลังแซม กันกล้องจมในตัวบอสยักษ์
            if (moveCamera) // มีกล้องให้ย้าย
            {
                Vector3 toBoss = flat.sqrMagnitude > 0.0001f ? flat.normalized : player.transform.forward; // ทิศไปหาบอส
                bossCameraPosition = player.transform.position - toBoss * BossCameraBack + Vector3.up * BossCameraUp; // กล้องอยู่หลังและเหนือแซม
                Vector3 look = Vector3.Lerp(player.transform.position + Vector3.up * 1.4f, target.position, 0.55f); // จุดมองระหว่างแซมกับบอส
                bossCameraRotation = Quaternion.LookRotation(look - bossCameraPosition, Vector3.up); // หันกล้องไปที่จุดนั้น
                useBossCamera = true; // ใช้มุมกล้องบอส
            }
            bossStreakColor = streakColor; // จำสีเส้น
            bossTargetRadius = Mathf.Max(0.1f, targetRadius); // รัศมีอย่างน้อย 0.1
            Begin(null); // เริ่มดูด
        }

        /// <summary>นับการกดหนึ่งครั้งสำหรับท่ากระตุก เมื่อไม่มีมินิเกมคุมเกจ (สู้บอส)</summary>
        public void NotifyPull() => yank = 1f; // กระตุกเต็มที่

        /// <summary>จบการดูดที่เริ่มด้วย <see cref="BeginFacing"/>: ขวดหาย เส้นหยุด และแอนิเมชันของแซมกลับมา</summary>
        public void End() // จบการดูด
        {
            if (!running) return; // ไม่ได้ดูดอยู่
            running = false; // หยุดดูด
            finished = true; // จบแล้ว
            StopStreaks(false); // หยุดปล่อยเส้น
            if (heldBottle != null) Destroy(heldBottle.gameObject); // ลบขวด
            heldBottle = null; // ไม่มีขวดแล้ว
            if (orb != null) orb.gameObject.SetActive(false); // ซ่อนลูกบอล
            orbFollow = null; // เลิกตามเป้า
            moveCamera = true; // กลับค่าเดิม
            heldBottleTint = null; // ล้างสีขวด
            if (useBossCamera && followCamera != null) followCamera.enabled = true; // กลับไปกล้องตามตัวปกติ
            useBossCamera = false; // เลิกใช้มุมกล้องบอส
        }

        private void Awake() // ตอนเริ่ม
        {
            if (orb != null) orb.gameObject.SetActive(false); // ซ่อนลูกบอล
            StopStreaks(true); // หยุดและล้างเส้น
        }

        private void Start() // ให้ลูกบอลลอยรอเป็นเป้าหมายที่มองเห็น
        {
            if (config == null || !config.orbVisibleBeforeSuction || orb == null || spot == null || running) return; // ไม่ต้องแสดงก่อนเริ่ม
            idleOrbPosition = spot.TransformPoint(config.orbLocalPosition); // ตำแหน่งลูกบอล
            orb.position = idleOrbPosition; // วางลูกบอล
            orb.localScale = Vector3.one * config.orbStartDiameter; // ขนาดเริ่มต้น
            ApplyOrbColour(config.ForMap(sceneMapId).orbColor); // ลงสีตามแผนที่
            orb.gameObject.SetActive(true); // แสดงลูกบอล
        }

        private void Update() // ลอยขึ้นลงตอนรอ
        {
            if (running || orb == null || !orb.gameObject.activeSelf || config == null) return; // ลอยเฉพาะตอนรอ
            orb.position = idleOrbPosition + Vector3.up * (Mathf.Sin(Time.time * config.orbIdleBobHz * 2f * Mathf.PI) * config.orbIdleBob); // ขยับตามคลื่น sin
        }

        private void ApplyOrbColour(Color colour) // ลงสีลูกบอล
        {
            if (orbRenderer == null) return; // ไม่มี renderer
            block ??= new MaterialPropertyBlock(); // สร้าง block ครั้งเดียว
            orbRenderer.GetPropertyBlock(block); // อ่านค่าเดิม
            block.SetColor(BaseColorId, colour); // ตั้งสี
            orbRenderer.SetPropertyBlock(block); // ใช้สีใหม่
        }

        /// <summary>เริ่มดูดที่ <paramref name="mapId"/> (สีจากค่าตั้ง) เรียกเมื่อด่านจบ (ผู้เล่นคุมไม่ได้แล้ว) ไม่ทำอะไรถ้าเริ่มแล้ว</summary>
        public void Begin(string mapId) // เริ่มฉากดูด
        {
            if (running || config == null) return; // เริ่มแล้วหรือไม่มีค่าตั้ง
            running = true; // กำลังดูด
            finished = false; // ยังไม่จบ
            SuctionMapSettings look = config.ForMap(mapId); // ค่าสีของแผนที่

            foreach (GameObject go in hideDuringSuction) // ไล่ HUD ที่ต้องซ่อน
            {
                if (go != null) go.SetActive(false); // ซ่อน
            }

            Transform frame = spot != null ? spot : (player != null ? player.transform : transform); // จุดอ้างอิงของฉาก
            if (player != null) // มีตัวแซม
            {
                player.ControlEnabled = false; // หยุดการควบคุม
                player.SetVirtualMove(Vector2.zero); // ล้างการเดิน
                player.TeleportTo(frame.position, frame.eulerAngles.y); // ย้ายแซมไปยืนที่ spot
            }

            if (player != null && orbFollow == null) // ดูดในแผนที่ แซมอาจข้ามเส้นชัยกลางอากาศ
            {
                var glide = player.GetComponent<GlideMode>(); // โหมดร่อน
                if (glide != null && glide.IsGliding) glide.End(true); // หยุดร่อน
                Animator animator = player.GetComponentInChildren<Animator>(); // animator ของแซม
                if (animator != null) // มี animator
                {
                    animator.Rebind(); // รีเซ็ตเป็นท่ายืน
                    animator.Update(0f); // อัปเดตท่าทันที
                }
            }

            if (followCamera != null && moveCamera) followCamera.enabled = false; // หยุดกล้องตามตัว
            if (viewCamera != null && moveCamera) // ย้ายกล้อง
            {
                cameraFromPosition = viewCamera.position; // จำตำแหน่งเริ่ม
                cameraFromRotation = viewCamera.rotation; // จำทิศเริ่ม
                if (useBossCamera) // ดูดบอส
                {
                    cameraToPosition = bossCameraPosition; // ไปตำแหน่งกล้องบอส
                    cameraToRotation = bossCameraRotation; // หันตามมุมบอส
                }
                else // ดูดในแผนที่
                {
                    cameraToPosition = frame.TransformPoint(config.cameraLocalPosition); // ตำแหน่งหน้าแซม
                    Vector3 look3 = frame.TransformPoint(config.cameraLookLocal) - cameraToPosition; // ทิศที่กล้องมอง
                    cameraToRotation = look3.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(look3, Vector3.up) : viewCamera.rotation; // หันกล้อง
                }
                cameraBlend = config.cameraMoveSeconds > 0f ? 0f : 1f; // ไม่มีเวลาเคลื่อนก็ไปถึงทันที
                ApplyCamera(); // วางกล้อง
            }

            frameYaw = frame.eulerAngles.y; // มุมหันของฉาก
            spotGroundY = frame.position.y; // ความสูงพื้น
            feetLocked = false; // ยังไม่ล็อกเท้า
            hipSink = 0f; // สะโพกยังไม่ลด
            frameRotation = Quaternion.Euler(0f, frameYaw, 0f); // ทิศของฉาก
            frameRight = frameRotation * Vector3.right; // ทิศขวา
            frameForward = frameRotation * Vector3.forward; // ทิศหน้า
            orbPosition = orbFollow != null ? orbFollow.position : frame.TransformPoint(config.orbLocalPosition); // ตำแหน่งลูกบอลหรือเป้า
            orbSide = frame.InverseTransformPoint(orbPosition).x < 0f ? -1f : 1f; // ลูกบอลอยู่ซ้ายหรือขวา
            FindBones(); // หากระดูก
            poseWeight = 0f; // เริ่มท่าดึงจากศูนย์
            poseTime = 0f; // เริ่มนับเวลา
            yank = 0f; // ไม่กระตุก
            lastGauge = 0f; // เกจเริ่มที่ศูนย์
            SpawnBottle(); // สร้างขวด

            Color streakColour = bossStreakColor ?? look.streakColor; // สีเส้น
            float orbRadius = orbFollow != null ? bossTargetRadius : config.orbStartDiameter * 0.5f; // รัศมีที่เส้นออก
            if (orb != null && orbFollow == null) // ดูดในแผนที่
            {
                orb.position = orbPosition; // วางลูกบอล
                orb.localScale = Vector3.one * config.orbStartDiameter; // ขนาดเริ่ม
                orb.gameObject.SetActive(true); // แสดงลูกบอล
            }
            if (orbFollow == null) ApplyOrbColour(look.orbColor); // ลงสีลูกบอล

            float surroundLife = config.streakSurroundRadius / config.streakSpeed; // อายุของเส้นรอบๆ
            SetupStreaks(surroundStreaks, Vector3.zero, config.streakSurroundRadius, config.streakSurroundRate, surroundLife, streakColour); // ตั้งเส้นรอบๆ
            float orbDistance = Vector3.Distance(orbPosition, bottlePosition); // ระยะลูกบอลถึงขวด
            SetupStreaks(orbStreaks, orbPosition - bottlePosition, orbRadius, config.streakOrbRate, // ตั้งเส้นจากลูกบอล
                Mathf.Max(0.1f, orbDistance / config.streakSpeed), streakColour); // อายุพอให้ถึงขวด

            if (minigame != null) minigame.Begin(); // เริ่มมินิเกม UI
        }

        private void LateUpdate() // ซ้อนท่าดึงบนแอนิเมชันทุกเฟรม
        {
            if (!running) return; // ไม่ได้ดูด

            if (orbFollow != null) orbPosition = orbFollow.position; // ตามตำแหน่งบอส
            KeepFacing(); // หันหน้าตาม spot
            poseWeight = Mathf.Min(1f, poseWeight + Time.deltaTime / config.poseBlendSeconds); // ค่อยๆ เข้าท่าดึง
            poseTime += Time.deltaTime; // นับเวลา
            UpdateYank(); // อัปเดตการกระตุก
            ApplyBodyPose(); // ท่าลำตัวและขา
            PlaceBottle(); // วางขวด
            ApplyArms(); // แขนจับขวด
            FollowBottleWithStreaks(); // เส้นตามปากขวด

            if (cameraBlend < 1f && viewCamera != null) // กล้องยังเคลื่อนไม่เสร็จ
            {
                cameraBlend = Mathf.Min(1f, cameraBlend + Time.deltaTime / config.cameraMoveSeconds); // เพิ่มความคืบหน้า
                ApplyCamera(); // วางกล้อง
            }

            if (finished || minigame == null) return; // จบแล้วหรือไม่มีมินิเกม
            if (minigame.Phase == SuctionPhase.Collecting) // กำลังดูด
            {
                float t = minigame.Gauge.Normalized; // ค่าเกจ
                if (orb != null) orb.localScale = Vector3.one * Mathf.Lerp(config.orbStartDiameter, config.orbEndDiameter, t); // ลูกบอลเล็กลงตามเกจ
            }
            else if (minigame.Phase != SuctionPhase.Idle) // เกจเต็ม อากาศเข้าขวดแล้ว
            {
                finished = true; // จบ
                if (orb != null) orb.gameObject.SetActive(false); // ซ่อนลูกบอล
                StopStreaks(false); // หยุดเส้น
            }
        }

        private void ApplyCamera() // วางกล้องตามความคืบหน้า
        {
            float s = Mathf.SmoothStep(0f, 1f, cameraBlend); // ทำให้เริ่มและจบนุ่ม
            viewCamera.SetPositionAndRotation( // ตั้งตำแหน่งและทิศกล้อง
                Vector3.Lerp(cameraFromPosition, cameraToPosition, s), // ตำแหน่งระหว่างต้นกับปลาย
                Quaternion.Slerp(cameraFromRotation, cameraToRotation, s)); // ทิศระหว่างต้นกับปลาย
        }

        private void SpawnBottle() // สร้างขวดในมือแซม
        {
            if (bottlePrefab != null) // มี prefab ขวด
            {
                GameObject bottle = Instantiate(bottlePrefab); // สร้างขวด
                bottle.name = "HeldBottle"; // ตั้งชื่อ
                foreach (Collider c in bottle.GetComponentsInChildren<Collider>()) Destroy(c); // ลบ collider กันชนตัวแซม
                foreach (Renderer r in bottle.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.On; // ให้มีเงา
                bottle.transform.localScale = bottlePrefab.transform.localScale * config.bottleScale; // ขยายขวด
                heldBottle = bottle.transform; // จำขวด
                if (heldBottleTint.HasValue) TintBottle(bottle, heldBottleTint.Value); // ขวดม่วงเรืองแสงเฉพาะตอนสู้บอส
            }
            PlaceBottle(); // วางขวด
        }

        /// <summary>ลงสีขวดที่ถือ (ขวดม่วงตอนสู้บอส) และให้เรืองแสงเบาๆ</summary>
        private static void TintBottle(GameObject bottle, Color colour) // ลงสีและใส่แสงให้ขวด
        {
            var block = new MaterialPropertyBlock(); // block สำหรับสีขวด
            block.SetColor(BaseColorId, colour); // สีหลัก
            block.SetColor("_Color", colour); // สีสำหรับ shader แบบเก่า
            block.SetColor("_EmissionColor", colour * 0.8f); // สีเรืองแสง
            foreach (Renderer r in bottle.GetComponentsInChildren<Renderer>()) r.SetPropertyBlock(block); // ใช้กับทุก renderer
            var glowGo = new GameObject("BottleGlow"); // วัตถุแสง
            glowGo.transform.SetParent(bottle.transform, false); // ติดกับขวด
            glowGo.transform.localPosition = Vector3.up * 0.2f; // อยู่เหนือขวดเล็กน้อย
            var glow = glowGo.AddComponent<Light>(); // เพิ่มแสง
            glow.type = LightType.Point; // แสงแบบจุด
            glow.color = colour; // สีแสง
            glow.intensity = 2.2f; // ความสว่าง
            glow.range = 4f; // ระยะแสง
        }

        private void FindBones() // หากระดูก Humanoid ของแซม
        {
            Animator animator = player != null ? player.GetComponentInChildren<Animator>() : null; // animator ของแซม
            if (animator == null || !animator.isHuman) return; // ไม่ใช่ Humanoid ไม่มีท่า (ขวดยังแสดง)
            hips = animator.GetBoneTransform(HumanBodyBones.Hips); // สะโพก
            spine = animator.GetBoneTransform(HumanBodyBones.Spine); // กระดูกสันหลัง
            chest = animator.GetBoneTransform(HumanBodyBones.Chest); // หน้าอก
            leftUpperLeg = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg); // ต้นขาซ้าย
            rightUpperLeg = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg); // ต้นขาขวา
            leftLowerLeg = animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg); // หน้าแข้งซ้าย
            rightLowerLeg = animator.GetBoneTransform(HumanBodyBones.RightLowerLeg); // หน้าแข้งขวา
            leftFoot = animator.GetBoneTransform(HumanBodyBones.LeftFoot); // เท้าซ้าย
            rightFoot = animator.GetBoneTransform(HumanBodyBones.RightFoot); // เท้าขวา
            leftUpperArm = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm); // ต้นแขนซ้าย
            leftLowerArm = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm); // แขนล่างซ้าย
            leftHand = animator.GetBoneTransform(HumanBodyBones.LeftHand); // มือซ้าย
            rightUpperArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm); // ต้นแขนขวา
            rightLowerArm = animator.GetBoneTransform(HumanBodyBones.RightLowerArm); // แขนล่างขวา
            rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand); // มือขวา
        }

        /// <summary>ให้แซมหันตาม spot เสมอ ไม่ว่าอะไรจะหมุนเขา</summary>
        private void KeepFacing() { if (player != null) player.transform.rotation = frameRotation; } // ล็อกทิศตัวแซม

        /// <summary>ขากางยัน (ขาหน้าไปทางลูกบอล) ตัวเอนหลังและออกด้านข้าง และสั่น</summary>
        private void ApplyBodyPose() // ท่าลำตัวและขา
        {
            float w = Mathf.SmoothStep(0f, 1f, poseWeight); // น้ำหนักท่าแบบนุ่ม
            float phase = poseTime * config.poseShakeHz * 2f * Mathf.PI; // เฟสการสั่น
            float shake = (Mathf.Sin(phase) + 0.5f * Mathf.Sin(phase * 1.7f + 1.3f)) * config.poseShakeDegrees; // มุมสั่นจากสองคลื่นผสม

            if (hips != null && leftUpperArm != null && rightUpperArm != null) // ท่ายืนหันเฉียง หมุนตัวให้ตรงกล้อง
            {
                Vector3 shoulders = Vector3.ProjectOnPlane(rightUpperArm.position - leftUpperArm.position, Vector3.up); // แนวไหล่
                if (shoulders.sqrMagnitude > 0.0001f) Rotate(hips, Vector3.up, Vector3.SignedAngle(shoulders, frameRight, Vector3.up)); // หมุนสะโพกให้ไหล่ขนานทิศขวา
            }

            float groundY = player != null ? player.transform.position.y : transform.position.y; // ความสูงพื้นของแอนิเมชัน
            float leftAnkle = leftFoot != null ? Mathf.Max(0f, leftFoot.position.y - groundY) : 0f; // ความสูงข้อเท้าซ้ายก่อนกางขา
            float rightAnkle = rightFoot != null ? Mathf.Max(0f, rightFoot.position.y - groundY) : 0f; // ความสูงข้อเท้าขวาก่อนกางขา

            Transform frontLeg = orbSide < 0f ? leftUpperLeg : rightUpperLeg; // ขาที่อยู่ฝั่งลูกบอล
            Transform backLeg = orbSide < 0f ? rightUpperLeg : leftUpperLeg; // ขาอีกข้าง
            Rotate(leftUpperLeg, frameForward, -config.poseLegSpreadDegrees * w); // กางขาซ้าย
            Rotate(rightUpperLeg, frameForward, config.poseLegSpreadDegrees * w); // กางขาขวา
            Rotate(frontLeg, frameRight, -config.poseLegStrideDegrees * w); // ขาหน้าก้าวไปหน้า
            Rotate(backLeg, frameRight, config.poseLegStrideDegrees * w); // ขาหลังถอยไปหลัง

            float heave = Mathf.Sin(poseTime * config.poseHeaveHz * 2f * Mathf.PI); // โยกช้าๆ แบบชักเย่อ
            float lean = config.poseLeanBackDegrees + heave * config.poseHeaveDegrees + yank * config.poseYankDegrees + shake; // มุมเอนรวม
            float maxLean = config.poseLeanBackDegrees + config.poseHeaveDegrees + config.poseYankDegrees; // มุมเอนสูงสุด
            pullAmount = maxLean > 0f ? Mathf.Clamp01((lean - (config.poseLeanBackDegrees - config.poseHeaveDegrees)) / (maxLean - (config.poseLeanBackDegrees - config.poseHeaveDegrees))) * w : 0f; // ดึงมากแค่ไหน 0-1

            bool feet = leftFoot != null && rightFoot != null; // มีเท้าทั้งสองไหม
            Vector3 leftFootPosition = feet ? leftFoot.position : Vector3.zero; // จำตำแหน่งเท้าซ้ายก่อนเอนตัว
            Vector3 rightFootPosition = feet ? rightFoot.position : Vector3.zero; // จำตำแหน่งเท้าขวาก่อนเอนตัว
            leftFootPosition.y = spotGroundY + leftAnkle; // วางเท้าซ้ายบนพื้นจริง
            rightFootPosition.y = spotGroundY + rightAnkle; // วางเท้าขวาบนพื้นจริง
            Quaternion leftFootRotation = feet ? leftFoot.rotation : Quaternion.identity; // ทิศเท้าซ้าย
            Quaternion rightFootRotation = feet ? rightFoot.rotation : Quaternion.identity; // ทิศเท้าขวา

            if (feet) // เข้าท่าเต็มแล้วล็อกเท้าไว้ ไม่ให้ขยับตามแอนิเมชัน
            {
                if (feetLocked) // ล็อกไว้แล้ว
                {
                    leftFootPosition = lockedLeftFoot; // ใช้ตำแหน่งที่ล็อก
                    rightFootPosition = lockedRightFoot; // ใช้ตำแหน่งที่ล็อก
                    leftFootRotation = lockedLeftFootRotation; // ใช้ทิศที่ล็อก
                    rightFootRotation = lockedRightFootRotation; // ใช้ทิศที่ล็อก
                }
                else if (poseWeight >= 1f) // เพิ่งเข้าท่าเต็ม
                {
                    feetLocked = true; // ล็อก
                    lockedLeftFoot = leftFootPosition; // จำตำแหน่งเท้าซ้าย
                    lockedRightFoot = rightFootPosition; // จำตำแหน่งเท้าขวา
                    lockedLeftFootRotation = leftFootRotation; // จำทิศเท้าซ้าย
                    lockedRightFootRotation = rightFootRotation; // จำทิศเท้าขวา
                }
            }

            float bodyShare = Mathf.Clamp01(config.poseBodyShare); // สัดส่วนการเอนทั้งตัวรอบข้อเท้า
            float side = orbSide * config.poseLeanSideDegrees * w; // มุมเอนข้างออกจากลูกบอล
            if (hips != null && feet) // เอนทั้งตัวรอบเท้า
            {
                Vector3 pivot = (leftFootPosition + rightFootPosition) * 0.5f; // จุดหมุนกลางเท้า
                Quaternion rock = Quaternion.AngleAxis(-lean * w * bodyShare, frameRight) // เอนหลัง
                                  * Quaternion.AngleAxis(side * bodyShare, frameForward); // คูณกับเอนข้าง
                hips.SetPositionAndRotation(pivot + rock * (hips.position - pivot), rock * hips.rotation); // หมุนสะโพกรอบจุดหมุน
            }
            else // ไม่มีเท้าหรือสะโพก
            {
                bodyShare = 0f; // งอหลังอย่างเดียว
            }
            float back = -lean * w * (1f - bodyShare) * 0.5f; // มุมงอหลังต่อกระดูกหนึ่งชิ้น
            float bend = side * (1f - bodyShare) * 0.5f; // มุมงอข้างต่อกระดูกหนึ่งชิ้น
            Rotate(spine, frameRight, back); // งอสันหลังไปหลัง
            Rotate(spine, frameForward, bend); // งอสันหลังด้านข้าง
            Rotate(chest, frameRight, back); // งออกไปหลัง
            Rotate(chest, frameForward, bend); // งออกด้านข้าง

            if (feet) // งอขาให้เท้ากลับไปที่เดิม เข่าชี้หน้า
            {
                hipSink = Mathf.Min(config.poseMaxHipSink, Mathf.Max(hipSink, // ลดสะโพกเท่าที่จำเป็น ลดลงอย่างเดียว ไม่เกินค่าสูงสุด
                    LegShortfall(leftUpperLeg, leftLowerLeg, leftFoot, leftFootPosition), // ขาซ้ายขาดเท่าไร
                    LegShortfall(rightUpperLeg, rightLowerLeg, rightFoot, rightFootPosition))); // ขาขวาขาดเท่าไร
                if (hipSink > 0f && hips != null) hips.position += Vector3.down * hipSink; // ลดสะโพก

                Vector3 leftGoal = ReachableFoot(leftUpperLeg, leftLowerLeg, leftFoot, leftFootPosition); // ตำแหน่งเท้าซ้ายที่ขาถึง
                Vector3 rightGoal = ReachableFoot(rightUpperLeg, rightLowerLeg, rightFoot, rightFootPosition); // ตำแหน่งเท้าขวาที่ขาถึง
                SolveLimb(leftUpperLeg, leftLowerLeg, leftFoot, leftGoal, frameForward - frameRight * 0.3f, 1f); // งอขาซ้าย
                SolveLimb(rightUpperLeg, rightLowerLeg, rightFoot, rightGoal, frameForward + frameRight * 0.3f, 1f); // งอขาขวา
                leftFoot.rotation = leftFootRotation; // เท้าซ้ายแบนเหมือนเดิม
                rightFoot.rotation = rightFootRotation; // เท้าขวาแบนเหมือนเดิม
            }
        }

        /// <summary>สะโพกต้องต่ำลงเท่าไรให้ขานี้ถึง <paramref name="goal"/> ที่ 96% ของความยาวเต็ม (0 ถ้าถึงแล้ว) ประมาณแนวตั้งอย่างเดียว</summary>
        private static float LegShortfall(Transform upper, Transform lower, Transform foot, Vector3 goal) // คำนวณระยะที่ขาขาด
        {
            if (upper == null || lower == null || foot == null) return 0f; // ไม่มีกระดูก
            float length = (lower.position - upper.position).magnitude + (foot.position - lower.position).magnitude; // ความยาวขา
            float reach = length * 0.96f; // ระยะที่ยื่นถึง
            Vector3 toGoal = goal - upper.position; // ทิศไปหาเป้า
            float horizontal = new Vector2(toGoal.x, toGoal.z).magnitude; // ระยะแนวนอน
            if (horizontal >= reach || toGoal.magnitude <= reach) return 0f; // ถึงแล้ว หรือไกลเกินแก้ด้วยการลดสะโพก
            float verticalAllowed = Mathf.Sqrt(reach * reach - horizontal * horizontal); // ระยะแนวตั้งที่ขาถึง
            return Mathf.Max(0f, -toGoal.y - verticalAllowed); // ส่วนที่ขาด
        }

        /// <summary>ตำแหน่งเท้าที่ล็อก เลื่อนแนวนอนเข้าหาสะโพก (ความสูงเดิม) เมื่อขาสั้นเกินไป เท้าจึงยังอยู่บนพื้น</summary>
        private static Vector3 ReachableFoot(Transform upper, Transform lower, Transform foot, Vector3 goal) // หาตำแหน่งเท้าที่ขาถึง
        {
            float reach = ((lower.position - upper.position).magnitude + (foot.position - lower.position).magnitude) * 0.98f; // ระยะที่ยื่นถึง
            Vector3 toGoal = goal - upper.position; // ทิศไปหาเป้า
            if (toGoal.magnitude <= reach) return goal; // ถึงอยู่แล้ว
            float horizontalMax = Mathf.Sqrt(Mathf.Max(0f, reach * reach - toGoal.y * toGoal.y)); // ระยะแนวนอนมากสุดที่ถึง
            Vector2 horizontal = new Vector2(toGoal.x, toGoal.z); // ทิศแนวนอน
            if (horizontal.sqrMagnitude < 0.000001f) return goal; // อยู่ใต้สะโพกพอดี
            horizontal = horizontal.normalized * horizontalMax; // หดให้พอดีระยะ
            return new Vector3(upper.position.x + horizontal.x, goal.y, upper.position.z + horizontal.y); // ตำแหน่งเท้าใหม่
        }

        /// <summary>ขวดยื่นออกจากอกไปทางลูกบอล เอียงให้ปากชี้ไปหา</summary>
        private void PlaceBottle() // วางขวด
        {
            Transform body = chest != null ? chest : spine; // กระดูกที่ใช้อ้างอิง
            Vector3 chestPosition = body != null ? body.position // ตำแหน่งอก
                : (player != null ? player.transform.position : transform.position) + Vector3.up * 0.9f; // ไม่มีกระดูกใช้ความสูงประมาณ
            Vector3 toOrb = orbPosition - chestPosition; // ทิศไปหาลูกบอล
            toOrb = toOrb.sqrMagnitude > 0.0001f ? toOrb.normalized : frameForward; // ทำเป็นเวกเตอร์หนึ่งหน่วย

            float reach = Mathf.Max(0f, config.bottleHoldDistance - pullAmount * config.poseBottlePull); // ระยะยื่นขวด ลดลงตอนดึง
            gripPosition = chestPosition + toOrb * reach + Vector3.down * config.bottleHoldDrop; // จุดจับขวด
            Quaternion tilt = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, toOrb), config.bottleTiltToOrb); // เอียงขวดเข้าหาลูกบอล
            Quaternion rotation = tilt * frameRotation * Quaternion.Euler(config.bottleLocalEuler); // ทิศขวดรวม
            Vector3 axis = rotation * Vector3.up; // แกนของขวด
            bottlePosition = gripPosition + axis * config.bottleGripHeight; // ตำแหน่งปากขวด
            if (heldBottle != null) heldBottle.SetPositionAndRotation(gripPosition - axis * config.bottleGripHeight, rotation); // วางขวด
        }

        /// <summary>ทุกครั้งที่เกจเพิ่ม (กดถูก) แซมกระตุกไปหลัง แล้วค่อยๆ จาง</summary>
        private void UpdateYank() // อัปเดตการกระตุก
        {
            yank = Mathf.Max(0f, yank - config.poseYankFade * Time.deltaTime * yank - 0.5f * Time.deltaTime); // ค่อยๆ ลดลง
            if (minigame == null || minigame.Gauge == null) return; // ไม่มีเกจ
            float g = minigame.Gauge.Normalized; // ค่าเกจตอนนี้
            if (g > lastGauge + 0.0001f) yank = 1f; // เกจเพิ่ม กระตุกเต็มที่
            lastGauge = g; // จำค่าเกจ
        }

        /// <summary>มือทั้งสองจับข้างขวด ศอกกางออกและชี้ลง</summary>
        private void ApplyArms() // ท่าแขน
        {
            float w = Mathf.SmoothStep(0f, 1f, poseWeight); // น้ำหนักท่าแบบนุ่ม
            Vector3 axis = heldBottle != null ? heldBottle.up : Vector3.up; // แกนขวด
            Vector3 side = Vector3.ProjectOnPlane(frameRight, axis); // ทิศข้างของขวด
            side = side.sqrMagnitude > 0.0001f ? side.normalized : frameRight; // ทำเป็นเวกเตอร์หนึ่งหน่วย
            SolveLimb(leftUpperArm, leftLowerArm, leftHand, gripPosition - side * config.bottleGripHalfWidth, // มือซ้ายจับข้างซ้ายขวด
                -frameRight * 0.7f + Vector3.down * 0.7f - frameForward * 0.2f, w); // ศอกซ้ายชี้ออกและลง
            SolveLimb(rightUpperArm, rightLowerArm, rightHand, gripPosition + side * config.bottleGripHalfWidth, // มือขวาจับข้างขวาขวด
                frameRight * 0.7f + Vector3.down * 0.7f - frameForward * 0.2f, w); // ศอกขวาชี้ออกและลง
        }

        /// <summary>
        /// IK สองข้อ: งอแขนขาให้ปลายถึง <paramref name="goal"/> (ผสมด้วย <paramref name="weight"/>) ข้อกลางงอไปทาง <paramref name="poleHint"/>
        /// </summary>
        private void SolveLimb(Transform upper, Transform lower, Transform hand, Vector3 goal, Vector3 poleHint, float weight) // แก้ IK สองข้อ
        {
            if (upper == null || lower == null || hand == null || weight <= 0f) return; // ไม่มีกระดูกหรือไม่มีน้ำหนัก
            Vector3 a = upper.position; // ข้อต้น
            Vector3 b = lower.position; // ข้อกลาง
            Vector3 c = hand.position; // ปลาย
            Vector3 target = Vector3.Lerp(c, goal, weight); // เป้าที่ผสมแล้ว
            float upperLength = (b - a).magnitude; // ความยาวท่อนบน
            float lowerLength = (c - b).magnitude; // ความยาวท่อนล่าง
            if (upperLength < 0.001f || lowerLength < 0.001f) return; // กระดูกสั้นเกินไป

            Vector3 toTarget = target - a; // ทิศไปหาเป้า
            float distance = Mathf.Clamp(toTarget.magnitude, 0.01f, (upperLength + lowerLength) * 0.999f); // ระยะที่ใช้ได้จริง
            Vector3 dir = toTarget.sqrMagnitude > 0.000001f ? toTarget.normalized : frameForward; // ทิศหนึ่งหน่วย
            Vector3 pole = Vector3.ProjectOnPlane(poleHint, dir); // ทิศที่ข้อกลางงอไป
            pole = pole.sqrMagnitude > 0.0001f ? pole.normalized : Vector3.down; // ทำเป็นเวกเตอร์หนึ่งหน่วย

            float cos = Mathf.Clamp((upperLength * upperLength + distance * distance - lowerLength * lowerLength) // กฎโคไซน์หามุมข้อต้น
                                    / (2f * upperLength * distance), -1f, 1f); // หารและจำกัดช่วง
            float sin = Mathf.Sqrt(1f - cos * cos); // ค่า sin ของมุมเดียวกัน
            Vector3 elbow = a + dir * upperLength * cos + pole * upperLength * sin; // ตำแหน่งข้อกลางใหม่

            upper.rotation = Quaternion.FromToRotation(b - a, elbow - a) * upper.rotation; // หมุนท่อนบนไปหาข้อกลางใหม่
            b = lower.position; // ตำแหน่งข้อกลางหลังหมุน
            c = hand.position; // ตำแหน่งปลายหลังหมุน
            lower.rotation = Quaternion.FromToRotation(c - b, a + dir * distance - b) * lower.rotation; // หมุนท่อนล่างไปหาเป้า
        }

        private static void Rotate(Transform bone, Vector3 worldAxis, float degrees) // หมุนกระดูกรอบแกนโลก
        {
            if (bone != null) bone.rotation = Quaternion.AngleAxis(degrees, worldAxis) * bone.rotation; // หมุนเพิ่ม
        }

        /// <summary>ขวดสั่นตามแซม ตัวปล่อยเส้นจึงตามปากขวด</summary>
        private void FollowBottleWithStreaks() // ย้ายตัวปล่อยเส้นตามขวด
        {
            if (finished) return; // จบแล้ว
            if (surroundStreaks != null) surroundStreaks.transform.position = bottlePosition; // เส้นรอบๆ ตามปากขวด
            if (orbStreaks != null) // มีเส้นจากลูกบอล
            {
                orbStreaks.transform.position = bottlePosition; // ตามปากขวด
                ParticleSystem.ShapeModule shape = orbStreaks.shape; // รูปทรงจุดปล่อย
                shape.position = orbPosition - bottlePosition; // จุดปล่อยอยู่ที่ลูกบอล
            }
        }

        /// <summary>
        /// ตั้งตัวปล่อยหนึ่งตัวให้ไหลเข้าขวด: อนุภาคเกิดบนผิวทรงกลมรัศมี <paramref name="radius"/> รอบ <paramref name="localCentre"/>
        /// (เทียบกับขวด) ถูกดึงเข้าขวดด้วยความเร็วแนวรัศมีติดลบ และหายไปประมาณตอนถึง
        /// </summary>
        private void SetupStreaks(ParticleSystem system, Vector3 localCentre, float radius, float rate, float lifetime, Color color) // ตั้งค่าเส้นดูด
        {
            if (system == null) return; // ไม่มีระบบอนุภาค
            system.transform.SetPositionAndRotation(bottlePosition, Quaternion.identity); // วางที่ปากขวด

            ParticleSystem.MainModule main = system.main; // ค่าหลัก
            main.startLifetime = lifetime * 0.95f; // อายุอนุภาค
            main.startSpeed = 0f; // ไม่มีความเร็วตั้งต้น
            main.startSize = config.streakWidth; // ขนาดเส้น
            main.startColor = color; // สีเส้น
            main.maxParticles = config.streakMaxParticles; // จำนวนสูงสุด
            main.simulationSpace = ParticleSystemSimulationSpace.Local; // เคลื่อนตามตัวปล่อย

            ParticleSystem.ShapeModule shape = system.shape; // รูปทรงจุดปล่อย
            shape.shapeType = ParticleSystemShapeType.Sphere; // ทรงกลม
            shape.radius = Mathf.Max(0.01f, radius); // รัศมี
            shape.radiusThickness = 0f; // ปล่อยจากผิวเท่านั้น
            shape.position = localCentre; // จุดศูนย์กลาง

            ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime; // ความเร็วตลอดอายุ
            velocity.enabled = true; // เปิดใช้
            velocity.space = ParticleSystemSimulationSpace.Local; // พิกัดของตัวปล่อย
            velocity.radial = new ParticleSystem.MinMaxCurve(-config.streakSpeed); // ดึงเข้าหาศูนย์กลาง

            ParticleSystem.EmissionModule emission = system.emission; // การปล่อย
            emission.enabled = true; // เปิดใช้
            emission.rateOverTime = rate; // จำนวนต่อวินาที

            system.Play(true); // เริ่มปล่อย
        }

        private void StopStreaks(bool clear) // หยุดเส้นดูด
        {
            ParticleSystemStopBehavior how = clear ? ParticleSystemStopBehavior.StopEmittingAndClear : ParticleSystemStopBehavior.StopEmitting; // ล้างทันทีหรือปล่อยให้หมดเอง
            if (surroundStreaks != null) surroundStreaks.Stop(true, how); // หยุดเส้นรอบๆ
            if (orbStreaks != null) orbStreaks.Stop(true, how); // หยุดเส้นจากลูกบอล
        }
    }
}
```

</details>

<details>
<summary><b>SuctionStrings.cs</b> (47 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ ScriptableObject และ Mathf

namespace WeatherForSale.Suction // กลุ่มโค้ดของมินิเกมดูดอากาศ
{
    /// <summary>
    /// ข้อความภาษาอังกฤษทั้งหมดของมินิเกมดูดอากาศ หน้า Weather Collected หน้า Complete และปุ่ม Next ตอนจบด่าน obby
    /// โค้ดจึงไม่มีข้อความ UI ฝังอยู่ (story-003)
    /// </summary>
    [CreateAssetMenu(fileName = "SuctionStrings", menuName = "Weather For Sale/Suction/Strings")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class SuctionStrings : ScriptableObject // ไฟล์ข้อความของมินิเกมดูด
    {
        [Header("Obby level complete")] // หัวข้อใน Inspector
        [Tooltip("Button on the Level Complete panel that continues the run.")] // คำอธิบายใน Inspector
        public string levelNextLabel = "Next"; // ป้ายปุ่มไปต่อตอนจบด่าน

        [Header("Suction minigame")] // หัวข้อใน Inspector
        [Tooltip("Gauge value. {0} = whole percent 0-100.")] // คำอธิบายใน Inspector
        public string gaugePercentFormat = "{0}%"; // รูปแบบตัวเลขเปอร์เซ็นต์บนเกจ
        [Tooltip("Big prompt at the lower left on PC only. {0} = the key.")] // คำอธิบายใน Inspector
        public string keyPromptFormat = "Press {0}!"; // ข้อความบอกปุ่มที่ต้องกดบน PC
        [Tooltip("Title at the top centre while collecting (PC and touch).")] // คำอธิบายใน Inspector
        public string collectTitle = "Collect the Weather!"; // หัวข้อตอนกำลังดูด
        [Tooltip("Label on the touch tap button.")] // คำอธิบายใน Inspector
        public string tapButtonLabel = "TAP!"; // ป้ายปุ่มแตะบนจอสัมผัส

        [Header("Weather Collected")] // หัวข้อใน Inspector
        public string weatherCollectedTitle = "Weather Collected!"; // หัวข้อเมื่อดูดสำเร็จ
        public string continueLabel = "Continue"; // ป้ายปุ่มไปต่อ

        [Header("Complete")] // หัวข้อใน Inspector
        public string stageCompleteTitle = "Stage Complete!"; // หัวข้อจบด่าน
        public string timeLabel = "Time"; // ป้ายเวลา
        [Tooltip("Total time. {0} = minutes, {1} = seconds.")] // คำอธิบายใน Inspector
        public string timeValueFormat = "{0:00}:{1:00}"; // รูปแบบเวลา นาที:วินาที
        public string keyItemLabel = "Shard"; // ป้ายของสำคัญ (เศษคริสตัล)
        [Tooltip("{0} = shards collected this run (0 or 1).")] // คำอธิบายใน Inspector
        public string keyItemValueFormat = "{0}/1"; // รูปแบบจำนวนเศษที่เก็บได้
        public string nextLabel = "Next"; // ป้ายปุ่มไปต่อ

        /// <summary>แปลง <paramref name="totalSeconds"/> เป็น mm:ss (ปัดลง)</summary>
        public string FormatTime(float totalSeconds) // จัดรูปแบบเวลา
        {
            int whole = Mathf.Max(0, Mathf.FloorToInt(totalSeconds)); // วินาทีเต็ม ไม่ติดลบ
            return string.Format(timeValueFormat, whole / 60, whole % 60); // แยกเป็นนาทีและวินาที
        }
    }
}
```

</details>


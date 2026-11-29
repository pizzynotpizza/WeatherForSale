# ร้านขายสภาพอากาศ (`Assets/Scripts/Shop`)

> ฉากร้านมุมมองบุคคลที่ 1: ลูกค้าเดินเข้า เล่าปัญหา ผู้เล่นเลือกแผนที่ (ผิดได้คำใบ้) ส่งขวด และจบวัน

**ไฟล์ในโฟลเดอร์นี้:** 17 script · 1,717 บรรทัด

## สารบัญ

1. [ตารางสรุป script](#ตารางสรุป-script)
2. [รายละเอียดแต่ละ script](#รายละเอียดแต่ละ-script)
3. [โค้ดทั้งหมด](#โค้ดทั้งหมด)

## ตารางสรุป script

| Script | ใช้ทำอะไรในเกม | ทำงานยังไง (ฟังก์ชันหลัก) | ค่าที่ตั้งได้ใน Inspector | บรรทัด |
|---|---|---|---|---|
| [AchievementBookPanel.cs](#achievementbookpanelcs) | สมุดความสำเร็จที่เปิดจากเคาน์เตอร์ แสดงความสำเร็จสี่อย่าง ถ้าไม่มี `IAchievementSource` ทุกช่องจะล็อกและเป็นสีจาง (story-002 ข้อ 6) | `SetSource`, `Open`, `Close` | `strings`, `root`, `titleText`, `rowLabels`, `rowLocks`, `closeButton`, `sourceBehaviour`, `unlockedColor` … | 92 |
| [CounterBottleVariants.cs](#counterbottlevariantscs) | ขวดที่เต็มบนเคาน์เตอร์: มีโมเดลแยกตามอากาศ (ฝน ลม แดด หิมะ) แสดงเฉพาะโมเดลของแผนที่ที่เพิ่งเล่น (`ShopSession.ChosenMapId`) ส่วน collider ที่ใช้คลิกอยู่บนตัวแม่ จึงส่งขวดได้เหมือนกันทุกแบบ | `Show` | `session`, `variants`, `fallback` | 40 |
| [CustomerController.cs](#customercontrollercs) | แสดงลูกค้าคนปัจจุบันที่เคาน์เตอร์และขยับด้วยสคริปต์ (โมเดลไม่มีกระดูก): เลื่อนเข้ามาจากถนน โยกตัวเบาๆ กระโดดดีใจตอนได้ขวด แล้วเลื่อนออกไป สร้างโมเดลจาก `CustomerData` ลูกค้าใหม่จึงต้องการแค่ข้อมูล ถ้าเปิด `ShopAudioSettings.reduceMotion` จะไม่เลื่อน/โยก/กระโดด | `Arrive`, `PlaceAtCounter`, `Hop`, `Leave`, `Clear` | `config`, `settings`, `standPoint`, `enterFrom`, `exitTo`, `faceCounterYaw`, `HasCustomer` | 181 |
| [CustomerData.cs](#customerdatacs) | ข้อมูลลูกค้าหนึ่งคน: ชื่อ โมเดล อากาศที่อยากได้ แผนที่ที่ขายอากาศนั้น และทุกประโยคที่พูด (ปัญหา คำใบ้สามระดับ คำขอบคุณ) เป็นข้อมูลล้วน ร้านไม่ฝังค่าเหล่านี้ในโค้ด |  | `displayName`, `prefab`, `weatherWord`, `correctMapId`, `HintTiers` | 42 |
| [CustomerRoster.cs](#customerrostercs) | รายชื่อลูกค้าเรียงตามลำดับที่มาในหนึ่งวัน ตัวที่ 0 มาก่อน (story-002 ข้อ 2 และ 7) | `Get`, `PickRandom` | `customers`, `Count` | 38 |
| [DialogBox.cs](#dialogboxcs) | กล่องข้อความด้านล่างจอ แสดง "ชื่อ: ประโยค" แบบพิมพ์ทีละตัว คลิก แตะ หรือกด Space ครั้งแรกจะแสดงประโยคเต็ม ครั้งต่อไป (ถ้าประโยคนั้นรอผู้เล่น) จะยิง `Advanced` ชื่อผู้พูดขึ้นทันที เฉพาะประโยคที่พิมพ์ทีละตัว (story-002 ข้อ 2) | `Show`, `Hide`, `CompleteLine`, `Advance`, `OnPointerClick` | `config`, `strings`, `root`, `bodyText`, `continueIndicator`, `IsVisible` | 129 |
| [HintSystem.cs](#hintsystemcs) | คำใบ้ของลูกค้าคนปัจจุบันแบ่งเป็นระดับ (กว้าง แคบ ชัด) เลือกแผนที่ผิดครั้งแรกใช้ระดับ 1 ครั้งที่สองระดับ 2 ครั้งที่สามขึ้นไประดับ 3 ในแต่ละระดับสุ่มแบบไม่ซ้ำจนกว่าจะใช้ครบ เป็น C# ล้วน (ส่งตัวสุ่มเข้ามาได้) จึงทดสอบได้โดยไม่ต้องมี scene (story-002 ข้อ 4) | `Begin`, `RegisterWrongChoice` | `LevelCount` | 58 |
| [MapCatalog.cs](#mapcatalogcs) | จุดหมายหนึ่งแห่งบนแผนที่ที่เคาน์เตอร์ | `Find` | `id`, `displayName`, `sceneName`, `bottleSprite`, `thumbnail`, `themeColour`, `maps`, `Count` | 55 |
| [MapSelectPanel.cs](#mapselectpanelcs) | แผนที่ที่เด้งขึ้นจากเคาน์เตอร์: ปุ่มรูปใหญ่หนึ่งปุ่มต่อแผนที่ใน `MapCatalog` และปุ่มปิด ไม่มีกล่องยืนยัน กดแล้วแจ้งทันที ตัวคุมร้านเป็นคนตัดสินว่าถูกหรือผิด (story-002 ข้อ 3-5) | `Open`, `Close`, `Choose` | `catalog`, `strings`, `root`, `titleText`, `mapButtons`, `mapImages`, `mapLabels`, `closeButton` … | 107 |
| [ShopAudioSettings.cs](#shopaudiosettingscs) | ค่าเสียงและความสบายตาที่ปรับจากเมนู Pause (story-002 ข้อ 6) ค่า All คุม `AudioListener.volume` ตั้งชื่อ ShopAudioSettings เพื่อไม่ชนกับ `UnityEngine.AudioSettings` | `ApplyMaster` | `reduceMotion`, `MasterLinear` | 35 |
| [ShopDebugInput.cs](#shopdebuginputcs) | ปุ่มลัดสำหรับทดสอบ: กด F9 เพื่อจำลองว่ากลับจากแผนที่พร้อมขวดที่เต็มแล้ว (`ShopSession.ReturnWithBottle` แล้ว `ShopFlowController.ResumeFromSession`) ทำงานเฉพาะใน Editor และ development build (story-002 ข้อ 7) | `SimulateReturnWithBottle` | `session`, `flow` | 35 |
| [ShopFlowController.cs](#shopflowcontrollercs) | ช่วงที่ร้านกำลังอยู่ | `ResumeFromSession`, `OpenMapPanel`, `ChooseMap`, `HandOverBottle`, `OpenAchievementBook`, `IsAllowed` | `roster`, `catalog`, `session`, `strings`, `customers`, `pointer`, `bottleOnCounter`, `dialog` … | 377 |
| [ShopPointerInput.cs](#shoppointerinputcs) | ของ 3D บนเคาน์เตอร์ที่ผู้เล่นคลิกหรือแตะได้ | `SetEnabled` | `id`, `collider`, `visual`, `viewCamera`, `config`, `targets`, `maxRayDistance`, `repeatGuardSeconds` | 178 |
| [ShopSession.cs](#shopsessioncs) | ตัวกลางที่อยู่รอดข้ามการเปลี่ยน scene: ลูกค้าคนไหน เลือกแผนที่ไหน กลับมาพร้อมขวดหรือยัง อ้างผ่าน field ใน Inspector (ไม่ใช่ singleton) ค่าระหว่างเล่นไม่ถูกบันทึกลงไฟล์ และรีเซ็ตเมื่อเริ่มเล่น (story-002) | `GetDailyCustomer`, `ResetSession`, `PrepareCustomerDay`, `RecordDeparture`, `SetRunLevel`, `AddRunSeconds`, `AddRunDeaths`, `MarkShardCollected`, `ReturnWithBottle`, `CompleteDelivery` | `RunLevelIndex`, `RunSeconds`, `RunDeaths`, `RunShardCollected`, `HasActiveRun`, `CustomerIndex`, `ChosenMapId`, `ReturnedWithBottle` | 130 |
| [ShopSkyMood.cs](#shopskymoodcs) | ท้องฟ้าของร้านตามเวลาของวันในโหมดเนื้อเรื่อง: เช้า กลางวัน บ่าย เย็น (ผ่านด่านหนึ่งครั้ง เวลาเดินหนึ่งช่วง) แล้วเป็นตะวันตกดินน้ำเงิน-ส้ม (แบบ CGI ฉากจบ) เมื่อจบวันและลุงจอห์นกลับมา ตั้งสีท้องฟ้าของกล้อง หมอก แสงรอบตัว และดวงอาทิตย์ตามลำดับลูกค้าใน `ShopSessio | `Apply` | `session`, `flow`, `viewCamera`, `sun`, `sunIntensities`, `sunsetTop`, `sunsetMiddle`, `sunsetHorizon` | 99 |
| [ShopStrings.cs](#shopstringscs) | ข้อความภาษาอังกฤษทั้งหมดบนหน้าจอร้าน โค้ดจึงไม่มีข้อความ UI ฝังอยู่ เกมเป็นภาษาอังกฤษอย่างเดียว ประโยคของลูกค้าอยู่ใน `CustomerData` (story-002) | `AchievementLabel` | `dialogSpeakerFormat`, `idlePrompt`, `deliverPrompt`, `mapPanelTitle`, `loadingLabel`, `pauseTitle`, `volumeAllLabel`, `volumeMusicLabel` … | 59 |
| [ShopUiConfig.cs](#shopuiconfigcs) | ค่าเวลาและการเคลื่อนไหวในร้านที่นักออกแบบปรับได้: ลูกค้าเลื่อน/โยก/กระโดด, ตัวพิมพ์ทีละตัว, เอฟเฟกต์ชี้ของที่กดได้, ขวดในหน้าโหลด และชื่อ scene หน้าแรก (story-002) |  | `hoverTint`, `titleSceneName` | 62 |

## รายละเอียดแต่ละ script

### AchievementBookPanel.cs

- **class `AchievementBookPanel`** — สมุดความสำเร็จที่เปิดจากเคาน์เตอร์ แสดงความสำเร็จสี่อย่าง ถ้าไม่มี `IAchievementSource` ทุกช่องจะล็อกและเป็นสีจาง (story-002 ข้อ 6)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `strings` | `ShopStrings` | - | ข้อความของร้าน |
| `root` | `GameObject` | - | ตัวแม่ของหน้าต่าง |
| `titleText` | `Text` | - | ข้อความหัวข้อ |
| `rowLabels` | `Text[]` | `Array.Empty<Text>()` | ป้ายชื่อของแต่ละแถว |
| `rowLocks` | `GameObject[]` | `Array.Empty<GameObject>()` | ไอคอนแม่กุญแจของแต่ละแถว |
| `closeButton` | `Button` | - | ปุ่มปิด |
| `sourceBehaviour` | `MonoBehaviour` | - | คอมโพเนนต์ที่ให้ข้อมูลความสำเร็จ |
| `unlockedColor` | `Color` | `new Color(0.33f, 0.2f, 0.12f)` | สีตัวอักษรเมื่อปลดล็อก |
| `lockedColor` | `Color` | `new Color(0.33f, 0.2f, 0.12f, 0.55f)` | สีจางเมื่อยังล็อก |
| `IsOpen` | `bool` | `> root != null && root.activeSelf` | สมุดเปิดอยู่ไหม |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตอนเริ่ม |
| `OnDestroy` | private | เลิกผูกปุ่มปิด |
| `SetSource` | public | ใส่ข้อมูลความสำเร็จ (story 005) ถ้า null ทุกอย่างจะล็อก |
| `Open` | public | เปิดสมุด |
| `Close` | public | ปิดสมุด |
| `ClearUiSelection` | private | กันไม่ให้ Space/Enter กดปุ่มที่ค้างซ้ำ (ชนกับ Space ของกล่องข้อความ) |
| `Refresh` | private | วาดรายการความสำเร็จใหม่ |

**เงื่อนไขที่ใช้ในการทำงาน**

- ใช้คอมโพเนนต์ที่ใส่ไว้เป็นแหล่งข้อมูล
- กดปุ่มปิดแล้วปิดสมุด
- ถ้าเปิดอยู่ให้วาดใหม่ทันที
- แสดงหน้าต่าง
- ซ่อนหน้าต่าง
- ยกเลิกการเลือกปุ่ม
- ตั้งหัวข้อ
- มีป้ายของแถวนี้
- ใส่ชื่อความสำเร็จ
- แสดงแม่กุญแจเมื่อยังล็อก

### CounterBottleVariants.cs

- **class `CounterBottleVariants`** — ขวดที่เต็มบนเคาน์เตอร์: มีโมเดลแยกตามอากาศ (ฝน ลม แดด หิมะ) แสดงเฉพาะโมเดลของแผนที่ที่เพิ่งเล่น (`ShopSession.ChosenMapId`) ส่วน collider ที่ใช้คลิกอยู่บนตัวแม่ จึงส่งขวดได้เหมือนกันทุกแบบ
- **struct `Variant`** — โมเดลขวดของแผนที่หนึ่ง

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `session` | `ShopSession` | - | ข้อมูลรอบเล่นเพื่อรู้แผนที่ที่เลือก |
| `variants` | `Variant[]` | `Array.Empty<Variant>()` | รายการโมเดลขวดทั้งหมด |
| `fallback` | `GameObject` | - | โมเดลสำรองเมื่อไม่มีแผนที่ตรง |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `OnEnable` | private | ตอนขวดโผล่ ให้แสดงโมเดลของแผนที่ที่เล่น |
| `Show` | public | แสดงเฉพาะโมเดลของ `mapId` (ถ้าไม่มีให้แสดงตัวสำรอง) |

**เงื่อนไขที่ใช้ในการทำงาน**

- ข้ามช่องที่ไม่มีโมเดล
- ไม่เจอเลยก็เปิดตัวสำรอง

### CustomerController.cs

- **class `CustomerController`** — แสดงลูกค้าคนปัจจุบันที่เคาน์เตอร์และขยับด้วยสคริปต์ (โมเดลไม่มีกระดูก): เลื่อนเข้ามาจากถนน โยกตัวเบาๆ กระโดดดีใจตอนได้ขวด แล้วเลื่อนออกไป สร้างโมเดลจาก `CustomerData` ลูกค้าใหม่จึงต้องการแค่ข้อมูล ถ้าเปิด `ShopAudioSettings.reduceMotion` จะไม่เลื่อน/โยก/กระโดด (story-002 ข้อ 2 และ 7)
- **enum `Motion`** — สถานะการเคลื่อนไหวของลูกค้า

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `config` | `ShopUiConfig` | - | ค่าเวลาและการเคลื่อนไหว |
| `settings` | `ShopAudioSettings` | - | ค่าตั้งเพื่อเช็ค reduce motion |
| `standPoint` | `Transform` | - | จุดที่ลูกค้ายืน |
| `enterFrom` | `Transform` | - | จุดที่ลูกค้าเลื่อนเข้ามา |
| `exitTo` | `Transform` | - | จุดที่ลูกค้าเลื่อนออกไป |
| `faceCounterYaw` | `float` | `180f` | มุมหันหน้าเข้าหาผู้เล่น |
| `HasCustomer` | `bool` | `> current != null` | มีลูกค้าอยู่ไหม |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `Arrived` — ยิงเมื่อลูกค้าเลื่อนเข้ามาถึงแล้ว
- `HopFinished` — ยิงเมื่อกระโดดดีใจจบ
- `Left` — ยิงเมื่อลูกค้าเลื่อนออกและถูกลบแล้ว

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Arrive` | public | สร้างโมเดลของ `data` ด้านข้างแล้วเลื่อนมาที่เคาน์เตอร์ |
| `PlaceAtCounter` | public | สร้างโมเดลของ `data` ยืนที่เคาน์เตอร์เลย (ตอนกลับมาพร้อมขวด) |
| `Hop` | public | เล่นท่ากระโดดดีใจ แล้วยิง `HopFinished` |
| `Leave` | public | เลื่อนลูกค้าออกไป ลบโมเดล แล้วยิง `Left` |
| `Clear` | public | ลบลูกค้าปัจจุบันทันทีโดยไม่ยิงเหตุการณ์ |
| `Spawn` | private | สร้างโมเดลลูกค้า |
| `Run` | private | เริ่มการเคลื่อนไหวใหม่แทนอันเก่า |
| `Update` | private | โยกตัวเบาๆ ตอนยืนรอ |
| `SlideRoutine` | private | เลื่อนลูกค้าจากจุดหนึ่งไปอีกจุด |
| `HopRoutine` | private | กระโดดดีใจ |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่ต้องเลื่อน
- ไม่มีลูกค้าหรือลดการเคลื่อนไหว
- หยุดการเคลื่อนไหวที่ค้าง
- ลบโมเดล
- มี prefab ให้ใช้
- หยุดอันเก่า
- โยกเฉพาะตอนยืน
- จนกว่าจะครบเวลา
- ย้ายตำแหน่ง
- กำลังออก
- วางให้ตรงจุดยืน
- จบแล้วให้อยู่ที่พื้น
- ยกตัวลูกค้า

### CustomerData.cs

- **class `CustomerData`** — ข้อมูลลูกค้าหนึ่งคน: ชื่อ โมเดล อากาศที่อยากได้ แผนที่ที่ขายอากาศนั้น และทุกประโยคที่พูด (ปัญหา คำใบ้สามระดับ คำขอบคุณ) เป็นข้อมูลล้วน ร้านไม่ฝังค่าเหล่านี้ในโค้ด

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `displayName` | `string` | `"Customer"` | ชื่อที่แสดงในกล่องข้อความ |
| `prefab` | `GameObject` | - | โมเดลของลูกค้า |
| `weatherWord` | `string` | `"rain"` | อากาศที่ลูกค้าต้องการ |
| `correctMapId` | `string` | `"rainforest"` | แผนที่ที่ถูกต้องสำหรับลูกค้าคนนี้ |
| `HintTiers` | `string[][]` | `> new[] { hintsVague, hintsNarrow, hints` | รวมคำใบ้ทั้งสามระดับ |

### CustomerRoster.cs

- **class `CustomerRoster`** — รายชื่อลูกค้าเรียงตามลำดับที่มาในหนึ่งวัน ตัวที่ 0 มาก่อน (story-002 ข้อ 2 และ 7)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `customers` | `CustomerData[]` | `Array.Empty<CustomerData>()` | ลูกค้าเรียงตามลำดับที่มา |
| `Count` | `int` | `> customers?.Length ?? 0` | นับลูกค้า ถ้าไม่มีรายการให้เป็น 0 |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Get` | public | คืนลูกค้าที่ตำแหน่ง `index` หรือ null ถ้าเกินช่วง |
| `PickRandom` | public | เลือกจำนวนลูกค้าสุ่มแบบไม่ซ้ำสำหรับหนึ่งวัน |

**เงื่อนไขที่ใช้ในการทำงาน**

- คัดลอกรายชื่อ

### DialogBox.cs

- **class `DialogBox`** — กล่องข้อความด้านล่างจอ แสดง "ชื่อ: ประโยค" แบบพิมพ์ทีละตัว คลิก แตะ หรือกด Space ครั้งแรกจะแสดงประโยคเต็ม ครั้งต่อไป (ถ้าประโยคนั้นรอผู้เล่น) จะยิง `Advanced` ชื่อผู้พูดขึ้นทันที เฉพาะประโยคที่พิมพ์ทีละตัว (story-002 ข้อ 2)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `config` | `ShopUiConfig` | - | ค่าตั้ง UI (ความเร็วพิมพ์) |
| `strings` | `ShopStrings` | - | ข้อความของร้าน |
| `root` | `GameObject` | - | ตัวแม่ของกล่อง |
| `bodyText` | `Text` | - | ข้อความในกล่อง |
| `continueIndicator` | `GameObject` | - | ลูกศรบอกว่ากดไปต่อได้ |
| `IsVisible` | `bool` | `> root != null && root.activeSelf` | กล่องแสดงอยู่ไหม |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `LineCompleted` — ยิงเมื่อประโยคปัจจุบันแสดงครบแล้ว
- `Advanced` — ยิงเมื่อผู้เล่นกดไปต่อหลังประโยคที่รอผู้เล่นแสดงครบ

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ซ่อนลูกศรตอนเริ่ม |
| `Show` | public | แสดง `text` ที่พูดโดย `speaker` ถ้า `waitForPlayer` เป็น true จะมีลูกศรตอนจบ และคลิก/แตะ/Space ครั้งต่อไปจะยิง `Advanced` |
| `Hide` | public | ซ่อนกล่อง |
| `CompleteLine` | public | แสดงประโยคที่เหลือทันที (ไม่ทำอะไรถ้าครบแล้ว) |
| `Advance` | public | เหมือนคลิกกล่อง: พิมพ์ให้จบ หรือไปต่อถ้ากำลังรอ |
| `OnPointerClick` | public | คลิกหรือแตะบนกล่อง (ผ่าน Input System UI module) |
| `Update` | private | ทำงานทุกเฟรม |
| `Refresh` | private | วาดข้อความในกล่อง |

**เงื่อนไขที่ใช้ในการทำงาน**

- เสียงพูดสั้นๆ ของตัวละคร
- แสดงกล่อง
- ซ่อนลูกศรระหว่างพิมพ์
- ไม่มีเอฟเฟกต์พิมพ์ก็แสดงเต็มเลย
- ซ่อนกล่อง
- พิมพ์จบแล้ว
- แสดงลูกศรถ้ารอผู้เล่น
- กล่องไม่ได้แสดง
- ยังพิมพ์ไม่จบ
- ประโยคนี้ไม่ต้องรอผู้เล่น
- ซ่อนลูกศร
- กล่องไม่แสดงก็ไม่ทำ
- กด Space และไม่ได้ถูกบล็อก
- ยังไม่ถึงตัวถัดไป
- ครบแล้วก็จบการพิมพ์
- ไม่มีช่องข้อความ

### HintSystem.cs

- **class `HintSystem`** — คำใบ้ของลูกค้าคนปัจจุบันแบ่งเป็นระดับ (กว้าง แคบ ชัด) เลือกแผนที่ผิดครั้งแรกใช้ระดับ 1 ครั้งที่สองระดับ 2 ครั้งที่สามขึ้นไประดับ 3 ในแต่ละระดับสุ่มแบบไม่ซ้ำจนกว่าจะใช้ครบ เป็น C# ล้วน (ส่งตัวสุ่มเข้ามาได้) จึงทดสอบได้โดยไม่ต้องมี scene (story-002 ข้อ 4)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `LevelCount` | `int` | `> tiers.Length` | นับระดับคำใบ้ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Begin` | public | เริ่มใหม่สำหรับลูกค้าคนใหม่ด้วย `hintTiers` (กว้างไปชัด) |
| `RegisterWrongChoice` | public | บันทึกการเลือกผิดหนึ่งครั้งและคืนคำใบ้ที่จะแสดง หรือ null ถ้าลูกค้าไม่มีคำใบ้ |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่มีคำใบ้เลย
- ระดับนี้ว่าง
- ใช้ครบแล้วหรือยังไม่เคยเริ่ม

### MapCatalog.cs

- **class `MapEntry`** — จุดหมายหนึ่งแห่งบนแผนที่ที่เคาน์เตอร์
- **class `MapCatalog`** — แผนที่สี่แผ่นที่ผู้เล่นเลือกได้ที่เคาน์เตอร์ และค่าปรับของหน้าโหลด (story-002 ข้อ 3-5)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `id` | `string` | `""` | id ของแผนที่ที่ลูกค้าอ้างถึง |
| `displayName` | `string` | `""` | ชื่อแผนที่ที่แสดงให้ผู้เล่น |
| `sceneName` | `string` | `""` | ชื่อ scene ด่านของแผนที่นี้ |
| `bottleSprite` | `Sprite` | - | รูปขวดในหน้าโหลด |
| `thumbnail` | `Sprite` | - | รูปบนปุ่มเลือกแผนที่ |
| `themeColour` | `Color` | `Color.white` | สีประจำอากาศของแผนที่ |
| `maps` | `MapEntry[]` | `Array.Empty<MapEntry>()` | แผนที่เรียงตามปุ่ม |
| `Count` | `int` | `> maps?.Length ?? 0` | นับแผนที่ ถ้าไม่มีเป็น 0 |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Find` | public | คืนแผนที่ที่มี `id` หรือ null ถ้าไม่มี |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่มีข้อมูลให้ค้น
- เจอแผนที่ที่ id ตรง

### MapSelectPanel.cs

- **class `MapSelectPanel`** — แผนที่ที่เด้งขึ้นจากเคาน์เตอร์: ปุ่มรูปใหญ่หนึ่งปุ่มต่อแผนที่ใน `MapCatalog` และปุ่มปิด ไม่มีกล่องยืนยัน กดแล้วแจ้งทันที ตัวคุมร้านเป็นคนตัดสินว่าถูกหรือผิด (story-002 ข้อ 3-5)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `catalog` | `MapCatalog` | - | รายการแผนที่ |
| `strings` | `ShopStrings` | - | ข้อความของร้าน |
| `root` | `GameObject` | - | ตัวแม่ของหน้าต่าง |
| `titleText` | `Text` | - | ข้อความหัวข้อ |
| `mapButtons` | `Button[]` | `Array.Empty<Button>()` | ปุ่มของแต่ละแผนที่ |
| `mapImages` | `Image[]` | `Array.Empty<Image>()` | รูปบนแต่ละปุ่ม |
| `mapLabels` | `Text[]` | `Array.Empty<Text>()` | ชื่อใต้แต่ละปุ่ม |
| `closeButton` | `Button` | - | ปุ่มปิด |
| `IsOpen` | `bool` | `> root != null && root.activeSelf` | หน้าต่างเปิดอยู่ไหม |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `MapChosen` — ยิงเมื่อผู้เล่นกดแผนที่ หน้าต่างยังเปิดอยู่ ตัวคุมร้านเป็นคนปิด
- `CloseRequested` — ยิงเมื่อผู้เล่นกดปุ่มปิด

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตอนเริ่ม |
| `OnDestroy` | private | ตอนถูกทำลาย |
| `Open` | public | แสดงหน้าต่าง |
| `Close` | public | ซ่อนหน้าต่าง |
| `Choose` | public | เหมือนกดแผนที่ที่มี `mapId` (ใช้กับเทสและเครื่องมือ) |
| `Refresh` | private | วาดปุ่มแผนที่ใหม่ |
| `OnMapPressed` | private | ผู้เล่นกดปุ่มแผนที่ |
| `ClearUiSelection` | private | กันไม่ให้ Space/Enter กดปุ่มที่ค้างซ้ำ (ชนกับ Space ของกล่องข้อความ) |
| `OnClosePressed` | private | แจ้งว่าผู้เล่นกดปิด |

**เงื่อนไขที่ใช้ในการทำงาน**

- ข้ามช่องว่าง
- ผูกปุ่มปิด
- เลิกผูกปุ่มแผนที่
- เลิกผูกปุ่มปิด
- แสดงหน้าต่าง
- ซ่อนหน้าต่าง
- เจอแล้วแจ้งว่าเลือก
- ตั้งหัวข้อ
- ไม่มีรายการแผนที่
- ซ่อนปุ่มที่ไม่มีแผนที่
- ไม่มีแผนที่ ข้าม
- ใส่รูปแผนที่
- ใส่ชื่อแผนที่
- ปิดอยู่หรือปุ่มเกินรายการ
- ยกเลิกการเลือกปุ่ม

### ShopAudioSettings.cs

- **class `ShopAudioSettings`** — ค่าเสียงและความสบายตาที่ปรับจากเมนู Pause (story-002 ข้อ 6) ค่า All คุม `AudioListener.volume` ตั้งชื่อ ShopAudioSettings เพื่อไม่ชนกับ `UnityEngine.AudioSettings`

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `reduceMotion` | `bool` | - | ปิดการขยับตกแต่งสำหรับคนที่เวียนหัว |
| `MasterLinear` | `float` | `> Mathf.Clamp01(masterVolume / 100f)` | แปลง 0-100 เป็น 0-1 |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `OnEnable` | private | ตอน asset ถูกโหลด |
| `ApplyMaster` | public | ส่งความดังรวมไปที่ตัวฟังเสียง |

### ShopDebugInput.cs

- **class `ShopDebugInput`** — ปุ่มลัดสำหรับทดสอบ: กด F9 เพื่อจำลองว่ากลับจากแผนที่พร้อมขวดที่เต็มแล้ว (`ShopSession.ReturnWithBottle` แล้ว `ShopFlowController.ResumeFromSession`) ทำงานเฉพาะใน Editor และ development build (story-002 ข้อ 7)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `session` | `ShopSession` | - | ข้อมูลการเล่นรอบนี้ |
| `flow` | `ShopFlowController` | - | ตัวควบคุมลำดับในร้าน |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Update` | private | เช็คปุ่มทุกเฟรม |
| `SimulateReturnWithBottle` | public | ตั้งว่ากลับมาพร้อมขวดแล้วสร้างร้านใหม่จากข้อมูลนั้น |

**เงื่อนไขที่ใช้ในการทำงาน**

- กด F9 แล้วจำลองการกลับมาพร้อมขวด
- ไม่มีข้อมูลอ้างอิงก็ไม่ทำ
- กำลังโหลด scene อยู่ ยกเลิกไม่ได้ จึงข้ามไป

### ShopFlowController.cs

- **enum `ShopState`** — ช่วงที่ร้านกำลังอยู่
- **class `ShopFlowController`** — คุมร้านมุมมองบุคคลที่หนึ่ง: ลูกค้ามาเล่าปัญหา ผู้เล่นกดกระดานแผนที่ เลือกผิดได้คำใบ้ถัดไป เลือกถูกขึ้นหน้าโหลดแล้วไปแผนที่ กลับมาพร้อมขวด (`ShopSession.ReturnedWithBottle`) ก็ส่งให้ลูกค้าก่อนคนถัดไปมา หลังลูกค้าคนสุดท้ายจะจบวัน การเปลี่ยนสถานะทำได้ตาม `Allowed` เท่านั้น มีแค่ `ResumeFromSession` ที่กระโดดไป Arriving, Delivering หรือ EndOfDay ได้จากทุกสถานะ (story-002)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `roster` | `CustomerRoster` | - | รายชื่อลูกค้าของวัน |
| `catalog` | `MapCatalog` | - | รายการแผนที่ |
| `session` | `ShopSession` | - | ข้อมูลรอบเล่น |
| `strings` | `ShopStrings` | - | ข้อความของร้าน |
| `customers` | `CustomerController` | - | ตัวคุมลูกค้า |
| `pointer` | `ShopPointerInput` | - | ตัวรับการคลิกของบนเคาน์เตอร์ |
| `bottleOnCounter` | `GameObject` | - | ขวดบนเคาน์เตอร์ |
| `dialog` | `DialogBox` | - | กล่องข้อความ |
| `mapPanel` | `MapSelectPanel` | - | หน้าต่างเลือกแผนที่ |
| `loadingScreen` | `LoadingScreen` | - | หน้าโหลด |
| `achievementBook` | `AchievementBookPanel` | - | สมุดความสำเร็จ |
| `progress` | `WeatherForSale.Progress.ProgressService` | - | ระบบเซฟความคืบหน้า |
| `pauseMenu` | `PauseMenu` | - | เมนูหยุดเกม |
| `promptText` | `Text` | - | ข้อความแนะนำด้านบน |
| `endOfDayPanel` | `GameObject` | - | หน้าต่างจบวันสำรอง |
| `endOfDayTitle` | `Text` | - | หัวข้อจบวัน |
| `endOfDayBody` | `Text` | - | ข้อความจบวัน |
| `CurrentCustomer` | `CustomerData` | `> session != null ? session.GetDailyCust` | ลูกค้าปัจจุบัน |
| `HintLevel` | `int` | `> hints.Level` | ระดับคำใบ้ |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `DayEnded` — ยิงเมื่อบริการลูกค้าครบทุกคนในวัน (ขึ้นจบวัน)

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `OnEnable` | private | เริ่มฟังเหตุการณ์ทั้งหมด |
| `OnDisable` | private | เลิกฟังเหตุการณ์ทั้งหมด |
| `Start` | private | ตอนเริ่ม scene |
| `Update` | private | อัปเดตว่าอะไรกดได้ทุกเฟรม |
| `ResumeFromSession` | public | สร้างร้านใหม่จาก `ShopSession`: จบวันถ้าบริการครบ วางขวดถ้ากลับมาพร้อมขวด ไม่อย่างนั้นลูกค้าคนปัจจุบันเดินเข้ามา เรียกตอนเริ่ม scene และปุ่ม F9 |
| `OpenMapPanel` | public | เหมือนกดกระดานแผนที่ (ใช้กับเครื่องมือและภาพหน้าจอ) |
| `ChooseMap` | public | เหมือนกดแผนที่ `mapId` ในหน้าต่างที่เปิดอยู่ |
| `HandOverBottle` | public | เหมือนคลิกขวดบนเคาน์เตอร์ |
| `OpenAchievementBook` | public | เปิดสมุดความสำเร็จ (เหมือนคลิกบนเคาน์เตอร์) |
| `OnPropClicked` | private | เมื่อคลิกของบนเคาน์เตอร์ |
| `OnCustomerArrived` | private | ลูกค้ามาถึงเคาน์เตอร์ |
| `OnLineCompleted` | private | ประโยคพิมพ์จบ |
| `OnMapChosen` | private | ผู้เล่นเลือกแผนที่ |
| `OnMapPanelClosed` | private | ผู้เล่นปิดหน้าต่างแผนที่ |
| `OnLoadFailed` | private | โหลด scene ไม่สำเร็จ |
| `OnDialogAdvanced` | private | ผู้เล่นอ่านคำขอบคุณจบ |
| `OnHopFinished` | private | ลูกค้ากระโดดเสร็จ |
| `TryLeave` | private | ให้ลูกค้าออกเมื่อทั้งกระโดดและขอบคุณเสร็จ |
| `OnCustomerLeft` | private | ลูกค้าออกไปแล้ว |
| `ShowEndOfDay` | private | แสดงจบวัน |
| `SetHidden` | private | ซ่อนหรือแสดงด้วยความโปร่งใส |
| `SetPrompt` | private | ตั้งข้อความแนะนำด้านบน |
| `TrySetState` | private | เปลี่ยนสถานะถ้าตารางอนุญาต |
| `ForceState` | private | บังคับเปลี่ยนสถานะโดยไม่เช็คตาราง |
| `IsAllowed` | public | true เมื่อตารางอนุญาตให้เปลี่ยนจาก `from` ไป `to` |

**เงื่อนไขที่ใช้ในการทำงาน**

- มีตัวคุมลูกค้า
- คลิกของบนเคาน์เตอร์
- มีกล่องข้อความ
- มีหน้าต่างแผนที่
- โหลดไม่สำเร็จ
- เลิกฟังการคลิก
- เลิกฟังโหลดล้มเหลว
- ใส่หัวข้อจบวัน
- ใส่ข้อความจบวัน
- ให้สมุดอ่านข้อมูลจากเซฟ
- สุ่มลูกค้า 4 คนแบบไม่ซ้ำหนึ่งครั้งต่อวัน โดย roster ปัจจุบันมี 4 คนจึงได้มาครบทุกคนในลำดับสุ่ม
- บล็อก Space ตอนมีหน้าต่างทับ
- ไม่มีตัวรับคลิก
- ปิดแผนที่
- ซ่อนหน้าโหลด
- ซ่อนหน้าจบวัน
- ซ่อนขวด
- ซ่อนกล่องข้อความ
- ไม่มีลูกค้าแล้ว
- กลับมาพร้อมขวด
- แสดงขวด
- เปิดได้แค่ตอนรอหรือพูด
- แสดงประโยคให้จบก่อน
- เปลี่ยนสถานะไม่ได้
- ยังไม่เปิดก็เปิดก่อน
- … และอีก 25 เงื่อนไข (ดูในโค้ดด้านล่าง)

### ShopPointerInput.cs

- **enum `ShopClickTarget`** — ของ 3D บนเคาน์เตอร์ที่ผู้เล่นคลิกหรือแตะได้
- **class `ShopPointerInput`** — เลือกของ 3D บนเคาน์เตอร์ด้วยเมาส์และการแตะผ่าน `Pointer.current` และ raycast ฟิสิกส์ ไม่สนตอนชี้บน UI คลิกนับตอนปล่อยบนของชิ้นเดียวกับที่กด ของที่ชี้ (เมาส์) หรือกดอยู่ (จอสัมผัส) จะขยายเล็กน้อยและสีอุ่นขึ้น ตัวคุมร้านเป็นคนเลือกว่าของไหนกดได้ (story-002 ข้อ 3, 7, 9)
- **class `Target`** — ของที่กดได้หนึ่งชิ้น: collider และส่วนที่แสดงเอฟเฟกต์ชี้

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `id` | `ShopClickTarget` | - | ชนิดของ |
| `collider` | `Collider` | - | collider สำหรับตรวจการชี้ |
| `visual` | `Transform` | - | ส่วนที่ขยายและเปลี่ยนสี |
| `viewCamera` | `Camera` | - | กล้องที่ใช้ยิงรังสี |
| `config` | `ShopUiConfig` | - | ค่าตั้งเอฟเฟกต์ชี้ |
| `targets` | `Target[]` | `Array.Empty<Target>()` | ของที่กดได้ทั้งหมด |
| `maxRayDistance` | `float` | `30f` | ระยะรังสีไกลสุด |
| `repeatGuardSeconds` | `float` | `0.25f` | กันคลิกซ้ำในเวลาสั้นๆ |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `Clicked` — ยิงเมื่อคลิกหรือแตะของที่กดได้

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตอนเริ่ม เก็บขนาดและสีเดิม |
| `SetEnabled` | public | เปิดหรือปิดการคลิก (และเอฟเฟกต์ชี้) ของของหนึ่งชิ้น |
| `Update` | private | ตรวจตัวชี้ทุกเฟรม |
| `RaycastTarget` | private | ยิงรังสีหาของที่กดได้ |
| `IsOverUi` | private | ตัวชี้อยู่บน UI ไหม |
| `ApplyHighlight` | private | วาดเอฟเฟกต์ขยายและสี |

**เงื่อนไขที่ใช้ในการทำงาน**

- ข้ามช่องว่าง
- ไม่ได้ใส่ visual ใช้ตัวของ collider
- ไม่มีอะไรให้แสดงเอฟเฟกต์
- ตั้งค่าของที่ชนิดตรง
- มีตัวชี้และกล้อง
- ไม่อยู่บน UI ค่อยยิงรังสีหาของ
- เริ่มกด จำของที่กด
- ปล่อยนิ้ว/ปุ่ม
- ปล่อยบนของเดิมที่กดได้
- จอสัมผัสไม่มีการชี้ ไฮไลต์เฉพาะตอนนิ้วแตะอยู่
- ข้ามของที่ไม่มีภาพ
- ถึงเป้าแล้ว ไม่ต้องทำ
- ไม่ชนอะไร
- ชนของที่กดได้
- ไม่มีระบบ UI
- ยังไม่มีข้อมูล หรือ EventSystem เปลี่ยน
- ถูกลบไปแล้ว
- ไม่ไฮไลต์แล้ว

### ShopSession.cs

- **class `ShopSession`** — ตัวกลางที่อยู่รอดข้ามการเปลี่ยน scene: ลูกค้าคนไหน เลือกแผนที่ไหน กลับมาพร้อมขวดหรือยัง อ้างผ่าน field ใน Inspector (ไม่ใช่ singleton) ค่าระหว่างเล่นไม่ถูกบันทึกลงไฟล์ และรีเซ็ตเมื่อเริ่มเล่น (story-002)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `RunLevelIndex` | `int` | `> runLevelIndex` | อ่านด่านปัจจุบัน |
| `RunSeconds` | `float` | `> runSeconds` | อ่านเวลารวม |
| `RunDeaths` | `int` | `> runDeaths` | อ่านจำนวนการตาย |
| `RunShardCollected` | `bool` | `> runShardCollected` | อ่านว่าเก็บเศษแล้วไหม |
| `HasActiveRun` | `bool` | `> !string.IsNullOrEmpty(chosenMapId)` | มีรอบที่กำลังเล่นอยู่ไหม |
| `CustomerIndex` | `int` | `> customerIndex` | อ่านลำดับลูกค้า |
| `ChosenMapId` | `string` | `> chosenMapId` | อ่านแผนที่ที่เลือก |
| `ReturnedWithBottle` | `bool` | `> returnedWithBottle` | อ่านว่ากลับมาพร้อมขวดไหม |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `GetDailyCustomer` | public | ลูกค้าคนที่ index ของวันนี้ |
| `OnEnable` | private | ตอน asset ถูกโหลด |
| `OnDisable` | private | ตอน asset ถูกปิด |
| `OnPlayModeStateChanged` | private | รองรับการเข้า Play Mode แบบไม่ reload domain |
| `ResetSession` | public | กลับไปเริ่มวัน: ลูกค้าคนแรก ไม่มีแผนที่ ไม่มีขวด |
| `PrepareCustomerDay` | public | สุ่มลูกค้าของวันนี้ (ครั้งเดียวต่อรอบ) |
| `RecordDeparture` | public | บันทึกแผนที่ที่ถูกต้องก่อนโหลด scene แผนที่ และเริ่มรอบใหม่ |
| `SetRunLevel` | public | บอกว่ากำลังเล่นด่าน obby ที่เท่าไร (เริ่มที่ 1) 0 = ไม่ได้อยู่ในด่าน |
| `AddRunSeconds` | public | เพิ่มวินาทีที่ใช้เข้ายอดรวม (ค่าติดลบไม่นับ) |
| `AddRunDeaths` | public | เพิ่มจำนวนการตายเข้ายอดรวม (ค่าติดลบไม่นับ) |
| `MarkShardCollected` | public | บันทึกว่าเก็บเศษคริสตัลของรอบนี้แล้ว (GameLoopController เรียก) |
| `ResetRun` | private | ล้างข้อมูลของรอบ |
| `ReturnWithBottle` | public | เรียกเมื่อผู้เล่นจบแผนที่พร้อมขวดที่เต็ม ก่อนโหลด scene ร้าน แล้วร้านจะวางขวดบนเคาน์เตอร์ |
| `CompleteDelivery` | public | ส่งขวดแล้ว: ไปลูกค้าคนถัดไป |

**เงื่อนไขที่ใช้ในการทำงาน**

- กำลังจะเริ่มเล่น รีเซ็ตค่า
- ยังไม่ได้สุ่มก็สุ่มจากรายชื่อ

### ShopSkyMood.cs

- **class `ShopSkyMood`** — ท้องฟ้าของร้านตามเวลาของวันในโหมดเนื้อเรื่อง: เช้า กลางวัน บ่าย เย็น (ผ่านด่านหนึ่งครั้ง เวลาเดินหนึ่งช่วง) แล้วเป็นตะวันตกดินน้ำเงิน-ส้ม (แบบ CGI ฉากจบ) เมื่อจบวันและลุงจอห์นกลับมา ตั้งสีท้องฟ้าของกล้อง หมอก แสงรอบตัว และดวงอาทิตย์ตามลำดับลูกค้าใน `ShopSession` (story-006)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `session` | `ShopSession` | - | ข้อมูลรอบเล่นเพื่อรู้ลำดับลูกค้า |
| `flow` | `ShopFlowController` | - | ตัวคุมร้านเพื่อฟังเหตุการณ์จบวัน |
| `viewCamera` | `Camera` | - | กล้องที่จะเปลี่ยนสีพื้นหลัง |
| `sun` | `Light` | - | แสงดวงอาทิตย์ |
| `sunIntensities` | `float[]` | `{ 0.95f, 1.25f, 1.1f, 0.8f, 0.75f }` | ความสว่างดวงอาทิตย์แต่ละช่วง |
| `sunsetTop` | `Color` | `new Color(0.12f, 0.20f, 0.48f)` | ฟ้าด้านบน น้ำเงิน |
| `sunsetMiddle` | `Color` | `new Color(0.94f, 0.40f, 0.55f)` | กลางฟ้า ชมพู |
| `sunsetHorizon` | `Color` | `new Color(1.00f, 0.88f, 0.38f)` | ขอบฟ้า เหลืองเด่นแบบตะวันตกดิน |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `OnEnable` | private | เริ่มฟังเหตุการณ์จบวัน |
| `OnDisable` | private | เลิกฟังเหตุการณ์จบวัน |
| `Start` | private | ตั้งท้องฟ้าตามลูกค้าปัจจุบันตอนเริ่ม |
| `OnDayEnded` | private | จบวันแล้ว ใช้ท้องฟ้าช่วงสุดท้าย |
| `Apply` | public | แสดงท้องฟ้าตาม `customersServed` (ไม่เกินช่วงสุดท้าย) |
| `BuildSunsetBackdrop` | private | ฉากหลังไล่สีน้ำเงิน-ม่วง-ส้ม ด้านหลังเมือง (UI ไม่โดนหมอก อาคารบังได้) |

**เงื่อนไขที่ใช้ในการทำงาน**

- ตั้งสีพื้นหลังกล้อง
- ตั้งแสงรอบตัว
- ย้อมสีแดด
- ตั้งความสว่างดวงอาทิตย์
- สร้างฉากหลังครั้งแรก
- โชว์เฉพาะตอนจบวัน
- ไม่มีกล้อง

### ShopStrings.cs

- **class `ShopStrings`** — ข้อความภาษาอังกฤษทั้งหมดบนหน้าจอร้าน โค้ดจึงไม่มีข้อความ UI ฝังอยู่ เกมเป็นภาษาอังกฤษอย่างเดียว ประโยคของลูกค้าอยู่ใน `CustomerData` (story-002)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `dialogSpeakerFormat` | `string` | `"<b>{0}:</b> "` | รูปแบบชื่อผู้พูดหน้าประโยค |
| `idlePrompt` | `string` | `"Tap the map board to choose where to go` | ข้อความชวนให้กดกระดานแผนที่ |
| `deliverPrompt` | `string` | `"Tap the bottle to hand it over"` | ข้อความชวนให้กดส่งขวด |
| `mapPanelTitle` | `string` | `"Choose a map"` | หัวข้อหน้าต่างเลือกแผนที่ |
| `loadingLabel` | `string` | `"Loading…"` | ข้อความหน้าโหลด |
| `pauseTitle` | `string` | `"Paused"` | หัวข้อเมนูหยุดเกม |
| `volumeAllLabel` | `string` | `"All"` | ป้ายเสียงรวม |
| `volumeMusicLabel` | `string` | `"Music"` | ป้ายเสียงเพลง |
| `volumeSfxLabel` | `string` | `"SFX"` | ป้ายเสียงเอฟเฟกต์ |
| `backLabel` | `string` | `"Back"` | ป้ายปุ่มกลับ |
| `menuLabel` | `string` | `"Menu"` | ป้ายปุ่มไปเมนูหลัก |
| `achievementsTitle` | `string` | `"Achievements"` | หัวข้อสมุดความสำเร็จ |
| `achievementDie10` | `string` | `"Die 10 times"` | ความสำเร็จ ตาย 10 ครั้ง |
| `achievementStars12` | `string` | `"Earn 12 stars"` | ความสำเร็จ เก็บ 12 ดาว |
| `achievementNormalEnding` | `string` | `"Normal Ending"` | ความสำเร็จ ฉากจบปกติ |
| `achievementTrueEnding` | `string` | `"True Ending"` | ความสำเร็จ ฉากจบจริง |
| `endOfDayTitle` | `string` | `"End of day"` | หัวข้อจบวัน |
| `endOfDayBody` | `string` | `"Every customer has been served."` | ข้อความจบวัน |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `AchievementLabel` | public | ข้อความของความสำเร็จ `id` |

**เงื่อนไขที่ใช้ในการทำงาน**

- เลือกตามชนิด

### ShopUiConfig.cs

- **class `ShopUiConfig`** — ค่าเวลาและการเคลื่อนไหวในร้านที่นักออกแบบปรับได้: ลูกค้าเลื่อน/โยก/กระโดด, ตัวพิมพ์ทีละตัว, เอฟเฟกต์ชี้ของที่กดได้, ขวดในหน้าโหลด และชื่อ scene หน้าแรก (story-002)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `hoverTint` | `Color` | `new Color(1.25f, 1.18f, 1.0f, 1f)` | สีที่คูณเพิ่มตอนชี้ของ |
| `titleSceneName` | `string` | `"Title"` | ชื่อ scene หน้าแรก |

## โค้ดทั้งหมด

โค้ดเต็มของทุก script ในโฟลเดอร์นี้ ทุกบรรทัดมีคำอธิบายภาษาไทยท้ายบรรทัด (`// ...`)

<details>
<summary><b>AchievementBookPanel.cs</b> (92 บรรทัด)</summary>

```csharp
using System; // ใช้ Array.Empty
using UnityEngine; // ใช้ MonoBehaviour, GameObject, Color
using UnityEngine.EventSystems; // ใช้ EventSystem
using UnityEngine.UI; // ใช้ Text และ Button

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// สมุดความสำเร็จที่เปิดจากเคาน์เตอร์ แสดงความสำเร็จสี่อย่าง ถ้าไม่มี <see cref="IAchievementSource"/>
    /// ทุกช่องจะล็อกและเป็นสีจาง (story-002 ข้อ 6)
    /// </summary>
    public sealed class AchievementBookPanel : MonoBehaviour // หน้าต่างสมุดความสำเร็จ
    {
        private static readonly AchievementId[] Order = // ลำดับความสำเร็จในสมุด
        {
            AchievementId.Die10Times, // ตาย 10 ครั้ง
            AchievementId.Earn12Stars, // เก็บ 12 ดาว
            AchievementId.NormalEnding, // ฉากจบปกติ
            AchievementId.TrueEnding, // ฉากจบจริง
        };

        [SerializeField] private ShopStrings strings; // ข้อความของร้าน
        [SerializeField, Tooltip("Panel root (full-screen dim + book); shown and hidden.")] // คำอธิบายใน Inspector
        private GameObject root; // ตัวแม่ของหน้าต่าง
        [SerializeField] private Text titleText; // ข้อความหัวข้อ
        [SerializeField, Tooltip("Row labels in order: Die 10 times, Earn 12 stars, Normal Ending, True Ending.")] // คำอธิบายใน Inspector
        private Text[] rowLabels = Array.Empty<Text>(); // ป้ายชื่อของแต่ละแถว
        [SerializeField, Tooltip("Lock icon per row, shown while locked.")] // คำอธิบายใน Inspector
        private GameObject[] rowLocks = Array.Empty<GameObject>(); // ไอคอนแม่กุญแจของแต่ละแถว
        [SerializeField] private Button closeButton; // ปุ่มปิด
        [SerializeField, Tooltip("Optional component implementing IAchievementSource (story 005).")] // คำอธิบายใน Inspector
        private MonoBehaviour sourceBehaviour; // คอมโพเนนต์ที่ให้ข้อมูลความสำเร็จ
        [SerializeField] private Color unlockedColor = new Color(0.33f, 0.2f, 0.12f); // สีตัวอักษรเมื่อปลดล็อก
        [SerializeField] private Color lockedColor = new Color(0.33f, 0.2f, 0.12f, 0.55f); // สีจางเมื่อยังล็อก

        private IAchievementSource source; // แหล่งข้อมูลความสำเร็จที่ใช้จริง

        /// <summary>true ตอนสมุดเปิดอยู่</summary>
        public bool IsOpen => root != null && root.activeSelf; // สมุดเปิดอยู่ไหม

        private void Awake() // ตอนเริ่ม
        {
            if (source == null) source = sourceBehaviour as IAchievementSource; // ใช้คอมโพเนนต์ที่ใส่ไว้เป็นแหล่งข้อมูล
            if (closeButton != null) closeButton.onClick.AddListener(Close); // กดปุ่มปิดแล้วปิดสมุด
        }

        private void OnDestroy() { if (closeButton != null) closeButton.onClick.RemoveListener(Close); } // เลิกผูกปุ่มปิด

        /// <summary>ใส่ข้อมูลความสำเร็จ (story 005) ถ้า null ทุกอย่างจะล็อก</summary>
        public void SetSource(IAchievementSource achievementSource) // เปลี่ยนแหล่งข้อมูล
        {
            source = achievementSource; // เก็บแหล่งข้อมูลใหม่
            if (IsOpen) Refresh(); // ถ้าเปิดอยู่ให้วาดใหม่ทันที
        }

        /// <summary>เปิดสมุด</summary>
        public void Open() // เปิดสมุด
        {
            Refresh(); // อัปเดตข้อมูลก่อนแสดง
            if (root != null) root.SetActive(true); // แสดงหน้าต่าง
            ClearUiSelection(); // ล้างปุ่มที่ถูกเลือกค้าง
        }

        /// <summary>ปิดสมุด</summary>
        public void Close() // ปิดสมุด
        {
            if (root != null) root.SetActive(false); // ซ่อนหน้าต่าง
            ClearUiSelection(); // ล้างปุ่มที่ถูกเลือกค้าง
        }

        private static void ClearUiSelection() // กันไม่ให้ Space/Enter กดปุ่มที่ค้างซ้ำ (ชนกับ Space ของกล่องข้อความ)
        {
            EventSystem eventSystem = EventSystem.current; // ระบบ UI ปัจจุบัน
            if (eventSystem != null) eventSystem.SetSelectedGameObject(null); // ยกเลิกการเลือกปุ่ม
        }

        private void Refresh() // วาดรายการความสำเร็จใหม่
        {
            if (titleText != null && strings != null) titleText.text = strings.achievementsTitle; // ตั้งหัวข้อ
            for (int i = 0; i < Order.Length; i++) // ไล่ทุกความสำเร็จ
            {
                bool unlocked = source != null && source.IsUnlocked(Order[i]); // ปลดล็อกแล้วหรือยัง
                if (i < rowLabels.Length && rowLabels[i] != null) // มีป้ายของแถวนี้
                {
                    if (strings != null) rowLabels[i].text = strings.AchievementLabel(Order[i]); // ใส่ชื่อความสำเร็จ
                    rowLabels[i].color = unlocked ? unlockedColor : lockedColor; // สีตามสถานะล็อก
                }
                if (i < rowLocks.Length && rowLocks[i] != null) rowLocks[i].SetActive(!unlocked); // แสดงแม่กุญแจเมื่อยังล็อก
            }
        }
    }
}
```

</details>

<details>
<summary><b>CounterBottleVariants.cs</b> (40 บรรทัด)</summary>

```csharp
using System; // ใช้ Serializable และ Array.Empty
using UnityEngine; // ใช้ MonoBehaviour และ GameObject

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ขวดที่เต็มบนเคาน์เตอร์: มีโมเดลแยกตามอากาศ (ฝน ลม แดด หิมะ) แสดงเฉพาะโมเดลของแผนที่ที่เพิ่งเล่น
    /// (<see cref="ShopSession.ChosenMapId"/>) ส่วน collider ที่ใช้คลิกอยู่บนตัวแม่ จึงส่งขวดได้เหมือนกันทุกแบบ
    /// </summary>
    public sealed class CounterBottleVariants : MonoBehaviour // ตัวสลับโมเดลขวดบนเคาน์เตอร์
    {
        /// <summary>โมเดลขวดของแผนที่หนึ่ง</summary>
        [Serializable] // ให้ Unity บันทึกค่าได้
        public struct Variant // คู่ แผนที่ กับ โมเดล
        {
            [Tooltip("Map id, for example rainforest.")] public string mapId; // id ของแผนที่
            [Tooltip("The model shown for that map (a child of this object).")] public GameObject model; // โมเดลขวดของแผนที่นั้น
        }

        [SerializeField] private ShopSession session; // ข้อมูลรอบเล่นเพื่อรู้แผนที่ที่เลือก
        [SerializeField] private Variant[] variants = Array.Empty<Variant>(); // รายการโมเดลขวดทั้งหมด
        [SerializeField, Tooltip("Shown when no entry matches the map (optional).")] private GameObject fallback; // โมเดลสำรองเมื่อไม่มีแผนที่ตรง

        private void OnEnable() => Show(session != null ? session.ChosenMapId : null); // ตอนขวดโผล่ ให้แสดงโมเดลของแผนที่ที่เล่น

        /// <summary>แสดงเฉพาะโมเดลของ <paramref name="mapId"/> (ถ้าไม่มีให้แสดงตัวสำรอง)</summary>
        public void Show(string mapId) // เลือกโมเดลที่จะแสดง
        {
            bool found = false; // เจอโมเดลที่ตรงหรือยัง
            foreach (Variant v in variants) // ไล่ดูทุกโมเดล
            {
                if (v.model == null) continue; // ข้ามช่องที่ไม่มีโมเดล
                bool match = !string.IsNullOrEmpty(mapId) && v.mapId == mapId; // แผนที่ตรงกันไหม
                v.model.SetActive(match); // เปิดเฉพาะตัวที่ตรง ปิดตัวอื่น
                found |= match; // จำว่าเจอแล้ว
            }
            if (fallback != null) fallback.SetActive(!found); // ไม่เจอเลยก็เปิดตัวสำรอง
        }
    }
}
```

</details>

<details>
<summary><b>CustomerController.cs</b> (181 บรรทัด)</summary>

```csharp
using System; // ใช้ Action
using System.Collections; // ใช้ IEnumerator ของ coroutine
using UnityEngine; // ใช้ MonoBehaviour, Transform, Vector3

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// แสดงลูกค้าคนปัจจุบันที่เคาน์เตอร์และขยับด้วยสคริปต์ (โมเดลไม่มีกระดูก): เลื่อนเข้ามาจากถนน โยกตัวเบาๆ
    /// กระโดดดีใจตอนได้ขวด แล้วเลื่อนออกไป สร้างโมเดลจาก <see cref="CustomerData"/> ลูกค้าใหม่จึงต้องการแค่ข้อมูล
    /// ถ้าเปิด <see cref="ShopAudioSettings.reduceMotion"/> จะไม่เลื่อน/โยก/กระโดด (story-002 ข้อ 2 และ 7)
    /// </summary>
    public sealed class CustomerController : MonoBehaviour // ตัวคุมลูกค้าที่เคาน์เตอร์
    {
        private enum Motion { None, Sliding, Standing, Hopping } // สถานะการเคลื่อนไหวของลูกค้า

        [SerializeField] private ShopUiConfig config; // ค่าเวลาและการเคลื่อนไหว
        [SerializeField] private ShopAudioSettings settings; // ค่าตั้งเพื่อเช็ค reduce motion
        [SerializeField, Tooltip("Where the customer stands, about 1 m beyond the counter front.")] // คำอธิบายใน Inspector
        private Transform standPoint; // จุดที่ลูกค้ายืน
        [SerializeField, Tooltip("Where customers slide in from (off to one side of the street).")] // คำอธิบายใน Inspector
        private Transform enterFrom; // จุดที่ลูกค้าเลื่อนเข้ามา
        [SerializeField, Tooltip("Where customers slide away to.")] // คำอธิบายใน Inspector
        private Transform exitTo; // จุดที่ลูกค้าเลื่อนออกไป
        [SerializeField, Tooltip("World yaw that makes a customer model face the player behind the counter.")] // คำอธิบายใน Inspector
        private float faceCounterYaw = 180f; // มุมหันหน้าเข้าหาผู้เล่น

        private GameObject current; // โมเดลลูกค้าที่อยู่ใน scene
        private Coroutine routine; // coroutine การเคลื่อนไหวที่กำลังทำ
        private Motion motion = Motion.None; // สถานะการเคลื่อนไหวตอนนี้
        private float bobTime; // เวลาสำหรับคำนวณการโยกตัว

        /// <summary>ยิงเมื่อลูกค้าเลื่อนเข้ามาถึงแล้ว</summary>
        public event Action Arrived; // เหตุการณ์ลูกค้ามาถึง

        /// <summary>ยิงเมื่อกระโดดดีใจจบ</summary>
        public event Action HopFinished; // เหตุการณ์กระโดดจบ

        /// <summary>ยิงเมื่อลูกค้าเลื่อนออกและถูกลบแล้ว</summary>
        public event Action Left; // เหตุการณ์ลูกค้าจากไป

        /// <summary>true เมื่อมีโมเดลลูกค้าอยู่ใน scene</summary>
        public bool HasCustomer => current != null; // มีลูกค้าอยู่ไหม

        private bool ReduceMotion => settings != null && settings.reduceMotion; // ผู้เล่นขอลดการเคลื่อนไหวไหม

        /// <summary>สร้างโมเดลของ <paramref name="data"/> ด้านข้างแล้วเลื่อนมาที่เคาน์เตอร์</summary>
        public void Arrive(CustomerData data) // ให้ลูกค้าเดินเข้ามา
        {
            Spawn(data, ReduceMotion ? standPoint.position : enterFrom.position); // สร้างที่เคาน์เตอร์เลยถ้าลดการเคลื่อนไหว
            if (ReduceMotion) // ไม่ต้องเลื่อน
            {
                motion = Motion.Standing; // ยืนอยู่เลย
                Arrived?.Invoke(); // แจ้งว่ามาถึง
                return; // จบ
            }
            Run(SlideRoutine(enterFrom.position, standPoint.position, config.slideInSeconds, false)); // เริ่มเลื่อนเข้ามา
        }

        /// <summary>สร้างโมเดลของ <paramref name="data"/> ยืนที่เคาน์เตอร์เลย (ตอนกลับมาพร้อมขวด)</summary>
        public void PlaceAtCounter(CustomerData data) // วางลูกค้าที่เคาน์เตอร์ทันที
        {
            Spawn(data, standPoint.position); // สร้างที่จุดยืน
            motion = Motion.Standing; // สถานะยืน
        }

        /// <summary>เล่นท่ากระโดดดีใจ แล้วยิง <see cref="HopFinished"/></summary>
        public void Hop() // ให้ลูกค้ากระโดด
        {
            if (current == null || ReduceMotion) // ไม่มีลูกค้าหรือลดการเคลื่อนไหว
            {
                HopFinished?.Invoke(); // แจ้งว่าจบเลย
                return; // จบ
            }
            Run(HopRoutine()); // เริ่มกระโดด
        }

        /// <summary>เลื่อนลูกค้าออกไป ลบโมเดล แล้วยิง <see cref="Left"/></summary>
        public void Leave() // ให้ลูกค้าเดินออก
        {
            if (current == null || ReduceMotion) // ไม่มีลูกค้าหรือลดการเคลื่อนไหว
            {
                Clear(); // ลบทันที
                Left?.Invoke(); // แจ้งว่าจากไปแล้ว
                return; // จบ
            }
            Run(SlideRoutine(current.transform.position, exitTo.position, config.slideOutSeconds, true)); // เริ่มเลื่อนออก
        }

        /// <summary>ลบลูกค้าปัจจุบันทันทีโดยไม่ยิงเหตุการณ์</summary>
        public void Clear() // ล้างลูกค้า
        {
            if (routine != null) StopCoroutine(routine); // หยุดการเคลื่อนไหวที่ค้าง
            routine = null; // ไม่มี coroutine แล้ว
            if (current != null) Destroy(current); // ลบโมเดล
            current = null; // ไม่มีลูกค้าแล้ว
            motion = Motion.None; // ไม่มีการเคลื่อนไหว
        }

        private void Spawn(CustomerData data, Vector3 position) // สร้างโมเดลลูกค้า
        {
            Clear(); // ลบลูกค้าเก่าก่อน
            Quaternion facing = Quaternion.Euler(0f, faceCounterYaw, 0f); // หันหน้าเข้าเคาน์เตอร์
            if (data != null && data.prefab != null) // มี prefab ให้ใช้
            {
                current = Instantiate(data.prefab, position, facing, transform); // สร้างโมเดลจาก prefab
                current.name = data.displayName; // ตั้งชื่อตามลูกค้า
            }
            else // ไม่มี prefab
            {
                Debug.LogWarning("[CustomerController] Customer '" + (data != null ? data.name : "null") + "' has no prefab."); // เตือนว่าไม่มีโมเดล
                current = new GameObject(data != null ? data.displayName : "Customer"); // สร้างวัตถุเปล่าแทน
                current.transform.SetParent(transform, false); // ใส่ไว้ใต้ตัวคุม
                current.transform.SetPositionAndRotation(position, facing); // วางตำแหน่งและทิศ
            }
            bobTime = 0f; // เริ่มนับการโยกใหม่
        }

        private void Run(IEnumerator coroutine) // เริ่มการเคลื่อนไหวใหม่แทนอันเก่า
        {
            if (routine != null) StopCoroutine(routine); // หยุดอันเก่า
            routine = StartCoroutine(coroutine); // เริ่มอันใหม่
        }

        private void Update() // โยกตัวเบาๆ ตอนยืนรอ
        {
            if (motion != Motion.Standing || current == null || ReduceMotion) return; // โยกเฉพาะตอนยืน
            bobTime += Time.deltaTime; // นับเวลา
            float y = Mathf.Sin(bobTime * config.bobFrequency * Mathf.PI * 2f) * config.bobAmplitude; // ความสูงตามคลื่น sin
            current.transform.position = standPoint.position + Vector3.up * (y + config.bobAmplitude); // ยกตัวขึ้นลง ไม่ต่ำกว่าพื้น
        }

        private IEnumerator SlideRoutine(Vector3 from, Vector3 to, float seconds, bool leaving) // เลื่อนลูกค้าจากจุดหนึ่งไปอีกจุด
        {
            motion = Motion.Sliding; // สถานะกำลังเลื่อน
            float t = 0f; // เวลาที่ผ่านไป
            while (t < seconds) // จนกว่าจะครบเวลา
            {
                t += Time.deltaTime; // นับเวลา
                float k = Mathf.Clamp01(t / seconds); // ความคืบหน้า 0-1
                float eased = k * k * (3f - 2f * k); // ทำให้เริ่มและจบนุ่มๆ
                float waddle = Mathf.Abs(Mathf.Sin(t * config.slideWaddleFrequency * Mathf.PI)) * config.slideWaddleHeight; // เด้งเตาะแตะ
                if (current != null) current.transform.position = Vector3.Lerp(from, to, eased) + Vector3.up * waddle; // ย้ายตำแหน่ง
                yield return null; // รอเฟรมถัดไป
            }
            routine = null; // จบ coroutine
            if (leaving) // กำลังออก
            {
                Clear(); // ลบโมเดล
                Left?.Invoke(); // แจ้งว่าจากไปแล้ว
            }
            else // กำลังเข้า
            {
                if (current != null) current.transform.position = to; // วางให้ตรงจุดยืน
                motion = Motion.Standing; // เปลี่ยนเป็นยืน
                bobTime = 0f; // เริ่มโยกใหม่
                Arrived?.Invoke(); // แจ้งว่ามาถึง
            }
        }

        private IEnumerator HopRoutine() // กระโดดดีใจ
        {
            motion = Motion.Hopping; // สถานะกระโดด
            int hops = Mathf.Max(1, config.hopCount); // จำนวนครั้งที่กระโดด อย่างน้อย 1
            float t = 0f; // เวลาที่ผ่านไป
            while (t < config.hopSeconds) // จนกว่าจะครบเวลา
            {
                t += Time.deltaTime; // นับเวลา
                float k = Mathf.Clamp01(t / config.hopSeconds) * hops; // ความคืบหน้ารวมทุกครั้งที่กระโดด
                float phase = k - Mathf.Floor(k); // ความคืบหน้าของการกระโดดครั้งนี้
                if (k >= hops) phase = 0f; // จบแล้วให้อยู่ที่พื้น
                float y = 4f * config.hopHeight * phase * (1f - phase); // ความสูงแบบโค้งพาราโบลา
                if (current != null) current.transform.position = standPoint.position + Vector3.up * y; // ยกตัวลูกค้า
                yield return null; // รอเฟรมถัดไป
            }
            routine = null; // จบ coroutine
            motion = Motion.Standing; // กลับไปยืน
            bobTime = 0f; // เริ่มโยกใหม่
            HopFinished?.Invoke(); // แจ้งว่ากระโดดจบ
        }
    }
}
```

</details>

<details>
<summary><b>CustomerData.cs</b> (42 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ ScriptableObject

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ข้อมูลลูกค้าหนึ่งคน: ชื่อ โมเดล อากาศที่อยากได้ แผนที่ที่ขายอากาศนั้น และทุกประโยคที่พูด
    /// (ปัญหา คำใบ้สามระดับ คำขอบคุณ) เป็นข้อมูลล้วน ร้านไม่ฝังค่าเหล่านี้ในโค้ด
    /// </summary>
    [CreateAssetMenu(fileName = "Customer", menuName = "Weather For Sale/Shop/Customer")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class CustomerData : ScriptableObject // ไฟล์ข้อมูลลูกค้า
    {
        [Tooltip("Name shown in the Dialog box, e.g. \"Bob\".")] // คำอธิบายใน Inspector
        public string displayName = "Customer"; // ชื่อที่แสดงในกล่องข้อความ

        [Tooltip("Static (unrigged) model prefab with its pivot at the base centre, real-world scale.")] // คำอธิบายใน Inspector
        public GameObject prefab; // โมเดลของลูกค้า

        [Tooltip("The weather this customer wants (rain, wind, sun, snow). Informational; never shown as the map name.")] // คำอธิบายใน Inspector
        public string weatherWord = "rain"; // อากาศที่ลูกค้าต้องการ

        [Tooltip("Id of the MapCatalog entry that solves this customer's problem.")] // คำอธิบายใน Inspector
        public string correctMapId = "rainforest"; // แผนที่ที่ถูกต้องสำหรับลูกค้าคนนี้

        [Tooltip("First line the customer says on arrival. Must not name the map.")] // คำอธิบายใน Inspector
        [TextArea(2, 4)] public string problemLine = ""; // ประโยคแรกที่บอกปัญหา

        [Tooltip("Tier 1 hints (first wrong choices): about the problem, no place named. Keep at least 3.")] // คำอธิบายใน Inspector
        [TextArea(2, 4)] public string[] hintsVague = new string[3]; // คำใบ้ระดับ 1 แบบกว้างๆ

        [Tooltip("Tier 2 hints (second wrong choice): about the kind of place. Keep at least 3.")] // คำอธิบายใน Inspector
        [TextArea(2, 4)] public string[] hintsNarrow = new string[3]; // คำใบ้ระดับ 2 บอกประเภทสถานที่

        [Tooltip("Tier 3 hints (third wrong choice and later): details to spot on the map. Never the map or weather name. Keep at least 4.")] // คำอธิบายใน Inspector
        [TextArea(2, 4)] public string[] hintsClear = new string[4]; // คำใบ้ระดับ 3 แบบชัดเจน

        /// <summary>คำใบ้สามระดับเรียงจากกว้างไปชัด สำหรับ <see cref="HintSystem"/></summary>
        public string[][] HintTiers => new[] { hintsVague, hintsNarrow, hintsClear }; // รวมคำใบ้ทั้งสามระดับ

        [Tooltip("Line said when the bottle is handed over.")] // คำอธิบายใน Inspector
        [TextArea(2, 4)] public string thankYouLine = ""; // ประโยคขอบคุณตอนได้รับขวด
    }
}
```

</details>

<details>
<summary><b>CustomerRoster.cs</b> (38 บรรทัด)</summary>

```csharp
using System; // ใช้ Array.Empty
using UnityEngine; // ใช้ ScriptableObject

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// รายชื่อลูกค้าเรียงตามลำดับที่มาในหนึ่งวัน ตัวที่ 0 มาก่อน (story-002 ข้อ 2 และ 7)
    /// </summary>
    [CreateAssetMenu(fileName = "CustomerRoster", menuName = "Weather For Sale/Shop/Customer Roster")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class CustomerRoster : ScriptableObject // ไฟล์รายชื่อลูกค้าของวัน
    {
        [Tooltip("Customers in arrival order.")] // คำอธิบายใน Inspector
        public CustomerData[] customers = Array.Empty<CustomerData>(); // ลูกค้าเรียงตามลำดับที่มา

        /// <summary>จำนวนลูกค้าในวันนั้น</summary>
        public int Count => customers?.Length ?? 0; // นับลูกค้า ถ้าไม่มีรายการให้เป็น 0

        /// <summary>คืนลูกค้าที่ตำแหน่ง <paramref name="index"/> หรือ null ถ้าเกินช่วง</summary>
        public CustomerData Get(int index) => customers == null || index < 0 || index >= customers.Length ? null : customers[index]; // หยิบลูกค้าตามลำดับแบบปลอดภัย

        /// <summary>เลือกจำนวนลูกค้าสุ่มแบบไม่ซ้ำสำหรับหนึ่งวัน</summary>
        public CustomerData[] PickRandom(int count) // สุ่มลูกค้าไม่ซ้ำ count คน
        {
            int available = Count; // จำนวนลูกค้าทั้งหมด
            int take = Mathf.Min(Mathf.Max(0, count), available); // จำนวนที่จะสุ่ม (ไม่เกินที่มี)
            var pool = new CustomerData[available]; // สำเนารายชื่อไว้สลับ
            if (available > 0) Array.Copy(customers, pool, available); // คัดลอกรายชื่อ
            for (int i = 0; i < take; i++) // สลับแบบ Fisher-Yates
            {
                int j = UnityEngine.Random.Range(i, available); // ตำแหน่งสุ่ม
                (pool[i], pool[j]) = (pool[j], pool[i]); // สลับสองช่อง
            }
            var result = new CustomerData[take]; // ผลลัพธ์
            Array.Copy(pool, result, take); // เอาเฉพาะ take คนแรก
            return result; // ส่งผลลัพธ์
        }
    }
}
```

</details>

<details>
<summary><b>DialogBox.cs</b> (129 บรรทัด)</summary>

```csharp
using System; // ใช้ Action
using UnityEngine; // ใช้ MonoBehaviour, Mathf, Time
using UnityEngine.EventSystems; // ใช้รับการคลิกบน UI
using UnityEngine.InputSystem; // ใช้อ่านคีย์บอร์ด
using UnityEngine.UI; // ใช้ Text

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// กล่องข้อความด้านล่างจอ แสดง "ชื่อ: ประโยค" แบบพิมพ์ทีละตัว คลิก แตะ หรือกด Space ครั้งแรกจะแสดงประโยคเต็ม
    /// ครั้งต่อไป (ถ้าประโยคนั้นรอผู้เล่น) จะยิง <see cref="Advanced"/> ชื่อผู้พูดขึ้นทันที เฉพาะประโยคที่พิมพ์ทีละตัว (story-002 ข้อ 2)
    /// </summary>
    public sealed class DialogBox : MonoBehaviour, IPointerClickHandler // กล่องข้อความที่รับคลิกได้
    {
        [SerializeField] private ShopUiConfig config; // ค่าตั้ง UI (ความเร็วพิมพ์)
        [SerializeField] private ShopStrings strings; // ข้อความของร้าน
        [SerializeField, Tooltip("The whole box; shown and hidden.")] // คำอธิบายใน Inspector
        private GameObject root; // ตัวแม่ของกล่อง
        [SerializeField] private Text bodyText; // ข้อความในกล่อง
        [SerializeField, Tooltip("Small arrow shown when the player can continue.")] // คำอธิบายใน Inspector
        private GameObject continueIndicator; // ลูกศรบอกว่ากดไปต่อได้

        private string prefix = string.Empty; // ชื่อผู้พูดที่จัดรูปแบบแล้ว
        private string line = string.Empty; // ประโยคที่กำลังแสดง
        private int shownChars; // จำนวนตัวอักษรที่แสดงแล้ว
        private float charTimer; // เวลาที่ผ่านไปตั้งแต่เริ่มพิมพ์
        private bool waitForAdvance; // รอให้ผู้เล่นกดไปต่อไหม

        /// <summary>ยิงเมื่อประโยคปัจจุบันแสดงครบแล้ว</summary>
        public event Action LineCompleted; // เหตุการณ์พิมพ์จบ

        /// <summary>ยิงเมื่อผู้เล่นกดไปต่อหลังประโยคที่รอผู้เล่นแสดงครบ</summary>
        public event Action Advanced; // เหตุการณ์ไปประโยคถัดไป

        /// <summary>true ตอนยังพิมพ์ไม่จบ</summary>
        public bool IsTyping { get; private set; } // กำลังพิมพ์อยู่ไหม

        /// <summary>true ตอนกล่องแสดงอยู่</summary>
        public bool IsVisible => root != null && root.activeSelf; // กล่องแสดงอยู่ไหม

        /// <summary>เมื่อเป็น true จะไม่สนปุ่ม Space (เช่นมีเมนูเปิดทับอยู่)</summary>
        public bool InputBlocked { get; set; } // ปิดรับปุ่ม Space ชั่วคราว

        private void Awake() { if (continueIndicator != null) continueIndicator.SetActive(false); } // ซ่อนลูกศรตอนเริ่ม

        /// <summary>
        /// แสดง <paramref name="text"/> ที่พูดโดย <paramref name="speaker"/> ถ้า <paramref name="waitForPlayer"/> เป็น true
        /// จะมีลูกศรตอนจบ และคลิก/แตะ/Space ครั้งต่อไปจะยิง <see cref="Advanced"/>
        /// </summary>
        public void Show(string speaker, string text, bool waitForPlayer) // เริ่มแสดงประโยคใหม่
        {
            prefix = string.IsNullOrEmpty(speaker) ? string.Empty : string.Format(strings.dialogSpeakerFormat, speaker); // จัดชื่อผู้พูด
            line = text ?? string.Empty; // เก็บประโยค
            if (!string.IsNullOrEmpty(speaker)) WeatherForSale.Audio.GameAudio.PlayVoice(speaker); // เสียงพูดสั้นๆ ของตัวละคร
            waitForAdvance = waitForPlayer; // จำว่าต้องรอผู้เล่นไหม
            shownChars = 0; // เริ่มจากศูนย์ตัวอักษร
            charTimer = 0f; // รีเซ็ตเวลา
            IsTyping = true; // เริ่มพิมพ์
            if (root != null) root.SetActive(true); // แสดงกล่อง
            if (continueIndicator != null) continueIndicator.SetActive(false); // ซ่อนลูกศรระหว่างพิมพ์
            Refresh(); // วาดข้อความ
            if (config == null || config.typewriterSecondsPerChar <= 0f || line.Length == 0) CompleteLine(); // ไม่มีเอฟเฟกต์พิมพ์ก็แสดงเต็มเลย
        }

        /// <summary>ซ่อนกล่อง</summary>
        public void Hide() // ซ่อนกล่องข้อความ
        {
            IsTyping = false; // หยุดพิมพ์
            waitForAdvance = false; // ไม่รอผู้เล่นแล้ว
            if (root != null) root.SetActive(false); // ซ่อนกล่อง
        }

        /// <summary>แสดงประโยคที่เหลือทันที (ไม่ทำอะไรถ้าครบแล้ว)</summary>
        public void CompleteLine() // แสดงประโยคเต็ม
        {
            if (!IsTyping) return; // พิมพ์จบแล้ว
            IsTyping = false; // หยุดพิมพ์
            shownChars = line.Length; // แสดงทุกตัวอักษร
            Refresh(); // วาดข้อความ
            if (continueIndicator != null) continueIndicator.SetActive(waitForAdvance); // แสดงลูกศรถ้ารอผู้เล่น
            LineCompleted?.Invoke(); // แจ้งว่าพิมพ์จบ
        }

        /// <summary>เหมือนคลิกกล่อง: พิมพ์ให้จบ หรือไปต่อถ้ากำลังรอ</summary>
        public void Advance() // ผู้เล่นกดไปต่อ
        {
            if (!IsVisible) return; // กล่องไม่ได้แสดง
            WeatherForSale.Audio.GameAudio.PlayDialog(); // เสียงกดกล่องข้อความ
            if (IsTyping) // ยังพิมพ์ไม่จบ
            {
                CompleteLine(); // แสดงประโยคเต็มก่อน
                return; // จบรอบนี้
            }
            if (!waitForAdvance) return; // ประโยคนี้ไม่ต้องรอผู้เล่น
            waitForAdvance = false; // เลิกรอ
            if (continueIndicator != null) continueIndicator.SetActive(false); // ซ่อนลูกศร
            Advanced?.Invoke(); // แจ้งให้ไปประโยคต่อไป
        }

        /// <summary>คลิกหรือแตะบนกล่อง (ผ่าน Input System UI module)</summary>
        public void OnPointerClick(PointerEventData eventData) => Advance(); // คลิกกล่องเท่ากับกดไปต่อ

        private void Update() // ทำงานทุกเฟรม
        {
            if (!IsVisible) return; // กล่องไม่แสดงก็ไม่ทำ

            Keyboard keyboard = Keyboard.current; // คีย์บอร์ดที่ต่ออยู่
            if (!InputBlocked && keyboard != null && keyboard.spaceKey.wasPressedThisFrame) // กด Space และไม่ได้ถูกบล็อก
            {
                Advance(); // ไปต่อ
                return; // จบเฟรมนี้
            }

            if (!IsTyping) return; // พิมพ์จบแล้ว
            charTimer += Time.deltaTime; // นับเวลาเพิ่ม
            int target = Mathf.Min(line.Length, Mathf.FloorToInt(charTimer / config.typewriterSecondsPerChar)); // จำนวนตัวอักษรที่ควรแสดงตอนนี้
            if (target == shownChars) return; // ยังไม่ถึงตัวถัดไป
            shownChars = target; // อัปเดตจำนวนที่แสดง
            Refresh(); // วาดข้อความ
            if (shownChars >= line.Length) CompleteLine(); // ครบแล้วก็จบการพิมพ์
        }

        private void Refresh() // วาดข้อความในกล่อง
        {
            if (bodyText == null) return; // ไม่มีช่องข้อความ
            bodyText.text = shownChars >= line.Length ? prefix + line : prefix + line.Substring(0, shownChars); // ชื่อผู้พูดตามด้วยส่วนของประโยคที่แสดงแล้ว
        }
    }
}
```

</details>

<details>
<summary><b>HintSystem.cs</b> (58 บรรทัด)</summary>

```csharp
using System; // ใช้ Func, Math, Random
using System.Collections.Generic; // ใช้ List

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// คำใบ้ของลูกค้าคนปัจจุบันแบ่งเป็นระดับ (กว้าง แคบ ชัด) เลือกแผนที่ผิดครั้งแรกใช้ระดับ 1 ครั้งที่สองระดับ 2
    /// ครั้งที่สามขึ้นไประดับ 3 ในแต่ละระดับสุ่มแบบไม่ซ้ำจนกว่าจะใช้ครบ เป็น C# ล้วน (ส่งตัวสุ่มเข้ามาได้) จึงทดสอบได้โดยไม่ต้องมี scene
    /// (story-002 ข้อ 4)
    /// </summary>
    public sealed class HintSystem // ระบบเลือกคำใบ้
    {
        private readonly Func<int, int> nextIndex; // ฟังก์ชันสุ่มเลขช่วง [0, n)
        private string[][] tiers = Array.Empty<string[]>(); // คำใบ้ทุกระดับของลูกค้าคนนี้
        private List<int>[] pool = Array.Empty<List<int>>(); // ลำดับคำใบ้ที่ยังไม่ได้ใช้ในแต่ละระดับ

        /// <param name="randomIndex">คืนเลขสุ่มใน [0, n) ถ้าไม่ส่งมาจะใช้ <see cref="System.Random"/></param>
        public HintSystem(Func<int, int> randomIndex = null) // สร้างระบบคำใบ้
        {
            var rng = new Random(); // ตัวสุ่มเริ่มต้น
            nextIndex = randomIndex ?? (n => rng.Next(n)); // ใช้ตัวสุ่มที่ส่งมา หรือตัวเริ่มต้น
        }

        /// <summary>จำนวนครั้งที่เลือกผิดตั้งแต่ <see cref="Begin"/> ลบหนึ่ง (-1 ถ้ายังไม่ผิดเลย)</summary>
        public int Level { get; private set; } = -1; // ระดับคำใบ้ล่าสุด

        /// <summary>จำนวนระดับคำใบ้ของลูกค้าคนนี้</summary>
        public int LevelCount => tiers.Length; // นับระดับคำใบ้

        /// <summary>เริ่มใหม่สำหรับลูกค้าคนใหม่ด้วย <paramref name="hintTiers"/> (กว้างไปชัด)</summary>
        public void Begin(string[][] hintTiers) // รีเซ็ตสำหรับลูกค้าใหม่
        {
            tiers = hintTiers ?? Array.Empty<string[]>(); // เก็บคำใบ้ ถ้าไม่มีใช้อาเรย์ว่าง
            pool = new List<int>[tiers.Length]; // ล้างรายการคำใบ้ที่ใช้แล้ว
            Level = -1; // ยังไม่ได้เลือกผิด
        }

        /// <summary>บันทึกการเลือกผิดหนึ่งครั้งและคืนคำใบ้ที่จะแสดง หรือ null ถ้าลูกค้าไม่มีคำใบ้</summary>
        public string RegisterWrongChoice() // เลือกผิดแล้วขอคำใบ้
        {
            if (tiers.Length == 0) return null; // ไม่มีคำใบ้เลย
            Level++; // เลือกผิดเพิ่มอีกครั้ง
            int tier = Math.Min(Level, tiers.Length - 1); // ระดับที่ใช้ ไม่เกินระดับสุดท้าย
            string[] hints = tiers[tier]; // คำใบ้ของระดับนั้น
            if (hints == null || hints.Length == 0) return null; // ระดับนี้ว่าง

            if (pool[tier] == null || pool[tier].Count == 0) // ใช้ครบแล้วหรือยังไม่เคยเริ่ม
            {
                pool[tier] = new List<int>(hints.Length); // สร้างรายการใหม่
                for (int i = 0; i < hints.Length; i++) pool[tier].Add(i); // ใส่ทุกคำใบ้กลับเข้าไป
            }
            int pick = nextIndex(pool[tier].Count); // สุ่มตำแหน่งในรายการ
            int hintIndex = pool[tier][pick]; // คำใบ้ที่สุ่มได้
            pool[tier].RemoveAt(pick); // เอาออกเพื่อไม่ให้ซ้ำ
            return hints[hintIndex]; // คืนข้อความคำใบ้
        }
    }
}
```

</details>

<details>
<summary><b>MapCatalog.cs</b> (55 บรรทัด)</summary>

```csharp
using System; // ใช้ Serializable และ Array.Empty
using UnityEngine; // ใช้ ScriptableObject, Sprite, Color

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>จุดหมายหนึ่งแห่งบนแผนที่ที่เคาน์เตอร์</summary>
    [Serializable] // ให้ Unity บันทึกค่าได้
    public sealed class MapEntry // ข้อมูลแผนที่หนึ่งแผ่น
    {
        [Tooltip("Stable id referenced by CustomerData.correctMapId, e.g. \"rainforest\".")] // คำอธิบายใน Inspector
        public string id = ""; // id ของแผนที่ที่ลูกค้าอ้างถึง

        [Tooltip("English name on the map button and the Loading screen.")] // คำอธิบายใน Inspector
        public string displayName = ""; // ชื่อแผนที่ที่แสดงให้ผู้เล่น

        [Tooltip("Obby scene of this map, e.g. \"Obby_Rainforest\" (both levels merged into one course, story 004).")] // คำอธิบายใน Inspector
        public string sceneName = ""; // ชื่อ scene ด่านของแผนที่นี้

        [Tooltip("2D bottle art animated on the Loading screen.")] // คำอธิบายใน Inspector
        public Sprite bottleSprite; // รูปขวดในหน้าโหลด

        [Tooltip("Map art used on the map-select button.")] // คำอธิบายใน Inspector
        public Sprite thumbnail; // รูปบนปุ่มเลือกแผนที่

        [Tooltip("The map's weather colour: the map name and Loading text on the Loading screen use it.")] // คำอธิบายใน Inspector
        public Color themeColour = Color.white; // สีประจำอากาศของแผนที่
    }

    /// <summary>
    /// แผนที่สี่แผ่นที่ผู้เล่นเลือกได้ที่เคาน์เตอร์ และค่าปรับของหน้าโหลด (story-002 ข้อ 3-5)
    /// </summary>
    [CreateAssetMenu(fileName = "MapCatalog", menuName = "Weather For Sale/Shop/Map Catalog")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class MapCatalog : ScriptableObject // รายการแผนที่ทั้งหมด
    {
        [Tooltip("Maps in button order.")] // คำอธิบายใน Inspector
        public MapEntry[] maps = Array.Empty<MapEntry>(); // แผนที่เรียงตามปุ่ม

        [Tooltip("The Loading screen stays up at least this long, seconds, even if the scene loads faster.")] // คำอธิบายใน Inspector
        [Min(0f)] public float minLoadingSeconds = 5f; // หน้าโหลดค้างอย่างน้อยกี่วินาที

        /// <summary>จำนวนแผนที่</summary>
        public int Count => maps?.Length ?? 0; // นับแผนที่ ถ้าไม่มีเป็น 0

        /// <summary>คืนแผนที่ที่มี <paramref name="id"/> หรือ null ถ้าไม่มี</summary>
        public MapEntry Find(string id) // ค้นหาแผนที่จาก id
        {
            if (maps == null || string.IsNullOrEmpty(id)) return null; // ไม่มีข้อมูลให้ค้น
            foreach (MapEntry entry in maps) // ไล่ดูทุกแผนที่
            {
                if (entry != null && entry.id == id) return entry; // เจอแผนที่ที่ id ตรง
            }
            return null; // ไม่เจอ
        }
    }
}
```

</details>

<details>
<summary><b>MapSelectPanel.cs</b> (107 บรรทัด)</summary>

```csharp
using System; // ใช้ Action และ Array.Empty
using UnityEngine; // ใช้ MonoBehaviour และ GameObject
using UnityEngine.EventSystems; // ใช้ EventSystem
using UnityEngine.UI; // ใช้ Button, Image, Text

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// แผนที่ที่เด้งขึ้นจากเคาน์เตอร์: ปุ่มรูปใหญ่หนึ่งปุ่มต่อแผนที่ใน <see cref="MapCatalog"/> และปุ่มปิด
    /// ไม่มีกล่องยืนยัน กดแล้วแจ้งทันที ตัวคุมร้านเป็นคนตัดสินว่าถูกหรือผิด (story-002 ข้อ 3-5)
    /// </summary>
    public sealed class MapSelectPanel : MonoBehaviour // หน้าต่างเลือกแผนที่
    {
        [SerializeField] private MapCatalog catalog; // รายการแผนที่
        [SerializeField] private ShopStrings strings; // ข้อความของร้าน
        [SerializeField, Tooltip("Panel root (full-screen dim + card); shown and hidden.")] // คำอธิบายใน Inspector
        private GameObject root; // ตัวแม่ของหน้าต่าง
        [SerializeField] private Text titleText; // ข้อความหัวข้อ
        [SerializeField, Tooltip("One button per catalog entry, same order as the catalog.")] // คำอธิบายใน Inspector
        private Button[] mapButtons = Array.Empty<Button>(); // ปุ่มของแต่ละแผนที่
        [SerializeField, Tooltip("Picture on each button, same order as the catalog.")] // คำอธิบายใน Inspector
        private Image[] mapImages = Array.Empty<Image>(); // รูปบนแต่ละปุ่ม
        [SerializeField, Tooltip("Name label under each button, same order as the catalog.")] // คำอธิบายใน Inspector
        private Text[] mapLabels = Array.Empty<Text>(); // ชื่อใต้แต่ละปุ่ม
        [SerializeField] private Button closeButton; // ปุ่มปิด

        /// <summary>ยิงเมื่อผู้เล่นกดแผนที่ หน้าต่างยังเปิดอยู่ ตัวคุมร้านเป็นคนปิด</summary>
        public event Action<MapEntry> MapChosen; // เหตุการณ์เลือกแผนที่

        /// <summary>ยิงเมื่อผู้เล่นกดปุ่มปิด</summary>
        public event Action CloseRequested; // เหตุการณ์ขอปิดหน้าต่าง

        /// <summary>true ตอนหน้าต่างแสดงอยู่</summary>
        public bool IsOpen => root != null && root.activeSelf; // หน้าต่างเปิดอยู่ไหม

        private void Awake() // ตอนเริ่ม
        {
            for (int i = 0; i < mapButtons.Length; i++) // ผูกทุกปุ่มแผนที่
            {
                if (mapButtons[i] == null) continue; // ข้ามช่องว่าง
                int index = i; // จำลำดับปุ่มไว้ครั้งเดียว ไม่สร้างใหม่ทุกคลิก
                mapButtons[i].onClick.AddListener(() => OnMapPressed(index)); // กดแล้วแจ้งแผนที่ลำดับนี้
            }
            if (closeButton != null) closeButton.onClick.AddListener(OnClosePressed); // ผูกปุ่มปิด
            Refresh(); // ใส่รูปและชื่อแผนที่
        }

        private void OnDestroy() // ตอนถูกทำลาย
        {
            foreach (Button button in mapButtons) // ไล่ทุกปุ่ม
            {
                if (button != null) button.onClick.RemoveAllListeners(); // เลิกผูกปุ่มแผนที่
            }
            if (closeButton != null) closeButton.onClick.RemoveListener(OnClosePressed); // เลิกผูกปุ่มปิด
        }

        /// <summary>แสดงหน้าต่าง</summary>
        public void Open() // เปิดหน้าต่าง
        {
            Refresh(); // อัปเดตปุ่มก่อนแสดง
            if (root != null) root.SetActive(true); // แสดงหน้าต่าง
            ClearUiSelection(); // ล้างปุ่มที่ถูกเลือกค้าง
        }

        /// <summary>ซ่อนหน้าต่าง</summary>
        public void Close() // ปิดหน้าต่าง
        {
            if (root != null) root.SetActive(false); // ซ่อนหน้าต่าง
            ClearUiSelection(); // ล้างปุ่มที่ถูกเลือกค้าง
        }

        /// <summary>เหมือนกดแผนที่ที่มี <paramref name="mapId"/> (ใช้กับเทสและเครื่องมือ)</summary>
        public void Choose(string mapId) // เลือกแผนที่จาก id
        {
            MapEntry entry = catalog != null ? catalog.Find(mapId) : null; // หาแผนที่
            if (entry != null) MapChosen?.Invoke(entry); // เจอแล้วแจ้งว่าเลือก
        }

        private void Refresh() // วาดปุ่มแผนที่ใหม่
        {
            if (titleText != null && strings != null) titleText.text = strings.mapPanelTitle; // ตั้งหัวข้อ
            if (catalog == null) return; // ไม่มีรายการแผนที่
            for (int i = 0; i < mapButtons.Length; i++) // ไล่ทุกปุ่ม
            {
                MapEntry entry = i < catalog.Count ? catalog.maps[i] : null; // แผนที่ของปุ่มนี้
                if (mapButtons[i] != null) mapButtons[i].gameObject.SetActive(entry != null); // ซ่อนปุ่มที่ไม่มีแผนที่
                if (entry == null) continue; // ไม่มีแผนที่ ข้าม
                if (i < mapImages.Length && mapImages[i] != null && entry.thumbnail != null) mapImages[i].sprite = entry.thumbnail; // ใส่รูปแผนที่
                if (i < mapLabels.Length && mapLabels[i] != null) mapLabels[i].text = entry.displayName; // ใส่ชื่อแผนที่
            }
        }

        private void OnMapPressed(int index) // ผู้เล่นกดปุ่มแผนที่
        {
            if (!IsOpen || catalog == null || index >= catalog.Count) return; // ปิดอยู่หรือปุ่มเกินรายการ
            MapChosen?.Invoke(catalog.maps[index]); // แจ้งแผนที่ที่เลือก
        }

        private static void ClearUiSelection() // กันไม่ให้ Space/Enter กดปุ่มที่ค้างซ้ำ (ชนกับ Space ของกล่องข้อความ)
        {
            EventSystem eventSystem = EventSystem.current; // ระบบ UI ปัจจุบัน
            if (eventSystem != null) eventSystem.SetSelectedGameObject(null); // ยกเลิกการเลือกปุ่ม
        }

        private void OnClosePressed() => CloseRequested?.Invoke(); // แจ้งว่าผู้เล่นกดปิด
    }
}
```

</details>

<details>
<summary><b>ShopAudioSettings.cs</b> (35 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ ScriptableObject และ AudioListener

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ค่าเสียงและความสบายตาที่ปรับจากเมนู Pause (story-002 ข้อ 6) ค่า All คุม <see cref="AudioListener.volume"/>
    /// ตั้งชื่อ ShopAudioSettings เพื่อไม่ชนกับ <see cref="UnityEngine.AudioSettings"/>
    /// </summary>
    [CreateAssetMenu(fileName = "ShopAudioSettings", menuName = "Weather For Sale/Shop/Audio Settings")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class ShopAudioSettings : ScriptableObject // ไฟล์ตั้งค่าเสียง
    {
        [Tooltip("Overall volume, 0-100. Applied to AudioListener.volume.")] // คำอธิบายใน Inspector
        [Range(0f, 100f)] public float masterVolume = 100f; // ความดังรวม 0-100

        [Tooltip("Music volume, 0-100. Stored only until a music player exists.")] // คำอธิบายใน Inspector
        [Range(0f, 100f)] public float musicVolume = 100f; // ความดังเพลง 0-100

        [Tooltip("Sound-effects volume, 0-100. Stored only until SFX exist.")] // คำอธิบายใน Inspector
        [Range(0f, 100f)] public float sfxVolume = 100f; // ความดังเสียงเอฟเฟกต์ 0-100

        [Tooltip("Turns off decorative motion (customer bob/hop/slide, loading bottle wobble). No UI toggle yet.")] // คำอธิบายใน Inspector
        public bool reduceMotion; // ปิดการขยับตกแต่งสำหรับคนที่เวียนหัว

        private void OnEnable() // ตอน asset ถูกโหลด
        {
            hideFlags |= HideFlags.DontUnloadUnusedAsset; // กันไม่ให้ค่าที่ปรับไว้หายตอนเปลี่ยน scene ใน build
        }

        /// <summary>ความดังรวมแบบ 0..1 สำหรับ <see cref="AudioListener.volume"/></summary>
        public float MasterLinear => Mathf.Clamp01(masterVolume / 100f); // แปลง 0-100 เป็น 0-1

        /// <summary>ส่งความดังรวมไปที่ตัวฟังเสียง</summary>
        public void ApplyMaster() => AudioListener.volume = MasterLinear; // ตั้งความดังทั้งเกม
    }
}
```

</details>

<details>
<summary><b>ShopDebugInput.cs</b> (35 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ MonoBehaviour
#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine.InputSystem; // ใช้อ่านคีย์บอร์ด
#endif

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ปุ่มลัดสำหรับทดสอบ: กด F9 เพื่อจำลองว่ากลับจากแผนที่พร้อมขวดที่เต็มแล้ว
    /// (<see cref="ShopSession.ReturnWithBottle"/> แล้ว <see cref="ShopFlowController.ResumeFromSession"/>)
    /// ทำงานเฉพาะใน Editor และ development build (story-002 ข้อ 7)
    /// </summary>
    public sealed class ShopDebugInput : MonoBehaviour // คอมโพเนนต์ช่วยทดสอบในร้าน
    {
        [SerializeField] private ShopSession session; // ข้อมูลการเล่นรอบนี้
        [SerializeField] private ShopFlowController flow; // ตัวควบคุมลำดับในร้าน

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private void Update() // เช็คปุ่มทุกเฟรม
        {
            Keyboard keyboard = Keyboard.current; // คีย์บอร์ดที่ต่ออยู่
            if (keyboard != null && keyboard.f9Key.wasPressedThisFrame) SimulateReturnWithBottle(); // กด F9 แล้วจำลองการกลับมาพร้อมขวด
        }

        /// <summary>ตั้งว่ากลับมาพร้อมขวดแล้วสร้างร้านใหม่จากข้อมูลนั้น</summary>
        public void SimulateReturnWithBottle() // จำลองการกลับมาพร้อมขวด
        {
            if (session == null || flow == null) return; // ไม่มีข้อมูลอ้างอิงก็ไม่ทำ
            if (flow.State == ShopState.Loading) return; // กำลังโหลด scene อยู่ ยกเลิกไม่ได้ จึงข้ามไป
            session.ReturnWithBottle(); // บันทึกว่ากลับมาพร้อมขวด
            flow.ResumeFromSession(); // ให้ร้านเดินต่อจากข้อมูลนั้น
        }
#endif
    }
}
```

</details>

<details>
<summary><b>ShopFlowController.cs</b> (377 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ MonoBehaviour, GameObject, CanvasGroup
using UnityEngine.UI; // ใช้ Text
using WeatherForSale.UI; // ใช้ LoadingScreen และ PauseMenu
using WeatherForSale.Audio; // ใช้ระบบเสียง GameAudio

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>ช่วงที่ร้านกำลังอยู่</summary>
    public enum ShopState // สถานะของร้าน
    {
        /// <summary>ลูกค้ากำลังเลื่อนเข้ามาที่เคาน์เตอร์</summary>
        Arriving, // ลูกค้ากำลังมา
        /// <summary>กล่องข้อความกำลังพิมพ์ปัญหาหรือคำใบ้</summary>
        Talking, // ลูกค้ากำลังพูด
        /// <summary>รอผู้เล่นกดกระดานแผนที่</summary>
        Idle, // รอผู้เล่น
        /// <summary>หน้าต่างเลือกแผนที่เปิดอยู่</summary>
        MapOpen, // เปิดแผนที่อยู่
        /// <summary>หน้าโหลดขึ้น กำลังโหลด scene แผนที่</summary>
        Loading, // กำลังโหลด
        /// <summary>กลับมาพร้อมขวด: ขวดบนเคาน์เตอร์ แล้วกระโดดและขอบคุณ</summary>
        Delivering, // กำลังส่งขวด
        /// <summary>ลูกค้าที่ได้ของแล้วกำลังเลื่อนออก</summary>
        Leaving, // ลูกค้ากำลังจากไป
        /// <summary>บริการลูกค้าครบทุกคนแล้ว</summary>
        EndOfDay, // จบวัน
    }

    /// <summary>
    /// คุมร้านมุมมองบุคคลที่หนึ่ง: ลูกค้ามาเล่าปัญหา ผู้เล่นกดกระดานแผนที่ เลือกผิดได้คำใบ้ถัดไป เลือกถูกขึ้นหน้าโหลดแล้วไปแผนที่
    /// กลับมาพร้อมขวด (<see cref="ShopSession.ReturnedWithBottle"/>) ก็ส่งให้ลูกค้าก่อนคนถัดไปมา หลังลูกค้าคนสุดท้ายจะจบวัน
    /// การเปลี่ยนสถานะทำได้ตาม <see cref="Allowed"/> เท่านั้น มีแค่ <see cref="ResumeFromSession"/> ที่กระโดดไป
    /// Arriving, Delivering หรือ EndOfDay ได้จากทุกสถานะ (story-002)
    /// </summary>
    public sealed class ShopFlowController : MonoBehaviour // ตัวคุมลำดับเหตุการณ์ในร้าน
    {
        private static readonly ShopState[,] Allowed = // ตารางการเปลี่ยนสถานะที่อนุญาต (จาก, ไป)
        {
            { ShopState.Arriving, ShopState.Talking }, // มาถึงแล้วเริ่มพูด
            { ShopState.Talking, ShopState.Idle }, // พูดจบแล้วรอ
            { ShopState.Talking, ShopState.MapOpen }, // ผู้เล่นใจร้อนกดแผนที่ระหว่างพูด
            { ShopState.Idle, ShopState.MapOpen }, // กดเปิดแผนที่
            { ShopState.MapOpen, ShopState.Idle }, // ปิดแผนที่โดยไม่เลือก
            { ShopState.MapOpen, ShopState.Talking }, // เลือกผิด ได้คำใบ้ถัดไป
            { ShopState.MapOpen, ShopState.Loading }, // เลือกถูก ไปโหลด
            { ShopState.Loading, ShopState.Idle }, // scene ไม่มีใน Build Settings
            { ShopState.Delivering, ShopState.Leaving }, // ส่งขวดแล้วลูกค้าออก
            { ShopState.Leaving, ShopState.Arriving }, // ลูกค้าคนต่อไปมา
            { ShopState.Leaving, ShopState.EndOfDay }, // ไม่มีลูกค้าแล้ว จบวัน
        };

        [Header("Data")] // หัวข้อใน Inspector
        [SerializeField] private CustomerRoster roster; // รายชื่อลูกค้าของวัน
        [SerializeField] private MapCatalog catalog; // รายการแผนที่
        [SerializeField] private ShopSession session; // ข้อมูลรอบเล่น
        [SerializeField] private ShopStrings strings; // ข้อความของร้าน

        [Header("Scene")] // หัวข้อใน Inspector
        [SerializeField] private CustomerController customers; // ตัวคุมลูกค้า
        [SerializeField] private ShopPointerInput pointer; // ตัวรับการคลิกของบนเคาน์เตอร์
        [SerializeField, Tooltip("Filled bottle on the counter; hidden until the player returns with one.")] // คำอธิบายใน Inspector
        private GameObject bottleOnCounter; // ขวดบนเคาน์เตอร์

        [Header("UI")] // หัวข้อใน Inspector
        [SerializeField] private DialogBox dialog; // กล่องข้อความ
        [SerializeField] private MapSelectPanel mapPanel; // หน้าต่างเลือกแผนที่
        [SerializeField] private LoadingScreen loadingScreen; // หน้าโหลด
        [SerializeField] private AchievementBookPanel achievementBook; // สมุดความสำเร็จ
        [SerializeField, Tooltip("Saved progress (story 005): the Achievement book reads its unlocks.")] // คำอธิบายใน Inspector
        private WeatherForSale.Progress.ProgressService progress; // ระบบเซฟความคืบหน้า
        [SerializeField] private PauseMenu pauseMenu; // เมนูหยุดเกม
        [SerializeField, Tooltip("Short instruction shown at the top (open the map / hand over the bottle).")] // คำอธิบายใน Inspector
        private Text promptText; // ข้อความแนะนำด้านบน
        [SerializeField] private GameObject endOfDayPanel; // หน้าต่างจบวันสำรอง
        [SerializeField] private Text endOfDayTitle; // หัวข้อจบวัน
        [SerializeField] private Text endOfDayBody; // ข้อความจบวัน

        private readonly HintSystem hints = new HintSystem(); // ระบบคำใบ้
        private bool handedOver; // ส่งขวดแล้วหรือยัง
        private bool hopDone; // ลูกค้ากระโดดเสร็จหรือยัง
        private bool thanksDone; // ผู้เล่นอ่านคำขอบคุณแล้วหรือยัง
        private CanvasGroup dialogGroup, promptGroup; // ใช้ซ่อนกล่องข้อความและข้อความแนะนำ

        /// <summary>ยิงเมื่อบริการลูกค้าครบทุกคนในวัน (ขึ้นจบวัน)</summary>
        public event System.Action DayEnded; // เหตุการณ์จบวัน

        /// <summary>ช่วงปัจจุบัน</summary>
        public ShopState State { get; private set; } = ShopState.Arriving; // สถานะตอนนี้

        /// <summary>ลูกค้าที่กำลังบริการ หรือ null หลังคนสุดท้าย</summary>
        public CustomerData CurrentCustomer => session != null ? session.GetDailyCustomer(session.CustomerIndex, roster) : null; // ลูกค้าปัจจุบัน

        /// <summary>ระดับคำใบ้ปัจจุบัน (-1 ก่อนเลือกผิดครั้งแรก)</summary>
        public int HintLevel => hints.Level; // ระดับคำใบ้

        private void OnEnable() // เริ่มฟังเหตุการณ์ทั้งหมด
        {
            if (customers != null) // มีตัวคุมลูกค้า
            {
                customers.Arrived += OnCustomerArrived; // ลูกค้ามาถึง
                customers.HopFinished += OnHopFinished; // ลูกค้ากระโดดเสร็จ
                customers.Left += OnCustomerLeft; // ลูกค้าจากไป
            }
            if (pointer != null) pointer.Clicked += OnPropClicked; // คลิกของบนเคาน์เตอร์
            if (dialog != null) // มีกล่องข้อความ
            {
                dialog.LineCompleted += OnLineCompleted; // พิมพ์ประโยคจบ
                dialog.Advanced += OnDialogAdvanced; // ผู้เล่นกดไปต่อ
            }
            if (mapPanel != null) // มีหน้าต่างแผนที่
            {
                mapPanel.MapChosen += OnMapChosen; // เลือกแผนที่
                mapPanel.CloseRequested += OnMapPanelClosed; // ปิดหน้าต่างแผนที่
            }
            if (loadingScreen != null) loadingScreen.LoadFailed += OnLoadFailed; // โหลดไม่สำเร็จ
        }

        private void OnDisable() // เลิกฟังเหตุการณ์ทั้งหมด
        {
            if (customers != null) // มีตัวคุมลูกค้า
            {
                customers.Arrived -= OnCustomerArrived; // เลิกฟังลูกค้ามาถึง
                customers.HopFinished -= OnHopFinished; // เลิกฟังการกระโดด
                customers.Left -= OnCustomerLeft; // เลิกฟังลูกค้าจากไป
            }
            if (pointer != null) pointer.Clicked -= OnPropClicked; // เลิกฟังการคลิก
            if (dialog != null) // มีกล่องข้อความ
            {
                dialog.LineCompleted -= OnLineCompleted; // เลิกฟังพิมพ์จบ
                dialog.Advanced -= OnDialogAdvanced; // เลิกฟังการกดไปต่อ
            }
            if (mapPanel != null) // มีหน้าต่างแผนที่
            {
                mapPanel.MapChosen -= OnMapChosen; // เลิกฟังการเลือกแผนที่
                mapPanel.CloseRequested -= OnMapPanelClosed; // เลิกฟังการปิดแผนที่
            }
            if (loadingScreen != null) loadingScreen.LoadFailed -= OnLoadFailed; // เลิกฟังโหลดล้มเหลว
        }

        private void Start() // ตอนเริ่ม scene
        {
            if (endOfDayTitle != null) endOfDayTitle.text = strings.endOfDayTitle; // ใส่หัวข้อจบวัน
            if (endOfDayBody != null) endOfDayBody.text = strings.endOfDayBody; // ใส่ข้อความจบวัน
            if (achievementBook != null && progress != null) achievementBook.SetSource(progress); // ให้สมุดอ่านข้อมูลจากเซฟ
            if (session != null) session.PrepareCustomerDay(roster, 4); // สุ่มลูกค้า 4 คนแบบไม่ซ้ำให้มาครบทุกคนหนึ่งครั้งต่อวัน
            ResumeFromSession(); // สร้างร้านตามข้อมูลรอบ
        }

        private void Update() // อัปเดตว่าอะไรกดได้ทุกเฟรม
        {
            bool modal = (pauseMenu != null && pauseMenu.IsOpen) // เมนูหยุดเปิดอยู่
                         || (achievementBook != null && achievementBook.IsOpen) // หรือสมุดเปิดอยู่
                         || (mapPanel != null && mapPanel.IsOpen) // หรือแผนที่เปิดอยู่
                         || State == ShopState.Loading; // หรือกำลังโหลด
            if (dialog != null) dialog.InputBlocked = modal; // บล็อก Space ตอนมีหน้าต่างทับ
            SetHidden(ref dialogGroup, dialog != null ? dialog.gameObject : null, modal); // ซ่อนกล่องข้อความใต้หน้าต่าง
            SetHidden(ref promptGroup, promptText != null ? promptText.gameObject : null, modal); // ซ่อนข้อความแนะนำใต้หน้าต่าง

            if (pointer == null) return; // ไม่มีตัวรับคลิก
            pointer.SetEnabled(ShopClickTarget.MapBoard, !modal && (State == ShopState.Idle || State == ShopState.Talking)); // กดแผนที่ได้ตอนรอหรือพูด
            pointer.SetEnabled(ShopClickTarget.Bottle, !modal && State == ShopState.Delivering && !handedOver); // กดขวดได้ตอนรอส่ง
            pointer.SetEnabled(ShopClickTarget.AchievementBook, !modal && State != ShopState.MapOpen); // กดสมุดได้เมื่อไม่มีหน้าต่างอื่น
        }

        /// <summary>
        /// สร้างร้านใหม่จาก <see cref="ShopSession"/>: จบวันถ้าบริการครบ วางขวดถ้ากลับมาพร้อมขวด
        /// ไม่อย่างนั้นลูกค้าคนปัจจุบันเดินเข้ามา เรียกตอนเริ่ม scene และปุ่ม F9
        /// </summary>
        public void ResumeFromSession() // เริ่มร้านตามข้อมูลรอบ
        {
            if (mapPanel != null) mapPanel.Close(); // ปิดแผนที่
            if (loadingScreen != null) loadingScreen.Hide(); // ซ่อนหน้าโหลด
            if (endOfDayPanel != null) endOfDayPanel.SetActive(false); // ซ่อนหน้าจบวัน
            if (bottleOnCounter != null) bottleOnCounter.SetActive(false); // ซ่อนขวด
            if (dialog != null) dialog.Hide(); // ซ่อนกล่องข้อความ
            SetPrompt(null); // ล้างข้อความแนะนำ
            handedOver = hopDone = thanksDone = false; // รีเซ็ตขั้นตอนส่งขวด

            CustomerData customer = CurrentCustomer; // ลูกค้าปัจจุบัน
            if (customer == null) // ไม่มีลูกค้าแล้ว
            {
                customers.Clear(); // ล้างลูกค้า
                ForceState(ShopState.EndOfDay); // ไปจบวัน
                ShowEndOfDay(); // แสดงจบวัน
                return; // จบ
            }

            hints.Begin(customer.HintTiers); // เตรียมคำใบ้ของลูกค้าคนนี้
            if (session.ReturnedWithBottle) // กลับมาพร้อมขวด
            {
                customers.PlaceAtCounter(customer); // วางลูกค้าที่เคาน์เตอร์
                ForceState(ShopState.Delivering); // ไปช่วงส่งขวด
                if (bottleOnCounter != null) bottleOnCounter.SetActive(true); // แสดงขวด
                SetPrompt(strings.deliverPrompt); // บอกให้กดขวด
                return; // จบ
            }

            ForceState(ShopState.Arriving); // ช่วงลูกค้ากำลังมา
            customers.Arrive(customer); // ให้ลูกค้าเดินเข้ามา
        }

        /// <summary>เหมือนกดกระดานแผนที่ (ใช้กับเครื่องมือและภาพหน้าจอ)</summary>
        public void OpenMapPanel() // เปิดหน้าต่างแผนที่
        {
            if (State != ShopState.Idle && State != ShopState.Talking) return; // เปิดได้แค่ตอนรอหรือพูด
            if (dialog != null) dialog.CompleteLine(); // แสดงประโยคให้จบก่อน
            if (!TrySetState(ShopState.MapOpen)) return; // เปลี่ยนสถานะไม่ได้
            SetPrompt(null); // ล้างข้อความแนะนำ
            mapPanel.Open(); // เปิดหน้าต่าง
        }

        /// <summary>เหมือนกดแผนที่ <paramref name="mapId"/> ในหน้าต่างที่เปิดอยู่</summary>
        public void ChooseMap(string mapId) // เลือกแผนที่จาก id
        {
            if (State != ShopState.MapOpen) OpenMapPanel(); // ยังไม่เปิดก็เปิดก่อน
            MapEntry entry = catalog != null ? catalog.Find(mapId) : null; // หาแผนที่
            if (entry != null) OnMapChosen(entry); // เจอแล้วเลือกเลย
        }

        /// <summary>เหมือนคลิกขวดบนเคาน์เตอร์</summary>
        public void HandOverBottle() // ส่งขวดให้ลูกค้า
        {
            if (State != ShopState.Delivering || handedOver) return; // ไม่ใช่ช่วงส่งหรือส่งไปแล้ว
            handedOver = true; // จำว่าส่งแล้ว
            if (bottleOnCounter != null) bottleOnCounter.SetActive(false); // ซ่อนขวด
            SetPrompt(null); // ล้างข้อความแนะนำ
            CustomerData customer = CurrentCustomer; // ลูกค้าปัจจุบัน
            dialog.Show(customer.displayName, customer.thankYouLine, true); // ลูกค้าพูดขอบคุณ
            GameAudio.PlayConfirm(); // เสียงยืนยัน
            customers.Hop(); // ลูกค้ากระโดดดีใจ
        }

        /// <summary>เปิดสมุดความสำเร็จ (เหมือนคลิกบนเคาน์เตอร์)</summary>
        public void OpenAchievementBook() { if (achievementBook != null) achievementBook.Open(); } // เปิดสมุด

        private void OnPropClicked(ShopClickTarget target) // เมื่อคลิกของบนเคาน์เตอร์
        {
            switch (target) // เลือกตามของที่คลิก
            {
                case ShopClickTarget.MapBoard: OpenMapPanel(); break; // กระดานแผนที่
                case ShopClickTarget.Bottle: HandOverBottle(); break; // ขวด
                case ShopClickTarget.AchievementBook: OpenAchievementBook(); break; // สมุด
            }
        }

        private void OnCustomerArrived() // ลูกค้ามาถึงเคาน์เตอร์
        {
            GameAudio.PlayCustomerArrive(); // เสียงลูกค้าเดินเข้าร้าน
            if (State != ShopState.Arriving) return; // ไม่ใช่ช่วงรอลูกค้า
            CustomerData customer = CurrentCustomer; // ลูกค้าปัจจุบัน
            if (!TrySetState(ShopState.Talking)) return; // เปลี่ยนเป็นพูดไม่ได้
            dialog.Show(customer.displayName, customer.problemLine, false); // เล่าปัญหา
        }

        private void OnLineCompleted() // ประโยคพิมพ์จบ
        {
            if (State == ShopState.Talking && TrySetState(ShopState.Idle)) SetPrompt(strings.idlePrompt); // ไปรอและบอกให้กดแผนที่
        }

        private void OnMapChosen(MapEntry map) // ผู้เล่นเลือกแผนที่
        {
            if (State != ShopState.MapOpen || map == null) return; // หน้าต่างไม่ได้เปิดหรือแผนที่ว่าง
            CustomerData customer = CurrentCustomer; // ลูกค้าปัจจุบัน
            mapPanel.Close(); // ปิดหน้าต่าง

            if (map.id == customer.correctMapId) // เลือกถูก
            {
                GameAudio.PlayConfirm(); // เสียงยืนยัน
                if (!TrySetState(ShopState.Loading)) return; // เปลี่ยนเป็นโหลดไม่ได้
                session.RecordDeparture(session.CustomerIndex, map.id); // บันทึกการออกเดินทาง
                loadingScreen.Begin(map, catalog.minLoadingSeconds); // เริ่มหน้าโหลด
                return; // จบ
            }

            if (!TrySetState(ShopState.Talking)) return; // เลือกผิด กลับไปพูด
            string hint = hints.RegisterWrongChoice(); // ขอคำใบ้ถัดไป
            GameAudio.PlayError(); // เสียงเลือกผิด
            dialog.Show(customer.displayName, hint ?? customer.problemLine, false); // พูดคำใบ้ หรือปัญหาเดิมถ้าไม่มีคำใบ้
        }

        private void OnMapPanelClosed() // ผู้เล่นปิดหน้าต่างแผนที่
        {
            if (State != ShopState.MapOpen) return; // ไม่ได้เปิดอยู่
            mapPanel.Close(); // ปิดหน้าต่าง
            if (TrySetState(ShopState.Idle)) SetPrompt(strings.idlePrompt); // กลับไปรอ
        }

        private void OnLoadFailed(MapEntry map) // โหลด scene ไม่สำเร็จ
        {
            if (State == ShopState.Loading && TrySetState(ShopState.Idle)) SetPrompt(strings.idlePrompt); // กลับไปรอ
        }

        private void OnDialogAdvanced() // ผู้เล่นอ่านคำขอบคุณจบ
        {
            if (State != ShopState.Delivering || !handedOver) return; // ไม่ใช่ช่วงส่งขวด
            thanksDone = true; // จำว่าอ่านจบ
            TryLeave(); // ลองให้ลูกค้าออก
        }

        private void OnHopFinished() // ลูกค้ากระโดดเสร็จ
        {
            if (State != ShopState.Delivering || !handedOver) return; // ไม่ใช่ช่วงส่งขวด
            hopDone = true; // จำว่ากระโดดเสร็จ
            TryLeave(); // ลองให้ลูกค้าออก
        }

        private void TryLeave() // ให้ลูกค้าออกเมื่อทั้งกระโดดและขอบคุณเสร็จ
        {
            if (!hopDone || !thanksDone) return; // ยังไม่ครบสองอย่าง
            if (!TrySetState(ShopState.Leaving)) return; // เปลี่ยนสถานะไม่ได้
            dialog.Hide(); // ซ่อนกล่องข้อความ
            session.CompleteDelivery(); // บันทึกว่าส่งขวดแล้ว
            customers.Leave(); // ลูกค้าเดินออก
        }

        private void OnCustomerLeft() // ลูกค้าออกไปแล้ว
        {
            if (State != ShopState.Leaving) return; // ไม่ใช่ช่วงลูกค้าออก
            handedOver = hopDone = thanksDone = false; // รีเซ็ตขั้นตอนส่งขวด
            CustomerData next = CurrentCustomer; // ลูกค้าคนถัดไป
            if (next == null) // ไม่มีแล้ว
            {
                if (TrySetState(ShopState.EndOfDay)) ShowEndOfDay(); // จบวัน
                return; // จบ
            }
            if (!TrySetState(ShopState.Arriving)) return; // เปลี่ยนสถานะไม่ได้
            hints.Begin(next.HintTiers); // เตรียมคำใบ้ของคนใหม่
            customers.Arrive(next); // ให้ลูกค้าใหม่เดินเข้ามา
        }

        private void ShowEndOfDay() // แสดงจบวัน
        {
            if (dialog != null) dialog.Hide(); // ซ่อนกล่องข้อความ
            SetPrompt(null); // ล้างข้อความแนะนำ
            if (DayEnded != null) DayEnded.Invoke(); // โหมดเนื้อเรื่องรับช่วงจบวันต่อ
            else if (endOfDayPanel != null) endOfDayPanel.SetActive(true); // ไม่มีใครฟัง ใช้หน้าต่างสำรอง
        }

        private static void SetHidden(ref CanvasGroup group, GameObject target, bool hidden) // ซ่อนหรือแสดงด้วยความโปร่งใส
        {
            if (target == null) return; // ไม่มีวัตถุ
            if (group == null && !target.TryGetComponent(out group)) group = target.AddComponent<CanvasGroup>(); // หาหรือเพิ่ม CanvasGroup ครั้งเดียว
            group.alpha = hidden ? 0f : 1f; // ซ่อน = โปร่งใส
        }

        private void SetPrompt(string text) // ตั้งข้อความแนะนำด้านบน
        {
            if (promptText == null) return; // ไม่มีช่องข้อความ
            bool show = !string.IsNullOrEmpty(text); // มีข้อความให้แสดงไหม
            promptText.gameObject.SetActive(show); // แสดงหรือซ่อน
            if (show) promptText.text = text; // ใส่ข้อความ
        }

        private bool TrySetState(ShopState next) // เปลี่ยนสถานะถ้าตารางอนุญาต
        {
            if (!IsAllowed(State, next)) // ไม่อนุญาต
            {
                Debug.LogWarning("[ShopFlowController] Ignored transition " + State + " -> " + next + "."); // เตือนว่าข้ามการเปลี่ยน
                return false; // ไม่เปลี่ยน
            }
            State = next; // เปลี่ยนสถานะ
            return true; // สำเร็จ
        }

        private void ForceState(ShopState next) => State = next; // บังคับเปลี่ยนสถานะโดยไม่เช็คตาราง

        /// <summary>true เมื่อตารางอนุญาตให้เปลี่ยนจาก <paramref name="from"/> ไป <paramref name="to"/></summary>
        public static bool IsAllowed(ShopState from, ShopState to) // เช็คตารางการเปลี่ยนสถานะ
        {
            for (int i = 0; i < Allowed.GetLength(0); i++) // ไล่ทุกแถวในตาราง
            {
                if (Allowed[i, 0] == from && Allowed[i, 1] == to) return true; // เจอคู่ที่ตรง
            }
            return false; // ไม่มีในตาราง
        }
    }
}
```

</details>

<details>
<summary><b>ShopPointerInput.cs</b> (178 บรรทัด)</summary>

```csharp
using System; // ใช้ Action, Serializable, NonSerialized
using System.Collections.Generic; // ใช้ List
using UnityEngine; // ใช้ MonoBehaviour, Physics, Renderer
using UnityEngine.EventSystems; // ใช้ตรวจว่าเมาส์อยู่บน UI ไหม
using UnityEngine.InputSystem; // ใช้ Pointer ของ Input System

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>ของ 3D บนเคาน์เตอร์ที่ผู้เล่นคลิกหรือแตะได้</summary>
    public enum ShopClickTarget // ชนิดของที่กดได้
    {
        /// <summary>กระดานแผนที่: เปิดหน้าต่างเลือกแผนที่</summary>
        MapBoard, // กระดานแผนที่
        /// <summary>ขวดที่เต็ม: ส่งให้ลูกค้า</summary>
        Bottle, // ขวด
        /// <summary>สมุดความสำเร็จ</summary>
        AchievementBook, // สมุดความสำเร็จ
    }

    /// <summary>
    /// เลือกของ 3D บนเคาน์เตอร์ด้วยเมาส์และการแตะผ่าน <see cref="Pointer.current"/> และ raycast ฟิสิกส์
    /// ไม่สนตอนชี้บน UI คลิกนับตอนปล่อยบนของชิ้นเดียวกับที่กด ของที่ชี้ (เมาส์) หรือกดอยู่ (จอสัมผัส) จะขยายเล็กน้อยและสีอุ่นขึ้น
    /// ตัวคุมร้านเป็นคนเลือกว่าของไหนกดได้ (story-002 ข้อ 3, 7, 9)
    /// </summary>
    public sealed class ShopPointerInput : MonoBehaviour // ตัวรับการคลิกของบนเคาน์เตอร์
    {
        /// <summary>ของที่กดได้หนึ่งชิ้น: collider และส่วนที่แสดงเอฟเฟกต์ชี้</summary>
        [Serializable] // ให้ Unity บันทึกค่าได้
        public sealed class Target // ข้อมูลของที่กดได้
        {
            /// <summary>ของชิ้นนี้คืออะไร</summary>
            public ShopClickTarget id; // ชนิดของ
            /// <summary>collider ที่รังสีจากเมาส์ชน</summary>
            public Collider collider; // collider สำหรับตรวจการชี้
            /// <summary>Transform ที่ขยายตอนชี้ (ปกติคือตัวแม่ของของ)</summary>
            public Transform visual; // ส่วนที่ขยายและเปลี่ยนสี

            [NonSerialized] public bool enabled; // ตอนนี้กดได้ไหม
            [NonSerialized] public Vector3 baseScale; // ขนาดเดิม
            [NonSerialized] public float highlight; // ระดับเอฟเฟกต์ชี้ 0-1
            [NonSerialized] public Renderer[] renderers; // renderer ทั้งหมดของของชิ้นนี้
            [NonSerialized] public Color[] baseColors; // สีเดิมของแต่ละ renderer
        }

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // id ของสีหลักใน shader

        [SerializeField] private Camera viewCamera; // กล้องที่ใช้ยิงรังสี
        [SerializeField] private ShopUiConfig config; // ค่าตั้งเอฟเฟกต์ชี้
        [SerializeField] private Target[] targets = Array.Empty<Target>(); // ของที่กดได้ทั้งหมด
        [SerializeField, Min(0.1f), Tooltip("Longest pointer ray, metres.")] // คำอธิบายใน Inspector
        private float maxRayDistance = 30f; // ระยะรังสีไกลสุด
        [SerializeField, Min(0f), Tooltip("Ignore a second click within this many seconds (guards against a browser sending touch and emulated mouse for one tap).")] // คำอธิบายใน Inspector
        private float repeatGuardSeconds = 0.25f; // กันคลิกซ้ำในเวลาสั้นๆ

        private readonly List<RaycastResult> uiHits = new List<RaycastResult>(8); // ผลการชน UI ใช้ซ้ำทุกเฟรม
        private PointerEventData uiPointerData; // ข้อมูลตัวชี้สำหรับเช็ค UI
        private EventSystem uiPointerDataOwner; // EventSystem ที่ข้อมูลข้างบนสร้างมาให้
        private MaterialPropertyBlock block; // ใช้เปลี่ยนสีโดยไม่สร้าง material ใหม่
        private Target pressedTarget; // ของที่กดค้างไว้
        private float lastClickTime = -10f; // เวลาคลิกล่าสุด

        /// <summary>ยิงเมื่อคลิกหรือแตะของที่กดได้</summary>
        public event Action<ShopClickTarget> Clicked; // เหตุการณ์คลิกของ

        private void Awake() // ตอนเริ่ม เก็บขนาดและสีเดิม
        {
            block = new MaterialPropertyBlock(); // สร้าง property block ครั้งเดียว
            foreach (Target target in targets) // ไล่ทุกของ
            {
                if (target == null) continue; // ข้ามช่องว่าง
                if (target.visual == null && target.collider != null) target.visual = target.collider.transform; // ไม่ได้ใส่ visual ใช้ตัวของ collider
                if (target.visual == null) continue; // ไม่มีอะไรให้แสดงเอฟเฟกต์
                target.baseScale = target.visual.localScale; // จำขนาดเดิม
                target.renderers = target.visual.GetComponentsInChildren<Renderer>(true); // หา renderer ทั้งหมด
                target.baseColors = new Color[target.renderers.Length]; // เตรียมที่เก็บสีเดิม
                for (int i = 0; i < target.renderers.Length; i++) // ไล่ทุก renderer
                {
                    Material mat = target.renderers[i].sharedMaterial; // material ที่ใช้อยู่
                    target.baseColors[i] = mat != null && mat.HasProperty(BaseColorId) ? mat.GetColor(BaseColorId) : Color.white; // จำสีเดิม ไม่มีใช้สีขาว
                }
            }
        }

        /// <summary>เปิดหรือปิดการคลิก (และเอฟเฟกต์ชี้) ของของหนึ่งชิ้น</summary>
        public void SetEnabled(ShopClickTarget id, bool isEnabled) // ตั้งว่าของชิ้นไหนกดได้
        {
            foreach (Target target in targets) // ไล่ทุกของ
            {
                if (target != null && target.id == id) target.enabled = isEnabled; // ตั้งค่าของที่ชนิดตรง
            }
        }

        private void Update() // ตรวจตัวชี้ทุกเฟรม
        {
            Target hovered = null; // ของที่ถูกชี้อยู่
            Pointer pointer = Pointer.current; // เมาส์/ปากกา/นิ้วที่ใช้ล่าสุด

            if (pointer != null && viewCamera != null) // มีตัวชี้และกล้อง
            {
                bool isTouch = pointer is Touchscreen; // เป็นจอสัมผัสไหม
                Vector2 position = pointer.position.ReadValue(); // ตำแหน่งบนจอ
                if (!IsOverUi(position)) hovered = RaycastTarget(position); // ไม่อยู่บน UI ค่อยยิงรังสีหาของ

                if (pointer.press.wasPressedThisFrame) pressedTarget = hovered; // เริ่มกด จำของที่กด
                if (pointer.press.wasReleasedThisFrame) // ปล่อยนิ้ว/ปุ่ม
                {
                    if (pressedTarget != null && pressedTarget == hovered && pressedTarget.enabled // ปล่อยบนของเดิมที่กดได้
                        && Time.unscaledTime - lastClickTime >= repeatGuardSeconds) // และไม่ใช่คลิกซ้ำเร็วเกินไป
                    {
                        lastClickTime = Time.unscaledTime; // จำเวลาคลิก
                        Clicked?.Invoke(pressedTarget.id); // แจ้งว่าคลิกของชิ้นนี้
                    }
                    pressedTarget = null; // ล้างของที่กด
                }
                if (isTouch && !pointer.press.isPressed) hovered = null; // จอสัมผัสไม่มีการชี้ ไฮไลต์เฉพาะตอนนิ้วแตะอยู่
            }

            float step = config != null ? config.hoverEaseSpeed * Time.unscaledDeltaTime : 1f; // ความเร็วเปลี่ยนเอฟเฟกต์ในเฟรมนี้
            foreach (Target target in targets) // ไล่ทุกของ
            {
                if (target == null || target.visual == null) continue; // ข้ามของที่ไม่มีภาพ
                float goal = target == hovered && target.enabled ? 1f : 0f; // เป้าหมาย ไฮไลต์หรือไม่
                if (Mathf.Approximately(goal, target.highlight)) continue; // ถึงเป้าแล้ว ไม่ต้องทำ
                target.highlight = Mathf.MoveTowards(target.highlight, goal, step); // ค่อยๆ เปลี่ยนเข้าหาเป้า
                ApplyHighlight(target); // วาดเอฟเฟกต์
            }
        }

        private Target RaycastTarget(Vector2 screenPosition) // ยิงรังสีหาของที่กดได้
        {
            Ray ray = viewCamera.ScreenPointToRay(screenPosition); // รังสีจากกล้องผ่านจุดบนจอ
            if (!Physics.Raycast(ray, out RaycastHit hit, maxRayDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide)) return null; // ไม่ชนอะไร
            foreach (Target target in targets) // ไล่หาว่าชนของชิ้นไหน
            {
                if (target != null && target.collider == hit.collider && target.enabled) return target; // ชนของที่กดได้
            }
            return null; // ชนของอื่น
        }

        private bool IsOverUi(Vector2 screenPosition) // ตัวชี้อยู่บน UI ไหม
        {
            EventSystem eventSystem = EventSystem.current; // ระบบ UI ปัจจุบัน
            if (eventSystem == null) return false; // ไม่มีระบบ UI
            if (uiPointerData == null || uiPointerDataOwner != eventSystem) // ยังไม่มีข้อมูล หรือ EventSystem เปลี่ยน
            {
                uiPointerData = new PointerEventData(eventSystem); // สร้างข้อมูลตัวชี้ใหม่
                uiPointerDataOwner = eventSystem; // จำว่าสร้างให้ระบบไหน
            }
            uiPointerData.position = screenPosition; // ตั้งตำแหน่ง
            uiHits.Clear(); // ล้างผลเก่า
            eventSystem.RaycastAll(uiPointerData, uiHits); // ตรวจการชน UI
            return uiHits.Count > 0; // ชน UI อย่างน้อยหนึ่งชิ้น
        }

        private void ApplyHighlight(Target target) // วาดเอฟเฟกต์ขยายและสี
        {
            float scale = config != null ? config.hoverScale : 1f; // ขนาดที่ขยาย
            Color tint = config != null ? config.hoverTint : Color.white; // สีที่คูณเพิ่ม
            target.visual.localScale = target.baseScale * Mathf.Lerp(1f, scale, target.highlight); // ขยายตามระดับไฮไลต์

            for (int i = 0; i < target.renderers.Length; i++) // ไล่ทุก renderer
            {
                Renderer r = target.renderers[i]; // renderer ตัวนี้
                if (r == null) continue; // ถูกลบไปแล้ว
                if (target.highlight <= 0f) // ไม่ไฮไลต์แล้ว
                {
                    r.SetPropertyBlock(null); // คืนสีเดิม
                    continue; // ไปตัวต่อไป
                }
                Color baseColor = target.baseColors[i]; // สีเดิม
                Color lit = new Color(baseColor.r * tint.r, baseColor.g * tint.g, baseColor.b * tint.b, baseColor.a); // สีตอนไฮไลต์เต็ม
                block.Clear(); // ล้างค่าเก่า
                block.SetColor(BaseColorId, Color.LerpUnclamped(baseColor, lit, target.highlight)); // ผสมสีตามระดับไฮไลต์
                r.SetPropertyBlock(block); // ใช้สีใหม่
            }
        }
    }
}
```

</details>

<details>
<summary><b>ShopSession.cs</b> (130 บรรทัด)</summary>

```csharp
using System; // ใช้ NonSerialized
using UnityEngine; // ใช้ ScriptableObject และ Mathf
#if UNITY_EDITOR
using UnityEditor; // ใช้ฟังการเข้า Play Mode ใน Editor
#endif

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ตัวกลางที่อยู่รอดข้ามการเปลี่ยน scene: ลูกค้าคนไหน เลือกแผนที่ไหน กลับมาพร้อมขวดหรือยัง
    /// อ้างผ่าน field ใน Inspector (ไม่ใช่ singleton) ค่าระหว่างเล่นไม่ถูกบันทึกลงไฟล์ และรีเซ็ตเมื่อเริ่มเล่น (story-002)
    /// </summary>
    [CreateAssetMenu(fileName = "ShopSession", menuName = "Weather For Sale/Shop/Shop Session")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class ShopSession : ScriptableObject // ข้อมูลรอบการเล่นที่ส่งต่อระหว่าง scene
    {
        [NonSerialized] private int customerIndex; // ลำดับลูกค้าที่กำลังบริการ
        [NonSerialized] private string chosenMapId; // แผนที่ที่เลือกไว้
        [NonSerialized] private bool returnedWithBottle; // กลับมาพร้อมขวดแล้วหรือยัง

        [NonSerialized] private int runLevelIndex; // ด่านที่กำลังเล่นในรอบนี้ (รีเซ็ตทุกครั้งที่ออกจากร้าน)
        [NonSerialized] private float runSeconds; // เวลาที่ใช้ไปในรอบนี้
        [NonSerialized] private int runDeaths; // จำนวนครั้งที่ตายในรอบนี้
        [NonSerialized] private bool runShardCollected; // เก็บเศษคริสตัลสีม่วงแล้วหรือยัง
        [NonSerialized] private CustomerData[] dailyCustomers; // ลูกค้าสุ่มของวันนี้ เก็บข้ามฉาก

        /// <summary>ด่าน obby ที่กำลังเล่น (1 หรือ 2) เป็น 0 เมื่ออยู่นอกด่าน</summary>
        public int RunLevelIndex => runLevelIndex; // อ่านด่านปัจจุบัน

        /// <summary>วินาทีที่ใช้ไปในรอบนี้ (ด่านที่ผ่านแล้วรวมมินิเกมดูด)</summary>
        public float RunSeconds => runSeconds; // อ่านเวลารวม

        /// <summary>จำนวนครั้งที่ตกหรือตายในรอบนี้ทุกด่าน</summary>
        public int RunDeaths => runDeaths; // อ่านจำนวนการตาย

        /// <summary>true เมื่อเก็บเศษคริสตัลของรอบนี้แล้ว (story 004)</summary>
        public bool RunShardCollected => runShardCollected; // อ่านว่าเก็บเศษแล้วไหม

        /// <summary>true เมื่อเลือกแผนที่แล้วแต่ยังไม่ได้ส่งขวด</summary>
        public bool HasActiveRun => !string.IsNullOrEmpty(chosenMapId); // มีรอบที่กำลังเล่นอยู่ไหม

        /// <summary>ลำดับใน CustomerRoster ของลูกค้าที่กำลังบริการ</summary>
        public int CustomerIndex => customerIndex; // อ่านลำดับลูกค้า
        public CustomerData GetDailyCustomer(int index, CustomerRoster fallback) => dailyCustomers != null ? (index >= 0 && index < dailyCustomers.Length ? dailyCustomers[index] : null) : fallback != null ? fallback.Get(index) : null; // ลูกค้าคนที่ index ของวันนี้

        /// <summary>id ของแผนที่ที่เลือกให้ลูกค้าคนนี้ หรือ null ถ้ายังไม่เลือก</summary>
        public string ChosenMapId => chosenMapId; // อ่านแผนที่ที่เลือก

        /// <summary>true หลังกลับจากแผนที่พร้อมขวดที่เต็ม</summary>
        public bool ReturnedWithBottle => returnedWithBottle; // อ่านว่ากลับมาพร้อมขวดไหม

        private void OnEnable() // ตอน asset ถูกโหลด
        {
            hideFlags |= HideFlags.DontUnloadUnusedAsset; // กันไม่ให้ถูก unload ตอนเข้า scene ที่ไม่อ้างถึง เช่นด่าน obby
            ResetSession(); // เริ่มต้นค่าใหม่
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged; // กันผูกซ้ำ
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged; // ฟังการเข้า Play Mode
#endif
        }

        private void OnDisable() // ตอน asset ถูกปิด
        {
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged; // เลิกฟังการเข้า Play Mode
#endif
        }

#if UNITY_EDITOR
        private void OnPlayModeStateChanged(PlayModeStateChange change) // รองรับการเข้า Play Mode แบบไม่ reload domain
        {
            if (change == PlayModeStateChange.ExitingEditMode) ResetSession(); // กำลังจะเริ่มเล่น รีเซ็ตค่า
        }
#endif

        /// <summary>กลับไปเริ่มวัน: ลูกค้าคนแรก ไม่มีแผนที่ ไม่มีขวด</summary>
        public void ResetSession() // รีเซ็ตทั้งวัน
        {
            customerIndex = 0; // ลูกค้าคนแรก
            dailyCustomers = null; // สุ่มชุดใหม่เมื่อร้านเริ่มวันใหม่
            chosenMapId = null; // ยังไม่เลือกแผนที่
            returnedWithBottle = false; // ยังไม่มีขวด
            ResetRun(); // ล้างข้อมูลรอบ
        }

        public void PrepareCustomerDay(CustomerRoster roster, int count) // สุ่มลูกค้าของวันนี้ (ครั้งเดียวต่อรอบ)
        {
            if (dailyCustomers == null && roster != null) dailyCustomers = roster.PickRandom(count); // ยังไม่ได้สุ่มก็สุ่มจากรายชื่อ
        }

        /// <summary>บันทึกแผนที่ที่ถูกต้องก่อนโหลด scene แผนที่ และเริ่มรอบใหม่</summary>
        public void RecordDeparture(int customer, string mapId) // บันทึกการออกเดินทาง
        {
            customerIndex = Mathf.Max(0, customer); // ลำดับลูกค้า ไม่ติดลบ
            chosenMapId = mapId; // แผนที่ที่ไป
            returnedWithBottle = false; // ยังไม่มีขวด
            ResetRun(); // เริ่มรอบใหม่
        }

        /// <summary>บอกว่ากำลังเล่นด่าน obby ที่เท่าไร (เริ่มที่ 1) 0 = ไม่ได้อยู่ในด่าน</summary>
        public void SetRunLevel(int levelIndex) => runLevelIndex = Mathf.Max(0, levelIndex); // ตั้งด่านปัจจุบัน ไม่ติดลบ

        /// <summary>เพิ่มวินาทีที่ใช้เข้ายอดรวม (ค่าติดลบไม่นับ)</summary>
        public void AddRunSeconds(float seconds) { if (seconds > 0f) runSeconds += seconds; } // บวกเวลาเฉพาะค่าบวก

        /// <summary>เพิ่มจำนวนการตายเข้ายอดรวม (ค่าติดลบไม่นับ)</summary>
        public void AddRunDeaths(int deaths) { if (deaths > 0) runDeaths += deaths; } // บวกการตายเฉพาะค่าบวก

        /// <summary>บันทึกว่าเก็บเศษคริสตัลของรอบนี้แล้ว (GameLoopController เรียก)</summary>
        public void MarkShardCollected() => runShardCollected = true; // จำว่าเก็บเศษแล้ว

        private void ResetRun() // ล้างข้อมูลของรอบ
        {
            runLevelIndex = 0; // ยังไม่อยู่ในด่าน
            runSeconds = 0f; // เวลาเป็นศูนย์
            runDeaths = 0; // ยังไม่ตาย
            runShardCollected = false; // ยังไม่เก็บเศษ
        }

        /// <summary>เรียกเมื่อผู้เล่นจบแผนที่พร้อมขวดที่เต็ม ก่อนโหลด scene ร้าน แล้วร้านจะวางขวดบนเคาน์เตอร์</summary>
        public void ReturnWithBottle() => returnedWithBottle = true; // จำว่ากลับมาพร้อมขวด

        /// <summary>ส่งขวดแล้ว: ไปลูกค้าคนถัดไป</summary>
        public void CompleteDelivery() // จบการส่งขวด
        {
            returnedWithBottle = false; // ไม่มีขวดค้างแล้ว
            chosenMapId = null; // ล้างแผนที่ที่เลือก
            customerIndex++; // ไปลูกค้าคนต่อไป
        }
    }
}
```

</details>

<details>
<summary><b>ShopSkyMood.cs</b> (99 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ MonoBehaviour, Camera, Light, RenderSettings

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ท้องฟ้าของร้านตามเวลาของวันในโหมดเนื้อเรื่อง: เช้า กลางวัน บ่าย เย็น (ผ่านด่านหนึ่งครั้ง เวลาเดินหนึ่งช่วง) แล้วเป็นตะวันตกดินน้ำเงิน-ส้ม (แบบ CGI ฉากจบ) เมื่อจบวันและลุงจอห์นกลับมา
    /// ตั้งสีท้องฟ้าของกล้อง หมอก แสงรอบตัว และดวงอาทิตย์ตามลำดับลูกค้าใน <see cref="ShopSession"/> (story-006)
    /// </summary>
    public sealed class ShopSkyMood : MonoBehaviour // ตัวคุมบรรยากาศท้องฟ้าในร้าน
    {
        [SerializeField] private ShopSession session; // ข้อมูลรอบเล่นเพื่อรู้ลำดับลูกค้า
        [SerializeField] private ShopFlowController flow; // ตัวคุมร้านเพื่อฟังเหตุการณ์จบวัน
        [SerializeField] private Camera viewCamera; // กล้องที่จะเปลี่ยนสีพื้นหลัง
        [SerializeField] private Light sun; // แสงดวงอาทิตย์

        [Header("Morning, noon, afternoon, evening (customers served 0-3) and a last one for the end of the day")] // หัวข้อใน Inspector
        [SerializeField] private Color[] skyColours = // สีท้องฟ้าตามเวลาของวัน (อิง CGI)
        {
            new Color(0.80f, 0.90f, 0.99f), // เช้า (ลูกค้าคนแรก) ฟ้าอมขาว
            new Color(0.36f, 0.70f, 1.00f), // กลางวัน ฟ้าใส
            new Color(0.98f, 0.78f, 0.47f), // บ่าย ฟ้าสีทอง
            new Color(0.95f, 0.53f, 0.43f), // เย็น ฟ้าส้มชมพู
            new Color(0.36f, 0.30f, 0.58f), // ลุงจอห์นกลับมา ฟ้าตะวันตกดิน (ฉากหลังไล่สีทับอีกชั้น)
        };
        [SerializeField] private float[] sunIntensities = { 0.95f, 1.25f, 1.1f, 0.8f, 0.75f }; // ความสว่างดวงอาทิตย์แต่ละช่วง
        [SerializeField] private Color[] sunColours = // สีแดดแต่ละช่วง (เช้าอุ่น กลางวันขาว บ่ายทอง เย็นส้ม)
        {
            new Color(1.00f, 0.96f, 0.90f), // เช้า แดดขาวอุ่นนิดๆ
            Color.white, // กลางวัน
            new Color(1.00f, 0.88f, 0.64f), // บ่าย
            new Color(1.00f, 0.66f, 0.48f), // เย็น
            new Color(1.00f, 0.62f, 0.42f), // จบวัน แดดส้มตะวันตกดิน
        }; // จบรายการสีแดด
        [SerializeField] private Color[] ambientColours = // สีแสงรอบตัวแต่ละช่วง
        {
            new Color(0.68f, 0.68f, 0.68f), // เช้า แสงขาวนวล
            new Color(0.68f, 0.66f, 0.62f), // กลางวัน แสงอุ่น
            new Color(0.70f, 0.62f, 0.50f), // บ่าย แสงทอง
            new Color(0.62f, 0.49f, 0.45f), // เย็น แสงส้ม
            new Color(0.50f, 0.42f, 0.55f), // แสงรอบตัวม่วงอมส้มตอนตะวันตกดิน
        };

        [Header("Sunset backdrop at the end of the day (top to horizon)")] // หัวข้อ: ฉากหลังไล่สีตอนจบวัน
        [SerializeField] private Color sunsetTop = new Color(0.12f, 0.20f, 0.48f); // ฟ้าด้านบน น้ำเงิน
        [SerializeField] private Color sunsetMiddle = new Color(0.94f, 0.40f, 0.55f); // กลางฟ้า ชมพู
        [SerializeField] private Color sunsetHorizon = new Color(1.00f, 0.88f, 0.38f); // ขอบฟ้า เหลืองเด่นแบบตะวันตกดิน

        private GameObject sunsetBackdrop; // ฉากหลังไล่สี (สร้างตอนจบวัน)

        private void OnEnable() { if (flow != null) flow.DayEnded += OnDayEnded; } // เริ่มฟังเหตุการณ์จบวัน

        private void OnDisable() { if (flow != null) flow.DayEnded -= OnDayEnded; } // เลิกฟังเหตุการณ์จบวัน

        private void Start() => Apply(session != null ? session.CustomerIndex : 0); // ตั้งท้องฟ้าตามลูกค้าปัจจุบันตอนเริ่ม

        private void OnDayEnded() => Apply(int.MaxValue); // จบวันแล้ว ใช้ท้องฟ้าช่วงสุดท้าย

        /// <summary>แสดงท้องฟ้าตาม <paramref name="customersServed"/> (ไม่เกินช่วงสุดท้าย)</summary>
        public void Apply(int customersServed) // เปลี่ยนบรรยากาศ
        {
            int i = Mathf.Clamp(customersServed, 0, skyColours.Length - 1); // ตำแหน่งช่วงที่ใช้
            Color sky = skyColours[i]; // สีท้องฟ้าของช่วงนี้
            if (viewCamera != null) viewCamera.backgroundColor = sky; // ตั้งสีพื้นหลังกล้อง
            RenderSettings.fogColor = sky; // หมอกเป็นสีเดียวกับฟ้า
            if (i < ambientColours.Length) RenderSettings.ambientLight = ambientColours[i]; // ตั้งแสงรอบตัว
            if (sun != null && sunColours != null && i < sunColours.Length) sun.color = sunColours[i]; // ย้อมสีแดด
            if (sun != null && i < sunIntensities.Length) sun.intensity = sunIntensities[i]; // ตั้งความสว่างดวงอาทิตย์
            bool sunset = i == skyColours.Length - 1; // ช่วงสุดท้ายคือตอนจบวัน
            if (sunset && sunsetBackdrop == null) BuildSunsetBackdrop(); // สร้างฉากหลังครั้งแรก
            if (sunsetBackdrop != null) sunsetBackdrop.SetActive(sunset); // โชว์เฉพาะตอนจบวัน
        }

        private void BuildSunsetBackdrop() // ฉากหลังไล่สีน้ำเงิน-ม่วง-ส้ม ด้านหลังเมือง (UI ไม่โดนหมอก อาคารบังได้)
        {
            if (viewCamera == null) return; // ไม่มีกล้อง
            var tex = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; // เท็กซ์เจอร์แนวตั้ง 64 พิกเซล
            for (int y = 0; y < 64; y++) // ไล่ทีละแถว ล่าง (0) ขึ้นบน
            {
                float t = y / 63f; // 0 = ล่างจอ, 1 = บนจอ (ฟ้าที่เห็นอยู่ช่วง 0.55-0.9 เหนือหลังคา)
                Color c = t < 0.55f ? sunsetHorizon : t < 0.72f ? Color.Lerp(sunsetHorizon, sunsetMiddle, (t - 0.55f) / 0.17f) : Color.Lerp(sunsetMiddle, sunsetTop, (t - 0.72f) / 0.28f); // ส้มเหนือหลังคา > ม่วง > น้ำเงินด้านบน
                tex.SetPixel(0, y, c); // ใส่สีแถวนี้
            }
            tex.Apply(); // ส่งขึ้นการ์ดจอ
            sunsetBackdrop = new GameObject("SunsetBackdrop"); // วัตถุฉากหลัง
            Canvas canvas = sunsetBackdrop.AddComponent<Canvas>(); // Canvas ผูกกับกล้อง
            canvas.renderMode = RenderMode.ScreenSpaceCamera; // วาดที่ระยะห่างจากกล้อง
            canvas.worldCamera = viewCamera; // กล้องของร้าน
            canvas.planeDistance = viewCamera.farClipPlane * 0.95f; // ไกลสุด อยู่หลังเมือง
            canvas.sortingOrder = -100; // วาดก่อนสิ่งอื่น
            var img = new GameObject("Gradient").AddComponent<UnityEngine.UI.RawImage>(); // ภาพไล่สี
            img.transform.SetParent(sunsetBackdrop.transform, false); // ใส่ใน Canvas
            img.texture = tex; // ใช้เท็กซ์เจอร์ไล่สี
            img.raycastTarget = false; // ไม่รับคลิก
            RectTransform rt = img.rectTransform; // ตำแหน่งภาพ
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; // ยืดเต็มจอ
            rt.offsetMin = rt.offsetMax = Vector2.zero; // ไม่มีขอบ
        }
    }
}
```

</details>

<details>
<summary><b>ShopStrings.cs</b> (59 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ ScriptableObject

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ข้อความภาษาอังกฤษทั้งหมดบนหน้าจอร้าน โค้ดจึงไม่มีข้อความ UI ฝังอยู่ เกมเป็นภาษาอังกฤษอย่างเดียว
    /// ประโยคของลูกค้าอยู่ใน <see cref="CustomerData"/> (story-002)
    /// </summary>
    [CreateAssetMenu(fileName = "ShopStrings", menuName = "Weather For Sale/Shop/Strings")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class ShopStrings : ScriptableObject // ไฟล์ข้อความของร้าน
    {
        [Header("Dialog")] // หัวข้อใน Inspector
        [Tooltip("Speaker prefix. {0} = customer name. Rich text allowed.")] // คำอธิบายใน Inspector
        public string dialogSpeakerFormat = "<b>{0}:</b> "; // รูปแบบชื่อผู้พูดหน้าประโยค

        [Header("Prompts")] // หัวข้อใน Inspector
        [Tooltip("Shown while waiting for the player to open the map.")] // คำอธิบายใน Inspector
        public string idlePrompt = "Tap the map board to choose where to go"; // ข้อความชวนให้กดกระดานแผนที่
        [Tooltip("Shown while the bottle waits on the counter.")] // คำอธิบายใน Inspector
        public string deliverPrompt = "Tap the bottle to hand it over"; // ข้อความชวนให้กดส่งขวด

        [Header("Map panel")] // หัวข้อใน Inspector
        public string mapPanelTitle = "Choose a map"; // หัวข้อหน้าต่างเลือกแผนที่

        [Header("Loading")] // หัวข้อใน Inspector
        public string loadingLabel = "Loading…"; // ข้อความหน้าโหลด

        [Header("Pause")] // หัวข้อใน Inspector
        public string pauseTitle = "Paused"; // หัวข้อเมนูหยุดเกม
        public string volumeAllLabel = "All"; // ป้ายเสียงรวม
        public string volumeMusicLabel = "Music"; // ป้ายเสียงเพลง
        public string volumeSfxLabel = "SFX"; // ป้ายเสียงเอฟเฟกต์
        public string backLabel = "Back"; // ป้ายปุ่มกลับ
        public string menuLabel = "Menu"; // ป้ายปุ่มไปเมนูหลัก

        [Header("Achievement book")] // หัวข้อใน Inspector
        public string achievementsTitle = "Achievements"; // หัวข้อสมุดความสำเร็จ
        public string achievementDie10 = "Die 10 times"; // ความสำเร็จ ตาย 10 ครั้ง
        public string achievementStars12 = "Earn 12 stars"; // ความสำเร็จ เก็บ 12 ดาว
        public string achievementNormalEnding = "Normal Ending"; // ความสำเร็จ ฉากจบปกติ
        public string achievementTrueEnding = "True Ending"; // ความสำเร็จ ฉากจบจริง

        [Header("End of day (placeholder until story 006)")] // หัวข้อใน Inspector
        public string endOfDayTitle = "End of day"; // หัวข้อจบวัน
        public string endOfDayBody = "Every customer has been served."; // ข้อความจบวัน

        /// <summary>ข้อความของความสำเร็จ <paramref name="id"/></summary>
        public string AchievementLabel(AchievementId id) // หาข้อความตามชนิดความสำเร็จ
        {
            switch (id) // เลือกตามชนิด
            {
                case AchievementId.Die10Times: return achievementDie10; // ตาย 10 ครั้ง
                case AchievementId.Earn12Stars: return achievementStars12; // เก็บ 12 ดาว
                case AchievementId.NormalEnding: return achievementNormalEnding; // ฉากจบปกติ
                default: return achievementTrueEnding; // ที่เหลือคือฉากจบจริง
            }
        }
    }
}
```

</details>

<details>
<summary><b>ShopUiConfig.cs</b> (62 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ ScriptableObject และ Color

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ค่าเวลาและการเคลื่อนไหวในร้านที่นักออกแบบปรับได้: ลูกค้าเลื่อน/โยก/กระโดด, ตัวพิมพ์ทีละตัว,
    /// เอฟเฟกต์ชี้ของที่กดได้, ขวดในหน้าโหลด และชื่อ scene หน้าแรก (story-002)
    /// </summary>
    [CreateAssetMenu(fileName = "ShopUiConfig", menuName = "Weather For Sale/Shop/UI Config")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class ShopUiConfig : ScriptableObject // ไฟล์ตั้งค่า UI ของร้าน
    {
        [Header("Customer motion")] // หัวข้อใน Inspector
        [Tooltip("Seconds a customer takes to slide in to the counter.")] // คำอธิบายใน Inspector
        [Min(0.01f)] public float slideInSeconds = 1.2f; // เวลาลูกค้าเลื่อนเข้าเคาน์เตอร์

        [Tooltip("Seconds a customer takes to slide away after being served.")] // คำอธิบายใน Inspector
        [Min(0.01f)] public float slideOutSeconds = 1.2f; // เวลาลูกค้าเลื่อนออกหลังได้ขวด

        [Tooltip("Total seconds of the happy hop when the bottle is handed over.")] // คำอธิบายใน Inspector
        [Min(0.01f)] public float hopSeconds = 0.6f; // เวลารวมของท่ากระโดดดีใจ

        [Tooltip("Number of hops inside hopSeconds.")] // คำอธิบายใน Inspector
        [Min(1)] public int hopCount = 2; // จำนวนครั้งที่กระโดด

        [Tooltip("Peak height of each hop, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float hopHeight = 0.18f; // ความสูงของการกระโดด

        [Tooltip("Gentle idle bob height, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float bobAmplitude = 0.015f; // ความสูงการโยกตัวตอนยืนรอ

        [Tooltip("Idle bob cycles per second.")] // คำอธิบายใน Inspector
        [Min(0f)] public float bobFrequency = 0.6f; // ความถี่การโยกตัว

        [Tooltip("Small up/down waddle while sliding, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float slideWaddleHeight = 0.04f; // ความสูงการเดินเตาะแตะตอนเลื่อน

        [Tooltip("Waddle steps per second while sliding.")] // คำอธิบายใน Inspector
        [Min(0f)] public float slideWaddleFrequency = 3f; // จำนวนก้าวเตาะแตะต่อวินาที

        [Header("Dialog")] // หัวข้อใน Inspector
        [Tooltip("Seconds per character of the typewriter effect.")] // คำอธิบายใน Inspector
        [Min(0f)] public float typewriterSecondsPerChar = 0.03f; // เวลาต่อหนึ่งตัวอักษรตอนพิมพ์ข้อความ

        [Header("Clickable props")] // หัวข้อใน Inspector
        [Tooltip("Scale multiplier of a hovered/pressed clickable prop (map board, bottle, book).")] // คำอธิบายใน Inspector
        [Min(1f)] public float hoverScale = 1.06f; // ขยายของเมื่อชี้หรือกด

        [Tooltip("Colour multiplier applied to a hovered clickable prop.")] // คำอธิบายใน Inspector
        public Color hoverTint = new Color(1.25f, 1.18f, 1.0f, 1f); // สีที่คูณเพิ่มตอนชี้ของ

        [Tooltip("How fast the hover scale eases in and out, per second.")] // คำอธิบายใน Inspector
        [Min(0.01f)] public float hoverEaseSpeed = 10f; // ความเร็วการขยาย/หดตอนชี้

        [Header("Loading screen")] // หัวข้อใน Inspector
        [Tooltip("Sam's running animation speed on the Loading screen (1 = normal run).")] // คำอธิบายใน Inspector
        [Min(0.1f)] public float loadingRunSpeed = 1f; // ความเร็วท่าวิ่งของแซมในหน้าโหลด

        [Header("Scenes")] // หัวข้อใน Inspector
        [Tooltip("Title scene loaded by the Pause menu's Menu button. Does not exist until story 006; the button stays greyed out while the scene is not in Build Settings.")] // คำอธิบายใน Inspector
        public string titleSceneName = "Title"; // ชื่อ scene หน้าแรก
    }
}
```

</details>


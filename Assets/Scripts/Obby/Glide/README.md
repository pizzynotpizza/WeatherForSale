# ระบบร่อน (Glide) (`Assets/Scripts/Obby/Glide`)

> ร่อนผ่านหุบเขาด้วยเครื่องร่อน: โซนเริ่มร่อน ลมยก ที่ลงจอด และมือจับเครื่องร่อน

**ไฟล์ในโฟลเดอร์นี้:** 5 script · 597 บรรทัด

## สารบัญ

1. [ตารางสรุป script](#ตารางสรุป-script)
2. [รายละเอียดแต่ละ script](#รายละเอียดแต่ละ-script)
3. [โค้ดทั้งหมด](#โค้ดทั้งหมด)

## ตารางสรุป script

| Script | ใช้ทำอะไรในเกม | ทำงานยังไง (ฟังก์ชันหลัก) | ค่าที่ตั้งได้ใน Inspector | บรรทัด |
|---|---|---|---|---|
| [GlideHandsIK.cs](#glidehandsikcs) | ขณะร่อน ยกแขนขึ้นและวางมือบนเสาจับสองข้างของเครื่องร่อน และให้ขาห้อยแกว่งแบบลูกตุ้ม (`PlayerAnimator` ค้างท่ายืนตอนร่อน). ใช้ humanoid IK (base layer ต้องเปิด IK Pass). เสาอยู่บนแกน X ของเครื่องร่อนที่ +-`gripHalfWidth` (`GlideMode.Glider`). ค่อย ๆ เฟดเข้าออก. | `Awake`, `MeasureHand`, `SetGrip`, `OnAnimatorIK`, `SetWeights` | `gripHalfWidth`, `blendSpeed`, `elbowHint`, `footRest`, `footSwing`, `swingPeriod`, `kneeHint`, `palmClearance` … | 131 |
| [GlideLandingZone.cs](#glidelandingzonecs) | อากาศเหนือขอบที่ลงจอด: ผู้เล่นที่ร่อนเข้ามาจะหยุดร่อน (`GlideMode.End` แบบลงจอด) แล้วตกลงบนขอบตามปกติ. ให้สูงเกินเพดานร่อนเพื่อไม่ให้บินข้ามได้. Implements: story-004 Valley 1. | `OnTriggerEnter`, `OnTriggerStay`, `TryLand` | - | 23 |
| [GlideMode.cs](#glidemodecs) | การร่อนของผู้เล่น. ถูกเพิ่มโดย `GlideZone` แรกที่ผู้เล่นเข้าไป แล้วใช้ซ้ำ. ขณะร่อน การเดิน/กระโดด/ แรงโน้มถ่วงของ `PlayerController` ถูกพักไว้ และคอมโพเนนต์นี้ขยับ `CharacterController` เอง: บินไปหน้าอัตโนมัติ, A/D เลี้ยว, W (หรือกดกระโดดค้าง) ไต่ (ไม่เกินเพดา | `Begin`, `End`, `AddUpdraft` | `RequiresPad`, `Velocity`, `Glider`, `CeilingY` | 261 |
| [GlideUpdraft.cs](#glideupdraftcs) | เสาลมพัดขึ้นสำหรับคนร่อน: ขณะผู้เล่นที่ร่อนอยู่ในขอบเขต จะถูกยก (`GlideMode.AddUpdraft`). แรงยกหยุดที่ด้านบนของกล่อง จึงไม่ควรสูงกว่าเพดานร่อน. ไม่มีผลกับคนเดิน. เช็คด้วย bounds ทุกเฟรม (ไม่ใช้ trigger exit) จึงไม่ค้างแรงยกหลังเกิดใหม่. Implements: story-004 V | `Awake`, `OnTriggerEnter`, `Update` | `liftSpeed`, `liftAcceleration`, `probeHeight` | 43 |
| [GlideZone.cs](#glidezonecs) | trigger เริ่มร่อนที่อยู่เลยขอบหน้าผา: ผู้เล่นที่เดิน/กระโดดออกมาเข้าโซนนี้จะเริ่มร่อน (`GlideMode`, เพิ่มให้ผู้เล่นตอนใช้ครั้งแรก). โซนเก็บค่าปรับของการร่อน จึงปรับแต่ละช่วงแยกกันได้. บินตามทิศ forward ของ transform และไม่สูงเกิน `CeilingY`. Implements: story- | `OnTriggerEnter`, `OnTriggerStay`, `TryStart` | `LandingApron`, `LandingApron`, `LandingPad`, `ceilingHeight`, `ceilingSoftBand`, `ceilingPushSpeed`, `cruiseSpeed`, `climbForwardSpeed` … | 139 |

## รายละเอียดแต่ละ script

### GlideHandsIK.cs

- **class `GlideHandsIK`** — ขณะร่อน ยกแขนขึ้นและวางมือบนเสาจับสองข้างของเครื่องร่อน และให้ขาห้อยแกว่งแบบลูกตุ้ม (`PlayerAnimator` ค้างท่ายืนตอนร่อน). ใช้ humanoid IK (base layer ต้องเปิด IK Pass). เสาอยู่บนแกน X ของเครื่องร่อนที่ +-`gripHalfWidth` (`GlideMode.Glider`). ค่อย ๆ เฟดเข้าออก. เป็นภาพอย่างเดียว อยู่บนโมเดลคู่กับ Animator. Implements: story-004 Valley 1.
- **struct `Hand`** — แกนของมือในท่า bind (local ของกระดูกมือ) และความยาวข้อมือถึงข้อนิ้ว

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `gripHalfWidth` | `float` | `0.32f` | ครึ่งความกว้างที่จับ |
| `blendSpeed` | `float` | `6f` | น้ำหนัก IK ต่อวินาที |
| `elbowHint` | `Vector3` | `new Vector3(0.6f, 1.0f, 0f)` | ให้ศอกกางออกข้าง |
| `footRest` | `Vector3` | `new Vector3(0.09f, 0.1f, -0.1f)` | เท้าห้อยหลังสะโพก |
| `footSwing` | `float` | `0.13f` | แกว่งหน้า-หลังกี่เมตร |
| `swingPeriod` | `float` | `1.6f` | วินาทีต่อรอบแกว่ง |
| `kneeHint` | `Vector3` | `new Vector3(0.12f, 0.35f, 0.45f)` | ให้เข่าไปข้างหน้าเล็กน้อย |
| `palmClearance` | `float` | `0.035f` | ฝ่ามือห่างแกนเสา |
| `barAcrossHand` | `float` | `0.55f` | สัดส่วนจากข้อมือ |
| `LocalFrame` | `Quaternion` | - | forward = หน้าฝ่ามือ, up = ทิศนิ้ว (local ของกระดูก) |
| `Palm` | `float` | - | ความยาวมือ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `MeasureHand` | private | อ่านแกนมือจากท่า bind (กางแขน คว่ำมือ). rig ไม่มีกระดูกนิ้ว จึงให้นิ้วชี้ตามแขนท่อนล่าง และฝ่ามือคว่ำลง; ความยาวมือประมาณ 0.4 ของแขนท่อนล่าง. |
| `SetGrip` | private | เป้า IK ของมือบนเสา: นิ้วชี้ขึ้นตามเครื่องร่อน ฝ่ามือหันออกแนบด้านในเสา จับที่ `barAcrossHand` ของความยาวมือ. `side` = -1 เสาซ้าย, +1 เสาขวา. |
| `OnAnimatorIK` | private | Unity เรียกตอนคำนวณ IK |
| `SetWeights` | private | ตั้งน้ำหนัก IK ทุกส่วน |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่มีกระดูกใช้ค่าสำรอง
- หา GlideMode (ถูกเพิ่มตอนร่อนครั้งแรก)
- ไม่ได้ร่อน

### GlideLandingZone.cs

- **class `GlideLandingZone`** — อากาศเหนือขอบที่ลงจอด: ผู้เล่นที่ร่อนเข้ามาจะหยุดร่อน (`GlideMode.End` แบบลงจอด) แล้วตกลงบนขอบตามปกติ. ให้สูงเกินเพดานร่อนเพื่อไม่ให้บินข้ามได้. Implements: story-004 Valley 1.

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `OnTriggerEnter` | private | เข้ามาแล้วลองให้ลงจอด |
| `OnTriggerStay` | private | ยังอยู่ข้างในก็ลองซ้ำ |
| `TryLand` | private | หยุดร่อนถ้าผู้เล่นกำลังร่อน |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่ได้ร่อนก็ข้าม
- จบการร่อนแบบลงจอด

### GlideMode.cs

- **class `GlideMode`** — การร่อนของผู้เล่น. ถูกเพิ่มโดย `GlideZone` แรกที่ผู้เล่นเข้าไป แล้วใช้ซ้ำ. ขณะร่อน การเดิน/กระโดด/ แรงโน้มถ่วงของ `PlayerController` ถูกพักไว้ และคอมโพเนนต์นี้ขยับ `CharacterController` เอง: บินไปหน้าอัตโนมัติ, A/D เลี้ยว, W (หรือกดกระโดดค้าง) ไต่ (ไม่เกินเพดาน), S ดิ่ง, ไม่กดก็ร่วงช้า ๆ. จบเมื่อแตะพื้น, เข้า `GlideLandingZone`, ชนด้านข้าง หรือเกิดใหม่ (`PlayerController.TeleportTo`). อินพุตมาจาก `PlayerController.MoveInput`. Implements: story-004 Valley 1 "Canyon glide".

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `RequiresPad` | `bool` | `> zone != null && zone.LandingApron != n` | ช่วงร่อนนี้ต้องลงบนแท่นเท่านั้นไหม |
| `Velocity` | `Vector3` | `> IsGliding ? forward * forwardSpeed + r` | รวมความเร็วทุกแกน |
| `Glider` | `Transform` | `> IsGliding ? glider : null` | ส่งเครื่องร่อนเฉพาะตอนร่อน |
| `CeilingY` | `float` | `> ceilingY` | เพดานของการร่อนนี้ |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `GlideStarted` — เกิดเมื่อเริ่มร่อน
- `GlideEnded` — เกิดเมื่อจบการร่อน; true ถ้าจบด้วยการลงจอด

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `OnEnable` | private | เปิดใช้งาน |
| `OnDisable` | private | ปิดใช้งาน |
| `Begin` | public | เริ่มร่อนด้วยค่าของ `from`. ไม่ทำงานถ้าร่อนอยู่หรือควบคุมไม่ได้. คืน true เมื่อเริ่มได้ |
| `End` | public | จบการร่อนและคืนการควบคุมให้ `PlayerController`. ลงจอดจะเก็บความเร็วแนวราบบางส่วน (`GlideZone.LandingSpeedKeep`); ชนจะตกตรงลง. ไม่ได้ร่อนก็ไม่ทำอะไร. |
| `AddUpdraft` | public | ยกเครื่องร่อนเฉพาะการอัปเดตครั้งถัดไป (เสาลม): ต้องเรียกทุกเฟรม. ความเร็วแนวตั้งถูกดึงเข้าหา `upSpeed` ด้วย `acceleration`. เพดานยังชนะเสมอ. |
| `ClearUpdraft` | private | ล้างลมยก |
| `OnTeleported` | private | ถูกย้าย (เกิดใหม่) ก็หยุดร่อน |
| `Update` | private | ทุกเฟรม |
| `Face` | private | หันตัวผู้เล่นตามทิศบิน |
| `PoseGlider` | private | เอียงและเชิดเครื่องร่อน |
| `AttachGlider` | private | ติดเครื่องร่อนเข้ากับผู้เล่น |

**เงื่อนไขที่ใช้ในการทำงาน**

- ฟังตอนผู้เล่นถูกย้าย
- เลิกฟัง
- เริ่มไม่ได้
- กันทิศเป็นศูนย์
- หากล้องหลัก
- มีกล้องก็ให้ตามอัตโนมัติ
- ไม่ได้ร่อนก็ข้าม
- คืนการเดิน (หลังเกิดใหม่ถูกคืนไปแล้ว)
- มีเครื่องร่อน
- กล้องกลับปกติ
- โซนหาย
- เกมหยุดอยู่ก็ข้าม
- ด่านจบ: ลอยนิ่งรอเปลี่ยนฉาก
- อยู่ในเสาลม
- เหนือเพดานถูกกดลง
- ระหว่างขยับอาจจบการร่อนไปแล้ว
- ร่อนช่วงสุดท้าย: ห้ามบินออกนอกด่าน
- เลยเส้นชัย หรือออกข้างด่าน
- แตะพื้นด้านล่าง
- ชนผนังด้านข้าง: ร่วงลง
- ช้ามากก็ไม่หัน
- ไม่มีเครื่องร่อนก็ข้าม
- ซ่อนอันเก่าถ้าเปลี่ยน
- ไม่มีโมเดลก็จบ

### GlideUpdraft.cs

- **class `GlideUpdraft`** — เสาลมพัดขึ้นสำหรับคนร่อน: ขณะผู้เล่นที่ร่อนอยู่ในขอบเขต จะถูกยก (`GlideMode.AddUpdraft`). แรงยกหยุดที่ด้านบนของกล่อง จึงไม่ควรสูงกว่าเพดานร่อน. ไม่มีผลกับคนเดิน. เช็คด้วย bounds ทุกเฟรม (ไม่ใช้ trigger exit) จึงไม่ค้างแรงยกหลังเกิดใหม่. Implements: story-004 Valley 1.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `liftSpeed` | `float` | `8f` | ความเร็วที่ลมดึงขึ้น |
| `liftAcceleration` | `float` | `20f` | เร่งความเร็วแนวตั้งเร็วแค่ไหน |
| `probeHeight` | `float` | `0.7f` | จุดกลางตัวที่ใช้เช็ค |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | เก็บ collider ไว้ใช้ |
| `OnTriggerEnter` | private | มีอะไรเข้ามา |
| `Update` | private | ทุกเฟรม |

**เงื่อนไขที่ใช้ในการทำงาน**

- จำผู้เล่นไว้
- ยังไม่มีผู้เล่นก็ข้าม
- หา GlideMode ไม่เจอก็ข้าม
- ไม่ได้ร่อนก็ข้าม
- อยู่นอกเสาลมก็ข้าม

### GlideZone.cs

- **class `GlideZone`** — trigger เริ่มร่อนที่อยู่เลยขอบหน้าผา: ผู้เล่นที่เดิน/กระโดดออกมาเข้าโซนนี้จะเริ่มร่อน (`GlideMode`, เพิ่มให้ผู้เล่นตอนใช้ครั้งแรก). โซนเก็บค่าปรับของการร่อน จึงปรับแต่ละช่วงแยกกันได้. บินตามทิศ forward ของ transform และไม่สูงเกิน `CeilingY`. Implements: story-004 Valley 1.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `LandingApron` | `Collider` | `> landingApron` | พื้นก่อนเส้นชัย |
| `LandingApron` | `Collider` | `> landingApron` | พื้นก่อนเส้นชัย |
| `LandingPad` | `Collider` | `> landingPad` | แท่นเส้นชัย |
| `ceilingHeight` | `float` | `2.5f` | เพดานเหนือจุดกำเนิดโซน |
| `ceilingSoftBand` | `float` | `1.0f` | ช่วงที่แรงไต่ค่อย ๆ หมด |
| `ceilingPushSpeed` | `float` | `2.5f` | กดลงเมื่อสูงเกินเพดาน |
| `cruiseSpeed` | `float` | `8f` | ความเร็วปกติ |
| `climbForwardSpeed` | `float` | `7f` | ไต่แล้วช้าลง |
| `diveForwardSpeed` | `float` | `9.5f` | ดิ่งแล้วเร็วขึ้น |
| `entryForwardSpeed` | `float` | `7f` | ความเร็วต่ำสุดตอนเริ่ม |
| `forwardAcceleration` | `float` | `4f` | เข้าหาความเร็วเป้าเร็วแค่ไหน |
| `steerSpeed` | `float` | `6f` | ความเร็วเลี้ยว |
| `steerAcceleration` | `float` | `16f` | ความเร่งเลี้ยว |
| `sinkSpeed` | `float` | `1.1f` | ร่วงช้า ๆ เมื่อไม่กด |
| `climbSpeed` | `float` | `2.6f` | กด W ไต่ขึ้น |
| `diveSpeed` | `float` | `5f` | กด S ดิ่งลง |
| `verticalAcceleration` | `float` | `7f` | เข้าหาความเร็วแนวตั้งเร็วแค่ไหน |
| `maxEntryClimbSpeed` | `float` | `1.5f` | เก็บแรงกระโดดได้สูงสุด |
| `landingSpeedKeep` | `float` | `0.5f` | สัดส่วนความเร็วหลังลงจอด |
| `turnSpeedDegrees` | `float` | `360f` | องศาต่อวินาที |
| `gliderVisual` | `Transform` | - | เครื่องร่อนที่แสดง |
| `gliderOffset` | `Vector3` | `new Vector3(0f, 1.26f, 0.08f)` | ตำแหน่งบนตัวผู้เล่น |
| `maxBankDegrees` | `float` | `25f` | เอียงตอนเลี้ยวสุด |
| `maxPitchDegrees` | `float` | `15f` | เชิด/ก้มหัวสูงสุด |
| `cameraDistance` | `float` | `6f` | กล้องอยู่หลังผู้เล่น |
| `cameraPitch` | `float` | `10f` | มุมก้มกล้องตอนร่อน |
| `cameraSharpness` | `float` | `3f` | กล้องตามเร็วแค่ไหน |
| `CeilingY` | `float` | `> transform.position.y + ceilingHeight` | เพดานในพิกัดโลก |
| `CeilingSoftBand` | `float` | `> ceilingSoftBand` | ช่วงลดแรงไต่ |
| `CeilingPushSpeed` | `float` | `> ceilingPushSpeed` | แรงกดลง |
| `CruiseSpeed` | `float` | `> cruiseSpeed` | ความเร็วปกติ |
| `ClimbForwardSpeed` | `float` | `> climbForwardSpeed` | ความเร็วตอนไต่ |
| `DiveForwardSpeed` | `float` | `> diveForwardSpeed` | ความเร็วตอนดิ่ง |
| `EntryForwardSpeed` | `float` | `> entryForwardSpeed` | ความเร็วเริ่ม |
| `ForwardAcceleration` | `float` | `> forwardAcceleration` | ความเร่งไปหน้า |
| `SteerSpeed` | `float` | `> steerSpeed` | ความเร็วเลี้ยว |
| `SteerAcceleration` | `float` | `> steerAcceleration` | ความเร่งเลี้ยว |
| `SinkSpeed` | `float` | `> sinkSpeed` | ความเร็วร่วง |
| `ClimbSpeed` | `float` | `> climbSpeed` | ความเร็วไต่ |
| `DiveSpeed` | `float` | `> diveSpeed` | ความเร็วดิ่ง |
| `VerticalAcceleration` | `float` | `> verticalAcceleration` | ความเร่งแนวตั้ง |
| `MaxEntryClimbSpeed` | `float` | `> maxEntryClimbSpeed` | แรงกระโดดที่เก็บ |
| `LandingSpeedKeep` | `float` | `> landingSpeedKeep` | ความเร็วหลังลง |
| `TurnSpeedDegrees` | `float` | `> turnSpeedDegrees` | ความเร็วหันตัว |
| `GliderVisual` | `Transform` | `> gliderVisual` | โมเดลเครื่องร่อน |
| `GliderOffset` | `Vector3` | `> gliderOffset` | ตำแหน่งเครื่องร่อน |
| `MaxBankDegrees` | `float` | `> maxBankDegrees` | มุมเอียงสูงสุด |
| `MaxPitchDegrees` | `float` | `> maxPitchDegrees` | มุมเชิดสูงสุด |
| `CameraDistance` | `float` | `> cameraDistance` | ระยะกล้อง |
| `CameraPitch` | `float` | `> cameraPitch` | มุมกล้อง |
| `CameraSharpness` | `float` | `> cameraSharpness` | ความไวกล้อง |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `OnTriggerEnter` | private | เข้ามาแล้วลองเริ่มร่อน |
| `OnTriggerStay` | private | ยังอยู่ข้างในก็ลองซ้ำ |
| `TryStart` | private | เริ่มร่อนถ้าผู้เล่นลอยอยู่ |

**เงื่อนไขที่ใช้ในการทำงาน**

- ต้องลอยอยู่และควบคุมได้
- ไม่มี GlideMode ก็เพิ่ม

## โค้ดทั้งหมด

โค้ดเต็มของทุก script ในโฟลเดอร์นี้ ทุกบรรทัดมีคำอธิบายภาษาไทยท้ายบรรทัด (`// ...`)

<details>
<summary><b>GlideHandsIK.cs</b> (131 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ขณะร่อน ยกแขนขึ้นและวางมือบนเสาจับสองข้างของเครื่องร่อน และให้ขาห้อยแกว่งแบบลูกตุ้ม
    /// (<see cref="PlayerAnimator"/> ค้างท่ายืนตอนร่อน). ใช้ humanoid IK (base layer ต้องเปิด IK Pass).
    /// เสาอยู่บนแกน X ของเครื่องร่อนที่ +-<see cref="gripHalfWidth"/> (<see cref="GlideMode.Glider"/>). ค่อย ๆ เฟดเข้าออก.
    /// เป็นภาพอย่างเดียว อยู่บนโมเดลคู่กับ Animator. Implements: story-004 Valley 1.
    /// </summary>
    [RequireComponent(typeof(Animator))] // ต้องมี Animator
    public sealed class GlideHandsIK : MonoBehaviour // IK มือและขาตอนร่อน
    {
        [SerializeField, Min(0f), Tooltip("Distance of each handle pole from the glider's centre line, metres.")] // ระยะเสาจากกึ่งกลาง
        private float gripHalfWidth = 0.32f; // ครึ่งความกว้างที่จับ

        [SerializeField, Min(0.1f), Tooltip("How fast the arms blend onto / off the bar, weight per second.")] // ความเร็วเฟด
        private float blendSpeed = 6f; // น้ำหนัก IK ต่อวินาที

        [SerializeField, Tooltip("Elbow hint, model-local metres from the shoulder line centre (X is mirrored per arm): elbows out to the sides and slightly back.")] // ตำแหน่งชี้ศอก
        private Vector3 elbowHint = new Vector3(0.6f, 1.0f, 0f); // ให้ศอกกางออกข้าง

        [Header("Legs")] // หมวดขา
        [SerializeField, Tooltip("Where each foot hangs at rest, model-local metres (X mirrored per leg): a little apart, lifted and behind the hips.")] // ตำแหน่งเท้าพัก
        private Vector3 footRest = new Vector3(0.09f, 0.1f, -0.1f); // เท้าห้อยหลังสะโพก

        [SerializeField, Min(0f), Tooltip("Forward / back swing of each foot, metres (the legs swing in opposite phase).")] // ระยะแกว่งเท้า
        private float footSwing = 0.13f; // แกว่งหน้า-หลังกี่เมตร

        [SerializeField, Min(0.01f), Tooltip("Seconds per full leg swing.")] // คาบแกว่งขา
        private float swingPeriod = 1.6f; // วินาทีต่อรอบแกว่ง

        [SerializeField, Tooltip("Knee hint, model-local metres (X mirrored per leg): knees a little forward.")] // ตำแหน่งชี้เข่า
        private Vector3 kneeHint = new Vector3(0.12f, 0.35f, 0.45f); // ให้เข่าไปข้างหน้าเล็กน้อย

        private Animator animator; // Animator ของโมเดล
        private GlideMode glide; // โหมดร่อนของผู้เล่น
        private float weight; // น้ำหนัก IK ปัจจุบัน

        [Header("Grip")] // หมวดการจับ
        [SerializeField, Min(0f), Tooltip("Bar radius plus a little: the palm sits this far inside the pole's centre line (on Sam's side), metres.")] // ระยะฝ่ามือจากเสา
        private float palmClearance = 0.035f; // ฝ่ามือห่างแกนเสา

        [SerializeField, Range(0f, 1f), Tooltip("Where the bar crosses the hand, as a fraction of the hand's length from the wrist (Sam's rig has no finger bones, so the flat hand is placed, not curled).")] // ตำแหน่งเสาบนมือ
        private float barAcrossHand = 0.55f; // สัดส่วนจากข้อมือ

        private Hand left, right; // ข้อมูลมือซ้ายและขวา

        /// <summary>แกนของมือในท่า bind (local ของกระดูกมือ) และความยาวข้อมือถึงข้อนิ้ว</summary>
        private struct Hand // ข้อมูลมือ
        {
            public Quaternion LocalFrame; // forward = หน้าฝ่ามือ, up = ทิศนิ้ว (local ของกระดูก)
            public float Palm; // ความยาวมือ
        }

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            animator = GetComponent<Animator>(); // เก็บ Animator
            left = MeasureHand(HumanBodyBones.LeftHand, HumanBodyBones.LeftLowerArm); // วัดมือซ้าย
            right = MeasureHand(HumanBodyBones.RightHand, HumanBodyBones.RightLowerArm); // วัดมือขวา
        }

        /// <summary>
        /// อ่านแกนมือจากท่า bind (กางแขน คว่ำมือ). rig ไม่มีกระดูกนิ้ว จึงให้นิ้วชี้ตามแขนท่อนล่าง
        /// และฝ่ามือคว่ำลง; ความยาวมือประมาณ 0.4 ของแขนท่อนล่าง.
        /// </summary>
        private Hand MeasureHand(HumanBodyBones hand, HumanBodyBones forearm) // วัดแกนและขนาดมือ
        {
            Transform h = animator.GetBoneTransform(hand), f = animator.GetBoneTransform(forearm); // กระดูกมือและแขนล่าง
            if (h == null || f == null) return new Hand { LocalFrame = Quaternion.identity, Palm = 0.06f }; // ไม่มีกระดูกใช้ค่าสำรอง
            Vector3 fingers = h.InverseTransformDirection(h.position - f.position).normalized; // ทิศนิ้ว
            Vector3 palm = Vector3.ProjectOnPlane(h.InverseTransformDirection(Vector3.down), fingers).normalized; // ทิศหน้าฝ่ามือ
            return new Hand { LocalFrame = Quaternion.LookRotation(palm, fingers), Palm = Vector3.Distance(h.position, f.position) * 0.4f }; // ส่งข้อมูลมือ
        }

        /// <summary>
        /// เป้า IK ของมือบนเสา: นิ้วชี้ขึ้นตามเครื่องร่อน ฝ่ามือหันออกแนบด้านในเสา จับที่ <see cref="barAcrossHand"/>
        /// ของความยาวมือ. <paramref name="side"/> = -1 เสาซ้าย, +1 เสาขวา.
        /// </summary>
        private void SetGrip(AvatarIKGoal goal, Hand hand, Transform bar, float side) // วางมือบนเสา
        {
            Vector3 up = bar.up, outward = bar.right * side; // ทิศขึ้นและทิศออกด้านข้าง
            Quaternion world = Quaternion.LookRotation(outward, up) * Quaternion.Inverse(hand.LocalFrame); // มุมมือในโลก
            Vector3 wrist = bar.TransformPoint(side * gripHalfWidth, 0f, 0f) - up * hand.Palm * barAcrossHand - outward * palmClearance; // ตำแหน่งข้อมือ
            animator.SetIKPosition(goal, wrist); // ตั้งตำแหน่งมือ
            animator.SetIKRotation(goal, world); // ตั้งมุมมือ
        }

        private void OnAnimatorIK(int layerIndex) // Unity เรียกตอนคำนวณ IK
        {
            if (glide == null) glide = GetComponentInParent<GlideMode>(); // หา GlideMode (ถูกเพิ่มตอนร่อนครั้งแรก)
            Transform bar = glide != null ? glide.Glider : null; // เครื่องร่อนที่กำลังใช้
            weight = Mathf.MoveTowards(weight, bar != null ? 1f : 0f, blendSpeed * Time.deltaTime); // เฟดน้ำหนัก IK

            if (weight <= 0f || bar == null) // ไม่ได้ร่อน
            {
                SetWeights(0f); // ปิด IK ทั้งหมด
                return; // จบ
            }

            SetWeights(weight); // ตั้งน้ำหนัก IK
            SetGrip(AvatarIKGoal.LeftHand, left, bar, -1f); // มือซ้ายจับเสาซ้าย
            SetGrip(AvatarIKGoal.RightHand, right, bar, 1f); // มือขวาจับเสาขวา

            animator.SetIKHintPosition(AvatarIKHint.LeftElbow, transform.TransformPoint(new Vector3(-elbowHint.x, elbowHint.y, elbowHint.z))); // ชี้ศอกซ้าย
            animator.SetIKHintPosition(AvatarIKHint.RightElbow, transform.TransformPoint(elbowHint)); // ชี้ศอกขวา

            float phase = Time.time * 2f * Mathf.PI / swingPeriod; // เฟสการแกว่งขา
            float swing = Mathf.Sin(phase) * footSwing; // ระยะแกว่งหน้า-หลัง
            float lift = (1f - Mathf.Cos(2f * phase)) * 0.25f * footSwing; // ยกเท้าเล็กน้อยที่ปลายแกว่ง
            animator.SetIKPosition(AvatarIKGoal.LeftFoot, transform.TransformPoint(new Vector3(-footRest.x, footRest.y + lift, footRest.z + swing))); // เท้าซ้าย
            animator.SetIKPosition(AvatarIKGoal.RightFoot, transform.TransformPoint(new Vector3(footRest.x, footRest.y + lift, footRest.z - swing))); // เท้าขวา (แกว่งสลับ)
            animator.SetIKHintPosition(AvatarIKHint.LeftKnee, transform.TransformPoint(new Vector3(-kneeHint.x, kneeHint.y, kneeHint.z))); // ชี้เข่าซ้าย
            animator.SetIKHintPosition(AvatarIKHint.RightKnee, transform.TransformPoint(kneeHint)); // ชี้เข่าขวา
        }

        private void SetWeights(float w) // ตั้งน้ำหนัก IK ทุกส่วน
        {
            animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, w); // ตำแหน่งมือซ้าย
            animator.SetIKPositionWeight(AvatarIKGoal.RightHand, w); // ตำแหน่งมือขวา
            animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, w); // มุมมือซ้าย
            animator.SetIKRotationWeight(AvatarIKGoal.RightHand, w); // มุมมือขวา
            animator.SetIKHintPositionWeight(AvatarIKHint.LeftElbow, w); // ศอกซ้าย
            animator.SetIKHintPositionWeight(AvatarIKHint.RightElbow, w); // ศอกขวา
            animator.SetIKPositionWeight(AvatarIKGoal.LeftFoot, w); // เท้าซ้าย
            animator.SetIKPositionWeight(AvatarIKGoal.RightFoot, w); // เท้าขวา
            animator.SetIKHintPositionWeight(AvatarIKHint.LeftKnee, w); // เข่าซ้าย
            animator.SetIKHintPositionWeight(AvatarIKHint.RightKnee, w); // เข่าขวา
        }
    }
}
```

</details>

<details>
<summary><b>GlideLandingZone.cs</b> (23 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// อากาศเหนือขอบที่ลงจอด: ผู้เล่นที่ร่อนเข้ามาจะหยุดร่อน (<see cref="GlideMode.End"/> แบบลงจอด)
    /// แล้วตกลงบนขอบตามปกติ. ให้สูงเกินเพดานร่อนเพื่อไม่ให้บินข้ามได้. Implements: story-004 Valley 1.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class GlideLandingZone : MonoBehaviour // โซนลงจอดจากการร่อน
    {
        private void OnTriggerEnter(Collider other) => TryLand(other); // เข้ามาแล้วลองให้ลงจอด

        private void OnTriggerStay(Collider other) => TryLand(other); // ยังอยู่ข้างในก็ลองซ้ำ

        private static void TryLand(Collider other) // หยุดร่อนถ้าผู้เล่นกำลังร่อน
        {
            PlayerController player = other.GetComponentInParent<PlayerController>(); // หาผู้เล่น
            if (player == null || !player.TryGetComponent(out GlideMode glide) || !glide.IsGliding) return; // ไม่ได้ร่อนก็ข้าม
            if (!glide.RequiresPad) glide.End(true); // จบการร่อนแบบลงจอด
        }
    }
}
```

</details>

<details>
<summary><b>GlideMode.cs</b> (261 บรรทัด)</summary>

```csharp
using System; // ใช้ Action สำหรับ event
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// การร่อนของผู้เล่น. ถูกเพิ่มโดย <see cref="GlideZone"/> แรกที่ผู้เล่นเข้าไป แล้วใช้ซ้ำ. ขณะร่อน การเดิน/กระโดด/
    /// แรงโน้มถ่วงของ <see cref="PlayerController"/> ถูกพักไว้ และคอมโพเนนต์นี้ขยับ <see cref="CharacterController"/> เอง:
    /// บินไปหน้าอัตโนมัติ, A/D เลี้ยว, W (หรือกดกระโดดค้าง) ไต่ (ไม่เกินเพดาน), S ดิ่ง, ไม่กดก็ร่วงช้า ๆ.
    /// จบเมื่อแตะพื้น, เข้า <see cref="GlideLandingZone"/>, ชนด้านข้าง หรือเกิดใหม่ (<see cref="PlayerController.TeleportTo"/>).
    /// อินพุตมาจาก <see cref="PlayerController.MoveInput"/>. Implements: story-004 Valley 1 "Canyon glide".
    /// </summary>
    [RequireComponent(typeof(PlayerController))] // ต้องมีตัวควบคุมผู้เล่น
    [RequireComponent(typeof(CharacterController))] // ต้องมี CharacterController
    public sealed class GlideMode : MonoBehaviour // โหมดร่อน
    {
        /// <summary>มุมเชิดของเครื่องร่อนต่อความเร็วแนวตั้ง 1 m/s (องศา, จำกัดด้วยค่าสูงสุดของโซน)</summary>
        private const float PitchDegreesPerSpeed = 4f; // องศาต่อความเร็วแนวตั้ง

        private PlayerController player; // ตัวควบคุมผู้เล่น
        private CharacterController motor; // ตัวขยับตัวละคร
        private ThirdPersonCamera followCamera; // กล้องที่ตาม
        private GlideZone zone; // โซนที่เริ่มร่อน (เก็บค่าปรับ)
        private Transform glider; // โมเดลเครื่องร่อน

        private Vector3 forward = Vector3.forward; // ทิศบินไปข้างหน้า
        private Vector3 right = Vector3.right; // ทิศขวาของการบิน
        private float ceilingY; // ความสูงเพดาน
        private float forwardSpeed; // ความเร็วไปหน้า
        private float sideSpeed; // ความเร็วด้านข้าง
        private float verticalSpeed; // ความเร็วแนวตั้ง
        private float updraftSpeed; // ความเร็วลมยกของเฟรมนี้
        private float updraftAcceleration; // ความเร่งลมยกของเฟรมนี้

        /// <summary>true ขณะกำลังร่อน</summary>
        public bool RequiresPad => zone != null && zone.LandingApron != null && zone.LandingPad != null; // ช่วงร่อนนี้ต้องลงบนแท่นเท่านั้นไหม

        public bool IsGliding { get; private set; } // กำลังร่อนไหม

        /// <summary>ความเร็วร่อนในโลก (ศูนย์เมื่อไม่ได้ร่อน)</summary>
        public Vector3 Velocity => IsGliding ? forward * forwardSpeed + right * sideSpeed + Vector3.up * verticalSpeed : Vector3.zero; // รวมความเร็วทุกแกน

        /// <summary>โมเดลเครื่องร่อนขณะร่อน (จุดกำเนิดอยู่กลางเสาจับ แกน X ไปทางเสา) ไม่งั้น null</summary>
        public Transform Glider => IsGliding ? glider : null; // ส่งเครื่องร่อนเฉพาะตอนร่อน

        /// <summary>ความสูงเท้าที่ร่อนขึ้นไม่เกิน</summary>
        public float CeilingY => ceilingY; // เพดานของการร่อนนี้

        /// <summary>เกิดเมื่อเริ่มร่อน</summary>
        public event Action GlideStarted; // แจ้งว่าเริ่มร่อน

        /// <summary>เกิดเมื่อจบการร่อน; true ถ้าจบด้วยการลงจอด</summary>
        public event Action<bool> GlideEnded; // แจ้งว่าจบการร่อน

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            player = GetComponent<PlayerController>(); // เก็บตัวควบคุม
            motor = GetComponent<CharacterController>(); // เก็บตัวขยับ
        }

        private void OnEnable() // เปิดใช้งาน
        {
            if (player != null) player.Teleported += OnTeleported; // ฟังตอนผู้เล่นถูกย้าย
        }

        private void OnDisable() // ปิดใช้งาน
        {
            if (player != null) player.Teleported -= OnTeleported; // เลิกฟัง
            End(false); // หยุดร่อน
        }

        /// <summary>เริ่มร่อนด้วยค่าของ <paramref name="from"/>. ไม่ทำงานถ้าร่อนอยู่หรือควบคุมไม่ได้. คืน true เมื่อเริ่มได้</summary>
        public bool Begin(GlideZone from) // เริ่มร่อน
        {
            if (IsGliding || from == null || player == null || !player.ControlEnabled) return false; // เริ่มไม่ได้

            zone = from; // จำโซน
            forward = from.transform.forward; // ทิศของโซน
            forward.y = 0f; // ตัดแนวตั้งออก
            if (forward.sqrMagnitude < 0.0001f) forward = Vector3.forward; // กันทิศเป็นศูนย์
            forward.Normalize(); // ทำให้ยาว 1
            right = new Vector3(forward.z, 0f, -forward.x); // ทิศขวาตั้งฉาก
            ceilingY = from.CeilingY; // ตั้งเพดาน

            Vector3 v = player.Velocity; // ความเร็วผู้เล่นตอนเข้า
            forwardSpeed = Mathf.Clamp(Vector3.Dot(v, forward), from.EntryForwardSpeed, Mathf.Max(from.EntryForwardSpeed, from.DiveForwardSpeed)); // ความเร็วไปหน้าเริ่มต้น
            sideSpeed = Mathf.Clamp(Vector3.Dot(v, right), -from.SteerSpeed, from.SteerSpeed); // ความเร็วข้างเริ่มต้น
            verticalSpeed = Mathf.Clamp(v.y, -from.DiveSpeed, from.MaxEntryClimbSpeed); // ความเร็วแนวตั้งเริ่มต้น
            ClearUpdraft(); // ล้างลมยก

            player.SuspendMovement(); // พักการเดินปกติ
            IsGliding = true; // เริ่มร่อน
            WeatherForSale.Audio.GameAudio.PlayGlide(); // เสียงลมตอนกางเครื่องร่อน
            AttachGlider(from.GliderVisual, from.GliderOffset); // แสดงเครื่องร่อน

            if (followCamera == null && Camera.main != null) Camera.main.TryGetComponent(out followCamera); // หากล้องหลัก
            if (followCamera != null) // มีกล้องก็ให้ตามอัตโนมัติ
            {
                float yaw = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg; // มุมของทิศบิน
                followCamera.BeginAutoFollow(yaw, from.CameraPitch, from.CameraDistance, from.CameraSharpness); // เริ่มให้กล้องตาม
            }

            GlideStarted?.Invoke(); // แจ้งว่าเริ่มร่อน
            return true; // เริ่มสำเร็จ
        }

        /// <summary>
        /// จบการร่อนและคืนการควบคุมให้ <see cref="PlayerController"/>. ลงจอดจะเก็บความเร็วแนวราบบางส่วน
        /// (<see cref="GlideZone.LandingSpeedKeep"/>); ชนจะตกตรงลง. ไม่ได้ร่อนก็ไม่ทำอะไร.
        /// </summary>
        public void End(bool landed) // จบการร่อน
        {
            if (!IsGliding) return; // ไม่ได้ร่อนก็ข้าม
            IsGliding = false; // หยุดร่อน

            Vector3 horizontal = forward * forwardSpeed + right * sideSpeed; // ความเร็วแนวราบ
            float keep = zone != null ? zone.LandingSpeedKeep : 0.5f; // สัดส่วนที่เก็บ
            Vector3 handover = (landed ? horizontal * keep : Vector3.zero) + Vector3.up * Mathf.Min(verticalSpeed, 0f); // ความเร็วที่ส่งต่อ
            if (player != null && player.MovementSuspended) player.ResumeMovement(handover); // คืนการเดิน (หลังเกิดใหม่ถูกคืนไปแล้ว)

            if (glider != null) // มีเครื่องร่อน
            {
                glider.localRotation = Quaternion.identity; // รีเซ็ตมุม
                glider.gameObject.SetActive(false); // ซ่อน
            }
            if (followCamera != null) followCamera.EndAutoFollow(); // กล้องกลับปกติ

            zone = null; // ลืมโซน
            forwardSpeed = 0f; // ล้างความเร็วไปหน้า
            sideSpeed = 0f; // ล้างความเร็วข้าง
            verticalSpeed = 0f; // ล้างความเร็วแนวตั้ง
            ClearUpdraft(); // ล้างลมยก
            GlideEnded?.Invoke(landed); // แจ้งว่าจบการร่อน
        }

        /// <summary>
        /// ยกเครื่องร่อนเฉพาะการอัปเดตครั้งถัดไป (เสาลม): ต้องเรียกทุกเฟรม. ความเร็วแนวตั้งถูกดึงเข้าหา
        /// <paramref name="upSpeed"/> ด้วย <paramref name="acceleration"/>. เพดานยังชนะเสมอ.
        /// </summary>
        public void AddUpdraft(float upSpeed, float acceleration) // เพิ่มลมยก
        {
            if (!IsGliding) return; // ไม่ได้ร่อนก็ข้าม
            updraftSpeed = Mathf.Max(updraftSpeed, upSpeed); // ใช้ค่าที่แรงที่สุด
            updraftAcceleration = Mathf.Max(updraftAcceleration, acceleration); // ใช้ความเร่งที่สูงที่สุด
        }

        private void ClearUpdraft() // ล้างลมยก
        {
            updraftSpeed = 0f; // ไม่มีลมยก
            updraftAcceleration = 0f; // ไม่มีความเร่งลม
        }

        private void OnTeleported() => End(false); // ถูกย้าย (เกิดใหม่) ก็หยุดร่อน

        private void Update() // ทุกเฟรม
        {
            if (!IsGliding) return; // ไม่ได้ร่อนก็ข้าม
            if (zone == null) // โซนหาย
            {
                End(false); // หยุดร่อน
                return; // จบ
            }

            float dt = Time.deltaTime; // เวลาของเฟรมนี้
            if (dt <= 0f) return; // เกมหยุดอยู่ก็ข้าม

            if (!player.ControlEnabled) // ด่านจบ: ลอยนิ่งรอเปลี่ยนฉาก
            {
                player.ReportSuspendedVelocity(Vector3.zero); // แจ้งว่าไม่เคลื่อนที่
                ClearUpdraft(); // ล้างลมยก
                return; // จบ
            }

            Vector2 input = player.MoveInput; // อินพุตการเคลื่อนที่

            sideSpeed = Mathf.MoveTowards(sideSpeed, input.x * zone.SteerSpeed, zone.SteerAcceleration * dt); // A/D เลี้ยวซ้ายขวา

            float y = transform.position.y; // ความสูงตอนนี้
            float climbRoom = Mathf.Clamp01((ceilingY - y) / Mathf.Max(0.01f, zone.CeilingSoftBand)); // ใกล้เพดานแรงไต่ยิ่งน้อย
            float lift = !WeatherForSale.UI.DeviceKind.IsTouchDevice && player.JumpHeld ? 1f : input.y; // กดกระโดดค้างเท่ากับไต่เต็มที่
            float targetVertical = lift >= 0f // ความเร็วแนวตั้งเป้าหมาย
                ? Mathf.Lerp(-zone.SinkSpeed, zone.ClimbSpeed * 1.1f * climbRoom, Mathf.Sqrt(lift)) // ไต่ขึ้น
                : Mathf.Lerp(-zone.SinkSpeed, -zone.DiveSpeed, -lift); // ดิ่งลง
            float verticalAccel = zone.VerticalAcceleration; // ความเร่งแนวตั้ง
            if (updraftSpeed > 0f) // อยู่ในเสาลม
            {
                targetVertical = Mathf.Max(targetVertical, updraftSpeed); // ลมดันขึ้น
                verticalAccel = Mathf.Max(verticalAccel, updraftAcceleration); // ใช้ความเร่งที่แรงกว่า
            }
            if (y > ceilingY) targetVertical = Mathf.Min(targetVertical, -zone.CeilingPushSpeed); // เหนือเพดานถูกกดลง
            ClearUpdraft(); // ลมยกใช้แค่เฟรมเดียว
            verticalSpeed = Mathf.MoveTowards(verticalSpeed, targetVertical, verticalAccel * dt); // ปรับความเร็วแนวตั้ง

            float climbBlend = Mathf.Clamp01(verticalSpeed / Mathf.Max(0.01f, zone.ClimbSpeed)); // ไต่มากแค่ไหน
            float diveBlend = Mathf.Clamp01((-verticalSpeed - zone.SinkSpeed) / Mathf.Max(0.01f, zone.DiveSpeed - zone.SinkSpeed)); // ดิ่งมากแค่ไหน
            float targetForward = zone.CruiseSpeed // ความเร็วไปหน้าเป้าหมาย
                                  + (zone.ClimbForwardSpeed - zone.CruiseSpeed) * climbBlend // ไต่แล้วช้าลง
                                  + (zone.DiveForwardSpeed - zone.CruiseSpeed) * diveBlend; // ดิ่งแล้วเร็วขึ้น
            forwardSpeed = Mathf.MoveTowards(forwardSpeed, targetForward, zone.ForwardAcceleration * dt); // ปรับความเร็วไปหน้า

            Vector3 velocity = forward * forwardSpeed + right * sideSpeed + Vector3.up * verticalSpeed; // ความเร็วรวม
            CollisionFlags flags = motor.Move(velocity * dt); // ขยับตัวละคร
            if (!IsGliding) return; // ระหว่างขยับอาจจบการร่อนไปแล้ว

            if (RequiresPad) // ร่อนช่วงสุดท้าย: ห้ามบินออกนอกด่าน
            {
                Bounds apron = zone.LandingApron.bounds; // ขอบเขตพื้นก่อนเส้นชัย
                Bounds pad = zone.LandingPad.bounds; // ขอบเขตแท่นเส้นชัย
                Vector3 p = transform.position; // ตำแหน่งผู้เล่น
                bool onCourse = p.x >= apron.min.x && p.x <= apron.max.x; // อยู่ในแนวกว้างของด่าน
                bool atLanding = p.z >= apron.min.z && p.z <= pad.max.z && onCourse; // อยู่เหนือจุดลงจอด
                if (p.z > pad.max.z || (p.z >= apron.min.z && !onCourse) // เลยเส้นชัย หรือออกข้างด่าน
                    || ((flags & CollisionFlags.Sides) != 0) // หรือชนกำแพงด้านข้าง
                    || ((flags & CollisionFlags.Below) != 0 && (!atLanding || p.y < apron.max.y - motor.skinWidth))) // หรือลงพื้นที่ไม่ใช่แท่น
                {
                    End(false); // หยุดร่อน
                    FindFirstObjectByType<ObbyLevelManager>()?.OnPlayerFell(); // นับเป็นตก กลับเช็กพอยต์
                    return; // จบเฟรมนี้
                }
            }
            player.ReportSuspendedVelocity(velocity); // แจ้งความเร็วให้ผู้เล่น
            Face(velocity, dt); // หันตัวตามทิศบิน
            PoseGlider(); // เอียงเครื่องร่อน

            if ((flags & CollisionFlags.Below) != 0) // แตะพื้นด้านล่าง
            {
                End(true); // ลงจอด
                return; // จบ
            }
            if ((flags & CollisionFlags.Sides) != 0) End(false); // ชนผนังด้านข้าง: ร่วงลง
        }

        private void Face(Vector3 velocity, float dt) // หันตัวผู้เล่นตามทิศบิน
        {
            var flat = new Vector3(velocity.x, 0f, velocity.z); // ทิศแนวราบ
            if (flat.sqrMagnitude < 0.01f) return; // ช้ามากก็ไม่หัน
            Quaternion target = Quaternion.LookRotation(flat, Vector3.up); // มุมที่ต้องการ
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, zone.TurnSpeedDegrees * dt); // ค่อย ๆ หัน
        }

        private void PoseGlider() // เอียงและเชิดเครื่องร่อน
        {
            if (glider == null) return; // ไม่มีเครื่องร่อนก็ข้าม
            float steer = zone.SteerSpeed > 0.01f ? sideSpeed / zone.SteerSpeed : 0f; // สัดส่วนการเลี้ยว
            float roll = -steer * zone.MaxBankDegrees; // มุมเอียง
            float pitch = Mathf.Clamp(-verticalSpeed * PitchDegreesPerSpeed, -zone.MaxPitchDegrees, zone.MaxPitchDegrees); // มุมเชิด
            glider.localRotation = Quaternion.Euler(pitch, 0f, roll); // ตั้งมุมเครื่องร่อน
        }

        private void AttachGlider(Transform visual, Vector3 offset) // ติดเครื่องร่อนเข้ากับผู้เล่น
        {
            if (glider != null && glider != visual) glider.gameObject.SetActive(false); // ซ่อนอันเก่าถ้าเปลี่ยน
            glider = visual; // ใช้อันใหม่
            if (glider == null) return; // ไม่มีโมเดลก็จบ
            glider.SetParent(transform, false); // ให้เป็นลูกของผู้เล่น
            glider.localPosition = offset; // วางตำแหน่ง
            glider.localRotation = Quaternion.identity; // รีเซ็ตมุม
            glider.gameObject.SetActive(true); // แสดง
        }
    }
}
```

</details>

<details>
<summary><b>GlideUpdraft.cs</b> (43 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// เสาลมพัดขึ้นสำหรับคนร่อน: ขณะผู้เล่นที่ร่อนอยู่ในขอบเขต จะถูกยก (<see cref="GlideMode.AddUpdraft"/>).
    /// แรงยกหยุดที่ด้านบนของกล่อง จึงไม่ควรสูงกว่าเพดานร่อน. ไม่มีผลกับคนเดิน. เช็คด้วย bounds ทุกเฟรม
    /// (ไม่ใช้ trigger exit) จึงไม่ค้างแรงยกหลังเกิดใหม่. Implements: story-004 Valley 1.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class GlideUpdraft : MonoBehaviour // เสาลมสำหรับการร่อน
    {
        [SerializeField, Min(0f), Tooltip("Upward speed the column pulls the glider toward, metres per second.")] // ความเร็วขึ้นเป้าหมาย
        private float liftSpeed = 8f; // ความเร็วที่ลมดึงขึ้น

        [SerializeField, Min(0f), Tooltip("How quickly the glider's vertical speed reaches the lift, metres per second squared.")] // ความเร่งเข้าหาเป้า
        private float liftAcceleration = 20f; // เร่งความเร็วแนวตั้งเร็วแค่ไหน

        [SerializeField, Tooltip("Height above the player's feet tested against the column, metres (about the body centre).")] // ความสูงจุดเช็ค
        private float probeHeight = 0.7f; // จุดกลางตัวที่ใช้เช็ค

        private Collider column; // collider ของเสาลม
        private PlayerController player; // ผู้เล่นที่เคยเข้ามา
        private GlideMode glide; // โหมดร่อนของผู้เล่น

        private void Awake() => column = GetComponent<Collider>(); // เก็บ collider ไว้ใช้

        private void OnTriggerEnter(Collider other) // มีอะไรเข้ามา
        {
            PlayerController entered = other.GetComponentInParent<PlayerController>(); // หาผู้เล่น
            if (entered != null) player = entered; // จำผู้เล่นไว้
        }

        private void Update() // ทุกเฟรม
        {
            if (player == null) return; // ยังไม่มีผู้เล่นก็ข้าม
            if (glide == null && !player.TryGetComponent(out glide)) return; // หา GlideMode ไม่เจอก็ข้าม
            if (!glide.IsGliding) return; // ไม่ได้ร่อนก็ข้าม
            if (!column.bounds.Contains(player.transform.position + Vector3.up * probeHeight)) return; // อยู่นอกเสาลมก็ข้าม
            glide.AddUpdraft(liftSpeed, liftAcceleration); // ยกผู้เล่นขึ้น
        }
    }
}
```

</details>

<details>
<summary><b>GlideZone.cs</b> (139 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// trigger เริ่มร่อนที่อยู่เลยขอบหน้าผา: ผู้เล่นที่เดิน/กระโดดออกมาเข้าโซนนี้จะเริ่มร่อน (<see cref="GlideMode"/>,
    /// เพิ่มให้ผู้เล่นตอนใช้ครั้งแรก). โซนเก็บค่าปรับของการร่อน จึงปรับแต่ละช่วงแยกกันได้. บินตามทิศ forward
    /// ของ transform และไม่สูงเกิน <see cref="CeilingY"/>. Implements: story-004 Valley 1.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class GlideZone : MonoBehaviour // โซนเริ่มร่อน
    {
        [SerializeField] private Collider landingApron, landingPad; // พื้นก่อนเส้นชัยและแท่นเส้นชัยของช่วงร่อนสุดท้าย
        public Collider LandingApron => landingApron; // พื้นก่อนเส้นชัย
        public Collider LandingPad => landingPad; // แท่นเส้นชัย
        [Header("Ceiling")] // หมวดเพดาน
        [SerializeField, Tooltip("Glide ceiling (feet height) above this zone's origin, metres. W stops climbing as it gets near; above it the air pushes the glider down.")] // ความสูงเพดาน
        private float ceilingHeight = 2.5f; // เพดานเหนือจุดกำเนิดโซน
        [SerializeField, Min(0.01f), Tooltip("W's climb fades to zero over this many metres below the ceiling.")] // ช่วงลดแรงไต่
        private float ceilingSoftBand = 1.0f; // ช่วงที่แรงไต่ค่อย ๆ หมด
        [SerializeField, Min(0f), Tooltip("Sink speed forced above the ceiling, metres per second (W is ignored up there).")] // ความเร็วกดลง
        private float ceilingPushSpeed = 2.5f; // กดลงเมื่อสูงเกินเพดาน

        [Header("Forward (automatic)")] // หมวดบินไปข้างหน้า
        [SerializeField, Min(0f), Tooltip("Forward speed in level flight, metres per second.")] // ความเร็วบินระดับ
        private float cruiseSpeed = 8f; // ความเร็วปกติ
        [SerializeField, Min(0f), Tooltip("Forward speed while climbing at full climb rate (climbing trades speed for height).")] // ความเร็วตอนไต่
        private float climbForwardSpeed = 7f; // ไต่แล้วช้าลง
        [SerializeField, Min(0f), Tooltip("Forward speed while diving at full dive rate.")] // ความเร็วตอนดิ่ง
        private float diveForwardSpeed = 9.5f; // ดิ่งแล้วเร็วขึ้น
        [SerializeField, Min(0f), Tooltip("Lowest forward speed right after launch (a walk-off is slower than the glide), metres per second.")] // ความเร็วเริ่มต่ำสุด
        private float entryForwardSpeed = 7f; // ความเร็วต่ำสุดตอนเริ่ม
        [SerializeField, Min(0.01f), Tooltip("How quickly the forward speed follows its target, metres per second squared.")] // ความเร่งไปข้างหน้า
        private float forwardAcceleration = 4f; // เข้าหาความเร็วเป้าเร็วแค่ไหน

        [Header("Steering (A / D)")] // หมวดเลี้ยว
        [SerializeField, Min(0f), Tooltip("Top sideways speed, metres per second.")] // ความเร็วด้านข้างสูงสุด
        private float steerSpeed = 6f; // ความเร็วเลี้ยว
        [SerializeField, Min(0.01f), Tooltip("Sideways acceleration, metres per second squared.")] // ความเร่งด้านข้าง
        private float steerAcceleration = 16f; // ความเร่งเลี้ยว

        [Header("Height (W = up, S = down)")] // หมวดความสูง
        [SerializeField, Min(0f), Tooltip("Constant gentle sink with no vertical input, metres per second.")] // ความเร็วร่วงปกติ
        private float sinkSpeed = 1.1f; // ร่วงช้า ๆ เมื่อไม่กด
        [SerializeField, Min(0f), Tooltip("Climb rate holding W (net, below the ceiling band), metres per second.")] // ความเร็วไต่
        private float climbSpeed = 2.6f; // กด W ไต่ขึ้น
        [SerializeField, Min(0f), Tooltip("Dive rate holding S, metres per second.")] // ความเร็วดิ่ง
        private float diveSpeed = 5f; // กด S ดิ่งลง
        [SerializeField, Min(0.01f), Tooltip("How quickly the vertical speed follows its target, metres per second squared.")] // ความเร่งแนวตั้ง
        private float verticalAcceleration = 7f; // เข้าหาความเร็วแนวตั้งเร็วแค่ไหน
        [SerializeField, Min(0f), Tooltip("Upward speed kept from a jump when the glide starts, metres per second.")] // ความเร็วขึ้นที่เก็บไว้
        private float maxEntryClimbSpeed = 1.5f; // เก็บแรงกระโดดได้สูงสุด

        [Header("Landing / turning")] // หมวดลงจอดและหันตัว
        [SerializeField, Range(0f, 1f), Tooltip("Fraction of the horizontal glide speed kept when the glide ends on a landing ledge.")] // ความเร็วที่เก็บตอนลง
        private float landingSpeedKeep = 0.5f; // สัดส่วนความเร็วหลังลงจอด
        [SerializeField, Min(0f), Tooltip("How fast the player turns to face the flight direction, degrees per second.")] // ความเร็วหันตัว
        private float turnSpeedDegrees = 360f; // องศาต่อวินาที

        [Header("Glider visual")] // หมวดโมเดลเครื่องร่อน
        [SerializeField, Tooltip("Glider model shown on the player's back while gliding (visual only, no colliders). Shared between zones.")] // โมเดลเครื่องร่อน
        private Transform gliderVisual; // เครื่องร่อนที่แสดง
        [SerializeField, Tooltip("Glider origin (between its two handle poles, at grip height) on the player, local metres (player origin is at the feet): Sam's hands raised up and out.")] // ตำแหน่งเครื่องร่อน
        private Vector3 gliderOffset = new Vector3(0f, 1.26f, 0.08f); // ตำแหน่งบนตัวผู้เล่น
        [SerializeField, Range(0f, 60f), Tooltip("Glider roll at full steering, degrees.")] // มุมเอียงสูงสุด
        private float maxBankDegrees = 25f; // เอียงตอนเลี้ยวสุด
        [SerializeField, Range(0f, 45f), Tooltip("Largest glider pitch (nose up climbing, nose down diving), degrees.")] // มุมเชิดสูงสุด
        private float maxPitchDegrees = 15f; // เชิด/ก้มหัวสูงสุด

        [Header("Camera")] // หมวดกล้อง
        [SerializeField, Min(0.5f), Tooltip("Camera distance behind the player while gliding, metres.")] // ระยะกล้อง
        private float cameraDistance = 6f; // กล้องอยู่หลังผู้เล่น
        [SerializeField, Range(-20f, 60f), Tooltip("Camera pitch while gliding, degrees (low, so the canyon ahead is in view).")] // มุมกล้อง
        private float cameraPitch = 10f; // มุมก้มกล้องตอนร่อน
        [SerializeField, Min(0.1f), Tooltip("How quickly the camera eases behind the glider (per second).")] // ความไวกล้อง
        private float cameraSharpness = 3f; // กล้องตามเร็วแค่ไหน

        /// <summary>ความสูงโลก (เท้า) ที่ร่อนขึ้นไม่เกิน</summary>
        public float CeilingY => transform.position.y + ceilingHeight; // เพดานในพิกัดโลก
        /// <summary>ช่วงลดแรงไต่ใต้เพดาน (เมตร)</summary>
        public float CeilingSoftBand => ceilingSoftBand; // ช่วงลดแรงไต่
        /// <summary>ความเร็วกดลงเหนือเพดาน (m/s)</summary>
        public float CeilingPushSpeed => ceilingPushSpeed; // แรงกดลง
        /// <summary>ความเร็วบินระดับ (m/s)</summary>
        public float CruiseSpeed => cruiseSpeed; // ความเร็วปกติ
        /// <summary>ความเร็วไปหน้าตอนไต่สุด (m/s)</summary>
        public float ClimbForwardSpeed => climbForwardSpeed; // ความเร็วตอนไต่
        /// <summary>ความเร็วไปหน้าตอนดิ่งสุด (m/s)</summary>
        public float DiveForwardSpeed => diveForwardSpeed; // ความเร็วตอนดิ่ง
        /// <summary>ความเร็วไปหน้าต่ำสุดตอนเริ่ม (m/s)</summary>
        public float EntryForwardSpeed => entryForwardSpeed; // ความเร็วเริ่ม
        /// <summary>ความเร่งไปข้างหน้า (m/s²)</summary>
        public float ForwardAcceleration => forwardAcceleration; // ความเร่งไปหน้า
        /// <summary>ความเร็วด้านข้างสูงสุด (m/s)</summary>
        public float SteerSpeed => steerSpeed; // ความเร็วเลี้ยว
        /// <summary>ความเร่งด้านข้าง (m/s²)</summary>
        public float SteerAcceleration => steerAcceleration; // ความเร่งเลี้ยว
        /// <summary>ความเร็วร่วงเมื่อไม่กด (m/s)</summary>
        public float SinkSpeed => sinkSpeed; // ความเร็วร่วง
        /// <summary>ความเร็วไต่เมื่อกด W (m/s)</summary>
        public float ClimbSpeed => climbSpeed; // ความเร็วไต่
        /// <summary>ความเร็วดิ่งเมื่อกด S (m/s)</summary>
        public float DiveSpeed => diveSpeed; // ความเร็วดิ่ง
        /// <summary>ความเร่งแนวตั้ง (m/s²)</summary>
        public float VerticalAcceleration => verticalAcceleration; // ความเร่งแนวตั้ง
        /// <summary>ความเร็วขึ้นที่เก็บจากการกระโดดตอนเริ่ม (m/s)</summary>
        public float MaxEntryClimbSpeed => maxEntryClimbSpeed; // แรงกระโดดที่เก็บ
        /// <summary>สัดส่วนความเร็วแนวราบที่เก็บตอนลงจอด</summary>
        public float LandingSpeedKeep => landingSpeedKeep; // ความเร็วหลังลง
        /// <summary>ความเร็วหันเข้าทิศบิน (องศา/วินาที)</summary>
        public float TurnSpeedDegrees => turnSpeedDegrees; // ความเร็วหันตัว
        /// <summary>โมเดลเครื่องร่อนที่จะแสดง หรือ null</summary>
        public Transform GliderVisual => gliderVisual; // โมเดลเครื่องร่อน
        /// <summary>ตำแหน่งเครื่องร่อนบนผู้เล่น (local)</summary>
        public Vector3 GliderOffset => gliderOffset; // ตำแหน่งเครื่องร่อน
        /// <summary>มุมเอียงตอนเลี้ยวสุด (องศา)</summary>
        public float MaxBankDegrees => maxBankDegrees; // มุมเอียงสูงสุด
        /// <summary>มุมเชิดสูงสุด (องศา)</summary>
        public float MaxPitchDegrees => maxPitchDegrees; // มุมเชิดสูงสุด
        /// <summary>ระยะกล้องตอนร่อน (เมตร)</summary>
        public float CameraDistance => cameraDistance; // ระยะกล้อง
        /// <summary>มุมกล้องตอนร่อน (องศา)</summary>
        public float CameraPitch => cameraPitch; // มุมกล้อง
        /// <summary>ความไวกล้องตอนร่อน (ต่อวินาที)</summary>
        public float CameraSharpness => cameraSharpness; // ความไวกล้อง

        private void OnTriggerEnter(Collider other) => TryStart(other); // เข้ามาแล้วลองเริ่มร่อน

        private void OnTriggerStay(Collider other) => TryStart(other); // ยังอยู่ข้างในก็ลองซ้ำ

        private void TryStart(Collider other) // เริ่มร่อนถ้าผู้เล่นลอยอยู่
        {
            PlayerController player = other.GetComponentInParent<PlayerController>(); // หาผู้เล่น
            if (player == null || player.MovementSuspended || player.IsGrounded || !player.ControlEnabled) return; // ต้องลอยอยู่และควบคุมได้
            if (!player.TryGetComponent(out GlideMode glide)) glide = player.gameObject.AddComponent<GlideMode>(); // ไม่มี GlideMode ก็เพิ่ม
            glide.Begin(this); // เริ่มร่อนด้วยค่าของโซนนี้
        }
    }
}
```

</details>


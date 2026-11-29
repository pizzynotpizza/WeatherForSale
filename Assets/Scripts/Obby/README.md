# ด่าน Obby (`Assets/Scripts/Obby`)

> ตัวละคร Sam การเดิน กระโดด กล้อง เช็กพอยต์ ตัวจับเวลา และกติกาแพ้/ชนะของด่าน

**ไฟล์ในโฟลเดอร์นี้:** 9 script · 1,111 บรรทัด · โฟลเดอร์ย่อย: [Glide](Glide/README.md), [Obstacles](Obstacles/README.md)

## สารบัญ

1. [ตารางสรุป script](#ตารางสรุป-script)
2. [รายละเอียดแต่ละ script](#รายละเอียดแต่ละ-script)
3. [โค้ดทั้งหมด](#โค้ดทั้งหมด)

## ตารางสรุป script

| Script | ใช้ทำอะไรในเกม | ทำงานยังไง (ฟังก์ชันหลัก) | ค่าที่ตั้งได้ใน Inspector | บรรทัด |
|---|---|---|---|---|
| [Checkpoint.cs](#checkpointcs) | จุดเช็คพอยต์ (trigger) ผู้เล่นแตะแล้วจะกลายเป็นจุดเกิดใหม่ (ดู `ObbyLevelManager`). ต้องมี trigger collider บน GameObject เดียวกัน. Implements: story-001 criterion 2. | `SetCurrent` | `respawnPoint`, `tintRenderer`, `inactiveColor`, `activeColor`, `RespawnPosition`, `RespawnYaw` | 67 |
| [FinishTrigger.cs](#finishtriggercs) | trigger เส้นชัยของด่าน เรียก `Reached` เมื่อผู้เล่นเข้ามา; `ObbyLevelManager` ตัดสินว่ายังนับไหม (เวลายังไม่หมด). Implements: story-001 criterion 4. | `OnTriggerEnter` | - | 22 |
| [KillVolume.cs](#killvolumecs) | trigger ที่นับว่าตก (ลาวา, เหว) เรียก `PlayerEntered` เมื่อผู้เล่นแตะ; `ObbyLevelManager` จะให้เกิดใหม่. Implements: story-001 criterion 2. | `OnTriggerEnter` | - | 22 |
| [LevelTimer.cs](#leveltimercs) | ตัวจับเวลานับถอยหลังของด่าน (C# ธรรมดา ไม่พึ่ง Unity) เจ้าของเรียก Tick ด้วย delta time. การเกิดใหม่ไม่รีเซ็ตเวลา นับลงจนกว่า `Stop` หรือหมดเวลา. Implements: story-001. | `Start`, `Stop`, `Tick` | - | 56 |
| [ObbyLevelConfig.cs](#obbylevelconfigcs) | ค่าที่นักออกแบบปรับได้ของหนึ่งด่าน obby: การเคลื่อนที่, เวลา, ความสูงที่ตาย และกล้อง. สร้างหนึ่ง asset ต่อด่าน (Assets/Create/Weather For Sale/Obby Level Config). Implements: design/game-brief.md และ story-001-obby-first-level.md. |  | `killHeight`, `firstPersonEyeHeight`, `firstPersonMinPitch`, `cameraPivotHeight`, `cameraStartPitch`, `cameraMinPitch`, `cameraMaxPitch` | 112 |
| [ObbyLevelManager.cs](#obbylevelmanagercs) | ช่วงสถานะของด่าน obby | `RestartLevel`, `OnPlayerFell` | `config`, `player`, `playerCamera`, `startPoint`, `checkpoints`, `finish`, `killVolumes`, `respawnGraceSeconds` … | 166 |
| [PlayerAnimator.cs](#playeranimatorcs) | ส่งสถานะจาก `PlayerController` ไปยัง Animator: "Speed" 0..1 (ยืน → เดิน → วิ่ง), "Grounded", "VerticalSpeed" และ trigger "Jump" ตอนเริ่มกระโดด. เป็นภาพอย่างเดียว ไม่ขยับผู้เล่น. | `OnEnable`, `OnDisable`, `Update`, `OnJumped` | `player`, `animator`, `speedDamping` | 68 |
| [PlayerController.cs](#playercontrollercs) | ตัวควบคุมผู้เล่นบุคคลที่สามของ obby: เดินและกระโดดตามทิศกล้องบน `CharacterController`. อ่านคีย์บอร์ด/จอยผ่าน Input System และรับอินพุตเสมือน (ทัชสกรีน) ผ่าน `SetVirtualMove` และ `RequestJump` จึงใช้ตัวควบคุมเดียวกัน. Implements: design/game-brief.md Controls,  | `SetVirtualJumpHeld`, `SuspendMovement`, `ResumeMovement`, `ReportSuspendedVelocity`, `Initialize`, `SetVirtualMove`, `RequestJump`, `Launch`, `AddExternalVelocity`, `AddLift`, `TeleportTo` | `config`, `cameraReference`, `maxCarryDistance`, `groundNormalMinY`, `slideGravityScale`, `slideDrag`, `slideMinAngle`, `CurrentSurface` … | 413 |
| [ThirdPersonCamera.cs](#thirdpersoncameracs) | กล้องบุคคลที่สามแบบโคจร. PC: กดเมาส์ขวาค้างแล้วลาก (หรือจอยขวา), ล้อเมาส์ซูม. มือถือ: ป้อนผ่าน `AddTouchLook` และ `AddPinchZoom`. ค่าทั้งหมดมาจาก `ObbyLevelConfig`. ซูมใกล้กว่า firstPersonEnterDistance จะเป็นมุมมองบุคคลที่หนึ่ง (ซ่อนโมเดล เหลือเงา). Implements | `SetYaw`, `BeginAutoFollow`, `EndAutoFollow`, `AddTouchLook`, `AddZoom`, `AddPinchZoom` | `config`, `target`, `IsFirstPerson`, `Distance`, `Yaw`, `IsAutoFollowing` | 185 |

## รายละเอียดแต่ละ script

### Checkpoint.cs

- **class `Checkpoint`** — จุดเช็คพอยต์ (trigger) ผู้เล่นแตะแล้วจะกลายเป็นจุดเกิดใหม่ (ดู `ObbyLevelManager`). ต้องมี trigger collider บน GameObject เดียวกัน. Implements: story-001 criterion 2.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `respawnPoint` | `Transform` | - | ตำแหน่งเกิดใหม่ (ว่างได้) |
| `tintRenderer` | `Renderer` | - | Renderer ที่เปลี่ยนสีตามสถานะ |
| `inactiveColor` | `Color` | `new Color(1f, 0.85f, 0.2f)` | สีเหลืองตอนยังไม่แตะ |
| `activeColor` | `Color` | `new Color(0.2f, 0.9f, 0.4f)` | สีเขียวเมื่อแตะแล้ว |
| `RespawnPosition` | `Vector3` | `> SpawnTransform.position` | ตำแหน่งเกิดใหม่ |
| `RespawnYaw` | `float` | `> SpawnTransform.eulerAngles.y` | ทิศที่หันตอนเกิด |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `Touched` — เกิดขึ้นทุกครั้งที่ผู้เล่นแตะเช็คพอยต์นี้

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `SetCurrent` | public | ตั้งเป็นเช็คพอยต์ปัจจุบันและอัปเดตสี |
| `Awake` | private | เริ่มเกมด้วยสีที่ยังไม่แตะ |
| `OnTriggerEnter` | private | มีอะไรเข้ามาใน trigger |
| `ApplyTint` | private | ย้อมสีตามสถานะ |

**เงื่อนไขที่ใช้ในการทำงาน**

- ถ้าเป็นจุดปัจจุบันให้นับว่าแตะแล้ว
- ไม่ใช่ผู้เล่นก็ไม่สนใจ
- ไม่มี Renderer ก็ข้าม

### FinishTrigger.cs

- **class `FinishTrigger`** — trigger เส้นชัยของด่าน เรียก `Reached` เมื่อผู้เล่นเข้ามา; `ObbyLevelManager` ตัดสินว่ายังนับไหม (เวลายังไม่หมด). Implements: story-001 criterion 4.

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `Reached` — เกิดขึ้นเมื่อผู้เล่นเข้าเส้นชัย

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `OnTriggerEnter` | private | มีอะไรเข้ามาใน trigger |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่ใช่ผู้เล่นก็ข้าม

### KillVolume.cs

- **class `KillVolume`** — trigger ที่นับว่าตก (ลาวา, เหว) เรียก `PlayerEntered` เมื่อผู้เล่นแตะ; `ObbyLevelManager` จะให้เกิดใหม่. Implements: story-001 criterion 2.

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `PlayerEntered` — เกิดขึ้นเมื่อผู้เล่นเข้าพื้นที่

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `OnTriggerEnter` | private | มีอะไรเข้ามาใน trigger |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่ใช่ผู้เล่นก็ข้าม

### LevelTimer.cs

- **class `LevelTimer`** — ตัวจับเวลานับถอยหลังของด่าน (C# ธรรมดา ไม่พึ่ง Unity) เจ้าของเรียก Tick ด้วย delta time. การเกิดใหม่ไม่รีเซ็ตเวลา นับลงจนกว่า `Stop` หรือหมดเวลา. Implements: story-001.

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `Expired` — เกิดครั้งเดียวเมื่อเวลาเหลือศูนย์

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Start` | public | เริ่ม/เดินต่อ ไม่มีผลถ้าหมดเวลาแล้ว |
| `Stop` | public | หยุดนับแต่เก็บเวลาที่เหลือ (ใช้ตอนผ่านด่าน) |
| `Tick` | public | เดินเวลาไป `deltaSeconds` ถ้ากำลังนับอยู่ |

**เงื่อนไขที่ใช้ในการทำงาน**

- เดินต่อเฉพาะตอนยังไม่หมดเวลา
- ไม่ได้นับหรือ delta ไม่ถูกต้องก็ข้าม
- ยังเหลือเวลาก็จบ

### ObbyLevelConfig.cs

- **class `ObbyLevelConfig`** — ค่าที่นักออกแบบปรับได้ของหนึ่งด่าน obby: การเคลื่อนที่, เวลา, ความสูงที่ตาย และกล้อง. สร้างหนึ่ง asset ต่อด่าน (Assets/Create/Weather For Sale/Obby Level Config). Implements: design/game-brief.md และ story-001-obby-first-level.md.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `killHeight` | `float` | `-15f` | ต่ำกว่านี้นับว่าตก |
| `firstPersonEyeHeight` | `float` | `1.25f` | ความสูงระดับตา |
| `firstPersonMinPitch` | `float` | `-60f` | มองขึ้นได้สุดในบุคคลที่หนึ่ง |
| `cameraPivotHeight` | `float` | `1.1f` | ความสูงจุดหมุนกล้อง |
| `cameraStartPitch` | `float` | `18f` | มุมก้มเริ่มต้น |
| `cameraMinPitch` | `float` | `-10f` | มุมเงยสุด |
| `cameraMaxPitch` | `float` | `65f` | มุมก้มสุด |

### ObbyLevelManager.cs

- **enum `ObbyLevelState`** — ช่วงสถานะของด่าน obby
- **class `ObbyLevelManager`** — คุมกติกาของด่าน: ตัวจับเวลา, เช็คพอยต์, การเกิดใหม่, จำนวนครั้งที่ตก และสถานะ Playing / Completed / GameOver. ต่อกันด้วย reference ที่ serialize (ไม่ใช้ singleton); UI ฟังแค่ event. สถานะจบเป็นค่าสุดท้ายจนกว่า `RestartLevel` จะโหลดฉากใหม่. Implements: story-001 criteria 2-6.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `config` | `ObbyLevelConfig` | - | ค่าตั้งของด่าน |
| `player` | `PlayerController` | - | ผู้เล่น |
| `playerCamera` | `ThirdPersonCamera` | - | กล้องผู้เล่น |
| `startPoint` | `Transform` | - | จุดเริ่มต้นก่อนแตะเช็คพอยต์ |
| `checkpoints` | `Checkpoint[]` | `Array.Empty<Checkpoint>()` | เช็คพอยต์ทั้งหมด |
| `finish` | `FinishTrigger` | - | เส้นชัย |
| `killVolumes` | `KillVolume[]` | `Array.Empty<KillVolume>()` | พื้นที่ตายทั้งหมด |
| `respawnGraceSeconds` | `float` | `0.3f` | ช่วงไม่นับการโดนซ้ำหลังเกิดใหม่ |
| `Timer` | `LevelTimer` | `> timer` | ส่งตัวจับเวลาออกไป |
| `RemainingSeconds` | `float` | `> timer.Remaining` | เวลาที่เหลือ |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `StateChanged` — เกิดทุกครั้งที่ `State` เปลี่ยน
- `DeathCountChanged` — เกิดหลังเกิดใหม่ทุกครั้ง พร้อมจำนวนครั้งที่ตกรวม (story 005 ฟังอยู่)
- `CheckpointReached` — เกิดเมื่อเช็คพอยต์กลายเป็นจุดเกิดใหม่

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `OnEnable` | private | เริ่มฟัง event |
| `OnDisable` | private | เลิกฟัง event |
| `Subscribe` | private | ผูก/ถอด event ของเช็คพอยต์ พื้นที่ตาย และเส้นชัย |
| `OnDestroy` | private | ถูกทำลาย |
| `Start` | private | เริ่มนับเวลา |
| `Update` | private | ทุกเฟรม |
| `RestartLevel` | public | โหลดฉากปัจจุบันใหม่ เริ่มด่านจากต้น |
| `OnCheckpointTouched` | private | ผู้เล่นแตะเช็คพอยต์ |
| `OnPlayerFell` | public | ผู้เล่นโดนพื้นที่ตาย |
| `Respawn` | private | ให้ผู้เล่นเกิดใหม่ (ไม่แตะตัวจับเวลา) |
| `OnFinishReached` | private | ถึงเส้นชัย |
| `OnTimerExpired` | private | หมดเวลา |
| `SetState` | private | เปลี่ยนสถานะ |

**เงื่อนไขที่ใช้ในการทำงาน**

- ข้ามช่องว่าง
- ผูก
- ไม่มีเส้นชัยก็จบ
- ผูกเส้นชัย
- เลิกฟังตัวจับเวลา
- ไม่ได้เล่นอยู่ก็ข้าม
- ยังเล่นอยู่และตกต่ำเกินก็เกิดใหม่
- อันที่แตะเป็นอันปัจจุบัน
- โดนหลาย trigger พร้อมกันนับครั้งเดียว
- หมุนกล้องตาม

### PlayerAnimator.cs

- **class `PlayerAnimator`** — ส่งสถานะจาก `PlayerController` ไปยัง Animator: "Speed" 0..1 (ยืน → เดิน → วิ่ง), "Grounded", "VerticalSpeed" และ trigger "Jump" ตอนเริ่มกระโดด. เป็นภาพอย่างเดียว ไม่ขยับผู้เล่น.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `player` | `PlayerController` | - | ตัวควบคุมผู้เล่น |
| `animator` | `Animator` | - | Animator ที่จะสั่ง |
| `speedDamping` | `float` | `12f` | ยิ่งสูงยิ่งตามไว |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `OnEnable` | private | เปิดใช้งาน |
| `OnDisable` | private | ปิดใช้งาน |
| `Update` | private | ทุกเฟรม |
| `OnJumped` | private | ผู้เล่นกระโดด |

**เงื่อนไขที่ใช้ในการทำงาน**

- ฟังตอนกระโดด
- เลิกฟัง
- ขาดของก็ข้าม
- หา GlideMode (ถูกเพิ่มตอนร่อนครั้งแรก)
- กำลังร่อน: ค้างท่ายืน ให้ GlideHandsIK ยกแขน
- ไม่มี Animator ก็ข้าม
- อยู่ท่า Jump แล้ว (ตกลงบนเห็ด): เริ่มท่ากางแขนใหม่

### PlayerController.cs

- **class `PlayerController`** — ตัวควบคุมผู้เล่นบุคคลที่สามของ obby: เดินและกระโดดตามทิศกล้องบน `CharacterController`. อ่านคีย์บอร์ด/จอยผ่าน Input System และรับอินพุตเสมือน (ทัชสกรีน) ผ่าน `SetVirtualMove` และ `RequestJump` จึงใช้ตัวควบคุมเดียวกัน. Implements: design/game-brief.md Controls, story-001 criterion 1.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `config` | `ObbyLevelConfig` | - | ไฟล์ตั้งค่าด่าน |
| `cameraReference` | `Transform` | - | กล้องอ้างอิง |
| `maxCarryDistance` | `float` | `2f` | ถ้าแท่นขยับเกินนี้ในเฟรมเดียวจะไม่พาไป |
| `groundNormalMinY` | `float` | `0.5f` | normal ชี้ขึ้นอย่างน้อยเท่านี้ถึงนับว่าพื้น |
| `slideGravityScale` | `float` | `1f` | ตัวคูณแรงไถลลงเนิน |
| `slideDrag` | `float` | `2f` | แรงต้านต่อวินาที |
| `slideMinAngle` | `float` | `3f` | เอียงน้อยกว่านี้นับว่าเรียบ |
| `CurrentSurface` | `RideableSurface` | `> surface` | พื้นปัจจุบัน |
| `Velocity` | `Vector3` | `> new Vector3(horizontalSpeedX + slideVe` | ความเร็วรวม |
| `MaxMoveSpeed` | `float` | `> config != null ? config.moveSpeed : 1f` | ความเร็ววิ่งสูงสุด |
| `MoveInput` | `Vector2` | `> !ControlEnabled \|\| moveAction == null ` | รวมอินพุตทุกแหล่ง |
| `JumpHeld` | `bool` | `> ControlEnabled && ((jumpAction != null` | กดกระโดดค้างไหม |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `Jumped` — เกิดในเฟรมที่เริ่มกระโดดจริง
- `Teleported` — เกิดตอนจบ `TeleportTo` (เกิดใหม่) ทุกครั้ง

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `SetVirtualJumpHeld` | public | ตั้งว่าปุ่มกระโดดบนจอถูกกดค้างไหม |
| `SuspendMovement` | public | ส่งการเคลื่อนที่ให้คอมโพเนนต์อื่นจนกว่า `ResumeMovement` (หรือเกิดใหม่): ออกจากพื้นและนับว่าลอย |
| `ResumeMovement` | public | รับการเคลื่อนที่กลับหลัง `SuspendMovement` เริ่มจาก `velocity` (m/s) |
| `ReportSuspendedVelocity` | public | ขณะพักการเดิน ตั้งค่าที่ `Velocity` รายงาน (ใช้กับแอนิเมชัน) |
| `SetSpeeds` | private | ตั้งความเร็วทั้งสามแกน |
| `Initialize` | public | ใส่ config และกล้องเมื่อสร้างผู้เล่นจากโค้ด (ไม่จำเป็นถ้าตั้งใน Inspector แล้ว) |
| `SetVirtualMove` | public | ตั้งค่าจอยบนจอ (x = ขวา, y = หน้า, ยาว 0..1). ส่งศูนย์เมื่อปล่อย |
| `RequestJump` | public | สั่งกระโดดเหมือนเพิ่งกดปุ่ม (ปุ่มบนจอ) |
| `Launch` | public | เปลี่ยนความเร็วทันที (แท่นเด้ง). แนวราบบวกเพิ่มเข้าไป; แนวตั้งที่ไม่ใช่ศูนย์แทนที่ความเร็วเดิม และถ้าขึ้นจะยกผู้เล่นออกจากพื้นโดยไม่มี coyote time. |
| `AddExternalVelocity` | public | เพิ่มความเร็วลอย (m/s) สำหรับการขยับครั้งถัดไปเท่านั้น: เรียกทุกเฟรมขณะมีผล (ลม). ไม่เปลี่ยนความเร็วของผู้เล่นเอง |
| `AddLift` | public | เพิ่มความเร่งขึ้นสำหรับการอัปเดตครั้งถัดไปเท่านั้น (ช่องลม): เรียกทุกเฟรม. บวกบนแรงโน้มถ่วง จึงต้องมากกว่า แรงโน้มถ่วงถึงจะยก; ไม่ดันความเร็วขึ้นเกิน `maxUpSpeed`. |
| `TeleportTo` | public | ย้ายผู้เล่นไปตำแหน่งและทิศที่กำหนดทันที ล้างโมเมนตัมทั้งหมด. ใช้ตอนเกิดใหม่ ไม่แตะตัวจับเวลา |
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `OnEnable` | private | เปิดใช้งาน |
| `OnDisable` | private | ปิดใช้งาน |
| `OnControllerColliderHit` | private | ชนอะไรระหว่างขยับ |
| `SetSurface` | private | เปลี่ยนพื้นที่ขี่อยู่ แจ้งพื้นเก่าและใหม่ แล้วจำจุดพาใหม่ |
| `TryGetSlopeNormal` | private | normal ของพื้นใต้ผู้เล่น ถ้าเป็นพื้นเดียวกับที่ยืนและเอียงระหว่าง `slideMinAngle` กับขีดจำกัดที่เดินได้. ใช้ ray (ไม่ใช่ contact normal) จึงยืนขอบแท่นแล้วไม่นับเป็นเนิน. |
| `OnDestroy` | private | ถูกทำลาย |
| `Update` | private | ทุกเฟรม |

**เงื่อนไขที่ใช้ในการทำงาน**

- พักอยู่แล้วก็ข้าม
- ตั้งเฉพาะตอนพักอยู่
- จำปุ่มกระโดดไว้
- ไม่มีแนวตั้งก็จบ
- ดีดขึ้น
- ไม่ใช่พื้นก็ข้าม
- เปลี่ยน collider ใหม่
- บันทึกพื้นที่เหยียบ
- เปลี่ยนพื้น
- บอกพื้นเก่าว่าออกแล้ว
- บอกพื้นใหม่ว่ามาแล้ว
- จำตำแหน่งในพิกัดพื้น
- ยิง ray ลง
- ไม่ใช่พื้นที่ยืนอยู่
- ชันเกินหรือเรียบเกิน
- ไม่มีค่าตั้งก็ข้าม
- คอมโพเนนต์อื่น (ร่อน) ขยับอยู่: ทิ้งแรงรายเฟรมไม่ให้สะสม
- ควบคุมได้
- จำการกดกระโดด
- มีอินพุต
- กันทิศเป็นศูนย์
- อยู่บนเนินลื่น: แรงโน้มถ่วงดึงลงเนิน
- เอียงจริง
- ออกจากเนินมาพื้นอื่น
- ถึงเป้าได้ในเฟรมนี้
- … และอีก 10 เงื่อนไข (ดูในโค้ดด้านล่าง)

### ThirdPersonCamera.cs

- **class `ThirdPersonCamera`** — กล้องบุคคลที่สามแบบโคจร. PC: กดเมาส์ขวาค้างแล้วลาก (หรือจอยขวา), ล้อเมาส์ซูม. มือถือ: ป้อนผ่าน `AddTouchLook` และ `AddPinchZoom`. ค่าทั้งหมดมาจาก `ObbyLevelConfig`. ซูมใกล้กว่า firstPersonEnterDistance จะเป็นมุมมองบุคคลที่หนึ่ง (ซ่อนโมเดล เหลือเงา). Implements: story-001 criterion 1.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `config` | `ObbyLevelConfig` | - | ไฟล์ตั้งค่าด่าน |
| `target` | `Transform` | - | ผู้เล่นที่กล้องตาม |
| `IsFirstPerson` | `bool` | `> distanceSet && targetDistance <= 0f` | ซูมถึงศูนย์คือบุคคลที่หนึ่ง |
| `Distance` | `float` | `> currentDistance` | ระยะปัจจุบัน |
| `Yaw` | `float` | `> yaw` | มุมหันปัจจุบัน |
| `IsAutoFollowing` | `bool` | `> autoFollow` | กำลังตามอัตโนมัติไหม |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `SetYaw` | public | หันกล้องไปทาง yaw ที่กำหนดทันที เช่นหลังเกิดใหม่ |
| `BeginAutoFollow` | public | เริ่มตามอัตโนมัติ (ใช้ตอนร่อน): ค่อย ๆ หมุนกล้องเข้าหามุมที่กำหนดด้วย `sharpness` ต่อวินาที และถอยไปที่ `distance` เมตร. เมาส์/จอยยังใช้ได้. `EndAutoFollow` คืนการซูมเดิม. |
| `EndAutoFollow` | public | จบการตามอัตโนมัติและคืนระยะซูมเดิม ถ้าไม่ได้ทำงานก็ไม่ทำอะไร |
| `AddTouchLook` | public | เพิ่มการลากนิ้ว (พิกเซล) เข้าไปในมุมกล้อง |
| `AddZoom` | public | ซูมตามเมตรที่กำหนด: บวก = ถอยออก, ลบ = เข้าใกล้ |
| `EnsureDistance` | private | ตั้งระยะเริ่มต้นครั้งเดียว |
| `AddPinchZoom` | public | เพิ่มการบีบสองนิ้ว: `spreadPixels` คือระยะห่างนิ้วที่เพิ่มในเฟรมนี้ (ลบเมื่อหุบ). กางนิ้ว = ซูมเข้า, หุบนิ้ว = ซูมออก. |
| `ApplyLook` | private | หมุนกล้องตามองศา |
| `LateUpdate` | private | หลัง Update ทุกเฟรม |
| `OnDisable` | private | ปิดกล้องแล้วแสดงโมเดลคืน |
| `SetModelHidden` | private | ซ่อน/แสดงโมเดลผู้เล่น (เก็บเงาไว้) |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่มีค่าตั้งก็ข้าม
- จำระยะเดิมครั้งแรก
- ไม่ได้ตามอยู่ก็ข้าม
- ต่ำกว่าเกณฑ์ให้ดีดเข้าบุคคลที่หนึ่งหรือออก
- ตั้งแล้วก็ข้าม
- ไม่มีค่าตั้งหรือจอผิดปกติก็ข้าม
- ขาดของก็ข้าม
- ตั้งค่าครั้งแรก
- กดขวาค้างแล้วหมุนกล้อง
- ล้อเมาส์ (นับตามเครื่องหมายเพราะแต่ละเบราว์เซอร์ให้ค่าต่างกัน)
- ซูมทีละขั้น
- หมุนกล้องด้วยจอยขวา
- ตามอัตโนมัติตอนร่อน
- ใกล้มากแล้วก็ให้เท่ากันเลย
- ออกจากบุคคลที่หนึ่งให้มุมเงยกลับในขอบเขต
- ค่าเดิมก็ข้าม
- เหลือแค่เงาหรือแสดงปกติ

## โค้ดทั้งหมด

โค้ดเต็มของทุก script ในโฟลเดอร์นี้ ทุกบรรทัดมีคำอธิบายภาษาไทยท้ายบรรทัด (`// ...`)

<details>
<summary><b>Checkpoint.cs</b> (67 บรรทัด)</summary>

```csharp
using System; // ใช้ Action สำหรับ event
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// จุดเช็คพอยต์ (trigger) ผู้เล่นแตะแล้วจะกลายเป็นจุดเกิดใหม่ (ดู <see cref="ObbyLevelManager"/>).
    /// ต้องมี trigger collider บน GameObject เดียวกัน. Implements: story-001 criterion 2.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class Checkpoint : MonoBehaviour // คลาสเช็คพอยต์
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // id สีหลักของ shader

        [SerializeField, Tooltip("Where the player reappears. Defaults to this transform; its Y rotation is the facing.")] // จุดที่ผู้เล่นเกิดใหม่
        private Transform respawnPoint; // ตำแหน่งเกิดใหม่ (ว่างได้)

        [SerializeField, Tooltip("Renderer tinted to show whether the checkpoint has been reached (optional).")] // ตัวที่จะย้อมสี
        private Renderer tintRenderer; // Renderer ที่เปลี่ยนสีตามสถานะ

        [SerializeField, Tooltip("Tint before the checkpoint is reached.")] // สีก่อนแตะ
        private Color inactiveColor = new Color(1f, 0.85f, 0.2f); // สีเหลืองตอนยังไม่แตะ

        [SerializeField, Tooltip("Tint once the checkpoint is reached.")] // สีหลังแตะ
        private Color activeColor = new Color(0.2f, 0.9f, 0.4f); // สีเขียวเมื่อแตะแล้ว

        private MaterialPropertyBlock propertyBlock; // ใช้เปลี่ยนสีโดยไม่สร้าง material ใหม่

        /// <summary>เกิดขึ้นทุกครั้งที่ผู้เล่นแตะเช็คพอยต์นี้</summary>
        public event Action<Checkpoint> Touched; // แจ้งว่าผู้เล่นแตะแล้ว

        /// <summary>true เมื่อผู้เล่นเคยแตะอย่างน้อยหนึ่งครั้ง</summary>
        public bool IsActivated { get; private set; } // เคยแตะแล้วหรือยัง

        /// <summary>ตำแหน่งโลกที่ผู้เล่นเกิดใหม่ (ก่อนบวกความสูง)</summary>
        public Vector3 RespawnPosition => SpawnTransform.position; // ตำแหน่งเกิดใหม่

        /// <summary>มุมหัน (องศา) ของผู้เล่นตอนเกิดใหม่</summary>
        public float RespawnYaw => SpawnTransform.eulerAngles.y; // ทิศที่หันตอนเกิด

        private Transform SpawnTransform => respawnPoint != null ? respawnPoint : transform; // ใช้ respawnPoint ถ้ามี ไม่งั้นใช้ตัวเอง

        /// <summary>ตั้งเป็นเช็คพอยต์ปัจจุบันและอัปเดตสี</summary>
        public void SetCurrent(bool isCurrent) // ตั้งสถานะเช็คพอยต์ปัจจุบัน
        {
            if (isCurrent) IsActivated = true; // ถ้าเป็นจุดปัจจุบันให้นับว่าแตะแล้ว
            ApplyTint(IsActivated); // เปลี่ยนสีตามสถานะ
        }

        private void Awake() => ApplyTint(false); // เริ่มเกมด้วยสีที่ยังไม่แตะ

        private void OnTriggerEnter(Collider other) // มีอะไรเข้ามาใน trigger
        {
            if (other.GetComponentInParent<PlayerController>() == null) return; // ไม่ใช่ผู้เล่นก็ไม่สนใจ
            Touched?.Invoke(this); // แจ้งว่าผู้เล่นแตะ
        }

        private void ApplyTint(bool active) // ย้อมสีตามสถานะ
        {
            if (tintRenderer == null) return; // ไม่มี Renderer ก็ข้าม
            propertyBlock ??= new MaterialPropertyBlock(); // สร้าง property block ครั้งแรก
            tintRenderer.GetPropertyBlock(propertyBlock); // อ่านค่าปัจจุบัน
            propertyBlock.SetColor(BaseColorId, active ? activeColor : inactiveColor); // ใส่สีที่ต้องการ
            tintRenderer.SetPropertyBlock(propertyBlock); // ส่งสีกลับไปที่ Renderer
        }
    }
}
```

</details>

<details>
<summary><b>FinishTrigger.cs</b> (22 บรรทัด)</summary>

```csharp
using System; // ใช้ Action สำหรับ event
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// trigger เส้นชัยของด่าน เรียก <see cref="Reached"/> เมื่อผู้เล่นเข้ามา;
    /// <see cref="ObbyLevelManager"/> ตัดสินว่ายังนับไหม (เวลายังไม่หมด). Implements: story-001 criterion 4.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class FinishTrigger : MonoBehaviour // คลาสเส้นชัย
    {
        /// <summary>เกิดขึ้นเมื่อผู้เล่นเข้าเส้นชัย</summary>
        public event Action Reached; // แจ้งว่าถึงเส้นชัย

        private void OnTriggerEnter(Collider other) // มีอะไรเข้ามาใน trigger
        {
            if (other.GetComponentInParent<PlayerController>() == null) return; // ไม่ใช่ผู้เล่นก็ข้าม
            Reached?.Invoke(); // แจ้งว่าผู้เล่นถึงเส้นชัย
        }
    }
}
```

</details>

<details>
<summary><b>KillVolume.cs</b> (22 บรรทัด)</summary>

```csharp
using System; // ใช้ Action สำหรับ event
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// trigger ที่นับว่าตก (ลาวา, เหว) เรียก <see cref="PlayerEntered"/> เมื่อผู้เล่นแตะ;
    /// <see cref="ObbyLevelManager"/> จะให้เกิดใหม่. Implements: story-001 criterion 2.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class KillVolume : MonoBehaviour // คลาสพื้นที่ตาย
    {
        /// <summary>เกิดขึ้นเมื่อผู้เล่นเข้าพื้นที่</summary>
        public event Action PlayerEntered; // แจ้งว่าผู้เล่นตก/โดน

        private void OnTriggerEnter(Collider other) // มีอะไรเข้ามาใน trigger
        {
            if (other.GetComponentInParent<PlayerController>() == null) return; // ไม่ใช่ผู้เล่นก็ข้าม
            PlayerEntered?.Invoke(); // แจ้งให้ผู้เล่นเกิดใหม่
        }
    }
}
```

</details>

<details>
<summary><b>LevelTimer.cs</b> (56 บรรทัด)</summary>

```csharp
using System; // ใช้ Action และ Math

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ตัวจับเวลานับถอยหลังของด่าน (C# ธรรมดา ไม่พึ่ง Unity) เจ้าของเรียก Tick ด้วย delta time.
    /// การเกิดใหม่ไม่รีเซ็ตเวลา นับลงจนกว่า <see cref="Stop"/> หรือหมดเวลา. Implements: story-001.
    /// </summary>
    public sealed class LevelTimer // คลาสตัวจับเวลา
    {
        /// <summary>เกิดครั้งเดียวเมื่อเวลาเหลือศูนย์</summary>
        public event Action Expired; // แจ้งว่าหมดเวลา

        /// <summary>เวลาทั้งหมด (วินาที)</summary>
        public float Duration { get; } // ความยาวเวลาทั้งหมด

        /// <summary>เวลาที่เหลือ ไม่ต่ำกว่าศูนย์</summary>
        public float Remaining { get; private set; } // เวลาที่เหลือ

        /// <summary>true ขณะกำลังนับถอยหลัง</summary>
        public bool IsRunning { get; private set; } // กำลังเดินอยู่ไหม

        /// <summary>true เมื่อเวลาหมดแล้ว</summary>
        public bool HasExpired { get; private set; } // หมดเวลาแล้วหรือยัง

        /// <summary>สร้างตัวจับเวลาที่หยุดอยู่ ด้วยเวลาเป็นวินาที</summary>
        public LevelTimer(float durationSeconds) // สร้างตัวจับเวลาใหม่
        {
            Duration = Math.Max(0f, durationSeconds); // กันเวลาติดลบ
            Remaining = Duration; // เริ่มด้วยเวลาเต็ม
        }

        /// <summary>เริ่ม/เดินต่อ ไม่มีผลถ้าหมดเวลาแล้ว</summary>
        public void Start() // เริ่มนับ
        {
            if (!HasExpired) IsRunning = true; // เดินต่อเฉพาะตอนยังไม่หมดเวลา
        }

        /// <summary>หยุดนับแต่เก็บเวลาที่เหลือ (ใช้ตอนผ่านด่าน)</summary>
        public void Stop() => IsRunning = false; // หยุดนับเวลา

        /// <summary>เดินเวลาไป <paramref name="deltaSeconds"/> ถ้ากำลังนับอยู่</summary>
        public void Tick(float deltaSeconds) // เรียกทุกเฟรม
        {
            if (!IsRunning || deltaSeconds <= 0f) return; // ไม่ได้นับหรือ delta ไม่ถูกต้องก็ข้าม

            Remaining -= deltaSeconds; // ลดเวลาที่เหลือ
            if (Remaining > 0f) return; // ยังเหลือเวลาก็จบ

            Remaining = 0f; // ล็อกไว้ที่ศูนย์
            IsRunning = false; // หยุดนับ
            HasExpired = true; // บันทึกว่าหมดเวลา
            Expired?.Invoke(); // แจ้งว่าหมดเวลา
        }
    }
}
```

</details>

<details>
<summary><b>ObbyLevelConfig.cs</b> (112 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ค่าที่นักออกแบบปรับได้ของหนึ่งด่าน obby: การเคลื่อนที่, เวลา, ความสูงที่ตาย และกล้อง.
    /// สร้างหนึ่ง asset ต่อด่าน (Assets/Create/Weather For Sale/Obby Level Config).
    /// Implements: design/game-brief.md และ story-001-obby-first-level.md.
    /// </summary>
    [CreateAssetMenu(fileName = "ObbyLevelConfig", menuName = "Weather For Sale/Obby Level Config")] // เมนูสร้าง asset
    public sealed class ObbyLevelConfig : ScriptableObject // ไฟล์ตั้งค่าด่าน
    {
        [Header("Player movement")] // หมวดการเคลื่อนที่ผู้เล่น
        [Tooltip("Top horizontal speed in metres per second.")] // คำอธิบาย
        [Min(0f)] public float moveSpeed = 6f; // ความเร็ววิ่งสูงสุด

        [Tooltip("Horizontal acceleration on the ground, metres per second squared.")] // คำอธิบาย
        [Min(0f)] public float groundAcceleration = 45f; // ความเร่งบนพื้น

        [Tooltip("Horizontal acceleration in the air as a fraction of ground acceleration (0..1).")] // คำอธิบาย
        [Range(0f, 1f)] public float airControl = 0.6f; // บังคับกลางอากาศได้แค่ไหน

        [Tooltip("How fast the character turns toward the move direction, degrees per second.")] // คำอธิบาย
        [Min(0f)] public float turnSpeed = 720f; // ความเร็วหันตัว

        [Tooltip("Upward speed at the moment of a jump, metres per second.")] // คำอธิบาย
        [Min(0f)] public float jumpSpeed = 9f; // ความเร็วกระโดด

        [Tooltip("Downward acceleration, metres per second squared (positive number).")] // คำอธิบาย
        [Min(0f)] public float gravity = 25f; // แรงโน้มถ่วง

        [Tooltip("Terminal falling speed, metres per second (positive number).")] // คำอธิบาย
        [Min(0f)] public float maxFallSpeed = 40f; // ความเร็วตกสูงสุด

        [Tooltip("Seconds after leaving a ledge during which a jump is still allowed.")] // คำอธิบาย
        [Min(0f)] public float coyoteTime = 0.1f; // เวลากระโดดได้หลังเดินตกขอบ

        [Tooltip("Seconds a jump press is remembered before landing.")] // คำอธิบาย
        [Min(0f)] public float jumpBufferTime = 0.12f; // จำปุ่มกระโดดก่อนถึงพื้น

        [Tooltip("Small downward speed applied while grounded so the controller stays glued to the floor.")] // คำอธิบาย
        [Min(0f)] public float groundedStickSpeed = 2f; // แรงกดติดพื้น

        [Header("Level rules")] // หมวดกติกาด่าน
        [Tooltip("Time limit for the level in seconds. The timer keeps running across respawns.")] // คำอธิบาย
        [Min(1f)] public float levelTimeSeconds = 180f; // เวลาจำกัดของด่าน

        [Tooltip("Remaining seconds at or below which the HUD timer is shown in the warning colour.")] // คำอธิบาย
        [Min(0f)] public float lowTimeWarningSeconds = 30f; // เวลาที่เริ่มเตือน

        [Tooltip("World Y below which the player counts as fallen and respawns at the last checkpoint.")] // คำอธิบาย
        public float killHeight = -15f; // ต่ำกว่านี้นับว่าตก

        [Tooltip("Metres above a checkpoint's respawn point at which the player is placed.")] // คำอธิบาย
        [Min(0f)] public float respawnHeightOffset = 0.25f; // ความสูงตอนเกิดใหม่

        [Header("Camera")] // หมวดกล้อง
        [Tooltip("Distance from the pivot to the camera, metres.")] // คำอธิบาย
        [Min(0.1f)] public float cameraDistance = 2.75f; // ระยะกล้องเริ่มต้น

        [Tooltip("Closest the player can zoom in, metres. 0 = first person.")] // คำอธิบาย
        [Min(0f)] public float cameraMinDistance = 0f; // ซูมเข้าใกล้สุด

        [Tooltip("Farthest the player can zoom out, metres.")] // คำอธิบาย
        [Min(0.1f)] public float cameraMaxDistance = 4f; // ซูมออกไกลสุด

        [Tooltip("Zooming closer than this (metres) snaps to first person.")] // คำอธิบาย
        [Min(0f)] public float firstPersonEnterDistance = 0.75f; // ใกล้กว่านี้เข้ามุมมองบุคคลที่หนึ่ง

        [Tooltip("The player model is hidden (shadow kept) when the camera is closer than this, metres.")] // คำอธิบาย
        [Min(0f)] public float firstPersonHideDistance = 0.5f; // ใกล้กว่านี้ซ่อนโมเดล

        [Tooltip("Camera height above the player's feet in first person, metres (eye level).")] // คำอธิบาย
        public float firstPersonEyeHeight = 1.25f; // ความสูงระดับตา

        [Tooltip("Lowest pitch in first person, degrees (negative looks up).")] // คำอธิบาย
        public float firstPersonMinPitch = -60f; // มองขึ้นได้สุดในบุคคลที่หนึ่ง

        [Tooltip("Metres zoomed per mouse-wheel notch.")] // คำอธิบาย
        [Min(0f)] public float scrollZoomStep = 0.5f; // ซูมต่อการหมุนล้อเมาส์

        [Tooltip("Metres zoomed when two fingers spread apart by one full screen height.")] // คำอธิบาย
        [Min(0f)] public float pinchZoomPerScreen = 8f; // ซูมด้วยสองนิ้ว

        [Tooltip("Higher = the camera reaches a new zoom distance faster.")] // คำอธิบาย
        [Min(0f)] public float zoomSharpness = 12f; // ความไวของการซูม

        [Tooltip("Height of the camera pivot above the player's feet, metres.")] // คำอธิบาย
        public float cameraPivotHeight = 1.1f; // ความสูงจุดหมุนกล้อง

        [Tooltip("Pitch the camera starts at, degrees (positive looks down).")] // คำอธิบาย
        public float cameraStartPitch = 18f; // มุมก้มเริ่มต้น

        [Tooltip("Lowest pitch, degrees (negative looks up).")] // คำอธิบาย
        public float cameraMinPitch = -10f; // มุมเงยสุด

        [Tooltip("Highest pitch, degrees.")] // คำอธิบาย
        public float cameraMaxPitch = 65f; // มุมก้มสุด

        [Tooltip("Mouse look speed in degrees per pixel (hold right mouse button).")] // คำอธิบาย
        [Min(0f)] public float mouseLookSensitivity = 0.15f; // ความไวเมาส์

        [Tooltip("Touch look speed in degrees per screen pixel dragged.")] // คำอธิบาย
        [Min(0f)] public float touchLookSensitivity = 0.2f; // ความไวการลากนิ้ว

        [Tooltip("Gamepad right-stick look speed in degrees per second.")] // คำอธิบาย
        [Min(0f)] public float gamepadLookSpeed = 140f; // ความไวจอยขวา

        [Tooltip("Higher = the camera pivot catches up with the player faster.")] // คำอธิบาย
        [Min(0f)] public float cameraFollowSharpness = 14f; // ความไวที่กล้องตามผู้เล่น
    }
}
```

</details>

<details>
<summary><b>ObbyLevelManager.cs</b> (166 บรรทัด)</summary>

```csharp
using System; // ใช้ Action และ Array
using UnityEngine; // ใช้คลาสของ Unity
using UnityEngine.SceneManagement; // ใช้โหลดฉากใหม่

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>ช่วงสถานะของด่าน obby</summary>
    public enum ObbyLevelState // สถานะของด่าน
    {
        /// <summary>เวลาเดิน ผู้เล่นควบคุมได้</summary>
        Playing, // กำลังเล่น
        /// <summary>ถึงเส้นชัยก่อนหมดเวลา</summary>
        Completed, // ผ่านด่าน
        /// <summary>หมดเวลาก่อนถึงเส้นชัย</summary>
        GameOver, // แพ้
    }

    /// <summary>
    /// คุมกติกาของด่าน: ตัวจับเวลา, เช็คพอยต์, การเกิดใหม่, จำนวนครั้งที่ตก และสถานะ Playing / Completed / GameOver.
    /// ต่อกันด้วย reference ที่ serialize (ไม่ใช้ singleton); UI ฟังแค่ event. สถานะจบเป็นค่าสุดท้ายจนกว่า
    /// <see cref="RestartLevel"/> จะโหลดฉากใหม่. Implements: story-001 criteria 2-6.
    /// </summary>
    public sealed class ObbyLevelManager : MonoBehaviour // ตัวจัดการด่าน
    {
        [SerializeField] private ObbyLevelConfig config; // ค่าตั้งของด่าน
        [SerializeField] private PlayerController player; // ผู้เล่น
        [SerializeField] private ThirdPersonCamera playerCamera; // กล้องผู้เล่น
        [SerializeField, Tooltip("Initial spawn point, used until a checkpoint is touched.")] // จุดเกิดแรก
        private Transform startPoint; // จุดเริ่มต้นก่อนแตะเช็คพอยต์
        [SerializeField] private Checkpoint[] checkpoints = Array.Empty<Checkpoint>(); // เช็คพอยต์ทั้งหมด
        [SerializeField] private FinishTrigger finish; // เส้นชัย
        [SerializeField] private KillVolume[] killVolumes = Array.Empty<KillVolume>(); // พื้นที่ตายทั้งหมด

        private LevelTimer timer; // ตัวจับเวลาด่าน
        [SerializeField, Tooltip("After a respawn, more hazard touches within this many seconds are ignored (one hit = one fall).")] // เวลากันโดนซ้ำ
        private float respawnGraceSeconds = 0.3f; // ช่วงไม่นับการโดนซ้ำหลังเกิดใหม่

        private float lastRespawnTime = float.NegativeInfinity; // เวลาที่เกิดใหม่ล่าสุด
        private Vector3 respawnPosition; // ตำแหน่งเกิดใหม่ปัจจุบัน
        private float respawnYaw; // ทิศหันตอนเกิดใหม่

        /// <summary>เกิดทุกครั้งที่ <see cref="State"/> เปลี่ยน</summary>
        public event Action<ObbyLevelState> StateChanged; // แจ้งสถานะเปลี่ยน

        /// <summary>เกิดหลังเกิดใหม่ทุกครั้ง พร้อมจำนวนครั้งที่ตกรวม (story 005 ฟังอยู่)</summary>
        public event Action<int> DeathCountChanged; // แจ้งจำนวนครั้งที่ตาย

        /// <summary>เกิดเมื่อเช็คพอยต์กลายเป็นจุดเกิดใหม่</summary>
        public event Action<Checkpoint> CheckpointReached; // แจ้งว่าถึงเช็คพอยต์

        /// <summary>สถานะปัจจุบันของด่าน</summary>
        public ObbyLevelState State { get; private set; } = ObbyLevelState.Playing; // เริ่มที่กำลังเล่น

        /// <summary>จำนวนครั้งที่ตก (เกิดใหม่) ในรอบนี้ ทั้งจาก killHeight และ <see cref="KillVolume"/></summary>
        public int DeathCount { get; private set; } // จำนวนครั้งที่ตาย

        /// <summary>ตัวจับเวลาของด่าน</summary>
        public LevelTimer Timer => timer; // ส่งตัวจับเวลาออกไป

        /// <summary>วินาทีที่เหลือ</summary>
        public float RemainingSeconds => timer.Remaining; // เวลาที่เหลือ

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            timer = new LevelTimer(config.levelTimeSeconds); // สร้างตัวจับเวลา
            timer.Expired += OnTimerExpired; // ฟังตอนหมดเวลา

            Transform spawn = startPoint != null ? startPoint : player.transform; // ใช้จุดเริ่มหรือตำแหน่งผู้เล่น
            respawnPosition = spawn.position; // ตำแหน่งเกิดแรก
            respawnYaw = spawn.eulerAngles.y; // ทิศหันแรก
        }

        private void OnEnable() => Subscribe(true); // เริ่มฟัง event

        private void OnDisable() => Subscribe(false); // เลิกฟัง event

        private void Subscribe(bool on) // ผูก/ถอด event ของเช็คพอยต์ พื้นที่ตาย และเส้นชัย
        {
            foreach (Checkpoint checkpoint in checkpoints) // วนเช็คพอยต์
            {
                if (checkpoint == null) continue; // ข้ามช่องว่าง
                if (on) checkpoint.Touched += OnCheckpointTouched; // ผูก
                else checkpoint.Touched -= OnCheckpointTouched; // ถอด
            }
            foreach (KillVolume volume in killVolumes) // วนพื้นที่ตาย
            {
                if (volume == null) continue; // ข้ามช่องว่าง
                if (on) volume.PlayerEntered += OnPlayerFell; // ผูก
                else volume.PlayerEntered -= OnPlayerFell; // ถอด
            }
            if (finish == null) return; // ไม่มีเส้นชัยก็จบ
            if (on) finish.Reached += OnFinishReached; // ผูกเส้นชัย
            else finish.Reached -= OnFinishReached; // ถอดเส้นชัย
        }

        private void OnDestroy() // ถูกทำลาย
        {
            if (timer != null) timer.Expired -= OnTimerExpired; // เลิกฟังตัวจับเวลา
        }

        private void Start() => timer.Start(); // เริ่มนับเวลา

        private void Update() // ทุกเฟรม
        {
            if (State != ObbyLevelState.Playing) return; // ไม่ได้เล่นอยู่ก็ข้าม

            timer.Tick(Time.deltaTime); // เดินเวลา

            if (State == ObbyLevelState.Playing && player.transform.position.y < config.killHeight) Respawn(); // ยังเล่นอยู่และตกต่ำเกินก็เกิดใหม่
        }

        /// <summary>โหลดฉากปัจจุบันใหม่ เริ่มด่านจากต้น</summary>
        public void RestartLevel() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // โหลดฉากเดิมใหม่

        private void OnCheckpointTouched(Checkpoint checkpoint) // ผู้เล่นแตะเช็คพอยต์
        {
            if (State != ObbyLevelState.Playing) return; // ไม่ได้เล่นอยู่ก็ข้าม

            respawnPosition = checkpoint.RespawnPosition; // ตั้งจุดเกิดใหม่
            respawnYaw = checkpoint.RespawnYaw; // ตั้งทิศหัน

            foreach (Checkpoint other in checkpoints) // อัปเดตสีทุกเช็คพอยต์
            {
                if (other != null) other.SetCurrent(other == checkpoint); // อันที่แตะเป็นอันปัจจุบัน
            }
            CheckpointReached?.Invoke(checkpoint); // แจ้งว่าถึงเช็คพอยต์
        }

        public void OnPlayerFell() // ผู้เล่นโดนพื้นที่ตาย
        {
            if (State != ObbyLevelState.Playing || Time.time < lastRespawnTime + respawnGraceSeconds) return; // โดนหลาย trigger พร้อมกันนับครั้งเดียว
            Respawn(); // เกิดใหม่
        }

        private void Respawn() // ให้ผู้เล่นเกิดใหม่ (ไม่แตะตัวจับเวลา)
        {
            player.TeleportTo(respawnPosition + Vector3.up * config.respawnHeightOffset, respawnYaw); // ย้ายผู้เล่นไปจุดเกิด
            if (playerCamera != null) playerCamera.SetYaw(respawnYaw); // หมุนกล้องตาม

            lastRespawnTime = Time.time; // จำเวลาเกิดใหม่
            DeathCount++; // นับการตาย
            DeathCountChanged?.Invoke(DeathCount); // แจ้งจำนวนครั้งที่ตาย
        }

        private void OnFinishReached() // ถึงเส้นชัย
        {
            if (State != ObbyLevelState.Playing) return; // ไม่ได้เล่นอยู่ก็ข้าม
            timer.Stop(); // หยุดเวลา
            SetState(ObbyLevelState.Completed); // ผ่านด่าน
        }

        private void OnTimerExpired() // หมดเวลา
        {
            if (State != ObbyLevelState.Playing) return; // ไม่ได้เล่นอยู่ก็ข้าม
            SetState(ObbyLevelState.GameOver); // แพ้
        }

        private void SetState(ObbyLevelState newState) // เปลี่ยนสถานะ
        {
            State = newState; // ตั้งสถานะใหม่
            player.ControlEnabled = newState == ObbyLevelState.Playing; // ควบคุมได้เฉพาะตอนเล่น
            player.SetVirtualMove(Vector2.zero); // ล้างปุ่มเดินบนจอ
            StateChanged?.Invoke(newState); // แจ้งสถานะเปลี่ยน
        }
    }
}
```

</details>

<details>
<summary><b>PlayerAnimator.cs</b> (68 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ส่งสถานะจาก <see cref="PlayerController"/> ไปยัง Animator: "Speed" 0..1 (ยืน → เดิน → วิ่ง),
    /// "Grounded", "VerticalSpeed" และ trigger "Jump" ตอนเริ่มกระโดด. เป็นภาพอย่างเดียว ไม่ขยับผู้เล่น.
    /// </summary>
    public sealed class PlayerAnimator : MonoBehaviour // ตัวคุมแอนิเมชันผู้เล่น
    {
        private static readonly int SpeedId = Animator.StringToHash("Speed"); // id พารามิเตอร์ความเร็ว
        private static readonly int GroundedId = Animator.StringToHash("Grounded"); // id พารามิเตอร์อยู่บนพื้น
        private static readonly int VerticalSpeedId = Animator.StringToHash("VerticalSpeed"); // id ความเร็วแนวตั้ง
        private static readonly int JumpId = Animator.StringToHash("Jump"); // id trigger กระโดด

        [SerializeField, Tooltip("Movement source.")] // แหล่งการเคลื่อนที่
        private PlayerController player; // ตัวควบคุมผู้เล่น

        [SerializeField, Tooltip("Animator on the character model (child of the player).")] // Animator ของโมเดล
        private Animator animator; // Animator ที่จะสั่ง

        [SerializeField, Tooltip("How quickly the Speed parameter follows the real speed (higher = snappier).")] // ความไวของ Speed
        private float speedDamping = 12f; // ยิ่งสูงยิ่งตามไว

        private float smoothedSpeed; // ความเร็วที่ทำให้นุ่มแล้ว
        private GlideMode glide; // โหมดร่อน (เพิ่มตอนร่อนครั้งแรก)

        private void OnEnable() // เปิดใช้งาน
        {
            if (player != null) player.Jumped += OnJumped; // ฟังตอนกระโดด
        }

        private void OnDisable() // ปิดใช้งาน
        {
            if (player != null) player.Jumped -= OnJumped; // เลิกฟัง
        }

        private void Update() // ทุกเฟรม
        {
            if (player == null || animator == null) return; // ขาดของก็ข้าม

            if (glide == null) player.TryGetComponent(out glide); // หา GlideMode (ถูกเพิ่มตอนร่อนครั้งแรก)
            if (glide != null && glide.IsGliding) // กำลังร่อน: ค้างท่ายืน ให้ GlideHandsIK ยกแขน
            {
                smoothedSpeed = 0f; // รีเซ็ตความเร็ว
                animator.SetFloat(SpeedId, 0f); // ไม่เล่นท่าเดิน
                animator.SetBool(GroundedId, true); // ทำเหมือนอยู่บนพื้น
                animator.SetFloat(VerticalSpeedId, 0f); // ไม่มีความเร็วแนวตั้ง
                return; // จบเฟรมนี้
            }

            Vector3 v = player.Velocity; // ความเร็วผู้เล่น
            float horizontal = new Vector2(v.x, v.z).magnitude / Mathf.Max(0.01f, player.MaxMoveSpeed); // ความเร็วแนวราบเทียบกับสูงสุด
            smoothedSpeed = Mathf.Lerp(smoothedSpeed, Mathf.Clamp01(horizontal), 1f - Mathf.Exp(-speedDamping * Time.deltaTime)); // ทำให้นุ่มแบบไม่ขึ้นกับเฟรม

            animator.SetFloat(SpeedId, smoothedSpeed); // ส่งความเร็ว
            animator.SetBool(GroundedId, player.IsGrounded); // ส่งสถานะอยู่บนพื้น
            animator.SetFloat(VerticalSpeedId, v.y); // ส่งความเร็วแนวตั้ง
        }

        private void OnJumped() // ผู้เล่นกระโดด
        {
            if (animator == null) return; // ไม่มี Animator ก็ข้าม
            if (animator.GetCurrentAnimatorStateInfo(0).shortNameHash == JumpId) animator.Play(JumpId, 0, 0f); // อยู่ท่า Jump แล้ว (ตกลงบนเห็ด): เริ่มท่ากางแขนใหม่
            else animator.SetTrigger(JumpId); // เล่นท่ากระโดด
        }
    }
}
```

</details>

<details>
<summary><b>PlayerController.cs</b> (413 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity
using UnityEngine.InputSystem; // ใช้ระบบอินพุตใหม่

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ตัวควบคุมผู้เล่นบุคคลที่สามของ obby: เดินและกระโดดตามทิศกล้องบน <see cref="CharacterController"/>.
    /// อ่านคีย์บอร์ด/จอยผ่าน Input System และรับอินพุตเสมือน (ทัชสกรีน) ผ่าน <see cref="SetVirtualMove"/>
    /// และ <see cref="RequestJump"/> จึงใช้ตัวควบคุมเดียวกัน. Implements: design/game-brief.md Controls, story-001 criterion 1.
    /// </summary>
    [RequireComponent(typeof(CharacterController))] // ต้องมี CharacterController
    public sealed class PlayerController : MonoBehaviour // ตัวควบคุมผู้เล่น
    {
        [SerializeField, Tooltip("Tunable movement values.")] // ค่าการเคลื่อนที่
        private ObbyLevelConfig config; // ไฟล์ตั้งค่าด่าน

        [SerializeField, Tooltip("Camera whose yaw defines 'forward'. Only its horizontal facing is used.")] // กล้องที่กำหนดทิศหน้า
        private Transform cameraReference; // กล้องอ้างอิง

        [SerializeField, Min(0f), Tooltip("Safety limit, metres per frame: if the surface under the player moves further than this in one frame (a platform snapping back), the carry is skipped.")] // ระยะพาสูงสุด
        private float maxCarryDistance = 2f; // ถ้าแท่นขยับเกินนี้ในเฟรมเดียวจะไม่พาไป

        [SerializeField, Range(0f, 1f), Tooltip("A contact counts as ground when its normal points up at least this much (1 = flat floor only).")] // เกณฑ์พื้น
        private float groundNormalMinY = 0.5f; // normal ชี้ขึ้นอย่างน้อยเท่านี้ถึงนับว่าพื้น

        [Header("Slippery slopes")] // หมวดเนินลื่น
        [SerializeField, Min(0f), Tooltip("Multiplier on the downhill pull on a tilted slippery surface. The pull is gravity projected on the slope, times (1 - Traction). 0 = no sliding.")] // แรงดึงลงเนิน
        private float slideGravityScale = 1f; // ตัวคูณแรงไถลลงเนิน

        [SerializeField, Min(0.1f), Tooltip("Drag on the slide, per second. Standing still, the player slides down at (downhill pull / drag); running uphill nets moveSpeed minus that.")] // แรงต้านการไถล
        private float slideDrag = 2f; // แรงต้านต่อวินาที

        [SerializeField, Range(0f, 45f), Tooltip("Surfaces tilted less than this many degrees count as flat (no slide).")] // มุมขั้นต่ำ
        private float slideMinAngle = 3f; // เอียงน้อยกว่านี้นับว่าเรียบ

        private const float SlopeProbeHeight = 0.5f; // ยิง ray จากเหนือเท้าเท่านี้
        private const float SlopeProbeDepth = 0.4f; // ยิงลงต่ำกว่าเท้าเท่านี้

        private CharacterController characterController; // ตัวขยับตัวละคร
        private InputAction moveAction; // action เดิน
        private InputAction jumpAction; // action กระโดด

        private Vector2 virtualMove; // ค่าจอยบนจอ
        private bool virtualJumpHeld; // ปุ่มกระโดดบนจอถูกกดค้างไหม
        private float horizontalSpeedX; // ความเร็วแกน X
        private float horizontalSpeedZ; // ความเร็วแกน Z
        private float verticalSpeed; // ความเร็วแนวตั้ง
        private float timeSinceGrounded = float.MaxValue; // เวลาตั้งแต่ออกจากพื้น
        private float jumpBufferRemaining; // เวลาที่ยังจำปุ่มกระโดดอยู่

        private RideableSurface surface; // พื้นที่ยืนอยู่ตอนนี้
        private Transform carrier; // transform ของพื้นที่พาไป
        private Vector3 carrierLocalPoint; // ตำแหน่งผู้เล่นในพิกัดของพื้น
        private RideableSurface groundSurfaceHit; // พื้นที่ชนในการขยับครั้งนี้
        private Collider lastGroundCollider; // collider พื้นล่าสุด (cache)
        private RideableSurface lastGroundSurface; // RideableSurface ของ collider ล่าสุด
        private Vector3 externalVelocity; // แรงผลักภายนอกของเฟรมนี้ (ลม)
        private float pendingLiftAcceleration; // แรงยกของเฟรมนี้ (ช่องลม)
        private float pendingLiftMaxSpeed; // ความเร็วขึ้นสูงสุดของแรงยก

        private Vector3 slideVelocity; // ความเร็วไถลลงเนินลื่น (ศูนย์บนพื้นอื่น)

        /// <summary><see cref="RideableSurface"/> ที่ยืนอยู่ หรือ null (พื้นนิ่งหรือลอยอยู่)</summary>
        public RideableSurface CurrentSurface => surface; // พื้นปัจจุบัน

        /// <summary>false = ไม่รับอินพุตและยืนนิ่ง (แพ้ / ผ่านด่าน)</summary>
        public bool ControlEnabled { get; set; } = true; // ควบคุมได้ไหม

        /// <summary>true ถ้าแตะพื้นตอนจบการอัปเดตล่าสุด</summary>
        public bool IsGrounded { get; private set; } // อยู่บนพื้นไหม

        /// <summary>ความเร็วในโลก (m/s) จากการอัปเดตล่าสุด (การเดินเอง + การไถล)</summary>
        public Vector3 Velocity => new Vector3(horizontalSpeedX + slideVelocity.x, verticalSpeed, horizontalSpeedZ + slideVelocity.z); // ความเร็วรวม

        /// <summary>ความเร็วสูงสุดจาก config ใช้ปรับ <see cref="Velocity"/> สำหรับแอนิเมชัน</summary>
        public float MaxMoveSpeed => config != null ? config.moveSpeed : 1f; // ความเร็ววิ่งสูงสุด

        /// <summary>เกิดในเฟรมที่เริ่มกระโดดจริง</summary>
        public event System.Action Jumped; // แจ้งว่ากระโดด

        /// <summary>true ขณะคอมโพเนนต์อื่น (<see cref="GlideMode"/>) ขยับผู้เล่นอยู่. ดู <see cref="SuspendMovement"/> / <see cref="ResumeMovement"/></summary>
        public bool MovementSuspended { get; private set; } // การเดินถูกพักไหม

        /// <summary>เกิดตอนจบ <see cref="TeleportTo"/> (เกิดใหม่) ทุกครั้ง</summary>
        public event System.Action Teleported; // แจ้งว่าถูกย้าย

        /// <summary>อินพุตเดินปัจจุบัน (WASD, ลูกศร, จอยซ้าย + จอยบนจอ): x = ขวา, y = หน้า, ยาว 0..1. ศูนย์เมื่อควบคุมไม่ได้</summary>
        public Vector2 MoveInput => !ControlEnabled || moveAction == null ? Vector2.zero : Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>() + virtualMove, 1f); // รวมอินพุตทุกแหล่ง

        /// <summary>true ขณะกดปุ่มกระโดด (คีย์/จอย/บนจอ) ค้าง; false เมื่อควบคุมไม่ได้</summary>
        public bool JumpHeld => ControlEnabled && ((jumpAction != null && jumpAction.IsPressed()) || virtualJumpHeld); // กดกระโดดค้างไหม

        /// <summary>ตั้งว่าปุ่มกระโดดบนจอถูกกดค้างไหม</summary>
        public void SetVirtualJumpHeld(bool held) => virtualJumpHeld = held; // จำสถานะปุ่มบนจอ

        /// <summary>ส่งการเคลื่อนที่ให้คอมโพเนนต์อื่นจนกว่า <see cref="ResumeMovement"/> (หรือเกิดใหม่): ออกจากพื้นและนับว่าลอย</summary>
        public void SuspendMovement() // พักการเดิน
        {
            if (MovementSuspended) return; // พักอยู่แล้วก็ข้าม
            MovementSuspended = true; // บันทึกว่าพัก
            SetSurface(null); // ออกจากพื้น
            IsGrounded = false; // นับว่าลอย
            slideVelocity = Vector3.zero; // ล้างการไถล
            externalVelocity = Vector3.zero; // ล้างแรงผลัก
            timeSinceGrounded = float.MaxValue; // ไม่มี coyote time
            jumpBufferRemaining = 0f; // ล้างปุ่มกระโดดที่จำไว้
        }

        /// <summary>รับการเคลื่อนที่กลับหลัง <see cref="SuspendMovement"/> เริ่มจาก <paramref name="velocity"/> (m/s)</summary>
        public void ResumeMovement(Vector3 velocity) // คืนการเดิน
        {
            MovementSuspended = false; // เลิกพัก
            SetSpeeds(velocity); // ตั้งความเร็วเริ่ม
            timeSinceGrounded = float.MaxValue; // ห้ามกระโดด coyote ออกจากการร่อน
            jumpBufferRemaining = 0f; // ล้างปุ่มกระโดดที่จำไว้
        }

        /// <summary>ขณะพักการเดิน ตั้งค่าที่ <see cref="Velocity"/> รายงาน (ใช้กับแอนิเมชัน)</summary>
        public void ReportSuspendedVelocity(Vector3 velocity) // รายงานความเร็วตอนพัก
        {
            if (MovementSuspended) SetSpeeds(velocity); // ตั้งเฉพาะตอนพักอยู่
        }

        private void SetSpeeds(Vector3 velocity) // ตั้งความเร็วทั้งสามแกน
        {
            horizontalSpeedX = velocity.x; // แกน X
            horizontalSpeedZ = velocity.z; // แกน Z
            verticalSpeed = velocity.y; // แนวตั้ง
        }

        /// <summary>ใส่ config และกล้องเมื่อสร้างผู้เล่นจากโค้ด (ไม่จำเป็นถ้าตั้งใน Inspector แล้ว)</summary>
        public void Initialize(ObbyLevelConfig levelConfig, Transform cameraTransform) // ตั้งค่าจากโค้ด
        {
            config = levelConfig; // ตั้ง config
            cameraReference = cameraTransform; // ตั้งกล้อง
        }

        /// <summary>ตั้งค่าจอยบนจอ (x = ขวา, y = หน้า, ยาว 0..1). ส่งศูนย์เมื่อปล่อย</summary>
        public void SetVirtualMove(Vector2 value) => virtualMove = Vector2.ClampMagnitude(value, 1f); // จำค่าจอยบนจอ

        /// <summary>สั่งกระโดดเหมือนเพิ่งกดปุ่ม (ปุ่มบนจอ)</summary>
        public void RequestJump() // ขอกระโดด
        {
            if (config != null) jumpBufferRemaining = config.jumpBufferTime; // จำปุ่มกระโดดไว้
        }

        /// <summary>
        /// เปลี่ยนความเร็วทันที (แท่นเด้ง). แนวราบบวกเพิ่มเข้าไป; แนวตั้งที่ไม่ใช่ศูนย์แทนที่ความเร็วเดิม
        /// และถ้าขึ้นจะยกผู้เล่นออกจากพื้นโดยไม่มี coyote time.
        /// </summary>
        public void Launch(Vector3 velocity) // ดีดผู้เล่น
        {
            horizontalSpeedX += velocity.x; // เพิ่มความเร็ว X
            horizontalSpeedZ += velocity.z; // เพิ่มความเร็ว Z
            if (Mathf.Approximately(velocity.y, 0f)) return; // ไม่มีแนวตั้งก็จบ

            verticalSpeed = velocity.y; // แทนที่ความเร็วแนวตั้ง
            if (velocity.y > 0f) // ดีดขึ้น
            {
                IsGrounded = false; // ออกจากพื้น
                timeSinceGrounded = float.MaxValue; // ไม่มี coyote time
                jumpBufferRemaining = 0f; // ล้างปุ่มกระโดด
                Jumped?.Invoke(); // เล่นท่ากระโดดตอนเด้งด้วย
            }
        }

        /// <summary>เพิ่มความเร็วลอย (m/s) สำหรับการขยับครั้งถัดไปเท่านั้น: เรียกทุกเฟรมขณะมีผล (ลม). ไม่เปลี่ยนความเร็วของผู้เล่นเอง</summary>
        public void AddExternalVelocity(Vector3 velocity) => externalVelocity += velocity; // สะสมแรงผลัก

        /// <summary>
        /// เพิ่มความเร่งขึ้นสำหรับการอัปเดตครั้งถัดไปเท่านั้น (ช่องลม): เรียกทุกเฟรม. บวกบนแรงโน้มถ่วง จึงต้องมากกว่า
        /// แรงโน้มถ่วงถึงจะยก; ไม่ดันความเร็วขึ้นเกิน <paramref name="maxUpSpeed"/>.
        /// </summary>
        public void AddLift(float acceleration, float maxUpSpeed) // เพิ่มแรงยก
        {
            pendingLiftAcceleration = Mathf.Max(pendingLiftAcceleration, acceleration); // ใช้ค่าที่แรงที่สุด
            pendingLiftMaxSpeed = Mathf.Max(pendingLiftMaxSpeed, maxUpSpeed); // ใช้เพดานที่สูงที่สุด
        }

        /// <summary>ย้ายผู้เล่นไปตำแหน่งและทิศที่กำหนดทันที ล้างโมเมนตัมทั้งหมด. ใช้ตอนเกิดใหม่ ไม่แตะตัวจับเวลา</summary>
        public void TeleportTo(Vector3 position, float yawDegrees) // วาร์ปผู้เล่น
        {
            SetSurface(null); // ออกจากพื้น
            externalVelocity = Vector3.zero; // ล้างแรงผลัก
            slideVelocity = Vector3.zero; // ล้างการไถล

            characterController.enabled = false; // ปิดก่อน เพราะ CharacterController จะทับการย้าย transform
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yawDegrees, 0f)); // ย้ายและหมุน
            characterController.enabled = true; // เปิดกลับ

            horizontalSpeedX = 0f; // ล้างความเร็ว X
            horizontalSpeedZ = 0f; // ล้างความเร็ว Z
            verticalSpeed = 0f; // ล้างความเร็วแนวตั้ง
            jumpBufferRemaining = 0f; // ล้างปุ่มกระโดด
            timeSinceGrounded = float.MaxValue; // ไม่มี coyote time

            MovementSuspended = false; // เกิดใหม่จบโหมดภายนอก (ร่อน) เสมอ
            Teleported?.Invoke(); // แจ้งว่าถูกย้าย
        }

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            characterController = GetComponent<CharacterController>(); // เก็บ CharacterController

            moveAction = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2"); // สร้าง action เดิน
            moveAction.AddCompositeBinding("2DVector") // ผูกปุ่ม WASD
                .With("Up", "<Keyboard>/w") // W ขึ้น
                .With("Down", "<Keyboard>/s") // S ลง
                .With("Left", "<Keyboard>/a") // A ซ้าย
                .With("Right", "<Keyboard>/d"); // D ขวา
            moveAction.AddCompositeBinding("2DVector") // ผูกปุ่มลูกศร
                .With("Up", "<Keyboard>/upArrow") // ลูกศรขึ้น
                .With("Down", "<Keyboard>/downArrow") // ลูกศรลง
                .With("Left", "<Keyboard>/leftArrow") // ลูกศรซ้าย
                .With("Right", "<Keyboard>/rightArrow"); // ลูกศรขวา
            moveAction.AddBinding("<Gamepad>/leftStick"); // จอยซ้าย

            jumpAction = new InputAction("Jump", InputActionType.Button); // สร้าง action กระโดด
            jumpAction.AddBinding("<Keyboard>/space"); // ปุ่ม Space
            jumpAction.AddBinding("<Gamepad>/buttonSouth"); // ปุ่มล่างของจอย
        }

        private void OnEnable() // เปิดใช้งาน
        {
            moveAction.Enable(); // เปิดอินพุตเดิน
            jumpAction.Enable(); // เปิดอินพุตกระโดด
        }

        private void OnDisable() // ปิดใช้งาน
        {
            SetSurface(null); // ออกจากพื้น
            moveAction.Disable(); // ปิดอินพุตเดิน
            jumpAction.Disable(); // ปิดอินพุตกระโดด
        }

        private void OnControllerColliderHit(ControllerColliderHit hit) // ชนอะไรระหว่างขยับ
        {
            if (hit.normal.y < groundNormalMinY) return; // ไม่ใช่พื้นก็ข้าม

            Collider ground = hit.collider; // collider ที่เหยียบ
            if (ground != lastGroundCollider) // เปลี่ยน collider ใหม่
            {
                lastGroundCollider = ground; // จำ collider
                lastGroundSurface = ground != null ? ground.GetComponentInParent<RideableSurface>() : null; // หา RideableSurface ครั้งเดียว
            }
            if (lastGroundSurface != null) groundSurfaceHit = lastGroundSurface; // บันทึกพื้นที่เหยียบ
        }

        /// <summary>เปลี่ยนพื้นที่ขี่อยู่ แจ้งพื้นเก่าและใหม่ แล้วจำจุดพาใหม่</summary>
        private void SetSurface(RideableSurface next) // ตั้งพื้นที่ยืน
        {
            if (next != surface) // เปลี่ยนพื้น
            {
                RideableSurface previous = surface; // พื้นเก่า
                surface = next; // พื้นใหม่
                if (previous != null) previous.SetRider(null); // บอกพื้นเก่าว่าออกแล้ว
                if (next != null) next.SetRider(this); // บอกพื้นใหม่ว่ามาแล้ว
            }

            carrier = surface != null ? surface.transform : null; // transform ที่พาไป
            if (carrier != null) carrierLocalPoint = carrier.InverseTransformPoint(transform.position); // จำตำแหน่งในพิกัดพื้น
        }

        /// <summary>
        /// normal ของพื้นใต้ผู้เล่น ถ้าเป็นพื้นเดียวกับที่ยืนและเอียงระหว่าง <see cref="slideMinAngle"/> กับขีดจำกัดที่เดินได้.
        /// ใช้ ray (ไม่ใช่ contact normal) จึงยืนขอบแท่นแล้วไม่นับเป็นเนิน.
        /// </summary>
        private bool TryGetSlopeNormal(out Vector3 normal) // หา normal ของเนิน
        {
            normal = Vector3.up; // ค่าเริ่มต้นคือพื้นเรียบ
            Vector3 origin = transform.position + Vector3.up * SlopeProbeHeight; // จุดยิงอยู่ในแคปซูล (ray ไม่ชนตัวเอง)
            if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, SlopeProbeHeight + SlopeProbeDepth, // ยิง ray ลง
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return false; // ไม่โดนอะไรก็ไม่ใช่เนิน

            RideableSurface hitSurface = hit.collider == lastGroundCollider ? lastGroundSurface : hit.collider.GetComponentInParent<RideableSurface>(); // พื้นที่ ray โดน
            if (hitSurface != surface) return false; // ไม่ใช่พื้นที่ยืนอยู่
            if (hit.normal.y < groundNormalMinY || hit.normal.y > Mathf.Cos(slideMinAngle * Mathf.Deg2Rad)) return false; // ชันเกินหรือเรียบเกิน
            normal = hit.normal; // ส่ง normal ของเนิน
            return true; // เป็นเนิน
        }

        private void OnDestroy() // ถูกทำลาย
        {
            moveAction?.Dispose(); // คืนทรัพยากร action เดิน
            jumpAction?.Dispose(); // คืนทรัพยากร action กระโดด
        }

        private void Update() // ทุกเฟรม
        {
            if (config == null) return; // ไม่มีค่าตั้งก็ข้าม

            if (MovementSuspended) // คอมโพเนนต์อื่น (ร่อน) ขยับอยู่: ทิ้งแรงรายเฟรมไม่ให้สะสม
            {
                externalVelocity = Vector3.zero; // ล้างแรงผลัก
                pendingLiftAcceleration = 0f; // ล้างแรงยก
                pendingLiftMaxSpeed = 0f; // ล้างเพดานแรงยก
                jumpBufferRemaining = 0f; // ล้างปุ่มกระโดด
                return; // จบเฟรม
            }

            float dt = Time.deltaTime; // เวลาของเฟรมนี้

            Vector2 input = Vector2.zero; // อินพุตเดิน
            if (ControlEnabled) // ควบคุมได้
            {
                input = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>() + virtualMove, 1f); // รวมคีย์บอร์ด/จอย/จอยบนจอ
                if (jumpAction.WasPressedThisFrame()) jumpBufferRemaining = config.jumpBufferTime; // จำการกดกระโดด
            }
            else jumpBufferRemaining = 0f; // ควบคุมไม่ได้ก็ล้างปุ่มกระโดด

            Vector3 moveDir = Vector3.zero; // ทิศเดินแนวราบตามกล้อง
            if (input.sqrMagnitude > 0.0001f) // มีอินพุต
            {
                Vector3 forward = cameraReference != null ? cameraReference.forward : transform.forward; // ทิศหน้าของกล้อง
                forward.y = 0f; // ตัดแนวตั้ง
                if (forward.sqrMagnitude < 0.0001f) forward = Vector3.forward; // กันทิศเป็นศูนย์
                forward.Normalize(); // ทำให้ยาว 1
                Vector3 right = new Vector3(forward.z, 0f, -forward.x); // ทิศขวา
                moveDir = forward * input.y + right * input.x; // ทิศเดินรวม
            }

            float slopeStick = 0f; // แรงกดเพิ่มบนเนิน
            if (IsGrounded && surface != null && surface.Traction < 1f && TryGetSlopeNormal(out Vector3 slopeNormal)) // อยู่บนเนินลื่น: แรงโน้มถ่วงดึงลงเนิน
            {
                float pull = config.gravity * slideGravityScale * (1f - surface.Traction) * slopeNormal.y; // แรงดึงลงเนิน
                slideVelocity += new Vector3(slopeNormal.x, 0f, slopeNormal.z) * (pull * dt); // เร่งการไถล
                slideVelocity -= slideVelocity * Mathf.Min(1f, slideDrag * dt); // แรงต้านจำกัดความเร็วไถล

                Vector3 downhill = new Vector3(slopeNormal.x, 0f, slopeNormal.z); // ทิศลงเนิน
                float tilt = downhill.magnitude; // ความชัน
                if (tilt > 0.0001f) // เอียงจริง
                {
                    float downhillSpeed = Vector3.Dot(new Vector3(horizontalSpeedX, 0f, horizontalSpeedZ) + slideVelocity, downhill / tilt); // ความเร็วลงเนิน
                    slopeStick = Mathf.Max(0f, downhillSpeed) * (tilt / Mathf.Max(0.05f, slopeNormal.y)); // กดลงแรงขึ้นตอนวิ่งลงเนิน
                }
            }
            else if (IsGrounded && slideVelocity.sqrMagnitude > 0f) // ออกจากเนินมาพื้นอื่น
            {
                horizontalSpeedX += slideVelocity.x; // ส่งการไถลเข้าความเร็วปกติ
                horizontalSpeedZ += slideVelocity.z; // ส่งการไถลเข้าความเร็วปกติ
                slideVelocity = Vector3.zero; // ล้างการไถล
            }

            float grip = IsGrounded && surface != null ? surface.Traction : 1f; // การยึดเกาะ (น้ำแข็งน้อย)
            float accel = config.groundAcceleration * (IsGrounded ? grip : config.airControl); // ความเร่ง (กลางอากาศน้อยกว่า)
            float maxDelta = accel * dt; // เปลี่ยนความเร็วได้สูงสุดในเฟรมนี้
            float targetX = moveDir.x * config.moveSpeed; // ความเร็ว X เป้าหมาย
            float targetZ = moveDir.z * config.moveSpeed; // ความเร็ว Z เป้าหมาย
            float dx = targetX - horizontalSpeedX; // ส่วนต่าง X
            float dz = targetZ - horizontalSpeedZ; // ส่วนต่าง Z
            float deltaLen = Mathf.Sqrt(dx * dx + dz * dz); // ขนาดส่วนต่าง
            if (deltaLen <= maxDelta || deltaLen < 0.0001f) // ถึงเป้าได้ในเฟรมนี้
            {
                horizontalSpeedX = targetX; // ตั้งเท่าเป้า
                horizontalSpeedZ = targetZ; // ตั้งเท่าเป้า
            }
            else // ยังไม่ถึง
            {
                float k = maxDelta / deltaLen; // สัดส่วนที่ขยับได้
                horizontalSpeedX += dx * k; // เข้าหาเป้า X
                horizontalSpeedZ += dz * k; // เข้าหาเป้า Z
            }

            if (IsGrounded) timeSinceGrounded = 0f; // อยู่บนพื้นรีเซ็ตเวลา
            else timeSinceGrounded += dt; // ลอยอยู่นับเวลา

            jumpBufferRemaining -= dt; // ลดเวลาจำปุ่มกระโดด
            bool canJump = timeSinceGrounded <= config.coyoteTime; // ยังอยู่ใน coyote time ไหม
            if (jumpBufferRemaining > 0f && canJump) // กระโดดได้
            {
                verticalSpeed = config.jumpSpeed; // ความเร็วกระโดด
                jumpBufferRemaining = 0f; // ใช้ปุ่มแล้ว
                timeSinceGrounded = float.MaxValue; // ใช้ coyote แล้ว: ห้ามกระโดดซ้อน
                Jumped?.Invoke(); // แจ้งว่ากระโดด
            }
            else if (IsGrounded && verticalSpeed <= 0f) verticalSpeed = -(config.groundedStickSpeed + slopeStick); // อยู่บนพื้น: กดติดพื้น
            else verticalSpeed = Mathf.Max(verticalSpeed - config.gravity * dt, -config.maxFallSpeed); // ลอยอยู่: ตกตามแรงโน้มถ่วง

            if (pendingLiftAcceleration > 0f) // มีแรงยกจากช่องลม
            {
                if (IsGrounded && verticalSpeed < 0f) verticalSpeed = 0f; // ยกออกจากพื้น
                if (verticalSpeed < pendingLiftMaxSpeed) verticalSpeed = Mathf.Min(verticalSpeed + pendingLiftAcceleration * dt, pendingLiftMaxSpeed); // เร่งขึ้นไม่เกินเพดาน
                pendingLiftAcceleration = 0f; // ใช้แล้วล้าง
                pendingLiftMaxSpeed = 0f; // ใช้แล้วล้าง
            }

            Vector3 carry = Vector3.zero; // ระยะที่พื้นพาไป
            if (IsGrounded && surface != null && carrier != null) // ยืนบนพื้นที่เคลื่อนที่
            {
                Physics.SyncTransforms(); // ให้ฟิสิกส์เห็นแท่นในตำแหน่งที่วาด
                carry = carrier.TransformPoint(carrierLocalPoint) - transform.position; // ระยะที่พื้นขยับตั้งแต่เฟรมก่อน
                carry += surface.SurfaceVelocity * dt; // บวกการไหลของผิว
                if (carry.sqrMagnitude > maxCarryDistance * maxCarryDistance) carry = Vector3.zero; // ขยับไกลเกินไม่พา
            }

            Vector3 velocity = new Vector3(horizontalSpeedX + slideVelocity.x, verticalSpeed, horizontalSpeedZ + slideVelocity.z); // ความเร็วรวม
            Vector3 motion = (velocity + externalVelocity) * dt + carry; // ระยะที่จะขยับเฟรมนี้
            externalVelocity = Vector3.zero; // แรงผลักใช้ครั้งเดียว
            groundSurfaceHit = null; // ล้างพื้นที่ชนก่อนขยับ
            characterController.Move(motion); // ขยับตัวละคร
            IsGrounded = characterController.isGrounded; // อัปเดตสถานะพื้น
            SetSurface(IsGrounded ? groundSurfaceHit : null); // ตั้งพื้นที่ยืน

            if ((characterController.collisionFlags & CollisionFlags.Above) != 0 && verticalSpeed > 0f) verticalSpeed = 0f; // ชนเพดานหยุดขึ้น

            if (moveDir.sqrMagnitude > 0.0001f) // มีทิศเดิน
            {
                Quaternion target = Quaternion.LookRotation(moveDir, Vector3.up); // มุมที่ต้องการ
                transform.rotation = Quaternion.RotateTowards(transform.rotation, target, config.turnSpeed * dt); // หันตามทิศเดิน
            }
        }
    }
}
```

</details>

<details>
<summary><b>ThirdPersonCamera.cs</b> (185 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity
using UnityEngine.InputSystem; // ใช้อ่านเมาส์และจอย
using UnityEngine.Rendering; // ใช้ ShadowCastingMode

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// กล้องบุคคลที่สามแบบโคจร. PC: กดเมาส์ขวาค้างแล้วลาก (หรือจอยขวา), ล้อเมาส์ซูม. มือถือ: ป้อนผ่าน
    /// <see cref="AddTouchLook"/> และ <see cref="AddPinchZoom"/>. ค่าทั้งหมดมาจาก <see cref="ObbyLevelConfig"/>.
    /// ซูมใกล้กว่า <c>firstPersonEnterDistance</c> จะเป็นมุมมองบุคคลที่หนึ่ง (ซ่อนโมเดล เหลือเงา).
    /// Implements: story-001 criterion 1.
    /// </summary>
    public sealed class ThirdPersonCamera : MonoBehaviour // กล้องบุคคลที่สาม
    {
        [SerializeField, Tooltip("Tunable camera values.")] // ค่าตั้งกล้อง
        private ObbyLevelConfig config; // ไฟล์ตั้งค่าด่าน

        [SerializeField, Tooltip("The transform to follow (the player).")] // เป้าหมายที่ตาม
        private Transform target; // ผู้เล่นที่กล้องตาม

        private float yaw; // มุมหันซ้ายขวา
        private float pitch; // มุมก้มเงย
        private Vector3 smoothedPivot; // จุดหมุนที่ทำให้นุ่มแล้ว
        private float targetDistance; // ระยะซูมเป้าหมาย
        private float currentDistance; // ระยะซูมปัจจุบัน
        private bool distanceSet; // ตั้งระยะเริ่มแล้วหรือยัง
        private bool initialised; // ตั้งค่าเริ่มแล้วหรือยัง
        private Renderer[] playerRenderers = System.Array.Empty<Renderer>(); // Renderer ของโมเดลผู้เล่น
        private bool modelHidden; // ตอนนี้ซ่อนโมเดลอยู่ไหม

        /// <summary>true ขณะอยู่ในมุมมองบุคคลที่หนึ่ง (ซูมเข้าสุด)</summary>
        public bool IsFirstPerson => distanceSet && targetDistance <= 0f; // ซูมถึงศูนย์คือบุคคลที่หนึ่ง

        /// <summary>ระยะกล้องถึงจุดหมุนตอนนี้ (เมตร)</summary>
        public float Distance => currentDistance; // ระยะปัจจุบัน

        /// <summary>มุมหันแนวนอนของกล้อง (องศา)</summary>
        public float Yaw => yaw; // มุมหันปัจจุบัน

        /// <summary>หันกล้องไปทาง yaw ที่กำหนดทันที เช่นหลังเกิดใหม่</summary>
        public void SetYaw(float yawDegrees) => yaw = yawDegrees; // ตั้งมุมหัน

        private bool autoFollow; // กำลังตามอัตโนมัติ (ตอนร่อน) ไหม
        private float autoFollowYaw; // มุมหันเป้าหมายตอนตามอัตโนมัติ
        private float autoFollowPitch; // มุมก้มเป้าหมายตอนตามอัตโนมัติ
        private float autoFollowSharpness; // ความไวตอนตามอัตโนมัติ
        private float savedTargetDistance; // ระยะซูมก่อนเริ่มตามอัตโนมัติ

        /// <summary>true ขณะ <see cref="BeginAutoFollow"/> ทำงานอยู่</summary>
        public bool IsAutoFollowing => autoFollow; // กำลังตามอัตโนมัติไหม

        /// <summary>
        /// เริ่มตามอัตโนมัติ (ใช้ตอนร่อน): ค่อย ๆ หมุนกล้องเข้าหามุมที่กำหนดด้วย <paramref name="sharpness"/> ต่อวินาที
        /// และถอยไปที่ <paramref name="distance"/> เมตร. เมาส์/จอยยังใช้ได้. <see cref="EndAutoFollow"/> คืนการซูมเดิม.
        /// </summary>
        public void BeginAutoFollow(float yawDegrees, float pitchDegrees, float distance, float sharpness) // เริ่มตามอัตโนมัติ
        {
            if (config == null) return; // ไม่มีค่าตั้งก็ข้าม
            EnsureDistance(); // ตั้งระยะเริ่มถ้ายังไม่ตั้ง
            if (!autoFollow) savedTargetDistance = targetDistance; // จำระยะเดิมครั้งแรก
            autoFollow = true; // เปิดโหมดตามอัตโนมัติ
            autoFollowYaw = yawDegrees; // มุมหันเป้าหมาย
            autoFollowPitch = pitchDegrees; // มุมก้มเป้าหมาย
            autoFollowSharpness = Mathf.Max(0.01f, sharpness); // ความไว (กันศูนย์)
            targetDistance = Mathf.Max(0f, distance); // ระยะเป้าหมาย
        }

        /// <summary>จบการตามอัตโนมัติและคืนระยะซูมเดิม ถ้าไม่ได้ทำงานก็ไม่ทำอะไร</summary>
        public void EndAutoFollow() // จบการตามอัตโนมัติ
        {
            if (!autoFollow) return; // ไม่ได้ตามอยู่ก็ข้าม
            autoFollow = false; // ปิดโหมด
            targetDistance = savedTargetDistance; // คืนระยะเดิม
        }

        /// <summary>เพิ่มการลากนิ้ว (พิกเซล) เข้าไปในมุมกล้อง</summary>
        public void AddTouchLook(Vector2 deltaPixels) // หมุนกล้องด้วยนิ้ว
        {
            if (config == null) return; // ไม่มีค่าตั้งก็ข้าม
            ApplyLook(deltaPixels * config.touchLookSensitivity); // แปลงพิกเซลเป็นองศา
        }

        /// <summary>ซูมตามเมตรที่กำหนด: บวก = ถอยออก, ลบ = เข้าใกล้</summary>
        public void AddZoom(float metres) // ซูมกล้อง
        {
            if (config == null) return; // ไม่มีค่าตั้งก็ข้าม
            EnsureDistance(); // ตั้งระยะเริ่มถ้ายังไม่ตั้ง
            float min = Mathf.Max(0f, Mathf.Min(config.cameraMinDistance, config.cameraMaxDistance)); // ระยะต่ำสุด
            float max = Mathf.Max(config.cameraMinDistance, config.cameraMaxDistance); // ระยะสูงสุด
            float next = Mathf.Clamp(targetDistance + metres, min, max); // ระยะใหม่ในขอบเขต
            if (next < config.firstPersonEnterDistance) next = metres < 0f ? 0f : Mathf.Min(config.firstPersonEnterDistance, max); // ต่ำกว่าเกณฑ์ให้ดีดเข้าบุคคลที่หนึ่งหรือออก
            targetDistance = next; // ตั้งระยะเป้าหมาย
        }

        private void EnsureDistance() // ตั้งระยะเริ่มต้นครั้งเดียว
        {
            if (distanceSet) return; // ตั้งแล้วก็ข้าม
            distanceSet = true; // บันทึกว่าตั้งแล้ว
            targetDistance = config.cameraDistance; // ใช้ระยะเริ่มจากค่าตั้ง
        }

        /// <summary>
        /// เพิ่มการบีบสองนิ้ว: <paramref name="spreadPixels"/> คือระยะห่างนิ้วที่เพิ่มในเฟรมนี้ (ลบเมื่อหุบ).
        /// กางนิ้ว = ซูมเข้า, หุบนิ้ว = ซูมออก.
        /// </summary>
        public void AddPinchZoom(float spreadPixels) // ซูมด้วยสองนิ้ว
        {
            if (config == null || Screen.height <= 0) return; // ไม่มีค่าตั้งหรือจอผิดปกติก็ข้าม
            AddZoom(-spreadPixels / Screen.height * config.pinchZoomPerScreen); // แปลงพิกเซลเป็นเมตร
        }

        private void ApplyLook(Vector2 deltaDegrees) // หมุนกล้องตามองศา
        {
            yaw += deltaDegrees.x; // หันซ้ายขวา
            float minPitch = IsFirstPerson ? config.firstPersonMinPitch : config.cameraMinPitch; // มุมเงยต่ำสุดตามโหมด
            pitch = Mathf.Clamp(pitch - deltaDegrees.y, minPitch, config.cameraMaxPitch); // ก้มเงยในขอบเขต
        }

        private void LateUpdate() // หลัง Update ทุกเฟรม
        {
            if (config == null || target == null) return; // ขาดของก็ข้าม

            if (!initialised) // ตั้งค่าครั้งแรก
            {
                initialised = true; // บันทึกว่าตั้งแล้ว
                yaw = target.eulerAngles.y; // หันตามผู้เล่น
                pitch = config.cameraStartPitch; // มุมก้มเริ่มต้น
                smoothedPivot = target.position + Vector3.up * config.cameraPivotHeight; // จุดหมุนเริ่มต้น
                EnsureDistance(); // ตั้งระยะเริ่ม
                currentDistance = targetDistance; // เริ่มที่ระยะเป้าหมายเลย
                playerRenderers = target.GetComponentsInChildren<Renderer>(true); // เก็บ Renderer ของผู้เล่น
            }

            float dt = Time.deltaTime; // เวลาของเฟรมนี้

            Mouse mouse = Mouse.current; // เมาส์ปัจจุบัน
            if (mouse != null && mouse.rightButton.isPressed) ApplyLook(mouse.delta.ReadValue() * config.mouseLookSensitivity); // กดขวาค้างแล้วหมุนกล้อง

            if (mouse != null) // ล้อเมาส์ (นับตามเครื่องหมายเพราะแต่ละเบราว์เซอร์ให้ค่าต่างกัน)
            {
                float scroll = mouse.scroll.ReadValue().y; // ค่าล้อเมาส์
                if (scroll != 0f) AddZoom(-Mathf.Sign(scroll) * config.scrollZoomStep); // ซูมทีละขั้น
            }

            Gamepad pad = Gamepad.current; // จอยปัจจุบัน
            if (pad != null) ApplyLook(pad.rightStick.ReadValue() * (config.gamepadLookSpeed * dt)); // หมุนกล้องด้วยจอยขวา

            if (autoFollow) // ตามอัตโนมัติตอนร่อน
            {
                float ease = 1f - Mathf.Exp(-autoFollowSharpness * dt); // สัดส่วนการเข้าหา
                yaw = Mathf.LerpAngle(yaw, autoFollowYaw, ease); // หันเข้าหาเป้า
                pitch = Mathf.Lerp(pitch, autoFollowPitch, ease); // ก้มเข้าหาเป้า
            }

            currentDistance = Mathf.Lerp(currentDistance, targetDistance, 1f - Mathf.Exp(-config.zoomSharpness * dt)); // ค่อย ๆ ซูมเข้าหาเป้า
            if (Mathf.Abs(currentDistance - targetDistance) < 0.001f) currentDistance = targetDistance; // ใกล้มากแล้วก็ให้เท่ากันเลย

            float eyeBlend = config.firstPersonEnterDistance > 0f // จุดหมุนขยับจากไหล่ไประดับตาช่วงท้ายของการซูม
                ? 1f - Mathf.Clamp01(currentDistance / config.firstPersonEnterDistance) // ยิ่งใกล้ยิ่งเข้าระดับตา
                : (currentDistance <= 0f ? 1f : 0f); // ไม่มีเกณฑ์ก็ใช้ระดับตาเมื่อระยะศูนย์
            float pivotHeight = Mathf.Lerp(config.cameraPivotHeight, config.firstPersonEyeHeight, eyeBlend); // ความสูงจุดหมุน
            SetModelHidden(currentDistance < config.firstPersonHideDistance); // ซ่อนโมเดลเมื่อใกล้มาก
            if (!IsFirstPerson && pitch < config.cameraMinPitch) pitch = config.cameraMinPitch; // ออกจากบุคคลที่หนึ่งให้มุมเงยกลับในขอบเขต

            Vector3 desiredPivot = target.position + Vector3.up * pivotHeight; // จุดหมุนที่ต้องการ
            float t = 1f - Mathf.Exp(-config.cameraFollowSharpness * dt); // สัดส่วนการตาม
            smoothedPivot = new Vector3(desiredPivot.x, Mathf.Lerp(smoothedPivot.y, desiredPivot.y, t), desiredPivot.z); // ตามแนวราบทันที ทำให้นุ่มแค่ความสูง

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f); // มุมกล้อง
            transform.SetPositionAndRotation(smoothedPivot - rotation * Vector3.forward * currentDistance, rotation); // วางกล้องหลังจุดหมุน
        }

        private void OnDisable() => SetModelHidden(false); // ปิดกล้องแล้วแสดงโมเดลคืน

        private void SetModelHidden(bool hide) // ซ่อน/แสดงโมเดลผู้เล่น (เก็บเงาไว้)
        {
            if (hide == modelHidden) return; // ค่าเดิมก็ข้าม
            modelHidden = hide; // จำค่าใหม่
            foreach (Renderer r in playerRenderers) // วนทุก Renderer
            {
                if (r != null) r.shadowCastingMode = hide ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On; // เหลือแค่เงาหรือแสดงปกติ
            }
        }
    }
}
```

</details>


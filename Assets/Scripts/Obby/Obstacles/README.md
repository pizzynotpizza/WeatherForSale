# สิ่งกีดขวางในด่าน (`Assets/Scripts/Obby/Obstacles`)

> แท่นเคลื่อนที่ แท่นถล่ม ลูกตุ้ม ใบพัด ซุงกลิ้ง เหยี่ยว ลม น้ำแข็ง Shard และอื่นๆ ที่วางในด่าน

**ไฟล์ในโฟลเดอร์นี้:** 18 script · 1,512 บรรทัด

## สารบัญ

1. [ตารางสรุป script](#ตารางสรุป-script)
2. [รายละเอียดแต่ละ script](#รายละเอียดแต่ละ-script)
3. [โค้ดทั้งหมด](#โค้ดทั้งหมด)

## ตารางสรุป script

| Script | ใช้ทำอะไรในเกม | ทำงานยังไง (ฟังก์ชันหลัก) | ค่าที่ตั้งได้ใน Inspector | บรรทัด |
|---|---|---|---|---|
| [BouncePad.cs](#bouncepadcs) | ดีดผู้เล่นขึ้นเมื่อลงมาเหยียบ (เห็ดเด้ง, สปริง). ต้องมี `RideableSurface` บน GameObject เดียวกัน. Implements: story-004, Rainforest 1 "bounce mushrooms" (เห็ดเด้งส่งตัวสูง). | `Awake`, `OnEnable`, `OnDisable`, `OnRiderLanded`, `Update` | `launchVelocity`, `cooldownSeconds`, `squashTarget`, `squashScaleY`, `squashSeconds` | 63 |
| [CollapsingPlatform.cs](#collapsingplatformcs) | แท่นที่พังหลังผู้เล่นยืน: สั่นเตือน แล้วร่วงลง (ปิด collider เมื่อตกไปนิดหนึ่ง) หายไปสักพักแล้วลอยกลับ. สองแบบ: เหยียบแล้วนับถอยหลังคงที่ (เห็ด) หรือนับเฉพาะตอนยืนค้าง (กิ่งผุ, ดู requireContinuousStand). ต้องมี `RideableSurface`; ใส่โมเดลไว้ใต้ visual เพื่อให | `Awake`, `Update`, `ApplyShake`, `ResetVisual`, `SetColliders`, `SetRenderers` | `standSeconds`, `requireContinuousStand`, `drainRate`, `visual`, `shakeAmplitude`, `shakeFrequency`, `fallSeconds`, `fallDistance` … | 188 |
| [DesertSandGeyser.cs](#desertsandgeysercs) | น้ำพุทราย: แท่นเหนือทรายดูดที่พ่นเป็นจังหวะตายตัว (ใช้เวลาจริง). แต่ละรอบ: สงบ → เตือน (สั่นและมีฝุ่นทรายพอง) → พ่น (เสาทรายพุ่งขึ้น ใครยืนอยู่จะถูกดีดด้วย launchVelocity). เป็นทางเดียวขึ้นขอบที่สูงเกินกระโดด. ต้องมี `RideableSurface`. Implements: story-004 De | `PhaseAt` | `periodSeconds`, `warningSeconds`, `eruptSeconds`, `phaseSeconds`, `launchVelocity`, `launchCooldownSeconds`, `column`, `columnRiseSeconds` … | 153 |
| [Hawk.cs](#hawkcs) | เส้นทางบินที่ `Hawk` บินซ้ำ | `OffsetAt` | `pattern`, `radii`, `periodSeconds`, `phaseSeconds`, `diveFraction`, `returnLift`, `leftWing`, `rightWing` … | 129 |
| [IceSurface.cs](#icesurfacecs) | พื้นลื่น: ขณะยืนอยู่ ความเร่งบนพื้นของผู้เล่นคูณด้วย traction ทำให้ไถลไปตามโมเมนตัม. เป็น `RideableSurface` จึงวางคู่กับ `CollapsingPlatform` ได้. บนพื้นเอียง `PlayerController` จะดึงผู้เล่นลงเนินตามแรงโน้มถ่วง x (1 - traction). Implements: story-004 Glacier 1 |  | `traction` | 18 |
| [IrregularSwing.cs](#irregularswingcs) | ลูกตุ้มจังหวะไม่สม่ำเสมอสำหรับสะพานแขวนที่ต้องอ่านจังหวะ: มุม = A(t) * sin(phase(t)), A(t) = base + variation * sin(2 pi t / amplitudePeriod), phase(t) = 2 pi t / period + wobble * sin(2 pi t / wobblePeriod). phase เดินหน้าเสมอ (จำกัด wobble) จึงแกว่งถึงสุดทั้ | `AngleAt` | `swingAxis`, `baseAmplitudeDegrees`, `amplitudeVariationDegrees`, `amplitudePeriodSeconds`, `periodSeconds`, `wobbleRadians`, `wobblePeriodSeconds`, `phaseSeconds` … | 76 |
| [ObstacleUtility.cs](#obstacleutilitycs) | ตัวช่วยเล็ก ๆ ที่สคริปต์สิ่งกีดขวางใช้ร่วมกัน | `EnsureKinematicBody` | - | 19 |
| [PendulumSwing.cs](#pendulumswingcs) | แกว่ง transform นี้ไปมารอบแกน local แบบลูกตุ้ม (มุม = amplitude * sin(เวลา)). ลูกที่ห้อยอยู่ เป็นอันตราย (`KillVolume`) หรือที่เหยียบ (`RideableSurface`) ก็ได้. keepUpright กันที่เหยียบเอียงตามเชือก. ใช้เวลาจริงจึงไม่ขึ้นกับ frame rate. Implements: story-004. | `Awake`, `Update` | `swingAxis`, `amplitudeDegrees`, `periodSeconds`, `phaseSeconds`, `keepUpright` | 45 |
| [PlatformMover.cs](#platformmovercs) | ขยับ transform ไปมา (คลื่น sine) รอบตำแหน่งเริ่ม: ท่อนไม้ลอย, ลิฟต์, หินลอย. ใส่ `RideableSurface` ด้วยเพื่อพาผู้เล่นไป. ใช้เวลาจริงจึงเหมือนกันทุกรอบ. Implements: story-004. | `Awake`, `Update` | `travel`, `periodSeconds`, `phaseSeconds` | 35 |
| [RideableSurface.cs](#rideablesurfacecs) | ทำเครื่องหมายว่า collider นี้เป็นพื้นที่ขี่ได้. ขณะยืนอยู่ `PlayerController` จะพาผู้เล่นไปตาม การเคลื่อนที่/หมุนของ transform บวก `SurfaceVelocity`. สิ่งกีดขวางที่ตอบสนองต่อคนขี่ ฟัง `RiderLanded` / `RiderLeft` หรือเช็ค `HasRider`. พื้นนิ่งธรรมดาไม่ต้องใช้. I | `SetRider` | `HasRider` | 42 |
| [RollingHazard.cs](#rollinghazardcs) | อันตรายที่กลิ้งตามเส้นทางซ้ำ ๆ (ทัมเบิลวีด, ก้อนหิมะ): เริ่มที่ตำแหน่งบ้าน กลิ้งไป travel ด้วย speed หายไป รอ แล้วเริ่มใหม่. ใส่ trigger collider และ `KillVolume` บนวัตถุเดียวกัน. collider/renderer ปิดตอนรอ. ใช้เวลาจริงจึงจังหวะเหมือนเดิม. ตัวเลือก: stopAtBloc | `Awake`, `Start`, `SetPath`, `BuildDeflectedPath`, `ToWorldVector`, `IsIgnored` | `travel`, `speed`, `restartDelaySeconds`, `phaseSeconds`, `waypoints`, `spinVisual`, `spinAxis`, `rollRadius` … | 395 |
| [RollingSurface.cs](#rollingsurfacecs) | ท่อนไม้กลิ้ง: แท่นอยู่กับที่แต่ผิวไหล ผลักคนขี่ไปมาตาม driveDirection (ความเร็วเป็นคลื่น sine). โมเดลทรงกระบอกหมุนตาม; ผู้เล่นต้องเดินสวนเพื่ออยู่ด้านบน. collider เป็นกล่องแบนด้านบน มีแค่ rollVisual ที่หมุน. Implements: story-004 Rainforest 2. | `Awake`, `Update` | `driveDirection`, `peakSurfaceSpeed`, `periodSeconds`, `phaseSeconds`, `rollVisual`, `rollAxis`, `rollRadius` | 54 |
| [ShardPickup.cs](#shardpickupcs) | Shard สีม่วงที่ซ่อนอยู่ในทางลับของด่าน. แตะแล้วนับว่าเก็บ ซ่อนตัว และเรียก `Collected`. GameLoopController บันทึกลง ShopSession ของรอบนั้น. Implements: story-004 (หนึ่ง Shard ต่อแผนที่). | `Awake`, `Update`, `OnTriggerEnter` | `mapId`, `visual`, `spinDegreesPerSecond`, `bobHeight`, `bobPeriodSeconds`, `MapId` | 61 |
| [SinkingPlatform.cs](#sinkingplatformcs) | แท่นที่ค่อย ๆ จมขณะผู้เล่นยืน และลอยกลับเมื่อออก. ยืนนานไปจะจมลงทรายดูด (kill slab) แล้วเกิดใหม่. ต้องมี `RideableSurface` บนวัตถุเดียวกัน. Implements: story-004 Desert 2. | `Awake`, `Update` | `sinkSpeed`, `riseSpeed`, `maxDepth`, `Depth` | 44 |
| [Spinner.cs](#spinnercs) | หมุน transform ด้วยความเร็วคงที่รอบแกน local: หินลอยหมุนช้า (มี `RideableSurface`) หรือใบพัดที่มี `KillVolume`. ใช้เวลาจริงจึงไม่ขึ้นกับ frame rate. Implements: story-004 Valley 1, 2. | `Awake`, `Update` | `axis`, `degreesPerSecond`, `phaseDegrees` | 31 |
| [StreakDrift.cs](#streakdriftcs) | เลื่อนลูก ๆ (เส้นขาวบาง) ไปตามทิศ local แล้ววนกลับ ให้ดูเหมือนมีลมผ่าน. ซ่อน/แสดงได้ด้วย `SetVisible`; `WindGust` แสดงเฉพาะตอนลมพัด. Implements: story-004 Valley. | `SetVisible` | `localDirection`, `speed`, `loopLength` | 65 |
| [UpdraftVent.cs](#updraftventcs) | ช่องลม: ขณะผู้เล่นอยู่ใน trigger จะถูกยกขึ้น (`PlayerController.AddLift`) จนถึงความเร็วสูงสุด จึงลอยขึ้นและบังคับออกไปยังขอบที่สูงกว่าได้. Implements: story-004 Valley 2. | `OnTriggerEnter`, `OnTriggerExit`, `Update` | `liftAcceleration`, `maxUpSpeed` | 36 |
| [WindGust.cs](#windgustcs) | โซน (trigger) ที่ลมพัดด้านข้างเป็นจังหวะ: พัด onSeconds, หยุด offSeconds วนไป. ขณะพัดและผู้เล่นอยู่ข้างใน จะถูกผลักด้วย `PlayerController.AddExternalVelocity`. `StreakDrift` แสดงเส้นลมเฉพาะตอนพัด. ใช้เวลาจริงจึงจังหวะเหมือนกันทุกรอบ. Implements: story-004 Vall | `Awake`, `OnTriggerEnter`, `OnTriggerExit`, `Update` | `windVelocity`, `onSeconds`, `offSeconds`, `phaseSeconds`, `streaks`, `IsBlowing` | 58 |

## รายละเอียดแต่ละ script

### BouncePad.cs

- **class `BouncePad`** — ดีดผู้เล่นขึ้นเมื่อลงมาเหยียบ (เห็ดเด้ง, สปริง). ต้องมี `RideableSurface` บน GameObject เดียวกัน. Implements: story-004, Rainforest 1 "bounce mushrooms" (เห็ดเด้งส่งตัวสูง).

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `launchVelocity` | `Vector3` | `new Vector3(0f, 15f, 0f)` | ความเร็วดีดผู้เล่น |
| `cooldownSeconds` | `float` | `0.3f` | เวลาก่อนดีดได้อีก |
| `squashTarget` | `Transform` | - | โมเดลที่ยุบตอนดีด |
| `squashScaleY` | `float` | `0.65f` | สเกลแนวตั้งตอนยุบสุด |
| `squashSeconds` | `float` | `0.3f` | เวลายุบและคืนรูป |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `OnEnable` | private | ฟังตอนผู้เล่นลงมา |
| `OnDisable` | private | เลิกฟัง |
| `OnRiderLanded` | private | ผู้เล่นลงมาเหยียบ |
| `Update` | private | ทุกเฟรม |

**เงื่อนไขที่ใช้ในการทำงาน**

- จำสเกลเดิม
- ยังติดเวลาพัก
- ไม่มีอะไรต้องยุบ
- จบแล้วคืนสเกลเดิม

### CollapsingPlatform.cs

- **class `CollapsingPlatform`** — แท่นที่พังหลังผู้เล่นยืน: สั่นเตือน แล้วร่วงลง (ปิด collider เมื่อตกไปนิดหนึ่ง) หายไปสักพักแล้วลอยกลับ. สองแบบ: เหยียบแล้วนับถอยหลังคงที่ (เห็ด) หรือนับเฉพาะตอนยืนค้าง (กิ่งผุ, ดู requireContinuousStand). ต้องมี `RideableSurface`; ใส่โมเดลไว้ใต้ visual เพื่อให้สั่นเฉพาะภาพ. Implements: story-004 Rainforest 1, 2. ลำดับ: Solid -> Warning -> Falling -> Gone -> Returning -> Solid.
- **enum `Phase`** — สถานะของแท่น

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `standSeconds` | `float` | `1f` | วินาทีก่อนพัง |
| `requireContinuousStand` | `bool` | - | ต้องยืนค้างถึงจะนับ |
| `drainRate` | `float` | `2f` | ลดเวลาเร็วกว่าปกติกี่เท่า |
| `visual` | `Transform` | - | โมเดลของแท่น |
| `shakeAmplitude` | `float` | `0.06f` | สั่นกว้างสุด |
| `shakeFrequency` | `float` | `45f` | ความถี่การสั่น |
| `fallSeconds` | `float` | `0.6f` | วินาทีที่ร่วง |
| `fallDistance` | `float` | `6f` | ร่วงลงกี่เมตร |
| `colliderOffDepth` | `float` | `0.4f` | ร่วงเท่านี้แล้วปิด collider |
| `tiltDegrees` | `float` | - | เอียงกี่องศา |
| `goneSeconds` | `float` | `3f` | หายไปกี่วินาที |
| `returnSeconds` | `float` | `0.8f` | ลอยกลับกี่วินาที |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `Update` | private | ทุกเฟรม |
| `ApplyShake` | private | สั่นโมเดล |
| `ResetVisual` | private | คืนโมเดลที่เดิม |
| `SetColliders` | private | เปิด/ปิด collider ทึบ |
| `SetRenderers` | private | แสดง/ซ่อนแท่น |

**เงื่อนไขที่ใช้ในการทำงาน**

- มีโมเดล
- เก็บเฉพาะที่ไม่ใช่ trigger
- ทำตามสถานะ
- มีคนเหยียบ
- นับเวลาเดินหน้า
- ครบเวลา
- เวลาหมดลงและไม่มีคน
- เอียงโมเดล
- ลึกพอแล้วปิด collider
- ร่วงจบ
- ปิด collider ให้แน่ใจ
- ถึงที่แล้ว
- ไม่มีโมเดลก็ข้าม
- เปิด/ปิด
- เปิด/ปิดการแสดงผล

### DesertSandGeyser.cs

- **class `DesertSandGeyser`** — น้ำพุทราย: แท่นเหนือทรายดูดที่พ่นเป็นจังหวะตายตัว (ใช้เวลาจริง). แต่ละรอบ: สงบ → เตือน (สั่นและมีฝุ่นทรายพอง) → พ่น (เสาทรายพุ่งขึ้น ใครยืนอยู่จะถูกดีดด้วย launchVelocity). เป็นทางเดียวขึ้นขอบที่สูงเกินกระโดด. ต้องมี `RideableSurface`. Implements: story-004 Desert 1. ลำดับ: Dormant -> Warning -> Erupting -> Dormant.
- **enum `GeyserPhase`** — ช่วงในรอบของน้ำพุ

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `periodSeconds` | `float` | `3f` | วินาทีต่อรอบ |
| `warningSeconds` | `float` | `0.9f` | สั่นเตือนกี่วินาที |
| `eruptSeconds` | `float` | `0.6f` | พ่นกี่วินาที |
| `phaseSeconds` | `float` | - | เลื่อนเวลาไม่ให้พร้อมกัน |
| `launchVelocity` | `Vector3` | `new Vector3(0f, 14f, 0f)` | ดีดผู้เล่นขึ้น |
| `launchCooldownSeconds` | `float` | `0.3f` | พักก่อนดีดซ้ำ |
| `column` | `Transform` | - | โมเดลเสาทราย |
| `columnRiseSeconds` | `float` | `0.12f` | เวลาเสาพุ่งขึ้น/ยุบลง |
| `warningPuff` | `Transform` | - | ฝุ่นทรายเหนือช่อง |
| `rumbleVisual` | `Transform` | - | ตัวแท่นที่สั่น |
| `rumbleAmplitude` | `float` | `0.05f` | สั่นกว้างสุด |
| `rumbleFrequency` | `float` | `40f` | ความถี่การสั่น |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `PhaseAt` | public | ช่วงของรอบน้ำพุ ณ เวลาที่กำหนด และความคืบหน้าในช่วงนั้น (0 - 1). ลำดับ: สงบ, เตือน, พ่น. เป็นฟังก์ชันบริสุทธิ์ ทดสอบได้โดยไม่ต้องมีฉาก. |
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `Update` | private | ทุกเฟรม |
| `SetShown` | private | แสดง/ซ่อนกลุ่ม Renderer |

**เงื่อนไขที่ใช้ในการทำงาน**

- อยู่ในช่วงสงบ
- อยู่ในช่วงเตือน
- มีเสาทราย
- มีฝุ่น
- จำตำแหน่งตัวที่สั่น
- สั่นตัวแท่น
- ฝุ่นเตือน
- ฝุ่นพองขึ้นตอนเตือน
- เสาทราย
- กำลังพ่น
- พ่นอยู่และมีคนยืน
- ค่าเดิมก็ข้าม
- ไม่มี Renderer ก็จบ
- เปิด/ปิดการแสดงผล

### Hawk.cs

- **enum `HawkPattern`** — เส้นทางบินที่ `Hawk` บินซ้ำ
- **class `Hawk`** — เหยี่ยวอันตรายตอนร่อน: บินเส้นทางซ้ำรอบตำแหน่งเริ่ม (พิกัดของ parent) หันตามทิศบินและกระพือปีก (ปีกนิ่งตอนโฉบ). ใส่ trigger collider และ `KillVolume` บนวัตถุเดียวกัน. ใช้เวลาจริงจึง จังหวะเหมือนเดิมทุกรอบ. Implements: story-004 Valley 1 "Canyon glide".

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `pattern` | `HawkPattern` | `HawkPattern.Loop` | รูปแบบการบิน |
| `radii` | `Vector3` | `new Vector3(4f, 1f, 2.5f)` | รัศมีแต่ละแกน |
| `periodSeconds` | `float` | `4f` | วินาทีต่อรอบ |
| `phaseSeconds` | `float` | - | เลื่อนเวลา |
| `diveFraction` | `float` | `0.45f` | ช่วงเวลาที่โฉบ |
| `returnLift` | `float` | `6f` | บินกลับสูงกว่าเดิมกี่เมตร |
| `leftWing` | `Transform` | - | จุดหมุนปีกซ้าย |
| `rightWing` | `Transform` | - | จุดหมุนปีกขวา |
| `modelYawOffset` | `float` | `180f` | Yaw correction when the imported bird mesh faces backward. |
| `flapDegrees` | `float` | `28f` | กระพือกี่องศา |
| `flapPeriodSeconds` | `float` | `0.5f` | วินาทีต่อการกระพือ |
| `IsDiving` | `bool` | `> pattern == HawkPattern.Dive && Mathf.R` | อยู่ในช่วงโฉบไหม |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `OffsetAt` | public | ระยะจากตำแหน่งเริ่ม (พิกัด parent) ณ เวลา `time` (รวมเฟสแล้ว). ฟังก์ชันบริสุทธิ์ |
| `DiveOffset` | private | ตำแหน่งบนเส้นทางโฉบ |
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `Update` | private | ทุกเฟรม |

**เงื่อนไขที่ใช้ในการทำงาน**

- ตามรูปแบบ
- ช่วงโฉบ: จาก -x สูง ลงกลาง ขึ้นไป +x สูง
- จำมุมปีกซ้าย
- จำมุมปีกขวา
- มีทิศให้หัน
- หมุนปีกซ้าย
- หมุนปีกขวา

### IceSurface.cs

- **class `IceSurface`** — พื้นลื่น: ขณะยืนอยู่ ความเร่งบนพื้นของผู้เล่นคูณด้วย traction ทำให้ไถลไปตามโมเมนตัม. เป็น `RideableSurface` จึงวางคู่กับ `CollapsingPlatform` ได้. บนพื้นเอียง `PlayerController` จะดึงผู้เล่นลงเนินตามแรงโน้มถ่วง x (1 - traction). Implements: story-004 Glacier 1, 2.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `traction` | `float` | `0.12f` | น้อย = ลื่นมาก |

### IrregularSwing.cs

- **class `IrregularSwing`** — ลูกตุ้มจังหวะไม่สม่ำเสมอสำหรับสะพานแขวนที่ต้องอ่านจังหวะ: มุม = A(t) * sin(phase(t)), A(t) = base + variation * sin(2 pi t / amplitudePeriod), phase(t) = 2 pi t / period + wobble * sin(2 pi t / wobblePeriod). phase เดินหน้าเสมอ (จำกัด wobble) จึงแกว่งถึงสุดทั้งสองข้างทุกครั้ง. ใช้แบบเดียวกับ `PendulumSwing`. ใช้เวลาจริงจึงไม่ขึ้นกับ frame rate. Implements: story-004 Valley 2.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `swingAxis` | `Vector3` | `Vector3.right` | แกนหมุน |
| `baseAmplitudeDegrees` | `float` | `14f` | มุมแกว่งเฉลี่ย |
| `amplitudeVariationDegrees` | `float` | `4f` | มุมที่เพิ่ม/ลดจากค่ากลาง |
| `amplitudePeriodSeconds` | `float` | `9.7f` | เวลาที่มุมขึ้นลงครบรอบ |
| `periodSeconds` | `float` | `4f` | วินาทีต่อการแกว่งไป-กลับ |
| `wobbleRadians` | `float` | `0.5f` | เร่ง/ชะลอการแกว่ง |
| `wobblePeriodSeconds` | `float` | `6.1f` | เวลารอบเร่ง/ชะลอ |
| `phaseSeconds` | `float` | - | เลื่อนเฟส |
| `keepUpright` | `Transform` | - | พื้นสะพานที่ตั้งตรงเสมอ |
| `MaxAmplitudeDegrees` | `float` | `> baseAmplitudeDegrees + Mathf.Abs(ampli` | มุมกว้างสุด |
| `MinAmplitudeDegrees` | `float` | `> Mathf.Max(0f, baseAmplitudeDegrees - M` | มุมแคบสุด |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `AngleAt` | public | มุมแกว่ง (องศา) ณ เวลา `time` (บวกเฟสให้แล้ว) |
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `Update` | private | ทุกเฟรม |

**เงื่อนไขที่ใช้ในการทำงาน**

- จำมุมพื้น
- คืนพื้นให้ตั้งตรง

### ObstacleUtility.cs

- **class `ObstacleUtility`** — ตัวช่วยเล็ก ๆ ที่สคริปต์สิ่งกีดขวางใช้ร่วมกัน

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `EnsureKinematicBody` | internal | ใส่ Rigidbody แบบ kinematic ให้สิ่งกีดขวางที่ขยับ เพื่อให้ Unity ขยับ collider ได้ถูก แทนการสร้างโครงชนแบบ static ใหม่ทุกเฟรม |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่มีก็เพิ่มใหม่

### PendulumSwing.cs

- **class `PendulumSwing`** — แกว่ง transform นี้ไปมารอบแกน local แบบลูกตุ้ม (มุม = amplitude * sin(เวลา)). ลูกที่ห้อยอยู่ เป็นอันตราย (`KillVolume`) หรือที่เหยียบ (`RideableSurface`) ก็ได้. keepUpright กันที่เหยียบเอียงตามเชือก. ใช้เวลาจริงจึงไม่ขึ้นกับ frame rate. Implements: story-004.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `swingAxis` | `Vector3` | `Vector3.right` | แกนหมุนของลูกตุ้ม |
| `amplitudeDegrees` | `float` | `35f` | มุมแกว่งสูงสุด (องศา) |
| `periodSeconds` | `float` | `3f` | วินาทีต่อรอบไป-กลับ |
| `phaseSeconds` | `float` | - | เลื่อนเวลาเริ่มแกว่ง |
| `keepUpright` | `Transform` | - | ที่เหยียบที่ต้องตั้งตรงเสมอ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `Update` | private | ทุกเฟรม |

**เงื่อนไขที่ใช้ในการทำงาน**

- จำมุมที่เหยียบ
- คืนที่เหยียบให้ตั้งตรง

### PlatformMover.cs

- **class `PlatformMover`** — ขยับ transform ไปมา (คลื่น sine) รอบตำแหน่งเริ่ม: ท่อนไม้ลอย, ลิฟต์, หินลอย. ใส่ `RideableSurface` ด้วยเพื่อพาผู้เล่นไป. ใช้เวลาจริงจึงเหมือนกันทุกรอบ. Implements: story-004.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `travel` | `Vector3` | `new Vector3(0f, 0.1f, 0f)` | ระยะเคลื่อนที่สูงสุด |
| `periodSeconds` | `float` | `2.5f` | วินาทีต่อรอบไป-กลับ |
| `phaseSeconds` | `float` | - | เลื่อนเวลาไม่ให้พร้อมกับตัวข้าง ๆ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `Update` | private | ทุกเฟรม |

### RideableSurface.cs

- **class `RideableSurface`** — ทำเครื่องหมายว่า collider นี้เป็นพื้นที่ขี่ได้. ขณะยืนอยู่ `PlayerController` จะพาผู้เล่นไปตาม การเคลื่อนที่/หมุนของ transform บวก `SurfaceVelocity`. สิ่งกีดขวางที่ตอบสนองต่อคนขี่ ฟัง `RiderLanded` / `RiderLeft` หรือเช็ค `HasRider`. พื้นนิ่งธรรมดาไม่ต้องใช้. Implements: story-004 shared obstacle toolkit.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `HasRider` | `bool` | `> Rider != null` | มีคนยืนอยู่ไหม |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `RiderLanded` — เกิดในเฟรมที่ผู้เล่นเริ่มยืนบนพื้นนี้
- `RiderLeft` — เกิดในเฟรมที่ผู้เล่นออกจากพื้นนี้ (กระโดด, ตก, เกิดใหม่)

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `SetRider` | internal | เรียกโดย `PlayerController` เท่านั้น. ส่ง null เมื่อผู้เล่นออก |

**เงื่อนไขที่ใช้ในการทำงาน**

- คนเดิมก็ไม่ต้องทำอะไร
- มีคนลงมา

### RollingHazard.cs

- **class `RollingHazard`** — อันตรายที่กลิ้งตามเส้นทางซ้ำ ๆ (ทัมเบิลวีด, ก้อนหิมะ): เริ่มที่ตำแหน่งบ้าน กลิ้งไป travel ด้วย speed หายไป รอ แล้วเริ่มใหม่. ใส่ trigger collider และ `KillVolume` บนวัตถุเดียวกัน. collider/renderer ปิดตอนรอ. ใช้เวลาจริงจึงจังหวะเหมือนเดิม. ตัวเลือก: stopAtBlockers หยุดก่อนชนฉาก (หินกำบัง), burstVisual พ่นฝุ่นตอนจบ (และตอนเริ่ม), deflectAtBlockers กลิ้งหลบด้านข้างแล้วไปต่อ (เส้นทางซิกแซก ไม่เกิน deflectLimit). Implements: story-004 Desert 1, 2 (ทัมเบิลวีด) และ Glacier 1, 2 (ก้อนหิมะ).

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `travel` | `Vector3` | `new Vector3(0f, 0f, -15f)` | ระยะทางที่กลิ้ง |
| `speed` | `float` | `5f` | ความเร็วกลิ้ง |
| `restartDelaySeconds` | `float` | `2f` | รอก่อนเริ่มใหม่ |
| `phaseSeconds` | `float` | - | เลื่อนเวลา |
| `waypoints` | `Vector3[]` | - | จุดผ่านแทน travel |
| `spinVisual` | `Transform` | - | โมเดลที่กลิ้ง |
| `spinAxis` | `Vector3` | `new Vector3(-1f, 0f, 0f)` | แกนหมุนของโมเดล |
| `rollRadius` | `float` | `0.6f` | รัศมีโมเดล |
| `stopAtBlockers` | `bool` | - | หยุดก่อนชนไหม |
| `blockerProbeRadius` | `float` | `0.5f` | รัศมีที่ใช้ตรวจชน |
| `blockerGap` | `float` | `0.15f` | หยุดก่อนจุดชน |
| `deflectAtBlockers` | `bool` | - | หลบแล้วไปต่อไหม |
| `deflectAxis` | `Vector3` | `Vector3.right` | ทิศด้านข้างที่หลบ |
| `deflectPreferSign` | `float` | `1f` | หลบข้างไหนก่อน |
| `deflectLimit` | `float` | `5f` | หลบได้ไกลสุด |
| `deflectBendRatio` | `float` | `1.8f` | เริ่มเลี้ยวก่อนถึงเท่าไร |
| `deflectCornerRadius` | `float` | `1.2f` | ปัดมุมกี่เมตร |
| `maxDeflections` | `int` | `6` | หลบได้กี่ครั้งต่อรอบ |
| `groundNormal` | `Vector3` | `Vector3.up` | ทิศตั้งฉากพื้น |
| `burstVisual` | `Transform` | - | โมเดลฝุ่น |
| `burstSeconds` | `float` | `0.35f` | ฝุ่นอยู่กี่วินาที |
| `burstAtStart` | `bool` | - | แสดงฝุ่นตอนเริ่มด้วยไหม |
| `RunLength` | `float` | `> runLength` | ความยาวรอบ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `Start` | private | สร้างเส้นทางครั้งเดียว |
| `SetPath` | private | ตั้งเส้นทางและระยะสะสม |
| `BuildDeflectedPath` | private | สร้างเส้นทางซิกแซก: ลงตาม travel จนเจอสิ่งกีดขวาง หลบด้านข้างจนพ้น แล้วลงต่อ; ทำซ้ำทุกสิ่งกีดขวาง. ถ้าหลบไม่ได้ทั้งสองข้างจะจบที่สิ่งกีดขวางนั้น. |
| `ToWorldVector` | private | แปลงเวกเตอร์จาก parent เป็นโลก |
| `IsIgnored` | private | ไม่นับตัวเองและผู้เล่น |
| `SweepBlocked` | private | true เมื่อทรงกลมรัศมี `radius` ที่กวาดจากจุด (พิกัด parent) ชน collider ทึบที่ไม่ใช่ตัวเอง ผู้เล่น หรือพื้นที่เริ่ม |
| `RoundCorners` | private | แทนมุมด้านในของเส้นทางด้วยเส้นโค้งสั้น (quadratic, ไม่เกิน deflectCornerRadius แต่ละข้าง) |
| `TryDeflect` | private | หาจุดด้านข้างที่โล่งข้าง `blocker` ลองข้างที่ชอบก่อน |
| `Sweep` | private | กวาดทรงกลมในพิกัด parent; true เมื่อมี collider ทึบ (ไม่ใช่ตัวเองหรือผู้เล่น) ขวางอยู่ |
| `PointAt` | private | ตำแหน่งบนเส้นทาง (พิกัด parent) และทิศของช่วงที่อยู่ |
| `MeasureRunToBlocker` | private | กวาดทรงกลมจากบ้านตามเส้นทาง คืนความยาวรอบ (พิกัด parent) ถึง collider ทึบแรก ลบ blockerGap |
| `Update` | private | ทุกเฟรม |
| `UpdateBurst` | private | แสดงฝุ่น (ขยายขึ้น) หลังจบรอบ และหลังเริ่มรอบถ้าเปิดไว้ |
| `ToWorld` | private | แปลงจุดจาก parent เป็นโลก |
| `SetBurstShown` | private | แสดง/ซ่อนฝุ่น |
| `SetActive` | private | เปิด/ปิดอันตราย |

**เงื่อนไขที่ใช้ในการทำงาน**

- จำมุมโมเดล
- มีฝุ่น
- ใช้จุดผ่าน
- สร้างเส้นทางซิกแซก
- ตัดสั้นที่สิ่งกีดขวาง
- ไม่มีอะไรขวาง
- หลบไม่ได้
- ทางโล่งก็ใช้ได้
- เพิ่มจุดเริ่มเลี้ยว
- สั้นมากก็ไม่ขวาง
- ข้ามพื้น ตัวเอง และผู้เล่น
- ไม่มีมุมหรือไม่ปัดก็คืนเดิม
- สั้นเกินปัด
- พ้นอยู่แล้วก็เลื่อนนิดเดียว
- ออกนอกเนินก็ข้าม
- ทางข้างถูกขวางก็ข้าม
- สั้นมากก็ไม่ชน
- ข้ามที่ซ้อนตอนเริ่ม ตัวเอง และผู้เล่น
- ใกล้กว่าเดิม
- ไม่เจออะไร
- อยู่ในช่วงนี้ (หรือช่วงสุดท้าย)
- ไม่มีทางก็ศูนย์
- สั้นมากก็ใช้ความยาวเดิม
- จำระยะที่ใกล้กว่า
- รอบสั้นเกินก็ข้าม
- … และอีก 13 เงื่อนไข (ดูในโค้ดด้านล่าง)

### RollingSurface.cs

- **class `RollingSurface`** — ท่อนไม้กลิ้ง: แท่นอยู่กับที่แต่ผิวไหล ผลักคนขี่ไปมาตาม driveDirection (ความเร็วเป็นคลื่น sine). โมเดลทรงกระบอกหมุนตาม; ผู้เล่นต้องเดินสวนเพื่ออยู่ด้านบน. collider เป็นกล่องแบนด้านบน มีแค่ rollVisual ที่หมุน. Implements: story-004 Rainforest 2.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `driveDirection` | `Vector3` | `Vector3.forward` | ทิศผิวด้านบนไหล |
| `peakSurfaceSpeed` | `float` | `2.5f` | ความเร็วผิวสูงสุด |
| `periodSeconds` | `float` | `4f` | วินาทีต่อรอบไป-กลับ |
| `phaseSeconds` | `float` | - | เลื่อนเวลา |
| `rollVisual` | `Transform` | - | โมเดลท่อนไม้ |
| `rollAxis` | `Vector3` | `Vector3.right` | แกนที่โมเดลกลิ้ง |
| `rollRadius` | `float` | `0.9f` | รัศมีท่อนไม้ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `Update` | private | ทุกเฟรม |

**เงื่อนไขที่ใช้ในการทำงาน**

- จำมุมโมเดล
- ไม่มีโมเดลก็ข้าม

### ShardPickup.cs

- **class `ShardPickup`** — Shard สีม่วงที่ซ่อนอยู่ในทางลับของด่าน. แตะแล้วนับว่าเก็บ ซ่อนตัว และเรียก `Collected`. GameLoopController บันทึกลง ShopSession ของรอบนั้น. Implements: story-004 (หนึ่ง Shard ต่อแผนที่).

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `mapId` | `string` | `""` | id แผนที่ |
| `visual` | `Transform` | - | โมเดล shard |
| `spinDegreesPerSecond` | `float` | `90f` | องศาต่อวินาที |
| `bobHeight` | `float` | `0.15f` | ระยะลอยขึ้นลง |
| `bobPeriodSeconds` | `float` | `2f` | วินาทีต่อรอบลอย |
| `MapId` | `string` | `> mapId` | ส่ง id แผนที่ออกไป |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `Collected` — เกิดครั้งเดียวเมื่อผู้เล่นแตะ shard

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `Update` | private | ทุกเฟรม |
| `OnTriggerEnter` | private | มีอะไรเข้ามา |

**เงื่อนไขที่ใช้ในการทำงาน**

- จำตำแหน่งโมเดล
- เก็บแล้วหรือไม่มีโมเดลก็ข้าม
- เก็บแล้วหรือไม่ใช่ผู้เล่นก็ข้าม
- ซ่อนโมเดล

### SinkingPlatform.cs

- **class `SinkingPlatform`** — แท่นที่ค่อย ๆ จมขณะผู้เล่นยืน และลอยกลับเมื่อออก. ยืนนานไปจะจมลงทรายดูด (kill slab) แล้วเกิดใหม่. ต้องมี `RideableSurface` บนวัตถุเดียวกัน. Implements: story-004 Desert 2.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `sinkSpeed` | `float` | `0.7f` | จมเร็วแค่ไหน |
| `riseSpeed` | `float` | `0.9f` | ลอยกลับเร็วแค่ไหน |
| `maxDepth` | `float` | `4f` | จมได้ลึกสุด |
| `Depth` | `float` | `> depth` | ความลึกตอนนี้ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `Update` | private | ทุกเฟรม |

**เงื่อนไขที่ใช้ในการทำงาน**

- มีคนยืนก็จมลง

### Spinner.cs

- **class `Spinner`** — หมุน transform ด้วยความเร็วคงที่รอบแกน local: หินลอยหมุนช้า (มี `RideableSurface`) หรือใบพัดที่มี `KillVolume`. ใช้เวลาจริงจึงไม่ขึ้นกับ frame rate. Implements: story-004 Valley 1, 2.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `axis` | `Vector3` | `Vector3.up` | แกน local ที่หมุนรอบ |
| `degreesPerSecond` | `float` | `15f` | องศาต่อวินาที |
| `phaseDegrees` | `float` | - | มุมเริ่มต้น |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `Update` | private | หมุนตามเวลา |

### StreakDrift.cs

- **class `StreakDrift`** — เลื่อนลูก ๆ (เส้นขาวบาง) ไปตามทิศ local แล้ววนกลับ ให้ดูเหมือนมีลมผ่าน. ซ่อน/แสดงได้ด้วย `SetVisible`; `WindGust` แสดงเฉพาะตอนลมพัด. Implements: story-004 Valley.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `localDirection` | `Vector3` | `Vector3.right` | ทิศที่เส้นลมไหล |
| `speed` | `float` | `12f` | ความเร็วเส้นลม |
| `loopLength` | `float` | `12f` | ระยะก่อนวนกลับ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `SetVisible` | public | แสดงหรือซ่อนเส้นลมทั้งหมด |
| `Awake` | private | ตั้งค่าตอนเริ่ม |
| `Update` | private | ทุกเฟรม |

**เงื่อนไขที่ใช้ในการทำงาน**

- ค่าเดิมก็ข้าม
- ยังไม่ได้ Awake ก็ข้าม
- เปิด/ปิดการแสดงผล
- ซ่อนอยู่ก็ไม่ต้องขยับ

### UpdraftVent.cs

- **class `UpdraftVent`** — ช่องลม: ขณะผู้เล่นอยู่ใน trigger จะถูกยกขึ้น (`PlayerController.AddLift`) จนถึงความเร็วสูงสุด จึงลอยขึ้นและบังคับออกไปยังขอบที่สูงกว่าได้. Implements: story-004 Valley 2.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `liftAcceleration` | `float` | `55f` | ความเร่งขึ้นข้างบน |
| `maxUpSpeed` | `float` | `8.5f` | เพดานความเร็วขาขึ้น |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `OnTriggerEnter` | private | มีอะไรเข้ามา |
| `OnTriggerExit` | private | มีอะไรออกไป |
| `Update` | private | ทุกเฟรม |

**เงื่อนไขที่ใช้ในการทำงาน**

- จำผู้เล่นไว้
- ผู้เล่นออกแล้ว
- ยกผู้เล่นขึ้น

### WindGust.cs

- **class `WindGust`** — โซน (trigger) ที่ลมพัดด้านข้างเป็นจังหวะ: พัด onSeconds, หยุด offSeconds วนไป. ขณะพัดและผู้เล่นอยู่ข้างใน จะถูกผลักด้วย `PlayerController.AddExternalVelocity`. `StreakDrift` แสดงเส้นลมเฉพาะตอนพัด. ใช้เวลาจริงจึงจังหวะเหมือนกันทุกรอบ. Implements: story-004 Valley 1.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `windVelocity` | `Vector3` | `new Vector3(3.8f, 0f, 0f)` | แรงลมที่ผลักผู้เล่น |
| `onSeconds` | `float` | `1.4f` | วินาทีที่ลมพัด |
| `offSeconds` | `float` | `1.8f` | วินาทีที่ลมหยุด |
| `phaseSeconds` | `float` | - | เลื่อนเวลา |
| `streaks` | `StreakDrift` | - | เส้นลมที่แสดงตอนพัด |
| `IsBlowing` | `bool` | `> Mathf.Repeat(Time.time + phaseSeconds,` | อยู่ในช่วงพัดของรอบไหม |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | บังคับให้ Update แรกตั้งการแสดงเส้นลม |
| `OnTriggerEnter` | private | มีอะไรเข้ามา |
| `OnTriggerExit` | private | มีอะไรออกไป |
| `Update` | private | ทุกเฟรม |

**เงื่อนไขที่ใช้ในการทำงาน**

- จำผู้เล่น
- ผู้เล่นออกแล้ว
- สถานะเปลี่ยน
- แสดง/ซ่อนเส้นลม
- ผลักผู้เล่น

## โค้ดทั้งหมด

โค้ดเต็มของทุก script ในโฟลเดอร์นี้ ทุกบรรทัดมีคำอธิบายภาษาไทยท้ายบรรทัด (`// ...`)

<details>
<summary><b>BouncePad.cs</b> (63 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ดีดผู้เล่นขึ้นเมื่อลงมาเหยียบ (เห็ดเด้ง, สปริง). ต้องมี <see cref="RideableSurface"/> บน GameObject เดียวกัน.
    /// Implements: story-004, Rainforest 1 "bounce mushrooms" (เห็ดเด้งส่งตัวสูง).
    /// </summary>
    [RequireComponent(typeof(RideableSurface))] // ต้องมีพื้นที่เหยียบได้
    public sealed class BouncePad : MonoBehaviour // แท่นเด้ง
    {
        [SerializeField, Tooltip("World-space velocity given to the player on landing, metres per second. Y sets the height: apex = y^2 / (2 * gravity).")] // ความเร็วที่ดีด
        private Vector3 launchVelocity = new Vector3(0f, 15f, 0f); // ความเร็วดีดผู้เล่น

        [SerializeField, Min(0f), Tooltip("Seconds after a launch during which the pad ignores new landings.")] // เวลาพัก
        private float cooldownSeconds = 0.3f; // เวลาก่อนดีดได้อีก

        [SerializeField, Tooltip("Visual squashed while launching (optional). Scaled around its own origin.")] // ภาพที่ยุบ
        private Transform squashTarget; // โมเดลที่ยุบตอนดีด

        [SerializeField, Range(0.2f, 1f), Tooltip("Vertical scale of the visual at the deepest point of the squash (1 = no squash).")] // ยุบลึกสุด
        private float squashScaleY = 0.65f; // สเกลแนวตั้งตอนยุบสุด

        [SerializeField, Min(0.01f), Tooltip("Duration of the squash-and-recover animation, seconds.")] // ระยะเวลายุบ
        private float squashSeconds = 0.3f; // เวลายุบและคืนรูป

        private RideableSurface surface; // พื้นที่ผู้เล่นเหยียบ
        private Vector3 baseScale = Vector3.one; // สเกลเดิมของโมเดล
        private float nextAllowedTime; // เวลาที่ดีดได้อีกครั้ง
        private float squashTimer; // เวลาที่เหลือของแอนิเมชันยุบ

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            surface = GetComponent<RideableSurface>(); // เก็บพื้นผิวไว้
            if (squashTarget != null) baseScale = squashTarget.localScale; // จำสเกลเดิม
        }

        private void OnEnable() => surface.RiderLanded += OnRiderLanded; // ฟังตอนผู้เล่นลงมา

        private void OnDisable() => surface.RiderLanded -= OnRiderLanded; // เลิกฟัง

        private void OnRiderLanded(PlayerController player) // ผู้เล่นลงมาเหยียบ
        {
            if (Time.time < nextAllowedTime) return; // ยังติดเวลาพัก
            nextAllowedTime = Time.time + cooldownSeconds; // ตั้งเวลาพักใหม่
            squashTimer = squashSeconds; // เริ่มแอนิเมชันยุบ
            player.Launch(launchVelocity); // ดีดผู้เล่น
            WeatherForSale.Audio.GameAudio.PlayBounce(); // เสียงดึ๋ง
        }

        private void Update() // ทุกเฟรม
        {
            if (squashTarget == null || squashTimer <= 0f) return; // ไม่มีอะไรต้องยุบ

            squashTimer = Mathf.Max(0f, squashTimer - Time.deltaTime); // นับเวลาลง
            float progress = 1f - squashTimer / squashSeconds; // ความคืบหน้า 0 ถึง 1
            float squash = Mathf.Sin(progress * Mathf.PI); // ยุบ 0 -> 1 -> 0
            float shrink = (1f - squashScaleY) * squash; // ยุบลงเท่าไร
            squashTarget.localScale = new Vector3(baseScale.x * (1f + shrink * 0.5f), baseScale.y * (1f - shrink), baseScale.z * (1f + shrink * 0.5f)); // แบนลงและบานออกข้าง
            if (squashTimer <= 0f) squashTarget.localScale = baseScale; // จบแล้วคืนสเกลเดิม
        }
    }
}
```

</details>

<details>
<summary><b>CollapsingPlatform.cs</b> (188 บรรทัด)</summary>

```csharp
using System.Collections.Generic; // ใช้ List
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// แท่นที่พังหลังผู้เล่นยืน: สั่นเตือน แล้วร่วงลง (ปิด collider เมื่อตกไปนิดหนึ่ง) หายไปสักพักแล้วลอยกลับ.
    /// สองแบบ: เหยียบแล้วนับถอยหลังคงที่ (เห็ด) หรือนับเฉพาะตอนยืนค้าง (กิ่งผุ, ดู <c>requireContinuousStand</c>).
    /// ต้องมี <see cref="RideableSurface"/>; ใส่โมเดลไว้ใต้ <c>visual</c> เพื่อให้สั่นเฉพาะภาพ.
    /// Implements: story-004 Rainforest 1, 2. ลำดับ: Solid -> Warning -> Falling -> Gone -> Returning -> Solid.
    /// </summary>
    [RequireComponent(typeof(RideableSurface))] // ต้องมีพื้นที่ขี่ได้
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class CollapsingPlatform : MonoBehaviour // แท่นถล่ม
    {
        private enum Phase { Solid, Warning, Falling, Gone, Returning } // สถานะของแท่น

        [Header("Trigger")] // หมวดการเริ่มพัง
        [SerializeField, Min(0.05f), Tooltip("Seconds between the first step and the platform giving way.")] // เวลาก่อนพัง
        private float standSeconds = 1f; // วินาทีก่อนพัง
        [SerializeField, Tooltip("False: the countdown starts at the first step and runs even if the player leaves. True: it only runs while the player stands on it and drains when they step off.")] // โหมดยืนค้าง
        private bool requireContinuousStand; // ต้องยืนค้างถึงจะนับ
        [SerializeField, Min(0f), Tooltip("When continuous: how many times faster than real time the countdown drains while nobody stands on it.")] // อัตราลดเวลา
        private float drainRate = 2f; // ลดเวลาเร็วกว่าปกติกี่เท่า

        [Header("Warning")] // หมวดเตือน
        [SerializeField, Tooltip("Visual shaken during the warning (and tilted while falling). Optional.")] // โมเดลที่สั่น
        private Transform visual; // โมเดลของแท่น
        [SerializeField, Min(0f), Tooltip("Peak shake offset of the visual, metres.")] // ระยะสั่น
        private float shakeAmplitude = 0.06f; // สั่นกว้างสุด
        [SerializeField, Min(0f), Tooltip("Shake speed, radians per second.")] // ความเร็วสั่น
        private float shakeFrequency = 45f; // ความถี่การสั่น

        [Header("Fall")] // หมวดการร่วง
        [SerializeField, Min(0.05f), Tooltip("Seconds the fall takes (accelerating).")] // เวลาร่วง
        private float fallSeconds = 0.6f; // วินาทีที่ร่วง
        [SerializeField, Min(0f), Tooltip("How far the platform drops, metres. Make it deep enough to vanish under the water.")] // ระยะร่วง
        private float fallDistance = 6f; // ร่วงลงกี่เมตร
        [SerializeField, Min(0f), Tooltip("The collider switches off once the platform has dropped this far, metres, so a rider falls with it.")] // ความลึกที่ปิด collider
        private float colliderOffDepth = 0.4f; // ร่วงเท่านี้แล้วปิด collider
        [SerializeField, Tooltip("Degrees the visual tilts around its local Z axis by the end of the fall (0 = none).")] // มุมเอียงตอนร่วง
        private float tiltDegrees; // เอียงกี่องศา

        [Header("Reset")] // หมวดคืนสภาพ
        [SerializeField, Min(0f), Tooltip("Seconds the platform stays gone before it comes back.")] // เวลาหายไป
        private float goneSeconds = 3f; // หายไปกี่วินาที
        [SerializeField, Min(0.05f), Tooltip("Seconds the platform takes to rise back to its place.")] // เวลาลอยกลับ
        private float returnSeconds = 0.8f; // ลอยกลับกี่วินาที

        private RideableSurface surface; // พื้นที่ผู้เล่นยืน
        private Collider[] solidColliders; // collider ที่ไม่ใช่ trigger
        private Renderer[] renderers; // Renderer ทั้งหมด
        private Vector3 homeLocalPosition; // ตำแหน่งเริ่มต้น
        private Vector3 visualHomePosition; // ตำแหน่งเริ่มของโมเดล
        private Quaternion visualHomeRotation = Quaternion.identity; // มุมเริ่มของโมเดล
        private Phase phase = Phase.Solid; // สถานะปัจจุบัน
        private float timer; // ตัวนับเวลาของสถานะ
        private bool collidersOn = true; // collider เปิดอยู่ไหม

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            surface = GetComponent<RideableSurface>(); // เก็บพื้นผิว
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            homeLocalPosition = transform.localPosition; // จำตำแหน่งเริ่ม
            if (visual != null) // มีโมเดล
            {
                visualHomePosition = visual.localPosition; // จำตำแหน่งโมเดล
                visualHomeRotation = visual.localRotation; // จำมุมโมเดล
            }

            var colliders = new List<Collider>(); // รายการ collider ทึบ
            foreach (Collider c in GetComponentsInChildren<Collider>(true)) // วน collider ทั้งหมด
            {
                if (!c.isTrigger) colliders.Add(c); // เก็บเฉพาะที่ไม่ใช่ trigger
            }
            solidColliders = colliders.ToArray(); // แปลงเป็นอาร์เรย์
            renderers = GetComponentsInChildren<Renderer>(true); // เก็บ Renderer ทั้งหมด
        }

        private void Update() // ทุกเฟรม
        {
            float dt = Time.deltaTime; // เวลาของเฟรมนี้
            switch (phase) // ทำตามสถานะ
            {
                case Phase.Solid: // ปกติ
                    if (surface.HasRider) // มีคนเหยียบ
                    {
                        phase = Phase.Warning; // เริ่มเตือน
                        timer = 0f; // เริ่มนับใหม่
                    }
                    break; // จบสถานะนี้

                case Phase.Warning: // กำลังเตือน
                    if (!requireContinuousStand || surface.HasRider) timer += dt; // นับเวลาเดินหน้า
                    else timer = Mathf.Max(0f, timer - dt * drainRate); // ไม่มีคนยืนก็ลดเวลา

                    ApplyShake(Mathf.Clamp01(timer / standSeconds)); // สั่นแรงขึ้นตามเวลา
                    if (timer >= standSeconds) // ครบเวลา
                    {
                        phase = Phase.Falling; // เริ่มร่วง
                        timer = 0f; // เริ่มนับใหม่
                    }
                    else if (requireContinuousStand && timer <= 0f && !surface.HasRider) // เวลาหมดลงและไม่มีคน
                    {
                        ResetVisual(); // คืนโมเดล
                        phase = Phase.Solid; // กลับปกติ
                    }
                    break; // จบสถานะนี้

                case Phase.Falling: // กำลังร่วง
                {
                    timer += dt; // นับเวลา
                    float f = Mathf.Clamp01(timer / fallSeconds); // ความคืบหน้า 0 ถึง 1
                    float depth = fallDistance * f * f; // ร่วงแบบเร่งขึ้น
                    transform.localPosition = homeLocalPosition + Vector3.down * depth; // ย้ายลง
                    if (visual != null) visual.localRotation = visualHomeRotation * Quaternion.Euler(0f, 0f, tiltDegrees * f); // เอียงโมเดล
                    if (collidersOn && depth >= colliderOffDepth) SetColliders(false); // ลึกพอแล้วปิด collider
                    if (f >= 1f) // ร่วงจบ
                    {
                        if (collidersOn) SetColliders(false); // ปิด collider ให้แน่ใจ
                        SetRenderers(false); // ซ่อนแท่น
                        phase = Phase.Gone; // หายไป
                        timer = 0f; // เริ่มนับใหม่
                    }
                    break; // จบสถานะนี้
                }

                case Phase.Gone: // หายไปอยู่
                    timer += dt; // นับเวลา
                    if (timer >= goneSeconds) // ครบเวลา
                    {
                        ResetVisual(); // คืนโมเดล
                        SetRenderers(true); // แสดงแท่น
                        phase = Phase.Returning; // เริ่มลอยกลับ
                        timer = 0f; // เริ่มนับใหม่
                    }
                    break; // จบสถานะนี้

                case Phase.Returning: // กำลังลอยกลับ
                {
                    timer += dt; // นับเวลา
                    float f = Mathf.Clamp01(timer / returnSeconds); // ความคืบหน้า 0 ถึง 1
                    float eased = f * f * (3f - 2f * f); // smoothstep ให้นุ่ม
                    transform.localPosition = homeLocalPosition + Vector3.down * (fallDistance * (1f - eased)); // ลอยขึ้น
                    if (f >= 1f) // ถึงที่แล้ว
                    {
                        transform.localPosition = homeLocalPosition; // วางที่เดิมพอดี
                        SetColliders(true); // เปิด collider
                        phase = Phase.Solid; // กลับปกติ
                    }
                    break; // จบสถานะนี้
                }
            }
        }

        private void ApplyShake(float strength) // สั่นโมเดล
        {
            if (visual == null) return; // ไม่มีโมเดลก็ข้าม
            float t = Time.time * shakeFrequency; // เฟสการสั่น
            Vector3 offset = new Vector3(Mathf.Sin(t), 0f, Mathf.Cos(t * 1.3f)) * (shakeAmplitude * strength); // ระยะสั่น
            visual.localPosition = visualHomePosition + offset; // ขยับโมเดล
        }

        private void ResetVisual() // คืนโมเดลที่เดิม
        {
            if (visual == null) return; // ไม่มีโมเดลก็ข้าม
            visual.localPosition = visualHomePosition; // คืนตำแหน่ง
            visual.localRotation = visualHomeRotation; // คืนมุม
        }

        private void SetColliders(bool on) // เปิด/ปิด collider ทึบ
        {
            collidersOn = on; // จำสถานะ
            foreach (Collider c in solidColliders) // วนทุก collider
            {
                if (c != null) c.enabled = on; // เปิด/ปิด
            }
        }

        private void SetRenderers(bool on) // แสดง/ซ่อนแท่น
        {
            foreach (Renderer r in renderers) // วนทุก Renderer
            {
                if (r != null) r.enabled = on; // เปิด/ปิดการแสดงผล
            }
        }
    }
}
```

</details>

<details>
<summary><b>DesertSandGeyser.cs</b> (153 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// น้ำพุทราย: แท่นเหนือทรายดูดที่พ่นเป็นจังหวะตายตัว (ใช้เวลาจริง). แต่ละรอบ: สงบ → เตือน (สั่นและมีฝุ่นทรายพอง)
    /// → พ่น (เสาทรายพุ่งขึ้น ใครยืนอยู่จะถูกดีดด้วย <c>launchVelocity</c>). เป็นทางเดียวขึ้นขอบที่สูงเกินกระโดด.
    /// ต้องมี <see cref="RideableSurface"/>. Implements: story-004 Desert 1. ลำดับ: Dormant -> Warning -> Erupting -> Dormant.
    /// </summary>
    [RequireComponent(typeof(RideableSurface))] // ต้องมีพื้นที่ขี่ได้
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class DesertSandGeyser : MonoBehaviour // น้ำพุทราย
    {
        /// <summary>ช่วงในรอบของน้ำพุ</summary>
        public enum GeyserPhase { Dormant, Warning, Erupting } // สงบ, เตือน, พ่น

        [Header("Rhythm")] // หมวดจังหวะ
        [SerializeField, Min(0.1f), Tooltip("Seconds of one full cycle (dormant + warning + eruption). Raised to warning + eruption if shorter.")] // คาบทั้งรอบ
        private float periodSeconds = 3f; // วินาทีต่อรอบ
        [SerializeField, Min(0f), Tooltip("Seconds of rumbling before each eruption.")] // เวลาเตือน
        private float warningSeconds = 0.9f; // สั่นเตือนกี่วินาที
        [SerializeField, Min(0.05f), Tooltip("Seconds the eruption lasts; a rider standing on the pad at any moment of it is launched.")] // เวลาพ่น
        private float eruptSeconds = 0.6f; // พ่นกี่วินาที
        [SerializeField, Tooltip("Time offset of the cycle, seconds (to stagger neighbouring geysers).")] // เลื่อนเฟส
        private float phaseSeconds; // เลื่อนเวลาไม่ให้พร้อมกัน

        [Header("Launch")] // หมวดการดีด
        [SerializeField, Tooltip("Velocity given to the rider, world space, metres per second. Y sets the height: apex = y^2 / (2 * gravity).")] // ความเร็วดีด
        private Vector3 launchVelocity = new Vector3(0f, 14f, 0f); // ดีดผู้เล่นขึ้น
        [SerializeField, Min(0f), Tooltip("Seconds after a launch during which the geyser does not launch again.")] // เวลาพัก
        private float launchCooldownSeconds = 0.3f; // พักก่อนดีดซ้ำ

        [Header("Visuals (optional)")] // หมวดภาพ
        [SerializeField, Tooltip("Sand column, pivot at the vent; its Y scale grows from 0 to its built scale while erupting.")] // เสาทราย
        private Transform column; // โมเดลเสาทราย
        [SerializeField, Min(0.01f), Tooltip("Seconds the column takes to shoot up (and to fall back at the end).")] // เวลาพุ่ง
        private float columnRiseSeconds = 0.12f; // เวลาเสาพุ่งขึ้น/ยุบลง
        [SerializeField, Tooltip("Sand puff over the vent, shown and swelling during the warning, full size while erupting.")] // ฝุ่นเตือน
        private Transform warningPuff; // ฝุ่นทรายเหนือช่อง
        [SerializeField, Tooltip("Visual shaken during the warning and the eruption (the pad's body; not the collider).")] // ภาพที่สั่น
        private Transform rumbleVisual; // ตัวแท่นที่สั่น
        [SerializeField, Min(0f), Tooltip("Peak rumble offset of the visual, metres.")] // ระยะสั่น
        private float rumbleAmplitude = 0.05f; // สั่นกว้างสุด
        [SerializeField, Min(0f), Tooltip("Rumble speed, radians per second.")] // ความเร็วสั่น
        private float rumbleFrequency = 40f; // ความถี่การสั่น

        private RideableSurface surface; // พื้นที่ผู้เล่นยืน
        private Renderer[] columnRenderers; // Renderer ของเสาทราย
        private Renderer[] puffRenderers; // Renderer ของฝุ่น
        private Vector3 columnBaseScale = Vector3.one; // สเกลเดิมของเสา
        private Vector3 puffBaseScale = Vector3.one; // สเกลเดิมของฝุ่น
        private Vector3 rumbleHome; // ตำแหน่งเดิมของตัวที่สั่น
        private bool columnShown = true; // เสาแสดงอยู่ไหม
        private bool puffShown = true; // ฝุ่นแสดงอยู่ไหม
        private float nextLaunchTime; // เวลาที่ดีดได้อีก

        /// <summary>ช่วงของน้ำพุในเฟรมนี้</summary>
        public GeyserPhase Phase { get; private set; } // สถานะปัจจุบัน

        /// <summary>
        /// ช่วงของรอบน้ำพุ ณ เวลาที่กำหนด และความคืบหน้าในช่วงนั้น (0 - 1). ลำดับ: สงบ, เตือน, พ่น.
        /// เป็นฟังก์ชันบริสุทธิ์ ทดสอบได้โดยไม่ต้องมีฉาก.
        /// </summary>
        public static GeyserPhase PhaseAt(float time, float periodSeconds, float warningSeconds, float eruptSeconds, float phaseSeconds, // คำนวณช่วงจากเวลา
            out float progress) // ความคืบหน้าในช่วง
        {
            float erupt = Mathf.Max(0.01f, eruptSeconds); // เวลาพ่น (กันศูนย์)
            float warning = Mathf.Max(0f, warningSeconds); // เวลาเตือน
            float period = Mathf.Max(periodSeconds, warning + erupt); // คาบต้องพอสำหรับเตือนและพ่น
            float t = Mathf.Repeat(time + phaseSeconds, period); // เวลาในรอบ
            float dormant = period - warning - erupt; // เวลาสงบ
            if (t < dormant) // อยู่ในช่วงสงบ
            {
                progress = dormant > 0f ? t / dormant : 1f; // ความคืบหน้าช่วงสงบ
                return GeyserPhase.Dormant; // สงบ
            }
            if (t < dormant + warning) // อยู่ในช่วงเตือน
            {
                progress = warning > 0f ? (t - dormant) / warning : 1f; // ความคืบหน้าช่วงเตือน
                return GeyserPhase.Warning; // เตือน
            }
            progress = Mathf.Clamp01((t - dormant - warning) / erupt); // ความคืบหน้าช่วงพ่น
            return GeyserPhase.Erupting; // พ่น
        }

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            surface = GetComponent<RideableSurface>(); // เก็บพื้นผิว
            if (column != null) // มีเสาทราย
            {
                columnBaseScale = column.localScale; // จำสเกลเสา
                columnRenderers = column.GetComponentsInChildren<Renderer>(true); // เก็บ Renderer เสา
            }
            if (warningPuff != null) // มีฝุ่น
            {
                puffBaseScale = warningPuff.localScale; // จำสเกลฝุ่น
                puffRenderers = warningPuff.GetComponentsInChildren<Renderer>(true); // เก็บ Renderer ฝุ่น
            }
            if (rumbleVisual != null) rumbleHome = rumbleVisual.localPosition; // จำตำแหน่งตัวที่สั่น
            SetShown(columnRenderers, ref columnShown, false); // ซ่อนเสาตอนเริ่ม
            SetShown(puffRenderers, ref puffShown, false); // ซ่อนฝุ่นตอนเริ่ม
        }

        private void Update() // ทุกเฟรม
        {
            Phase = PhaseAt(Time.time, periodSeconds, warningSeconds, eruptSeconds, phaseSeconds, out float progress); // หาช่วงตอนนี้

            if (rumbleVisual != null) // สั่นตัวแท่น
            {
                float strength = Phase == GeyserPhase.Warning ? progress : Phase == GeyserPhase.Erupting ? 1f : 0f; // แรงสั่นตามช่วง
                float w = Time.time * rumbleFrequency; // เฟสการสั่น
                rumbleVisual.localPosition = rumbleHome + new Vector3(Mathf.Sin(w), 0f, Mathf.Cos(w * 1.3f)) * (rumbleAmplitude * strength); // ขยับตัวแท่น
            }

            if (warningPuff != null) // ฝุ่นเตือน
            {
                bool show = Phase != GeyserPhase.Dormant; // แสดงเมื่อไม่สงบ
                SetShown(puffRenderers, ref puffShown, show); // แสดง/ซ่อนฝุ่น
                if (show) warningPuff.localScale = puffBaseScale * (Phase == GeyserPhase.Warning ? Mathf.Lerp(0.35f, 1f, progress) : 1f); // ฝุ่นพองขึ้นตอนเตือน
            }

            if (column != null) // เสาทราย
            {
                float k = 0f; // สัดส่วนความสูงเสา
                if (Phase == GeyserPhase.Erupting) // กำลังพ่น
                {
                    float erupt = Mathf.Max(0.01f, eruptSeconds); // เวลาพ่น
                    float elapsed = progress * erupt; // เวลาที่พ่นไปแล้ว
                    k = Mathf.Clamp01(Mathf.Min(elapsed, erupt - elapsed) / columnRiseSeconds); // พุ่งขึ้นตอนต้น ยุบตอนท้าย
                }
                SetShown(columnRenderers, ref columnShown, k > 0.001f); // แสดงเสาเมื่อสูงพอ
                column.localScale = new Vector3(columnBaseScale.x, columnBaseScale.y * Mathf.Max(k, 0.001f), columnBaseScale.z); // ปรับความสูงเสา
            }

            if (Phase == GeyserPhase.Erupting && surface.HasRider && Time.time >= nextLaunchTime) // พ่นอยู่และมีคนยืน
            {
                nextLaunchTime = Time.time + launchCooldownSeconds; // ตั้งเวลาพัก
                surface.Rider.Launch(launchVelocity); // ดีดผู้เล่นขึ้น
            }
        }

        private static void SetShown(Renderer[] renderers, ref bool shown, bool on) // แสดง/ซ่อนกลุ่ม Renderer
        {
            if (shown == on) return; // ค่าเดิมก็ข้าม
            shown = on; // จำค่าใหม่
            if (renderers == null) return; // ไม่มี Renderer ก็จบ
            foreach (Renderer r in renderers) // วนทุก Renderer
            {
                if (r != null) r.enabled = on; // เปิด/ปิดการแสดงผล
            }
        }
    }
}
```

</details>

<details>
<summary><b>Hawk.cs</b> (129 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>เส้นทางบินที่ <see cref="Hawk"/> บินซ้ำ</summary>
    public enum HawkPattern // รูปแบบการบินของเหยี่ยว
    {
        /// <summary>วงรีข้ามหุบเขา (x = sin, z = cos) เอียงตามรัศมี Y</summary>
        Loop = 0, // บินเป็นวง
        /// <summary>เลข 8 ข้ามหุบเขา (x = sin, z = sin 2x) ขึ้นลงตามรัศมี Y</summary>
        FigureEight = 1, // บินเลข 8
        /// <summary>โฉบเร็วข้ามทาง (สูง ต่ำกลาง สูงอีกฝั่ง) แล้วบินโค้งสูงกลับช้า ๆ</summary>
        Dive = 2, // โฉบลง
        /// <summary>บินไปมาข้ามหุบเขาพร้อมคลื่นเล็ก ๆ ใน Y และ Z</summary>
        Sweep = 3, // กวาดไปมา
    }

    /// <summary>
    /// เหยี่ยวอันตรายตอนร่อน: บินเส้นทางซ้ำรอบตำแหน่งเริ่ม (พิกัดของ parent) หันตามทิศบินและกระพือปีก
    /// (ปีกนิ่งตอนโฉบ). ใส่ trigger collider และ <see cref="KillVolume"/> บนวัตถุเดียวกัน. ใช้เวลาจริงจึง
    /// จังหวะเหมือนเดิมทุกรอบ. Implements: story-004 Valley 1 "Canyon glide".
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class Hawk : MonoBehaviour // เหยี่ยว
    {
        /// <summary>มองล่วงหน้ากี่วินาทีเพื่อหาทิศที่จะหัน</summary>
        private const float LookAheadSeconds = 0.05f; // เวลามองล่วงหน้า
        /// <summary>หันตัวเร็วสุด (องศา/วินาที) ไม่ให้หมุนกระตุก</summary>
        private const float TurnDegreesPerSecond = 360f; // ความเร็วหันสูงสุด

        [SerializeField, Tooltip("Path shape.")] // รูปเส้นทาง
        private HawkPattern pattern = HawkPattern.Loop; // รูปแบบการบิน

        [SerializeField, Tooltip("Path half-size in the parent's space, metres: x = across the canyon, y = up, z = along the canyon. For a Dive, y is the swoop depth and z the return arc (negative = back toward the player).")] // ขนาดเส้นทาง
        private Vector3 radii = new Vector3(4f, 1f, 2.5f); // รัศมีแต่ละแกน

        [SerializeField, Min(0.2f), Tooltip("Seconds for one full path.")] // คาบ
        private float periodSeconds = 4f; // วินาทีต่อรอบ

        [SerializeField, Tooltip("Time offset of the path, seconds (half a period = the opposite side).")] // เลื่อนเฟส
        private float phaseSeconds; // เลื่อนเวลา

        [SerializeField, Range(0.05f, 0.95f), Tooltip("Dive only: fraction of the period spent on the fast swoop.")] // สัดส่วนโฉบ
        private float diveFraction = 0.45f; // ช่วงเวลาที่โฉบ

        [SerializeField, Tooltip("Dive only: extra height of the return arc above the swoop's ends, metres (keep it above the glide ceiling).")] // ความสูงขากลับ
        private float returnLift = 6f; // บินกลับสูงกว่าเดิมกี่เมตร

        [SerializeField, Tooltip("Left wing pivot (flaps around its local Z). Optional.")] // ปีกซ้าย
        private Transform leftWing; // จุดหมุนปีกซ้าย

        [SerializeField, Tooltip("Right wing pivot (flaps around its local Z). Optional.")] // ปีกขวา
        private Transform rightWing; // จุดหมุนปีกขวา

        [SerializeField, Tooltip("Yaw correction when the imported bird mesh faces backward.")]
        private float modelYawOffset = 180f;

        [SerializeField, Range(0f, 80f), Tooltip("Wing flap angle each way, degrees.")] // มุมกระพือ
        private float flapDegrees = 28f; // กระพือกี่องศา

        [SerializeField, Min(0.05f), Tooltip("Seconds per wing beat.")] // คาบกระพือ
        private float flapPeriodSeconds = 0.5f; // วินาทีต่อการกระพือ

        private Vector3 homeLocalPosition; // ตำแหน่งเริ่มต้น
        private Quaternion leftBase = Quaternion.identity; // มุมเริ่มปีกซ้าย
        private Quaternion rightBase = Quaternion.identity; // มุมเริ่มปีกขวา

        /// <summary>true ขณะเหยี่ยวแบบ Dive กำลังโฉบเร็ว</summary>
        public bool IsDiving => pattern == HawkPattern.Dive && Mathf.Repeat((Time.time + phaseSeconds) / periodSeconds, 1f) < diveFraction; // อยู่ในช่วงโฉบไหม

        /// <summary>ระยะจากตำแหน่งเริ่ม (พิกัด parent) ณ เวลา <paramref name="time"/> (รวมเฟสแล้ว). ฟังก์ชันบริสุทธิ์</summary>
        public Vector3 OffsetAt(float time) // คำนวณตำแหน่งบนเส้นทาง
        {
            float u = Mathf.Repeat(time / periodSeconds, 1f); // ความคืบหน้าในรอบ 0 ถึง 1
            float a = u * 2f * Mathf.PI; // มุมในรอบ
            switch (pattern) // ตามรูปแบบ
            {
                case HawkPattern.FigureEight: // เลข 8
                    return new Vector3(radii.x * Mathf.Sin(a), radii.y * Mathf.Cos(2f * a), radii.z * Mathf.Sin(2f * a)); // จุดบนเลข 8
                case HawkPattern.Dive: // โฉบ
                    return DiveOffset(u); // จุดบนเส้นทางโฉบ
                case HawkPattern.Sweep: // วงรีแบน (ไม่บินถอยหลังเส้นเดิม) ลงต่ำสองครั้งต่อรอบ
                    return new Vector3(radii.x * Mathf.Sin(a), radii.y * Mathf.Sin(2f * a), Mathf.Max(radii.z, 0.6f) * Mathf.Cos(a)); // จุดบนวงรีแบน
                default: // แบบวง (Loop)
                    return new Vector3(radii.x * Mathf.Sin(a), radii.y * Mathf.Sin(a), radii.z * Mathf.Cos(a)); // จุดบนวงรีเอียง
            }
        }

        private Vector3 DiveOffset(float u) // ตำแหน่งบนเส้นทางโฉบ
        {
            float d = Mathf.Clamp(diveFraction, 0.05f, 0.95f); // สัดส่วนโฉบในขอบเขต
            if (u < d) // ช่วงโฉบ: จาก -x สูง ลงกลาง ขึ้นไป +x สูง
            {
                float p = u / d; // ความคืบหน้าในช่วงโฉบ
                return new Vector3(-radii.x * Mathf.Cos(Mathf.PI * p), radii.y * Mathf.Cos(2f * Mathf.PI * p), 0f); // จุดบนการโฉบ
            }
            float q = (u - d) / (1f - d); // ความคืบหน้าขากลับ
            float s = Mathf.Sin(Mathf.PI * q); // โค้งขากลับ
            return new Vector3(radii.x * Mathf.Cos(Mathf.PI * q), radii.y + returnLift * s, radii.z * s); // บินโค้งสูงจาก +x กลับ -x
        }

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            homeLocalPosition = transform.localPosition; // จำตำแหน่งเริ่ม
            if (leftWing != null) leftBase = leftWing.localRotation; // จำมุมปีกซ้าย
            if (rightWing != null) rightBase = rightWing.localRotation; // จำมุมปีกขวา
        }

        private void Update() // ทุกเฟรม
        {
            float t = Time.time + phaseSeconds; // เวลารวมเฟส
            Vector3 offset = OffsetAt(t); // ตำแหน่งตอนนี้
            Vector3 ahead = OffsetAt(t + LookAheadSeconds) - offset; // ทิศที่กำลังไป
            transform.localPosition = homeLocalPosition + offset; // ย้ายเหยี่ยว
            Vector3 flat = new Vector3(ahead.x, ahead.y * 0.5f, ahead.z); // ทิศหัน (เชิดแค่ครึ่งเดียว)
            if (flat.sqrMagnitude > 1e-8f) // มีทิศให้หัน
            {
                Quaternion want = Quaternion.LookRotation(flat, Vector3.up) * Quaternion.Euler(0f, modelYawOffset, 0f); // ชดเชยโมเดลที่หันด้านหลัง
                transform.localRotation = Quaternion.RotateTowards(transform.localRotation, want, TurnDegreesPerSecond * Time.deltaTime); // ค่อย ๆ หัน
            }

            float flap = IsDiving ? 0f : flapDegrees * Mathf.Sin(t * 2f * Mathf.PI / flapPeriodSeconds); // มุมกระพือ (ตอนโฉบปีกนิ่ง)
            if (leftWing != null) leftWing.localRotation = leftBase * Quaternion.Euler(0f, 0f, -flap); // หมุนปีกซ้าย
            if (rightWing != null) rightWing.localRotation = rightBase * Quaternion.Euler(0f, 0f, flap); // หมุนปีกขวา
        }
    }
}
```

</details>

<details>
<summary><b>IceSurface.cs</b> (18 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// พื้นลื่น: ขณะยืนอยู่ ความเร่งบนพื้นของผู้เล่นคูณด้วย <c>traction</c> ทำให้ไถลไปตามโมเมนตัม.
    /// เป็น <see cref="RideableSurface"/> จึงวางคู่กับ <see cref="CollapsingPlatform"/> ได้. บนพื้นเอียง
    /// <see cref="PlayerController"/> จะดึงผู้เล่นลงเนินตามแรงโน้มถ่วง x (1 - traction). Implements: story-004 Glacier 1, 2.
    /// </summary>
    public sealed class IceSurface : RideableSurface // พื้นน้ำแข็ง
    {
        [SerializeField, Range(0.02f, 1f), Tooltip("Multiplier on the player's ground acceleration (1 = normal ground). Smaller = more slippery.")] // ค่าการยึดเกาะ
        private float traction = 0.12f; // น้อย = ลื่นมาก

        /// <inheritdoc />
        public override float Traction => traction; // ส่งค่าการยึดเกาะให้ผู้เล่น
    }
}
```

</details>

<details>
<summary><b>IrregularSwing.cs</b> (76 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ลูกตุ้มจังหวะไม่สม่ำเสมอสำหรับสะพานแขวนที่ต้องอ่านจังหวะ: มุม = A(t) * sin(phase(t)),
    /// A(t) = base + variation * sin(2 pi t / amplitudePeriod), phase(t) = 2 pi t / period + wobble * sin(2 pi t / wobblePeriod).
    /// phase เดินหน้าเสมอ (จำกัด wobble) จึงแกว่งถึงสุดทั้งสองข้างทุกครั้ง. ใช้แบบเดียวกับ <see cref="PendulumSwing"/>.
    /// ใช้เวลาจริงจึงไม่ขึ้นกับ frame rate. Implements: story-004 Valley 2.
    /// </summary>
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class IrregularSwing : MonoBehaviour // ลูกตุ้มจังหวะไม่แน่นอน
    {
        /// <summary>wobble สูงสุดเป็นสัดส่วนของค่าที่จะทำให้ phase หยุด (กันแกว่งถอยหลัง)</summary>
        private const float MaxWobbleFraction = 0.9f; // จำกัด wobble ที่ 90%

        [SerializeField, Tooltip("Local axis the swing rotates around. (1,0,0) swings front-to-back along local Z.")] // แกนแกว่ง
        private Vector3 swingAxis = Vector3.right; // แกนหมุน

        [SerializeField, Range(0f, 80f), Tooltip("Middle amplitude, degrees.")] // มุมกลาง
        private float baseAmplitudeDegrees = 14f; // มุมแกว่งเฉลี่ย

        [SerializeField, Range(0f, 40f), Tooltip("How far the amplitude drifts above and below the middle, degrees.")] // มุมที่แปรผัน
        private float amplitudeVariationDegrees = 4f; // มุมที่เพิ่ม/ลดจากค่ากลาง

        [SerializeField, Min(0.1f), Tooltip("Seconds for the amplitude to drift up, down and back.")] // คาบของมุม
        private float amplitudePeriodSeconds = 9.7f; // เวลาที่มุมขึ้นลงครบรอบ

        [SerializeField, Min(0.1f), Tooltip("Average seconds for one full swing (there and back).")] // คาบแกว่ง
        private float periodSeconds = 4f; // วินาทีต่อการแกว่งไป-กลับ

        [SerializeField, Min(0f), Tooltip("How much each swing speeds up / slows down, radians of phase. Capped so the swing never stops or reverses.")] // ความไม่สม่ำเสมอ
        private float wobbleRadians = 0.5f; // เร่ง/ชะลอการแกว่ง

        [SerializeField, Min(0.1f), Tooltip("Seconds for the speed-up / slow-down cycle.")] // คาบของ wobble
        private float wobblePeriodSeconds = 6.1f; // เวลารอบเร่ง/ชะลอ

        [SerializeField, Tooltip("Time offset, seconds.")] // เลื่อนเวลา
        private float phaseSeconds; // เลื่อนเฟส

        [SerializeField, Tooltip("Child kept at its starting world rotation while the rope swings (a standable deck). Optional.")] // พื้นที่ไม่ให้เอียง
        private Transform keepUpright; // พื้นสะพานที่ตั้งตรงเสมอ

        private Quaternion baseLocalRotation; // มุมเริ่มต้น
        private Quaternion uprightWorldRotation = Quaternion.identity; // มุมโลกของพื้นตอนเริ่ม

        /// <summary>มุมแกว่งกว้างสุด (base + variation)</summary>
        public float MaxAmplitudeDegrees => baseAmplitudeDegrees + Mathf.Abs(amplitudeVariationDegrees); // มุมกว้างสุด

        /// <summary>มุมแกว่งแคบสุด (base - variation, ไม่ต่ำกว่า 0)</summary>
        public float MinAmplitudeDegrees => Mathf.Max(0f, baseAmplitudeDegrees - Mathf.Abs(amplitudeVariationDegrees)); // มุมแคบสุด

        /// <summary>มุมแกว่ง (องศา) ณ เวลา <paramref name="time"/> (บวกเฟสให้แล้ว)</summary>
        public float AngleAt(float time) // คำนวณมุม ณ เวลาที่กำหนด
        {
            float t = time + phaseSeconds; // เวลาหลังเลื่อนเฟส
            float amplitude = baseAmplitudeDegrees + amplitudeVariationDegrees * Mathf.Sin(t * 2f * Mathf.PI / amplitudePeriodSeconds); // มุมสูงสุดตอนนี้
            float wobble = Mathf.Min(wobbleRadians, MaxWobbleFraction * wobblePeriodSeconds / periodSeconds); // จำกัด wobble ให้ phase เดินหน้าเสมอ
            float phase = t * 2f * Mathf.PI / periodSeconds + wobble * Mathf.Sin(t * 2f * Mathf.PI / wobblePeriodSeconds); // เฟสที่เร่ง/ชะลอ
            return amplitude * Mathf.Sin(phase); // มุมแกว่งตอนนี้
        }

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            baseLocalRotation = transform.localRotation; // จำมุมเริ่ม
            if (keepUpright != null) uprightWorldRotation = keepUpright.rotation; // จำมุมพื้น
        }

        private void Update() // ทุกเฟรม
        {
            transform.localRotation = baseLocalRotation * Quaternion.AngleAxis(AngleAt(Time.time), swingAxis.normalized); // หมุนตามมุม
            if (keepUpright != null) keepUpright.rotation = uprightWorldRotation; // คืนพื้นให้ตั้งตรง
        }
    }
}
```

</details>

<details>
<summary><b>ObstacleUtility.cs</b> (19 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>ตัวช่วยเล็ก ๆ ที่สคริปต์สิ่งกีดขวางใช้ร่วมกัน</summary>
    internal static class ObstacleUtility // คลาสตัวช่วย
    {
        /// <summary>
        /// ใส่ Rigidbody แบบ kinematic ให้สิ่งกีดขวางที่ขยับ เพื่อให้ Unity ขยับ collider ได้ถูก
        /// แทนการสร้างโครงชนแบบ static ใหม่ทุกเฟรม
        /// </summary>
        internal static void EnsureKinematicBody(GameObject target) // ใส่ Rigidbody kinematic
        {
            if (!target.TryGetComponent(out Rigidbody body)) body = target.AddComponent<Rigidbody>(); // ไม่มีก็เพิ่มใหม่
            body.isKinematic = true; // ไม่ให้ฟิสิกส์ผลัก
            body.useGravity = false; // ไม่ตกตามแรงโน้มถ่วง
        }
    }
}
```

</details>

<details>
<summary><b>PendulumSwing.cs</b> (45 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// แกว่ง transform นี้ไปมารอบแกน local แบบลูกตุ้ม (มุม = amplitude * sin(เวลา)). ลูกที่ห้อยอยู่
    /// เป็นอันตราย (<see cref="KillVolume"/>) หรือที่เหยียบ (<see cref="RideableSurface"/>) ก็ได้.
    /// <c>keepUpright</c> กันที่เหยียบเอียงตามเชือก. ใช้เวลาจริงจึงไม่ขึ้นกับ frame rate. Implements: story-004.
    /// </summary>
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class PendulumSwing : MonoBehaviour // ลูกตุ้มแกว่ง
    {
        [SerializeField, Tooltip("Local axis the pendulum rotates around. (1,0,0) swings front-to-back along local Z; (0,0,1) swings left-to-right along local X.")] // แกนที่แกว่ง
        private Vector3 swingAxis = Vector3.right; // แกนหมุนของลูกตุ้ม

        [SerializeField, Range(0f, 80f), Tooltip("Peak angle from hanging straight down, degrees.")] // มุมสูงสุด
        private float amplitudeDegrees = 35f; // มุมแกว่งสูงสุด (องศา)

        [SerializeField, Min(0.1f), Tooltip("Seconds for one full swing (there and back).")] // คาบการแกว่ง
        private float periodSeconds = 3f; // วินาทีต่อรอบไป-กลับ

        [SerializeField, Tooltip("Time offset of the swing, seconds (half a period = the opposite phase).")] // เลื่อนเฟส
        private float phaseSeconds; // เลื่อนเวลาเริ่มแกว่ง

        [SerializeField, Tooltip("Child kept at its starting world rotation while the rope swings (a standable foothold). Optional.")] // ลูกที่ไม่ให้เอียง
        private Transform keepUpright; // ที่เหยียบที่ต้องตั้งตรงเสมอ

        private Quaternion baseLocalRotation; // มุมเริ่มต้น
        private Quaternion uprightWorldRotation = Quaternion.identity; // มุมโลกของที่เหยียบตอนเริ่ม

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            baseLocalRotation = transform.localRotation; // จำมุมเริ่มต้น
            if (keepUpright != null) uprightWorldRotation = keepUpright.rotation; // จำมุมที่เหยียบ
        }

        private void Update() // ทุกเฟรม
        {
            float angle = amplitudeDegrees * Mathf.Sin((Time.time + phaseSeconds) * (2f * Mathf.PI / periodSeconds)); // คำนวณมุมแกว่งตอนนี้
            transform.localRotation = baseLocalRotation * Quaternion.AngleAxis(angle, swingAxis.normalized); // หมุนตามมุม
            if (keepUpright != null) keepUpright.rotation = uprightWorldRotation; // คืนที่เหยียบให้ตั้งตรง
        }
    }
}
```

</details>

<details>
<summary><b>PlatformMover.cs</b> (35 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ขยับ transform ไปมา (คลื่น sine) รอบตำแหน่งเริ่ม: ท่อนไม้ลอย, ลิฟต์, หินลอย. ใส่
    /// <see cref="RideableSurface"/> ด้วยเพื่อพาผู้เล่นไป. ใช้เวลาจริงจึงเหมือนกันทุกรอบ. Implements: story-004.
    /// </summary>
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class PlatformMover : MonoBehaviour // แท่นเคลื่อนที่
    {
        [SerializeField, Tooltip("Peak offset from the start position, in the parent's space, metres.")] // ระยะไกลสุด
        private Vector3 travel = new Vector3(0f, 0.1f, 0f); // ระยะเคลื่อนที่สูงสุด

        [SerializeField, Min(0.1f), Tooltip("Seconds for one full back-and-forth cycle.")] // คาบการเคลื่อน
        private float periodSeconds = 2.5f; // วินาทีต่อรอบไป-กลับ

        [SerializeField, Tooltip("Time offset of the cycle, seconds (to desynchronise neighbours).")] // เลื่อนเฟส
        private float phaseSeconds; // เลื่อนเวลาไม่ให้พร้อมกับตัวข้าง ๆ

        private Vector3 homeLocalPosition; // ตำแหน่งเริ่มต้น

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            homeLocalPosition = transform.localPosition; // จำตำแหน่งเริ่ม
        }

        private void Update() // ทุกเฟรม
        {
            float wave = Mathf.Sin((Time.time + phaseSeconds) * (2f * Mathf.PI / periodSeconds)); // ค่าคลื่น -1 ถึง 1
            transform.localPosition = homeLocalPosition + travel * wave; // ย้ายตามคลื่น
        }
    }
}
```

</details>

<details>
<summary><b>RideableSurface.cs</b> (42 บรรทัด)</summary>

```csharp
using System; // ใช้ Action สำหรับ event
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ทำเครื่องหมายว่า collider นี้เป็นพื้นที่ขี่ได้. ขณะยืนอยู่ <see cref="PlayerController"/> จะพาผู้เล่นไปตาม
    /// การเคลื่อนที่/หมุนของ transform บวก <see cref="SurfaceVelocity"/>. สิ่งกีดขวางที่ตอบสนองต่อคนขี่
    /// ฟัง <see cref="RiderLanded"/> / <see cref="RiderLeft"/> หรือเช็ค <see cref="HasRider"/>. พื้นนิ่งธรรมดาไม่ต้องใช้.
    /// Implements: story-004 shared obstacle toolkit.
    /// </summary>
    public class RideableSurface : MonoBehaviour // พื้นที่ขี่ได้
    {
        /// <summary>ความเร็วลอยเพิ่ม (โลก, m/s) ให้คนขี่ นอกจากการพาตาม transform. ท่อนไม้กลิ้ง override ค่านี้</summary>
        public virtual Vector3 SurfaceVelocity => Vector3.zero; // ปกติไม่มีแรงลอย

        /// <summary>ตัวคูณความเร่งบนพื้น (1 = ปกติ, ต่ำกว่า 1 = ลื่น). พื้นน้ำแข็ง override ค่านี้</summary>
        public virtual float Traction => 1f; // ปกติยึดเกาะเต็มที่

        /// <summary>ผู้เล่นที่ยืนอยู่ตอนนี้ หรือ null</summary>
        public PlayerController Rider { get; private set; } // คนที่ยืนอยู่

        /// <summary>true ขณะผู้เล่นยืนอยู่บนพื้นนี้</summary>
        public bool HasRider => Rider != null; // มีคนยืนอยู่ไหม

        /// <summary>เกิดในเฟรมที่ผู้เล่นเริ่มยืนบนพื้นนี้</summary>
        public event Action<PlayerController> RiderLanded; // แจ้งว่ามีคนลงมา

        /// <summary>เกิดในเฟรมที่ผู้เล่นออกจากพื้นนี้ (กระโดด, ตก, เกิดใหม่)</summary>
        public event Action<PlayerController> RiderLeft; // แจ้งว่าคนออกไป

        /// <summary>เรียกโดย <see cref="PlayerController"/> เท่านั้น. ส่ง null เมื่อผู้เล่นออก</summary>
        internal void SetRider(PlayerController player) // ตั้งคนที่ยืนอยู่
        {
            if (player == Rider) return; // คนเดิมก็ไม่ต้องทำอะไร
            PlayerController previous = Rider; // จำคนเก่าไว้
            Rider = player; // ตั้งคนใหม่
            if (player != null) RiderLanded?.Invoke(player); // มีคนลงมา
            else RiderLeft?.Invoke(previous); // คนเก่าออกไป
        }
    }
}
```

</details>

<details>
<summary><b>RollingHazard.cs</b> (395 บรรทัด)</summary>

```csharp
using System.Collections.Generic; // ใช้ List
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// อันตรายที่กลิ้งตามเส้นทางซ้ำ ๆ (ทัมเบิลวีด, ก้อนหิมะ): เริ่มที่ตำแหน่งบ้าน กลิ้งไป <c>travel</c> ด้วย <c>speed</c>
    /// หายไป รอ แล้วเริ่มใหม่. ใส่ trigger collider และ <see cref="KillVolume"/> บนวัตถุเดียวกัน. collider/renderer ปิดตอนรอ.
    /// ใช้เวลาจริงจึงจังหวะเหมือนเดิม. ตัวเลือก: <c>stopAtBlockers</c> หยุดก่อนชนฉาก (หินกำบัง), <c>burstVisual</c>
    /// พ่นฝุ่นตอนจบ (และตอนเริ่ม), <c>deflectAtBlockers</c> กลิ้งหลบด้านข้างแล้วไปต่อ (เส้นทางซิกแซก ไม่เกิน <c>deflectLimit</c>).
    /// Implements: story-004 Desert 1, 2 (ทัมเบิลวีด) และ Glacier 1, 2 (ก้อนหิมะ).
    /// </summary>
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class RollingHazard : MonoBehaviour // อันตรายที่กลิ้ง
    {
        [SerializeField, Tooltip("Path from the home position, in the parent's space, metres. The hazard rolls along it.")] // เส้นทาง
        private Vector3 travel = new Vector3(0f, 0f, -15f); // ระยะทางที่กลิ้ง
        [SerializeField, Min(0.1f), Tooltip("Rolling speed, metres per second.")] // ความเร็ว
        private float speed = 5f; // ความเร็วกลิ้ง
        [SerializeField, Min(0f), Tooltip("Seconds it stays away after reaching the end, before it starts again.")] // เวลารอ
        private float restartDelaySeconds = 2f; // รอก่อนเริ่มใหม่
        [SerializeField, Tooltip("Time offset of the cycle, seconds (to space several hazards on one path).")] // เลื่อนเฟส
        private float phaseSeconds; // เลื่อนเวลา
        [SerializeField, Tooltip("Optional bent path: points relative to the home position, in the parent's space, rolled through in order (replaces travel; e.g. down a chute, across a pad, off its edge).")] // เส้นทางหักมุม
        private Vector3[] waypoints; // จุดผ่านแทน travel
        [SerializeField, Tooltip("Visual that rolls (optional).")] // โมเดลที่หมุน
        private Transform spinVisual; // โมเดลที่กลิ้ง
        [SerializeField, Tooltip("Local axis the visual rolls around: for travel toward -Z use (-1,0,0); toward +Z use (1,0,0).")] // แกนกลิ้ง
        private Vector3 spinAxis = new Vector3(-1f, 0f, 0f); // แกนหมุนของโมเดล
        [SerializeField, Min(0.05f), Tooltip("Radius of the rolling visual, metres (sets how fast it spins).")] // รัศมี
        private float rollRadius = 0.6f; // รัศมีโมเดล

        [Header("Blockers (optional)")] // หมวดสิ่งกีดขวาง
        [SerializeField, Tooltip("When on, the run ends where a sphere swept along the path first touches a solid (non-trigger) collider that is not the player, e.g. a cover boulder. Computed once at start.")] // หยุดที่สิ่งกีดขวาง
        private bool stopAtBlockers; // หยุดก่อนชนไหม
        [SerializeField, Min(0.05f), Tooltip("Radius of the swept sphere, metres. A little under the visual radius, so the sweep does not graze the ground the hazard rolls on.")] // รัศมีทรงกลมตรวจ
        private float blockerProbeRadius = 0.5f; // รัศมีที่ใช้ตรวจชน
        [SerializeField, Min(0f), Tooltip("The run ends this far (metres, along the path) before the touch point, so the visual never overlaps the blocker.")] // ระยะเว้น
        private float blockerGap = 0.15f; // หยุดก่อนจุดชน
        [SerializeField, Tooltip("With stopAtBlockers: instead of ending at a blocker, roll sideways round it (along deflectAxis) and carry on.")] // กลิ้งหลบ
        private bool deflectAtBlockers; // หลบแล้วไปต่อไหม
        [SerializeField, Tooltip("Sideways direction for deflecting, in the parent's space (across the slope).")] // ทิศหลบ
        private Vector3 deflectAxis = Vector3.right; // ทิศด้านข้างที่หลบ
        [SerializeField, Tooltip("Preferred deflect side along deflectAxis: +1 or -1 (the other side is used when this one is out of bounds or blocked).")] // ข้างที่ชอบ
        private float deflectPreferSign = 1f; // หลบข้างไหนก่อน
        [SerializeField, Min(0f), Tooltip("Deflecting never takes the hazard's centre further than this from the parent origin along deflectAxis, metres (keeps it on the slope).")] // ขอบเขตหลบ
        private float deflectLimit = 5f; // หลบได้ไกลสุด
        [SerializeField, Min(0f), Tooltip("The veer round a blocker starts this many times its sideways shift uphill of the blocker (bigger = gentler).")] // ความนุ่มของการเลี้ยว
        private float deflectBendRatio = 1.8f; // เริ่มเลี้ยวก่อนถึงเท่าไร
        [SerializeField, Min(0f), Tooltip("Corners of the deflected path are rounded off over up to this distance each side, metres.")] // รัศมีมุม
        private float deflectCornerRadius = 1.2f; // ปัดมุมกี่เมตร
        [SerializeField, Min(0), Tooltip("Most blockers one run can deflect around.")] // จำนวนหลบสูงสุด
        private int maxDeflections = 6; // หลบได้กี่ครั้งต่อรอบ
        [SerializeField, Tooltip("Normal of the ground it rolls on, in the parent's space (sets the roll axis on each leg of a deflected path).")] // normal พื้น
        private Vector3 groundNormal = Vector3.up; // ทิศตั้งฉากพื้น

        [Header("Burst (optional)")] // หมวดฝุ่นพ่น
        [SerializeField, Tooltip("A puff shown briefly where the run ends. Must NOT be a child of this object (it stays put while this one resets).")] // ฝุ่นตอนจบ
        private Transform burstVisual; // โมเดลฝุ่น
        [SerializeField, Min(0.05f), Tooltip("Seconds the puff stays visible, growing.")] // เวลาแสดงฝุ่น
        private float burstSeconds = 0.35f; // ฝุ่นอยู่กี่วินาที
        [SerializeField, Tooltip("Also show the puff where each run starts (the hazard appears out of it).")] // ฝุ่นตอนเริ่ม
        private bool burstAtStart; // แสดงฝุ่นตอนเริ่มด้วยไหม

        private Vector3 homeLocalPosition; // ตำแหน่งบ้าน
        private Quaternion baseSpinRotation = Quaternion.identity; // มุมเริ่มของโมเดล
        private Collider[] colliders; // collider ทั้งหมด
        private Renderer[] renderers; // Renderer ทั้งหมด
        private Renderer[] burstRenderers; // Renderer ของฝุ่น
        private Vector3 burstBaseScale = Vector3.one; // สเกลเดิมของฝุ่น
        private bool burstShown = true; // ฝุ่นแสดงอยู่ไหม
        private bool active = true; // กำลังกลิ้งอยู่ไหม
        private float runLength; // ความยาวรอบการกลิ้ง
        private const int CornerSamples = 6; // จำนวนจุดต่อมุมโค้ง
        private const float BendSweepMargin = 0.2f; // ความกว้างเพิ่มตอนตรวจทางเลี้ยว
        private Vector3[] pathPoints; // จุดของเส้นทาง (พิกัด parent)
        private float[] pathDistances; // ระยะสะสมที่แต่ละจุด
        private Quaternion spinRotation = Quaternion.identity; // มุมหมุนสะสมบนเส้นทางหักมุม
        private float lastDistance; // ระยะในเฟรมก่อน

        /// <summary>ความยาวหนึ่งรอบ (เมตร, พิกัด parent) สั้นกว่า <c>travel</c> เมื่อถูกขวาง</summary>
        public float RunLength => runLength; // ความยาวรอบ

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            homeLocalPosition = transform.localPosition; // จำตำแหน่งบ้าน
            if (spinVisual != null) baseSpinRotation = spinVisual.localRotation; // จำมุมโมเดล
            colliders = GetComponentsInChildren<Collider>(true); // เก็บ collider
            renderers = GetComponentsInChildren<Renderer>(true); // เก็บ Renderer
            runLength = travel.magnitude; // ความยาวเริ่มต้น

            if (burstVisual != null) // มีฝุ่น
            {
                burstRenderers = burstVisual.GetComponentsInChildren<Renderer>(true); // เก็บ Renderer ฝุ่น
                burstBaseScale = burstVisual.localScale; // จำสเกลฝุ่น
                SetBurstShown(false); // ซ่อนฝุ่น
            }
        }

        private void Start() // สร้างเส้นทางครั้งเดียว
        {
            if (waypoints != null && waypoints.Length > 0) // ใช้จุดผ่าน
            {
                var points = new List<Vector3> { homeLocalPosition }; // เริ่มที่บ้าน
                foreach (Vector3 w in waypoints) points.Add(homeLocalPosition + w); // เพิ่มทุกจุดผ่าน
                SetPath(points); // ตั้งเส้นทาง
            }
            else if (stopAtBlockers && deflectAtBlockers) BuildDeflectedPath(); // สร้างเส้นทางซิกแซก
            else // เส้นตรง
            {
                if (stopAtBlockers) runLength = MeasureRunToBlocker(); // ตัดสั้นที่สิ่งกีดขวาง
                SetPath(new List<Vector3> { homeLocalPosition, homeLocalPosition + travel.normalized * runLength }); // เส้นตรงสองจุด
            }
        }

        private void SetPath(List<Vector3> points) // ตั้งเส้นทางและระยะสะสม
        {
            pathPoints = points.ToArray(); // เก็บจุด
            pathDistances = new float[pathPoints.Length]; // เตรียมระยะสะสม
            for (int i = 1; i < pathPoints.Length; i++) pathDistances[i] = pathDistances[i - 1] + Vector3.Distance(pathPoints[i - 1], pathPoints[i]); // บวกระยะแต่ละช่วง
            runLength = pathDistances[pathDistances.Length - 1]; // ความยาวทั้งหมด
        }

        /// <summary>
        /// สร้างเส้นทางซิกแซก: ลงตาม <c>travel</c> จนเจอสิ่งกีดขวาง หลบด้านข้างจนพ้น แล้วลงต่อ; ทำซ้ำทุกสิ่งกีดขวาง.
        /// ถ้าหลบไม่ได้ทั้งสองข้างจะจบที่สิ่งกีดขวางนั้น.
        /// </summary>
        private void BuildDeflectedPath() // สร้างเส้นทางหลบ
        {
            var points = new List<Vector3> { homeLocalPosition }; // เริ่มที่บ้าน
            Vector3 down = travel.normalized; // ทิศลงเนิน
            float remaining = travel.magnitude; // ระยะที่เหลือ
            Vector3 p = homeLocalPosition; // ตำแหน่งปัจจุบัน
            Physics.SyncTransforms(); // ให้ฟิสิกส์ตรงกับฉาก
            for (int i = 0; remaining > 0.01f; i++) // วนจนหมดระยะ
            {
                if (!Sweep(p, down, remaining, out float hitDistance, out Collider blocker)) // ไม่มีอะไรขวาง
                {
                    p += down * remaining; // ไปจนสุด
                    points.Add(p); // เพิ่มจุดสุดท้าย
                    break; // จบ
                }
                float advance = Mathf.Max(0f, hitDistance - blockerGap); // เดินได้ถึงก่อนชน
                Vector3 face = p + down * advance; // จุดหน้าสิ่งกีดขวาง
                remaining -= advance; // ลดระยะที่เหลือ
                if (i >= maxDeflections || !TryDeflect(face, blocker, out Vector3 shifted)) // หลบไม่ได้
                {
                    points.Add(face); // จบที่หน้าสิ่งกีดขวาง
                    break; // จบ
                }
                float bend = Mathf.Min(advance, Vector3.Distance(face, shifted) * deflectBendRatio); // เริ่มเลี้ยวก่อนถึง (ดูเหมือนถูกผลัก)
                for (int tries = 0; tries < 4 && bend > 0.01f; tries++) // ลดทางโค้งถ้าชนสิ่งอื่น
                {
                    Vector3 bendStart = face - down * bend; // จุดเริ่มเลี้ยว
                    Vector3 diagonal = shifted - bendStart; // ทางเฉียง
                    if (!SweepBlocked(bendStart, diagonal.normalized, diagonal.magnitude, blockerProbeRadius + BendSweepMargin)) break; // ทางโล่งก็ใช้ได้
                    bend = tries < 2 ? bend * 0.5f : 0f; // ลดครึ่งหรือเลิกโค้ง
                }
                if (bend > 0.01f && advance - bend > 0.01f) points.Add(face - down * bend); // เพิ่มจุดเริ่มเลี้ยว
                else points.Add(face); // เลี้ยวหักที่หน้าสิ่งกีดขวาง
                p = shifted; // ย้ายไปด้านข้าง
                points.Add(p); // เพิ่มจุดหลบ
            }
            SetPath(RoundCorners(points)); // ปัดมุมแล้วตั้งเส้นทาง
        }

        private Vector3 ToWorldVector(Vector3 parentLocal) => transform.parent != null ? transform.parent.TransformVector(parentLocal) : parentLocal; // แปลงเวกเตอร์จาก parent เป็นโลก

        private bool IsIgnored(Collider other) => other.transform.IsChildOf(transform) || other is CharacterController || other.GetComponentInParent<PlayerController>() != null; // ไม่นับตัวเองและผู้เล่น

        /// <summary>true เมื่อทรงกลมรัศมี <paramref name="radius"/> ที่กวาดจากจุด (พิกัด parent) ชน collider ทึบที่ไม่ใช่ตัวเอง ผู้เล่น หรือพื้นที่เริ่ม</summary>
        private bool SweepBlocked(Vector3 fromLocal, Vector3 dirLocal, float lengthLocal, float radius) // ตรวจว่าทางถูกขวางไหม
        {
            Vector3 origin = ToWorld(fromLocal); // จุดเริ่มในโลก
            Vector3 worldTravel = ToWorldVector(dirLocal * lengthLocal); // ระยะในโลก
            float worldLength = worldTravel.magnitude; // ความยาวในโลก
            if (worldLength < 0.0001f) return false; // สั้นมากก็ไม่ขวาง
            Collider ground = Physics.Raycast(origin, Vector3.down, out RaycastHit below, radius * 3f, // พื้นใต้จุดเริ่มไม่นับ
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) ? below.collider : null; // collider พื้น
            foreach (RaycastHit hit in Physics.SphereCastAll(origin, radius, worldTravel / worldLength, worldLength, // กวาดทรงกลม
                         Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) // ไม่นับ trigger
            {
                Collider other = hit.collider; // collider ที่โดน
                if (other == null || other == ground || IsIgnored(other)) continue; // ข้ามพื้น ตัวเอง และผู้เล่น
                return true; // มีสิ่งขวาง
            }
            return false; // ทางโล่ง
        }

        /// <summary>แทนมุมด้านในของเส้นทางด้วยเส้นโค้งสั้น (quadratic, ไม่เกิน deflectCornerRadius แต่ละข้าง)</summary>
        private List<Vector3> RoundCorners(List<Vector3> points) // ปัดมุมเส้นทาง
        {
            if (points.Count < 3 || deflectCornerRadius <= 0f) return points; // ไม่มีมุมหรือไม่ปัดก็คืนเดิม
            var rounded = new List<Vector3> { points[0] }; // เริ่มที่จุดแรก
            for (int i = 1; i < points.Count - 1; i++) // วนทุกมุมด้านใน
            {
                Vector3 inLeg = points[i] - points[i - 1]; // ช่วงขาเข้า
                Vector3 outLeg = points[i + 1] - points[i]; // ช่วงขาออก
                float r = Mathf.Min(deflectCornerRadius, 0.45f * Mathf.Min(inLeg.magnitude, outLeg.magnitude)); // รัศมีที่ใช้ได้
                if (r < 0.01f) // สั้นเกินปัด
                {
                    rounded.Add(points[i]); // ใช้มุมเดิม
                    continue; // ไปมุมถัดไป
                }
                Vector3 a = points[i] - inLeg.normalized * r; // จุดเริ่มโค้ง
                Vector3 b = points[i] + outLeg.normalized * r; // จุดจบโค้ง
                for (int k = 0; k <= CornerSamples; k++) // สุ่มจุดบนโค้ง
                {
                    float t = k / (float)CornerSamples; // สัดส่วนบนโค้ง
                    rounded.Add((1f - t) * (1f - t) * a + 2f * (1f - t) * t * points[i] + t * t * b); // จุดบนเส้นโค้ง quadratic
                }
            }
            rounded.Add(points[points.Count - 1]); // ปิดด้วยจุดสุดท้าย
            return rounded; // ส่งเส้นทางที่ปัดแล้ว
        }

        /// <summary>หาจุดด้านข้างที่โล่งข้าง <paramref name="blocker"/> ลองข้างที่ชอบก่อน</summary>
        private bool TryDeflect(Vector3 from, Collider blocker, out Vector3 shifted) // หาจุดหลบ
        {
            Vector3 side = deflectAxis.sqrMagnitude > 0.0001f ? deflectAxis.normalized : Vector3.right; // ทิศด้านข้าง
            Transform parent = transform.parent; // parent ของวัตถุ
            Bounds b = blocker.bounds; // ขอบเขตสิ่งกีดขวาง
            Vector3 sideWorld = parent != null ? parent.TransformDirection(side) : side; // ทิศด้านข้างในโลก
            float centre = Vector3.Dot(b.center, sideWorld); // กึ่งกลางสิ่งกีดขวางตามแกนข้าง
            float half = Mathf.Abs(b.extents.x * sideWorld.x) + Mathf.Abs(b.extents.y * sideWorld.y) + Mathf.Abs(b.extents.z * sideWorld.z); // ครึ่งความกว้างตามแกนข้าง
            float here = Vector3.Dot(ToWorld(from), sideWorld); // ตำแหน่งเราตามแกนข้าง
            float clearance = blockerProbeRadius + blockerGap + 0.35f; // ระยะเผื่อไม่ให้มุมโค้งเฉี่ยว

            float first = deflectPreferSign >= 0f ? 1f : -1f; // ข้างที่ลองก่อน
            foreach (float sign in new[] { first, -first }) // ลองทั้งสองข้าง
            {
                float shift = sign > 0f ? (centre + half + clearance) - here : here - (centre - half - clearance); // ต้องเลื่อนเท่าไร
                if (shift <= 0f) shift = 0.01f; // พ้นอยู่แล้วก็เลื่อนนิดเดียว
                Vector3 candidate = from + side * (sign * shift); // จุดที่จะไป
                if (Mathf.Abs(Vector3.Dot(candidate, side)) > deflectLimit) continue; // ออกนอกเนินก็ข้าม
                if (Sweep(from, side * sign, shift, out _, out _)) continue; // ทางข้างถูกขวางก็ข้าม
                shifted = candidate; // ได้จุดหลบ
                return true; // หลบได้
            }
            shifted = from; // หลบไม่ได้
            return false; // ล้มเหลว
        }

        /// <summary>กวาดทรงกลมในพิกัด parent; true เมื่อมี collider ทึบ (ไม่ใช่ตัวเองหรือผู้เล่น) ขวางอยู่</summary>
        private bool Sweep(Vector3 fromLocal, Vector3 dirLocal, float lengthLocal, out float hitDistanceLocal, out Collider blocker) // กวาดหาสิ่งกีดขวางที่ใกล้สุด
        {
            hitDistanceLocal = lengthLocal; // ค่าเริ่มต้นคือไม่ชน
            blocker = null; // ยังไม่เจอ
            Vector3 origin = ToWorld(fromLocal); // จุดเริ่มในโลก
            Vector3 worldTravel = ToWorldVector(dirLocal * lengthLocal); // ระยะในโลก
            float worldLength = worldTravel.magnitude; // ความยาวในโลก
            if (worldLength < 0.0001f) return false; // สั้นมากก็ไม่ชน
            float toLocal = lengthLocal / worldLength; // ตัวแปลงระยะโลกเป็น local

            RaycastHit[] hits = Physics.SphereCastAll(origin, blockerProbeRadius, worldTravel / worldLength, worldLength, // กวาดทรงกลม
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore); // ไม่นับ trigger
            float nearest = float.MaxValue; // ระยะชนที่ใกล้สุด
            foreach (RaycastHit hit in hits) // วนทุกการชน
            {
                Collider other = hit.collider; // collider ที่โดน
                if (other == null || hit.distance <= 0f || IsIgnored(other)) continue; // ข้ามที่ซ้อนตอนเริ่ม ตัวเอง และผู้เล่น
                if (hit.distance < nearest) // ใกล้กว่าเดิม
                {
                    nearest = hit.distance; // จำระยะ
                    blocker = other; // จำสิ่งกีดขวาง
                }
            }
            if (blocker == null) return false; // ไม่เจออะไร
            hitDistanceLocal = nearest * toLocal; // ระยะชนในพิกัด local
            return true; // เจอสิ่งกีดขวาง
        }

        /// <summary>ตำแหน่งบนเส้นทาง (พิกัด parent) และทิศของช่วงที่อยู่</summary>
        private Vector3 PointAt(float distance, out Vector3 legDirection) // หาตำแหน่งจากระยะ
        {
            for (int i = 1; i < pathPoints.Length; i++) // วนทุกช่วง
            {
                if (distance <= pathDistances[i] || i == pathPoints.Length - 1) // อยู่ในช่วงนี้ (หรือช่วงสุดท้าย)
                {
                    float legLength = pathDistances[i] - pathDistances[i - 1]; // ความยาวช่วง
                    legDirection = legLength > 0.0001f ? (pathPoints[i] - pathPoints[i - 1]) / legLength : travel.normalized; // ทิศของช่วง
                    float f = legLength > 0.0001f ? Mathf.Clamp01((distance - pathDistances[i - 1]) / legLength) : 1f; // สัดส่วนในช่วง
                    return Vector3.Lerp(pathPoints[i - 1], pathPoints[i], f); // ตำแหน่งในช่วง
                }
            }
            legDirection = travel.normalized; // มีจุดเดียว: ใช้ทิศ travel
            return pathPoints[0]; // อยู่ที่จุดแรก
        }

        /// <summary>กวาดทรงกลมจากบ้านตามเส้นทาง คืนความยาวรอบ (พิกัด parent) ถึง collider ทึบแรก ลบ <c>blockerGap</c></summary>
        private float MeasureRunToBlocker() // วัดระยะถึงสิ่งกีดขวาง
        {
            float localLength = travel.magnitude; // ความยาว local
            if (localLength < 0.0001f) return 0f; // ไม่มีทางก็ศูนย์

            Physics.SyncTransforms(); // ให้ฟิสิกส์ตรงกับฉาก
            Vector3 origin = ToWorld(homeLocalPosition); // จุดเริ่มในโลก
            Vector3 worldTravel = ToWorldVector(travel); // เส้นทางในโลก
            float worldLength = worldTravel.magnitude; // ความยาวในโลก
            if (worldLength < 0.0001f) return localLength; // สั้นมากก็ใช้ความยาวเดิม

            RaycastHit[] hits = Physics.SphereCastAll(origin, blockerProbeRadius, worldTravel / worldLength, worldLength, // กวาดทรงกลม
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore); // ไม่นับ trigger
            float nearest = worldLength; // ระยะชนใกล้สุด
            foreach (RaycastHit hit in hits) // วนทุกการชน
            {
                Collider other = hit.collider; // collider ที่โดน
                if (other == null || hit.distance <= 0f || IsIgnored(other)) continue; // ข้ามที่ซ้อนตอนเริ่ม ตัวเอง และผู้เล่น
                if (hit.distance < nearest) nearest = hit.distance; // จำระยะที่ใกล้กว่า
            }

            float worldRun = Mathf.Clamp(nearest - blockerGap, 0f, worldLength); // ระยะกลิ้งในโลก
            return worldRun * (localLength / worldLength); // แปลงกลับเป็น local
        }

        private void Update() // ทุกเฟรม
        {
            float runSeconds = runLength / speed; // เวลาที่กลิ้ง
            float cycle = runSeconds + restartDelaySeconds; // เวลาทั้งรอบ
            if (cycle <= 0.0001f) return; // รอบสั้นเกินก็ข้าม
            float t = Mathf.Repeat(Time.time + phaseSeconds, cycle); // เวลาในรอบ
            bool running = t < runSeconds; // กำลังกลิ้งไหม

            if (running != active) // สถานะเปลี่ยน
            {
                SetActive(running); // เปิด/ปิด collider และ Renderer
                spinRotation = Quaternion.identity; // รีเซ็ตมุมหมุน
                lastDistance = 0f; // รีเซ็ตระยะ
            }
            UpdateBurst(t, runSeconds); // อัปเดตฝุ่น
            if (!running) return; // รออยู่ก็จบ

            float distance = t * speed; // ระยะที่กลิ้งมา
            transform.localPosition = PointAt(distance, out Vector3 leg); // ย้ายไปตามเส้นทาง
            if (spinVisual == null) return; // ไม่มีโมเดลก็จบ
            if (!deflectAtBlockers && (waypoints == null || waypoints.Length == 0)) // เส้นตรง: หมุนตามระยะ
            {
                spinVisual.localRotation = baseSpinRotation * Quaternion.AngleAxis(distance / rollRadius * Mathf.Rad2Deg, spinAxis.normalized); // หมุนรอบแกนเดียว
            }
            else // เส้นทางหักมุม: หมุนรอบ (normal พื้น x ทิศช่วง) ทีละขั้น
            {
                Vector3 axis = Vector3.Cross(groundNormal.normalized, leg); // แกนหมุนของช่วงนี้
                if (axis.sqrMagnitude < 0.0001f) axis = spinAxis; // แกนเป็นศูนย์ใช้แกนสำรอง
                float step = Mathf.Max(0f, distance - lastDistance); // ระยะที่เพิ่มในเฟรมนี้
                lastDistance = distance; // จำระยะ
                spinRotation = Quaternion.AngleAxis(step / rollRadius * Mathf.Rad2Deg, axis.normalized) * spinRotation; // สะสมการหมุน
                spinVisual.localRotation = spinRotation * baseSpinRotation; // ตั้งมุมโมเดล
            }
        }

        /// <summary>แสดงฝุ่น (ขยายขึ้น) หลังจบรอบ และหลังเริ่มรอบถ้าเปิดไว้</summary>
        private void UpdateBurst(float t, float runSeconds) // อัปเดตฝุ่น
        {
            if (burstVisual == null) return; // ไม่มีฝุ่นก็ข้าม
            float sinceEnd = t - runSeconds; // เวลาตั้งแต่จบรอบ
            bool atEnd = sinceEnd >= 0f && sinceEnd < burstSeconds; // อยู่ช่วงฝุ่นตอนจบ
            bool atStart = burstAtStart && !atEnd && t < burstSeconds; // อยู่ช่วงฝุ่นตอนเริ่ม
            bool show = atEnd || atStart; // ต้องแสดงไหม
            if (show != burstShown) SetBurstShown(show); // เปลี่ยนการแสดง
            if (!show) return; // ไม่แสดงก็จบ

            float f = Mathf.Clamp01((atEnd ? sinceEnd : t) / burstSeconds); // ความคืบหน้าของฝุ่น
            Vector3 local = atEnd ? pathPoints[pathPoints.Length - 1] : homeLocalPosition; // ตำแหน่งฝุ่น
            burstVisual.position = ToWorld(local); // วางฝุ่น
            burstVisual.localScale = burstBaseScale * Mathf.Lerp(0.5f, 1.3f, f); // ขยายฝุ่น
        }

        private Vector3 ToWorld(Vector3 parentLocal) => transform.parent != null ? transform.parent.TransformPoint(parentLocal) : parentLocal; // แปลงจุดจาก parent เป็นโลก

        private void SetBurstShown(bool on) // แสดง/ซ่อนฝุ่น
        {
            burstShown = on; // จำสถานะ
            if (burstRenderers == null) return; // ไม่มี Renderer ก็จบ
            foreach (Renderer r in burstRenderers) // วนทุก Renderer
            {
                if (r != null) r.enabled = on; // เปิด/ปิด
            }
        }

        private void SetActive(bool on) // เปิด/ปิดอันตราย
        {
            active = on; // จำสถานะ
            foreach (Collider c in colliders) // วนทุก collider
            {
                if (c != null) c.enabled = on; // เปิด/ปิด collider
            }
            foreach (Renderer r in renderers) // วนทุก Renderer
            {
                if (r != null) r.enabled = on; // เปิด/ปิดการแสดงผล
            }
            if (!on) transform.localPosition = homeLocalPosition; // ซ่อนแล้วกลับบ้าน
        }
    }
}
```

</details>

<details>
<summary><b>RollingSurface.cs</b> (54 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ท่อนไม้กลิ้ง: แท่นอยู่กับที่แต่ผิวไหล ผลักคนขี่ไปมาตาม <c>driveDirection</c> (ความเร็วเป็นคลื่น sine).
    /// โมเดลทรงกระบอกหมุนตาม; ผู้เล่นต้องเดินสวนเพื่ออยู่ด้านบน. collider เป็นกล่องแบนด้านบน
    /// มีแค่ <c>rollVisual</c> ที่หมุน. Implements: story-004 Rainforest 2.
    /// </summary>
    public sealed class RollingSurface : RideableSurface // ท่อนไม้กลิ้ง
    {
        [SerializeField, Tooltip("Local direction the top of the log moves when the speed is positive. Must be perpendicular to the roll axis.")] // ทิศที่ผิวเคลื่อน
        private Vector3 driveDirection = Vector3.forward; // ทิศผิวด้านบนไหล

        [SerializeField, Min(0f), Tooltip("Peak speed of the surface, metres per second (the player's own run speed is 6).")] // ความเร็วสูงสุด
        private float peakSurfaceSpeed = 2.5f; // ความเร็วผิวสูงสุด

        [SerializeField, Min(0.1f), Tooltip("Seconds for the surface to go one way and back.")] // คาบ
        private float periodSeconds = 4f; // วินาทีต่อรอบไป-กลับ

        [SerializeField, Tooltip("Time offset of the cycle, seconds.")] // เลื่อนเฟส
        private float phaseSeconds; // เลื่อนเวลา

        [SerializeField, Tooltip("Visual rolled around rollAxis to match the surface speed. Optional.")] // โมเดลที่หมุน
        private Transform rollVisual; // โมเดลท่อนไม้

        [SerializeField, Tooltip("Local axis the visual rolls around. With driveDirection = +Z this should be +X (top of the log moves toward +Z for positive angles).")] // แกนหมุนโมเดล
        private Vector3 rollAxis = Vector3.right; // แกนที่โมเดลกลิ้ง

        [SerializeField, Min(0.05f), Tooltip("Radius of the rolling visual, metres (sets how fast it appears to spin).")] // รัศมีโมเดล
        private float rollRadius = 0.9f; // รัศมีท่อนไม้

        private Quaternion baseVisualRotation = Quaternion.identity; // มุมเริ่มของโมเดล

        /// <inheritdoc />
        public override Vector3 SurfaceVelocity => transform.TransformDirection(driveDirection).normalized * CurrentSpeed; // ความเร็วผิวในโลก

        private float Omega => 2f * Mathf.PI / periodSeconds; // ความถี่เชิงมุม

        private float CurrentSpeed => peakSurfaceSpeed * Mathf.Sin((Time.time + phaseSeconds) * Omega); // ความเร็วผิวตอนนี้

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            if (rollVisual != null) baseVisualRotation = rollVisual.localRotation; // จำมุมโมเดล
        }

        private void Update() // ทุกเฟรม
        {
            if (rollVisual == null) return; // ไม่มีโมเดลก็ข้าม
            float angleRadians = -peakSurfaceSpeed / (rollRadius * Omega) * Mathf.Cos((Time.time + phaseSeconds) * Omega); // อินทิกรัลความเร็ว/รัศมี จึงไม่หลุดจังหวะ
            rollVisual.localRotation = baseVisualRotation * Quaternion.AngleAxis(angleRadians * Mathf.Rad2Deg, rollAxis.normalized); // หมุนโมเดลตาม
        }
    }
}
```

</details>

<details>
<summary><b>ShardPickup.cs</b> (61 บรรทัด)</summary>

```csharp
using System; // ใช้ Action สำหรับ event
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// Shard สีม่วงที่ซ่อนอยู่ในทางลับของด่าน. แตะแล้วนับว่าเก็บ ซ่อนตัว และเรียก <see cref="Collected"/>.
    /// GameLoopController บันทึกลง ShopSession ของรอบนั้น. Implements: story-004 (หนึ่ง Shard ต่อแผนที่).
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class ShardPickup : MonoBehaviour // ของสะสม Shard
    {
        [SerializeField, Tooltip("Which map this shard belongs to (map id, for example rainforest). Used by story 006.")] // แผนที่ของ shard
        private string mapId = ""; // id แผนที่

        [SerializeField, Tooltip("Visual that spins and bobs; hidden when collected. Optional.")] // โมเดลที่หมุน
        private Transform visual; // โมเดล shard

        [SerializeField, Min(0f), Tooltip("Spin speed, degrees per second.")] // ความเร็วหมุน
        private float spinDegreesPerSecond = 90f; // องศาต่อวินาที

        [SerializeField, Min(0f), Tooltip("Peak bobbing height, metres.")] // ความสูงลอยขึ้นลง
        private float bobHeight = 0.15f; // ระยะลอยขึ้นลง

        [SerializeField, Min(0.1f), Tooltip("Seconds for one bob cycle.")] // คาบการลอย
        private float bobPeriodSeconds = 2f; // วินาทีต่อรอบลอย

        private Vector3 visualHomeLocalPosition; // ตำแหน่งเริ่มของโมเดล

        /// <summary>เกิดครั้งเดียวเมื่อผู้เล่นแตะ shard</summary>
        public event Action<ShardPickup> Collected; // แจ้งว่าเก็บแล้ว

        /// <summary>true หลังผู้เล่นแตะในรอบนี้</summary>
        public bool IsCollected { get; private set; } // เก็บแล้วหรือยัง

        /// <summary>id แผนที่ของ shard นี้</summary>
        public string MapId => mapId; // ส่ง id แผนที่ออกไป

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            if (visual != null) visualHomeLocalPosition = visual.localPosition; // จำตำแหน่งโมเดล
        }

        private void Update() // ทุกเฟรม
        {
            if (IsCollected || visual == null) return; // เก็บแล้วหรือไม่มีโมเดลก็ข้าม
            visual.Rotate(0f, spinDegreesPerSecond * Time.deltaTime, 0f, Space.Self); // หมุนโมเดล
            float bob = Mathf.Sin(Time.time * (2f * Mathf.PI / bobPeriodSeconds)) * bobHeight; // ระยะลอยตอนนี้
            visual.localPosition = visualHomeLocalPosition + new Vector3(0f, bob, 0f); // ขยับขึ้นลง
        }

        private void OnTriggerEnter(Collider other) // มีอะไรเข้ามา
        {
            if (IsCollected || other.GetComponentInParent<PlayerController>() == null) return; // เก็บแล้วหรือไม่ใช่ผู้เล่นก็ข้าม
            IsCollected = true; // บันทึกว่าเก็บแล้ว
            if (visual != null) visual.gameObject.SetActive(false); // ซ่อนโมเดล
            GetComponent<Collider>().enabled = false; // ปิด trigger
            Collected?.Invoke(this); // แจ้งว่าเก็บได้
        }
    }
}
```

</details>

<details>
<summary><b>SinkingPlatform.cs</b> (44 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// แท่นที่ค่อย ๆ จมขณะผู้เล่นยืน และลอยกลับเมื่อออก. ยืนนานไปจะจมลงทรายดูด (kill slab) แล้วเกิดใหม่.
    /// ต้องมี <see cref="RideableSurface"/> บนวัตถุเดียวกัน. Implements: story-004 Desert 2.
    /// </summary>
    [RequireComponent(typeof(RideableSurface))] // ต้องมีพื้นที่ขี่ได้
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class SinkingPlatform : MonoBehaviour // แท่นจม
    {
        [SerializeField, Min(0f), Tooltip("Sinking speed while the player stands on it, metres per second.")] // ความเร็วจม
        private float sinkSpeed = 0.7f; // จมเร็วแค่ไหน

        [SerializeField, Min(0f), Tooltip("Rising speed after the player leaves, metres per second.")] // ความเร็วลอยกลับ
        private float riseSpeed = 0.9f; // ลอยกลับเร็วแค่ไหน

        [SerializeField, Min(0f), Tooltip("Deepest it can sink below its start position, metres. Make it deeper than the platform's height above the surface.")] // ความลึกสูงสุด
        private float maxDepth = 4f; // จมได้ลึกสุด

        private RideableSurface surface; // พื้นที่ผู้เล่นยืน
        private Vector3 homeLocalPosition; // ตำแหน่งเริ่มต้น
        private float depth; // จมไปแล้วกี่เมตร

        /// <summary>ระยะที่จมลงจากตำแหน่งเริ่ม (เมตร)</summary>
        public float Depth => depth; // ความลึกตอนนี้

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            surface = GetComponent<RideableSurface>(); // เก็บพื้นผิว
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            homeLocalPosition = transform.localPosition; // จำตำแหน่งเริ่ม
        }

        private void Update() // ทุกเฟรม
        {
            float dt = Time.deltaTime; // เวลาของเฟรมนี้
            if (surface.HasRider) depth = Mathf.Min(maxDepth, depth + sinkSpeed * dt); // มีคนยืนก็จมลง
            else depth = Mathf.Max(0f, depth - riseSpeed * dt); // ไม่มีคนก็ลอยกลับ
            transform.localPosition = homeLocalPosition + Vector3.down * depth; // ย้ายตามความลึก
        }
    }
}
```

</details>

<details>
<summary><b>Spinner.cs</b> (31 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// หมุน transform ด้วยความเร็วคงที่รอบแกน local: หินลอยหมุนช้า (มี <see cref="RideableSurface"/>)
    /// หรือใบพัดที่มี <see cref="KillVolume"/>. ใช้เวลาจริงจึงไม่ขึ้นกับ frame rate. Implements: story-004 Valley 1, 2.
    /// </summary>
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class Spinner : MonoBehaviour // ตัวหมุน
    {
        [SerializeField, Tooltip("Local axis to rotate around.")] // แกนหมุน
        private Vector3 axis = Vector3.up; // แกน local ที่หมุนรอบ

        [SerializeField, Tooltip("Rotation speed, degrees per second (negative = the other way).")] // ความเร็วหมุน
        private float degreesPerSecond = 15f; // องศาต่อวินาที

        [SerializeField, Tooltip("Angle at time zero, degrees (offsets neighbouring spinners from each other).")] // มุมเริ่ม
        private float phaseDegrees; // มุมเริ่มต้น

        private Quaternion baseLocalRotation; // มุมเริ่มต้นของวัตถุ

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            baseLocalRotation = transform.localRotation; // จำมุมเริ่ม
        }

        private void Update() => transform.localRotation = baseLocalRotation * Quaternion.AngleAxis(phaseDegrees + degreesPerSecond * Time.time, axis.normalized); // หมุนตามเวลา
    }
}
```

</details>

<details>
<summary><b>StreakDrift.cs</b> (65 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// เลื่อนลูก ๆ (เส้นขาวบาง) ไปตามทิศ local แล้ววนกลับ ให้ดูเหมือนมีลมผ่าน. ซ่อน/แสดงได้ด้วย
    /// <see cref="SetVisible"/>; <see cref="WindGust"/> แสดงเฉพาะตอนลมพัด. Implements: story-004 Valley.
    /// </summary>
    public sealed class StreakDrift : MonoBehaviour // เส้นลมที่ไหล
    {
        [SerializeField, Tooltip("Local direction the streaks travel.")] // ทิศเส้นลม
        private Vector3 localDirection = Vector3.right; // ทิศที่เส้นลมไหล

        [SerializeField, Min(0f), Tooltip("Travel speed, metres per second.")] // ความเร็ว
        private float speed = 12f; // ความเร็วเส้นลม

        [SerializeField, Min(0.1f), Tooltip("Length of the loop, metres: a streak that travels this far wraps back to the start.")] // ความยาวรอบ
        private float loopLength = 12f; // ระยะก่อนวนกลับ

        private Transform[] items; // เส้นลมแต่ละเส้น
        private Vector3[] homes; // ตำแหน่งเริ่มของแต่ละเส้น
        private float[] offsets; // ระยะเหลื่อมของแต่ละเส้น
        private Renderer[] renderers; // Renderer ทั้งหมดที่ใช้ซ่อน/แสดง
        private bool visible = true; // ตอนนี้แสดงอยู่ไหม

        /// <summary>แสดงหรือซ่อนเส้นลมทั้งหมด</summary>
        public void SetVisible(bool value) // ตั้งการมองเห็น
        {
            if (visible == value) return; // ค่าเดิมก็ข้าม
            visible = value; // จำค่าใหม่
            if (renderers == null) return; // ยังไม่ได้ Awake ก็ข้าม
            foreach (Renderer r in renderers) // วนทุก Renderer
            {
                if (r != null) r.enabled = value; // เปิด/ปิดการแสดงผล
            }
        }

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            int count = transform.childCount; // จำนวนเส้นลม
            items = new Transform[count]; // เตรียมอาร์เรย์
            homes = new Vector3[count]; // เตรียมอาร์เรย์ตำแหน่ง
            offsets = new float[count]; // เตรียมอาร์เรย์ระยะเหลื่อม
            for (int i = 0; i < count; i++) // วนลูกทุกตัว
            {
                items[i] = transform.GetChild(i); // เก็บลูก
                homes[i] = items[i].localPosition; // จำตำแหน่งเริ่ม
                offsets[i] = loopLength * i / Mathf.Max(1, count); // กระจายระยะให้เท่ากัน
            }
            renderers = GetComponentsInChildren<Renderer>(true); // เก็บ Renderer ทั้งหมด
        }

        private void Update() // ทุกเฟรม
        {
            if (!visible) return; // ซ่อนอยู่ก็ไม่ต้องขยับ
            Vector3 dir = localDirection.normalized; // ทิศแบบความยาว 1
            float travelled = Time.time * speed; // ระยะที่ไหลไปแล้ว
            for (int i = 0; i < items.Length; i++) // วนทุกเส้น
            {
                float d = Mathf.Repeat(travelled + offsets[i], loopLength) - loopLength * 0.5f; // ตำแหน่งในรอบ (วนกลับ)
                items[i].localPosition = homes[i] + dir * d; // ย้ายเส้นลม
            }
        }
    }
}
```

</details>

<details>
<summary><b>UpdraftVent.cs</b> (36 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ช่องลม: ขณะผู้เล่นอยู่ใน trigger จะถูกยกขึ้น (<see cref="PlayerController.AddLift"/>) จนถึงความเร็วสูงสุด
    /// จึงลอยขึ้นและบังคับออกไปยังขอบที่สูงกว่าได้. Implements: story-004 Valley 2.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class UpdraftVent : MonoBehaviour // ช่องลมพัดขึ้น
    {
        [SerializeField, Min(0f), Tooltip("Upward acceleration added while inside, metres per second squared. Must beat gravity (25) to lift: the net lift is this minus gravity.")] // แรงยก
        private float liftAcceleration = 55f; // ความเร่งขึ้นข้างบน

        [SerializeField, Min(0f), Tooltip("Upward speed the lift will not push the player beyond, metres per second.")] // ความเร็วขึ้นสูงสุด
        private float maxUpSpeed = 8.5f; // เพดานความเร็วขาขึ้น

        private PlayerController playerInside; // ผู้เล่นที่อยู่ในช่องลม

        private void OnTriggerEnter(Collider other) // มีอะไรเข้ามา
        {
            PlayerController player = other.GetComponentInParent<PlayerController>(); // หาผู้เล่น
            if (player != null) playerInside = player; // จำผู้เล่นไว้
        }

        private void OnTriggerExit(Collider other) // มีอะไรออกไป
        {
            if (other.GetComponentInParent<PlayerController>() != null) playerInside = null; // ผู้เล่นออกแล้ว
        }

        private void Update() // ทุกเฟรม
        {
            if (playerInside != null) playerInside.AddLift(liftAcceleration, maxUpSpeed); // ยกผู้เล่นขึ้น
        }
    }
}
```

</details>

<details>
<summary><b>WindGust.cs</b> (58 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// โซน (trigger) ที่ลมพัดด้านข้างเป็นจังหวะ: พัด <c>onSeconds</c>, หยุด <c>offSeconds</c> วนไป.
    /// ขณะพัดและผู้เล่นอยู่ข้างใน จะถูกผลักด้วย <see cref="PlayerController.AddExternalVelocity"/>.
    /// <see cref="StreakDrift"/> แสดงเส้นลมเฉพาะตอนพัด. ใช้เวลาจริงจึงจังหวะเหมือนกันทุกรอบ. Implements: story-004 Valley 1.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class WindGust : MonoBehaviour // ลมกระโชก
    {
        [SerializeField, Tooltip("Wind velocity applied to the player while it blows, world space, metres per second. The player's run speed is 6.")] // ความเร็วลม
        private Vector3 windVelocity = new Vector3(3.8f, 0f, 0f); // แรงลมที่ผลักผู้เล่น

        [SerializeField, Min(0.05f), Tooltip("Seconds the gust blows.")] // เวลาพัด
        private float onSeconds = 1.4f; // วินาทีที่ลมพัด

        [SerializeField, Min(0f), Tooltip("Seconds of calm between gusts.")] // เวลาสงบ
        private float offSeconds = 1.8f; // วินาทีที่ลมหยุด

        [SerializeField, Tooltip("Time offset of the rhythm, seconds.")] // เลื่อนจังหวะ
        private float phaseSeconds; // เลื่อนเวลา

        [SerializeField, Tooltip("Wind streaks shown only while the gust blows (optional).")] // เส้นลม
        private StreakDrift streaks; // เส้นลมที่แสดงตอนพัด

        private PlayerController playerInside; // ผู้เล่นที่อยู่ในโซน
        private bool lastActive; // สถานะลมเฟรมก่อน

        /// <summary>true ขณะลมกำลังพัด</summary>
        public bool IsBlowing => Mathf.Repeat(Time.time + phaseSeconds, onSeconds + offSeconds) < onSeconds; // อยู่ในช่วงพัดของรอบไหม

        private void Awake() => lastActive = !IsBlowing; // บังคับให้ Update แรกตั้งการแสดงเส้นลม

        private void OnTriggerEnter(Collider other) // มีอะไรเข้ามา
        {
            PlayerController player = other.GetComponentInParent<PlayerController>(); // หาผู้เล่น
            if (player != null) playerInside = player; // จำผู้เล่น
        }

        private void OnTriggerExit(Collider other) // มีอะไรออกไป
        {
            if (other.GetComponentInParent<PlayerController>() != null) playerInside = null; // ผู้เล่นออกแล้ว
        }

        private void Update() // ทุกเฟรม
        {
            bool active = IsBlowing; // ตอนนี้ลมพัดไหม
            if (active != lastActive) // สถานะเปลี่ยน
            {
                lastActive = active; // จำสถานะใหม่
                if (streaks != null) streaks.SetVisible(active); // แสดง/ซ่อนเส้นลม
            }
            if (active && playerInside != null) playerInside.AddExternalVelocity(windVelocity); // ผลักผู้เล่น
        }
    }
}
```

</details>


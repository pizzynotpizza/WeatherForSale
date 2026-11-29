# ตัวสร้างฉากและเครื่องมือ Editor (`Assets/Editor`)

> สคริปต์ที่สร้างทุกฉากของเกมจากโค้ด (กดเมนู Weather For Sale) และเครื่องมือ build WebGL ทำงานเฉพาะใน Unity Editor

**ไฟล์ในโฟลเดอร์นี้:** 15 script · 10,465 บรรทัด

## สารบัญ

1. [ตารางสรุป script](#ตารางสรุป-script)
2. [รายละเอียดแต่ละ script](#รายละเอียดแต่ละ-script)
3. [โค้ดทั้งหมด](#โค้ดทั้งหมด)

## ตารางสรุป script

| Script | ใช้ทำอะไรในเกม | ทำงานยังไง (ฟังก์ชันหลัก) | ค่าที่ตั้งได้ใน Inspector | บรรทัด |
|---|---|---|---|---|
| [BossSceneBuilder.cs](#bossscenebuildercs) | สร้างฉาก Assets/Scenes/Boss_Tempest.unity: ลานบอสเหนือท้องฟ้าพายุ, Sam, Tempest, ขวดสีม่วง, HUD บอส, ปุ่มสัมผัส และไฟล์ BossConfig กับท่าโจมตี (ไฟล์ที่มีอยู่แล้วเก็บค่าที่จูนไว้). เมนู: Weather For Sale / Build Boss Scene. (story-008) | `BuildFromMenu`, `BuildFromCommandLine` | `Hud`, `SuctionFill`, `SuctionFill`, `TapButton`, `TapButton` | 966 |
| [FrontEndSceneBuilder.cs](#frontendscenebuildercs) | สร้างฉากหน้าเกมของ story 006/007: Title (ปก, Start, Settings, สมุดความสำเร็จ, Mode Select, Options), Cutscene (ภาพนิ่ง + บทพูด, Skip, Story Complete) และ LevelSelect (แผนที่ Freeplay รอบช่องลับ "???"). สร้าง GameModeState, FrontEndStrings และ CutsceneData สี่ไ | `UpdateTitleLoading`, `BuildFromMenu`, `BuildFromCommandLine`, `GetOrCreateModeState`, `GetOrCreateStrings`, `AddResetDataToTitle` | - | 883 |
| [MapLevelBuilder.Desert.cs](#maplevelbuilderdesertcs) | Layout ทะเลทราย (story 004): ด่าน 1 "Cacti and stone pillars" (กระบองเพชรกับเสาไฟ) และด่าน 2 "Quicksand pits" (บ่อทรายดูด). เส้นทางวิ่งไปทาง +Z จากแท่นเริ่มที่จุดกำเนิด เหนือทรายดูดสีทอง (พื้นตาย); แท่นเป็นเนิน KayKit ชุดสี 5 (ยอดทรายทอง). ด่าน 1: หุบผาลูกหญ้า | `PrepareDesert`, `BuildDesert1`, `BuildDesert2`, `DesertRoot`, `DesertTopBox`, `DesertBody` | `MeshName`, `Height`, `Arms` | 1002 |
| [MapLevelBuilder.Glacier.cs](#maplevelbuilderglaciercs) | Glacier layouts (story 004): level 1 "Slippery ice sheets" (แผ่นน้ำแข็งลื่น) and level 2 "Avalanche slope" (เนินหิมะถล่ม). Course runs along +Z from the start pad over icy water. Ice pads get a glossy cap and an `IceSurface`. Reach used for placement (moveSpee | `IceMat`, `PrepareGlacier`, `BuildGlacier1`, `BuildGlacier2`, `IcePad`, `CrackedIceSlab` | - | 614 |
| [MapLevelBuilder.Rainforest.cs](#maplevelbuilderrainforestcs) | ด่านป่าฝน (story 004): ด่าน 1 "Mushroom Path" (ทางเห็ดเด้ง: เห็ดเฉพาะช่วงแรก แล้วใบไม้ยักษ์ห้อย แล้วหินมอสแคบและหินลอยขึ้นลง) และด่าน 2 "Logs and Vines" (ท่อนไม้กับเถาวัลย์). เส้นทางวิ่งตาม +Z จากแท่นเริ่มที่จุดกำเนิด. Rainbell และเถาวัลย์ห้อยลงจากเรือนยอด (ไม | `readonly`, `PrepareRainforest`, `BuildRainforest1`, `BuildRainforest2`, `DroopLeaf`, `RisingStone` | - | 881 |
| [MapLevelBuilder.Valley.cs](#maplevelbuildervalleycs) | Valley layouts (story 004), both along +Z from the start pad at the origin. Level 1 "Canyon glide": glide (GlideZone / GlideMode) through a walled canyon in three legs split by two landing ledges, past hawks, arches, an overhang and spires; Shard in a side alc | `PrepareValley`, `BuildValley1`, `CullSceneryBehindCanyonWalls`, `OutsideWalls`, `BuildValley2`, `FloatingRock` | `MaxAmplitude` | 1158 |
| [MapLevelBuilder.cs](#maplevelbuildercs) | ตัวสร้างด่าน obby จริงของ story 004 (อุปสรรค ฉาก Shard ที่ซ่อนไว้) ใช้เฉพาะใน Editor. `ObbyTestSceneBuilder` เรียก `Build` / `BuildMerged` ให้ทุกด่านที่มี layout (`HasLayout`). ทุกอย่างคงที่ (พิกัดตายตัว, seed ตายตัว) สร้างซ้ำได้ฉากเหมือนเดิม. ไฟล์นี้เก็บ help | `RecomputeCourseBounds`, `HasLayout`, `Build`, `HasMergedLayout`, `BuildMerged`, `PlacePrefab`, `RemoveSecretBranch` | `Root`, `Finish`, `FinishTop`, `HazardTopY`, `Level2Lift`, `Level2StartZ`, `SuctionSpotYaw`, `CourseBounds` … | 882 |
| [MeshyPropBaker.cs](#meshypropbakercs) | Bakes the Meshy prop models (Glider, Hawk and generic props under Assets/Art/Props) into game-ready mesh assets in each prop's "Generated" folder: re-oriented, scaled to game metres and cut into parts (glider frame dropped, hawk wings split so they can flap).  | `BakeGlider`, `BakeHawk`, `BakeProp`, `PlaceProp`, `AddMeshChild`, `Add`, `Offset`, `Save` | `Mesh`, `Material`, `Material`, `Material`, `Material`, `Mesh`, `Material`, `Size` | 342 |
| [ObbyTestSceneBuilder.cs](#obbytestscenebuildercs) | Editor-only tool that builds the obby scenes from primitives (platforms, checkpoints, finish, hazard, player, camera, HUD, panels, touch controls), creates the `ObbyLevelConfig` assets when missing, saves the scenes and adds them to the Build Settings. Obby_Te | `BuildFromMenu`, `AddReturnLoading`, `AddReturnLoadingToMapScenes`, `BuildMapsFromMenu`, `BuildMaps`, `BuildMapsFromCommandLine`, `BuildFromCommandLine`, `CreatePlatform`, `CreateCheckpoint`, `CreateFinish`, `LoadSheetSp | `HazardTopY`, `HazardTopY`, `Level`, `MirrorX`, `SourceConfigPath`, `TimeFactor`, `MapId`, `SceneName` … | 1157 |
| [ShopSceneBuilder.cs](#shopscenebuildercs) | Editor-only tool that builds the first-person shop scene: crops the map and bottle art into sprites, creates the shop data assets, places the counter props, customer points, a placeholder shop shell, town dressing and the full UI (Dialog, map panel, Achievemen | `PaintedMapRect`, `AddCounterBottleVariants`, `SavePausePrefab`, `AddPauseMenu`, `BuildFromMenu`, `BuildFromCommandLine`, `BuildSamLoading` | `Name`, `GridPosition`, `GridPosition`, `Hints`, `Hints`, `File` | 1611 |
| [SuctionStageBuilder.cs](#suctionstagebuildercs) | Editor-only helper used by `ObbyTestSceneBuilder` for every map's level-2 scene: adds the in-place suction stage (SuctionSpot, weather orb, two streak particle systems, `SuctionStage` and `SuctionMinigame`) and its UI on the obby canvas (key prompt, gauge, tap | `Build`, `CreateStreaks`, `PlaceOnHeaderFace`, `GetOrCreateConfig`, `GetOrCreateOpenBottlePrefab`, `GetOrCreateStreakMaterial` | `Canvas`, `SpotPosition`, `SpotYaw`, `MapId`, `Player`, `FollowCamera`, `ViewCamera`, `Loop` … | 673 |
| [TimerStyleApplier.cs](#timerstyleappliercs) | Gives the timer of every existing obby scene the small wooden plate of the boss arena, in place (no course is rebuilt). New builds get the same plate from `ObbyTestSceneBuilder`. | `Apply` | - | 75 |
| [TownDressing.cs](#towndressingcs) | Places the storybook-town Meshy models (Assets/Art/Props/Town/&lt;Model&gt;/: houses, towers, street lamps, fountain, market stalls, flower barrels) for the Shop backdrop and the Tempest arena. Visual only, no colliders. A model that is not downloaded is skipp | `Place` | - | 68 |
| [UiSheetImporter.cs](#uisheetimportercs) | Sets the import settings of the sliced UI sprite sheet (Assets/Art/UI/Sheet) and the other UI art: Sprite, no mip maps, uncompressed with bilinear filtering (block compression broke the small pieces' edges when scaled up), and 9-slice borders on the stretchabl | `Apply` | - | 82 |
| [WebGlBuilder.cs](#webglbuildercs) | Builds the game for WebGL (itch.io / a phone browser) into Builds/WebGL with Brotli compression and the decompression fallback on (some static servers skip the Content-Encoding header), using the enabled Build Settings scenes, then zips it for itch.io. Menu: W | `ResetSavedProgress`, `BuildFromMenu`, `BuildFromCommandLine`, `Build` | - | 71 |

## รายละเอียดแต่ละ script

### BossSceneBuilder.cs

- **class `BossSceneBuilder`** — สร้างฉาก Assets/Scenes/Boss_Tempest.unity: ลานบอสเหนือท้องฟ้าพายุ, Sam, Tempest, ขวดสีม่วง, HUD บอส, ปุ่มสัมผัส และไฟล์ BossConfig กับท่าโจมตี (ไฟล์ที่มีอยู่แล้วเก็บค่าที่จูนไว้). เมนู: Weather For Sale / Build Boss Scene. (story-008)
- **class `UiRefs`** — ที่เก็บ UI ที่สคริปต์อื่นต้องใช้

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `Hud` | `BossHud` | - | HUD บอส |
| `SuctionFill` | `Image` | - | แถบเกจการดูด |
| `SuctionFill` | `Image` | - | แถบเกจการดูด |
| `TapButton` | `RectTransform` | - | ปุ่มแตะบนมือถือ |
| `TapButton` | `RectTransform` | - | ปุ่มแตะบนมือถือ |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `BuildFromMenu` | public | เมนู: สร้างและบันทึกฉากบอส. |
| `BuildFromCommandLine` | public | ทางเข้าแบบ batch (-executeMethod). ออกด้วยรหัส 1 ถ้าล้มเหลว. |
| `Build` | private | สร้างฉากบอสทั้งหมด |
| `GetOrCreateDiscMesh` | private | โหลดหรือสร้าง mesh จานกลม |
| `GetOrCreateCrystalPrefab` | private | คริสตัลพายุ: คริสตัลม่วงหกเหลี่ยม (หรือโมเดล Meshy), วัสดุเรืองแสง, แสงม่วง และลำแสงจาง ๆ ให้เห็นจากทั่วลาน. |
| `BuildCrystalMesh` | private | ปิรามิดคู่แบบผิวเรียบ: มี `sides` มุม, สูงครึ่งหนึ่ง `halfHeight`. |
| `CreateConfigAssets` | private | โหลดหรือสร้างค่าตั้งบอสและท่าโจมตี |
| `GetOrCopyPlayerConfig` | private | โหลดหรือคัดลอกค่าตั้งผู้เล่น |
| `GetOrCreateSkyMaterial` | private | โหลดหรือสร้างวัสดุท้องฟ้า |
| `LoadTexture` | private | โหลด texture และตั้งโหมดขอบ |
| `BuildStormTown` | private | จัตุรัสเมืองรอบลาน: โคมไฟบนขอบลาน (ไม่มี collider), บ้านหลังคาฟ้าวงรอบด้านล่าง, หอคอยปราสาทไกลในหมอก และพื้นถนนมืดลึกใต้ขอบ (ไม่มี collider: ตกลงไปยังแพ้เหมือนเดิม). |
| `PavingMaterial` | private | วัสดุหินปูถนนเปียกยามค่ำ ลายซ้ำ `tiles` ครั้งบนจานหนึ่งหน่วย. |
| `TryGetBounds` | private | ขอบเขตรวมของทุก Renderer ในโมเดล; false ถ้าไม่มี Renderer. |
| `FitHeight` | private | ย่อขยายโมเดลให้สูงตามที่ต้องการ |
| `CentreOn` | private | เลื่อนโมเดลให้อยู่กลางจุดที่กำหนด |
| `BuildSuctionPose` | private | สร้างฉากย่อยท่าดูด |
| `Mat` | private | โหลดหรือสร้างวัสดุ (เรืองแสงได้) |
| `PointLight` | private | ใส่แสงจุดให้วัตถุ |
| `BuildArena` | private | ลานหินลอยฟ้า: พื้นหินมีวงลายทอง, ขอบเปิดมีขอบทอง, ฐานหินเรียบด้านล่าง (ทำจาก primitive ทั้งหมด). |
| `Inlay` | private | วงลายบนพื้น: แหวนแบนที่ผิวบนสูงกว่าพื้น 2 ซม. |
| `Ring` | private | สร้างขอบวงแหวน |
| `RingMesh` | private | สร้าง mesh แหวนใหม่ทับไฟล์เดิม |
| `RingObject` | private | สร้างวัตถุจาก mesh แหวน |
| `Disc` | private | สร้างจานที่ผิวบนอยู่ที่ y |
| `Cylinder` | private | สร้างทรงกระบอกกลม |
| `S` | private | โหลดรูปจากชีต UI |
| `B` | private | โหลดรูป UI บอส |
| `FractionRect` | private | rect ลูกที่ครอบสัดส่วน (xMin, yMin, xMax, yMax) ของตัวแม่. |
| `ImageStretch` | private | รูปเต็มตัวแม่ |
| `BoldOutline` | private | ตัวหนาพร้อมขอบ Outline ระยะ `distance`. |
| `BuildUi` | private | สร้าง UI ทั้งหมดของฉากบอส |
| `BuildTouchControls` | private | สร้างปุ่มสัมผัสบนมือถือ |
| `ControlImage` | private | ใส่รูปปุ่มสัมผัสแบบโปร่งเล็กน้อย |
| `FullScreenImage` | private | รูปใสเต็มจอสำหรับแฟลช |
| `Anchor` | private | ตั้งจุดยึด ตำแหน่ง ขนาด |
| `PictureButton` | private | ปุ่มรูปจากชีต UI ขนาด 480 x 140 ยึดกลางล่างของจอ ข้อความตัวหนามีขอบ |
| `ImageRect` | private | สร้าง rect พร้อมรูป |

**เงื่อนไขที่ใช้ในการทำงาน**

- ถามให้บันทึกฉากเดิมก่อน ถ้ายกเลิกก็หยุด
- ตั้งเป็นสีจันทร์พายุ
- มีโมเดล Meshy
- ใช้ขวดสำรอง
- มีโมเดล
- ใช้ปุ่มมาตรฐานถ้ายังไม่มี
- มีแล้วใช้เลย
- ยังไม่มี
- ยังไม่มีท่าโจมตี
- ยังไม่ได้ตั้งท่าเฟส 1
- ใช้เป็นท่าเฟส 1
- ยังไม่มีท่าพุ่งชน
- คัดลอกจากด่าน Valley ไม่สำเร็จ
- แจ้งถ้าไม่เจอ
- ใส่รูปลงวัสดุ
- ถ้าโหมดขอบยังไม่ตรง
- มีรูป
- เงาวาวเหมือนเปียกฝน
- ปรับสเกลตามความสูงจริง
- เลื่อนจุดกลางให้ตรง
- ต้องเรืองแสง
- ใส่ collider ตามรูปจาน
- มีรูปครบ

### FrontEndSceneBuilder.cs

- **class `FrontEndSceneBuilder`** — สร้างฉากหน้าเกมของ story 006/007: Title (ปก, Start, Settings, สมุดความสำเร็จ, Mode Select, Options), Cutscene (ภาพนิ่ง + บทพูด, Skip, Story Complete) และ LevelSelect (แผนที่ Freeplay รอบช่องลับ "???"). สร้าง GameModeState, FrontEndStrings และ CutsceneData สี่ไฟล์ถ้ายังไม่มี (ข้อความที่แก้แล้วจะถูกเก็บไว้) และให้ Title อยู่ลำดับแรกใน Build Settings. รูปคัตซีนหาจากชื่อไฟล์ใน Assets/Art/UI/Story/Cutscenes (เช่น Opening_1.png); สไลด์ที่ไม่มีรูปจะแสดงเป็นสีพื้น.

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `UpdateTitleLoading` | public | เมนู: สร้างฉาก Title, Cutscene และ Level Select. เปลี่ยนหน้าโหลดของหน้าแรกเป็นแบบแซมวิ่ง โดยไม่สร้างฉาก Title ใหม่ทั้งหมด |
| `BuildFromMenu` | public | เรียกจากเมนู |
| `BuildFromCommandLine` | public | ทางเข้าแบบ batch / script: สร้างทั้งสามฉาก. |
| `BuildAll` | private | สร้างทุกฉากหน้าเกม |
| `GetOrCreateModeState` | internal | ไฟล์สถานะ Story / Freeplay ที่ใช้ร่วมกัน (สร้างเมื่อยังไม่มี). |
| `GetOrCreateStrings` | internal | ไฟล์ข้อความหน้าเกม (สร้างเมื่อยังไม่มี). |
| `ImportArt` | private | ตั้งค่ารูปในโฟลเดอร์ Story ให้เป็น Sprite ไม่บีบอัด |
| `S` | private | โหลดรูปจากชีต UI |
| `Story` | private | โหลดรูปโหมดเรื่องราว |
| `LegacyFont` | private | ฟอนต์พื้นฐาน |
| `Progress` | private | โหลดไฟล์ความคืบหน้า |
| `Session` | private | โหลดไฟล์รอบการเล่น |
| `BuildTitle` | private | สร้างฉากหน้าแรก |
| `AddResetData` | private | ปุ่ม Reset Data ข้าง Back ในหน้า Options และ Popup ยืนยันก่อนล้างเซฟ (ลบของเดิมก่อนสร้างใหม่) |
| `AddResetDataToTitle` | public | ใส่ปุ่ม Reset Data และ Popup ยืนยันให้ฉาก Title ที่มีอยู่แล้ว โดยไม่สร้างฉากใหม่ทั้งหมด |
| `BuildBook` | private | สร้างสมุดความสำเร็จ |
| `BuildCutscene` | private | สร้างฉากคัตซีน |
| `ResultRow` | private | สร้างแถวสรุป (ไอคอน ชื่อ ค่า) |
| `BuildCutsceneAssets` | private | สร้างไฟล์คัตซีนทั้งสี่ |
| `readonly` | private | สไลด์ (นับจาก 1) ที่รูป CGI ไม่มีคนพูดอยู่: Opening 5 เป็นภาพจดหมายของลุงจอห์น. |
| `Slide` | private | สร้างสไลด์ปกติ |
| `BigSlide` | private | สร้างสไลด์ข้อความใหญ่พื้นดำ |
| `Cutscene` | private | โหลดหรือสร้างไฟล์คัตซีน |
| `BuildLevelSelect` | private | สร้างฉากเลือกด่าน |
| `FixBuildSettings` | private | จัดลำดับฉากใน Build Settings |
| `Save` | private | บันทึกฉาก |
| `NewCamera` | private | สร้างกล้องหลัก |
| `NewCanvas` | private | สร้าง Canvas ที่ย่อขยายตามจอ |
| `NewEventSystem` | private | สร้าง EventSystem |
| `Rect` | private | สร้าง RectTransform ลูก |
| `Stretch` | private | ยืดเต็มตัวแม่ |
| `Place` | private | วางตำแหน่งและขนาด (จุดหมุนกลาง) |
| `Img` | private | ใส่รูปให้ rect |
| `Txt` | private | สร้างข้อความ |
| `AddOutline` | private | ใส่ขอบตัวอักษร |
| `Overlay` | private | พื้นดำโปร่งเต็มจอ |
| `Card` | private | การ์ดแผ่นใหญ่ |
| `Header` | private | ป้ายหัวข้อสีกรมท่า มีข้อความขาวขอบเข้มบนหน้าป้าย. |
| `TextButton` | private | ปุ่มรูปพร้อมข้อความ |
| `ModeCardButton` | private | การ์ดรูปใน Mode Select (รูป 720 x 998) มีชื่อโหมดบนแคปซูลไม้ใกล้ขอบล่าง. |
| `SpriteButton` | private | ปุ่มรูปภาพล้วน |
| `IconButton` | private | ปุ่มไอคอนยึดกลาง |
| `RoundIconButton` | private | ปุ่มกลมสีส้ม (ปุ่มไม้ v2) มีไอคอนบนปุ่ม ที่มุมจอ. |
| `VolumeRow` | private | สร้างแถวปรับเสียง |
| `SetRefs` | private | ผูกค่าอ้างอิงหลายช่องตามชื่อ |
| `SetArray` | private | ผูกอาร์เรย์อ้างอิงตามชื่อ |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่ครบ
- ถามให้บันทึกฉากเดิม ถ้ายกเลิกก็หยุด
- ข้อความคำใบ้แบบเก่า
- อัปเดตชื่อช่องลับแบบเก่า
- มีแล้วใช้เลย
- ข้ามถ้าไม่ใช่รูป
- ตั้งไว้แล้ว ข้าม
- ใหม่หรือว่าง: ใส่ค่าเริ่มต้น
- ถ้าเป็นรูปเต็มตัวแบบเก่า
- มีรูปก็ใส่
- ตรงคัตซีนนี้และมีรูปตัวละคร
- ใช้ปุ่มมาตรฐานถ้ายังไม่มี
- ตัด 9 ช่องถ้ารูปมีขอบ
- ตัวขาวใส่ขอบเข้ม
- ไม่เจอก็เตือนแล้วข้าม
- ไม่เจอก็เตือนแล้วหยุด

### MapLevelBuilder.Desert.cs

- **class `MapLevelBuilder`** — Layout ทะเลทราย (story 004): ด่าน 1 "Cacti and stone pillars" (กระบองเพชรกับเสาไฟ) และด่าน 2 "Quicksand pits" (บ่อทรายดูด). เส้นทางวิ่งไปทาง +Z จากแท่นเริ่มที่จุดกำเนิด เหนือทรายดูดสีทอง (พื้นตาย); แท่นเป็นเนิน KayKit ชุดสี 5 (ยอดทรายทอง). ด่าน 1: หุบผาลูกหญ้ากลิ้ง, แผ่นจม, ทางแคบคดเคี้ยวผ่านกระบองเพชรในพายุทราย, geyser ทราย, ประตูหมุน, สะพานหินถล่ม. ด่าน 2: แผ่นจม, แพทราย, แผ่นยาวกับลูกหญ้ากลิ้ง, ขอบแคบในพายุทราย, ทางคดเคี้ยวกระบองเพชร. ระยะที่ใช้วาง (moveSpeed 6, jumpSpeed 9, gravity 25): กระโดดราบได้ราว 4 ม., สูงสุด 1.6 ม. ช่องว่างทางหลัก 0.9 - 2.75 ม. สูงขึ้น 0 - 0.4 ม.; ทางลับไป Shard ใช้ช่อง 3.35 - 3.46 ม.
- **class `DesertMats`** — ชุดวัสดุของทะเลทราย
- **struct `CactusArm`** — ข้อมูลแขนกระบองเพชร
- **struct `CactusDesign`** — แบบของกระบองเพชร

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `MeshName` | `string` | - | ชื่อ mesh |
| `Height` | `float` | - | ความสูงลำต้น |
| `Arms` | `CactusArm[]` | - | แขนทั้งหมด |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `PrepareDesert` | private | ตั้งค่าร่วมของด่านทะเลทราย |
| `BuildDesert1` | private | สร้างทะเลทราย ด่าน 1 |
| `BuildDesert2` | private | สร้างทะเลทราย ด่าน 2 |
| `DesertRoot` | private | GameObject เปล่าใต้ Course ที่ตำแหน่งโลก `position`. |
| `DesertTopBox` | private | BoxCollider ที่ผิวบนอยู่ระดับ pivot ของ `root` (ตัวกล่องอยู่ข้างล่าง). |
| `DesertBody` | private | ตัวที่วาดของแท่นสี่เหลี่ยม: เนินหญ้า ถ้าไม่มีโมเดลใช้ทรงกระบอกหินแทน. |
| `RelativeWaypoints` | private | แปลงรายการจุดโลกเป็น waypoint เทียบกับจุดแรก (ไม่รวมจุดแรก). |
| `DesertTumbleweedLane` | private | หนึ่งแนวของหุบลูกหญ้าด่าน 1 ที่ `z`: `count` ลูกเว้นเวลาเท่า ๆ กันบนเส้นทางหักเดียวกัน (waypoint ของ `RollingHazard`): โผล่หลังเนินต้นทาง ข้ามยอด ตกลงหุบ ข้ามทาง เด้งขึ้นเนินอีกฝั่งแล้วหาย. `direction` +1 กลิ้งไป +X (จากเนินซ้าย), -1 ไป -X. |
| `DesertCanyonDressing` | private | ของตกแต่งบนเนินในหุบ: หินแดงระหว่างแนวและพุ่มไม้แห้ง (ไม่มี collider). |
| `DesertCactusWeave` | private | ทางแคบคดเป็นช่วงตรง (ยาว `segmentLength` กลางที่ `centersX` ซ้อนกัน `DesertWeaveOverlap`) มีกระบองเพชรอันตราย `cactiPerSegment` ต้นต่อช่วง สลับข้างเส้นกลาง ให้ผู้เล่นต้องซิกแซก. ต้นแรกอยู่ฝั่ง +X. ความสูงช่วงสลับกัน `DesertWeaveTopStagger`. |
| `DesertGeyser` | private | Geyser ทราย (`DesertSandGeyser`): แท่นทรายมีวงปากช่องสีเข้ม สั่นและพ่นฝุ่น แล้วพุ่งเสาทราย ดีดผู้เล่นขึ้น `DesertGeyserLaunchSpeed` ม./วิ ทุก `DesertGeyserPeriod` วิ (`phaseSeconds` เลื่อนจังหวะ). Collider ยาวลงถึงทรายให้ด้านข้างแข็ง. |
| `DesertTurnstile` | private | ประตูหมุนหินทรายเหนือทรายดูด: แขนไขว้สองแขน (`DesertTurnstileArmLength`) หมุนรอบเสาตั้ง (`Spinner`); ผู้เล่นยืนบนแขน (`RideableSurface` พาไป) แล้วก้าวลงเมื่อแขนตรงกับแท่นถัดไป. ปลายแขนสีเข้ม. เสาข้างล่างเป็นฉาก. |
| `DesertBridgeSpan` | private | หนึ่งช่วงของสะพานหินทรายถล่ม (`CollapsingPlatform`): ถล่มหลังเหยียบครั้งแรก `DesertBridgeStandSeconds` วิ (อยู่หรือไม่ก็ตาม) ร่วงลงทรายเอียง `tiltDegrees` แล้วลอยกลับ. ช่วงที่ต่อกันจะถล่มตามหลังผู้เล่นที่วิ่ง. รอยร้าวด้านบนบอกว่าจะถล่ม. |
| `SinkSlab` | private | แผ่นหินลอยที่จมเมื่อผู้เล่นยืนและลอยกลับเมื่อลง (`SinkingPlatform`). จมใต้ทรายแล้วผู้เล่นเกิดใหม่. |
| `DesertSlabDune` | private | เนินทรายโค้งโผล่จากทรายดูดเลยท้ายแผ่น (`farZ`, แผ่นวิ่งไป -Z) ยอดสูงกว่าผิวแผ่น `SlabDuneRise`. ภาพอย่างเดียว: ลูกหญ้าซ่อนหลังมันแล้วกลิ้งข้ามลงแผ่น. |
| `DesertSlabTumbleweed` | private | ลูกหญ้าของแผ่นจม (ไป -Z): เริ่มซ่อนในเนินท้ายแผ่น (`DesertSlabDune`) ข้ามยอดลงแผ่นที่ `farZ`, กลิ้งตามแผ่นถึง `nearZ` แล้วตกจากหัวแผ่นจมลงทรายดูด. |
| `Tumbleweed` | private | ลูกหญ้ากลิ้งตาม `travel` (เมตรจากจุดเริ่ม ทิศแนวราบใดก็ได้) แล้วเริ่มใหม่หลังพัก (`RollingHazard`); โดนแล้วผู้เล่นเกิดใหม่. ผูกกับแท่น (แผ่นจม) ให้ขยับตามได้. ถ้ามี `waypoints` (เทียบจุดเริ่ม ในพื้นที่ของแม่) จะกลิ้งตามเส้นหักนั้นแทน. ตัวแทน: พุ่มไม้ KayKit ไขว้สามพุ่ม. |
| `DesertSandFerry` | private | แพทราย: ก้อนหินทรายสี่เหลี่ยมไถไปมาในทรายดูด (`PlatformMover` แบบ sine รอบจุดเริ่ม) พาผู้เล่นไปด้วย (`RideableSurface`). ไม่จม. Collider ที่เหยียบคือด้านบน `DesertFerryColliderDepth` ม. |
| `DesertSandstorm` | private | พายุทราย: กล่อง trigger (`WindGust`) ดันผู้เล่นตามแกน X ขณะพัด (จังหวะเปิด/ปิดตามเวลาจริง) และแสดง เส้นทรายปลิวเฉพาะตอนพัด (`StreakDrift`) ให้อ่านจังหวะได้ก่อนเดินเข้า. เดินต้านลมได้ (วิ่ง 6). |
| `Cactus` | private | กระบองเพชร low-poly: ลำต้นและแขนเป็นร่อง (mesh asset ร่วม flat shaded) มีดอกชมพูที่ปลาย. ถ้า `hazard` กล่องชน (เล็กกว่าที่วาดนิดหน่อย) เป็น trigger ให้ผู้เล่นเกิดใหม่; ไม่งั้นเป็นฉาก. |
| `AddCactusFlower` | private | สร้างดอกกระบองเพชร |
| `CactusMesh` | private | mesh กระบองเพชรของแบบหนึ่ง: ลำต้น 8 เหลี่ยมเป็นร่อง ยอดแหลม และแขน (ท่อแนวนอน + ท่อแนวตั้ง). Flat shaded ไม่ใช้ vertex ร่วม. บันทึกเป็น asset ครั้งเดียว. |
| `EnsureDesertFolder` | private | สร้างโฟลเดอร์งานศิลป์ทะเลทรายถ้ายังไม่มี |
| `AddTube` | private | ท่อ 8 เหลี่ยมเป็นร่องจาก `a` ถึง `b` ปิดปลายด้วยยอดแหลมได้ทั้งสองข้าง. |
| `AddOutwardTriangle` | private | เพิ่มสามเหลี่ยมหนึ่งรูป (vertex ของตัวเอง, flat shading) กลับด้านถ้าจำเป็นให้หันออกจากแกน. |
| `QuicksandSurface` | private | ทรายดูดเป็นระลอกสีทองเหนือพื้นตายนิดหน่อย: mesh คลื่น flat shaded (สร้างครั้งเดียว). ภาพอย่างเดียว. |
| `QuicksandMesh` | private | หา/สร้าง mesh ระลอกทราย |
| `SandRipple` | private | ความสูงระลอกทรายที่จุดหนึ่ง (ประมาณ +-0.09 ม.). |
| `RockArch` | private | ซุ้มหินธรรมชาติจากหิน KayKit (หินสูงสองก้อนกับหินพาดกว้าง สีหินแดง): ภาพอย่างเดียว. `halfSpan` คือครึ่งความกว้างช่อง, `height` คือความสูงเสาเหนือทราย. |
| `DesertScenery` | private | เนินทรายและหน้าผาแดงสองข้าง มีต้นไม้แห้ง พุ่มไม้ และกระบองเพชรประดับบนเนิน (ภาพอย่างเดียว ไม่มีเงา). ผลเหมือนเดิมทุกครั้งสำหรับ `seed` เดียวกัน. |

**เงื่อนไขที่ใช้ในการทำงาน**

- ได้เนินแล้วจบ
- ไม่มีโมเดลเนิน
- ไม่มีทั้งสองโมเดล
- ใช้พุ่มไม้เป็นตัวแทน
- ใส่ waypoint ถ้ามี
- ผูกกับแท่นแม่ให้ขยับตาม
- มีโมเดล Meshy
- เป็นฉากก็จบ
- มีแล้วใช้เลย
- โฟลเดอร์ Art
- โฟลเดอร์ Props
- โฟลเดอร์ Desert
- ฝาปลาย
- ฝาต้น
- หันเข้าก็สลับจุด

### MapLevelBuilder.Glacier.cs

- **class `MapLevelBuilder`** — Glacier layouts (story 004): level 1 "Slippery ice sheets" (แผ่นน้ำแข็งลื่น) and level 2 "Avalanche slope" (เนินหิมะถล่ม). Course runs along +Z from the start pad over icy water. Ice pads get a glossy cap and an `IceSurface`. Reach used for placement (moveSpeed 6, jumpSpeed 9, gravity 25): about 4.3 m flat, 3.9 m with a 0.5 m rise. Main-path gaps 2.0 - 3.3 m; hidden-Shard branches 3.3 - 3.5 m.
- **class `GlacierMats`** — ชุด material ของแผนที่ธารน้ำแข็ง

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `IceMat` | private | A glossy pale-blue ice material. |
| `PrepareGlacier` | private | ตั้งค่าร่วมของด่านธารน้ำแข็ง |
| `BuildGlacier1` | private | สร้างด่าน 1: แผ่นน้ำแข็งลื่น |
| `BuildGlacier2` | private | สร้างด่าน 2: เนินหิมะถล่ม |
| `IcePad` | private | A slippery pad: a normal pad with `cap` on top and an `IceSurface`. |
| `CrackedIceSlab` | private | A cracked ice slab: slippery, with crack lines on top; gives way after being stepped on (`CollapsingPlatform`: shakes, falls into the water, comes back after 3 s). |
| `IceFloe` | private | A drifting iceberg sliding side to side (`PlatformMover`, `driftX` each way) with a slippery top (`IceSurface`, which also carries the rider). |
| `RampSurfaceY` | private | Height of the ramp surface at `d` horizontal metres from the foot. |
| `RampZ` | private | World z at `d` horizontal metres from the foot. |
| `SnowRamp` | private | The smooth snow ramp: one tilted box (collider + snow look) with a slippery `IceSurface`, over rock blocks down to the water (visual only). |
| `CoverBoulder` | private | A cover boulder on lane `x` at `d` metres from the foot: a solid box `BoulderClearHeight` above the uphill ground (cannot be jumped), a KayKit rock fitted to it and a snow cap. Snowballs stop at its uphill face; the player hides below it. |
| `FitModel` | private | Places a KayKit model (visual only) stretched to fill `size` standing on `bottomCenter`. `yaw` must be a multiple of 90. Null when the model is missing. |
| `RampSnowball` | private | An avalanche ball in lane `x`: appears near the top, rolls down the slope and ends at the first boulder in its lane (run-time sweep, see `RollingHazard`) or at the foot; then restarts. |
| `SnowballLanePad` | private | A narrow ice pad (`LanePadWidth` wide, on x 0) from `zStart` along `length`, with a snowball lane every `LaneSpacing`, chutes alternating sides. |
| `SweepSnowball` | private | A one-way snowball: from the top of a snowy chute on the `fromX` side, across the pad at `z`, off the far edge into the water (puff), then the next one starts. |
| `Snowball` | private | A rolling snowball (`RollingHazard` + trigger `KillVolume`) from `start` along `travel`, then pauses and restarts. With `stopAtBlockers` it ends at the first solid collider in the way. A snow puff marks where it appears and ends. |
| `SnowPuff` | private | A small cluster of white spheres used as the snowball's puff; RollingHazard moves and scales it. |
| `GlacierScenery` | private | Snowy banks, cliffs, peaks, pines and floating ice chunks (visual only, no shadows). Deterministic for a given `seed`. |

**เงื่อนไขที่ใช้ในการทำงาน**

- ทำให้ผิวเงา
- ถ้าไม่มีโมเดล
- ใส่โมเดลหิน
- ไม่มีโมเดล
- โมเดลแบนเกิน ไม่ยืด
- มีโมเดล
- กันแกนเป็นศูนย์

### MapLevelBuilder.Rainforest.cs

- **class `MapLevelBuilder`** — ด่านป่าฝน (story 004): ด่าน 1 "Mushroom Path" (ทางเห็ดเด้ง: เห็ดเฉพาะช่วงแรก แล้วใบไม้ยักษ์ห้อย แล้วหินมอสแคบและหินลอยขึ้นลง) และด่าน 2 "Logs and Vines" (ท่อนไม้กับเถาวัลย์). เส้นทางวิ่งตาม +Z จากแท่นเริ่มที่จุดกำเนิด. Rainbell และเถาวัลย์ห้อยลงจากเรือนยอด (ไม่มีลำต้นบนเส้นทาง). ทุกช่วงผสมกลไกสองอย่างขึ้นไป, แท่นปลอดภัยเล็ก และ checkpoint อยู่หลังส่วนที่ยากที่สุดของแต่ละช่วง. ระยะกระโดด (moveSpeed 6, jumpSpeed 9, gravity 25, ลอย 0.72 วินาที): ราบ ~4.3 m, ขึ้น 0.5 m ~3.9 m, ขึ้น 0.85 m ~3.6 m, ลง 1.2 m ~5 m. ช่องทางหลัก 1.9 - 2.9 m, ขึ้นไม่เกิน 0.85 m ยกเว้นจากเห็ดเด้ง (ดีด 15 m/s: สูงสุด 4.5 m, ลอย 1.2 วินาที, ไปข้างหน้า ~5.7 m). ทางลับไป Shard แท่นเล็กกว่าและช่อง 2.6 - 3.3 m จึงยากกว่า.
- **enum `MushroomKind`** — ชนิดเห็ด: นิ่ง เด้ง ถล่ม
- **class `RainforestMats`** — ชุด material ของป่าฝน

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `readonly` | private | ตำแหน่งใบไม้แต่ละใบ |
| `PrepareRainforest` | private | ตั้งน้ำและหมอกของป่าฝน |
| `BuildRainforest1` | private | สร้างด่าน 1 ทางเห็ด |
| `BuildRainforest2` | private | สร้างด่าน 2 ท่อนไม้กับเถาวัลย์ |
| `DroopLeaf` | private | ใบไม้ยักษ์บนก้านสูงจากแม่น้ำ: แท่นกว้าง `size` ที่ยุบเมื่อยืน (`SinkingPlatform`) แล้วเด้งกลับ. ใช้ใบบัว Meshy ถ้ามี ไม่งั้นแผ่นกลมเขียว. ก้านขยับตามใบ. |
| `RisingStone` | private | หินมอสที่ขึ้นลง (`PlatformMover` แนวตั้งแบบ sine) รอบ `midTop` ระยะ `travel` พาผู้เล่นไปด้วย (ลุคหินหัวหญ้า). |
| `RainforestStubTrunk` | private | ลำต้นเปลือกไม้จากแม่น้ำขึ้นมาเหนือตอกิ่งเล็กน้อย (ตกแต่ง ไม่มีพุ่ม กล้องจะไม่ถูกบัง). |
| `MushroomVariant` | private | material ของโมเดลเห็ดที่ย้อมหมวกแดงใหม่ (hue / saturation / brightness) ให้เห็ดเด้งและเห็ดถล่มดูต่างกัน. texture ย้อมทำครั้งเดียวจากต้นฉบับ. คืน null ถ้าไม่มี material ต้นฉบับ (ใช้สีสำรองแทน). |
| `Mushroom` | private | เห็ดยักษ์ลอยน้ำ: โมเดล Meshy (แดง=นิ่ง, ส้ม=เด้ง, ซีด=ถล่ม) หรือทรงกลม + ทรงกระบอก + จุดครีมแทน. collider เป็นกล่องแบนตรงกับยอดโดม. |
| `LogBarkMesh` | private | ลำต้นท่อนไม้หน่วย (ยาว 1 ตาม X, เส้นผ่านศูนย์กลาง ~1): ปริซึม 10 ด้าน 4 ช่วง มีสันเปลือกสลับ และรัศมีสุ่มแบบมี seed เล็กน้อย, flat shading (ลุค low-poly). บันทึกเป็น asset ครั้งเดียวใช้ทุกท่อน. |
| `RollingLog` | private | ท่อนไม้นอนตาม X ที่ผิวกลิ้ง (ดันผู้ขี่ตาม Z, ดู RollingSurface) และเคลื่อนทั้งท่อนตาม `travel` (PlatformMover sine): Y เล็กๆ = กระเพื่อม, X = ลอยไปมาขวางทาง. travel ศูนย์ = ไม่มี mover. |
| `LogModel` | private | โมเดลท่อนไม้ Meshy (Rainforest/LogV2) ที่ bake ให้ความยาวอยู่แกน X หรือ null. |
| `FinishRollingLog` | private | ใส่ระบบกลิ้งและเคลื่อนที่ |
| `SwingingVine` | private | เถาวัลย์แกว่ง: เชือกจากกิ่งด้านบนลงมาถึงที่เหยียบกลมที่ผู้เล่นขี่. ที่เหยียบแกว่งตาม Z และตั้งตรงเสมอ. `extremeTopY` คือความสูงผิวที่เหยียบตอนปลายแกว่งทั้งสองข้าง. |
| `RainbellFlower` | private | ดอก Rainbell แกว่งเหนือทาง: ก้านกับดอกสีฟ้าที่ trigger ส่งผู้เล่นกลับจุดเกิด. แกว่งซ้ายขวาขวางทาง. |
| `RainbellAt` | private | Rainbell แกว่ง (ก้าน BellStemLength) วางตามตำแหน่งทรงกลมโดนตอนนิ่ง `hitCentre`. จุดหมุนอยู่เหนือมัน. |
| `HangFrame` | private | เถาวัลย์ห้อยจากเรือนยอดลงมาถึงจุดหมุน ให้จุดหมุนมีที่แขวนโดยไม่มีลำต้นบนทาง. ตกแต่งเท่านั้น. `trunkOffsetX` เก็บไว้ตามผังของผู้เรียก; ตอนนี้ไม่มีอะไรตั้งข้างทาง. |
| `ClimbTree` | private | ต้นปีน: ลำต้นเปลือกไม้จากแม่น้ำถึง `topY` มีพุ่ม KayKit บนยอด (ตกแต่งเท่านั้น). |
| `Branch` | private | กิ่งแนวนอนที่กึ่งกลางผิวบนอยู่ที่ `topCenter` ทอดไปตาม `direction`. ใช้โมเดล Meshy (กิ่งผุใช้โมเดลกิ่งผุ) ไม่งั้นทรงกระบอกแบน. |
| `RottenBranchModel` | private | โมเดลกิ่งผุ Meshy (Rainforest/RottenBranch) หรือ null ถ้ายังไม่ได้ดาวน์โหลด. |
| `MakeRotten` | private | ทำให้กิ่งเป็นกิ่งผุ: ไม้ซีดมีจุดผุ หักเมื่อยืนนานเกิน. |
| `RainforestScenery` | private | หน้าผามอส ต้นไม้ยักษ์ และหินในแม่น้ำสองฝั่ง (ตกแต่ง material ร่วม ไม่มีเงา). ผลเหมือนเดิมทุกครั้งตาม `seed`. |

**เงื่อนไขที่ใช้ในการทำงาน**

- ขยับไปข้างหน้า (กว้างขึ้นหลังกิ่งดอก)
- ทำให้กิ่งผุหักได้
- กิ่งที่ดอกแกว่งถัดไป
- มีโมเดล
- ลองใช้เกาะหญ้า
- มีแล้ว ใช้เลย
- ไม่มีต้นฉบับ คืน null
- ยังไม่มี texture ย้อม
- ไม่ใช่สีแดง ข้าม
- จำกัดขนาด 1024
- เห็ดเด้ง
- เห็ดถล่ม
- สร้างโฟลเดอร์ถ้ายังไม่มี
- มีโมเดล ยืดให้พอดีความยาวและเส้นผ่านศูนย์กลาง
- ไม่มีหรือยาวตาม X แล้ว คืนเลย
- มีการเคลื่อนทั้งท่อน
- วางหัว Rainbell Meshy
- ไม่มีโมเดลพุ่ม จบ
- ปรับขนาดให้กว้างตามกำหนด
- ไม่มีโมเดลกิ่งผุ ใส่จุดผุแทน

### MapLevelBuilder.Valley.cs

- **class `MapLevelBuilder`** — Valley layouts (story 004), both along +Z from the start pad at the origin. Level 1 "Canyon glide": glide (GlideZone / GlideMode) through a walled canyon in three legs split by two landing ledges, past hawks, arches, an overhang and spires; Shard in a side alcove. Walls, rock and river kill. Level 2 "Fans and wind vents" (ใบพัดและช่องลม): mesa pillars over a cloud chasm, fans, vents and two swinging bridge pairs. Reach used (moveSpeed 6, jumpSpeed 9, gravity 25): 4.3 m flat, 4.0 m with +0.5 m, 3.5 m with +1.0 m. Rule: no kill trigger (fan blade) inside a wind zone or vent column.
- **class `ValleyMats`** — ชุด material ของหุบเขา

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `MaxAmplitude` | `float` | `> BaseAmplitude + Mathf.Abs(AmplitudeVar` | มุมแกว่งกว้างสุด |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `PrepareValley` | private | ตั้งค่าร่วมของด่านหุบเขา |
| `BuildValley1` | private | สร้างด่าน 1: ร่อนผ่านหุบเขา |
| `CullSceneryBehindCanyonWalls` | private | The canyon walls hide everything beside them, so this removes each scenery piece along the canyon (or up to `BehindStartReach` before it) lying outside the walls. Saves draw calls. Returns the number removed. |
| `OutsideWalls` | private | เช็กว่าชิ้นฉากอยู่นอกกำแพงไหม |
| `BuildValley2` | private | สร้างด่าน 2: ใบพัดและช่องลม |
| `FloatingRock` | private | A floating rock platform that bobs up and down and turns slowly around Y (see `ValleyMovingRock`). A zero `bobAmplitude` gives a rock that only spins. |
| `ValleyMovingRock` | private | A floating rock platform that moves back and forth (sine wave, `travel` = peak offset from its home position, any direction: a bob, a sideways slider, a ferry along Z, a lift) and may turn around Y. The player is carried (RideableSurface), rotation included. Stand-in model: KayKit hill + inverted rock spire (no floating-island model; see report). |
| `ValleyCrumbleRock` | private | A crumbling rock: a static floating rock in darker, redder sandstone that shakes once stepped on and falls away `standSeconds` later (whether or not you are still on it), then rises back (`CollapsingPlatform`). |
| `ValleyRockBody` | private | The body shared by all floating rocks: a root at the walkable top centre with a box collider (`FloatingRockWalkFraction` of the footprint) and a "Visual" child holding a hill block and an inverted rock spire, both in `material`. |
| `FanBladeModel` | private | The Meshy single fan blade (length along model X, flat along Y), or null to use the stand-in paddles. |
| `ValleySweeperRaft` | private | A sliding raft (floating rock moving by `travel`, sine) with a flat sweeper fan: a rotor spinning around Y with `blades` low blades (kill triggers, 0.2 - 0.5 m above the deck) out to `sweepRadius`. Jump the bar as it comes round. |
| `WindZone` | private | A wind zone: a trigger box that pushes the player sideways while it blows (on/off rhythm) and shows white streaks only while it blows. |
| `GiantFan` | private | A giant fan standing across a narrow ledge: blades turn in the XY plane at the ledge's z, hub high enough that the lowest blade tip nearly touches the ledge, so a blade passing the bottom blocks the way. `ledgeTopY` may also be a height in mid-air (a fan sweeping the air between vents). Each blade is a kill trigger. Stand-in model: ellipsoid paddles + cylinders (no fan model; see report). |
| `Vent` | private | A wind vent: a dark grate flush with the ground, a translucent air column and upward streaks, with an `UpdraftVent` trigger over it. |
| `SwingPairBridge` | private | A bridge zone from `zStart` to `zEnd`: two deck sections on ropes swinging along Z exactly half a swing apart. At one extreme each is a short hop from its fixed edge; at the other they meet `Valley2PairMeetGap` apart (never overlapping). `extremeTopY` is the deck height at the widest swing. |
| `SampleCanyon` | private | Canyon centre X and wall half-widths at `z`, interpolated linearly between control points. |
| `HazardBox` | private | A kill trigger box (world centre and size) registered as a level hazard. |
| `CanyonWalls` | private | Both canyon walls, block by block along Z: a sandstone cube with a darker strata band, and a kill trigger `GlideKillInset` inside the inner face. A back wall closes the canyon behind the start. The canyon ends at the finish pad's far edge (level 2 continues there in the merged scene). |
| `WallBlock` | private | One wall block from `xMin` to `xMax`; `side` is -1 (left wall) or +1 (right wall). |
| `CanyonFloor` | private | The river bed and river ribbon along the canyon, and the kill slab just above the floor. |
| `RockSlab` | private | A rock slab hanging in the canyon (arch lintel, overhang): visual cube with a mesa cap on top, and a kill trigger `GlideKillInset` inside its underside and front / back faces. |
| `StoneArch` | private | A stone arch spanning the canyon at `z` (its ends sink 1 m into the walls); fly under it. |
| `RockSpire` | private | A rock spire rising from the river bed to `topY` (capsule kill trigger, a small rock tip on top). |
| `GlideLedge` | private | A landing ledge: a solid apron then the checkpoint (or the level 1 finish) pad, both `GlideLedgeSize` wide; a kill trigger in the rock under their 1 m solid tops; and a `GlideLandingZone` over them, the full canyon width, from the top up past the leg's ceiling, so every glide that reaches the ledge ends there. |
| `GlideLaunch` | private | A launch past a pad's +Z edge at `edgeZ`: a `GlideZone` trigger in the air just beyond the edge (ceiling `GlideCeilingAboveLaunch` above the pad top), a pale lip on the edge and white streaks drifting forward as the cue. |
| `AddHawkInCanyon` | private | A hawk centred on the canyon's middle at `z` (plus `offsetX`), at height `y`. |
| `AddHawk` | private | A hawk (Meshy model, else a primitive stand-in), wingspan 2.6 m, flying `pattern` around `centre`. Its kill box (`HawkHitbox`) is smaller than the model. |
| `Strut` | private | A wooden rod (cylinder, no collider) from `a` to `b`, local to `parent`. |
| `MeshyHawk` | private | The baked Meshy hawk, baked once per build (null when the model is missing). |
| `GliderVisual` | private | The glider shown on Sam's back while gliding (original stand-in: a broad pale leaf canopy with a pointed tip, a spine and veins, on a short strut). Built inactive; GlideMode attaches and shows it. Visual only, no colliders. |
| `ValleyScenery` | private | Tall flat-topped sandstone mesas on both sides of the canyon with small dry trees and bushes on top, a second row of taller ones behind, and white wind streaks drifting through. Visual only, shared tinted materials, no shadows. Deterministic for a given `seed`. `ambientStreaks` false leaves out the drifting streaks (the walled glide canyon). |

**เงื่อนไขที่ใช้ในการทำงาน**

- แจ้งจำนวนที่ลบใน Console
- ไม่มีกำแพงหรือฉาก ไม่ต้องทำ
- เอาเฉพาะกำแพงซ้ายขวา ไม่เอาแถบ
- เก็บขอบเขตกำแพง
- ไม่มีกำแพง ไม่ต้องทำ
- ไม่มีอะไรให้เห็น ข้าม
- อยู่นอกช่วงหุบเขา ข้าม
- อยู่นอกกำแพง ใส่รายการลบ
- ข้ามกำแพงคนละฝั่งหรือคนละช่วง z
- มีระยะเลื่อนไหม
- มีการหมุนไหม
- มีโมเดล
- ไม่มีเนินหินด้วย
- มีโมเดล Meshy
- มีโมเดลแผ่นไม้
- ก่อนจุดแรก ใช้ค่าจุดแรก
- เลยจุดสุดท้าย ใช้ค่าจุดสุดท้าย
- ยังไม่ถึง ไปจุดถัดไป
- เส้นชัย
- ยังไม่มีหรือเก่าแล้ว
- ทุกสองช่วง ลดจำนวน triangle
- ไม่เอาเส้นลมก็ข้าม

### MapLevelBuilder.cs

- **class `MapLevelBuilder`** — ตัวสร้างด่าน obby จริงของ story 004 (อุปสรรค ฉาก Shard ที่ซ่อนไว้) ใช้เฉพาะใน Editor. `ObbyTestSceneBuilder` เรียก `Build` / `BuildMerged` ให้ทุกด่านที่มี layout (`HasLayout`). ทุกอย่างคงที่ (พิกัดตายตัว, seed ตายตัว) สร้างซ้ำได้ฉากเหมือนเดิม. ไฟล์นี้เก็บ helper ร่วม ส่วน layout ของแต่ละแมพอยู่ในไฟล์ partial อื่น (Rainforest / Valley / Desert / Glacier). Implements: story-004.
- **struct `Inputs`** — สิ่งที่ `ObbyTestSceneBuilder` ส่งให้ layout.
- **class `Result`** — สิ่งที่ layout ส่งกลับให้ level manager และฉากดูดสภาพอากาศ.
- **class `Context`** — สถานะระหว่างสร้างด่านที่ helper ใช้ร่วมกัน.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `Root` | `Transform` | - | จุดแม่ของด่าน |
| `Finish` | `FinishTrigger` | - | จุดเข้าเส้นชัย |
| `FinishTop` | `Vector3` | - | ตำแหน่งบนแท่นเส้นชัย |
| `HazardTopY` | `float` | `-6f` | ระดับพื้นอันตราย |
| `Level2Lift` | `float` | - | ระยะยกด่าน 2 |
| `Level2StartZ` | `float` | - | จุดเริ่มด่าน 2 |
| `SuctionSpotYaw` | `float` | `180f` | มุมหันตอนดูด |
| `CourseBounds` | `Bounds` | `new Bounds(Vector3.zero, Vector3.zero)` | ขอบเขตเส้นทาง |
| `PadMaterial` | `Material` | - | วัสดุเนินแท่น |
| `PadColorSet` | `int` | `1` | ชุดสีของเนิน |
| `PadCapMaterial` | `Material` | - | วัสดุแผ่นปิดบนเนิน |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `RecomputeCourseBounds` | public | คำนวณ `CourseBounds` ใหม่จากจุดเริ่ม (origin), checkpoint และเส้นชัย. |
| `HasLayout` | internal | True เมื่อด่านนี้มี layout จริง (ไม่งั้นใช้ layout เริ่มต้น). |
| `Build` | internal | สร้าง layout ของด่านเดียวใต้ `Inputs.Root`. ถ้าพังจะ log ชื่อแมพ/ด่านแล้ว throw ต่อ. |
| `BuildLevel` | private | เรียก layout ของแมพ/ด่านใน `ctx` แล้วตรวจว่ามีเส้นชัยและ checkpoint. |
| `AbutGroundSheets` | private | ทั้งสองด่านปูพื้นแผ่นใหญ่แบบเดียวกัน (เช่นทรายดูดทะเลทราย) พอเลื่อนด่าน 2 มาแล้วแผ่นซ้อนกันกระพริบ (z-fighting): เลื่อนแผ่นของด่าน 2 ไป +Z ให้เริ่มตรงที่แผ่นด่าน 1 จบพอดี. |
| `SkirtRaisedGround` | private | ด่าน 2 ถูกยกขึ้น `lift`: ใส่ก้อนทึบใต้แผ่นพื้นแต่ละแผ่น (ภาพอย่างเดียว) ให้ดูเป็นที่ราบสูง ไม่ใช่พื้นลอย. |
| `IsGroundSheet` | private | เป็นแผ่นพื้นใหญ่แบนหรือไม่ |
| `HasMergedLayout` | internal | True เมื่อทั้งด่าน 1 และ 2 ของแมพมี layout ให้ `BuildMerged` สร้างได้. |
| `BuildMerged` | internal | สร้างด่าน 1 และ 2 ของแมพเป็นเส้นทางเดียวต่อเนื่องใต้ `Inputs.Root`: ด่าน 1 ใต้ "Level_L1" (ย้าย "StartPad" เข้าไปด้วย), บันได "Connector", แล้วด่าน 2 ใต้ "Level_L2" เลื่อนมาต่อท้ายเส้นชัยด่าน 1. เส้นชัยด่าน 1 กลายเป็น checkpoint, เส้นชัยด่าน 2 (แท่นสภาพอากาศ) จบด่าน. เก็บ Shard ของด่าน 2 เท่านั้น (แมพละหนึ่ง Shard). ถ้าพังจะ log แล้ว throw. Implements: story-004. |
| `NewLevelRoot` | private | สร้าง GameObject เปล่าใต้ parent |
| `FinishToCheckpoint` | private | สลับ finish trigger ของด่าน 1 เป็น checkpoint บนแท่นเดิม และลบธงเส้นชัยออก. |
| `IslandBottomY` | private | ก้นของเกาะหญ้าชื่อที่ระบุใต้ `scenery` หรือ `fallback`. |
| `CullScenery` | private | ลบลูกตรงของ `scenery` ที่ Z กลางในโลกเข้าเงื่อนไข `drop`. คืนจำนวน. |
| `DestroyChildrenWhere` | private | เก็บลูกตรงของ `parent` ที่เข้าเงื่อนไขก่อน แล้วค่อยลบทั้งหมด. คืนจำนวนที่ลบ. |
| `Prim` | private | สร้าง primitive ไม่มี collider (ยกเว้นขอ) และปิดเงาเป็นค่าเริ่มต้น (งบ WebGL มือถือ). |
| `ReplaceAllMaterials` | private | แทนวัสดุทุกช่องของ renderer ด้วย `material` ตัวเดียว (สีตามภูมิอากาศ). |
| `PlaceModel` | private | วางโมเดล KayKit เป็นฉากภาพอย่างเดียว: ลบ collider, ปิดเงา, แทนวัสดุด้วย `material` (ถ้ามี). ถ้าไม่เจอโมเดลจะเตือนและคืน null. |
| `PlacePrefab` | internal | วาง prefab ของ prop (โมเดล Meshy ใน Assets/Art/Props) เป็นภาพอย่างเดียว: ลบ collider, ปิดเงา, ย่อ/ขยายให้ด้านกว้างสุดเท่า `width`, วางกลางก้น (หรือกลางบนเมื่อ `hangFromTop`) ที่ `anchor`. `material` แทนวัสดุถ้าให้มา. ไม่เจอ prefab คืน null. |
| `CrystalOnlyPrefab` | private | Shard คือคริสตัลล้วน: สำเนาโมเดลคริสตัล Meshy ที่ตัดฐานหินสีเทาออก (สามเหลี่ยมที่ texture ไม่ใช่สีม่วง). สร้างครั้งเดียว ไม่แก้ต้นฉบับ. คืน path prefab ที่ใช้ (ต้นฉบับถ้าสร้างสำเนาไม่ได้). |
| `RecolouredPaletteMat` | private | วัสดุ palette ที่ช่องสีเขียว (หญ้า ใบไม้) ถูกเปลี่ยนเป็น `green` (เช่นขาวหิมะ เขียวน้ำแข็ง); สีเทาและน้ำตาลคงเดิม. palette ใหม่สร้างครั้งเดียวที่ Assets/Art/Props/Palette/forest_texture_&lt;variant&gt;.png. |
| `PaletteMat` | private | วัสดุ palette KayKit ย้อมสีตามภูมิอากาศ |
| `GlowMat` | private | วัสดุสีเรียบที่เรืองแสง (Shard สีม่วง). |
| `AirMat` | private | วัสดุ unlit โปร่งแสง (เส้นลม, เสาอากาศ). ถ้าไม่มี shader URP Unlit ใช้ Lit แทน. |
| `SetFields` | private | ตั้งค่า serialized field ของคอมโพเนนต์ตามชื่อ. รองรับ float, int, bool, string, Vector3, Vector3[], Color, Object reference และ null. ถ้าไม่เจอ field จะ log error พร้อมชื่อ. |
| `Slab` | private | แท่นแบน (แท่นเริ่ม / ที่ลง): box collider คงไว้ให้เล่น ส่วนที่เห็นคือเนินหญ้า KayKit (บนเขียว ข้างหิน) เต็มพื้นที่เดียวกันลงไปถึงน้ำ. |
| `StartIsland` | private | แสดงแท่นเริ่ม (กล่องเทาจาก ObbyTestSceneBuilder) เป็นเนินหญ้าแทน; กล่องยังมี collider. |
| `readonly` | private | รายการเนินกับความสูง |
| `GrassIsland` | private | เนินหญ้า KayKit (ภาพอย่างเดียว) ขยายให้ครอบ `sizeX` x `sizeZ` ยอดหญ้าที่ `topY` ฐานที่ `bottomY`. ไม่มีโมเดลคืน null. |
| `RendererBounds` | private | ขอบเขตรวมของทุก renderer |
| `RemoveSecretBranch` | public | ลบลูกตรงของ `parent` ที่ชื่อขึ้นต้นด้วย "Secret" (แท่น, geyser และเกาะของทางลับ). ใช้กับด่าน 1 ของแมพรวมที่ Shard ถูกลบ. คืนจำนวน. |
| `Pillar` | private | เสาหินโผล่จากน้ำใต้แท่น (ภาพอย่างเดียว; collider อยู่ที่แท่น). |
| `AddFlag` | private | ธงสั้น (เสา + ผ้า) ตั้งบน `groundPoint`; คืน renderer ของผ้า. |
| `HidePad` | private | ซ่อนกล่อง gameplay (ให้เห็นเนินหญ้าใต้มันแทน) และลบธงเส้นชัยสูงแบบเก่า. |
| `AddCheckpoint` | private | Checkpoint: พื้นหญ้าเขียว ไม่มีธง (ถึงแล้ว HUD ขึ้น "Checkpoint!"). |
| `AddFinish` | private | เส้นชัยด่าน 1: พื้นเขียวกับธงสั้นสีม่วงแดง. เส้นชัยด่าน 2 (`weatherDais`): พื้นเขียว, ขั้นบันได และแท่นยก (ไม่มีธง); สภาพอากาศลอยเลยแท่น เดินขึ้นแท่นแล้วเริ่มดูด Sam หันหาสภาพอากาศ (+Z). |
| `FinishShardPickup` | private | ใส่ `ShardPickup` ให้ root ตั้ง mapId / visual แล้วเพิ่มเข้าผลลัพธ์. |
| `AddShard` | private | Shard ที่ซ่อนไว้: คริสตัลม่วงเรืองแสงบน trigger หมุนและลอยขึ้นลง. ใช้โมเดล Meshy ก่อน, ถ้าไม่มีใช้ prefab คริสตัลล้วน, สุดท้ายใช้หินแหลม KayKit ย้อมม่วงเป็นตัวแทน. |

**เงื่อนไขที่ใช้ในการทำงาน**

- รวมเส้นชัย
- ไม่มี Root = ผิดพลาด
- ป่าฝน ด่าน 1
- ป่าฝน ด่าน 2
- หุบเขา ด่าน 1
- หุบเขา ด่าน 2
- ทะเลทราย ด่าน 1
- ทะเลทราย ด่าน 2
- ธารน้ำแข็ง ด่าน 1
- ธารน้ำแข็ง ด่าน 2
- ต้องมีเส้นชัย
- ต้องมี checkpoint
- ไม่มีฉากก็ไม่ต้องทำ
- ข้ามถ้าไม่ใช่แผ่นพื้น
- ต้องเป็นแผ่นพื้น mesh เดียวกัน
- ไม่ซ้อนกันก็ข้าม
- ไม่มีฉากก็จบ
- เอาเฉพาะแผ่นพื้น
- ไม่มีก็ไม่ใช่
- ย้ายเข้าด่าน 1 (StartIsland หามันใต้ In.Root)
- มีขั้นบันไดจึงต้องมีทางลาด
- ยกแล้วเติมฐานใต้พื้น
- ถ้าเปิดการลบฉากซ้อน
- ด่าน 2 มี Shard
- log จำนวนที่ลบ
- … และอีก 32 เงื่อนไข (ดูในโค้ดด้านล่าง)

### MeshyPropBaker.cs

- **class `MeshyPropBaker`** — Bakes the Meshy prop models (Glider, Hawk and generic props under Assets/Art/Props) into game-ready mesh assets in each prop's "Generated" folder: re-oriented, scaled to game metres and cut into parts (glider frame dropped, hawk wings split so they can flap). Returns null when a model is missing so builders keep their primitive stand-ins. Implements: story-004 (Valley glide: Meshy glider and hawks).
- **class `GliderParts`** — The baked glider wing (no frame): origin at the keel under the wing's middle, nose +Z.
- **class `HawkParts`** — The baked hawk: body plus two wings, each wing's origin at its shoulder hinge.
- **class `PropMesh`** — A baked Meshy prop: its largest side is 1 unit, the pivot is the bottom centre; `Size` is its box.
- **class `MeshBuilder`** — Collects unshared triangles (position + uv) and saves them as a mesh asset.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `Mesh` | `Mesh` | - | Mesh ของปีก |
| `Material` | `Material` | - | Material ของปีก |
| `Material` | `Material` | - | Material ของเหยี่ยว |
| `Material` | `Material` | - | Material ของเหยี่ยว |
| `Material` | `Material` | - | Material ของเหยี่ยว |
| `Mesh` | `Mesh` | - | Mesh ของตกแต่ง |
| `Material` | `Material` | - | Material ของตกแต่ง |
| `Size` | `Vector3` | - | ขนาดกล่องของ Mesh |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `BakeGlider` | public | Bakes the Meshy glider's wing, without its frame (null when the model is missing). |
| `BakeHawk` | public | Bakes the Meshy hawk in level flight, facing +Z (null when the model is missing). |
| `BakeProp` | public | Bakes Assets/Art/Props/&lt;folder&gt;/&lt;name&gt;.fbx (with &lt;name&gt;_BaseColor.png) turned by `euler`, scaled so its largest side is 1 and with its pivot at the bottom centre, into Generated/. Baked once per build. Null when the model is missing (callers keep their stand-in). |
| `PlaceProp` | public | Places a baked prop under `parent`: its bottom centre at `localBottomCentre`, stretched to `size` (metres along local X, Y, Z; a 0 component scales with the others, so (0, 0, 2) fits the depth and keeps the proportions). Visual only, no collider. |
| `AddMeshChild` | public | Adds a mesh renderer child (no collider) showing `mesh`. |
| `TryReadModel` | private | อ่านจุด UV และสามเหลี่ยมของโมเดล |
| `TriCentre` | private | จุดกลางของสามเหลี่ยม |
| `SpanX` | private | ความกว้างของจุดตามแกน X |
| `Centre` | private | จุดกลางกล่องครอบของจุดทั้งหมด |
| `GetMaterial` | private | โหลดหรือสร้าง Material พร้อมรูป |
| `EnsureFolder` | private | สร้างโฟลเดอร์ของไฟล์ (หนึ่งชั้น) |
| `Add` | public | เพิ่มหนึ่งจุด |
| `Offset` | public | เลื่อนทุกจุด |
| `Save` | public | สร้าง Mesh แล้วบันทึกเป็นไฟล์ |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่มีโมเดลก็คืน null
- ข้ามส่วนโครงจับของโมเดล
- จุดนี้อยู่ที่โคนปีกไหม
- สะสมจุดโคนปีกซ้าย
- ถ้าเป็นการสร้างรอบใหม่
- มีในแคชแล้วก็ใช้เลย
- ไม่มีไฟล์โมเดล
- ไม่มี Mesh
- Mesh อ่านค่าไม่ได้
- โมเดลแบนเกินไป
- ไม่มี UV ก็ใช้ศูนย์
- ยังไม่มี
- มีอยู่แล้วก็จบ
- ยังไม่มีไฟล์

### ObbyTestSceneBuilder.cs

- **class `ObbyTestSceneBuilder`** — Editor-only tool that builds the obby scenes from primitives (platforms, checkpoints, finish, hazard, player, camera, HUD, panels, touch controls), creates the `ObbyLevelConfig` assets when missing, saves the scenes and adds them to the Build Settings. Obby_Test.unity is the standalone test level; each map is ONE scene (Obby_Rainforest, Obby_Valley, Obby_Desert, Obby_Glacier) whose level 1 and 2 are joined by `MapLevelBuilder.BuildMerged` and end at the in-place suction, with one config and one Shard per map. Batch: -executeMethod WeatherForSale.EditorTools.ObbyTestSceneBuilder.BuildFromCommandLine. Implements: story-001 (Files: Assets/Scenes/Obby_Test.unity); story-002 criterion 5.
- **struct `ObbyTheme`** — Per-level look: scene, config and the climate colours.
- **struct `PlatformSpec`** — ขนาดและตำแหน่งของแท่นหนึ่งแท่น
- **struct `ObbyUiRefs`** — Pieces of the obby UI the loop and the suction stage need.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `HazardTopY` | `float` | - | ความสูงผิวบนของแผ่นอันตราย |
| `HazardTopY` | `float` | - | ความสูงผิวบนของแผ่นอันตราย |
| `Level` | `int` | - | เลขด่าน (0 = ด่านทดสอบ) |
| `MirrorX` | `bool` | - | กลับซ้ายขวาของก้อนหินหรือไม่ |
| `SourceConfigPath` | `string` | - | ไฟล์ค่าที่ใช้คัดลอก |
| `TimeFactor` | `float` | - | ตัวคูณเวลาของด่าน |
| `MapId` | `string` | `> Id.ToLowerInvariant()` | รหัสแมพตัวพิมพ์เล็ก |
| `SceneName` | `string` | `> System.IO.Path.GetFileNameWithoutExten` | ชื่อฉากไม่มีโฟลเดอร์และนามสกุล |
| `Name` | `string` | - | ชื่อแท่น |
| `Canvas` | `Transform` | - | Canvas ของด่าน |
| `CompleteButton` | `Button` | - | ปุ่มบนหน้าผ่านด่าน |
| `HideDuringSuction` | `GameObject[]` | - | HUD ที่ซ่อนตอนดูด |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `BuildFromMenu` | public | Menu entry: builds and saves the obby test scene. |
| `AddReturnLoading` | internal | Menu entry: builds one obby scene per map and adds them to the Build Settings.  หน้าโหลดหลังกด Next ที่ Stage Complete (โหมด Story): แบบเดียวกับตอนวาปเข้าแมพ (แซมวิ่ง) ข้อความ "Returning to the shop..." ลบของเดิมก่อนสร้างใหม่ แล้วผูกเข้า `GameLoopController` |
| `AddReturnLoadingToMapScenes` | public | ใส่หน้าโหลดกลับร้านให้ฉากแมพที่มีอยู่แล้ว โดยไม่ต้องสร้างฉากใหม่ทั้งหมด |
| `BuildMapsFromMenu` | public | สร้างทุกแมพจากเมนู |
| `BuildMaps` | public | Builds one obby scene per map (level 1 and 2 merged) with the `WeatherForSale.Core.GameLoopController` and the in-place suction (`SuctionStageBuilder`). Also callable from batch mode. The scenes are appended to the Build Settings (the Shop stays scene 0); the retired per-level scenes and the retired Suction scene are taken out. MapCatalog scene names and GameLoopConfig.levelsPerMap (1) are brought in line. |
| `SyncLoopAssets` | private | Points every MapCatalog entry at its map's merged scene and sets one obby level per map. |
| `BuildMapsFromCommandLine` | public | Batch-mode entry point for `BuildMaps` (-executeMethod). Exits non-zero on failure. |
| `BuildFromCommandLine` | public | Batch-mode entry point (-executeMethod). Exits non-zero on failure. |
| `RunOrExit` | private | รันงานสร้าง ถ้าพังให้ปิด Unity พร้อมรหัสผิดพลาด |
| `Build` | private | สร้างฉากด่านหนึ่งฉาก |
| `CreatePlatform` | internal | สร้างแท่นกล่อง |
| `CreateTriggerChild` | private | สร้างกล่องตรวจจับเหนือแท่น |
| `CreateCheckpoint` | internal | สร้างแท่นจุดเซฟ |
| `CreateFinish` | internal | สร้างแท่นเส้นชัยพร้อมธง |
| `CreateVisual` | private | A primitive for looks only (collider removed), placed at a world or local position. |
| `LoadSheetSprite` | internal | โหลด Sprite จากชีต UI |
| `BuildUi` | private | Builds the HUD, touch controls and panels. When `inLoop` is true the Level Complete panel's button is left for the GameLoopController (Next) instead of the HUD's restart. When `hasSuction` is true the Level Complete panel is not shown at all (the suction starts in place instead). |
| `AddControlImage` | private | Sets a touch-control image: the sheet sprite at `alpha`, else the fallback at `fallbackAlpha`. |
| `Place` | private | Anchors at `anchor` with the given pivot, position and size. |
| `GlideHintRow` | private | One glide hint row at `y` (from the hint's bottom): a white round badge holding the key (dark text) and a white outlined label to its right. Returns the key text; the label comes out. |
| `CreateRect` | internal | สร้างวัตถุ UI เปล่า |
| `Stretch` | internal | ยืดให้เต็มพ่อ |
| `SetCentered` | internal | วางกลางพ่อด้วยขนาดที่กำหนด |
| `PlaceCentered` | internal | วางกลางพ่อแล้วเลื่อนไป |
| `CreateText` | internal | สร้างข้อความ |
| `CreatePanel` | internal | สร้างแผงเต็มจอ |
| `CreateWoodButton` | private | ปุ่มไม้ขอบทอง ตัวอักษรครีมขอบน้ำตาล (แบบหน้าผลบอส) ขนาด 400 x 130 |
| `CreateButton` | internal | สร้างปุ่มมีข้อความ |
| `AddPlayerVisual` | internal | Puts the rigged Sam model under the player with an Animator Controller (idle/walk/run blend + jump) driven by `PlayerAnimator`. Falls back to a capsule + facing marker when the Sam assets are missing. |
| `AddPlaceholderBody` | private | ตัวแทนแคปซูลเมื่อไม่มีโมเดล |
| `GetOrCreateSamController` | private | Builds (or rebuilds) Sam.controller: a Locomotion blend tree on "Speed" (0 idle, 0.35 walk, 1 run) and a Jump state entered by the "Jump" trigger or by falling, left on landing. Returns null when any clip is missing. |
| `AddTransition` | private | เพิ่มการเปลี่ยนท่าแบบไม่รอจบท่า |
| `TrimJumpClip` | private | ตัดช่วงท่ากระโดดในไฟล์นำเข้า |
| `LoadClip` | private | โหลดท่าทางจากไฟล์ของแซม |
| `GetOrCreateConfig` | private | Loads the config at `path` (designer tuning is kept), or creates it. A merged map config (`mergeParts` = the map's old level 1 and 2 configs) starts as a copy of the first part with levelTimeSeconds = the sum of the parts' time limits. |
| `GetOrCreateMaterial` | internal | โหลดหรือสร้าง Material สีเดียว |
| `EnsureFolder` | internal | สร้างโฟลเดอร์ถ้ายังไม่มี |
| `RemoveFromBuildSettings` | private | เอาฉากออกจาก Build Settings |
| `AddToBuildSettings` | internal | ใส่ฉากใน Build Settings |
| `SetRefs` | internal | ใส่ค่าอ้างอิงให้ฟิลด์ที่บันทึกได้ |
| `SetInt` | private | ใส่ค่าจำนวนเต็ม |
| `SetString` | private | ใส่ค่าข้อความ |
| `SetProperty` | private | หาฟิลด์แล้วใส่ค่า |
| `SetRefArray` | internal | ใส่รายการอ้างอิงให้ฟิลด์อาร์เรย์ |

**เงื่อนไขที่ใช้ในการทำงาน**

- ผู้ใช้ยกเลิกการบันทึกฉากเดิม
- ไม่มี Canvas หรือลูปเกม
- ลบ
- ไม่ครบก็ข้าม
- มีรายการแมพ
- ข้ามช่องว่าง
- ชี้ไปที่ฉากที่รวมแล้ว
- แมพที่มีด่านรวม
- มีด่านเดี่ยว
- มีด่านจริง
- ด่าน 2 ถูกยกสูงขึ้น
- ป่าฝนฟ้าหม่นเทาทั้งวัน
- แผ่นอันตรายชั้นบน
- กับดักของด่าน
- ใช้ปุ่มเริ่มต้นถ้ายังไม่มี
- อยู่ในลูปเกม
- มีการดูดท้ายด่าน
- วางตำแหน่งในโลก
- ไม่มีภาพปุ่ม
- ในลูปเกมเป็นปุ่มถัดไป (ข้อความตั้งตอนเล่น)
- ไม่มีโมเดลหรือท่าทาง
- ไม่มีก็เพิ่ม
- ขาดท่าใดท่าหนึ่ง
- มีไฟล์เก่า
- ไม่มีไฟล์
- … และอีก 18 เงื่อนไข (ดูในโค้ดด้านล่าง)

### ShopSceneBuilder.cs

- **class `ShopSceneBuilder`** — Editor-only tool that builds the first-person shop scene: crops the map and bottle art into sprites, creates the shop data assets, places the counter props, customer points, a placeholder shop shell, town dressing and the full UI (Dialog, map panel, Achievement book, Pause, Loading, End of day), then saves Assets/Scenes/Shop.unity and puts it first in Build Settings. Refuses to run when Shop.unity already exists (the scene is hand-arranged). Batch: -executeMethod WeatherForSale.EditorTools.ShopSceneBuilder.BuildFromCommandLine. Implements: story-002 (Files: Assets/Scenes/Shop.unity).
- **struct `CropRegion`** — ช่องที่จะตัดจากรูปต้นฉบับ
- **struct `MapSpec`** — ข้อมูลตั้งต้นของแผนที่
- **struct `CustomerSpec`** — ข้อมูลตั้งต้นของลูกค้า
- **struct `DressingSpec`** — ต้นไม้ตกแต่งหนึ่งต้น
- **class `UiSprites`** — รวม Sprite ของ UI

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `Name` | `string` | - | ชื่อไฟล์ที่ได้ |
| `GridPosition` | `Vector2` | - | ตำแหน่งในตาราง (ใช้เมื่อไม่มีรูปกระดาน) |
| `GridPosition` | `Vector2` | - | ตำแหน่งในตาราง (ใช้เมื่อไม่มีรูปกระดาน) |
| `Hints` | `string[][]` | - | คำใบ้สามระดับ: คลุมเครือ แคบลง ชัดเจน |
| `Hints` | `string[][]` | - | คำใบ้สามระดับ: คลุมเครือ แคบลง ชัดเจน |
| `File` | `string` | - | ชื่อไฟล์โมเดล |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `MapSceneName` | private | ชื่อฉากด่านของแต่ละแผนที่ |
| `PaintedMapRect` | internal | กรอบของแผนที่ที่วาดบนกระดาน |
| `AddCounterBottleVariants` | public | Gives the counter bottle one generated model per weather (Props/Bottles/Bottle{Rain,Wind,Sun,Snow}.fbx), as tall as the old model, plus a `CounterBottleVariants` that shows the one for the map just played. The old model stays as the fallback; the click collider stays on the bottle. Safe to run again. |
| `SavePausePrefab` | internal | Saves the shop's menu button + Pause panel as a prefab so every gameplay scene gets the same one. |
| `AddPauseMenu` | public | Adds the shared menu button + Pause panel (`PausePrefabPath`) on top of a gameplay canvas. Logs a warning and does nothing when the prefab is missing (build the Shop scene first). Usage: ShopSceneBuilder.AddPauseMenu(canvasGo.transform); |
| `SceneLocked` | private | ฉากร้านมีอยู่แล้วหรือไม่ |
| `BuildFromMenu` | public | Menu entry: builds and saves the shop scene (only when Shop.unity is missing). |
| `BuildFromCommandLine` | public | Batch-mode entry point (-executeMethod). Exits non-zero on failure. |
| `Build` | private | สร้างฉากร้านทั้งหมด |
| `GetOrCreateMapCatalog` | private | โหลดหรือสร้างรายการแผนที่ |
| `GetOrCreateRoster` | private | โหลดหรือสร้างรายชื่อลูกค้า |
| `CropImage` | private | ตัดรูปเป็นชิ้นๆ |
| `ConfigureSprite` | private | ตั้งค่านำเข้าเป็น Sprite |
| `LoadSprite` | private | โหลด Sprite |
| `LoadUiSprites` | private | โหลด Sprite ของ UI ทั้งชุด |
| `SetupLighting` | private | ตั้งแสงของฉาก |
| `CreatePointLight` | private | สร้างไฟตะเกียง |
| `BuildShell` | private | Placeholder shop building: floor, walls, ceiling, front posts, header beam, striped awning, street. |
| `Cube` | private | สร้างกล่องไม่มี collider |
| `Box` | private | กล่องของตัวร้าน (ไม่ทอดเงา) |
| `BuildNature` | private | วางต้นไม้ KayKit |
| `GetOrCreateKayKitMaterial` | private | วัสดุลายของ KayKit |
| `BuildTown` | private | The storybook town across the square, seen over the counter: a fountain, lamps, flower barrels and market stalls near the shop, blue-roofed houses round the square and castle towers behind (missing models are skipped). |
| `BuildBookStandIn` | private | The Achievement book on the counter (the user kept this stand-in): blue cover, cream pages, gold star. |
| `BookPart` | private | ชิ้นส่วนของสมุด |
| `PlacePrefab` | private | วาง prefab |
| `WorldBounds` | private | กรอบรวมของทุกตัววาด |
| `AddFittedCollider` | private | Adds a BoxCollider on the root that wraps all child renderers, scaled by `padding`. |
| `CreatePoint` | private | สร้างจุดอ้างอิง |
| `BuildUi` | private | สร้าง UI ทั้งหมดของร้าน |
| `GetOrCreateUncleJohn` | private | Uncle John as a CustomerData (his model; the Story controller walks him to the counter). |
| `CreateVolumeRow` | private | สร้างแถวปรับเสียง |
| `CreateTextButton` | private | สร้างปุ่มมีข้อความ |
| `CreateIconButton` | private | สร้างปุ่มไอคอน |
| `CreateOverlay` | private | Full-screen dim layer that also blocks clicks to the 3D scene behind it. |
| `CreateCard` | private | สร้างการ์ด |
| `AddImage` | private | เพิ่มรูป |
| `CreateRect` | private | สร้างวัตถุ UI ว่าง |
| `Stretch` | private | ยืดเต็มพ่อ |
| `PlaceCentered` | private | วางโดยยึดกลางพ่อ |
| `CreateText` | private | สร้างข้อความ |
| `GetOrCreateMaterial` | private | โหลดหรือสร้างวัสดุสี |
| `EnsureFolder` | private | สร้างโฟลเดอร์ถ้ายังไม่มี |
| `AppendToBuildSettings` | private | Puts the scene first in Build Settings (the game starts in the shop) and drops the template SampleScene. |
| `BuildSamLoading` | internal | หน้าโหลดแบบเดียวกับตอนวาปเข้าแมพ (พื้นดำ แซมวิ่งบน RenderTexture) แต่ไม่มีชื่อแมพ ข้อความเป็น `label` ใช้ในหน้าแรก (ก่อนคัตซีน) และฉากแมพ (กลับร้าน) เวทีของแซมมีไฟของตัวเอง เปิดเฉพาะตอนหน้าโหลดโชว์ |
| `GetOrCreateLoadingTexture` | private | โหลดหรือสร้าง RenderTexture |
| `BuildLoadingStage` | private | Builds the stage far below the shop (the stage camera's short far plane keeps the shop out of its picture): Sam in the rig, turned to face screen-left, and a side-on camera. The shop's sun lights him. |
| `FindField` | private | หาช่องที่บันทึกได้ (แจ้งถ้าไม่เจอ) |
| `SetRefs` | private | ผูก reference หลายช่อง |
| `SetFloat` | private | ตั้งค่าทศนิยมหนึ่งช่อง |
| `SetRefArray` | private | ผูก reference แบบอาร์เรย์ |
| `SetPointerTargets` | private | ตั้งของที่คลิกได้ |

**เงื่อนไขที่ใช้ในการทำงาน**

- เลือกตามรหัสแผนที่
- ลบของเก่าก่อน
- ขยายกรอบรวม
- ไม่มีโมเดลก็ข้าม
- ไม่มีสักขวดก็เลิก
- Renderer บนตัวขวดเอง ซ่อนถาวร
- ยังไม่มี prefab
- ยังไม่มีฉาก สร้างได้
- มีฉากแล้วไม่สร้าง
- ผู้ใช้ยกเลิกการบันทึก
- ปรับขนาดลูกแก้ว
- ปรับขนาดก่อนใส่ collider
- มีขวด
- ใช้ปุ่มเริ่มต้นถ้ายังไม่มี
- มีแล้วใช้ของเดิม (เก็บค่าที่ปรับไว้)
- ยังไม่มี
- ข้ามช่องว่าง
- ไม่ตรงก็ข้าม
- เปลี่ยนรูปตัดเก่าเป็นรูปวาด
- ใส่รูปขวดถ้ายังไม่มี
- ยังไม่มีโมเดล
- เตือนถ้าไม่เจอ
- มีแต่ว่าง
- ไม่เจอรูป
- อ่านรูปไม่ได้
- … และอีก 25 เงื่อนไข (ดูในโค้ดด้านล่าง)

### SuctionStageBuilder.cs

- **class `SuctionStageBuilder`** — Editor-only helper used by `ObbyTestSceneBuilder` for every map's level-2 scene: adds the in-place suction stage (SuctionSpot, weather orb, two streak particle systems, `SuctionStage` and `SuctionMinigame`) and its UI on the obby canvas (key prompt, gauge, tap button, Weather Collected and Complete screens). Creates SuctionConfig, SuctionStrings and the orb / streak materials when missing (designer tuning is kept). Implements: story-003 change request (suction in place at the end of level 2).
- **class `UiSprites`** — รวม Sprite ที่ UI การดูดใช้
- **struct `StageInputs`** — What the level-2 scene hands over to build the stage.

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `Canvas` | `Transform` | - | Canvas ที่จะใส่ UI |
| `SpotPosition` | `Vector3` | - | จุดที่แซมยืนตอนดูด |
| `SpotYaw` | `float` | - | ทิศที่แซมหันตอนดูด |
| `MapId` | `string` | - | รหัสแมพของฉาก |
| `Player` | `PlayerController` | - | ตัวผู้เล่น |
| `FollowCamera` | `ThirdPersonCamera` | - | กล้องตามตัว (ปิดตอนดูด) |
| `ViewCamera` | `Transform` | - | Transform ของกล้องฉาก |
| `Loop` | `GameLoopController` | - | ตัวควบคุมลูปเกมของฉาก |
| `HideDuringSuction` | `GameObject[]` | - | HUD ที่ซ่อนตอนดูด |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `readonly` | private | Starting per-map orb and streak colours for a newly created SuctionConfig; tune in the asset. |
| `Build` | public | Builds the stage into the open scene and returns its `SuctionStage`. |
| `OrbModelFor` | private | The Meshy weather orb for a map id (Rainforest rain, Valley wind, Desert sun, Glacier snow), or null. |
| `CreateStreaks` | internal | สร้างระบบอนุภาคเส้นแสง |
| `BuildUi` | private | สร้าง UI ของการดูด |
| `CreateStatRow` | private | One "icon, label, value" row of the Complete card at height `y`; returns the icon. |
| `CreateHeader` | private | สร้างป้ายหัวข้อบนการ์ด |
| `PlaceOnHeaderFace` | internal | Fits a title inside the header signboard's flat navy face (x 99-1101, y 143-298 of 1200 x 369). |
| `CreateFittedImage` | private | A centred image that keeps its sprite's aspect. |
| `CreateBoldText` | private | สร้างข้อความตัวหนาวางกลาง |
| `AddOutline` | private | ใส่ขอบสีเข้มให้ตัวอักษร |
| `CreateTextButton` | private | สร้างปุ่มมีข้อความ |
| `CreateOverlay` | private | Full-screen dim layer that also blocks clicks behind it. |
| `CreateCard` | private | สร้างการ์ดพื้นหลัง |
| `AddImage` | private | เพิ่มภาพให้วัตถุ UI |
| `CreateRect` | private | สร้างวัตถุ UI เปล่า |
| `Stretch` | private | ยืดให้เต็มพ่อ |
| `PlaceCentered` | private | วางกลางพ่อพร้อมเลื่อนและขนาด |
| `PlaceCorner` | private | Anchored and pivoted at a screen corner (`corner` 0/1 per axis), offset inward by `offset`. |
| `CreateText` | private | สร้างข้อความ |
| `GetOrCreateConfig` | internal | โหลดหรือสร้างค่าปรับแต่งการดูด |
| `GetOrCreateOpenBottlePrefab` | internal | The empty bottle Sam holds is open: a copy of Bottle.prefab whose mesh has the cork removed (every triangle above `CorkStartFraction` of the model's height). The original model and prefab are not changed. Returns the original when the copy cannot be made. |
| `GetOrCreateOrbMaterial` | private | URP Lit, transparent, glossy: the see-through weather orb. Its colour is set per map at runtime. |
| `GetOrCreateStreakMaterial` | internal | URP Particles/Unlit, additive, untextured: thin glowing streaks (colour comes from the particles). |
| `GetOrCreateMaterial` | private | โหลดหรือสร้าง Material ด้วย Shader ที่ระบุ |
| `MakeTransparent` | private | Sets URP's transparent surface options from script (what the material inspector would set). |
| `SetFloatIfPresent` | private | ตั้งค่าเมื่อ Material มีค่านั้น |
| `LoadUiSprites` | private | โหลด Sprite ทั้งหมดของ UI |
| `LoadSprite` | private | Loads a UI sprite. All of them live under Assets/Art/UI/, whose import settings (borders) UiSheetImporter owns. |
| `EnsureFolder` | private | สร้างโฟลเดอร์ถ้ายังไม่มี |
| `SetRefs` | private | ใส่ค่าอ้างอิงให้ฟิลด์ที่บันทึกได้ |
| `SetRefArray` | private | ใส่รายการอ้างอิงให้ฟิลด์อาร์เรย์ |

**เงื่อนไขที่ใช้ในการทำงาน**

- เตือนเมื่อไม่มีขวด
- มีโมเดลจาก Meshy
- ขอบหนาขึ้น
- มีแล้วใช้ของเดิม (เก็บค่าที่ดีไซเนอร์ปรับ)
- มีแล้วใช้ของเดิม
- มีแล้วใช้เลย
- ไม่มีขวดเลย
- ไม่มี Mesh ใช้ต้นฉบับ
- เป็นจุก ตัดทิ้ง
- ผิวมันวาว
- ไม่เจอ Shader
- มีค่าก็ตั้ง
- เตือนเมื่อไม่เจอ
- มีแล้วก็จบ
- ไม่เจอฟิลด์

### TimerStyleApplier.cs

- **class `TimerStyleApplier`** — Gives the timer of every existing obby scene the small wooden plate of the boss arena, in place (no course is rebuilt). New builds get the same plate from `ObbyTestSceneBuilder`.

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Apply` | public | Menu entry. |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่ใช่ฉากด่านก็ข้าม
- เจอตัวจับเวลาแล้วหยุด
- ไม่มีตัวจับเวลา
- ใส่ป้ายไปแล้ว
- ระยะเงา
- เปลี่ยนตัวจับเวลาเป็นป้าย

### TownDressing.cs

- **class `TownDressing`** — Places the storybook-town Meshy models (Assets/Art/Props/Town/&lt;Model&gt;/: houses, towers, street lamps, fountain, market stalls, flower barrels) for the Shop backdrop and the Tempest arena. Visual only, no colliders. A model that is not downloaded is skipped.

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Place` | public | Places every piece under a new `rootName` object. The first `lampLights` street lamps also get a warm point light in their lanterns. |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่มีโมเดลก็ข้าม
- ใส่ไฟเฉพาะเสาไฟที่ยังมีโควตา

### UiSheetImporter.cs

- **class `UiSheetImporter`** — Sets the import settings of the sliced UI sprite sheet (Assets/Art/UI/Sheet) and the other UI art: Sprite, no mip maps, uncompressed with bilinear filtering (block compression broke the small pieces' edges when scaled up), and 9-slice borders on the stretchable panels, buttons and bars. The pieces were cut from Docs/Reference/Weather for Sale UI Sprite Sheet.png.

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Apply` | public | Menu entry: (re)applies the import settings. |
| `ConfigureFolder` | private | ตั้งค่าทุกรูปในโฟลเดอร์ |
| `Configure` | private | ตั้งค่านำเข้ารูปเดียว |

**เงื่อนไขที่ใช้ในการทำงาน**

- หาขอบจากตาราง
- ไม่ใช่รูปก็เลิก

### WebGlBuilder.cs

- **class `WebGlBuilder`** — Builds the game for WebGL (itch.io / a phone browser) into Builds/WebGL with Brotli compression and the decompression fallback on (some static servers skip the Content-Encoding header), using the enabled Build Settings scenes, then zips it for itch.io. Menu: Weather For Sale / Build WebGL. Batch: -executeMethod WeatherForSale.EditorTools.WebGlBuilder.BuildFromCommandLine. Implements: story-001 criterion 7 (WebGL build to test on PC and phone).

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `ResetSavedProgress` | public | Clears the saved progress on this machine, so the next play starts like a brand-new player. |
| `BuildFromMenu` | public | Menu entry: starts the build after the current editor operation finishes. |
| `BuildFromCommandLine` | public | Batch-mode entry point. Exits non-zero on failure. |
| `Build` | public | Applies the WebGL settings and builds. Returns true on success. |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่มีฉาก
- บิลด์ไม่ผ่าน ไม่ต้องทำ zip
- ลบ zip เก่าก่อน

## โค้ดทั้งหมด

โค้ดเต็มของทุก script ในโฟลเดอร์นี้ ทุกบรรทัดมีคำอธิบายภาษาไทยท้ายบรรทัด (`// ...`)

<details>
<summary><b>BossSceneBuilder.cs</b> (966 บรรทัด)</summary>

```csharp
using UnityEditor; // ใช้ API ของ Editor (AssetDatabase, MenuItem)
using UnityEditor.SceneManagement; // ใช้สร้างและบันทึกฉาก
using UnityEngine; // API หลักของ Unity
using UnityEngine.EventSystems; // EventSystem สำหรับ UI
using UnityEngine.InputSystem.UI; // โมดูลรับ input ของ UI แบบ Input System
using UnityEngine.UI; // คอมโพเนนต์ UI (Image, Text, Button)
using WeatherForSale.Boss; // ระบบบอส Tempest
using WeatherForSale.Obby; // ผู้เล่นและกล้องจากด่าน obby
using WeatherForSale.Suction; // ระบบดูดสภาพอากาศ
using WeatherForSale.UI; // ปุ่มสัมผัสและ UI ร่วม

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor ของเกม
{
    /// <summary>
    /// สร้างฉาก Assets/Scenes/Boss_Tempest.unity: ลานบอสเหนือท้องฟ้าพายุ, Sam, Tempest, ขวดสีม่วง,
    /// HUD บอส, ปุ่มสัมผัส และไฟล์ BossConfig กับท่าโจมตี (ไฟล์ที่มีอยู่แล้วเก็บค่าที่จูนไว้).
    /// เมนู: Weather For Sale / Build Boss Scene. (story-008)
    /// </summary>
    public static class BossSceneBuilder // คลาสสร้างฉากบอส
    {
        private const string ScenePath = "Assets/Scenes/Boss_Tempest.unity"; // ที่เก็บไฟล์ฉากบอส
        private const string DataFolder = "Assets/Data/Boss"; // โฟลเดอร์ข้อมูลบอส
        private const string ConfigPath = DataFolder + "/BossConfig.asset"; // ไฟล์ค่าตั้งบอส
        private const string PlayerConfigPath = DataFolder + "/BossPlayerConfig.asset"; // ค่าตั้งผู้เล่นในฉากบอส
        private const string SourcePlayerConfig = "Assets/Data/ObbyLevelConfig_Valley.asset"; // ต้นแบบค่าผู้เล่นที่จะคัดลอก
        private const string MaterialFolder = "Assets/Materials/Boss"; // โฟลเดอร์วัสดุของบอส
        private const string TempestPrefab = "Assets/Art/Characters/Tempest/Tempest.prefab"; // โมเดลบอส Tempest
        private const string BottlePrefab = "Assets/Art/Props/Bottle/Bottle.prefab"; // โมเดลขวดสำรอง
        private const string Sheet = "Assets/Art/UI/Sheet/"; // โฟลเดอร์รูป UI หลัก
        private const float BossHeightMetres = 13f; // ความสูงบอส (เมตร)

        // สีคืนพายุ (ฉาก "Tempest ปรากฏตัว")
        private static readonly Color StormAmbient = new Color(0.34f, 0.27f, 0.46f); // แสงรอบข้างสีม่วง
        private static readonly Color StormMoon = new Color(0.66f, 0.55f, 0.92f); // แสงจันทร์ม่วงอ่อน
        private static readonly Color StormFog = new Color(0.20f, 0.12f, 0.30f); // สีหมอกม่วงเข้ม
        private const string StormSkyPath = "Assets/Art/Boss/StormSky.png"; // รูปท้องฟ้าพายุ
        private const string ArenaPavingPath = "Assets/Art/Boss/ArenaPaving.png"; // รูปพื้นหินปูถนน
        /// <summary>ระยะที่ลายพื้นหินซ้ำหนึ่งรอบบนลาน (เมตร).</summary>
        private const float PavingTileMetres = 5f; // ลายหินซ้ำทุก 5 เมตร

        /// <summary>ดาวพิเศษของด่านลับ (รูปเต็ม).</summary>
        internal const string SecretStarPath = "Assets/Art/UI/Story/StarSecret.png"; // รูปดาวลับแบบได้แล้ว
        /// <summary>ดาวพิเศษของด่านลับ (รูปว่าง).</summary>
        internal const string SecretStarEmptyPath = "Assets/Art/UI/Story/StarSecretEmpty.png"; // รูปดาวลับแบบยังไม่ได้

        private static Mesh arenaDisc; // mesh จานกลมที่ใช้ร่วมกันหลายชิ้น

        /// <summary>เมนู: สร้างและบันทึกฉากบอส.</summary>
        [MenuItem("Weather For Sale/Build Boss Scene")] // เพิ่มเมนูใน Editor
        public static void BuildFromMenu() // เรียกจากเมนู
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; // ถามให้บันทึกฉากเดิมก่อน ถ้ายกเลิกก็หยุด
            Build(); // สร้างฉาก
        }

        /// <summary>ทางเข้าแบบ batch (-executeMethod). ออกด้วยรหัส 1 ถ้าล้มเหลว.</summary>
        public static void BuildFromCommandLine() // เรียกจาก command line
        {
            try { Build(); } // ลองสร้างฉาก
            catch (System.Exception e) // ถ้าเกิดข้อผิดพลาด
            {
                Debug.LogException(e); // พิมพ์ข้อผิดพลาด
                EditorApplication.Exit(1); // ปิด Unity พร้อมรหัสล้มเหลว
            }
        }

        private static void Build() // สร้างฉากบอสทั้งหมด
        {
            foreach (string folder in new[] { "Assets/Data", DataFolder, "Assets/Materials", MaterialFolder, "Assets/Scenes" }) // โฟลเดอร์ที่ต้องมี
                ObbyTestSceneBuilder.EnsureFolder(folder); // สร้างโฟลเดอร์ถ้ายังไม่มี
            AssetDatabase.Refresh(); // ให้ Unity เห็นโฟลเดอร์ใหม่

            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // เปิดฉากว่างใหม่

            arenaDisc = GetOrCreateDiscMesh(); // เตรียม mesh จานกลม
            BossConfig config = CreateConfigAssets(); // เตรียมค่าตั้งบอส
            ObbyLevelConfig playerConfig = GetOrCopyPlayerConfig(); // เตรียมค่าตั้งผู้เล่น
            Material skyMat = GetOrCreateSkyMaterial(); // วัสดุท้องฟ้าพายุหมุน
            Material playerMat = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_Player", new Color(1f, 0.45f, 0.1f)); // วัสดุสีส้มของผู้เล่น
            Material whiteMat = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_White", Color.white); // วัสดุสีขาว

            // คืนพายุเหนือจัตุรัสเมือง: แสงม่วง จันทร์ม่วงสลัว หมอกม่วงกลืนเมืองไกล
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; // แสงรอบข้างสีเดียว
            RenderSettings.ambientLight = StormAmbient; // สีแสงรอบข้าง
            RenderSettings.fog = true; // เปิดหมอก
            RenderSettings.fogMode = FogMode.Linear; // หมอกเพิ่มแบบเส้นตรง
            RenderSettings.fogColor = StormFog; // สีหมอก
            RenderSettings.fogStartDistance = 45f; // หมอกเริ่มที่ 45 เมตร
            RenderSettings.fogEndDistance = 190f; // หมอกทึบสุดที่ 190 เมตร

            // --- แสงและท้องฟ้า
            var lightGo = new GameObject("Directional Light"); // วัตถุแสงหลัก
            lightGo.transform.rotation = Quaternion.Euler(52f, -30f, 0f); // มุมของแสง
            var sun = lightGo.AddComponent<Light>(); // ใส่คอมโพเนนต์แสง
            sun.type = LightType.Directional; // แสงทิศทางแบบดวงจันทร์
            sun.color = StormMoon; // สีแสงจันทร์
            sun.intensity = 0.8f; // ความสว่าง
            sun.shadows = LightShadows.Soft; // เงานุ่ม

            var skyRoot = new GameObject("Sky"); // ตัวแม่ของท้องฟ้า
            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere); // ทรงกลมท้องฟ้า
            sphere.name = "SkySphere"; // ตั้งชื่อ
            sphere.transform.SetParent(skyRoot.transform, false); // ไว้ใต้ Sky
            sphere.transform.localScale = Vector3.one * 600f; // ขยายให้ครอบทั้งฉาก
            Object.DestroyImmediate(sphere.GetComponent<Collider>()); // ลบ collider ออก (แค่ภาพ)
            var sphereRenderer = sphere.GetComponent<MeshRenderer>(); // ตัววาดทรงกลม
            sphereRenderer.sharedMaterial = skyMat; // ใส่วัสดุท้องฟ้า
            sphereRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // ไม่ทอดเงา
            sphereRenderer.receiveShadows = false; // ไม่รับเงา
            var sky = skyRoot.AddComponent<BossSky>(); // สคริปต์ควบคุมท้องฟ้าบอส
            ObbyTestSceneBuilder.SetRefs(sky, ("skyRenderer", sphereRenderer), ("sun", sun)); // ผูกตัววาดและแสง
            var skySo = new SerializedObject(sky); // เปิดค่าที่ serialize ของท้องฟ้า
            SerializedProperty stormSunProp = skySo.FindProperty("stormSun"); // หาช่องสีแสงตอนพายุ
            if (stormSunProp != null) { stormSunProp.colorValue = StormMoon; skySo.ApplyModifiedPropertiesWithoutUndo(); } // ตั้งเป็นสีจันทร์พายุ

            // --- ลาน (ผิวบนที่ y = 0) และจัตุรัสเมืองรอบ ๆ
            BuildArena(config.arenaRadius); // สร้างลานต่อสู้
            BuildStormTown(config.arenaRadius); // สร้างเมืองรอบลาน
            var center = new GameObject("ArenaCenter").transform; // จุดกลางลาน (อยู่ที่ 0,0,0)
            var start = new GameObject("PlayerStart").transform; // จุดเกิดผู้เล่น
            start.position = new Vector3(0f, 0.25f, -config.arenaRadius * 0.3f); // วางค่อนไปทางใต้ของลาน

            // --- กล้อง
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" }; // กล้องหลัก
            var cam = camGo.AddComponent<Camera>(); // ใส่คอมโพเนนต์กล้อง
            cam.clearFlags = CameraClearFlags.SolidColor; // พื้นหลังสีเรียบ
            cam.backgroundColor = Color.black; // พื้นหลังดำ
            cam.nearClipPlane = 0.3f; // ระยะใกล้มากขึ้น ลวดลายพื้นจะได้ไม่กะพริบ
            cam.farClipPlane = 800f; // มองได้ไกล 800 เมตร
            camGo.AddComponent<AudioListener>(); // ตัวรับเสียง
            var thirdPerson = camGo.AddComponent<ThirdPersonCamera>(); // กล้องบุคคลที่สาม

            // --- ผู้เล่น
            var playerGo = new GameObject("Player"); // วัตถุผู้เล่น
            playerGo.transform.position = start.position; // วางที่จุดเกิด
            var cc = playerGo.AddComponent<CharacterController>(); // ตัวควบคุมการเดิน
            cc.height = 1.7f; // สูง 1.7 เมตร
            cc.radius = 0.3f; // รัศมีตัว
            cc.center = new Vector3(0f, 0.85f, 0f); // จุดกลางลำตัว
            cc.stepOffset = 0.3f; // ก้าวขึ้นขั้นได้สูงสุด
            cc.slopeLimit = 50f; // เดินขึ้นทางลาดได้ถึง 50 องศา
            var body = playerGo.AddComponent<Rigidbody>(); // Rigidbody ไว้ชนของ
            body.isKinematic = true; // ไม่ให้ฟิสิกส์ดันตัว
            body.useGravity = false; // ไม่ใช้แรงโน้มถ่วงของ Rigidbody
            var player = playerGo.AddComponent<PlayerController>(); // สคริปต์ควบคุมผู้เล่น
            ObbyTestSceneBuilder.AddPlayerVisual(playerGo, player, playerMat, whiteMat); // ใส่โมเดล Sam
            ObbyTestSceneBuilder.SetRefs(player, ("config", playerConfig), ("cameraReference", camGo.transform)); // ผูกค่าตั้งและกล้อง
            ObbyTestSceneBuilder.SetRefs(thirdPerson, ("config", playerConfig), ("target", playerGo.transform)); // ให้กล้องตามผู้เล่น
            camGo.transform.position = playerGo.transform.position + new Vector3(0f, 4f, -7f); // วางกล้องหลังผู้เล่น
            camGo.transform.LookAt(playerGo.transform.position + Vector3.up * 1.5f); // หันกล้องมองผู้เล่น

            // --- ขวด (ซ่อนจนกว่าจะดูดบอส)
            var bottleRoot = new GameObject("PurpleBottle"); // ตัวแม่ของขวดม่วง
            bottleRoot.transform.position = new Vector3(3.2f, 0f, start.position.z + 1.5f); // วางข้างจุดเกิด
            MeshyPropBaker.PropMesh purpleBottle = MeshyPropBaker.BakeProp("Bottles", "BottlePurple", MeshyPropBaker.ZUpFacingCamera); // โหลดโมเดลขวดม่วงจาก Meshy
            GameObject bottleAsset = purpleBottle != null ? null : AssetDatabase.LoadAssetAtPath<GameObject>(BottlePrefab); // ถ้าไม่มี ใช้ขวดสำรอง
            if (purpleBottle != null) // มีโมเดล Meshy
                MeshyPropBaker.PlaceProp(purpleBottle, "BottlePurple", bottleRoot.transform, Vector3.zero, new Vector3(0f, 1.0f, 0f)); // วางขวดสูงราว 1 เมตร
            else if (bottleAsset != null) // ใช้ขวดสำรอง
            {
                var b = (GameObject)PrefabUtility.InstantiatePrefab(bottleAsset, bottleRoot.transform); // สร้างขวดจาก prefab
                b.transform.localPosition = Vector3.zero; // วางกลางตัวแม่
                bottleRoot.transform.localScale = Vector3.one * 1.8f; // ขยายขวด
            }
            var glowGo = new GameObject("PurpleGlow"); // แสงเรืองของขวด
            glowGo.transform.SetParent(bottleRoot.transform, false); // ไว้ใต้ขวด
            glowGo.transform.localPosition = Vector3.up * 0.6f; // ยกขึ้นกลางขวด
            PointLight(glowGo, new Color(0.7f, 0.35f, 1f), 3f, 6f); // แสงจุดสีม่วง

            // --- บอส
            var bossRoot = new GameObject("Tempest"); // ตัวแม่ของบอส
            bossRoot.transform.position = new Vector3(0f, config.bossHoverHeight, 0f); // ลอยเหนือกลางลาน
            Transform visual; // ตัวโมเดลที่มองเห็น
            GameObject tempestAsset = AssetDatabase.LoadAssetAtPath<GameObject>(TempestPrefab); // โหลดโมเดล Tempest
            if (tempestAsset != null) // มีโมเดล
            {
                var t = (GameObject)PrefabUtility.InstantiatePrefab(tempestAsset, bossRoot.transform); // สร้างโมเดลใต้ตัวแม่
                t.name = "TempestModel"; // ตั้งชื่อ
                t.transform.localPosition = Vector3.zero; // วางกลาง
                FitHeight(t, BossHeightMetres); // ย่อขยายให้สูง 13 เมตร
                CentreOn(t, bossRoot.transform.position); // จัดให้อยู่กลางตัวแม่
                visual = t.transform; // ใช้เป็นตัวมองเห็น
            }
            else // ไม่มีโมเดล
            {
                Debug.LogWarning("[BossSceneBuilder] " + TempestPrefab + " not found; using a grey sphere for the boss."); // เตือนว่าใช้ลูกบอลแทน
                GameObject s = GameObject.CreatePrimitive(PrimitiveType.Sphere); // ลูกบอลสีเทาแทนบอส
                s.transform.SetParent(bossRoot.transform, false); // ไว้ใต้ตัวแม่
                s.transform.localScale = Vector3.one * 3f; // ขนาด 3 เมตร
                Object.DestroyImmediate(s.GetComponent<Collider>()); // ลบ collider
                visual = s.transform; // ใช้เป็นตัวมองเห็น
            }
            var boss = bossRoot.AddComponent<TempestBoss>(); // สคริปต์บอส
            var suctionPoint = new GameObject("SuctionPoint").transform; // จุดที่ถูกดูด
            suctionPoint.SetParent(bossRoot.transform, false); // ไว้ใต้บอส
            suctionPoint.localPosition = new Vector3(0f, -BossHeightMetres * 0.2f, 0f); // ต่ำกว่ากลางตัวเล็กน้อย

            // --- ท่าดูด: ท่า Sam และเส้นลมแบบเดียวกับในแผนที่ แต่เล็งไปที่บอส
            SuctionStage pose = BuildSuctionPose(player, thirdPerson, camGo.transform); // สร้างฉากย่อยท่าดูด

            // --- UI
            UiRefs ui = BuildUi(config, player, thirdPerson); // สร้าง UI ทั้งหมด

            var suction = bossRoot.AddComponent<BossSuction>(); // สคริปต์ดูดบอส
            ObbyTestSceneBuilder.SetRefs(suction, // ผูกค่าของระบบดูด
                ("config", config), ("suctionConfig", SuctionStageBuilder.GetOrCreateConfig()), ("root", ui.SuctionRoot), ("gaugeFill", ui.SuctionFill), // ค่าตั้งและเกจ
                ("titleText", ui.SuctionTitle), ("keyPromptRoot", ui.KeyPromptRoot), ("keyCapText", ui.KeyCapText), // ข้อความและปุ่มกด
                ("promptText", ui.PromptText), ("tapButton", ui.TapButton), ("tapLabel", ui.TapLabel), // ปุ่มแตะบนมือถือ
                ("pose", pose), ("player", player), ("target", suctionPoint)); // ท่าดูด ผู้เล่น และเป้า
            ObbyTestSceneBuilder.SetRefs(boss, ("config", config), ("visual", visual), ("suction", suction), ("absorbTarget", bottleRoot.transform)); // ผูกค่าของบอส

            // --- ตัวควบคุมการต่อสู้
            GameObject crystalPrefab = GetOrCreateCrystalPrefab(); // prefab คริสตัลพายุ
            var fightGo = new GameObject("BossFight"); // วัตถุควบคุมการต่อสู้
            var fight = fightGo.AddComponent<BossFightController>(); // สคริปต์คุมการต่อสู้
            ObbyTestSceneBuilder.SetRefs(fight, // ผูกค่าการต่อสู้
                ("config", config), ("player", player), ("boss", boss), ("sky", sky), // ค่าตั้ง ผู้เล่น บอส ท้องฟ้า
                ("arenaCenter", center), ("playerStart", start), ("bottle", bottleRoot), ("crystalPrefab", crystalPrefab), ("suction", suction)); // จุดต่าง ๆ และไอเทม
            ObbyTestSceneBuilder.SetRefs(ui.Hud, ("fight", fight), ("boss", boss)); // ให้ HUD รู้จักการต่อสู้และบอส
            // หลังผนึกบอส: โหมด Story ไปฉากจบจริง, Freeplay กลับหน้าเลือกด่าน
            var exit = fightGo.AddComponent<WeatherForSale.Story.BossFlowExit>(); // สคริปต์ออกจากฉากบอส
            ObbyTestSceneBuilder.SetRefs(exit, ("fight", fight), ("state", FrontEndSceneBuilder.GetOrCreateModeState())); // ผูกการต่อสู้และโหมดเกม

            // --- EventSystem
            var es = new GameObject("EventSystem"); // วัตถุรับ input ของ UI
            var eventSystem = es.AddComponent<EventSystem>(); // ใส่ EventSystem
            eventSystem.pixelDragThreshold = 1; // เริ่มลากหลังขยับ 1 พิกเซล
            var module = es.AddComponent<InputSystemUIInputModule>(); // โมดูล input ใหม่
            if (module.actionsAsset == null) module.AssignDefaultActions(); // ใช้ปุ่มมาตรฐานถ้ายังไม่มี

            EditorSceneManager.MarkSceneDirty(scene); // บอกว่าฉากมีการแก้
            EditorSceneManager.SaveScene(scene, ScenePath); // บันทึกฉาก
            ObbyTestSceneBuilder.AddToBuildSettings(ScenePath); // ใส่ฉากใน Build Settings
            AssetDatabase.SaveAssets(); // บันทึกไฟล์ทั้งหมด
            AssetDatabase.Refresh(); // รีเฟรชฐานข้อมูลไฟล์
            Debug.Log("[BossSceneBuilder] Built " + ScenePath); // แจ้งว่าสร้างเสร็จ
        }

        // ------------------------------------------------------------------ assets

        private static Mesh GetOrCreateDiscMesh() // โหลดหรือสร้าง mesh จานกลม
        {
            const string path = DataFolder + "/ArenaDiscUV.asset"; // mesh มี UV เพื่อให้ลายพื้นแสดง
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path); // ลองโหลด
            if (mesh != null) return mesh; // มีแล้วใช้เลย
            mesh = BossShapes.BuildDisc(BossShapes.Segments); // สร้างจานกลมใหม่
            AssetDatabase.CreateAsset(mesh, path); // บันทึกเป็นไฟล์
            return mesh; // ส่งกลับ
        }

        /// <summary>
        /// คริสตัลพายุ: คริสตัลม่วงหกเหลี่ยม (หรือโมเดล Meshy), วัสดุเรืองแสง, แสงม่วง และลำแสงจาง ๆ ให้เห็นจากทั่วลาน.
        /// </summary>
        private static GameObject GetOrCreateCrystalPrefab() // โหลดหรือสร้าง prefab คริสตัล
        {
            const string folder = "Assets/Art/Props/Boss"; // โฟลเดอร์ของ prefab
            MeshyPropBaker.PropMesh crystalModel = MeshyPropBaker.BakeProp("Crystal", "ShardCrystal", MeshyPropBaker.ZUp); // โมเดลคริสตัลจาก Meshy
            string prefabPath = folder + (crystalModel != null ? "/StormCrystal_Meshy.prefab" : "/StormCrystal.prefab"); // เลือกชื่อไฟล์ตามโมเดลที่มี
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath); // ลองโหลด prefab เดิม
            if (existing != null) return existing; // มีแล้วใช้เลย
            ObbyTestSceneBuilder.EnsureFolder("Assets/Art"); // สร้างโฟลเดอร์ Art
            ObbyTestSceneBuilder.EnsureFolder("Assets/Art/Props"); // สร้างโฟลเดอร์ Props
            ObbyTestSceneBuilder.EnsureFolder(folder); // สร้างโฟลเดอร์ Boss

            var mesh = BuildCrystalMesh(6, 0.5f, 1.15f, 0.55f); // สร้าง mesh คริสตัล 6 ด้าน
            AssetDatabase.CreateAsset(mesh, folder + "/StormCrystal_Mesh.asset"); // บันทึก mesh
            Material mat = Mat("Boss_Crystal", new Color(0.62f, 0.32f, 1f), 1.6f); // วัสดุม่วงเรืองแสง
            var beamMat = AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder + "/Boss_CrystalBeam.mat"); // วัสดุลำแสง
            if (beamMat == null) // ยังไม่มี
            {
                beamMat = new Material(Shader.Find("Sprites/Default")) { color = new Color(0.7f, 0.45f, 1f, 0.22f) }; // ลำแสงม่วงโปร่ง
                AssetDatabase.CreateAsset(beamMat, MaterialFolder + "/Boss_CrystalBeam.mat"); // บันทึกวัสดุ
            }

            var root = new GameObject("StormCrystal"); // ตัวแม่คริสตัล
            var body = new GameObject("Crystal", typeof(MeshFilter), typeof(MeshRenderer)); // ตัวคริสตัล
            body.transform.SetParent(root.transform, false); // ไว้ใต้ตัวแม่
            body.transform.localScale = Vector3.one * 1.3f; // ขยาย 1.3 เท่า
            body.GetComponent<MeshFilter>().sharedMesh = mesh; // ใส่ mesh
            body.GetComponent<MeshRenderer>().sharedMaterial = mat; // ใส่วัสดุ
            if (crystalModel != null) // มีโมเดล Meshy
            {
                body.SetActive(false); // ซ่อนคริสตัลที่สร้างจากโค้ด
                MeshyPropBaker.PlaceProp(crystalModel, "CrystalModel", root.transform, new Vector3(0f, -1.5f, 0f), new Vector3(0f, 3f, 0f)); // วางโมเดลสูงราว 3 เมตร
            }

            var lightGo = new GameObject("Glow"); // แสงเรืองของคริสตัล
            lightGo.transform.SetParent(root.transform, false); // ไว้ใต้ตัวแม่
            PointLight(lightGo, new Color(0.75f, 0.5f, 1f), 4f, 9f); // แสงจุดสีม่วง

            GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder); // ลำแสงทรงกระบอก
            beam.name = "Beam"; // ตั้งชื่อ
            beam.GetComponent<MeshFilter>().sharedMesh = arenaDisc; // ใช้ mesh จานกลมแทน
            Object.DestroyImmediate(beam.GetComponent<Collider>()); // ลบ collider
            beam.transform.SetParent(root.transform, false); // ไว้ใต้ตัวแม่
            beam.transform.localPosition = new Vector3(0f, 5f, 0f); // ยกขึ้น 5 เมตร
            beam.transform.localScale = new Vector3(1.1f, 6f, 1.1f); // ลำแสงสูงยาว
            var beamRenderer = beam.GetComponent<MeshRenderer>(); // ตัววาดลำแสง
            beamRenderer.sharedMaterial = beamMat; // ใส่วัสดุลำแสง
            beamRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // ไม่ทอดเงา

            root.AddComponent<SphereCollider>(); // collider ให้ผู้เล่นเก็บได้
            root.AddComponent<SuctionBoostItem>(); // สคริปต์ไอเทมเพิ่มแรงดูด
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath); // บันทึกเป็น prefab
            Object.DestroyImmediate(root); // ลบตัวชั่วคราวในฉาก
            return prefab; // ส่งกลับ prefab
        }

        /// <summary>ปิรามิดคู่แบบผิวเรียบ: มี <paramref name="sides"/> มุม, สูงครึ่งหนึ่ง <paramref name="halfHeight"/>.</summary>
        private static Mesh BuildCrystalMesh(int sides, float radius, float halfHeight, float shoulder) // สร้าง mesh คริสตัล
        {
            var verts = new System.Collections.Generic.List<Vector3>(); // รายการจุดยอด
            var tris = new System.Collections.Generic.List<int>(); // รายการสามเหลี่ยม
            Vector3 top = Vector3.up * halfHeight, bottom = Vector3.down * halfHeight; // ยอดบนและยอดล่าง
            var ring = new Vector3[sides]; // จุดรอบวงกลางคริสตัล
            for (int i = 0; i < sides; i++) // วนทุกมุม
            {
                float a = 2f * Mathf.PI * i / sides; // มุมของจุดนี้
                ring[i] = new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius); // ตำแหน่งบนวง
            }
            void Tri(Vector3 a, Vector3 b, Vector3 c) // เพิ่มสามเหลี่ยมหนึ่งหน้า
            {
                bool outward = Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3f) >= 0f; // เช็กว่าหน้าหันออกนอกไหม
                int i = verts.Count; // ลำดับจุดแรกของหน้านี้
                verts.Add(a); verts.Add(outward ? b : c); verts.Add(outward ? c : b); // ใส่จุดให้หน้าหันออก
                tris.Add(i); tris.Add(i + 1); tris.Add(i + 2); // ใส่สามเหลี่ยม
            }
            float lift = halfHeight * shoulder * 0.4f; // ความสูงของไหล่ จากกลางคริสตัล
            for (int i = 0; i < sides; i++) // วนแต่ละด้าน
            {
                int j = (i + 1) % sides; // มุมถัดไป
                Vector3 a = ring[i] + Vector3.up * lift, b = ring[j] + Vector3.up * lift; // ขอบไหล่บน
                Vector3 a2 = ring[i] - Vector3.up * lift, b2 = ring[j] - Vector3.up * lift; // ขอบไหล่ล่าง
                Tri(top, b, a); // หน้าเหลี่ยมด้านบน
                Tri(a, b, b2); // แถบกลาง สามเหลี่ยมบน
                Tri(a, b2, a2); // แถบกลาง สามเหลี่ยมล่าง
                Tri(bottom, a2, b2); // หน้าเหลี่ยมด้านล่าง
            }
            var mesh = new Mesh { name = "StormCrystal" }; // mesh ใหม่
            mesh.SetVertices(verts); // ใส่จุดยอด
            mesh.SetTriangles(tris, 0); // ใส่สามเหลี่ยม
            mesh.RecalculateNormals(); // คำนวณทิศผิว
            mesh.RecalculateBounds(); // คำนวณขอบเขต
            return mesh; // ส่งกลับ
        }

        private static BossConfig CreateConfigAssets() // โหลดหรือสร้างค่าตั้งบอสและท่าโจมตี
        {
            var config = AssetDatabase.LoadAssetAtPath<BossConfig>(ConfigPath); // ลองโหลดค่าตั้งเดิม
            if (config == null) // ยังไม่มี
            {
                config = ScriptableObject.CreateInstance<BossConfig>(); // สร้างใหม่
                AssetDatabase.CreateAsset(config, ConfigPath); // บันทึกเป็นไฟล์
            }
            if (config.patterns == null || config.patterns.Length == 0) // ยังไม่มีท่าโจมตี
            {
                config.patterns = new BossAttackPattern[] // ใส่ท่าเริ่มต้นสามท่า
                {
                    GetOrCreatePattern<LightningStrikePattern>("Pattern_Lightning", "Lightning"), // ฟ้าผ่า
                    GetOrCreatePattern<WindSweepPattern>("Pattern_WindSweep", "Wind sweep"), // ลมกวาด
                    GetOrCreatePattern<HailRingPattern>("Pattern_HailRing", "Hail rings"), // วงลูกเห็บ
                };
                EditorUtility.SetDirty(config); // บอกว่าไฟล์ถูกแก้
            }
            // เฟส 1 ใช้ท่าเดียว: วงฟ้าผ่า (อ่านง่ายที่สุด)
            if (config.phase1Patterns == null || config.phase1Patterns.Length == 0) // ยังไม่ได้ตั้งท่าเฟส 1
            {
                foreach (BossAttackPattern existing in config.patterns) // หาท่าฟ้าผ่า
                    if (existing is LightningStrikePattern) { config.phase1Patterns = new[] { existing }; EditorUtility.SetDirty(config); } // ใช้เป็นท่าเฟส 1
            }
            bool hasCharge = false; // มีท่าพุ่งชนหรือยัง
            foreach (BossAttackPattern existing in config.patterns) hasCharge |= existing is ChargeDashPattern; // ตรวจทุกท่า
            if (!hasCharge) // ยังไม่มีท่าพุ่งชน
            {
                var list = new System.Collections.Generic.List<BossAttackPattern>(config.patterns) // คัดลอกท่าเดิม
                {
                    GetOrCreatePattern<ChargeDashPattern>("Pattern_ChargeDash", "Charge!"), // เพิ่มท่าพุ่งชน
                };
                config.patterns = list.ToArray(); // บันทึกรายการใหม่
                EditorUtility.SetDirty(config); // บอกว่าไฟล์ถูกแก้
            }
            AssetDatabase.SaveAssets(); // บันทึกไฟล์
            return config; // ส่งกลับค่าตั้ง
        }

        private static T GetOrCreatePattern<T>(string file, string displayName) where T : BossAttackPattern // โหลดหรือสร้างไฟล์ท่าโจมตี
        {
            string path = DataFolder + "/" + file + ".asset"; // ที่อยู่ไฟล์ท่า
            var pattern = AssetDatabase.LoadAssetAtPath<T>(path); // ลองโหลด
            if (pattern != null) return pattern; // มีแล้วใช้เลย
            pattern = ScriptableObject.CreateInstance<T>(); // สร้างใหม่
            pattern.displayName = displayName; // ตั้งชื่อที่แสดง
            AssetDatabase.CreateAsset(pattern, path); // บันทึกเป็นไฟล์
            return pattern; // ส่งกลับ
        }

        private static ObbyLevelConfig GetOrCopyPlayerConfig() // โหลดหรือคัดลอกค่าตั้งผู้เล่น
        {
            var cfg = AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(PlayerConfigPath); // ลองโหลดของเดิม
            if (cfg != null) return cfg; // มีแล้วใช้เลย
            if (!AssetDatabase.CopyAsset(SourcePlayerConfig, PlayerConfigPath)) // คัดลอกจากด่าน Valley ไม่สำเร็จ
            {
                cfg = ScriptableObject.CreateInstance<ObbyLevelConfig>(); // สร้างค่าตั้งเปล่า
                AssetDatabase.CreateAsset(cfg, PlayerConfigPath); // บันทึกเป็นไฟล์
                return cfg; // ส่งกลับ
            }
            AssetDatabase.Refresh(); // ให้ Unity เห็นไฟล์ที่คัดลอก
            cfg = AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(PlayerConfigPath); // โหลดไฟล์ที่คัดลอก
            cfg.moveSpeed = 7f; // เดินเร็วขึ้นเพราะลานกว้าง
            // ลานบอสเปิดโล่ง: กล้องสูงและถอยห่างกว่าด่าน obby
            cfg.cameraDistance = 10f; // ระยะกล้องปกติ
            cfg.cameraMaxDistance = 22f; // ระยะกล้องไกลสุด
            cfg.cameraStartPitch = 14f; // มุมก้มเริ่มต้น
            cfg.cameraMinPitch = 0f; // มุมก้มต่ำสุด
            cfg.cameraMaxPitch = 70f; // มุมก้มสูงสุด
            EditorUtility.SetDirty(cfg); // บอกว่าไฟล์ถูกแก้
            return cfg; // ส่งกลับ
        }

        private static Material GetOrCreateSkyMaterial() // โหลดหรือสร้างวัสดุท้องฟ้า
        {
            const string path = MaterialFolder + "/Boss_Sky.mat"; // ที่อยู่วัสดุ
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path); // ลองโหลด
            if (mat == null) // ยังไม่มี
            {
                Shader shader = Shader.Find("WeatherForSale/BossSkySwirl"); // หา shader ท้องฟ้าหมุน
                if (shader == null) Debug.LogError("[BossSceneBuilder] Shader WeatherForSale/BossSkySwirl not found."); // แจ้งถ้าไม่เจอ
                mat = new Material(shader); // สร้างวัสดุ
                AssetDatabase.CreateAsset(mat, path); // บันทึกเป็นไฟล์
            }
            Texture2D storm = LoadTexture(StormSkyPath, TextureWrapMode.Mirror); // รูปพายุ สะท้อนที่ขอบไม่ให้เห็นรอยต่อ
            if (storm != null) mat.SetTexture("_StormTex", storm); // ใส่รูปลงวัสดุ
            EditorUtility.SetDirty(mat); // บอกว่าไฟล์ถูกแก้
            return mat; // ส่งกลับ
        }

        private static Texture2D LoadTexture(string path, TextureWrapMode wrap) // โหลด texture และตั้งโหมดขอบ
        {
            if (AssetImporter.GetAtPath(path) is TextureImporter importer && importer.wrapMode != wrap) // ถ้าโหมดขอบยังไม่ตรง
            {
                importer.wrapMode = wrap; // ตั้งโหมดขอบ
                importer.SaveAndReimport(); // นำเข้าใหม่
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path); // ส่งกลับ texture
        }

        /// <summary>
        /// จัตุรัสเมืองรอบลาน: โคมไฟบนขอบลาน (ไม่มี collider), บ้านหลังคาฟ้าวงรอบด้านล่าง, หอคอยปราสาทไกลในหมอก
        /// และพื้นถนนมืดลึกใต้ขอบ (ไม่มี collider: ตกลงไปยังแพ้เหมือนเดิม).
        /// </summary>
        private static void BuildStormTown(float radius) // สร้างเมืองรอบลาน
        {
            var pieces = new System.Collections.Generic.List<TownDressing.Piece>(); // รายการของตกแต่ง
            const int lamps = 10; // จำนวนโคมไฟ
            for (int i = 0; i < lamps; i++) // วางโคมไฟรอบลาน
            {
                float a = (i + 0.5f) * Mathf.PI * 2f / lamps; // มุมของโคมนี้
                float r = radius + 0.45f; // บนขอบทอง
                pieces.Add(new TownDressing.Piece("StreetLamp", Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r, a * Mathf.Rad2Deg + 180f, 4.2f)); // โคมสูง 4.2 เมตร
            }
            const float groundY = -9f; // ระดับพื้นเมืองด้านล่าง
            string[] houses = { "TownHouseA", "TownHouseB", "TownHouseA", "MarketStall", "TownHouseB", "TownHouseA", "TownHouseB", "Fountain" }; // ลำดับแบบบ้าน
            const int houseCount = 16; // จำนวนบ้าน
            for (int i = 0; i < houseCount; i++) // วางบ้านเป็นวง
            {
                float a = i * Mathf.PI * 2f / houseCount + 0.12f; // มุมของบ้านนี้
                string model = houses[i % houses.Length]; // แบบบ้าน
                bool tall = model == "TownHouseA" || model == "TownHouseB"; // เป็นบ้านสูงไหม
                float r = tall ? 40f + (i % 3) * 3f : 33f; // ระยะจากกลางลาน
                float h = model == "TownHouseB" ? 22f : model == "TownHouseA" ? 17f : model == "Fountain" ? 6f : 5f; // ความสูงตามแบบ
                pieces.Add(new TownDressing.Piece(model, Mathf.Sin(a) * r, groundY, Mathf.Cos(a) * r, a * Mathf.Rad2Deg + 180f, h)); // หันหน้าเข้าลาน
            }
            float[] towerAngles = { 20f, 95f, 160f, 230f, 300f }; // มุมของหอคอย
            for (int i = 0; i < towerAngles.Length; i++) // วางหอคอย
            {
                float a = towerAngles[i] * Mathf.Deg2Rad; // แปลงเป็นเรเดียน
                float r = 70f + (i % 2) * 14f; // ระยะไกลสลับกัน
                pieces.Add(new TownDressing.Piece("CastleTower", Mathf.Sin(a) * r, groundY, Mathf.Cos(a) * r, towerAngles[i] + 180f, 38f + (i % 3) * 6f)); // หอคอยสูงต่างกัน
            }
            GameObject town = TownDressing.Place(null, "StormTown", pieces.ToArray(), lampLights: 5, lampLightIntensity: 3f, lampLightRange: 11f); // วางทุกชิ้น พร้อมไฟโคม 5 ดวง

            // พื้นถนนเปียกไกลใต้ขอบจัตุรัส (แค่ภาพ)
            Material paving = PavingMaterial("Boss_TownGround", 240f / 8f); // วัสดุหินปูถนน
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cylinder); // จานพื้นเมือง
            ground.name = "TownGround"; // ตั้งชื่อ
            Object.DestroyImmediate(ground.GetComponent<Collider>()); // ลบ collider
            ground.GetComponent<MeshFilter>().sharedMesh = arenaDisc; // ใช้ mesh จานกลม
            ground.transform.SetParent(town.transform, false); // ไว้ใต้เมือง
            ground.transform.localPosition = new Vector3(0f, groundY - 0.05f, 0f); // วางที่ระดับพื้นเมือง
            ground.transform.localScale = new Vector3(240f, 0.05f, 240f); // กว้าง 240 เมตร บางมาก
            ground.GetComponent<MeshRenderer>().sharedMaterial = paving; // ใส่วัสดุ
        }

        /// <summary>วัสดุหินปูถนนเปียกยามค่ำ ลายซ้ำ <paramref name="tiles"/> ครั้งบนจานหนึ่งหน่วย.</summary>
        private static Material PavingMaterial(string name, float tiles) // สร้างวัสดุพื้นหิน
        {
            Material mat = ObbyTestSceneBuilder.GetOrCreateMaterial(name, Color.white); // วัสดุสีขาว
            Texture2D tex = LoadTexture(ArenaPavingPath, TextureWrapMode.Repeat); // รูปหินแบบซ้ำลาย
            if (tex != null) // มีรูป
            {
                mat.SetTexture("_BaseMap", tex); // ใส่รูป
                mat.SetTextureScale("_BaseMap", new Vector2(tiles, tiles)); // จำนวนครั้งที่ลายซ้ำ
                if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.55f); // เงาวาวเหมือนเปียกฝน
            }
            EditorUtility.SetDirty(mat); // บอกว่าไฟล์ถูกแก้
            return mat; // ส่งกลับ
        }

        /// <summary>ขอบเขตรวมของทุก Renderer ในโมเดล; false ถ้าไม่มี Renderer.</summary>
        private static bool TryGetBounds(GameObject model, out Bounds bounds) // หาขอบเขตรวมของโมเดล
        {
            var renderers = model.GetComponentsInChildren<Renderer>(); // ตัววาดทั้งหมด
            bounds = renderers.Length > 0 ? renderers[0].bounds : default; // เริ่มจากตัวแรก
            foreach (Renderer r in renderers) bounds.Encapsulate(r.bounds); // รวมทุกตัว
            return renderers.Length > 0; // มีตัววาดหรือไม่
        }

        private static void FitHeight(GameObject model, float height) // ย่อขยายโมเดลให้สูงตามที่ต้องการ
        {
            if (TryGetBounds(model, out Bounds b) && b.size.y > 0.001f) model.transform.localScale *= height / b.size.y; // ปรับสเกลตามความสูงจริง
        }

        private static void CentreOn(GameObject model, Vector3 worldCentre) // เลื่อนโมเดลให้อยู่กลางจุดที่กำหนด
        {
            if (TryGetBounds(model, out Bounds b)) model.transform.position += worldCentre - b.center; // เลื่อนจุดกลางให้ตรง
        }

        private static SuctionStage BuildSuctionPose(PlayerController player, ThirdPersonCamera followCamera, Transform viewCamera) // สร้างฉากย่อยท่าดูด
        {
            SuctionConfig suctionConfig = SuctionStageBuilder.GetOrCreateConfig(); // ค่าตั้งการดูด
            var root = new GameObject("SuctionPose"); // ตัวแม่ของท่าดูด
            Material streakMat = SuctionStageBuilder.GetOrCreateStreakMaterial(); // วัสดุเส้นลม
            ParticleSystem surround = SuctionStageBuilder.CreateStreaks("Streaks_Surround", root.transform, streakMat, suctionConfig); // เส้นลมรอบตัว
            ParticleSystem fromBoss = SuctionStageBuilder.CreateStreaks("Streaks_FromBoss", root.transform, streakMat, suctionConfig); // เส้นลมจากบอส
            GameObject bottlePrefab = SuctionStageBuilder.GetOrCreateOpenBottlePrefab(); // ขวดเปิดฝา
            var stage = root.AddComponent<SuctionStage>(); // สคริปต์ท่าดูด
            ObbyTestSceneBuilder.SetRefs(stage, // ผูกค่าท่าดูด
                ("config", suctionConfig), ("player", player), ("followCamera", followCamera), ("viewCamera", viewCamera), // ค่าตั้ง ผู้เล่น กล้อง
                ("bottlePrefab", bottlePrefab), ("surroundStreaks", surround), ("orbStreaks", fromBoss)); // ขวดและเส้นลม
            return stage; // ส่งกลับ
        }

        private static Material Mat(string name, Color color, float emission = 0f) // โหลดหรือสร้างวัสดุ (เรืองแสงได้)
        {
            Material m = ObbyTestSceneBuilder.GetOrCreateMaterial(name, color); // วัสดุสีที่กำหนด
            if (emission > 0f) // ต้องเรืองแสง
            {
                m.EnableKeyword("_EMISSION"); // เปิดการเรืองแสง
                m.SetColor("_EmissionColor", color * emission); // สีและความแรงของแสง
                EditorUtility.SetDirty(m); // บอกว่าไฟล์ถูกแก้
            }
            return m; // ส่งกลับ
        }

        private static Light PointLight(GameObject go, Color color, float intensity, float range) // ใส่แสงจุดให้วัตถุ
        {
            var light = go.AddComponent<Light>(); // ใส่คอมโพเนนต์แสง
            light.type = LightType.Point; // แสงจุด
            light.color = color; // สีแสง
            light.intensity = intensity; // ความสว่าง
            light.range = range; // ระยะแสง
            return light; // ส่งกลับ
        }

        /// <summary>
        /// ลานหินลอยฟ้า: พื้นหินมีวงลายทอง, ขอบเปิดมีขอบทอง, ฐานหินเรียบด้านล่าง (ทำจาก primitive ทั้งหมด).
        /// </summary>
        private static void BuildArena(float radius) // สร้างลานต่อสู้
        {
            // พื้น: หินปูถนนเปียกของจัตุรัส ถ้าไม่มีรูปใช้สีหินเดิม
            Material stone = AssetDatabase.LoadAssetAtPath<Texture2D>(ArenaPavingPath) != null // มีรูปพื้นหินไหม
                ? PavingMaterial("Boss_Paving", radius * 2f / PavingTileMetres) // ใช้ลายหินปูถนน
                : Mat("Boss_StoneV3", new Color(0.80f, 0.74f, 0.64f)); // ใช้สีหินเรียบ
            Material stoneDark = Mat("Boss_StoneDarkV3", new Color(0.62f, 0.57f, 0.52f)); // หินสีเข้ม
            Material gold = Mat("Boss_Gold", new Color(0.98f, 0.76f, 0.26f)); // สีทอง
            Mat("Boss_Lantern", new Color(1f, 0.85f, 0.45f), 2.2f); // วัสดุโคมเรืองแสง (สร้างเก็บไว้)

            var arena = new GameObject("Arena"); // ตัวแม่ของลาน
            float d = radius * 2f; // เส้นผ่านศูนย์กลางลาน

            // พื้นจานเดียว (collider เดียว) วงลายเป็นแหวนแบนสูงกว่าพื้น 2 ซม. ไม่ให้เท้า Sam จม
            Disc("Floor", arena.transform, 0f, d, 0.6f, stone, true); // พื้นลาน มี collider
            Inlay("BandDark", arena.transform, radius * 0.90f, radius * 0.94f, stoneDark); // แถบหินเข้มรอบนอก
            Inlay("BandGold", arena.transform, radius * 0.885f, radius * 0.90f, gold); // แถบทองรอบนอก
            Inlay("MidGold", arena.transform, radius * 0.585f, radius * 0.60f, gold); // วงทองกลาง
            Inlay("CentreGold", arena.transform, radius * 0.31f, radius * 0.34f, gold); // วงทองใจกลาง

            // ฐานหินหนาใต้พื้น
            Cylinder("Base", arena.transform, new Vector3(0f, -1.9f, 0f), new Vector3(d * 0.98f, 1.3f, d * 0.98f), stoneDark, false); // ฐานหิน ไม่มี collider

            // ไม่มีกำแพง: Sam ตกขอบได้ ขอบทองเริ่มพอดีขอบพื้น จะได้ไม่กะพริบซ้อนกับผิวพื้น
            Ring("EdgeLip", arena.transform, radius, radius + 0.9f, 0.5f, -0.48f, gold); // ขอบทองรอบลาน
        }

        /// <summary>วงลายบนพื้น: แหวนแบนที่ผิวบนสูงกว่าพื้น 2 ซม.</summary>
        private static void Inlay(string name, Transform parent, float inner, float outer, Material mat) // สร้างวงลายบนพื้น
        {
            Mesh mesh = RingMesh(DataFolder + "/Inlay_" + name + ".asset", inner, outer, 0.04f); // mesh แหวนหนา 4 ซม.
            RingObject(name, parent, -0.02f, mesh, mat); // ล่างจมลง 2 ซม. บนโผล่ 2 ซม.
        }

        private static void Ring(string name, Transform parent, float inner, float outer, float height, float y, Material mat) // สร้างขอบวงแหวน
        {
            Mesh mesh = RingMesh(DataFolder + "/ArenaLip.asset", inner, outer, height); // mesh แหวนขอบลาน
            RingObject(name, parent, y, mesh, mat); // วางที่ระดับ y
        }

        private static Mesh RingMesh(string path, float inner, float outer, float height) // สร้าง mesh แหวนใหม่ทับไฟล์เดิม
        {
            AssetDatabase.DeleteAsset(path); // ลบไฟล์เก่า
            Mesh mesh = BossShapes.BuildRing(inner, outer, height, 0f, 0f, 128); // สร้างแหวน 128 ส่วน
            AssetDatabase.CreateAsset(mesh, path); // บันทึกเป็นไฟล์
            return mesh; // ส่งกลับ
        }

        private static void RingObject(string name, Transform parent, float y, Mesh mesh, Material mat) // สร้างวัตถุจาก mesh แหวน
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)); // วัตถุใหม่
            go.transform.SetParent(parent, false); // ไว้ใต้ตัวแม่
            go.transform.localPosition = new Vector3(0f, y, 0f); // ระดับความสูง
            go.GetComponent<MeshFilter>().sharedMesh = mesh; // ใส่ mesh
            go.GetComponent<MeshRenderer>().sharedMaterial = mat; // ใส่วัสดุ
        }

        private static void Disc(string name, Transform parent, float y, float diameter, float thickness, Material mat, bool collider) // สร้างจานที่ผิวบนอยู่ที่ y
            => Cylinder(name, parent, new Vector3(0f, y - thickness * 0.5f, 0f), new Vector3(diameter, thickness * 0.5f, diameter), mat, collider); // ทรงกระบอกแบน

        private static GameObject Cylinder(string name, Transform parent, Vector3 position, Vector3 scale, Material mat, bool collider) // สร้างทรงกระบอกกลม
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder); // ทรงกระบอก
            go.name = name; // ตั้งชื่อ
            go.GetComponent<MeshFilter>().sharedMesh = arenaDisc; // ใช้จานหลายเหลี่ยมให้กลมเนียน
            go.transform.SetParent(parent, false); // ไว้ใต้ตัวแม่
            go.transform.localPosition = position; // ตำแหน่ง
            go.transform.localScale = scale; // ขนาด
            go.GetComponent<MeshRenderer>().sharedMaterial = mat; // ใส่วัสดุ
            Object.DestroyImmediate(go.GetComponent<Collider>()); // ลบ capsule collider ที่รูปทรงผิด
            if (collider) go.AddComponent<MeshCollider>().sharedMesh = arenaDisc; // ใส่ collider ตามรูปจาน
            return go; // ส่งกลับ
        }

        // ------------------------------------------------------------------ UI

        private sealed class UiRefs // ที่เก็บ UI ที่สคริปต์อื่นต้องใช้
        {
            public BossHud Hud; // HUD บอส
            public GameObject SuctionRoot, KeyPromptRoot; // กลุ่ม UI ดูด และกลุ่มปุ่มกด
            public Image SuctionFill; // แถบเกจการดูด
            public Text SuctionTitle, KeyCapText, PromptText, TapLabel; // ข้อความต่าง ๆ ตอนดูด
            public RectTransform TapButton; // ปุ่มแตะบนมือถือ
        }

        private static Sprite S(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Sheet + name + ".png"); // โหลดรูปจากชีต UI
        private static Sprite B(string name) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Boss/" + name + ".png"); // โหลดรูป UI บอส

        /// <summary>rect ลูกที่ครอบสัดส่วน (xMin, yMin, xMax, yMax) ของตัวแม่.</summary>
        private static RectTransform FractionRect(string name, RectTransform parent, Vector4 f) // สร้าง rect ตามสัดส่วน
        {
            RectTransform rt = ObbyTestSceneBuilder.CreateRect(name, parent); // rect ใหม่
            rt.anchorMin = new Vector2(f.x, f.y); // มุมล่างซ้าย
            rt.anchorMax = new Vector2(f.z, f.w); // มุมบนขวา
            rt.offsetMin = rt.offsetMax = Vector2.zero; // ไม่เว้นขอบ
            return rt; // ส่งกลับ
        }

        private static Image ImageStretch(string name, RectTransform parent, Sprite sprite, Image.Type type) // รูปเต็มตัวแม่
        {
            RectTransform rt = ObbyTestSceneBuilder.CreateRect(name, parent); // rect ใหม่
            ObbyTestSceneBuilder.Stretch(rt); // ยืดเต็มตัวแม่
            var img = rt.gameObject.AddComponent<Image>(); // ใส่ Image
            img.sprite = sprite; // รูป
            img.type = type; // แบบการวาด
            img.raycastTarget = false; // ไม่รับการคลิก
            return img; // ส่งกลับ
        }

        /// <summary>ตัวหนาพร้อมขอบ Outline ระยะ <paramref name="distance"/>.</summary>
        private static Outline BoldOutline(Text text, float distance) // ทำตัวหนาและใส่ขอบ
        {
            text.fontStyle = FontStyle.Bold; // ตัวหนา
            var outline = text.gameObject.AddComponent<Outline>(); // ใส่ขอบตัวอักษร
            outline.effectDistance = new Vector2(distance, -distance); // ระยะขอบ
            return outline; // ส่งกลับ
        }

        private static UiRefs BuildUi(BossConfig config, PlayerController player, ThirdPersonCamera cam) // สร้าง UI ทั้งหมดของฉากบอส
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); // ฟอนต์พื้นฐาน
            var refs = new UiRefs(); // ที่เก็บ UI

            var canvasGo = new GameObject("BossCanvas", typeof(RectTransform)); // Canvas หลัก
            var canvas = canvasGo.AddComponent<Canvas>(); // ใส่ Canvas
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; // วาดทับหน้าจอ
            var scaler = canvasGo.AddComponent<CanvasScaler>(); // ปรับขนาดตามจอ
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; // ย่อขยายตามขนาดจอ
            scaler.referenceResolution = new Vector2(1920f, 1080f); // ความละเอียดอ้างอิง
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; // เทียบกว้างหรือสูง
            scaler.matchWidthOrHeight = 0.5f; // เทียบกว้างกับสูงเท่า ๆ กัน
            canvasGo.AddComponent<GraphicRaycaster>(); // รับการคลิก UI
            refs.Hud = canvasGo.AddComponent<BossHud>(); // สคริปต์ HUD บอส
            Transform root = canvasGo.transform; // ตัวแม่ของ UI

            // --- ปุ่มสัมผัส (อยู่หลังสุด)
            BuildTouchControls(root, font, player, cam); // สร้างจอยและปุ่มกระโดด

            // --- แฟลชเต็มจอ
            Image hurt = FullScreenImage("HurtFlash", root); // แฟลชตอนโดนตี
            Image white = FullScreenImage("WhiteFlash", root); // แฟลชขาว

            // --- ป้ายนาฬิกา (บนกลาง) แบบเดียวกับทุกด่าน obby
            RectTransform plate = ImageRect("TimerPlate", root, S("CapsuleWood"), Image.Type.Sliced, new Vector2(0.5f, 1f), new Vector2(0f, -12f), ObbyTestSceneBuilder.TimerPlateSize); // ป้ายไม้
            Text timer = ObbyTestSceneBuilder.CreateText("TimerText", plate, font, "3:00", ObbyTestSceneBuilder.TimerFontSize, TextAnchor.MiddleCenter, Color.white); // ตัวเลขเวลา
            ObbyTestSceneBuilder.Stretch(timer.rectTransform); // ยืดเต็มป้าย
            timer.fontStyle = FontStyle.Bold; // ตัวหนา
            timer.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(2f, -2f); // เงาตัวอักษร

            Text banner = ObbyTestSceneBuilder.CreateText("Banner", root, font, "", 56, TextAnchor.MiddleCenter, new Color(1f, 0.92f, 0.4f)); // ข้อความประกาศสีเหลือง
            Anchor(banner.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -290f), new Vector2(1500f, 90f)); // วางกลางบน
            BoldOutline(banner, 3f); // ตัวหนามีขอบ

            // --- HP บอส: บนกลาง ใต้ป้ายนาฬิกา ชั้นว่าง/รอย/เต็มอยู่ในร่องของกรอบ
            const float barW = 600f; // ความกว้างแถบ
            const float barH = barW * 162f / 1327f; // ความสูงตามสัดส่วนรูป
            const float barTop = -172f; // ระยะจากขอบบน
            RectTransform bar = ImageRect("BossBar", root, B("BossFrame"), Image.Type.Simple, new Vector2(0.5f, 1f), new Vector2(0f, barTop), new Vector2(barW, barH)); // กรอบแถบ HP
            Vector4 channel = new Vector4(0.0535f, 0.21f, 0.991f, 0.747f); // สัดส่วนร่องในกรอบ
            RectTransform channelRect = FractionRect("Channel", bar, channel); // ร่องแถบ
            ImageStretch("Empty", channelRect, B("BossEmpty"), Image.Type.Simple); // พื้นแถบว่าง
            Image bossTrail = ImageStretch("Trail", channelRect, B("BossFillYellow"), Image.Type.Filled); // รอย HP ที่ลดช้า
            bossTrail.fillMethod = Image.FillMethod.Horizontal; // เติมแนวนอน
            Image bossFill = ImageStretch("Fill", channelRect, B("BossFillPurple"), Image.Type.Filled); // HP ปัจจุบันสีม่วง
            bossFill.fillMethod = Image.FillMethod.Horizontal; // เติมแนวนอน
            for (int i = 1; i < config.bossMaxHp; i++) // ขีดแบ่งทุกหน่วย HP
            {
                float f = (float)i / config.bossMaxHp; // ตำแหน่งขีดตามสัดส่วน
                RectTransform tick = ObbyTestSceneBuilder.CreateRect("Tick" + i, channelRect); // rect ขีด
                tick.anchorMin = new Vector2(f, -0.1f); // ล่างเกินร่องเล็กน้อย
                tick.anchorMax = new Vector2(f, 1.1f); // บนเกินร่องเล็กน้อย
                tick.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
                tick.sizeDelta = new Vector2(14f, 0f); // กว้าง 14
                tick.anchoredPosition = Vector2.zero; // ไม่เลื่อน
                var tickImg = tick.gameObject.AddComponent<Image>(); // ใส่ Image
                tickImg.sprite = B("Tick1"); // รูปขีด
                tickImg.raycastTarget = false; // ไม่รับการคลิก
            }
            // ตราบอสบนปลายซ้ายของแถบ: กรอบหินม่วงช่องลับ มี Tempest ข้างใน
            Sprite slotFrame = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Story/SecretSlotFrame.png"); // กรอบช่องลับ
            Sprite tempestFace = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Story/Portrait_Tempest.png"); // หน้า Tempest
            if (slotFrame != null && tempestFace != null) // มีรูปครบ
            {
                RectTransform emblem = ImageRect("BossEmblem", root, slotFrame, Image.Type.Simple, new Vector2(0.5f, 1f), new Vector2(-barW * 0.5f + 20f, barTop - barH * 0.5f), new Vector2(124f, 124f), Color.white, new Vector2(0.5f, 0.5f)); // ทับปลายกลมของแถบ
                emblem.GetComponent<Image>().preserveAspect = true; // รักษาสัดส่วนรูป
                RectTransform face = ImageRect("Tempest", emblem, tempestFace, Image.Type.Simple, new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), new Vector2(78f, 70f)); // หน้า Tempest ในกรอบ
                face.GetComponent<Image>().preserveAspect = true; // รักษาสัดส่วนรูป
            }
            else // ไม่มีรูป ใช้ตราสำรอง
                ImageRect("BossEmblem", root, B("Emblem"), Image.Type.Simple, new Vector2(0.5f, 1f), new Vector2(-barW * 0.5f + 14f, barTop - barH * 0.5f), new Vector2(112f, 113f), Color.white, new Vector2(0.5f, 0.5f)); // ตราบอสเดิม
            // ชื่อบอส: ข้อความระหว่างนาฬิกากับแถบ
            Text bossName = ObbyTestSceneBuilder.CreateText("BossName", root, font, config.bossName, 52, TextAnchor.MiddleCenter, new Color(1f, 0.95f, 0.8f)); // ชื่อบอส
            Anchor(bossName.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -112f), new Vector2(600f, 58f)); // วางบนกลาง
            BoldOutline(bossName, 2f); // ตัวหนามีขอบ

            // --- HUD การดูด
            RectTransform suctionHud = ObbyTestSceneBuilder.CreateRect("SuctionHud", root); // กลุ่ม UI ดูด
            ObbyTestSceneBuilder.Stretch(suctionHud); // ยืดเต็มจอ
            refs.SuctionRoot = suctionHud.gameObject; // เก็บไว้ให้ระบบดูด
            Sprite gaugeSprite = S("GaugeCloud"); // รูปเกจก้อนเมฆ
            ImageRect("GaugeBack", suctionHud, gaugeSprite, Image.Type.Simple, new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(480f, 109f), new Color(0.4f, 0.4f, 0.4f, 1f)); // พื้นเกจสีเทา
            RectTransform gFill = ImageRect("GaugeFill", suctionHud, gaugeSprite, Image.Type.Filled, new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(480f, 109f), Color.white); // เกจที่เติม
            refs.SuctionFill = gFill.GetComponent<Image>(); // เก็บไว้ให้ระบบดูด
            refs.SuctionFill.fillMethod = Image.FillMethod.Horizontal; // เติมแนวนอน
            refs.SuctionFill.fillAmount = 0f; // เริ่มว่าง
            refs.SuctionTitle = ObbyTestSceneBuilder.CreateText("Title", suctionHud, font, "", 42, TextAnchor.MiddleCenter, new Color(0.85f, 0.65f, 1f)); // หัวข้อการดูด
            Anchor(refs.SuctionTitle.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 190f), new Vector2(1200f, 64f)); // วางเหนือเกจ
            BoldOutline(refs.SuctionTitle, 3f); // ตัวหนามีขอบ

            RectTransform keyRoot = ObbyTestSceneBuilder.CreateRect("KeyPrompt", suctionHud); // กลุ่มปุ่มกด
            Anchor(keyRoot, new Vector2(0.5f, 0f), new Vector2(520f, 260f), new Vector2(400f, 250f)); // อยู่ด้านข้าง ไม่บัง Sam หรือบอส
            refs.KeyPromptRoot = keyRoot.gameObject; // เก็บไว้ให้ระบบดูด
            RectTransform cap = ImageRect("KeyCap", keyRoot, S("KeyCap"), Image.Type.Simple, new Vector2(0.5f, 0.5f), new Vector2(0f, 30f), new Vector2(140f, 136f)); // รูปปุ่มคีย์บอร์ด
            refs.KeyCapText = ObbyTestSceneBuilder.CreateText("Letter", cap, font, "F", 78, TextAnchor.MiddleCenter, new Color(0.25f, 0.15f, 0.1f)); // ตัวอักษร F บนปุ่ม
            ObbyTestSceneBuilder.Stretch(refs.KeyCapText.rectTransform); // ยืดเต็มปุ่ม
            refs.KeyCapText.fontStyle = FontStyle.Bold; // ตัวหนา
            refs.PromptText = ObbyTestSceneBuilder.CreateText("Prompt", keyRoot, font, "Press F!", 44, TextAnchor.MiddleCenter, Color.white); // ข้อความบอกให้กด F
            Anchor(refs.PromptText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -70f), new Vector2(500f, 60f)); // ใต้ปุ่ม
            BoldOutline(refs.PromptText, 3f); // ตัวหนามีขอบ

            RectTransform tap = ImageRect("TapButton", suctionHud, S("TapBtn"), Image.Type.Simple, new Vector2(0.5f, 0f), new Vector2(430f, 340f), new Vector2(190f, 178f)); // ปุ่มแตะบนมือถือ
            tap.GetComponent<Image>().raycastTarget = true; // ให้รับการแตะ
            refs.TapButton = tap; // เก็บไว้ให้ระบบดูด
            refs.TapLabel = ObbyTestSceneBuilder.CreateText("Label", tap, font, "TAP!", 44, TextAnchor.MiddleCenter, Color.white); // ข้อความบนปุ่มแตะ
            ObbyTestSceneBuilder.Stretch(refs.TapLabel.rectTransform); // ยืดเต็มปุ่ม
            BoldOutline(refs.TapLabel, 2f); // ตัวหนามีขอบ
            tap.gameObject.SetActive(false); // ซ่อนปุ่มแตะไว้ก่อน
            suctionHud.gameObject.SetActive(false); // ซ่อน UI ดูดไว้ก่อน

            // --- หน้าผลลัพธ์
            RectTransform result = ObbyTestSceneBuilder.CreatePanel("ResultPanel", root, null, new Color(0f, 0f, 0f, 0.6f)); // พื้นมืดทับจอ
            RectTransform card = ImageRect("Card", result, S("PanelLarge"), Image.Type.Sliced, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1000f, 700f)); // การ์ดผลลัพธ์
            Text resultTitle = ObbyTestSceneBuilder.CreateText("Title", card, font, "Game Over", 110, TextAnchor.MiddleCenter, new Color(1f, 0.4f, 0.35f)); // หัวข้อผลลัพธ์
            Anchor(resultTitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 140f), new Vector2(760f, 150f)); // อยู่ในขอบกรอบ
            resultTitle.resizeTextForBestFit = true; // ย่อตัวอักษรให้พอดีชื่อยาว
            resultTitle.resizeTextMinSize = 60; // ขนาดเล็กสุด
            resultTitle.resizeTextMaxSize = 96; // ขนาดใหญ่สุด
            // ดาวสามดวงของด่านลับ ติดตามเวลาที่ชนะ
            Sprite secretStarSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SecretStarPath); // รูปดาวลับเต็ม
            Sprite secretStarEmptySprite = AssetDatabase.LoadAssetAtPath<Sprite>(SecretStarEmptyPath); // รูปดาวลับว่าง
            RectTransform specialStar = ObbyTestSceneBuilder.CreateRect("SpecialStars", card); // กลุ่มดาว
            Anchor(specialStar, new Vector2(0.5f, 0.5f), new Vector2(0f, -35f), new Vector2(480f, 150f)); // กลางการ์ด เลื่อนลงห่างจากหัวข้อ
            var starImages = new Object[3]; // รูปดาวสามดวง
            for (int i = 0; i < 3; i++) // สร้างดาวแต่ละดวง
            {
                RectTransform one = ImageRect("Star_" + i, specialStar, secretStarSprite != null ? secretStarSprite : S("StarBig"), Image.Type.Simple, // ดาวหนึ่งดวง
                    new Vector2(0.5f, 0.5f), new Vector2(-150f + i * 150f, i == 1 ? 12f : 0f), new Vector2(140f, 140f)); // ดวงกลางสูงกว่าเล็กน้อย
                var img = one.GetComponent<Image>(); // รูปของดาว
                img.preserveAspect = true; // รักษาสัดส่วน
                starImages[i] = img; // เก็บไว้
            }
            BoldOutline(resultTitle, 3f); // หัวข้อตัวหนามีขอบ
            // ปุ่มผลลัพธ์: ปุ่มไม้ขอบทอง ตัวอักษรครีมขอบน้ำตาล
            RectTransform btnRect = ImageRect("ResultButton", card, S("BtnWoodA"), Image.Type.Sliced, new Vector2(0.5f, 0.5f), new Vector2(0f, -205f), new Vector2(560f, 150f)); // ปุ่มไม้
            var btnImage = btnRect.GetComponent<Image>(); // รูปของปุ่ม
            btnImage.raycastTarget = true; // ให้รับการคลิก
            btnImage.pixelsPerUnitMultiplier = 0.57f; // ปุ่มถูกยืด ขอบจึงวาดหนาขึ้นตาม
            var button = btnRect.gameObject.AddComponent<Button>(); // ใส่ Button
            button.targetGraphic = btnImage; // รูปที่เปลี่ยนสีตอนกด
            ColorBlock colours = button.colors; // ชุดสีของปุ่ม
            colours.normalColor = Color.white; // สีปกติ
            colours.highlightedColor = new Color(1.12f, 1.08f, 1f, 1f); // สีตอนชี้
            colours.pressedColor = new Color(0.82f, 0.78f, 0.74f, 1f); // สีตอนกด
            colours.selectedColor = Color.white; // สีตอนถูกเลือก
            button.colors = colours; // ใส่ชุดสีกลับ
            Text btnLabel = ObbyTestSceneBuilder.CreateText("Label", btnRect, font, config.restartLabel, 64, TextAnchor.MiddleCenter, new Color(1f, 0.95f, 0.78f)); // ข้อความบนปุ่ม
            ObbyTestSceneBuilder.Stretch(btnLabel.rectTransform); // ยืดเต็มปุ่ม
            BoldOutline(btnLabel, 3f).effectColor = new Color(0.36f, 0.18f, 0.07f, 1f); // ตัวหนา ขอบสีน้ำตาล
            result.gameObject.SetActive(false); // ซ่อนหน้าผลลัพธ์ไว้ก่อน

            // หน้าแพ้บอส: ภาพเต็มจอ (แซมเอื้อมหยิบขวดใต้ Tempest) กับปุ่ม Try Again (ไม้ส้ม) และ Quit (ฟ้า)
            RectTransform gameOverScreen = ImageRect("GameOverScreen", root, AssetDatabase.LoadAssetAtPath<Sprite>(BossGameOverPicturePath), Image.Type.Simple, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero); // ภาพเต็มจอ
            ObbyTestSceneBuilder.Stretch(gameOverScreen); // ยืดเต็มจอ
            gameOverScreen.GetComponent<Image>().raycastTarget = true; // กันคลิกทะลุไปข้างหลัง
            Button retry = PictureButton("TryAgainButton", gameOverScreen, font, "Try Again", S("BtnWoodA"), new Color(1f, 0.95f, 0.78f), new Color(0.36f, 0.18f, 0.07f), new Vector2(-280f, 90f)); // ปุ่มลองใหม่ สีไม้
            Button quit = PictureButton("QuitButton", gameOverScreen, font, "Quit", S("BtnBlueA"), Color.white, new Color(0.08f, 0.16f, 0.40f), new Vector2(280f, 90f)); // ปุ่มยอมแพ้ สีฟ้า
            gameOverScreen.gameObject.SetActive(false); // ซ่อนไว้จนแพ้

            // ฉากจบแย่หลังกด Quit: ภาพเมืองพัง แล้วจอดำข้อความ Bad Ending
            RectTransform badEnding = ObbyTestSceneBuilder.CreateRect("BadEndingScreen", root); // รากของฉากจบแย่
            ObbyTestSceneBuilder.Stretch(badEnding); // เต็มจอ
            RectTransform badPicture = ImageRect("Picture", badEnding, AssetDatabase.LoadAssetAtPath<Sprite>(BadEndingPicturePath), Image.Type.Simple, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero); // ภาพเมืองพัง
            ObbyTestSceneBuilder.Stretch(badPicture); // ยืดเต็มจอ
            badPicture.GetComponent<Image>().raycastTarget = true; // กันคลิกทะลุ
            RectTransform badBlack = ImageRect("Black", badEnding, null, Image.Type.Simple, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, Color.black); // จอดำ
            ObbyTestSceneBuilder.Stretch(badBlack); // ยืดเต็มจอ
            badBlack.GetComponent<Image>().raycastTarget = true; // กันคลิกทะลุ
            Text badText = ObbyTestSceneBuilder.CreateText("Text", badBlack, font, "Bad Ending", 130, TextAnchor.MiddleCenter, new Color(0.85f, 0.25f, 0.30f)); // ข้อความ Bad Ending สีแดง
            ObbyTestSceneBuilder.Stretch(badText.rectTransform); // เต็มจอ
            badText.fontStyle = FontStyle.Bold; // ตัวหนา
            badBlack.gameObject.SetActive(false); // จอดำขึ้นหลังภาพ
            badEnding.gameObject.SetActive(false); // ซ่อนทั้งฉากไว้ก่อน

            ObbyTestSceneBuilder.SetRefs(refs.Hud, // ผูก UI เข้ากับ HUD
                ("bossFill", bossFill), ("bossTrail", bossTrail), ("bossNameText", bossName), // แถบ HP และชื่อบอส
                ("timerText", timer), ("bannerText", banner), ("hurtFlash", hurt), ("whiteFlash", white), // เวลา ประกาศ แฟลช
                ("resultPanel", result.gameObject), ("resultTitle", resultTitle), ("resultButton", button), ("resultButtonLabel", btnLabel), // หน้าผลลัพธ์ (ชนะ)
                ("gameOverScreen", gameOverScreen.gameObject), ("gameOverRetryButton", retry), ("gameOverQuitButton", quit), // หน้าแพ้แบบภาพเต็มจอ
                ("badEndingScreen", badEnding.gameObject), ("badEndingPicture", badPicture.gameObject), ("badEndingBlack", badBlack.gameObject), // ฉากจบแย่
                ("specialStar", specialStar), ("secretStarFull", secretStarSprite), ("secretStarEmpty", secretStarEmptySprite), ("progress", AssetDatabase.LoadAssetAtPath<WeatherForSale.Progress.ProgressService>("Assets/Data/ProgressService.asset"))); // ดาวลับและความคืบหน้า
            ObbyTestSceneBuilder.SetRefArray(refs.Hud, "secretStars", starImages); // ผูกรูปดาวทั้งสาม
            specialStar.gameObject.SetActive(false); // ซ่อนดาวไว้ก่อน
            ShopSceneBuilder.AddPauseMenu(canvasGo.transform); // ปุ่มเมนูมุมซ้ายบน เหมือนในร้าน
            return refs; // ส่งกลับ UI ที่สร้าง
        }

        private static void BuildTouchControls(Transform root, Font font, PlayerController player, ThirdPersonCamera cam) // สร้างปุ่มสัมผัสบนมือถือ
        {
            RectTransform pad = ObbyTestSceneBuilder.CreateRect("TouchControls", root); // พื้นที่รับการสัมผัส
            ObbyTestSceneBuilder.Stretch(pad); // ยืดเต็มจอ
            var padImage = pad.gameObject.AddComponent<Image>(); // Image โปร่งใสไว้รับการแตะ
            padImage.color = new Color(0f, 0f, 0f, 0f); // โปร่งใสทั้งหมด
            padImage.raycastTarget = false; // TouchControls จะเปิดเองบนเครื่องที่มีจอสัมผัส
            var touch = pad.gameObject.AddComponent<TouchControls>(); // สคริปต์ปุ่มสัมผัส

            RectTransform visuals = ObbyTestSceneBuilder.CreateRect("Visuals", pad); // กลุ่มภาพของปุ่ม
            ObbyTestSceneBuilder.Stretch(visuals); // ยืดเต็มจอ
            visuals.gameObject.SetActive(false); // ซ่อนไว้ ขึ้นเองเฉพาะเครื่องจอสัมผัส

            RectTransform stickBase = ObbyTestSceneBuilder.CreateRect("StickBase", visuals); // ฐานจอยสติ๊ก
            Anchor(stickBase, Vector2.zero, new Vector2(240f, 260f), new Vector2(260f, 260f), new Vector2(0.5f, 0.5f)); // มุมซ้ายล่าง ตรงข้ามปุ่มกระโดด
            ControlImage(stickBase, "JoystickBase", 1f).sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ObbyTestSceneBuilder.JoystickRingPath); // วงนอกจอยใสสีทอง

            RectTransform knob = ObbyTestSceneBuilder.CreateRect("StickKnob", stickBase); // ปุ่มจอยที่ขยับได้
            ObbyTestSceneBuilder.SetCentered(knob, new Vector2(130f, 130f)); // ขนาด 130
            ControlImage(knob, "JoystickFull", 1f).sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ObbyTestSceneBuilder.JoystickThumbPath); // หัวจอยใสสีทอง

            RectTransform jump = ObbyTestSceneBuilder.CreateRect("JumpButton", visuals); // ปุ่มกระโดด
            jump.anchorMin = jump.anchorMax = new Vector2(1f, 0f); // ยึดมุมขวาล่าง
            jump.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            jump.anchoredPosition = new Vector2(-240f, 260f); // ห่างจากมุม
            jump.sizeDelta = new Vector2(240f, 224f); // ขนาดปุ่ม
            Image jumpImg = ControlImage(jump, "JumpBtn", 0.7f); // รูปปุ่มกระโดด

            ObbyTestSceneBuilder.SetRefs(touch, // ผูกค่าปุ่มสัมผัส
                ("player", player), ("playerCamera", cam), ("visualsRoot", visuals.gameObject), // ผู้เล่น กล้อง กลุ่มภาพ
                ("stickBase", stickBase), ("stickKnob", knob), ("jumpButton", jump), // จอยและปุ่มกระโดด
                ("jumpImage", jumpImg), ("jumpPressedSprite", S("JumpBtnPressed"))); // รูปปุ่มตอนกด
        }

        private static Image ControlImage(RectTransform rt, string sprite, float alpha) // ใส่รูปปุ่มสัมผัสแบบโปร่งเล็กน้อย
        {
            var img = rt.gameObject.AddComponent<Image>(); // ใส่ Image
            img.sprite = S(sprite); // รูปจากชีต
            img.color = new Color(1f, 1f, 1f, alpha); // ความโปร่ง
            img.preserveAspect = true; // รักษาสัดส่วน
            img.raycastTarget = false; // ไม่รับการคลิกโดยตรง
            return img; // ส่งกลับ
        }

        private static Image FullScreenImage(string name, Transform parent) // รูปใสเต็มจอสำหรับแฟลช
        {
            RectTransform rt = ObbyTestSceneBuilder.CreateRect(name, parent); // rect ใหม่
            ObbyTestSceneBuilder.Stretch(rt); // ยืดเต็มจอ
            var img = rt.gameObject.AddComponent<Image>(); // ใส่ Image
            img.color = Color.clear; // เริ่มแบบใส
            img.raycastTarget = false; // ไม่รับการคลิก
            return img; // ส่งกลับ
        }

        private static void Anchor(RectTransform rt, Vector2 anchor, Vector2 position, Vector2 size, Vector2? pivot = null) // ตั้งจุดยึด ตำแหน่ง ขนาด
        {
            rt.anchorMin = rt.anchorMax = anchor; // จุดยึด
            rt.pivot = pivot ?? new Vector2(0.5f, anchor.y == 1f ? 1f : anchor.y == 0f ? 0f : 0.5f); // จุดหมุนตามขอบที่ยึด
            rt.anchoredPosition = position; // ตำแหน่ง
            rt.sizeDelta = size; // ขนาด
        }

        private const string BossGameOverPicturePath = "Assets/Art/UI/Story/Cutscenes/BossGameOver.png"; // ภาพหน้าแพ้บอส
        private const string BadEndingPicturePath = "Assets/Art/UI/Story/Cutscenes/BadEnding.png"; // ภาพฉากจบแย่

        /// <summary>ปุ่มรูปจากชีต UI ขนาด 480 x 140 ยึดกลางล่างของจอ ข้อความตัวหนามีขอบ</summary>
        private static Button PictureButton(string name, Transform parent, Font font, string label, Sprite sprite, Color textColour, Color outlineColour, Vector2 bottomOffset) // สร้างปุ่มรูป
        {
            RectTransform rt = ImageRect(name, parent, sprite, Image.Type.Sliced, new Vector2(0.5f, 0f), bottomOffset, new Vector2(480f, 140f)); // ปุ่มชิดล่างกลาง
            var img = rt.GetComponent<Image>(); // รูปของปุ่ม
            img.raycastTarget = true; // ให้กดได้
            img.pixelsPerUnitMultiplier = 0.57f; // ขอบหนาพอดีกับขนาดปุ่ม
            var button = rt.gameObject.AddComponent<Button>(); // ใส่ Button
            button.targetGraphic = img; // รูปที่เปลี่ยนสีตอนกด
            Text text = ObbyTestSceneBuilder.CreateText("Label", rt, font, label, 64, TextAnchor.MiddleCenter, textColour); // ข้อความบนปุ่ม
            ObbyTestSceneBuilder.Stretch(text.rectTransform); // เต็มปุ่ม
            BoldOutline(text, 3f).effectColor = outlineColour; // ตัวหนา มีขอบ
            return button; // ส่งปุ่มกลับ
        }

        private static RectTransform ImageRect(string name, Transform parent, Sprite sprite, Image.Type type, Vector2 anchor, Vector2 position, Vector2 size, Color? color = null, Vector2? pivot = null) // สร้าง rect พร้อมรูป
        {
            RectTransform rt = ObbyTestSceneBuilder.CreateRect(name, parent); // rect ใหม่
            Anchor(rt, anchor, position, size, pivot); // วางตำแหน่ง
            var img = rt.gameObject.AddComponent<Image>(); // ใส่ Image
            img.sprite = sprite; // รูป
            img.type = type; // แบบการวาด
            img.color = color ?? Color.white; // สี (ค่าเริ่มต้นขาว)
            img.raycastTarget = false; // ไม่รับการคลิก
            return rt; // ส่งกลับ
        }
    }
}
```

</details>

<details>
<summary><b>FrontEndSceneBuilder.cs</b> (883 บรรทัด)</summary>

```csharp
using System.Collections.Generic; // ใช้ List
using UnityEditor; // API ของ Editor (AssetDatabase, MenuItem)
using UnityEditor.SceneManagement; // สร้างและบันทึกฉาก
using UnityEngine; // API หลักของ Unity
using UnityEngine.EventSystems; // EventSystem สำหรับ UI
using UnityEngine.InputSystem.UI; // โมดูล input ของ UI แบบ Input System
using UnityEngine.UI; // คอมโพเนนต์ UI (Image, Text, Button, Slider)
using WeatherForSale.Freeplay; // หน้าเลือกด่าน
using WeatherForSale.Progress; // ระบบบันทึกความคืบหน้า
using WeatherForSale.Shop; // ข้อมูลร้านและรายการแผนที่
using WeatherForSale.Story; // หน้าแรก คัตซีน และโหมดเกม
using WeatherForSale.Suction; // ค่าตั้งการดูดและป้ายหัวข้อ
using WeatherForSale.UI; // สมุดความสำเร็จ

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor ของเกม
{
    /// <summary>
    /// สร้างฉากหน้าเกมของ story 006/007: Title (ปก, Start, Settings, สมุดความสำเร็จ, Mode Select, Options),
    /// Cutscene (ภาพนิ่ง + บทพูด, Skip, Story Complete) และ LevelSelect (แผนที่ Freeplay รอบช่องลับ "???").
    /// สร้าง GameModeState, FrontEndStrings และ CutsceneData สี่ไฟล์ถ้ายังไม่มี (ข้อความที่แก้แล้วจะถูกเก็บไว้)
    /// และให้ Title อยู่ลำดับแรกใน Build Settings. รูปคัตซีนหาจากชื่อไฟล์ใน Assets/Art/UI/Story/Cutscenes
    /// (เช่น Opening_1.png); สไลด์ที่ไม่มีรูปจะแสดงเป็นสีพื้น.
    /// </summary>
    public static class FrontEndSceneBuilder // คลาสสร้างฉากหน้าเกม
    {
        private const string Sheet = "Assets/Art/UI/Sheet/"; // โฟลเดอร์รูป UI หลัก
        private const string StoryArt = "Assets/Art/UI/Story/"; // โฟลเดอร์รูปของโหมดเรื่องราว
        private const string CutsceneArt = StoryArt + "Cutscenes/"; // โฟลเดอร์รูปคัตซีน
        private const string DataFolder = "Assets/Data/Story"; // โฟลเดอร์ข้อมูลเรื่องราว
        internal const string ModeStatePath = DataFolder + "/GameModeState.asset"; // ไฟล์สถานะโหมดเกม
        private const string StringsPath = DataFolder + "/FrontEndStrings.asset"; // ไฟล์ข้อความหน้าเกม
        private const string TitleScene = "Assets/Scenes/Title.unity"; // ฉากหน้าแรก
        private const string CutsceneScene = "Assets/Scenes/Cutscene.unity"; // ฉากคัตซีน
        private const string LevelSelectScene = "Assets/Scenes/LevelSelect.unity"; // ฉากเลือกด่าน
        private const string ProgressPath = "Assets/Data/ProgressService.asset"; // ไฟล์ความคืบหน้า
        private const string SessionPath = "Assets/Data/Shop/ShopSession.asset"; // ไฟล์รอบการเล่นของร้าน

        private static readonly Color DarkBrown = new Color(0.33f, 0.2f, 0.12f); // สีตัวอักษรน้ำตาลเข้ม
        private static readonly Color Outline = new Color(0.2f, 0.12f, 0.06f, 0.9f); // สีขอบตัวอักษร

        /// <summary>เมนู: สร้างฉาก Title, Cutscene และ Level Select.</summary>
        /// <summary>เปลี่ยนหน้าโหลดของหน้าแรกเป็นแบบแซมวิ่ง โดยไม่สร้างฉาก Title ใหม่ทั้งหมด</summary>
        [MenuItem("Weather For Sale/Update Title Loading (Sam running)")] // เมนูอัปเดตหน้าโหลดหน้าแรก
        public static void UpdateTitleLoading() // อัปเดตหน้าโหลดของหน้าแรก
        {
            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Title.unity"); // เปิดฉาก
            TitleScreen title = Object.FindAnyObjectByType<TitleScreen>(); // สคริปต์หน้าแรก
            Canvas canvas = Object.FindAnyObjectByType<Canvas>(); // Canvas ของหน้าแรก
            if (title == null || canvas == null) { Debug.LogWarning("[FrontEndSceneBuilder] Title has no TitleScreen or Canvas."); return; } // ไม่ครบ
            foreach (string old in new[] { "Loading", "SamLoading" }) { Transform t = canvas.transform.Find(old); if (t != null) Object.DestroyImmediate(t.gameObject); } // ลบหน้าโหลดเดิม
            foreach (GameObject go in scene.GetRootGameObjects()) if (go.name == "LoadingStage") Object.DestroyImmediate(go); // ลบเวทีเดิม
            LoadingScreen screen = ShopSceneBuilder.BuildSamLoading(canvas.transform, LegacyFont(), "Loading..."); // หน้าโหลดแซมวิ่ง
            SetRefs(title, ("loadingScreen", screen)); // ผูกเข้าหน้าแรก
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene); // จดว่าแก้แล้ว
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene); // บันทึก
        }

        [MenuItem("Weather For Sale/Build Front End Scenes (Title, Cutscene, Level Select)")] // เพิ่มเมนูใน Editor
        public static void BuildFromMenu() // เรียกจากเมนู
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; // ถามให้บันทึกฉากเดิม ถ้ายกเลิกก็หยุด
            BuildAll(); // สร้างทุกฉาก
        }

        /// <summary>ทางเข้าแบบ batch / script: สร้างทั้งสามฉาก.</summary>
        public static void BuildFromCommandLine() => BuildAll(); // เรียกจาก command line

        private static void BuildAll() // สร้างทุกฉากหน้าเกม
        {
            ImportArt(); // ตั้งค่ารูปให้เป็น Sprite
            BuildTitle(); // ฉากหน้าแรก
            BuildCutscene(); // ฉากคัตซีน
            BuildLevelSelect(); // ฉากเลือกด่าน
            FixBuildSettings(); // จัดลำดับฉากใน Build Settings
            AssetDatabase.SaveAssets(); // บันทึกไฟล์ทั้งหมด
            Debug.Log("[FrontEndSceneBuilder] Built Title, Cutscene and LevelSelect."); // แจ้งว่าสร้างเสร็จ
        }

        // ------------------------------------------------------------------ assets

        /// <summary>ไฟล์สถานะ Story / Freeplay ที่ใช้ร่วมกัน (สร้างเมื่อยังไม่มี).</summary>
        internal static GameModeState GetOrCreateModeState() => GetOrCreate<GameModeState>(ModeStatePath); // โหลดหรือสร้างสถานะโหมดเกม

        /// <summary>ไฟล์ข้อความหน้าเกม (สร้างเมื่อยังไม่มี).</summary>
        internal static FrontEndStrings GetOrCreateStrings() // โหลดหรือสร้างไฟล์ข้อความ
        {
            FrontEndStrings strings = GetOrCreate<FrontEndStrings>(StringsPath); // โหลดหรือสร้าง
            if (strings.secretLockedHint == "See the True Ending to unlock" || strings.secretLockedHint == "See the Secret Ending to unlock") // ข้อความคำใบ้แบบเก่า
                strings.secretLockedHint = "Get the Secret Ending to unlock"; // อัปเดตเป็นข้อความใหม่
            if (strings.secretUnlockedLabel == "Tempest") strings.secretUnlockedLabel = "Secret Boss"; // อัปเดตชื่อช่องลับแบบเก่า
            EditorUtility.SetDirty(strings); // บอกว่าไฟล์ถูกแก้
            return strings; // ส่งกลับ
        }

        private static T GetOrCreate<T>(string path) where T : ScriptableObject // โหลดหรือสร้าง ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path); // ลองโหลด
            if (asset != null) return asset; // มีแล้วใช้เลย
            ObbyTestSceneBuilder.EnsureFolder("Assets/Data"); // สร้างโฟลเดอร์ Data
            ObbyTestSceneBuilder.EnsureFolder(DataFolder); // สร้างโฟลเดอร์ Story
            asset = ScriptableObject.CreateInstance<T>(); // สร้างใหม่
            AssetDatabase.CreateAsset(asset, path); // บันทึกเป็นไฟล์
            return asset; // ส่งกลับ
        }

        private static void ImportArt() // ตั้งค่ารูปในโฟลเดอร์ Story ให้เป็น Sprite ไม่บีบอัด
        {
            ObbyTestSceneBuilder.EnsureFolder("Assets/Art/UI/Story"); // สร้างโฟลเดอร์ Story
            ObbyTestSceneBuilder.EnsureFolder("Assets/Art/UI/Story/Cutscenes"); // สร้างโฟลเดอร์ Cutscenes
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art/UI/Story" })) // วนทุกรูป
            {
                string path = AssetDatabase.GUIDToAssetPath(guid); // ที่อยู่ไฟล์
                if (AssetImporter.GetAtPath(path) is not TextureImporter importer) continue; // ข้ามถ้าไม่ใช่รูป
                if (importer.textureType == TextureImporterType.Sprite && importer.textureCompression == TextureImporterCompression.Uncompressed) continue; // ตั้งไว้แล้ว ข้าม
                importer.textureType = TextureImporterType.Sprite; // ใช้เป็น Sprite
                importer.spriteImportMode = SpriteImportMode.Single; // Sprite เดี่ยว
                importer.mipmapEnabled = false; // ไม่ใช้ mipmap
                importer.alphaIsTransparency = true; // ใช้ช่องอัลฟาเป็นความโปร่ง
                importer.maxTextureSize = 2048; // ขนาดสูงสุด 2048
                importer.textureCompression = TextureImporterCompression.Uncompressed; // ไม่บีบอัด ภาพคมชัด
                importer.SaveAndReimport(); // นำเข้าใหม่
            }
        }

        private static Sprite S(string sheetName) => AssetDatabase.LoadAssetAtPath<Sprite>(Sheet + sheetName + ".png"); // โหลดรูปจากชีต UI
        private static Sprite Story(string file) => AssetDatabase.LoadAssetAtPath<Sprite>(StoryArt + file); // โหลดรูปโหมดเรื่องราว
        private static Font LegacyFont() => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); // ฟอนต์พื้นฐาน
        private static ProgressService Progress() => AssetDatabase.LoadAssetAtPath<ProgressService>(ProgressPath); // โหลดไฟล์ความคืบหน้า
        private static ShopSession Session() => AssetDatabase.LoadAssetAtPath<ShopSession>(SessionPath); // โหลดไฟล์รอบการเล่น

        // ------------------------------------------------------------------ Title

        private static void BuildTitle() // สร้างฉากหน้าแรก
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // ฉากว่างใหม่
            NewCamera(new Color(0.55f, 0.78f, 0.98f)); // กล้องพื้นหลังฟ้า
            Font font = LegacyFont(); // ฟอนต์
            RectTransform c = NewCanvas("TitleCanvas"); // Canvas หลัก
            FrontEndStrings strings = GetOrCreateStrings(); // ข้อความหน้าเกม
            var shopStrings = AssetDatabase.LoadAssetAtPath<ShopStrings>("Assets/Data/Shop/ShopStrings.asset"); // ข้อความของร้าน

            // ปก (โลโก้อยู่ในรูปแล้ว)
            RectTransform cover = Rect("Cover", c); // rect ปก
            Stretch(cover); // ยืดเต็มจอ
            Img(cover, Story("Cover.jpg"), Color.white, false); // รูปปกเกม

            Button start = SpriteButton("StartButton", c, AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Button_Start.png"), // ปุ่มเริ่มเกม
                new Vector2(0.5f, 0f), new Vector2(0f, 300f), new Vector2(440f, 170f)); // ใต้ลูกแก้วบนปก
            Button titleQuit = SpriteButton("TitleQuitButton", c, AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Button_Quit.png"), // ปุ่มออกเกม
                new Vector2(0.5f, 0f), new Vector2(0f, 128f), new Vector2(380f, 140f)); // เหนือขอบล่างราว 58 px
            Button settings = RoundIconButton("SettingsButton", c, S("IconGear"), new Vector2(0f, 0f), new Vector2(110f, 110f)); // ปุ่มตั้งค่ามุมซ้ายล่าง
            Button achievements = RoundIconButton("AchievementButton", c, S("IconBook"), new Vector2(1f, 0f), new Vector2(-110f, 110f)); // ปุ่มสมุดความสำเร็จมุมขวาล่าง

            // --- Mode Select: การ์ดรูปสองใบ (Story / Stage) ชื่อโหมดบนป้ายแคปซูล
            RectTransform modeRoot = Overlay("ModeSelect", c); // พื้นมืดของหน้าเลือกโหมด
            RectTransform modeCard = Rect("Cards", modeRoot); // กลุ่มการ์ด
            Place(modeCard, new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(1200f, 900f)); // กลางจอ
            Text modeTitle = Header(modeCard, font, new Vector2(0f, 410f)); // ป้ายหัวข้อเหนือการ์ด
            Button story = ModeCardButton("StoryButton", modeCard, Story("ModeCard_Story.png"), font, new Vector2(-290f, -70f), out Text storyLabel); // การ์ดโหมดเรื่องราว
            Button stage = ModeCardButton("StageButton", modeCard, Story("ModeCard_Stage.png"), font, new Vector2(290f, -70f), out Text stageLabel); // การ์ดโหมดเลือกด่าน
            CanvasGroup stageGroup = stage.gameObject.AddComponent<CanvasGroup>(); // ไว้ทำให้การ์ดจางตอนล็อก
            RectTransform stageLock = Rect("Lock", stage.transform); // ไอคอนกุญแจ
            Place(stageLock, new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(150f, 150f)); // ทับเมฆ "?"
            Img(stageLock, S("IconLock"), Color.white, false).preserveAspect = true; // รูปกุญแจ
            Text stageLocked = Txt("LockedText", modeCard, font, "", 34, TextAnchor.MiddleCenter, Color.white); // ข้อความบอกว่าล็อก
            Place(stageLocked.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(290f, -458f), new Vector2(620f, 50f)); // ใต้การ์ด Stage
            AddOutline(stageLocked, Outline); // ขอบตัวอักษร
            Button modeClose = IconButton("CloseButton", modeCard, S("IconClose"), new Vector2(560f, 300f), new Vector2(100f, 100f)); // ปุ่มปิด เหนือมุมขวาบนการ์ด
            modeRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- Options
            RectTransform optionRoot = Overlay("Options", c); // พื้นมืดของหน้าตั้งค่า
            RectTransform optionCard = Card(optionRoot, Vector2.zero, new Vector2(980f, 760f)); // การ์ดตั้งค่า
            Text optionTitle = Txt("Title", optionCard, font, "", 72, TextAnchor.MiddleCenter, DarkBrown); // หัวข้อหน้าตั้งค่า
            optionTitle.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(optionTitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 185f), new Vector2(800f, 100f)); // ด้านบนการ์ด
            Slider all = VolumeRow("All", optionCard, font, 85f, out Text allLabel); // แถบเสียงรวม
            Slider music = VolumeRow("Music", optionCard, font, -20f, out Text musicLabel); // แถบเสียงเพลง
            Slider sfx = VolumeRow("SFX", optionCard, font, -125f, out Text sfxLabel); // แถบเสียงเอฟเฟกต์
            // ปุ่ม Back ซ้าย และ Reset Data ขวา (หน้าแรกมีปุ่ม Quit ของตัวเอง)
            Button back = TextButton("BackButton", optionCard, S("BtnBlueA"), font, new Vector2(-195f, -238f), new Vector2(360f, 110f), Color.white, out Text backLabel); // ปุ่มกลับ
            optionRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            AchievementBookPanel book = BuildBook(c, font, shopStrings); // สมุดความสำเร็จ

            // หน้าโหลดก่อนคัตซีนเปิดเรื่อง: แบบเดียวกับตอนวาปเข้าแมพ (แซมวิ่ง) มีแค่คำว่า Loading
            LoadingScreen storyLoading = ShopSceneBuilder.BuildSamLoading(c, font, "Loading..."); // หน้าโหลด (อยู่บนสุด)

            var title = new GameObject("TitleScreen").AddComponent<TitleScreen>(); // สคริปต์หน้าแรก
            SetRefs(title, // ผูกค่าทั้งหมดของหน้าแรก
                ("state", GetOrCreateModeState()), // สถานะโหมดเกม
                ("session", Session()), // รอบการเล่น
                ("loadingScreen", storyLoading), // หน้าโหลดก่อนคัตซีน
                ("progress", Progress()), // ความคืบหน้า
                ("audioSettings", AssetDatabase.LoadAssetAtPath<ShopAudioSettings>("Assets/Data/Shop/ShopAudioSettings.asset")), // ค่าเสียง
                ("strings", strings), // ข้อความ
                ("startButton", start), ("titleQuitButton", titleQuit), ("settingsButton", settings), ("achievementButton", achievements), ("achievementBook", book), // ปุ่มหน้าแรก
                ("modeRoot", modeRoot.gameObject), ("modeTitle", modeTitle), ("storyButton", story), ("storyLabel", storyLabel), // หน้าเลือกโหมด
                ("stageButton", stage), ("stageLabel", stageLabel), ("stageGroup", stageGroup), ("stageCardImage", stage.targetGraphic), ("stageLockIcon", stageLock.gameObject), ("stageLockedText", stageLocked), ("modeCloseButton", modeClose), // การ์ด Stage
                ("optionRoot", optionRoot.gameObject), ("optionTitle", optionTitle), ("allSlider", all), ("musicSlider", music), ("sfxSlider", sfx), // หน้าตั้งค่า
                ("allLabel", allLabel), ("musicLabel", musicLabel), ("sfxLabel", sfxLabel), // ป้ายแถบเสียง
                ("optionBackButton", back), ("optionBackLabel", backLabel)); // ปุ่มกลับ
            AddResetData(c, optionCard, title, font, strings); // ปุ่ม Reset Data + Popup ยืนยัน
            // ใส่ข้อความไว้เลย ให้ฉากใน Editor อ่านถูก
            storyLabel.text = strings.storyModeLabel; stageLabel.text = strings.stageModeLabel; modeTitle.text = strings.modeTitle; // ข้อความหน้าเลือกโหมด
            stageLocked.text = strings.stageLockedText; optionTitle.text = strings.optionTitle; backLabel.text = strings.backLabel; // ข้อความล็อกและหน้าตั้งค่า

            NewEventSystem(); // ตัวรับ input ของ UI
            Save(scene, TitleScene); // บันทึกฉาก
        }

        /// <summary>ปุ่ม Reset Data ข้าง Back ในหน้า Options และ Popup ยืนยันก่อนล้างเซฟ (ลบของเดิมก่อนสร้างใหม่)</summary>
        private static void AddResetData(RectTransform canvas, RectTransform optionCard, TitleScreen title, Font font, FrontEndStrings strings) // สร้างปุ่มล้างข้อมูล
        {
            foreach (Transform old in new[] { optionCard.Find("ResetButton"), canvas.Find("ResetConfirm") }) if (old != null) Object.DestroyImmediate(old.gameObject); // ลบของเดิม
            Button reset = TextButton("ResetButton", optionCard, S("BtnWoodA"), font, new Vector2(195f, -238f), new Vector2(360f, 110f), Color.white, out Text resetLabel); // ปุ่มล้างข้อมูล ข้าง Back
            resetLabel.text = strings.resetLabel; // ข้อความปุ่ม
            resetLabel.resizeTextForBestFit = true; resetLabel.resizeTextMinSize = 30; resetLabel.resizeTextMaxSize = 46; // ย่อตัวอักษรให้มีที่ว่างในปุ่ม
            resetLabel.rectTransform.offsetMin = new Vector2(36f, 0f); resetLabel.rectTransform.offsetMax = new Vector2(-36f, 0f); // เว้นขอบซ้ายขวาไม่ชนหมุด
            RectTransform confirm = Overlay("ResetConfirm", canvas); // พื้นมืดของ Popup (อยู่บนหน้าตั้งค่า)
            RectTransform card = Card(confirm, Vector2.zero, new Vector2(980f, 760f)); // การ์ด Popup ขนาดเท่าหน้าตั้งค่า (ทับพอดี)
            Text head = Txt("Title", card, font, strings.resetConfirmTitle, 64, TextAnchor.MiddleCenter, DarkBrown); // หัวข้อ
            head.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(head.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 130f), new Vector2(800f, 100f)); // หัวข้อ+ข้อความรวมกันอยู่กลางระหว่างขอบบนกรอบกับปุ่ม
            Text body = Txt("Body", card, font, strings.resetConfirmBody, 38, TextAnchor.MiddleCenter, DarkBrown); // ข้อความเตือน
            Place(body.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(720f, 120f)); // ใต้หัวข้อ เว้นระยะเท่ากันถึงปุ่ม
            Button no = TextButton("NoButton", card, S("BtnBlueA"), font, new Vector2(-195f, -220f), new Vector2(360f, 110f), Color.white, out Text noLabel); // ปุ่มยกเลิก (ซ้าย)
            Button yes = TextButton("YesButton", card, S("BtnWoodA"), font, new Vector2(195f, -220f), new Vector2(360f, 110f), Color.white, out Text yesLabel); // ปุ่มยืนยัน (ขวา)
            noLabel.text = strings.resetNoLabel; yesLabel.text = strings.resetYesLabel; // ข้อความปุ่ม
            confirm.gameObject.SetActive(false); // ซ่อนจนกด Reset Data
            SetRefs(title, ("resetButton", reset), ("resetLabel", resetLabel), ("resetConfirmRoot", confirm.gameObject), ("resetConfirmTitle", head), ("resetConfirmBody", body), // ผูกปุ่มและ Popup
                ("resetYesButton", yes), ("resetYesLabel", yesLabel), ("resetNoButton", no), ("resetNoLabel", noLabel)); // ปุ่มยืนยันและยกเลิก
        }

        /// <summary>ใส่ปุ่ม Reset Data และ Popup ยืนยันให้ฉาก Title ที่มีอยู่แล้ว โดยไม่สร้างฉากใหม่ทั้งหมด</summary>
        [MenuItem("Weather For Sale/Add Reset Data Button to Title")] // เมนูใส่ปุ่มล้างข้อมูล
        public static void AddResetDataToTitle() // ใส่ปุ่มล้างข้อมูลในฉาก Title
        {
            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Title.unity"); // เปิดฉาก
            TitleScreen title = Object.FindAnyObjectByType<TitleScreen>(); // สคริปต์หน้าแรก
            Canvas canvas = Object.FindAnyObjectByType<Canvas>(); // Canvas ของหน้าแรก
            Transform back = null; // ปุ่ม Back ของหน้าตั้งค่า
            foreach (Button b in canvas.GetComponentsInChildren<Button>(true)) if (b.name == "BackButton" && b.transform.parent.parent.name == "Options") back = b.transform; // หา Back ใน Options
            if (title == null || back == null) { Debug.LogWarning("[FrontEndSceneBuilder] Title has no TitleScreen or Options Back button."); return; } // ไม่ครบ
            ((RectTransform)back).anchoredPosition = new Vector2(-195f, -238f); // ย้าย Back ไปซ้าย ยกพ้นขอบล่าง
            ((RectTransform)back).sizeDelta = new Vector2(360f, 110f); // ขนาดเท่าปุ่ม Reset Data
            AddResetData((RectTransform)canvas.transform, (RectTransform)back.parent, title, LegacyFont(), AssetDatabase.LoadAssetAtPath<FrontEndStrings>("Assets/Data/Story/FrontEndStrings.asset")); // สร้างปุ่มและ Popup
            Transform loading = canvas.transform.Find("SamLoading"); if (loading != null) loading.SetAsLastSibling(); // หน้าโหลดอยู่บนสุดเสมอ
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene); // จดว่าแก้แล้ว
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene); // บันทึก
        }

        private static AchievementBookPanel BuildBook(RectTransform c, Font font, ShopStrings strings) // สร้างสมุดความสำเร็จ
        {
            RectTransform host = Rect("AchievementBook", c); // ตัวแม่ของสมุด
            Stretch(host); // ยืดเต็มจอ
            var panel = host.gameObject.AddComponent<AchievementBookPanel>(); // สคริปต์สมุด
            RectTransform root = Overlay("BookRoot", host); // พื้นมืด
            RectTransform book = Rect("Book", root); // รูปสมุดเปิด
            Place(book, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1400f, 753f)); // กลางจอ
            Img(book, S("BookOpen"), Color.white, true).preserveAspect = true; // รูปสมุด
            Text title = Txt("Title", book, font, strings != null ? strings.achievementsTitle : "Achievements", 64, TextAnchor.MiddleCenter, DarkBrown); // หัวข้อหน้าซ้าย
            title.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-290f, 190f), new Vector2(480f, 100f)); // บนหน้าซ้าย
            RectTransform trophy = Rect("Trophy", book); // ถ้วยรางวัล
            Place(trophy, new Vector2(0.5f, 0.5f), new Vector2(-290f, -50f), new Vector2(220f, 220f)); // กลางหน้าซ้าย
            Img(trophy, S("IconTrophy"), Color.white, false).preserveAspect = true; // รูปถ้วย
            var labels = new Object[4]; // ข้อความความสำเร็จสี่ข้อ
            var locks = new Object[4]; // กุญแจสี่อัน
            AchievementId[] ids = { AchievementId.Die10Times, AchievementId.Earn12Stars, AchievementId.NormalEnding, AchievementId.TrueEnding }; // ลำดับความสำเร็จ
            for (int i = 0; i < 4; i++) // สร้างแต่ละแถว
            {
                float y = 200f - i * 105f; // ความสูงของแถว
                RectTransform lockRt = Rect("Lock_" + i, book); // ไอคอนกุญแจ
                Place(lockRt, new Vector2(0.5f, 0.5f), new Vector2(110f, y), new Vector2(72f, 72f)); // ซ้ายของหน้าขวา
                Img(lockRt, S("IconLock"), Color.white, false).preserveAspect = true; // รูปกุญแจ
                Text row = Txt("Row_" + i, book, font, strings != null ? strings.AchievementLabel(ids[i]) : ids[i].ToString(), 44, TextAnchor.MiddleLeft, // ชื่อความสำเร็จ
                    new Color(DarkBrown.r, DarkBrown.g, DarkBrown.b, 0.55f)); // สีน้ำตาลจาง (ยังไม่ปลดล็อก)
                Place(row.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(350f, y), new Vector2(380f, 80f)); // ข้างกุญแจ
                labels[i] = row; // เก็บข้อความ
                locks[i] = lockRt.gameObject; // เก็บกุญแจ
            }
            Button close = IconButton("CloseButton", book, S("IconClose"), new Vector2(650f, 330f), new Vector2(100f, 100f)); // ปุ่มปิดมุมขวาบน
            SetRefs(panel, ("strings", strings), ("root", root.gameObject), ("titleText", title), ("closeButton", close)); // ผูกค่าสมุด
            SetArray(panel, "rowLabels", labels); // ผูกข้อความทุกแถว
            SetArray(panel, "rowLocks", locks); // ผูกกุญแจทุกแถว
            root.gameObject.SetActive(false); // ซ่อนไว้ก่อน
            return panel; // ส่งกลับ
        }

        // ------------------------------------------------------------------ Cutscene

        private static void BuildCutscene() // สร้างฉากคัตซีน
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // ฉากว่างใหม่
            NewCamera(Color.black); // กล้องพื้นหลังดำ
            Font font = LegacyFont(); // ฟอนต์
            RectTransform c = NewCanvas("CutsceneCanvas"); // Canvas หลัก
            FrontEndStrings strings = GetOrCreateStrings(); // ข้อความหน้าเกม

            RectTransform bgHost = Rect("Picture", c); // ภาพพื้นหลังคัตซีน
            Stretch(bgHost); // ยืดเต็มจอ
            bgHost.offsetMin = new Vector2(-30f, -30f); // เกินขอบนิดหน่อย ตอนจอสั่นจะไม่เห็นขอบ
            bgHost.offsetMax = new Vector2(30f, 30f); // เกินขอบอีกด้าน
            Image bg = Img(bgHost, null, Color.black, false); // รูปพื้นหลัง

            RectTransform left = Rect("PortraitLeft", c); // ภาพตัวละครด้านซ้าย
            Place(left, new Vector2(0f, 0f), new Vector2(360f, 600f), new Vector2(600f, 600f)); // ครึ่งตัว ส่วนจางอยู่หลังกล่องข้อความ
            Image leftImg = Img(left, null, Color.white, false); // รูปตัวละครซ้าย
            leftImg.raycastTarget = false; // ไม่รับการคลิก
            RectTransform right = Rect("PortraitRight", c); // ภาพตัวละครด้านขวา
            Place(right, new Vector2(1f, 0f), new Vector2(-360f, 600f), new Vector2(600f, 600f)); // มุมขวาล่าง
            Image rightImg = Img(right, null, Color.white, false); // รูปตัวละครขวา
            rightImg.raycastTarget = false; // ไม่รับการคลิก

            RectTransform box = Rect("TextBox", c); // กล่องข้อความ
            Place(box, new Vector2(0.5f, 0f), new Vector2(0f, 170f), new Vector2(1620f, 290f)); // ด้านล่างจอ
            Img(box, S("DialogFrame"), Color.white, true).raycastTarget = false; // กรอบกล่องข้อความ
            Text speaker = Txt("Speaker", box, font, "", 44, TextAnchor.UpperLeft, DarkBrown); // ชื่อคนพูด
            speaker.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(speaker.rectTransform, new Vector2(0f, 1f), new Vector2(360f, -78f), new Vector2(600f, 56f)); // ในกรอบ
            Text body = Txt("Body", box, font, "", 42, TextAnchor.UpperLeft, DarkBrown); // บทพูด
            Stretch(body.rectTransform); // ยืดเต็มกล่อง
            body.rectTransform.offsetMin = new Vector2(64f, 50f); // เว้นขอบซ้ายล่าง
            body.rectTransform.offsetMax = new Vector2(-64f, -112f); // เว้นขอบขวาบน
            Text hint = Txt("ContinueHint", box, font, "", 30, TextAnchor.LowerRight, new Color(DarkBrown.r, DarkBrown.g, DarkBrown.b, 0.6f)); // คำใบ้ให้กดต่อ
            Stretch(hint.rectTransform); // ยืดเต็มกล่อง
            hint.rectTransform.offsetMin = new Vector2(70f, 40f); // เว้นขอบซ้ายล่าง
            hint.rectTransform.offsetMax = new Vector2(-70f, -40f); // เว้นขอบขวาบน

            Text big = Txt("BigText", c, font, "", 66, TextAnchor.MiddleCenter, Color.white); // ข้อความใหญ่กลางจอ
            Stretch(big.rectTransform); // ยืดเต็มจอ
            big.rectTransform.offsetMin = new Vector2(160f, 0f); // เว้นขอบซ้าย
            big.rectTransform.offsetMax = new Vector2(-160f, 0f); // เว้นขอบขวา
            big.lineSpacing = 1.3f; // ระยะห่างบรรทัด
            big.fontStyle = FontStyle.Bold; // ตัวหนา
            big.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            RectTransform flashRt = Rect("Flash", c); // แฟลชฟ้าผ่า
            Stretch(flashRt); // ยืดเต็มจอ
            Image flash = Img(flashRt, null, new Color(1f, 1f, 1f, 0f), false); // สีขาวใส
            flash.raycastTarget = false; // ไม่รับการคลิก

            // Skip: ตัวอักษรขาวขอบดำ ไม่มีรูปปุ่ม
            Text skipLabel = Txt("SkipButton", c, font, "Skip", 52, TextAnchor.MiddleRight, Color.white); // ข้อความ Skip
            skipLabel.fontStyle = FontStyle.Bold; // ตัวหนา
            skipLabel.raycastTarget = true; // ให้กดได้
            Place(skipLabel.rectTransform, new Vector2(1f, 1f), new Vector2(-150f, -70f), new Vector2(220f, 80f)); // มุมขวาบน
            AddOutline(skipLabel, Color.black).effectDistance = new Vector2(3f, -3f); // ขอบดำหนา
            var skip = skipLabel.gameObject.AddComponent<Button>(); // ทำให้เป็นปุ่ม
            skip.targetGraphic = skipLabel; // ตัวอักษรเปลี่ยนสีตอนกด

            // Story Complete (หลังฉากจบจริง)
            RectTransform completeRoot = Overlay("StoryComplete", c); // พื้นมืดหน้าสรุป
            RectTransform card = Card(completeRoot, Vector2.zero, new Vector2(900f, 700f)); // การ์ดสรุป
            Text completeTitle = Header(card, font, new Vector2(0f, 330f)); // ป้ายหัวข้อ
            Text starsValue = ResultRow(card, font, S("IconStar"), strings.starsLabel, 120f); // แถวจำนวนดาว
            Text secretValue = ResultRow(card, font, Story("StarSecret.png"), strings.secretStarsLabel, 10f); // แถวดาวลับ
            Text timeValue = ResultRow(card, font, S("IconStopwatch"), strings.timeLabel, -100f); // แถวเวลา
            Button menu = TextButton("MenuButton", card, S("BtnBlueA"), font, new Vector2(0f, -245f), new Vector2(380f, 116f), Color.white, out Text menuLabel); // ปุ่มกลับเมนู
            completeRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            var player = new GameObject("CutscenePlayer").AddComponent<CutscenePlayer>(); // สคริปต์เล่นคัตซีน
            SetRefs(player, // ผูกค่าทั้งหมดของคัตซีน
                ("state", GetOrCreateModeState()), // สถานะโหมดเกม
                ("progress", Progress()), // ความคืบหน้า
                ("strings", strings), // ข้อความ
                ("background", bg), ("backgroundRect", bgHost), ("portraitLeft", leftImg), ("portraitRight", rightImg), // ภาพพื้นหลังและตัวละคร
                ("textBox", box.gameObject), ("speakerText", speaker), ("bodyText", body), ("bigText", big), ("continueHint", hint), // กล่องข้อความ
                ("flash", flash), ("skipButton", skip), ("skipLabel", skipLabel), // แฟลชและปุ่มข้าม
                ("completeRoot", completeRoot.gameObject), ("completeTitle", completeTitle), ("starsText", starsValue), ("secretStarsText", secretValue), ("timeText", timeValue), // หน้าสรุป
                ("menuButton", menu), ("menuLabel", menuLabel)); // ปุ่มเมนู
            SetArray(player, "cutscenes", BuildCutsceneAssets()); // ผูกคัตซีนทั้งสี่

            NewEventSystem(); // ตัวรับ input ของ UI
            Save(scene, CutsceneScene); // บันทึกฉาก
        }

        private static Text ResultRow(RectTransform card, Font font, Sprite icon, string label, float y) // สร้างแถวสรุป (ไอคอน ชื่อ ค่า)
        {
            RectTransform iconRt = Rect("Icon_" + label, card); // ไอคอน
            Place(iconRt, new Vector2(0.5f, 0.5f), new Vector2(-280f, y), new Vector2(96f, 96f)); // ซ้ายสุด
            Img(iconRt, icon, Color.white, false).preserveAspect = true; // รูปไอคอน
            Text name = Txt("Label_" + label, card, font, label, 52, TextAnchor.MiddleLeft, DarkBrown); // ชื่อแถว
            name.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(name.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-50f, y), new Vector2(340f, 90f)); // ข้างไอคอน
            Text value = Txt("Value_" + label, card, font, "", 56, TextAnchor.MiddleRight, DarkBrown); // ค่าของแถว
            value.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(value.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(195f, y), new Vector2(260f, 90f)); // ขอบขวาห่างกรอบ 75 px
            return value; // ส่งกลับช่องค่า
        }

        // สีพื้นของสไลด์คัตซีน (ข้อความเป็นภาษาอังกฤษ ภาษาของเกม). รูป: Assets/Art/UI/Story/Cutscenes/<Id>_<n>.png
        private static readonly Color Dawn = new Color(1f, 0.85f, 0.65f), Day = new Color(0.62f, 0.82f, 0.98f), // รุ่งเช้า กลางวัน
            Shop = new Color(0.86f, 0.66f, 0.42f), Dusk = new Color(0.95f, 0.62f, 0.45f), Storm = new Color(0.25f, 0.18f, 0.35f), // ในร้าน เย็น พายุ
            Grey = new Color(0.6f, 0.64f, 0.7f), Clear = new Color(0.55f, 0.85f, 1f); // ฟ้าหม่น ฟ้าใส

        private static Object[] BuildCutsceneAssets() // สร้างไฟล์คัตซีนทั้งสี่
        {
            // ตัวละครที่พูดแสดงครึ่งตัว
            Sprite sam = Story("Portrait_Sam_Half.png"), john = Story("Portrait_UncleJohn_Half.png"), tempest = Story("Portrait_Tempest.png"); // รูปตัวละคร
            var list = new List<Object> // รายการคัตซีน
            {
                Cutscene(CutsceneId.Opening, false, EndingKind.Normal, CutsceneNext.Shop, new[] // ฉากเปิดเรื่อง แล้วไปร้าน
                {
                    Slide(Dawn, null, false, "", "Sunrise spills over the rooftops. Sam bolts awake. Today feels different, as if the sky itself is holding its breath."), // สไลด์ 1
                    Slide(Dawn, sam, false, "Sam", "Red jacket? Check. Lucky goggles? Check. Whatever today throws at me, I'm ready for it!"), // สไลด์ 2
                    Slide(Day, null, false, "", "Down the cobbled street to Uncle John's Weather for Sale, the only shop in town that sells sunshine by the bottle."), // สไลด์ 3
                    Slide(Shop, sam, false, "Sam", "Uncle John? ...Hello? The lamps are lit, the bell rang... but nobody's here."), // สไลด์ 4
                    Slide(Shop, john, true, "A note on the counter", "Sam, I'm away for the day. The shop is yours. Every customer will tell you the weather they need: find it, bottle it, bring it home. I'm counting on you! - Uncle John"), // สไลด์ 5 จดหมายของลุงจอห์น
                    Slide(Shop, sam, false, "Sam", "The whole shop... on my own? Okay. Deep breath. Today, I'm the keeper of the weather!"), // สไลด์ 6
                }),
                // หลังบทพูดของลุงจอห์นในร้าน
                Cutscene(CutsceneId.NormalEnding, true, EndingKind.Normal, CutsceneNext.Title, new[] // ฉากจบปกติ แล้วกลับหน้าแรก
                {
                    Slide(Dusk, john, true, "Uncle John", "Not one customer left empty-handed. Sam... you were born for this. Will you open up with me again tomorrow?"), // สไลด์ 1
                    Slide(Dusk, sam, false, "Sam", "Every single day, Uncle John! Rain, snow, sun or wind - just say the word!"), // สไลด์ 2
                    Slide(Grey, null, false, "", "But high above the rooftops, the sky stays a dull, heavy grey... as if something out there is still waiting."), // สไลด์ 3
                    BigSlide("Normal Ending"), // ข้อความใหญ่ฉากจบปกติ
                    BigSlide("There's something you missed...\n\nCollect all 4 Shards"), // คำใบ้ให้เก็บเศษคริสตัล
                }),
                // หลังบทพูดของลุงจอห์นในร้าน เมื่อมีเศษครบสี่ชิ้น
                Cutscene(CutsceneId.TrueIntro, false, EndingKind.True, CutsceneNext.Boss, new[] // ก่อนสู้บอส แล้วไปฉากบอส
                {
                    Slide(Storm, null, false, "", "CRACK! Thunder splits the sky in two. In a single heartbeat, the whole town is swallowed by darkness.", flash: true, shake: true), // สไลด์ 1 ฟ้าผ่า
                    Slide(Storm, tempest, true, "Tempest", "WHO dares bottle MY weather?! Every drop of rain, every gust of wind - it all belongs to ME!", flash: true, shake: true), // สไลด์ 2 Tempest ปรากฏ
                    Slide(Storm, null, false, "", "Rain, snow, scorching heat and howling wind tear through the streets. People run for cover as the storm goes wild.", shake: true), // สไลด์ 3
                    Slide(Storm, null, false, "", "Then Sam's bag begins to glow. The four Shards rise into the sky... and fuse into a shining purple bottle!"), // สไลด์ 4
                    Slide(Storm, john, true, "Uncle John", "Sam! That bottle is the only thing strong enough to hold a storm like this. Catch him!"), // สไลด์ 5
                    Slide(Storm, sam, false, "Sam", "Hey, storm! You want your weather back? Come and get it - because I'm bottling YOU!", shake: true), // สไลด์ 6
                }),
                // หลัง "Boss Sealed"
                Cutscene(CutsceneId.TrueEnding, true, EndingKind.True, CutsceneNext.CompleteScreen, new[] // ฉากจบจริง แล้วไปหน้าสรุป
                {
                    Slide(Storm, null, false, "", "With one last roar, Tempest spirals into the bottle. The glass flashes every colour of the rainbow - and the cork slams shut. POP!"), // สไลด์ 1
                    Slide(Storm, tempest, true, "Tempest", "Hmph... Fine. You win, little shopkeeper. I'll stay in here... for now."), // สไลด์ 2
                    Slide(Clear, null, false, "", "The clouds tear open. Sunlight pours over the town, and a rainbow stretches from one end of the sky to the other."), // สไลด์ 3
                    Slide(Clear, john, true, "Uncle John", "Sam... you didn't just run the shop. You saved the whole town. I've never been prouder of you."), // สไลด์ 4
                    Slide(Clear, sam, false, "Sam", "Then let's make it official - Weather for Sale is OPEN for business!"), // สไลด์ 5
                    BigSlide("Secret Ending"), // ข้อความใหญ่ฉากจบลับ
                }),
            };
            return list.ToArray(); // ส่งกลับเป็นอาร์เรย์
        }

        /// <summary>สไลด์ (นับจาก 1) ที่รูป CGI ไม่มีคนพูดอยู่: Opening 5 เป็นภาพจดหมายของลุงจอห์น.</summary>
        private static readonly (CutsceneId, int)[] SpeakerNotInPicture = { (CutsceneId.Opening, 5) }; // รายการสไลด์ที่ต้องโชว์ภาพตัวละครทับ

        private static CutsceneSlide Slide(Color colour, Sprite portrait, bool right, string speaker, string text, bool flash = false, bool shake = false) // สร้างสไลด์ปกติ
            => new CutsceneSlide { backgroundColor = colour, portrait = portrait, portraitRight = right, speaker = speaker, text = text, flash = flash, shake = shake }; // ค่าของสไลด์

        private static CutsceneSlide BigSlide(string text) // สร้างสไลด์ข้อความใหญ่พื้นดำ
            => new CutsceneSlide { backgroundColor = Color.black, text = text, bigCentredText = true }; // ค่าของสไลด์

        private static CutsceneData Cutscene(CutsceneId id, bool recordsEnding, EndingKind ending, CutsceneNext next, CutsceneSlide[] slides) // โหลดหรือสร้างไฟล์คัตซีน
        {
            CutsceneData data = GetOrCreate<CutsceneData>(DataFolder + "/Cutscene_" + id + ".asset"); // โหลดหรือสร้างไฟล์
            if (data.slides == null || data.slides.Length == 0) // ใหม่หรือว่าง: ใส่ค่าเริ่มต้น
            {
                data.id = id; // รหัสคัตซีน
                data.slides = slides; // สไลด์ทั้งหมด
                data.recordsEnding = recordsEnding; // บันทึกว่าได้ฉากจบไหม
                data.ending = ending; // ชนิดฉากจบ
                data.next = next; // ไปไหนต่อ
            }
            // รูปหาจากชื่อไฟล์; ไฟล์ที่แก้แล้วเก็บข้อความเดิม ตัวละครแสดงครึ่งตัว
            for (int i = 0; i < data.slides.Length; i++) // วนทุกสไลด์
            {
                Sprite portrait = data.slides[i].portrait; // รูปตัวละครปัจจุบัน
                if (portrait != null && (portrait.name == "Portrait_Sam" || portrait.name == "Portrait_UncleJohn")) // ถ้าเป็นรูปเต็มตัวแบบเก่า
                    data.slides[i].portrait = Story(portrait.name + "_Half.png"); // เปลี่ยนเป็นรูปครึ่งตัว
                Sprite picture = AssetDatabase.LoadAssetAtPath<Sprite>(CutsceneArt + id + "_" + (i + 1) + ".png"); // หารูปพื้นหลังของสไลด์
                if (picture != null) data.slides[i].background = picture; // มีรูปก็ใส่
            }
            // สไลด์ CGI ที่ไม่มีคนพูดในรูป ให้แสดงรูปครึ่งตัวทับ
            foreach ((CutsceneId slideOf, int slideNumber) in SpeakerNotInPicture) // วนรายการ
                if (slideOf == id && slideNumber <= data.slides.Length && data.slides[slideNumber - 1].portrait != null) // ตรงคัตซีนนี้และมีรูปตัวละคร
                    data.slides[slideNumber - 1].portraitOverPicture = true; // แสดงตัวละครทับภาพ
            EditorUtility.SetDirty(data); // บอกว่าไฟล์ถูกแก้
            AssetDatabase.SaveAssetIfDirty(data); // บันทึกทันที กันโดนโหลดใหม่เป็นค่าว่าง
            return data; // ส่งกลับ
        }

        // ------------------------------------------------------------------ Level Select

        private static void BuildLevelSelect() // สร้างฉากเลือกด่าน
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // ฉากว่างใหม่
            NewCamera(new Color(0.55f, 0.78f, 0.98f)); // กล้องพื้นหลังฟ้า
            Font font = LegacyFont(); // ฟอนต์
            RectTransform c = NewCanvas("LevelSelectCanvas"); // Canvas หลัก
            FrontEndStrings strings = GetOrCreateStrings(); // ข้อความหน้าเกม
            var catalog = AssetDatabase.LoadAssetAtPath<MapCatalog>("Assets/Data/Shop/MapCatalog.asset"); // รายการแผนที่

            RectTransform bgRt = Rect("Background", c); // พื้นหลัง
            Stretch(bgRt); // ยืดเต็มจอ
            Sprite tableArt = Story("LevelSelectBG.png"); // รูปโต๊ะแผนที่ (การ์ดแผนที่วางบนกระดาษ)
            Img(bgRt, tableArt != null ? tableArt : Story("Cover.jpg"), tableArt != null ? Color.white : new Color(0.55f, 0.55f, 0.6f), false); // ไม่มีรูปใช้ปกสีหม่นแทน

            RectTransform board = Rect("Board", c); // ตัวแม่ไว้จัดวางเท่านั้น
            Place(board, new Vector2(0.5f, 0.5f), new Vector2(0f, -30f), new Vector2(1640f, 920f)); // ต่ำกว่ากลางจอ 30
            Text title = Header(board, font, new Vector2(0f, 440f)); // ป้ายหัวข้อ ขอบบนห่างจอ 15 px

            // แผนที่สี่ใบวาดอยู่บนกระดาษ (LevelSelectBG.png 1920x1080): ปุ่มเป็นพื้นที่ใสทับแผนที่ ดาวด้านบน ชื่อบนแคปซูลด้านล่าง
            // หน่วย canvas จากกลาง (board ต่ำลง 30); ลำดับ: rainforest, valley, desert, glacier
            Rect[] painted = // ตำแหน่งแผนที่บนภาพ
            {
                new Rect(-326f, 220f, 610f, 320f), // ซ้ายบน: ป่าฝนและน้ำตก
                new Rect(300f, 236f, 580f, 310f), // ขวาบน: หุบเขาแดงในลม (valley)
                new Rect(-330f, -84f, 620f, 330f), // ซ้ายล่าง: ซุ้มหินทะเลทราย (สูงเท่าธารน้ำแข็ง ชื่อและดาวจะตรงกัน)
                new Rect(354f, -84f, 690f, 330f), // ขวาล่าง: ธารน้ำแข็ง
            };
            int count = catalog != null ? Mathf.Min(4, catalog.Count) : 0; // จำนวนแผนที่ (สูงสุด 4)
            var buttons = new Object[count]; // ปุ่มแผนที่
            var names = new Object[count]; // ชื่อแผนที่
            var stars = new Object[count * 3]; // ดาวแผนที่ละ 3 ดวง
            for (int i = 0; i < count; i++) // สร้างแต่ละแผนที่
            {
                MapEntry map = catalog.maps[i]; // ข้อมูลแผนที่
                RectTransform cardRt = Rect("Map_" + map.id, board); // พื้นที่ปุ่ม
                Place(cardRt, new Vector2(0.5f, 0.5f), painted[i].position, painted[i].size); // ทับแผนที่ที่วาดไว้
                Image hit = Img(cardRt, null, new Color(1f, 1f, 1f, 0f), false); // ใส: ภาพวาดคือรูปแผนที่
                var button = cardRt.gameObject.AddComponent<Button>(); // ทำให้เป็นปุ่ม
                button.targetGraphic = hit; // รูปของปุ่ม
                button.transition = Selectable.Transition.None; // ไม่เปลี่ยนสีตอนกด
                RectTransform labelRt = Rect("Label", cardRt); // ป้ายชื่อ
                Place(labelRt, new Vector2(0.5f, 0f), new Vector2(0f, 48f), new Vector2(320f, 80f)); // ยกขึ้นจากขอบล่างแผนที่
                Img(labelRt, S("CapsuleWood"), Color.white, false).raycastTarget = false; // แคปซูลไม้
                Text name = Txt("Name", labelRt, font, map.displayName, 40, TextAnchor.MiddleCenter, DarkBrown); // ชื่อแผนที่
                Stretch(name.rectTransform); // ยืดเต็มแคปซูล
                name.rectTransform.offsetMin = new Vector2(40f, 8f); // อยู่ในแคปซูล ไม่ทับหมุด
                name.rectTransform.offsetMax = new Vector2(-40f, -8f); // เว้นขอบอีกด้าน
                name.resizeTextForBestFit = true; // ย่อให้พอดี
                name.resizeTextMinSize = 24; // ขนาดเล็กสุด
                name.resizeTextMaxSize = 40; // ขนาดใหญ่สุด
                name.fontStyle = FontStyle.Bold; // ตัวหนา
                for (int s = 0; s < 3; s++) // ดาวสามดวง
                {
                    RectTransform star = Rect("Star_" + s, cardRt); // rect ดาว
                    Place(star, new Vector2(0.5f, 1f), new Vector2(-80f + s * 80f, -110f), new Vector2(76f, 76f)); // ต่ำจากขอบบน ไม่ทับป้ายหัวข้อ
                    Image starImg = Img(star, S("StarSmallEmpty"), Color.white, false); // รูปดาวว่าง
                    starImg.preserveAspect = true; // รักษาสัดส่วน
                    starImg.raycastTarget = false; // ไม่รับการคลิก
                    stars[i * 3 + s] = starImg; // เก็บดาว
                }
                buttons[i] = button; // เก็บปุ่ม
                names[i] = name; // เก็บชื่อ
            }

            // ช่องลับบนเข็มทิศกลางภาพ: ปุ่มกลม มี Tempest อยู่ข้างใน; คำใบ้อยู่ใต้แผนที่
            RectTransform secret = Rect("Secret", board); // ช่องลับ
            Place(secret, new Vector2(0.5f, 0.5f), new Vector2(0f, 90f), new Vector2(220f, 220f)); // กลางกระดาน
            Sprite secretFrame = Story("SecretSlotFrame.png"); // กรอบช่องลับ
            Image secretBg = Img(secret, secretFrame != null ? secretFrame : S("RoundWood"), Color.white, false); // ไม่มีกรอบใช้ปุ่มไม้กลมแทน
            secretBg.preserveAspect = true; // รักษาสัดส่วน
            var secretButton = secret.gameObject.AddComponent<Button>(); // ทำให้เป็นปุ่ม
            secretButton.targetGraphic = secretBg; // รูปของปุ่ม
            // Tempest สีเต็มในวงกรอบ (ไม่มีกุญแจ: "???" และคำใบ้บอกว่าล็อก)
            RectTransform tempestRt = Rect("Tempest", secret); // rect รูป Tempest
            Place(tempestRt, new Vector2(0.5f, 0.5f), new Vector2(0f, 8f), new Vector2(140f, 124f)); // ในวงกรอบ
            Image tempestImg = Img(tempestRt, Story("Portrait_Tempest.png"), Color.white, false); // รูป Tempest
            tempestImg.preserveAspect = true; // รักษาสัดส่วน
            tempestImg.raycastTarget = false; // ไม่รับการคลิก
            Text secretHint = Txt("Hint", board, font, strings.secretLockedHint, 28, TextAnchor.UpperCenter, Color.white); // คำใบ้ตอนกดช่องที่ล็อก
            Place(secretHint.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -318f), new Vector2(520f, 44f)); // ใต้แผนที่
            AddOutline(secretHint, Outline); // ขอบตัวอักษร
            secretHint.gameObject.SetActive(false); // โชว์ครู่เดียวตอนกดช่องที่ล็อก

            Button back = RoundIconButton("BackButton", c, S("IconBack"), new Vector2(0f, 1f), new Vector2(100f, -100f)); // ปุ่มกลับมุมซ้ายบน

            // รายละเอียดแผนที่
            RectTransform detail = Overlay("Details", c); // พื้นมืดหน้ารายละเอียด
            RectTransform dCard = Card(detail, Vector2.zero, new Vector2(900f, 760f)); // การ์ดรายละเอียด
            Text dName = Header(dCard, font, new Vector2(0f, 360f)); // ป้ายชื่อแผนที่
            var dStars = new Object[3]; // ดาวใหญ่สามดวง
            for (int s = 0; s < 3; s++) // สร้างดาวแต่ละดวง
            {
                RectTransform star = Rect("Star_" + s, dCard); // rect ดาว
                Place(star, new Vector2(0.5f, 0.5f), new Vector2(-150f + s * 150f, s == 1 ? 175f : 158f), new Vector2(120f, 120f)); // ดวงกลางสูงกว่า ไม่ทับป้าย
                Image img = Img(star, S("StarBigEmpty"), Color.white, false); // รูปดาวว่าง
                img.preserveAspect = true; // รักษาสัดส่วน
                dStars[s] = img; // เก็บดาว
            }
            var lines = new Object[3]; // ข้อความเงื่อนไขดาว
            for (int s = 0; s < 3; s++) // สร้างแต่ละบรรทัด
            {
                Text line = Txt("StarLine_" + s, dCard, font, "", 40, TextAnchor.MiddleCenter, DarkBrown); // บรรทัดเงื่อนไข
                Place(line.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 48f - s * 56f), new Vector2(700f, 54f)); // เรียงลงมา
                lines[s] = line; // เก็บบรรทัด
            }
            RectTransform shardIcon = Rect("ShardIcon", dCard); // ไอคอนเศษคริสตัล
            Place(shardIcon, new Vector2(0.5f, 0.5f), new Vector2(-120f, -140f), new Vector2(76f, 76f)); // ใต้ข้อความ
            Image shardImg = Img(shardIcon, S("IconShardEmpty"), Color.white, false); // รูปเศษว่าง
            shardImg.preserveAspect = true; // รักษาสัดส่วน
            Text shardText = Txt("ShardText", dCard, font, "", 46, TextAnchor.MiddleLeft, DarkBrown); // ข้อความเศษคริสตัล
            shardText.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(shardText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(90f, -140f), new Vector2(320f, 70f)); // ข้างไอคอน
            Button dStart = TextButton("StartButton", dCard, S("BtnBlueA"), font, new Vector2(0f, -268f), new Vector2(400f, 116f), Color.white, out Text dStartLabel); // ปุ่มเริ่มด่าน
            Button dClose = IconButton("CloseButton", dCard, S("IconClose"), new Vector2(455f, 300f), new Vector2(96f, 96f)); // ปุ่มปิด ข้างป้ายชื่อ
            detail.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            var select = new GameObject("LevelSelect").AddComponent<LevelSelect>(); // สคริปต์หน้าเลือกด่าน
            SetRefs(select, // ผูกค่าทั้งหมดของหน้าเลือกด่าน
                ("state", GetOrCreateModeState()), // สถานะโหมดเกม
                ("session", Session()), // รอบการเล่น
                ("progress", Progress()), // ความคืบหน้า
                ("catalog", catalog), ("suctionConfig", AssetDatabase.LoadAssetAtPath<SuctionConfig>("Assets/Data/Suction/SuctionConfig.asset")), // รายการแผนที่และค่าดูด
                ("strings", strings), // ข้อความ
                ("starFull", S("StarSmall")), ("starEmpty", S("StarSmallEmpty")), ("shardFull", S("IconShard")), ("shardEmpty", S("IconShardEmpty")), // รูปดาวและเศษ
                ("title", title), ("secretButton", secretButton), ("secretLabel", null), ("secretLock", null), // ช่องลับ (ไม่มีชื่อและกุญแจ)
                ("secretPicture", tempestImg), ("secretHint", secretHint), // รูปและคำใบ้ช่องลับ
                ("bossConfig", AssetDatabase.LoadAssetAtPath<WeatherForSale.Boss.BossConfig>("Assets/Data/Boss/BossConfig.asset")), // ค่าตั้งบอส
                ("secretStarFull", Story("StarSecret.png")), ("secretStarEmpty", Story("StarSecretEmpty.png")), ("backButton", back), // ดาวลับและปุ่มกลับ
                ("detailRoot", detail.gameObject), ("detailName", dName), ("detailShardIcon", shardImg), ("detailShardText", shardText), // หน้ารายละเอียด
                ("detailStart", dStart), ("detailStartLabel", dStartLabel), ("detailClose", dClose)); // ปุ่มในหน้ารายละเอียด
            SetArray(select, "mapButtons", buttons); // ผูกปุ่มแผนที่
            SetArray(select, "mapPictures", new Object[0]); // แผนที่วาดอยู่บนพื้นหลังแล้ว
            SetArray(select, "mapNames", names); // ผูกชื่อแผนที่
            SetArray(select, "mapStars", stars); // ผูกดาวแผนที่
            SetArray(select, "detailStars", dStars); // ผูกดาวหน้ารายละเอียด
            SetArray(select, "detailStarLines", lines); // ผูกบรรทัดเงื่อนไข
            title.text = strings.levelSelectTitle; // ข้อความหัวข้อ
            dStartLabel.text = strings.startLabel; // ข้อความปุ่มเริ่ม

            NewEventSystem(); // ตัวรับ input ของ UI
            Save(scene, LevelSelectScene); // บันทึกฉาก
        }

        // ------------------------------------------------------------------ build settings

        private static void FixBuildSettings() // จัดลำดับฉากใน Build Settings
        {
            var scenes = new List<EditorBuildSettingsScene>(); // รายการฉากใหม่
            void Add(string path) { if (System.IO.File.Exists(path) && !scenes.Exists(s => s.path == path)) scenes.Add(new EditorBuildSettingsScene(path, true)); } // เพิ่มฉากที่มีอยู่จริงและยังไม่ซ้ำ
            Add(TitleScene); // หน้าแรกเป็นลำดับแรก
            Add(CutsceneScene); // คัตซีน
            Add("Assets/Scenes/Shop.unity"); // ร้าน
            Add(LevelSelectScene); // เลือกด่าน
            foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes) Add(s.path); // เก็บฉากแผนที่และบอสเดิม ตัดที่หายไป
            EditorBuildSettings.scenes = scenes.ToArray(); // บันทึกรายการ
        }

        // ------------------------------------------------------------------ helpers

        private static void Save(UnityEngine.SceneManagement.Scene scene, string path) // บันทึกฉาก
        {
            EditorSceneManager.MarkSceneDirty(scene); // บอกว่าฉากถูกแก้
            EditorSceneManager.SaveScene(scene, path); // บันทึกลงไฟล์
        }

        private static Camera NewCamera(Color background) // สร้างกล้องหลัก
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" }; // วัตถุกล้อง
            var cam = go.AddComponent<Camera>(); // ใส่กล้อง
            cam.clearFlags = CameraClearFlags.SolidColor; // พื้นหลังสีเรียบ
            cam.backgroundColor = background; // สีพื้นหลัง
            go.AddComponent<AudioListener>(); // ตัวรับเสียง
            return cam; // ส่งกลับ
        }

        private static RectTransform NewCanvas(string name) // สร้าง Canvas ที่ย่อขยายตามจอ
        {
            var go = new GameObject(name, typeof(RectTransform)); // วัตถุ Canvas
            var canvas = go.AddComponent<Canvas>(); // ใส่ Canvas
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; // วาดทับหน้าจอ
            var scaler = go.AddComponent<CanvasScaler>(); // ปรับขนาดตามจอ
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; // ย่อขยายตามขนาดจอ
            scaler.referenceResolution = new Vector2(1920f, 1080f); // ความละเอียดอ้างอิง
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; // เทียบกว้างหรือสูง
            scaler.matchWidthOrHeight = 0.5f; // เทียบเท่า ๆ กัน
            go.AddComponent<GraphicRaycaster>(); // รับการคลิก UI
            return (RectTransform)go.transform; // ส่งกลับ
        }

        private static void NewEventSystem() // สร้าง EventSystem
        {
            var go = new GameObject("EventSystem"); // วัตถุ EventSystem
            go.AddComponent<EventSystem>(); // ใส่ EventSystem
            var module = go.AddComponent<InputSystemUIInputModule>(); // โมดูล input ใหม่
            if (module.actionsAsset == null) module.AssignDefaultActions(); // ใช้ปุ่มมาตรฐานถ้ายังไม่มี
        }

        private static RectTransform Rect(string name, Transform parent) // สร้าง RectTransform ลูก
        {
            var go = new GameObject(name, typeof(RectTransform)); // วัตถุใหม่
            go.transform.SetParent(parent, false); // ไว้ใต้ตัวแม่
            return (RectTransform)go.transform; // ส่งกลับ
        }

        private static void Stretch(RectTransform rt) // ยืดเต็มตัวแม่
        {
            rt.anchorMin = Vector2.zero; // มุมล่างซ้าย
            rt.anchorMax = Vector2.one; // มุมบนขวา
            rt.offsetMin = rt.offsetMax = Vector2.zero; // ไม่เว้นขอบ
        }

        private static void Place(RectTransform rt, Vector2 anchor, Vector2 position, Vector2 size) // วางตำแหน่งและขนาด (จุดหมุนกลาง)
        {
            rt.anchorMin = rt.anchorMax = anchor; // จุดยึด
            rt.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            rt.anchoredPosition = position; // ตำแหน่ง
            rt.sizeDelta = size; // ขนาด
        }

        private static Image Img(RectTransform rt, Sprite sprite, Color colour, bool sliced) // ใส่รูปให้ rect
        {
            var img = rt.gameObject.AddComponent<Image>(); // ใส่ Image
            img.sprite = sprite; // รูป
            img.color = colour; // สี
            if (sliced && sprite != null && sprite.border != Vector4.zero) img.type = Image.Type.Sliced; // ตัด 9 ช่องถ้ารูปมีขอบ
            return img; // ส่งกลับ
        }

        private static Text Txt(string name, Transform parent, Font font, string text, int size, TextAnchor anchor, Color colour) // สร้างข้อความ
        {
            RectTransform rt = Rect(name, parent); // rect ใหม่
            var t = rt.gameObject.AddComponent<Text>(); // ใส่ Text
            t.font = font; // ฟอนต์
            t.text = text; // ข้อความ
            t.fontSize = size; // ขนาด
            t.alignment = anchor; // การจัดวาง
            t.color = colour; // สี
            t.horizontalOverflow = HorizontalWrapMode.Wrap; // ขึ้นบรรทัดใหม่เมื่อยาว
            t.verticalOverflow = VerticalWrapMode.Overflow; // ล้นแนวตั้งได้
            t.raycastTarget = false; // ไม่รับการคลิก
            return t; // ส่งกลับ
        }

        private static UnityEngine.UI.Outline AddOutline(Text text, Color colour) // ใส่ขอบตัวอักษร
        {
            var outline = text.gameObject.AddComponent<UnityEngine.UI.Outline>(); // ใส่ Outline
            outline.effectColor = colour; // สีขอบ
            return outline; // ส่งกลับ
        }

        private static RectTransform Overlay(string name, RectTransform parent) // พื้นดำโปร่งเต็มจอ
        {
            RectTransform rt = Rect(name, parent); // rect ใหม่
            Stretch(rt); // ยืดเต็มจอ
            Img(rt, null, new Color(0f, 0f, 0f, 0.7f), false); // สีดำโปร่ง 70%
            return rt; // ส่งกลับ
        }

        private static RectTransform Card(RectTransform parent, Vector2 position, Vector2 size) // การ์ดแผ่นใหญ่
        {
            RectTransform rt = Rect("Card", parent); // rect ใหม่
            Place(rt, new Vector2(0.5f, 0.5f), position, size); // วางตำแหน่ง
            Img(rt, S("PanelLarge"), Color.white, true); // รูปแผ่นการ์ด
            return rt; // ส่งกลับ
        }

        /// <summary>ป้ายหัวข้อสีกรมท่า มีข้อความขาวขอบเข้มบนหน้าป้าย.</summary>
        private static Text Header(RectTransform card, Font font, Vector2 position) // สร้างป้ายหัวข้อ
        {
            RectTransform header = Rect("Header", card); // rect ป้าย
            Place(header, new Vector2(0.5f, 0.5f), position, SuctionStageBuilder.HeaderSize); // วางตำแหน่ง
            Img(header, S("RibbonBlue"), Color.white, false); // รูปป้ายสีน้ำเงิน
            Text text = Txt("Title", header, font, "", 50, TextAnchor.MiddleCenter, Color.white); // ข้อความหัวข้อ
            SuctionStageBuilder.PlaceOnHeaderFace(text.rectTransform); // วางบนหน้าป้าย
            text.fontStyle = FontStyle.Bold; // ตัวหนา
            text.resizeTextForBestFit = true; // ย่อให้พอดี
            text.resizeTextMinSize = 28; // ขนาดเล็กสุด
            text.resizeTextMaxSize = 50; // ขนาดใหญ่สุด
            AddOutline(text, Outline).effectDistance = new Vector2(3f, -3f); // ขอบหนา 3
            return text; // ส่งกลับ
        }

        private static Button TextButton(string name, Transform parent, Sprite sprite, Font font, Vector2 position, Vector2 size, Color textColour, out Text label) // ปุ่มรูปพร้อมข้อความ
        {
            RectTransform rt = Rect(name, parent); // rect ใหม่
            Place(rt, new Vector2(0.5f, 0.5f), position, size); // วางตำแหน่ง
            Image img = Img(rt, sprite, Color.white, true); // รูปปุ่ม
            var button = rt.gameObject.AddComponent<Button>(); // ใส่ Button
            button.targetGraphic = img; // รูปที่เปลี่ยนสีตอนกด
            label = Txt("Label", rt, font, "", 50, TextAnchor.MiddleCenter, textColour); // ข้อความบนปุ่ม
            Stretch(label.rectTransform); // ยืดเต็มปุ่ม
            label.fontStyle = FontStyle.Bold; // ตัวหนา
            if (textColour == Color.white) AddOutline(label, Outline).effectDistance = new Vector2(2f, -2f); // ตัวขาวใส่ขอบเข้ม
            return button; // ส่งกลับ
        }

        /// <summary>การ์ดรูปใน Mode Select (รูป 720 x 998) มีชื่อโหมดบนแคปซูลไม้ใกล้ขอบล่าง.</summary>
        private static Button ModeCardButton(string name, Transform parent, Sprite card, Font font, Vector2 position, out Text label) // สร้างการ์ดเลือกโหมด
        {
            Button button = SpriteButton(name, parent, card, new Vector2(0.5f, 0.5f), position, new Vector2(520f, 720f)); // ปุ่มรูปการ์ด
            RectTransform capsule = Rect("Capsule", button.transform); // แคปซูลชื่อ
            Place(capsule, new Vector2(0.5f, 0f), new Vector2(0f, 95f), new Vector2(380f, 110f)); // ใกล้ขอบล่าง
            Image capsuleImg = Img(capsule, S("CapsuleWood"), Color.white, false); // รูปแคปซูลไม้
            capsuleImg.raycastTarget = false; // ไม่รับการคลิก
            label = Txt("Label", capsule, font, "", 48, TextAnchor.MiddleCenter, DarkBrown); // ชื่อโหมด
            Stretch(label.rectTransform); // ยืดเต็มแคปซูล
            label.rectTransform.offsetMin = new Vector2(40f, 8f); // เว้นขอบซ้ายล่าง
            label.rectTransform.offsetMax = new Vector2(-40f, -8f); // เว้นขอบขวาบน
            label.fontStyle = FontStyle.Bold; // ตัวหนา
            label.raycastTarget = false; // ไม่รับการคลิก
            return button; // ส่งกลับ
        }

        private static Button SpriteButton(string name, Transform parent, Sprite sprite, Vector2 anchor, Vector2 position, Vector2 size) // ปุ่มรูปภาพล้วน
        {
            RectTransform rt = Rect(name, parent); // rect ใหม่
            Place(rt, anchor, position, size); // วางตำแหน่ง
            Image img = Img(rt, sprite, Color.white, false); // รูปปุ่ม
            img.preserveAspect = true; // รักษาสัดส่วน
            var button = rt.gameObject.AddComponent<Button>(); // ใส่ Button
            button.targetGraphic = img; // รูปที่เปลี่ยนสีตอนกด
            return button; // ส่งกลับ
        }

        private static Button IconButton(string name, Transform parent, Sprite icon, Vector2 position, Vector2 size) // ปุ่มไอคอนยึดกลาง
            => SpriteButton(name, parent, icon, new Vector2(0.5f, 0.5f), position, size); // ใช้ปุ่มรูปภาพ

        /// <summary>ปุ่มกลมสีส้ม (ปุ่มไม้ v2) มีไอคอนบนปุ่ม ที่มุมจอ.</summary>
        private static Button RoundIconButton(string name, Transform parent, Sprite icon, Vector2 anchor, Vector2 position) // สร้างปุ่มกลมมีไอคอน
        {
            Button b = SpriteButton(name, parent, S("RoundWood"), anchor, position, new Vector2(150f, 150f)); // ปุ่มไม้กลม
            RectTransform iconRt = Rect("Icon", b.transform); // rect ไอคอน
            Place(iconRt, new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), new Vector2(86f, 86f)); // กลางปุ่ม
            Image img = Img(iconRt, icon, Color.white, false); // รูปไอคอน
            img.preserveAspect = true; // รักษาสัดส่วน
            img.raycastTarget = false; // ไม่รับการคลิก
            return b; // ส่งกลับ
        }

        private static Slider VolumeRow(string name, RectTransform card, Font font, float y, out Text label) // สร้างแถวปรับเสียง
        {
            label = Txt(name + "Label", card, font, name, 48, TextAnchor.MiddleLeft, DarkBrown); // ชื่อแถว
            label.fontStyle = FontStyle.Bold; // ตัวหนา
            Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-265f, y), new Vector2(200f, 80f)); // ด้านซ้าย
            RectTransform sliderRt = Rect(name + "Slider", card); // rect แถบเลื่อน
            Place(sliderRt, new Vector2(0.5f, 0.5f), new Vector2(110f, y), new Vector2(540f, 56f)); // ด้านขวา
            RectTransform background = Rect("Background", sliderRt); // พื้นแถบ
            Stretch(background); // ยืดเต็มแถบ
            Img(background, AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Boss/PlayerFrame.png"), Color.white, true); // รูปกรอบแถบ
            RectTransform fillArea = Rect("Fill Area", sliderRt); // พื้นที่เติม
            Stretch(fillArea); // ยืดเต็มแถบ
            fillArea.offsetMin = new Vector2(14f, 9f); // เว้นขอบซ้ายล่าง
            fillArea.offsetMax = new Vector2(-14f, -9f); // เว้นขอบขวาบน
            RectTransform fill = Rect("Fill", fillArea); // ส่วนที่เติม
            Stretch(fill); // ยืดเต็มพื้นที่
            Img(fill, AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Boss/PlayerFillGreen.png"), Color.white, true); // รูปแถบเขียว
            RectTransform handleArea = Rect("Handle Slide Area", sliderRt); // พื้นที่เลื่อนปุ่มจับ
            Stretch(handleArea); // ยืดเต็มแถบ
            handleArea.offsetMin = new Vector2(28f, 0f); // เว้นขอบซ้าย
            handleArea.offsetMax = new Vector2(-28f, 0f); // เว้นขอบขวา
            RectTransform handle = Rect("Handle", handleArea); // ปุ่มจับ
            handle.sizeDelta = new Vector2(64f, 64f); // ขนาดปุ่มจับ
            Image handleImg = Img(handle, S("RoundWood"), Color.white, false); // รูปปุ่มไม้กลม
            handleImg.preserveAspect = true; // รักษาสัดส่วน
            var slider = sliderRt.gameObject.AddComponent<Slider>(); // ใส่ Slider
            slider.fillRect = fill; // ส่วนที่เติม
            slider.handleRect = handle; // ปุ่มจับ
            slider.targetGraphic = handleImg; // รูปที่เปลี่ยนสีตอนกด
            slider.minValue = 0f; // ค่าต่ำสุด
            slider.maxValue = 100f; // ค่าสูงสุด
            slider.wholeNumbers = true; // ใช้เลขจำนวนเต็ม
            slider.value = 100f; // เริ่มที่เสียงเต็ม
            return slider; // ส่งกลับ
        }

        private static void SetRefs(Object target, params (string field, Object value)[] refs) // ผูกค่าอ้างอิงหลายช่องตามชื่อ
        {
            var so = new SerializedObject(target); // เปิดค่าที่ serialize
            foreach (var (field, value) in refs) // วนทุกคู่
            {
                SerializedProperty p = so.FindProperty(field); // หาช่องตามชื่อ
                if (p == null) { Debug.LogWarning("[FrontEndSceneBuilder] No field '" + field + "' on " + target.GetType().Name); continue; } // ไม่เจอก็เตือนแล้วข้าม
                p.objectReferenceValue = value; // ใส่ค่า
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกการแก้
        }

        private static void SetArray(Object target, string field, Object[] values) // ผูกอาร์เรย์อ้างอิงตามชื่อ
        {
            var so = new SerializedObject(target); // เปิดค่าที่ serialize
            SerializedProperty p = so.FindProperty(field); // หาช่องตามชื่อ
            if (p == null) { Debug.LogWarning("[FrontEndSceneBuilder] No field '" + field + "' on " + target.GetType().Name); return; } // ไม่เจอก็เตือนแล้วหยุด
            p.arraySize = values.Length; // ตั้งขนาดอาร์เรย์
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i]; // ใส่ค่าทีละช่อง
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกการแก้
        }
    }
}
```

</details>

<details>
<summary><b>MapLevelBuilder.Desert.cs</b> (1002 บรรทัด)</summary>

```csharp
#if UNITY_EDITOR
using System.Collections.Generic; // ใช้ List
using UnityEditor; // ใช้ AssetDatabase
using UnityEngine; // API หลักของ Unity
using UnityEngine.Rendering; // ใช้ ShadowCastingMode, IndexFormat
using WeatherForSale.Obby; // คอมโพเนนต์อุปสรรคของ obby

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor ของเกม
{
    /// <summary>
    /// Layout ทะเลทราย (story 004): ด่าน 1 "Cacti and stone pillars" (กระบองเพชรกับเสาไฟ) และด่าน 2
    /// "Quicksand pits" (บ่อทรายดูด). เส้นทางวิ่งไปทาง +Z จากแท่นเริ่มที่จุดกำเนิด เหนือทรายดูดสีทอง (พื้นตาย);
    /// แท่นเป็นเนิน KayKit ชุดสี 5 (ยอดทรายทอง).
    /// ด่าน 1: หุบผาลูกหญ้ากลิ้ง, แผ่นจม, ทางแคบคดเคี้ยวผ่านกระบองเพชรในพายุทราย, geyser ทราย, ประตูหมุน, สะพานหินถล่ม.
    /// ด่าน 2: แผ่นจม, แพทราย, แผ่นยาวกับลูกหญ้ากลิ้ง, ขอบแคบในพายุทราย, ทางคดเคี้ยวกระบองเพชร.
    /// ระยะที่ใช้วาง (moveSpeed 6, jumpSpeed 9, gravity 25): กระโดดราบได้ราว 4 ม., สูงสุด 1.6 ม.
    /// ช่องว่างทางหลัก 0.9 - 2.75 ม. สูงขึ้น 0 - 0.4 ม.; ทางลับไป Shard ใช้ช่อง 3.35 - 3.46 ม.
    /// </summary>
    internal static partial class MapLevelBuilder // ส่วนทะเลทรายของคลาส partial
    {
        /// <summary>ผิวทรายดูด (ด้านบนของพื้นตาย).</summary>
        private const float SandTopY = -2f; // ความสูงผิวทรายดูด

        // ---- ค่าปรับความยาก (story 004). พิกัดอยู่ในตัวสร้างด่าน; เวลาเฉพาะชิ้นเขียนไว้ตรงที่เรียก.

        /// <summary>ความเร็วลอยกลับของแผ่นจมหลังผู้เล่นลงจากแผ่น (ม./วิ).</summary>
        private const float DesertSinkRiseSpeed = 1.0f; // ความเร็วลอยกลับ
        /// <summary>ด่าน 2 แผ่นจมช่วงแรกและแผ่นสุดท้าย: แผ่นสูง 2 ม. จมมิดใน ~1.7 วิ.</summary>
        private const float DesertSinkChainSpeed = 1.2f; // ความเร็วจมแบบเร็ว
        /// <summary>แผ่นยาวที่มีลูกหญ้ากลิ้ง: จมช้า ~6.5 วิ.</summary>
        private const float DesertSinkLongSpeed = 0.55f; // ความเร็วจมแบบช้า
        /// <summary>แผ่นจมในทางลับ (ด่าน 2) เร็วกว่าทางหลัก.</summary>
        private const float DesertSinkSecretSpeed = 1.4f; // ความเร็วจมทางลับ

        /// <summary>วินาทีที่หินถล่มใช้ร่วงลงใต้ทราย.</summary>
        private const float DesertCrumbleFallSeconds = 0.5f; // เวลาร่วง
        /// <summary>วินาทีที่หายไปก่อนลอยกลับ.</summary>
        private const float DesertCrumbleGoneSeconds = 2.5f; // เวลาหายไป
        /// <summary>วินาทีที่ใช้ลอยกลับขึ้นมา.</summary>
        private const float DesertCrumbleReturnSeconds = 1.0f; // เวลาลอยกลับ
        /// <summary>ความแรงสั่นสูงสุดตอนเตือนก่อนถล่ม (เมตร).</summary>
        private const float DesertCrumbleShakeAmplitude = 0.07f; // ระยะสั่น

        /// <summary>หุบผาด่าน 1: ครึ่งความกว้างทางเดิน (กว้าง 2.4 ม.).</summary>
        private const float DesertCanyonPathHalfWidth = 1.2f; // ครึ่งความกว้างทาง
        /// <summary>หุบผาด่าน 1: ขอบในของเนินทราย (มีคูทรายดูด 2 ม. ทั้งสองข้าง), |x| เมตร.</summary>
        private const float DesertCanyonBankInnerX = 3.2f; // ขอบในของเนิน
        /// <summary>หุบผาด่าน 1: ขอบนอกของเนินทราย, |x| เมตร.</summary>
        private const float DesertCanyonBankOuterX = 13.0f; // ขอบนอกของเนิน
        /// <summary>หุบผาด่าน 1: ยอดเนิน สูงกว่าทาง 2.4 ม. (เกินระยะกระโดด 1.6 ม.) จึงอ้อมไม่ได้.</summary>
        private const float DesertCanyonBankTopY = 2.4f; // ความสูงยอดเนิน
        /// <summary>ลูกหญ้ากลิ้งโผล่และหายที่ระยะ |x| นี้ ต่ำกว่ายอดเนิน (ซ่อนหลังเนิน).</summary>
        private const float DesertCanyonHideX = 14.6f; // ระยะซ่อนลูกหญ้า
        /// <summary>ศูนย์กลางลูกที่ซ่อนอยู่ต่ำกว่ายอดเนินเท่านี้ (เมตร).</summary>
        private const float DesertCanyonHideDepth = 1.4f; // ความลึกตอนซ่อน
        /// <summary>ความสูงเด้งเพิ่มของลูกหญ้าจากทางขึ้นเนินฝั่งตรงข้าม (เมตร).</summary>
        private const float DesertCanyonHopHeight = 0.8f; // ความสูงเด้ง
        /// <summary>เวลาพักระหว่างรอบของลูกหญ้าในหุบ (วินาที).</summary>
        private const float DesertCanyonRollDelay = 0.3f; // เวลาพักต่อรอบ

        /// <summary>ทางแคบกระบองเพชร: ส่วนต่อทางซ้อนกันเท่านี้ (เมตร).</summary>
        private const float DesertWeaveOverlap = 0.4f; // ระยะซ้อนของทาง
        /// <summary>ทางแคบ: กระบองเพชรห่างจากเส้นกลางทางเท่านี้ (เมตร) บังคับให้ต้องเบี่ยงหลบอย่างน้อย 0.54 ม.</summary>
        private const float DesertWeaveCactusOffset = 0.3f; // ระยะเยื้องของกระบองเพชร
        /// <summary>ทางแคบ: ขนาดกระบองเพชร (แบบเตี้ย สูง 1.5 ม.).</summary>
        private const float DesertWeaveCactusScale = 0.85f; // ขนาดกระบองเพชร
        /// <summary>ทางแคบ: ระยะห่างกระบองเพชรตามแนวทาง (เมตร).</summary>
        private const float DesertWeaveCactusSpacing = 2.2f; // ระยะห่างกระบองเพชร
        /// <summary>ส่วนทางสลับความสูงเท่านี้ ไม่ให้ยอดเนินที่ซ้อนกันกระพริบ.</summary>
        private const float DesertWeaveTopStagger = 0.02f; // ความต่างความสูงกันกระพริบ

        /// <summary>พายุทรายด่าน 1 เหนือทางคดเคี้ยว: ดันเบา ๆ ไป +X (ม./วิ; วิ่งได้ 6).</summary>
        private const float DesertSandstorm1Wind = 1.4f; // แรงลมด่าน 1
        private const float DesertSandstorm1OnSeconds = 1.2f; // เวลาลมพัดด่าน 1
        private const float DesertSandstorm1OffSeconds = 2.0f; // เวลาลมสงบด่าน 1
        /// <summary>พายุทรายด่าน 2 เหนือขอบแคบแรก: ดันไป -X (ม./วิ).</summary>
        private const float DesertSandstorm2Wind = 2.6f; // แรงลมด่าน 2
        private const float DesertSandstorm2OnSeconds = 1.2f; // เวลาลมพัดด่าน 2
        private const float DesertSandstorm2OffSeconds = 1.6f; // เวลาลมสงบด่าน 2
        /// <summary>จำนวนเส้นทรายปลิวในโซนพายุ.</summary>
        private const int DesertSandstormStreakCount = 16; // จำนวนเส้นทราย

        /// <summary>รอบของ geyser ทราย (สงบ + เตือน + พุ่ง) วินาที.</summary>
        private const float DesertGeyserPeriod = 3.0f; // รอบ geyser
        /// <summary>เวลาสั่นเตือนก่อนพุ่ง (วินาที).</summary>
        private const float DesertGeyserWarning = 0.9f; // เวลาเตือน
        /// <summary>เวลาพุ่ง (วินาที) ใครยืนบนปากช่องตอนนี้จะถูกดีดขึ้น.</summary>
        private const float DesertGeyserErupt = 0.6f; // เวลาพุ่ง
        /// <summary>ความเร็วดีดขึ้น (ม./วิ): สูงสุด 14^2 / 50 = 3.9 ม. ข้ามความสูง 3.2 ม. ได้.</summary>
        private const float DesertGeyserLaunchSpeed = 14f; // ความเร็วดีด
        /// <summary>ความสูงเสาทรายตอนพุ่งเต็มที่ (เมตร).</summary>
        private const float DesertGeyserColumnHeight = 4.5f; // ความสูงเสาทราย

        /// <summary>ประตูหมุน: ความยาวแขนปลายถึงปลาย (รัศมี 3.2 ม.).</summary>
        private const float DesertTurnstileArmLength = 6.4f; // ความยาวแขน
        /// <summary>ประตูหมุน: ความกว้างแขน (เมตร).</summary>
        private const float DesertTurnstileArmWidth = 1.4f; // ความกว้างแขน
        /// <summary>ประตูหมุน: ความเร็ว องศา/วินาที (แขนตรงกับทางทุก 2.5 วิ).</summary>
        private const float DesertTurnstileDegreesPerSecond = 36f; // ความเร็วหมุน
        /// <summary>ความหนาแขนประตูหมุน (เมตร).</summary>
        private const float DesertTurnstileThickness = 0.5f; // ความหนาแขน

        /// <summary>สะพานถล่ม: วินาทีจากเหยียบครั้งแรกจนช่วงนั้นถล่ม (ต้องวิ่ง ห้ามหยุด).</summary>
        private const float DesertBridgeStandSeconds = 0.35f; // เวลาก่อนถล่ม
        /// <summary>สะพานถล่ม: ความยาวแต่ละช่วงตามทาง (เมตร).</summary>
        private const float DesertBridgeSpanLength = 1.5f; // ความยาวช่วงสะพาน
        /// <summary>สะพานถล่ม: ความกว้าง (เมตร).</summary>
        private const float DesertBridgeWidth = 1.6f; // ความกว้างสะพาน
        /// <summary>สะพานถล่ม: ความหนาแต่ละช่วง (เมตร).</summary>
        private const float DesertBridgeThickness = 0.6f; // ความหนาสะพาน
        /// <summary>ช่องที่วาดระหว่างช่วง (collider ชิดกัน).</summary>
        private const float DesertBridgeJoint = 0.06f; // ร่องระหว่างช่วง

        /// <summary>ความหนา collider ที่เหยียบได้ของแพทราย (ตัวที่วาดยาวลงไปในทราย).</summary>
        private const float DesertFerryColliderDepth = 0.8f; // ความหนา collider แพ

        /// <summary>ก้นของตัวหินใต้แท่น อยู่ใต้ทรายนิดหน่อย.</summary>
        private const float DesertBottomY = -4f; // ระดับก้นแท่น

        private const float DesertFogDensity = 0.004f; // ความหนาหมอก
        private static readonly Color DesertFogColor = new Color(0.45f, 0.72f, 0.98f); // สีหมอกฟ้า

        /// <summary>ความหนาแผ่นจมลอย (เมตร).</summary>
        private const float SinkSlabThickness = 1.2f; // ความหนาแผ่นจม

        /// <summary>รัศมีภาพลูกหญ้ากลิ้ง และรัศมีชน (เล็กกว่าเล็กน้อย).</summary>
        private const float TumbleweedRadius = 0.6f; // รัศมีภาพลูกหญ้า
        private const float TumbleweedHitRadius = 0.5f; // รัศมีชนลูกหญ้า

        private const float CactusTrunkRadius = 0.38f; // รัศมีลำต้นกระบองเพชร
        private const float CactusArmRadius = 0.2f; // รัศมีแขนกระบองเพชร
        /// <summary>กล่องชนกระบองเพชรเล็กกว่าที่วาดเท่านี้ทุกด้าน (เมตร).</summary>
        private const float CactusHitInset = 0.06f; // ระยะหดกล่องชน

        private const string DesertArtFolder = "Assets/Art/Props/Desert"; // โฟลเดอร์งานศิลป์ทะเลทราย
        private const string QuicksandMeshPath = DesertArtFolder + "/QuicksandRipples.asset"; // ไฟล์ mesh ระลอกทราย

        private sealed class DesertMats // ชุดวัสดุของทะเลทราย
        {
            // สี palette KayKit: ยอดหญ้าเขียวเป็นทอง ตัวหินเทาเป็นแดงส้ม เนินเป็นทรายอ่อน.
            public readonly Material PadSand = PaletteMat("Obby_DS_PaletteSand", new Color(1.55f, 0.85f, 0.50f)); // ทรายของแท่น
            public readonly Material Dune = PaletteMat("Obby_DS_PaletteDune", new Color(1.90f, 1.15f, 0.60f)); // ทรายเนิน
            public readonly Material RedRock = PaletteMat("Obby_DS_PaletteRedRock", new Color(1.45f, 0.55f, 0.38f)); // หินแดง
            public readonly Material Dry = PaletteMat("Obby_DS_PaletteDry", new Color(1.60f, 0.90f, 0.30f)); // พุ่มไม้แห้ง
            public readonly Material Pillar = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_DS_RockBody", new Color(0.85f, 0.45f, 0.25f)); // ตัวเสาหิน
            public readonly Material Cactus = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_DS_Cactus", new Color(0.28f, 0.62f, 0.30f)); // กระบองเพชรเขียว
            public readonly Material Flower = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_DS_CactusFlower", new Color(1.00f, 0.45f, 0.65f)); // กลีบดอกชมพู
            public readonly Material FlowerCenter = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_DS_CactusFlowerCenter", new Color(1.00f, 0.85f, 0.20f)); // เกสรเหลือง
            public readonly Material Sand = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_DS_QuicksandRipples", new Color(0.93f, 0.73f, 0.36f)); // ทรายดูด
            public readonly Material Shard = GlowMat("Obby_DS_Shard", new Color(0.62f, 0.22f, 1.00f), 2.2f); // Shard ม่วงเรืองแสง
            /// <summary>รอยแตกสีเข้ม (ปากช่อง geyser, ปลายแขนประตูหมุน, รอยร้าวสะพาน).</summary>
            public readonly Material Crack = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_DS_Crack", new Color(0.42f, 0.20f, 0.10f)); // รอยแตก
            /// <summary>เส้นทรายโปร่งแสงของพายุ (และเสาทราย/ฝุ่นของ geyser).</summary>
            public readonly Material SandStreak = AirMat("Obby_DS_SandStreak", new Color(0.98f, 0.84f, 0.56f, 0.7f)); // ทรายโปร่งแสง
            /// <summary>หินทรายสีอ่อนบนผิวเดินของประตูหมุนและสะพาน.</summary>
            public readonly Material Sandstone = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_DS_Sandstone", new Color(0.95f, 0.74f, 0.46f)); // หินทราย
        }

        private static void PrepareDesert(Context c, DesertMats m) // ตั้งค่าร่วมของด่านทะเลทราย
        {
            c.Result.HazardTopY = SandTopY; // พื้นตายคือผิวทราย
            // แท่นใช้ชุดสี 5 ของ KayKit (ยอดทรายทอง) สีเดิม ไม่ย้อม.
            c.PadMaterial = null; // ไม่แทนวัสดุ
            c.PadColorSet = 5; // ชุดสีทรายทอง
            RenderSettings.fog = true; // เปิดหมอก
            RenderSettings.fogMode = FogMode.ExponentialSquared; // แบบหมอก
            RenderSettings.fogColor = DesertFogColor; // สีหมอก
            RenderSettings.fogDensity = DesertFogDensity; // ความหนาหมอก
            QuicksandSurface(c, m); // วาดผิวทรายดูด
        }

        // ------------------------------------------------------------------ ด่าน 1: Cacti and stone pillars

        private static void BuildDesert1(Context c) // สร้างทะเลทราย ด่าน 1
        {
            var m = new DesertMats(); // เตรียมวัสดุ
            PrepareDesert(c, m); // ตั้งค่าร่วม
            StartIsland(c, 6f, 6f, DesertBottomY); // เนินแท่นเริ่ม
            Material pad = c.In.PlatformMaterial; // วัสดุแท่น

            // A (z 4.5 - 19): หุบผาลูกหญ้ากลิ้ง. ทาง 2.4 ม. ระหว่างเนินสองข้างสูงกว่า 2.4 ม. มีคูทรายดูด 2 ม.
            // สี่แนว แนวละสามลูก สลับทิศและความเร็ว: ลูกข้ามเนิน ตกลงหุบ ข้ามทาง เด้งขึ้นเนินอีกฝั่งแล้วหายไป.
            Slab(c, "Path_A", 0f, 0f, 11.75f, DesertCanyonPathHalfWidth * 2f, 14.5f, pad, m.Pillar, DesertBottomY); // ทางในหุบ z 4.5 - 19
            float bankWidth = DesertCanyonBankOuterX - DesertCanyonBankInnerX; // ความกว้างเนิน
            float bankX = (DesertCanyonBankInnerX + DesertCanyonBankOuterX) * 0.5f; // กึ่งกลางเนิน
            Slab(c, "Bank_AL", -bankX, DesertCanyonBankTopY, 11.75f, bankWidth, 15.5f, pad, m.Pillar, DesertBottomY); // เนินซ้าย
            Slab(c, "Bank_AR", bankX, DesertCanyonBankTopY, 11.75f, bankWidth, 15.5f, pad, m.Pillar, DesertBottomY);  // เนินขวา
            DesertTumbleweedLane(c, m, "Tumbleweed_A1", 6.8f, 1f, 5.0f, 3, 0.0f);    // มาจากซ้าย
            DesertTumbleweedLane(c, m, "Tumbleweed_A2", 10.2f, -1f, 6.0f, 3, 0.9f);  // มาจากขวา เร็วสุด
            DesertTumbleweedLane(c, m, "Tumbleweed_A3", 13.6f, 1f, 4.5f, 3, 1.7f);   // มาจากซ้าย ช้าสุด
            DesertTumbleweedLane(c, m, "Tumbleweed_A4", 17.0f, -1f, 5.5f, 3, 0.4f);  // มาจากขวา
            DesertCanyonDressing(c, m); // ตกแต่งเนินในหุบ

            // B (z 20.5 - 33.5): แผ่นทรายกว้างสองแผ่นที่จมเมื่อยืน ห่าง 1 ม. สูงขึ้น 0.5 ม. แล้ว checkpoint 1.
            SinkSlab(c, m, "Sink_B1", 0f, 0.6f, 23.5f, 2.6f, 6.0f, DesertSinkLongSpeed);     // แผ่นจม z 20.5 - 26.5
            SinkSlab(c, m, "Sink_B2", 0f, 1.1f, 30.5f, 2.6f, 6.0f, DesertSinkLongSpeed);     // แผ่นจม z 27.5 - 33.5
            AddCheckpoint(c, "Checkpoint_1", 0f, 1.4f, 36.6f, 5f, m.Pillar, DesertBottomY); // checkpoint 1

            // C (z 40.1 - 61.5): ทางแคบ 1.8 ม. คดสามช่วง กระบองเพชรเก้าต้นสลับข้าง และพายุทรายเบา ๆ ช่วงกลาง.
            DesertCactusWeave(c, m, "Ledge_C", 1.4f, 40.1f, 1.8f, new[] { 0f, 0.6f, 0f }, 7.4f, 3); // ทางคดเคี้ยว
            DesertSandstorm(c, m, "Sandstorm_C", new Vector3(0.6f, 1.4f + 1.75f, 50.8f), new Vector3(6f, 3.5f, 7.4f), // โซนพายุทราย
                new Vector3(DesertSandstorm1Wind, 0f, 0f), DesertSandstorm1OnSeconds, DesertSandstorm1OffSeconds, 0f, 5101); // ลม +X จังหวะเปิดปิด

            // D (z 62.4 - 71.1): geyser ทรายพุ่งทุก 3 วิ ดีดขึ้น 3.9 ม.: ทางเดียวขึ้น checkpoint 2 ที่สูงกว่า 3.0 ม.
            DesertGeyser(c, m, "Geyser_D", 0f, 1.4f, 63.6f, 2.4f, 0.0f); // geyser ทางหลัก
            AddCheckpoint(c, "Checkpoint_2", 0f, 4.4f, 68.6f, 5f, m.Pillar, DesertBottomY);          // checkpoint 2 z 66.1 - 71.1

            // E (z 71.5 - 95.3): ประตูหมุนพาไปที่ลง แล้วสะพานหิน 14 ม. ที่ถล่มทีละช่วงหลังเหยียบ 0.35 วิ มีตอม่อกลางทาง.
            DesertTurnstile(c, m, "Turnstile_E", 0f, 4.4f, 74.7f, 0f);                               // ประตูหมุน กวาด z 71.5 - 77.9
            Slab(c, "Pad_E1", 0f, 4.4f, 79.8f, 4f, 3f, pad, m.Pillar, DesertBottomY);                // ที่ลง z 78.3 - 81.3
            float spanZ = 81.3f + DesertBridgeSpanLength * 0.5f; // กลางช่วงสะพานแรก
            for (int i = 0; i < 4; i++, spanZ += DesertBridgeSpanLength) // สะพานครึ่งแรก
                DesertBridgeSpan(c, m, "Bridge_E" + (i + 1), 0f, 4.4f, spanZ, i % 2 == 0 ? 6f : -6f);  // ช่วง z 81.3 - 87.3 เอียงสลับ
            Slab(c, "Bridge_Pier", 0f, 4.4f, 88.3f, DesertBridgeWidth, 2.0f, pad, m.Pillar, DesertBottomY); // ตอม่อแข็ง z 87.3 - 89.3
            spanZ = 89.3f + DesertBridgeSpanLength * 0.5f; // กลางช่วงแรกของครึ่งหลัง
            for (int i = 4; i < 8; i++, spanZ += DesertBridgeSpanLength) // สะพานครึ่งหลัง
                DesertBridgeSpan(c, m, "Bridge_E" + (i + 1), 0f, 4.4f, spanZ, i % 2 == 0 ? 6f : -6f);  // ช่วง z 89.3 - 95.3 เอียงสลับ
            AddFinish(c, 0f, 4.4f, 98.3f, 6f, 6f, m.Pillar, DesertBottomY);                          // เส้นชัย z 95.3 - 101.3

            // ทางลับจาก checkpoint 2 ไป +X: กระโดด 3.4 ม. ไป geyser เล็ก (จังหวะต่างจากตัวหลัก) ดีดขึ้นเสา Shard.
            DesertGeyser(c, m, "Secret_Geyser", 6.5f, 4.4f, 68.6f, 1.2f, 1.5f);                      // geyser ลับ x 5.9 - 7.1
            Slab(c, "Secret_Top", 9.9f, 7.6f, 68.6f, 1.2f, 1.2f, pad, m.Pillar, DesertBottomY);      // เสา Shard x 9.3 - 10.5
            AddShard(c, c.MapId, new Vector3(9.9f, 8.7f, 68.6f), m.Shard, 0.4f, 0.8f); // Shard ที่ซ่อนไว้

            RockArch(c, m, 0f, 27f, 7f, 10f);      // ซุ้มหินเหนือแผ่นจม
            RockArch(c, m, 0f, 63.6f, 5f, 13f);    // ซุ้มหินเหนือ geyser (สูงกว่าจุดดีดสุด)
            RockArch(c, m, 0f, 88.3f, 5f, 12f);    // ซุ้มหินเหนือตอม่อสะพาน
            RockArch(c, m, 19f, 92f, 5.5f, 9f);    // ซุ้มหินข้างสะพาน
            DesertScenery(c, m, -15f, 118f, 5001); // ฉากทะเลทรายสองข้าง
        }

        // ------------------------------------------------------------------ ด่าน 2: Quicksand pits

        private static void BuildDesert2(Context c) // สร้างทะเลทราย ด่าน 2
        {
            var m = new DesertMats(); // เตรียมวัสดุ
            PrepareDesert(c, m); // ตั้งค่าร่วม
            StartIsland(c, 6f, 6f, DesertBottomY); // เนินแท่นเริ่ม
            Material pad = c.In.PlatformMaterial; // วัสดุแท่น

            // A (z 4.8 - 25): แผ่นจมห้าแผ่น (1.2 ม./วิ) กว้าง 2.4 -> 2.0 ม. มีกระบองเพชรบนสองแผ่นให้ต้องเลี้ยวหลบ.
            SinkSlab(c, m, "Sink_A1", 0.0f, 0.0f, 6.0f, 2.4f, 2.4f, DesertSinkChainSpeed); // แผ่นจม 1
            GameObject a2 = SinkSlab(c, m, "Sink_A2", 1.2f, 0.2f, 10.5f, 2.2f, 2.2f, DesertSinkChainSpeed); // แผ่นจม 2
            Cactus(c, m, "Cactus_A2", a2.transform, 1.25f, 0.2f, 10.9f, 1, 0.8f, 0f, true);    // กระบองเพชร ผ่านทางซ้าย
            SinkSlab(c, m, "Sink_A3", -0.6f, 0.4f, 15.0f, 2.2f, 2.2f, DesertSinkChainSpeed); // แผ่นจม 3
            GameObject a4 = SinkSlab(c, m, "Sink_A4", 0.8f, 0.6f, 19.5f, 2.0f, 2.0f, DesertSinkChainSpeed); // แผ่นจม 4
            Cactus(c, m, "Cactus_A4", a4.transform, 0.2f, 0.6f, 19.9f, 1, 0.8f, 180f, true);   // กระบองเพชร ผ่านทางขวา
            SinkSlab(c, m, "Sink_A5", -0.4f, 0.8f, 24.0f, 2.0f, 2.0f, DesertSinkChainSpeed); // แผ่นจม 5
            AddCheckpoint(c, "Checkpoint_1", 0f, 1.0f, 29.8f, 5f, m.Pillar, DesertBottomY); // checkpoint 1

            // B (z 34.5 - 59.2): แพทรายสามลำ (1 กับ 2 ไปซ้ายขวาสลับจังหวะ, 3 ไปหน้าหลัง) แล้วแผ่นจมยาว
            // ที่มีลูกหญ้ากลิ้งสองแนวมาหาผู้เล่น (ต้องกระโดดข้าม). Checkpoint 2 อยู่ข้าง +X ของแผ่น.
            DesertSandFerry(c, m, "Ferry_1", 0f, 1.0f, 35.6f, 2.2f, new Vector3(2.0f, 0f, 0f), 4.0f, 0.0f); // แพ 1 ซ้ายขวา
            DesertSandFerry(c, m, "Ferry_2", 0f, 1.2f, 40.1f, 2.2f, new Vector3(2.0f, 0f, 0f), 4.0f, 2.0f); // แพ 2 ซ้ายขวาสลับจังหวะ
            DesertSandFerry(c, m, "Ferry_3", 0f, 1.4f, 45.6f, 2.2f, new Vector3(0f, 0f, 1.2f), 3.0f, 0.0f); // แพ 3 หน้าหลัง
            GameObject longSlab = SinkSlab(c, m, "Sink_Long", 0f, 1.6f, 54.15f, 2.4f, 10.1f, DesertSinkLongSpeed); // แผ่นจมยาว z 49.1 - 59.2
            // ลูกหญ้ามาจากหลังเนินท้ายแผ่น (ซ่อนจนข้ามยอด) กลิ้งตามแผ่นแล้วตกลงทรายที่หัวแผ่น: ไม่โผล่หรือหายบนแผ่น.
            DesertSlabDune(c, m, "Sink_Long_Dune", 0f, 1.6f, 59.2f); // เนินทรายท้ายแผ่น
            DesertSlabTumbleweed(c, m, "Tumbleweed_L", -0.6f, 1.6f, 59.2f, 49.1f, 5.0f, 1.0f, 0.0f, longSlab.transform); // ลูกหญ้าแนวซ้าย
            DesertSlabTumbleweed(c, m, "Tumbleweed_R", 0.6f, 1.6f, 59.2f, 49.1f, 6.0f, 1.3f, 1.4f, longSlab.transform); // ลูกหญ้าแนวขวา
            AddCheckpoint(c, "Checkpoint_2", 5.0f, 1.6f, 55.0f, 5f, m.Pillar, DesertBottomY);    // checkpoint 2 x 2.5 - 7.5

            // C (z 59.5 - 84): ขอบแคบ 1 ม. ในพายุทราย (ดัน -X), ทางแคบ 1.6 ม. คดสองช่วงผ่านกระบองเพชรสี่ต้น,
            // แผ่นจมกว้าง และแผ่นจมสุดท้ายที่มีกระบองเพชร.
            Slab(c, "Ledge_C1", 4.4f, 1.8f, 62.5f, 1.0f, 6.0f, pad, m.Pillar, DesertBottomY);   // ขอบแคบ z 59.5 - 65.5
            DesertSandstorm(c, m, "Sandstorm_C1", new Vector3(4.4f, 1.8f + 1.75f, 62.5f), new Vector3(5f, 3.5f, 7f), // โซนพายุทราย
                new Vector3(-DesertSandstorm2Wind, 0f, 0f), DesertSandstorm2OnSeconds, DesertSandstorm2OffSeconds, 0f, 5201); // ลม -X จังหวะเปิดปิด
            DesertCactusWeave(c, m, "Ledge_C2", 2.0f, 66.9f, 1.6f, new[] { 2.6f, 2.2f }, 4.6f, 2);     // ทางคดเคี้ยว z 66.9 - 75.7
            SinkSlab(c, m, "Sink_C3", 0.8f, 2.3f, 78.55f, 2.2f, 3.5f, DesertSinkChainSpeed);           // แผ่นจมกว้าง z 76.8 - 80.3
            GameObject last = SinkSlab(c, m, "Sink_D1", 0.2f, 2.6f, 82.7f, 2.4f, 2.4f, DesertSinkChainSpeed);  // แผ่นจมสุดท้าย z 81.5 - 83.9
            Cactus(c, m, "Cactus_D1", last.transform, -0.4f, 2.6f, 83.0f, 1, 0.8f, 180f, true);         // กระบองเพชร ผ่านทางขวา

            // เส้นชัย: พื้น 9 x 11 ม. ขั้นบันไดและแท่นสภาพอากาศ เว้นที่โล่งไว้เล่นมินิเกมดูด.
            AddFinish(c, 0.2f, 2.6f, 91.8f, 9f, 11f, m.Pillar, DesertBottomY, weatherDais: true); // แท่นสภาพอากาศ

            // ทางลับจาก checkpoint 2 ไป +X แล้วกลับ: แผ่นจมเร็วเล็กสองแผ่นกับเสา Shard นิ่ง ช่องห่าง 3.37 - 3.46 ม.
            SinkSlab(c, m, "Secret_1", 11.55f, 1.8f, 55.5f, 1.3f, 1.3f, DesertSinkSecretSpeed); // แผ่นจมลับ 1
            SinkSlab(c, m, "Secret_2", 15.6f, 2.0f, 52.1f, 1.3f, 1.3f, DesertSinkSecretSpeed); // แผ่นจมลับ 2
            Slab(c, "Secret_3", 14.0f, 2.2f, 47.5f, 1.2f, 1.2f, pad, m.Pillar, DesertBottomY); // เสา Shard
            AddShard(c, c.MapId, new Vector3(14.0f, 3.3f, 47.5f), m.Shard, 0.4f, 0.8f); // Shard ที่ซ่อนไว้

            RockArch(c, m, 0f, 47.5f, 7f, 11f);  // ซุ้มหินเหนือแพ 3 และแผ่นยาว
            RockArch(c, m, 2.0f, 67f, 6f, 12f);  // ซุ้มหินเหนือขอบแคบ
            RockArch(c, m, -20f, 88f, 5.5f, 9f); // ซุ้มหินข้างแผ่นสุดท้าย
            DesertScenery(c, m, -15f, 112f, 5002); // ฉากทะเลทรายสองข้าง
        }

        // ------------------------------------------------------------------ helper ทะเลทราย

        /// <summary>GameObject เปล่าใต้ Course ที่ตำแหน่งโลก <paramref name="position"/>.</summary>
        private static GameObject DesertRoot(Context c, string name, Vector3 position) // สร้างจุดแม่ของอุปสรรค
        {
            GameObject go = NewLevelRoot(name, c.Course).gameObject; // วัตถุใหม่ใต้ Course
            go.transform.position = position; // วางตำแหน่ง
            return go; // ส่งกลับ
        }

        /// <summary>BoxCollider ที่ผิวบนอยู่ระดับ pivot ของ <paramref name="root"/> (ตัวกล่องอยู่ข้างล่าง).</summary>
        private static BoxCollider DesertTopBox(GameObject root, Vector3 size) // collider ผิวเหยียบ
        {
            var box = root.AddComponent<BoxCollider>(); // ใส่ BoxCollider
            box.size = size; // ขนาดกล่อง
            box.center = new Vector3(0f, -size.y * 0.5f, 0f); // เลื่อนลงให้ผิวบนอยู่ที่ pivot
            return box; // ส่งกลับ
        }

        /// <summary>ตัวที่วาดของแท่นสี่เหลี่ยม: เนินหญ้า ถ้าไม่มีโมเดลใช้ทรงกระบอกหินแทน.</summary>
        private static void DesertBody(Context c, DesertMats m, string name, Transform visual, float x, float topY, float z, float size, float bottomY) // ภาพตัวแท่น
        {
            if (GrassIsland(c, name + "_Island", x, topY, z, size, size, bottomY, null, visual) != null) return; // ได้เนินแล้วจบ
            float height = topY - bottomY; // ความสูงตัวแท่น
            Prim(PrimitiveType.Cylinder, "Body", visual, new Vector3(0f, -height * 0.5f, 0f), // ทรงกระบอกแทน
                new Vector3(size, height * 0.5f, size), m.Pillar); // ขนาดและสีหิน
        }

        /// <summary>แปลงรายการจุดโลกเป็น waypoint เทียบกับจุดแรก (ไม่รวมจุดแรก).</summary>
        private static Vector3[] RelativeWaypoints(List<Vector3> points) // จุดสัมพัทธ์ของเส้นทางกลิ้ง
        {
            var waypoints = new Vector3[points.Count - 1]; // อาร์เรย์ waypoint
            for (int i = 1; i < points.Count; i++) waypoints[i - 1] = points[i] - points[0]; // เทียบกับจุดเริ่ม
            return waypoints; // ส่งกลับ
        }

        // ------------------------------------------------------------------ ตัวสร้างแต่ละช่วง

        /// <summary>
        /// หนึ่งแนวของหุบลูกหญ้าด่าน 1 ที่ <paramref name="z"/>: <paramref name="count"/> ลูกเว้นเวลาเท่า ๆ กันบนเส้นทางหักเดียวกัน
        /// (waypoint ของ <see cref="RollingHazard"/>): โผล่หลังเนินต้นทาง ข้ามยอด ตกลงหุบ ข้ามทาง เด้งขึ้นเนินอีกฝั่งแล้วหาย.
        /// <paramref name="direction"/> +1 กลิ้งไป +X (จากเนินซ้าย), -1 ไป -X.
        /// </summary>
        private static void DesertTumbleweedLane(Context c, DesertMats m, string name, float z, float direction, float speed, int count, float phaseOffset) // แนวลูกหญ้าในหุบ
        {
            float s = direction < 0f ? -1f : 1f; // ทิศ +1 / -1
            float r = TumbleweedRadius; // รัศมีลูก
            float crest = DesertCanyonBankTopY + r;                 // ศูนย์ลูกตอนกลิ้งบนยอดเนิน
            float hidden = DesertCanyonBankTopY - DesertCanyonHideDepth + r; // ศูนย์ลูกตอนซ่อนหลังเนิน
            float bankEdge = DesertCanyonBankInnerX + 0.3f;         // ศูนย์ลูกที่ขอบในของเนิน
            float lip = DesertCanyonPathHalfWidth + 0.3f;           // ศูนย์ลูกพ้นขอบทางนิดหน่อย

            var points = new List<Vector3> // จุดของเส้นทางกลิ้ง
            {
                new Vector3(-s * DesertCanyonHideX, hidden, z), // ซ่อนหลังเนินต้นทาง
                new Vector3(-s * DesertCanyonBankOuterX, crest, z), // ขึ้นยอดเนิน
                new Vector3(-s * bankEdge, crest, z), // ถึงขอบในของเนิน
            };
            for (int i = 1; i <= 3; i++) // ตกจากเนินลงหุบ (เร่งความเร็ว)
            {
                float f = i / 3f; // สัดส่วนช่วงตก
                points.Add(new Vector3(-s * Mathf.Lerp(bankEdge, lip, f), crest - (crest - r) * f * f, z)); // จุดโค้งตก
            }
            points.Add(new Vector3(s * lip, r, z)); // ข้ามทางไปขอบอีกฝั่ง
            for (int i = 1; i <= 4; i++) // เด้งขึ้นเนินอีกฝั่ง (กระโดดข้ามคู)
            {
                float f = i / 4f; // สัดส่วนช่วงเด้ง
                points.Add(new Vector3(s * Mathf.Lerp(lip, bankEdge + 0.3f, f), r + (crest - r) * f + DesertCanyonHopHeight * 4f * f * (1f - f), z)); // จุดโค้งเด้ง
            }
            points.Add(new Vector3(s * DesertCanyonBankOuterX, crest, z)); // กลิ้งข้ามยอดเนิน
            points.Add(new Vector3(s * DesertCanyonHideX, hidden, z)); // หายหลังเนินปลายทาง

            Vector3 home = points[0]; // จุดเริ่ม
            Vector3[] waypoints = RelativeWaypoints(points); // waypoint เทียบจุดเริ่ม
            float runLength = 0f; // ความยาวเส้นทางรวม
            for (int i = 1; i < points.Count; i++) runLength += Vector3.Distance(points[i - 1], points[i]); // รวมระยะทุกช่วง
            float cycle = runLength / speed + DesertCanyonRollDelay; // เวลาหนึ่งรอบ
            for (int i = 0; i < count; i++) // สร้างทีละลูก
            {
                Tumbleweed(c, m, name + "_" + (i + 1), home.x, home.y - r, z, waypoints[waypoints.Length - 1], speed, DesertCanyonRollDelay, // ลูกหญ้าแต่ละลูก
                    phaseOffset + cycle * i / count, null, waypoints); // เว้นจังหวะเท่า ๆ กัน
            }
        }

        /// <summary>ของตกแต่งบนเนินในหุบ: หินแดงระหว่างแนวและพุ่มไม้แห้ง (ไม่มี collider).</summary>
        private static void DesertCanyonDressing(Context c, DesertMats m) // ตกแต่งหุบ
        {
            // หินวางระหว่างแนว (แนวที่ z 6.8 / 10.2 / 13.6 / 17.0) ไม่ขวางทางลูก (+-0.6 ม.).
            float[] rockX = { -7.5f, -10.5f, -6.0f, 6.5f, 9.5f, 7.8f }; // ตำแหน่ง X ของหิน
            float[] rockZ = { 8.5f, 11.9f, 15.3f, 8.5f, 11.9f, 15.3f }; // ตำแหน่ง Z ของหิน
            for (int i = 0; i < rockX.Length; i++) // วางหินทีละก้อน
            {
                PlaceModel("Rock_1_K", new Vector3(rockX[i], DesertCanyonBankTopY - 0.3f, rockZ[i]), new Vector3(0f, 40f + i * 67f, 0f), // หินแดงบนเนิน
                    new Vector3(0.42f, 0.45f, 0.4f), m.RedRock, c.Scenery); // ขนาดและสี
            }
            // พุ่มไม้ที่ปลายเนิน นอกแนวลูกหญ้า.
            float[] bushX = { -5.0f, -9.0f, -11.5f, 5.0f, 8.5f, 11.5f }; // ตำแหน่ง X ของพุ่ม
            float[] bushZ = { 5.0f, 18.6f, 5.2f, 18.6f, 5.0f, 18.8f }; // ตำแหน่ง Z ของพุ่ม
            for (int i = 0; i < bushX.Length; i++) // วางพุ่มทีละต้น
            {
                PlaceModel("Bush_3_A", new Vector3(bushX[i], DesertCanyonBankTopY, bushZ[i]), new Vector3(0f, i * 53f, 0f), Vector3.one * 1.3f, // พุ่มไม้
                    null, c.Scenery, 5); // พุ่มแห้งสีทอง
            }
        }

        /// <summary>
        /// ทางแคบคดเป็นช่วงตรง (ยาว <paramref name="segmentLength"/> กลางที่ <paramref name="centersX"/> ซ้อนกัน
        /// <see cref="DesertWeaveOverlap"/>) มีกระบองเพชรอันตราย <paramref name="cactiPerSegment"/> ต้นต่อช่วง สลับข้างเส้นกลาง
        /// ให้ผู้เล่นต้องซิกแซก. ต้นแรกอยู่ฝั่ง +X. ความสูงช่วงสลับกัน <see cref="DesertWeaveTopStagger"/>.
        /// </summary>
        private static void DesertCactusWeave(Context c, DesertMats m, string name, float topY, float zStart, float width, // ชื่อ ความสูง จุดเริ่ม ความกว้าง
            float[] centersX, float segmentLength, int cactiPerSegment) // กลางแต่ละช่วง ความยาวช่วง จำนวนกระบองเพชร
        {
            float step = segmentLength - DesertWeaveOverlap; // ระยะระหว่างช่วง
            int cactus = 0; // นับกระบองเพชร
            for (int k = 0; k < centersX.Length; k++) // ทีละช่วง
            {
                float cz = zStart + segmentLength * 0.5f + step * k; // Z กลางช่วง
                float top = topY + (k % 2 == 1 ? DesertWeaveTopStagger : 0f); // สลับความสูงกันกระพริบ
                Slab(c, name + "_" + (k + 1), centersX[k], top, cz, width, segmentLength, c.In.PlatformMaterial, m.Pillar, DesertBottomY); // แท่นช่วงนี้
                for (int j = 0; j < cactiPerSegment; j++, cactus++) // กระบองเพชรในช่วง
                {
                    float side = cactus % 2 == 0 ? 1f : -1f; // สลับข้าง
                    float z = cz + (j - (cactiPerSegment - 1) * 0.5f) * DesertWeaveCactusSpacing; // Z ของต้นนี้
                    Cactus(c, m, name + "_Cactus_" + (cactus + 1), c.Course, centersX[k] + side * DesertWeaveCactusOffset, top, z, // วางกระบองเพชร
                        1, DesertWeaveCactusScale, side > 0f ? 0f : 180f, true); // แบบเตี้ย หันแขนออกนอกทาง
                }
            }
        }

        /// <summary>
        /// Geyser ทราย (<see cref="DesertSandGeyser"/>): แท่นทรายมีวงปากช่องสีเข้ม สั่นและพ่นฝุ่น แล้วพุ่งเสาทราย
        /// ดีดผู้เล่นขึ้น <see cref="DesertGeyserLaunchSpeed"/> ม./วิ ทุก <see cref="DesertGeyserPeriod"/> วิ
        /// (<paramref name="phaseSeconds"/> เลื่อนจังหวะ). Collider ยาวลงถึงทรายให้ด้านข้างแข็ง.
        /// </summary>
        private static DesertSandGeyser DesertGeyser(Context c, DesertMats m, string name, float x, float topY, float z, float size, float phaseSeconds) // สร้าง geyser
        {
            GameObject root = DesertRoot(c, name, new Vector3(x, topY, z)); // จุดแม่ของ geyser
            float depth = Mathf.Max(0.6f, topY - SandTopY); // ความลึก collider ถึงทราย
            DesertTopBox(root, new Vector3(size, depth, size)); // collider แท่น

            Transform visual = NewLevelRoot("Visual", root.transform); // กลุ่มภาพ (สั่นตอนเตือน)
            DesertBody(c, m, name, visual, x, topY, z, size, DesertBottomY); // ตัวแท่น
            // ปากช่อง: วงสีเข้มกับทรายร่วนตรงกลาง ให้รู้ว่าเป็น geyser ก่อนพุ่ง.
            Prim(PrimitiveType.Cylinder, "VentRing", visual, new Vector3(0f, 0.02f, 0f), new Vector3(size * 0.62f, 0.02f, size * 0.62f), m.Crack); // วงปากช่อง
            Prim(PrimitiveType.Cylinder, "VentSand", visual, new Vector3(0f, 0.035f, 0f), new Vector3(size * 0.42f, 0.02f, size * 0.42f), m.Sand); // ทรายกลางช่อง

            // เสาทราย: pivot ที่ปากช่อง ทรงกระบอกสูง 1 หน่วย ขยายเต็มความสูง (สคริปต์ scale แกน Y จาก 0).
            Transform column = NewLevelRoot("Column", root.transform); // กลุ่มเสาทราย
            Prim(PrimitiveType.Cylinder, "SandColumn", column, new Vector3(0f, 0.5f, 0f), new Vector3(size * 0.45f, 0.5f, size * 0.45f), m.SandStreak); // ตัวเสาทราย
            column.localScale = new Vector3(1f, DesertGeyserColumnHeight, 1f); // ความสูงเต็มที่
            GameObject puff = Prim(PrimitiveType.Sphere, "SandPuff", root.transform, new Vector3(0f, 0.12f, 0f), // ฝุ่นเตือน
                new Vector3(size * 0.65f, 0.45f, size * 0.65f), m.SandStreak); // ขนาดฝุ่น

            root.AddComponent<RideableSurface>(); // ให้ยืนบนได้
            var geyser = root.AddComponent<DesertSandGeyser>(); // สคริปต์ geyser
            SetFields(geyser, // ตั้งค่า geyser
                ("periodSeconds", DesertGeyserPeriod), // รอบเวลา
                ("warningSeconds", DesertGeyserWarning), // เวลาเตือน
                ("eruptSeconds", DesertGeyserErupt), // เวลาพุ่ง
                ("phaseSeconds", phaseSeconds), // เลื่อนจังหวะ
                ("launchVelocity", new Vector3(0f, DesertGeyserLaunchSpeed, 0f)), // ความเร็วดีดขึ้น
                ("column", column), // เสาทราย
                ("warningPuff", puff.transform), // ฝุ่นเตือน
                ("rumbleVisual", visual)); // ส่วนที่สั่น
            return geyser; // ส่งกลับ
        }

        /// <summary>
        /// ประตูหมุนหินทรายเหนือทรายดูด: แขนไขว้สองแขน (<see cref="DesertTurnstileArmLength"/>) หมุนรอบเสาตั้ง
        /// (<see cref="Spinner"/>); ผู้เล่นยืนบนแขน (<see cref="RideableSurface"/> พาไป) แล้วก้าวลงเมื่อแขนตรงกับแท่นถัดไป.
        /// ปลายแขนสีเข้ม. เสาข้างล่างเป็นฉาก.
        /// </summary>
        private static GameObject DesertTurnstile(Context c, DesertMats m, string name, float x, float topY, float z, float phaseDegrees) // สร้างประตูหมุน
        {
            GameObject root = DesertRoot(c, name, new Vector3(x, topY, z)); // จุดแม่ของประตูหมุน

            const float t = DesertTurnstileThickness; // ความหนาแขน
            const float length = DesertTurnstileArmLength; // ความยาวแขน
            const float width = DesertTurnstileArmWidth; // ความกว้างแขน
            for (int i = 0; i < 2; i++) // แขนแนว X และแนว Z
            {
                bool alongX = i == 0; // แขนแรกตามแกน X
                Prim(PrimitiveType.Cube, alongX ? "Arm_X" : "Arm_Z", root.transform, new Vector3(0f, -t * 0.5f, 0f), // ตัวแขน (มี collider)
                    alongX ? new Vector3(length, t, width) : new Vector3(width, t, length), m.Pillar, default, true); // ขนาดแขน
                Prim(PrimitiveType.Cube, "Top", root.transform, new Vector3(0f, 0.01f, 0f), // ผิวหินทรายบนแขน
                    alongX ? new Vector3(length - 0.1f, 0.03f, width - 0.25f) : new Vector3(width - 0.25f, 0.03f, length - 0.1f), m.Sandstone); // ขนาดผิว
                for (int s = -1; s <= 1; s += 2) // ปลายแขนสองข้าง
                {
                    float tip = s * (length * 0.5f - 0.25f); // ตำแหน่งปลาย
                    Prim(PrimitiveType.Cube, "Tip", root.transform, alongX ? new Vector3(tip, 0.02f, 0f) : new Vector3(0f, 0.02f, tip), // แถบปลายแขน
                        alongX ? new Vector3(0.4f, 0.04f, width - 0.1f) : new Vector3(width - 0.1f, 0.04f, 0.4f), m.Crack); // ขนาดแถบสีเข้ม
                }
            }
            Prim(PrimitiveType.Cylinder, "Hub", root.transform, new Vector3(0f, 0.03f, 0f), new Vector3(1.7f, 0.03f, 1.7f), m.Crack); // ดุมกลาง

            float postTop = topY - t; // ยอดเสา
            float postBottom = SandTopY - 0.3f; // ก้นเสาใต้ทราย
            Prim(PrimitiveType.Cylinder, name + "_Post", c.Scenery, new Vector3(x, (postTop + postBottom) * 0.5f, z), // เสาแกน (ฉาก)
                new Vector3(1.0f, (postTop - postBottom) * 0.5f, 1.0f), m.Pillar); // ขนาดเสา

            root.AddComponent<RideableSurface>(); // พาผู้เล่นหมุนไปด้วย
            var spinner = root.AddComponent<Spinner>(); // สคริปต์หมุน
            SetFields(spinner, ("axis", Vector3.up), ("degreesPerSecond", DesertTurnstileDegreesPerSecond), ("phaseDegrees", phaseDegrees)); // แกน ความเร็ว มุมเริ่ม
            return root; // ส่งกลับ
        }

        /// <summary>
        /// หนึ่งช่วงของสะพานหินทรายถล่ม (<see cref="CollapsingPlatform"/>): ถล่มหลังเหยียบครั้งแรก
        /// <see cref="DesertBridgeStandSeconds"/> วิ (อยู่หรือไม่ก็ตาม) ร่วงลงทรายเอียง <paramref name="tiltDegrees"/> แล้วลอยกลับ.
        /// ช่วงที่ต่อกันจะถล่มตามหลังผู้เล่นที่วิ่ง. รอยร้าวด้านบนบอกว่าจะถล่ม.
        /// </summary>
        private static GameObject DesertBridgeSpan(Context c, DesertMats m, string name, float x, float topY, float z, float tiltDegrees) // สร้างช่วงสะพาน
        {
            GameObject root = DesertRoot(c, name, new Vector3(x, topY, z)); // จุดแม่ของช่วงสะพาน
            const float t = DesertBridgeThickness; // ความหนาช่วง
            DesertTopBox(root, new Vector3(DesertBridgeWidth, t, DesertBridgeSpanLength)); // collider ช่วงสะพาน

            Transform visual = NewLevelRoot("Visual", root.transform); // กลุ่มภาพ (ร่วงและสั่น)
            float drawnLength = DesertBridgeSpanLength - DesertBridgeJoint; // ความยาวที่วาด (เว้นร่อง)
            Prim(PrimitiveType.Cube, "Block", visual, new Vector3(0f, -t * 0.5f, 0f), new Vector3(DesertBridgeWidth, t, drawnLength), m.Pillar); // ก้อนหิน
            Prim(PrimitiveType.Cube, "Top", visual, new Vector3(0f, 0.01f, 0f), // ผิวหินทราย
                new Vector3(DesertBridgeWidth - 0.12f, 0.03f, drawnLength - 0.12f), m.Sandstone); // ขนาดผิว
            Prim(PrimitiveType.Cube, "Crack", visual, new Vector3(-0.15f, 0.03f, 0.1f), new Vector3(0.06f, 0.03f, 1.0f), m.Crack, new Vector3(0f, 28f, 0f)); // รอยร้าว 1
            Prim(PrimitiveType.Cube, "Crack", visual, new Vector3(0.25f, 0.03f, -0.2f), new Vector3(0.06f, 0.03f, 0.7f), m.Crack, new Vector3(0f, -55f, 0f)); // รอยร้าว 2

            root.AddComponent<RideableSurface>(); // ให้ยืนบนได้
            var platform = root.AddComponent<CollapsingPlatform>(); // สคริปต์แท่นถล่ม
            SetFields(platform, // ตั้งค่าแท่นถล่ม
                ("standSeconds", DesertBridgeStandSeconds), // เวลาก่อนถล่ม
                ("requireContinuousStand", false), // นับต่อแม้ลงจากแท่น
                ("visual", visual), // ส่วนที่ขยับ
                ("shakeAmplitude", DesertCrumbleShakeAmplitude), // ความแรงสั่น
                ("fallSeconds", DesertCrumbleFallSeconds), // เวลาร่วง
                ("fallDistance", topY - SandTopY + 1.5f), // ระยะร่วงลงใต้ทราย
                ("tiltDegrees", tiltDegrees), // มุมเอียงตอนร่วง
                ("goneSeconds", DesertCrumbleGoneSeconds), // เวลาหายไป
                ("returnSeconds", DesertCrumbleReturnSeconds)); // เวลาลอยกลับ
            return root; // ส่งกลับ
        }

        // ------------------------------------------------------------------ ตัวสร้างอุปสรรค

        /// <summary>แผ่นหินลอยที่จมเมื่อผู้เล่นยืนและลอยกลับเมื่อลง (<see cref="SinkingPlatform"/>). จมใต้ทรายแล้วผู้เล่นเกิดใหม่.</summary>
        private static GameObject SinkSlab(Context c, DesertMats m, string name, float x, float topY, float z, float sizeX, float sizeZ, float sinkSpeed) // สร้างแผ่นจม
        {
            GameObject root = DesertRoot(c, name, new Vector3(x, topY, z)); // จุดแม่ของแผ่น
            DesertTopBox(root, new Vector3(sizeX, SinkSlabThickness, sizeZ)); // collider แผ่น

            Transform visual = NewLevelRoot("Visual", root.transform); // กลุ่มภาพ
            if (GrassIsland(c, name + "_Island", x, topY, z, sizeX, sizeZ, topY - SinkSlabThickness, null, visual) == null) // ไม่มีโมเดลเนิน
            {
                Prim(PrimitiveType.Cylinder, "Slab", visual, new Vector3(0f, -SinkSlabThickness * 0.5f, 0f), // ทรงกระบอกแทน
                    new Vector3(sizeX, SinkSlabThickness * 0.5f, sizeZ), m.Pillar); // ขนาดแผ่น
            }

            root.AddComponent<RideableSurface>(); // ให้ยืนบนได้
            var sinking = root.AddComponent<SinkingPlatform>(); // สคริปต์แผ่นจม
            SetFields(sinking, ("sinkSpeed", sinkSpeed), ("riseSpeed", DesertSinkRiseSpeed), ("maxDepth", topY - SandTopY + 3f)); // ความเร็วจม/ลอย และความลึกสุด
            return root; // ส่งกลับ
        }

        // เนินทรายท้ายแผ่นที่ลูกหญ้ากลิ้งข้ามมา (เมตร).
        private const float SlabDuneRise = 1.0f;       // ยอดเนินสูงกว่าผิวแผ่น
        private const float SlabDuneDepth = 5.0f;      // ความยาวตาม Z
        private const float SlabDuneWidth = 4.4f;      // ความกว้างตาม X
        private const float SlabDuneGap = 0.5f;        // ระยะจากท้ายแผ่นถึงตีนเนิน

        /// <summary>
        /// เนินทรายโค้งโผล่จากทรายดูดเลยท้ายแผ่น (<paramref name="farZ"/>, แผ่นวิ่งไป -Z) ยอดสูงกว่าผิวแผ่น
        /// <see cref="SlabDuneRise"/>. ภาพอย่างเดียว: ลูกหญ้าซ่อนหลังมันแล้วกลิ้งข้ามลงแผ่น.
        /// </summary>
        private static void DesertSlabDune(Context c, DesertMats m, string name, float x, float slabTopY, float farZ) // สร้างเนินท้ายแผ่น
        {
            float crestY = slabTopY + SlabDuneRise; // ความสูงยอดเนิน
            float halfHeight = (crestY - SandTopY) + 1f;   // ยาวลงไปใต้ทราย 1 ม.
            Prim(PrimitiveType.Sphere, name, c.Course, new Vector3(x, crestY - halfHeight, farZ + SlabDuneGap + SlabDuneDepth * 0.5f), // ทรงรีเป็นเนิน
                new Vector3(SlabDuneWidth, halfHeight * 2f, SlabDuneDepth), m.Sandstone); // สีเรียบ (palette เป็นลายบนทรงกลม)
        }

        /// <summary>
        /// ลูกหญ้าของแผ่นจม (ไป -Z): เริ่มซ่อนในเนินท้ายแผ่น (<see cref="DesertSlabDune"/>) ข้ามยอดลงแผ่นที่ <paramref name="farZ"/>,
        /// กลิ้งตามแผ่นถึง <paramref name="nearZ"/> แล้วตกจากหัวแผ่นจมลงทรายดูด.
        /// </summary>
        private static void DesertSlabTumbleweed(Context c, DesertMats m, string name, float x, float slabTopY, float farZ, float nearZ, // ตำแหน่งและช่วงแผ่น
            float speed, float restartDelay, float phase, Transform slab) // ความเร็ว เวลาพัก จังหวะ และแผ่นแม่
        {
            float r = TumbleweedRadius; // รัศมีลูก
            float duneZ = farZ + SlabDuneGap + SlabDuneDepth * 0.5f; // Z กลางเนิน
            var points = new List<Vector3> // จุดของเส้นทางกลิ้ง
            {
                new Vector3(x, slabTopY - 1.8f + r, duneZ + 1.2f),            // ซ่อนในหลังเนิน ต่ำกว่ายอด
                new Vector3(x, slabTopY + SlabDuneRise + r, duneZ),           // ข้ามยอดเนิน
                new Vector3(x, slabTopY + 0.35f + r, farZ + 0.3f),            // ลงด้านหน้าเนิน
                new Vector3(x, slabTopY + r, farZ - 0.4f),                    // ขึ้นแผ่น
                new Vector3(x, slabTopY + r, nearZ + 0.3f),                   // กลิ้งตลอดแผ่น
                new Vector3(x, slabTopY + r - 0.5f, nearZ - 0.4f),            // ตกจากหัวแผ่น
                new Vector3(x, SandTopY - r - 0.3f, nearZ - 0.9f),            // จมลงทรายดูด
            };
            Vector3 home = points[0]; // จุดเริ่ม
            Vector3[] waypoints = RelativeWaypoints(points); // waypoint เทียบจุดเริ่ม
            Tumbleweed(c, m, name, home.x, home.y - r, home.z, waypoints[waypoints.Length - 1], speed, restartDelay, phase, slab, waypoints); // สร้างลูกหญ้า
        }

        /// <summary>
        /// ลูกหญ้ากลิ้งตาม <paramref name="travel"/> (เมตรจากจุดเริ่ม ทิศแนวราบใดก็ได้) แล้วเริ่มใหม่หลังพัก
        /// (<see cref="RollingHazard"/>); โดนแล้วผู้เล่นเกิดใหม่. ผูกกับแท่น (แผ่นจม) ให้ขยับตามได้. ถ้ามี
        /// <paramref name="waypoints"/> (เทียบจุดเริ่ม ในพื้นที่ของแม่) จะกลิ้งตามเส้นหักนั้นแทน. ตัวแทน: พุ่มไม้ KayKit ไขว้สามพุ่ม.
        /// </summary>
        private static GameObject Tumbleweed(Context c, DesertMats m, string name, float x, float surfaceY, float z, // ชื่อและตำแหน่งพื้น
            Vector3 travel, float speed, float restartDelay, float phase, Transform parent, Vector3[] waypoints = null) // การเคลื่อนที่ แม่ และ waypoint
        {
            Vector3 center = new Vector3(x, surfaceY + TumbleweedRadius, z); // ศูนย์กลางลูก
            GameObject root = DesertRoot(c, name, center); // จุดแม่ของลูก

            var hit = root.AddComponent<SphereCollider>(); // ทรงกลมชน
            hit.isTrigger = true; // เป็น trigger
            hit.radius = TumbleweedHitRadius; // รัศมีชน
            c.Result.Hazards.Add(root.AddComponent<KillVolume>()); // โดนแล้วตาย เพิ่มเข้ารายการกับดัก

            Transform spin = NewLevelRoot("Spin", root.transform); // กลุ่มภาพที่หมุน

            // Bush_3_A กว้าง ~1 ม. สูง 0.5 ม.; ไขว้สามพุ่มได้ลูกกว้าง ~1.2 ม.
            const float bushScale = 1.2f; // ขนาดพุ่ม
            const float halfHeight = 0.25f * bushScale; // ครึ่งความสูงพุ่ม
            MeshyPropBaker.PropMesh weed = MeshyPropBaker.BakeProp("Desert", "Tumbleweed", MeshyPropBaker.ZUp); // โมเดล Meshy ลูกหญ้า
            GameObject a = weed != null // มีโมเดล Meshy ไหม
                ? MeshyPropBaker.PlaceProp(weed, "Ball", spin, Vector3.down * TumbleweedRadius, Vector3.one * (TumbleweedRadius * 2f)) // ใช้โมเดล Meshy
                : PlaceModel("Bush_3_A", center + Vector3.down * halfHeight, Vector3.zero, Vector3.one * bushScale, null, spin, 5); // ไม่มีก็ใช้พุ่มแห้งสีทอง
            if (weed == null && a == null) // ไม่มีทั้งสองโมเดล
            {
                Prim(PrimitiveType.Sphere, "Ball", spin, Vector3.zero, Vector3.one * (TumbleweedRadius * 2f), m.Dry); // ใช้ทรงกลมแทน
            }
            else if (weed == null) // ใช้พุ่มไม้เป็นตัวแทน
            {
                // ไขว้อีกสองพุ่มรอบพุ่มแรกให้เป็นลูก.
                PlaceModel("Bush_3_A", center + new Vector3(0f, 0f, -halfHeight), new Vector3(90f, 0f, 0f), Vector3.one * bushScale, null, spin, 5); // พุ่มที่สอง
                PlaceModel("Bush_3_A", center + new Vector3(halfHeight, 0f, 0f), new Vector3(0f, 0f, 90f), Vector3.one * bushScale, null, spin, 5); // พุ่มที่สาม
            }

            // กลิ้งไปทิศ d ลูกจะหมุนรอบแกน up x d (ไป -Z: (-1,0,0); ไป +X: (0,0,-1)).
            Vector3 flat = new Vector3(travel.x, 0f, travel.z); // ทิศแนวราบ
            Vector3 rollDirection = flat.sqrMagnitude > 0.0001f ? flat.normalized : Vector3.back; // ทิศกลิ้ง (ค่าเริ่มต้น -Z)
            var roll = root.AddComponent<RollingHazard>(); // สคริปต์กลิ้ง
            SetFields(roll, // ตั้งค่าการกลิ้ง
                ("travel", travel), // ระยะเดินทาง
                ("speed", speed), // ความเร็ว
                ("restartDelaySeconds", restartDelay), // เวลาพัก
                ("phaseSeconds", phase), // เลื่อนจังหวะ
                ("spinVisual", spin), // ส่วนที่หมุน
                ("spinAxis", Vector3.Cross(Vector3.up, rollDirection)), // แกนหมุน
                ("rollRadius", TumbleweedRadius)); // รัศมีกลิ้ง
            // เส้นหัก (แนวในหุบ) ใช้แทน travel; แกนหมุนจะเปลี่ยนตามแต่ละช่วง.
            if (waypoints != null && waypoints.Length > 0) SetFields(roll, ("waypoints", waypoints)); // ใส่ waypoint ถ้ามี

            if (parent != null) root.transform.SetParent(parent, true); // ผูกกับแท่นแม่ให้ขยับตาม
            return root; // ส่งกลับ
        }

        /// <summary>
        /// แพทราย: ก้อนหินทรายสี่เหลี่ยมไถไปมาในทรายดูด (<see cref="PlatformMover"/> แบบ sine รอบจุดเริ่ม) พาผู้เล่นไปด้วย
        /// (<see cref="RideableSurface"/>). ไม่จม. Collider ที่เหยียบคือด้านบน <see cref="DesertFerryColliderDepth"/> ม.
        /// </summary>
        private static GameObject DesertSandFerry(Context c, DesertMats m, string name, float x, float topY, float z, float size, // ชื่อ ตำแหน่ง ขนาด
            Vector3 travel, float periodSeconds, float phaseSeconds) // ระยะเคลื่อนที่ รอบเวลา และจังหวะ
        {
            GameObject root = DesertRoot(c, name, new Vector3(x, topY, z)); // จุดแม่ของแพ
            DesertTopBox(root, new Vector3(size, DesertFerryColliderDepth, size)); // collider แพ

            Transform visual = NewLevelRoot("Visual", root.transform); // กลุ่มภาพ
            DesertBody(c, m, name, visual, x, topY, z, size, SandTopY - 0.4f); // ตัวแพยาวลงใต้ทรายนิดหน่อย

            root.AddComponent<RideableSurface>(); // พาผู้เล่นไปด้วย
            var mover = root.AddComponent<PlatformMover>(); // สคริปต์เคลื่อนที่
            SetFields(mover, ("travel", travel), ("periodSeconds", periodSeconds), ("phaseSeconds", phaseSeconds)); // ระยะ รอบ และจังหวะ
            return root; // ส่งกลับ
        }

        /// <summary>
        /// พายุทราย: กล่อง trigger (<see cref="WindGust"/>) ดันผู้เล่นตามแกน X ขณะพัด (จังหวะเปิด/ปิดตามเวลาจริง) และแสดง
        /// เส้นทรายปลิวเฉพาะตอนพัด (<see cref="StreakDrift"/>) ให้อ่านจังหวะได้ก่อนเดินเข้า. เดินต้านลมได้ (วิ่ง 6).
        /// </summary>
        private static WindGust DesertSandstorm(Context c, DesertMats m, string name, Vector3 center, Vector3 size, Vector3 wind, // ชื่อ ตำแหน่ง ขนาด ลม
            float onSeconds, float offSeconds, float phaseSeconds, int seed) // จังหวะเปิดปิด และ seed สุ่ม
        {
            GameObject root = DesertRoot(c, name, center); // จุดแม่ของโซนพายุ
            var zone = root.AddComponent<BoxCollider>(); // กล่องโซน
            zone.isTrigger = true; // เป็น trigger
            zone.size = size; // ขนาดโซน

            // เส้นทรายวางตามแกน X ไม่เลื่อน X (StreakDrift เลื่อนและวนกลับตาม X).
            GameObject streakRoot = NewLevelRoot("SandStreaks", root.transform).gameObject; // กลุ่มเส้นทราย
            var rng = new System.Random(seed); // ตัวสุ่มคงที่
            float R() => (float)rng.NextDouble(); // สุ่ม 0-1
            for (int i = 0; i < DesertSandstormStreakCount; i++) // สร้างเส้นทรายทีละเส้น
            {
                var position = new Vector3(0f, (R() - 0.5f) * size.y * 0.8f, (R() - 0.5f) * size.z * 0.9f); // ตำแหน่งสุ่มในโซน
                float halfLength = 0.5f + R() * 0.5f; // ครึ่งความยาวสุ่ม
                Prim(PrimitiveType.Cylinder, "Streak", streakRoot.transform, position, new Vector3(0.07f, halfLength, 0.07f), // ทรงกระบอกบาง
                    m.SandStreak, new Vector3(0f, 0f, 90f)); // หมุนให้นอนตามแกน X
            }
            var drift = streakRoot.AddComponent<StreakDrift>(); // สคริปต์เลื่อนเส้นทราย
            SetFields(drift, ("localDirection", new Vector3(wind.x < 0f ? -1f : 1f, 0f, 0f)), ("speed", 13f), ("loopLength", size.x)); // ทิศ ความเร็ว ระยะวน

            var gust = root.AddComponent<WindGust>(); // สคริปต์ลม
            SetFields(gust, ("windVelocity", wind), ("onSeconds", onSeconds), ("offSeconds", offSeconds), // แรงลมและจังหวะ
                ("phaseSeconds", phaseSeconds), ("streaks", drift)); // เลื่อนจังหวะ และเส้นทรายที่ใช้
            return gust; // ส่งกลับ
        }

        // ------------------------------------------------------------------ กระบองเพชร

        private struct CactusArm // ข้อมูลแขนกระบองเพชร
        {
            public float Side, BaseY, Reach, Rise; // ข้าง ความสูงโคน ระยะยื่น ความสูงตั้ง

            public CactusArm(float side, float baseY, float reach, float rise) // สร้างข้อมูลแขน
            {
                Side = side; BaseY = baseY; Reach = reach; Rise = rise; // เก็บค่า
            }
        }

        private struct CactusDesign // แบบของกระบองเพชร
        {
            public string MeshName; // ชื่อ mesh
            public float Height; // ความสูงลำต้น
            public CactusArm[] Arms; // แขนทั้งหมด
        }

        // แบบ 0: สูง สองแขน. แบบ 1: เตี้ย หนึ่งแขน (แขนไป +X; หันด้วย yaw).
        private static readonly CactusDesign[] CactusDesigns = // รายการแบบกระบองเพชร
        {
            new CactusDesign { MeshName = "CactusTall", Height = 2.4f, Arms = new[] { new CactusArm(1f, 1.0f, 0.95f, 0.9f), new CactusArm(-1f, 1.4f, 0.8f, 0.7f) } }, // แบบสูงสองแขน
            new CactusDesign { MeshName = "CactusShort", Height = 1.8f, Arms = new[] { new CactusArm(1f, 0.8f, 0.8f, 0.6f) } }, // แบบเตี้ยหนึ่งแขน
        };

        /// <summary>
        /// กระบองเพชร low-poly: ลำต้นและแขนเป็นร่อง (mesh asset ร่วม flat shaded) มีดอกชมพูที่ปลาย.
        /// ถ้า <paramref name="hazard"/> กล่องชน (เล็กกว่าที่วาดนิดหน่อย) เป็น trigger ให้ผู้เล่นเกิดใหม่; ไม่งั้นเป็นฉาก.
        /// </summary>
        private static GameObject Cactus(Context c, DesertMats m, string name, Transform parent, float x, float groundY, float z, // ชื่อ แม่ ตำแหน่ง
            int design, float scale, float yaw, bool hazard) // แบบ ขนาด มุมหัน และเป็นอันตรายไหม
        {
            CactusDesign d = CactusDesigns[design]; // แบบที่ใช้
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(parent, false); // ใส่ใต้แม่
            root.transform.SetPositionAndRotation(new Vector3(x, groundY, z), Quaternion.Euler(0f, yaw, 0f)); // วางและหัน

            // กระบองเพชร Meshy (มีดอก) ยืดให้เท่าความสูงและช่วงแขนของแบบ ให้กล่องชนตรงกับภาพ; ไม่มีก็ใช้ mesh ที่สร้างเอง.
            MeshyPropBaker.PropMesh model = MeshyPropBaker.BakeProp("Desert", "Cactus", MeshyPropBaker.ZUp); // โมเดล Meshy
            if (model != null) // มีโมเดล Meshy
            {
                float reach = CactusTrunkRadius; // ช่วงกว้างครึ่งหนึ่ง
                foreach (CactusArm arm in d.Arms) reach = Mathf.Max(reach, arm.Reach + CactusArmRadius); // หาแขนที่ยื่นไกลสุด
                MeshyPropBaker.PlaceProp(model, "Body", root.transform, Vector3.zero, // วางโมเดล
                    new Vector3(reach * 2f * scale, (d.Height + CactusTrunkRadius) * scale, 0f)); // ขนาดตามแบบ
            }
            else // ใช้ mesh ที่สร้างเอง
            {
                GameObject body = NewLevelRoot("Body", root.transform).gameObject; // วัตถุลำต้น
                body.transform.localScale = Vector3.one * scale; // ขนาด
                body.AddComponent<MeshFilter>().sharedMesh = CactusMesh(d); // ใส่ mesh
                var meshRenderer = body.AddComponent<MeshRenderer>(); // renderer
                meshRenderer.sharedMaterial = m.Cactus; // สีเขียว
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off; // ไม่ทอดเงา

                AddCactusFlower(root.transform, m, new Vector3(0f, (d.Height + CactusTrunkRadius * 0.55f) * scale, 0f), 0.5f * scale); // ดอกบนยอด
                foreach (CactusArm arm in d.Arms) // ดอกที่ปลายแขน
                {
                    AddCactusFlower(root.transform, m, // ดอกเล็ก
                        new Vector3(arm.Side * arm.Reach * scale, (arm.BaseY + arm.Rise + CactusArmRadius * 0.55f) * scale, 0f), 0.32f * scale); // ตำแหน่งปลายแขน
                }
            }
            if (!hazard) return root; // เป็นฉากก็จบ

            // กล่องชน เล็กกว่าที่วาดนิดหน่อย.
            var trunk = root.AddComponent<CapsuleCollider>(); // แคปซูลลำต้น
            trunk.isTrigger = true; // เป็น trigger
            trunk.direction = 1; // แนวตั้ง (แกน Y)
            trunk.radius = (CactusTrunkRadius - CactusHitInset) * scale; // รัศมีชน
            trunk.height = (d.Height + 0.2f) * scale; // ความสูงชน
            trunk.center = new Vector3(0f, trunk.height * 0.5f, 0f); // ตั้งบนพื้น
            float armHit = (CactusArmRadius - CactusHitInset) * 2f * scale; // ความหนากล่องแขน
            foreach (CactusArm arm in d.Arms) // กล่องชนของแต่ละแขน
            {
                var across = root.AddComponent<BoxCollider>(); // ช่วงแขนแนวนอน
                across.isTrigger = true; // เป็น trigger
                across.size = new Vector3(arm.Reach * scale, armHit, armHit); // ขนาด
                across.center = new Vector3(arm.Side * arm.Reach * 0.5f * scale, arm.BaseY * scale, 0f); // ตำแหน่ง

                var up = root.AddComponent<BoxCollider>(); // ช่วงแขนแนวตั้ง
                up.isTrigger = true; // เป็น trigger
                up.size = new Vector3(armHit, (arm.Rise + CactusArmRadius) * scale, armHit); // ขนาด
                up.center = new Vector3(arm.Side * arm.Reach * scale, (arm.BaseY + (arm.Rise + CactusArmRadius) * 0.5f) * scale, 0f); // ตำแหน่ง
            }
            c.Result.Hazards.Add(root.AddComponent<KillVolume>()); // โดนแล้วตาย เพิ่มเข้ารายการกับดัก
            return root; // ส่งกลับ
        }

        private static void AddCactusFlower(Transform parent, DesertMats m, Vector3 position, float size) // สร้างดอกกระบองเพชร
        {
            Prim(PrimitiveType.Cylinder, "FlowerPetals", parent, position, new Vector3(size, 0.05f * size, size), m.Flower); // กลีบดอก
            Prim(PrimitiveType.Cylinder, "FlowerCenter", parent, position + new Vector3(0f, 0.04f * size, 0f), // เกสร
                new Vector3(size * 0.4f, 0.04f * size, size * 0.4f), m.FlowerCenter); // ขนาดเกสร
        }

        /// <summary>
        /// mesh กระบองเพชรของแบบหนึ่ง: ลำต้น 8 เหลี่ยมเป็นร่อง ยอดแหลม และแขน (ท่อแนวนอน + ท่อแนวตั้ง).
        /// Flat shaded ไม่ใช้ vertex ร่วม. บันทึกเป็น asset ครั้งเดียว.
        /// </summary>
        private static Mesh CactusMesh(CactusDesign design) // หา/สร้าง mesh กระบองเพชร
        {
            string path = DesertArtFolder + "/" + design.MeshName + ".asset"; // path ไฟล์ mesh
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path); // โหลดของเดิม
            if (existing != null) return existing; // มีแล้วใช้เลย

            var vertices = new List<Vector3>(); // จุดยอด
            var triangles = new List<int>(); // สามเหลี่ยม
            AddTube(vertices, triangles, Vector3.zero, new Vector3(0f, design.Height, 0f), CactusTrunkRadius, CactusTrunkRadius * 0.92f, false, true); // ลำต้นมียอดแหลม
            foreach (CactusArm arm in design.Arms) // ทีละแขน
            {
                float tipX = arm.Side * arm.Reach; // X ปลายแขน
                AddTube(vertices, triangles, new Vector3(0f, arm.BaseY, 0f), new Vector3(tipX, arm.BaseY, 0f), CactusArmRadius, CactusArmRadius, false, false); // ท่อแนวนอน
                AddTube(vertices, triangles, new Vector3(tipX, arm.BaseY - CactusArmRadius, 0f), new Vector3(tipX, arm.BaseY + arm.Rise, 0f), // ท่อแนวตั้ง
                    CactusArmRadius, CactusArmRadius * 0.92f, true, true); // ปิดทั้งสองปลาย
            }

            var mesh = new Mesh { name = design.MeshName }; // mesh ใหม่
            mesh.SetVertices(vertices); // ใส่จุดยอด
            mesh.SetTriangles(triangles, 0); // ใส่สามเหลี่ยม
            mesh.RecalculateNormals(); // คำนวณ normal
            mesh.RecalculateBounds(); // คำนวณขอบเขต
            EnsureDesertFolder(); // เตรียมโฟลเดอร์
            AssetDatabase.CreateAsset(mesh, path); // บันทึกเป็น asset
            return mesh; // ส่งกลับ
        }

        private static void EnsureDesertFolder() // สร้างโฟลเดอร์งานศิลป์ทะเลทรายถ้ายังไม่มี
        {
            if (!AssetDatabase.IsValidFolder("Assets/Art")) AssetDatabase.CreateFolder("Assets", "Art"); // โฟลเดอร์ Art
            if (!AssetDatabase.IsValidFolder("Assets/Art/Props")) AssetDatabase.CreateFolder("Assets/Art", "Props"); // โฟลเดอร์ Props
            if (!AssetDatabase.IsValidFolder(DesertArtFolder)) AssetDatabase.CreateFolder("Assets/Art/Props", "Desert"); // โฟลเดอร์ Desert
        }

        /// <summary>ท่อ 8 เหลี่ยมเป็นร่องจาก <paramref name="a"/> ถึง <paramref name="b"/> ปิดปลายด้วยยอดแหลมได้ทั้งสองข้าง.</summary>
        private static void AddTube(List<Vector3> vertices, List<int> triangles, Vector3 a, Vector3 b, float radiusA, float radiusB, bool capStart, bool capEnd) // สร้างท่อ
        {
            const int sides = 8; // จำนวนเหลี่ยม
            Vector3 axis = (b - a).normalized; // แกนท่อ
            Vector3 reference = Mathf.Abs(axis.y) < 0.99f ? Vector3.up : Vector3.right; // แกนอ้างอิงที่ไม่ขนาน
            Vector3 u = Vector3.Cross(axis, reference).normalized; // แกนตั้งฉากที่ 1
            Vector3 w = Vector3.Cross(axis, u); // แกนตั้งฉากที่ 2

            var ringA = new Vector3[sides]; // วงต้นท่อ
            var ringB = new Vector3[sides]; // วงปลายท่อ
            for (int j = 0; j < sides; j++) // ทีละเหลี่ยม
            {
                float angle = j * Mathf.PI * 2f / sides; // มุมรอบท่อ
                float rib = j % 2 == 0 ? 1f : 0.8f; // รัศมีสลับ = ร่อง
                Vector3 dir = u * Mathf.Cos(angle) + w * Mathf.Sin(angle); // ทิศออกจากแกน
                ringA[j] = a + dir * radiusA * rib; // จุดวงต้น
                ringB[j] = b + dir * radiusB * rib; // จุดวงปลาย
            }

            Vector3 apexEnd = b + axis * radiusB * 0.7f; // ยอดแหลมปลาย
            Vector3 apexStart = a - axis * radiusA * 0.7f; // ยอดแหลมต้น
            for (int j = 0; j < sides; j++) // สร้างผิวทีละเหลี่ยม
            {
                int k = (j + 1) % sides; // เหลี่ยมถัดไป
                AddOutwardTriangle(vertices, triangles, ringA[j], ringB[j], ringB[k], a, axis); // ผิวข้างครึ่งแรก
                AddOutwardTriangle(vertices, triangles, ringA[j], ringB[k], ringA[k], a, axis); // ผิวข้างครึ่งหลัง
                if (capEnd) AddOutwardTriangle(vertices, triangles, ringB[j], apexEnd, ringB[k], a, axis); // ฝาปลาย
                if (capStart) AddOutwardTriangle(vertices, triangles, ringA[j], apexStart, ringA[k], a, axis); // ฝาต้น
            }
        }

        /// <summary>เพิ่มสามเหลี่ยมหนึ่งรูป (vertex ของตัวเอง, flat shading) กลับด้านถ้าจำเป็นให้หันออกจากแกน.</summary>
        private static void AddOutwardTriangle(List<Vector3> vertices, List<int> triangles, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 axisOrigin, Vector3 axis) // เพิ่มสามเหลี่ยมหันออก
        {
            Vector3 centroid = (p0 + p1 + p2) / 3f; // จุดกลางสามเหลี่ยม
            Vector3 onAxis = axisOrigin + axis * Vector3.Dot(centroid - axisOrigin, axis); // จุดบนแกนที่ใกล้สุด
            Vector3 normal = Vector3.Cross(p1 - p0, p2 - p0); // normal ของสามเหลี่ยม
            if (Vector3.Dot(normal, centroid - onAxis) < 0f) (p1, p2) = (p2, p1); // หันเข้าก็สลับจุด
            int i = vertices.Count; // ดัชนีเริ่ม
            vertices.Add(p0); vertices.Add(p1); vertices.Add(p2); // เพิ่มจุดยอด
            triangles.Add(i); triangles.Add(i + 1); triangles.Add(i + 2); // เพิ่มสามเหลี่ยม
        }

        // ------------------------------------------------------------------ ทรายดูด ซุ้มหิน และฉาก

        /// <summary>ทรายดูดเป็นระลอกสีทองเหนือพื้นตายนิดหน่อย: mesh คลื่น flat shaded (สร้างครั้งเดียว). ภาพอย่างเดียว.</summary>
        private static void QuicksandSurface(Context c, DesertMats m) // วาดผิวทรายดูด
        {
            Mesh mesh = QuicksandMesh(); // mesh ระลอกทราย
            GameObject go = NewLevelRoot("QuicksandRipples", c.Scenery).gameObject; // วัตถุใต้ Scenery
            go.transform.position = new Vector3(0f, SandTopY + 0.05f, 0f); // สูงกว่าผิวทรายนิดหน่อย
            go.AddComponent<MeshFilter>().sharedMesh = mesh; // ใส่ mesh
            var meshRenderer = go.AddComponent<MeshRenderer>(); // renderer
            meshRenderer.sharedMaterial = m.Sand; // วัสดุทราย
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off; // ไม่ทอดเงา
        }

        private static Mesh QuicksandMesh() // หา/สร้าง mesh ระลอกทราย
        {
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(QuicksandMeshPath); // โหลดของเดิม
            if (existing != null) return existing; // มีแล้วใช้เลย

            const float cell = 2f, xMin = -36f, zMin = -10f; // ขนาดช่องและมุมเริ่ม
            const int cellsX = 36, cellsZ = 70; // จำนวนช่อง
            var vertices = new List<Vector3>(cellsX * cellsZ * 6); // จุดยอด
            var triangles = new List<int>(cellsX * cellsZ * 6); // สามเหลี่ยม
            for (int i = 0; i < cellsX; i++) // ทีละแถว X
            {
                for (int k = 0; k < cellsZ; k++) // ทีละแถว Z
                {
                    float x0 = xMin + i * cell, x1 = x0 + cell, z0 = zMin + k * cell, z1 = z0 + cell; // มุมของช่อง
                    Vector3 p00 = new Vector3(x0, SandRipple(x0, z0), z0); // มุมซ้ายล่าง
                    Vector3 p10 = new Vector3(x1, SandRipple(x1, z0), z0); // มุมขวาล่าง
                    Vector3 p01 = new Vector3(x0, SandRipple(x0, z1), z1); // มุมซ้ายบน
                    Vector3 p11 = new Vector3(x1, SandRipple(x1, z1), z1); // มุมขวาบน
                    int b = vertices.Count; // ดัชนีเริ่ม
                    vertices.Add(p00); vertices.Add(p01); vertices.Add(p11); // สามเหลี่ยมแรก
                    vertices.Add(p00); vertices.Add(p11); vertices.Add(p10); // สามเหลี่ยมที่สอง
                    for (int n = 0; n < 6; n++) triangles.Add(b + n); // ดัชนีทั้งหกจุด
                }
            }

            var mesh = new Mesh { name = "QuicksandRipples" }; // mesh ใหม่
            mesh.indexFormat = vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16; // จุดเยอะใช้ดัชนี 32 บิต
            mesh.SetVertices(vertices); // ใส่จุดยอด
            mesh.SetTriangles(triangles, 0); // ใส่สามเหลี่ยม
            mesh.RecalculateNormals(); // ไม่ใช้จุดร่วม = flat shaded
            mesh.RecalculateBounds(); // คำนวณขอบเขต
            EnsureDesertFolder(); // เตรียมโฟลเดอร์
            AssetDatabase.CreateAsset(mesh, QuicksandMeshPath); // บันทึกเป็น asset
            return mesh; // ส่งกลับ
        }

        /// <summary>ความสูงระลอกทรายที่จุดหนึ่ง (ประมาณ +-0.09 ม.).</summary>
        private static float SandRipple(float x, float z) => // ความสูงระลอก
            0.06f * (Mathf.Sin(z * 1.15f + Mathf.Sin(x * 0.3f) * 1.8f) + 0.5f * Mathf.Sin(x * 0.45f + z * 0.3f)); // คลื่น sine สองชั้น

        /// <summary>
        /// ซุ้มหินธรรมชาติจากหิน KayKit (หินสูงสองก้อนกับหินพาดกว้าง สีหินแดง): ภาพอย่างเดียว.
        /// <paramref name="halfSpan"/> คือครึ่งความกว้างช่อง, <paramref name="height"/> คือความสูงเสาเหนือทราย.
        /// </summary>
        private static void RockArch(Context c, DesertMats m, float centerX, float z, float halfSpan, float height) // สร้างซุ้มหิน
        {
            float baseY = SandTopY - 0.4f; // ฐานจมใต้ทรายนิดหน่อย
            for (int s = -1; s <= 1; s += 2) // เสาซ้ายและขวา
            {
                PlaceModel("Rock_4_H", new Vector3(centerX + s * halfSpan, baseY, z), new Vector3(0f, s > 0 ? 20f : 200f, 0f), // หินสูงเป็นเสา
                    new Vector3(2.6f, (height + 0.4f) / 3.7f, 2.6f), m.RedRock, c.Scenery); // ยืดให้ได้ความสูง
            }
            // Rock_1_K กว้าง ~3.7 ม. สูง 3.6 ม.: ยืดพาดช่องแล้วจมลงบนยอดเสา.
            float capWidth = halfSpan * 2f + 4f; // ความกว้างหินพาด
            PlaceModel("Rock_1_K", new Vector3(centerX, baseY + height - 1.4f, z), Vector3.zero, // หินพาดด้านบน
                new Vector3(capWidth / 3.7f, 0.9f, 2.0f), m.RedRock, c.Scenery); // ขนาดหินพาด
        }

        /// <summary>
        /// เนินทรายและหน้าผาแดงสองข้าง มีต้นไม้แห้ง พุ่มไม้ และกระบองเพชรประดับบนเนิน
        /// (ภาพอย่างเดียว ไม่มีเงา). ผลเหมือนเดิมทุกครั้งสำหรับ <paramref name="seed"/> เดียวกัน.
        /// </summary>
        private static void DesertScenery(Context c, DesertMats m, float zMin, float zMax, int seed) // สร้างฉากทะเลทราย
        {
            var rng = new System.Random(seed); // ตัวสุ่มคงที่
            float R() => (float)rng.NextDouble(); // สุ่ม 0-1
            string[] trees = { "Tree_Bare_1_A", "Tree_Bare_1_B", "Tree_Bare_2_A", "Tree_Bare_2_B" }; // ต้นไม้แห้ง
            string[] cliffs = { "Rock_1_J", "Rock_1_K", "Rock_1_L", "Rock_1_M", "Rock_5_H" }; // หินหน้าผา
            string[] boulders = { "Rock_5_G", "Rock_5_F", "Rock_5_E", "Rock_1_H", "Rock_1_I" }; // ก้อนหินใหญ่

            for (float z = zMin; z <= zMax; z += 16f) // ทุก 16 ม. ตามทาง
            {
                for (int s = 0; s < 2; s++) // สองข้างทาง
                {
                    float side = s == 0 ? -1f : 1f; // ซ้ายหรือขวา

                    // เนินทราย: ขอบในที่ |x| >= 19 ไม่ทับทางลับ (|x| ถึง 17.4).
                    float sizeX = 14f + R() * 8f; // ความกว้างเนิน
                    float sizeZ = 14f + R() * 4f; // ความยาวเนิน
                    float topY = 1.0f + R() * 3.5f; // ความสูงเนิน
                    float cx = side * (19f + sizeX * 0.5f + R() * 4f); // X กลางเนิน
                    float cz = z + R() * 4f; // Z กลางเนิน
                    // ชุดสีทรายทอง KayKit เดียวกับแท่น (PadColorSet 5) ไม่ย้อม.
                    GrassIsland(c, "Dune_" + (side < 0f ? "L_" : "R_") + z, cx, topY, cz, sizeX, sizeZ, SandTopY - 1f, null, c.Scenery); // วางเนิน

                    // สิ่งมีชีวิตแห้ง ๆ บนเนิน.
                    PlaceModel(trees[rng.Next(trees.Length)], // ต้นไม้แห้งสุ่มแบบ
                        new Vector3(cx + (R() - 0.5f) * sizeX * 0.6f, topY, cz + (R() - 0.5f) * sizeZ * 0.6f), // ตำแหน่งสุ่มบนเนิน
                        new Vector3(0f, R() * 360f, 0f), Vector3.one * (1.2f + R() * 0.6f), null, c.Scenery); // มุมและขนาดสุ่ม สีไม้เดิม
                    for (int i = 0; i < 2; i++) // พุ่มไม้สองพุ่ม
                    {
                        PlaceModel("Bush_3_A", // พุ่มไม้
                            new Vector3(cx + (R() - 0.5f) * sizeX * 0.7f, topY, cz + (R() - 0.5f) * sizeZ * 0.7f), // ตำแหน่งสุ่มบนเนิน
                            new Vector3(0f, R() * 360f, 0f), Vector3.one * (1.2f + R() * 0.8f), null, c.Scenery, 5); // พุ่มแห้งสีทอง
                    }
                    Cactus(c, m, "DecorCactus", c.Scenery, cx + (R() - 0.5f) * sizeX * 0.5f, topY, cz + (R() - 0.5f) * sizeZ * 0.5f, // กระบองเพชรประดับ
                        rng.Next(2), 1.2f + R() * 0.6f, R() * 360f, false); // แบบ ขนาด มุมสุ่ม ไม่อันตราย

                    // หน้าผาแดงหลังเนิน.
                    PlaceModel(cliffs[rng.Next(cliffs.Length)], // หินหน้าผาสุ่มแบบ
                        new Vector3(side * (38f + R() * 8f), SandTopY - 2f, z + R() * 6f), // ตำแหน่งไกลจากทาง
                        new Vector3(0f, R() * 360f, 0f), Vector3.one * (4.5f + R() * 1.5f), m.RedRock, c.Scenery); // มุม ขนาด สีหินแดง

                    // ก้อนหินจมทรายครึ่งก้อนข้างทาง.
                    PlaceModel(boulders[rng.Next(boulders.Length)], // ก้อนหินสุ่มแบบ
                        new Vector3(side * (8f + R() * 4f), SandTopY - 0.5f, z + R() * 8f), // ตำแหน่งใกล้ทาง
                        new Vector3(0f, R() * 360f, 0f), Vector3.one * (2.0f + R() * 1.0f), m.RedRock, c.Scenery); // มุม ขนาด สีหินแดง
                }
            }
        }
    }
}
#endif
```

</details>

<details>
<summary><b>MapLevelBuilder.Glacier.cs</b> (614 บรรทัด)</summary>

```csharp
#if UNITY_EDITOR
using UnityEditor; // ใช้ EditorUtility ตอนแก้ material
using UnityEngine; // API หลักของ Unity
using WeatherForSale.Obby; // คอมโพเนนต์ของด่าน obby (IceSurface, RollingHazard ฯลฯ)

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor ของเกม
{
    /// <summary>
    /// Glacier layouts (story 004): level 1 "Slippery ice sheets" (แผ่นน้ำแข็งลื่น) and level 2 "Avalanche slope"
    /// (เนินหิมะถล่ม). Course runs along +Z from the start pad over icy water. Ice pads get a glossy cap and an
    /// <see cref="IceSurface"/>. Reach used for placement (moveSpeed 6, jumpSpeed 9, gravity 25): about 4.3 m flat,
    /// 3.9 m with a 0.5 m rise. Main-path gaps 2.0 - 3.3 m; hidden-Shard branches 3.3 - 3.5 m.
    /// </summary>
    internal static partial class MapLevelBuilder // ตัวสร้างด่าน (แบ่งไฟล์ตามแผนที่)
    {
        /// <summary>Surface of the icy water (top of the kill slab).</summary>
        private const float GlacierWaterY = -3f; // ความสูงผิวน้ำเย็น (ตกแล้วตาย)
        /// <summary>Bottom of pads' rock bodies, just under the water.</summary>
        private const float GlacierBottomY = -5f; // ก้นตัวหินของแท่น อยู่ใต้น้ำ
        private const float GlacierFogDensity = 0.007f; // ความหนาของหมอก
        private static readonly Color GlacierFogColor = new Color(0.82f, 0.90f, 0.97f); // สีหมอกฟ้าอ่อน
        /// <summary>Thickness of a cracked ice slab, metres.</summary>
        private const float CrackedIceThickness = 1.0f; // ความหนาแผ่นน้ำแข็งร้าว

        // ---- snowballs
        /// <summary>Small snowball visual radius and its smaller hit radius, metres.</summary>
        private const float SnowballRadius = 0.6f; // รัศมีที่เห็นของก้อนหิมะเล็ก
        private const float SnowballHitRadius = 0.5f; // รัศมีชนของก้อนหิมะเล็ก (เล็กกว่าที่เห็น)
        /// <summary>Avalanche ball: hit 0.8 + player 0.3 = 1.1 m vs 2 m lanes, so no safe seam between lanes.</summary>
        private const float AvalancheRadius = 0.9f; // รัศมีที่เห็นของก้อนหิมะถล่ม
        private const float AvalancheHitRadius = 0.8f; // รัศมีชนของก้อนหิมะถล่ม
        /// <summary>Ball centre rides this far above its radius over the ground.</summary>
        private const float BallLift = 0.03f; // ยกลูกบอลเหนือพื้นนิดหน่อย กันเฉี่ยวพื้น
        /// <summary>Blocker sweep is this much thinner than the ball and stops <see cref="BallBlockerGap"/> early.</summary>
        private const float BallProbeInset = 0.05f; // ตัวตรวจสิ่งกีดขวางเล็กกว่าลูกบอลเท่านี้
        private const float BallBlockerGap = 0.15f; // หยุดก่อนถึงก้อนหินเท่านี้ ไม่ให้ทับกัน
        /// <summary>Seconds the snow puff shows where a ball appears / ends.</summary>
        private const float SnowPuffSeconds = 0.4f; // เวลาที่ฝุ่นหิมะแสดงตอนลูกบอลเกิด/หาย
        /// <summary>Grip of every ice pad and cracked slab is scaled by this (play-test: more slippery).</summary>
        private const float IceGripScale = 0.3f; // ตัวคูณความเกาะพื้นน้ำแข็ง (น้อย = ลื่นขึ้น)
        /// <summary>Snowball-lane pads: pad width (x) and spacing between ball lanes (z), metres.</summary>
        private const float LanePadWidth = 3f; // ความกว้างแท่นที่มีเลนก้อนหิมะ
        private const float LaneSpacing = 2f; // ระยะห่างระหว่างเลนก้อนหิมะ
        /// <summary>Snowy chute beside a lane pad: run out, rise, width, thickness (metres).</summary>
        private const float ChuteRun = 3.6f; // รางหิมะยื่นออกจากขอบแท่นเท่านี้
        private const float ChuteRise = 1.4f; // รางหิมะสูงขึ้นเท่านี้
        private const float ChuteWidth = 1.6f; // ความกว้างรางหิมะ
        private const float ChuteThickness = 0.5f; // ความหนารางหิมะ

        // ---- level 2 snow ramp (a smooth tilted slab)
        /// <summary>
        /// Ramp tilt and grip: downhill pull 25 x sin x cos x (1 - traction) = 5.5 m/s^2, a 2.75 m/s slide when
        /// standing; full uphill input climbs at 3.25 m/s; own acceleration 45 x 0.12 = 5.4 m/s^2.
        /// </summary>
        private const float RampAngleDeg = 15f; // มุมเอียงของทางลาดหิมะ (องศา)
        private const float RampTraction = 0.06f; // ความเกาะพื้นบนทางลาด (ลื่นมาก)
        /// <summary>Foot of the ramp: far edge of checkpoint 1 (z) and its top (y).</summary>
        private const float RampFootZ = 47f; // ตำแหน่ง z ของตีนทางลาด
        private const float RampFootY = 1f; // ความสูงของตีนทางลาด
        /// <summary>Horizontal length, width (5 lanes at x -4, -2, 0, 2, 4) and slab thickness, metres.</summary>
        private const float RampLength = 34f; // ความยาวทางลาด (แนวนอน)
        private const float RampWidth = 12f; // ความกว้างทางลาด
        private const float RampThickness = 1.5f; // ความหนาแผ่นทางลาด
        /// <summary>Length of each rock block drawn under the ramp slab (visual only).</summary>
        private const float RampBodySegment = 2.5f; // ความยาวก้อนหินแต่ละท่อนใต้ทางลาด
        /// <summary>Avalanche balls appear this far up the ramp (horizontal metres from the foot).</summary>
        private const float RampSpawnD = 32.6f; // ก้อนหิมะถล่มเกิดที่ระยะนี้จากตีนทางลาด
        /// <summary>A ball with no boulder in its lane ends here, at the foot.</summary>
        private const float RampBallEndD = 0.2f; // ก้อนหิมะจบที่ระยะนี้ถ้าไม่มีหินขวาง

        // ---- cover boulders on the ramp
        /// <summary>Boulder footprint across (one lane) and along the slope, metres.</summary>
        private const float BoulderWidth = 2.0f; // ความกว้างก้อนหินกำบัง (หนึ่งเลน)
        private const float BoulderDepth = 1.8f; // ความลึกก้อนหินตามแนวลาด
        /// <summary>Collider top above the uphill ground: over the 1.6 m jump apex, so it cannot be jumped.</summary>
        private const float BoulderClearHeight = 2.6f; // หินสูงกว่าพื้นด้านบนเท่านี้ กระโดดข้ามไม่ได้
        /// <summary>How far the boulder sinks below the downhill ground.</summary>
        private const float BoulderSink = 0.3f; // หินจมลงใต้พื้นด้านล่างเท่านี้

        // ---- drifting icebergs
        /// <summary>Thickness of an iceberg's walkable collider, metres.</summary>
        private const float FloeColliderThickness = 0.8f; // ความหนา collider ของภูเขาน้ำแข็งลอย
        /// <summary>Grip on an iceberg's top.</summary>
        private const float FloeTraction = 0.05f; // ความเกาะพื้นบนภูเขาน้ำแข็ง (ลื่น)

        private sealed class GlacierMats // ชุด material ของแผนที่ธารน้ำแข็ง
        {
            public readonly Material PadRock = RecolouredPaletteMat("Obby_GL_PaletteRock", "snow", new Color(0.95f, 0.97f, 1.0f), new Color(1.05f, 1.08f, 1.18f)); // หินแท่น เปลี่ยนหญ้าเขียวเป็นหิมะขาว
            public readonly Material SnowRock = PaletteMat("Obby_GL_PaletteSnowRock", new Color(1.50f, 1.55f, 1.75f)); // หินหิมะของฉากหลัง
            public readonly Material Boulder = PaletteMat("Obby_GL_PaletteBoulder", new Color(1.10f, 1.10f, 1.25f)); // ก้อนหินกำบังบนทางลาด
            public readonly Material Pine = RecolouredPaletteMat("Obby_GL_PalettePine", "frost", new Color(0.78f, 0.90f, 0.86f), Color.white); // ต้นสนมีน้ำค้างแข็ง
            public readonly Material Pillar = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_GL_RockBody", new Color(0.62f, 0.68f, 0.76f)); // ตัวเสาหินของแท่น
            public readonly Material SnowCap = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_GL_SnowCap", new Color(0.96f, 0.98f, 1.00f)); // หิมะคลุมด้านบน
            public readonly Material IceCap = IceMat("Obby_GL_IceCap", new Color(0.70f, 0.87f, 0.97f)); // ผิวน้ำแข็งฟ้าเงา
            public readonly Material Crack = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_GL_IceCrack", new Color(0.20f, 0.40f, 0.62f)); // เส้นรอยร้าวสีน้ำเงินเข้ม
            public readonly Material Snowball = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_GL_Snowball", new Color(0.97f, 0.98f, 1.00f)); // ก้อนหิมะ
            public readonly Material Shard = GlowMat("Obby_GL_Shard", new Color(0.62f, 0.22f, 1.00f), 2.2f); // ชาร์ดเรืองแสงสีม่วง
        }

        /// <summary>A glossy pale-blue ice material.</summary>
        private static Material IceMat(string name, Color color) // สร้าง material น้ำแข็งเงา
        {
            Material mat = ObbyTestSceneBuilder.GetOrCreateMaterial(name, color); // หา/สร้าง material สีที่ให้
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.85f); // ทำให้ผิวเงา
            EditorUtility.SetDirty(mat); // บอก Unity ให้บันทึก material
            return mat; // ส่ง material กลับ
        }

        private static void PrepareGlacier(Context c, GlacierMats m) // ตั้งค่าร่วมของด่านธารน้ำแข็ง
        {
            c.Result.HazardTopY = GlacierWaterY; // ต่ำกว่าผิวน้ำ = ตาย
            c.PadMaterial = m.PadRock; // แท่นใช้หินหิมะ
            c.PadColorSet = 1; // ใช้ชุดสีแท่นแบบที่ 1
            c.PadCapMaterial = null; // ไม่มีฝาครอบ (หิมะอยู่ในพาเลตแล้ว)
            RenderSettings.fog = true; // เปิดหมอก
            RenderSettings.fogMode = FogMode.ExponentialSquared; // หมอกแบบหนาขึ้นเร็วตามระยะ
            RenderSettings.fogColor = GlacierFogColor; // สีหมอก
            RenderSettings.fogDensity = GlacierFogDensity; // ความหนาหมอก
        }

        // ------------------------------------------------------------------ level 1: Slippery ice sheets

        private static void BuildGlacier1(Context c) // สร้างด่าน 1: แผ่นน้ำแข็งลื่น
        {
            var m = new GlacierMats(); // เตรียม material
            PrepareGlacier(c, m); // ตั้งหมอกและค่าร่วม
            StartIsland(c, 6f, 6f, GlacierBottomY); // แท่นเริ่มต้น 6x6

            // A: ice sheet swept by snowballs, then three cracked slabs (break 0.4 s after the first step).
            SnowballLanePad(c, m, "Ice_A1", 0.3f, 5.0f, 9f, 5.0f, 1.4f, 0.12f);          // แท่นน้ำแข็งมีก้อนหิมะกลิ้ง z 5 - 14
            CrackedIceSlab(c, m, "Cracked_A1", 1.0f, 0.6f, 17.3f, 2.2f, 2.2f, 0.4f);        // แผ่นร้าว ช่องว่าง 2.2
            CrackedIceSlab(c, m, "Cracked_A2", -1.0f, 0.9f, 21.9f, 2.2f, 2.2f, 0.4f);       // แผ่นร้าว ช่องว่าง 2.4
            CrackedIceSlab(c, m, "Cracked_A3", 1.0f, 1.2f, 26.5f, 2.2f, 2.2f, 0.4f);        // แผ่นร้าว ช่องว่าง 2.4
            AddCheckpoint(c, "Checkpoint_1", 0f, 1.4f, 31.6f, 4f, m.Pillar, GlacierBottomY); // จุดเซฟ 1 z 29.6 - 33.6

            // B (precision): two narrow causeways, a wide slippery pad, a cracked slab, two icebergs in opposite phase.
            IcePad(c, m, "Causeway_B1", 0f, 1.4f, 38.6f, 1.2f, 6f, 0.10f, m.IceCap);        // ทางน้ำแข็งแคบ z 35.6 - 41.6
            IcePad(c, m, "Causeway_B2", 1.5f, 1.6f, 47.6f, 1.2f, 6f, 0.10f, m.IceCap);      // ทางแคบเยื้องข้าง กระโดดเฉียง 3.3 m
            IcePad(c, m, "Ice_B3", 0.6f, 1.9f, 55.0f, 2.4f, 4.0f, 0.10f, m.IceCap);      // แท่นลื่นกว้าง z 53 - 57
            CrackedIceSlab(c, m, "Cracked_B4", -0.4f, 2.2f, 61.0f, 2.2f, 2.2f, 0.4f);       // แผ่นร้าว ช่องว่าง 2.9
            IceFloe(c, m, "Floe_B1", 0f, 2.5f, 66.0f, 2.6f, 2.6f, 1.8f, 6f, 0f);           // ภูเขาน้ำแข็งลอยซ้ายขวา ±1.8
            IceFloe(c, m, "Floe_B2", 0f, 2.5f, 71.6f, 2.6f, 2.6f, 1.8f, 6f, 3f);           // ภูเขาน้ำแข็งลอย จังหวะตรงข้าม
            AddCheckpoint(c, "Checkpoint_2", 0f, 2.8f, 77.0f, 4f, m.Pillar, GlacierBottomY); // จุดเซฟ 2 z 75 - 79

            // C: faster snowball sheet, two cracked slabs (0.35 s), a narrow strip after a 3.3 m gap, the finish.
            SnowballLanePad(c, m, "Ice_C1", 2.8f, 81.0f, 6f, 5.5f, 1.2f, 0.10f);         // แท่นก้อนหิมะเร็วขึ้น z 81 - 87
            CrackedIceSlab(c, m, "Cracked_C2", 0f, 3.1f, 90.4f, 2f, 2f, 0.35f);             // แผ่นร้าว ช่องว่าง 2.4
            CrackedIceSlab(c, m, "Cracked_C3", 1.2f, 3.4f, 94.8f, 2f, 2f, 0.35f);           // แผ่นร้าว ช่องว่าง 2.4
            IcePad(c, m, "Ice_C4", 1.2f, 3.4f, 100.6f, 1.4f, 3f, 0.10f, m.IceCap);          // แถบน้ำแข็งแคบ ช่องว่าง 3.3
            AddFinish(c, 0f, 3.4f, 107.6f, 5f, 5f, m.Pillar, GlacierBottomY);               // แท่นเส้นชัย ช่องว่าง 3.0

            // Secret branch off checkpoint 2 toward -X: tiny slippery tops, 3.0 - 3.5 m gaps rising 0.4 m. Shard at the end.
            IcePad(c, m, "Secret_1", -6.1f, 3.2f, 76.2f, 1.2f, 1.2f, 0.12f, m.IceCap); // ทางลับ: แท่นน้ำแข็งจิ๋ว 1
            IcePad(c, m, "Secret_2", -10.3f, 3.6f, 77.9f, 1.1f, 1.1f, 0.12f, m.IceCap); // ทางลับ: แท่นน้ำแข็งจิ๋ว 2
            CrackedIceSlab(c, m, "Secret_3", -14.5f, 4.0f, 76.3f, 1.4f, 1.4f, 0.35f); // ทางลับ: แผ่นร้าวสุดท้าย
            AddShard(c, c.MapId, new Vector3(-14.5f, 5.1f, 76.3f), m.Shard, 0.4f, 0.8f); // ชาร์ดลับปลายทาง

            GlacierScenery(c, m, -15f, 125f, 6001); // ฉากรอบด่าน (seed 6001)
        }

        // ------------------------------------------------------------------ level 2: Avalanche slope

        private static void BuildGlacier2(Context c) // สร้างด่าน 2: เนินหิมะถล่ม
        {
            var m = new GlacierMats(); // เตรียม material
            PrepareGlacier(c, m); // ตั้งหมอกและค่าร่วม
            StartIsland(c, 6f, 6f, GlacierBottomY); // แท่นเริ่มต้น 6x6

            // A: an iceberg, cracked slabs, a snowball sheet, then checkpoint 1 at the foot of the ramp.
            IceFloe(c, m, "Floe_A1", 0f, 0.3f, 6.8f, 2.6f, 2.6f, 1.8f, 5f, 0f);            // ภูเขาน้ำแข็งลอย ±1.8
            CrackedIceSlab(c, m, "Cracked_A2", -1.0f, 0.6f, 11.8f, 2.2f, 2.2f, 0.4f);       // แผ่นร้าว ช่องว่าง 2.6
            CrackedIceSlab(c, m, "Cracked_A3", 1.0f, 0.9f, 16.3f, 2.2f, 2.2f, 0.4f);        // แผ่นร้าว ช่องว่าง 2.3
            IcePad(c, m, "Causeway_A4", 1.0f, 0.9f, 22.3f, 1.4f, 5f, 0.10f, m.IceCap);       // ทางน้ำแข็งแคบ z 19.8 - 24.8
            IceFloe(c, m, "Floe_A5", 0f, 1.0f, 28.0f, 2.4f, 2.4f, 1.8f, 5f, 2.5f);           // ภูเขาน้ำแข็งลอย ±1.8
            CrackedIceSlab(c, m, "Cracked_A6", -1.0f, 1.0f, 32.6f, 2.2f, 2.2f, 0.4f);       // แผ่นร้าว z 31.5 - 33.7
            SnowballLanePad(c, m, "Ice_A7", RampFootY, 36f, 5f, 5.5f, 1.6f, 0.10f);      // แท่นก้อนหิมะกลิ้ง z 36 - 41
            AddCheckpoint(c, "Checkpoint_1", 0f, RampFootY, RampFootZ - 2f, 4f, m.Pillar, GlacierBottomY); // จุดเซฟ 1 ที่ตีนทางลาด

            // B: the 15 degree avalanche ramp, five ball lanes (x -4 A .. 4 E). A ball stops at the first boulder
            // in its lane, so only the strip below a boulder is safe. Boulders zigzag: C, D, B, C, E, A.
            SnowRamp(c, m); // ทางลาดหิมะลื่น
            CoverBoulder(c, m, "Boulder_R1_C", 0f, 4.0f, "Rock_1_H", 0f); // หินกำบังแถว 1 เลน C
            CoverBoulder(c, m, "Boulder_R2_D", 2f, 9.0f, "Rock_1_I", 90f); // หินกำบังแถว 2 เลน D
            CoverBoulder(c, m, "Boulder_R3_B", -2f, 14.0f, "Rock_1_H", 180f); // หินกำบังแถว 3 เลน B
            CoverBoulder(c, m, "Boulder_R4_C", 0f, 19.0f, "Rock_1_I", 270f); // หินกำบังแถว 4 เลน C
            CoverBoulder(c, m, "Boulder_R5_E", 4f, 24.0f, "Rock_1_H", 90f); // หินกำบังแถว 5 เลน E
            CoverBoulder(c, m, "Boulder_R6_A", -4f, 29.0f, "Rock_1_I", 0f); // หินกำบังแถว 6 เลน A

            // One ball per lane on its own rhythm; a ball meeting a boulder rolls round it into the next lane.
            RampSnowball(c, m, "Avalanche_A", -4f, 6f, 4.6f, 0f); // ก้อนหิมะถล่มเลน A
            RampSnowball(c, m, "Avalanche_B", -2f, 5.5f, 5.2f, -2.3f); // ก้อนหิมะถล่มเลน B
            RampSnowball(c, m, "Avalanche_C", 0f, 6f, 5.5f, -4.1f); // ก้อนหิมะถล่มเลน C
            RampSnowball(c, m, "Avalanche_D", 2f, 6.5f, 4.2f, -1.2f); // ก้อนหิมะถล่มเลน D
            RampSnowball(c, m, "Avalanche_E", 4f, 5.5f, 4.9f, -5.6f); // ก้อนหิมะถล่มเลน E

            float topY = RampSurfaceY(RampLength); // ความสูงบนสุดของทางลาด
            float topZ = RampZ(RampLength); // ตำแหน่ง z บนสุดของทางลาด (65)
            Slab(c, "Ramp_Top", 0f, topY, topZ + 0.75f, RampWidth, 1.5f, c.In.PlatformMaterial, m.Pillar, GlacierBottomY); // ลานบนยอดทางลาด
            AddCheckpoint(c, "Checkpoint_2", 0f, topY, topZ + 3.5f, 4f, m.Pillar, GlacierBottomY);                       // จุดเซฟ 2 บนยอด

            // C: causeway, iceberg, two cracked slabs (0.35 s), a tiny very slippery pad, the finish deck and dais.
            IcePad(c, m, "Causeway_C1", 0f, topY, topZ + 10f, 1.4f, 5f, 0.10f, m.IceCap);   // ทางน้ำแข็งแคบ
            IceFloe(c, m, "Floe_C2", 0f, topY, topZ + 16f, 2.4f, 2.4f, 1.8f, 5f, 1.2f);    // ภูเขาน้ำแข็งลอย ±1.8
            CrackedIceSlab(c, m, "Cracked_C3", 0f, topY + 0.3f, topZ + 21f, 2f, 2f, 0.35f);   // แผ่นร้าว
            CrackedIceSlab(c, m, "Cracked_C4", 1.0f, topY + 0.6f, topZ + 25.4f, 2f, 2f, 0.35f); // แผ่นร้าว
            IcePad(c, m, "Ice_C5", 0f, topY + 0.6f, topZ + 30f, 2.5f, 2.5f, 0.08f, m.IceCap); // แท่นจิ๋วลื่นมาก
            AddFinish(c, 0f, topY + 0.6f, topZ + 39f, 9f, 10f, m.Pillar, GlacierBottomY, weatherDais: true); // เส้นชัยพร้อมแท่นสภาพอากาศ

            // Secret branch off checkpoint 2 toward +X: 3.3 - 3.4 m gaps rising 0.4 m. Shard at the end.
            CrackedIceSlab(c, m, "Secret_1", 6.1f, topY + 0.4f, topZ + 5.0f, 1.4f, 1.4f, 0.35f); // ทางลับ: แผ่นร้าว 1
            CrackedIceSlab(c, m, "Secret_2", 10.85f, topY + 0.8f, topZ + 6.8f, 1.3f, 1.3f, 0.35f); // ทางลับ: แผ่นร้าว 2
            IcePad(c, m, "Secret_3", 15.4f, topY + 1.2f, topZ + 5.0f, 1.2f, 1.2f, 0.12f, m.IceCap); // ทางลับ: แท่นน้ำแข็งจิ๋ว
            AddShard(c, c.MapId, new Vector3(15.4f, topY + 2.3f, topZ + 5.0f), m.Shard, 0.4f, 0.8f); // ชาร์ดลับปลายทาง

            GlacierScenery(c, m, -15f, 135f, 6002); // ฉากรอบด่าน (seed 6002)
        }

        // ------------------------------------------------------------------ obstacle builders

        /// <summary>A slippery pad: a normal pad with <paramref name="cap"/> on top and an <see cref="IceSurface"/>.</summary>
        private static GameObject IcePad(Context c, GlacierMats m, string name, float x, float topY, float z, float sizeX, float sizeZ, // สร้างแท่นน้ำแข็งลื่น (พารามิเตอร์ต่อบรรทัดถัดไป)
            float traction, Material cap) // สร้างแท่นน้ำแข็งลื่น
        {
            Material previous = c.PadCapMaterial; // จำฝาครอบเดิมไว้
            c.PadCapMaterial = cap; // ใช้ฝาน้ำแข็งชั่วคราว
            GameObject pad = Slab(c, name, x, topY, z, sizeX, sizeZ, c.In.PlatformMaterial, m.Pillar, GlacierBottomY); // สร้างแท่นปกติ
            c.PadCapMaterial = previous; // คืนฝาครอบเดิม
            var ice = pad.AddComponent<IceSurface>(); // ทำให้ลื่น
            SetFields(ice, ("traction", traction * IceGripScale)); // ตั้งความเกาะพื้น
            return pad; // ส่งแท่นกลับ
        }

        /// <summary>
        /// A cracked ice slab: slippery, with crack lines on top; gives way after being stepped on
        /// (<see cref="CollapsingPlatform"/>: shakes, falls into the water, comes back after 3 s).
        /// </summary>
        private static GameObject CrackedIceSlab(Context c, GlacierMats m, string name, float x, float topY, float z, float sizeX, float sizeZ, float standSeconds) // สร้างแผ่นน้ำแข็งร้าว
        {
            var root = new GameObject(name); // วัตถุหลักของแผ่น
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = new Vector3(x, topY, z); // วางที่ผิวบน

            var box = root.AddComponent<BoxCollider>(); // พื้นที่ยืนได้
            box.size = new Vector3(sizeX, CrackedIceThickness, sizeZ); // ขนาดพื้น
            box.center = new Vector3(0f, -CrackedIceThickness * 0.5f, 0f); // ให้ผิวบนอยู่ที่ topY

            var visual = new GameObject("Visual"); // ส่วนที่มองเห็น (สั่นและตก)
            visual.transform.SetParent(root.transform, false); // ติดกับแผ่น
            Material previous = c.PadCapMaterial; // จำฝาครอบเดิม
            c.PadCapMaterial = m.IceCap; // ใช้ฝาน้ำแข็ง
            GameObject island = GrassIsland(c, name + "_Island", x, topY, z, sizeX, sizeZ, topY - CrackedIceThickness, null, visual.transform); // โมเดลก้อนหิน
            c.PadCapMaterial = previous; // คืนฝาครอบเดิม
            if (island == null) // ถ้าไม่มีโมเดล
            {
                Prim(PrimitiveType.Cylinder, "Slab", visual.transform, new Vector3(0f, -CrackedIceThickness * 0.5f, 0f), // ใช้ทรงกระบอกแทนโมเดล
                    new Vector3(sizeX, CrackedIceThickness * 0.5f, sizeZ), m.IceCap); // ใช้ทรงกระบอกแทน
            }

            // Crack lines on top: a fixed pattern scaled to the slab.
            float[] angles = { 20f, 75f, 125f, 160f, 50f }; // มุมของแต่ละรอยร้าว
            float[] offsetX = { -0.25f, 0.2f, -0.05f, 0.3f, -0.3f }; // ตำแหน่ง x (สัดส่วนของขนาด)
            float[] offsetZ = { 0.15f, -0.2f, 0.3f, 0.0f, -0.3f }; // ตำแหน่ง z (สัดส่วนของขนาด)
            float[] lengths = { 0.8f, 0.6f, 0.9f, 0.5f, 0.7f }; // ความยาวรอยร้าว (สัดส่วน)
            float minSize = Mathf.Min(sizeX, sizeZ); // ด้านที่สั้นกว่า
            for (int i = 0; i < angles.Length; i++) // วาดทีละรอย
            {
                Prim(PrimitiveType.Cube, "Crack", visual.transform, new Vector3(offsetX[i] * sizeX, 0.06f, offsetZ[i] * sizeZ), // วาดรอยร้าวเป็นแท่งบาง
                    new Vector3(0.07f, 0.03f, lengths[i] * minSize), m.Crack, new Vector3(0f, angles[i], 0f)); // แท่งบางสีเข้ม
            }

            var ice = root.AddComponent<IceSurface>(); // ทำให้ลื่น
            SetFields(ice, ("traction", 0.25f * IceGripScale)); // ตั้งความเกาะพื้น
            var platform = root.AddComponent<CollapsingPlatform>(); // ทำให้แตกและตกได้
            SetFields(platform, // ตั้งค่าการแตกของแผ่น
                ("standSeconds", standSeconds), // ยืนได้นานเท่านี้ก่อนแตก
                ("requireContinuousStand", false), // แตะครั้งเดียวก็นับเวลา
                ("visual", visual.transform), // ส่วนที่สั่นและตก
                ("shakeAmplitude", 0.05f), // แรงสั่นเตือน
                ("fallSeconds", 0.4f), // เวลาที่ตก
                ("fallDistance", topY - GlacierWaterY + 1.5f), // ตกลงไปใต้น้ำ
                ("goneSeconds", 3f), // หายไป 3 วินาที
                ("returnSeconds", 1.2f)); // เวลาลอยกลับขึ้นมา
            return root; // ส่งแผ่นกลับ
        }

        /// <summary>
        /// A drifting iceberg sliding side to side (<see cref="PlatformMover"/>, <paramref name="driftX"/> each way)
        /// with a slippery top (<see cref="IceSurface"/>, which also carries the rider).
        /// </summary>
        private static GameObject IceFloe(Context c, GlacierMats m, string name, float x, float topY, float z, float sizeX, float sizeZ, // สร้างภูเขาน้ำแข็งลอย (พารามิเตอร์ต่อบรรทัดถัดไป)
            float driftX, float periodSeconds, float phaseSeconds) // สร้างภูเขาน้ำแข็งลอย
        {
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = new Vector3(x, topY, z); // วางที่ผิวบน

            var box = root.AddComponent<BoxCollider>(); // พื้นที่ยืนได้
            box.size = new Vector3(sizeX, FloeColliderThickness, sizeZ); // ขนาดพื้น
            box.center = new Vector3(0f, -FloeColliderThickness * 0.5f, 0f); // ให้ผิวบนอยู่ที่ topY

            var visual = new GameObject("Visual"); // ส่วนที่มองเห็น
            visual.transform.SetParent(root.transform, false); // ติดกับภูเขาน้ำแข็ง
            float bottomY = GlacierWaterY - 1f; // ก้นอยู่ใต้น้ำ 1 m
            Material previous = c.PadCapMaterial; // จำฝาครอบเดิม
            c.PadCapMaterial = null; // ไม่ใส่ฝาครอบ
            GameObject berg = GrassIsland(c, name + "_Berg", x, topY, z, sizeX, sizeZ, bottomY, m.IceCap, visual.transform); // โมเดลก้อนน้ำแข็ง
            c.PadCapMaterial = previous; // คืนฝาครอบเดิม
            if (berg == null) // ถ้าไม่มีโมเดล
            {
                float height = topY - bottomY; // ความสูงทั้งก้อน
                Prim(PrimitiveType.Cube, "Berg", visual.transform, new Vector3(0f, -height * 0.5f, 0f), new Vector3(sizeX, height, sizeZ), m.IceCap); // ใช้กล่องแทน
            }

            var ice = root.AddComponent<IceSurface>(); // ผิวลื่น
            SetFields(ice, ("traction", FloeTraction)); // ตั้งความเกาะพื้น
            var mover = root.AddComponent<PlatformMover>(); // ให้เลื่อนไปมา
            SetFields(mover, ("travel", new Vector3(driftX, 0f, 0f)), ("periodSeconds", periodSeconds), ("phaseSeconds", phaseSeconds)); // เลื่อนซ้ายขวาตามจังหวะ
            return root; // ส่งกลับ
        }

        // ---- the level 2 ramp

        private static float RampTan => Mathf.Tan(RampAngleDeg * Mathf.Deg2Rad); // ค่า tan ของมุมทางลาด

        /// <summary>Unit normal of the ramp surface (tilted back toward -Z).</summary>
        private static Vector3 RampNormal => Quaternion.Euler(-RampAngleDeg, 0f, 0f) * Vector3.up; // ทิศตั้งฉากกับผิวทางลาด

        /// <summary>Unit direction straight up the ramp surface (+Z and up).</summary>
        private static Vector3 RampUphill => Quaternion.Euler(-RampAngleDeg, 0f, 0f) * Vector3.forward; // ทิศขึ้นเนิน

        /// <summary>Height of the ramp surface at <paramref name="d"/> horizontal metres from the foot.</summary>
        private static float RampSurfaceY(float d) => RampFootY + d * RampTan; // ความสูงผิวทางลาดที่ระยะ d

        /// <summary>World z at <paramref name="d"/> horizontal metres from the foot.</summary>
        private static float RampZ(float d) => RampFootZ + d; // ตำแหน่ง z ที่ระยะ d

        /// <summary>
        /// The smooth snow ramp: one tilted box (collider + snow look) with a slippery <see cref="IceSurface"/>,
        /// over rock blocks down to the water (visual only).
        /// </summary>
        private static void SnowRamp(Context c, GlacierMats m) // สร้างทางลาดหิมะ
        {
            float slopeLength = RampLength / Mathf.Cos(RampAngleDeg * Mathf.Deg2Rad); // ความยาวตามแนวเอียง
            Vector3 topMiddle = new Vector3(0f, RampSurfaceY(RampLength * 0.5f), RampZ(RampLength * 0.5f)); // จุดกลางผิวบน
            Vector3 center = topMiddle - RampNormal * (RampThickness * 0.5f); // จุดกลางของแผ่น
            GameObject ramp = Prim(PrimitiveType.Cube, "SnowRamp", c.Course, center, new Vector3(RampWidth, RampThickness, slopeLength), // สร้างแผ่นทางลาดเอียง
                m.SnowCap, new Vector3(-RampAngleDeg, 0f, 0f), keepCollider: true); // แผ่นเอียงที่เดินได้
            ramp.GetComponent<MeshRenderer>().receiveShadows = true; // ให้รับเงา
            var ice = ramp.AddComponent<IceSurface>(); // ทำให้ลื่น
            SetFields(ice, ("traction", RampTraction)); // ตั้งความเกาะพื้น

            // Rock body: block tops sit 0.3 m under the surface at their downhill end, so no gap shows.
            int index = 0; // ลำดับก้อนหิน
            for (float d0 = 0f; d0 < RampLength - 0.01f; d0 += RampBodySegment) // ไล่ตามความยาวทางลาด
            {
                float segment = Mathf.Min(RampBodySegment, RampLength - d0); // ความยาวท่อนนี้
                GrassIsland(c, "SnowRamp_Body_" + (++index), 0f, RampSurfaceY(d0) - 0.3f, RampZ(d0 + segment * 0.5f), // ก้อนหินท่อนนี้ใต้ทางลาด
                    RampWidth - 0.6f, segment, GlacierBottomY); // ก้อนหินใต้ทางลาด
            }
        }

        /// <summary>
        /// A cover boulder on lane <paramref name="x"/> at <paramref name="d"/> metres from the foot: a solid box
        /// <see cref="BoulderClearHeight"/> above the uphill ground (cannot be jumped), a KayKit rock fitted to it and
        /// a snow cap. Snowballs stop at its uphill face; the player hides below it.
        /// </summary>
        private static void CoverBoulder(Context c, GlacierMats m, string name, float x, float d, string model, float yaw) // สร้างหินกำบัง
        {
            float bottom = RampSurfaceY(d - BoulderDepth * 0.5f) - BoulderSink; // ก้นหิน (จมใต้พื้นด้านล่าง)
            float top = RampSurfaceY(d + BoulderDepth * 0.5f) + BoulderClearHeight; // ยอดหิน (สูงเกินกระโดด)
            float height = top - bottom; // ความสูงหิน (3.38 m)
            float z = RampZ(d); // ตำแหน่ง z

            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = new Vector3(x, bottom, z); // วางที่ก้นหิน
            var box = root.AddComponent<BoxCollider>(); // ตัวกันชน
            box.size = new Vector3(BoulderWidth, height, BoulderDepth); // ขนาดตัวกันชน
            box.center = new Vector3(0f, height * 0.5f, 0f); // ยกขึ้นครึ่งหนึ่ง

            Vector3 size = new Vector3(BoulderWidth, height, BoulderDepth); // ขนาดโมเดลที่ต้องการ
            if (FitModel(model, new Vector3(x, bottom, z), size, yaw, m.Boulder, root.transform) == null) // ใส่โมเดลหิน
                Prim(PrimitiveType.Cube, "Rock", root.transform, new Vector3(0f, height * 0.5f, 0f), size, m.Boulder); // ไม่มีโมเดล ใช้กล่องแทน
            Prim(PrimitiveType.Sphere, "SnowCap", root.transform, new Vector3(0f, height - 0.1f, 0f), // ใส่หิมะบนยอดหิน
                new Vector3(BoulderWidth * 0.8f, 0.5f, BoulderDepth * 0.8f), m.SnowCap); // หิมะบนยอด
        }

        /// <summary>
        /// Places a KayKit model (visual only) stretched to fill <paramref name="size"/> standing on
        /// <paramref name="bottomCenter"/>. <paramref name="yaw"/> must be a multiple of 90. Null when the model is missing.
        /// </summary>
        private static GameObject FitModel(string model, Vector3 bottomCenter, Vector3 size, float yaw, Material material, Transform parent) // วางโมเดลให้พอดีกล่อง
        {
            GameObject go = PlaceModel(model, bottomCenter, new Vector3(0f, yaw, 0f), Vector3.one, material, parent); // วางโมเดลขนาดเดิม
            if (go == null) return null; // ไม่มีโมเดล
            Bounds b = RendererBounds(go); // ขอบเขตโมเดล
            if (b.size.x < 0.01f || b.size.y < 0.01f || b.size.z < 0.01f) return go; // โมเดลแบนเกิน ไม่ยืด

            int quarter = ((Mathf.RoundToInt(yaw / 90f) % 4) + 4) % 4; // หมุนกี่ครั้งละ 90 องศา
            float sx = size.x / b.size.x, sy = size.y / b.size.y, sz = size.z / b.size.z; // ตัวคูณยืดแต่ละแกน
            go.transform.localScale = quarter % 2 == 1 ? new Vector3(sz, sy, sx) : new Vector3(sx, sy, sz); // หมุน 90/270 สลับแกน x กับ z
            b = RendererBounds(go); // วัดขอบเขตใหม่
            go.transform.position += new Vector3(bottomCenter.x - b.center.x, bottomCenter.y - b.min.y, bottomCenter.z - b.center.z); // เลื่อนให้ตรงตำแหน่ง
            return go; // ส่งโมเดลกลับ
        }

        /// <summary>
        /// An avalanche ball in lane <paramref name="x"/>: appears near the top, rolls down the slope and ends at the
        /// first boulder in its lane (run-time sweep, see <see cref="RollingHazard"/>) or at the foot; then restarts.
        /// </summary>
        private static void RampSnowball(Context c, GlacierMats m, string name, float x, float speed, float restartDelay, float phase) // สร้างก้อนหิมะถล่มบนทางลาด
        {
            Vector3 surfacePoint = new Vector3(x, RampSurfaceY(RampSpawnD), RampZ(RampSpawnD)); // จุดบนผิวที่เกิด
            Vector3 start = surfacePoint + RampNormal * (AvalancheRadius + BallLift); // ยกจุดศูนย์กลางขึ้นจากผิว
            float slopeDistance = (RampSpawnD - RampBallEndD) / Mathf.Cos(RampAngleDeg * Mathf.Deg2Rad); // ระยะกลิ้งตามแนวเอียง
            GameObject ball = Snowball(c, m, name, start, -RampUphill * slopeDistance, RampNormal, AvalancheRadius, AvalancheHitRadius, // สร้างก้อนหิมะกลิ้งลงทางลาด
                speed, restartDelay, phase, true); // สร้างก้อนหิมะที่หยุดเมื่อเจอสิ่งกีดขวาง
            SetFields(ball.GetComponent<RollingHazard>(), // ตั้งค่าการกลิ้งอ้อมหิน
                ("deflectAtBlockers", true), // เจอหินแล้วกลิ้งอ้อม
                ("deflectAxis", Vector3.right), // อ้อมไปทางแกน x
                ("deflectPreferSign", x < 0f ? 1f : -1f), // เลนนอกอ้อมเข้าหากลาง
                ("deflectLimit", RampWidth * 0.5f - AvalancheRadius), // ไม่ให้ตกขอบทางลาด
                ("groundNormal", RampNormal)); // พื้นคือผิวทางลาด
        }

        /// <summary>
        /// A narrow ice pad (<see cref="LanePadWidth"/> wide, on x 0) from <paramref name="zStart"/> along
        /// <paramref name="length"/>, with a snowball lane every <see cref="LaneSpacing"/>, chutes alternating sides.
        /// </summary>
        private static void SnowballLanePad(Context c, GlacierMats m, string name, float topY, float zStart, float length, // สร้างแท่นที่มีเลนก้อนหิมะ (พารามิเตอร์ต่อบรรทัดถัดไป)
            float speed, float restartDelay, float traction) // สร้างแท่นน้ำแข็งที่มีเลนก้อนหิมะ
        {
            IcePad(c, m, name, 0f, topY, zStart + length * 0.5f, LanePadWidth, length, traction, m.IceCap); // แท่นน้ำแข็ง
            float inner = LanePadWidth * 0.5f - 0.6f; // ปลายเส้นทางห่างขอบแท่น 0.6 m
            int lane = 0; // ลำดับเลน
            for (float z = zStart + 1f; z <= zStart + length - 0.9f; z += LaneSpacing, lane++) // เลนทุก ๆ 2 m
            {
                float side = lane % 2 == 0 ? -1f : 1f; // สลับฝั่งรางทุกเลน
                SweepSnowball(c, m, name + "_Lane" + lane, topY, z, side * inner, -side * inner, speed, restartDelay, -lane * 0.75f); // ก้อนหิมะเลนนี้ (เหลื่อมเวลากัน)
            }
        }

        /// <summary>
        /// A one-way snowball: from the top of a snowy chute on the <paramref name="fromX"/> side, across the pad at
        /// <paramref name="z"/>, off the far edge into the water (puff), then the next one starts.
        /// </summary>
        private static void SweepSnowball(Context c, GlacierMats m, string name, float surfaceY, float z, float fromX, float toX, // สร้างก้อนหิมะกลิ้งข้ามแท่น (พารามิเตอร์ต่อบรรทัดถัดไป)
            float speed, float restartDelay, float phase) // สร้างก้อนหิมะกลิ้งข้ามแท่น
        {
            float dir = Mathf.Sign(toX - fromX); // ทิศที่กลิ้ง (+1 หรือ -1)
            float edgeFrom = fromX - dir * 0.6f; // ขอบแท่นฝั่งเริ่ม
            float edgeTo = toX + dir * 0.6f; // ขอบแท่นฝั่งปลาย
            float rest = SnowballRadius + BallLift; // ความสูงจุดศูนย์กลางเหนือพื้น

            // The chute: a tilted snow slab from the pad edge up and out, on a rock post.
            float angle = Mathf.Atan2(ChuteRise, ChuteRun) * Mathf.Rad2Deg; // มุมเอียงของราง
            float slabLength = Mathf.Sqrt(ChuteRise * ChuteRise + ChuteRun * ChuteRun); // ความยาวรางตามแนวเอียง
            Quaternion tilt = Quaternion.Euler(0f, 0f, -dir * angle); // การหมุนของราง
            Vector3 normal = tilt * Vector3.up; // ทิศตั้งฉากกับผิวราง
            Vector3 topMiddle = new Vector3(edgeFrom - dir * ChuteRun * 0.5f, surfaceY + ChuteRise * 0.5f, z); // จุดกลางผิวราง
            Prim(PrimitiveType.Cube, name + "_Chute", c.Course, topMiddle - normal * (ChuteThickness * 0.5f), // สร้างรางหิมะเอียง
                new Vector3(slabLength, ChuteThickness, ChuteWidth), m.SnowCap, new Vector3(0f, 0f, -dir * angle), keepCollider: true); // แผ่นรางหิมะ
            float postX = edgeFrom - dir * (ChuteRun - 0.5f); // ตำแหน่งเสาค้ำราง
            float postTop = surfaceY + ChuteRise - 0.4f; // ยอดเสาค้ำ
            Prim(PrimitiveType.Cube, name + "_ChutePost", c.Course, new Vector3(postX, (postTop + GlacierWaterY - 1f) * 0.5f, z), // สร้างเสาค้ำราง
                new Vector3(0.9f, postTop - (GlacierWaterY - 1f), ChuteWidth * 0.8f), m.Pillar); // เสาหินค้ำราง

            // Path: chute top -> pad edge -> across -> just past the far edge -> into the water.
            Vector3 start = new Vector3(edgeFrom - dir * (ChuteRun - 0.3f), surfaceY + ChuteRise * ((ChuteRun - 0.3f) / ChuteRun), z) + normal * rest; // จุดเริ่มบนราง
            Vector3 atEdge = new Vector3(edgeFrom, surfaceY + rest, z); // ถึงขอบแท่น
            Vector3 farEdge = new Vector3(edgeTo + dir * 0.4f, surfaceY + rest, z); // เลยขอบฝั่งตรงข้าม
            Vector3 inWater = new Vector3(edgeTo + dir * 1.6f, GlacierWaterY + 0.2f, z); // ตกลงน้ำ
            GameObject ball = Snowball(c, m, name, start, inWater - start, Vector3.up, SnowballRadius, SnowballHitRadius, // สร้างก้อนหิมะตามเส้นทาง
                speed, restartDelay, phase, false); // สร้างก้อนหิมะ
            SetFields(ball.GetComponent<RollingHazard>(), // ตั้งเส้นทางของก้อนหิมะ
                ("waypoints", new[] { atEdge - start, farEdge - start, inWater - start }), // จุดผ่านตามเส้นทาง
                ("groundNormal", Vector3.up)); // พื้นเรียบแนวนอน
        }

        /// <summary>
        /// A rolling snowball (<see cref="RollingHazard"/> + trigger <see cref="KillVolume"/>) from <paramref name="start"/>
        /// along <paramref name="travel"/>, then pauses and restarts. With <paramref name="stopAtBlockers"/> it ends at the
        /// first solid collider in the way. A snow puff marks where it appears and ends.
        /// </summary>
        private static GameObject Snowball(Context c, GlacierMats m, string name, Vector3 start, Vector3 travel, Vector3 groundNormal, // สร้างก้อนหิมะกลิ้ง (พารามิเตอร์ต่อบรรทัดถัดไป)
            float radius, float hitRadius, float speed, float restartDelay, float phase, bool stopAtBlockers) // สร้างก้อนหิมะกลิ้ง
        {
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = start; // วางที่จุดเริ่ม

            var hit = root.AddComponent<SphereCollider>(); // พื้นที่ชน
            hit.isTrigger = true; // ชนแบบ trigger
            hit.radius = hitRadius; // รัศมีชน
            c.Result.Hazards.Add(root.AddComponent<KillVolume>()); // โดนแล้วตาย

            var spin = new GameObject("Spin"); // ส่วนที่หมุนตอนกลิ้ง
            spin.transform.SetParent(root.transform, false); // ติดกับลูกบอล
            MeshyPropBaker.PropMesh snow = MeshyPropBaker.BakeProp("Glacier", "Snowball", MeshyPropBaker.ZUp); // โมเดลก้อนหิมะจาก Meshy
            if (snow != null) // มีโมเดล
            {
                MeshyPropBaker.PlaceProp(snow, "Ball", spin.transform, Vector3.down * radius, Vector3.one * (radius * 2f)); // วางโมเดลขนาดพอดี
            }
            else // ไม่มีโมเดล ใช้ทรงกลมขาวกับจุดสีเข้ม
            {
                Prim(PrimitiveType.Sphere, "Ball", spin.transform, Vector3.zero, Vector3.one * (radius * 2f), m.Snowball); // ลูกบอลขาว
                float k = radius / 0.65f; // ตัวคูณขนาดจุด
                Prim(PrimitiveType.Cylinder, "Fleck", spin.transform, new Vector3(0f, 0.65f, 0.1f) * k, new Vector3(0.22f, 0.02f, 0.22f) * k, m.Crack); // จุดที่ 1
                Prim(PrimitiveType.Cylinder, "Fleck", spin.transform, new Vector3(0.45f, -0.3f, 0.3f) * k, new Vector3(0.18f, 0.02f, 0.18f) * k, m.Crack, new Vector3(0f, 0f, -60f)); // จุดที่ 2
                Prim(PrimitiveType.Cylinder, "Fleck", spin.transform, new Vector3(-0.4f, 0.1f, -0.4f) * k, new Vector3(0.18f, 0.02f, 0.18f) * k, m.Crack, new Vector3(30f, 0f, 70f)); // จุดที่ 3
            }

            Transform puff = SnowPuff(c, m, name + "_Puff", start, radius); // ฝุ่นหิมะตอนเกิด/หาย

            Vector3 axis = Vector3.Cross(groundNormal, travel.normalized); // แกนหมุนแบบกลิ้งไม่ไถล
            if (axis.sqrMagnitude < 0.0001f) axis = Vector3.right; // กันแกนเป็นศูนย์

            var roll = root.AddComponent<RollingHazard>(); // ตัวควบคุมการกลิ้ง
            SetFields(roll, // ตั้งค่าตัวควบคุมการกลิ้ง
                ("travel", travel), // ระยะทางที่กลิ้ง
                ("speed", speed), // ความเร็ว
                ("restartDelaySeconds", restartDelay), // พักก่อนเริ่มใหม่
                ("phaseSeconds", phase), // เหลื่อมเวลาเริ่ม
                ("spinVisual", spin.transform), // ส่วนที่หมุน
                ("spinAxis", axis.normalized), // แกนหมุน
                ("rollRadius", radius), // รัศมีสำหรับคำนวณการหมุน
                ("stopAtBlockers", stopAtBlockers), // หยุดเมื่อเจอสิ่งกีดขวางไหม
                ("blockerProbeRadius", radius - BallProbeInset), // รัศมีตรวจสิ่งกีดขวาง
                ("blockerGap", BallBlockerGap), // หยุดห่างสิ่งกีดขวางเท่านี้
                ("burstVisual", puff), // ฝุ่นหิมะ
                ("burstSeconds", SnowPuffSeconds), // เวลาแสดงฝุ่น
                ("burstAtStart", true)); // แสดงฝุ่นตอนเกิดด้วย
            return root; // ส่งกลับ
        }

        /// <summary>A small cluster of white spheres used as the snowball's puff; RollingHazard moves and scales it.</summary>
        private static Transform SnowPuff(Context c, GlacierMats m, string name, Vector3 position, float radius) // สร้างฝุ่นหิมะ
        {
            var root = new GameObject(name); // วัตถุหลักของฝุ่น
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = position; // วางที่ตำแหน่งที่ให้
            Vector3[] offsets = // ตำแหน่งก้อนฝุ่นแต่ละก้อน
            {
                Vector3.zero, new Vector3(0.6f, 0.15f, 0f), new Vector3(-0.6f, 0.1f, 0.1f), // ตำแหน่งก้อนฝุ่น 1-3
                new Vector3(0.1f, 0.25f, 0.6f), new Vector3(-0.1f, 0.05f, -0.6f), // ตำแหน่งก้อนฝุ่น 4-5
            };
            float[] sizes = { 1.2f, 0.75f, 0.7f, 0.75f, 0.65f }; // ขนาดก้อนฝุ่นแต่ละก้อน
            for (int i = 0; i < offsets.Length; i++) // สร้างทีละก้อน
            {
                Prim(PrimitiveType.Sphere, "Puff", root.transform, offsets[i] * radius, Vector3.one * (sizes[i] * radius), m.SnowCap); // ทรงกลมขาว
            }
            return root.transform; // ส่งกลับ
        }

        // ------------------------------------------------------------------ scenery

        /// <summary>
        /// Snowy banks, cliffs, peaks, pines and floating ice chunks (visual only, no shadows).
        /// Deterministic for a given <paramref name="seed"/>.
        /// </summary>
        private static void GlacierScenery(Context c, GlacierMats m, float zMin, float zMax, int seed) // สร้างฉากรอบด่านธารน้ำแข็ง
        {
            var rng = new System.Random(seed); // สุ่มแบบได้ผลเดิมทุกครั้ง
            string[] pines = { "Tree_4_A", "Tree_4_B", "Tree_4_C", "Tree_5_B" }; // โมเดลต้นสน
            string[] cliffs = { "Rock_1_J", "Rock_1_K", "Rock_1_L", "Rock_1_M" }; // โมเดลหน้าผา
            string[] peaks = { "Rock_4_D", "Rock_4_H", "Rock_4_C", "Rock_4_G" }; // โมเดลยอดเขาแหลม

            for (float z = zMin; z <= zMax; z += 16f) // ทุก 16 m ตามเส้นทาง
            {
                for (int s = 0; s < 2; s++) // ฝั่งซ้ายและขวา
                {
                    float side = s == 0 ? -1f : 1f; // -1 ซ้าย, +1 ขวา

                    // Snowy bank: inner edge at |x| >= 21, clear of the secret branches.
                    float sizeX = 14f + (float)rng.NextDouble() * 8f; // ความกว้างตลิ่ง
                    float sizeZ = 14f + (float)rng.NextDouble() * 4f; // ความยาวตลิ่ง
                    float topY = 0.5f + (float)rng.NextDouble() * 4.0f; // ความสูงตลิ่ง
                    float cx = side * (21f + sizeX * 0.5f + (float)rng.NextDouble() * 4f); // ตำแหน่ง x ของตลิ่ง
                    float cz = z + (float)rng.NextDouble() * 4f; // ตำแหน่ง z ของตลิ่ง
                    GrassIsland(c, "Bank_" + (side < 0f ? "L_" : "R_") + z, cx, topY, cz, sizeX, sizeZ, GlacierWaterY - 1f, m.PadRock, c.Scenery); // ตลิ่งหิมะ

                    int pineCount = 2 + rng.Next(2); // จำนวนต้นสน 2-3 ต้น
                    for (int i = 0; i < pineCount; i++) // วางต้นสนบนตลิ่ง
                    {
                        PlaceModel(pines[rng.Next(pines.Length)], // วางต้นสนแบบสุ่ม
                            new Vector3(cx + ((float)rng.NextDouble() - 0.5f) * sizeX * 0.7f, topY, cz + ((float)rng.NextDouble() - 0.5f) * sizeZ * 0.7f), // ตำแหน่งสุ่มบนตลิ่ง
                            new Vector3(0f, (float)rng.NextDouble() * 360f, 0f), Vector3.one * (1.5f + (float)rng.NextDouble() * 0.9f), m.Pine, c.Scenery); // ต้นสนสุ่มตำแหน่ง มุม ขนาด
                    }

                    // A cliff face and a sharp peak behind.
                    PlaceModel(cliffs[rng.Next(cliffs.Length)], // วางหน้าผาแบบสุ่ม
                        new Vector3(side * (36f + (float)rng.NextDouble() * 6f), GlacierWaterY - 2f, z + (float)rng.NextDouble() * 6f), // ตำแหน่งหน้าผาไกลออกไป
                        new Vector3(0f, (float)rng.NextDouble() * 360f, 0f), Vector3.one * (4.5f + (float)rng.NextDouble() * 1.5f), m.SnowRock, c.Scenery); // หน้าผาหิน
                    PlaceModel(peaks[rng.Next(peaks.Length)], // วางยอดเขาแบบสุ่ม
                        new Vector3(side * (48f + (float)rng.NextDouble() * 14f), GlacierWaterY - 2f, z + (float)rng.NextDouble() * 10f), // ตำแหน่งยอดเขาไกลกว่าหน้าผา
                        new Vector3(0f, (float)rng.NextDouble() * 360f, 0f), new Vector3(7f, 6f + (float)rng.NextDouble() * 3f, 7f), m.SnowRock, c.Scenery); // ยอดเขาแหลมด้านหลัง
                }
            }

            // Floating ice chunks on the water, away from the course line.
            for (int i = 0; i < 26; i++) // ก้อนน้ำแข็งลอย 26 ก้อน
            {
                float side = rng.Next(2) == 0 ? -1f : 1f; // สุ่มฝั่ง
                float x = side * (5f + (float)rng.NextDouble() * 24f); // ตำแหน่ง x ห่างเส้นทาง
                float z = zMin + (float)rng.NextDouble() * (zMax - zMin); // ตำแหน่ง z
                float radius = 1.0f + (float)rng.NextDouble() * 2.2f; // ขนาดก้อน
                Prim(PrimitiveType.Cylinder, "IceChunk", c.Scenery, new Vector3(x, GlacierWaterY + 0.02f, z), // สร้างก้อนน้ำแข็งลอยบนน้ำ
                    new Vector3(radius * 2f, 0.18f, radius * 1.6f), m.IceCap, // ขนาดและ material ของก้อนน้ำแข็ง
                    new Vector3(((float)rng.NextDouble() - 0.5f) * 8f, (float)rng.NextDouble() * 180f, ((float)rng.NextDouble() - 0.5f) * 8f)); // แผ่นน้ำแข็งเอียงเล็กน้อย
            }
        }
    }
}
#endif
```

</details>

<details>
<summary><b>MapLevelBuilder.Rainforest.cs</b> (881 บรรทัด)</summary>

```csharp
#if UNITY_EDITOR
using System; // namespace ระบบพื้นฐาน
using UnityEditor; // API ฝั่ง Editor (AssetDatabase ฯลฯ)
using UnityEngine; // API หลักของ Unity
using WeatherForSale.Obby; // ใช้ component สิ่งกีดขวางของ obby

namespace WeatherForSale.EditorTools // กลุ่มเครื่องมือ Editor
{
    /// <summary>
    /// ด่านป่าฝน (story 004): ด่าน 1 "Mushroom Path" (ทางเห็ดเด้ง: เห็ดเฉพาะช่วงแรก แล้วใบไม้ยักษ์ห้อย แล้วหินมอสแคบและหินลอยขึ้นลง)
    /// และด่าน 2 "Logs and Vines" (ท่อนไม้กับเถาวัลย์). เส้นทางวิ่งตาม +Z จากแท่นเริ่มที่จุดกำเนิด.
    /// Rainbell และเถาวัลย์ห้อยลงจากเรือนยอด (ไม่มีลำต้นบนเส้นทาง). ทุกช่วงผสมกลไกสองอย่างขึ้นไป, แท่นปลอดภัยเล็ก
    /// และ checkpoint อยู่หลังส่วนที่ยากที่สุดของแต่ละช่วง.
    /// ระยะกระโดด (moveSpeed 6, jumpSpeed 9, gravity 25, ลอย 0.72 วินาที): ราบ ~4.3 m, ขึ้น 0.5 m ~3.9 m,
    /// ขึ้น 0.85 m ~3.6 m, ลง 1.2 m ~5 m. ช่องทางหลัก 1.9 - 2.9 m, ขึ้นไม่เกิน 0.85 m ยกเว้นจากเห็ดเด้ง
    /// (ดีด 15 m/s: สูงสุด 4.5 m, ลอย 1.2 วินาที, ไปข้างหน้า ~5.7 m). ทางลับไป Shard แท่นเล็กกว่าและช่อง 2.6 - 3.3 m จึงยากกว่า.
    /// </summary>
    internal static partial class MapLevelBuilder // ตัวสร้างด่าน (ส่วนป่าฝน)
    {
        // ---- ค่าจัดวางด่าน (เมตร / วินาที); ค่าตอนเล่นอยู่ใน field ของ component สิ่งกีดขวาง

        /// <summary>ผิวน้ำ (บนสุดของแผ่นตาย). เห็ดลอยเหนือมัน 1.5 - 3 m.</summary>
        private const float RiverTopY = -2.5f; // ความสูงผิวแม่น้ำ

        /// <summary>ความกว้างโมเดลหัว Rainbell ที่แกว่ง (ทรงกลมโดนคือ BellHitRadius).</summary>
        private const float RainbellHeadWidth = 1.15f; // ขนาดหัว Rainbell
        /// <summary>ความกว้างต้น Rainbell ที่ขึ้นริมตลิ่ง (ตกแต่งเท่านั้น).</summary>
        private const float RainbellPlantWidth = 1.8f; // ขนาดต้น Rainbell ริมตลิ่ง

        // ---- Rainbell ที่แกว่ง (แกว่งซ้ายขวาขวางทางทั้งหมด)
        /// <summary>ความยาวก้านจากจุดหมุนถึงดอก.</summary>
        private const float BellStemLength = 3.5f; // ความยาวก้านดอก
        /// <summary>ศูนย์กลางทรงกลมโดนอยู่ต่ำกว่าจุดกำเนิดดอกเท่านี้ (หัว Meshy ห้อยต่ำ).</summary>
        private const float BellHitDrop = 0.1f; // ระยะเลื่อนลงของทรงกลมโดน
        /// <summary>ความสูงศูนย์กลางทรงกลมโดนเหนือพื้นที่เฝ้า: คลุม 0.18 - 1.42 m, Sam สูง 1.4 m.</summary>
        private const float BellHitHeightOverFloor = 0.8f; // ความสูงทรงกลมโดนเหนือพื้น
        /// <summary>มุมแกว่งด่าน 1: 45 องศา กวาดข้างละ 2.5 m.</summary>
        private const float BellSwingDegrees = 45f; // มุมแกว่งด่าน 1
        /// <summary>ด่าน 1 ดอกที่ขวางการลอยจากเห็ดเด้งแรก (ผ่านกลางทุก 1.1 วินาที).</summary>
        private const float BounceBellPeriod = 2.2f; // คาบแกว่งดอกช่วงใบไม้
        /// <summary>ด่าน 1 ดอกเหนือหินช่วง C2 (ผ่านกลางทุก 1.2 วินาที).</summary>
        private const float CapBellPeriod = 2.4f; // คาบแกว่งดอกช่วงหิน
        /// <summary>ด่าน 1 ดอกขวางการกระโดดสุดท้ายเข้าเส้นชัย (ผ่านกลางทุก 1.0 วินาที).</summary>
        private const float FinishBellPeriod = 2.0f; // คาบแกว่งดอกก่อนเส้นชัย
        /// <summary>มุมแกว่งด่าน 2: 40 องศา กวาดข้างละ 2.25 m.</summary>
        private const float LogsLevelBellSwingDegrees = 40f; // มุมแกว่งด่าน 2
        /// <summary>ด่าน 2 ดอกเหนือท่อนไม้ที่สาม (ผ่านกลางทุก 1.5 วินาที).</summary>
        private const float LogBellPeriod = 5.0f; // คาบแกว่งดอกช่วงท่อนไม้ (ช้าลง)
        /// <summary>ด่าน 2 ดอกขวางการปีนระหว่างกิ่ง 4 กับ 5 (ผ่านกลางทุก 1.2 วินาที).</summary>
        private const float ClimbBellPeriod = 2.4f; // คาบแกว่งดอกช่วงปีน
        /// <summary>ด่าน 2 ความสูงจุดโดนของดอกช่วงปีนเหนือกิ่งก่อนหน้า (ขวางวิถีกระโดด).</summary>
        private const float ClimbBellHeightOverBranch = 1.2f; // ความสูงดอกเหนือกิ่ง

        // ---- ด่าน 1 ช่วง B: ใบไม้ยักษ์ห้อย (x, top, z); ยุบลงเมื่อยืน
        private static readonly (float x, float top, float z)[] LeafSteps = // ตำแหน่งใบไม้แต่ละใบ
        {
            (0f, 5.0f, 43.4f), (1.3f, 5.5f, 47.8f), (-1.3f, 6.0f, 52.2f), (0.6f, 6.4f, 56.6f), // ใบ 1-4
        };
        private const float LeafSize = 2.6f; // ความกว้างใบ (เดินได้ 2.2 m)
        private const float LeafSinkSpeed = 0.9f; // ความเร็วยุบตอนยืน (m/s)
        private const float LeafRiseSpeed = 1.2f; // ความเร็วเด้งกลับ (m/s)
        private const float LeafMaxDroop = 1.6f; // ยุบลึกสุด (เมตร)

        // ---- ด่าน 1 ช่วง C: หินมอสแคบ (x, top, z) แล้วหินลอยขึ้นไปเส้นชัย
        private static readonly (float x, float top, float z)[] StoneSteps = // ตำแหน่งหินแต่ละก้อน
        {
            (1.4f, 7.0f, 67.0f), (-0.6f, 7.3f, 70.8f), (1.2f, 7.6f, 74.6f), (-0.4f, 7.9f, 78.4f), (1.0f, 8.2f, 82.6f), // หิน 1-5
        };
        private const float StoneSize = 1.8f; // ขนาดหิน
        private const float ElevatorSize = 2.2f; // ขนาดหินลอย
        private const float ElevatorMidTop = 9.2f; // ความสูงกลางของหินลอย (ขึ้นลง 7.8 - 10.6, เส้นชัย 10.2)
        private const float ElevatorTravel = 1.4f; // ระยะขึ้นลงของหินลอย
        private const float ElevatorPeriod = 4.4f; // คาบขึ้นลงของหินลอย

        /// <summary>ทางลับด่าน 1: ขนาดใบไม้/หิน (เดินได้ 1.4 m).</summary>
        private const float SecretLeafSize = 1.8f; // ขนาดใบทางลับ
        /// <summary>ทางลับด่าน 1: ระยะขึ้นลงของหินมอสจากกึ่งกลาง.</summary>
        private const float SecretStoneTravel = 0.6f; // ระยะขึ้นลงหินทางลับ
        /// <summary>ทางลับด่าน 1: เวลาขึ้นลงหนึ่งรอบของหินมอส.</summary>
        private const float SecretStonePeriod = 3.2f; // คาบหินทางลับ

        // ---- ด่าน 2 เถาวัลย์ต่อกันสามเส้น ไม่มีที่ลงระหว่างกัน. เส้นติดกันแกว่งสวนกัน (ห่างครึ่งคาบ)
        // ปลายสุดของเส้นหนึ่งพบปลายใกล้ของเส้นถัดไปห่าง 2.4 m: กระโดดในช่วง ~0.6 วินาทีสุดท้ายก่อนนั้น
        private const float VineLength = 6.0f; // ความยาวเชือก (แกว่งไปข้างละ 3.18 m)
        private const float VineSwingDegrees = 32f; // มุมแกว่งเถาวัลย์
        private const float VinePeriod = 3.6f; // คาบแกว่งไปกลับ (เท่ากันทั้งสามเส้น)
        private const float VineExtremeTopY = 0.7f; // ความสูงที่เหยียบตอนปลายแกว่ง (ตรงกลางต่ำลง 0.9 m)

        // ---- ด่าน 2 ปีนต้นไม้: เจ็ดกิ่งบนต้นแยกกัน ซิกแซกซ้ายขวา
        private const int ClimbBranches = 7; // จำนวนกิ่งปีน
        private const float ClimbRise = 0.85f; // แต่ละกิ่งสูงกว่าก่อนหน้าเท่านี้
        private const float ClimbStartZ = 60.4f; // กิ่งแรก (Checkpoint_2 จบที่ z 58.4)
        private const float ClimbSpacingZ = 2.3f; // ระยะห่างกิ่งตามแกน Z
        private const int ClimbBellBranch = 3; // Rainbell แกว่งระหว่างกิ่งนี้ (index) กับกิ่งถัดไป
        private const float ClimbBellSpacingZ = 3.0f; // ช่องกว้างขึ้นตรงนั้น ให้คนรอบนกิ่งพ้นดอก
        private const float ClimbBranchWidth = 0.9f; // ความกว้างกิ่ง (collider ลึก 0.72 m ต้องลงแม่น)
        private const float ClimbBranchX = 1.3f; // กึ่งกลางกิ่ง ซ้ายหรือขวาของเส้นทาง
        private const float ClimbTrunkX = 3.3f; // ลำต้น อยู่นอกเส้นทาง
        private const float ClimbCrownWidth = 3.4f; // ความกว้างพุ่มบนยอดต้นปีน

        /// <summary>กิ่งปีนที่ผุ (หักหลังยืนนาน RottenBranchStandSeconds).</summary>
        private static readonly bool[] ClimbRotten = { false, true, true, false, true, true, false }; // กิ่งไหนผุ

        /// <summary>
        /// ด่าน 2 เลนท่อนไม้เปิด: ท่อนไม้ขวางแม่น้ำที่ลอยไปมาด้านข้าง (PlatformMover) ด้วยความเร็วและทิศต่างกัน
        /// ขณะกลิ้ง (RollingSurface ดันผู้ขี่ตาม Z). driftX / driftPeriod คือการแกว่งข้าง; roll* คือแรงดันผิว.
        /// </summary>
        private static readonly (float z, float driftX, float driftPeriod, float driftPhase, float rollPeak, float rollPeriod, float rollPhase)[] RainforestLogLane = // ค่าท่อนไม้แต่ละท่อน
        {
            (5.6f, 2.0f, 4.4f, 0.0f, 2.0f, 3.4f, 0.0f), // ท่อน 1
            (8.9f, 2.4f, 3.6f, 1.8f, 2.4f, 3.0f, 1.5f), // ท่อน 2
            (12.2f, 1.8f, 5.2f, 0.7f, 2.6f, 2.8f, 0.4f), // ท่อน 3 (Rainbell แกว่งเหนือท่อนนี้)
            (15.5f, 2.6f, 4.0f, 2.0f, 2.2f, 3.6f, 2.2f), // ท่อน 4
            (18.8f, 2.2f, 3.2f, 0.4f, 2.8f, 2.6f, 1.0f), // ท่อน 5
        };

        // ตลิ่งหญ้าสองข้างแม่น้ำ ใต้ต้นไม้และหน้าผาฉาก (ตกแต่งเท่านั้น)
        private const float BankInnerX = 16.5f; // ขอบในของตลิ่ง (พ้นทางลับที่ถึง x = -16)
        private const float BankWidth = 28f; // ความกว้างตลิ่งออกไปถึงหน้าผา
        private const float BankTopY = -2.1f; // ผิวตลิ่งเหนือแม่น้ำนิดเดียว
        private const float BankBottomY = -6f; // ก้นตลิ่ง

        /// <summary>ก้นเสาหินใต้แท่น (ต่ำกว่าน้ำนิดหน่อย).</summary>
        private const float PillarBottomY = -4f; // ความลึกก้นเสาหิน

        private const float MistDensity = 0.016f; // ความหนาหมอก
        private static readonly Color MistColor = new Color(0.60f, 0.65f, 0.70f); // สีหมอกเทาฝนตก กลืนกับท้องฟ้า

        /// <summary>ความสูงโดมของหมวกเห็ดยักษ์.</summary>
        private const float MushroomCapHeight = 0.8f; // ความสูงหมวกเห็ด

        /// <summary>ด้านของกล่องที่เดินได้ เป็นสัดส่วนของเส้นผ่านศูนย์กลางหมวก (โดมแบนแค่ตรงกลาง).</summary>
        private const float MushroomWalkFraction = 0.74f; // สัดส่วนพื้นที่เดินได้บนหมวก

        private const float MushroomColliderThickness = 0.4f; // ความหนา collider เห็ด
        private const float MushroomStemLength = 1.4f; // ความยาวก้านเห็ด

        /// <summary>ความเร็วดีดขึ้นของเห็ดเด้ง (สูงสุด = v^2 / 2g = 4.5 m ที่ gravity 25).</summary>
        private const float BounceLaunchSpeed = 15f; // แรงดีดเห็ดเด้ง

        /// <summary>วินาทีจากก้าวแรกจนเห็ดถล่ม.</summary>
        private const float MushroomCollapseSeconds = 0.6f; // เวลาก่อนเห็ดถล่ม

        /// <summary>วินาทีที่เห็ดหายก่อนลอยกลับ (สั้น ให้ลองใหม่ไม่ต้องรอนาน).</summary>
        private const float MushroomGoneSeconds = 2.0f; // เวลาที่เห็ดหายไป

        /// <summary>วินาทีที่ยืนบนกิ่งผุได้ (ต่อเนื่อง) ก่อนหัก.</summary>
        private const float RottenBranchStandSeconds = 0.6f; // เวลายืนบนกิ่งผุก่อนหัก

        /// <summary>รัศมีทรงกลมโดนของ Rainbell (ตรงกับ mesh ดอก).</summary>
        private const float BellHitRadius = 0.62f; // รัศมีจุดโดนของดอก

        // ------------------------------------------------------------------ materials

        private enum MushroomKind { Static, Bounce, Collapse } // ชนิดเห็ด: นิ่ง เด้ง ถล่ม

        private sealed class RainforestMats // ชุด material ของป่าฝน
        {
            public readonly Material CapStatic = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_CapStatic", new Color(0.84f, 0.28f, 0.24f)); // หมวกเห็ดนิ่ง สีแดง
            public readonly Material CapBounce = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_CapBounce", new Color(1.00f, 0.62f, 0.12f)); // หมวกเห็ดเด้ง สีส้ม
            public readonly Material CapCollapse = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_CapCollapse", new Color(0.80f, 0.74f, 0.50f)); // หมวกเห็ดถล่ม สีซีด
            public readonly Material Stem = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_Stem", new Color(0.93f, 0.88f, 0.76f)); // ก้านเห็ด
            public readonly Material Spot = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_Spot", new Color(0.98f, 0.95f, 0.88f)); // จุดบนหมวกเห็ด
            public readonly Material Bark = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_Bark", new Color(0.40f, 0.28f, 0.18f)); // เปลือกไม้
            public readonly Material Rotten = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_RottenWood", new Color(0.70f, 0.64f, 0.52f)); // ไม้ผุ
            public readonly Material RotSpot = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_RotSpot", new Color(0.22f, 0.17f, 0.12f)); // จุดผุ
            public readonly Material Log = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_Log", new Color(0.45f, 0.28f, 0.15f)); // เปลือกท่อนไม้ลอย
            public readonly Material LogEnd = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_LogEnd", new Color(0.80f, 0.60f, 0.38f)); // หน้าตัดท่อนไม้
            public readonly Material LogRing = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_LogRing", new Color(0.60f, 0.39f, 0.21f)); // วงปีท่อนไม้
            public readonly Material LogStub = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_LogStub", new Color(0.34f, 0.21f, 0.11f)); // ตอกิ่งบนท่อนไม้
            public readonly Material Vine = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_Vine", new Color(0.24f, 0.60f, 0.26f)); // เถาวัลย์
            public readonly Material Knot = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_VineKnot", new Color(0.45f, 0.32f, 0.20f)); // ปมที่เหยียบ
            public readonly Material Bell = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_RainbellBlue", new Color(0.36f, 0.52f, 0.96f)); // ดอก Rainbell สีฟ้า
            public readonly Material BellRim = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_RainbellRim", new Color(0.80f, 0.86f, 1.00f)); // ขอบดอก Rainbell
            public readonly Material Pillar = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_RF_PillarRock", new Color(0.46f, 0.52f, 0.50f)); // เสาหิน
            public readonly Material Shard = GlowMat("Obby_RF_Shard", new Color(0.62f, 0.22f, 1.00f), 2.2f); // Shard เรืองแสงม่วง
            public readonly Material ModelCapBounce = MushroomVariant("Orange", 0.075f, 1.0f, 1.05f); // โมเดลเห็ดเด้งย้อมส้ม
            public readonly Material ModelCapCollapse = MushroomVariant("Pale", 0.10f, 0.35f, 1.15f); // โมเดลเห็ดถล่มย้อมซีด
            public readonly Material PaletteTree = PaletteMat("Obby_RF_PaletteTree", new Color(0.86f, 1.00f, 0.90f)); // สีต้นไม้ฉาก
            public readonly Material PaletteRock = PaletteMat("Obby_RF_PaletteMossRock", new Color(0.68f, 0.78f, 0.72f)); // สีหินมอสฉาก
        }

        private static void PrepareRainforest(Context c) // ตั้งน้ำและหมอกของป่าฝน
        {
            c.Result.HazardTopY = RiverTopY; // ระดับน้ำที่ตกแล้วตาย
            RenderSettings.fog = true; // เปิดหมอก
            RenderSettings.fogMode = FogMode.ExponentialSquared; // แบบหมอก
            RenderSettings.fogColor = MistColor; // สีหมอก
            RenderSettings.fogDensity = MistDensity; // ความหนาหมอก
        }

        // ------------------------------------------------------------------ level 1: Mushroom Path

        private static void BuildRainforest1(Context c) // สร้างด่าน 1 ทางเห็ด
        {
            var m = new RainforestMats(); // เตรียม material
            PrepareRainforest(c); // ตั้งน้ำและหมอก
            StartIsland(c, 6f, 6f, PillarBottomY); // เกาะจุดเริ่ม

            // A: เห็ดนิ่งหนึ่งดอก แล้วเห็ดถล่มสี่ดอกซิกแซกขึ้น (0.6 วินาที: กระโดดต่อ), เห็ดเด้งดีดขึ้นเห็ดสูงที่ถล่มเหมือนกัน แล้ว checkpoint
            Mushroom(c, m, "Mushroom_A1", 0f, 0.2f, 6.6f, 2.4f, 2.4f, MushroomKind.Static); // เห็ดนิ่งดอกแรก
            for (int i = 0; i < 4; i++) // เห็ดถล่มสี่ดอก
            {
                float side = i % 2 == 0 ? 1f : -1f; // สลับซ้ายขวา
                Mushroom(c, m, "Mushroom_A" + (i + 2) + "_Collapse", side * 1.2f, 0.45f + 0.25f * i, 10.6f + 4.0f * i, // ตำแหน่งสูงขึ้นทีละนิด
                    2.4f, 2.4f, MushroomKind.Collapse); // ขนาดและชนิดถล่ม
            }
            Mushroom(c, m, "Mushroom_A6_Bounce", 0f, 1.2f, 26.8f, 2.8f, 2.8f, MushroomKind.Bounce); // เห็ดเด้ง
            Mushroom(c, m, "Mushroom_A7_HighCollapse", 0f, 4.4f, 32.2f, 2.8f, 2.8f, MushroomKind.Collapse); // เห็ดสูงที่ถล่ม
            AddCheckpoint(c, "Checkpoint_1", 0f, 4.6f, 37.8f, 4f, m.Pillar, PillarBottomY); // checkpoint 1

            // B (ไม่มีเห็ดแล้ว): ใบไม้ยักษ์สี่ใบบนก้านสูง ยุบเมื่อยืน (รอนานจะสูงเกินกระโดด). Rainbell แกว่งขวางใบที่สอง
            for (int i = 0; i < LeafSteps.Length; i++) // สร้างใบไม้ทุกใบ
            {
                (float x, float top, float z) leaf = LeafSteps[i]; // ตำแหน่งใบนี้
                DroopLeaf(c, m, "Leaf_B" + (i + 1), leaf.x, leaf.top, leaf.z, LeafSize); // ใบไม้ห้อย
            }
            RainbellAt(c, m, "Rainbell_B", new Vector3(LeafSteps[1].x, LeafSteps[1].top + BellHitHeightOverFloor, LeafSteps[1].z), // ดอกเหนือใบที่สอง
                BellSwingDegrees, BounceBellPeriod, 0f, 4.7f); // มุม คาบ เฟส ระยะลำต้น
            AddCheckpoint(c, "Checkpoint_2", 0f, 6.8f, 62.3f, 4f, m.Pillar, PillarBottomY); // checkpoint 2

            // C (ความแม่น): เสาหินมอสแคบซิกแซกขึ้น Rainbell ขวางก้อนที่สองและก้อนสุดท้าย แล้วหินลอยขึ้นลงไปเส้นชัย
            for (int i = 0; i < StoneSteps.Length; i++) // สร้างหินทุกก้อน
            {
                (float x, float top, float z) stone = StoneSteps[i]; // ตำแหน่งหินนี้
                Slab(c, "Stone_C" + (i + 1), stone.x, stone.top, stone.z, StoneSize, StoneSize, c.PadMaterial, m.Pillar, PillarBottomY); // แท่นหิน
            }
            RainbellAt(c, m, "Rainbell_C2", new Vector3(StoneSteps[1].x, StoneSteps[1].top + BellHitHeightOverFloor, StoneSteps[1].z), // ดอกเหนือหินที่สอง
                BellSwingDegrees, CapBellPeriod, 0.6f, -4.7f); // มุม คาบ เฟส ระยะลำต้น
            (float x, float top, float z) lastStone = StoneSteps[StoneSteps.Length - 1]; // หินก้อนสุดท้าย
            RainbellAt(c, m, "Rainbell_Finish", new Vector3(lastStone.x, lastStone.top + BellHitHeightOverFloor, lastStone.z), // ดอกเหนือหินสุดท้าย
                BellSwingDegrees, FinishBellPeriod, 0.3f, 4.7f); // มุม คาบ เฟส ระยะลำต้น
            RisingStone(c, m, "Stone_Lift", 0.4f, ElevatorMidTop, 87.4f, ElevatorSize, ElevatorTravel, ElevatorPeriod); // หินลอยขึ้นลง
            AddFinish(c, 0f, 10.2f, 93.0f, 6f, 7f, m.Pillar, PillarBottomY); // เส้นชัย

            // ทางลับจาก checkpoint 1 ไปทาง -X: ใบเล็ก ช่อง 2.4 - 3.3 m สูงขึ้นทีละนิด หินมอสขึ้นลง แล้วใบที่มี Shard
            DroopLeaf(c, m, "Secret_1_Leaf", -5.8f, 4.9f, 38.4f, SecretLeafSize); // ใบลับ 1
            DroopLeaf(c, m, "Secret_2_Leaf", -9.6f, 5.3f, 36.4f, SecretLeafSize); // ใบลับ 2
            RisingStone(c, m, "Secret_3_Stone", -13.2f, 5.6f, 38.4f, SecretLeafSize, SecretStoneTravel, SecretStonePeriod); // หินลับขึ้นลง
            DroopLeaf(c, m, "Secret_4_Leaf", -13.6f, 6.0f, 42.6f, SecretLeafSize); // ใบลับ 4
            AddShard(c, c.MapId, new Vector3(-13.6f, 7.1f, 42.6f), m.Shard, 0.4f, 0.8f); // Shard ลับ

            RainforestScenery(c, m, -12f, 105f, 1001); // ฉากรอบด่าน
        }

        // ------------------------------------------------------------------ level 2: Logs and Vines

        private static void BuildRainforest2(Context c) // สร้างด่าน 2 ท่อนไม้กับเถาวัลย์
        {
            var m = new RainforestMats(); // เตรียม material
            PrepareRainforest(c); // ตั้งน้ำและหมอก
            StartIsland(c, 6f, 6f, PillarBottomY); // เกาะจุดเริ่ม

            // A: ท่อนไม้ห้าท่อนขวางแม่น้ำ ลอยไปมาด้านข้างคนละความเร็ว ขณะกลิ้ง. Rainbell แกว่งเหนือท่อนที่สาม
            for (int i = 0; i < RainforestLogLane.Length; i++) // สร้างท่อนไม้ทุกท่อน
            {
                var log = RainforestLogLane[i]; // ค่าท่อนนี้
                RollingLog(c, m, "Log_" + (i + 1), 0f, 0f, log.z, 3.4f, 1.8f, // ตำแหน่งและขนาด
                    peakSpeed: log.rollPeak, period: log.rollPeriod, phase: log.rollPhase, // การกลิ้ง
                    travel: new Vector3(log.driftX, 0f, 0f), travelPeriod: log.driftPeriod, travelPhase: log.driftPhase); // การลอยข้าง
            }
            RainbellAt(c, m, "Rainbell_LogLane", new Vector3(0f, BellHitHeightOverFloor, RainforestLogLane[2].z), LogsLevelBellSwingDegrees, LogBellPeriod, 0f, 4.7f); // ดอกเหนือท่อนที่สาม
            AddCheckpoint(c, "Checkpoint_1", 0f, 0.4f, 23.6f, 4f, m.Pillar, PillarBottomY); // checkpoint 1

            // B: เถาวัลย์สามเส้นต่อกันไม่มีที่ลง (ติดกันแกว่งสวน). ขึ้นเส้น 1 ปลายใกล้ ไปปลายไกล แล้วกระโดดไปเส้น 2 ตอนมันมาปลายใกล้
            SwingingVine(c, m, "Vine_1", 0f, 31.2f, VineExtremeTopY, VineLength, VineSwingDegrees, VinePeriod, 0f, -4.7f); // เถาวัลย์ 1
            SwingingVine(c, m, "Vine_2", 0f, 39.95f, VineExtremeTopY, VineLength, VineSwingDegrees, VinePeriod, VinePeriod * 0.5f, 4.7f); // เถาวัลย์ 2 (แกว่งสวน)
            SwingingVine(c, m, "Vine_3", 0f, 48.7f, VineExtremeTopY, VineLength, VineSwingDegrees, VinePeriod, 0f, -4.7f); // เถาวัลย์ 3
            const float checkpoint2Top = 0.6f; // ความสูง checkpoint 2
            AddCheckpoint(c, "Checkpoint_2", 0f, checkpoint2Top, 56.4f, 4f, m.Pillar, PillarBottomY); // checkpoint 2

            // C: กระโดดปีนเจ็ดต้น ซิกแซก สูงขึ้น 0.85 m ทุกครั้ง; สี่กิ่งผุ และ Rainbell แกว่งหลังกิ่งที่ 4
            float z = ClimbStartZ, topY = checkpoint2Top; // ตำแหน่ง Z และความสูงปัจจุบัน
            float bellZ = 0f, bellBranchTop = 0f; // ตำแหน่งดอกช่วงปีน
            for (int k = 0; k < ClimbBranches; k++) // สร้างกิ่งทีละกิ่ง
            {
                if (k > 0) z += k == ClimbBellBranch + 1 ? ClimbBellSpacingZ : ClimbSpacingZ; // ขยับไปข้างหน้า (กว้างขึ้นหลังกิ่งดอก)
                topY = checkpoint2Top + ClimbRise * (k + 1); // ความสูงกิ่งนี้
                float side = k % 2 == 0 ? 1f : -1f; // สลับซ้ายขวา
                bool rotten = ClimbRotten[k]; // กิ่งนี้ผุไหม
                ClimbTree(c, m, "ClimbTree_" + (k + 1), side * ClimbTrunkX, z, topY + 2.4f); // ต้นไม้ของกิ่งนี้
                GameObject branch = Branch(c, "Climb_" + (k + 1) + (rotten ? "_Rotten" : ""), new Vector3(side * ClimbBranchX, topY, z), // สร้างกิ่ง
                    side > 0f ? Vector3.left : Vector3.right, 3.0f, ClimbBranchWidth, 0.7f, rotten ? m.Rotten : m.Bark); // ทิศ ขนาด และ material
                if (rotten) MakeRotten(branch, m, topY); // ทำให้กิ่งผุหักได้
                if (k == ClimbBellBranch) // กิ่งที่ดอกแกว่งถัดไป
                {
                    bellZ = z + ClimbBellSpacingZ * 0.5f; // ดอกอยู่กลางช่อง
                    bellBranchTop = topY; // จำความสูงกิ่ง
                }
            }
            RainbellAt(c, m, "Rainbell_Climb", new Vector3(0f, bellBranchTop + ClimbBellHeightOverBranch, bellZ), // ดอกช่วงปีน
                LogsLevelBellSwingDegrees, ClimbBellPeriod, 0f, 5.2f); // มุม คาบ เฟส ระยะลำต้น

            // D: ลงบนกิ่งผุสามกิ่ง (ลง 1.2 m ทีละกิ่ง) แล้วท่อนไม้ลอยข้าง ท่อนไม้กลิ้งเร็ว แล้วดาดฟ้า
            for (int i = 0; i < 3; i++) // กิ่งลงสามกิ่ง
            {
                float side = i % 2 == 0 ? -1f : 1f; // สลับซ้ายขวา
                float descentTop = topY - 1.2f * (i + 1); // ความสูงต่ำลงทีละ 1.2 m
                float descentZ = 77.8f + 2.9f * i; // ตำแหน่ง Z ของกิ่ง
                ClimbTree(c, m, "DescentTree_" + (i + 1), side * ClimbTrunkX, descentZ, descentTop + 2.4f); // ต้นไม้ของกิ่ง
                GameObject branch = Branch(c, "Descent_" + (i + 1) + "_Rotten", new Vector3(side * ClimbBranchX, descentTop, descentZ), // สร้างกิ่ง
                    side > 0f ? Vector3.left : Vector3.right, 3.2f, 1.2f, 0.7f, m.Rotten); // ทิศ ขนาด ไม้ผุ
                MakeRotten(branch, m, descentTop); // ให้กิ่งหักได้
            }
            RollingLog(c, m, "Log_6_Drifting", 0f, 0.4f, 87.3f, 3.4f, 1.8f, peakSpeed: 2.4f, period: 3.0f, phase: 0f, // ท่อนไม้ลอยข้าง
                travel: new Vector3(2.2f, 0f, 0f), travelPeriod: 4.0f, travelPhase: 0f); // ระยะและคาบลอยข้าง
            RollingLog(c, m, "Log_7_Fast", 0f, 0.4f, 90.6f, 3.4f, 1.8f, peakSpeed: 3.6f, period: 2.6f, phase: 1.3f, // ท่อนไม้กลิ้งเร็ว
                travel: new Vector3(0f, 0.08f, 0f), travelPeriod: 2.6f, travelPhase: 1.1f); // กระเพื่อมขึ้นลงเล็กน้อย

            // ดาดฟ้าและพื้นเส้นชัย 9 x 9 พร้อมแท่น: ไม่มีอะไรในระยะ 9 m (ใช้ดูดตรงนั้น)
            Slab(c, "Deck", 0f, 0.6f, 95.5f, 6f, 5f, c.In.PlatformMaterial, m.Pillar, PillarBottomY); // ดาดฟ้า
            AddFinish(c, 0f, 0.6f, 102.5f, 9f, 9f, m.Pillar, PillarBottomY, weatherDais: true); // เส้นชัยพร้อมแท่นอากาศ

            // ทางลับจากกิ่งปีนที่ 4 ไปทาง -X: ตอผุแคบสามตอ ห่าง 2.8 - 3.2 m สูงขึ้น 0.3 - 0.4 m. Shard ซ่อนที่ปลาย
            const float stubLength = 1.8f, stubWidth = 1.0f; // ขนาดตอ
            (float x, float top, float z)[] stubs = { (-5.8f, 4.3f, 64.9f), (-9.9f, 4.7f, 62.5f), (-13.9f, 5.1f, 64.9f) }; // ตำแหน่งตอทั้งสาม
            for (int i = 0; i < stubs.Length; i++) // สร้างทีละตอ
            {
                var s = stubs[i]; // ตอนี้
                RainforestStubTrunk(c, m, "Secret_" + (i + 1) + "_Trunk", s.x - stubLength * 0.5f - 0.3f, s.z, s.top); // ลำต้นใต้ตอ
                MakeRotten(Branch(c, "Secret_" + (i + 1), new Vector3(s.x, s.top, s.z), Vector3.right, stubLength, stubWidth, 0.75f, m.Rotten), m, s.top); // ตอผุที่หักได้
            }
            AddShard(c, c.MapId, new Vector3(-13.9f, 6.2f, 64.9f), m.Shard, 0.4f, 0.8f); // Shard ลับ

            RainforestScenery(c, m, -12f, 112f, 2002); // ฉากรอบด่าน
        }

        /// <summary>
        /// ใบไม้ยักษ์บนก้านสูงจากแม่น้ำ: แท่นกว้าง <paramref name="size"/> ที่ยุบเมื่อยืน (<see cref="SinkingPlatform"/>)
        /// แล้วเด้งกลับ. ใช้ใบบัว Meshy ถ้ามี ไม่งั้นแผ่นกลมเขียว. ก้านขยับตามใบ.
        /// </summary>
        private static GameObject DroopLeaf(Context c, RainforestMats m, string name, float x, float topY, float z, float size) // สร้างใบไม้ห้อย
        {
            var root = new GameObject(name); // object หลักของใบ
            root.transform.SetParent(c.Course, false); // ใส่ในเส้นทาง
            root.transform.position = new Vector3(x, topY, z); // วางตำแหน่ง
            var box = root.AddComponent<BoxCollider>(); // collider ที่เหยียบ
            float walk = size - 0.4f; // ขนาดที่เดินได้
            box.size = new Vector3(walk, 0.3f, walk); // ขนาด collider
            box.center = new Vector3(0f, -0.15f, 0f); // ให้ผิวบนตรงกับ topY

            float stalkHeight = topY - (RiverTopY - 1f); // ความสูงก้านจากใต้น้ำ
            Prim(PrimitiveType.Cylinder, "Stalk", root.transform, new Vector3(0f, -0.2f - stalkHeight * 0.5f, 0f), // ก้านใบ
                new Vector3(0.28f, stalkHeight * 0.5f, 0.28f), m.Vine); // ขนาดและสีก้าน
            MeshyPropBaker.PropMesh leaf = MeshyPropBaker.BakeProp("Rainforest/LilyPad", "LilyPad", MeshyPropBaker.ZUp); // โหลดโมเดลใบบัว
            if (leaf != null) // มีโมเดล
                MeshyPropBaker.PlaceProp(leaf, "Leaf", root.transform, new Vector3(0f, -0.25f, 0f), new Vector3(size, 0f, size), new Vector3(0f, (x * 47f) % 360f, 0f)); // วางใบบัวหมุนตาม x
            else // ไม่มีโมเดล
                Prim(PrimitiveType.Cylinder, "Leaf", root.transform, new Vector3(0f, -0.1f, 0f), new Vector3(size, 0.1f, size), m.Vine); // ใช้แผ่นกลมเขียวแทน

            root.AddComponent<RideableSurface>(); // ให้ผู้เล่นขยับตาม
            var sinking = root.AddComponent<SinkingPlatform>(); // ระบบยุบ
            SetFields(sinking, ("sinkSpeed", LeafSinkSpeed), ("riseSpeed", LeafRiseSpeed), ("maxDepth", LeafMaxDroop)); // ตั้งค่าการยุบ
            return root; // คืนใบไม้
        }

        /// <summary>
        /// หินมอสที่ขึ้นลง (<see cref="PlatformMover"/> แนวตั้งแบบ sine) รอบ <paramref name="midTop"/> ระยะ <paramref name="travel"/>
        /// พาผู้เล่นไปด้วย (ลุคหินหัวหญ้า).
        /// </summary>
        private static GameObject RisingStone(Context c, RainforestMats m, string name, float x, float midTop, float z, float size, // สร้างหินขึ้นลง
            float travel, float period) // ระยะและคาบ
        {
            var root = new GameObject(name); // object หลักของหิน
            root.transform.SetParent(c.Course, false); // ใส่ในเส้นทาง
            root.transform.position = new Vector3(x, midTop, z); // วางที่ความสูงกลาง
            var box = root.AddComponent<BoxCollider>(); // collider ที่เหยียบ
            box.size = new Vector3(size, 0.6f, size); // ขนาด collider
            box.center = new Vector3(0f, -0.3f, 0f); // ให้ผิวบนตรงกับจุดวาง
            var visual = new GameObject("Visual"); // object หน้าตา
            visual.transform.SetParent(root.transform, false); // ใส่ใต้หิน
            if (GrassIsland(c, name + "_Island", x, midTop, z, size, size, midTop - 2.2f, null, visual.transform) == null) // ลองใช้เกาะหญ้า
                Prim(PrimitiveType.Cylinder, "Rock", visual.transform, new Vector3(0f, -1.1f, 0f), new Vector3(size, 1.1f, size), m.Pillar); // ไม่มีก็ใช้หินทรงกระบอก
            root.AddComponent<RideableSurface>(); // ให้ผู้เล่นขยับตาม
            var mover = root.AddComponent<PlatformMover>(); // ระบบเคลื่อนที่
            SetFields(mover, ("travel", new Vector3(0f, travel, 0f)), ("periodSeconds", period), ("phaseSeconds", 0f)); // ตั้งการขึ้นลง
            return root; // คืนหิน
        }

        /// <summary>ลำต้นเปลือกไม้จากแม่น้ำขึ้นมาเหนือตอกิ่งเล็กน้อย (ตกแต่ง ไม่มีพุ่ม กล้องจะไม่ถูกบัง).</summary>
        private static void RainforestStubTrunk(Context c, RainforestMats m, string name, float x, float z, float stubTop) // สร้างลำต้นใต้ตอ
        {
            float bottom = RiverTopY - 1f; // ก้นลำต้นใต้น้ำ
            float height = stubTop + 0.6f - bottom; // ความสูงลำต้น
            Prim(PrimitiveType.Cylinder, name, c.Scenery, new Vector3(x, bottom + height * 0.5f, z), // ลำต้น
                new Vector3(0.6f, height * 0.5f, 0.6f), m.Bark); // ขนาดและสีเปลือก
        }

        // ------------------------------------------------------------------ obstacle builders

        // โมเดล Meshy ที่ทำจากแผ่นภาพ Rainforest ของผู้ใช้ (Docs/Reference/Rainforest Fantasy Game Asset Sheet.png)
        private const string MushroomPrefabPath = "Assets/Art/Props/Rainforest/Mushroom/Mushroom.prefab"; // prefab เห็ด
        private const string MushroomFolder = "Assets/Art/Props/Rainforest/Mushroom/"; // โฟลเดอร์เห็ด
        private const string RainbellHeadPrefabPath = "Assets/Art/Props/Rainforest/Rainbell/RainbellHead.prefab"; // prefab หัว Rainbell
        private const string RainbellPlantPrefabPath = "Assets/Art/Props/Rainforest/Rainbell/Rainbell.prefab"; // prefab ต้น Rainbell
        /// <summary>โดมของโมเดลจมต่ำกว่าผิวที่เดินได้เท่านี้ (ยอดโดมสูงกว่าขอบ).</summary>
        private const float MushroomModelSink = 0.12f; // ระยะจมของโมเดลเห็ด

        /// <summary>
        /// material ของโมเดลเห็ดที่ย้อมหมวกแดงใหม่ (hue / saturation / brightness) ให้เห็ดเด้งและเห็ดถล่มดูต่างกัน.
        /// texture ย้อมทำครั้งเดียวจากต้นฉบับ. คืน null ถ้าไม่มี material ต้นฉบับ (ใช้สีสำรองแทน).
        /// </summary>
        private static Material MushroomVariant(string variant, float hue, float satScale, float valScale) // สร้าง material เห็ดย้อมสี
        {
            string matPath = MushroomFolder + "Mushroom_" + variant + "_Mat.mat"; // path ของ material ใหม่
            var existing = AssetDatabase.LoadAssetAtPath<Material>(matPath); // ลองโหลดที่มีอยู่
            if (existing != null) return existing; // มีแล้ว ใช้เลย
            var baseMat = AssetDatabase.LoadAssetAtPath<Material>(MushroomFolder + "Mushroom_Mat.mat"); // material ต้นฉบับ
            if (baseMat == null) return null; // ไม่มีต้นฉบับ คืน null

            string texPath = MushroomFolder + "Mushroom_BaseColor_" + variant + ".png"; // path texture ใหม่
            if (!System.IO.File.Exists(texPath)) // ยังไม่มี texture ย้อม
            {
                var tex = new Texture2D(2, 2); // texture ชั่วคราว
                tex.LoadImage(System.IO.File.ReadAllBytes(MushroomFolder + "Mushroom_BaseColor.png")); // โหลดภาพต้นฉบับ
                Color[] px = tex.GetPixels(); // อ่านทุกพิกเซล
                for (int i = 0; i < px.Length; i++) // วนทุกพิกเซล
                {
                    Color.RGBToHSV(px[i], out float h, out float s, out float v); // แปลงเป็น HSV
                    bool red = (h < 0.05f || h > 0.93f) && s > 0.35f; // เป็นสีแดงของหมวกไหม
                    if (!red) continue; // ไม่ใช่สีแดง ข้าม
                    Color shifted = Color.HSVToRGB(hue, Mathf.Clamp01(s * satScale), Mathf.Clamp01(v * valScale)); // สีใหม่
                    shifted.a = px[i].a; // คงความโปร่งใสเดิม
                    px[i] = shifted; // ใส่สีใหม่
                }
                tex.SetPixels(px); // เขียนพิกเซลกลับ
                System.IO.File.WriteAllBytes(texPath, tex.EncodeToPNG()); // บันทึกเป็น PNG
                UnityEngine.Object.DestroyImmediate(tex); // ลบ texture ชั่วคราว
                AssetDatabase.ImportAsset(texPath); // นำเข้า texture ใหม่
                if (AssetImporter.GetAtPath(texPath) is TextureImporter ti) { ti.maxTextureSize = 1024; ti.SaveAndReimport(); } // จำกัดขนาด 1024
            }
            var mat = new Material(baseMat) { name = "Mushroom_" + variant + "_Mat" }; // สำเนา material
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texPath)); // ใส่ texture ย้อม
            AssetDatabase.CreateAsset(mat, matPath); // บันทึก material เป็น asset
            return mat; // คืน material ใหม่
        }

        /// <summary>
        /// เห็ดยักษ์ลอยน้ำ: โมเดล Meshy (แดง=นิ่ง, ส้ม=เด้ง, ซีด=ถล่ม) หรือทรงกลม + ทรงกระบอก + จุดครีมแทน.
        /// collider เป็นกล่องแบนตรงกับยอดโดม.
        /// </summary>
        private static GameObject Mushroom(Context c, RainforestMats m, string name, float x, float topY, float z, // สร้างเห็ด
            float sizeX, float sizeZ, MushroomKind kind) // ขนาดและชนิด
        {
            var root = new GameObject(name); // object หลักของเห็ด
            root.transform.SetParent(c.Course, false); // ใส่ในเส้นทาง
            root.transform.position = new Vector3(x, topY, z); // วางตำแหน่ง

            var box = root.AddComponent<BoxCollider>(); // collider ที่เหยียบ
            box.size = new Vector3(sizeX * MushroomWalkFraction, MushroomColliderThickness, sizeZ * MushroomWalkFraction); // ขนาดเฉพาะส่วนแบน
            box.center = new Vector3(0f, -MushroomColliderThickness * 0.5f, 0f); // ผิวบนตรงกับ topY

            var visual = new GameObject("Visual"); // object หน้าตา
            visual.transform.SetParent(root.transform, false); // ใส่ใต้เห็ด

            Material modelMaterial = kind == MushroomKind.Bounce ? m.ModelCapBounce : kind == MushroomKind.Collapse ? m.ModelCapCollapse : null; // สีโมเดลตามชนิด
            GameObject model = PlacePrefab(MushroomPrefabPath, visual.transform, Vector3.zero, Mathf.Max(sizeX, sizeZ), // วางโมเดลเห็ด
                modelMaterial, (x * 53f + z * 31f) % 360f); // material และมุมหมุน
            if (model != null) // มีโมเดล
            {
                Bounds mb = RendererBounds(model); // ขอบเขตโมเดล
                model.transform.position += new Vector3(x, topY + MushroomModelSink - mb.max.y, z); // ให้ยอดโดมตรงผิวเดิน
            }
            else // ไม่มีโมเดล ใช้รูปทรงพื้นฐาน
            {
                Material capMaterial = kind == MushroomKind.Bounce ? m.CapBounce : kind == MushroomKind.Collapse ? m.CapCollapse : m.CapStatic; // สีหมวกตามชนิด
                float h = MushroomCapHeight; // ความสูงหมวก
                Prim(PrimitiveType.Sphere, "Cap", visual.transform, new Vector3(0f, -h * 0.5f, 0f), new Vector3(sizeX, h, sizeZ), capMaterial); // หมวกทรงกลมแบน

                float minSize = Mathf.Min(sizeX, sizeZ); // ด้านที่สั้นกว่า
                Prim(PrimitiveType.Cylinder, "Stem", visual.transform, new Vector3(0f, -h * 0.6f - MushroomStemLength * 0.5f, 0f), // ก้านเห็ด
                    new Vector3(minSize * 0.38f, MushroomStemLength * 0.5f, minSize * 0.38f), m.Stem); // ขนาดก้าน

                int spots = kind == MushroomKind.Bounce ? 5 : 4; // จำนวนจุดบนหมวก
                float spotDiameter = 0.2f * minSize; // ขนาดจุด
                for (int i = 0; i < spots; i++) // วางทีละจุด
                {
                    float angle = (i * (360f / spots) + 25f * (i % 2)) * Mathf.Deg2Rad; // มุมของจุด
                    float rho = 0.5f + 0.06f * (i % 2); // สัดส่วนของรัศมีหมวก
                    float px = Mathf.Cos(angle) * rho * sizeX * 0.5f; // ตำแหน่ง X
                    float pz = Mathf.Sin(angle) * rho * sizeZ * 0.5f; // ตำแหน่ง Z
                    float py = -h * 0.5f + h * 0.5f * Mathf.Sqrt(1f - rho * rho) + 0.015f; // ความสูงบนผิวโดม
                    Prim(PrimitiveType.Cylinder, "Spot", visual.transform, new Vector3(px, py, pz), // จุดครีม
                        new Vector3(spotDiameter, 0.01f, spotDiameter), m.Spot); // ขนาดและสีจุด
                }
            }

            if (kind == MushroomKind.Bounce) // เห็ดเด้ง
            {
                root.AddComponent<RideableSurface>(); // ให้ผู้เล่นขยับตาม
                var pad = root.AddComponent<BouncePad>(); // ระบบดีด
                SetFields(pad, ("launchVelocity", new Vector3(0f, BounceLaunchSpeed, 0f)), ("squashTarget", visual.transform)); // แรงดีดและส่วนที่ยุบ
            }
            else if (kind == MushroomKind.Collapse) // เห็ดถล่ม
            {
                root.AddComponent<RideableSurface>(); // ให้ผู้เล่นขยับตาม
                var platform = root.AddComponent<CollapsingPlatform>(); // ระบบถล่ม
                SetFields(platform, // ตั้งค่าการถล่ม
                    ("standSeconds", MushroomCollapseSeconds), // เวลาก่อนถล่ม
                    ("requireContinuousStand", false), // ไม่ต้องยืนต่อเนื่อง
                    ("visual", visual.transform), // ส่วนที่ตกลงไป
                    ("fallDistance", topY - RiverTopY + 1.5f), // ตกลงใต้น้ำ
                    ("goneSeconds", MushroomGoneSeconds), // เวลาที่หายไป
                    ("returnSeconds", 1.2f)); // เวลาลอยกลับ
            }
            return root; // คืนเห็ด
        }

        private const string LogMeshPath = "Assets/Art/Props/Log/LogBark.asset"; // path mesh เปลือกท่อนไม้

        /// <summary>
        /// ลำต้นท่อนไม้หน่วย (ยาว 1 ตาม X, เส้นผ่านศูนย์กลาง ~1): ปริซึม 10 ด้าน 4 ช่วง มีสันเปลือกสลับ
        /// และรัศมีสุ่มแบบมี seed เล็กน้อย, flat shading (ลุค low-poly). บันทึกเป็น asset ครั้งเดียวใช้ทุกท่อน.
        /// </summary>
        private static Mesh LogBarkMesh() // สร้างหรือโหลด mesh ท่อนไม้
        {
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(LogMeshPath); // ลองโหลดที่มีอยู่
            if (existing != null) return existing; // มีแล้ว ใช้เลย

            const int sides = 10, segments = 4; // จำนวนด้านและช่วง
            var rng = new System.Random(77); // สุ่มแบบ seed คงที่
            var radius = new float[segments + 1, sides]; // รัศมีของแต่ละจุด
            for (int i = 0; i <= segments; i++) // วนทุกวง
            {
                for (int j = 0; j < sides; j++) // วนทุกด้าน
                {
                    float ridge = j % 2 == 0 ? 1f : 0.92f; // สันนูนสลับร่อง
                    radius[i, j] = 0.5f * ridge * (0.95f + 0.07f * (float)rng.NextDouble()); // รัศมีพร้อมสุ่มเล็กน้อย
                }
            }

            var vertices = new System.Collections.Generic.List<Vector3>(); // รายการจุดยอด
            var triangles = new System.Collections.Generic.List<int>(); // รายการสามเหลี่ยม
            for (int i = 0; i < segments; i++) // วนทุกช่วงตามยาว
            {
                float x0 = -0.5f + (float)i / segments, x1 = -0.5f + (float)(i + 1) / segments; // ขอบซ้ายขวาของช่วง
                for (int j = 0; j < sides; j++) // วนทุกด้าน
                {
                    int k = (j + 1) % sides; // ด้านถัดไป
                    float a0 = j * Mathf.PI * 2f / sides, a1 = k * Mathf.PI * 2f / sides; // มุมของสองด้าน
                    Vector3 p00 = new Vector3(x0, Mathf.Cos(a0) * radius[i, j], Mathf.Sin(a0) * radius[i, j]); // มุมสี่เหลี่ยม 1
                    Vector3 p01 = new Vector3(x0, Mathf.Cos(a1) * radius[i, k], Mathf.Sin(a1) * radius[i, k]); // มุมสี่เหลี่ยม 2
                    Vector3 p10 = new Vector3(x1, Mathf.Cos(a0) * radius[i + 1, j], Mathf.Sin(a0) * radius[i + 1, j]); // มุมสี่เหลี่ยม 3
                    Vector3 p11 = new Vector3(x1, Mathf.Cos(a1) * radius[i + 1, k], Mathf.Sin(a1) * radius[i + 1, k]); // มุมสี่เหลี่ยม 4
                    int b = vertices.Count; // ดัชนีจุดแรกของสี่เหลี่ยมนี้
                    vertices.Add(p00); vertices.Add(p10); vertices.Add(p11); vertices.Add(p01); // ใส่สี่จุด (ไม่แชร์ = flat shading)
                    triangles.Add(b); triangles.Add(b + 2); triangles.Add(b + 1); // สามเหลี่ยมแรก
                    triangles.Add(b); triangles.Add(b + 3); triangles.Add(b + 2); // สามเหลี่ยมที่สอง
                }
            }

            var mesh = new Mesh { name = "LogBark" }; // สร้าง mesh
            mesh.SetVertices(vertices); // ใส่จุดยอด
            mesh.SetTriangles(triangles, 0); // ใส่สามเหลี่ยม
            mesh.RecalculateNormals(); // จุดไม่แชร์กัน จึงได้ flat shading
            mesh.RecalculateBounds(); // คำนวณกรอบ

            if (!AssetDatabase.IsValidFolder("Assets/Art/Props/Log")) AssetDatabase.CreateFolder("Assets/Art/Props", "Log"); // สร้างโฟลเดอร์ถ้ายังไม่มี
            AssetDatabase.CreateAsset(mesh, LogMeshPath); // บันทึก mesh
            return mesh; // คืน mesh
        }

        /// <summary>
        /// ท่อนไม้นอนตาม X ที่ผิวกลิ้ง (ดันผู้ขี่ตาม Z, ดู RollingSurface) และเคลื่อนทั้งท่อนตาม <paramref name="travel"/>
        /// (PlatformMover sine): Y เล็กๆ = กระเพื่อม, X = ลอยไปมาขวางทาง. travel ศูนย์ = ไม่มี mover.
        /// </summary>
        private static GameObject RollingLog(Context c, RainforestMats m, string name, float x, float topY, float z, // สร้างท่อนไม้กลิ้ง
            float length, float diameter, float peakSpeed, float period, float phase, // ขนาดและการกลิ้ง
            Vector3 travel, float travelPeriod, float travelPhase) // การเคลื่อนทั้งท่อน
        {
            var root = new GameObject(name); // object หลักของท่อนไม้
            root.transform.SetParent(c.Course, false); // ใส่ในเส้นทาง
            root.transform.position = new Vector3(x, topY, z); // วางตำแหน่ง

            var box = root.AddComponent<BoxCollider>(); // แถบแบนที่เดินได้บนท่อนกลม
            box.size = new Vector3(length * 0.9f, 0.4f, diameter * 0.62f); // ขนาด collider
            box.center = new Vector3(0f, -0.2f, 0f); // ผิวบนตรงกับ topY

            float radius = diameter * 0.5f; // รัศมีท่อนไม้
            var roll = new GameObject("RollVisual"); // ส่วนที่หมุน
            roll.transform.SetParent(root.transform, false); // ใส่ใต้ท่อนไม้
            roll.transform.localPosition = new Vector3(0f, -radius, 0f); // แกนหมุนอยู่กลางท่อน

            MeshyPropBaker.PropMesh meshyLog = LogModel(); // โมเดลท่อนไม้ Meshy
            if (meshyLog != null) // มีโมเดล ยืดให้พอดีความยาวและเส้นผ่านศูนย์กลาง
            {
                MeshyPropBaker.PlaceProp(meshyLog, "Log", roll.transform, new Vector3(0f, -radius, 0f), new Vector3(length, diameter, diameter)) // วางโมเดล
                    .GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // ปิดเงา
                return FinishRollingLog(root, roll, radius, peakSpeed, period, phase, travel, travelPeriod, travelPhase); // ใส่ระบบกลิ้งแล้วคืน
            }

            var trunk = new GameObject("Trunk"); // สำรอง: ลำต้นเหลี่ยม low-poly
            trunk.transform.SetParent(roll.transform, false); // ใส่ใต้ส่วนหมุน
            trunk.transform.localScale = new Vector3(length, diameter, diameter); // ขนาดลำต้น
            trunk.AddComponent<MeshFilter>().sharedMesh = LogBarkMesh(); // ใช้ mesh เปลือกไม้
            var trunkRenderer = trunk.AddComponent<MeshRenderer>(); // renderer ลำต้น
            trunkRenderer.sharedMaterial = m.Log; // สีเปลือก
            trunkRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // ปิดเงา

            for (int e = -1; e <= 1; e += 2) // หน้าตัดทั้งสองปลาย
            {
                float ex = e * length * 0.5f; // ตำแหน่งปลาย
                Prim(PrimitiveType.Cylinder, "EndWood", roll.transform, new Vector3(ex, 0f, 0f), new Vector3(diameter * 0.86f, 0.02f, diameter * 0.86f), m.LogEnd, new Vector3(0f, 0f, 90f)); // เนื้อไม้หน้าตัด
                Prim(PrimitiveType.Cylinder, "EndRing", roll.transform, new Vector3(ex + e * 0.006f, 0f, 0f), new Vector3(diameter * 0.58f, 0.02f, diameter * 0.58f), m.LogRing, new Vector3(0f, 0f, 90f)); // วงปีเข้ม
                Prim(PrimitiveType.Cylinder, "EndCore", roll.transform, new Vector3(ex + e * 0.012f, 0f, 0f), new Vector3(diameter * 0.40f, 0.02f, diameter * 0.40f), m.LogEnd, new Vector3(0f, 0f, 90f)); // แกนสว่าง
                Prim(PrimitiveType.Cylinder, "EndPith", roll.transform, new Vector3(ex + e * 0.018f, 0f, 0f), new Vector3(diameter * 0.14f, 0.02f, diameter * 0.14f), m.LogRing, new Vector3(0f, 0f, 90f)); // ไส้กลาง
            }
            float[] stubAngles = { 70f, 200f, 300f }; // มุมของตอกิ่ง
            float[] stubX = { -0.3f, 0.1f, 0.35f }; // ตำแหน่งตอกิ่งตามยาว
            for (int i = 0; i < stubAngles.Length; i++) // วางตอกิ่งทีละอัน
            {
                float a = stubAngles[i] * Mathf.Deg2Rad; // มุมเป็นเรเดียน
                Vector3 radial = new Vector3(0f, Mathf.Cos(a), Mathf.Sin(a)); // ทิศออกจากแกน
                Prim(PrimitiveType.Cylinder, "Stub", roll.transform, new Vector3(stubX[i] * length, 0f, 0f) + radial * (radius + 0.05f), // ตอกิ่งบนผิว
                    new Vector3(0.24f, 0.16f, 0.24f), m.LogStub, new Vector3(stubAngles[i], 0f, 0f)); // ขนาด สี และมุม
            }

            return FinishRollingLog(root, roll, radius, peakSpeed, period, phase, travel, travelPeriod, travelPhase); // ใส่ระบบกลิ้งแล้วคืน
        }

        /// <summary>โมเดลท่อนไม้ Meshy (Rainforest/LogV2) ที่ bake ให้ความยาวอยู่แกน X หรือ null.</summary>
        private static MeshyPropBaker.PropMesh LogModel() // โหลดโมเดลท่อนไม้
        {
            MeshyPropBaker.PropMesh log = MeshyPropBaker.BakeProp("Rainforest/LogV2", "LogV2", MeshyPropBaker.ZUp); // bake ตามปกติ
            if (log == null || log.Size.x >= log.Size.z) return log; // ไม่มีหรือยาวตาม X แล้ว คืนเลย
            return MeshyPropBaker.BakeProp("Rainforest/LogV2", "LogV2", MeshyPropBaker.ZUp + new Vector3(0f, 90f, 0f)); // หมุน 90 องศาให้ยาวตาม X
        }

        private static GameObject FinishRollingLog(GameObject root, GameObject roll, float radius, float peakSpeed, float period, float phase, // ใส่ระบบกลิ้งและเคลื่อนที่
            Vector3 travel, float travelPeriod, float travelPhase) // การเคลื่อนทั้งท่อน
        {
            var surface = root.AddComponent<RollingSurface>(); // ผิวกลิ้ง
            SetFields(surface, // ตั้งค่าการกลิ้ง
                ("driveDirection", Vector3.forward), // ดันตามแกน Z
                ("peakSurfaceSpeed", peakSpeed), // ความเร็วผิวสูงสุด
                ("periodSeconds", period), // คาบกลิ้งไปกลับ
                ("phaseSeconds", phase), // เฟสเริ่ม
                ("rollVisual", null), // ไม่หมุนภาพขอนไม้ แต่ยังคงแรงผิวกลิ้งสำหรับผู้เล่น
                ("rollAxis", Vector3.right), // แกนหมุน
                ("rollRadius", radius)); // รัศมีหมุน

            if (travel.sqrMagnitude > 0f) // มีการเคลื่อนทั้งท่อน
            {
                var mover = root.AddComponent<PlatformMover>(); // ระบบเคลื่อนที่
                SetFields(mover, ("travel", travel), ("periodSeconds", travelPeriod), ("phaseSeconds", travelPhase)); // ตั้งค่าการเคลื่อน
            }
            return root; // คืนท่อนไม้
        }

        /// <summary>
        /// เถาวัลย์แกว่ง: เชือกจากกิ่งด้านบนลงมาถึงที่เหยียบกลมที่ผู้เล่นขี่. ที่เหยียบแกว่งตาม Z และตั้งตรงเสมอ.
        /// <paramref name="extremeTopY"/> คือความสูงผิวที่เหยียบตอนปลายแกว่งทั้งสองข้าง.
        /// </summary>
        private static void SwingingVine(Context c, RainforestMats m, string name, float x, float z, float extremeTopY, // สร้างเถาวัลย์แกว่ง
            float length, float amplitudeDegrees, float period, float phase, float trunkOffsetX) // ความยาว มุม คาบ เฟส
        {
            float restTop = extremeTopY - length * (1f - Mathf.Cos(amplitudeDegrees * Mathf.Deg2Rad)); // ความสูงที่เหยียบตอนอยู่ตรงกลาง
            var pivotPosition = new Vector3(x, restTop + length, z); // จุดหมุนด้านบน

            var pivot = new GameObject(name + "_Pivot"); // object จุดหมุน
            pivot.transform.SetParent(c.Course, false); // ใส่ในเส้นทาง
            pivot.transform.position = pivotPosition; // วางจุดหมุน
            MeshyPropBaker.PropMesh vineModel = MeshyPropBaker.BakeProp("Rainforest/Vine", "Vine", MeshyPropBaker.ZUp); // โหลดโมเดลเถาวัลย์
            if (vineModel != null) // มีโมเดล
                MeshyPropBaker.PlaceProp(vineModel, "Rope", pivot.transform, new Vector3(0f, -length, 0f), new Vector3(0.7f, length, 0.7f)); // วางเชือกเถาวัลย์
            else // ไม่มีโมเดล
                Prim(PrimitiveType.Cylinder, "Rope", pivot.transform, new Vector3(0f, -length * 0.5f, 0f), new Vector3(0.14f, length * 0.5f, 0.14f), m.Vine); // ใช้ทรงกระบอกแทน

            var knot = new GameObject("Foothold"); // ที่เหยียบ
            knot.transform.SetParent(pivot.transform, false); // ใส่ใต้จุดหมุน
            knot.transform.localPosition = new Vector3(0f, -length, 0f); // ปลายเชือก
            var box = knot.AddComponent<BoxCollider>(); // collider ที่เหยียบ
            box.size = new Vector3(1.3f, 0.3f, 1.3f); // ขนาด collider
            box.center = new Vector3(0f, -0.15f, 0f); // ผิวบนตรงกับปลายเชือก
            Prim(PrimitiveType.Cylinder, "Disc", knot.transform, new Vector3(0f, -0.12f, 0f), new Vector3(1.5f, 0.12f, 1.5f), m.Knot); // แผ่นที่เหยียบ
            Prim(PrimitiveType.Sphere, "Bulb", knot.transform, new Vector3(0f, -0.4f, 0f), new Vector3(0.7f, 0.5f, 0.7f), m.Vine); // ปุ่มใต้แผ่น
            knot.AddComponent<RideableSurface>(); // ให้ผู้เล่นขยับตาม

            var swing = pivot.AddComponent<PendulumSwing>(); // ระบบแกว่ง
            SetFields(swing, // ตั้งค่าการแกว่ง
                ("swingAxis", Vector3.right), // แกว่งรอบแกน X (ไปตาม Z)
                ("amplitudeDegrees", amplitudeDegrees), // มุมแกว่ง
                ("periodSeconds", period), // คาบ
                ("phaseSeconds", phase), // เฟส
                ("keepUpright", knot.transform)); // ให้ที่เหยียบตั้งตรง

            HangFrame(c, m, name, pivotPosition, trunkOffsetX); // เถาวัลย์ห้อยจากเรือนยอด
        }

        /// <summary>
        /// ดอก Rainbell แกว่งเหนือทาง: ก้านกับดอกสีฟ้าที่ trigger ส่งผู้เล่นกลับจุดเกิด. แกว่งซ้ายขวาขวางทาง.
        /// </summary>
        private static void RainbellFlower(Context c, RainforestMats m, string name, Vector3 pivotPosition, float stemLength, // สร้างดอก Rainbell
            float amplitudeDegrees, float period, float phase, float trunkOffsetX) // มุม คาบ เฟส
        {
            var pivot = new GameObject(name + "_Pivot"); // object จุดหมุน
            pivot.transform.SetParent(c.Course, false); // ใส่ในเส้นทาง
            pivot.transform.position = pivotPosition; // วางจุดหมุน
            Prim(PrimitiveType.Cylinder, "Stem", pivot.transform, new Vector3(0f, -stemLength * 0.5f, 0f), new Vector3(0.12f, stemLength * 0.5f, 0.12f), m.Vine); // ก้านดอก

            var bell = new GameObject("Bell"); // object ดอก
            bell.transform.SetParent(pivot.transform, false); // ใส่ใต้จุดหมุน
            bell.transform.localPosition = new Vector3(0f, -stemLength, 0f); // ปลายก้าน
            var hit = bell.AddComponent<SphereCollider>(); // ทรงกลมโดน
            hit.isTrigger = true; // เป็น trigger
            hit.radius = BellHitRadius; // รัศมีโดน
            KillVolume trap = bell.AddComponent<KillVolume>(); // โดนแล้วกลับจุดเกิด
            c.Result.Hazards.Add(trap); // บันทึกเป็นอันตรายของด่าน
            if (PlacePrefab(RainbellHeadPrefabPath, bell.transform, bell.transform.position + Vector3.up * 0.55f, RainbellHeadWidth, // วางหัว Rainbell Meshy
                    hangFromTop: true) != null) // ห้อยจากด้านบน
            {
                hit.center = new Vector3(0f, -BellHitDrop, 0f); // เลื่อนจุดโดนลงตามโมเดล
            }
            else // ไม่มีโมเดล ใช้รูปทรงพื้นฐาน
            {
                Prim(PrimitiveType.Sphere, "Dome", bell.transform, new Vector3(0f, 0.1f, 0f), new Vector3(1.1f, 1.0f, 1.1f), m.Bell); // โดมดอก
                Prim(PrimitiveType.Cylinder, "Rim", bell.transform, new Vector3(0f, -0.38f, 0f), new Vector3(1.4f, 0.05f, 1.4f), m.BellRim); // ขอบดอก
                Prim(PrimitiveType.Sphere, "Clapper", bell.transform, new Vector3(0f, -0.5f, 0f), new Vector3(0.28f, 0.28f, 0.28f), c.In.WhiteMaterial); // ลูกตุ้มในดอก
            }

            var swing = pivot.AddComponent<PendulumSwing>(); // ระบบแกว่ง
            SetFields(swing, // ตั้งค่าการแกว่ง
                ("swingAxis", Vector3.forward), // แกว่งรอบแกน Z (ซ้ายขวา)
                ("amplitudeDegrees", amplitudeDegrees), // มุมแกว่ง
                ("periodSeconds", period), // คาบ
                ("phaseSeconds", phase)); // เฟส

            HangFrame(c, m, name, pivotPosition, trunkOffsetX); // เถาวัลย์ห้อยจากเรือนยอด
        }

        /// <summary>
        /// Rainbell แกว่ง (ก้าน BellStemLength) วางตามตำแหน่งทรงกลมโดนตอนนิ่ง <paramref name="hitCentre"/>.
        /// จุดหมุนอยู่เหนือมัน.
        /// </summary>
        private static void RainbellAt(Context c, RainforestMats m, string name, Vector3 hitCentre, float amplitudeDegrees, // วาง Rainbell ตามจุดโดน
            float period, float phase, float trunkOffsetX) // คาบ เฟส ระยะลำต้น
        {
            Vector3 pivot = hitCentre + Vector3.up * (BellHitDrop + BellStemLength); // คำนวณจุดหมุนด้านบน
            RainbellFlower(c, m, name, pivot, BellStemLength, amplitudeDegrees, period, phase, trunkOffsetX); // สร้างดอก
        }

        /// <summary>ความสูงเถาวัลย์ที่จุดหมุนห้อยอยู่ (หายเข้าไปในหมอกเรือนยอด).</summary>
        private const float HangVineHeight = 10f; // ความยาวเถาวัลย์ห้อย

        /// <summary>
        /// เถาวัลย์ห้อยจากเรือนยอดลงมาถึงจุดหมุน ให้จุดหมุนมีที่แขวนโดยไม่มีลำต้นบนทาง. ตกแต่งเท่านั้น.
        /// <paramref name="trunkOffsetX"/> เก็บไว้ตามผังของผู้เรียก; ตอนนี้ไม่มีอะไรตั้งข้างทาง.
        /// </summary>
        private static void HangFrame(Context c, RainforestMats m, string name, Vector3 pivotPosition, float trunkOffsetX) // สร้างเถาวัลย์ห้อย
        {
            MeshyPropBaker.PropMesh vine = MeshyPropBaker.BakeProp("Rainforest/Vine", "Vine", MeshyPropBaker.ZUp); // โหลดโมเดลเถาวัลย์
            if (vine != null) // มีโมเดล
                MeshyPropBaker.PlaceProp(vine, name + "_HangVine", c.Scenery, pivotPosition, new Vector3(0.7f, HangVineHeight, 0.7f)); // วางเถาวัลย์ขึ้นไปด้านบน
            else // ไม่มีโมเดล
                Prim(PrimitiveType.Cylinder, name + "_HangVine", c.Scenery, pivotPosition + Vector3.up * (HangVineHeight * 0.5f), // ใช้ทรงกระบอกแทน
                    new Vector3(0.14f, HangVineHeight * 0.5f, 0.14f), m.Vine); // ขนาดและสี
        }

        /// <summary>ต้นปีน: ลำต้นเปลือกไม้จากแม่น้ำถึง <paramref name="topY"/> มีพุ่ม KayKit บนยอด (ตกแต่งเท่านั้น).</summary>
        private static void ClimbTree(Context c, RainforestMats m, string name, float x, float z, float topY) // สร้างต้นปีน
        {
            float bottom = RiverTopY - 1f; // ก้นลำต้นใต้น้ำ
            float height = topY - bottom; // ความสูงลำต้น
            Prim(PrimitiveType.Cylinder, name + "_Trunk", c.Scenery, new Vector3(x, bottom + height * 0.5f, z), // ลำต้น
                new Vector3(0.9f, height * 0.5f, 0.9f), m.Bark); // ขนาดและสีเปลือก
            GameObject crown = PlaceModel("Bush_1_A", new Vector3(x, topY, z), new Vector3(0f, (z * 47f) % 360f, 0f), Vector3.one, m.PaletteTree, c.Scenery); // พุ่มบนยอด
            if (crown == null) return; // ไม่มีโมเดลพุ่ม จบ
            Bounds b = RendererBounds(crown); // ขอบเขตพุ่ม
            if (b.size.x > 0.01f) crown.transform.localScale = Vector3.one * (ClimbCrownWidth / b.size.x); // ปรับขนาดให้กว้างตามกำหนด
            b = RendererBounds(crown); // วัดขอบเขตใหม่
            crown.transform.position += new Vector3(x - b.center.x, topY - b.min.y - 0.6f, z - b.center.z); // จัดพุ่มให้อยู่กลางยอดลำต้น
        }

        /// <summary>
        /// กิ่งแนวนอนที่กึ่งกลางผิวบนอยู่ที่ <paramref name="topCenter"/> ทอดไปตาม <paramref name="direction"/>.
        /// ใช้โมเดล Meshy (กิ่งผุใช้โมเดลกิ่งผุ) ไม่งั้นทรงกระบอกแบน.
        /// </summary>
        private static GameObject Branch(Context c, string name, Vector3 topCenter, Vector3 direction, float visualLength, // สร้างกิ่ง
            float width, float colliderLengthFraction, Material material) // ความกว้าง สัดส่วน collider และ material
        {
            var root = new GameObject(name); // object หลักของกิ่ง
            root.transform.SetParent(c.Course, false); // ใส่ในเส้นทาง
            root.transform.SetPositionAndRotation(topCenter, Quaternion.LookRotation(direction, Vector3.up)); // วางและหันตามทิศกิ่ง

            var box = root.AddComponent<BoxCollider>(); // collider ที่เหยียบ
            box.size = new Vector3(width * 0.8f, 0.3f, visualLength * colliderLengthFraction); // ขนาด collider
            box.center = new Vector3(0f, -0.15f, 0f); // ผิวบนตรงกับ topCenter

            var visual = new GameObject("Visual"); // object หน้าตา
            visual.transform.SetParent(root.transform, false); // ใส่ใต้กิ่ง
            bool rotten = material != null && material.name.Contains("Rotten"); // เป็นกิ่งผุไหม
            MeshyPropBaker.PropMesh limb = rotten ? RottenBranchModel() : MeshyPropBaker.BakeProp("Rainforest/Branch", "Branch", MeshyPropBaker.ZUp); // เลือกโมเดลกิ่ง
            if (limb != null) // มีโมเดล
            {
                const float limbDepth = 0.8f; // ความหนาโมเดลกิ่ง
                bool alongX = limb.Size.x >= limb.Size.z; // ด้านยาวของโมเดลอยู่ตาม X ไหม
                MeshyPropBaker.PlaceProp(limb, "Limb", visual.transform, new Vector3(0f, -limbDepth, 0f), // วางโมเดลใต้ผิวเดิน
                    alongX ? new Vector3(visualLength, limbDepth, width) : new Vector3(width, limbDepth, visualLength), // ขนาดตามแนวโมเดล
                    alongX ? new Vector3(0f, 90f, 0f) : Vector3.zero); // หมุน 90 องศาถ้ายาวตาม X
            }
            else // ไม่มีโมเดล
            {
                Prim(PrimitiveType.Cylinder, "Limb", visual.transform, new Vector3(0f, -0.25f, 0f), // ทรงกระบอกแกนตามกิ่ง หนา 0.5 m
                    new Vector3(width, visualLength * 0.5f, 0.5f), material, // ขนาดและ material
                    Quaternion.LookRotation(Vector3.up, Vector3.forward).eulerAngles); // หมุนให้นอนตาม Z
            }
            return root; // คืนกิ่ง
        }

        /// <summary>โมเดลกิ่งผุ Meshy (Rainforest/RottenBranch) หรือ null ถ้ายังไม่ได้ดาวน์โหลด.</summary>
        private static MeshyPropBaker.PropMesh RottenBranchModel() // โหลดโมเดลกิ่งผุ
            => MeshyPropBaker.BakeProp("Rainforest/RottenBranch", "RottenBranch", MeshyPropBaker.ZUp); // bake โมเดลกิ่งผุ

        /// <summary>ทำให้กิ่งเป็นกิ่งผุ: ไม้ซีดมีจุดผุ หักเมื่อยืนนานเกิน.</summary>
        private static void MakeRotten(GameObject branch, RainforestMats m, float topY) // ทำกิ่งให้ผุหักได้
        {
            Transform visual = branch.transform.Find("Visual"); // ส่วนหน้าตาของกิ่ง
            if (RottenBranchModel() == null) // ไม่มีโมเดลกิ่งผุ ใส่จุดผุแทน
            {
                Prim(PrimitiveType.Cylinder, "RotSpotA", visual, new Vector3(0.1f, 0.012f, -0.45f), new Vector3(0.32f, 0.012f, 0.32f), m.RotSpot); // จุดผุ A
                Prim(PrimitiveType.Cylinder, "RotSpotB", visual, new Vector3(-0.12f, 0.012f, 0.4f), new Vector3(0.28f, 0.012f, 0.28f), m.RotSpot); // จุดผุ B
            }

            branch.AddComponent<RideableSurface>(); // ให้ผู้เล่นขยับตาม
            var platform = branch.AddComponent<CollapsingPlatform>(); // ระบบหัก
            SetFields(platform, // ตั้งค่าการหัก
                ("standSeconds", RottenBranchStandSeconds), // เวลายืนก่อนหัก
                ("requireContinuousStand", true), // ต้องยืนต่อเนื่อง
                ("visual", visual), // ส่วนที่ตก
                ("shakeAmplitude", 0.05f), // ความแรงสั่น
                ("fallSeconds", 0.5f), // เวลาตก
                ("fallDistance", topY - RiverTopY + 1.5f), // ตกลงใต้น้ำ
                ("tiltDegrees", 25f), // เอียงตอนตก
                ("returnSeconds", 1.2f)); // เวลากลับคืน
        }

        // ------------------------------------------------------------------ scenery

        /// <summary>
        /// หน้าผามอส ต้นไม้ยักษ์ และหินในแม่น้ำสองฝั่ง (ตกแต่ง material ร่วม ไม่มีเงา). ผลเหมือนเดิมทุกครั้งตาม <paramref name="seed"/>.
        /// </summary>
        private static void RainforestScenery(Context c, RainforestMats m, float zMin, float zMax, int seed) // สร้างฉากรอบด่าน
        {
            var rng = new System.Random(seed); // สุ่มแบบ seed คงที่
            string[] trees = { "Tree_4_C", "Tree_5_F", "Tree_7_C", "Tree_2_E", "Tree_6_C" }; // โมเดลต้นไม้
            string[] cliffs = { "Rock_1_J", "Rock_1_K", "Rock_1_L", "Rock_1_M", "Rock_5_H" }; // โมเดลหน้าผา
            string[] boulders = { "Rock_5_G", "Rock_5_F", "Rock_5_E", "Rock_1_H", "Rock_1_I" }; // โมเดลหินก้อน

            for (float z = zMin; z <= zMax; z += 12f) // วางทุก 12 m ตามทาง
            {
                for (int s = 0; s < 2; s++) // สองฝั่ง
                {
                    float side = s == 0 ? -1f : 1f; // ซ้ายหรือขวา

                    GrassIsland(c, "Bank_" + (side < 0f ? "L_" : "R_") + z, side * (BankInnerX + BankWidth * 0.5f), BankTopY, // ตลิ่งหญ้า
                        z + 6f, BankWidth, 12.2f, BankBottomY); // ตำแหน่ง Z ขนาด และก้น

                    PlacePrefab(RainbellPlantPrefabPath, c.Scenery, // ต้น Rainbell ริมน้ำ
                        new Vector3(side * (BankInnerX + 1.5f + (float)rng.NextDouble() * 2f), BankTopY, z + 3f + (float)rng.NextDouble() * 4f), // ตำแหน่งสุ่มริมตลิ่ง
                        RainbellPlantWidth, null, side < 0f ? 0f : 180f); // ขนาดและหันเข้าทาง

                    PlaceModel(trees[rng.Next(trees.Length)], // ต้นไม้ยักษ์ห่างจากทาง
                        new Vector3(side * (19f + (float)rng.NextDouble() * 8f), -3f, z + (float)rng.NextDouble() * 6f), // ตำแหน่งสุ่ม
                        new Vector3(0f, (float)rng.NextDouble() * 360f, 0f), Vector3.one * (2.0f + (float)rng.NextDouble() * 0.8f), // หมุนและขนาดสุ่ม
                        m.PaletteTree, c.Scenery); // สีและที่เก็บ

                    PlaceModel(cliffs[rng.Next(cliffs.Length)], // หน้าผามอสด้านหลัง
                        new Vector3(side * (34f + (float)rng.NextDouble() * 8f), -5f, z + (float)rng.NextDouble() * 6f), // ตำแหน่งสุ่ม
                        new Vector3(0f, (float)rng.NextDouble() * 360f, 0f), Vector3.one * (4.5f + (float)rng.NextDouble() * 1.5f), // หมุนและขนาดสุ่ม
                        m.PaletteRock, c.Scenery); // สีและที่เก็บ

                    PlaceModel(boulders[rng.Next(boulders.Length)], // หินโผล่จากแม่น้ำข้างทาง
                        new Vector3(side * (8f + (float)rng.NextDouble() * 5f), RiverTopY - 0.6f, z + (float)rng.NextDouble() * 8f), // ตำแหน่งสุ่ม
                        new Vector3(0f, (float)rng.NextDouble() * 360f, 0f), Vector3.one * (2.5f + (float)rng.NextDouble() * 1.0f), // หมุนและขนาดสุ่ม
                        m.PaletteRock, c.Scenery); // สีและที่เก็บ
                }
            }
        }
    }
}
#endif
```

</details>

<details>
<summary><b>MapLevelBuilder.Valley.cs</b> (1158 บรรทัด)</summary>

```csharp
using System.Collections.Generic; // ใช้ List
#if UNITY_EDITOR
using UnityEditor; // ใช้ API ของ Editor
using UnityEngine; // API หลักของ Unity
using WeatherForSale.Obby; // คอมโพเนนต์ของด่าน obby

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor ของเกม
{
    /// <summary>
    /// Valley layouts (story 004), both along +Z from the start pad at the origin.
    /// Level 1 "Canyon glide": glide (GlideZone / GlideMode) through a walled canyon in three legs split by two
    /// landing ledges, past hawks, arches, an overhang and spires; Shard in a side alcove. Walls, rock and river kill.
    /// Level 2 "Fans and wind vents" (ใบพัดและช่องลม): mesa pillars over a cloud chasm, fans, vents and two
    /// swinging bridge pairs. Reach used (moveSpeed 6, jumpSpeed 9, gravity 25): 4.3 m flat, 4.0 m with +0.5 m,
    /// 3.5 m with +1.0 m. Rule: no kill trigger (fan blade) inside a wind zone or vent column.
    /// </summary>
    internal static partial class MapLevelBuilder // ตัวสร้างด่าน (แบ่งไฟล์ตามแผนที่)
    {
        /// <summary>Bottom of the mesa pillars, just inside the cloud slab (its top is at -60).</summary>
        private const float ValleyBottomY = -61f; // ก้นเสาหินเมซา อยู่ในชั้นเมฆ

        private const float ValleyFogDensity = 0.009f; // ความหนาของหมอก
        private static readonly Color ValleyFogColor = new Color(0.86f, 0.90f, 0.98f); // สีหมอกฟ้าอมขาว

        /// <summary>Walkable box side of a floating rock as a fraction of its footprint.</summary>
        private const float FloatingRockWalkFraction = 0.75f; // สัดส่วนพื้นที่ยืนได้ของหินลอย

        /// <summary>Thickness of a floating rock's hill block, metres.</summary>
        private const float FloatingRockThickness = 1.8f; // ความหนาของหินลอย

        /// <summary>Columns of wind vents lift for this long above their grate (metres).</summary>
        private const float VentColumnWidth = 2.2f; // ความกว้างเสาลมของช่องลม

        /// <summary>Side of the Valley checkpoint pads, metres (was 5; smaller safe pads for the difficulty pass).</summary>
        private const float ValleyCheckpointSize = 4f; // ขนาดแท่นจุดเซฟในหุบเขา

        // ---- crumbling rocks (CollapsingPlatform) ----

        /// <summary>Seconds a secret-branch crumbling rock holds (shorter than the main path).</summary>
        private const float ValleySecretCrumbleStandSeconds = 0.7f; // เวลาที่หินร่วนทางลับยืนได้ก่อนพัง

        /// <summary>How far a crumbling rock drops before it vanishes, metres.</summary>
        private const float ValleyCrumbleFallDistance = 9f; // ระยะที่หินร่วนตกลงก่อนหาย

        /// <summary>Seconds a crumbled rock stays gone before it rises back.</summary>
        private const float ValleyCrumbleGoneSeconds = 2.5f; // เวลาที่หินร่วนหายไปก่อนกลับ

        /// <summary>Seconds a crumbled rock takes to rise back into place.</summary>
        private const float ValleyCrumbleReturnSeconds = 1.0f; // เวลาที่หินร่วนลอยกลับที่เดิม

        /// <summary>Peak shake of a crumbling rock's visual during its warning, metres (bigger than the mushroom default so it reads at a distance).</summary>
        private const float ValleyCrumbleShake = 0.09f; // แรงสั่นเตือนของหินร่วน

        /// <summary>Degrees a crumbling rock's visual tilts while it falls away.</summary>
        private const float ValleyCrumbleTiltDegrees = 18f; // มุมเอียงตอนหินร่วนตก

        // ---- fans ----

        /// <summary>Gap between a giant fan's blade tip and its support tower, metres (keeps the blades out of the tower).</summary>
        private const float ValleyFanTowerClearance = 1.1f; // ระยะห่างปลายใบพัดกับเสาค้ำ

        /// <summary>Sweeper (flat fan on a raft): height of the blades' underside above the deck, metres.</summary>
        private const float ValleySweeperBladeBottom = 0.2f; // ความสูงใต้ใบพัดกวาดเหนือพื้นแพ

        /// <summary>Sweeper blade thickness, metres (top at 0.5 m: a normal jump, apex 1.6 m, clears it).</summary>
        private const float ValleySweeperBladeThickness = 0.3f; // ความหนาใบพัดกวาด (กระโดดข้ามได้)

        /// <summary>Sweeper blade width (across the direction it sweeps), metres.</summary>
        private const float ValleySweeperBladeWidth = 0.35f; // ความกว้างใบพัดกวาด

        /// <summary>Radius of the sweeper's central post; the blades start here, metres.</summary>
        private const float ValleySweeperHubRadius = 0.2f; // รัศมีแกนกลางของใบพัดกวาด

        // ---- bridges ----

        /// <summary>Length of one bridge plank along the deck, metres. A missing plank pair is a 1.2 m hole you must hop.</summary>
        private const float ValleyPlankLength = 0.6f; // ความยาวแผ่นไม้สะพานหนึ่งแผ่น
        /// <summary>Swing of each bridge section, degrees (steady): reach about 2.7 m on the 12 m ropes.</summary>
        private const float Valley2PairSwingDegrees = 13f; // มุมแกว่งของสะพานแต่ละท่อน
        /// <summary>Gap left between the two sections of a zone when they meet, metres (they never overlap).</summary>
        private const float Valley2PairMeetGap = 0.15f; // ช่องว่างตอนสะพานสองท่อนแกว่งมาชนกัน
        /// <summary>Meshy bridge plank drawn this tall (board plus its rope posts), metres.</summary>
        private const float ValleyPlankModelHeight = 0.5f; // ความสูงโมเดลแผ่นไม้สะพาน
        /// <summary>Height of the board's top above the plank model's bottom, metres (it sits on the deck surface).</summary>
        private const float ValleyPlankModelBoardTop = 0.27f; // ความสูงผิวไม้จากก้นโมเดล

        // ---- level 2 tuning ----

        /// <summary>Level 2 bridge gust speed, m/s (decks are 2.2 m wide).</summary>
        private const float Valley2BridgeGustSpeed = 1.5f; // ความเร็วลมบนสะพาน (เดิม 3.4 แรงเกินไป)
        /// <summary>Level 2 bridges: rope length (metres). Longer ropes = a longer, slower arc.</summary>
        private const float Valley2BridgeRope = 12f; // ความยาวเชือกสะพาน
        /// <summary>Level 2 bridges: deck end to pad edge at the widest swing, metres (the deck never touches a pad).</summary>
        private const float Valley2BridgeClearance = 0.7f; // ระยะห่างปลายสะพานกับขอบแท่นตอนแกว่งสุด
        /// <summary>Level 2 bridges: deck width, metres.</summary>
        private const float Valley2BridgeDeckWidth = 2.2f; // ความกว้างพื้นสะพาน
        /// <summary>Level 2: the static rock between the two bridges (Z depth; 2.6 m wide), metres.</summary>
        private const float Valley2MidRockSize = 2.6f; // ความลึกหินนิ่งระหว่างสองสะพาน
        /// <summary>Level 2: finish deck centre past the vent-3 landing centre, metres (deck starts 2.2 m past the vent column).</summary>
        private const float Valley2FinishAfterLanding = 7.8f; // ระยะจากจุดลงช่องลม 3 ถึงเส้นชัย
        /// <summary>
        /// Bridge 1 swing: amplitude 10 - 18 deg drifting over 9.7 s, average period 4.0 s sped up / slowed by a
        /// 0.5 rad wobble over 6.1 s (single swings about 3 - 6 s). Boarding gap at the smallest swing 2.3 m.
        /// </summary>
        private static readonly BridgeSwing Valley2Bridge1Swing = new BridgeSwing(14f, 4f, 4.0f, 9.7f, 0.5f, 6.1f, 0f); // ค่าแกว่งของสะพาน 1
        /// <summary>
        /// Bridge 2 swing: amplitude 12 - 18 deg over 8.3 s, average period 4.6 s with a 0.4 rad wobble over 7.7 s
        /// (single swings about 3.7 - 6 s), 1.3 s offset. Boarding gap at the smallest swing 1.9 m.
        /// </summary>
        private static readonly BridgeSwing Valley2Bridge2Swing = new BridgeSwing(15f, 3f, 4.6f, 8.3f, 0.4f, 7.7f, 1.3f); // ค่าแกว่งของสะพาน 2

        /// <summary>Tuning of an <see cref="IrregularSwing"/> bridge (degrees, seconds, radians).</summary>
        private readonly struct BridgeSwing // ค่าการแกว่งของสะพาน
        {
            public readonly float BaseAmplitude, AmplitudeVariation, Period, AmplitudePeriod, Wobble, WobblePeriod, Phase; // ค่าแอมพลิจูด คาบ การส่าย และเฟส

            public BridgeSwing(float baseAmplitude, float amplitudeVariation, float period, float amplitudePeriod, // ตัวสร้างค่าการแกว่ง
                float wobble, float wobblePeriod, float phase) // พารามิเตอร์การส่ายและเฟส
            {
                BaseAmplitude = baseAmplitude; // แอมพลิจูดพื้นฐาน
                AmplitudeVariation = amplitudeVariation; // แอมพลิจูดที่เปลี่ยนได้
                Period = period; // คาบการแกว่ง
                AmplitudePeriod = amplitudePeriod; // คาบที่แอมพลิจูดเปลี่ยน
                Wobble = wobble; // ขนาดการส่ายจังหวะ
                WobblePeriod = wobblePeriod; // คาบของการส่าย
                Phase = phase; // เฟสเริ่มต้น
            }

            /// <summary>Widest swing, degrees.</summary>
            public float MaxAmplitude => BaseAmplitude + Mathf.Abs(AmplitudeVariation); // มุมแกว่งกว้างสุด
        }

        // ---- level 1: canyon glide ----

        /// <summary>Canyon floor (river bed) height, metres. The river kill slab's top is <see cref="GlideFloorKillTop"/>.</summary>
        private const float GlideFloorY = -12f; // ความสูงพื้นหุบเขา (ท้องแม่น้ำ)
        private const float GlideFloorKillTop = -11.8f; // ยอดแผ่นตายเหนือแม่น้ำ
        /// <summary>Top of the canyon walls, metres (far above every glide ceiling: no flying over).</summary>
        private const float GlideWallTopY = 24f; // ยอดกำแพงหุบเขา (บินข้ามไม่ได้)
        private const float GlideWallThickness = 6f; // ความหนากำแพงหุบเขา
        /// <summary>Canyon walls are built in blocks this long along Z, metres.</summary>
        private const float GlideWallSegment = 3f; // ความยาวกำแพงแต่ละท่อน
        /// <summary>Kill triggers sit this far inside the visible rock faces, metres (a graze is forgiven).</summary>
        private const float GlideKillInset = 0.2f; // ระยะที่ตัวตายอยู่ลึกเข้าไปในหิน (เฉี่ยวได้)
        // A darker strata band on every wall block, above any head height.
        private const float GlideWallBandY = 7f, GlideWallBandHeight = 1.2f, GlideWallBandProtrude = 0.15f, GlideWallBandDepth = 0.5f; // ความสูงและขนาดแถบชั้นหินสีเข้ม
        /// <summary>The canyon runs from behind the start pad to the far edge of the finish pad (level 2 joins on there when merged).</summary>
        private const float GlideCourseStartZ = -9f, GlideCourseEndZ = 177f; // จุดเริ่มและจุดจบของหุบเขา
        /// <summary>Glide ceiling (feet) above each launch edge, metres.</summary>
        private const float GlideCeilingAboveLaunch = 2.5f; // เพดานร่อนเหนือขอบจุดกระโดด
        /// <summary>Landing zones reach this far above the leg's ceiling, metres.</summary>
        private const float GlideLandingHeadroom = 2f; // โซนลงจอดสูงเกินเพดานเท่านี้
        /// <summary>Landing ledge pads (checkpoint / finish) are this square, metres; an apron of <see cref="GlideApronLength"/> lies in front.</summary>
        private const float GlideLedgeSize = 6f; // ขนาดแท่นลงจอด
        private const float GlideApronLength = 4f; // ความยาวลานหน้าแท่นลงจอด
        // Launch trigger: starts this far past the edge, this deep, from this far below to this far above the pad top.
        private const float GlideLaunchGap = 0.4f, GlideLaunchDepth = 3.6f, GlideLaunchBelow = 6f, GlideLaunchAbove = 3f; // ขนาดและตำแหน่งตัวเริ่มร่อน
        private const float GlideRiverWidth = 3.2f; // ความกว้างแม่น้ำ
        /// <summary>Hawk kill box (wingspan, height, length), metres; the model's wings reach 2.6 m.</summary>
        private static readonly Vector3 HawkHitbox = new Vector3(1.5f, 0.45f, 0.8f); // ขนาดกล่องชนของเหยี่ยว

        /// <summary>A canyon control point: centre X and the half-widths to the left / right wall faces at Z.</summary>
        private readonly struct CanyonPoint // จุดควบคุมรูปร่างหุบเขา
        {
            public readonly float Z, X, HalfLeft, HalfRight; // ตำแหน่ง z, กึ่งกลาง x และครึ่งความกว้างซ้ายขวา

            public CanyonPoint(float z, float x, float halfLeft, float halfRight) // ตัวสร้างจุดควบคุม
            {
                Z = z; X = x; HalfLeft = halfLeft; HalfRight = halfRight; // เก็บค่าทั้งหมด
            }
        }

        /// <summary>
        /// Level 1 canyon (interpolated linearly between points, sampled per wall block). Pinches: z 27 - 36
        /// (half-width 3.8), 105.5 - 111 and 149 - 156 (3.4). Side alcove on the left z 78 - 93 (5 m deep).
        /// Ledges: z 46 - 58 and 117 - 129 (half-width 4.5).
        /// </summary>
        private static readonly CanyonPoint[] Valley1Canyon = // จุดควบคุมหุบเขาด่าน 1
        {
            new CanyonPoint(-9f, 0f, 5f, 5f), // หลังแท่นเริ่ม
            new CanyonPoint(4f, 0f, 5f, 5f), // ปากหุบเขา
            new CanyonPoint(10f, 1f, 7f, 7f), // หุบเขากว้างขึ้น
            new CanyonPoint(22f, 2.5f, 7f, 7f), // ก่อนช่องแคบ 1
            new CanyonPoint(27f, 2f, 3.8f, 3.8f), // ช่องแคบ 1 เริ่ม
            new CanyonPoint(36f, 1f, 3.8f, 3.8f), // ช่องแคบ 1 จบ
            new CanyonPoint(41f, -0.5f, 6f, 6f), // กว้างขึ้นก่อนแท่นลงจอด 1
            new CanyonPoint(46f, -2f, 4.5f, 4.5f), // แท่นลงจอด 1 เริ่ม
            new CanyonPoint(58f, -2f, 4.5f, 4.5f), // แท่นลงจอด 1 จบ
            new CanyonPoint(64f, -0.5f, 6f, 6f), // ช่วงร่อนที่ 2
            new CanyonPoint(74f, 2f, 6.5f, 6.5f), // ก่อนซอกหลบด้านซ้าย
            new CanyonPoint(77.9f, 2f, 6f, 6f), // ก่อนซอกหลบทันที
            new CanyonPoint(78f, 2f, 11f, 6f), // ซอกหลบซ้ายลึก 5 m เริ่ม
            new CanyonPoint(92.9f, 1.4f, 11f, 6f), // ซอกหลบซ้ายจบ
            new CanyonPoint(93f, 1.4f, 6f, 6f), // หลังซอกหลบ
            new CanyonPoint(103f, 0.5f, 6f, 6f), // ก่อนช่องแคบ 2
            new CanyonPoint(105.5f, 0f, 3.4f, 3.4f), // ช่องแคบ 2 เริ่ม
            new CanyonPoint(111f, 0f, 3.4f, 3.4f), // ช่องแคบ 2 จบ
            new CanyonPoint(117f, -1f, 4.5f, 4.5f), // แท่นลงจอด 2 เริ่ม
            new CanyonPoint(129f, -1f, 4.5f, 4.5f), // แท่นลงจอด 2 จบ
            new CanyonPoint(134f, 0f, 6.5f, 6.5f), // ช่วงร่อนที่ 3
            new CanyonPoint(144f, 2f, 6.5f, 6.5f), // ก่อนช่องแคบ 3
            new CanyonPoint(149f, 2f, 3.4f, 3.4f), // ช่องแคบ 3 เริ่ม
            new CanyonPoint(156f, 1f, 3.4f, 3.4f), // ช่องแคบ 3 จบ
            new CanyonPoint(160f, 0f, 6f, 6f), // กว้างขึ้นก่อนเส้นชัย
            new CanyonPoint(166f, 0f, 4.5f, 4.5f), // แท่นเส้นชัยเริ่ม
            new CanyonPoint(177f, 0f, 4.5f, 4.5f), // ปลายหุบเขา
        };

        private sealed class ValleyMats // ชุด material ของหุบเขา
        {
            // The KayKit hills / rocks keep their palette; this tint turns the green grass top golden-orange and the grey rock body orange.
            public readonly Material PadRock = PaletteMat("Obby_VY_PaletteSandstone", new Color(1.7f, 1.0f, 0.42f)); // หินแท่นสีหินทรายส้มทอง
            // Crumbling rocks: darker, redder sandstone so they read as different before you step on them.
            public readonly Material CrumbleRock = PaletteMat("Obby_VY_PaletteCrumble", new Color(1.15f, 0.52f, 0.34f)); // หินร่วนสีแดงเข้มกว่า ดูออกว่าจะพัง
            public readonly Material DryTree = PaletteMat("Obby_VY_PaletteDryTree", new Color(0.95f, 1.0f, 0.55f)); // ต้นไม้แห้ง
            public readonly Material Pillar = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_Sandstone", new Color(0.85f, 0.50f, 0.30f)); // เสาหินทราย
            public readonly Material Tower = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_TowerRock", new Color(0.72f, 0.42f, 0.26f)); // เสาค้ำใบพัดและสะพาน
            public readonly Material FanBlade = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_FanBlade", new Color(0.93f, 0.95f, 1.00f)); // ใบพัดสีขาว
            public readonly Material FanHub = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_FanHub", new Color(0.45f, 0.30f, 0.22f)); // แกนใบพัด
            public readonly Material Plank = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_Plank", new Color(0.78f, 0.56f, 0.34f)); // แผ่นไม้สะพาน
            public readonly Material Rope = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_Rope", new Color(0.92f, 0.86f, 0.68f)); // เชือกสะพาน
            public readonly Material VentDark = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_VentGrate", new Color(0.16f, 0.14f, 0.18f)); // ตะแกรงช่องลมสีเข้ม
            public readonly Material VentRim = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_VentRim", new Color(0.95f, 0.90f, 0.80f)); // ขอบช่องลม
            public readonly Material Air = AirMat("Obby_VY_AirColumn", new Color(0.85f, 0.95f, 1.00f, 0.22f)); // เสาลมโปร่งแสง
            public readonly Material Streak = AirMat("Obby_VY_WindStreak", new Color(1f, 1f, 1f, 0.75f)); // เส้นลมสีขาว
            public readonly Material Shard = GlowMat("Obby_VY_Shard", new Color(0.62f, 0.22f, 1.00f), 2.2f); // ชาร์ดเรืองแสงสีม่วง
            // Level 1 glide canyon.
            public readonly Material CanyonWall = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_CanyonWall", new Color(0.82f, 0.48f, 0.29f)); // กำแพงหุบเขา
            public readonly Material CanyonBand = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_CanyonBand", new Color(0.62f, 0.35f, 0.23f)); // แถบชั้นหินสีเข้ม
            public readonly Material ArchRock = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_ArchRock", new Color(0.70f, 0.40f, 0.25f)); // หินซุ้มโค้งและเสาหิน
            public readonly Material RiverBed = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_RiverBed", new Color(0.42f, 0.30f, 0.22f)); // ท้องแม่น้ำ
            public readonly Material River = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_River", new Color(0.30f, 0.62f, 0.72f)); // น้ำในแม่น้ำ
            public readonly Material HawkBrown = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_HawkBrown", new Color(0.30f, 0.19f, 0.12f)); // ตัวเหยี่ยวสีน้ำตาล
            public readonly Material HawkWhite = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_HawkWhite", new Color(0.97f, 0.95f, 0.90f)); // ส่วนสีขาวของเหยี่ยว
            public readonly Material HawkBeak = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_HawkBeak", new Color(0.98f, 0.76f, 0.22f)); // ปากเหยี่ยวสีเหลือง
            public readonly Material GliderLeaf = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_GliderLeaf", new Color(0.90f, 0.97f, 0.74f)); // ผ้าใบเครื่องร่อน
            public readonly Material GliderFrame = ObbyTestSceneBuilder.GetOrCreateMaterial("Obby_VY_GliderFrame", new Color(0.66f, 0.50f, 0.32f)); // โครงไม้เครื่องร่อน
        }

        private static void PrepareValley(Context c, ValleyMats m) // ตั้งค่าร่วมของด่านหุบเขา
        {
            c.Result.HazardTopY = -60f; // ต่ำกว่านี้ = ตาย
            c.PadMaterial = m.PadRock; // แท่นใช้หินทราย
            RenderSettings.fog = true; // เปิดหมอก
            RenderSettings.fogMode = FogMode.ExponentialSquared; // หมอกแบบหนาขึ้นเร็วตามระยะ
            RenderSettings.fogColor = ValleyFogColor; // สีหมอก
            RenderSettings.fogDensity = ValleyFogDensity; // ความหนาหมอก
        }

        // ------------------------------------------------------------------ level 1: Canyon glide
        // Glide (GlideZone defaults): forward 8 m/s (7 climbing, 9.5 diving), A/D 6 m/s, sink 1.1, W +2.6, S -5,
        // ceiling 2.5 m above each launch edge. Heights below are feet heights.

        private static void BuildValley1(Context c) // สร้างด่าน 1: ร่อนผ่านหุบเขา
        {
            var m = new ValleyMats(); // เตรียม material
            PrepareValley(c, m); // ตั้งหมอกและค่าร่วม
            StartIsland(c, 6f, 6f, GlideFloorY); // แท่นเริ่มต้นบนหน้าผา
            GameObject glider = GliderVisual(c, m); // เครื่องร่อนของ Sam
            CanyonWalls(c, m, Valley1Canyon); // กำแพงหุบเขาสองข้าง
            CanyonFloor(c, m, Valley1Canyon); // พื้นแม่น้ำและแผ่นตาย

            // Leg 1 (launch top 0, ceiling 2.5): a tilted loop patrol, a pinch under a stone arch (underside 0.8:
            // dive to feet <= -0.4), then a figure-8 pair at two heights before the first ledge (top -2: climb back).
            GlideLaunch(c, m, "Launch_1", 0f, 0f, 3f, glider); // จุดเริ่มร่อนช่วง 1
            AddHawk(c, m, "Hawk_1_Loop", new Vector3(2.5f, 0f, 21f), HawkPattern.Loop, new Vector3(4.5f, 1.5f, 2.5f), 4.2f, 0f); // เหยี่ยวบินวนเอียง
            // Extra hawks (user: more to dodge): a sweep right after launch.
            AddHawkInCanyon(c, m, "Hawk_1_SweepEarly", 12f, 0f, -1.4f, HawkPattern.Sweep, new Vector3(4.0f, 0.4f, 0.8f), 2.8f, 0.4f); // เหยี่ยวกวาดหลังกระโดดทันที
            StoneArch(c, m, Valley1Canyon, "Arch_1", 31.5f, 3f, 0.8f, 9f); // ซุ้มหินโค้งให้มุดลอด
            AddHawk(c, m, "Hawk_1_PairLow", new Vector3(-0.35f, -3.2f, 40.5f), HawkPattern.FigureEight, new Vector3(3.0f, 0.5f, 2.0f), 4.4f, 0f); // เหยี่ยวเลข 8 ตัวล่าง
            AddHawk(c, m, "Hawk_1_PairHigh", new Vector3(-0.35f, 0.6f, 40.5f), HawkPattern.FigureEight, new Vector3(3.0f, 0.5f, 2.0f), 4.4f, 2.2f); // เหยี่ยวเลข 8 ตัวบน
            GlideLedge(c, m, Valley1Canyon, "Checkpoint_1", -2f, -2f, 54f, -2f + GlideCeilingAboveLaunch, false); // แท่นลงจอดจุดเซฟ 1 (ลาน z 47-51, แท่น 51-57)

            // Leg 2 (launch top -2, ceiling 0.5): a hawk diving across the path, the Shard alcove on the left
            // (z 78 - 93, Shard low at y -7 behind a circling hawk; climb back by gliding up), then a pinch with a
            // rock overhang from the right: thread the 2 m slot on the left, or dive under it (feet <= -2.6).
            float ceiling2 = -2f + GlideCeilingAboveLaunch; // เพดานร่อนช่วง 2
            GlideLaunch(c, m, "Launch_2", -2f, -2f, 57f, glider); // จุดเริ่มร่อนช่วง 2
            AddHawkInCanyon(c, m, "Hawk_2_SweepEarly", 63f, 0f, -3.4f, HawkPattern.Sweep, new Vector3(4.0f, 0.4f, 0.8f), 2.6f, 1.1f); // เหยี่ยวกวาดต้นช่วง 2
            AddHawk(c, m, "Hawk_2_Dive", new Vector3(1.0f, -2.0f, 70f), HawkPattern.Dive, new Vector3(4.5f, 2.3f, -5f), 3.4f, 0f, 0.45f, 6f); // เหยี่ยวพุ่งข้ามทาง
            SampleCanyon(Valley1Canyon, 84f, out float alcoveX, out _, out _); // หากึ่งกลางหุบเขาที่ซอกหลบ
            AddHawk(c, m, "Hawk_2_AlcoveGuard", new Vector3(alcoveX - 6.2f, -6.6f, 84f), HawkPattern.Loop, new Vector3(1.5f, 0f, 3.2f), 3.0f, 0.6f); // เหยี่ยวเฝ้าชาร์ดในซอกหลบ
            AddShard(c, c.MapId, new Vector3(alcoveX - 8.5f, -7.0f, 84f), m.Shard, 0.4f, 0.8f); // ชาร์ดลับในซอกหลบ
            // No updraft here (play-test): climb back from the alcove with W / hold Jump while gliding.
            SampleCanyon(Valley1Canyon, 108.25f, out float shelfX, out _, out float shelfRight); // หาตำแหน่งช่องแคบที่มีหินยื่น
            AddHawkInCanyon(c, m, "Hawk_2_EightMid", 99f, 0.3f, -2.8f, HawkPattern.FigureEight, new Vector3(3.2f, 0.6f, 2.0f), 4.0f, 0.9f); // เหยี่ยวเลข 8 กลางช่วง
            RockSlab(c, m, "Overhang_2", shelfX - 1.4f, shelfX + shelfRight + 1f, 108.25f, 2.5f, -1.0f, 8f); // หินยื่นจากผนังขวา
            AddHawkInCanyon(c, m, "Hawk_2_SweepLate", 115f, 0f, -3.2f, HawkPattern.Sweep, new Vector3(3.8f, 0.3f, 0.8f), 2.6f, 0.2f); // เหยี่ยวกวาดท้ายช่วง 2
            GlideLedge(c, m, Valley1Canyon, "Checkpoint_2", -1f, -1f, 125f, ceiling2, false); // แท่นลงจอดจุดเซฟ 2 (ลาน z 118-122, แท่น 122-128)

            // Leg 3 (launch top -1, ceiling 1.5): a stacked pair sweeping across in opposite phase (pick a height),
            // a tall rock spire mid-canyon and a low one by the right wall, a pinch under an arch (underside 0:
            // feet <= -1.2), a last diving hawk, then the finish ledge (top 0).
            float ceiling3 = -1f + GlideCeilingAboveLaunch; // เพดานร่อนช่วง 3
            GlideLaunch(c, m, "Launch_3", -1f, -1f, 128f, glider); // จุดเริ่มร่อนช่วง 3
            AddHawk(c, m, "Hawk_3_SweepLow", new Vector3(0.6f, -3.4f, 137f), HawkPattern.Sweep, new Vector3(4.2f, 0.3f, 0.8f), 3.0f, 0f); // เหยี่ยวกวาดตัวล่าง
            AddHawk(c, m, "Hawk_3_SweepHigh", new Vector3(0.6f, 0.4f, 137f), HawkPattern.Sweep, new Vector3(4.2f, 0.3f, 0.8f), 3.0f, 1.5f); // เหยี่ยวกวาดตัวบน (จังหวะตรงข้าม)
            AddHawkInCanyon(c, m, "Hawk_3_LoopMid", 132f, -0.5f, -2.2f, HawkPattern.Loop, new Vector3(3.6f, 1.2f, 2.0f), 3.8f, 1.3f); // เหยี่ยววนกลางช่วง
            RockSpire(c, m, "Spire_3a", 2.0f, 144f, 1.0f, 6f); // เสาหินสูงกลางหุบเขา
            RockSpire(c, m, "Spire_3b", 4.6f, 147.5f, 1.0f, -2.5f); // เสาหินเตี้ยข้างผนังขวา
            StoneArch(c, m, Valley1Canyon, "Arch_3", 152.5f, 3f, 0.0f, 9f); // ซุ้มหินโค้งต่ำ
            AddHawk(c, m, "Hawk_3_Dive", new Vector3(0f, -1.2f, 162f), HawkPattern.Dive, new Vector3(4.0f, 2.0f, -4.5f), 3.2f, 0.7f, 0.45f, 6f); // เหยี่ยวพุ่งตัวสุดท้าย
            GlideLedge(c, m, Valley1Canyon, "FinishPad", 0f, 0f, 174f, ceiling3, true); // แท่นเส้นชัย (ลาน z 167-171, เส้นชัย 171-177)
            SetFields(c.Course.Find("Launch_3").GetComponent<GlideZone>(), // ช่วงร่อนสุดท้าย: ผูกจุดลงจอด
                ("landingApron", c.Course.Find("FinishPad_Apron").GetComponent<Collider>()), // พื้นก่อนเส้นชัย
                ("landingPad", c.Course.Find("FinishPad").GetComponent<Collider>())); // แท่นเส้นชัย

            ValleyScenery(c, m, -20f, 180f, 4001, false); // ฉากรอบด่าน ไม่มีเส้นลม
            int hidden = CullSceneryBehindCanyonWalls(c); // ลบฉากที่ถูกกำแพงบัง
            if (hidden > 0) Debug.Log("[MapLevelBuilder] valley 1: removed " + hidden + " scenery piece(s) beside the canyon (out of sight while gliding)."); // แจ้งจำนวนที่ลบใน Console
        }

        /// <summary>
        /// The canyon walls hide everything beside them, so this removes each scenery piece along the canyon (or up to
        /// <see cref="BehindStartReach"/> before it) lying outside the walls. Saves draw calls. Returns the number removed.
        /// </summary>
        private static int CullSceneryBehindCanyonWalls(Context c) // ลบฉากที่อยู่หลังกำแพงหุบเขา
        {
            Transform group = c.Course.Find("CanyonWalls"); // หากลุ่มกำแพง
            if (group == null || c.Scenery == null) return 0; // ไม่มีกำแพงหรือฉาก ไม่ต้องทำ
            var walls = new List<Bounds>(); // ขอบเขตของกำแพงทั้งหมด
            foreach (Transform w in group) // ไล่ทุกชิ้นในกลุ่มกำแพง
            {
                if (!(w.name.StartsWith("Wall_L_") || w.name.StartsWith("Wall_R_")) || w.name.EndsWith("_Band")) continue; // เอาเฉพาะกำแพงซ้ายขวา ไม่เอาแถบ
                if (w.TryGetComponent(out Renderer wr)) walls.Add(wr.bounds); // เก็บขอบเขตกำแพง
            }
            if (walls.Count == 0) return 0; // ไม่มีกำแพง ไม่ต้องทำ
            float zMin = float.MaxValue, zMax = float.MinValue; // ช่วง z ของกำแพง
            foreach (Bounds w in walls) { zMin = Mathf.Min(zMin, w.min.z); zMax = Mathf.Max(zMax, w.max.z); } // หาช่วง z ต่ำสุดและสูงสุด

            var doomed = new List<GameObject>(); // รายการฉากที่จะลบ
            foreach (Transform piece in c.Scenery) // ไล่ทุกชิ้นฉาก
            {
                Renderer[] rs = piece.GetComponentsInChildren<Renderer>(true); // Renderer ทั้งหมดของชิ้นนี้
                if (rs.Length == 0) continue; // ไม่มีอะไรให้เห็น ข้าม
                Bounds b = rs[0].bounds; // เริ่มขอบเขตจาก Renderer แรก
                for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds); // รวมขอบเขตทุก Renderer
                // Also the big mesas behind the start pad, which the canyon's mouth hides the same way.
                if (b.center.z < zMin - BehindStartReach || b.center.z > zMax) continue; // อยู่นอกช่วงหุบเขา ข้าม
                if (OutsideWalls(b, walls, Mathf.Clamp(b.center.z, zMin, zMax))) doomed.Add(piece.gameObject); // อยู่นอกกำแพง ใส่รายการลบ
            }
            foreach (GameObject go in doomed) Object.DestroyImmediate(go); // ลบทิ้ง
            return doomed.Count; // คืนจำนวนที่ลบ
        }

        private const float BehindStartReach = 30f; // ลบฉากหลังแท่นเริ่มได้ไกลเท่านี้

        private static bool OutsideWalls(Bounds o, List<Bounds> walls, float atZ) // เช็กว่าชิ้นฉากอยู่นอกกำแพงไหม
        {
            bool left = o.center.x < 0f; // ชิ้นอยู่ฝั่งซ้ายไหม
            float near = left ? -o.max.x : o.min.x; // ด้านของชิ้นที่ใกล้เส้นกลางหุบเขา
            float innerAtZ = float.MaxValue; // ผิวในของกำแพงที่ใกล้สุด
            foreach (Bounds w in walls) // ไล่ทุกกำแพง
            {
                if ((w.center.x < 0f) != left || atZ < w.min.z - 1f || atZ > w.max.z + 1f) continue; // ข้ามกำแพงคนละฝั่งหรือคนละช่วง z
                innerAtZ = Mathf.Min(innerAtZ, left ? -w.max.x : w.min.x); // เก็บผิวในที่ใกล้เส้นกลางสุด
            }
            return innerAtZ < float.MaxValue && near >= innerAtZ + 0.3f; // นอกกำแพงถ้าเลยผิวในเกิน 0.3 m
        }

        // ------------------------------------------------------------------ level 2: Fans and wind vents

        private static void BuildValley2(Context c) // สร้างด่าน 2: ใบพัดและช่องลม
        {
            var m = new ValleyMats(); // เตรียม material
            PrepareValley(c, m); // ตั้งหมอกและค่าร่วม
            StartIsland(c, 6f, 6f, ValleyBottomY); // แท่นเริ่มต้น

            // A "Fan alley": a 1.8 m ledge with two counter-rotating fans 4.8 m apart, a sliding raft with a flat
            // sweeper fan on its deck (jump its bar while the raft slides), then a 2 m ledge with two more fans
            // only 3.2 m apart.
            Slab(c, "Ledge_A", 0f, 0.0f, 9.6f, 1.8f, 11.0f, c.In.PlatformMaterial, m.Pillar, ValleyBottomY); // หิ้งแคบ z 4.1-15.1 ช่องว่าง 1.1
            GiantFan(c, m, "Fan_1", 0f, 0.0f, 7.2f, 4.2f, 2, 60f, 0f, 1f); // ใบพัดยักษ์ 1
            GiantFan(c, m, "Fan_2", 0f, 0.0f, 12.0f, 4.2f, 2, -70f, 60f, -1f); // ใบพัดยักษ์ 2 (หมุนสวน)
            ValleySweeperRaft(c, m, "Raft_A", 0f, 0.3f, 18.8f, 3.2f, new Vector3(1.4f, 0f, 0f), 4.4f, 0f, 1.5f, 2, 125f); // แพเลื่อนมีใบพัดกวาด z 17.6-20 ช่องว่าง 2.5
            Slab(c, "Ledge_C", 0f, 0.8f, 26.0f, 2.0f, 7.0f, c.In.PlatformMaterial, m.Pillar, ValleyBottomY); // หิ้ง C z 22.5-29.5 ช่องว่าง 2.5 สูงขึ้น 0.5
            GiantFan(c, m, "Fan_3", 0f, 0.8f, 24.4f, 4.0f, 2, 78f, 30f, 1f); // ใบพัดยักษ์ 3
            GiantFan(c, m, "Fan_4", 0f, 0.8f, 27.6f, 3.6f, 2, -66f, 0f, -1f); // ใบพัดยักษ์ 4 (ใกล้กันกว่า)
            AddCheckpoint(c, "Checkpoint_1", 0f, 1.0f, 33.6f, ValleyCheckpointSize, m.Pillar, ValleyBottomY); // จุดเซฟ 1 ช่องว่าง 2.1

            // B "Vent chain": vent 1 lifts you (hover at its top), drift across a fan whose lowest blades sweep the
            // air between the vents into vent 2's column, then vent 2 drops you onto a 1.8 m ledge right into the
            // sweep of fan 6 (time the exit) and past fan 7.
            Slab(c, "Ledge_V1", 0f, 1.0f, 39.4f, 2.4f, 4.0f, c.In.PlatformMaterial, m.Pillar, ValleyBottomY); // หิ้งช่องลม 1 z 37.4-41.4 ช่องว่าง 1.8
            Vent(c, m, "Vent_1", 0f, 1.0f, 40.2f, 3.8f); // ช่องลม 1 เสาลม z 39.1-41.3 สูงถึง 4.8
            GiantFan(c, m, "Fan_5", 0f, 4.2f, 43.0f, 3.0f, 2, 52f, 0f, 1f); // ใบพัดกลางอากาศ แกน y 7.4 กวาด y 4.4-10.4
            Slab(c, "VentPad_2", 0f, 4.2f, 45.6f, 2.0f, 2.0f, c.In.PlatformMaterial, m.Pillar, ValleyBottomY); // แท่นช่องลม 2 z 44.6-46.6
            Vent(c, m, "Vent_2", 0f, 4.2f, 45.6f, 3.4f); // ช่องลม 2 เสาลม z 44.5-46.7 สูงถึง 7.6
            Slab(c, "Ledge_D", 0f, 7.2f, 52.4f, 1.8f, 7.0f, c.In.PlatformMaterial, m.Pillar, ValleyBottomY); // หิ้ง D z 48.9-55.9 ห่างเสาลม 2.2
            GiantFan(c, m, "Fan_6", 0f, 7.2f, 49.8f, 4.0f, 2, 64f, 0f, -1f); // ใบพัดยักษ์ 6 (จังหวะออกจากลม)
            GiantFan(c, m, "Fan_7", 0f, 7.2f, 53.8f, 4.0f, 2, -72f, 50f, 1f); // ใบพัดยักษ์ 7
            AddCheckpoint(c, "Checkpoint_2", 0f, 7.4f, 59.8f, ValleyCheckpointSize, m.Pillar, ValleyBottomY); // จุดเซฟ 2 ช่องว่าง 1.9

            // C "Broken bridges": two long (9.6 m) suspension bridges with an irregular swing (amplitude and tempo
            // drift, so you read each swing instead of counting beats) and a static rock between them, decks 2.2 m
            // wide with 1.2 m holes, under a +X gust. Every swing reaches its current amplitude at both ends, so a
            // boarding hop (2.3 m or less at the smallest swing, 0.7 m at the widest) comes once per swing (3 - 6 s).
            // Positions follow from the geometry; values in comments are for the tuning above.
            const float bridgeTop = 7.6f; // ความสูงพื้นสะพานตอนแกว่งสุด (เท่ายอดหิน/จุดลง)
            const string bridge1Planks = "XXXX..XXX..XXXXX"; // 16 แผ่น มีรู 1.2 m สองรู
            const string bridge2Planks = "XXX..XX..XX..XXX"; // 16 แผ่น มีรู 1.2 m สามรู
            float cp2FarEdge = 59.8f + ValleyCheckpointSize * 0.5f; // ขอบไกลของจุดเซฟ 2 (61.8)
            float deck1 = bridge1Planks.Length * ValleyPlankLength; // ความยาวสะพาน 1 (9.6)
            float reach1 = Valley2BridgeRope * Mathf.Sin(Valley2Bridge1Swing.MaxAmplitude * Mathf.Deg2Rad); // ระยะแกว่งสุดของสะพาน 1 (3.71)
            float bridge1Z = cp2FarEdge + Valley2BridgeClearance + deck1 * 0.5f + reach1; // ตำแหน่งกลางสะพาน 1 (71.0)
            float midNear = bridge1Z + reach1 + deck1 * 0.5f + Valley2BridgeClearance; // ขอบใกล้ของหินกลาง (80.2)
            float deck2 = bridge2Planks.Length * ValleyPlankLength; // ความยาวสะพาน 2
            float reach2 = Valley2BridgeRope * Mathf.Sin(Valley2Bridge2Swing.MaxAmplitude * Mathf.Deg2Rad); // ระยะแกว่งสุดของสะพาน 2
            float bridge2Z = midNear + Valley2MidRockSize + Valley2BridgeClearance + deck2 * 0.5f + reach2; // ตำแหน่งกลางสะพาน 2 (92.0)
            float landNear = bridge2Z + reach2 + deck2 * 0.5f + Valley2BridgeClearance; // ขอบใกล้ของจุดลง (101.2)
            float landZ = landNear + 1.5f; // กลางจุดลง 3x3 (102.7)

            SwingPairBridge(c, m, "Bridge_1", 0f, cp2FarEdge, midNear, bridgeTop, Valley2BridgeRope, Valley2Bridge1Swing.Period, 0f, Valley2BridgeDeckWidth); // สะพานแกว่งคู่ที่ 1
            Slab(c, "Bridge_MidRock", 0f, bridgeTop, midNear + Valley2MidRockSize * 0.5f, 2.6f, Valley2MidRockSize, // หินนิ่งระหว่างสองสะพาน
                c.In.PlatformMaterial, m.Pillar, ValleyBottomY); // หินกลาง z 80.2-82.8
            SwingPairBridge(c, m, "Bridge_2", 0f, midNear + Valley2MidRockSize, landNear, bridgeTop, Valley2BridgeRope, Valley2Bridge2Swing.Period, 1.3f, Valley2BridgeDeckWidth); // สะพานแกว่งคู่ที่ 2
            float windStart = cp2FarEdge + 1f, windEnd = landNear - 1.2f; // ช่วงที่มีลม z 62.8-100
            WindZone(c, m, "Wind_Bridges", new Vector3(0f, 9.0f, (windStart + windEnd) * 0.5f), new Vector3(12f, 8f, windEnd - windStart), // โซนลมพัดทาง +X เหนือสะพาน
                new Vector3(Valley2BridgeGustSpeed, 0f, 0f), 1.0f, 2.2f, 0.4f, 3011); // ความแรงลมและจังหวะเปิดปิด
            Slab(c, "Landing_L", 0f, 7.6f, landZ, 3.0f, 3.0f, c.In.PlatformMaterial, m.Pillar, ValleyBottomY); // แท่นลงหลังสะพาน
            Vent(c, m, "Vent_3", 0f, 7.6f, landZ, 3.6f); // ช่องลม 3 เสาลมสูงถึง 11.2

            // Finish: deck (2.2 m past the vent column), step and weather dais; nothing stands beyond it, so the
            // suction has open air around it.
            AddFinish(c, 0f, 10.6f, landZ + Valley2FinishAfterLanding, 6f, 9f, m.Pillar, ValleyBottomY, weatherDais: true); // เส้นชัยพร้อมแท่นสภาพอากาศ z 106-115

            // Secret branch off checkpoint 2 toward -X: a crumbling rock, a rock sliding along Z (across the jump)
            // and a bobbing rock, all small, 3.4 m gaps. Hidden Shard at the end.
            // (play-test: the Shard was too hard to find) two still rocks with short hops, in plain view of checkpoint 2.
            ValleyMovingRock(c, m, "Secret_1", -5.0f, 7.6f, 59.8f, 2.4f, Vector3.zero, 1f, 0f, 0f); // ทางลับ: หินนิ่ง 1 ช่องว่าง 1.8
            ValleyMovingRock(c, m, "Secret_2", -8.8f, 7.8f, 59.8f, 2.4f, Vector3.zero, 1f, 0f, 0f); // ทางลับ: หินนิ่ง 2 ช่องว่าง 1.4
            AddShard(c, c.MapId, new Vector3(-8.8f, 9.0f, 59.8f), m.Shard, 0.4f, 0.8f); // ชาร์ดลับบนหินก้อนที่ 2

            ValleyScenery(c, m, -20f, 130f, 4002); // ฉากรอบด่าน (seed 4002)
        }

        // ------------------------------------------------------------------ obstacle builders

        /// <summary>
        /// A floating rock platform that bobs up and down and turns slowly around Y (see
        /// <see cref="ValleyMovingRock"/>). A zero <paramref name="bobAmplitude"/> gives a rock that only spins.
        /// </summary>
        private static GameObject FloatingRock(Context c, ValleyMats m, string name, float x, float topY, float z, float size, // หินลอยขึ้นลงและหมุน
            float bobAmplitude, float bobPeriod, float bobPhase, float spinDegreesPerSecond) // ค่าการลอยและหมุน
            => ValleyMovingRock(c, m, name, x, topY, z, size, new Vector3(0f, bobAmplitude, 0f), bobPeriod, bobPhase, spinDegreesPerSecond); // ใช้หินเคลื่อนที่โดยเลื่อนแนวตั้ง

        /// <summary>
        /// A floating rock platform that moves back and forth (sine wave, <paramref name="travel"/> = peak offset
        /// from its home position, any direction: a bob, a sideways slider, a ferry along Z, a lift) and may turn
        /// around Y. The player is carried (RideableSurface), rotation included.
        /// Stand-in model: KayKit hill + inverted rock spire (no floating-island model; see report).
        /// </summary>
        private static GameObject ValleyMovingRock(Context c, ValleyMats m, string name, float x, float topY, float z, float size, // หินลอยที่เลื่อนไปมาและหมุนได้
            Vector3 travel, float period, float phase, float spinDegreesPerSecond) // ระยะเลื่อน คาบ เฟส และความเร็วหมุน
        {
            GameObject root = ValleyRockBody(c, m, name, x, topY, z, size, m.PadRock); // สร้างตัวหิน
            root.AddComponent<RideableSurface>(); // พาผู้เล่นไปด้วย
            if (travel.sqrMagnitude > 0.000001f) // มีระยะเลื่อนไหม
            {
                var mover = root.AddComponent<PlatformMover>(); // ตัวเลื่อนแท่น
                SetFields(mover, ("travel", travel), ("periodSeconds", period), ("phaseSeconds", phase)); // ตั้งระยะ คาบ และเฟส
            }
            if (!Mathf.Approximately(spinDegreesPerSecond, 0f)) // มีการหมุนไหม
            {
                var spinner = root.AddComponent<Spinner>(); // ตัวหมุน
                SetFields(spinner, ("axis", Vector3.up), ("degreesPerSecond", spinDegreesPerSecond), ("phaseDegrees", phase * 40f)); // หมุนรอบแกน Y
            }
            return root; // ส่งหินกลับ
        }

        /// <summary>
        /// A crumbling rock: a static floating rock in darker, redder sandstone that shakes once stepped on and
        /// falls away <paramref name="standSeconds"/> later (whether or not you are still on it), then rises back
        /// (<see cref="CollapsingPlatform"/>).
        /// </summary>
        private static GameObject ValleyCrumbleRock(Context c, ValleyMats m, string name, float x, float topY, float z, float size, float standSeconds) // สร้างหินร่วนที่พังได้
        {
            GameObject root = ValleyRockBody(c, m, name, x, topY, z, size, m.CrumbleRock); // ตัวหินสีแดง
            root.AddComponent<RideableSurface>(); // พาผู้เล่นไปด้วย
            var platform = root.AddComponent<CollapsingPlatform>(); // ทำให้พังและกลับมาได้
            SetFields(platform, // ตั้งค่าการพัง
                ("standSeconds", standSeconds), // ยืนได้นานเท่านี้
                ("requireContinuousStand", false), // แตะครั้งเดียวก็นับเวลา
                ("visual", root.transform.Find("Visual")), // ส่วนที่สั่นและตก
                ("shakeAmplitude", ValleyCrumbleShake), // แรงสั่นเตือน
                ("fallDistance", ValleyCrumbleFallDistance), // ระยะที่ตก
                ("tiltDegrees", ValleyCrumbleTiltDegrees), // มุมเอียงตอนตก
                ("goneSeconds", ValleyCrumbleGoneSeconds), // เวลาที่หายไป
                ("returnSeconds", ValleyCrumbleReturnSeconds)); // เวลาที่ลอยกลับ
            return root; // ส่งหินกลับ
        }

        /// <summary>
        /// The body shared by all floating rocks: a root at the walkable top centre with a box collider
        /// (<see cref="FloatingRockWalkFraction"/> of the footprint) and a "Visual" child holding a hill block
        /// and an inverted rock spire, both in <paramref name="material"/>.
        /// </summary>
        private static GameObject ValleyRockBody(Context c, ValleyMats m, string name, float x, float topY, float z, float size, Material material) // สร้างตัวหินลอยพื้นฐาน
        {
            var root = new GameObject(name); // วัตถุหลักที่ผิวบน
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = new Vector3(x, topY, z); // วางตำแหน่ง

            var box = root.AddComponent<BoxCollider>(); // พื้นที่ยืนได้
            box.size = new Vector3(size * FloatingRockWalkFraction, 0.5f, size * FloatingRockWalkFraction); // ขนาดพื้นเล็กกว่าตัวหิน
            box.center = new Vector3(0f, -0.25f, 0f); // ให้ผิวบนอยู่ที่ topY

            var visual = new GameObject("Visual"); // ส่วนที่มองเห็น
            visual.transform.SetParent(root.transform, false); // ติดกับหิน
            // Meshy floating island (grassy top, rock point below) for the plain rocks; crumbling rocks keep their
            // redder tint so they still read as the ones that fall.
            MeshyPropBaker.PropMesh islandModel = material == m.PadRock ? MeshyPropBaker.BakeProp("Valley/Island", "FloatingIsland", MeshyPropBaker.ZUp) : null; // หินปกติใช้โมเดลเกาะลอยจาก Meshy
            if (islandModel != null) // มีโมเดล
            {
                float height = Mathf.Max(FloatingRockThickness * 1.6f, size * 0.9f); // ความสูงโมเดลเกาะ
                MeshyPropBaker.PlaceProp(islandModel, "Island", visual.transform, Vector3.down * height, new Vector3(size, height, size)); // วางโมเดลเกาะใต้ผิวบน
                return root; // เสร็จแล้ว
            }
            GameObject island = GrassIsland(c, name + "_Island", x, topY, z, size, size, topY - FloatingRockThickness, material, visual.transform); // ไม่มีโมเดล ใช้เนินหิน KayKit
            if (island == null) // ไม่มีเนินหินด้วย
            {
                Prim(PrimitiveType.Sphere, "Rock", visual.transform, new Vector3(0f, -FloatingRockThickness * 0.5f, 0f), // ใช้ทรงกลมแทน
                    new Vector3(size, FloatingRockThickness, size), m.Pillar); // ขนาดทรงกลม
            }
            PlaceModel("Rock_4_F", new Vector3(x, topY - FloatingRockThickness + 0.1f, z), new Vector3(180f, 0f, 0f), // หินแหลมกลับหัวใต้เกาะ
                Vector3.one * (size * 0.28f), material, visual.transform); // ขนาดหินแหลม
            return root; // ส่งหินกลับ
        }

        /// <summary>The Meshy single fan blade (length along model X, flat along Y), or null to use the stand-in paddles.</summary>
        private static MeshyPropBaker.PropMesh FanBladeModel() => MeshyPropBaker.BakeProp("Valley/Fan", "FanPaddle", MeshyPropBaker.ZUp); // โมเดลใบพัด Meshy (null = ใช้ของแทน)

        /// <summary>
        /// A sliding raft (floating rock moving by <paramref name="travel"/>, sine) with a flat sweeper fan: a rotor
        /// spinning around Y with <paramref name="blades"/> low blades (kill triggers, 0.2 - 0.5 m above the deck) out to
        /// <paramref name="sweepRadius"/>. Jump the bar as it comes round.
        /// </summary>
        private static GameObject ValleySweeperRaft(Context c, ValleyMats m, string name, float x, float topY, float z, float size, // สร้างแพเลื่อนมีใบพัดกวาด
            Vector3 travel, float period, float phase, float sweepRadius, int blades, float degreesPerSecond) // ค่าการเลื่อนและใบพัด
        {
            GameObject raft = ValleyMovingRock(c, m, name, x, topY, z, size, travel, period, phase, 0f); // ตัวแพคือหินเคลื่อนที่

            var rotor = new GameObject(name + "_Sweeper"); // ตัวหมุนใบพัด
            rotor.transform.SetParent(raft.transform, false); // ติดกับแพ
            rotor.transform.localPosition = Vector3.zero; // อยู่กลางแพ
            Prim(PrimitiveType.Cylinder, "Post", rotor.transform, new Vector3(0f, 0.45f, 0f), // เสากลาง
                new Vector3(ValleySweeperHubRadius * 2f, 0.45f, ValleySweeperHubRadius * 2f), m.FanHub); // ขนาดเสากลาง

            float span = sweepRadius - ValleySweeperHubRadius; // ความยาวใบพัด
            float bladeY = ValleySweeperBladeBottom + ValleySweeperBladeThickness * 0.5f; // ความสูงกลางใบพัด
            var mid = new Vector3(ValleySweeperHubRadius + span * 0.5f, bladeY, 0f); // จุดกลางใบพัด
            MeshyPropBaker.PropMesh bladeModel = FanBladeModel(); // โมเดลใบพัด
            for (int i = 0; i < blades; i++) // สร้างทีละใบ
            {
                var blade = new GameObject("Blade_" + (i + 1)); // ใบพัดหนึ่งใบ
                blade.transform.SetParent(rotor.transform, false); // ติดกับตัวหมุน
                blade.transform.localRotation = Quaternion.AngleAxis(360f / blades * i, Vector3.up); // หมุนใบให้กระจายรอบวง
                // Meshy blade: its length (model X) along the arm, flat (model Y) up, width (model Z) across.
                if (bladeModel != null) // มีโมเดล Meshy
                    MeshyPropBaker.PlaceProp(bladeModel, "Paddle", blade.transform, mid + Vector3.down * (ValleySweeperBladeThickness * 0.5f), // วางโมเดลใบพัด
                        new Vector3(span, ValleySweeperBladeThickness, ValleySweeperBladeWidth)); // ขนาดใบพัด
                else // ไม่มีโมเดล
                    Prim(PrimitiveType.Cube, "Paddle", blade.transform, mid, // ใช้กล่องแทน
                        new Vector3(span, ValleySweeperBladeThickness, ValleySweeperBladeWidth), m.FanBlade); // ขนาดกล่อง

                var hit = blade.AddComponent<BoxCollider>(); // พื้นที่ชน
                hit.isTrigger = true; // ชนแบบ trigger
                hit.size = new Vector3(span, ValleySweeperBladeThickness, ValleySweeperBladeWidth); // ขนาดพื้นที่ชน
                hit.center = mid; // ตรงกลางใบ
                c.Result.Hazards.Add(blade.AddComponent<KillVolume>()); // โดนแล้วตาย
            }

            var spinner = rotor.AddComponent<Spinner>(); // ตัวหมุน
            SetFields(spinner, ("axis", Vector3.up), ("degreesPerSecond", degreesPerSecond), ("phaseDegrees", 0f)); // หมุนรอบแกน Y
            return raft; // ส่งแพกลับ
        }

        /// <summary>
        /// A wind zone: a trigger box that pushes the player sideways while it blows (on/off rhythm) and shows
        /// white streaks only while it blows.
        /// </summary>
        private static void WindZone(Context c, ValleyMats m, string name, Vector3 center, Vector3 size, Vector3 wind, // สร้างโซนลมพัด
            float onSeconds, float offSeconds, float phaseSeconds, int seed) // จังหวะเปิดปิดลมและ seed
        {
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = center; // วางตำแหน่ง
            var zone = root.AddComponent<BoxCollider>(); // พื้นที่ลม
            zone.isTrigger = true; // ชนแบบ trigger
            zone.size = size; // ขนาดโซนลม

            var streakRoot = new GameObject("Streaks"); // กลุ่มเส้นลม
            streakRoot.transform.SetParent(root.transform, false); // ติดกับโซนลม
            var rng = new System.Random(seed); // สุ่มแบบได้ผลเดิมทุกครั้ง
            for (int i = 0; i < 14; i++) // เส้นลม 14 เส้น
            {
                var position = new Vector3(0f, ((float)rng.NextDouble() - 0.5f) * size.y * 0.8f, ((float)rng.NextDouble() - 0.5f) * size.z * 0.9f); // ตำแหน่งสุ่มในโซน
                Prim(PrimitiveType.Cylinder, "Streak", streakRoot.transform, position, new Vector3(0.05f, 0.9f, 0.05f), m.Streak, new Vector3(0f, 0f, 90f)); // แท่งบางสีขาววางนอน
            }
            var drift = streakRoot.AddComponent<StreakDrift>(); // ให้เส้นลมเลื่อนไปตามทิศลม
            SetFields(drift, ("localDirection", new Vector3(Mathf.Sign(wind.x), 0f, 0f)), ("speed", 14f), ("loopLength", size.x)); // ทิศ ความเร็ว และระยะวน

            var gust = root.AddComponent<WindGust>(); // ตัวลมกระโชก
            SetFields(gust, ("windVelocity", wind), ("onSeconds", onSeconds), ("offSeconds", offSeconds), // ความแรงและจังหวะลม
                ("phaseSeconds", phaseSeconds), ("streaks", drift)); // เฟสและเส้นลมที่โชว์ตอนลมพัด
        }

        /// <summary>
        /// A giant fan standing across a narrow ledge: blades turn in the XY plane at the ledge's z, hub high
        /// enough that the lowest blade tip nearly touches the ledge, so a blade passing the bottom blocks the way.
        /// <paramref name="ledgeTopY"/> may also be a height in mid-air (a fan sweeping the air between vents).
        /// Each blade is a kill trigger. Stand-in model: ellipsoid paddles + cylinders (no fan model; see report).
        /// </summary>
        private static void GiantFan(Context c, ValleyMats m, string name, float x, float ledgeTopY, float z, float bladeLength, // สร้างใบพัดยักษ์ขวางทาง
            int blades, float degreesPerSecond, float phaseDegrees, float towerSide) // จำนวนใบ ความเร็วหมุน เฟส และฝั่งเสา
        {
            float hubY = ledgeTopY + 0.2f + bladeLength; // ความสูงแกน (ปลายใบเกือบแตะพื้น)
            var rotor = new GameObject(name + "_Rotor"); // ตัวหมุนใบพัด
            rotor.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            rotor.transform.position = new Vector3(x, hubY, z); // วางที่แกน

            Prim(PrimitiveType.Cylinder, "Hub", rotor.transform, Vector3.zero, new Vector3(1.1f, 0.25f, 1.1f), m.FanHub, new Vector3(90f, 0f, 0f)); // ดุมใบพัด
            const float hubRadius = 0.6f; // รัศมีดุม
            float bladeSpan = bladeLength - hubRadius; // ความยาวใบนอกดุม
            for (int i = 0; i < blades; i++) // สร้างทีละใบ
            {
                var blade = new GameObject("Blade_" + (i + 1)); // ใบพัดหนึ่งใบ
                blade.transform.SetParent(rotor.transform, false); // ติดกับตัวหมุน
                blade.transform.localRotation = Quaternion.AngleAxis(360f / blades * i, Vector3.forward); // หมุนใบให้กระจายรอบวง
                Vector3 mid = new Vector3(0f, -(hubRadius + bladeSpan * 0.5f), 0f); // จุดกลางใบ (ชี้ลง)
                // Meshy blade turned so its length (model X) runs down the arm, its width (model Z) across and
                // its flat side (model Y) faces the camera axis Z; else an ellipsoid paddle.
                MeshyPropBaker.PropMesh bladeModel = FanBladeModel(); // โมเดลใบพัด
                if (bladeModel != null) // มีโมเดล Meshy
                    MeshyPropBaker.PlaceProp(bladeModel, "Paddle", blade.transform, mid + Vector3.back * 0.09f, // วางโมเดลใบพัด
                        new Vector3(bladeSpan, 0.18f, 0.9f), Quaternion.LookRotation(Vector3.right, Vector3.forward).eulerAngles); // ขนาดและการหมุนของโมเดล
                else // ไม่มีโมเดล
                    Prim(PrimitiveType.Sphere, "Paddle", blade.transform, mid, new Vector3(0.9f, bladeSpan, 0.18f), m.FanBlade); // ใช้ทรงรีแทน

                var hit = blade.AddComponent<BoxCollider>(); // พื้นที่ชน
                hit.isTrigger = true; // ชนแบบ trigger
                hit.size = new Vector3(0.8f, bladeSpan, 0.5f); // ขนาดพื้นที่ชน
                hit.center = mid; // ตรงกลางใบ
                c.Result.Hazards.Add(blade.AddComponent<KillVolume>()); // โดนแล้วตาย
            }

            var spinner = rotor.AddComponent<Spinner>(); // ตัวหมุน
            SetFields(spinner, ("axis", Vector3.forward), ("degreesPerSecond", degreesPerSecond), ("phaseDegrees", phaseDegrees)); // หมุนรอบแกน Z

            // Support: a sandstone tower beside the ledge (clear of the blade tips), a strut behind the blade
            // plane and a short axle to the hub. Visual only.
            float towerOffset = bladeLength + ValleyFanTowerClearance; // ระยะจากแกนถึงเสาค้ำ
            float towerX = x + towerSide * towerOffset; // ตำแหน่ง x ของเสาค้ำ
            float towerTop = hubY + 1.0f; // ยอดเสาค้ำ
            float towerHeight = towerTop - ValleyBottomY; // ความสูงเสาค้ำ
            Prim(PrimitiveType.Cylinder, name + "_Tower", c.Scenery, new Vector3(towerX, ValleyBottomY + towerHeight * 0.5f, z + 0.8f), // เสาค้ำหินทราย (ฉากอย่างเดียว)
                new Vector3(1.8f, towerHeight * 0.5f, 1.8f), m.Tower); // ขนาดเสาค้ำ
            Prim(PrimitiveType.Cylinder, name + "_Strut", c.Scenery, new Vector3(x + towerSide * towerOffset * 0.5f, hubY, z + 0.8f), // คานยื่นจากเสาถึงแกน
                new Vector3(0.45f, towerOffset * 0.5f, 0.45f), m.Tower, new Vector3(0f, 0f, 90f)); // ขนาดคานวางนอน
            Prim(PrimitiveType.Cylinder, name + "_Axle", c.Scenery, new Vector3(x, hubY, z + 0.4f), // เพลาสั้นถึงดุม
                new Vector3(0.3f, 0.45f, 0.3f), m.FanHub, new Vector3(90f, 0f, 0f)); // ขนาดเพลา
        }

        /// <summary>
        /// A wind vent: a dark grate flush with the ground, a translucent air column and upward streaks,
        /// with an <see cref="UpdraftVent"/> trigger over it.
        /// </summary>
        private static void Vent(Context c, ValleyMats m, string name, float x, float floorY, float z, float columnHeight) // สร้างช่องลมพุ่งขึ้น
        {
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = new Vector3(x, floorY, z); // วางที่พื้น

            var zone = root.AddComponent<BoxCollider>(); // พื้นที่เสาลม
            zone.isTrigger = true; // ชนแบบ trigger
            zone.size = new Vector3(VentColumnWidth, columnHeight, VentColumnWidth); // ขนาดเสาลม
            zone.center = new Vector3(0f, columnHeight * 0.5f, 0f); // ยกขึ้นครึ่งความสูง

            Prim(PrimitiveType.Cylinder, "Rim", root.transform, new Vector3(0f, 0.03f, 0f), new Vector3(2.1f, 0.03f, 2.1f), m.VentRim); // ขอบช่องลม
            Prim(PrimitiveType.Cylinder, "Grate", root.transform, new Vector3(0f, 0.06f, 0f), new Vector3(1.7f, 0.03f, 1.7f), m.VentDark); // ตะแกรงสีเข้ม
            Prim(PrimitiveType.Cylinder, "AirColumn", root.transform, new Vector3(0f, columnHeight * 0.5f, 0f), // เสาลมโปร่งแสง
                new Vector3(VentColumnWidth * 0.9f, columnHeight * 0.5f, VentColumnWidth * 0.9f), m.Air); // ขนาดเสาลม

            var streakRoot = new GameObject("Streaks"); // กลุ่มเส้นลม
            streakRoot.transform.SetParent(root.transform, false); // ติดกับช่องลม
            var rng = new System.Random(5000 + (int)(z * 10f)); // seed ตามตำแหน่ง z
            for (int i = 0; i < 8; i++) // เส้นลม 8 เส้น
            {
                float angle = (float)rng.NextDouble() * Mathf.PI * 2f; // มุมสุ่ม
                float radius = 0.2f + (float)rng.NextDouble() * 0.7f; // รัศมีสุ่ม
                Prim(PrimitiveType.Cylinder, "Streak", streakRoot.transform, // แท่งเส้นลมตั้งตรง
                    new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius), new Vector3(0.05f, 0.5f, 0.05f), m.Streak); // ตำแหน่งวงกลมและขนาด
            }
            var drift = streakRoot.AddComponent<StreakDrift>(); // ให้เส้นลมลอยขึ้น
            SetFields(drift, ("localDirection", Vector3.up), ("speed", 6f), ("loopLength", columnHeight)); // ทิศขึ้น ความเร็ว ระยะวน
            streakRoot.transform.localPosition = new Vector3(0f, columnHeight * 0.5f, 0f); // วางกลางเสาลม

            root.AddComponent<UpdraftVent>(); // แรงยกค่าเริ่มต้น (55 m/s^2 สูงสุด 8.5 m/s)
        }

        /// <summary>
        /// A bridge zone from <paramref name="zStart"/> to <paramref name="zEnd"/>: two deck sections on ropes swinging
        /// along Z exactly half a swing apart. At one extreme each is a short hop from its fixed edge; at the other they
        /// meet <see cref="Valley2PairMeetGap"/> apart (never overlapping). <paramref name="extremeTopY"/> is the deck
        /// height at the widest swing.
        /// </summary>
        private static void SwingPairBridge(Context c, ValleyMats m, string name, float x, float zStart, float zEnd, float extremeTopY, // สร้างสะพานแกว่งคู่
            float rope, float period, float phase, float deckWidth) // เชือก คาบ เฟส ความกว้าง
        {
            float reach = rope * Mathf.Sin(Valley2PairSwingDegrees * Mathf.Deg2Rad); // ระยะแกว่งสุดตามแนว z
            float clearance = Valley2BridgeClearance; // ระยะห่างจากขอบแท่น
            float section = (zEnd - zStart - 2f * clearance - 4f * reach - Valley2PairMeetGap) * 0.5f; // ความยาวสะพานแต่ละท่อน
            float restTop = extremeTopY - rope * (1f - Mathf.Cos(Valley2PairSwingDegrees * Mathf.Deg2Rad)); // ความสูงพื้นตอนหยุดนิ่ง
            float half = deckWidth * 0.5f; // ครึ่งความกว้าง
            MeshyPropBaker.PropMesh plankModel = MeshyPropBaker.BakeProp("Valley/Plank", "BridgePlank", MeshyPropBaker.ZUp); // โมเดลแผ่นไม้จาก Meshy
            float[] pivots = { zStart + clearance + reach + section * 0.5f, zEnd - clearance - reach - section * 0.5f }; // ตำแหน่งจุดแขวนของสองท่อน
            for (int k = 0; k < 2; k++) // สร้างสองท่อน
            {
                var pivot = new GameObject(name + "_Pivot_" + (k + 1)); // จุดแขวนเชือก
                pivot.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
                pivot.transform.position = new Vector3(x, restTop + rope, pivots[k]); // วางเหนือพื้นสะพาน
                for (int s = -1; s <= 1; s += 2) // เชือกซ้ายและขวา
                    Prim(PrimitiveType.Cylinder, "Rope", pivot.transform, new Vector3(s * half, -rope * 0.5f, 0f), new Vector3(0.1f, rope * 0.5f, 0.1f), m.Rope); // เส้นเชือก

                var deck = new GameObject("Deck"); // พื้นสะพาน
                deck.transform.SetParent(pivot.transform, false); // ห้อยจากจุดแขวน
                deck.transform.localPosition = new Vector3(0f, -rope, 0f); // ปลายเชือก
                var box = deck.AddComponent<BoxCollider>(); // พื้นที่ยืนได้
                box.size = new Vector3(deckWidth, 0.3f, section); // ขนาดพื้น
                box.center = new Vector3(0f, -0.15f, 0f); // ให้ผิวบนอยู่ที่ระดับพื้น
                if (plankModel != null) // มีโมเดลแผ่นไม้
                    MeshyPropBaker.PlaceProp(plankModel, "Planks", deck.transform, new Vector3(0f, -ValleyPlankModelBoardTop, 0f), // วางโมเดลแผ่นไม้
                        new Vector3(deckWidth, ValleyPlankModelHeight, section)); // ขนาดโมเดล
                else // ไม่มีโมเดล
                    Prim(PrimitiveType.Cube, "Planks", deck.transform, new Vector3(0f, -0.06f, 0f), new Vector3(deckWidth - 0.05f, 0.12f, section - 0.06f), m.Plank); // ใช้กล่องแทน
                for (int s = -1; s <= 1; s += 2) // ราวจับซ้ายและขวา
                    Prim(PrimitiveType.Cylinder, "Rail", deck.transform, new Vector3(s * half, 0.7f, 0f), new Vector3(0.07f, section * 0.5f, 0.07f), m.Rope, new Vector3(90f, 0f, 0f)); // ราวจับวางนอน
                deck.AddComponent<RideableSurface>(); // พาผู้เล่นไปด้วย

                // Steady swing (no amplitude drift, no wobble) so the pair stays exactly opposite.
                var swing = pivot.AddComponent<PendulumSwing>(); // ตัวแกว่งลูกตุ้ม
                SetFields(swing, // ตั้งค่าการแกว่ง
                    ("swingAxis", Vector3.right), // แกว่งรอบแกน x
                    ("amplitudeDegrees", Valley2PairSwingDegrees), // มุมแกว่งคงที่
                    ("periodSeconds", period), // คาบการแกว่ง
                    ("phaseSeconds", phase + k * period * 0.5f), // ท่อนที่สองห่างครึ่งรอบ
                    ("keepUpright", deck.transform)); // พื้นตั้งตรงเสมอ

                // Towers either side and the beam the ropes hang from (visual only).
                float towerX = half + 1.8f; // ระยะเสาจากกลางสะพาน
                float beamY = restTop + rope + 0.3f; // ความสูงคาน
                float towerHeight = beamY + 0.4f - ValleyBottomY; // ความสูงเสา
                for (int s = -1; s <= 1; s += 2) // เสาซ้ายและขวา
                    Prim(PrimitiveType.Cylinder, name + "_Tower_" + (k + 1), c.Scenery, new Vector3(x + s * towerX, ValleyBottomY + towerHeight * 0.5f, pivots[k]), // เสาค้ำ (ฉากอย่างเดียว)
                        new Vector3(1.6f, towerHeight * 0.5f, 1.6f), m.Tower); // ขนาดเสา
                Prim(PrimitiveType.Cylinder, name + "_Beam_" + (k + 1), c.Scenery, new Vector3(x, beamY, pivots[k]), new Vector3(0.5f, towerX, 0.5f), m.Tower, new Vector3(0f, 0f, 90f)); // คานที่แขวนเชือก
            }
        }

        // ------------------------------------------------------------------ level 1 glide builders

        /// <summary>Canyon centre X and wall half-widths at <paramref name="z"/>, interpolated linearly between control points.</summary>
        private static void SampleCanyon(CanyonPoint[] path, float z, out float centreX, out float halfLeft, out float halfRight) // หากึ่งกลางและความกว้างหุบเขาที่ z
        {
            CanyonPoint a = path[0], b = path[path.Length - 1]; // จุดแรกและจุดสุดท้าย
            if (z <= a.Z) { centreX = a.X; halfLeft = a.HalfLeft; halfRight = a.HalfRight; return; } // ก่อนจุดแรก ใช้ค่าจุดแรก
            if (z >= b.Z) { centreX = b.X; halfLeft = b.HalfLeft; halfRight = b.HalfRight; return; } // เลยจุดสุดท้าย ใช้ค่าจุดสุดท้าย
            for (int i = 1; i < path.Length; i++) // หาช่วงที่ z อยู่
            {
                if (z > path[i].Z) continue; // ยังไม่ถึง ไปจุดถัดไป
                a = path[i - 1]; // จุดต้นช่วง
                b = path[i]; // จุดปลายช่วง
                break; // เจอแล้ว หยุด
            }
            float t = (z - a.Z) / Mathf.Max(0.0001f, b.Z - a.Z); // สัดส่วนในช่วง
            centreX = Mathf.Lerp(a.X, b.X, t); // เฉลี่ยกึ่งกลาง
            halfLeft = Mathf.Lerp(a.HalfLeft, b.HalfLeft, t); // เฉลี่ยความกว้างซ้าย
            halfRight = Mathf.Lerp(a.HalfRight, b.HalfRight, t); // เฉลี่ยความกว้างขวา
        }

        /// <summary>A kill trigger box (world centre and size) registered as a level hazard.</summary>
        private static KillVolume HazardBox(Context c, string name, Vector3 centre, Vector3 size, Transform parent = null) // สร้างกล่องตาย
        {
            var go = new GameObject(name); // วัตถุใหม่
            go.transform.SetParent(parent != null ? parent : c.Course, false); // ใส่ใต้ parent หรือด่าน
            go.transform.position = centre; // วางตำแหน่ง
            var box = go.AddComponent<BoxCollider>(); // พื้นที่ชน
            box.isTrigger = true; // ชนแบบ trigger
            box.size = new Vector3(Mathf.Max(0.05f, size.x), Mathf.Max(0.05f, size.y), Mathf.Max(0.05f, size.z)); // ขนาดอย่างน้อย 0.05
            KillVolume kill = go.AddComponent<KillVolume>(); // โดนแล้วตาย
            c.Result.Hazards.Add(kill); // ลงทะเบียนเป็นอันตราย
            return kill; // ส่งกลับ
        }

        /// <summary>
        /// Both canyon walls, block by block along Z: a sandstone cube with a darker strata band, and a kill
        /// trigger <see cref="GlideKillInset"/> inside the inner face. A back wall closes the canyon behind the start.
        /// The canyon ends at the finish pad's far edge (level 2 continues there in the merged scene).
        /// </summary>
        private static void CanyonWalls(Context c, ValleyMats m, CanyonPoint[] path) // สร้างกำแพงหุบเขาสองข้าง
        {
            var group = new GameObject("CanyonWalls").transform; // กลุ่มกำแพง
            group.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            int index = 0; // ลำดับท่อน
            for (float z0 = GlideCourseStartZ; z0 < GlideCourseEndZ - 0.01f; z0 += GlideWallSegment, index++) // ไล่ทีละท่อนตามแนว z
            {
                float z1 = Mathf.Min(z0 + GlideWallSegment, GlideCourseEndZ); // ปลายท่อนนี้
                SampleCanyon(path, (z0 + z1) * 0.5f, out float cx, out float halfLeft, out float halfRight); // ความกว้างหุบเขาที่กลางท่อน
                WallBlock(c, m, group, "Wall_L_" + index, cx - halfLeft - GlideWallThickness, cx - halfLeft, z0, z1, -1f); // กำแพงซ้าย
                WallBlock(c, m, group, "Wall_R_" + index, cx + halfRight, cx + halfRight + GlideWallThickness, z0, z1, 1f); // กำแพงขวา
            }
            float height = GlideWallTopY - GlideFloorY + 0.5f; // ความสูงกำแพงหลัง
            Prim(PrimitiveType.Cube, "Wall_Back", group, new Vector3(0f, GlideFloorY - 0.5f + height * 0.5f, GlideCourseStartZ - 1.5f), // กำแพงปิดหลังแท่นเริ่ม
                new Vector3(24f, height, 3f), m.CanyonWall); // ขนาดกำแพงหลัง
        }

        /// <summary>One wall block from <paramref name="xMin"/> to <paramref name="xMax"/>; <paramref name="side"/> is -1 (left wall) or +1 (right wall).</summary>
        private static void WallBlock(Context c, ValleyMats m, Transform parent, string name, float xMin, float xMax, float z0, float z1, float side) // สร้างกำแพงหนึ่งท่อน
        {
            float yMin = GlideFloorY - 0.5f; // ก้นกำแพง
            var centre = new Vector3((xMin + xMax) * 0.5f, (yMin + GlideWallTopY) * 0.5f, (z0 + z1) * 0.5f); // จุดกลางกำแพง
            var size = new Vector3(xMax - xMin, GlideWallTopY - yMin, z1 - z0); // ขนาดกำแพง
            Prim(PrimitiveType.Cube, name, parent, centre, size, m.CanyonWall); // ก้อนกำแพง

            float inner = side < 0f ? xMax : xMin; // ผิวด้านในของกำแพง
            float bandX = inner - side * (GlideWallBandProtrude - GlideWallBandDepth) * 0.5f; // ตำแหน่งแถบชั้นหิน
            Prim(PrimitiveType.Cube, name + "_Band", parent, new Vector3(bandX, GlideWallBandY, centre.z), // แถบชั้นหินสีเข้ม
                new Vector3(GlideWallBandDepth + GlideWallBandProtrude, GlideWallBandHeight, size.z + 0.02f), m.CanyonBand); // ขนาดแถบ

            HazardBox(c, name + "_Kill", centre, new Vector3(size.x - 2f * GlideKillInset, size.y, size.z), parent); // กล่องตายลึกเข้าไปในหิน
        }

        /// <summary>The river bed and river ribbon along the canyon, and the kill slab just above the floor.</summary>
        private static void CanyonFloor(Context c, ValleyMats m, CanyonPoint[] path) // สร้างพื้นแม่น้ำ
        {
            var group = new GameObject("CanyonFloor").transform; // กลุ่มพื้น
            group.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            float length = GlideCourseEndZ - GlideCourseStartZ; // ความยาวหุบเขา
            float midZ = (GlideCourseStartZ + GlideCourseEndZ) * 0.5f; // กลางหุบเขา
            Prim(PrimitiveType.Cube, "RiverBed", group, new Vector3(0f, GlideFloorY - 0.5f, midZ), new Vector3(50f, 1f, length), m.RiverBed); // ท้องแม่น้ำ
            int index = 0; // ลำดับท่อน
            for (float z0 = GlideCourseStartZ; z0 < GlideCourseEndZ - 0.01f; z0 += GlideWallSegment, index++) // ไล่ทีละท่อน
            {
                float z1 = Mathf.Min(z0 + GlideWallSegment, GlideCourseEndZ); // ปลายท่อนนี้
                SampleCanyon(path, (z0 + z1) * 0.5f, out float cx, out float halfLeft, out float halfRight); // ความกว้างหุบเขาที่กลางท่อน
                Prim(PrimitiveType.Cube, "River_" + index, group, new Vector3(cx + (halfRight - halfLeft) * 0.5f, GlideFloorY + 0.03f, (z0 + z1) * 0.5f), // แม่น้ำกลางหุบเขา
                    new Vector3(GlideRiverWidth, 0.06f, z1 - z0 + 0.05f), m.River); // ขนาดแม่น้ำท่อนนี้
            }
            float killBottom = GlideFloorY - 6f; // ก้นกล่องตาย
            HazardBox(c, "RiverKill", new Vector3(0f, (GlideFloorKillTop + killBottom) * 0.5f, midZ), // แผ่นตายเหนือพื้นแม่น้ำ
                new Vector3(60f, GlideFloorKillTop - killBottom, length), group); // ขนาดแผ่นตาย
        }

        /// <summary>
        /// A rock slab hanging in the canyon (arch lintel, overhang): visual cube with a mesa cap on top, and a
        /// kill trigger <see cref="GlideKillInset"/> inside its underside and front / back faces.
        /// </summary>
        private static void RockSlab(Context c, ValleyMats m, string name, float xMin, float xMax, float z, float thickness, float bottomY, float topY) // สร้างแผ่นหินแขวน (ซุ้ม/หินยื่น)
        {
            var centre = new Vector3((xMin + xMax) * 0.5f, (bottomY + topY) * 0.5f, z); // จุดกลาง
            var size = new Vector3(xMax - xMin, topY - bottomY, thickness); // ขนาด
            Prim(PrimitiveType.Cube, name, c.Course, centre, size, m.ArchRock); // ก้อนหิน
            HazardBox(c, name + "_Kill", centre, new Vector3(size.x, size.y - 2f * GlideKillInset, size.z - 2f * GlideKillInset)); // กล่องตายลึกเข้าไปในหิน
            GrassIsland(c, name + "_Cap", centre.x, topY + 0.6f, z, size.x, thickness + 0.4f, topY - 0.8f, m.PadRock); // เนินหินบนยอด
        }

        /// <summary>A stone arch spanning the canyon at <paramref name="z"/> (its ends sink 1 m into the walls); fly under it.</summary>
        private static void StoneArch(Context c, ValleyMats m, CanyonPoint[] path, string name, float z, float thickness, float undersideY, float topY) // สร้างซุ้มหินโค้งข้ามหุบเขา
        {
            SampleCanyon(path, z, out float cx, out float halfLeft, out float halfRight); // ความกว้างหุบเขาที่ z
            RockSlab(c, m, name, cx - halfLeft - 1f, cx + halfRight + 1f, z, thickness, undersideY, topY); // แผ่นหินปลายฝังในกำแพง 1 m
        }

        /// <summary>A rock spire rising from the river bed to <paramref name="topY"/> (capsule kill trigger, a small rock tip on top).</summary>
        private static void RockSpire(Context c, ValleyMats m, string name, float x, float z, float radius, float topY) // สร้างเสาหินจากพื้นแม่น้ำ
        {
            float height = topY - GlideFloorY; // ความสูงเสา
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = new Vector3(x, GlideFloorY + height * 0.5f, z); // วางกลางเสา
            Prim(PrimitiveType.Cylinder, "Column", root.transform, Vector3.zero, new Vector3(radius * 2f, height * 0.5f, radius * 2f), m.ArchRock); // ตัวเสา
            var capsule = root.AddComponent<CapsuleCollider>(); // พื้นที่ชนรูปแคปซูล
            capsule.isTrigger = true; // ชนแบบ trigger
            capsule.direction = 1; // แกนตั้ง (Y)
            capsule.radius = Mathf.Max(0.1f, radius - GlideKillInset); // รัศมีเล็กกว่าเสา
            capsule.height = Mathf.Max(capsule.radius * 2f, height - GlideKillInset); // ความสูงแคปซูล
            c.Result.Hazards.Add(root.AddComponent<KillVolume>()); // โดนแล้วตาย
            PlaceModel("Rock_4_C", new Vector3(x, topY - 0.4f, z), new Vector3(0f, x * 37f, 0f), Vector3.one * (radius * 0.45f), m.PadRock, c.Scenery); // หินแหลมบนยอด (ฉาก)
        }

        /// <summary>
        /// A landing ledge: a solid apron then the checkpoint (or the level 1 finish) pad, both
        /// <see cref="GlideLedgeSize"/> wide; a kill trigger in the rock under their 1 m solid tops; and a
        /// <see cref="GlideLandingZone"/> over them, the full canyon width, from the top up past the leg's
        /// ceiling, so every glide that reaches the ledge ends there.
        /// </summary>
        private static void GlideLedge(Context c, ValleyMats m, CanyonPoint[] path, string name, float x, float topY, float padCentreZ, // สร้างแท่นลงจอดหลังร่อน
            float legCeilingY, bool finish) // เพดานช่วงร่อนและเป็นเส้นชัยไหม
        {
            float half = GlideLedgeSize * 0.5f; // ครึ่งขนาดแท่น
            float padNear = padCentreZ - half, padFar = padCentreZ + half, apronStart = padNear - GlideApronLength; // ขอบใกล้ ขอบไกล และต้นลาน
            Slab(c, name + "_Apron", x, topY, (apronStart + padNear) * 0.5f, GlideLedgeSize, GlideApronLength, c.In.PlatformMaterial, m.Pillar, GlideFloorY); // ลานหน้าแท่น
            if (finish) AddFinish(c, x, topY, padCentreZ, GlideLedgeSize, GlideLedgeSize, m.Pillar, GlideFloorY); // เส้นชัย
            else AddCheckpoint(c, name, x, topY, padCentreZ, GlideLedgeSize, m.Pillar, GlideFloorY); // หรือจุดเซฟ

            float bodyTop = topY - 1.05f; // ยอดตัวหินใต้แท่น
            HazardBox(c, name + "_RockKill", new Vector3(x, (GlideFloorY + bodyTop) * 0.5f, (apronStart + padFar) * 0.5f), // กล่องตายในหินใต้แท่น
                new Vector3(GlideLedgeSize - 2f * GlideKillInset, bodyTop - GlideFloorY, padFar - apronStart - 2f * GlideKillInset)); // ขนาดกล่องตาย

            SampleCanyon(path, (apronStart + padFar) * 0.5f, out float cx, out float halfLeft, out float halfRight); // ความกว้างหุบเขาที่แท่น
            float bottom = topY + 0.05f, top = legCeilingY + GlideLandingHeadroom; // ก้นและยอดโซนลงจอด
            var landing = new GameObject(name + "_GlideLanding"); // โซนลงจอด
            landing.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            landing.transform.position = new Vector3(cx + (halfRight - halfLeft) * 0.5f, (bottom + top) * 0.5f, (apronStart + padFar) * 0.5f); // วางกลางหุบเขาเหนือแท่น
            var box = landing.AddComponent<BoxCollider>(); // พื้นที่โซน
            box.isTrigger = true; // ชนแบบ trigger
            box.size = new Vector3(halfLeft + halfRight - 2f * GlideKillInset, top - bottom, padFar - apronStart); // กว้างเต็มหุบเขา
            landing.AddComponent<GlideLandingZone>(); // จบการร่อนเมื่อเข้าโซน
        }

        /// <summary>
        /// A launch past a pad's +Z edge at <paramref name="edgeZ"/>: a <see cref="GlideZone"/> trigger in the air
        /// just beyond the edge (ceiling <see cref="GlideCeilingAboveLaunch"/> above the pad top), a pale lip on
        /// the edge and white streaks drifting forward as the cue.
        /// </summary>
        private static void GlideLaunch(Context c, ValleyMats m, string name, float x, float topY, float edgeZ, GameObject glider) // สร้างจุดเริ่มร่อนที่ขอบแท่น
        {
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = new Vector3(x, topY, edgeZ); // วางที่ขอบแท่น
            float width = GlideLedgeSize + 1f; // ความกว้างโซน
            var box = root.AddComponent<BoxCollider>(); // พื้นที่โซนร่อน
            box.isTrigger = true; // ชนแบบ trigger
            box.size = new Vector3(width, GlideLaunchBelow + GlideLaunchAbove, GlideLaunchDepth); // ขนาดโซน
            box.center = new Vector3(0f, (GlideLaunchAbove - GlideLaunchBelow) * 0.5f, GlideLaunchGap + GlideLaunchDepth * 0.5f); // อยู่เลยขอบแท่นออกไป
            var zone = root.AddComponent<GlideZone>(); // โซนเริ่มร่อน
            SetFields(zone, ("ceilingHeight", GlideCeilingAboveLaunch), ("gliderVisual", glider.transform)); // เพดานและเครื่องร่อนที่โชว์

            Prim(PrimitiveType.Cube, "LaunchLip", root.transform, new Vector3(0f, 0.02f, -0.25f), new Vector3(GlideLedgeSize - 0.4f, 0.04f, 0.4f), m.VentRim); // ขอบสีอ่อนบอกจุดกระโดด
            var streaks = new GameObject("Streaks"); // กลุ่มเส้นลม
            streaks.transform.SetParent(root.transform, false); // ติดกับจุดเริ่มร่อน
            streaks.transform.localPosition = new Vector3(0f, 1f, GlideLaunchGap + 5f); // อยู่ข้างหน้าขอบ
            var rng = new System.Random(7000 + (int)(edgeZ * 10f)); // seed ตามตำแหน่งขอบ
            for (int i = 0; i < 8; i++) // เส้นลม 8 เส้น
            {
                var local = new Vector3(((float)rng.NextDouble() - 0.5f) * width, ((float)rng.NextDouble() - 0.3f) * 3f, 0f); // ตำแหน่งสุ่ม
                Prim(PrimitiveType.Cylinder, "Streak", streaks.transform, local, new Vector3(0.05f, 0.7f, 0.05f), m.Streak, new Vector3(90f, 0f, 0f)); // แท่งเส้นลมชี้ไปข้างหน้า
            }
            var drift = streaks.AddComponent<StreakDrift>(); // ให้เส้นลมเลื่อนไปข้างหน้า
            SetFields(drift, ("localDirection", Vector3.forward), ("speed", 9f), ("loopLength", 10f)); // ทิศ ความเร็ว ระยะวน
        }

        /// <summary>A hawk centred on the canyon's middle at <paramref name="z"/> (plus <paramref name="offsetX"/>), at height <paramref name="y"/>.</summary>
        private static Hawk AddHawkInCanyon(Context c, ValleyMats m, string name, float z, float offsetX, float y, HawkPattern pattern, Vector3 radii, // สร้างเหยี่ยวกลางหุบเขาที่ z
            float period, float phase) // คาบและเฟส
        {
            SampleCanyon(Valley1Canyon, z, out float centreX, out _, out _); // หากึ่งกลางหุบเขา
            return AddHawk(c, m, name, new Vector3(centreX + offsetX, y, z), pattern, radii, period, phase); // สร้างเหยี่ยว
        }

        /// <summary>
        /// A hawk (Meshy model, else a primitive stand-in), wingspan 2.6 m, flying <paramref name="pattern"/> around
        /// <paramref name="centre"/>. Its kill box (<see cref="HawkHitbox"/>) is smaller than the model.
        /// </summary>
        private static Hawk AddHawk(Context c, ValleyMats m, string name, Vector3 centre, HawkPattern pattern, Vector3 radii, float period, float phase, // สร้างเหยี่ยว
            float diveFraction = 0.45f, float returnLift = 6f) // สัดส่วนการพุ่งและความสูงตอนกลับ
        {
            var root = new GameObject(name); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            root.transform.position = centre; // วางที่จุดศูนย์กลางการบิน
            var box = root.AddComponent<BoxCollider>(); // พื้นที่ชน
            box.isTrigger = true; // ชนแบบ trigger
            box.size = HawkHitbox; // ขนาดเล็กกว่าโมเดล
            c.Result.Hazards.Add(root.AddComponent<KillVolume>()); // โดนแล้วตาย

            var visual = new GameObject("Visual").transform; // ส่วนที่มองเห็น
            visual.SetParent(root.transform, false); // ติดกับเหยี่ยว
            Transform[] wings = new Transform[2]; // ปีกซ้ายและขวา
            MeshyPropBaker.HawkParts meshy = MeshyHawk(); // โมเดลเหยี่ยวจาก Meshy
            if (meshy != null) // มีโมเดล
            {
                // Meshy hawk: body plus two wing meshes hinged at the shoulders (Hawk flaps them).
                MeshyPropBaker.AddMeshChild("Body", visual, meshy.Body, meshy.Material, Vector3.zero); // ลำตัว
                wings[0] = MeshyPropBaker.AddMeshChild("Wing_L", visual, meshy.LeftWing, meshy.Material, meshy.LeftHinge).transform; // ปีกซ้าย (หมุนที่ไหล่)
                wings[1] = MeshyPropBaker.AddMeshChild("Wing_R", visual, meshy.RightWing, meshy.Material, meshy.RightHinge).transform; // ปีกขวา (หมุนที่ไหล่)
            }
            else // ไม่มีโมเดล ประกอบจากรูปทรง
            {
                Prim(PrimitiveType.Sphere, "Body", visual, Vector3.zero, new Vector3(0.42f, 0.36f, 1.0f), m.HawkBrown); // ลำตัวสีน้ำตาล
                Prim(PrimitiveType.Sphere, "Chest", visual, new Vector3(0f, -0.06f, 0.18f), new Vector3(0.34f, 0.28f, 0.5f), m.HawkWhite); // อกสีขาว
                Prim(PrimitiveType.Sphere, "Head", visual, new Vector3(0f, 0.08f, 0.55f), new Vector3(0.3f, 0.28f, 0.32f), m.HawkWhite); // หัวสีขาว
                Prim(PrimitiveType.Cube, "Beak", visual, new Vector3(0f, 0.04f, 0.74f), new Vector3(0.08f, 0.08f, 0.16f), m.HawkBeak); // ปากสีเหลือง
                Prim(PrimitiveType.Cube, "Tail", visual, new Vector3(0f, 0.02f, -0.62f), new Vector3(0.42f, 0.05f, 0.36f), m.HawkBrown); // หาง
                Prim(PrimitiveType.Cube, "TailTip", visual, new Vector3(0f, 0.02f, -0.83f), new Vector3(0.44f, 0.05f, 0.08f), m.HawkWhite); // ปลายหางสีขาว

                for (int s = 0; s < 2; s++) // สร้างปีกสองข้าง
                {
                    float side = s == 0 ? -1f : 1f; // -1 ซ้าย, +1 ขวา
                    var wing = new GameObject(s == 0 ? "Wing_L" : "Wing_R").transform; // ข้อต่อปีก
                    wing.SetParent(visual, false); // ติดกับตัว
                    wing.localPosition = new Vector3(side * 0.12f, 0.08f, 0.05f); // ตำแหน่งไหล่
                    Prim(PrimitiveType.Sphere, "Feathers", wing, new Vector3(side * 0.62f, 0f, 0f), new Vector3(1.25f, 0.07f, 0.6f), m.HawkBrown); // ขนปีก
                    Prim(PrimitiveType.Sphere, "Tip", wing, new Vector3(side * 1.15f, 0f, -0.05f), new Vector3(0.4f, 0.06f, 0.42f), m.HawkWhite); // ปลายปีกสีขาว
                    wings[s] = wing; // เก็บปีกไว้
                }
            }

            var hawk = root.AddComponent<Hawk>(); // ตัวควบคุมการบินของเหยี่ยว
            SetFields(hawk, // ตั้งค่าการบิน
                ("pattern", (int)pattern), // รูปแบบการบิน
                ("radii", radii), // รัศมีการบิน
                ("periodSeconds", period), // คาบ
                ("phaseSeconds", phase), // เฟส
                ("diveFraction", diveFraction), // สัดส่วนช่วงพุ่ง
                ("returnLift", returnLift), // ความสูงตอนบินกลับ
                ("leftWing", wings[0]), // ปีกซ้ายที่กระพือ
                ("rightWing", wings[1])); // ปีกขวาที่กระพือ
            return hawk; // ส่งเหยี่ยวกลับ
        }

        // Glider frame for Sam (metres, glider space: origin between the handle poles at grip height, +Z forward).
        private const float GliderGripHalfWidth = 0.32f; // ระยะเสาจับจากกลางหัว Sam
        private const float GliderWingAboveGrip = 0.45f; // ปีกอยู่เหนือมือจับ (พ้นหัว Sam)
        private const float GliderWingAhead = 0.1f; // ปีกยื่นไปข้างหน้ามือจับ
        private const float GliderPoleRadius = 0.022f; // รัศมีเสาจับ
        private const float GliderBraceRadius = 0.016f; // รัศมีไม้ค้ำ

        /// <summary>A wooden rod (cylinder, no collider) from <paramref name="a"/> to <paramref name="b"/>, local to <paramref name="parent"/>.</summary>
        private static void Strut(Transform parent, string name, Vector3 a, Vector3 b, float radius, Material material) // สร้างไม้เส้นจาก a ถึง b
        {
            Vector3 d = b - a; // เวกเตอร์จาก a ไป b
            Quaternion rot = Quaternion.FromToRotation(Vector3.up, d.normalized); // หมุนทรงกระบอกให้ชี้ตาม
            Prim(PrimitiveType.Cylinder, name, parent, (a + b) * 0.5f, new Vector3(radius * 2f, d.magnitude * 0.5f, radius * 2f), material, rot.eulerAngles); // ทรงกระบอกไม่มี collider
        }

        private static MeshyPropBaker.HawkParts cachedHawk; // เหยี่ยวที่ bake ไว้แล้ว
        private static int cachedHawkFrame = -1; // เฟรมที่ bake

        /// <summary>The baked Meshy hawk, baked once per build (null when the model is missing).</summary>
        private static MeshyPropBaker.HawkParts MeshyHawk() // คืนโมเดลเหยี่ยว (bake ครั้งเดียวต่อการสร้าง)
        {
            int frame = Time.frameCount; // เฟรมปัจจุบัน
            if (cachedHawk == null || cachedHawkFrame != frame || cachedHawk.Body == null) // ยังไม่มีหรือเก่าแล้ว
            {
                cachedHawk = MeshyPropBaker.BakeHawk(); // bake ใหม่
                cachedHawkFrame = frame; // จำเฟรม
            }
            return cachedHawk; // ส่งกลับ
        }

        /// <summary>
        /// The glider shown on Sam's back while gliding (original stand-in: a broad pale leaf canopy with a
        /// pointed tip, a spine and veins, on a short strut). Built inactive; GlideMode attaches and shows it.
        /// Visual only, no colliders.
        /// </summary>
        private static GameObject GliderVisual(Context c, ValleyMats m) // สร้างเครื่องร่อนบนหลัง Sam
        {
            var root = new GameObject("GliderVisual"); // วัตถุหลัก
            root.transform.SetParent(c.Course, false); // ใส่ไว้ในด่าน
            Transform t = root.transform; // ตัวย่อ transform
            MeshyPropBaker.GliderParts meshy = MeshyPropBaker.BakeGlider(); // โมเดลปีกจาก Meshy
            if (meshy != null) // มีโมเดล
            {
                // Meshy wing on a frame made for Sam (short arms, big head): the origin is the middle between the two
                // handle poles, at grip height; GlideMode puts it at Sam's raised hands. Each pole runs from just under
                // the wing down past the grip, with braces up to the keel ahead of and behind the head. Nothing
                // crosses over the head. Visual only, no colliders.
                MeshyPropBaker.AddMeshChild("Wing", t, meshy.Mesh, meshy.Material, new Vector3(0f, GliderWingAboveGrip, GliderWingAhead)); // ปีกเหนือมือจับ
                float keelY = GliderWingAboveGrip + 0.02f; // ความสูงกระดูกงู
                for (int s = -1; s <= 1; s += 2) // ฝั่งซ้ายและขวา
                {
                    var grip = new Vector3(s * GliderGripHalfWidth, 0f, 0f); // ตำแหน่งมือจับ
                    string side = s < 0 ? "_L" : "_R"; // ชื่อฝั่ง
                    Strut(t, "Pole" + side, grip + Vector3.down * 0.12f, new Vector3(s * 0.2f, keelY, 0f), GliderPoleRadius, m.GliderFrame); // เสาจับขึ้นถึงปีก
                    Strut(t, "BraceFront" + side, grip + Vector3.down * 0.12f, new Vector3(0f, keelY, 0.55f), GliderBraceRadius, m.GliderFrame); // ไม้ค้ำหน้า
                    Strut(t, "BraceBack" + side, grip + Vector3.down * 0.12f, new Vector3(0f, keelY, -0.4f), GliderBraceRadius, m.GliderFrame); // ไม้ค้ำหลัง
                    Prim(PrimitiveType.Sphere, "Handle" + side, t, grip, new Vector3(0.07f, 0.13f, 0.07f), m.GliderFrame); // ด้ามจับ
                }
                Strut(t, "Keel", new Vector3(0f, keelY, -0.45f), new Vector3(0f, keelY, 0.6f), GliderBraceRadius, m.GliderFrame); // กระดูกงูใต้ปีก
                root.SetActive(false); // ซ่อนไว้ก่อน GlideMode จะเปิด
                return root; // ส่งกลับ
            }
            Prim(PrimitiveType.Cylinder, "Strut", t, new Vector3(0f, 0.12f, 0f), new Vector3(0.05f, 0.12f, 0.05f), m.GliderFrame); // ไม่มีโมเดล: เสาสั้น
            Prim(PrimitiveType.Cube, "Grip", t, Vector3.zero, new Vector3(0.5f, 0.04f, 0.04f), m.GliderFrame); // มือจับ
            Prim(PrimitiveType.Sphere, "Canopy", t, new Vector3(0f, 0.27f, 0f), new Vector3(2.2f, 0.06f, 0.95f), m.GliderLeaf); // ใบไม้ใหญ่
            Prim(PrimitiveType.Sphere, "Tip", t, new Vector3(0f, 0.28f, 0.5f), new Vector3(0.55f, 0.05f, 0.6f), m.GliderLeaf); // ปลายแหลม
            Prim(PrimitiveType.Cube, "Spine", t, new Vector3(0f, 0.31f, 0.05f), new Vector3(0.05f, 0.04f, 1.25f), m.GliderFrame); // ก้านกลาง
            for (int s = -1; s <= 1; s += 2) // เส้นใบซ้ายและขวา
            {
                Prim(PrimitiveType.Cube, "Vein", t, new Vector3(s * 0.45f, 0.31f, 0.02f), new Vector3(0.03f, 0.03f, 1.0f), m.GliderFrame, new Vector3(0f, s * 55f, 0f)); // เส้นใบ
            }
            root.SetActive(false); // ซ่อนไว้ก่อน
            return root; // ส่งกลับ
        }

        // ------------------------------------------------------------------ scenery

        /// <summary>
        /// Tall flat-topped sandstone mesas on both sides of the canyon with small dry trees and bushes on top,
        /// a second row of taller ones behind, and white wind streaks drifting through. Visual only,
        /// shared tinted materials, no shadows. Deterministic for a given <paramref name="seed"/>.
        /// <paramref name="ambientStreaks"/> false leaves out the drifting streaks (the walled glide canyon).
        /// </summary>
        private static void ValleyScenery(Context c, ValleyMats m, float zMin, float zMax, int seed, bool ambientStreaks = true) // สร้างฉากเมซารอบหุบเขา
        {
            var rng = new System.Random(seed); // สุ่มแบบได้ผลเดิมทุกครั้ง
            string[] plants = { "Tree_1_A", "Tree_2_A", "Tree_3_A", "Tree_4_A", "Bush_3_A", "Bush_2_A" }; // โมเดลต้นไม้และพุ่มไม้

            for (float z = zMin; z <= zMax; z += 20f) // ทุก 20 m ตามเส้นทาง
            {
                for (int s = 0; s < 2; s++) // ฝั่งซ้ายและขวา
                {
                    float side = s == 0 ? -1f : 1f; // -1 ซ้าย, +1 ขวา

                    // Near mesa: inner edge at |x| >= 24, clear of the secret branches (|x| up to 16.7).
                    float sizeX = 14f + (float)rng.NextDouble() * 8f; // ความกว้างเมซา
                    float sizeZ = 16f + (float)rng.NextDouble() * 6f; // ความยาวเมซา
                    float topY = 8f + (float)rng.NextDouble() * 26f; // ความสูงเมซา
                    float cx = side * (24f + sizeX * 0.5f + (float)rng.NextDouble() * 8f); // ตำแหน่ง x (ห่างทางลับ)
                    float cz = z + (float)rng.NextDouble() * 6f; // ตำแหน่ง z
                    GrassIsland(c, "Mesa_" + (side < 0f ? "L_" : "R_") + z, cx, topY, cz, sizeX, sizeZ, ValleyBottomY, m.PadRock, c.Scenery); // เมซาใกล้

                    int plantCount = 3 + rng.Next(3); // จำนวนต้นไม้ 3-5
                    for (int i = 0; i < plantCount; i++) // วางต้นไม้บนเมซา
                    {
                        Vector3 position = new Vector3(cx + ((float)rng.NextDouble() - 0.5f) * sizeX * 0.6f, topY, // ตำแหน่งสุ่มบนยอด
                            cz + ((float)rng.NextDouble() - 0.5f) * sizeZ * 0.6f); // ตำแหน่ง z สุ่ม
                        PlaceModel(plants[rng.Next(plants.Length)], position, new Vector3(0f, (float)rng.NextDouble() * 360f, 0f), // ต้นไม้แห้งมุมสุ่ม
                            Vector3.one * (1.2f + (float)rng.NextDouble() * 0.6f), m.DryTree, c.Scenery); // ขนาดสุ่ม
                    }

                    // Far mesa, taller, no plants (it fades into the mist).
                    float farX = side * (62f + (float)rng.NextDouble() * 20f); // ตำแหน่ง x เมซาไกล
                    float farTop = 24f + (float)rng.NextDouble() * 24f; // ความสูงเมซาไกล
                    float farSize = 20f + (float)rng.NextDouble() * 10f; // ขนาดเมซาไกล
                    if (Mathf.RoundToInt(z / 20f) % 2 == 0) // ทุกสองช่วง ลดจำนวน triangle
                    {
                        GrassIsland(c, "FarMesa_" + (side < 0f ? "L_" : "R_") + z, farX, farTop, cz + 8f, farSize, 22f, ValleyBottomY, m.PadRock, c.Scenery); // เมซาไกล (จางในหมอก)
                    }

                    // Ambient white wind streaks drifting across the canyon.
                    if (!ambientStreaks) continue; // ไม่เอาเส้นลมก็ข้าม
                    var group = new GameObject("AmbientStreaks"); // กลุ่มเส้นลมลอย
                    group.transform.SetParent(c.Scenery, false); // ใส่ในฉาก
                    group.transform.position = new Vector3(side * (10f + (float)rng.NextDouble() * 8f), -2f + (float)rng.NextDouble() * 14f, cz); // ตำแหน่งสุ่ม
                    for (int i = 0; i < 5; i++) // เส้นลม 5 เส้น
                    {
                        var local = new Vector3(0f, ((float)rng.NextDouble() - 0.5f) * 6f, ((float)rng.NextDouble() - 0.5f) * 14f); // ตำแหน่งสุ่มในกลุ่ม
                        Prim(PrimitiveType.Cylinder, "Streak", group.transform, local, new Vector3(0.06f, 1.2f, 0.06f), m.Streak, new Vector3(0f, 0f, 90f)); // แท่งเส้นลมวางนอน
                    }
                    var drift = group.AddComponent<StreakDrift>(); // ให้เส้นลมเลื่อน
                    SetFields(drift, ("localDirection", Vector3.right), ("speed", 9f), ("loopLength", 40f)); // ทิศ ความเร็ว ระยะวน
                }
            }
        }
    }
}
#endif
```

</details>

<details>
<summary><b>MapLevelBuilder.cs</b> (882 บรรทัด)</summary>

```csharp
#if UNITY_EDITOR
using System; // ใช้ Exception, Func
using System.Collections.Generic; // ใช้ List
using UnityEditor; // ใช้ AssetDatabase, PrefabUtility (เฉพาะใน Editor)
using UnityEngine; // API หลักของ Unity
using UnityEngine.Rendering; // ใช้ ShadowCastingMode, RenderQueue
using WeatherForSale.Obby; // คอมโพเนนต์ของด่าน obby (Checkpoint, ShardPickup ...)
using Object = UnityEngine.Object; // ให้ Object หมายถึงของ Unity ไม่ใช่ของ System

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor ของเกม
{
    /// <summary>
    /// ตัวสร้างด่าน obby จริงของ story 004 (อุปสรรค ฉาก Shard ที่ซ่อนไว้) ใช้เฉพาะใน Editor.
    /// <see cref="ObbyTestSceneBuilder"/> เรียก <see cref="Build"/> / <see cref="BuildMerged"/> ให้ทุกด่านที่มี layout
    /// (<see cref="HasLayout"/>). ทุกอย่างคงที่ (พิกัดตายตัว, seed ตายตัว) สร้างซ้ำได้ฉากเหมือนเดิม.
    /// ไฟล์นี้เก็บ helper ร่วม ส่วน layout ของแต่ละแมพอยู่ในไฟล์ partial อื่น (Rainforest / Valley / Desert / Glacier).
    /// Implements: story-004.
    /// </summary>
    internal static partial class MapLevelBuilder // คลาส partial แบ่งหลายไฟล์
    {
        /// <summary>สิ่งที่ <see cref="ObbyTestSceneBuilder"/> ส่งให้ layout.</summary>
        internal struct Inputs // ข้อมูลเข้า
        {
            /// <summary>Parent ของทุกอย่างที่ layout สร้าง ("Level").</summary>
            public Transform Root; // จุดแม่ของด่าน
            public Material PlatformMaterial, StartMaterial, CheckpointMaterial, FinishMaterial, WhiteMaterial; // วัสดุพื้นฐานของแท่น
        }

        /// <summary>สิ่งที่ layout ส่งกลับให้ level manager และฉากดูดสภาพอากาศ.</summary>
        internal sealed class Result // ผลลัพธ์การสร้างด่าน
        {
            /// <summary>Checkpoint กลางด่าน เรียงตามเส้นทาง.</summary>
            public readonly List<Checkpoint> Checkpoints = new List<Checkpoint>(); // รายการ checkpoint
            /// <summary>กับดักที่ทำให้ผู้เล่นเกิดใหม่ (นอกจากพื้นน้ำ/ทรายดูด).</summary>
            public readonly List<KillVolume> Hazards = new List<KillVolume>(); // รายการกับดัก
            /// <summary>Shard ที่ซ่อนไว้ (การนับอยู่ใน story 006).</summary>
            public readonly List<ShardPickup> Shards = new List<ShardPickup>(); // รายการ Shard
            public FinishTrigger Finish; // จุดเข้าเส้นชัย
            /// <summary>กลางผิวบนของแท่นเส้นชัย (ฉากดูดให้ Sam ยืนตรงนี้).</summary>
            public Vector3 FinishTop; // ตำแหน่งบนแท่นเส้นชัย
            /// <summary>ความสูงผิวบนของน้ำ / พื้นตาย (เมตร).</summary>
            public float HazardTopY = -6f; // ระดับพื้นอันตราย
            /// <summary>ด่าน 2 ถูกยกขึ้นเท่าไร (0 = ไม่ยก).</summary>
            public float Level2Lift; // ระยะยกด่าน 2
            /// <summary>Z โลกที่พื้นที่ด่าน 2 เริ่ม (ปลายบันได): น้ำที่ยกขึ้นเริ่มตรงนี้.</summary>
            public float Level2StartZ; // จุดเริ่มด่าน 2
            /// <summary>ทิศที่ Sam หันตอนดูดในด่าน 2 (0 = +Z หาสภาพอากาศที่ลอยอยู่).</summary>
            public float SuctionSpotYaw = 180f; // มุมหันตอนดูด
            /// <summary>กล่องครอบเส้นทางเดิน (แท่นเริ่ม, checkpoint, เส้นชัย) พื้นตายจะวางกลางและครอบกล่องนี้.</summary>
            public Bounds CourseBounds = new Bounds(Vector3.zero, Vector3.zero); // ขอบเขตเส้นทาง

            /// <summary>คำนวณ <see cref="CourseBounds"/> ใหม่จากจุดเริ่ม (origin), checkpoint และเส้นชัย.</summary>
            public void RecomputeCourseBounds() // คำนวณขอบเขตใหม่
            {
                var b = new Bounds(Vector3.zero, Vector3.zero); // เริ่มที่จุดกำเนิด (แท่นเริ่ม)
                foreach (Checkpoint cp in Checkpoints) if (cp != null) b.Encapsulate(cp.transform.position); // รวม checkpoint ทุกอัน
                if (Finish != null) b.Encapsulate(FinishTop); // รวมเส้นชัย
                CourseBounds = b; // บันทึกผล
            }
        }

        /// <summary>สถานะระหว่างสร้างด่านที่ helper ใช้ร่วมกัน.</summary>
        private sealed class Context // บริบทการสร้าง
        {
            public readonly string MapId; // ชื่อแมพ
            public readonly int Level; // เลขด่าน
            public readonly Inputs In; // ข้อมูลเข้า
            public readonly Result Result = new Result(); // ผลลัพธ์ที่กำลังสะสม
            /// <summary>ชิ้นที่เดินได้และอุปสรรค.</summary>
            public readonly Transform Course; // กลุ่มเส้นทาง
            /// <summary>ของตกแต่ง (ไม่มี collider).</summary>
            public readonly Transform Scenery; // กลุ่มฉาก
            /// <summary>วัสดุ palette ของเนินแท่น (null = สีเขียว KayKit เดิม).</summary>
            public Material PadMaterial; // วัสดุเนินแท่น
            /// <summary>ชุดสี KayKit (1-8) ของเนินแท่น; 1 = หญ้าเขียว, 5 = ทรายทอง.</summary>
            public int PadColorSet = 1; // ชุดสีของเนิน
            /// <summary>ถ้าตั้งไว้ ทุกเกาะหญ้าจะมีแผ่นบาง ๆ วัสดุนี้ปิดด้านบน (หิมะ, น้ำแข็ง).</summary>
            public Material PadCapMaterial; // วัสดุแผ่นปิดบนเนิน

            public Context(string mapId, int level, Inputs inputs) // สร้างบริบทใหม่
            {
                MapId = mapId; // เก็บชื่อแมพ
                Level = level; // เก็บเลขด่าน
                In = inputs; // เก็บข้อมูลเข้า
                Course = NewLevelRoot("Course", inputs.Root); // กลุ่ม Course ใต้ Root
                Scenery = NewLevelRoot("Scenery", inputs.Root); // กลุ่ม Scenery ใต้ Root
            }
        }

        private const string KayKitFolder = "Assets/ThirdParty/KayKit_Forest_Nature_Pack_1.0_EXTRA/Assets/fbx(unity)/Color1/"; // โฟลเดอร์โมเดล KayKit ชุดสี 1
        private const string PaletteTexturePath = KayKitFolder + "forest_texture.png"; // texture palette ของ KayKit

        /// <summary>True เมื่อด่านนี้มี layout จริง (ไม่งั้นใช้ layout เริ่มต้น).</summary>
        internal static bool HasLayout(string mapId, int level) => // มี layout หรือไม่
            (mapId == "Rainforest" || mapId == "Valley" || mapId == "Desert" || mapId == "Glacier") && (level == 1 || level == 2); // 4 แมพ ด่าน 1-2

        /// <summary>สร้าง layout ของด่านเดียวใต้ <see cref="Inputs.Root"/>. ถ้าพังจะ log ชื่อแมพ/ด่านแล้ว throw ต่อ.</summary>
        internal static Result Build(string mapId, int level, Inputs inputs) // สร้างด่านเดี่ยว
        {
            try // ส่วนที่อาจผิดพลาด จับไว้ log
            {
                if (inputs.Root == null) throw new ArgumentException("Inputs.Root is missing."); // ไม่มี Root = ผิดพลาด
                var ctx = new Context(mapId, level, inputs); // เตรียมบริบท
                BuildLevel(ctx); // สร้างด่านตามแมพ
                ctx.Result.RecomputeCourseBounds(); // คำนวณขอบเขตเส้นทาง
                Debug.Log("[MapLevelBuilder] Built " + mapId + " level " + level + ": " // log สรุปผล
                          + ctx.Result.Checkpoints.Count + " checkpoint(s), " + ctx.Result.Hazards.Count + " trap(s), " // จำนวน checkpoint และกับดัก
                          + ctx.Result.Shards.Count + " shard(s)."); // จำนวน Shard
                return ctx.Result; // ส่งผลกลับ
            }
            catch (Exception e) // จับข้อผิดพลาด
            {
                Debug.LogError("[MapLevelBuilder] FAILED to build " + mapId + " level " + level + ": " + e); // log ว่าสร้างไม่สำเร็จ
                throw; // โยนต่อให้ batch build ล้ม
            }
        }

        /// <summary>เรียก layout ของแมพ/ด่านใน <paramref name="ctx"/> แล้วตรวจว่ามีเส้นชัยและ checkpoint.</summary>
        private static void BuildLevel(Context ctx) // เลือก layout ตามแมพ
        {
            string mapId = ctx.MapId; // ชื่อแมพ
            int level = ctx.Level; // เลขด่าน
            if (mapId == "Rainforest" && level == 1) BuildRainforest1(ctx); // ป่าฝน ด่าน 1
            else if (mapId == "Rainforest" && level == 2) BuildRainforest2(ctx); // ป่าฝน ด่าน 2
            else if (mapId == "Valley" && level == 1) BuildValley1(ctx); // หุบเขา ด่าน 1
            else if (mapId == "Valley" && level == 2) BuildValley2(ctx); // หุบเขา ด่าน 2
            else if (mapId == "Desert" && level == 1) BuildDesert1(ctx); // ทะเลทราย ด่าน 1
            else if (mapId == "Desert" && level == 2) BuildDesert2(ctx); // ทะเลทราย ด่าน 2
            else if (mapId == "Glacier" && level == 1) BuildGlacier1(ctx); // ธารน้ำแข็ง ด่าน 1
            else if (mapId == "Glacier" && level == 2) BuildGlacier2(ctx); // ธารน้ำแข็ง ด่าน 2
            else throw new ArgumentException("No layout for " + mapId + " level " + level + "."); // ไม่มี layout นี้

            if (ctx.Result.Finish == null) throw new InvalidOperationException("Level " + level + " created no finish pad."); // ต้องมีเส้นชัย
            if (ctx.Result.Checkpoints.Count == 0) throw new InvalidOperationException("Level " + level + " created no checkpoint."); // ต้องมี checkpoint
        }

        // ------------------------------------------------------------------ แมพรวม (ด่าน 1 + ด่าน 2 ในฉากเดียว)

        // รอยต่อระหว่างเส้นชัยด่าน 1 กับจุดเริ่มด่าน 2 (เมตร). ด่าน 2 ขยับแค่ X/Z (และยกขึ้นถ้าต่างระดับมาก),
        // มีบันไดเดินลงจากเส้นชัยด่าน 1 ไปแท่นเริ่มด่าน 2.
        private const float ConnectorMaxStepRise = 0.5f;  // ระยะลงต่อขั้น (แค่ให้ดู; เดินบนทางลาดที่ซ่อนอยู่)
        private const float ConnectorRampAngleDeg = 33f;  // ความชันบันได ต่ำกว่าขีด 50° ของตัวละคร เดินได้ทั้งขึ้นลง
        private const float ConnectorWidth = 4f;          // ความกว้างแต่ละขั้นตามแกน X
        private const float ConnectorRampThickness = 0.6f; // ความหนาทางลาดล่องหนที่เหยียบ
        private const float ConnectorEndGap = 0f;         // บันไดจบชิดแท่นเริ่มด่าน 2 (ไม่ต้องกระโดด)
        private const float MergedStartPadSize = 6f;      // ขนาดแท่นเริ่มด่าน 2 (เท่า StartPad ของ ObbyTestSceneBuilder)
        private const float ConnectorLiftAbove = 6f;      // ต่างระดับเกินนี้ให้ยกด่าน 2 แทนการต่อบันได
        private const float ConnectorTargetDrop = 3f;     // ระยะที่เหลือให้เดินลงหลังยกแล้ว
        private const float MergedStartPadTopY = 0f;      // ความสูงผิวแท่นเริ่มด่าน 2 (พิกัดท้องถิ่นด่าน 2)
        /// <summary>ลบฉากที่ล้ำไปฝั่งอีกด่านของรอยต่อ (หลังเลื่อนแล้วแถบฉากซ้อนกัน).</summary>
        private const bool CullSceneryAcrossJoin = true; // เปิดการลบฉากที่ซ้อน

        /// <summary>
        /// ทั้งสองด่านปูพื้นแผ่นใหญ่แบบเดียวกัน (เช่นทรายดูดทะเลทราย) พอเลื่อนด่าน 2 มาแล้วแผ่นซ้อนกันกระพริบ (z-fighting):
        /// เลื่อนแผ่นของด่าน 2 ไป +Z ให้เริ่มตรงที่แผ่นด่าน 1 จบพอดี.
        /// </summary>
        private static void AbutGroundSheets(Transform scenery1, Transform scenery2) // ต่อแผ่นพื้นให้ชนกันพอดี
        {
            if (scenery1 == null || scenery2 == null) return; // ไม่มีฉากก็ไม่ต้องทำ
            foreach (MeshFilter sheet2 in scenery2.GetComponentsInChildren<MeshFilter>(true)) // ทุก mesh ของด่าน 2
            {
                if (!IsGroundSheet(sheet2)) continue; // ข้ามถ้าไม่ใช่แผ่นพื้น
                foreach (MeshFilter sheet1 in scenery1.GetComponentsInChildren<MeshFilter>(true)) // หาแผ่นคู่ในด่าน 1
                {
                    if (!IsGroundSheet(sheet1) || sheet1.sharedMesh != sheet2.sharedMesh) continue; // ต้องเป็นแผ่นพื้น mesh เดียวกัน
                    Bounds b1 = sheet1.GetComponent<Renderer>().bounds, b2 = sheet2.GetComponent<Renderer>().bounds; // ขอบเขตทั้งสองแผ่น
                    if (b2.min.z >= b1.max.z || b2.max.z <= b1.min.z) continue; // ไม่ซ้อนกันก็ข้าม
                    sheet2.transform.position += new Vector3(0f, 0f, b1.max.z - b2.min.z); // เลื่อนแผ่นด่าน 2 ไปต่อท้าย
                }
            }
        }

        /// <summary>ด่าน 2 ถูกยกขึ้น <paramref name="lift"/>: ใส่ก้อนทึบใต้แผ่นพื้นแต่ละแผ่น (ภาพอย่างเดียว) ให้ดูเป็นที่ราบสูง ไม่ใช่พื้นลอย.</summary>
        private static void SkirtRaisedGround(Transform scenery2, float lift) // เติมฐานใต้พื้นที่ยก
        {
            if (scenery2 == null) return; // ไม่มีฉากก็จบ
            foreach (MeshFilter sheet in scenery2.GetComponentsInChildren<MeshFilter>(true)) // ทุก mesh ของด่าน 2
            {
                if (!IsGroundSheet(sheet)) continue; // เอาเฉพาะแผ่นพื้น
                Renderer r = sheet.GetComponent<Renderer>(); // renderer ของแผ่น
                Bounds b = r.bounds; // ขอบเขตแผ่น
                float height = lift + 2f; // ยาวลงไปต่ำกว่าพื้นด่านล่าง
                GameObject skirt = GameObject.CreatePrimitive(PrimitiveType.Cube); // ก้อนลูกบาศก์เป็นฐาน
                skirt.name = sheet.name + "_RaisedSkirt"; // ตั้งชื่อ
                Object.DestroyImmediate(skirt.GetComponent<Collider>()); // ภาพอย่างเดียว ลบ collider
                skirt.transform.SetParent(scenery2, true); // ใส่ใต้ฉากด่าน 2
                skirt.transform.position = new Vector3(b.center.x, b.min.y - height * 0.5f, b.center.z); // วางใต้แผ่นพอดี
                skirt.transform.rotation = Quaternion.identity; // ไม่หมุน
                Vector3 ls = scenery2.lossyScale; // scale โลกของกลุ่มแม่
                skirt.transform.localScale = new Vector3(b.size.x / ls.x, height / ls.y, b.size.z / ls.z); // ขนาดเท่าแผ่น
                skirt.GetComponent<Renderer>().sharedMaterial = r.sharedMaterial; // ใช้วัสดุเดียวกับแผ่น
            }
        }

        private static bool IsGroundSheet(MeshFilter f) // เป็นแผ่นพื้นใหญ่แบนหรือไม่
        {
            Renderer r = f.sharedMesh != null ? f.GetComponent<Renderer>() : null; // ต้องมี mesh และ renderer
            if (r == null) return false; // ไม่มีก็ไม่ใช่
            Vector3 size = r.bounds.size; // ขนาดในโลก
            return size.x > 15f && size.z > 15f && size.y < 1f; // กว้างยาวเกิน 15 ม. และบางกว่า 1 ม.
        }

        /// <summary>True เมื่อทั้งด่าน 1 และ 2 ของแมพมี layout ให้ <see cref="BuildMerged"/> สร้างได้.</summary>
        internal static bool HasMergedLayout(string mapId) => HasLayout(mapId, 1) && HasLayout(mapId, 2); // ต้องมีทั้งสองด่าน

        /// <summary>
        /// สร้างด่าน 1 และ 2 ของแมพเป็นเส้นทางเดียวต่อเนื่องใต้ <see cref="Inputs.Root"/>: ด่าน 1 ใต้ "Level_L1"
        /// (ย้าย "StartPad" เข้าไปด้วย), บันได "Connector", แล้วด่าน 2 ใต้ "Level_L2" เลื่อนมาต่อท้ายเส้นชัยด่าน 1.
        /// เส้นชัยด่าน 1 กลายเป็น checkpoint, เส้นชัยด่าน 2 (แท่นสภาพอากาศ) จบด่าน. เก็บ Shard ของด่าน 2 เท่านั้น
        /// (แมพละหนึ่ง Shard). ถ้าพังจะ log แล้ว throw. Implements: story-004.
        /// </summary>
        internal static Result BuildMerged(string mapId, Inputs inputs) // สร้างแมพรวมสองด่าน
        {
            try // ส่วนที่อาจผิดพลาด จับไว้ log
            {
                if (inputs.Root == null) throw new ArgumentException("Inputs.Root is missing."); // ไม่มี Root = ผิดพลาด

                // --- ด่าน 1 (สร้างที่จุดกำเนิดเหมือนเดิม)
                Transform root1 = NewLevelRoot("Level_L1", inputs.Root); // กลุ่มของด่าน 1
                Transform startPad = inputs.Root.Find("StartPad"); // แท่นเริ่มที่ ObbyTestSceneBuilder สร้าง
                if (startPad != null) startPad.SetParent(root1, true); // ย้ายเข้าด่าน 1 (StartIsland หามันใต้ In.Root)
                Inputs in1 = inputs; in1.Root = root1; // ข้อมูลเข้าของด่าน 1
                var ctx1 = new Context(mapId, 1, in1); // บริบทด่าน 1
                BuildLevel(ctx1); // สร้างด่าน 1

                // --- ด่าน 2 (สร้างที่จุดกำเนิดแล้วค่อยเลื่อน) มีแท่นเริ่มธรรมดาของตัวเอง
                Transform root2 = NewLevelRoot("Level_L2", inputs.Root); // กลุ่มของด่าน 2
                Inputs in2 = inputs; in2.Root = root2; // ข้อมูลเข้าของด่าน 2
                var ctx2 = new Context(mapId, 2, in2); // บริบทด่าน 2
                // แท่นธรรมดา ไม่ใช่ checkpoint: ปลายด่าน 1 ที่อยู่ก่อนหน้าเป็น checkpoint ของรอยต่อแล้ว (play-test).
                ObbyTestSceneBuilder.CreatePlatform("StartPad", // สร้างแท่นเริ่มด่าน 2
                    new ObbyTestSceneBuilder.PlatformSpec("StartPad", 0f, MergedStartPadTopY, 0f, MergedStartPadSize, MergedStartPadSize), // ขนาดและตำแหน่ง
                    inputs.PlatformMaterial, root2); // วัสดุและกลุ่มแม่
                BuildLevel(ctx2); // สร้างด่าน 2

                // --- เส้นชัยด่าน 1 ไม่จบเกมแล้ว: เปลี่ยนเป็น checkpoint
                FinishTrigger l1Finish = ctx1.Result.Finish; // เส้นชัยด่าน 1
                Transform l1Pad = l1Finish.transform.parent; // แท่นของเส้นชัย
                Vector3 l1Top = ctx1.Result.FinishTop; // จุดบนแท่นเส้นชัย
                float l1EdgeZ = l1Pad.position.z + l1Pad.lossyScale.z * 0.5f; // ขอบหน้าแท่นตาม Z
                Checkpoint l1End = FinishToCheckpoint(ctx1, l1Finish, l1Pad); // สลับเป็น checkpoint

                // --- บันไดเชื่อม: ลง (หรือขึ้น) จากระดับเส้นชัยด่าน 1 ไปแท่นเริ่มด่าน 2
                float bottomY = IslandBottomY(ctx1.Scenery, "FinishPad_Island", ctx1.Result.HazardTopY - 2f); // ก้นของเกาะเส้นชัย
                Transform connectorRoot = NewLevelRoot("Connector", inputs.Root); // กลุ่มบันได
                Inputs inC = inputs; inC.Root = connectorRoot; // ข้อมูลเข้าของบันได
                var ctxC = new Context(mapId, 1, inC) // บริบทบันได ใช้หน้าตาเนินแบบด่าน 1
                {
                    PadMaterial = ctx1.PadMaterial, PadColorSet = ctx1.PadColorSet, PadCapMaterial = ctx1.PadCapMaterial, // สีเนินเหมือนด่าน 1
                };
                // ต่างระดับสูงมาก (ป่าฝน ~10 ม.) จะได้บันไดยาวเปล่า ๆ: ยกด่าน 2 ให้เหลือเดินลงแค่ ConnectorTargetDrop.
                float rawDrop = l1Top.y - MergedStartPadTopY; // ต่างระดับก่อนยก
                float lift = rawDrop > ConnectorLiftAbove ? rawDrop - ConnectorTargetDrop : 0f; // ระยะยกด่าน 2
                float l2TopY = MergedStartPadTopY + lift; // ความสูงแท่นเริ่มด่าน 2 หลังยก
                float drop = l1Top.y - l2TopY; // ต่างระดับที่ต้องเดิน
                // บันไดชัน (สั้น) เดินบนทางลาดล่องหนที่ผ่านขอบบนของทุกขั้น เลยเดินขึ้นลงได้โดยไม่ต้องกระโดด.
                int steps = Mathf.Max(0, Mathf.CeilToInt(Mathf.Abs(drop) / ConnectorMaxStepRise - 0.0001f) - 1); // จำนวนขั้น
                float runLength = Mathf.Abs(drop) / Mathf.Tan(ConnectorRampAngleDeg * Mathf.Deg2Rad); // ระยะแนวราบของบันได
                float stepDepth = steps > 0 ? runLength / (steps + 1) : 0f; // ความลึกแต่ละขั้น
                for (int i = 1; i <= steps; i++) // วางทีละขั้น
                {
                    float top = l1Top.y - drop * i / (steps + 1); // ความสูงขั้นนี้
                    // ลง: ขอบไกลของขั้นแตะทางลาด; ขึ้น: ขอบใกล้แตะ.
                    float z = l1EdgeZ + stepDepth * (drop > 0f ? i - 0.5f : i + 0.5f); // ตำแหน่ง Z ของขั้น
                    Slab(ctxC, "Connector_Step_" + i, l1Top.x, top, z, ConnectorWidth, stepDepth, // สร้างขั้นบันได
                        inputs.PlatformMaterial, inputs.PlatformMaterial, bottomY); // วัสดุและก้นเสา
                }
                if (steps > 0) // มีขั้นบันไดจึงต้องมีทางลาด
                {
                    float rampAngle = Mathf.Atan2(drop, runLength) * Mathf.Rad2Deg; // มุมทางลาด (+ = ลงตาม +Z)
                    float slopeLength = Mathf.Sqrt(drop * drop + runLength * runLength); // ความยาวตามแนวลาด
                    var surfaceMid = new Vector3(l1Top.x, (l1Top.y + l2TopY) * 0.5f, l1EdgeZ + runLength * 0.5f); // กลางผิวทางลาด
                    Vector3 normal = Quaternion.Euler(rampAngle, 0f, 0f) * Vector3.up; // ทิศตั้งฉากผิวทางลาด
                    GameObject ramp = Prim(PrimitiveType.Cube, "Connector_WalkRamp", ctxC.Course, // ทางลาดที่เหยียบได้
                        surfaceMid - normal * (ConnectorRampThickness * 0.5f), // เลื่อนลงครึ่งความหนา
                        new Vector3(ConnectorWidth, ConnectorRampThickness, slopeLength + 0.2f), // ขนาดทางลาด
                        inputs.PlatformMaterial, new Vector3(rampAngle, 0f, 0f), keepCollider: true); // เก็บ collider ไว้
                    ramp.GetComponent<MeshRenderer>().enabled = false; // ซ่อนไม่ให้เห็น
                }
                float l2NearEdgeZ = l1EdgeZ + (steps > 0 ? runLength : 0f) + ConnectorEndGap; // ขอบใกล้ของด่าน 2

                // --- ย้ายด่าน 2 เข้าที่ (ทุกชิ้นอยู่ใต้ root2 จึงเลื่อนไปพร้อมกัน)
                var offset = new Vector3(l1Top.x, lift, l2NearEdgeZ + MergedStartPadSize * 0.5f); // ระยะเลื่อนด่าน 2
                root2.position = offset; // เลื่อนด่าน 2

                AbutGroundSheets(ctx1.Scenery, ctx2.Scenery); // กันพื้นซ้อนกระพริบ
                if (lift > 0f) SkirtRaisedGround(ctx2.Scenery, lift); // ยกแล้วเติมฐานใต้พื้น

                int culled = 0; // จำนวนฉากที่ลบ
                if (CullSceneryAcrossJoin) // ถ้าเปิดการลบฉากซ้อน
                {
                    float joinZ = (l1EdgeZ + l2NearEdgeZ) * 0.5f; // จุดกึ่งกลางรอยต่อ
                    culled += CullScenery(ctx1.Scenery, z => z > joinZ); // ลบฉากด่าน 1 ที่เลยรอยต่อ
                    culled += CullScenery(ctx2.Scenery, z => z < joinZ); // ลบฉากด่าน 2 ที่ล้ำกลับมา
                }

                // --- แมพละหนึ่ง Shard: เก็บของด่าน 2 (ด่านยากกว่า) ลบของด่าน 1
                var keptShards = new List<ShardPickup>(); // Shard ที่เก็บไว้
                if (ctx2.Result.Shards.Count > 0) // ด่าน 2 มี Shard
                {
                    foreach (ShardPickup s in ctx1.Result.Shards) if (s != null) Object.DestroyImmediate(s.gameObject); // ลบ Shard ด่าน 1
                    // ทางลับด่าน 1 มีไว้ไปหา Shard นั้นเท่านั้น: ไม่มี Shard แล้วก็เป็นทางตัน จึงลบด้วย.
                    int removed = RemoveSecretBranch(ctx1.Course) + RemoveSecretBranch(ctx1.Scenery); // ลบทางลับด่าน 1
                    if (removed > 0) Debug.Log("[MapLevelBuilder] " + mapId + ": removed level 1's secret branch (" + removed + " piece(s))."); // log จำนวนที่ลบ
                    keptShards.AddRange(ctx2.Result.Shards); // เก็บ Shard ด่าน 2
                }
                else // ด่าน 2 ไม่มี Shard
                {
                    Debug.LogWarning("[MapLevelBuilder] " + mapId + " level 2 placed no Shard; keeping level 1's."); // เตือน
                    keptShards.AddRange(ctx1.Result.Shards); // ใช้ของด่าน 1 แทน
                }
                keptShards.RemoveAll(s => s == null); // ตัดตัวที่ถูกลบแล้ว
                if (keptShards.Count > 1) // มีเกินหนึ่ง
                {
                    for (int i = 1; i < keptShards.Count; i++) Object.DestroyImmediate(keptShards[i].gameObject); // ลบส่วนเกิน
                    keptShards.RemoveRange(1, keptShards.Count - 1); // เหลือตัวแรกตัวเดียว
                    Debug.LogWarning("[MapLevelBuilder] " + mapId + ": more than one Shard placed; kept the first."); // เตือน
                }

                // --- ผลรวมของแมพ
                var merged = new Result(); // ผลลัพธ์ใหม่
                merged.Checkpoints.AddRange(ctx1.Result.Checkpoints); // checkpoint ด่าน 1
                merged.Checkpoints.Add(l1End); // checkpoint ที่เคยเป็นเส้นชัยด่าน 1
                merged.Checkpoints.AddRange(ctx2.Result.Checkpoints); // checkpoint ด่าน 2
                merged.Hazards.AddRange(ctx1.Result.Hazards); // กับดักด่าน 1
                merged.Hazards.AddRange(ctx2.Result.Hazards); // กับดักด่าน 2
                merged.Shards.AddRange(keptShards); // Shard ที่เหลือ
                merged.Finish = ctx2.Result.Finish; // เส้นชัยคือของด่าน 2
                merged.FinishTop = ctx2.Result.FinishTop + offset; // จุดบนเส้นชัยหลังเลื่อน
                merged.SuctionSpotYaw = ctx2.Result.SuctionSpotYaw; // มุมหันตอนดูด
                merged.HazardTopY = Mathf.Min(ctx1.Result.HazardTopY, ctx2.Result.HazardTopY); // ระดับอันตรายต่ำสุด
                merged.Level2Lift = lift; // ระยะยกด่าน 2
                merged.Level2StartZ = l2NearEdgeZ; // จุดเริ่มด่าน 2
                merged.RecomputeCourseBounds(); // คำนวณขอบเขต

                Debug.Log("[MapLevelBuilder] Built merged " + mapId + ": level 2 offset " + offset + ", " + steps // log สรุป
                          + " connector step(s), " + merged.Checkpoints.Count + " checkpoint(s), " + merged.Hazards.Count // จำนวนขั้น checkpoint กับดัก
                          + " trap(s), " + merged.Shards.Count + " shard(s), " + culled + " overlapping scenery piece(s) removed."); // จำนวน Shard และฉากที่ลบ
                return merged; // ส่งผลกลับ
            }
            catch (Exception e) // จับข้อผิดพลาด
            {
                Debug.LogError("[MapLevelBuilder] FAILED to build merged " + mapId + ": " + e); // log ว่าสร้างไม่สำเร็จ
                throw; // โยนต่อ
            }
        }

        private static Transform NewLevelRoot(string name, Transform parent) // สร้าง GameObject เปล่าใต้ parent
        {
            var t = new GameObject(name).transform; // สร้างวัตถุใหม่
            t.SetParent(parent, false); // ใส่ใต้ parent
            t.localPosition = Vector3.zero; // ตำแหน่งศูนย์
            t.localRotation = Quaternion.identity; // ไม่หมุน
            t.localScale = Vector3.one; // scale ปกติ
            return t; // ส่งกลับ
        }

        /// <summary>สลับ finish trigger ของด่าน 1 เป็น checkpoint บนแท่นเดิม และลบธงเส้นชัยออก.</summary>
        private static Checkpoint FinishToCheckpoint(Context c, FinishTrigger finish, Transform pad) // เส้นชัย -> checkpoint
        {
            GameObject trigger = finish.gameObject; // วัตถุของ trigger
            Object.DestroyImmediate(finish); // ลบคอมโพเนนต์เส้นชัย
            Checkpoint cp = trigger.AddComponent<Checkpoint>(); // ใส่ checkpoint แทน
            pad.name = "Checkpoint_L1End"; // ตั้งชื่อแท่นใหม่
            trigger.name = "Checkpoint_L1End_Trigger"; // ตั้งชื่อ trigger ใหม่
            // checkpoint ไม่มีธง (HUD ขึ้น "Checkpoint!" แทน): ลบธงเส้นชัยด่าน 1.
            foreach (string part in new[] { "Finish_Flag_Cloth", "Finish_Flag_Pole" }) // ผ้าธงและเสาธง
            {
                Transform flag = c.Course.Find(part); // หาชิ้นธง
                if (flag != null) Object.DestroyImmediate(flag.gameObject); // เจอก็ลบ
            }
            return cp; // ส่ง checkpoint กลับ
        }

        /// <summary>ก้นของเกาะหญ้าชื่อที่ระบุใต้ <paramref name="scenery"/> หรือ <paramref name="fallback"/>.</summary>
        private static float IslandBottomY(Transform scenery, string islandName, float fallback) // หาก้นเกาะ
        {
            Transform island = scenery.Find(islandName); // หาเกาะ
            if (island == null) return fallback; // ไม่เจอใช้ค่าสำรอง
            Bounds b = RendererBounds(island.gameObject); // ขอบเขตของเกาะ
            return b.size.y > 0.01f ? b.min.y : fallback; // มีความสูงจริงก็ใช้ก้น
        }

        /// <summary>ลบลูกตรงของ <paramref name="scenery"/> ที่ Z กลางในโลกเข้าเงื่อนไข <paramref name="drop"/>. คืนจำนวน.</summary>
        private static int CullScenery(Transform scenery, Func<float, bool> drop) => // ลบฉากตามตำแหน่ง Z
            DestroyChildrenWhere(scenery, child => // ตรวจลูกทีละชิ้น
            {
                Bounds b = RendererBounds(child.gameObject); // ขอบเขตของชิ้น
                return drop(b.size.sqrMagnitude > 0.0001f ? b.center.z : child.position.z); // ใช้ Z กลางหรือ Z ตำแหน่ง
            });

        /// <summary>เก็บลูกตรงของ <paramref name="parent"/> ที่เข้าเงื่อนไขก่อน แล้วค่อยลบทั้งหมด. คืนจำนวนที่ลบ.</summary>
        private static int DestroyChildrenWhere(Transform parent, Func<Transform, bool> match) // ลบลูกตามเงื่อนไข
        {
            var doomed = new List<GameObject>(); // รายการที่จะลบ
            foreach (Transform child in parent) if (match(child)) doomed.Add(child.gameObject); // เก็บก่อน (ห้ามลบระหว่างวน)
            foreach (GameObject go in doomed) Object.DestroyImmediate(go); // ลบทีหลัง
            return doomed.Count; // จำนวนที่ลบ
        }

        // ------------------------------------------------------------------ helpers

        /// <summary>สร้าง primitive ไม่มี collider (ยกเว้นขอ) และปิดเงาเป็นค่าเริ่มต้น (งบ WebGL มือถือ).</summary>
        private static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 localPosition, Vector3 localScale, // รูปทรง ชื่อ แม่ ตำแหน่ง ขนาด
            Material material, Vector3 localEuler = default, bool keepCollider = false) // วัสดุ มุม และเก็บ collider ไหม
        {
            GameObject go = GameObject.CreatePrimitive(type); // สร้างรูปทรง
            go.name = name; // ตั้งชื่อ
            go.transform.SetParent(parent, false); // ใส่ใต้แม่
            go.transform.localPosition = localPosition; // ตำแหน่ง
            go.transform.localRotation = Quaternion.Euler(localEuler); // มุมหมุน
            go.transform.localScale = localScale; // ขนาด
            var renderer = go.GetComponent<MeshRenderer>(); // renderer
            renderer.sharedMaterial = material; // ใส่วัสดุ
            renderer.shadowCastingMode = ShadowCastingMode.Off; // ไม่ทอดเงา
            if (!keepCollider) Object.DestroyImmediate(go.GetComponent<Collider>()); // ลบ collider ถ้าไม่ต้องการ
            return go; // ส่งกลับ
        }

        /// <summary>แทนวัสดุทุกช่องของ renderer ด้วย <paramref name="material"/> ตัวเดียว (สีตามภูมิอากาศ).</summary>
        private static void ReplaceAllMaterials(Renderer r, Material material) // เปลี่ยนวัสดุทั้งหมด
        {
            var shared = new Material[r.sharedMaterials.Length]; // อาร์เรย์ขนาดเท่าเดิม
            for (int i = 0; i < shared.Length; i++) shared[i] = material; // ใส่วัสดุเดียวกันทุกช่อง
            r.sharedMaterials = shared; // กำหนดกลับ
        }

        /// <summary>
        /// วางโมเดล KayKit เป็นฉากภาพอย่างเดียว: ลบ collider, ปิดเงา, แทนวัสดุด้วย <paramref name="material"/> (ถ้ามี).
        /// ถ้าไม่เจอโมเดลจะเตือนและคืน null.
        /// </summary>
        private static GameObject PlaceModel(string modelName, Vector3 worldPosition, Vector3 euler, Vector3 scale, // ชื่อโมเดล ตำแหน่ง มุม ขนาด
            Material material, Transform parent, int colorSet = 1) // วัสดุ แม่ และชุดสี
        {
            string path = colorSet == 1 ? KayKitFolder + modelName + "_Color1.fbx" // ชุดสี 1 ใช้โฟลเดอร์หลัก
                : KayKitFolder.Replace("/Color1/", "/Color" + colorSet + "/") + modelName + "_Color" + colorSet + ".fbx"; // ชุดสีอื่นเปลี่ยนโฟลเดอร์
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path); // โหลดโมเดล
            if (prefab == null) // ไม่เจอ
            {
                Debug.LogWarning("[MapLevelBuilder] Model not found, skipped: " + path); // เตือน
                return null; // ข้าม
            }

            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent); // สร้างอินสแตนซ์
            go.name = modelName; // ตั้งชื่อ
            go.transform.SetPositionAndRotation(worldPosition, Quaternion.Euler(euler)); // วางตำแหน่งและมุม
            go.transform.localScale = scale; // ขนาด
            foreach (Collider col in go.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(col); // ลบ collider ทั้งหมด
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true)) // ทุก renderer
            {
                r.shadowCastingMode = ShadowCastingMode.Off; // ไม่ทอดเงา
                r.receiveShadows = false; // ไม่รับเงา
                if (material != null) ReplaceAllMaterials(r, material); // เปลี่ยนสีถ้าให้วัสดุมา
            }
            return go; // ส่งกลับ
        }

        /// <summary>
        /// วาง prefab ของ prop (โมเดล Meshy ใน Assets/Art/Props) เป็นภาพอย่างเดียว: ลบ collider, ปิดเงา,
        /// ย่อ/ขยายให้ด้านกว้างสุดเท่า <paramref name="width"/>, วางกลางก้น (หรือกลางบนเมื่อ <paramref name="hangFromTop"/>)
        /// ที่ <paramref name="anchor"/>. <paramref name="material"/> แทนวัสดุถ้าให้มา. ไม่เจอ prefab คืน null.
        /// </summary>
        internal static GameObject PlacePrefab(string prefabPath, Transform parent, Vector3 anchor, float width, // path แม่ จุดยึด ความกว้าง
            Material material = null, float yawDegrees = 0f, bool hangFromTop = false) // วัสดุ มุมหัน และแขวนจากบน
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath); // โหลด prefab
            if (prefab == null) // ไม่เจอ
            {
                Debug.LogWarning("[MapLevelBuilder] Prop prefab not found, using the stand-in: " + prefabPath); // เตือนว่าจะใช้ตัวแทน
                return null; // คืน null
            }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent); // สร้างอินสแตนซ์
            // คงการหมุนของ prefab เอง (แก้แกนตอน import FBX) แล้วหมุนรอบแกนตั้งของโลก.
            go.transform.SetPositionAndRotation(anchor, Quaternion.Euler(0f, yawDegrees, 0f) * prefab.transform.rotation); // วางและหมุน
            foreach (Collider col in go.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(col); // ลบ collider
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true)) // ทุก renderer
            {
                r.shadowCastingMode = ShadowCastingMode.Off; // ไม่ทอดเงา
                if (material != null) ReplaceAllMaterials(r, material); // เปลี่ยนวัสดุถ้าให้มา
            }
            Bounds b = RendererBounds(go); // ขอบเขตปัจจุบัน
            float wide = Mathf.Max(b.size.x, b.size.z); // ด้านที่กว้างสุด
            if (wide > 0.0001f) go.transform.localScale = go.transform.localScale * (width / wide); // ปรับขนาดให้ได้ความกว้าง
            b = RendererBounds(go); // ขอบเขตหลังปรับ
            float y = hangFromTop ? b.max.y : b.min.y; // ใช้ขอบบนหรือขอบล่าง
            go.transform.position += new Vector3(anchor.x - b.center.x, anchor.y - y, anchor.z - b.center.z); // เลื่อนให้ตรงจุดยึด
            return go; // ส่งกลับ
        }

        private const string CrystalFolder = "Assets/Art/Props/Rainforest/Crystal/"; // โฟลเดอร์คริสตัล
        private const string CrystalSourcePrefabPath = CrystalFolder + "Crystal.prefab"; // prefab คริสตัลต้นฉบับ
        private const string CrystalPrefabPath = CrystalFolder + "CrystalOnly.prefab"; // prefab คริสตัลไม่มีฐานหิน

        /// <summary>
        /// Shard คือคริสตัลล้วน: สำเนาโมเดลคริสตัล Meshy ที่ตัดฐานหินสีเทาออก (สามเหลี่ยมที่ texture ไม่ใช่สีม่วง).
        /// สร้างครั้งเดียว ไม่แก้ต้นฉบับ. คืน path prefab ที่ใช้ (ต้นฉบับถ้าสร้างสำเนาไม่ได้).
        /// </summary>
        private static string CrystalOnlyPrefab() // หา/สร้าง prefab คริสตัลล้วน
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(CrystalPrefabPath) != null) return CrystalPrefabPath; // มีแล้วใช้เลย
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(CrystalSourcePrefabPath); // โหลดต้นฉบับ
            MeshFilter filter = source != null ? source.GetComponentInChildren<MeshFilter>(true) : null; // mesh ของต้นฉบับ
            string texturePath = CrystalFolder + "Crystal_BaseColor.png"; // texture สีของคริสตัล
            if (filter == null || filter.sharedMesh == null || !System.IO.File.Exists(texturePath)) return CrystalSourcePrefabPath; // ขาดอะไรก็ใช้ต้นฉบับ

            var tex = new Texture2D(2, 2); // texture ชั่วคราว
            tex.LoadImage(System.IO.File.ReadAllBytes(texturePath)); // อ่านไฟล์รูป
            Mesh mesh = filter.sharedMesh; // mesh ต้นฉบับ
            Vector2[] uv = mesh.uv; // พิกัด UV
            int[] tris = mesh.triangles; // ดัชนีสามเหลี่ยม
            var kept = new List<int>(tris.Length); // สามเหลี่ยมที่เก็บไว้
            for (int t = 0; t < tris.Length; t += 3) // ทีละสามเหลี่ยม
            {
                Vector2 u = (uv[tris[t]] + uv[tris[t + 1]] + uv[tris[t + 2]]) / 3f; // UV กลางสามเหลี่ยม
                Color.RGBToHSV(tex.GetPixelBilinear(u.x, u.y), out float h, out float s, out float v); // สีตรงนั้นเป็น HSV
                if (!(h > 0.66f && h < 0.97f && s > 0.25f)) continue; // ไม่ใช่ม่วง/ชมพู (หินเป็นเทาหรือเขียวมอส) ข้าม
                kept.Add(tris[t]); kept.Add(tris[t + 1]); kept.Add(tris[t + 2]); // เก็บสามเหลี่ยมคริสตัล
            }
            Object.DestroyImmediate(tex); // ทิ้ง texture ชั่วคราว

            var only = Object.Instantiate(mesh); // สำเนา mesh
            only.name = "CrystalOnly"; // ตั้งชื่อ
            only.subMeshCount = 1; // submesh เดียว
            only.SetTriangles(kept, 0); // ใส่เฉพาะสามเหลี่ยมคริสตัล
            only.RecalculateBounds(); // คำนวณขอบเขตใหม่
            AssetDatabase.CreateAsset(only, CrystalFolder + "CrystalOnly_Mesh.asset"); // บันทึก mesh เป็น asset

            var copy = (GameObject)PrefabUtility.InstantiatePrefab(source); // สร้างอินสแตนซ์ต้นฉบับ
            PrefabUtility.UnpackPrefabInstance(copy, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction); // แกะออกจาก prefab
            copy.GetComponentInChildren<MeshFilter>(true).sharedMesh = only; // ใส่ mesh ใหม่
            PrefabUtility.SaveAsPrefabAsset(copy, CrystalPrefabPath); // บันทึกเป็น prefab ใหม่
            Object.DestroyImmediate(copy); // ลบอินสแตนซ์ชั่วคราว
            Debug.Log("[MapLevelBuilder] Made the crystal-only Shard (" + kept.Count / 3 + " of " + tris.Length / 3 + " triangles kept)."); // log ผล
            return CrystalPrefabPath; // คืน path ใหม่
        }

        /// <summary>
        /// วัสดุ palette ที่ช่องสีเขียว (หญ้า ใบไม้) ถูกเปลี่ยนเป็น <paramref name="green"/> (เช่นขาวหิมะ เขียวน้ำแข็ง);
        /// สีเทาและน้ำตาลคงเดิม. palette ใหม่สร้างครั้งเดียวที่ Assets/Art/Props/Palette/forest_texture_&lt;variant&gt;.png.
        /// </summary>
        private static Material RecolouredPaletteMat(string name, string variant, Color green, Color tint) // วัสดุ palette เปลี่ยนสีเขียว
        {
            string folder = "Assets/Art/Props/Palette"; // โฟลเดอร์ palette
            string texPath = folder + "/forest_texture_" + variant + ".png"; // ไฟล์ palette ของรูปแบบนี้
            if (!System.IO.File.Exists(texPath)) // ยังไม่มีไฟล์ก็สร้าง
            {
                if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/Art/Props", "Palette"); // สร้างโฟลเดอร์
                var tex = new Texture2D(2, 2); // texture ชั่วคราว
                tex.LoadImage(System.IO.File.ReadAllBytes(PaletteTexturePath)); // อ่าน palette ต้นฉบับ
                Color[] px = tex.GetPixels(); // พิกเซลทั้งหมด
                for (int i = 0; i < px.Length; i++) // ทีละพิกเซล
                {
                    Color.RGBToHSV(px[i], out float h, out float s, out float v); // แปลงเป็น HSV
                    if (h < 0.15f || h > 0.50f || s < 0.2f) continue; // ไม่ใช่ช่องสีเขียว ข้าม
                    Color c = green * Mathf.Lerp(0.85f, 1.05f, v); // คงความสว่างเดิมเล็กน้อยให้เห็นเงา
                    c.a = px[i].a; // คงค่าโปร่งใส
                    px[i] = c; // ใส่สีใหม่
                }
                tex.SetPixels(px); // เขียนพิกเซลกลับ
                System.IO.File.WriteAllBytes(texPath, tex.EncodeToPNG()); // บันทึกเป็น PNG
                Object.DestroyImmediate(tex); // ทิ้ง texture ชั่วคราว
                AssetDatabase.ImportAsset(texPath); // ให้ Unity import ไฟล์ใหม่
            }
            Material mat = ObbyTestSceneBuilder.GetOrCreateMaterial(name, tint); // วัสดุพร้อมสี tint
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texPath)); // ใส่ palette ใหม่
            EditorUtility.SetDirty(mat); // บอกให้บันทึก
            return mat; // ส่งกลับ
        }

        private static Material PaletteMat(string name, Color tint) // วัสดุ palette KayKit ย้อมสีตามภูมิอากาศ
        {
            Material mat = ObbyTestSceneBuilder.GetOrCreateMaterial(name, tint); // วัสดุพร้อมสี tint
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(PaletteTexturePath); // โหลด palette
            if (texture == null) Debug.LogWarning("[MapLevelBuilder] Palette texture not found: " + PaletteTexturePath); // ไม่เจอก็เตือน
            else mat.SetTexture("_BaseMap", texture); // เจอก็ใส่
            EditorUtility.SetDirty(mat); // บอกให้บันทึก
            return mat; // ส่งกลับ
        }

        /// <summary>วัสดุสีเรียบที่เรืองแสง (Shard สีม่วง).</summary>
        private static Material GlowMat(string name, Color color, float intensity) // วัสดุเรืองแสง
        {
            Material mat = ObbyTestSceneBuilder.GetOrCreateMaterial(name, color); // วัสดุพื้นฐาน
            mat.EnableKeyword("_EMISSION"); // เปิดการเปล่งแสง
            mat.SetColor("_EmissionColor", color * intensity); // สีและความแรงของแสง
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; // แสงแบบ realtime
            EditorUtility.SetDirty(mat); // บอกให้บันทึก
            return mat; // ส่งกลับ
        }

        /// <summary>วัสดุ unlit โปร่งแสง (เส้นลม, เสาอากาศ). ถ้าไม่มี shader URP Unlit ใช้ Lit แทน.</summary>
        private static Material AirMat(string name, Color color) // วัสดุโปร่งแสง
        {
            string path = ObbyTestSceneBuilder.MaterialFolder + "/" + name + ".mat"; // path ไฟล์วัสดุ
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path); // โหลดของเดิม
            if (mat == null) // ยังไม่มีก็สร้าง
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit"); // shader unlit
                if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit"); // สำรองเป็น lit
                mat = new Material(shader); // วัสดุใหม่
                AssetDatabase.CreateAsset(mat, path); // บันทึกเป็น asset
            }
            mat.SetFloat("_Surface", 1f); // ผิวแบบโปร่งใส
            mat.SetFloat("_Blend", 0f); // ผสมแบบ alpha
            mat.SetFloat("_SrcBlend", 5f);  // SrcAlpha
            mat.SetFloat("_DstBlend", 10f); // OneMinusSrcAlpha
            mat.SetFloat("_ZWrite", 0f); // ไม่เขียน depth
            mat.SetOverrideTag("RenderType", "Transparent"); // แท็กโปร่งใส
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); // เปิด keyword โปร่งใส
            mat.renderQueue = (int)RenderQueue.Transparent; // วาดในคิวโปร่งใส
            mat.SetShaderPassEnabled("ShadowCaster", false); // ไม่ทอดเงา
            mat.SetColor("_BaseColor", color); // สีหลัก
            EditorUtility.SetDirty(mat); // บอกให้บันทึก
            return mat; // ส่งกลับ
        }

        /// <summary>
        /// ตั้งค่า serialized field ของคอมโพเนนต์ตามชื่อ. รองรับ float, int, bool, string, Vector3, Vector3[],
        /// Color, Object reference และ null. ถ้าไม่เจอ field จะ log error พร้อมชื่อ.
        /// </summary>
        private static void SetFields(Object target, params (string name, object value)[] values) // ตั้งค่า field หลายตัว
        {
            var so = new SerializedObject(target); // ตัวแก้ค่า serialized
            foreach ((string name, object value) in values) // ทีละคู่ชื่อ-ค่า
            {
                SerializedProperty prop = so.FindProperty(name); // หา field
                if (prop == null) // ไม่เจอ
                {
                    Debug.LogError("[MapLevelBuilder] Missing serialized field '" + name + "' on " + target.GetType().Name); // แจ้งชื่อ field ที่หาย
                    continue; // ไปตัวถัดไป
                }

                switch (value) // เลือกตามชนิดค่า
                {
                    case null: prop.objectReferenceValue = null; break; // ล้าง reference
                    case float f: prop.floatValue = f; break; // ทศนิยม
                    case int i: // จำนวนเต็ม
                        if (prop.propertyType == SerializedPropertyType.Float) prop.floatValue = i; // field เป็น float ก็แปลง
                        else prop.intValue = i; // field เป็น int
                        break; // จบกรณี int
                    case bool b: prop.boolValue = b; break; // จริง/เท็จ
                    case string s: prop.stringValue = s; break; // ข้อความ
                    case Vector3 v: prop.vector3Value = v; break; // เวกเตอร์
                    case Vector3[] arr: // อาร์เรย์เวกเตอร์
                        prop.arraySize = arr.Length; // ตั้งขนาด
                        for (int k = 0; k < arr.Length; k++) prop.GetArrayElementAtIndex(k).vector3Value = arr[k]; // ใส่ทีละช่อง
                        break; // จบกรณีอาร์เรย์
                    case Color col: prop.colorValue = col; break; // สี
                    case Object o: prop.objectReferenceValue = o; break; // อ้างอิงวัตถุ Unity
                    default: // ชนิดที่ไม่รองรับ
                        Debug.LogError("[MapLevelBuilder] Unsupported value type " + value.GetType().Name + " for field '" + name + "'."); // แจ้งเตือน
                        break; // จบกรณีไม่รองรับ
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่าทั้งหมด
        }

        /// <summary>
        /// แท่นแบน (แท่นเริ่ม / ที่ลง): box collider คงไว้ให้เล่น ส่วนที่เห็นคือเนินหญ้า KayKit (บนเขียว ข้างหิน)
        /// เต็มพื้นที่เดียวกันลงไปถึงน้ำ.
        /// </summary>
        private static GameObject Slab(Context c, string name, float x, float topY, float z, float sizeX, float sizeZ, Material material, Material pillarMaterial, float pillarBottomY) // สร้างแท่นเดินได้
        {
            GameObject slab = ObbyTestSceneBuilder.CreatePlatform(name, new ObbyTestSceneBuilder.PlatformSpec(name, x, topY, z, sizeX, sizeZ), material, c.Course); // กล่อง collider ของแท่น
            if (GrassIsland(c, name + "_Island", x, topY, z, sizeX, sizeZ, pillarBottomY) != null) // มีเนินหญ้า
                slab.GetComponent<MeshRenderer>().enabled = false; // ซ่อนกล่อง ให้เห็นเนินแทน
            else // ไม่มีโมเดลเนิน
                Pillar(c, name + "_Pillar", x, z, topY - 0.9f, pillarBottomY, Mathf.Min(sizeX, sizeZ) * 0.5f - 0.2f, pillarMaterial); // ใช้เสาหินแทน
            return slab; // ส่งกลับ
        }

        /// <summary>แสดงแท่นเริ่ม (กล่องเทาจาก ObbyTestSceneBuilder) เป็นเนินหญ้าแทน; กล่องยังมี collider.</summary>
        private static void StartIsland(Context c, float sizeX, float sizeZ, float bottomY) // เปลี่ยนหน้าตาแท่นเริ่ม
        {
            Transform pad = c.In.Root.Find("StartPad"); // หาแท่นเริ่มใต้ Root
            GameObject padGo = pad != null ? pad.gameObject : GameObject.Find("StartPad"); // ไม่เจอก็หาทั้งฉาก
            if (GrassIsland(c, "StartPad_Island", 0f, 0f, 0f, sizeX, sizeZ, bottomY) != null && padGo != null) // สร้างเนินสำเร็จ
                padGo.GetComponent<MeshRenderer>().enabled = false; // ซ่อนกล่องเทา
        }

        // เนินหญ้า KayKit ตามความสูง (ฐาน 8 x 8); เลือกอันที่ไม่ต้องยืดมากเกินไป.
        private static readonly (string model, float height)[] GrassHills = // รายการเนินกับความสูง
        {
            ("Hill_8x8x2", 2f), ("Hill_8x8x4", 4f), ("Hill_8x8x8", 8f), // สูง 2, 4, 8 เมตร
        };

        /// <summary>
        /// เนินหญ้า KayKit (ภาพอย่างเดียว) ขยายให้ครอบ <paramref name="sizeX"/> x <paramref name="sizeZ"/>
        /// ยอดหญ้าที่ <paramref name="topY"/> ฐานที่ <paramref name="bottomY"/>. ไม่มีโมเดลคืน null.
        /// </summary>
        private static GameObject GrassIsland(Context c, string name, float x, float topY, float z, float sizeX, float sizeZ, float bottomY, // ชื่อ ตำแหน่ง ขนาด ฐาน
            Material material = null, Transform parent = null) // วัสดุและแม่ (ถ้าไม่ให้ใช้ค่าของบริบท)
        {
            float height = Mathf.Max(0.5f, topY - bottomY); // ความสูงอย่างน้อย 0.5 ม.
            string model = GrassHills[GrassHills.Length - 1].model; // ค่าเริ่มต้นเนินสูงสุด
            foreach ((string m, float h) in GrassHills) // หาเนินที่เหมาะ
            {
                if (h >= height * 0.75f) { model = m; break; } // อันแรกที่สูงพอ
            }

            GameObject go = PlaceModel(model, Vector3.zero, Vector3.zero, Vector3.one, material != null ? material : c.PadMaterial, // วางโมเดลเนิน
                parent != null ? parent : c.Scenery, material != null ? 1 : c.PadColorSet); // แม่และชุดสี
            if (go == null) return null; // ไม่มีโมเดล
            // พื้นที่เดินได้: เงาของ Sam ต้องตกบนมัน (prop อื่นไม่รับเงาเพื่องบมือถือ).
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true)) r.receiveShadows = true; // ให้รับเงา
            Bounds b = RendererBounds(go); // ขอบเขตก่อนปรับ
            if (b.size.x < 0.01f || b.size.y < 0.01f || b.size.z < 0.01f) return go; // ขนาดผิดปกติ ไม่ปรับ
            go.transform.localScale = new Vector3(sizeX / b.size.x, height / b.size.y, sizeZ / b.size.z); // ยืดให้พอดี
            b = RendererBounds(go); // ขอบเขตหลังปรับ
            go.transform.position += new Vector3(x - b.center.x, topY - b.max.y, z - b.center.z); // เลื่อนให้ยอดตรงตำแหน่ง
            go.name = name; // ตั้งชื่อ
            if (c.PadCapMaterial != null) // มีวัสดุปิดบน
            {
                // แผ่นหิมะ / น้ำแข็งบาง ๆ บนยอดเนิน (palette KayKit ไม่มีสีขาว).
                GameObject cap = Prim(PrimitiveType.Cube, name + "_Cap", go.transform.parent, Vector3.zero, // แผ่นปิด
                    new Vector3(Mathf.Max(0.1f, sizeX - 0.1f), 0.3f, Mathf.Max(0.1f, sizeZ - 0.1f)), c.PadCapMaterial); // ขนาดเล็กกว่าเนินนิดหน่อย
                cap.transform.position = new Vector3(x, topY + 0.03f - 0.15f, z); // วางบนยอดเนิน
            }
            return go; // ส่งกลับ
        }

        private static Bounds RendererBounds(GameObject go) // ขอบเขตรวมของทุก renderer
        {
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true); // renderer ทั้งหมด
            if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.zero); // ไม่มีก็คืนจุดเดียว
            Bounds b = renderers[0].bounds; // เริ่มจากตัวแรก
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds); // รวมตัวที่เหลือ
            return b; // ส่งกลับ
        }

        /// <summary>
        /// ลบลูกตรงของ <paramref name="parent"/> ที่ชื่อขึ้นต้นด้วย "Secret" (แท่น, geyser และเกาะของทางลับ).
        /// ใช้กับด่าน 1 ของแมพรวมที่ Shard ถูกลบ. คืนจำนวน.
        /// </summary>
        public static int RemoveSecretBranch(Transform parent) => // ลบทางลับ
            parent == null ? 0 : DestroyChildrenWhere(parent, child => child.name.StartsWith("Secret")); // ไม่มีแม่คืน 0

        /// <summary>เสาหินโผล่จากน้ำใต้แท่น (ภาพอย่างเดียว; collider อยู่ที่แท่น).</summary>
        private static void Pillar(Context c, string name, float x, float z, float topY, float bottomY, float radius, Material material) // สร้างเสาหิน
        {
            float height = topY - bottomY; // ความสูงเสา
            if (height <= 0.05f) return; // เตี้ยเกินไม่ต้องสร้าง
            Prim(PrimitiveType.Cylinder, name, c.Scenery, new Vector3(x, bottomY + height * 0.5f, z), // ทรงกระบอกกลางเสา
                new Vector3(radius * 2f, height * 0.5f, radius * 2f), material); // ขนาดเสา
        }

        // ธงสูงประมาณ Sam (1.4 ม.) ให้ดูเป็นเครื่องหมาย ไม่ใช่หอคอย.
        private const float FlagPoleHeight = 1.4f; // ความสูงเสาธง
        private static readonly Vector3 FlagClothSize = new Vector3(0.62f, 0.4f, 0.04f); // ขนาดผ้าธง

        /// <summary>ธงสั้น (เสา + ผ้า) ตั้งบน <paramref name="groundPoint"/>; คืน renderer ของผ้า.</summary>
        private static Renderer AddFlag(Context c, string name, Vector3 groundPoint, Material cloth) // สร้างธง
        {
            Prim(PrimitiveType.Cylinder, name + "_Pole", c.Course, groundPoint + Vector3.up * (FlagPoleHeight * 0.5f), // เสาธง
                new Vector3(0.08f, FlagPoleHeight * 0.5f, 0.08f), c.In.WhiteMaterial); // เสาสีขาวบาง ๆ
            GameObject flag = Prim(PrimitiveType.Cube, name + "_Cloth", c.Course, // ผ้าธง
                groundPoint + new Vector3(FlagClothSize.x * 0.5f + 0.04f, FlagPoleHeight - FlagClothSize.y * 0.5f - 0.02f, 0f), // ติดปลายเสา
                FlagClothSize, cloth); // ขนาดและสีผ้า
            return flag.GetComponent<Renderer>(); // คืน renderer ผ้า
        }

        /// <summary>ซ่อนกล่อง gameplay (ให้เห็นเนินหญ้าใต้มันแทน) และลบธงเส้นชัยสูงแบบเก่า.</summary>
        private static void HidePad(Context c, GameObject pad) // ซ่อนแท่นและลบธงเก่า
        {
            if (pad != null && pad.TryGetComponent(out MeshRenderer r)) r.enabled = false; // ซ่อนกล่อง
            foreach (string old in new[] { "FinishPole", "FinishFlag" }) // ชื่อธงแบบเก่า
            {
                Transform t = c.Course.Find(old); // หาธงเก่า
                if (t != null) Object.DestroyImmediate(t.gameObject); // เจอก็ลบ
            }
        }

        /// <summary>Checkpoint: พื้นหญ้าเขียว ไม่มีธง (ถึงแล้ว HUD ขึ้น "Checkpoint!").</summary>
        private static Checkpoint AddCheckpoint(Context c, string name, float x, float topY, float z, float size, Material pillarMaterial, float pillarBottomY) // สร้าง checkpoint
        {
            Checkpoint cp = ObbyTestSceneBuilder.CreateCheckpoint(name, // สร้างแท่น checkpoint
                new ObbyTestSceneBuilder.PlatformSpec(name, x, topY, z, size, size), c.In.CheckpointMaterial, c.Course); // ตำแหน่ง ขนาด วัสดุ
            if (GrassIsland(c, name + "_Island", x, topY, z, size, size, pillarBottomY) != null) // มีเนินหญ้า
                HidePad(c, cp.transform.parent.gameObject); // ซ่อนกล่อง
            else // ไม่มีโมเดลเนิน
                Pillar(c, name + "_Pillar", x, z, topY - 0.9f, pillarBottomY, size * 0.5f - 0.3f, pillarMaterial); // ใช้เสาหินแทน
            c.Result.Checkpoints.Add(cp); // เพิ่มเข้ารายการ
            return cp; // ส่งกลับ
        }

        /// <summary>
        /// เส้นชัยด่าน 1: พื้นเขียวกับธงสั้นสีม่วงแดง. เส้นชัยด่าน 2 (<paramref name="weatherDais"/>): พื้นเขียว, ขั้นบันได
        /// และแท่นยก (ไม่มีธง); สภาพอากาศลอยเลยแท่น เดินขึ้นแท่นแล้วเริ่มดูด Sam หันหาสภาพอากาศ (+Z).
        /// </summary>
        private static void AddFinish(Context c, float x, float topY, float z, float sizeX, float sizeZ, Material pillarMaterial, float pillarBottomY, // ตำแหน่ง ขนาด เสา
            bool weatherDais = false) // เป็นแท่นสภาพอากาศของด่าน 2 ไหม
        {
            if (!weatherDais) // เส้นชัยด่าน 1
            {
                c.Result.Finish = ObbyTestSceneBuilder.CreateFinish( // สร้างแท่นเส้นชัย
                    new ObbyTestSceneBuilder.PlatformSpec("FinishPad", x, topY, z, sizeX, sizeZ), c.In.FinishMaterial, c.In.WhiteMaterial, c.Course); // ตำแหน่ง ขนาด วัสดุ
                c.Result.FinishTop = new Vector3(x, topY, z); // จุดบนแท่น
                if (GrassIsland(c, "FinishPad_Island", x, topY, z, sizeX, sizeZ, pillarBottomY) != null) // มีเนินหญ้า
                    HidePad(c, c.Result.Finish.transform.parent.gameObject); // ซ่อนกล่อง
                else // ไม่มีโมเดลเนิน
                    Pillar(c, "FinishPad_Pillar", x, z, topY - 0.9f, pillarBottomY, Mathf.Min(sizeX, sizeZ) * 0.5f - 0.3f, pillarMaterial); // เสาหินแทน
                AddFlag(c, "Finish_Flag", new Vector3(x + sizeX * 0.5f - 0.5f, topY, z), c.In.FinishMaterial); // ธงเส้นชัยที่ขอบ
                return; // จบด่าน 1
            }

            // พื้น แล้วขั้นบันได (+DaisStep) และแท่นยก (+2 x DaisStep) ทางปลายไกล.
            Slab(c, "FinishGround", x, topY, z, sizeX, sizeZ, c.In.PlatformMaterial, pillarMaterial, pillarBottomY); // พื้นเส้นชัย
            float stepTop = topY + DaisStep, daisTop = topY + DaisStep * 2f; // ความสูงขั้นและแท่น
            float daisZ = z + sizeZ * 0.5f - DaisSize * 0.5f - 0.3f; // Z ของแท่นยก
            float stepZ = daisZ - DaisSize * 0.5f - DaisStepDepth * 0.5f; // Z ของขั้นหน้าแท่น
            Slab(c, "FinishStep", x, stepTop, stepZ, DaisSize, DaisStepDepth, c.In.PlatformMaterial, pillarMaterial, pillarBottomY); // ขั้นบันได
            c.Result.Finish = ObbyTestSceneBuilder.CreateFinish( // สร้างแท่นเส้นชัยบนแท่นยก
                new ObbyTestSceneBuilder.PlatformSpec("FinishPad", x, daisTop, daisZ, DaisSize, DaisSize), c.In.FinishMaterial, c.In.WhiteMaterial, c.Course); // ตำแหน่ง ขนาด วัสดุ
            bool hasIsland = GrassIsland(c, "FinishDais_Island", x, daisTop, daisZ, DaisSize, DaisSize, pillarBottomY) != null; // สร้างเนินใต้แท่นยก
            HidePad(c, hasIsland ? c.Result.Finish.transform.parent.gameObject : null); // มีเนินก็ซ่อนกล่อง (ลบธงเก่าเสมอ)
            c.Result.FinishTop = new Vector3(x, daisTop, daisZ); // จุดบนแท่นยก
            c.Result.SuctionSpotYaw = 0f; // หันไป +Z หาสภาพอากาศ
        }

        // แท่นสภาพอากาศท้ายด่าน 2 (เมตร).
        private const float DaisStep = 0.5f;      // ความสูงแต่ละขั้น (เดินขึ้นได้: stepOffset 0.3 + กระโดดนิดเดียว)
        private const float DaisSize = 3.6f;      // ขนาดแท่นยก (สี่เหลี่ยมจัตุรัส)
        private const float DaisStepDepth = 1.4f; // ความลึกขั้นหน้าแท่น

        /// <summary>ใส่ <see cref="ShardPickup"/> ให้ root ตั้ง mapId / visual แล้วเพิ่มเข้าผลลัพธ์.</summary>
        private static ShardPickup FinishShardPickup(Context c, GameObject root, string mapId, Transform visual) // ปิดงาน Shard
        {
            ShardPickup pickup = root.AddComponent<ShardPickup>(); // ใส่คอมโพเนนต์เก็บ Shard
            SetFields(pickup, ("mapId", mapId.ToLowerInvariant()), ("visual", visual)); // ตั้งชื่อแมพและภาพ
            c.Result.Shards.Add(pickup); // เพิ่มเข้ารายการ
            return pickup; // ส่งกลับ
        }

        /// <summary>
        /// Shard ที่ซ่อนไว้: คริสตัลม่วงเรืองแสงบน trigger หมุนและลอยขึ้นลง. ใช้โมเดล Meshy ก่อน, ถ้าไม่มีใช้
        /// prefab คริสตัลล้วน, สุดท้ายใช้หินแหลม KayKit ย้อมม่วงเป็นตัวแทน.
        /// </summary>
        private static ShardPickup AddShard(Context c, string mapId, Vector3 position, Material glowMaterial, // แมพ ตำแหน่ง วัสดุเรืองแสง
            float crystalScale, float triggerRadius) // ขนาดคริสตัล และรัศมีเก็บ
        {
            var root = new GameObject("Shard_" + mapId); // วัตถุหลักของ Shard
            root.transform.SetParent(c.Course, false); // ใส่ใต้ Course
            root.transform.position = position; // วางตำแหน่ง
            var trigger = root.AddComponent<SphereCollider>(); // ทรงกลมสำหรับเก็บ
            trigger.isTrigger = true; // เป็น trigger
            trigger.radius = triggerRadius; // รัศมีเก็บ

            Transform visual = NewLevelRoot("Visual", root.transform); // กลุ่มภาพของ Shard

            // คริสตัลเหลี่ยมสีม่วง (Meshy จาก Docs/Reference/Faceted Purple Crystal Shard.png) วางกลางจุดเก็บ.
            float crystalWidth = 1.2f * (crystalScale / 0.4f); // ความกว้างคริสตัล
            MeshyPropBaker.PropMesh shardModel = MeshyPropBaker.BakeProp("Crystal", "ShardCrystal", MeshyPropBaker.ZUp); // โหลดโมเดล Meshy
            if (shardModel != null) // มีโมเดล Meshy
            {
                float shardHeight = crystalWidth * 1.3f; // ความสูงคริสตัล
                MeshyPropBaker.PlaceProp(shardModel, "ShardCrystal", visual, new Vector3(0f, -shardHeight * 0.5f, 0f), new Vector3(0f, shardHeight, 0f)); // วางให้กลางพอดี
                return FinishShardPickup(c, root, mapId, visual); // ปิดงาน
            }
            if (PlacePrefab(CrystalOnlyPrefab(), visual, position + Vector3.down * crystalWidth * 0.6f, crystalWidth) != null) // ใช้ prefab คริสตัลล้วน
                return FinishShardPickup(c, root, mapId, visual); // ปิดงาน

            // ตัวแทน: Rock_4_C เป็นหินแหลมสูง 3 ม. วางกลางจุดเก็บ.
            float half = 1.5f * crystalScale; // ครึ่งความสูงหิน
            GameObject main = PlaceModel("Rock_4_C", position + Vector3.down * half, Vector3.zero, // หินแหลมหลัก
                new Vector3(crystalScale, crystalScale, crystalScale), glowMaterial, visual); // ขนาดและสีเรืองแสง
            if (main == null) // ไม่มีโมเดลหิน
            {
                Prim(PrimitiveType.Sphere, "Crystal", visual, Vector3.zero, // ใช้ทรงกลมแทน
                    new Vector3(0.6f, 1.0f, 0.6f) * (crystalScale / 0.4f), glowMaterial); // ทรงรีเรืองแสง
            }
            else // มีหินหลัก เติมหินเล็กสองก้อน
            {
                PlaceModel("Rock_4_D", position + new Vector3(0.38f, -half * 0.8f, 0f), new Vector3(0f, 40f, 28f), // หินเล็กด้านขวา
                    new Vector3(crystalScale * 0.6f, crystalScale * 0.5f, crystalScale * 0.6f), glowMaterial, visual); // ขนาดและสี
                PlaceModel("Rock_4_D", position + new Vector3(-0.34f, -half * 0.8f, 0.1f), new Vector3(0f, 200f, -30f), // หินเล็กด้านซ้าย
                    new Vector3(crystalScale * 0.5f, crystalScale * 0.45f, crystalScale * 0.5f), glowMaterial, visual); // ขนาดและสี
            }
            return FinishShardPickup(c, root, mapId, visual); // ปิดงาน
        }
    }
}
#endif
```

</details>

<details>
<summary><b>MeshyPropBaker.cs</b> (342 บรรทัด)</summary>

```csharp
using System.Collections.Generic; // ใช้ List และ Dictionary
using UnityEditor; // ใช้ AssetDatabase และเครื่องมือ Editor
using UnityEngine; // ใช้ Mesh, Vector3, Material ของ Unity
using UnityEngine.Rendering; // ใช้ IndexFormat, CullMode, ShadowCastingMode
using Object = UnityEngine.Object; // ให้คำว่า Object หมายถึงของ Unity

namespace WeatherForSale.EditorTools // กลุ่มเครื่องมือ Editor ของเกม
{
    /// <summary>
    /// Bakes the Meshy prop models (Glider, Hawk and generic props under Assets/Art/Props) into game-ready
    /// mesh assets in each prop's "Generated" folder: re-oriented, scaled to game metres and cut into parts
    /// (glider frame dropped, hawk wings split so they can flap). Returns null when a model is missing so
    /// builders keep their primitive stand-ins. Implements: story-004 (Valley glide: Meshy glider and hawks).
    /// </summary>
    public static class MeshyPropBaker // คลาสอบโมเดลจาก Meshy ให้พร้อมใช้ในเกม
    {
        private const string GliderModelPath = "Assets/Art/Props/Glider/Glider.fbx"; // ไฟล์โมเดลเครื่องร่อน
        private const string GliderTexturePath = "Assets/Art/Props/Glider/Glider_BaseColor.png"; // ไฟล์สีของเครื่องร่อน
        private const string HawkModelPath = "Assets/Art/Props/Hawk/Hawk.fbx"; // ไฟล์โมเดลเหยี่ยว
        private const string HawkTexturePath = "Assets/Art/Props/Hawk/Hawk_BaseColor.png"; // ไฟล์สีของเหยี่ยว

        // Glider: wing flat in XZ, nose +Z, model span 1.9 m. Its own control frame (behind the keel) is dropped;
        // MapLevelBuilder.Valley builds one with a handle pole each side of Sam's head instead.
        private const float GliderSpan = 2.2f; // ความกว้างปีกเครื่องร่อนในเกม (เมตร)
        private const float GliderFrameHingeZ = -0.5f; // ค่า z ที่โครงจับของโมเดลเริ่มต้น
        private const float GliderFrameHalfWidth = 0.34f; // ครึ่งความกว้างของโครงจับ

        // Hawk: wings along X, upright, facing -Z, model span 1.9 m. The baked mesh must face +Z.
        private const float HawkSpan = 2.6f; // ความกว้างปีกเหยี่ยวในเกม (เมตร)
        private const float HawkFlightPitch = 50f; // องศาที่ก้มตัวเหยี่ยวให้อยู่ท่าบิน
        private const float HawkWingRootX = 0.2f; // ระยะ x ที่โคนปีกเริ่ม

        /// <summary>The baked glider wing (no frame): origin at the keel under the wing's middle, nose +Z.</summary>
        public sealed class GliderParts // ชิ้นส่วนเครื่องร่อนที่อบแล้ว
        {
            public Mesh Mesh; // Mesh ของปีก
            public Material Material; // Material ของปีก
        }

        /// <summary>The baked hawk: body plus two wings, each wing's origin at its shoulder hinge.</summary>
        public sealed class HawkParts // ชิ้นส่วนเหยี่ยวที่อบแล้ว
        {
            public Mesh Body, LeftWing, RightWing; // Mesh ลำตัว ปีกซ้าย ปีกขวา
            public Vector3 LeftHinge, RightHinge; // จุดหมุนไหล่ปีกซ้ายและขวา
            public Material Material; // Material ของเหยี่ยว
        }

        /// <summary>Bakes the Meshy glider's wing, without its frame (null when the model is missing).</summary>
        public static GliderParts BakeGlider() // อบปีกเครื่องร่อน
        {
            if (!TryReadModel(GliderModelPath, out Vector3[] pos, out Vector2[] uv, out int[] tris)) return null; // ไม่มีโมเดลก็คืน null
            float s = GliderSpan / SpanX(pos); // ตัวคูณขนาดให้ได้ความกว้างปีกที่ต้องการ

            var kept = new List<int>(); // รายการสามเหลี่ยมที่เก็บไว้
            for (int t = 0; t < tris.Length; t += 3) // วนทีละสามเหลี่ยม
            {
                Vector3 c = TriCentre(pos, tris, t); // จุดกลางสามเหลี่ยม
                if (c.z < GliderFrameHingeZ && Mathf.Abs(c.x) < GliderFrameHalfWidth) continue; // ข้ามส่วนโครงจับของโมเดล
                kept.Add(t); // เก็บสามเหลี่ยมของปีก
            }
            var wing = new Bounds(pos[tris[kept[0]]], Vector3.zero); // กล่องครอบปีก
            foreach (int t in kept) // วนสามเหลี่ยมที่เก็บไว้
            {
                for (int k = 0; k < 3; k++) wing.Encapsulate(pos[tris[t + k]]); // ขยายกล่องให้ครอบทุกจุด
            }
            var origin = new Vector3(0f, wing.min.y, wing.center.z); // จุดกำเนิดที่ใต้กลางปีก

            var builder = new MeshBuilder(); // ตัวสร้าง Mesh ใหม่
            foreach (int t in kept) // วนสามเหลี่ยมที่เก็บไว้
            {
                for (int k = 0; k < 3; k++) builder.Add((pos[tris[t + k]] - origin) * s, uv[tris[t + k]]); // ใส่จุดที่เลื่อนและย่อขยายแล้ว
            }
            return new GliderParts // คืนชิ้นส่วนเครื่องร่อน
            {
                Mesh = builder.Save("Assets/Art/Props/Glider/Generated/Glider_Baked.asset", "Glider_Baked"), // บันทึก Mesh ปีก
                Material = GetMaterial("Assets/Art/Props/Glider/Generated/Glider_Mat.mat", GliderTexturePath), // สร้าง Material ปีก
            };
        }

        /// <summary>Bakes the Meshy hawk in level flight, facing +Z (null when the model is missing).</summary>
        public static HawkParts BakeHawk() // อบเหยี่ยว
        {
            if (!TryReadModel(HawkModelPath, out Vector3[] pos, out Vector2[] uv, out int[] tris)) return null; // ไม่มีโมเดลก็คืน null
            float s = HawkSpan / SpanX(pos); // ตัวคูณขนาดให้ได้ความกว้างปีกที่ต้องการ
            Quaternion orient = Quaternion.Euler(HawkFlightPitch, 0f, 0f) * Quaternion.Euler(0f, 180f, 0f); // หันหลังกลับแล้วก้มเป็นท่าบิน
            Vector3 centre = Centre(pos); // จุดกลางของโมเดล

            var body = new MeshBuilder(); // ตัวสร้าง Mesh ลำตัว
            var left = new MeshBuilder(); // ตัวสร้าง Mesh ปีกซ้าย
            var right = new MeshBuilder(); // ตัวสร้าง Mesh ปีกขวา
            Vector3 leftHinge = Vector3.zero, rightHinge = Vector3.zero; // ผลรวมจุดโคนปีก
            int leftCount = 0, rightCount = 0; // จำนวนจุดโคนปีกที่นับได้
            for (int t = 0; t < tris.Length; t += 3) // วนทีละสามเหลี่ยม
            {
                Vector3 c = TriCentre(pos, tris, t); // จุดกลางสามเหลี่ยม
                // After the 180° turn the model's +X is the hawk's left (-X in game).
                MeshBuilder part = c.x > HawkWingRootX ? left : c.x < -HawkWingRootX ? right : body; // เลือกว่าเป็นปีกซ้าย ขวา หรือลำตัว
                for (int k = 0; k < 3; k++) // วนสามจุดของสามเหลี่ยม
                {
                    Vector3 p = orient * (pos[tris[t + k]] - centre) * s; // ตำแหน่งจุดหลังหมุนและย่อขยาย
                    part.Add(p, uv[tris[t + k]]); // ใส่จุดลงในชิ้นส่วน
                    if (part != body && Mathf.Abs(Mathf.Abs(pos[tris[t + k]].x) - HawkWingRootX) < 0.05f) // จุดนี้อยู่ที่โคนปีกไหม
                    {
                        if (part == left) { leftHinge += p; leftCount++; } // สะสมจุดโคนปีกซ้าย
                        else { rightHinge += p; rightCount++; } // สะสมจุดโคนปีกขวา
                    }
                }
            }
            leftHinge = leftCount > 0 ? leftHinge / leftCount : Vector3.left * HawkWingRootX * s; // หาค่าเฉลี่ยจุดหมุนปีกซ้าย
            rightHinge = rightCount > 0 ? rightHinge / rightCount : Vector3.right * HawkWingRootX * s; // หาค่าเฉลี่ยจุดหมุนปีกขวา
            left.Offset(-leftHinge); // ย้ายจุดกำเนิดปีกซ้ายไปที่ไหล่
            right.Offset(-rightHinge); // ย้ายจุดกำเนิดปีกขวาไปที่ไหล่

            const string dir = "Assets/Art/Props/Hawk/Generated/"; // โฟลเดอร์เก็บไฟล์ที่อบแล้ว
            return new HawkParts // คืนชิ้นส่วนเหยี่ยว
            {
                Body = body.Save(dir + "Hawk_Body.asset", "Hawk_Body"), // บันทึก Mesh ลำตัว
                LeftWing = left.Save(dir + "Hawk_WingL.asset", "Hawk_WingL"), // บันทึก Mesh ปีกซ้าย
                RightWing = right.Save(dir + "Hawk_WingR.asset", "Hawk_WingR"), // บันทึก Mesh ปีกขวา
                LeftHinge = leftHinge, // จุดหมุนปีกซ้าย
                RightHinge = rightHinge, // จุดหมุนปีกขวา
                Material = GetMaterial(dir + "Hawk_Mat.mat", HawkTexturePath), // สร้าง Material เหยี่ยว
            };
        }

        /// <summary>A baked Meshy prop: its largest side is 1 unit, the pivot is the bottom centre; <see cref="Size"/> is its box.</summary>
        public sealed class PropMesh // ของตกแต่งที่อบแล้ว
        {
            public Mesh Mesh; // Mesh ของตกแต่ง
            public Material Material; // Material ของตกแต่ง
            public Vector3 Size; // ขนาดกล่องของ Mesh
        }

        /// <summary>The turn that stands up a Meshy text-to-3D model that went through remesh (those come out Z-up).</summary>
        public static readonly Vector3 ZUp = new Vector3(-90f, 0f, 0f); // มุมหมุนให้โมเดล Z-up ตั้งตรง
        /// <summary>ตั้งตรงแล้วหมุน 180 องศา ให้ลายบนขวด (ด้านป้ายห้อย) หันเข้ากล้อง</summary>
        public static readonly Vector3 ZUpFacingCamera = new Vector3(-90f, 180f, 0f); // ขวด: ลายหันหน้าเข้ากล้อง

        private static readonly Dictionary<string, PropMesh> PropCache = new Dictionary<string, PropMesh>(); // แคชของที่อบแล้ว
        private static int propCacheFrame = -1; // เฟรมที่แคชถูกใช้ล่าสุด

        /// <summary>
        /// Bakes <c>Assets/Art/Props/&lt;folder&gt;/&lt;name&gt;.fbx</c> (with <c>&lt;name&gt;_BaseColor.png</c>) turned by
        /// <paramref name="euler"/>, scaled so its largest side is 1 and with its pivot at the bottom centre, into
        /// <c>Generated/</c>. Baked once per build. Null when the model is missing (callers keep their stand-in).
        /// </summary>
        public static PropMesh BakeProp(string folder, string name, Vector3 euler) // อบของตกแต่งจากโฟลเดอร์และชื่อ
        {
            if (propCacheFrame != Time.frameCount) // ถ้าเป็นการสร้างรอบใหม่
            {
                PropCache.Clear(); // ล้างแคชเก่า
                propCacheFrame = Time.frameCount; // จำเฟรมปัจจุบัน
            }
            string key = folder + "/" + name + euler; // คีย์ของแคช
            if (PropCache.TryGetValue(key, out PropMesh cached) && (cached == null || cached.Mesh != null)) return cached; // มีในแคชแล้วก็ใช้เลย

            string dir = "Assets/Art/Props/" + folder + "/"; // โฟลเดอร์ของโมเดล
            if (AssetDatabase.LoadAssetAtPath<GameObject>(dir + name + ".fbx") == null // ไม่มีไฟล์โมเดล
                || !TryReadModel(dir + name + ".fbx", out Vector3[] pos, out Vector2[] uv, out int[] tris)) // หรืออ่านโมเดลไม่ได้
            {
                PropCache[key] = null; // จำไว้ว่าไม่มี
                return null; // ให้ผู้เรียกใช้ตัวแทนเดิม
            }
            Quaternion q = Quaternion.Euler(euler); // มุมหมุนที่ขอ
            for (int i = 0; i < pos.Length; i++) pos[i] = q * pos[i]; // หมุนทุกจุด
            var b = new Bounds(pos[0], Vector3.zero); // กล่องครอบโมเดล
            foreach (Vector3 p in pos) b.Encapsulate(p); // ขยายกล่องให้ครอบทุกจุด
            float scale = 1f / Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z)); // ย่อให้ด้านยาวสุดเท่ากับ 1
            var pivot = new Vector3(b.center.x, b.min.y, b.center.z); // จุดหมุนที่กลางฐาน

            var builder = new MeshBuilder(); // ตัวสร้าง Mesh ใหม่
            for (int t = 0; t < tris.Length; t++) builder.Add((pos[tris[t]] - pivot) * scale, uv[tris[t]]); // ใส่จุดที่เลื่อนและย่อแล้ว
            string suffix = euler == Vector3.zero ? "" : "_" + Mathf.RoundToInt(euler.x) + "_" + Mathf.RoundToInt(euler.y) + "_" + Mathf.RoundToInt(euler.z); // ต่อท้ายชื่อไฟล์ด้วยมุมหมุน
            var prop = new PropMesh // สร้างข้อมูลของตกแต่ง
            {
                Mesh = builder.Save(dir + "Generated/" + name + suffix + "_Baked.asset", name + suffix + "_Baked"), // บันทึก Mesh
                Material = GetMaterial(dir + "Generated/" + name + "_Mat.mat", dir + name + "_BaseColor.png"), // สร้าง Material
                Size = b.size * scale, // ขนาดหลังย่อ
            };
            PropCache[key] = prop; // เก็บลงแคช
            return prop; // คืนของตกแต่ง
        }

        /// <summary>
        /// Places a baked prop under <paramref name="parent"/>: its bottom centre at <paramref name="localBottomCentre"/>,
        /// stretched to <paramref name="size"/> (metres along local X, Y, Z; a 0 component scales with the others, so
        /// (0, 0, 2) fits the depth and keeps the proportions). Visual only, no collider.
        /// </summary>
        public static GameObject PlaceProp(PropMesh prop, string name, Transform parent, Vector3 localBottomCentre, Vector3 size, Vector3 localEuler = default) // วางของตกแต่งในฉาก
        {
            Vector3 s = prop.Size; // ขนาดเดิมของของตกแต่ง
            float uniform = size.x > 0f ? size.x / s.x : size.y > 0f ? size.y / s.y : size.z / s.z; // สเกลรวมจากแกนแรกที่กำหนด
            var scale = new Vector3(size.x > 0f ? size.x / s.x : uniform, size.y > 0f ? size.y / s.y : uniform, size.z > 0f ? size.z / s.z : uniform); // สเกลแต่ละแกน (0 ใช้สเกลรวม)
            GameObject go = AddMeshChild(name, parent, prop.Mesh, prop.Material, localBottomCentre); // สร้างวัตถุลูกที่มี Mesh
            go.transform.localRotation = Quaternion.Euler(localEuler); // หมุนตามที่ขอ
            go.transform.localScale = scale; // ตั้งขนาด
            return go; // คืนวัตถุที่วาง
        }

        /// <summary>Adds a mesh renderer child (no collider) showing <paramref name="mesh"/>.</summary>
        public static GameObject AddMeshChild(string name, Transform parent, Mesh mesh, Material material, Vector3 localPosition) // เพิ่มวัตถุลูกที่แสดง Mesh
        {
            var go = new GameObject(name); // สร้างวัตถุใหม่
            go.transform.SetParent(parent, false); // ใส่ไว้ใต้พ่อ
            go.transform.localPosition = localPosition; // ตั้งตำแหน่ง
            go.AddComponent<MeshFilter>().sharedMesh = mesh; // ใส่ Mesh
            var r = go.AddComponent<MeshRenderer>(); // เพิ่มตัววาด Mesh
            r.sharedMaterial = material; // ใส่ Material
            r.shadowCastingMode = ShadowCastingMode.On; // ให้มีเงา
            return go; // คืนวัตถุ
        }

        // ------------------------------------------------------------------ helpers

        private static bool TryReadModel(string path, out Vector3[] positions, out Vector2[] uvs, out int[] triangles) // อ่านจุด UV และสามเหลี่ยมของโมเดล
        {
            positions = null; // ค่าเริ่มต้นเมื่ออ่านไม่ได้
            uvs = null; // ค่าเริ่มต้นเมื่ออ่านไม่ได้
            triangles = null; // ค่าเริ่มต้นเมื่ออ่านไม่ได้
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(path); // โหลดโมเดล
            MeshFilter mf = model != null ? model.GetComponentInChildren<MeshFilter>() : null; // หา MeshFilter ในโมเดล
            if (mf == null || mf.sharedMesh == null) // ไม่มี Mesh
            {
                Debug.LogWarning("[MeshyPropBaker] " + path + " is missing; using the primitive stand-in."); // เตือนว่าใช้ตัวแทนแทน
                return false; // อ่านไม่สำเร็จ
            }
            if (!mf.sharedMesh.isReadable && AssetImporter.GetAtPath(path) is ModelImporter importer) // Mesh อ่านค่าไม่ได้
            {
                importer.isReadable = true; // เปิด Read/Write เพื่ออ่านจุด
                importer.SaveAndReimport(); // นำเข้าใหม่
                model = AssetDatabase.LoadAssetAtPath<GameObject>(path); // โหลดโมเดลใหม่
                mf = model.GetComponentInChildren<MeshFilter>(); // หา MeshFilter ใหม่
            }
            // Import transform (Meshy FBX: root at 0.01 with a -90° X child), normalised to metres by the span later.
            Matrix4x4 m = model.transform.worldToLocalMatrix * mf.transform.localToWorldMatrix; // เมทริกซ์จากชิ้นลูกถึงราก
            Vector3[] v = mf.sharedMesh.vertices; // จุดดิบของ Mesh
            positions = new Vector3[v.Length]; // เตรียมช่องเก็บจุด
            for (int i = 0; i < v.Length; i++) positions[i] = m.MultiplyPoint3x4(v[i]); // แปลงจุดตามการนำเข้า
            float span = SpanX(positions); // ความกว้างตามแกน X
            if (span < 1e-6f) return false; // โมเดลแบนเกินไป
            float toModelMetres = 1.9f / span; // ปรับให้กว้าง 1.9 เมตรตามค่าคงที่ข้างบน
            for (int i = 0; i < positions.Length; i++) positions[i] *= toModelMetres; // ย่อขยายทุกจุด
            Vector3 c = Centre(positions); // จุดกลางโมเดล
            for (int i = 0; i < positions.Length; i++) positions[i] -= c; // เลื่อนให้อยู่กลาง
            uvs = mf.sharedMesh.uv; // อ่าน UV
            if (uvs == null || uvs.Length != v.Length) uvs = new Vector2[v.Length]; // ไม่มี UV ก็ใช้ศูนย์
            triangles = mf.sharedMesh.triangles; // อ่านสามเหลี่ยม
            return true; // อ่านสำเร็จ
        }

        private static Vector3 TriCentre(Vector3[] pos, int[] tris, int t) => (pos[tris[t]] + pos[tris[t + 1]] + pos[tris[t + 2]]) / 3f; // จุดกลางของสามเหลี่ยม

        private static float SpanX(Vector3[] p) // ความกว้างของจุดตามแกน X
        {
            float min = float.MaxValue, max = float.MinValue; // ค่าต่ำสุดและสูงสุดเริ่มต้น
            foreach (Vector3 v in p) // วนทุกจุด
            {
                min = Mathf.Min(min, v.x); // เก็บ x ต่ำสุด
                max = Mathf.Max(max, v.x); // เก็บ x สูงสุด
            }
            return max - min; // คืนความกว้าง
        }

        private static Vector3 Centre(Vector3[] p) // จุดกลางกล่องครอบของจุดทั้งหมด
        {
            var b = new Bounds(p[0], Vector3.zero); // เริ่มกล่องที่จุดแรก
            foreach (Vector3 v in p) b.Encapsulate(v); // ขยายกล่องให้ครอบทุกจุด
            return b.center; // คืนจุดกลาง
        }

        private static Material GetMaterial(string path, string texturePath) // โหลดหรือสร้าง Material พร้อมรูป
        {
            EnsureFolder(path); // สร้างโฟลเดอร์ถ้ายังไม่มี
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path); // โหลด Material เดิม
            if (mat == null) // ยังไม่มี
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); // สร้าง Material URP Lit
                AssetDatabase.CreateAsset(mat, path); // บันทึกเป็นไฟล์
            }
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath); // โหลดรูปสี
            mat.SetTexture("_BaseMap", tex); // ใส่รูปสีของ URP
            mat.mainTexture = tex; // ใส่รูปหลัก
            mat.SetColor("_BaseColor", Color.white); // สีพื้นขาว
            mat.SetFloat("_Smoothness", 0.15f); // ผิวด้านเล็กน้อย
            mat.SetFloat("_Cull", (float)CullMode.Off); // วาดสองหน้า (ผ้าและขนนกบาง)
            mat.doubleSidedGI = true; // แสงสะท้อนสองหน้า
            EditorUtility.SetDirty(mat); // บอกว่าไฟล์เปลี่ยน
            return mat; // คืน Material
        }

        private static void EnsureFolder(string assetPath) // สร้างโฟลเดอร์ของไฟล์ (หนึ่งชั้น)
        {
            string folder = System.IO.Path.GetDirectoryName(assetPath)?.Replace('\\', '/'); // โฟลเดอร์ของไฟล์
            if (string.IsNullOrEmpty(folder) || AssetDatabase.IsValidFolder(folder)) return; // มีอยู่แล้วก็จบ
            string parent = System.IO.Path.GetDirectoryName(folder)?.Replace('\\', '/'); // โฟลเดอร์แม่
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(folder)); // สร้างโฟลเดอร์
        }

        /// <summary>Collects unshared triangles (position + uv) and saves them as a mesh asset.</summary>
        private sealed class MeshBuilder // ตัวช่วยรวมจุดแล้วบันทึกเป็น Mesh
        {
            private readonly List<Vector3> positions = new List<Vector3>(); // รายการตำแหน่งจุด
            private readonly List<Vector2> uvs = new List<Vector2>(); // รายการ UV

            public void Add(Vector3 p, Vector2 uv) // เพิ่มหนึ่งจุด
            {
                positions.Add(p); // เก็บตำแหน่ง
                uvs.Add(uv); // เก็บ UV
            }

            public void Offset(Vector3 delta) // เลื่อนทุกจุด
            {
                for (int i = 0; i < positions.Count; i++) positions[i] += delta; // บวกระยะเลื่อน
            }

            public Mesh Save(string path, string name) // สร้าง Mesh แล้วบันทึกเป็นไฟล์
            {
                var indices = new int[positions.Count]; // ลำดับจุดของสามเหลี่ยม
                for (int i = 0; i < indices.Length; i++) indices[i] = i; // จุดเรียงตามลำดับ
                var mesh = new Mesh { name = name, indexFormat = positions.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 }; // Mesh ใหม่ (จุดเยอะใช้ 32 บิต)
                mesh.SetVertices(positions); // ใส่ตำแหน่ง
                mesh.SetUVs(0, uvs); // ใส่ UV
                mesh.SetTriangles(indices, 0); // ใส่สามเหลี่ยม
                mesh.RecalculateNormals(); // คำนวณทิศพื้นผิว
                mesh.RecalculateBounds(); // คำนวณกล่องครอบ

                EnsureFolder(path); // สร้างโฟลเดอร์
                var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path); // หาไฟล์เดิม
                if (existing == null) // ยังไม่มีไฟล์
                {
                    AssetDatabase.CreateAsset(mesh, path); // บันทึกไฟล์ใหม่
                    return mesh; // คืน Mesh ใหม่
                }
                EditorUtility.CopySerialized(mesh, existing); // คัดลอกข้อมูลทับไฟล์เดิม
                existing.name = name; // ตั้งชื่อ
                Object.DestroyImmediate(mesh); // ลบ Mesh ชั่วคราว
                EditorUtility.SetDirty(existing); // บอกว่าไฟล์เปลี่ยน
                return existing; // คืน Mesh เดิมที่อัปเดตแล้ว
            }
        }
    }
}
```

</details>

<details>
<summary><b>ObbyTestSceneBuilder.cs</b> (1157 บรรทัด)</summary>

```csharp
#if UNITY_EDITOR
using System.Collections.Generic; // ใช้ List
using UnityEditor; // ใช้ AssetDatabase และ SerializedObject
using UnityEditor.Animations; // ใช้ AnimatorController และ BlendTree
using UnityEditor.SceneManagement; // ใช้สร้างและบันทึกฉากใน Editor
using UnityEngine; // ใช้ GameObject, Material, Camera
using UnityEngine.EventSystems; // ใช้ EventSystem ของ UI
using UnityEngine.InputSystem.UI; // ใช้ตัวรับปุ่มของ Input System กับ UI
using UnityEngine.SceneManagement; // ใช้ชนิด Scene
using UnityEngine.UI; // ใช้ Image, Text, Button, CanvasScaler
using WeatherForSale.Core; // ใช้ GameLoopController และ GameLoopConfig
using WeatherForSale.Obby; // ใช้ผู้เล่น จุดเซฟ เส้นชัย และ HUD ของด่าน
using WeatherForSale.Shop; // ใช้ ShopSession และ MapCatalog
using WeatherForSale.Suction; // ใช้ SuctionStage และ SuctionStrings
using WeatherForSale.UI; // ใช้ TouchControls และ UI อื่นๆ

namespace WeatherForSale.EditorTools // กลุ่มเครื่องมือ Editor ของเกม
{
    /// <summary>
    /// Editor-only tool that builds the obby scenes from primitives (platforms, checkpoints, finish, hazard, player,
    /// camera, HUD, panels, touch controls), creates the <see cref="ObbyLevelConfig"/> assets when missing, saves the
    /// scenes and adds them to the Build Settings. Obby_Test.unity is the standalone test level; each map is ONE scene
    /// (Obby_Rainforest, Obby_Valley, Obby_Desert, Obby_Glacier) whose level 1 and 2 are joined by
    /// <see cref="MapLevelBuilder.BuildMerged"/> and end at the in-place suction, with one config and one Shard per map.
    /// Batch: <c>-executeMethod WeatherForSale.EditorTools.ObbyTestSceneBuilder.BuildFromCommandLine</c>.
    /// Implements: story-001 (Files: Assets/Scenes/Obby_Test.unity); story-002 criterion 5.
    /// </summary>
    public static class ObbyTestSceneBuilder // คลาสสร้างฉากด่านกระโดด (obby)
    {
        /// <summary>Size of the small wooden timer plate shared by every obby level and the boss arena.</summary>
        internal static readonly Vector2 TimerPlateSize = new Vector2(250f, 96f); // ขนาดป้ายไม้ของนาฬิกาจับเวลา

        /// <summary>Font size of the timer digits on that plate.</summary>
        internal const int TimerFontSize = 48; // ขนาดตัวเลขเวลา

        private const string ConfigPath = "Assets/Data/ObbyLevelConfig_Level1.asset"; // ค่าปรับแต่งของด่านทดสอบ
        internal const string MaterialFolder = "Assets/Materials/Obby"; // โฟลเดอร์ Material ของด่าน

        // Player character (Meshy model, rigged at 1.4 m, Humanoid) and its clips.
        private const string SamFolder = "Assets/Art/Characters/Sam/"; // โฟลเดอร์ตัวละครแซม
        private const string SamRigPath = SamFolder + "Sam_Rigged.fbx"; // โมเดลแซมที่ใส่กระดูกแล้ว
        private const string SamControllerPath = SamFolder + "Sam.controller"; // Animator Controller ของแซม
        private const float SamHeight = 1.4f; // ความสูงของแซม (เมตร)
        // Jump clip trimmed to frames 6..46 of 56 and sped up to match the ~0.7 s airtime (jumpSpeed 9 / gravity 25).
        private const float JumpFirstFrame = 6f; // เฟรมแรกของท่ากระโดด
        private const float JumpLastFrame = 46f; // เฟรมสุดท้ายของท่ากระโดด
        private const float JumpStateSpeed = 1.8f; // ความเร็วเล่นท่ากระโดด

        // Checkpoint, finish and player colours stay the same on every map so they always read the same.
        private static readonly Color CheckpointColor = new Color(1.00f, 0.85f, 0.20f); // สีจุดเซฟ (เหลือง)
        private static readonly Color FinishColor = new Color(0.90f, 0.20f, 0.80f); // สีเส้นชัย (ชมพูม่วง)
        private static readonly Color PlayerColor = new Color(1.00f, 0.45f, 0.10f); // สีตัวแทนผู้เล่น (ส้ม)

        // Story 003 loop assets (shared with ShopSceneBuilder / SuctionStageBuilder).
        private const string ShopSessionPath = "Assets/Data/Shop/ShopSession.asset"; // ข้อมูลรอบการเล่นของร้าน
        private const string ProgressServicePath = "Assets/Data/ProgressService.asset"; // ตัวเก็บความคืบหน้า
        private const string MapCatalogPath = "Assets/Data/Shop/MapCatalog.asset"; // รายการแมพ
        private const string LoopConfigPath = "Assets/Data/GameLoopConfig.asset"; // ค่าปรับแต่งลูปเกม
        private const string SuctionStringsPath = "Assets/Data/Suction/SuctionStrings.asset"; // ข้อความของการดูด

        /// <summary>The separate suction scene of the first story-003 version; suction now happens in place at the end of level 2.</summary>
        private const string RetiredSuctionScenePath = "Assets/Scenes/Suction.unity"; // ฉากดูดเก่าที่เลิกใช้

        /// <summary>Where Sam stands for the suction: on the finish pad, this far before its centre (the flag pole), metres.</summary>
        private const float SuctionSpotBeforeFinish = 1.2f; // ระยะจุดยืนดูดก่อนถึงกลางเส้นชัย

        /// <summary>Sam faces back along the course (-Z) during suction, so the front camera looks past the finish flag.</summary>
        private const float SuctionSpotYaw = 180f; // ทิศที่แซมหันตอนดูด

        /// <summary>The kill slab reaches this far past each end of the course, metres.</summary>
        private const float HazardMargin = 80f; // ระยะที่แผ่นอันตรายเลยปลายด่าน

        /// <summary>Per-level look: scene, config and the climate colours.</summary>
        private struct ObbyTheme // หน้าตาของแต่ละด่าน
        {
            public string Id, ScenePath, ConfigPath, HazardName; // รหัส ฉาก ไฟล์ค่า และชื่อสิ่งอันตราย
            public Color Platform, Start, Hazard, Sky, Ambient, Sun; // สีแท่น จุดเริ่ม อันตราย ท้องฟ้า แสงรอบ และแดด
            /// <summary>Top of the hazard slab, metres. Deep (e.g. -60) reads as a bottomless chasm; the config kill height still respawns the player first.</summary>
            public float HazardTopY; // ความสูงผิวบนของแผ่นอันตราย
            /// <summary>1 for a map scene (the merged course is the map's one and last level); 0 = the standalone test level, not part of the loop.</summary>
            public int Level; // เลขด่าน (0 = ด่านทดสอบ)
            /// <summary>Mirror the starter stepping-stone layout left-right (only used when there is no real layout).</summary>
            public bool MirrorX; // กลับซ้ายขวาของก้อนหินหรือไม่
            /// <summary>Config a new <see cref="ConfigPath"/> is copied from (null = the test level's).</summary>
            public string SourceConfigPath; // ไฟล์ค่าที่ใช้คัดลอก
            /// <summary>Multiplier applied to levelTimeSeconds when the config is first created.</summary>
            public float TimeFactor; // ตัวคูณเวลาของด่าน

            public ObbyTheme(string id, string scenePath, string configPath, string hazardName, // สร้างธีมด่าน
                Color platform, Color start, Color hazard, Color sky, Color ambient, Color sun, float hazardTopY = -6f, int level = 1) // สีต่างๆ ความสูงอันตราย และเลขด่าน
            {
                Id = id; ScenePath = scenePath; ConfigPath = configPath; HazardName = hazardName; // เก็บชื่อและไฟล์
                Platform = platform; Start = start; Hazard = hazard; Sky = sky; Ambient = ambient; Sun = sun; // เก็บสี
                HazardTopY = hazardTopY; // เก็บความสูงอันตราย
                Level = level; // เก็บเลขด่าน
                MirrorX = false; // ไม่กลับด้าน
                SourceConfigPath = null; // ใช้ค่าของด่านทดสอบ
                TimeFactor = 1f; // เวลาเท่าเดิม
            }

            /// <summary>Map id in MapCatalog ("Rainforest" -> "rainforest").</summary>
            public string MapId => Id.ToLowerInvariant(); // รหัสแมพตัวพิมพ์เล็ก

            /// <summary>Scene name (no folder, no extension), as stored in MapCatalog.sceneName.</summary>
            public string SceneName => System.IO.Path.GetFileNameWithoutExtension(ScenePath); // ชื่อฉากไม่มีโฟลเดอร์และนามสกุล

            /// <summary>The retired per-level scenes of this map (Obby_&lt;Map&gt;_1 / _2): taken out of the Build Settings, left on disk.</summary>
            public string[] RetiredLevelScenePaths => new[] // ฉากแยกด่านเก่าที่เลิกใช้
            {
                "Assets/Scenes/Obby_" + Id + "_1.unity", "Assets/Scenes/Obby_" + Id + "_2.unity", // ฉากด่าน 1 และ 2 เก่า
            };

            /// <summary>The retired per-level configs; a new merged config is copied from the first, with their time limits added up.</summary>
            public string[] LevelPartConfigPaths => new[] // ไฟล์ค่าของด่าน 1 และ 2 เก่า
            {
                "Assets/Data/ObbyLevelConfig_" + Id + "_1.asset", "Assets/Data/ObbyLevelConfig_" + Id + "_2.asset", // ไฟล์ค่าด่าน 1 และ 2
            };
        }

        private static readonly ObbyTheme TestTheme = new ObbyTheme("Test", "Assets/Scenes/Obby_Test.unity", ConfigPath, "Lava", // ธีมด่านทดสอบ (ลาวา)
            new Color(0.72f, 0.74f, 0.80f), new Color(0.20f, 0.60f, 0.70f), new Color(0.90f, 0.15f, 0.10f), // สีแท่น จุดเริ่ม ลาวา
            new Color(0.53f, 0.78f, 0.95f), new Color(0.62f, 0.66f, 0.72f), Color.white, -6f, 0); // สีฟ้า แสงรอบ แดด

        // Scene names must match MapCatalog sceneName (ShopSceneBuilder.Maps). Colours sampled from the map reference paintings.
        private static readonly ObbyTheme[] MapThemes = // ธีมของทั้งสี่แมพ
        {
            new ObbyTheme("Rainforest", "Assets/Scenes/Obby_Rainforest.unity", "Assets/Data/ObbyLevelConfig_Rainforest.asset", "River", // ป่าฝน (แม่น้ำ)
                new Color(0.46f, 0.66f, 0.30f), new Color(0.44f, 0.48f, 0.50f), new Color(0.24f, 0.66f, 0.70f), // สีแท่น จุดเริ่ม แม่น้ำ
                new Color(0.60f, 0.65f, 0.70f), new Color(0.58f, 0.64f, 0.66f), new Color(0.90f, 0.95f, 1.00f)), // ฟ้าหม่นเทา (ฝนตก) แสงรอบ แดด
            new ObbyTheme("Valley", "Assets/Scenes/Obby_Valley.unity", "Assets/Data/ObbyLevelConfig_Valley.asset", "Chasm", // หุบเขา (เหว)
                new Color(0.88f, 0.52f, 0.30f), new Color(0.94f, 0.76f, 0.46f), new Color(0.80f, 0.78f, 0.88f), // สีแท่น จุดเริ่ม เหว
                new Color(0.45f, 0.72f, 0.98f), new Color(0.72f, 0.66f, 0.64f), new Color(1.00f, 0.95f, 0.86f), -60f), // สีฟ้า แสงรอบ แดด เหวลึก
            new ObbyTheme("Desert", "Assets/Scenes/Obby_Desert.unity", "Assets/Data/ObbyLevelConfig_Desert.asset", "Quicksand", // ทะเลทราย (ทรายดูด)
                new Color(0.96f, 0.80f, 0.46f), new Color(0.82f, 0.52f, 0.38f), new Color(0.80f, 0.56f, 0.26f), // สีแท่น จุดเริ่ม ทรายดูด
                new Color(0.45f, 0.72f, 0.98f), new Color(0.80f, 0.72f, 0.60f), new Color(1.00f, 0.95f, 0.80f)), // สีฟ้า แสงรอบ แดด
            new ObbyTheme("Glacier", "Assets/Scenes/Obby_Glacier.unity", "Assets/Data/ObbyLevelConfig_Glacier.asset", "IceWater", // ธารน้ำแข็ง (น้ำเย็น)
                new Color(0.94f, 0.97f, 1.00f), new Color(0.56f, 0.62f, 0.70f), new Color(0.14f, 0.32f, 0.52f), // สีแท่น จุดเริ่ม น้ำเย็น
                new Color(0.50f, 0.75f, 0.98f), new Color(0.72f, 0.78f, 0.88f), new Color(1.00f, 0.98f, 0.92f)), // สีฟ้า แสงรอบ แดด
        };

        internal struct PlatformSpec // ขนาดและตำแหน่งของแท่นหนึ่งแท่น
        {
            public string Name; // ชื่อแท่น
            public float X, TopY, Z, SizeX, SizeZ; // ตำแหน่ง ความสูงผิวบน และขนาด

            public PlatformSpec(string name, float x, float topY, float z, float sizeX, float sizeZ) // สร้างข้อมูลแท่น
            {
                Name = name; X = x; TopY = topY; Z = z; SizeX = sizeX; SizeZ = sizeZ; // เก็บค่าทั้งหมด
            }
        }

        // Starter stepping stones: gaps at most 3 m, rises at most 0.5 m (the jump clears about 4 m).
        private static readonly PlatformSpec[] Stones = // ก้อนหินสำหรับกระโดดในด่านทดสอบ
        {
            new PlatformSpec("Stone_A", 0f, 0f, 7f, 3f, 3f), // หิน A
            new PlatformSpec("Stone_B", 0f, 0.5f, 12f, 2.5f, 2.5f), // หิน B
            new PlatformSpec("Stone_C", 3.5f, 1f, 15.5f, 2.5f, 2.5f), // หิน C
            new PlatformSpec("Stone_D", 7.5f, 1f, 15.5f, 2.5f, 2.5f), // หิน D
            new PlatformSpec("Stone_E", 12.5f, 1.5f, 22f, 2f, 2f), // หิน E
            new PlatformSpec("Stone_F", 12.5f, 2f, 27f, 2f, 2f), // หิน F
            new PlatformSpec("Stone_G", 8.5f, 2.5f, 29.5f, 2f, 2f), // หิน G
            new PlatformSpec("Stone_H", 4.5f, 3f, 29.5f, 2f, 2f), // หิน H
            new PlatformSpec("Stone_I", 0f, 3.5f, 35.5f, 2f, 2f), // หิน I
            new PlatformSpec("Stone_J", -3.5f, 4f, 38.5f, 2f, 2f), // หิน J
            new PlatformSpec("Stone_K", -3.5f, 4.5f, 43f, 2f, 2f), // หิน K
            new PlatformSpec("Stone_L", 0f, 5f, 46f, 2f, 2f), // หิน L
            new PlatformSpec("Stone_M", 3.5f, 5.5f, 46f, 2f, 2f), // หิน M
        };

        /// <summary>Menu entry: builds and saves the obby test scene.</summary>
        [MenuItem("Weather For Sale/Build Obby Test Scene")] // เมนูสร้างฉากด่านทดสอบ
        public static void BuildFromMenu() // สร้างด่านทดสอบจากเมนู
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; // ผู้ใช้ยกเลิกการบันทึกฉากเดิม
            Build(TestTheme); // สร้างด่านทดสอบ
        }

        /// <summary>Menu entry: builds one obby scene per map and adds them to the Build Settings.</summary>
        /// <summary>
        /// หน้าโหลดหลังกด Next ที่ Stage Complete (โหมด Story): แบบเดียวกับตอนวาปเข้าแมพ (แซมวิ่ง) ข้อความ "Returning to the shop..."
        /// ลบของเดิมก่อนสร้างใหม่ แล้วผูกเข้า <see cref="GameLoopController"/>
        /// </summary>
        internal static void AddReturnLoading(Canvas canvas, GameLoopController loop) // สร้างหน้าโหลดกลับร้าน
        {
            if (canvas == null || loop == null) return; // ไม่มี Canvas หรือลูปเกม
            foreach (string old in new[] { "ReturnLoading", "SamLoading" }) // ของเดิม
            {
                Transform t = canvas.transform.Find(old); // หาของเดิม
                if (t != null) Object.DestroyImmediate(t.gameObject); // ลบ
            }
            GameObject oldStage = GameObject.Find("LoadingStage"); // เวทีเดิม (ถ้าเปิดอยู่)
            if (oldStage != null) Object.DestroyImmediate(oldStage); // ลบ
            foreach (GameObject go in canvas.gameObject.scene.GetRootGameObjects()) if (go.name == "LoadingStage") Object.DestroyImmediate(go); // ลบเวทีเดิมที่ปิดอยู่
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); // ฟอนต์พื้นฐาน
            LoadingScreen screen = ShopSceneBuilder.BuildSamLoading(canvas.transform, font, "Returning to the shop..."); // หน้าโหลดแซมวิ่ง
            SetRefs(loop, ("returnLoading", screen)); // ผูกเข้าลูปเกม
            SetString(loop, "returnLoadingLabel", "Returning to the shop..."); // ข้อความใต้แซม
        }

        /// <summary>ใส่หน้าโหลดกลับร้านให้ฉากแมพที่มีอยู่แล้ว โดยไม่ต้องสร้างฉากใหม่ทั้งหมด</summary>
        [MenuItem("Weather For Sale/Add Return-to-Shop Loading to Map Scenes")] // เมนูใส่หน้าโหลดกลับร้าน
        public static void AddReturnLoadingToMapScenes() // ใส่หน้าโหลดให้ทุกฉากแมพ
        {
            foreach (string name in new[] { "Obby_Rainforest", "Obby_Valley", "Obby_Desert", "Obby_Glacier" }) // ทุกแมพ
            {
                var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/" + name + ".unity"); // เปิดฉาก
                GameLoopController loop = Object.FindAnyObjectByType<GameLoopController>(); // ลูปเกม
                GameObject canvasGo = GameObject.Find("ObbyCanvas"); // Canvas ของด่าน
                if (loop == null || canvasGo == null) { Debug.LogWarning("[ObbyTestSceneBuilder] " + name + ": no GameLoop or ObbyCanvas."); continue; } // ไม่ครบก็ข้าม
                AddReturnLoading(canvasGo.GetComponent<Canvas>(), loop); // ใส่หน้าโหลด
                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene); // จดว่าแก้แล้ว
                UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene); // บันทึกฉาก
                Debug.Log("[ObbyTestSceneBuilder] Return-to-shop loading added to " + name + "."); // บันทึก
            }
        }

        [MenuItem("Weather For Sale/Build Map Obby Scenes")] // เมนูสร้างฉากของทุกแมพ
        public static void BuildMapsFromMenu() // สร้างทุกแมพจากเมนู
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; // ผู้ใช้ยกเลิกการบันทึกฉากเดิม
            BuildMaps(); // สร้างทุกแมพ
        }

        /// <summary>
        /// Builds one obby scene per map (level 1 and 2 merged) with the <see cref="WeatherForSale.Core.GameLoopController"/>
        /// and the in-place suction (<see cref="SuctionStageBuilder"/>). Also callable from batch mode. The scenes are
        /// appended to the Build Settings (the Shop stays scene 0); the retired per-level scenes and the retired Suction
        /// scene are taken out. MapCatalog scene names and GameLoopConfig.levelsPerMap (1) are brought in line.
        /// </summary>
        public static void BuildMaps() // สร้างฉากของทุกแมพ
        {
            foreach (ObbyTheme theme in MapThemes) // วนทุกแมพ
            {
                foreach (string retired in theme.RetiredLevelScenePaths) RemoveFromBuildSettings(retired); // เอาฉากเก่าออกจาก Build Settings
            }
            foreach (ObbyTheme theme in MapThemes) Build(theme); // สร้างฉากของแต่ละแมพ
            RemoveFromBuildSettings(RetiredSuctionScenePath); // เอาฉากดูดเก่าออก
            SyncLoopAssets(); // ปรับข้อมูลลูปเกมให้ตรง
        }

        /// <summary>Points every MapCatalog entry at its map's merged scene and sets one obby level per map.</summary>
        private static void SyncLoopAssets() // ปรับรายการแมพและค่าลูปเกม
        {
            MapCatalog catalog = AssetDatabase.LoadAssetAtPath<MapCatalog>(MapCatalogPath); // โหลดรายการแมพ
            if (catalog != null && catalog.maps != null) // มีรายการแมพ
            {
                foreach (MapEntry entry in catalog.maps) // วนทุกแมพในรายการ
                {
                    if (entry == null) continue; // ข้ามช่องว่าง
                    foreach (ObbyTheme theme in MapThemes) // หาธีมที่ตรงกัน
                    {
                        if (theme.MapId == entry.id) entry.sceneName = theme.SceneName; // ชี้ไปที่ฉากที่รวมแล้ว
                    }
                }
                EditorUtility.SetDirty(catalog); // บอกว่าไฟล์เปลี่ยน
            }
            else // ไม่มีรายการแมพ
            {
                Debug.LogWarning("[ObbyTestSceneBuilder] " + MapCatalogPath + " not found; run Build Shop Scene, then Build Map Obby Scenes again."); // เตือนให้สร้างร้านก่อน
            }

            GameLoopConfig loopConfig = GetOrCreateAsset<GameLoopConfig>(LoopConfigPath); // โหลดหรือสร้างค่าลูปเกม
            loopConfig.levelsPerMap = 1; // แต่ละแมพมีด่านเดียว (ด่านที่รวมแล้ว)
            EditorUtility.SetDirty(loopConfig); // บอกว่าไฟล์เปลี่ยน
            AssetDatabase.SaveAssets(); // บันทึกไฟล์
        }

        /// <summary>Batch-mode entry point for <see cref="BuildMaps"/> (<c>-executeMethod</c>). Exits non-zero on failure.</summary>
        public static void BuildMapsFromCommandLine() => RunOrExit(BuildMaps); // สร้างทุกแมพจากคำสั่ง

        /// <summary>Batch-mode entry point (<c>-executeMethod</c>). Exits non-zero on failure.</summary>
        public static void BuildFromCommandLine() => RunOrExit(() => Build(TestTheme)); // สร้างด่านทดสอบจากคำสั่ง

        private static void RunOrExit(System.Action build) // รันงานสร้าง ถ้าพังให้ปิด Unity พร้อมรหัสผิดพลาด
        {
            try // ลองรัน
            {
                build(); // รันงานสร้าง
            }
            catch (System.Exception e) // เกิดข้อผิดพลาด
            {
                Debug.LogException(e); // แสดงข้อผิดพลาด
                EditorApplication.Exit(1); // ปิดพร้อมรหัส 1
            }
        }

        private static void Build(ObbyTheme theme) // สร้างฉากด่านหนึ่งฉาก
        {
            EnsureFolder("Assets/Data"); // สร้างโฟลเดอร์ Data
            EnsureFolder("Assets/Data/Shop"); // สร้างโฟลเดอร์ Shop
            EnsureFolder("Assets/Data/Suction"); // สร้างโฟลเดอร์ Suction
            EnsureFolder("Assets/Scenes"); // สร้างโฟลเดอร์ Scenes
            EnsureFolder("Assets/Materials"); // สร้างโฟลเดอร์ Materials
            EnsureFolder(MaterialFolder); // สร้างโฟลเดอร์ Material ของด่าน

            // NewScene(Single) unloads unused assets, so every asset is loaded AFTER it (else they become null).
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // ฉากเปล่าใหม่

            ObbyLevelConfig config = GetOrCreateConfig(theme.ConfigPath, theme.SourceConfigPath, theme.TimeFactor, // โหลดหรือสร้างค่าปรับแต่งด่าน
                theme.Level > 0 ? theme.LevelPartConfigPaths : null); // แมพจริงรวมค่าจากด่าน 1 และ 2 เก่า
            float mirror = theme.MirrorX ? -1f : 1f; // ตัวคูณกลับซ้ายขวา

            string prefix = theme.Id == TestTheme.Id ? "Obby_" : "Obby_" + theme.Id + "_"; // คำนำหน้าชื่อ Material
            Material platformMat = GetOrCreateMaterial(prefix + "Platform", theme.Platform); // Material แท่น
            Material startMat = GetOrCreateMaterial(prefix + "Start", theme.Start); // Material จุดเริ่ม
            Material checkpointMat = GetOrCreateMaterial("Obby_Checkpoint", CheckpointColor); // Material จุดเซฟ
            Material finishMat = GetOrCreateMaterial("Obby_Finish", FinishColor); // Material เส้นชัย
            Material lavaMat = GetOrCreateMaterial(prefix + theme.HazardName, theme.Hazard); // Material สิ่งอันตราย
            Material playerMat = GetOrCreateMaterial("Obby_Player", PlayerColor); // Material ตัวแทนผู้เล่น
            Material whiteMat = GetOrCreateMaterial("Obby_White", Color.white); // Material สีขาว

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; // แสงรอบตัวแบบสีเดียว
            RenderSettings.ambientLight = theme.Ambient; // สีแสงรอบตัว

            // Light
            GameObject lightGo = new GameObject("Directional Light"); // แสงแดด
            Light light = lightGo.AddComponent<Light>(); // เพิ่มไฟ
            light.type = LightType.Directional; // ไฟแบบทิศทาง
            light.intensity = 1.1f; // ความสว่าง
            light.color = theme.Sun; // สีแดด
            light.shadows = LightShadows.Soft; // เงาขอบนุ่ม (มือถือจะใช้เงาแข็ง)
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f); // มุมแสงแดด

            // Level geometry
            GameObject levelRoot = new GameObject("Level"); // รากของฉากด่าน

            GameObject startPlatform = CreatePlatform("StartPad", new PlatformSpec("StartPad", 0f, 0f, 0f, 6f, 6f), startMat, levelRoot.transform); // แท่นจุดเริ่ม

            // Story 004: a map scene is its level 1 and level 2 merged; anything without a layout keeps the starter stones.
            MapLevelBuilder.Result layout = null; // ผลการสร้างด่านจริง (ถ้ามี)
            var layoutInputs = new MapLevelBuilder.Inputs // ข้อมูลที่ส่งให้ตัวสร้างด่าน
            {
                Root = levelRoot.transform, // รากของด่าน
                PlatformMaterial = platformMat, // Material แท่น
                StartMaterial = startMat, // Material จุดเริ่ม
                CheckpointMaterial = checkpointMat, // Material จุดเซฟ
                FinishMaterial = finishMat, // Material เส้นชัย
                WhiteMaterial = whiteMat, // Material สีขาว
            };
            if (theme.Level > 0 && MapLevelBuilder.HasMergedLayout(theme.Id)) // แมพที่มีด่านรวม
                layout = MapLevelBuilder.BuildMerged(theme.Id, layoutInputs); // สร้างด่านรวม
            else if (MapLevelBuilder.HasLayout(theme.Id, theme.Level)) // มีด่านเดี่ยว
                layout = MapLevelBuilder.Build(theme.Id, theme.Level, layoutInputs); // สร้างด่านเดี่ยว

            Checkpoint[] checkpoints; // จุดเซฟทั้งหมด
            FinishTrigger finish; // เส้นชัย
            Vector3 finishTop; // กลางผิวบนของแท่นเส้นชัย
            float hazardTopY = theme.HazardTopY; // ความสูงผิวอันตราย
            float suctionSpotYaw = SuctionSpotYaw; // ทิศตอนดูด
            if (layout != null) // มีด่านจริง
            {
                suctionSpotYaw = layout.SuctionSpotYaw; // ใช้ทิศจากด่าน
                checkpoints = layout.Checkpoints.ToArray(); // จุดเซฟจากด่าน
                finish = layout.Finish; // เส้นชัยจากด่าน
                finishTop = layout.FinishTop; // ผิวบนเส้นชัยจากด่าน
                hazardTopY = layout.HazardTopY; // ความสูงอันตรายจากด่าน
            }
            else // ไม่มีด่านจริง ใช้ก้อนหินเริ่มต้น
            {
                foreach (PlatformSpec spec in Stones) // วนทุกก้อนหิน
                {
                    PlatformSpec placed = spec; // คัดลอกข้อมูล
                    placed.X *= mirror; // กลับซ้ายขวาถ้าต้องการ
                    CreatePlatform(spec.Name, placed, platformMat, levelRoot.transform); // สร้างก้อนหิน
                }

                Checkpoint cp1 = CreateCheckpoint("Checkpoint_1", new PlatformSpec("Checkpoint_1", 12.5f * mirror, 1f, 15.5f, 5f, 5f), checkpointMat, levelRoot.transform); // จุดเซฟที่ 1
                Checkpoint cp2 = CreateCheckpoint("Checkpoint_2", new PlatformSpec("Checkpoint_2", 0f, 3f, 29.5f, 5f, 5f), checkpointMat, levelRoot.transform); // จุดเซฟที่ 2
                finish = CreateFinish(new PlatformSpec("FinishPad", 9f * mirror, 5.5f, 46f, 5f, 5f), finishMat, whiteMat, levelRoot.transform); // เส้นชัย
                checkpoints = new[] { cp1, cp2 }; // รวมจุดเซฟ
                finishTop = new Vector3(9f * mirror, 5.5f, 46f); // ผิวบนเส้นชัย
            }

            // Hazard (lava, river, chasm, quicksand or ice water): a trigger slab well below the platforms.
            GameObject lava = GameObject.CreatePrimitive(PrimitiveType.Cube); // แผ่นอันตราย
            lava.name = theme.HazardName + "_KillVolume"; // ตั้งชื่อ
            lava.transform.SetParent(levelRoot.transform, false); // ใส่ไว้ใต้รากด่าน
            float hazardSize = hazardTopY < -20f ? 700f : 200f; // เหวลึกต้องกว้างถึงขอบฟ้า
            if (layout != null) // มีด่านจริง
            {
                Bounds course = layout.CourseBounds; // ขอบเขตของด่าน
                lava.transform.position = new Vector3(course.center.x, hazardTopY - 5f, course.center.z); // วางกลางด่าน
                hazardSize = Mathf.Max(hazardSize, Mathf.Max(course.size.x, course.size.z) + HazardMargin * 2f); // ให้ใหญ่เลยปลายด่าน
            }
            else // ด่านทดสอบ
            {
                lava.transform.position = new Vector3(5f * mirror, hazardTopY - 5f, 25f); // วางใต้ก้อนหิน
            }
            lava.transform.localScale = new Vector3(hazardSize, 10f, hazardSize); // ขนาดแผ่นอันตราย
            lava.GetComponent<MeshRenderer>().sharedMaterial = lavaMat; // ใส่ Material
            lava.GetComponent<BoxCollider>().isTrigger = true; // ให้ทะลุได้แต่ตรวจการชน
            KillVolume killVolume = lava.AddComponent<KillVolume>(); // ตกแล้วตาย
            KillVolume upperKillVolume = null; // แผ่นอันตรายชั้นบน (ถ้ามี)
            if (layout != null && layout.Level2Lift > 0f) // ด่าน 2 ถูกยกสูงขึ้น
            {
                // A second slab at level 2's raised height, from where it begins to past its far end.
                GameObject upper = Object.Instantiate(lava, lava.transform.parent); // คัดลอกแผ่นอันตราย
                upper.name = theme.HazardName + "_KillVolume_Level2"; // ตั้งชื่อ
                float startZ = layout.Level2StartZ; // จุดเริ่มด่าน 2
                float endZ = layout.CourseBounds.max.z + HazardMargin; // เลยปลายด่าน
                upper.transform.position = new Vector3(lava.transform.position.x, lava.transform.position.y + layout.Level2Lift, (startZ + endZ) * 0.5f); // วางสูงขึ้นตามด่าน 2
                upper.transform.localScale = new Vector3(hazardSize, 10f, Mathf.Max(1f, endZ - startZ)); // ยาวตั้งแต่ต้นถึงปลายด่าน 2
                upperKillVolume = upper.GetComponent<KillVolume>(); // เก็บไว้ผูก
            }

            // Spawn point
            GameObject startPoint = new GameObject("StartPoint"); // จุดเกิด
            startPoint.transform.SetParent(levelRoot.transform, false); // ใส่ไว้ใต้รากด่าน
            startPoint.transform.position = new Vector3(0f, 0f, -1f); // ตำแหน่งจุดเกิด

            // Camera
            GameObject camGo = new GameObject("Main Camera"); // กล้องหลัก
            camGo.tag = "MainCamera"; // แท็กกล้องหลัก
            Camera cam = camGo.AddComponent<Camera>(); // เพิ่มกล้อง
            cam.clearFlags = CameraClearFlags.SolidColor; // พื้นหลังสีเดียว
            cam.backgroundColor = theme.Sky; // สีท้องฟ้า
            cam.nearClipPlane = 0.1f; // ระยะใกล้สุดที่เห็น
            cam.farClipPlane = hazardTopY < -20f ? 450f : 250f; // ระยะไกลสุด (เหวลึกเห็นไกลกว่า)
            camGo.AddComponent<AudioListener>(); // ตัวรับเสียง
            ThirdPersonCamera thirdPersonCamera = camGo.AddComponent<ThirdPersonCamera>(); // กล้องตามหลังผู้เล่น
            StoryTimeOfDay timeOfDay = new GameObject("TimeOfDay").AddComponent<StoryTimeOfDay>(); // เวลาของวันตามลูกค้า (เช้า กลางวัน บ่าย เย็น)
            SetRefs(timeOfDay, ("session", GetOrCreateAsset<ShopSession>(ShopSessionPath)), ("modeState", FrontEndSceneBuilder.GetOrCreateModeState()), ("sun", light), ("viewCamera", cam)); // ผูกข้อมูลรอบเล่น แดด และกล้อง
            if (theme.Id == "Rainforest") SetProperty(timeOfDay, "keepSkyColour", p => p.boolValue = true); // ป่าฝนฟ้าหม่นเทาทั้งวัน

            // Player
            GameObject playerGo = new GameObject("Player"); // ผู้เล่น
            playerGo.transform.position = startPoint.transform.position + Vector3.up * config.respawnHeightOffset; // เกิดเหนือจุดเกิด
            CharacterController cc = playerGo.AddComponent<CharacterController>(); // ตัวควบคุมการเดิน
            cc.height = SamHeight; // ความสูง
            cc.radius = 0.3f; // รัศมี
            cc.center = new Vector3(0f, SamHeight * 0.5f, 0f); // จุดกลางลำตัว
            cc.stepOffset = 0.3f; // ก้าวขึ้นขั้นได้สูงสุด
            cc.slopeLimit = 50f; // เดินขึ้นเนินได้ชันสุด
            // A kinematic Rigidbody guarantees trigger callbacks reach the checkpoint / finish / hazard volumes.
            Rigidbody body = playerGo.AddComponent<Rigidbody>(); // เพิ่ม Rigidbody
            body.isKinematic = true; // ไม่ให้ฟิสิกส์ขยับ
            body.useGravity = false; // ไม่ใช้แรงโน้มถ่วงของฟิสิกส์
            PlayerController player = playerGo.AddComponent<PlayerController>(); // สคริปต์ควบคุมผู้เล่น

            AddPlayerVisual(playerGo, player, playerMat, whiteMat); // ใส่โมเดลแซม

            SetRefs(player, ("config", config), ("cameraReference", camGo.transform)); // ผูกค่าให้ผู้เล่น
            SetRefs(thirdPersonCamera, ("config", config), ("target", playerGo.transform)); // ผูกค่าให้กล้อง
            camGo.transform.position = playerGo.transform.position + new Vector3(0f, 4f, -7f); // วางกล้องหลังผู้เล่น
            camGo.transform.LookAt(playerGo.transform.position + Vector3.up * 1.5f); // หันกล้องมองผู้เล่น

            // Level manager
            GameObject managerGo = new GameObject("LevelManager"); // ตัวจัดการด่าน
            ObbyLevelManager manager = managerGo.AddComponent<ObbyLevelManager>(); // เพิ่มสคริปต์จัดการด่าน
            SetRefs(manager, // ผูกค่าให้ตัวจัดการด่าน
                ("config", config), // ค่าปรับแต่ง
                ("player", player), // ผู้เล่น
                ("playerCamera", thirdPersonCamera), // กล้อง
                ("startPoint", startPoint.transform), // จุดเกิด
                ("finish", finish)); // เส้นชัย
            var checkpointRefs = new List<Object>(checkpoints); // รายการจุดเซฟ
            var killRefs = new List<Object> { killVolume }; // แผ่นอันตรายหลัก แล้วตามด้วยกับดักทั้งหมด
            if (upperKillVolume != null) killRefs.Add(upperKillVolume); // แผ่นอันตรายชั้นบน
            if (layout != null) killRefs.AddRange(layout.Hazards); // กับดักของด่าน
            SetRefArray(manager, "checkpoints", checkpointRefs.ToArray()); // ผูกจุดเซฟ
            SetRefArray(manager, "killVolumes", killRefs.ToArray()); // ผูกสิ่งอันตราย

            // EventSystem (Input System UI module)
            GameObject esGo = new GameObject("EventSystem"); // ระบบรับการกด UI
            EventSystem eventSystem = esGo.AddComponent<EventSystem>(); // เพิ่ม EventSystem
            eventSystem.pixelDragThreshold = 1; // ให้การลากจอยสติ๊กตอบสนองทันที
            InputSystemUIInputModule uiModule = esGo.AddComponent<InputSystemUIInputModule>(); // ตัวรับปุ่มของ Input System
            if (uiModule.actionsAsset == null) uiModule.AssignDefaultActions(); // ใช้ปุ่มเริ่มต้นถ้ายังไม่มี

            bool inLoop = theme.Level > 0; // ด่านนี้อยู่ในลูปเกมไหม
            bool hasSuction = inLoop; // ฉากแมพจบด้วยการดูดในที่
            ObbyUiRefs ui = BuildUi(manager, config, player, thirdPersonCamera, inLoop, hasSuction); // สร้าง UI
            Button completeButton = hasSuction ? null : ui.CompleteButton; // ปุ่มไปต่อ (ไม่มีถ้ามีการดูด)

            // Story 003: map levels are part of the shop -> level -> suction loop.
            if (inLoop) // อยู่ในลูปเกม
            {
                GameObject loopGo = new GameObject("GameLoop"); // ตัวควบคุมลูปเกม
                GameLoopController loop = loopGo.AddComponent<GameLoopController>(); // เพิ่มสคริปต์ลูปเกม
                SetRefs(loop, // ผูกค่าให้ลูปเกม
                    ("config", GetOrCreateAsset<GameLoopConfig>(LoopConfigPath)), // ค่าลูปเกม
                    ("session", GetOrCreateAsset<ShopSession>(ShopSessionPath)), // ข้อมูลรอบการเล่น
                    ("progress", GetOrCreateAsset<WeatherForSale.Progress.ProgressService>(ProgressServicePath)), // ความคืบหน้า
                    ("modeState", FrontEndSceneBuilder.GetOrCreateModeState()), // โหมดเกม
                    ("catalog", LoadAssetOrWarn<MapCatalog>(MapCatalogPath)), // รายการแมพ
                    ("strings", GetOrCreateAsset<SuctionStrings>(SuctionStringsPath)), // ข้อความ
                    ("level", manager), // ตัวจัดการด่าน
                    ("nextButton", completeButton), // ปุ่มไปต่อ
                    ("nextButtonLabel", completeButton != null ? completeButton.GetComponentInChildren<Text>(true) : null)); // ข้อความบนปุ่มไปต่อ
                SetInt(loop, "levelIndex", theme.Level); // เลขด่าน
                SetString(loop, "sceneMapId", theme.MapId); // รหัสแมพ
                AddReturnLoading(ui.Canvas.GetComponent<Canvas>(), loop); // หน้าโหลด "กำลังกลับร้าน" หลัง Stage Complete

                if (hasSuction) // มีการดูดท้ายด่าน
                {
                    SuctionStage stage = SuctionStageBuilder.Build(new SuctionStageBuilder.StageInputs // สร้างด่านดูด
                    {
                        Canvas = ui.Canvas, // Canvas ของด่าน
                        SpotPosition = new Vector3(finishTop.x, finishTop.y, finishTop.z - SuctionSpotBeforeFinish), // บนแท่นเส้นชัย
                        SpotYaw = suctionSpotYaw, // ทิศตอนดูด
                        MapId = theme.MapId, // รหัสแมพ
                        Player = player, // ผู้เล่น
                        FollowCamera = thirdPersonCamera, // กล้องตามตัว
                        ViewCamera = camGo.transform, // กล้องฉาก
                        Loop = loop, // ลูปเกม
                        HideDuringSuction = ui.HideDuringSuction, // HUD ที่ซ่อนตอนดูด
                    });
                    SetRefs(loop, ("suctionStage", stage)); // ผูกด่านดูดให้ลูปเกม
                }
            }

            EditorSceneManager.MarkSceneDirty(scene); // บอกว่าฉากเปลี่ยน
            EditorSceneManager.SaveScene(scene, theme.ScenePath); // บันทึกฉาก
            AddToBuildSettings(theme.ScenePath); // ใส่ฉากใน Build Settings
            AssetDatabase.SaveAssets(); // บันทึกไฟล์ทั้งหมด
            AssetDatabase.Refresh(); // รีเฟรชไฟล์

            Debug.Log("[ObbyTestSceneBuilder] Built " + theme.ScenePath + " with config " + theme.ConfigPath // แจ้งว่าสร้างเสร็จ
                      + " (startPad=" + startPlatform.name + ")."); // พร้อมชื่อแท่นเริ่ม
        }

        // ------------------------------------------------------------------ level pieces

        internal static GameObject CreatePlatform(string name, PlatformSpec spec, Material material, Transform parent) // สร้างแท่นกล่อง
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube); // กล่อง
            go.name = name; // ตั้งชื่อ
            go.transform.SetParent(parent, false); // ใส่ไว้ใต้พ่อ
            go.transform.position = new Vector3(spec.X, spec.TopY - 0.5f, spec.Z); // ให้ผิวบนอยู่ที่ TopY
            go.transform.localScale = new Vector3(spec.SizeX, 1f, spec.SizeZ); // ขนาดแท่น หนา 1 เมตร
            go.GetComponent<MeshRenderer>().sharedMaterial = material; // ใส่ Material
            return go; // คืนแท่น
        }

        private static GameObject CreateTriggerChild(string name, GameObject platform, PlatformSpec spec) // สร้างกล่องตรวจจับเหนือแท่น
        {
            GameObject trigger = new GameObject(name + "_Trigger"); // วัตถุตรวจจับ
            trigger.transform.SetParent(platform.transform, false); // ใส่ไว้ใต้แท่น
            trigger.transform.position = new Vector3(spec.X, spec.TopY, spec.Z); // วางที่ผิวบนแท่น
            trigger.transform.rotation = Quaternion.identity; // ไม่หมุน

            BoxCollider box = trigger.AddComponent<BoxCollider>(); // กล่องชน
            box.isTrigger = true; // ใช้ตรวจจับอย่างเดียว
            // Slightly smaller than the pad, 3 m tall above the surface (compensates the parent's scale).
            Vector3 parentScale = platform.transform.localScale; // ขนาดของแท่นพ่อ
            box.size = new Vector3((spec.SizeX - 0.4f) / parentScale.x, 3f / parentScale.y, (spec.SizeZ - 0.4f) / parentScale.z); // ขนาดกล่องตรวจจับ
            box.center = new Vector3(0f, 1.5f / parentScale.y, 0f); // อยู่เหนือผิวแท่น
            return trigger; // คืนวัตถุตรวจจับ
        }

        internal static Checkpoint CreateCheckpoint(string name, PlatformSpec spec, Material material, Transform parent) // สร้างแท่นจุดเซฟ
        {
            GameObject platform = CreatePlatform(name, spec, material, parent); // แท่น
            GameObject trigger = CreateTriggerChild(name, platform, spec); // กล่องตรวจจับ
            Checkpoint checkpoint = trigger.AddComponent<Checkpoint>(); // สคริปต์จุดเซฟ
            SetRefs(checkpoint, ("tintRenderer", platform.GetComponent<MeshRenderer>())); // แท่นที่เปลี่ยนสีเมื่อเซฟ
            return checkpoint; // คืนจุดเซฟ
        }

        internal static FinishTrigger CreateFinish(PlatformSpec spec, Material padMaterial, Material whiteMat, Transform parent) // สร้างแท่นเส้นชัยพร้อมธง
        {
            GameObject platform = CreatePlatform("FinishPad", spec, padMaterial, parent); // แท่น
            GameObject trigger = CreateTriggerChild("FinishPad", platform, spec); // กล่องตรวจจับ
            FinishTrigger finish = trigger.AddComponent<FinishTrigger>(); // สคริปต์เส้นชัย

            // Simple flag so the goal is visible from a distance.
            CreateVisual(PrimitiveType.Cylinder, "FinishPole", parent, new Vector3(spec.X, spec.TopY + 2.5f, spec.Z), new Vector3(0.2f, 2.5f, 0.2f), whiteMat, true); // เสาธง
            CreateVisual(PrimitiveType.Cube, "FinishFlag", parent, new Vector3(spec.X + 0.8f, spec.TopY + 4.2f, spec.Z), new Vector3(1.4f, 0.9f, 0.1f), padMaterial, true); // ผืนธง
            return finish; // คืนเส้นชัย
        }

        /// <summary>A primitive for looks only (collider removed), placed at a world or local position.</summary>
        private static GameObject CreateVisual(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Material material, bool world) // สร้างรูปทรงไว้ดูอย่างเดียว
        {
            GameObject go = GameObject.CreatePrimitive(type); // รูปทรงพื้นฐาน
            go.name = name; // ตั้งชื่อ
            Object.DestroyImmediate(go.GetComponent<Collider>()); // เอาตัวชนออก
            go.transform.SetParent(parent, false); // ใส่ไว้ใต้พ่อ
            if (world) go.transform.position = position; // วางตำแหน่งในโลก
            else go.transform.localPosition = position; // วางตำแหน่งเทียบกับพ่อ
            go.transform.localScale = scale; // ขนาด
            go.GetComponent<MeshRenderer>().sharedMaterial = material; // ใส่ Material
            return go; // คืนวัตถุ
        }

        // ------------------------------------------------------------------ UI

        /// <summary>Pieces of the obby UI the loop and the suction stage need.</summary>
        private struct ObbyUiRefs // ชิ้น UI ที่ลูปเกมและการดูดต้องใช้
        {
            public Transform Canvas; // Canvas ของด่าน
            public Button CompleteButton; // ปุ่มบนหน้าผ่านด่าน
            public GameObject[] HideDuringSuction; // HUD ที่ซ่อนตอนดูด
        }

        /// <summary>A sprite from the game UI sheet (Assets/Art/UI/Sheet/NAME.png), or null.</summary>
        internal const string JoystickRingPath = "Assets/Art/UI/Controls/JoystickRing.png"; // วงนอกจอยใสสีทอง
        internal const string JoystickThumbPath = "Assets/Art/UI/Controls/JoystickThumb.png"; // หัวจอยใสสีทอง

        internal static Sprite LoadSheetSprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Sheet/" + name + ".png"); // โหลด Sprite จากชีต UI

        /// <summary>
        /// Builds the HUD, touch controls and panels. When <paramref name="inLoop"/> is true the Level Complete panel's
        /// button is left for the GameLoopController (Next) instead of the HUD's restart. When <paramref name="hasSuction"/>
        /// is true the Level Complete panel is not shown at all (the suction starts in place instead).
        /// </summary>
        private static ObbyUiRefs BuildUi(ObbyLevelManager manager, ObbyLevelConfig config, PlayerController player, ThirdPersonCamera cam, bool inLoop, bool hasSuction) // สร้าง UI ของด่าน
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); // ฟอนต์พื้นฐาน
            Sprite knobSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd"); // Sprite วงกลมพื้นฐาน

            GameObject canvasGo = new GameObject("ObbyCanvas", typeof(RectTransform)); // Canvas ของด่าน
            Canvas canvas = canvasGo.AddComponent<Canvas>(); // เพิ่ม Canvas
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; // วาดทับจอ
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>(); // ปรับขนาดตามจอ
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; // ย่อขยายตามขนาดจอ
            scaler.referenceResolution = new Vector2(1920f, 1080f); // ความละเอียดอ้างอิง
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; // เทียบความกว้างหรือสูง
            scaler.matchWidthOrHeight = 0.5f; // เทียบทั้งสองอย่างเท่ากัน
            canvasGo.AddComponent<GraphicRaycaster>(); // รับการคลิก UI
            ObbyHud hud = canvasGo.AddComponent<ObbyHud>(); // สคริปต์ HUD

            // --- Touch controls (drawn first = behind the HUD and panels)
            RectTransform pad = CreateRect("TouchControls", canvasGo.transform); // ปุ่มสัมผัส
            Stretch(pad); // เต็มจอ
            Image padImage = pad.gameObject.AddComponent<Image>(); // พื้นรับการแตะ
            padImage.color = new Color(0f, 0f, 0f, 0f); // โปร่งใส
            padImage.raycastTarget = false; // TouchControls เปิดเองบนเครื่องจอสัมผัส
            TouchControls touch = pad.gameObject.AddComponent<TouchControls>(); // สคริปต์ปุ่มสัมผัส

            RectTransform visuals = CreateRect("Visuals", pad); // ภาพของปุ่มสัมผัส
            Stretch(visuals); // เต็มจอ
            visuals.gameObject.SetActive(false); // ซ่อนไว้ ขึ้นเองเฉพาะเครื่องจอสัมผัส

            RectTransform stickBase = CreateRect("StickBase", visuals); // ฐานจอยสติ๊ก
            Place(stickBase, Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(240f, 260f), new Vector2(260f, 260f)); // มุมซ้ายล่าง ตรงข้ามปุ่มกระโดด
            // UI v2 controls from the sheet; the built-in knob when missing.
            Sprite baseSprite = AssetDatabase.LoadAssetAtPath<Sprite>(JoystickRingPath), stickSprite = AssetDatabase.LoadAssetAtPath<Sprite>(JoystickThumbPath); // วงจอยใสสีทอง (กรอบนอกอยู่กับที่ หัวจอยตามนิ้ว)
            Sprite jumpSprite = LoadSheetSprite("JumpBtn"), jumpPressed = LoadSheetSprite("JumpBtnPressed"); // ภาพปุ่มกระโดดปกติและตอนกด
            AddControlImage(stickBase, baseSprite, knobSprite, 1f, 0.25f); // ภาพฐานจอย (ความใสอยู่ในภาพแล้ว)

            RectTransform stickKnob = CreateRect("StickKnob", stickBase); // หัวจอยสติ๊ก
            SetCentered(stickKnob, new Vector2(130f, 130f)); // ขนาดหัวจอย
            AddControlImage(stickKnob, stickSprite, knobSprite, 1f, 0.6f); // ภาพหัวจอย (ความใสอยู่ในภาพแล้ว)

            RectTransform jump = CreateRect("JumpButton", visuals); // ปุ่มกระโดด
            Place(jump, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(-240f, 260f), new Vector2(240f, 240f)); // มุมขวาล่าง
            Image jumpImg = AddControlImage(jump, jumpSprite, knobSprite, 0.7f, 0.4f); // ภาพปุ่มกระโดด
            if (jumpSprite == null) // ไม่มีภาพปุ่ม
            {
                Text jumpLabel = CreateText("Label", jump, font, "JUMP", 48, TextAnchor.MiddleCenter, Color.white); // เขียนคำว่า JUMP แทน
                Stretch(jumpLabel.rectTransform); // เต็มปุ่ม
            }

            SetRefs(touch, // ผูกค่าให้ปุ่มสัมผัส
                ("player", player), // ผู้เล่น
                ("playerCamera", cam), // กล้อง
                ("visualsRoot", visuals.gameObject), // รากของภาพ
                ("stickBase", stickBase), // ฐานจอย
                ("stickKnob", stickKnob), // หัวจอย
                ("jumpButton", jump), // ปุ่มกระโดด
                ("jumpImage", jumpImg), // ภาพปุ่มกระโดด
                ("jumpPressedSprite", jumpPressed)); // ภาพตอนกดปุ่มกระโดด

            // --- HUD: small wooden timer plate (the same plate as the boss arena).
            RectTransform timerPlate = CreateRect("TimerPlate", canvasGo.transform); // ป้ายนาฬิกา
            Place(timerPlate, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -12f), TimerPlateSize); // กลางบนจอ
            Image timerPlateImage = timerPlate.gameObject.AddComponent<Image>(); // ภาพป้ายไม้
            timerPlateImage.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Sheet/CapsuleWood.png"); // Sprite ป้ายไม้แคปซูล
            timerPlateImage.type = Image.Type.Sliced; // ยืดแบบ 9-slice
            timerPlateImage.raycastTarget = false; // ไม่รับคลิก
            Text timerText = CreateText("TimerText", timerPlate, font, "0:00", TimerFontSize, TextAnchor.MiddleCenter, Color.white); // ตัวเลขเวลา
            Stretch(timerText.rectTransform); // เต็มป้าย
            timerText.fontStyle = FontStyle.Bold; // ตัวหนา
            timerText.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(2f, -2f); // เงาตัวอักษร

            Text checkpointPopup = CreateText("CheckpointPopup", canvasGo.transform, font, "Checkpoint!", 60, TextAnchor.UpperCenter, new Color(1f, 0.92f, 0.35f)); // ข้อความเด้งเมื่อถึงจุดเซฟ
            Place(checkpointPopup.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -124f), new Vector2(700f, 90f)); // ใต้นาฬิกา
            checkpointPopup.fontStyle = FontStyle.Bold; // ตัวหนา
            checkpointPopup.gameObject.AddComponent<Outline>().effectDistance = new Vector2(3f, -3f); // ขอบตัวอักษร

            // Top-right: the top-left corner holds the menu button (the same one as the shop).
            Text fallsText = CreateText("FallsText", canvasGo.transform, font, "Falls: 0", 44, TextAnchor.UpperRight, Color.white); // จำนวนครั้งที่ตก
            Place(fallsText.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-32f, -32f), new Vector2(500f, 70f)); // มุมขวาบน
            fallsText.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(2f, -2f); // เงาตัวอักษร

            // --- Glide control hint (bottom centre, only while gliding): a round key badge and a label per row
            RectTransform glideHint = CreateRect("GlideHint", canvasGo.transform); // คำแนะนำปุ่มตอนร่อน
            Place(glideHint, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(520f, 150f)); // กลางล่างจอ
            Text ascendKey = GlideHintRow(glideHint, "Ascend", font, knobSprite, 75f, out Text ascendLabel); // แถวปุ่มบินขึ้น
            Text descendKey = GlideHintRow(glideHint, "Descend", font, knobSprite, 0f, out Text descendLabel); // แถวปุ่มบินลง
            GlideControlsHint hint = glideHint.gameObject.AddComponent<GlideControlsHint>(); // สคริปต์คำแนะนำ
            var hintRoot = CreateRect("Rows", glideHint); // รากของแถวทั้งหมด
            Stretch(hintRoot); // เต็มกล่อง
            foreach (Transform row in new[] { ascendKey.transform.parent.parent, descendKey.transform.parent.parent }) row.SetParent(hintRoot, false); // ย้ายแถวเข้าไปในราก
            SetRefs(hint, ("player", player), ("root", hintRoot.gameObject), ("ascendKey", ascendKey), ("ascendLabel", ascendLabel), // ผูกค่าแถวบินขึ้น
                ("descendKey", descendKey), ("descendLabel", descendLabel)); // ผูกค่าแถวบินลง

            // --- Game Over panel
            RectTransform gameOver = CreatePanel("GameOverPanel", canvasGo.transform, null, new Color(0f, 0f, 0f, 0.6f)); // หน้าจอแพ้ (พื้นมืด)
            RectTransform goCard = CreateRect("Card", gameOver); // การ์ดไม้แบบเดียวกับหน้าบอส
            PlaceCentered(goCard, Vector2.zero, new Vector2(1000f, 617f)); // กลางจอ สัดส่วนเท่ารูป
            goCard.gameObject.AddComponent<Image>().sprite = LoadSheetSprite("PanelSmall"); // รูปกรอบไม้
            Text goTitle = CreateText("Title", goCard, font, "Game Over", 110, TextAnchor.MiddleCenter, new Color(1f, 0.4f, 0.35f)); // หัวข้อ Game Over
            PlaceCentered(goTitle.rectTransform, new Vector2(0f, 76f), new Vector2(860f, 160f)); // กลางพื้นที่เหนือปุ่ม
            goTitle.fontStyle = FontStyle.Bold; // ตัวหนา
            Button goButton = CreateWoodButton("RestartButton", goCard, font, "Try Again", new Vector2(0f, -114f)); // ปุ่มเริ่มใหม่ (ด่านปกติมีปุ่มเดียว)
            ((RectTransform)goButton.transform).sizeDelta = new Vector2(560f, 140f); // ขนาดเท่าปุ่มหน้าบอส
            gameOver.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- Level complete panel
            RectTransform complete = CreatePanel("LevelCompletePanel", canvasGo.transform, null, new Color(0f, 0f, 0f, 0.6f)); // หน้าจอผ่านด่าน (พื้นมืด)
            RectTransform cCard = CreateRect("Card", complete); // การ์ดไม้แบบเดียวกับหน้าบอส
            PlaceCentered(cCard, Vector2.zero, new Vector2(1000f, 617f)); // กลางจอ สัดส่วนเท่ารูป
            cCard.gameObject.AddComponent<Image>().sprite = LoadSheetSprite("PanelSmall"); // รูปกรอบไม้
            Text cTitle = CreateText("Title", cCard, font, "Level Complete!", 96, TextAnchor.MiddleCenter, new Color(0.35f, 0.7f, 0.3f)); // หัวข้อผ่านด่าน
            PlaceCentered(cTitle.rectTransform, new Vector2(0f, 110f), new Vector2(860f, 140f)); // ด้านบนของการ์ด
            cTitle.fontStyle = FontStyle.Bold; // ตัวหนา
            Text cSummary = CreateText("Summary", cCard, font, "", 48, TextAnchor.MiddleCenter, new Color(0.30f, 0.20f, 0.12f)); // สรุปผล สีน้ำตาลเข้ม
            PlaceCentered(cSummary.rectTransform, new Vector2(0f, -10f), new Vector2(820f, 120f)); // กลางการ์ด
            Button cButton = CreateWoodButton("PlayAgainButton", cCard, font, "Play Again", new Vector2(0f, -160f)); // ปุ่มเล่นอีกครั้ง
            ((RectTransform)cButton.transform).sizeDelta = new Vector2(560f, 140f); // ขนาดเท่าปุ่มหน้าบอส
            complete.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            SetRefs(hud, // ผูกค่าให้ HUD
                ("level", manager), // ตัวจัดการด่าน
                ("config", config), // ค่าปรับแต่ง
                ("timerText", timerText), // ตัวเลขเวลา
                ("checkpointPopupText", checkpointPopup), // ข้อความจุดเซฟ
                ("fallsText", fallsText), // จำนวนครั้งที่ตก
                ("gameOverPanel", gameOver.gameObject), // หน้าจอแพ้
                ("gameOverRestartButton", goButton), // ปุ่มเริ่มใหม่
                ("completePanel", hasSuction ? null : complete.gameObject), // หน้าผ่านด่าน (ไม่ใช้ถ้ามีการดูด)
                ("completeSummaryText", cSummary), // สรุปผล
                ("completeRestartButton", inLoop ? null : cButton)); // ปุ่มเล่นอีกครั้ง (ไม่ใช้ในลูปเกม)
            if (inLoop) cButton.gameObject.name = "NextButton"; // ในลูปเกมเป็นปุ่มถัดไป (ข้อความตั้งตอนเล่น)
            ShopSceneBuilder.AddPauseMenu(canvasGo.transform); // ปุ่มเมนูมุมซ้ายบนเหมือนในร้าน
            return new ObbyUiRefs // คืนชิ้น UI ที่ต้องใช้
            {
                Canvas = canvasGo.transform, // Canvas
                CompleteButton = cButton, // ปุ่มผ่านด่าน
                HideDuringSuction = new[] { timerPlate.gameObject, fallsText.gameObject, pad.gameObject }, // ไม่มีเวลาจำกัดตอนดูด
            };
        }

        /// <summary>Sets a touch-control image: the sheet sprite at <paramref name="alpha"/>, else the fallback at <paramref name="fallbackAlpha"/>.</summary>
        private static Image AddControlImage(RectTransform rt, Sprite sprite, Sprite fallback, float alpha, float fallbackAlpha) // ใส่ภาพของปุ่มสัมผัส
        {
            Image img = rt.gameObject.AddComponent<Image>(); // เพิ่ม Image
            img.sprite = sprite != null ? sprite : fallback; // ใช้ภาพจากชีตหรือภาพสำรอง
            img.color = new Color(1f, 1f, 1f, sprite != null ? alpha : fallbackAlpha); // ความโปร่งตามภาพที่ใช้
            img.preserveAspect = true; // คงสัดส่วน
            img.raycastTarget = false; // ไม่รับคลิก
            return img; // คืนภาพ
        }

        /// <summary>Anchors at <paramref name="anchor"/> with the given pivot, position and size.</summary>
        private static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size) // วาง UI ตามจุดยึดที่ระบุ
        {
            rt.anchorMin = rt.anchorMax = anchor; // จุดยึด
            rt.pivot = pivot; // จุดหมุน
            rt.anchoredPosition = position; // ตำแหน่ง
            rt.sizeDelta = size; // ขนาด
        }

        /// <summary>
        /// One glide hint row at <paramref name="y"/> (from the hint's bottom): a white round badge holding the key
        /// (dark text) and a white outlined label to its right. Returns the key text; the label comes out.
        /// </summary>
        private static Text GlideHintRow(RectTransform hint, string name, Font font, Sprite circle, float y, out Text label) // สร้างแถวคำแนะนำการร่อน
        {
            RectTransform row = CreateRect(name + "Row", hint); // แถว
            Place(row, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, y), new Vector2(520f, 66f)); // วางตามความสูงที่กำหนด

            RectTransform badge = CreateRect("Badge", row); // วงกลมใส่ปุ่ม
            Place(badge, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(60f, 0f), new Vector2(62f, 62f)); // ชิดซ้ายของแถว
            Image ring = badge.gameObject.AddComponent<Image>(); // ภาพวงกลม
            ring.sprite = circle; // Sprite วงกลม
            ring.color = new Color(1f, 1f, 1f, 0.95f); // สีขาว
            ring.raycastTarget = false; // ไม่รับคลิก
            Text key = CreateText("Key", badge, font, "", 34, TextAnchor.MiddleCenter, new Color(0.18f, 0.12f, 0.08f)); // ชื่อปุ่ม (ตัวอักษรเข้ม)
            Stretch(key.rectTransform); // เต็มวงกลม
            key.rectTransform.offsetMin = new Vector2(6f, 6f); // เว้นขอบล่างซ้าย
            key.rectTransform.offsetMax = new Vector2(-6f, -6f); // เว้นขอบบนขวา
            key.fontStyle = FontStyle.Bold; // ตัวหนา
            key.resizeTextMinSize = 12; // ขนาดเล็กสุด
            key.resizeTextMaxSize = 34; // ขนาดใหญ่สุด

            label = CreateText("Label", row, font, "", 38, TextAnchor.MiddleLeft, Color.white); // คำอธิบายปุ่ม
            Place(label.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(136f, 0f), new Vector2(380f, 60f)); // ทางขวาของวงกลม
            label.fontStyle = FontStyle.Bold; // ตัวหนา
            Outline outline = label.gameObject.AddComponent<Outline>(); // ขอบตัวอักษร
            outline.effectColor = new Color(0.12f, 0.08f, 0.05f, 0.9f); // สีขอบเข้ม
            outline.effectDistance = new Vector2(2f, -2f); // ความหนาขอบ
            return key; // คืนข้อความชื่อปุ่ม
        }

        internal static RectTransform CreateRect(string name, Transform parent) // สร้างวัตถุ UI เปล่า
        {
            GameObject go = new GameObject(name, typeof(RectTransform)); // วัตถุที่มี RectTransform
            go.transform.SetParent(parent, false); // ใส่ไว้ใต้พ่อ
            return (RectTransform)go.transform; // คืน RectTransform
        }

        internal static void Stretch(RectTransform rt) // ยืดให้เต็มพ่อ
        {
            rt.anchorMin = Vector2.zero; // ยึดมุมซ้ายล่าง
            rt.anchorMax = Vector2.one; // ยึดมุมขวาบน
            rt.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            rt.offsetMin = Vector2.zero; // ไม่เว้นขอบ
            rt.offsetMax = Vector2.zero; // ไม่เว้นขอบ
        }

        internal static void SetCentered(RectTransform rt, Vector2 size) // วางกลางพ่อด้วยขนาดที่กำหนด
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); // ยึดกลาง
            rt.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            rt.sizeDelta = size; // ขนาด
            rt.anchoredPosition = Vector2.zero; // อยู่ตรงกลาง
        }

        internal static void PlaceCentered(RectTransform rt, Vector2 position, Vector2 size) // วางกลางพ่อแล้วเลื่อนไป
        {
            SetCentered(rt, size); // วางกลางก่อน
            rt.anchoredPosition = position; // เลื่อนไปตำแหน่งที่ต้องการ
        }

        internal static Text CreateText(string name, Transform parent, Font font, string content, int size, TextAnchor anchor, Color color) // สร้างข้อความ
        {
            RectTransform rt = CreateRect(name, parent); // วัตถุใหม่
            Text text = rt.gameObject.AddComponent<Text>(); // เพิ่ม Text
            text.font = font; // ฟอนต์
            text.text = content; // ข้อความ
            text.fontSize = size; // ขนาดตัวอักษร
            text.alignment = anchor; // การจัดวาง
            text.color = color; // สี
            text.horizontalOverflow = HorizontalWrapMode.Overflow; // ล้นแนวนอนได้
            text.verticalOverflow = VerticalWrapMode.Overflow; // ล้นแนวตั้งได้
            text.raycastTarget = false; // ไม่รับคลิก
            return text; // คืนข้อความ
        }

        internal static RectTransform CreatePanel(string name, Transform parent, Sprite sprite, Color color) // สร้างแผงเต็มจอ
        {
            RectTransform rt = CreateRect(name, parent); // วัตถุใหม่
            Stretch(rt); // เต็มจอ
            Image img = rt.gameObject.AddComponent<Image>(); // เพิ่มภาพ
            img.sprite = sprite; // Sprite
            img.type = Image.Type.Sliced; // ยืดแบบ 9-slice
            img.color = color; // สี
            img.raycastTarget = true; // กันการแตะด้านหลังขณะแผงเปิด
            return rt; // คืนแผง
        }

        /// <summary>ปุ่มไม้ขอบทอง ตัวอักษรครีมขอบน้ำตาล (แบบหน้าผลบอส) ขนาด 400 x 130</summary>
        private static Button CreateWoodButton(string name, Transform parent, Font font, string label, Vector2 position) // สร้างปุ่มไม้
        {
            Button button = CreateButton(name, parent, LoadSheetSprite("BtnWoodA"), font, label, position, new Vector2(400f, 130f)); // ปุ่มพื้นฐาน
            var img = (Image)button.targetGraphic; // รูปของปุ่ม
            img.color = Color.white; // สีจริงของรูป
            img.pixelsPerUnitMultiplier = 0.57f; // ขอบหนาพอดีกับขนาดปุ่ม
            Text text = button.GetComponentInChildren<Text>(); // ข้อความบนปุ่ม
            text.color = new Color(1f, 0.95f, 0.78f); // สีครีม
            text.fontStyle = FontStyle.Bold; // ตัวหนา
            text.gameObject.AddComponent<Outline>().effectColor = new Color(0.36f, 0.18f, 0.07f, 1f); // ขอบสีน้ำตาล
            return button; // คืนปุ่ม
        }

        internal static Button CreateButton(string name, Transform parent, Sprite sprite, Font font, string label, Vector2 position, Vector2 size) // สร้างปุ่มมีข้อความ
        {
            RectTransform rt = CreateRect(name, parent); // วัตถุใหม่
            PlaceCentered(rt, position, size); // วางตำแหน่งและขนาด
            Image img = rt.gameObject.AddComponent<Image>(); // ภาพปุ่ม
            img.sprite = sprite; // Sprite
            img.type = Image.Type.Sliced; // ยืดแบบ 9-slice
            img.color = new Color(0.95f, 0.95f, 0.95f, 1f); // สีขาวนวล
            Button button = rt.gameObject.AddComponent<Button>(); // เพิ่มปุ่ม
            button.targetGraphic = img; // ภาพที่เปลี่ยนสีตอนกด
            Text text = CreateText("Label", rt, font, label, 56, TextAnchor.MiddleCenter, new Color(0.1f, 0.1f, 0.1f)); // ข้อความบนปุ่ม
            Stretch(text.rectTransform); // เต็มปุ่ม
            return button; // คืนปุ่ม
        }

        // ------------------------------------------------------------------ player visual

        /// <summary>
        /// Puts the rigged Sam model under the player with an Animator Controller (idle/walk/run blend + jump) driven by
        /// <see cref="PlayerAnimator"/>. Falls back to a capsule + facing marker when the Sam assets are missing.
        /// </summary>
        internal static void AddPlayerVisual(GameObject playerGo, PlayerController player, Material playerMat, Material whiteMat) // ใส่โมเดลแซมให้ผู้เล่น
        {
            GameObject samModel = AssetDatabase.LoadAssetAtPath<GameObject>(SamRigPath); // โหลดโมเดลแซม
            AnimatorController controller = samModel != null ? GetOrCreateSamController() : null; // สร้าง Animator Controller
            if (samModel == null || controller == null) // ไม่มีโมเดลหรือท่าทาง
            {
                Debug.LogWarning("[ObbyTestSceneBuilder] Sam model or clips missing under " + SamFolder + " — using the placeholder capsule."); // เตือนว่าใช้แคปซูลแทน
                AddPlaceholderBody(playerGo, playerMat, whiteMat); // ใส่ตัวแทนแคปซูล
                return; // จบ
            }

            var sam = (GameObject)PrefabUtility.InstantiatePrefab(samModel, playerGo.transform); // วางโมเดลแซมใต้ผู้เล่น
            sam.name = "Sam"; // ตั้งชื่อ
            // Rig root sits at the feet; drop it by the skin width so the feet touch the ground.
            CharacterController cc = playerGo.GetComponent<CharacterController>(); // ตัวควบคุมการเดิน
            sam.transform.localPosition = new Vector3(0f, cc != null ? -cc.skinWidth : 0f, 0f); // ลดลงเท่าความหนาผิว
            sam.transform.localRotation = Quaternion.identity; // ไม่หมุน
            Animator animator = sam.GetComponent<Animator>(); // หา Animator
            if (animator == null) animator = sam.AddComponent<Animator>(); // ไม่มีก็เพิ่ม
            animator.runtimeAnimatorController = controller; // ใส่ Controller
            animator.applyRootMotion = false; // ไม่ให้ท่าทางขยับตัวเอง
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate; // ขยับตลอดแม้อยู่นอกจอ

            sam.AddComponent<GlideHandsIK>(); // วางมือบนคานเครื่องร่อนตอนร่อน

            PlayerAnimator driver = playerGo.AddComponent<PlayerAnimator>(); // สคริปต์ส่งค่าให้ Animator
            SetRefs(driver, ("player", player), ("animator", animator)); // ผูกผู้เล่นและ Animator
        }

        private static void AddPlaceholderBody(GameObject playerGo, Material playerMat, Material whiteMat) // ตัวแทนแคปซูลเมื่อไม่มีโมเดล
        {
            CreateVisual(PrimitiveType.Capsule, "Body", playerGo.transform, new Vector3(0f, SamHeight * 0.5f, 0f), new Vector3(0.6f, SamHeight * 0.5f, 0.6f), playerMat, false); // ลำตัวแคปซูล
            CreateVisual(PrimitiveType.Cube, "FacingMarker", playerGo.transform, new Vector3(0f, SamHeight * 0.75f, 0.28f), new Vector3(0.25f, 0.2f, 0.3f), whiteMat, false); // จมูกบอกทิศที่หัน
        }

        /// <summary>
        /// Builds (or rebuilds) Sam.controller: a Locomotion blend tree on "Speed" (0 idle, 0.35 walk, 1 run) and a Jump
        /// state entered by the "Jump" trigger or by falling, left on landing. Returns null when any clip is missing.
        /// </summary>
        private static AnimatorController GetOrCreateSamController() // สร้าง Animator Controller ของแซม
        {
            TrimJumpClip(); // ตัดท่ากระโดดให้สั้นลง
            AnimationClip idle = LoadClip("Sam_Idle.fbx"); // ท่ายืน
            AnimationClip walk = LoadClip("Sam_Walk.fbx"); // ท่าเดิน
            AnimationClip run = LoadClip("Sam_Run.fbx"); // ท่าวิ่ง
            AnimationClip jump = LoadClip("Sam_Jump.fbx"); // ท่ากระโดด
            if (idle == null || walk == null || run == null || jump == null) return null; // ขาดท่าใดท่าหนึ่ง

            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(SamControllerPath) != null) // มีไฟล์เก่า
                AssetDatabase.DeleteAsset(SamControllerPath); // ลบทิ้ง สร้างใหม่ทุกครั้ง
            AnimatorController ac = AnimatorController.CreateAnimatorControllerAtPath(SamControllerPath); // สร้าง Controller ใหม่
            ac.AddParameter("Speed", AnimatorControllerParameterType.Float); // ความเร็ว
            ac.AddParameter("Grounded", AnimatorControllerParameterType.Bool); // ยืนบนพื้นไหม
            ac.AddParameter("VerticalSpeed", AnimatorControllerParameterType.Float); // ความเร็วแนวดิ่ง
            ac.AddParameter("Jump", AnimatorControllerParameterType.Trigger); // สั่งกระโดด

            AnimatorStateMachine sm = ac.layers[0].stateMachine; // State Machine ชั้นแรก
            AnimatorState locomotion = ac.CreateBlendTreeInController("Locomotion", out BlendTree tree, 0); // สถานะเคลื่อนที่
            tree.blendParameter = "Speed"; // ผสมท่าตามความเร็ว
            tree.useAutomaticThresholds = false; // กำหนดจุดผสมเอง
            tree.AddChild(idle, 0f); // ยืนที่ความเร็ว 0
            tree.AddChild(walk, 0.35f); // เดินที่ 0.35
            tree.AddChild(run, 1f); // วิ่งที่ 1
            sm.defaultState = locomotion; // สถานะเริ่มต้น

            AnimatorState jumpState = sm.AddState("Jump"); // สถานะกระโดด
            jumpState.motion = jump; // ใช้ท่ากระโดด
            jumpState.speed = JumpStateSpeed; // ความเร็วเล่น

            AddTransition(locomotion, jumpState, 0.05f, (AnimatorConditionMode.If, 0f, "Jump")); // เข้ากระโดดเมื่อกดกระโดด
            AddTransition(locomotion, jumpState, 0.15f, (AnimatorConditionMode.IfNot, 0f, "Grounded"), (AnimatorConditionMode.Less, -4f, "VerticalSpeed")); // เข้ากระโดดเมื่อตกจากที่สูง
            AddTransition(jumpState, locomotion, 0.1f, (AnimatorConditionMode.If, 0f, "Grounded"), (AnimatorConditionMode.Less, 0f, "VerticalSpeed")); // กลับมาเดินเมื่อลงพื้น

            // IK pass on the base layer: GlideHandsIK puts Sam's hands on the glider bar.
            AnimatorControllerLayer[] layers = ac.layers; // ชั้นทั้งหมด
            layers[0].iKPass = true; // เปิด IK ชั้นแรก
            ac.layers = layers; // ใส่ค่ากลับ

            EditorUtility.SetDirty(ac); // บอกว่าไฟล์เปลี่ยน
            AssetDatabase.SaveAssets(); // บันทึกไฟล์
            return ac; // คืน Controller
        }

        private static void AddTransition(AnimatorState from, AnimatorState to, float duration, params (AnimatorConditionMode mode, float threshold, string parameter)[] conditions) // เพิ่มการเปลี่ยนท่าแบบไม่รอจบท่า
        {
            AnimatorStateTransition t = from.AddTransition(to); // การเปลี่ยนสถานะ
            t.hasExitTime = false; // เปลี่ยนทันที ไม่รอจบท่า
            t.duration = duration; // เวลาผสมท่า
            foreach (var c in conditions) t.AddCondition(c.mode, c.threshold, c.parameter); // ใส่เงื่อนไขทั้งหมด
        }

        private static void TrimJumpClip() // ตัดช่วงท่ากระโดดในไฟล์นำเข้า
        {
            var importer = AssetImporter.GetAtPath(SamFolder + "Sam_Jump.fbx") as ModelImporter; // ตัวนำเข้าโมเดลท่ากระโดด
            if (importer == null) return; // ไม่มีไฟล์
            ModelImporterClipAnimation[] clips = importer.clipAnimations; // ท่าที่ตั้งไว้
            if (clips.Length == 0) clips = importer.defaultClipAnimations; // ไม่มีก็ใช้ค่าเริ่มต้น
            if (clips.Length == 0) return; // ไม่มีท่าเลย
            if (Mathf.Approximately(clips[0].firstFrame, JumpFirstFrame) && Mathf.Approximately(clips[0].lastFrame, JumpLastFrame)) return; // ตัดไว้แล้ว
            clips[0].firstFrame = JumpFirstFrame; // เฟรมแรก
            clips[0].lastFrame = JumpLastFrame; // เฟรมสุดท้าย
            clips[0].loopTime = false; // ไม่เล่นวน
            importer.clipAnimations = clips; // ใส่ค่ากลับ
            importer.SaveAndReimport(); // นำเข้าใหม่
        }

        private static AnimationClip LoadClip(string file) // โหลดท่าทางจากไฟล์ของแซม
        {
            foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(SamFolder + file)) // วนทุกอย่างในไฟล์
            {
                if (o is AnimationClip clip && !clip.name.StartsWith("__preview")) return clip; // คืนท่าที่ไม่ใช่ตัวพรีวิว
            }
            return null; // ไม่เจอท่า
        }

        // ------------------------------------------------------------------ assets / settings

        /// <summary>
        /// Loads the config at <paramref name="path"/> (designer tuning is kept), or creates it. A merged map config
        /// (<paramref name="mergeParts"/> = the map's old level 1 and 2 configs) starts as a copy of the first part with
        /// levelTimeSeconds = the sum of the parts' time limits.
        /// </summary>
        private static ObbyLevelConfig GetOrCreateConfig(string path, string sourcePath, float timeFactor, string[] mergeParts = null) // โหลดหรือสร้างค่าปรับแต่งด่าน
        {
            ObbyLevelConfig config = AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(path); // โหลดไฟล์เดิม
            if (config != null) return config; // มีแล้วใช้ของเดิม (เก็บค่าที่ดีไซเนอร์ปรับ)

            if (mergeParts != null && mergeParts.Length > 0 // มีไฟล์ค่าเก่าให้รวม
                && AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(mergeParts[0]) != null // ไฟล์แรกมีอยู่จริง
                && AssetDatabase.CopyAsset(mergeParts[0], path)) // คัดลอกไฟล์แรกสำเร็จ
            {
                float total = 0f; // เวลารวม
                foreach (string part in mergeParts) // วนทุกไฟล์เก่า
                {
                    ObbyLevelConfig partConfig = AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(part); // โหลดไฟล์
                    if (partConfig != null) total += partConfig.levelTimeSeconds; // บวกเวลา
                }
                ObbyLevelConfig merged = AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(path); // โหลดไฟล์ที่คัดลอก
                if (merged != null && total > 0f) // มีเวลารวม
                {
                    merged.levelTimeSeconds = total; // ใช้เวลารวม
                    EditorUtility.SetDirty(merged); // บอกว่าไฟล์เปลี่ยน
                    AssetDatabase.SaveAssets(); // บันทึกไฟล์
                }
                Debug.Log("[ObbyTestSceneBuilder] Created " + path + " from " + string.Join(" + ", mergeParts) // แจ้งว่ารวมไฟล์แล้ว
                          + " (levelTimeSeconds " + total + ")."); // พร้อมเวลารวม
                return merged; // คืนไฟล์ที่รวมแล้ว
            }

            // Otherwise start as a copy of the source (default: the tuned test level's) with the time scaled.
            string source = string.IsNullOrEmpty(sourcePath) ? ConfigPath : sourcePath; // ไฟล์ต้นแบบ
            if (path != source && AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(source) != null // มีไฟล์ต้นแบบ
                && AssetDatabase.CopyAsset(source, path)) // คัดลอกสำเร็จ
            {
                ObbyLevelConfig copy = AssetDatabase.LoadAssetAtPath<ObbyLevelConfig>(path); // โหลดไฟล์ที่คัดลอก
                if (copy != null && !Mathf.Approximately(timeFactor, 1f)) // ต้องปรับเวลา
                {
                    copy.levelTimeSeconds = Mathf.Max(1f, Mathf.Round(copy.levelTimeSeconds * timeFactor)); // คูณเวลาแล้วปัดเศษ
                    EditorUtility.SetDirty(copy); // บอกว่าไฟล์เปลี่ยน
                    AssetDatabase.SaveAssets(); // บันทึกไฟล์
                }
                return copy; // คืนไฟล์ที่คัดลอก
            }

            config = ScriptableObject.CreateInstance<ObbyLevelConfig>(); // สร้างค่าใหม่
            AssetDatabase.CreateAsset(config, path); // บันทึกเป็นไฟล์
            AssetDatabase.SaveAssets(); // บันทึกไฟล์
            return config; // คืนค่าใหม่
        }

        internal static Material GetOrCreateMaterial(string name, Color color) // โหลดหรือสร้าง Material สีเดียว
        {
            string path = MaterialFolder + "/" + name + ".mat"; // ที่อยู่ไฟล์
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path); // โหลดไฟล์เดิม
            if (mat == null) // ยังไม่มี
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit"); // Shader URP Lit
                mat = new Material(shader); // สร้าง Material
                AssetDatabase.CreateAsset(mat, path); // บันทึกเป็นไฟล์
            }
            mat.SetColor("_BaseColor", color); // ใส่สี
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.1f); // ผิวด้าน
            EditorUtility.SetDirty(mat); // บอกว่าไฟล์เปลี่ยน
            return mat; // คืน Material
        }

        internal static void EnsureFolder(string path) // สร้างโฟลเดอร์ถ้ายังไม่มี
        {
            if (AssetDatabase.IsValidFolder(path)) return; // มีแล้วก็จบ
            int slash = path.LastIndexOf('/'); // ตำแหน่ง / สุดท้าย
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1)); // สร้างโฟลเดอร์ในโฟลเดอร์แม่
        }

        private static void RemoveFromBuildSettings(string scenePath) // เอาฉากออกจาก Build Settings
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes); // รายการฉากปัจจุบัน
            if (scenes.RemoveAll(s => s.path == scenePath) > 0) EditorBuildSettings.scenes = scenes.ToArray(); // ลบแล้วบันทึกถ้ามี
        }

        internal static void AddToBuildSettings(string scenePath) // ใส่ฉากใน Build Settings
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes); // รายการฉากปัจจุบัน
            if (scenes.Exists(s => s.path == scenePath)) return; // มีแล้วก็จบ
            scenes.Add(new EditorBuildSettingsScene(scenePath, true)); // ต่อท้าย (ร้านยังเป็นฉาก 0)
            EditorBuildSettings.scenes = scenes.ToArray(); // บันทึกรายการ
        }

        // ------------------------------------------------------------------ serialization helpers

        internal static void SetRefs(Object target, params (string field, Object value)[] values) // ใส่ค่าอ้างอิงให้ฟิลด์ที่บันทึกได้
        {
            SerializedObject so = new SerializedObject(target); // เปิดค่าที่บันทึกของวัตถุ
            foreach ((string field, Object value) in values) // วนทุกคู่ ชื่อฟิลด์-ค่า
            {
                SerializedProperty prop = so.FindProperty(field); // หาฟิลด์
                if (prop == null) // ไม่เจอฟิลด์
                {
                    Debug.LogError("[ObbyTestSceneBuilder] Missing serialized field '" + field + "' on " + target.GetType().Name); // แจ้งข้อผิดพลาด
                    continue; // ข้ามไป
                }
                prop.objectReferenceValue = value; // ใส่ค่า
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }

        private static T GetOrCreateAsset<T>(string path) where T : ScriptableObject // โหลดหรือสร้างไฟล์ข้อมูล
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path); // โหลดไฟล์เดิม
            if (asset != null) return asset; // มีแล้วใช้ของเดิม
            asset = ScriptableObject.CreateInstance<T>(); // สร้างใหม่
            AssetDatabase.CreateAsset(asset, path); // บันทึกเป็นไฟล์
            return asset; // คืนไฟล์
        }

        private static T LoadAssetOrWarn<T>(string path) where T : Object // โหลดไฟล์ ถ้าไม่มีให้เตือน
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path); // โหลดไฟล์
            if (asset == null) Debug.LogWarning("[ObbyTestSceneBuilder] " + path + " not found; run Build Shop Scene first."); // เตือนให้สร้างร้านก่อน
            return asset; // คืนไฟล์
        }

        private static void SetInt(Object target, string field, int value) => SetProperty(target, field, p => p.intValue = value); // ใส่ค่าจำนวนเต็ม

        private static void SetString(Object target, string field, string value) => SetProperty(target, field, p => p.stringValue = value); // ใส่ค่าข้อความ

        private static void SetProperty(Object target, string field, System.Action<SerializedProperty> set) // หาฟิลด์แล้วใส่ค่า
        {
            SerializedObject so = new SerializedObject(target); // เปิดค่าที่บันทึกของวัตถุ
            SerializedProperty prop = so.FindProperty(field); // หาฟิลด์
            if (prop == null) { Debug.LogError("[ObbyTestSceneBuilder] Missing serialized field '" + field + "' on " + target.GetType().Name); return; } // ไม่เจอฟิลด์ก็แจ้งแล้วจบ
            set(prop); // ใส่ค่า
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }

        internal static void SetRefArray(Object target, string field, Object[] values) // ใส่รายการอ้างอิงให้ฟิลด์อาร์เรย์
        {
            SerializedObject so = new SerializedObject(target); // เปิดค่าที่บันทึกของวัตถุ
            SerializedProperty prop = so.FindProperty(field); // หาฟิลด์อาร์เรย์
            prop.arraySize = values.Length; // ตั้งขนาดอาร์เรย์
            for (int i = 0; i < values.Length; i++) // วนทุกช่อง
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i]; // ใส่ค่าแต่ละช่อง
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }
    }
}
#endif
```

</details>

<details>
<summary><b>ShopSceneBuilder.cs</b> (1611 บรรทัด)</summary>

```csharp
#if UNITY_EDITOR
using System.Collections.Generic; // ใช้ List
using System.IO; // ใช้อ่าน/เขียนไฟล์รูป
using UnityEditor; // เครื่องมือของ Editor
using UnityEditor.SceneManagement; // สร้างและบันทึกฉาก
using UnityEngine; // API หลักของ Unity
using UnityEngine.EventSystems; // EventSystem ของ UI
using UnityEngine.InputSystem.UI; // โมดูลรับเมาส์/ทัชของ Input System
using UnityEngine.Rendering; // ตั้งค่าเงาและแสงรอบข้าง
using UnityEngine.SceneManagement; // ชนิด Scene
using UnityEngine.UI; // Canvas, Image, Text, Button
using WeatherForSale.Shop; // คลาสของร้านค้า
using WeatherForSale.UI; // คลาส UI ของเกม

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor
{
    /// <summary>
    /// Editor-only tool that builds the first-person shop scene: crops the map and bottle art into sprites,
    /// creates the shop data assets, places the counter props, customer points, a placeholder shop shell,
    /// town dressing and the full UI (Dialog, map panel, Achievement book, Pause, Loading, End of day), then saves
    /// Assets/Scenes/Shop.unity and puts it first in Build Settings.
    /// Refuses to run when Shop.unity already exists (the scene is hand-arranged).
    /// Batch: <c>-executeMethod WeatherForSale.EditorTools.ShopSceneBuilder.BuildFromCommandLine</c>.
    /// Implements: story-002 (Files: Assets/Scenes/Shop.unity).
    /// </summary>
    public static class ShopSceneBuilder // ตัวสร้างฉากร้านค้า
    {
        private const string ScenePath = "Assets/Scenes/Shop.unity"; // ที่เก็บฉากร้าน
        private const string DataFolder = "Assets/Data/Shop"; // โฟลเดอร์ข้อมูลร้าน
        private const string MaterialFolder = "Assets/Materials/Shop"; // โฟลเดอร์วัสดุของร้าน
        private const string MapsFolder = "Assets/Art/UI/Maps"; // โฟลเดอร์รูปแผนที่
        private const string BottlesFolder = "Assets/Art/UI/Bottles"; // โฟลเดอร์รูปขวด
        private const string PropsFolder = "Assets/Art/Props/"; // โฟลเดอร์พร็อพบนเคาน์เตอร์
        private const string CharactersFolder = "Assets/Art/Characters/"; // โฟลเดอร์ตัวละคร
        private const string Sheet = "Assets/Art/UI/Sheet/"; // ชีต UI ของเกม (ตัดจาก design/ref)
        private const string KayKitFolder = "Assets/ThirdParty/KayKit_Forest_Nature_Pack_1.0_EXTRA/Assets/fbx(unity)/Color1/"; // โมเดลต้นไม้ KayKit
        private const string MapBoardSource = "Docs/Reference/props/MapBoard/MapBoard_Front.png"; // รูปต้นฉบับกระดานแผนที่
        private const string BottleSource = "Docs/Reference/All Bottle.png"; // รูปต้นฉบับขวดทั้งหมด
        private static string MapSceneName(string displayName) => "Obby_" + displayName; // ชื่อฉากด่านของแต่ละแผนที่

        // กล้อง: สายตาของ Sam หลังเคาน์เตอร์ (เด็กสูงราว 1.4 ม.)
        private const float EyeHeight = 1.25f; // ความสูงสายตา
        private const float CameraBehindCounter = 0.55f; // ระยะกล้องหลังขอบเคาน์เตอร์ (ม.)
        private const float CameraPitch = 8f; // องศาก้มกล้อง
        private const float CameraFov = 60f; // มุมมองกล้อง
        private const float CustomerBeyondCounter = 1.0f; // ลูกค้ายืนห่างหน้าเคาน์เตอร์ (ม.)
        private const float CustomerSlideOffset = 4.5f; // ระยะด้านข้างที่ลูกค้าเดินเข้า/ออก
        private const float MapBoardYaw = 200f; // 180 = หันหาผู้เล่น, +20 = เอียงเข้าด้านใน
        // ตำแหน่งบนเคาน์เตอร์ (หน่วยเมตรของเคาน์เตอร์; +X ขวา, +Z ไปทางลูกค้า) ตามที่ผู้ใช้จัดไว้ 2026-11-23
        private static readonly Vector3 MapBoardPos = new Vector3(0.602f, 0.009f, -0.232f); // ตำแหน่งกระดานแผนที่
        private const float MapBoardScale = 0.713f; // ขนาดกระดานแผนที่
        private static readonly Vector3 CrystalBallPos = new Vector3(-0.75f, 0f, -0.24f); // ตำแหน่งลูกแก้ว
        private const float CrystalBallScale = 0.7f; // ขนาดลูกแก้ว
        private const float CrystalBallYaw = 135f; // หมุนลูกแก้วเข้าหากลางเคาน์เตอร์
        private static readonly Vector3 BottlePos = new Vector3(-0.05f, 0f, -0.2f); // ตำแหน่งขวด
        private static readonly Vector3 BookPos = new Vector3(-0.48f, 0f, -0.28f); // ตำแหน่งสมุดความสำเร็จ
        private const float BookYaw = 20f; // มุมหมุนสมุด
        private const float CounterYaw = 0f; // ด้านหน้าเคาน์เตอร์หันไปทางลูกค้า
        private const float CustomerFaceYaw = 180f; // หมุนลูกค้าให้หันหาผู้เล่น

        private static readonly Color SkyColor = new Color(0.55f, 0.78f, 0.96f); // สีท้องฟ้า
        private static readonly Color FloorColor = new Color(0.55f, 0.36f, 0.22f); // สีพื้น
        private static readonly Color WallColor = new Color(0.86f, 0.74f, 0.56f); // สีผนัง
        private static readonly Color BeamColor = new Color(0.42f, 0.26f, 0.15f); // สีคานไม้
        private static readonly Color AwningBlue = new Color(0.20f, 0.33f, 0.68f); // สีน้ำเงินของกันสาด
        private static readonly Color AwningWhite = new Color(0.96f, 0.95f, 0.90f); // สีขาวของกันสาด
        private static readonly Color StreetColor = new Color(0.78f, 0.72f, 0.62f); // สีถนน
        private static readonly Color BookCoverColor = new Color(0.18f, 0.27f, 0.58f); // สีปกสมุด
        private static readonly Color BookPageColor = new Color(0.98f, 0.93f, 0.80f); // สีหน้ากระดาษ
        private static readonly Color GoldColor = new Color(0.95f, 0.72f, 0.20f); // สีทอง
        private static readonly Color DarkBrownText = new Color(0.30f, 0.17f, 0.09f); // สีตัวอักษรน้ำตาลเข้ม
        private static readonly Color LanternColor = new Color(1f, 0.72f, 0.42f); // สีไฟตะเกียง

        // ------------------------------------------------------------------ crops

        private struct CropRegion // ช่องที่จะตัดจากรูปต้นฉบับ
        {
            public string Name; // ชื่อไฟล์ที่ได้
            public float X0, Y0, X1, Y1; // สัดส่วนของรูป (มุมซ้ายบนเป็นจุดเริ่ม)

            public CropRegion(string name, float x0, float y0, float x1, float y1) // สร้างช่องตัด
            {
                Name = name; X0 = x0; Y0 = y0; X1 = x1; Y1 = y1; // เก็บค่าทั้งหมด
            }
        }

        // รูปในหน้าเลือกแผนที่ (สัดส่วน 1.6:1) เล็กกว่าช่องและต่ำลงนิด ไม่ชนหัวข้อและกรอบ
        internal static readonly Vector2 MapPictureSize = new Vector2(480f, 300f); // ขนาดรูปแผนที่

        // MapSelectBoard.png บนการ์ดเลือกแผนที่ และตำแหน่งที่วาดแต่ละแผนที่ไว้ (หน่วยของการ์ด)
        internal static readonly Vector2 MapBoardArtCentre = new Vector2(0f, -55f); // จุดกลางรูปกระดาน
        internal static readonly Vector2 MapBoardArtSize = new Vector2(1147f, 740f); // ขนาดรูปกระดาน

        internal static Rect PaintedMapRect(string mapId) // กรอบของแผนที่ที่วาดบนกระดาน
        {
            switch (mapId) // เลือกตามรหัสแผนที่
            {
                case "rainforest": return new Rect(-264f, 106f, 493f, 292f); // ป่าฝน ซ้ายบน
                case "valley": return new Rect(261f, 102f, 497f, 300f); // หุบเขา ขวาบน
                case "desert": return new Rect(-266f, -226f, 497f, 311f); // ทะเลทราย ซ้ายล่าง
                case "glacier": return new Rect(265f, -220f, 504f, 330f); // ธารน้ำแข็ง ขวาล่าง
                default: return new Rect(0f, 0f, 480f, 300f); // ค่าเริ่มต้น
            }
        }
        internal static readonly Vector2 MapPictureNudge = new Vector2(0f, -18f); // เลื่อนรูปลงเล็กน้อย

        /// <summary>
        /// Gives the counter bottle one generated model per weather (Props/Bottles/Bottle{Rain,Wind,Sun,Snow}.fbx),
        /// as tall as the old model, plus a <see cref="CounterBottleVariants"/> that shows the one for the map just
        /// played. The old model stays as the fallback; the click collider stays on the bottle. Safe to run again.
        /// </summary>
        public static void AddCounterBottleVariants(GameObject bottle, ShopSession session) // ใส่ขวดแยกตามสภาพอากาศ
        {
            Transform old = bottle.transform.Find("Models"); // หาชุดโมเดลเก่า
            if (old != null) Object.DestroyImmediate(old.gameObject); // ลบของเก่าก่อน
            var fallback = new List<Renderer>(); // Renderer ของขวดเดิม
            var bounds = new Bounds(bottle.transform.position, Vector3.zero); // กรอบรวมของขวดเดิม
            bool any = false; // เจอ Renderer หรือยัง
            foreach (Renderer r in bottle.GetComponentsInChildren<Renderer>(true)) // วนทุก Renderer
            {
                fallback.Add(r); // เก็บไว้เป็นตัวสำรอง
                if (!any) { bounds = r.bounds; any = true; } else bounds.Encapsulate(r.bounds); // ขยายกรอบรวม
            }
            float height = any ? Mathf.Max(0.05f, bounds.size.y) : 0.3f; // ความสูงของขวดเดิม
            Vector3 bottomWorld = any ? new Vector3(bounds.center.x, bounds.min.y, bounds.center.z) : bottle.transform.position; // จุดก้นขวด

            var models = new GameObject("Models").transform; // กลุ่มโมเดลใหม่
            models.SetParent(bottle.transform, false); // ใส่ไว้ใต้ขวด
            Vector3 ls = bottle.transform.lossyScale; // สเกลจริงของขวด
            models.localScale = new Vector3(1f / ls.x, 1f / ls.y, 1f / ls.z); // หักสเกลออกให้ลูกใช้หน่วยเมตร
            models.position = bottomWorld; // วางที่ก้นขวด
            models.rotation = Quaternion.identity; // ไม่หมุน

            string[,] map = { { "rainforest", "BottleRain" }, { "valley", "BottleWind" }, { "desert", "BottleSun" }, { "glacier", "BottleSnow" } }; // แผนที่ -> โมเดลขวด
            var variants = new List<CounterBottleVariants.Variant>(); // รายการขวดที่สร้างได้
            for (int i = 0; i < map.GetLength(0); i++) // วนทุกแผนที่
            {
                MeshyPropBaker.PropMesh prop = MeshyPropBaker.BakeProp("Bottles", map[i, 1], MeshyPropBaker.ZUpFacingCamera); // โหลดโมเดลขวด
                if (prop == null) { Debug.LogWarning("[ShopSceneBuilder] Missing bottle model " + map[i, 1]); continue; } // ไม่มีโมเดลก็ข้าม
                GameObject go = MeshyPropBaker.PlaceProp(prop, map[i, 1], models, Vector3.zero, new Vector3(0f, height, 0f)); // วางขวดสูงเท่าเดิม
                go.SetActive(false); // ซ่อนไว้ก่อน
                variants.Add(new CounterBottleVariants.Variant { mapId = map[i, 0], model = go }); // จดคู่แผนที่กับขวด
            }
            if (variants.Count == 0) { Object.DestroyImmediate(models.gameObject); return; } // ไม่มีสักขวดก็เลิก

            GameObject fallbackRoot = null; // ขวดเดิมใช้เป็นตัวสำรอง
            foreach (Renderer r in fallback) // วน Renderer เดิม
            {
                if (r.gameObject == bottle) { r.enabled = false; continue; } // Renderer บนตัวขวดเอง ซ่อนถาวร
                fallbackRoot ??= r.gameObject; // ใช้ตัวแรกที่เจอเป็นตัวสำรอง
            }
            var comp = bottle.GetComponent<CounterBottleVariants>() ?? bottle.AddComponent<CounterBottleVariants>(); // หาหรือเพิ่มคอมโพเนนต์
            var so = new SerializedObject(comp); // เปิดค่าที่บันทึกได้
            so.FindProperty("session").objectReferenceValue = session; // ผูกข้อมูลรอบเล่น
            so.FindProperty("fallback").objectReferenceValue = fallbackRoot; // ผูกขวดสำรอง
            SerializedProperty list = so.FindProperty("variants"); // รายการขวด
            list.arraySize = variants.Count; // ตั้งจำนวน
            for (int i = 0; i < variants.Count; i++) // ใส่ทีละขวด
            {
                SerializedProperty element = list.GetArrayElementAtIndex(i); // ช่องที่ i
                element.FindPropertyRelative("mapId").stringValue = variants[i].mapId; // รหัสแผนที่
                element.FindPropertyRelative("model").objectReferenceValue = variants[i].model; // โมเดลขวด
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }

        internal const string PausePrefabPath = "Assets/Prefabs/UI/PauseMenu.prefab"; // ที่เก็บ prefab เมนูหยุด

        /// <summary>Saves the shop's menu button + Pause panel as a prefab so every gameplay scene gets the same one.</summary>
        internal static void SavePausePrefab(GameObject pauseHost) // บันทึกเมนูหยุดเป็น prefab
        {
            EnsureFolder("Assets/Prefabs"); // สร้างโฟลเดอร์ถ้ายังไม่มี
            EnsureFolder("Assets/Prefabs/UI"); // สร้างโฟลเดอร์ย่อย UI
            PrefabUtility.SaveAsPrefabAsset(pauseHost, PausePrefabPath); // บันทึก prefab
        }

        /// <summary>
        /// Adds the shared menu button + Pause panel (<see cref="PausePrefabPath"/>) on top of a gameplay canvas.
        /// Logs a warning and does nothing when the prefab is missing (build the Shop scene first).
        /// Usage: <c>ShopSceneBuilder.AddPauseMenu(canvasGo.transform);</c>
        /// </summary>
        public static void AddPauseMenu(Transform canvas) // ใส่เมนูหยุดลงใน Canvas ของด่าน
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PausePrefabPath); // โหลด prefab เมนูหยุด
            if (prefab == null) // ยังไม่มี prefab
            {
                Debug.LogWarning("[ShopSceneBuilder] " + PausePrefabPath + " missing; build the Shop scene first for the gameplay menu button."); // เตือนให้สร้างฉากร้านก่อน
                return; // ไม่ทำอะไรต่อ
            }
            var pause = (GameObject)PrefabUtility.InstantiatePrefab(prefab, canvas); // วางเมนูหยุดลง Canvas
            var rt = (RectTransform)pause.transform; // ตำแหน่งแบบ UI
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; // ยืดเต็มจอ
            rt.offsetMin = rt.offsetMax = Vector2.zero; // ไม่มีขอบเว้น
            rt.SetAsLastSibling(); // อยู่บนสุด เหนือ HUD และปุ่มสัมผัส
        }

        private static readonly CropRegion[] MapCrops = // ช่องตัดแผนที่จาก MapBoard_Front.png
        {
            new CropRegion("Map_Rainforest", 0.175f, 0.345f, 0.505f, 0.545f), // ป่าฝน
            new CropRegion("Map_Glacier", 0.505f, 0.345f, 0.825f, 0.545f), // ธารน้ำแข็ง
            new CropRegion("Map_Valley", 0.175f, 0.525f, 0.505f, 0.735f), // หุบเขา
            new CropRegion("Map_Desert", 0.475f, 0.515f, 0.825f, 0.725f), // ทะเลทราย
        };

        // All Bottle.png (1536 x 1024): แถว 1 คอลัมน์ 3 คือฝน; แถว 2 คือ ลม แดด หิมะ
        private static readonly CropRegion[] BottleCrops = // ช่องตัดขวด
        {
            new CropRegion("Bottle_Rain", 1015f / 1536f, 8f / 1024f, 1440f / 1536f, 496f / 1024f), // ขวดฝน
            new CropRegion("Bottle_Wind", 8f / 1536f, 510f / 1024f, 403f / 1536f, 1000f / 1024f), // ขวดลม
            new CropRegion("Bottle_Sun", 403f / 1536f, 510f / 1024f, 781f / 1536f, 1000f / 1024f), // ขวดแดด
            new CropRegion("Bottle_Snow", 781f / 1536f, 510f / 1024f, 1158f / 1536f, 1000f / 1024f), // ขวดหิมะ
        };

        // ------------------------------------------------------------------ data

        private struct MapSpec // ข้อมูลตั้งต้นของแผนที่
        {
            public string Id, DisplayName, Thumbnail, Bottle; // รหัส ชื่อ รูป และขวด
            public Vector2 GridPosition; // ตำแหน่งในตาราง (ใช้เมื่อไม่มีรูปกระดาน)

            public MapSpec(string id, string displayName, string thumbnail, string bottle, Vector2 grid) // สร้างข้อมูลแผนที่
            {
                Id = id; DisplayName = displayName; Thumbnail = thumbnail; Bottle = bottle; GridPosition = grid; // เก็บค่าทั้งหมด
            }
        }

        private static readonly MapSpec[] Maps = // แผนที่ทั้งสี่
        {
            new MapSpec("rainforest", "Rainforest", "MapArt_Rainforest", "Bottle_Rain", new Vector2(-300f, 190f)), // ป่าฝน
            new MapSpec("valley", "Valley", "MapArt_Valley", "Bottle_Wind", new Vector2(300f, 190f)), // หุบเขา
            new MapSpec("desert", "Desert", "MapArt_Desert", "Bottle_Sun", new Vector2(-300f, -210f)), // ทะเลทราย
            new MapSpec("glacier", "Glacier", "MapArt_Glacier", "Bottle_Snow", new Vector2(300f, -210f)), // ธารน้ำแข็ง
        };

        private struct CustomerSpec // ข้อมูลตั้งต้นของลูกค้า
        {
            public string Name, Folder, Weather, MapId, Problem, Thanks; // ชื่อ โฟลเดอร์ อากาศ แผนที่ ปัญหา คำขอบคุณ
            public string[][] Hints; // คำใบ้สามระดับ: คลุมเครือ แคบลง ชัดเจน

            public CustomerSpec(string name, string folder, string weather, string mapId, string problem, string[][] hints, string thanks) // สร้างข้อมูลลูกค้า
            {
                Name = name; Folder = folder; Weather = weather; MapId = mapId; Problem = problem; Hints = hints; Thanks = thanks; // เก็บค่าทั้งหมด
            }
        }

        // ประโยคปัญหามาจาก design/game-brief.md; คำใบ้ไม่เอ่ยชื่ออากาศหรือแผนที่ตรงๆ
        private static readonly CustomerSpec[] Customers = // ลูกค้าทั้งสี่คน
        {
            new CustomerSpec("Bob", "Bob", "rain", "rainforest", // Bob ต้องการฝน
                "My garden's gone bone-dry and nothing will grow. Got anything that'll make it lush and green again?", // ปัญหาของ Bob
                new[] // คำใบ้ของ Bob
                {
                    new[] // ระดับคลุมเครือ
                    {
                        "My plants look up at the sky every morning, waiting for a drink that never comes.", // คำใบ้ 1
                        "Even my watering can gave up. The whole garden needs a good soaking from above.", // คำใบ้ 2
                        "The soil cracks when I step on it. Everything in this town is dry as a biscuit.", // คำใบ้ 3
                    },
                    new[] // ระดับแคบลง
                    {
                        "My grandpa grew up somewhere so damp his clothes never dried and the trees grew taller than houses.", // คำใบ้ 1
                        "He said you could hear frogs sing from dawn until dusk, and moss grew on everything, even the roofs.", // คำใบ้ 2
                        "Where he lived, the air felt like a warm towel, and the leaves were as big as umbrellas.", // คำใบ้ 3
                    },
                    new[] // ระดับชัดเจน
                    {
                        "He said the sky opened up like a bucket every day at three.", // คำใบ้ 1
                        "Look for the place with a tall, thundering white ribbon of water pouring off a cliff.", // คำใบ้ 2
                        "It's the greenest corner of your map, with giant leaves and a river snaking through.", // คำใบ้ 3
                        "Grandpa's postcard showed palm trees, a roaring waterfall and a sky full of grey clouds. That's the place!", // คำใบ้ 4
                    },
                },
                "Rain at last! My garden will be lush and green again. Thank you!"), // คำขอบคุณของ Bob
            new CustomerSpec("Sprout", "Sprout", "wind", "valley", // Sprout ต้องการลม
                "My kite just won't fly! I need something to lift it back up into the sky!", // ปัญหาของ Sprout
                new[] // คำใบ้ของ Sprout
                {
                    new[] // ระดับคลุมเครือ
                    {
                        "The air here is so still, my kite just flops on the grass.", // คำใบ้ 1
                        "I ran all the way down the street and it still wouldn't lift. It needs something to push it up!", // คำใบ้ 2
                        "Even the flags in town hang down like wet socks. Nothing moves at all.", // คำใบ้ 3
                    },
                    new[] // ระดับแคบลง
                    {
                        "Grandpa says there's a place where tall orange rocks stand in rows, and the air rushes between them so hard your hat flies off.", // คำใบ้ 1
                        "He says the air squeezes through the gaps between the cliffs there and comes out whistling like a kettle.", // คำใบ้ 2
                        "His kite once flew so high there it took him a whole afternoon to reel it back in!", // คำใบ้ 3
                    },
                    new[] // ระดับชัดเจน
                    {
                        "Look for tall red rock towers and a big stone arch, with a river winding between them.", // คำใบ้ 1
                        "On your map there are white swirly lines curling between the cliffs. That's air that never sits still!", // คำใบ้ 2
                        "Grandpa says you can't even see the bottom there, just soft fluffy mist far below the rock towers.", // คำใบ้ 3
                        "On your map it's the top-right corner, where white wind streaks swirl around the red rock towers.", // คำใบ้ 4
                    },
                },
                "Whoosh! Look at my kite go! Thank you so much!"), // คำขอบคุณของ Sprout
            new CustomerSpec("Auntie Skye", "AuntieSkye", "sun", "desert", // Auntie Skye ต้องการแดด
                "My laundry's been soaking wet for three whole days! Do you know how hard that makes my life?", // ปัญหาของ Auntie Skye
                new[] // คำใบ้ของ Auntie Skye
                {
                    new[] // ระดับคลุมเครือ
                    {
                        "If only something warm and bright would beam down on my clothesline for a few hours.", // คำใบ้ 1
                        "Three days of grey drizzle and my socks still squelch. I'd give anything for some toasty weather.", // คำใบ้ 2
                        "Even my towels have started growing little green fuzzies. Ew!", // คำใบ้ 3
                    },
                    new[] // ระดับแคบลง
                    {
                        "I'd love a place so hot and dry that a puddle vanishes before you can step in it.", // คำใบ้ 1
                        "A friend told me about somewhere that hasn't seen a cloud in years. Their laundry dries before they finish hanging it!", // คำใบ้ 2
                        "Lizards nap on the rocks there, and the ground is so warm you could bake bread on it.", // คำใบ้ 3
                    },
                    new[] // ระดับชัดเจน
                    {
                        "Somewhere the clouds forget to visit, where the heat and dust have carved stones into giant arches.", // คำใบ้ 1
                        "Look for the big stone arch standing alone in the orange land on your map.", // คำใบ้ 2
                        "Golden hills, spiky green plants with pink flowers, and a sky that's always blue. That's what my friend described.", // คำใบ้ 3
                        "The brightest, driest corner of your map. That's where my laundry's dream lives!", // คำใบ้ 4
                    },
                },
                "Sunshine in a bottle! My laundry will be dry by lunchtime. You're a lifesaver!"), // คำขอบคุณของ Auntie Skye
            new CustomerSpec("Granny Ruby", "GrannyRuby", "snow", "glacier", // Granny Ruby ต้องการหิมะ
                "My grandchild wants to feel real winter cold just once. In all my years, I've never seen snow either.", // ปัญหาของ Granny Ruby
                new[] // คำใบ้ของ Granny Ruby
                {
                    new[] // ระดับคลุมเครือ
                    {
                        "Something soft and white that floats down and makes the whole town quiet... that's all we wish for.", // คำใบ้ 1
                        "My grandchild keeps asking what it feels like when the sky sends down little white feathers.", // คำใบ้ 2
                        "I have knitted three woolly scarves and never once had a reason to wear them.", // คำใบ้ 3
                    },
                    new[] // ระดับแคบลง
                    {
                        "When I was a girl, I heard of peaks so cold that what lands on them never melts, not even in summer.", // คำใบ้ 1
                        "Travellers say the mountains there glitter blue and white, and the air bites your nose.", // คำใบ้ 2
                        "They say your breath turns into little clouds the moment you speak there.", // คำใบ้ 3
                    },
                    new[] // ระดับชัดเจน
                    {
                        "My grandchild wants to build a little man with a carrot nose. Only the coldest, highest place will do.", // คำใบ้ 1
                        "Look for the tallest pointy mountains on your map, the ones with pale blue tops.", // คำใบ้ 2
                        "Pine trees wearing thick white coats, and tall cliffs that sparkle in the light.", // คำใบ้ 3
                        "On your map it's the bottom-right corner, with snowy mountains and a frozen blue lake.", // คำใบ้ 4
                    },
                },
                "Real snow... My grandchild will be so happy. Thank you, dear."), // คำขอบคุณของ Granny Ruby
        };

        // ------------------------------------------------------------------ dressing

        private struct DressingSpec // ต้นไม้ตกแต่งหนึ่งต้น
        {
            public string File; // ชื่อไฟล์โมเดล
            public float X, Z, Yaw; // ตำแหน่งและมุมหมุน

            public DressingSpec(string file, float x, float z, float yaw) // สร้างข้อมูลต้นไม้
            {
                File = file; X = x; Z = z; Yaw = yaw; // เก็บค่าทั้งหมด
            }
        }

        // ต้นไม้ KayKit สองต้นข้ามถนน (น้อยๆ เพื่อประหยัดงบ WebGL)
        private static readonly DressingSpec[] Nature = // รายการต้นไม้
        {
            new DressingSpec("Tree_2_B_Color1", -13f, 19f, 40f), // ต้นไม้ซ้าย
            new DressingSpec("Tree_4_A_Color1", 13.5f, 18f, 200f), // ต้นไม้ขวา
        };

        // ------------------------------------------------------------------ UI sprites (game UI sheet)

        private const string WoodPanelPath = Sheet + "PanelLarge.png"; // แผ่นป้ายใหญ่
        private const string DialogFramePath = Sheet + "DialogFrame.png"; // กรอบกล่องข้อความ
        private const string HeaderPath = Sheet + "RibbonBlue.png"; // ริบบิ้นหัวข้อ
        private const string LabelPath = Sheet + "CapsuleWood.png"; // ป้ายแคปซูลไม้
        private const string RoundWoodPath = Sheet + "RoundWood.png"; // ปุ่มไม้กลม
        private const string KnobPath = Sheet + "KeyCap.png"; // ปุ่มเลื่อนของสไลเดอร์
        private const string ButtonBluePath = Sheet + "BtnBlueA.png"; // ปุ่มสีเขียวใบไม้ (ชื่อไฟล์จากชีตเก่า)
        private const string ButtonWoodPath = Sheet + "BtnWoodA.png"; // ปุ่มไม้
        private const string BookPath = Sheet + "BookOpen.png"; // รูปสมุดเปิด
        private const string BarBackgroundPath = "Assets/Art/UI/Boss/PlayerFrame.png"; // พื้นหลังแถบ
        private const string BarFillPath = "Assets/Art/UI/Boss/PlayerFillGreen.png"; // ไส้แถบสีเขียว
        private const string ArrowPath = Sheet + "IconBack.png"; // ลูกศรไปต่อ
        private const string IconMenuPath = Sheet + "IconMenu.png"; // ไอคอนเมนู
        private const string IconClosePath = Sheet + "IconClose.png"; // ไอคอนปิด
        private const string IconLockPath = Sheet + "IconLock.png"; // ไอคอนกุญแจล็อก
        private const string IconTrophyPath = Sheet + "IconTrophy.png"; // ไอคอนถ้วยรางวัล

        private sealed class UiSprites // รวม Sprite ของ UI
        {
            public Sprite WoodPanel, DialogFrame, Header, Label, RoundWood, Knob, ButtonBlue, ButtonWood, Book, // Sprite ชุดแรก
                BarBackground, BarFill, Arrow, IconMenu, IconClose, IconLock, IconTrophy; // Sprite ชุดที่สอง
        }

        // ------------------------------------------------------------------ entry points

        // Shop.unity ผู้ใช้จัดเองแล้ว: ห้ามเขียนทับ ถ้าจะสร้างใหม่ให้ลบหรือเปลี่ยนชื่อฉากก่อน
        private static bool SceneLocked() // ฉากร้านมีอยู่แล้วหรือไม่
        {
            if (!File.Exists(ScenePath)) return false; // ยังไม่มีฉาก สร้างได้
            Debug.LogWarning("[ShopSceneBuilder] " + ScenePath + " already exists and is hand-arranged; not rebuilding it. " // เตือนว่าไม่สร้างทับ
                             + "Delete or rename the scene first to build a new one."); // บอกวิธีสร้างใหม่
            return true; // ล็อกอยู่
        }

        /// <summary>Menu entry: builds and saves the shop scene (only when Shop.unity is missing).</summary>
        [MenuItem("Weather For Sale/Build Shop Scene (only when Shop.unity is missing)")] // เมนูใน Editor
        public static void BuildFromMenu() // สร้างจากเมนู
        {
            if (SceneLocked()) return; // มีฉากแล้วไม่สร้าง
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; // ผู้ใช้ยกเลิกการบันทึก
            Build(); // สร้างฉาก
        }

        /// <summary>Batch-mode entry point (<c>-executeMethod</c>). Exits non-zero on failure.</summary>
        public static void BuildFromCommandLine() // สร้างจากคอมมานด์ไลน์
        {
            if (SceneLocked()) return; // มีฉากแล้วไม่สร้าง
            try // ดักข้อผิดพลาดระหว่างสร้าง
            {
                Build(); // สร้างฉาก
            }
            catch (System.Exception e) // เกิดข้อผิดพลาด
            {
                Debug.LogException(e); // แสดงข้อผิดพลาด
                EditorApplication.Exit(1); // ปิดพร้อมรหัสล้มเหลว
            }
        }

        private static void Build() // สร้างฉากร้านทั้งหมด
        {
            foreach (string folder in new[] { "Assets/Data", DataFolder, "Assets/Scenes", "Assets/Materials", MaterialFolder, // โฟลเดอร์ที่ต้องมี
                         "Assets/Art", "Assets/Art/UI", MapsFolder, BottlesFolder }) // (ตามลำดับเดิม)
                EnsureFolder(folder); // สร้างโฟลเดอร์ถ้ายังไม่มี

            // เขียนรูปที่ตัดก่อน NewScene ได้ เพราะยังไม่ถือ reference ใดๆ
            CropImage(MapBoardSource, MapsFolder, MapCrops); // ตัดรูปแผนที่
            CropImage(BottleSource, BottlesFolder, BottleCrops); // ตัดรูปขวด

            // NewScene ล้าง asset ที่ไม่ใช้ จึงต้องโหลด asset ทั้งหมดหลังจากนี้
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // เปิดฉากว่างใหม่

            // --- ข้อมูล
            ShopUiConfig uiConfig = GetOrCreateAsset<ShopUiConfig>(DataFolder + "/ShopUiConfig.asset"); // ค่าตั้ง UI
            ShopStrings strings = GetOrCreateAsset<ShopStrings>(DataFolder + "/ShopStrings.asset"); // ข้อความในร้าน
            ShopAudioSettings audioSettings = GetOrCreateAsset<ShopAudioSettings>(DataFolder + "/ShopAudioSettings.asset"); // ค่าตั้งเสียง
            ShopSession session = GetOrCreateAsset<ShopSession>(DataFolder + "/ShopSession.asset"); // ข้อมูลรอบเล่น
            MapCatalog catalog = GetOrCreateMapCatalog(); // รายการแผนที่
            CustomerRoster roster = GetOrCreateRoster(); // รายชื่อลูกค้า
            UiSprites sprites = LoadUiSprites(); // โหลด Sprite ของ UI

            // --- สภาพแวดล้อมและแสง
            SetupLighting(); // ตั้งแสง
            GameObject world = new GameObject("World"); // กลุ่มของในฉาก
            GameObject counter = PlacePrefab(PropsFolder + "Counter/Counter.prefab", Vector3.zero, CounterYaw, world.transform); // วางเคาน์เตอร์
            Bounds counterBounds = counter != null ? WorldBounds(counter) : new Bounds(new Vector3(0f, 0.49f, 0f), new Vector3(2.8f, 0.98f, 1.1f)); // ขนาดเคาน์เตอร์ (มีค่าสำรอง)
            float top = counterBounds.max.y; // ความสูงผิวเคาน์เตอร์
            float frontZ = counterBounds.max.z; // ขอบหน้า
            float backZ = counterBounds.min.z; // ขอบหลัง

            BuildShell(world.transform, frontZ, backZ); // สร้างตัวร้าน
            BuildNature(world.transform); // วางต้นไม้
            BuildTown(world.transform); // วางเมือง

            // --- ของบนเคาน์เตอร์
            GameObject props = new GameObject("CounterProps"); // กลุ่มของบนเคาน์เตอร์
            props.transform.SetParent(world.transform, false); // ใส่ไว้ใน World
            GameObject crystalBall = PlacePrefab(PropsFolder + "CrystalBall/CrystalBall.prefab", CrystalBallPos + Vector3.up * top, CrystalBallYaw, props.transform); // วางลูกแก้ว
            if (crystalBall != null) crystalBall.transform.localScale = Vector3.one * CrystalBallScale; // ปรับขนาดลูกแก้ว

            GameObject mapBoard = PlacePrefab(PropsFolder + "MapBoard/MapBoard.prefab", MapBoardPos + Vector3.up * top, MapBoardYaw, props.transform); // วางกระดานแผนที่
            if (mapBoard != null) mapBoard.transform.localScale = Vector3.one * MapBoardScale; // ปรับขนาดก่อนใส่ collider
            BoxCollider mapCollider = mapBoard != null ? AddFittedCollider(mapBoard, 1.05f) : null; // กล่องคลิกของกระดาน

            GameObject bottle = PlacePrefab(PropsFolder + "Bottle/Bottle.prefab", BottlePos + Vector3.up * top, 0f, props.transform); // วางขวด
            BoxCollider bottleCollider = bottle != null ? AddFittedCollider(bottle, 1.6f) : null; // กล่องคลิกของขวด (ใหญ่ขึ้น)
            if (bottle != null) // มีขวด
            {
                AddCounterBottleVariants(bottle, session); // ใส่ขวดตามสภาพอากาศ
                bottle.SetActive(false); // ซ่อนไว้จนกว่าจะได้ขวด
            }

            GameObject book = BuildBookStandIn(props.transform, BookPos + Vector3.up * top, BookYaw); // สร้างสมุดความสำเร็จ
            BoxCollider bookCollider = book.GetComponent<BoxCollider>(); // กล่องคลิกของสมุด

            PlacePrefab(PropsFolder + "Bookshelf/Bookshelf.prefab", new Vector3(-1.75f, 0f, -0.1f), 90f, world.transform); // วางชั้นหนังสือ

            // --- กล้อง
            GameObject camGo = new GameObject("Main Camera"); // วัตถุกล้องหลัก
            camGo.tag = "MainCamera"; // ติดแท็กกล้องหลัก
            Camera cam = camGo.AddComponent<Camera>(); // เพิ่มกล้อง
            cam.clearFlags = CameraClearFlags.SolidColor; // พื้นหลังสีเดียว
            cam.backgroundColor = SkyColor; // สีท้องฟ้า
            cam.fieldOfView = CameraFov; // มุมมอง
            cam.nearClipPlane = 0.05f; // ระยะใกล้สุด
            cam.farClipPlane = 120f; // ระยะไกลสุด
            camGo.AddComponent<AudioListener>(); // ตัวรับเสียง
            camGo.transform.SetPositionAndRotation(new Vector3(0f, EyeHeight, backZ - CameraBehindCounter), Quaternion.Euler(CameraPitch, 0f, 0f)); // วางกล้องหลังเคาน์เตอร์

            // --- ลูกค้า
            GameObject customersGo = new GameObject("Customers"); // กลุ่มลูกค้า
            float standZ = frontZ + CustomerBeyondCounter; // แนวที่ลูกค้ายืน
            Transform stand = CreatePoint("StandPoint", customersGo.transform, new Vector3(0f, 0f, standZ)); // จุดยืนหน้าเคาน์เตอร์
            Transform enter = CreatePoint("EnterFrom", customersGo.transform, new Vector3(CustomerSlideOffset, 0f, standZ)); // จุดเดินเข้า
            Transform exit = CreatePoint("ExitTo", customersGo.transform, new Vector3(-CustomerSlideOffset, 0f, standZ)); // จุดเดินออก
            CustomerController customerController = customersGo.AddComponent<CustomerController>(); // ตัวควบคุมลูกค้า
            SetRefs(customerController, // ผูกค่าให้ตัวควบคุมลูกค้า
                ("config", uiConfig), ("settings", audioSettings), // ค่าตั้ง UI และเสียง
                ("standPoint", stand), ("enterFrom", enter), ("exitTo", exit)); // จุดต่างๆ
            SetFloat(customerController, "faceCounterYaw", CustomerFaceYaw); // มุมหันหน้าหาผู้เล่น

            // --- EventSystem (Input System: เมาส์ + ทัช)
            GameObject esGo = new GameObject("EventSystem"); // วัตถุ EventSystem
            esGo.AddComponent<EventSystem>(); // เพิ่ม EventSystem
            InputSystemUIInputModule uiModule = esGo.AddComponent<InputSystemUIInputModule>(); // โมดูลรับอินพุต UI
            if (uiModule.actionsAsset == null) uiModule.AssignDefaultActions(); // ใช้ปุ่มเริ่มต้นถ้ายังไม่มี

            // --- ระบบต่างๆ
            GameObject systems = new GameObject("ShopSystems"); // กลุ่มระบบของร้าน
            ShopPointerInput pointer = systems.AddComponent<ShopPointerInput>(); // ระบบคลิกของในร้าน
            SetRefs(pointer, ("viewCamera", cam), ("config", uiConfig)); // ผูกกล้องและค่าตั้ง
            SetPointerTargets(pointer, // ตั้งของที่คลิกได้
                (ShopClickTarget.MapBoard, mapCollider, mapBoard != null ? mapBoard.transform : null), // กระดานแผนที่
                (ShopClickTarget.Bottle, bottleCollider, bottle != null ? bottle.transform : null), // ขวด
                (ShopClickTarget.AchievementBook, bookCollider, book.transform)); // สมุดความสำเร็จ
            ShopFlowController flow = systems.AddComponent<ShopFlowController>(); // ตัวคุมลำดับเหตุการณ์ในร้าน
            ShopDebugInput debugInput = systems.AddComponent<ShopDebugInput>(); // ปุ่มลัดดีบัก
            SetRefs(debugInput, ("session", session), ("flow", flow)); // ผูกค่าให้ดีบัก

            BuildUi(flow, pointer, customerController, bottle, catalog, roster, session, strings, uiConfig, audioSettings, sprites); // สร้าง UI ทั้งหมด

            EditorSceneManager.MarkSceneDirty(scene); // ทำเครื่องหมายว่าฉากเปลี่ยน
            EditorSceneManager.SaveScene(scene, ScenePath); // บันทึกฉาก
            AppendToBuildSettings(ScenePath); // ใส่ฉากใน Build Settings
            AssetDatabase.SaveAssets(); // บันทึก asset
            AssetDatabase.Refresh(); // รีเฟรชโปรเจกต์

            Debug.Log("[ShopSceneBuilder] Built " + ScenePath + " (counter top " + top.ToString("0.00") // แจ้งว่าสร้างเสร็จ
                      + " m, front z " + frontZ.ToString("0.00") + ", back z " + backZ.ToString("0.00") + ")."); // พร้อมขนาดเคาน์เตอร์
        }

        // ------------------------------------------------------------------ data assets

        private static T GetOrCreateAsset<T>(string path) where T : ScriptableObject // โหลดหรือสร้าง asset ข้อมูล
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path); // ลองโหลดก่อน
            if (asset != null) return asset; // มีแล้วใช้ของเดิม (เก็บค่าที่ปรับไว้)
            asset = ScriptableObject.CreateInstance<T>(); // สร้างใหม่
            AssetDatabase.CreateAsset(asset, path); // บันทึกเป็นไฟล์
            return asset; // คืนค่า
        }

        private static MapCatalog GetOrCreateMapCatalog() // โหลดหรือสร้างรายการแผนที่
        {
            string path = DataFolder + "/MapCatalog.asset"; // ที่เก็บรายการแผนที่
            MapCatalog catalog = AssetDatabase.LoadAssetAtPath<MapCatalog>(path); // ลองโหลด
            if (catalog == null) // ยังไม่มี
            {
                catalog = ScriptableObject.CreateInstance<MapCatalog>(); // สร้างใหม่
                catalog.maps = new MapEntry[Maps.Length]; // ช่องตามจำนวนแผนที่
                for (int i = 0; i < Maps.Length; i++) // ใส่ทีละแผนที่
                {
                    catalog.maps[i] = new MapEntry // ข้อมูลแผนที่หนึ่งอัน
                    {
                        id = Maps[i].Id, // รหัส
                        displayName = Maps[i].DisplayName, // ชื่อที่แสดง
                        sceneName = MapSceneName(Maps[i].DisplayName), // ชื่อฉากด่าน
                    };
                }
                catalog.minLoadingSeconds = 5f; // เวลาโหลดขั้นต่ำ
                AssetDatabase.CreateAsset(catalog, path); // บันทึกเป็นไฟล์
            }

            // ผูก Sprite ใหม่ทุกครั้งที่สร้าง จะได้ใช้รูปล่าสุดเสมอ
            foreach (MapEntry entry in catalog.maps) // วนทุกแผนที่ในรายการ
            {
                if (entry == null) continue; // ข้ามช่องว่าง
                foreach (MapSpec spec in Maps) // หาข้อมูลตั้งต้นที่ตรงกัน
                {
                    if (spec.Id != entry.id) continue; // ไม่ตรงก็ข้าม
                    if (entry.thumbnail == null || entry.thumbnail.name.StartsWith("Map_")) entry.thumbnail = LoadSprite(MapsFolder + "/" + spec.Thumbnail + ".png", Vector4.zero); // เปลี่ยนรูปตัดเก่าเป็นรูปวาด
                    if (entry.bottleSprite == null) entry.bottleSprite = LoadSprite(BottlesFolder + "/" + spec.Bottle + ".png", Vector4.zero); // ใส่รูปขวดถ้ายังไม่มี
                }
            }
            EditorUtility.SetDirty(catalog); // ทำเครื่องหมายว่าเปลี่ยน
            return catalog; // คืนรายการแผนที่
        }

        private static CustomerRoster GetOrCreateRoster() // โหลดหรือสร้างรายชื่อลูกค้า
        {
            var list = new List<CustomerData>(); // ข้อมูลลูกค้าทั้งหมด
            foreach (CustomerSpec spec in Customers) // วนทีละลูกค้า
            {
                string path = DataFolder + "/Customer_" + spec.Folder + ".asset"; // ที่เก็บข้อมูลลูกค้า
                CustomerData data = AssetDatabase.LoadAssetAtPath<CustomerData>(path); // ลองโหลด
                if (data == null) // ยังไม่มี
                {
                    data = ScriptableObject.CreateInstance<CustomerData>(); // สร้างใหม่
                    data.displayName = spec.Name; // ชื่อ
                    data.weatherWord = spec.Weather; // อากาศที่ต้องการ
                    data.correctMapId = spec.MapId; // แผนที่ที่ถูก
                    data.problemLine = spec.Problem; // ประโยคปัญหา
                    data.hintsVague = (string[])spec.Hints[0].Clone(); // คำใบ้คลุมเครือ
                    data.hintsNarrow = (string[])spec.Hints[1].Clone(); // คำใบ้แคบลง
                    data.hintsClear = (string[])spec.Hints[2].Clone(); // คำใบ้ชัดเจน
                    data.thankYouLine = spec.Thanks; // คำขอบคุณ
                    AssetDatabase.CreateAsset(data, path); // บันทึกเป็นไฟล์
                }
                if (data.prefab == null) // ยังไม่มีโมเดล
                {
                    data.prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CharactersFolder + spec.Folder + "/" + spec.Folder + ".prefab"); // โหลดโมเดลลูกค้า
                    if (data.prefab == null) Debug.LogWarning("[ShopSceneBuilder] Missing customer prefab for " + spec.Name); // เตือนถ้าไม่เจอ
                }
                EditorUtility.SetDirty(data); // ทำเครื่องหมายว่าเปลี่ยน
                list.Add(data); // เพิ่มเข้ารายการ
            }

            string rosterPath = DataFolder + "/CustomerRoster.asset"; // ที่เก็บรายชื่อลูกค้า
            CustomerRoster roster = AssetDatabase.LoadAssetAtPath<CustomerRoster>(rosterPath); // ลองโหลด
            if (roster == null) // ยังไม่มี
            {
                roster = ScriptableObject.CreateInstance<CustomerRoster>(); // สร้างใหม่
                roster.customers = list.ToArray(); // ใส่ลูกค้าทั้งหมด
                AssetDatabase.CreateAsset(roster, rosterPath); // บันทึกเป็นไฟล์
            }
            else if (roster.Count == 0) // มีแต่ว่าง
            {
                roster.customers = list.ToArray(); // ใส่ลูกค้าทั้งหมด
            }
            EditorUtility.SetDirty(roster); // ทำเครื่องหมายว่าเปลี่ยน
            return roster; // คืนรายชื่อ
        }

        // ------------------------------------------------------------------ image crops / sprites

        private static string ProjectRoot => Directory.GetParent(Application.dataPath).FullName; // โฟลเดอร์รากของโปรเจกต์

        private static void CropImage(string sourceRelative, string outFolder, CropRegion[] regions) // ตัดรูปเป็นชิ้นๆ
        {
            string full = Path.Combine(ProjectRoot, sourceRelative); // ที่อยู่เต็มของรูปต้นฉบับ
            if (!File.Exists(full)) // ไม่เจอรูป
            {
                Debug.LogWarning("[ShopSceneBuilder] Source image not found: " + full); // เตือน
                return; // เลิก
            }
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false); // เท็กซ์เจอร์ชั่วคราว
            if (!source.LoadImage(File.ReadAllBytes(full))) // อ่านรูปไม่ได้
            {
                Debug.LogWarning("[ShopSceneBuilder] Could not decode " + full); // เตือน
                Object.DestroyImmediate(source); // ทิ้งเท็กซ์เจอร์
                return; // เลิก
            }
            int width = source.width; // ความกว้างรูป
            int height = source.height; // ความสูงรูป

            foreach (CropRegion region in regions) // ตัดทีละช่อง
            {
                int x0 = Mathf.Clamp(Mathf.RoundToInt(region.X0 * width), 0, width - 1); // ขอบซ้าย
                int x1 = Mathf.Clamp(Mathf.RoundToInt(region.X1 * width), x0 + 1, width); // ขอบขวา
                int top0 = Mathf.Clamp(Mathf.RoundToInt(region.Y0 * height), 0, height - 1); // ขอบบน
                int top1 = Mathf.Clamp(Mathf.RoundToInt(region.Y1 * height), top0 + 1, height); // ขอบล่าง
                int w = x1 - x0; // ความกว้างชิ้น
                int h = top1 - top0; // ความสูงชิ้น
                int yFromBottom = height - top1; // Texture2D นับแถวจากล่าง

                var crop = new Texture2D(w, h, TextureFormat.RGBA32, false); // เท็กซ์เจอร์ของชิ้นที่ตัด
                crop.SetPixels(source.GetPixels(x0, yFromBottom, w, h)); // คัดลอกพิกเซล
                crop.Apply(); // ยืนยันพิกเซล
                string assetPath = outFolder + "/" + region.Name + ".png"; // ที่เก็บไฟล์ชิ้นนี้
                File.WriteAllBytes(Path.Combine(ProjectRoot, assetPath), crop.EncodeToPNG()); // เขียนเป็น PNG
                Object.DestroyImmediate(crop); // ทิ้งเท็กซ์เจอร์ชั่วคราว

                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate); // นำเข้าไฟล์ใหม่
                ConfigureSprite(assetPath, Vector4.zero); // ตั้งเป็น Sprite
            }
            Object.DestroyImmediate(source); // ทิ้งรูปต้นฉบับในหน่วยความจำ
        }

        private static void ConfigureSprite(string path, Vector4 border) // ตั้งค่านำเข้าเป็น Sprite
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter; // ตัวนำเข้ารูป
            if (importer == null) return; // ไม่ใช่รูปก็เลิก

            bool changed = false; // มีค่าเปลี่ยนไหม
            if (importer.textureType != TextureImporterType.Sprite) { importer.textureType = TextureImporterType.Sprite; changed = true; } // เป็น Sprite
            if (importer.spriteImportMode != SpriteImportMode.Single) { importer.spriteImportMode = SpriteImportMode.Single; changed = true; } // Sprite เดี่ยว
            if (importer.mipmapEnabled) { importer.mipmapEnabled = false; changed = true; } // ปิด mipmap
            if (!importer.alphaIsTransparency) { importer.alphaIsTransparency = true; changed = true; } // ใช้ alpha เป็นความโปร่งใส
            if (importer.spriteBorder != border) { importer.spriteBorder = border; changed = true; } // ขอบ 9-slice

            var settings = new TextureImporterSettings(); // ค่าตั้งละเอียด
            importer.ReadTextureSettings(settings); // อ่านค่าปัจจุบัน
            if (settings.spriteMeshType != SpriteMeshType.FullRect) // ยังไม่ใช่สี่เหลี่ยมเต็ม
            {
                settings.spriteMeshType = SpriteMeshType.FullRect; // จำเป็นสำหรับ 9-slice
                importer.SetTextureSettings(settings); // ใช้ค่าใหม่
                changed = true; // มีการเปลี่ยน
            }
            if (changed) importer.SaveAndReimport(); // นำเข้าใหม่เมื่อมีค่าเปลี่ยน
        }

        private static Sprite LoadSprite(string path, Vector4 border) // โหลด Sprite
        {
            if (!path.StartsWith("Assets/Art/UI/")) ConfigureSprite(path, border); // ชีต UI ใช้ขอบจาก UiSheetImporter อยู่แล้ว
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path); // โหลด Sprite
            if (sprite == null) Debug.LogWarning("[ShopSceneBuilder] Sprite not found: " + path); // เตือนถ้าไม่เจอ
            return sprite; // คืนค่า
        }

        private static UiSprites LoadUiSprites() => new UiSprites // โหลด Sprite ของ UI ทั้งชุด
        {
            WoodPanel = LoadSprite(WoodPanelPath, new Vector4(48f, 48f, 48f, 48f)), // แผ่นป้ายใหญ่
            DialogFrame = LoadSprite(DialogFramePath, Vector4.zero), // กรอบข้อความ
            Header = LoadSprite(HeaderPath, Vector4.zero), // ริบบิ้นหัวข้อ
            Label = LoadSprite(LabelPath, Vector4.zero), // ป้ายแคปซูล
            RoundWood = LoadSprite(RoundWoodPath, Vector4.zero), // ปุ่มไม้กลม
            Knob = LoadSprite(KnobPath, Vector4.zero), // ปุ่มสไลเดอร์
            ButtonBlue = LoadSprite(ButtonBluePath, new Vector4(50f, 50f, 50f, 50f)), // ปุ่มเขียว
            ButtonWood = LoadSprite(ButtonWoodPath, new Vector4(50f, 50f, 50f, 50f)), // ปุ่มไม้
            Book = LoadSprite(BookPath, Vector4.zero), // สมุด
            BarBackground = LoadSprite(BarBackgroundPath, new Vector4(32f, 0f, 32f, 0f)), // พื้นหลังแถบ
            BarFill = LoadSprite(BarFillPath, new Vector4(32f, 0f, 32f, 0f)), // ไส้แถบ
            Arrow = LoadSprite(ArrowPath, Vector4.zero), // ลูกศร
            IconMenu = LoadSprite(IconMenuPath, Vector4.zero), // ไอคอนเมนู
            IconClose = LoadSprite(IconClosePath, Vector4.zero), // ไอคอนปิด
            IconLock = LoadSprite(IconLockPath, Vector4.zero), // ไอคอนล็อก
            IconTrophy = LoadSprite(IconTrophyPath, Vector4.zero), // ไอคอนถ้วย
        };

        // ------------------------------------------------------------------ world

        private static void SetupLighting() // ตั้งแสงของฉาก
        {
            RenderSettings.ambientMode = AmbientMode.Flat; // แสงรอบข้างสีเดียว
            RenderSettings.ambientLight = new Color(0.64f, 0.57f, 0.50f); // สีแสงรอบข้าง
            RenderSettings.fog = true; // เปิดหมอก
            RenderSettings.fogMode = FogMode.Linear; // หมอกแบบเส้นตรง
            RenderSettings.fogColor = SkyColor; // สีหมอกเท่าท้องฟ้า
            RenderSettings.fogStartDistance = 25f; // หมอกเริ่มที่ระยะนี้
            RenderSettings.fogEndDistance = 90f; // หมอกทึบสุดที่ระยะนี้

            // แดดอุ่นจากด้านหลังผู้เล่น ให้หน้าลูกค้าสว่าง
            GameObject sunGo = new GameObject("Sun"); // วัตถุดวงอาทิตย์
            Light sun = sunGo.AddComponent<Light>(); // เพิ่มแสง
            sun.type = LightType.Directional; // แสงทิศทาง
            sun.color = new Color(1f, 0.9f, 0.75f); // สีแดดอุ่น
            sun.intensity = 1.3f; // ความแรง
            sun.shadows = LightShadows.Soft; // เงานุ่ม
            sunGo.transform.rotation = Quaternion.Euler(35f, 20f, 0f); // ทิศของแดด

            CreatePointLight("LanternLight_L", new Vector3(-1.5f, 2.1f, 0.4f)); // ตะเกียงซ้ายในร้าน
            CreatePointLight("LanternLight_R", new Vector3(1.5f, 2.1f, 0.4f)); // ตะเกียงขวาในร้าน
        }

        private static void CreatePointLight(string name, Vector3 position) // สร้างไฟตะเกียง
        {
            GameObject go = new GameObject(name); // วัตถุไฟ
            go.transform.position = position; // ตำแหน่ง
            Light light = go.AddComponent<Light>(); // เพิ่มแสง
            light.type = LightType.Point; // แสงจุด
            light.color = LanternColor; // สีตะเกียง
            light.intensity = 2f; // ความแรง
            light.range = 4.5f; // ระยะส่อง
            light.shadows = LightShadows.None; // ไม่มีเงา
        }

        /// <summary>Placeholder shop building: floor, walls, ceiling, front posts, header beam, striped awning, street.</summary>
        private static void BuildShell(Transform parent, float frontZ, float backZ) // สร้างตัวร้านชั่วคราว
        {
            Material floor = GetOrCreateMaterial("Shop_Floor", FloorColor); // วัสดุพื้น
            Material wall = GetOrCreateMaterial("Shop_Wall", WallColor); // วัสดุผนัง
            Material beam = GetOrCreateMaterial("Shop_Beam", BeamColor); // วัสดุคาน
            Material blue = GetOrCreateMaterial("Shop_AwningBlue", AwningBlue); // วัสดุกันสาดน้ำเงิน
            Material white = GetOrCreateMaterial("Shop_AwningWhite", AwningWhite); // วัสดุกันสาดขาว
            Material street = GetOrCreateMaterial("Shop_Street", StreetColor); // วัสดุถนน

            GameObject shell = new GameObject("ShopShell_Placeholder"); // กลุ่มตัวร้าน
            shell.transform.SetParent(parent, false); // ใส่ใน World
            Transform t = shell.transform; // ชื่อย่อ

            float shopFront = frontZ + 0.25f; // ด้านหน้าร้าน
            float shopBack = backZ - 1.9f; // ด้านหลังร้าน
            float depth = shopFront - shopBack; // ความลึกร้าน
            float midZ = (shopFront + shopBack) * 0.5f; // กึ่งกลางความลึก
            const float halfWidth = 2.2f; // ครึ่งความกว้างร้าน
            const float height = 2.8f; // ความสูงร้าน

            Box("Floor", t, new Vector3(0f, -0.05f, midZ), new Vector3(halfWidth * 2f, 0.1f, depth), floor); // พื้น
            Box("BackWall", t, new Vector3(0f, height * 0.5f, shopBack), new Vector3(halfWidth * 2f, height, 0.15f), wall); // ผนังหลัง
            Box("SideWall_L", t, new Vector3(-halfWidth, height * 0.5f, midZ), new Vector3(0.15f, height, depth), wall); // ผนังซ้าย
            Box("SideWall_R", t, new Vector3(halfWidth, height * 0.5f, midZ), new Vector3(0.15f, height, depth), wall); // ผนังขวา
            Box("Ceiling", t, new Vector3(0f, height, midZ), new Vector3(halfWidth * 2f, 0.1f, depth), beam); // เพดาน
            Box("FrontPost_L", t, new Vector3(-halfWidth + 0.15f, height * 0.5f, shopFront), new Vector3(0.25f, height, 0.25f), beam); // เสาหน้าซ้าย
            Box("FrontPost_R", t, new Vector3(halfWidth - 0.15f, height * 0.5f, shopFront), new Vector3(0.25f, height, 0.25f), beam); // เสาหน้าขวา
            Box("HeaderBeam", t, new Vector3(0f, height - 0.15f, shopFront), new Vector3(halfWidth * 2f, 0.3f, 0.3f), beam); // คานหน้าร้าน

            // กันสาดลายน้ำเงินขาวเอียงลงหาถนน กว้างถึงขอบจอและยกสูงไม่บังถนน
            const int stripes = 12; // จำนวนแถบ
            const float awningHalfWidth = 4.1f; // ครึ่งความกว้างกันสาด
            const float awningLift = 0.2f; // ยกกันสาดขึ้น
            float stripeWidth = awningHalfWidth * 2f / stripes; // ความกว้างแต่ละแถบ
            const float awningLength = 1.3f; // ความยาวกันสาด
            const float awningDrop = 0.5f; // ระยะที่เอียงลง
            float pitch = Mathf.Atan2(awningDrop, awningLength) * Mathf.Rad2Deg; // มุมเอียง
            Vector3 awningCentre = new Vector3(0f, height - 0.3f - awningDrop * 0.5f + awningLift, shopFront + awningLength * 0.5f); // จุดกลางกันสาด
            for (int i = 0; i < stripes; i++) // สร้างทีละแถบ
            {
                float x = -awningHalfWidth + stripeWidth * (i + 0.5f); // ตำแหน่ง X ของแถบ
                GameObject stripe = Box("AwningStripe_" + i, t, new Vector3(x, awningCentre.y, awningCentre.z), // แถบกันสาด
                    new Vector3(stripeWidth, 0.04f, Mathf.Sqrt(awningLength * awningLength + awningDrop * awningDrop)), // ขนาดตามความยาวเอียง
                    i % 2 == 0 ? blue : white); // สลับสีน้ำเงินขาว
                stripe.transform.rotation = Quaternion.Euler(pitch, 0f, 0f); // เอียงลง
            }

            // ถนน: ใช้ลายหินปูทุก 4 ม. ถ้ามีไฟล์ ไม่งั้นใช้สีเรียบ
            Texture2D cobble = AssetDatabase.LoadAssetAtPath<Texture2D>(CobblestonePath); // โหลดลายหินปู
            if (cobble != null) // มีลายหิน
            {
                street = GetOrCreateMaterial("Shop_Cobblestone", Color.white); // วัสดุหินปู
                street.SetTexture("_BaseMap", cobble); // ใส่ลาย
                street.SetTextureScale("_BaseMap", new Vector2(60f / CobbleTileMetres, 40f / CobbleTileMetres)); // ให้ลายซ้ำตามขนาดถนน
                EditorUtility.SetDirty(street); // ทำเครื่องหมายว่าเปลี่ยน
            }
            Box("Street", t, new Vector3(0f, -0.06f, shopFront + 20f), new Vector3(60f, 0.1f, 40f), street); // พื้นถนน
        }

        private const string CobblestonePath = "Assets/Art/Shop/ShopPaving.png"; // ลายหินปูลานเมือง (Meshy)
        /// <summary>One cobblestone texture repeat on the street, metres.</summary>
        private const float CobbleTileMetres = 4f; // ลายซ้ำทุก 4 เมตร

        private static GameObject Cube(string name, Transform parent, Vector3 size, Material material) // สร้างกล่องไม่มี collider
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube); // สร้างลูกบาศก์
            go.name = name; // ตั้งชื่อ
            Object.DestroyImmediate(go.GetComponent<Collider>()); // เอา collider ออก
            go.transform.SetParent(parent, false); // ใส่ใต้พ่อ
            go.transform.localScale = size; // ขนาด
            go.GetComponent<MeshRenderer>().sharedMaterial = material; // ใส่วัสดุ
            return go; // คืนค่า
        }

        private static GameObject Box(string name, Transform parent, Vector3 position, Vector3 size, Material material) // กล่องของตัวร้าน (ไม่ทอดเงา)
        {
            GameObject go = Cube(name, parent, size, material); // สร้างกล่อง
            go.transform.position = position; // ตำแหน่งในโลก
            MeshRenderer renderer = go.GetComponent<MeshRenderer>(); // ตัววาด
            renderer.shadowCastingMode = ShadowCastingMode.Off; // ไม่ทอดเงา
            renderer.receiveShadows = true; // รับเงาได้
            return go; // คืนค่า
        }

        private static void BuildNature(Transform parent) // วางต้นไม้ KayKit
        {
            GameObject root = new GameObject("Nature"); // กลุ่มต้นไม้
            root.transform.SetParent(parent, false); // ใส่ใน World
            Material kaykit = GetOrCreateKayKitMaterial(); // วัสดุ KayKit

            foreach (DressingSpec spec in Nature) // วางทีละต้น
            {
                GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(KayKitFolder + spec.File + ".fbx"); // โหลดโมเดล
                if (model == null) // ไม่เจอโมเดล
                {
                    Debug.LogWarning("[ShopSceneBuilder] KayKit model not found: " + spec.File); // เตือน
                    continue; // ข้าม
                }
                var go = (GameObject)PrefabUtility.InstantiatePrefab(model); // วางโมเดล
                go.transform.SetParent(root.transform, false); // ใส่ในกลุ่ม
                go.transform.SetPositionAndRotation(new Vector3(spec.X, 0f, spec.Z), Quaternion.Euler(0f, spec.Yaw, 0f)); // ตำแหน่งและมุม
                if (kaykit == null) continue; // ไม่มีวัสดุใหม่ ใช้ของเดิม
                foreach (Renderer r in go.GetComponentsInChildren<Renderer>()) // วนทุกตัววาด
                {
                    var mats = new Material[r.sharedMaterials.Length]; // วัสดุชุดใหม่
                    for (int i = 0; i < mats.Length; i++) mats[i] = kaykit; // ใช้วัสดุ KayKit ทุกช่อง
                    r.sharedMaterials = mats; // ใส่วัสดุ
                }
            }
        }

        private static Material GetOrCreateKayKitMaterial() // วัสดุลายของ KayKit
        {
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(KayKitFolder + "forest_texture.png"); // โหลดลาย
            if (texture == null) return null; // ไม่มีลาย ใช้วัสดุเดิมของ FBX
            Material mat = GetOrCreateMaterial("Shop_KayKitNature", Color.white); // วัสดุสีขาว
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", texture); // ใส่ลาย
            EditorUtility.SetDirty(mat); // ทำเครื่องหมายว่าเปลี่ยน
            return mat; // คืนค่า
        }

        /// <summary>
        /// The storybook town across the square, seen over the counter: a fountain, lamps, flower barrels and market
        /// stalls near the shop, blue-roofed houses round the square and castle towers behind (missing models are skipped).
        /// </summary>
        private static void BuildTown(Transform parent) // วางเมืองนิทาน
        {
            TownDressing.Piece[] pieces = // ชิ้นส่วนเมือง
            {
                new TownDressing.Piece("Fountain", 0.5f, 0f, 19f, 180f, 3.8f), // น้ำพุกลางลาน
                new TownDressing.Piece("StreetLamp", -3.4f, 0f, 10.5f, 200f, 3.4f), // เสาไฟ
                new TownDressing.Piece("StreetLamp", 3.6f, 0f, 11f, 160f, 3.4f), // เสาไฟ
                new TownDressing.Piece("FlowerBarrel", -2.3f, 0f, 9.5f, 0f, 0.9f), // ถังดอกไม้
                new TownDressing.Piece("FlowerBarrel", 2.6f, 0f, 10f, 60f, 0.9f), // ถังดอกไม้
                new TownDressing.Piece("MarketStall", -5.6f, 0f, 14f, 155f, 2.8f), // แผงตลาด
                new TownDressing.Piece("MarketStall", 6f, 0f, 14.5f, 205f, 2.8f), // แผงตลาด
                new TownDressing.Piece("FlowerBarrel", -4.2f, 0f, 15.5f, 30f, 0.9f), // ถังดอกไม้
                new TownDressing.Piece("FlowerBarrel", 4.6f, 0f, 16f, 200f, 0.9f), // ถังดอกไม้
                new TownDressing.Piece("StreetLamp", -8.5f, 0f, 18f, 170f, 3.6f), // เสาไฟ
                new TownDressing.Piece("StreetLamp", 9f, 0f, 18.5f, 190f, 3.6f), // เสาไฟ
                new TownDressing.Piece("TownHouseA", -19f, 0f, 24f, 165f, 9f), // บ้าน
                new TownDressing.Piece("TownHouseB", -9.5f, 0f, 27f, 180f, 12f), // บ้าน
                new TownDressing.Piece("TownHouseA", 1f, 0f, 29f, 180f, 9.5f), // บ้าน
                new TownDressing.Piece("TownHouseB", 11f, 0f, 26.5f, 185f, 12.5f), // บ้าน
                new TownDressing.Piece("TownHouseA", 20f, 0f, 23f, 200f, 9f), // บ้าน
                new TownDressing.Piece("TownHouseB", -21f, 0f, 11f, 100f, 11f), // บ้าน
                new TownDressing.Piece("TownHouseA", 21.5f, 0f, 12f, 260f, 9f), // บ้าน
                new TownDressing.Piece("CastleTower", -13f, 0f, 44f, 180f, 24f), // หอคอยปราสาท
                new TownDressing.Piece("CastleTower", 15f, 0f, 48f, 180f, 28f), // หอคอยปราสาท
                new TownDressing.Piece("CastleTower", 2f, 0f, 60f, 180f, 34f), // หอคอยปราสาท
            };
            TownDressing.Place(parent, "Town", pieces); // วางทั้งหมดใต้กลุ่ม Town
        }

        /// <summary>The Achievement book on the counter (the user kept this stand-in): blue cover, cream pages, gold star.</summary>
        private static GameObject BuildBookStandIn(Transform parent, Vector3 position, float yaw) // สร้างสมุดความสำเร็จ
        {
            Material cover = GetOrCreateMaterial("Shop_BookCover", BookCoverColor); // วัสดุปก
            Material pages = GetOrCreateMaterial("Shop_BookPages", BookPageColor); // วัสดุหน้ากระดาษ
            Material gold = GetOrCreateMaterial("Shop_Gold", GoldColor); // วัสดุทอง

            GameObject book = new GameObject("AchievementBook_Placeholder"); // วัตถุสมุด
            book.transform.SetParent(parent, false); // ใส่ในกลุ่มของบนเคาน์เตอร์
            book.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f)); // ตำแหน่งและมุม

            BookPart("BackCover", book.transform, new Vector3(0f, 0.006f, 0f), new Vector3(0.26f, 0.012f, 0.2f), cover); // ปกหลัง
            BookPart("Pages", book.transform, new Vector3(0.004f, 0.027f, 0f), new Vector3(0.25f, 0.03f, 0.19f), pages); // หน้ากระดาษ
            BookPart("FrontCover", book.transform, new Vector3(0f, 0.048f, 0f), new Vector3(0.26f, 0.012f, 0.2f), cover); // ปกหน้า
            GameObject star = BookPart("Star", book.transform, new Vector3(0f, 0.056f, 0f), new Vector3(0.05f, 0.004f, 0.05f), gold); // ดาวทอง
            star.transform.localRotation = Quaternion.Euler(0f, 45f, 0f); // หมุนดาว 45 องศา

            BoxCollider box = book.AddComponent<BoxCollider>(); // กล่องคลิก
            box.center = new Vector3(0f, 0.04f, 0f); // จุดกลางกล่อง
            box.size = new Vector3(0.32f, 0.1f, 0.26f); // ใหญ่กว่าสมุดนิดหน่อยให้แตะง่าย
            return book; // คืนสมุด
        }

        private static GameObject BookPart(string name, Transform parent, Vector3 localPosition, Vector3 size, Material material) // ชิ้นส่วนของสมุด
        {
            GameObject go = Cube(name, parent, size, material); // สร้างกล่อง
            go.transform.localPosition = localPosition; // ตำแหน่งในสมุด
            return go; // คืนค่า
        }

        private static GameObject PlacePrefab(string path, Vector3 position, float yaw, Transform parent) // วาง prefab
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path); // โหลด prefab
            if (prefab == null) // ไม่เจอ
            {
                Debug.LogWarning("[ShopSceneBuilder] Prefab not found: " + path); // เตือน
                return null; // คืนว่าง
            }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab); // วางลงฉาก
            go.transform.SetParent(parent, false); // ใส่ใต้พ่อ
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f)); // ตำแหน่งและมุม
            return go; // คืนค่า
        }

        private static Bounds WorldBounds(GameObject go) // กรอบรวมของทุกตัววาด
        {
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true); // หาตัววาดทั้งหมด
            if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.one * 0.2f); // ไม่มีก็ใช้กล่องเล็ก
            Bounds bounds = renderers[0].bounds; // เริ่มจากตัวแรก
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds); // รวมตัวที่เหลือ
            return bounds; // คืนกรอบ
        }

        /// <summary>Adds a BoxCollider on the root that wraps all child renderers, scaled by <paramref name="padding"/>.</summary>
        private static BoxCollider AddFittedCollider(GameObject go, float padding) // ใส่ collider ครอบพอดี
        {
            Quaternion rotation = go.transform.rotation; // จำมุมเดิม
            go.transform.rotation = Quaternion.identity; // วัดแบบไม่หมุน
            Bounds bounds = WorldBounds(go); // วัดกรอบ
            go.transform.rotation = rotation; // คืนมุมเดิม

            Vector3 scale = go.transform.lossyScale; // สเกลจริง
            BoxCollider box = go.AddComponent<BoxCollider>(); // เพิ่ม collider
            Vector3 offset = bounds.center - go.transform.position; // ระยะจากจุดหมุนถึงกลางกรอบ
            box.center = new Vector3(offset.x / scale.x, offset.y / scale.y, offset.z / scale.z); // จุดกลางในหน่วยของวัตถุ
            Vector3 size = bounds.size * padding; // ขนาดรวมระยะเผื่อ
            box.size = new Vector3(size.x / scale.x, size.y / scale.y, size.z / scale.z); // ขนาดในหน่วยของวัตถุ
            return box; // คืนค่า
        }

        private static Transform CreatePoint(string name, Transform parent, Vector3 position) // สร้างจุดอ้างอิง
        {
            GameObject go = new GameObject(name); // วัตถุว่าง
            go.transform.SetParent(parent, false); // ใส่ใต้พ่อ
            go.transform.position = position; // ตำแหน่ง
            return go.transform; // คืนตำแหน่ง
        }

        // ------------------------------------------------------------------ UI

        private static void BuildUi(ShopFlowController flow, ShopPointerInput pointer, CustomerController customers, GameObject bottle, // สร้าง UI ทั้งหมดของร้าน
            MapCatalog catalog, CustomerRoster roster, ShopSession session, ShopStrings strings, ShopUiConfig uiConfig, // ข้อมูลที่ต้องผูก
            ShopAudioSettings audioSettings, UiSprites sprites) // ค่าตั้งเสียงและ Sprite
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); // ฟอนต์พื้นฐาน

            GameObject canvasGo = new GameObject("ShopCanvas", typeof(RectTransform)); // วัตถุ Canvas
            Canvas canvas = canvasGo.AddComponent<Canvas>(); // เพิ่ม Canvas
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; // วาดทับหน้าจอ
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>(); // ตัวปรับขนาดตามจอ
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; // ปรับตามขนาดจอ
            scaler.referenceResolution = new Vector2(1920f, 1080f); // ความละเอียดอ้างอิง
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; // เทียบกว้างหรือสูง
            scaler.matchWidthOrHeight = 0.5f; // เทียบครึ่งๆ
            canvasGo.AddComponent<GraphicRaycaster>(); // รับการคลิก UI
            Transform c = canvasGo.transform; // ชื่อย่อของ Canvas

            // --- ข้อความแนะนำ (กลางบน)
            Text prompt = CreateText("Prompt", c, font, strings.idlePrompt, 40, TextAnchor.MiddleCenter, Color.white); // ข้อความแนะนำ
            prompt.rectTransform.anchorMin = prompt.rectTransform.anchorMax = new Vector2(0.5f, 1f); // ยึดกลางบน
            prompt.rectTransform.pivot = new Vector2(0.5f, 1f); // จุดหมุนกลางบน
            prompt.rectTransform.anchoredPosition = new Vector2(0f, -48f); // เลื่อนลงจากขอบบน
            prompt.rectTransform.sizeDelta = new Vector2(1300f, 70f); // ขนาดกล่อง
            prompt.fontStyle = FontStyle.Bold; // ตัวหนา
            prompt.gameObject.AddComponent<Outline>().effectColor = new Color(0.2f, 0.12f, 0.06f, 0.9f); // ขอบตัวอักษรสีเข้ม
            prompt.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- กล่องข้อความ (ล่าง)
            RectTransform dialogRt = CreateRect("DialogBox", c); // กล่องข้อความ
            dialogRt.anchorMin = dialogRt.anchorMax = new Vector2(0.5f, 0f); // ยึดกลางล่าง
            dialogRt.pivot = new Vector2(0.5f, 0f); // จุดหมุนกลางล่าง
            dialogRt.anchoredPosition = new Vector2(0f, 24f); // ยกจากขอบล่าง
            dialogRt.sizeDelta = new Vector2(1560f, 240f); // ขนาดกล่อง
            AddImage(dialogRt, sprites.DialogFrame != null ? sprites.DialogFrame : sprites.WoodPanel, Color.white, true, true); // กรอบกล่อง (สำรองเป็นแผ่นไม้)
            Text dialogText = CreateText("Body", dialogRt, font, "", 42, TextAnchor.UpperLeft, DarkBrownText); // ตัวข้อความ
            Stretch(dialogText.rectTransform); // ยืดเต็มกล่อง
            dialogText.rectTransform.offsetMin = new Vector2(64f, 36f); // เว้นขอบซ้ายล่าง
            dialogText.rectTransform.offsetMax = new Vector2(-64f, -36f); // เว้นขอบขวาบน
            dialogText.horizontalOverflow = HorizontalWrapMode.Wrap; // ตัดบรรทัดอัตโนมัติ
            dialogText.supportRichText = true; // รองรับ rich text
            RectTransform arrow = CreateRect("ContinueArrow", dialogRt); // ลูกศรไปต่อ
            arrow.anchorMin = arrow.anchorMax = new Vector2(1f, 0f); // ยึดมุมขวาล่าง
            arrow.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            arrow.anchoredPosition = new Vector2(-56f, 36f); // ตำแหน่งลูกศร
            arrow.sizeDelta = new Vector2(64f, 40f); // ขนาดลูกศร
            AddImage(arrow, sprites.Arrow, Color.white, false, false); // รูปลูกศร
            DialogBox dialog = dialogRt.gameObject.AddComponent<DialogBox>(); // ตัวควบคุมกล่องข้อความ
            SetRefs(dialog, ("config", uiConfig), ("strings", strings), ("root", dialogRt.gameObject), // ผูกค่ากล่องข้อความ
                ("bodyText", dialogText), ("continueIndicator", arrow.gameObject)); // ข้อความและลูกศร
            dialogRt.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- หน้าจบวัน
            RectTransform endRoot = CreateOverlay("EndOfDayPanel", c, 0.55f); // ฉากหลังมืดของหน้าจบวัน
            RectTransform endCard = CreateCard("Card", endRoot, sprites.WoodPanel, new Vector2(0f, 0f), new Vector2(900f, 380f)); // การ์ดไม้
            Text endTitle = CreateText("Title", endCard, font, strings.endOfDayTitle, 80, TextAnchor.MiddleCenter, DarkBrownText); // หัวข้อ
            PlaceCentered(endTitle.rectTransform, new Vector2(0f, 70f), new Vector2(820f, 110f)); // ตำแหน่งหัวข้อ
            endTitle.fontStyle = FontStyle.Bold; // ตัวหนา
            Text endBody = CreateText("Body", endCard, font, strings.endOfDayBody, 44, TextAnchor.MiddleCenter, DarkBrownText); // เนื้อความ
            PlaceCentered(endBody.rectTransform, new Vector2(0f, -60f), new Vector2(820f, 90f)); // ตำแหน่งเนื้อความ
            endRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- หน้าเลือกแผนที่
            RectTransform mapHost = CreateRect("MapSelect", c); // ที่อยู่ของหน้าเลือกแผนที่
            Stretch(mapHost); // ยืดเต็มจอ
            MapSelectPanel mapPanel = mapHost.gameObject.AddComponent<MapSelectPanel>(); // ตัวควบคุมหน้าเลือกแผนที่
            RectTransform mapRoot = CreateOverlay("MapPanelRoot", mapHost, 0.7f); // ฉากหลังมืด
            RectTransform mapCard = CreateCard("Card", mapRoot, sprites.WoodPanel, new Vector2(0f, -10f), new Vector2(1360f, 960f)); // การ์ดใหญ่
            // แผนที่สี่อันวาดบนกระดาษแผ่นเดียว ปุ่มเป็นพื้นที่ใสวางทับรูป
            Sprite boardArt = LoadSprite(MapsFolder + "/MapSelectBoard.png", Vector4.zero); // รูปกระดานแผนที่
            if (boardArt != null) // มีรูปกระดาน
            {
                RectTransform artRt = CreateRect("BoardArt", mapCard); // รูปกระดาน
                PlaceCentered(artRt, MapBoardArtCentre, MapBoardArtSize); // ตำแหน่งและขนาด
                AddImage(artRt, boardArt, Color.white, false, true).raycastTarget = false; // ไม่รับคลิก
            }
            RectTransform mapHeader = CreateRect("Header", mapCard); // ริบบิ้นหัวข้อ
            PlaceCentered(mapHeader, new Vector2(0f, 450f), SuctionStageBuilder.HeaderSize); // ตำแหน่งริบบิ้น
            AddImage(mapHeader, sprites.Header, Color.white, false, false); // รูปริบบิ้น
            // ตัวขาวขอบเข้มบนหน้าแบนของริบบิ้น ชื่อยาวจะย่อให้พอดี
            Text mapTitle = CreateText("Title", mapHeader, font, strings.mapPanelTitle, 50, TextAnchor.MiddleCenter, Color.white); // หัวข้อ
            Stretch(mapTitle.rectTransform); // ยืดเต็มริบบิ้น
            SuctionStageBuilder.PlaceOnHeaderFace(mapTitle.rectTransform); // วางบนหน้าแบนของริบบิ้น
            mapTitle.fontStyle = FontStyle.Bold; // ตัวหนา
            mapTitle.resizeTextForBestFit = true; // ย่อขยายให้พอดี
            mapTitle.resizeTextMinSize = 28; // ขนาดเล็กสุด
            mapTitle.resizeTextMaxSize = 50; // ขนาดใหญ่สุด
            Outline mapTitleOutline = mapTitle.gameObject.AddComponent<Outline>(); // ขอบตัวอักษร
            mapTitleOutline.effectColor = new Color(0.2f, 0.12f, 0.06f, 0.9f); // สีขอบ
            mapTitleOutline.effectDistance = new Vector2(3f, -3f); // ความหนาขอบ

            var mapButtons = new Object[Maps.Length]; // ปุ่มแผนที่
            var mapImages = new Object[Maps.Length]; // รูปแผนที่
            var mapLabels = new Object[Maps.Length]; // ป้ายชื่อแผนที่
            for (int i = 0; i < Maps.Length; i++) // สร้างทีละแผนที่
            {
                MapSpec spec = Maps[i]; // ข้อมูลแผนที่
                MapEntry entry = catalog.Count > i ? catalog.maps[i] : null; // ข้อมูลในรายการ (ถ้ามี)
                RectTransform buttonRt = CreateRect("Map_" + spec.DisplayName, mapCard); // พื้นที่ปุ่ม
                Rect painted = boardArt != null ? PaintedMapRect(spec.Id) : new Rect(spec.GridPosition + MapPictureNudge, MapPictureSize); // กรอบของปุ่ม
                PlaceCentered(buttonRt, painted.position, painted.size); // วางปุ่ม
                // บนรูปกระดานให้รูปใส (เห็นภาพวาด) ถ้าไม่มีรูปกระดานจึงโชว์รูปย่อ
                Image picture = AddImage(buttonRt, entry != null ? entry.thumbnail : null, boardArt != null ? new Color(1f, 1f, 1f, 0f) : Color.white, false, true); // รูปของปุ่ม
                Button button = buttonRt.gameObject.AddComponent<Button>(); // ปุ่ม
                button.targetGraphic = picture; // รูปที่เปลี่ยนสีตอนกด
                ColorBlock colors = button.colors; // ชุดสีของปุ่ม
                colors.highlightedColor = new Color(1f, 0.95f, 0.8f); // สีตอนชี้
                colors.pressedColor = new Color(0.85f, 0.8f, 0.7f); // สีตอนกด
                colors.selectedColor = Color.white; // สีตอนเลือก
                button.colors = colors; // ใช้ชุดสี

                RectTransform labelRt = CreateRect("Label", buttonRt); // ป้ายชื่อ
                PlaceCentered(labelRt, new Vector2(0f, -painted.height * 0.5f + 52f), new Vector2(330f, 84f)); // ใกล้ขอบล่างของภาพ
                AddImage(labelRt, sprites.Label, Color.white, false, false); // รูปแคปซูลไม้
                Text label = CreateText("Text", labelRt, font, spec.DisplayName, 44, TextAnchor.MiddleCenter, DarkBrownText); // ชื่อแผนที่
                Stretch(label.rectTransform); // ยืดเต็มป้าย
                label.rectTransform.offsetMin = new Vector2(36f, 6f); // อยู่ในแคปซูล ไม่ชนหมุด
                label.rectTransform.offsetMax = new Vector2(-36f, -6f); // เว้นขอบขวาบน
                label.fontStyle = FontStyle.Bold; // ตัวหนา
                label.resizeTextForBestFit = true; // ย่อขยายให้พอดี
                label.resizeTextMinSize = 26; // ขนาดเล็กสุด
                label.resizeTextMaxSize = 44; // ขนาดใหญ่สุด

                mapButtons[i] = button; // เก็บปุ่ม
                mapImages[i] = picture; // เก็บรูป
                mapLabels[i] = label; // เก็บป้าย
            }
            Button mapClose = CreateIconButton("CloseButton", mapCard, sprites.IconClose, new Vector2(640f, 440f), new Vector2(110f, 110f)); // ปุ่มปิด
            SetRefs(mapPanel, ("catalog", catalog), ("strings", strings), ("root", mapRoot.gameObject), // ผูกค่าหน้าเลือกแผนที่
                ("titleText", mapTitle), ("closeButton", mapClose)); // หัวข้อและปุ่มปิด
            SetRefArray(mapPanel, "mapButtons", mapButtons); // ผูกปุ่ม
            SetRefArray(mapPanel, "mapImages", mapImages); // ผูกรูป
            SetRefArray(mapPanel, "mapLabels", mapLabels); // ผูกป้าย
            mapRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- สมุดความสำเร็จ
            RectTransform bookHost = CreateRect("AchievementBook", c); // ที่อยู่ของสมุด
            Stretch(bookHost); // ยืดเต็มจอ
            AchievementBookPanel bookPanel = bookHost.gameObject.AddComponent<AchievementBookPanel>(); // ตัวควบคุมสมุด
            RectTransform bookRoot = CreateOverlay("BookRoot", bookHost, 0.7f); // ฉากหลังมืด
            RectTransform bookImage = CreateRect("Book", bookRoot); // รูปสมุด
            PlaceCentered(bookImage, Vector2.zero, new Vector2(1400f, 753f)); // ตำแหน่งและขนาด
            AddImage(bookImage, sprites.Book, Color.white, false, true).preserveAspect = true; // คงสัดส่วนรูป
            Text bookTitle = CreateText("Title", bookImage, font, strings.achievementsTitle, 64, TextAnchor.MiddleCenter, DarkBrownText); // หัวข้อสมุด
            PlaceCentered(bookTitle.rectTransform, new Vector2(-290f, 190f), new Vector2(480f, 100f)); // กลางหน้าซ้าย
            bookTitle.fontStyle = FontStyle.Bold; // ตัวหนา
            RectTransform trophy = CreateRect("Trophy", bookImage); // ถ้วยรางวัล
            PlaceCentered(trophy, new Vector2(-290f, -50f), new Vector2(220f, 220f)); // ตำแหน่งถ้วย
            AddImage(trophy, sprites.IconTrophy, Color.white, false, false).preserveAspect = true; // รูปถ้วย

            var rowLabels = new Object[4]; // ข้อความแต่ละแถว
            var rowLocks = new Object[4]; // กุญแจแต่ละแถว
            AchievementId[] ids = { AchievementId.Die10Times, AchievementId.Earn12Stars, AchievementId.NormalEnding, AchievementId.TrueEnding }; // ความสำเร็จทั้งสี่
            for (int i = 0; i < ids.Length; i++) // สร้างทีละแถว
            {
                float y = 200f - i * 105f; // ตำแหน่งแถว (แถวสุดท้ายไม่ชนที่คั่นหนังสือ)
                RectTransform lockRt = CreateRect("Lock_" + i, bookImage); // กุญแจ
                PlaceCentered(lockRt, new Vector2(110f, y), new Vector2(72f, 72f)); // ตำแหน่งกุญแจ
                AddImage(lockRt, sprites.IconLock, Color.white, false, false).preserveAspect = true; // รูปกุญแจ
                Text row = CreateText("Row_" + i, bookImage, font, strings.AchievementLabel(ids[i]), 44, TextAnchor.MiddleLeft, new Color(DarkBrownText.r, DarkBrownText.g, DarkBrownText.b, 0.55f)); // ชื่อความสำเร็จ (จางไว้)
                PlaceCentered(row.rectTransform, new Vector2(350f, y), new Vector2(380f, 80f)); // ตำแหน่งข้อความ
                rowLabels[i] = row; // เก็บข้อความ
                rowLocks[i] = lockRt.gameObject; // เก็บกุญแจ
            }
            Button bookClose = CreateIconButton("CloseButton", bookImage, sprites.IconClose, new Vector2(650f, 330f), new Vector2(100f, 100f)); // ปุ่มปิด
            SetRefs(bookPanel, ("strings", strings), ("root", bookRoot.gameObject), ("titleText", bookTitle), ("closeButton", bookClose)); // ผูกค่าสมุด
            SetRefArray(bookPanel, "rowLabels", rowLabels); // ผูกข้อความ
            SetRefArray(bookPanel, "rowLocks", rowLocks); // ผูกกุญแจ
            bookRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- เมนูหยุด (ปุ่มซ้ายบน + แผง)
            RectTransform pauseHost = CreateRect("Pause", c); // ที่อยู่ของเมนูหยุด
            Stretch(pauseHost); // ยืดเต็มจอ
            PauseMenu pauseMenu = pauseHost.gameObject.AddComponent<PauseMenu>(); // ตัวควบคุมเมนูหยุด
            RectTransform menuRt = CreateRect("MenuButton", pauseHost); // ปุ่มเมนู
            menuRt.anchorMin = menuRt.anchorMax = new Vector2(0f, 1f); // ยึดมุมซ้ายบน
            menuRt.pivot = new Vector2(0f, 1f); // จุดหมุนซ้ายบน
            menuRt.anchoredPosition = new Vector2(32f, -32f); // เว้นจากมุม
            menuRt.sizeDelta = new Vector2(120f, 136f); // ขนาดปุ่ม
            // UI v2: Sprite เดียวที่มีขีดเมนูในตัว ถ้าไม่มีใช้ปุ่มกลม + ไอคอนแบบเก่า
            Sprite menuSprite = AssetDatabase.LoadAssetAtPath<Sprite>(Sheet + "MenuButton.png"); // รูปปุ่มเมนูใหม่
            Image menuImg = AddImage(menuRt, menuSprite != null ? menuSprite : sprites.RoundWood, Color.white, false, true); // รูปปุ่ม
            menuImg.preserveAspect = true; // คงสัดส่วน
            Button menuButton = menuRt.gameObject.AddComponent<Button>(); // ปุ่ม
            menuButton.targetGraphic = menuImg; // รูปที่เปลี่ยนสีตอนกด
            if (menuSprite == null) // ไม่มีรูปใหม่
            {
                RectTransform menuIcon = CreateRect("Icon", menuRt); // ไอคอนเมนู
                PlaceCentered(menuIcon, new Vector2(0f, 8f), new Vector2(72f, 72f)); // ตำแหน่งไอคอน
                AddImage(menuIcon, sprites.IconMenu, Color.white, false, false).preserveAspect = true; // รูปไอคอน
            }

            RectTransform pauseRoot = CreateOverlay("PauseRoot", pauseHost, 0.7f); // ฉากหลังมืด
            RectTransform pauseCard = CreateCard("Card", pauseRoot, sprites.WoodPanel, Vector2.zero, new Vector2(900f, 700f)); // การ์ดเมนูหยุด เว้นขอบมากขึ้น
            Text pauseTitle = CreateText("Title", pauseCard, font, strings.pauseTitle, 72, TextAnchor.MiddleCenter, DarkBrownText); // หัวข้อ
            PlaceCentered(pauseTitle.rectTransform, new Vector2(0f, 190f), new Vector2(760f, 90f)); // ใต้ตราบนแผง
            pauseTitle.fontStyle = FontStyle.Bold; // ตัวหนา
            Slider allSlider = CreateVolumeRow("All", pauseCard, font, sprites, strings.volumeAllLabel, 95f, out Text allLabel); // แถบเสียงรวม
            Slider musicSlider = CreateVolumeRow("Music", pauseCard, font, sprites, strings.volumeMusicLabel, 5f, out Text musicLabel); // แถบเสียงเพลง
            Slider sfxSlider = CreateVolumeRow("SFX", pauseCard, font, sprites, strings.volumeSfxLabel, -85f, out Text sfxLabel); // แถบเสียงเอฟเฟกต์
            Button backButton = CreateTextButton("BackButton", pauseCard, sprites.ButtonBlue, font, strings.backLabel, new Vector2(-250f, -210f), new Vector2(250f, 90f), Color.white, out Text backLabel); // ปุ่มกลับเข้าเกม
            Button retryButton = CreateTextButton("RetryButton", pauseCard, sprites.ButtonWood, font, "Retry", new Vector2(0f, -210f), new Vector2(250f, 90f), DarkBrownText, out _); // เริ่มด่านใหม่
            Button titleMenuButton = CreateTextButton("MenuButton", pauseCard, sprites.ButtonWood, font, strings.menuLabel, new Vector2(250f, -210f), new Vector2(250f, 90f), DarkBrownText, out Text titleMenuLabel); // ปุ่มไปหน้าเมนู
            retryButton.gameObject.SetActive(false); // แสดงเฉพาะในด่านเล่น
            CanvasGroup titleMenuGroup = titleMenuButton.gameObject.AddComponent<CanvasGroup>(); // กลุ่มสำหรับทำให้จาง
            titleMenuGroup.alpha = 0.45f; // ทำให้จาง
            titleMenuButton.interactable = false; // ปิดไว้ (ฉาก Title มาใน story 006)
            SetRefs(pauseMenu, // ผูกค่าเมนูหยุด
                ("settings", audioSettings), ("config", uiConfig), ("strings", strings), // ค่าตั้งและข้อความ
                ("menuButton", menuButton), ("root", pauseRoot.gameObject), ("titleText", pauseTitle), // ปุ่มเมนู แผง หัวข้อ
                ("allSlider", allSlider), ("musicSlider", musicSlider), ("sfxSlider", sfxSlider), // แถบเสียง
                ("allLabel", allLabel), ("musicLabel", musicLabel), ("sfxLabel", sfxLabel), // ป้ายแถบเสียง
                ("backButton", backButton), ("backLabel", backLabel), ("retryButton", retryButton), ("retrySprite", LoadSprite("Assets/Art/UI/Sheet/BtnGrey.png", new Vector4(50f, 50f, 50f, 50f))), // ปุ่มกลับและเริ่มใหม่ (Retry ปุ่มเทาย้อมฟ้า)
                ("titleMenuButton", titleMenuButton), ("titleMenuLabel", titleMenuLabel), ("titleMenuGroup", titleMenuGroup)); // ปุ่มไปเมนู
            pauseRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน
            SavePausePrefab(pauseHost.gameObject); // บันทึกเป็น prefab ให้ฉากอื่นใช้

            // --- หน้าโหลด (บนสุด)
            RectTransform loadingHost = CreateRect("Loading", c); // ที่อยู่ของหน้าโหลด
            Stretch(loadingHost); // ยืดเต็มจอ
            LoadingScreen loading = loadingHost.gameObject.AddComponent<LoadingScreen>(); // ตัวควบคุมหน้าโหลด
            RectTransform loadingRoot = CreateRect("LoadingRoot", loadingHost); // แผงหน้าโหลด
            Stretch(loadingRoot); // ยืดเต็มจอ
            AddImage(loadingRoot, null, Color.black, false, true); // พื้นดำ
            // Sam วิ่งอยู่กับที่บนเวทีนอกจอ กล้องของเวทีวาดลง RenderTexture ที่แสดงตรงนี้
            RenderTexture samTexture = GetOrCreateLoadingTexture(); // เท็กซ์เจอร์ภาพ Sam
            GameObject samStage = BuildLoadingStage(samTexture, out Animator samAnimator); // สร้างเวที Sam
            RectTransform samRt = CreateRect("SamRunning", loadingRoot); // พื้นที่ภาพ Sam
            PlaceCentered(samRt, new Vector2(0f, 150f), new Vector2(580f, 580f)); // ตำแหน่งและขนาด
            RawImage samImage = samRt.gameObject.AddComponent<RawImage>(); // ภาพดิบ
            samImage.texture = samTexture; // ใส่เท็กซ์เจอร์
            samImage.raycastTarget = false; // ไม่รับคลิก
            Text mapName = CreateText("MapName", loadingRoot, font, "", 84, TextAnchor.MiddleCenter, new Color(1f, 0.8f, 0.3f)); // ชื่อแผนที่
            PlaceCentered(mapName.rectTransform, new Vector2(0f, -205f), new Vector2(1200f, 120f)); // ตำแหน่งชื่อแผนที่
            mapName.fontStyle = FontStyle.Bold; // ตัวหนา
            Text loadingText = CreateText("LoadingText", loadingRoot, font, strings.loadingLabel, 52, TextAnchor.MiddleCenter, Color.white); // ข้อความกำลังโหลด
            PlaceCentered(loadingText.rectTransform, new Vector2(0f, -305f), new Vector2(800f, 80f)); // ตำแหน่งข้อความ
            SetRefs(loading, ("config", uiConfig), ("settings", audioSettings), ("strings", strings), // ผูกค่าหน้าโหลด
                ("root", loadingRoot.gameObject), ("samStage", samStage), ("samAnimator", samAnimator), ("mapNameText", mapName), ("loadingText", loadingText)); // แผง เวที และข้อความ
            loadingRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน
            SetRefs(pauseMenu, ("loadingScreen", loading)); // เมนูหยุดใช้หน้าโหลดตอนออก

            // --- ผูกตัวคุมลำดับเหตุการณ์
            var progress = GetOrCreateAsset<WeatherForSale.Progress.ProgressService>("Assets/Data/ProgressService.asset"); // ข้อมูลความคืบหน้า
            SetRefs(flow, // ผูกค่าตัวคุมร้าน
                ("roster", roster), ("catalog", catalog), ("session", session), ("strings", strings), // ข้อมูล
                ("customers", customers), ("pointer", pointer), ("bottleOnCounter", bottle), // ลูกค้า การคลิก ขวด
                ("dialog", dialog), ("mapPanel", mapPanel), ("loadingScreen", loading), // หน้าต่างต่างๆ
                ("achievementBook", bookPanel), ("pauseMenu", pauseMenu), ("promptText", prompt), // สมุด เมนู ข้อความแนะนำ
                ("endOfDayPanel", endRoot.gameObject), ("endOfDayTitle", endTitle), ("endOfDayBody", endBody), // หน้าจบวัน
                ("progress", progress)); // ความคืบหน้า

            // โหมดเนื้อเรื่อง (story 006): ลูกค้าคนสุดท้ายพาไปสู่ตอนจบ
            var story = flow.gameObject.AddComponent<WeatherForSale.Story.StoryModeController>(); // ตัวคุมโหมดเนื้อเรื่อง
            SetRefs(story, ("flow", flow), ("state", FrontEndSceneBuilder.GetOrCreateModeState()), // ผูกตัวคุมร้านและสถานะโหมด
                ("progress", progress), // ความคืบหน้า
                ("strings", FrontEndSceneBuilder.GetOrCreateStrings()), ("customers", customers), ("dialog", dialog), // ข้อความ ลูกค้า กล่องข้อความ
                ("uncleJohn", GetOrCreateUncleJohn())); // ลุงจอห์น

            // ท้องฟ้าหม่นลงทุกครั้งที่ขายให้ลูกค้า (story 006)
            var mood = flow.gameObject.AddComponent<ShopSkyMood>(); // ตัวเปลี่ยนสีท้องฟ้า
            GameObject mainCam = GameObject.Find("Main Camera"); // หากล้องหลัก
            GameObject sunGo = GameObject.Find("Sun"); // หาดวงอาทิตย์
            SetRefs(mood, ("session", session), ("flow", flow), ("viewCamera", mainCam != null ? mainCam.GetComponent<Camera>() : null), // ผูกข้อมูลและกล้อง
                ("sun", sunGo != null ? sunGo.GetComponent<Light>() : null)); // ผูกแสงแดด
        }

        /// <summary>Uncle John as a CustomerData (his model; the Story controller walks him to the counter).</summary>
        private static CustomerData GetOrCreateUncleJohn() // โหลดหรือสร้างข้อมูลลุงจอห์น
        {
            const string path = "Assets/Data/Shop/Customer_UncleJohn.asset"; // ที่เก็บข้อมูล
            var data = AssetDatabase.LoadAssetAtPath<CustomerData>(path); // ลองโหลด
            if (data == null) // ยังไม่มี
            {
                data = ScriptableObject.CreateInstance<CustomerData>(); // สร้างใหม่
                AssetDatabase.CreateAsset(data, path); // บันทึกเป็นไฟล์
            }
            data.displayName = "Uncle John"; // ชื่อ
            data.prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Characters/UncleJohn/UncleJohn.prefab"); // โมเดล
            EditorUtility.SetDirty(data); // ทำเครื่องหมายว่าเปลี่ยน
            return data; // คืนค่า
        }

        private static Slider CreateVolumeRow(string name, Transform parent, Font font, UiSprites sprites, string labelText, float y, out Text label) // สร้างแถวปรับเสียง
        {
            label = CreateText(name + "Label", parent, font, labelText, 48, TextAnchor.MiddleLeft, DarkBrownText); // ป้ายชื่อ
            PlaceCentered(label.rectTransform, new Vector2(-265f, y), new Vector2(200f, 80f)); // ไม่ชนกรอบ
            label.fontStyle = FontStyle.Bold; // ตัวหนา

            RectTransform sliderRt = CreateRect(name + "Slider", parent); // สไลเดอร์
            PlaceCentered(sliderRt, new Vector2(110f, y), new Vector2(540f, 56f)); // ตำแหน่งและขนาด

            RectTransform background = CreateRect("Background", sliderRt); // พื้นหลังแถบ
            Stretch(background); // ยืดเต็ม
            AddImage(background, sprites.BarBackground, Color.white, true, true); // แตะ/ลากที่แถบได้ ไม่ใช่แค่ปุ่ม

            RectTransform fillArea = CreateRect("Fill Area", sliderRt); // พื้นที่ไส้แถบ
            Stretch(fillArea); // ยืดเต็ม
            fillArea.offsetMin = new Vector2(14f, 9f); // เว้นขอบมนไม่ให้ไส้ล้น
            fillArea.offsetMax = new Vector2(-14f, -9f); // เว้นขอบอีกด้าน
            RectTransform fill = CreateRect("Fill", fillArea); // ไส้แถบ
            Stretch(fill); // ยืดเต็ม
            AddImage(fill, sprites.BarFill, Color.white, true, false); // รูปไส้แถบ

            RectTransform handleArea = CreateRect("Handle Slide Area", sliderRt); // พื้นที่เลื่อนปุ่ม
            Stretch(handleArea); // ยืดเต็ม
            handleArea.offsetMin = new Vector2(28f, 0f); // เว้นซ้าย
            handleArea.offsetMax = new Vector2(-28f, 0f); // เว้นขวา
            RectTransform handle = CreateRect("Handle", handleArea); // ปุ่มเลื่อน
            handle.sizeDelta = new Vector2(64f, 56f); // ขนาดปุ่ม
            Image handleImage = AddImage(handle, sprites.Knob, Color.white, false, true); // รูปปุ่ม
            handleImage.preserveAspect = true; // คงสัดส่วน

            Slider slider = sliderRt.gameObject.AddComponent<Slider>(); // เพิ่มสไลเดอร์
            slider.fillRect = fill; // ไส้แถบ
            slider.handleRect = handle; // ปุ่มเลื่อน
            slider.targetGraphic = handleImage; // รูปที่เปลี่ยนสี
            slider.direction = Slider.Direction.LeftToRight; // ซ้ายไปขวา
            slider.minValue = 0f; // ค่าต่ำสุด
            slider.maxValue = 100f; // ค่าสูงสุด
            slider.wholeNumbers = true; // จำนวนเต็ม
            slider.value = 100f; // เริ่มที่เต็ม
            return slider; // คืนสไลเดอร์
        }

        private static Button CreateTextButton(string name, Transform parent, Sprite sprite, Font font, string labelText, // สร้างปุ่มมีข้อความ
            Vector2 position, Vector2 size, Color textColor, out Text label) // ตำแหน่ง ขนาด สี และป้ายที่ได้
        {
            RectTransform rt = CreateRect(name, parent); // พื้นที่ปุ่ม
            PlaceCentered(rt, position, size); // วางปุ่ม
            Image img = AddImage(rt, sprite, Color.white, true, true); // รูปปุ่ม
            Button button = rt.gameObject.AddComponent<Button>(); // ปุ่ม
            button.targetGraphic = img; // รูปที่เปลี่ยนสี
            ColorBlock colors = button.colors; // ชุดสี
            colors.disabledColor = new Color(0.75f, 0.75f, 0.75f, 1f); // สีตอนปิดใช้
            button.colors = colors; // ใช้ชุดสี
            label = CreateText("Label", rt, font, labelText, 52, TextAnchor.MiddleCenter, textColor); // ข้อความบนปุ่ม
            Stretch(label.rectTransform); // ยืดเต็มปุ่ม
            label.rectTransform.offsetMin = new Vector2(0f, 10f); // เว้นขอบล่างของรูปปุ่ม
            label.fontStyle = FontStyle.Bold; // ตัวหนา
            return button; // คืนปุ่ม
        }

        private static Button CreateIconButton(string name, Transform parent, Sprite sprite, Vector2 position, Vector2 size) // สร้างปุ่มไอคอน
        {
            RectTransform rt = CreateRect(name, parent); // พื้นที่ปุ่ม
            PlaceCentered(rt, position, size); // วางปุ่ม
            Image img = AddImage(rt, sprite, Color.white, false, true); // รูปไอคอน
            img.preserveAspect = true; // คงสัดส่วน
            Button button = rt.gameObject.AddComponent<Button>(); // ปุ่ม
            button.targetGraphic = img; // รูปที่เปลี่ยนสี
            return button; // คืนปุ่ม
        }

        /// <summary>Full-screen dim layer that also blocks clicks to the 3D scene behind it.</summary>
        private static RectTransform CreateOverlay(string name, Transform parent, float alpha) // ฉากหลังมืดเต็มจอ
        {
            RectTransform rt = CreateRect(name, parent); // พื้นที่
            Stretch(rt); // ยืดเต็มจอ
            AddImage(rt, null, new Color(0f, 0f, 0f, alpha), false, true); // สีดำโปร่งและบังคลิก
            return rt; // คืนค่า
        }

        private static RectTransform CreateCard(string name, Transform parent, Sprite sprite, Vector2 position, Vector2 size) // สร้างการ์ด
        {
            RectTransform rt = CreateRect(name, parent); // พื้นที่
            PlaceCentered(rt, position, size); // วางการ์ด
            AddImage(rt, sprite, Color.white, true, true); // รูปการ์ด
            return rt; // คืนค่า
        }

        private static Image AddImage(RectTransform rt, Sprite sprite, Color color, bool sliced, bool raycast) // เพิ่มรูป
        {
            Image img = rt.gameObject.AddComponent<Image>(); // เพิ่ม Image
            img.sprite = sprite; // ใส่ Sprite
            img.color = color; // สี
            img.type = sliced && sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple; // 9-slice เมื่อมีขอบ
            img.raycastTarget = raycast; // รับคลิกไหม
            return img; // คืนค่า
        }

        private static RectTransform CreateRect(string name, Transform parent) // สร้างวัตถุ UI ว่าง
        {
            GameObject go = new GameObject(name, typeof(RectTransform)); // วัตถุมี RectTransform
            go.transform.SetParent(parent, false); // ใส่ใต้พ่อ
            return (RectTransform)go.transform; // คืนค่า
        }

        private static void Stretch(RectTransform rt) // ยืดเต็มพ่อ
        {
            rt.anchorMin = Vector2.zero; // ยึดมุมซ้ายล่าง
            rt.anchorMax = Vector2.one; // ยึดมุมขวาบน
            rt.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            rt.offsetMin = Vector2.zero; // ไม่เว้นขอบ
            rt.offsetMax = Vector2.zero; // ไม่เว้นขอบ
        }

        private static void PlaceCentered(RectTransform rt, Vector2 position, Vector2 size) // วางโดยยึดกลางพ่อ
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); // ยึดกลาง
            rt.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            rt.sizeDelta = size; // ขนาด
            rt.anchoredPosition = position; // ตำแหน่ง
        }

        private static Text CreateText(string name, Transform parent, Font font, string content, int size, TextAnchor anchor, Color color) // สร้างข้อความ
        {
            RectTransform rt = CreateRect(name, parent); // พื้นที่
            Text text = rt.gameObject.AddComponent<Text>(); // เพิ่ม Text
            text.font = font; // ฟอนต์
            text.text = content; // ข้อความ
            text.fontSize = size; // ขนาดตัวอักษร
            text.alignment = anchor; // การจัดวาง
            text.color = color; // สี
            text.horizontalOverflow = HorizontalWrapMode.Overflow; // ล้นแนวนอนได้
            text.verticalOverflow = VerticalWrapMode.Overflow; // ล้นแนวตั้งได้
            text.raycastTarget = false; // ไม่รับคลิก
            return text; // คืนค่า
        }

        // ------------------------------------------------------------------ assets / settings

        private static Material GetOrCreateMaterial(string name, Color color) // โหลดหรือสร้างวัสดุสี
        {
            string path = MaterialFolder + "/" + name + ".mat"; // ที่เก็บวัสดุ
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path); // ลองโหลด
            if (mat == null) // ยังไม่มี
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); // สร้างด้วย URP Lit
                AssetDatabase.CreateAsset(mat, path); // บันทึกเป็นไฟล์
            }
            mat.SetColor("_BaseColor", color); // ตั้งสี
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.15f); // ความเงาต่ำ
            EditorUtility.SetDirty(mat); // ทำเครื่องหมายว่าเปลี่ยน
            return mat; // คืนค่า
        }

        private static void EnsureFolder(string path) // สร้างโฟลเดอร์ถ้ายังไม่มี
        {
            if (AssetDatabase.IsValidFolder(path)) return; // มีแล้ว
            int slash = path.LastIndexOf('/'); // ตำแหน่ง / ตัวสุดท้าย
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1)); // สร้างโฟลเดอร์
        }

        /// <summary>Puts the scene first in Build Settings (the game starts in the shop) and drops the template SampleScene.</summary>
        private static void AppendToBuildSettings(string scenePath) // ใส่ฉากใน Build Settings
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes); // รายการฉากเดิม
            scenes.RemoveAll(s => s.path == scenePath || s.path == "Assets/Scenes/SampleScene.unity"); // เอาฉากนี้และ SampleScene ออก
            scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true)); // ใส่ฉากร้านเป็นลำดับแรก
            EditorBuildSettings.scenes = scenes.ToArray(); // บันทึกรายการ
        }

        // ------------------------------------------------------------------ loading screen: Sam on a stage

        /// <summary>
        /// หน้าโหลดแบบเดียวกับตอนวาปเข้าแมพ (พื้นดำ แซมวิ่งบน RenderTexture) แต่ไม่มีชื่อแมพ ข้อความเป็น <paramref name="label"/>
        /// ใช้ในหน้าแรก (ก่อนคัตซีน) และฉากแมพ (กลับร้าน) เวทีของแซมมีไฟของตัวเอง เปิดเฉพาะตอนหน้าโหลดโชว์
        /// </summary>
        internal static LoadingScreen BuildSamLoading(Transform parent, Font font, string label) // สร้างหน้าโหลดแซมวิ่ง
        {
            RectTransform host = CreateRect("SamLoading", parent); // ที่อยู่ของหน้าโหลด
            Stretch(host); // ยืดเต็มจอ
            LoadingScreen loading = host.gameObject.AddComponent<LoadingScreen>(); // ตัวควบคุมหน้าโหลด
            RectTransform root = CreateRect("LoadingRoot", host); // แผงหน้าโหลด
            Stretch(root); // ยืดเต็มจอ
            AddImage(root, null, Color.black, false, true); // พื้นดำ กันคลิกทะลุ
            RenderTexture samTexture = GetOrCreateLoadingTexture(); // เท็กซ์เจอร์ภาพ Sam
            GameObject stage = BuildLoadingStage(samTexture, out Animator samAnimator); // สร้างเวที Sam
            GameObject lightGo = new GameObject("StageLight"); // ไฟของเวที (ฉากนี้อาจไม่มีดวงอาทิตย์)
            lightGo.transform.SetParent(stage.transform, false); // ใส่ในเวที
            lightGo.transform.localRotation = Quaternion.Euler(35f, -30f, 0f); // ส่องเฉียงจากหน้า
            Light light = lightGo.AddComponent<Light>(); // เพิ่มไฟ
            light.type = LightType.Directional; // ไฟทิศทาง
            light.intensity = 1.2f; // ความสว่าง
            RectTransform samRt = CreateRect("SamRunning", root); // พื้นที่ภาพ Sam
            PlaceCentered(samRt, new Vector2(0f, 150f), new Vector2(580f, 580f)); // ตำแหน่งเดียวกับหน้าโหลดแมพ
            RawImage samImage = samRt.gameObject.AddComponent<RawImage>(); // ภาพดิบ
            samImage.texture = samTexture; // ใส่เท็กซ์เจอร์
            samImage.raycastTarget = false; // ไม่รับคลิก
            Text mapName = CreateText("MapName", root, font, "", 84, TextAnchor.MiddleCenter, new Color(1f, 0.8f, 0.3f)); // ชื่อแมพ (ซ่อนในโหมดข้อความ)
            PlaceCentered(mapName.rectTransform, new Vector2(0f, -205f), new Vector2(1200f, 120f)); // ตำแหน่งชื่อแมพ
            mapName.gameObject.SetActive(false); // ไม่ใช้ชื่อแมพ
            Text loadingText = CreateText("LoadingText", root, font, label, 96, TextAnchor.MiddleCenter, Color.white); // ข้อความใต้แซม (ตัวใหญ่)
            PlaceCentered(loadingText.rectTransform, new Vector2(0f, -250f), new Vector2(1600f, 140f)); // ใต้แซม
            loadingText.fontStyle = FontStyle.Bold; // ตัวหนา
            Outline loadingOutline = loadingText.gameObject.AddComponent<Outline>(); // ขอบตัวอักษร
            loadingOutline.effectColor = new Color(0f, 0f, 0f, 0.8f); // ขอบดำ
            loadingOutline.effectDistance = new Vector2(3f, -3f); // ความหนาขอบ
            SetRefs(loading, // ผูกค่าหน้าโหลด
                ("config", AssetDatabase.LoadAssetAtPath<ShopUiConfig>(DataFolder + "/ShopUiConfig.asset")), // ความเร็ววิ่ง
                ("settings", AssetDatabase.LoadAssetAtPath<ShopAudioSettings>(DataFolder + "/ShopAudioSettings.asset")), // ลดการเคลื่อนไหว
                ("root", root.gameObject), ("samStage", stage), ("samAnimator", samAnimator), ("mapNameText", mapName), ("loadingText", loadingText)); // แผง เวที และข้อความ
            root.gameObject.SetActive(false); // ซ่อนไว้ก่อน
            host.SetAsLastSibling(); // อยู่บนสุด
            return loading; // คืนหน้าโหลด
        }

        private const string LoadingTexturePath = "Assets/Art/UI/LoadingSam.renderTexture"; // ที่เก็บ RenderTexture
        private const string SamRigPath = CharactersFolder + "Sam/Sam_Rigged.fbx"; // โมเดล Sam ที่มีกระดูก
        private const string SamControllerPath = CharactersFolder + "Sam/Sam.controller"; // ตัวคุมแอนิเมชัน Sam

        private static RenderTexture GetOrCreateLoadingTexture() // โหลดหรือสร้าง RenderTexture
        {
            RenderTexture rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(LoadingTexturePath); // ลองโหลด
            if (rt != null) return rt; // มีแล้ว
            rt = new RenderTexture(512, 512, 16, RenderTextureFormat.ARGB32) { antiAliasing = 4, name = "LoadingSam" }; // RGBA ให้รอบตัว Sam โปร่งใส
            AssetDatabase.CreateAsset(rt, LoadingTexturePath); // บันทึกเป็นไฟล์
            return rt; // คืนค่า
        }

        /// <summary>
        /// Builds the stage far below the shop (the stage camera's short far plane keeps the shop out of its
        /// picture): Sam in the rig, turned to face screen-left, and a side-on camera. The shop's sun lights him.
        /// </summary>
        private static GameObject BuildLoadingStage(RenderTexture target, out Animator animator) // สร้างเวที Sam วิ่ง
        {
            animator = null; // ค่าเริ่มต้น
            GameObject stage = new GameObject("LoadingStage"); // วัตถุเวที
            stage.transform.position = new Vector3(0f, -500f, 0f); // ไว้ใต้ร้านไกลๆ

            GameObject samPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SamRigPath); // โหลดโมเดล Sam
            RuntimeAnimatorController controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(SamControllerPath); // โหลดตัวคุมแอนิเมชัน
            if (samPrefab == null || controller == null) // ขาดอย่างใดอย่างหนึ่ง
            {
                Debug.LogWarning("[ShopSceneBuilder] Sam model or controller missing: Loading screen has no runner."); // เตือน
            }
            else // มีครบทั้งโมเดลและตัวคุม
            {
                GameObject sam = (GameObject)PrefabUtility.InstantiatePrefab(samPrefab, stage.transform); // วาง Sam บนเวที
                sam.name = "Sam"; // ตั้งชื่อ
                sam.transform.localPosition = Vector3.zero; // กลางเวที
                sam.transform.localRotation = Quaternion.Euler(0f, -90f, 0f); // หันไปทางซ้ายจอ (มุมข้าง)
                animator = sam.GetComponent<Animator>(); // หา Animator
                if (animator == null) animator = sam.AddComponent<Animator>(); // ไม่มีก็เพิ่ม
                animator.runtimeAnimatorController = controller; // ใส่ตัวคุมแอนิเมชัน
                animator.applyRootMotion = false; // วิ่งอยู่กับที่
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate; // เล่นตลอดแม้มองไม่เห็น
            }

            GameObject camGo = new GameObject("StageCamera"); // กล้องเวที
            camGo.transform.SetParent(stage.transform, false); // ใส่ในเวที
            camGo.transform.localPosition = new Vector3(0f, 0.72f, -3.2f); // ตำแหน่งกล้อง
            camGo.transform.localRotation = Quaternion.identity; // มองไปทาง +Z
            Camera cam = camGo.AddComponent<Camera>(); // เพิ่มกล้อง
            cam.clearFlags = CameraClearFlags.SolidColor; // พื้นหลังสีเดียว
            cam.backgroundColor = new Color(0f, 0f, 0f, 0f); // พื้นหลังโปร่งใส
            cam.fieldOfView = 30f; // มุมมองแคบ
            cam.nearClipPlane = 0.3f; // ระยะใกล้สุด
            cam.farClipPlane = 8f; // ระยะไกลสุดสั้น ไม่เห็นร้าน
            cam.targetTexture = target; // วาดลง RenderTexture
            stage.SetActive(false); // ปิดไว้จนกว่าจะโหลด
            return stage; // คืนเวที
        }

        // ------------------------------------------------------------------ serialization helpers

        private static SerializedProperty FindField(SerializedObject so, Object target, string field) // หาช่องที่บันทึกได้ (แจ้งถ้าไม่เจอ)
        {
            SerializedProperty prop = so.FindProperty(field); // หาช่องตามชื่อ
            if (prop == null) Debug.LogError("[ShopSceneBuilder] Missing serialized field '" + field + "' on " + target.GetType().Name); // แจ้งชื่อที่ไม่เจอ
            return prop; // คืนค่า
        }

        private static void SetRefs(Object target, params (string field, Object value)[] values) // ผูก reference หลายช่อง
        {
            SerializedObject so = new SerializedObject(target); // เปิดค่าที่บันทึกได้
            foreach ((string field, Object value) in values) // วนทีละช่อง
            {
                SerializedProperty prop = FindField(so, target, field); // หาช่อง
                if (prop != null) prop.objectReferenceValue = value; // ใส่ค่าเมื่อเจอ
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }

        private static void SetFloat(Object target, string field, float value) // ตั้งค่าทศนิยมหนึ่งช่อง
        {
            SerializedObject so = new SerializedObject(target); // เปิดค่าที่บันทึกได้
            SerializedProperty prop = FindField(so, target, field); // หาช่อง
            if (prop == null) return; // ไม่เจอก็เลิก
            prop.floatValue = value; // ใส่ค่า
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }

        private static void SetRefArray(Object target, string field, Object[] values) // ผูก reference แบบอาร์เรย์
        {
            SerializedObject so = new SerializedObject(target); // เปิดค่าที่บันทึกได้
            SerializedProperty prop = so.FindProperty(field); // หาช่องอาร์เรย์
            prop.arraySize = values.Length; // ตั้งจำนวน
            for (int i = 0; i < values.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i]; // ใส่ทีละช่อง
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }

        private static void SetPointerTargets(ShopPointerInput pointer, params (ShopClickTarget id, Collider collider, Transform visual)[] targets) // ตั้งของที่คลิกได้
        {
            SerializedObject so = new SerializedObject(pointer); // เปิดค่าที่บันทึกได้
            SerializedProperty array = so.FindProperty("targets"); // รายการเป้าหมาย
            array.arraySize = targets.Length; // ตั้งจำนวน
            for (int i = 0; i < targets.Length; i++) // ใส่ทีละเป้าหมาย
            {
                SerializedProperty element = array.GetArrayElementAtIndex(i); // ช่องที่ i
                element.FindPropertyRelative("id").enumValueIndex = (int)targets[i].id; // ชนิดเป้าหมาย
                element.FindPropertyRelative("collider").objectReferenceValue = targets[i].collider; // collider ที่คลิก
                element.FindPropertyRelative("visual").objectReferenceValue = targets[i].visual; // วัตถุที่แสดงผล
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }
    }
}
#endif
```

</details>

<details>
<summary><b>SuctionStageBuilder.cs</b> (673 บรรทัด)</summary>

```csharp
#if UNITY_EDITOR
using UnityEditor; // ใช้ AssetDatabase และ SerializedObject
using UnityEngine; // ใช้ GameObject, Material, ParticleSystem
using UnityEngine.Rendering; // ใช้ BlendMode, CullMode, ShadowCastingMode
using UnityEngine.UI; // ใช้ Image, Text, Button, Outline
using WeatherForSale.Core; // ใช้ GameLoopController
using WeatherForSale.Obby; // ใช้ PlayerController, ThirdPersonCamera
using WeatherForSale.Suction; // ใช้ SuctionStage, SuctionMinigame, SuctionConfig
using WeatherForSale.UI; // ใช้หน้าจอ WeatherCollected และ StageComplete

namespace WeatherForSale.EditorTools // กลุ่มเครื่องมือ Editor ของเกม
{
    /// <summary>
    /// Editor-only helper used by <see cref="ObbyTestSceneBuilder"/> for every map's level-2 scene: adds the in-place
    /// suction stage (SuctionSpot, weather orb, two streak particle systems, <see cref="SuctionStage"/> and
    /// <see cref="SuctionMinigame"/>) and its UI on the obby canvas (key prompt, gauge, tap button, Weather Collected
    /// and Complete screens). Creates SuctionConfig, SuctionStrings and the orb / streak materials when missing
    /// (designer tuning is kept). Implements: story-003 change request (suction in place at the end of level 2).
    /// </summary>
    public static class SuctionStageBuilder // คลาสสร้างด่านดูดสภาพอากาศท้ายเลเวล 2
    {
        private const string DataFolder = "Assets/Data/Suction"; // โฟลเดอร์ข้อมูลของการดูด
        private const string ConfigPath = DataFolder + "/SuctionConfig.asset"; // ไฟล์ค่าปรับแต่งการดูด
        private const string StringsPath = DataFolder + "/SuctionStrings.asset"; // ไฟล์ข้อความของการดูด
        private const string MaterialFolder = "Assets/Materials/Suction"; // โฟลเดอร์ Material ของการดูด
        private const string OrbMaterialPath = MaterialFolder + "/Suction_Orb.mat"; // Material ลูกแก้วสภาพอากาศ
        private const string StreakMaterialPath = MaterialFolder + "/Suction_Streak.mat"; // Material เส้นแสงที่ถูกดูด
        private const string BottlePrefabPath = "Assets/Art/Props/Bottle/Bottle.prefab"; // Prefab ขวดต้นฉบับ
        private const string OpenBottlePrefabPath = "Assets/Art/Props/Bottle/Bottle_Open.prefab"; // Prefab ขวดเปิดจุก
        private const string OpenBottleMeshPath = "Assets/Art/Props/Bottle/Bottle_Open_Mesh.asset"; // Mesh ขวดเปิดจุก
        /// <summary>The cork is the top of the model: triangles above this fraction of its height (model +Z is up) are removed.</summary>
        private const float CorkStartFraction = 0.875f; // ส่วนบนของขวดที่ถือเป็นจุก

        private const string Sheet = "Assets/Art/UI/Sheet/"; // โฟลเดอร์ภาพ UI ของเกม
        private const string WoodPanelPath = Sheet + "PanelLarge.png"; // ภาพแผ่นไม้ใหญ่
        private const string HeaderPath = Sheet + "RibbonBlue.png"; // ภาพป้ายหัวข้อ
        private const string RoundWoodPath = Sheet + "RoundWood.png"; // ภาพปุ่มกลมไม้
        private const string RoundCreamPath = Sheet + "KeyCap.png"; // ภาพปุ่มกดสีครีม
        private const string ButtonBluePath = Sheet + "BtnBlueA.png"; // ภาพปุ่มสีเขียวใบไม้ (ชื่อไฟล์เก่า)
        private const string BarBackgroundPath = "Assets/Art/UI/Boss/PlayerFrame.png"; // ภาพกรอบหลอดเกจ
        private const string BarFillPath = "Assets/Art/UI/Boss/PlayerFillGreen.png"; // ภาพเนื้อหลอดเกจสีเขียว
        private const string IconStarPath = Sheet + "IconStar.png"; // ไอคอนดาว
        private const string IconStopwatchPath = Sheet + "IconStopwatch.png"; // ไอคอนนาฬิกาจับเวลา
        private const string IconGemPath = Sheet + "IconShard.png"; // ไอคอนเศษคริสตัล

        private static readonly Color DarkBrownText = new Color(0.30f, 0.17f, 0.09f); // สีตัวอักษรน้ำตาลเข้ม
        private static readonly Color OutlineColor = new Color(0.2f, 0.12f, 0.06f, 0.9f); // สีขอบตัวอักษร

        /// <summary>Starting per-map orb and streak colours for a newly created SuctionConfig; tune in the asset.</summary>
        private static readonly (string id, Color orb, Color streak)[] MapColours = // สีเริ่มต้นของลูกแก้วและเส้นแสงแต่ละแมพ
        {
            ("rainforest", new Color(0.30f, 0.78f, 0.62f, 0.55f), new Color(0.75f, 1.00f, 0.90f, 0.85f)), // ป่าฝน
            ("valley", new Color(0.85f, 0.88f, 1.00f, 0.50f), new Color(1.00f, 1.00f, 1.00f, 0.85f)), // หุบเขา
            ("desert", new Color(1.00f, 0.78f, 0.30f, 0.55f), new Color(1.00f, 0.93f, 0.60f, 0.85f)), // ทะเลทราย
            ("glacier", new Color(0.70f, 0.88f, 1.00f, 0.55f), new Color(0.90f, 0.97f, 1.00f, 0.85f)), // ธารน้ำแข็ง
        };

        private sealed class UiSprites // รวม Sprite ที่ UI การดูดใช้
        {
            public Sprite WoodPanel, Header, RoundWood, RoundCream, ButtonBlue, BarBackground, BarFill, Star, Stopwatch, Gem; // Sprite แต่ละชิ้น
        }

        /// <summary>What the level-2 scene hands over to build the stage.</summary>
        public struct StageInputs // ข้อมูลจากฉากเลเวล 2 ที่ใช้สร้างด่านดูด
        {
            /// <summary>Obby canvas the suction UI is added to.</summary>
            public Transform Canvas; // Canvas ที่จะใส่ UI
            /// <summary>Where Sam stands during suction (on the finish pad).</summary>
            public Vector3 SpotPosition; // จุดที่แซมยืนตอนดูด
            /// <summary>Way Sam faces during suction, degrees.</summary>
            public float SpotYaw; // ทิศที่แซมหันตอนดูด
            /// <summary>The scene's map id (colours the weather shown before the suction starts).</summary>
            public string MapId; // รหัสแมพของฉาก
            /// <summary>The player.</summary>
            public PlayerController Player; // ตัวผู้เล่น
            /// <summary>The follow camera component (disabled during suction).</summary>
            public ThirdPersonCamera FollowCamera; // กล้องตามตัว (ปิดตอนดูด)
            /// <summary>The scene camera's transform.</summary>
            public Transform ViewCamera; // Transform ของกล้องฉาก
            /// <summary>The scene's loop controller.</summary>
            public GameLoopController Loop; // ตัวควบคุมลูปเกมของฉาก
            /// <summary>Obby HUD pieces hidden during suction.</summary>
            public GameObject[] HideDuringSuction; // HUD ที่ซ่อนตอนดูด
        }

        /// <summary>Builds the stage into the open scene and returns its <see cref="SuctionStage"/>.</summary>
        public static SuctionStage Build(StageInputs inputs) // สร้างด่านดูดลงในฉากที่เปิดอยู่
        {
            EnsureFolder("Assets/Data"); // สร้างโฟลเดอร์ Data
            EnsureFolder(DataFolder); // สร้างโฟลเดอร์ข้อมูลการดูด
            EnsureFolder("Assets/Materials"); // สร้างโฟลเดอร์ Materials
            EnsureFolder(MaterialFolder); // สร้างโฟลเดอร์ Material การดูด

            SuctionConfig config = GetOrCreateConfig(); // โหลดหรือสร้างค่าปรับแต่ง
            SuctionStrings strings = GetOrCreateAsset<SuctionStrings>(StringsPath); // โหลดหรือสร้างข้อความ
            Material orbMaterial = GetOrCreateOrbMaterial(); // Material ลูกแก้ว
            Material streakMaterial = GetOrCreateStreakMaterial(); // Material เส้นแสง
            GameObject bottlePrefab = GetOrCreateOpenBottlePrefab(); // Prefab ขวดเปิดจุก
            if (bottlePrefab == null) Debug.LogWarning("[SuctionStageBuilder] Bottle prefab not found: " + BottlePrefabPath); // เตือนเมื่อไม่มีขวด

            // --- 3D
            GameObject root = new GameObject("SuctionStage"); // วัตถุรากของด่านดูด
            GameObject spot = new GameObject("SuctionSpot"); // จุดยืนตอนดูด
            spot.transform.SetParent(root.transform, false); // ใส่ไว้ใต้ราก
            spot.transform.SetPositionAndRotation(inputs.SpotPosition, Quaternion.Euler(0f, inputs.SpotYaw, 0f)); // วางตำแหน่งและทิศ

            GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere); // ลูกแก้วสภาพอากาศ (ทรงกลม)
            orb.name = "WeatherOrb"; // ตั้งชื่อ
            Object.DestroyImmediate(orb.GetComponent<Collider>()); // ไม่ต้องชนได้
            orb.transform.SetParent(root.transform, false); // ใส่ไว้ใต้ราก
            MeshRenderer orbRenderer = orb.GetComponent<MeshRenderer>(); // ตัววาดลูกแก้ว
            orbRenderer.sharedMaterial = orbMaterial; // ใส่ Material ลูกแก้ว
            orbRenderer.shadowCastingMode = ShadowCastingMode.Off; // ไม่มีเงา
            orbRenderer.receiveShadows = false; // ไม่รับเงา
            // Meshy orb for this map replaces the tinted sphere, centred so localScale = diameter still applies.
            MeshyPropBaker.PropMesh orbModel = OrbModelFor(inputs.MapId); // โมเดลลูกแก้วของแมพนี้
            if (orbModel != null) // มีโมเดลจาก Meshy
            {
                MeshyPropBaker.PlaceProp(orbModel, "OrbModel", orb.transform, new Vector3(0f, -orbModel.Size.y * 0.5f, 0f), // วางโมเดลให้กลางอยู่ที่ลูกแก้ว
                    new Vector3(0f, orbModel.Size.y, 0f)).GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off; // ขนาดเท่าเดิมและไม่มีเงา
                orbRenderer.enabled = false; // ซ่อนทรงกลมเดิม
                orbRenderer = null; // โมเดลใช้สีของตัวเอง ไม่ต้องย้อมสี
            }
            orb.SetActive(false); // ซ่อนลูกแก้วจนกว่าจะเริ่มดูด

            ParticleSystem surround = CreateStreaks("Streaks_Surround", root.transform, streakMaterial, config); // เส้นแสงรอบตัว
            ParticleSystem fromOrb = CreateStreaks("Streaks_FromOrb", root.transform, streakMaterial, config); // เส้นแสงจากลูกแก้ว

            SuctionStage stage = root.AddComponent<SuctionStage>(); // ตัวควบคุมด่านดูด
            SuctionMinigame minigame = root.AddComponent<SuctionMinigame>(); // มินิเกมกดรัว

            // --- UI
            UiSprites sprites = LoadUiSprites(); // โหลด Sprite ของ UI
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); // ฟอนต์พื้นฐานของ Unity
            BuildUi(inputs.Canvas, font, sprites, config, strings, inputs.Loop, minigame); // สร้าง UI ทั้งหมด
            SetRefs(minigame, // ผูกค่าให้มินิเกม
                ("avoidTarget", inputs.Player != null ? inputs.Player.transform : null), // ปุ่มต้องหลบตัวผู้เล่น
                ("avoidCamera", inputs.ViewCamera != null ? inputs.ViewCamera.GetComponent<Camera>() : null)); // กล้องที่ใช้คำนวณการหลบ

            SetRefs(stage, // ผูกค่าให้ด่านดูด
                ("config", config), ("minigame", minigame), // ค่าปรับแต่งและมินิเกม
                ("player", inputs.Player), ("followCamera", inputs.FollowCamera), ("viewCamera", inputs.ViewCamera), // ผู้เล่นและกล้อง
                ("spot", spot.transform), ("bottlePrefab", bottlePrefab), // จุดยืนและขวด
                ("orb", orb.transform), ("orbRenderer", orbRenderer), // ลูกแก้ว
                ("surroundStreaks", surround), ("orbStreaks", fromOrb)); // เส้นแสงทั้งสองชุด
            var stageSo = new SerializedObject(stage); // เปิดค่าที่บันทึกของด่านดูด
            stageSo.FindProperty("sceneMapId").stringValue = inputs.MapId ?? ""; // ใส่รหัสแมพ
            stageSo.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
            SetRefArray(stage, "hideDuringSuction", inputs.HideDuringSuction ?? new GameObject[0]); // ใส่รายการ HUD ที่ต้องซ่อน
            return stage; // คืนด่านดูด
        }

        /// <summary>The Meshy weather orb for a map id (Rainforest rain, Valley wind, Desert sun, Glacier snow), or null.</summary>
        private static MeshyPropBaker.PropMesh OrbModelFor(string mapId) // เลือกโมเดลลูกแก้วตามแมพ
        {
            string name = (mapId ?? "").ToLowerInvariant() switch // แปลงรหัสแมพเป็นชื่อโมเดล
            {
                "rainforest" => "OrbRain", // ป่าฝนใช้ลูกแก้วฝน
                "valley" => "OrbWind", // หุบเขาใช้ลูกแก้วลม
                "desert" => "OrbSun", // ทะเลทรายใช้ลูกแก้วแดด
                "glacier" => "OrbSnow", // ธารน้ำแข็งใช้ลูกแก้วหิมะ
                _ => null, // แมพอื่นไม่มี
            };
            return name == null ? null : MeshyPropBaker.BakeProp("WeatherOrbs", name, MeshyPropBaker.ZUp); // อบโมเดลหรือคืน null
        }

        // ------------------------------------------------------------------ particles

        internal static ParticleSystem CreateStreaks(string name, Transform parent, Material material, SuctionConfig config) // สร้างระบบอนุภาคเส้นแสง
        {
            GameObject go = new GameObject(name); // วัตถุใหม่
            go.transform.SetParent(parent, false); // ใส่ไว้ใต้พ่อ
            ParticleSystem ps = go.AddComponent<ParticleSystem>(); // เพิ่มระบบอนุภาค
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); // หยุดไว้ก่อน

            ParticleSystem.MainModule main = ps.main; // ค่าหลักของอนุภาค
            main.playOnAwake = false; // ไม่เล่นเองตอนเริ่ม
            main.loop = true; // เล่นวน
            main.duration = 1f; // รอบละ 1 วินาที
            main.startSpeed = 0f; // ไม่มีความเร็วเริ่มต้น
            main.startSize = config.streakWidth; // ความกว้างเส้นจากค่าปรับแต่ง
            main.maxParticles = config.streakMaxParticles; // จำนวนอนุภาคสูงสุด
            main.simulationSpace = ParticleSystemSimulationSpace.Local; // เคลื่อนที่ตามพ่อ

            ParticleSystem.EmissionModule emission = ps.emission; // ค่าการปล่อยอนุภาค
            emission.rateOverTime = 0f; // SuctionStage ตั้งอัตราเองตอนเริ่ม

            ParticleSystem.ShapeModule shape = ps.shape; // รูปทรงจุดปล่อย
            shape.shapeType = ParticleSystemShapeType.Sphere; // ปล่อยจากทรงกลม
            shape.radiusThickness = 0f; // ปล่อยจากผิวทรงกลมเท่านั้น

            // Fade in as they leave, a little dimmer as they reach the bottle.
            ParticleSystem.ColorOverLifetimeModule colour = ps.colorOverLifetime; // สีตามอายุ
            colour.enabled = true; // เปิดใช้
            var gradient = new Gradient(); // ไล่ระดับความโปร่ง
            gradient.SetKeys( // ตั้งจุดสีและความโปร่ง
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, // สีขาวตลอด
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0.2f, 1f) }); // ค่อยๆ ชัดแล้วจางตอนท้าย
            colour.color = new ParticleSystem.MinMaxGradient(gradient); // ใช้ไล่ระดับนี้

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>(); // ตัววาดอนุภาค
            renderer.renderMode = ParticleSystemRenderMode.Stretch; // ยืดเป็นเส้นตามความเร็ว
            renderer.velocityScale = 0.12f; // ยืดตามความเร็ว
            renderer.lengthScale = 2.5f; // ความยาวเส้น
            renderer.sharedMaterial = material; // ใส่ Material
            renderer.shadowCastingMode = ShadowCastingMode.Off; // ไม่มีเงา
            renderer.receiveShadows = false; // ไม่รับเงา
            return ps; // คืนระบบอนุภาค
        }

        // ------------------------------------------------------------------ UI

        private static void BuildUi(Transform canvas, Font font, UiSprites sprites, SuctionConfig config, SuctionStrings strings, // สร้าง UI ของการดูด
            GameLoopController loop, SuctionMinigame minigame) // รับลูปเกมและมินิเกมมาผูก
        {
            // --- HUD root (hidden until the suction begins)
            RectTransform hud = CreateRect("SuctionHud", canvas); // ราก HUD การดูด
            Stretch(hud); // เต็มจอ

            // PC prompt: key cap + "Press W!" in one container that SuctionMinigame moves around the screen.
            RectTransform keyArea = CreateRect("KeyArea", hud); // พื้นที่ที่ป้ายปุ่มขยับได้
            Stretch(keyArea); // เต็มจอ
            RectTransform keyPrompt = CreateRect("KeyPrompt", keyArea); // กล่องป้ายกดปุ่ม
            PlaceCentered(keyPrompt, new Vector2(0f, -200f), new Vector2(500f, 172f)); // ขนาดพอดีข้างแซม
            RectTransform keyCap = CreateRect("KeyCap", keyPrompt); // ภาพปุ่มคีย์บอร์ด
            PlaceCorner(keyCap, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(161f, 172f)); // ชิดซ้าย
            AddImage(keyCap, sprites.RoundWood, Color.white, false, false).preserveAspect = true; // ภาพปุ่มกลมไม้ คงสัดส่วน
            Text keyText = CreateBoldText("Key", keyCap, font, "W", 64, TextAnchor.MiddleCenter, Color.white, new Vector2(0f, 3f), new Vector2(110f, 110f)); // ตัวอักษร W กลางปุ่ม
            AddOutline(keyText, false); // ขอบตัวอักษร

            Text prompt = CreateText("Prompt", keyPrompt, font, "", 78, TextAnchor.MiddleLeft, Color.white); // ข้อความ "กด W!"
            PlaceCorner(prompt.rectTransform, new Vector2(0f, 0.5f), new Vector2(176f, 0f), new Vector2(324f, 110f)); // วางข้างปุ่ม
            prompt.fontStyle = FontStyle.Bold; // ตัวหนา
            AddOutline(prompt, true); // ขอบตัวอักษรหนา

            Text title = CreateText("Title", hud, font, strings.collectTitle, 84, TextAnchor.MiddleCenter, Color.white); // หัวข้อ "เก็บสภาพอากาศ!"
            PlaceCorner(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -36f), new Vector2(1400f, 120f)); // กลางบนจอ
            title.fontStyle = FontStyle.Bold; // ตัวหนา
            AddOutline(title, true); // ขอบตัวอักษรหนา

            // Gauge, top centre under the title (no percent: the fill says it)
            RectTransform bar = CreateRect("GaugeBar", hud); // หลอดเกจ
            PlaceCorner(bar, new Vector2(0.5f, 1f), new Vector2(0f, -165f), new Vector2(990f, 99f)); // ใต้หัวข้อ
            AddImage(bar, sprites.BarBackground, Color.white, true, false); // ภาพกรอบหลอด
            RectTransform fillArea = CreateRect("FillArea", bar); // พื้นที่เนื้อหลอด
            Stretch(fillArea); // เต็มกรอบ
            fillArea.offsetMin = new Vector2(12f, 12f); // เว้นขอบล่างซ้าย
            fillArea.offsetMax = new Vector2(-12f, -12f); // เว้นขอบบนขวา
            RectTransform fill = CreateRect("Fill", fillArea); // เนื้อหลอด
            fill.anchorMin = Vector2.zero; // ยึดซ้ายล่าง
            fill.anchorMax = new Vector2(0f, 1f); // SuctionMinigame ปรับ anchorMax.x ตามเกจ 0..1
            fill.pivot = new Vector2(0f, 0.5f); // จุดหมุนชิดซ้าย
            fill.offsetMin = Vector2.zero; // ไม่มีระยะเว้น
            fill.offsetMax = Vector2.zero; // ไม่มีระยะเว้น
            AddImage(fill, sprites.BarFill, Color.white, true, false); // ภาพเนื้อหลอดสีเขียว

            // Touch tap button (positioned at runtime inside the safe margins of TapArea)
            RectTransform tapArea = CreateRect("TapArea", hud); // พื้นที่ปุ่มแตะ
            Stretch(tapArea); // เต็มจอ
            RectTransform tap = CreateRect("TapButton", tapArea); // ปุ่มแตะบนมือถือ
            PlaceCentered(tap, Vector2.zero, new Vector2(config.tapButtonSize, config.tapButtonSize)); // ขนาดจากค่าปรับแต่ง
            Image tapImage = AddImage(tap, sprites.RoundCream, Color.white, false, true); // ภาพปุ่มกลมสีครีม
            tapImage.preserveAspect = true; // คงสัดส่วน
            Button tapButton = tap.gameObject.AddComponent<Button>(); // ใช้แค่เปลี่ยนสีตอนกด การรับกดอยู่ใน SuctionMinigame
            tapButton.targetGraphic = tapImage; // ภาพที่เปลี่ยนสี
            Navigation nav = tapButton.navigation; // การเลื่อนโฟกัส
            nav.mode = Navigation.Mode.None; // ปิดการเลื่อนโฟกัส
            tapButton.navigation = nav; // ใส่ค่ากลับ
            Text tapLabel = CreateText("Label", tap, font, strings.tapButtonLabel, 64, TextAnchor.MiddleCenter, DarkBrownText); // ข้อความบนปุ่มแตะ
            Stretch(tapLabel.rectTransform); // เต็มปุ่ม
            tapLabel.rectTransform.offsetMin = new Vector2(0f, 16f); // ยกขึ้นเล็กน้อย
            tapLabel.fontStyle = FontStyle.Bold; // ตัวหนา
            tap.gameObject.SetActive(false); // ซ่อนปุ่มแตะไว้ก่อน
            hud.gameObject.SetActive(false); // ซ่อน HUD จนกว่าจะเริ่มดูด

            // --- Weather Collected screen
            RectTransform collectedHost = CreateRect("WeatherCollected", canvas); // หน้าจอเก็บสภาพอากาศได้แล้ว
            Stretch(collectedHost); // เต็มจอ
            WeatherCollectedScreen collected = collectedHost.gameObject.AddComponent<WeatherCollectedScreen>(); // สคริปต์หน้าจอ
            RectTransform collectedRoot = CreateOverlay("Root", collectedHost, 0.55f); // ชั้นมืดด้านหลัง
            RectTransform collectedCard = CreateCard("Card", collectedRoot, sprites.WoodPanel, new Vector2(0f, -20f), new Vector2(900f, 860f)); // การ์ดไม้
            Text cTitle = CreateHeader(collectedCard, sprites.Header, font, strings.weatherCollectedTitle); // ป้ายหัวข้อ
            Image cBottleImage = CreateFittedImage("Bottle", collectedCard, null, new Vector2(0f, 55f), new Vector2(340f, 380f)); // ภาพขวด (ใส่ตอนเล่น)
            Text cMapName = CreateBoldText("MapName", collectedCard, font, "", 56, TextAnchor.MiddleCenter, DarkBrownText, new Vector2(0f, -180f), new Vector2(800f, 80f)); // ชื่อแมพ
            Button continueButton = CreateTextButton("ContinueButton", collectedCard, sprites.ButtonBlue, font, strings.continueLabel, // ปุ่มไปต่อ
                new Vector2(0f, -285f), new Vector2(400f, 120f), Color.white, out Text continueLabel); // สูงขึ้น ไม่ชนขอบล่างของกรอบ
            SetRefs(collected, ("root", collectedRoot.gameObject), ("titleText", cTitle), ("bottleImage", cBottleImage), // ผูกค่าหน้าจอ
                ("mapNameText", cMapName), ("continueButton", continueButton), ("continueLabel", continueLabel)); // ผูกชื่อแมพและปุ่ม
            collectedRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- Complete screen
            RectTransform completeHost = CreateRect("StageComplete", canvas); // หน้าจอผ่านด่าน
            Stretch(completeHost); // เต็มจอ
            StageCompletePanel complete = completeHost.gameObject.AddComponent<StageCompletePanel>(); // สคริปต์หน้าจอ
            RectTransform completeRoot = CreateOverlay("Root", completeHost, 0.55f); // ชั้นมืดด้านหลัง
            RectTransform card = CreateCard("Card", completeRoot, sprites.WoodPanel, new Vector2(0f, -20f), new Vector2(1000f, 860f)); // การ์ดไม้
            Text sTitle = CreateHeader(card, sprites.Header, font, strings.stageCompleteTitle); // ป้ายหัวข้อ

            var stars = new Object[3]; // ภาพดาวสามดวง
            float[] starX = { -210f, 0f, 210f }; // ตำแหน่งแนวนอนของดาว
            float[] starY = { 127f, 147f, 127f }; // ดาวกลางสูงกว่าเล็กน้อย
            for (int i = 0; i < 3; i++) // สร้างดาวทีละดวง
            {
                stars[i] = CreateFittedImage("Star_" + (i + 1), card, sprites.Star, new Vector2(starX[i], starY[i]), new Vector2(160f, 160f)); // ภาพดาว
            }

            CreateStatRow(card, font, "Time", sprites.Stopwatch, strings.timeLabel, "00:00", -60f, out Text timeLabel, out Text timeValue); // แถวเวลาที่ใช้
            Image gemIcon = CreateStatRow(card, font, "KeyItem", sprites.Gem, strings.keyItemLabel, "0/1", -170f, out Text keyLabel, out Text keyValue); // แถวของสำคัญที่เก็บได้

            Button nextButton = CreateTextButton("NextButton", card, sprites.ButtonBlue, font, strings.nextLabel, // ปุ่มถัดไป
                new Vector2(0f, -290f), new Vector2(400f, 120f), Color.white, out Text nextLabel); // สูงขึ้น ไม่ชนขอบล่างของกรอบ
            SetRefs(complete, ("root", completeRoot.gameObject), ("titleText", sTitle), // ผูกค่าหน้าจอผ่านด่าน
                ("timeLabelText", timeLabel), ("timeValueText", timeValue), // ผูกแถวเวลา
                ("keyItemLabelText", keyLabel), ("keyItemValueText", keyValue), ("keyItemIcon", gemIcon), // ผูกแถวของสำคัญ
                ("nextButton", nextButton), ("nextLabel", nextLabel)); // ผูกปุ่มถัดไป
            SetRefArray(complete, "starImages", stars); // ผูกภาพดาว
            completeRoot.gameObject.SetActive(false); // ซ่อนไว้ก่อน

            // --- wire the minigame
            SetRefs(minigame, // ผูกค่าให้มินิเกม
                ("config", config), ("strings", strings), ("loop", loop), ("hudRoot", hud.gameObject), // ค่าปรับแต่ง ข้อความ ลูป และ HUD
                ("gaugeFill", fill), // เนื้อหลอดเกจ
                ("keyPromptRoot", keyPrompt.gameObject), ("keyCapText", keyText), ("promptText", prompt), ("titleText", title), // ป้ายกดปุ่มและหัวข้อ
                ("tapButton", tap), ("tapButtonLabel", tapLabel), // ปุ่มแตะ
                ("collectedScreen", collected), ("completePanel", complete)); // หน้าจอทั้งสอง
        }

        /// <summary>One "icon, label, value" row of the Complete card at height <paramref name="y"/>; returns the icon.</summary>
        private static Image CreateStatRow(RectTransform card, Font font, string name, Sprite icon, string labelText, string valueText, // สร้างแถว ไอคอน-ชื่อ-ค่า
            float y, out Text label, out Text value) // ความสูงของแถวและข้อความที่คืน
        {
            Image img = CreateFittedImage(name + "Icon", card, icon, new Vector2(-330f, y), new Vector2(96f, 96f)); // ไอคอนซ้ายสุด
            label = CreateBoldText(name + "Label", card, font, labelText, 48, TextAnchor.MiddleLeft, DarkBrownText, new Vector2(-30f, y), new Vector2(480f, 80f)); // ชื่อแถว
            value = CreateBoldText(name + "Value", card, font, valueText, 52, TextAnchor.MiddleRight, DarkBrownText, new Vector2(250f, y), new Vector2(300f, 80f)); // ค่าของแถว
            return img; // คืนไอคอน
        }

        private static Text CreateHeader(RectTransform card, Sprite headerSprite, Font font, string title) // สร้างป้ายหัวข้อบนการ์ด
        {
            RectTransform header = CreateRect("Header", card); // วัตถุป้าย
            PlaceCentered(header, new Vector2(0f, 420f), HeaderSize); // วางบนสุดของการ์ด
            AddImage(header, headerSprite, Color.white, false, false); // ภาพป้าย
            // White with a dark outline, kept inside the ribbon's flat face; long titles shrink to fit.
            Text text = CreateText("Title", header, font, title, 50, TextAnchor.MiddleCenter, Color.white); // ข้อความหัวข้อ
            Stretch(text.rectTransform); // เต็มป้าย
            PlaceOnHeaderFace(text.rectTransform); // ให้อยู่ในหน้าป้าย
            text.fontStyle = FontStyle.Bold; // ตัวหนา
            text.resizeTextForBestFit = true; // ย่อตัวอักษรให้พอดี
            text.resizeTextMinSize = 28; // ขนาดเล็กสุด
            text.resizeTextMaxSize = 50; // ขนาดใหญ่สุด
            AddOutline(text, true); // ขอบตัวอักษรหนา
            return text; // คืนข้อความ
        }

        /// <summary>Header signboard size: the v2 sprite's aspect (1200 x 369).</summary>
        internal static readonly Vector2 HeaderSize = new Vector2(760f, 234f); // ขนาดป้ายหัวข้อ

        /// <summary>Fits a title inside the header signboard's flat navy face (x 99-1101, y 143-298 of 1200 x 369).</summary>
        internal static void PlaceOnHeaderFace(RectTransform rt) // จัดข้อความให้อยู่ในหน้าป้าย
        {
            Stretch(rt); // เต็มป้ายก่อน
            rt.offsetMin = new Vector2(HeaderSize.x * 110f / 1200f, HeaderSize.y * (369f - 292f) / 369f); // เว้นขอบซ้ายและล่าง
            rt.offsetMax = new Vector2(-HeaderSize.x * 110f / 1200f, -HeaderSize.y * 150f / 369f); // เว้นขอบขวาและบน
        }

        /// <summary>A centred image that keeps its sprite's aspect.</summary>
        private static Image CreateFittedImage(string name, Transform parent, Sprite sprite, Vector2 position, Vector2 size) // สร้างภาพกลางที่คงสัดส่วน
        {
            RectTransform rt = CreateRect(name, parent); // วัตถุใหม่
            PlaceCentered(rt, position, size); // วางตำแหน่งและขนาด
            Image img = AddImage(rt, sprite, Color.white, false, false); // ใส่ภาพ
            img.preserveAspect = true; // คงสัดส่วน
            return img; // คืนภาพ
        }

        private static Text CreateBoldText(string name, Transform parent, Font font, string content, int fontSize, TextAnchor anchor, Color color, // สร้างข้อความตัวหนาวางกลาง
            Vector2 position, Vector2 size) // ตำแหน่งและขนาด
        {
            Text text = CreateText(name, parent, font, content, fontSize, anchor, color); // สร้างข้อความ
            PlaceCentered(text.rectTransform, position, size); // วางตำแหน่ง
            text.fontStyle = FontStyle.Bold; // ตัวหนา
            return text; // คืนข้อความ
        }

        private static void AddOutline(Text text, bool thick) // ใส่ขอบสีเข้มให้ตัวอักษร
        {
            Outline outline = text.gameObject.AddComponent<Outline>(); // เพิ่มขอบ
            outline.effectColor = OutlineColor; // สีขอบ
            if (thick) outline.effectDistance = new Vector2(3f, -3f); // ขอบหนาขึ้น
        }

        private static Button CreateTextButton(string name, Transform parent, Sprite sprite, Font font, string labelText, // สร้างปุ่มมีข้อความ
            Vector2 position, Vector2 size, Color textColor, out Text label) // ตำแหน่ง ขนาด สีตัวอักษร และข้อความที่คืน
        {
            RectTransform rt = CreateRect(name, parent); // วัตถุปุ่ม
            PlaceCentered(rt, position, size); // วางตำแหน่งและขนาด
            Image img = AddImage(rt, sprite, Color.white, true, true); // ภาพปุ่ม
            Button button = rt.gameObject.AddComponent<Button>(); // เพิ่มปุ่ม
            button.targetGraphic = img; // ภาพที่เปลี่ยนสีตอนกด
            ColorBlock colors = button.colors; // สีของปุ่มแต่ละสถานะ
            colors.disabledColor = new Color(0.75f, 0.75f, 0.75f, 1f); // สีตอนกดไม่ได้
            button.colors = colors; // ใส่ค่ากลับ
            label = CreateText("Label", rt, font, labelText, 52, TextAnchor.MiddleCenter, textColor); // ข้อความบนปุ่ม
            Stretch(label.rectTransform); // เต็มปุ่ม
            label.rectTransform.offsetMin = new Vector2(0f, 10f); // ยกขึ้นเพราะภาพปุ่มมีขอบล่าง
            label.fontStyle = FontStyle.Bold; // ตัวหนา
            return button; // คืนปุ่ม
        }

        /// <summary>Full-screen dim layer that also blocks clicks behind it.</summary>
        private static RectTransform CreateOverlay(string name, Transform parent, float alpha) // ชั้นมืดเต็มจอที่กันการคลิก
        {
            RectTransform rt = CreateRect(name, parent); // วัตถุใหม่
            Stretch(rt); // เต็มจอ
            AddImage(rt, null, new Color(0f, 0f, 0f, alpha), false, true); // สีดำโปร่งและรับคลิก
            return rt; // คืนชั้นมืด
        }

        private static RectTransform CreateCard(string name, Transform parent, Sprite sprite, Vector2 position, Vector2 size) // สร้างการ์ดพื้นหลัง
        {
            RectTransform rt = CreateRect(name, parent); // วัตถุใหม่
            PlaceCentered(rt, position, size); // วางตำแหน่งและขนาด
            AddImage(rt, sprite, Color.white, true, true); // ภาพการ์ด
            return rt; // คืนการ์ด
        }

        private static Image AddImage(RectTransform rt, Sprite sprite, Color color, bool sliced, bool raycast) // เพิ่มภาพให้วัตถุ UI
        {
            Image img = rt.gameObject.AddComponent<Image>(); // เพิ่ม Image
            img.sprite = sprite; // ใส่ Sprite
            img.color = color; // ใส่สี
            img.type = sliced && sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple; // ใช้ 9-slice เมื่อมีขอบ
            img.raycastTarget = raycast; // รับคลิกหรือไม่
            return img; // คืนภาพ
        }

        private static RectTransform CreateRect(string name, Transform parent) // สร้างวัตถุ UI เปล่า
        {
            GameObject go = new GameObject(name, typeof(RectTransform)); // วัตถุที่มี RectTransform
            go.transform.SetParent(parent, false); // ใส่ไว้ใต้พ่อ
            return (RectTransform)go.transform; // คืน RectTransform
        }

        private static void Stretch(RectTransform rt) // ยืดให้เต็มพ่อ
        {
            rt.anchorMin = Vector2.zero; // ยึดมุมซ้ายล่าง
            rt.anchorMax = Vector2.one; // ยึดมุมขวาบน
            rt.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            rt.offsetMin = Vector2.zero; // ไม่เว้นขอบ
            rt.offsetMax = Vector2.zero; // ไม่เว้นขอบ
        }

        private static void PlaceCentered(RectTransform rt, Vector2 position, Vector2 size) // วางกลางพ่อพร้อมเลื่อนและขนาด
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); // ยึดกลาง
            rt.pivot = new Vector2(0.5f, 0.5f); // จุดหมุนกลาง
            rt.sizeDelta = size; // ขนาด
            rt.anchoredPosition = position; // ตำแหน่ง
        }

        /// <summary>Anchored and pivoted at a screen corner (<paramref name="corner"/> 0/1 per axis), offset inward by <paramref name="offset"/>.</summary>
        private static void PlaceCorner(RectTransform rt, Vector2 corner, Vector2 offset, Vector2 size) // วางชิดมุมหรือขอบ
        {
            rt.anchorMin = rt.anchorMax = corner; // ยึดที่มุม
            rt.pivot = corner; // จุดหมุนที่มุม
            rt.sizeDelta = size; // ขนาด
            rt.anchoredPosition = offset; // ระยะเลื่อนจากมุม
        }

        private static Text CreateText(string name, Transform parent, Font font, string content, int size, TextAnchor anchor, Color color) // สร้างข้อความ
        {
            RectTransform rt = CreateRect(name, parent); // วัตถุใหม่
            Text text = rt.gameObject.AddComponent<Text>(); // เพิ่ม Text
            text.font = font; // ฟอนต์
            text.text = content; // ข้อความ
            text.fontSize = size; // ขนาดตัวอักษร
            text.alignment = anchor; // การจัดวาง
            text.color = color; // สี
            text.horizontalOverflow = HorizontalWrapMode.Overflow; // ล้นแนวนอนได้
            text.verticalOverflow = VerticalWrapMode.Overflow; // ล้นแนวตั้งได้
            text.raycastTarget = false; // ไม่รับคลิก
            return text; // คืนข้อความ
        }

        // ------------------------------------------------------------------ assets

        internal static SuctionConfig GetOrCreateConfig() // โหลดหรือสร้างค่าปรับแต่งการดูด
        {
            SuctionConfig config = AssetDatabase.LoadAssetAtPath<SuctionConfig>(ConfigPath); // โหลดไฟล์เดิม
            if (config != null) return config; // มีแล้วใช้ของเดิม (เก็บค่าที่ดีไซเนอร์ปรับ)

            config = ScriptableObject.CreateInstance<SuctionConfig>(); // สร้างใหม่
            config.maps = new SuctionMapSettings[MapColours.Length]; // ช่องค่าของแต่ละแมพ
            for (int i = 0; i < MapColours.Length; i++) // วนทุกแมพ
            {
                config.maps[i] = new SuctionMapSettings { mapId = MapColours[i].id, orbColor = MapColours[i].orb, streakColor = MapColours[i].streak }; // ใส่สีเริ่มต้น
            }
            AssetDatabase.CreateAsset(config, ConfigPath); // บันทึกเป็นไฟล์
            return config; // คืนค่าปรับแต่ง
        }

        private static T GetOrCreateAsset<T>(string path) where T : ScriptableObject // โหลดหรือสร้างไฟล์ข้อมูล
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path); // โหลดไฟล์เดิม
            if (asset != null) return asset; // มีแล้วใช้ของเดิม
            asset = ScriptableObject.CreateInstance<T>(); // สร้างใหม่
            AssetDatabase.CreateAsset(asset, path); // บันทึกเป็นไฟล์
            return asset; // คืนไฟล์
        }

        /// <summary>
        /// The empty bottle Sam holds is open: a copy of Bottle.prefab whose mesh has the cork removed
        /// (every triangle above <see cref="CorkStartFraction"/> of the model's height). The original model
        /// and prefab are not changed. Returns the original when the copy cannot be made.
        /// </summary>
        internal static GameObject GetOrCreateOpenBottlePrefab() // โหลดหรือสร้างขวดเปิดจุก
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(OpenBottlePrefabPath); // หาขวดเปิดจุกเดิม
            if (existing != null) return existing; // มีแล้วใช้เลย
            var original = AssetDatabase.LoadAssetAtPath<GameObject>(BottlePrefabPath); // โหลดขวดต้นฉบับ
            if (original == null) return null; // ไม่มีขวดเลย
            MeshFilter sourceFilter = original.GetComponentInChildren<MeshFilter>(true); // หา Mesh ของขวด
            if (sourceFilter == null || sourceFilter.sharedMesh == null) return original; // ไม่มี Mesh ใช้ต้นฉบับ

            Mesh source = sourceFilter.sharedMesh; // Mesh ต้นฉบับ
            Vector3[] vertices = source.vertices; // จุดของ Mesh
            int[] triangles = source.triangles; // สามเหลี่ยมของ Mesh
            float bottom = source.bounds.min.z, top = source.bounds.max.z; // ก้นขวดและปากขวด
            float cut = bottom + (top - bottom) * CorkStartFraction; // ความสูงที่จุกเริ่ม
            var kept = new System.Collections.Generic.List<int>(triangles.Length); // สามเหลี่ยมที่เก็บไว้
            for (int t = 0; t < triangles.Length; t += 3) // วนทีละสามเหลี่ยม
            {
                float centreZ = (vertices[triangles[t]].z + vertices[triangles[t + 1]].z + vertices[triangles[t + 2]].z) / 3f; // ความสูงกลางสามเหลี่ยม
                if (centreZ >= cut) continue; // เป็นจุก ตัดทิ้ง
                kept.Add(triangles[t]); kept.Add(triangles[t + 1]); kept.Add(triangles[t + 2]); // เก็บสามเหลี่ยมนี้
            }

            var open = Object.Instantiate(source); // คัดลอก Mesh
            open.name = "Bottle_Open"; // ตั้งชื่อ
            open.subMeshCount = 1; // ใช้ชิ้นย่อยเดียว
            open.SetTriangles(kept, 0); // ใส่สามเหลี่ยมที่ไม่มีจุก
            open.RecalculateBounds(); // คำนวณกล่องครอบใหม่
            AssetDatabase.CreateAsset(open, OpenBottleMeshPath); // บันทึก Mesh

            GameObject copy = (GameObject)PrefabUtility.InstantiatePrefab(original); // วางขวดต้นฉบับชั่วคราว
            PrefabUtility.UnpackPrefabInstance(copy, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction); // แยกออกจาก Prefab เดิม
            copy.GetComponentInChildren<MeshFilter>(true).sharedMesh = open; // เปลี่ยนเป็น Mesh ไม่มีจุก
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(copy, OpenBottlePrefabPath); // บันทึกเป็น Prefab ใหม่
            Object.DestroyImmediate(copy); // ลบของชั่วคราว
            Debug.Log("[SuctionStageBuilder] Made the open bottle (" + (triangles.Length - kept.Count) / 3 + " cork triangles removed): " + OpenBottlePrefabPath); // แจ้งว่าสร้างเสร็จ
            return saved != null ? saved : original; // คืนขวดใหม่หรือต้นฉบับ
        }

        /// <summary>URP Lit, transparent, glossy: the see-through weather orb. Its colour is set per map at runtime.</summary>
        private static Material GetOrCreateOrbMaterial() // Material ลูกแก้วใสเงา
        {
            Material mat = GetOrCreateMaterial(OrbMaterialPath, "Universal Render Pipeline/Lit"); // โหลดหรือสร้าง
            MakeTransparent(mat, false); // ทำให้โปร่งใสแบบปกติ
            mat.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.55f)); // สีขาวโปร่งครึ่งหนึ่ง
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.85f); // ผิวมันวาว
            EditorUtility.SetDirty(mat); // บอกว่าไฟล์เปลี่ยน
            return mat; // คืน Material
        }

        /// <summary>URP Particles/Unlit, additive, untextured: thin glowing streaks (colour comes from the particles).</summary>
        internal static Material GetOrCreateStreakMaterial() // Material เส้นแสงเรืองแบบบวกแสง
        {
            Material mat = GetOrCreateMaterial(StreakMaterialPath, "Universal Render Pipeline/Particles/Unlit"); // โหลดหรือสร้าง
            MakeTransparent(mat, true); // ทำให้โปร่งใสแบบบวกแสง
            mat.SetColor("_BaseColor", Color.white); // สีขาว (สีจริงมาจากอนุภาค)
            EditorUtility.SetDirty(mat); // บอกว่าไฟล์เปลี่ยน
            return mat; // คืน Material
        }

        private static Material GetOrCreateMaterial(string path, string shaderName) // โหลดหรือสร้าง Material ด้วย Shader ที่ระบุ
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path); // โหลดไฟล์เดิม
            if (mat != null) return mat; // มีแล้วใช้เลย
            Shader shader = Shader.Find(shaderName); // หา Shader
            if (shader == null) // ไม่เจอ Shader
            {
                Debug.LogWarning("[SuctionStageBuilder] Shader not found: " + shaderName + " (is URP installed?)"); // เตือนว่าอาจไม่มี URP
                shader = Shader.Find("Sprites/Default"); // ใช้ Shader สำรอง
            }
            mat = new Material(shader); // สร้าง Material
            AssetDatabase.CreateAsset(mat, path); // บันทึกเป็นไฟล์
            return mat; // คืน Material
        }

        /// <summary>Sets URP's transparent surface options from script (what the material inspector would set).</summary>
        private static void MakeTransparent(Material mat, bool additive) // ตั้งค่าโปร่งใสของ URP
        {
            SetFloatIfPresent(mat, "_Surface", 1f); // ผิวแบบโปร่งใส
            SetFloatIfPresent(mat, "_Blend", additive ? 2f : 0f); // 2 = บวกแสง, 0 = อัลฟาปกติ
            SetFloatIfPresent(mat, "_SrcBlend", (float)BlendMode.SrcAlpha); // ผสมสีต้นทางตามอัลฟา
            SetFloatIfPresent(mat, "_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha); // ผสมสีปลายทาง
            SetFloatIfPresent(mat, "_SrcBlendAlpha", (float)BlendMode.One); // ผสมอัลฟาต้นทาง
            SetFloatIfPresent(mat, "_DstBlendAlpha", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha); // ผสมอัลฟาปลายทาง
            SetFloatIfPresent(mat, "_ZWrite", 0f); // ไม่เขียนความลึก
            SetFloatIfPresent(mat, "_AlphaClip", 0f); // ไม่ตัดอัลฟา
            SetFloatIfPresent(mat, "_Cull", (float)CullMode.Back); // ไม่วาดด้านหลัง
            mat.SetOverrideTag("RenderType", "Transparent"); // แท็กว่าโปร่งใส
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); // เปิดโหมดโปร่งใสใน Shader
            mat.DisableKeyword("_ALPHATEST_ON"); // ปิดการตัดอัลฟา
            mat.renderQueue = (int)RenderQueue.Transparent; // วาดในคิวของโปร่งใส
        }

        private static void SetFloatIfPresent(Material mat, string property, float value) // ตั้งค่าเมื่อ Material มีค่านั้น
        {
            if (mat.HasProperty(property)) mat.SetFloat(property, value); // มีค่าก็ตั้ง
        }

        private static UiSprites LoadUiSprites() => new UiSprites // โหลด Sprite ทั้งหมดของ UI
        {
            WoodPanel = LoadSprite(WoodPanelPath), // แผ่นไม้ใหญ่
            Header = LoadSprite(HeaderPath), // ป้ายหัวข้อ
            RoundWood = LoadSprite(RoundWoodPath), // ปุ่มกลมไม้
            RoundCream = LoadSprite(RoundCreamPath), // ปุ่มกลมครีม
            ButtonBlue = LoadSprite(ButtonBluePath), // ปุ่มสีเขียว
            BarBackground = LoadSprite(BarBackgroundPath), // กรอบหลอดเกจ
            BarFill = LoadSprite(BarFillPath), // เนื้อหลอดเกจ
            Star = LoadSprite(IconStarPath), // ไอคอนดาว
            Stopwatch = LoadSprite(IconStopwatchPath), // ไอคอนนาฬิกา
            Gem = LoadSprite(IconGemPath), // ไอคอนคริสตัล
        };

        /// <summary>Loads a UI sprite. All of them live under Assets/Art/UI/, whose import settings (borders) UiSheetImporter owns.</summary>
        private static Sprite LoadSprite(string path) // โหลด Sprite จากไฟล์
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path); // โหลด Sprite
            if (sprite == null) Debug.LogWarning("[SuctionStageBuilder] Sprite not found: " + path); // เตือนเมื่อไม่เจอ
            return sprite; // คืน Sprite
        }

        private static void EnsureFolder(string path) // สร้างโฟลเดอร์ถ้ายังไม่มี
        {
            if (AssetDatabase.IsValidFolder(path)) return; // มีแล้วก็จบ
            int slash = path.LastIndexOf('/'); // ตำแหน่ง / สุดท้าย
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1)); // สร้างโฟลเดอร์ในโฟลเดอร์แม่
        }

        // ------------------------------------------------------------------ serialization helpers

        private static void SetRefs(Object target, params (string field, Object value)[] values) // ใส่ค่าอ้างอิงให้ฟิลด์ที่บันทึกได้
        {
            SerializedObject so = new SerializedObject(target); // เปิดค่าที่บันทึกของวัตถุ
            foreach ((string field, Object value) in values) // วนทุกคู่ ชื่อฟิลด์-ค่า
            {
                SerializedProperty prop = so.FindProperty(field); // หาฟิลด์
                if (prop == null) // ไม่เจอฟิลด์
                {
                    Debug.LogError("[SuctionStageBuilder] Missing serialized field '" + field + "' on " + target.GetType().Name); // แจ้งข้อผิดพลาด
                    continue; // ข้ามไป
                }
                prop.objectReferenceValue = value; // ใส่ค่า
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }

        private static void SetRefArray(Object target, string field, Object[] values) // ใส่รายการอ้างอิงให้ฟิลด์อาร์เรย์
        {
            SerializedObject so = new SerializedObject(target); // เปิดค่าที่บันทึกของวัตถุ
            SerializedProperty prop = so.FindProperty(field); // หาฟิลด์อาร์เรย์
            prop.arraySize = values.Length; // ตั้งขนาดอาร์เรย์
            for (int i = 0; i < values.Length; i++) // วนทุกช่อง
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i]; // ใส่ค่าแต่ละช่อง
            }
            so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
        }
    }
}
#endif
```

</details>

<details>
<summary><b>TimerStyleApplier.cs</b> (75 บรรทัด)</summary>

```csharp
using UnityEditor; // เครื่องมือของ Editor
using UnityEditor.SceneManagement; // เปิดและบันทึกฉาก
using UnityEngine; // API หลักของ Unity
using UnityEngine.UI; // Text, Image, Shadow
using WeatherForSale.Suction; // SuctionStage

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor
{
    /// <summary>
    /// Gives the timer of every existing obby scene the small wooden plate of the boss arena, in place (no course is
    /// rebuilt). New builds get the same plate from <see cref="ObbyTestSceneBuilder"/>.
    /// </summary>
    public static class TimerStyleApplier // ใส่ป้ายไม้ให้ตัวจับเวลา
    {
        /// <summary>Menu entry.</summary>
        [MenuItem("Weather For Sale/Apply Small Timer To Obby Scenes")] // เมนูใน Editor
        public static void Apply() // ใส่ป้ายให้ทุกฉากด่าน
        {
            Sprite plateSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Sheet/CapsuleWood.png"); // รูปป้ายไม้
            foreach (string guid in AssetDatabase.FindAssets("t:Scene Obby_", new[] { "Assets/Scenes" })) // หาฉากด่านทั้งหมด
            {
                string path = AssetDatabase.GUIDToAssetPath(guid); // ที่อยู่ฉาก
                if (!path.Contains("/Obby_")) continue; // ไม่ใช่ฉากด่านก็ข้าม
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single); // เปิดฉาก
                Text timer = null; // ตัวจับเวลาที่หาเจอ
                foreach (Text t in Object.FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None)) // วนทุกข้อความ
                {
                    if (t.name == "TimerText") { timer = t; break; } // เจอตัวจับเวลาแล้วหยุด
                }
                if (timer == null) { Debug.LogWarning("[TimerStyleApplier] No TimerText in " + path); continue; } // ไม่มีตัวจับเวลา
                if (timer.transform.parent != null && timer.transform.parent.name == "TimerPlate") { Debug.Log("[TimerStyleApplier] " + path + " already styled."); continue; } // ใส่ป้ายไปแล้ว

                var plateGo = new GameObject("TimerPlate", typeof(RectTransform), typeof(Image)); // ป้ายไม้
                plateGo.transform.SetParent(timer.transform.parent, false); // อยู่ใน Canvas เดียวกับตัวจับเวลา
                plateGo.transform.SetSiblingIndex(timer.transform.GetSiblingIndex()); // ลำดับเดียวกับตัวจับเวลา
                var plate = (RectTransform)plateGo.transform; // ตำแหน่งแบบ UI
                plate.anchorMin = plate.anchorMax = new Vector2(0.5f, 1f); // ยึดกลางบน
                plate.pivot = new Vector2(0.5f, 1f); // จุดหมุนกลางบน
                plate.anchoredPosition = new Vector2(0f, -12f); // ห่างขอบบนเล็กน้อย
                plate.sizeDelta = ObbyTestSceneBuilder.TimerPlateSize; // ขนาดป้าย
                var image = plateGo.GetComponent<Image>(); // รูปของป้าย
                image.sprite = plateSprite; // ใส่รูปไม้
                image.type = Image.Type.Sliced; // ยืดแบบ 9-slice
                image.raycastTarget = false; // ไม่รับคลิก

                var rt = timer.rectTransform; // ตำแหน่งตัวจับเวลา
                rt.SetParent(plate, false); // ย้ายเข้าไปในป้าย
                rt.anchorMin = Vector2.zero; // ยึดมุมซ้ายล่าง
                rt.anchorMax = Vector2.one; // ยึดมุมขวาบน
                rt.offsetMin = rt.offsetMax = Vector2.zero; // ยืดเต็มป้าย
                timer.fontSize = ObbyTestSceneBuilder.TimerFontSize; // ขนาดตัวอักษร
                timer.alignment = TextAnchor.MiddleCenter; // จัดกึ่งกลาง
                timer.fontStyle = FontStyle.Bold; // ตัวหนา
                var shadow = timer.GetComponent<Shadow>(); // เงาตัวอักษร
                if (shadow != null) shadow.effectDistance = new Vector2(2f, -2f); // ระยะเงา

                // ตอนดูดตัวจับเวลาถูกซ่อน ตอนนี้ต้องซ่อนทั้งป้ายแทน
                foreach (SuctionStage stage in Object.FindObjectsByType<SuctionStage>(FindObjectsInactive.Include, FindObjectsSortMode.None)) // วนทุกช่วงดูด
                {
                    var so = new SerializedObject(stage); // เปิดค่าที่บันทึกได้
                    SerializedProperty list = so.FindProperty("hideDuringSuction"); // รายการที่ซ่อนตอนดูด
                    for (int i = 0; i < list.arraySize; i++) // วนทุกช่อง
                    {
                        SerializedProperty item = list.GetArrayElementAtIndex(i); // ช่องที่ i
                        if (item.objectReferenceValue == timer.gameObject) item.objectReferenceValue = plateGo; // เปลี่ยนตัวจับเวลาเป็นป้าย
                    }
                    so.ApplyModifiedPropertiesWithoutUndo(); // บันทึกค่า
                }
                EditorSceneManager.MarkSceneDirty(scene); // ทำเครื่องหมายว่าฉากเปลี่ยน
                EditorSceneManager.SaveScene(scene); // บันทึกฉาก
                Debug.Log("[TimerStyleApplier] Styled " + path); // แจ้งผล
            }
        }
    }
}
```

</details>

<details>
<summary><b>TownDressing.cs</b> (68 บรรทัด)</summary>

```csharp
using UnityEngine; // API หลักของ Unity
using UnityEngine.Rendering; // ตั้งค่าเงา

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor
{
    /// <summary>
    /// Places the storybook-town Meshy models (Assets/Art/Props/Town/&lt;Model&gt;/: houses, towers, street lamps,
    /// fountain, market stalls, flower barrels) for the Shop backdrop and the Tempest arena. Visual only, no colliders.
    /// A model that is not downloaded is skipped.
    /// </summary>
    internal static class TownDressing // วางของตกแต่งเมือง
    {
        /// <summary>One town piece: which model, where its bottom centre stands, which way it faces, how tall.</summary>
        internal readonly struct Piece // ชิ้นส่วนเมืองหนึ่งชิ้น
        {
            public readonly string Model; // ชื่อโมเดล
            public readonly Vector3 Position; // จุดกึ่งกลางฐาน
            public readonly float Yaw; // มุมหันหน้า
            public readonly float Height; // ความสูง (ม.)

            public Piece(string model, float x, float y, float z, float yaw, float height) // สร้างชิ้นส่วน
            {
                Model = model; // เก็บชื่อโมเดล
                Position = new Vector3(x, y, z); // เก็บตำแหน่ง
                Yaw = yaw; // เก็บมุม
                Height = height; // เก็บความสูง
            }
        }

        /// <summary>Extra turn so a model's door / front faces the way <see cref="Piece.Yaw"/> says (Meshy fronts face -Z).</summary>
        private const float ModelFrontYaw = 0f; // มุมชดเชยด้านหน้าโมเดล

        /// <summary>
        /// Places every piece under a new <paramref name="rootName"/> object. The first <paramref name="lampLights"/>
        /// street lamps also get a warm point light in their lanterns.
        /// </summary>
        public static GameObject Place(Transform parent, string rootName, Piece[] pieces, int lampLights = 0, // วางทุกชิ้น
            float lampLightIntensity = 2.2f, float lampLightRange = 9f) // ความแรงและระยะไฟตะเกียง
        {
            var root = new GameObject(rootName); // กลุ่มของเมือง
            root.transform.SetParent(parent, false); // ใส่ใต้พ่อ
            int lightsLeft = lampLights; // จำนวนไฟที่ยังใส่ได้
            foreach (Piece piece in pieces) // วางทีละชิ้น
            {
                MeshyPropBaker.PropMesh prop = MeshyPropBaker.BakeProp("Town/" + piece.Model, piece.Model, MeshyPropBaker.ZUp); // โหลด Props/Town/<Model>/<Model>.fbx
                if (prop == null) continue; // ไม่มีโมเดลก็ข้าม
                var holder = new GameObject(piece.Model); // ตัวถือชิ้นส่วน
                holder.transform.SetParent(root.transform, false); // ใส่ในกลุ่ม
                holder.transform.SetPositionAndRotation(piece.Position, Quaternion.Euler(0f, piece.Yaw + ModelFrontYaw, 0f)); // ตำแหน่งและมุม
                GameObject mesh = MeshyPropBaker.PlaceProp(prop, piece.Model + "_Mesh", holder.transform, Vector3.zero, new Vector3(0f, piece.Height, 0f)); // วางโมเดลตามความสูง
                mesh.GetComponent<MeshRenderer>().shadowCastingMode = piece.Height > 6f ? ShadowCastingMode.Off : ShadowCastingMode.On; // ตึกใหญ่ไม่ทอดเงา (ประหยัดบน WebGL)

                if (piece.Model != "StreetLamp" || lightsLeft <= 0) continue; // ใส่ไฟเฉพาะเสาไฟที่ยังมีโควตา
                lightsLeft--; // ใช้โควตาไฟหนึ่งดวง
                var lightGo = new GameObject("LanternLight"); // วัตถุไฟตะเกียง
                lightGo.transform.SetParent(holder.transform, false); // ใส่ในเสาไฟ
                lightGo.transform.localPosition = new Vector3(0f, piece.Height * 0.82f, 0f); // ความสูงตรงตะเกียง
                var light = lightGo.AddComponent<Light>(); // เพิ่มแสง
                light.type = LightType.Point; // แสงจุด
                light.color = new Color(1f, 0.78f, 0.45f); // สีอุ่น
                light.intensity = lampLightIntensity; // ความแรง
                light.range = lampLightRange; // ระยะส่อง
                light.shadows = LightShadows.None; // ไม่มีเงา
            }
            return root; // คืนกลุ่มของเมือง
        }
    }
}
```

</details>

<details>
<summary><b>UiSheetImporter.cs</b> (82 บรรทัด)</summary>

```csharp
using System.Collections.Generic; // ใช้ Dictionary
using System.IO; // ใช้ Path อ่านชื่อไฟล์
using UnityEditor; // เครื่องมือของ Editor
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor
{
    /// <summary>
    /// Sets the import settings of the sliced UI sprite sheet (Assets/Art/UI/Sheet) and the other UI art:
    /// Sprite, no mip maps, uncompressed with bilinear filtering (block compression broke the small pieces' edges
    /// when scaled up), and 9-slice borders on the stretchable panels, buttons and bars.
    /// The pieces were cut from Docs/Reference/Weather for Sale UI Sprite Sheet.png.
    /// </summary>
    public static class UiSheetImporter // ตั้งค่านำเข้ารูป UI
    {
        private const string Folder = "Assets/Art/UI/Sheet"; // โฟลเดอร์ชีต UI
        private const string LogoPath = "Assets/Art/UI/WeatherForSale_Logo.png"; // โลโก้เกม

        // ขอบ 9-slice เป็น (ซ้าย, ล่าง, ขวา, บน) หน่วยพิกเซล
        private static readonly Dictionary<string, Vector4> Borders = new Dictionary<string, Vector4> // ขอบของแต่ละรูป
        {
            // UI v2: ปุ่มไม้น้ำผึ้งและปุ่มเขียวใบไม้ กว้าง 760 px ล็อกแค่ปลายมน
            { "BtnWoodA", new Vector4(100, 0, 100, 0) }, { "BtnWoodB", new Vector4(100, 0, 100, 0) }, { "BtnGrey", new Vector4(44, 30, 44, 30) }, // ปุ่มไม้และปุ่มเทา
            { "BtnBlueA", new Vector4(100, 0, 100, 0) }, { "BtnBlueB", new Vector4(100, 0, 100, 0) }, { "BtnBlueGrey", new Vector4(44, 30, 44, 30) }, // ปุ่มเขียวและปุ่มเทา
            // แผ่นกระดาษ v2 1200 x 740: กรอบไม้ 78-82 px ด้านบนมีตรา 152 px
            { "PanelLarge", new Vector4(80, 75, 82, 152) }, { "PanelSmall", new Vector4(80, 75, 82, 152) }, // แผ่นป้ายใหญ่/เล็ก
            { "DialogFrame", new Vector4(54, 54, 54, 54) }, // กรอบกล่องข้อความแบบแรก (ผู้ใช้เลือก)
            { "AchievementRow", new Vector4(40, 28, 40, 28) }, { "CapsuleWood", new Vector4(38, 30, 38, 30) }, // แถวความสำเร็จ และแคปซูลไม้
            { "CapsuleSmall", new Vector4(30, 24, 30, 24) }, { "WoodBarLong", new Vector4(40, 24, 40, 24) }, // แคปซูลเล็ก และแถบไม้ยาว
            { "WoodBarSmall", new Vector4(30, 20, 30, 20) }, { "SliderTrack", new Vector4(30, 18, 30, 18) }, // แถบไม้สั้น และรางสไลเดอร์
            { "PlayerFrame", new Vector4(70, 30, 70, 30) }, { "PlayerFillGreen", new Vector4(30, 20, 30, 20) }, { "PlayerEmpty", new Vector4(30, 20, 30, 20) }, // แถบเลือดผู้เล่น
        };

        // ปุ่ม v2 วาดครึ่งขนาด: ปลายมน 100 px กินแค่ 50 หน่วยบนปุ่มสูง 100-120 หน่วย
        private static readonly Dictionary<string, float> PixelsPerUnit = new Dictionary<string, float> // พิกเซลต่อหน่วยที่ไม่ใช่ 100
        {
            { "BtnWoodA", 200f }, { "BtnWoodB", 200f }, { "BtnBlueA", 200f }, { "BtnBlueB", 200f }, // ปุ่ม v2 ทั้งสี่
        };

        /// <summary>Menu entry: (re)applies the import settings.</summary>
        [MenuItem("Weather For Sale/Apply UI Sheet Import Settings")] // เมนูใน Editor
        public static void Apply() // ตั้งค่านำเข้าทั้งหมด
        {
            ConfigureFolder(Folder, true); // ชีต UI (ใช้ขอบตามตาราง)
            Configure(LogoPath, Vector4.zero); // โลโก้
            ConfigureFolder("Assets/Art/UI/Boss", true); // รูป UI ของบอส (ใช้ขอบตามตาราง)
            Configure("Assets/Art/UI/Button_Start.png", Vector4.zero); // ปุ่มเริ่ม
            Configure("Assets/Art/UI/Button_Quit.png", Vector4.zero); // ปุ่มออก
            ConfigureFolder("Assets/Art/UI/Maps", false); // รูปแผนที่ (ไม่มีขอบ)
            ConfigureFolder("Assets/Art/UI/Bottles", false); // รูปขวด (ไม่มีขอบ)
            AssetDatabase.SaveAssets(); // บันทึก asset
            AssetDatabase.Refresh(); // รีเฟรชโปรเจกต์
        }

        private static void ConfigureFolder(string folder, bool useBorders) // ตั้งค่าทุกรูปในโฟลเดอร์
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { folder })) // วนทุกรูป
            {
                string path = AssetDatabase.GUIDToAssetPath(guid); // ที่อยู่รูป
                Vector4 border = Vector4.zero; // ขอบเริ่มต้นไม่มี
                if (useBorders) Borders.TryGetValue(Path.GetFileNameWithoutExtension(path), out border); // หาขอบจากตาราง
                Configure(path, border); // ตั้งค่ารูปนี้
            }
        }

        private static void Configure(string path, Vector4 border) // ตั้งค่านำเข้ารูปเดียว
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter; // ตัวนำเข้ารูป
            if (importer == null) return; // ไม่ใช่รูปก็เลิก
            importer.textureType = TextureImporterType.Sprite; // เป็น Sprite
            importer.spriteImportMode = SpriteImportMode.Single; // Sprite เดี่ยว
            importer.alphaIsTransparency = true; // alpha เป็นความโปร่งใส
            importer.mipmapEnabled = false; // ปิด mipmap
            importer.maxTextureSize = 2048; // ขนาดสูงสุด
            importer.spritePixelsPerUnit = PixelsPerUnit.TryGetValue(Path.GetFileNameWithoutExtension(path), out float ppu) ? ppu : 100f; // พิกเซลต่อหน่วย
            importer.spriteBorder = border; // ขอบ 9-slice
            importer.textureCompression = TextureImporterCompression.Uncompressed; // ไม่บีบอัด
            importer.filterMode = FilterMode.Bilinear; // กรองแบบ bilinear
            importer.SaveAndReimport(); // นำเข้าใหม่
        }
    }
}
```

</details>

<details>
<summary><b>WebGlBuilder.cs</b> (71 บรรทัด)</summary>

```csharp
using System.IO; // จัดการไฟล์และโฟลเดอร์
using System.Linq; // ใช้ Where/Select
using UnityEditor; // เครื่องมือของ Editor
using UnityEditor.Build.Reporting; // รายงานผลการบิลด์
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor
{
    /// <summary>
    /// Builds the game for WebGL (itch.io / a phone browser) into <c>Builds/WebGL</c> with Brotli compression and the
    /// decompression fallback on (some static servers skip the Content-Encoding header), using the enabled Build
    /// Settings scenes, then zips it for itch.io.
    /// Menu: Weather For Sale / Build WebGL. Batch: <c>-executeMethod WeatherForSale.EditorTools.WebGlBuilder.BuildFromCommandLine</c>.
    /// Implements: story-001 criterion 7 (WebGL build to test on PC and phone).
    /// </summary>
    public static class WebGlBuilder // ตัวบิลด์เว็บ
    {
        private const string OutputFolder = "Builds/WebGL"; // โฟลเดอร์ผลลัพธ์ของเว็บบิลด์
        private const string ItchZip = "Builds/WeatherForSale_itch.zip"; // zip พร้อมอัปโหลด itch.io (index.html อยู่ชั้นบนสุด)

        /// <summary>Clears the saved progress on this machine, so the next play starts like a brand-new player.</summary>
        [MenuItem("Weather For Sale/Reset Saved Progress (new player)")] // เมนูล้างเซฟ
        public static void ResetSavedProgress() // ล้างความคืบหน้าที่บันทึกไว้
        {
            PlayerPrefs.DeleteKey(WeatherForSale.Progress.ProgressService.StorageKey); // ลบเซฟในเครื่องนี้ (Editor เก็บใน PlayerPrefs)
            PlayerPrefs.Save(); // บันทึกการลบทันที
            Debug.Log("[WebGlBuilder] Saved progress cleared: Stage, the secret boss and every achievement are locked again."); // แจ้งผลใน Console
        }

        /// <summary>Menu entry: starts the build after the current editor operation finishes.</summary>
        [MenuItem("Weather For Sale/Build WebGL")] // เมนูบิลด์เว็บ
        public static void BuildFromMenu() => EditorApplication.delayCall += () => Build(); // รอ Editor ว่างแล้วค่อยบิลด์

        /// <summary>Batch-mode entry point. Exits non-zero on failure.</summary>
        public static void BuildFromCommandLine() => EditorApplication.Exit(Build() ? 0 : 1); // บิลด์แล้วปิดพร้อมรหัสผล

        /// <summary>Applies the WebGL settings and builds. Returns true on success.</summary>
        public static bool Build() // ตั้งค่าและบิลด์
        {
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli; // บีบอัดแบบ Brotli
            PlayerSettings.WebGL.decompressionFallback = true; // คลายบีบอัดเองถ้าเซิร์ฟเวอร์ไม่ส่ง header
            PlayerSettings.WebGL.dataCaching = true; // เก็บแคชข้อมูลในเบราว์เซอร์
            PlayerSettings.productName = "Weather For Sale"; // ชื่อเกมบนแท็บเบราว์เซอร์และหน้าโหลด

            string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(); // ฉากที่เปิดใช้
            if (scenes.Length == 0) // ไม่มีฉาก
            {
                Debug.LogError("[WebGlBuilder] No enabled scenes in the Build Settings."); // แจ้งข้อผิดพลาด
                return false; // บิลด์ไม่ได้
            }

            Directory.CreateDirectory(OutputFolder); // สร้างโฟลเดอร์ผลลัพธ์
            var options = new BuildPlayerOptions // ตัวเลือกการบิลด์
            {
                scenes = scenes, // ฉากที่จะบิลด์
                locationPathName = OutputFolder, // ที่เก็บผลลัพธ์
                target = BuildTarget.WebGL, // เป้าหมาย WebGL
                targetGroup = BuildTargetGroup.WebGL, // กลุ่ม WebGL
                options = BuildOptions.None, // ไม่มีตัวเลือกพิเศษ
            };
            BuildSummary summary = BuildPipeline.BuildPlayer(options).summary; // บิลด์และอ่านสรุปผล
            Debug.Log("[WebGlBuilder] " + summary.result + " in " + summary.totalTime.TotalSeconds.ToString("0") + " s, " // แจ้งผล เวลา
                      + (summary.totalSize / (1024 * 1024)) + " MB, " + summary.totalErrors + " errors -> " + OutputFolder); // ขนาดและจำนวนข้อผิดพลาด
            if (summary.result != BuildResult.Succeeded) return false; // บิลด์ไม่ผ่าน ไม่ต้องทำ zip
            if (File.Exists(ItchZip)) File.Delete(ItchZip); // ลบ zip เก่าก่อน
            System.IO.Compression.ZipFile.CreateFromDirectory(OutputFolder, ItchZip); // zip ทั้งโฟลเดอร์ให้ index.html อยู่ชั้นบนสุด
            Debug.Log("[WebGlBuilder] itch.io upload ready: " + Path.GetFullPath(ItchZip)); // บอกที่อยู่ไฟล์ zip
            return true; // สำเร็จ
        }
    }
}
```

</details>


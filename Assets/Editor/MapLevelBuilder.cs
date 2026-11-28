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

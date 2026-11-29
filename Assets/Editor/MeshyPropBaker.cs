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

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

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

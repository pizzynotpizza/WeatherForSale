using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// สิ่งที่ท่าโจมตีขอจากสนามได้: ตำแหน่งต่างๆ, ที่สร้างรูปเตือน และวิธีทำร้ายผู้เล่น.
    /// <see cref="BossFightController"/> เป็นตัว implement; ท่าโจมตีไม่แตะ object ในฉากเอง.
    /// </summary>
    public interface IBossArena // สัญญาระหว่างท่าโจมตีกับสนาม
    {
        /// <summary>กึ่งกลางพื้นสนาม (ระดับผิวพื้น).</summary>
        Vector3 Center { get; } // จุดกลางสนาม

        /// <summary>รัศมีพื้นที่เดินได้ (เมตร).</summary>
        float Radius { get; } // รัศมีสนาม

        /// <summary>ความสูงเหนือ <see cref="Center"/> ที่รูปเตือนวางอยู่ (เมตร).</summary>
        float WarningHeight { get; } // ความสูงของรูปเตือนเหนือพื้น

        /// <summary>Transform ของผู้เล่น (ตำแหน่งเท้า).</summary>
        Transform Player { get; } // ตัวผู้เล่น

        /// <summary>Transform ของบอส (กลางลำตัว). ท่าขยับบอสด้านข้างได้; มันจะกลับกลางเอง.</summary>
        Transform Boss { get; } // ตัวบอส

        /// <summary>ความสูงพักของบอสตั้งแต่เริ่มสู้; ทุกท่ารักษาค่านี้.</summary>
        float BossRestHeight { get; } // ความสูงปกติของบอส

        /// <summary>ตั้งความสูงกลางตัวบอสเหนือพื้น (บอสค่อยๆ ลอยไป).</summary>
        void SetBossHeight(float centreHeight); // สั่งบอสลอยไปความสูงนี้

        /// <summary>บอกบอสว่าท่าปัจจุบันขยับมันเอง (ท่าพุ่ง) จึงห้ามลอยกลับกลาง.</summary>
        void SetBossMoving(bool moving); // เปิด/ปิดการลอยกลับกลาง

        /// <summary>รัน <paramref name="routine"/> คู่กับท่าที่เรียก; หยุดเมื่อจบการสู้.</summary>
        Coroutine StartRoutine(IEnumerator routine); // เริ่ม coroutine เสริม

        /// <summary>แผ่นวงกลมสีบนพื้น (รูปเตือน/รูปโดน). ลบด้วย <see cref="Release"/> หรือเมื่อจบการสู้.</summary>
        GameObject SpawnDisc(Vector3 center, float radius, Color color); // สร้างแผ่นวงกลม

        /// <summary>กล่องสี (กำแพงลม/สายฟ้า). ลบด้วย <see cref="Release"/> หรือเมื่อจบการสู้.</summary>
        GameObject SpawnBox(Vector3 center, Vector3 size, Quaternion rotation, Color color); // สร้างกล่อง

        /// <summary>รูปที่มี mesh ของตัวเอง (วงลูกเห็บ). mesh ถูกทำลายพร้อมรูป.</summary>
        GameObject SpawnMesh(Mesh mesh, Vector3 position, Color color); // สร้างรูปจาก mesh

        /// <summary>ลบรูปที่สร้างจาก <see cref="SpawnDisc"/>, <see cref="SpawnBox"/> หรือ <see cref="SpawnMesh"/>.</summary>
        void Release(GameObject shape); // ลบรูปออก

        /// <summary>
        /// ผลักผู้เล่นกระเด็นจากการโดน. ไม่มีเลือด: ตกขอบสนามคือแพ้. ไม่สนใจการโดนซ้ำในช่วงสั้นๆ หลังโดน.
        /// </summary>
        /// <param name="pushDirection">ทิศแนวราบที่ผู้เล่นกระเด็น (ไม่ต้อง normalize).</param>
        /// <param name="pushSpeed">ความเร็วกระเด็น (เมตร/วินาที).</param>
        void HitPlayer(Vector3 pushDirection, float pushSpeed); // ทำให้ผู้เล่นกระเด็น

        /// <summary>แฟลชจอขาวสั้นๆ (ฟ้าผ่า).</summary>
        void Flash(); // แฟลชหน้าจอ
    }
}

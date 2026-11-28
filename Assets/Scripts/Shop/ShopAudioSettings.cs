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

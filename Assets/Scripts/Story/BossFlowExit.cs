using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.SceneManagement; // ใช้โหลดฉาก
using WeatherForSale.Boss; // ใช้ BossFightController

namespace WeatherForSale.Story // กลุ่มโค้ดโหมดเนื้อเรื่อง
{
    /// <summary>
    /// ในสนาม Tempest: หลัง "Boss Sealed" แล้วกด Continue โหมด Story จะเล่นคัตซีนฉากจบจริง
    /// ส่วน Freeplay (บอสลับ) กลับไปหน้าเลือกด่านโดยไม่มีฉากจบ (story-006 ข้อ 7, story-007)
    /// </summary>
    public sealed class BossFlowExit : MonoBehaviour // ตัวพาออกจากฉากบอส
    {
        [SerializeField] private BossFightController fight; // ตัวคุมการสู้บอส
        [SerializeField] private GameModeState state; // สถานะโหมดเกม

        private void OnEnable() // ตอนเปิดใช้
        {
            if (fight != null) fight.ContinueRequested += OnContinue; // ฟังปุ่ม Continue
        }

        private void OnDisable() // ตอนปิด
        {
            if (fight != null) fight.ContinueRequested -= OnContinue; // เลิกฟังปุ่ม Continue
        }

        private void OnContinue() // เมื่อผู้เล่นกด Continue
        {
            if (state == null) return; // ไม่มีสถานะก็ไม่ทำอะไร
            string scene = state.cutsceneScene; // ปกติไปฉากคัตซีน
            if (state.IsFreeplay) scene = state.levelSelectScene; // Freeplay กลับหน้าเลือกด่าน
            else // โหมด Story
            {
                state.SetSecretStars(fight != null ? fight.SecretStars : 0); // จำดาวลับไว้โชว์หน้า Story Complete
                state.SetCutscene(CutsceneId.TrueEnding); // ตั้งให้เล่นฉากจบจริง
            }
            if (Application.CanStreamedLevelBeLoaded(scene)) SceneManager.LoadScene(scene); // โหลดฉากถัดไป
            else Debug.LogWarning("[BossFlowExit] Scene '" + scene + "' is not in Build Settings."); // เตือนถ้าฉากไม่อยู่ใน Build
        }
    }
}

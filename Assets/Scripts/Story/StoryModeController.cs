using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.SceneManagement; // ใช้โหลดฉาก
using WeatherForSale.Progress; // ใช้ ProgressService
using WeatherForSale.Shop; // ใช้ระบบร้าน ลูกค้า และกล่องข้อความ

namespace WeatherForSale.Story // กลุ่มโค้ดโหมดเนื้อเรื่อง
{
    /// <summary>
    /// ในฉากร้าน โหมด Story: หลังลูกค้าคนที่สี่ออกไป ลุงจอห์นเดินมาที่เคาน์เตอร์และพูดในกล่องข้อความ
    /// แล้วเลือกฉากจบจากจำนวน Shard (ครบสี่: ทางลับไปสู้ Tempest, ไม่ครบ: ฉากจบปกติ) แล้วโหลดฉาก Cutscene
    /// (story-006 ข้อ 4, 6, 7)
    /// </summary>
    public sealed class StoryModeController : MonoBehaviour // ตัวคุมตอนจบวันในโหมด Story
    {
        [SerializeField] private ShopFlowController flow; // ตัวคุมลำดับร้าน
        [SerializeField] private GameModeState state; // สถานะโหมดเกม
        [SerializeField] private ProgressService progress; // ข้อมูลเซฟ
        [SerializeField] private FrontEndStrings strings; // ข้อความในเกม
        [SerializeField] private CustomerController customers; // ตัวคุมลูกค้า
        [SerializeField] private DialogBox dialog; // กล่องข้อความ
        [SerializeField, Tooltip("Uncle John as a customer (model only; his lines are in FrontEndStrings).")] // คำอธิบายใน Inspector
        private CustomerData uncleJohn; // ข้อมูลลุงจอห์นแบบลูกค้า
        [SerializeField, Min(1), Tooltip("Shards needed for the Secret Ending (one per map).")] private int shardsForTrueEnding = 4; // Shard ที่ต้องมีเพื่อฉากจบลับ
        [SerializeField, Min(0f), Tooltip("Seconds of the empty shop before Uncle John walks in.")] private float delaySeconds = 1.0f; // รอกี่วินาทีก่อนลุงเข้า

        private bool started; // เริ่มตอนจบวันแล้วหรือยัง
        private bool arrived; // ลุงมาถึงเคาน์เตอร์แล้วหรือยัง
        private bool advanced; // ผู้เล่นกดข้ามบทพูดแล้วหรือยัง

        private void OnEnable() // ตอนเปิดใช้
        {
            if (flow != null) flow.DayEnded += OnDayEnded; // ฟังตอนจบวัน
            if (customers != null) customers.Arrived += OnArrived; // ฟังตอนลูกค้ามาถึง
            if (dialog != null) dialog.Advanced += OnAdvanced; // ฟังตอนกดข้ามบทพูด
        }

        private void OnDisable() // ตอนปิด
        {
            if (flow != null) flow.DayEnded -= OnDayEnded; // เลิกฟังจบวัน
            if (customers != null) customers.Arrived -= OnArrived; // เลิกฟังลูกค้ามาถึง
            if (dialog != null) dialog.Advanced -= OnAdvanced; // เลิกฟังกดข้ามบทพูด
        }

        private void OnArrived() => arrived = true; // จดว่าลุงมาถึงแล้ว
        private void OnAdvanced() => advanced = true; // จดว่ากดข้ามแล้ว

        private void OnDayEnded() // เมื่อจบวัน
        {
            if (started || state == null || state.IsFreeplay) return; // เริ่มแล้ว ไม่มีสถานะ หรือ Freeplay ก็ข้าม
            started = true; // จดว่าเริ่มแล้ว
            StartCoroutine(EndOfDay()); // เริ่มลำดับตอนจบวัน
        }

        private IEnumerator EndOfDay() // ลำดับตอนจบวัน
        {
            yield return new WaitForSeconds(delaySeconds); // รอร้านว่างสักพัก

            if (customers != null && uncleJohn != null) // มีลุงจอห์นให้เดินเข้ามา
            {
                arrived = false; // รีเซ็ตสถานะมาถึง
                customers.Arrive(uncleJohn); // ให้ลุงเดินมาที่เคาน์เตอร์
                float waited = 0f; // เวลาที่รอไปแล้ว
                while (!arrived && waited < 5f) { waited += Time.deltaTime; yield return null; } // รอจนมาถึง ไม่เกิน 5 วินาที
            }
            if (dialog != null && strings != null && strings.uncleReturnLines != null) // มีบทพูดของลุง
            {
                foreach (string line in strings.uncleReturnLines) // ไล่ทุกบทพูด
                {
                    advanced = false; // รีเซ็ตการกดข้าม
                    dialog.Show(strings.uncleName, line, true); // โชว์บทพูด
                    while (!advanced) yield return null; // รอผู้เล่นกดข้าม
                }
                dialog.Hide(); // ซ่อนกล่องข้อความ
            }

            int shards = state.RunShardCount; // จำนวน Shard ที่เก็บได้ในรอบนี้ (ไม่ใช้ของรอบก่อน)
            state.SetCutscene(shards >= shardsForTrueEnding ? CutsceneId.TrueIntro : CutsceneId.NormalEnding); // ครบไปทางลับ ไม่ครบไปฉากจบปกติ
            if (Application.CanStreamedLevelBeLoaded(state.cutsceneScene)) SceneManager.LoadScene(state.cutsceneScene); // โหลดฉากคัตซีน
            else Debug.LogWarning("[StoryModeController] Scene '" + state.cutsceneScene + "' is not in Build Settings."); // เตือนถ้าฉากไม่อยู่ใน Build
        }
    }
}

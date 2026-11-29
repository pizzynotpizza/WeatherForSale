using System; // ใช้ Action
using System.Collections; // ใช้ IEnumerator ของ coroutine
using UnityEngine; // ใช้ MonoBehaviour, Transform, Vector3

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// แสดงลูกค้าคนปัจจุบันที่เคาน์เตอร์และขยับด้วยสคริปต์ (โมเดลไม่มีกระดูก): เลื่อนเข้ามาจากถนน โยกตัวเบาๆ
    /// กระโดดดีใจตอนได้ขวด แล้วเลื่อนออกไป สร้างโมเดลจาก <see cref="CustomerData"/> ลูกค้าใหม่จึงต้องการแค่ข้อมูล
    /// ถ้าเปิด <see cref="ShopAudioSettings.reduceMotion"/> จะไม่เลื่อน/โยก/กระโดด (story-002 ข้อ 2 และ 7)
    /// </summary>
    public sealed class CustomerController : MonoBehaviour // ตัวคุมลูกค้าที่เคาน์เตอร์
    {
        private enum Motion { None, Sliding, Standing, Hopping } // สถานะการเคลื่อนไหวของลูกค้า

        [SerializeField] private ShopUiConfig config; // ค่าเวลาและการเคลื่อนไหว
        [SerializeField] private ShopAudioSettings settings; // ค่าตั้งเพื่อเช็ค reduce motion
        [SerializeField, Tooltip("Where the customer stands, about 1 m beyond the counter front.")] // คำอธิบายใน Inspector
        private Transform standPoint; // จุดที่ลูกค้ายืน
        [SerializeField, Tooltip("Where customers slide in from (off to one side of the street).")] // คำอธิบายใน Inspector
        private Transform enterFrom; // จุดที่ลูกค้าเลื่อนเข้ามา
        [SerializeField, Tooltip("Where customers slide away to.")] // คำอธิบายใน Inspector
        private Transform exitTo; // จุดที่ลูกค้าเลื่อนออกไป
        [SerializeField, Tooltip("World yaw that makes a customer model face the player behind the counter.")] // คำอธิบายใน Inspector
        private float faceCounterYaw = 180f; // มุมหันหน้าเข้าหาผู้เล่น

        private GameObject current; // โมเดลลูกค้าที่อยู่ใน scene
        private Coroutine routine; // coroutine การเคลื่อนไหวที่กำลังทำ
        private Motion motion = Motion.None; // สถานะการเคลื่อนไหวตอนนี้
        private float bobTime; // เวลาสำหรับคำนวณการโยกตัว

        /// <summary>ยิงเมื่อลูกค้าเลื่อนเข้ามาถึงแล้ว</summary>
        public event Action Arrived; // เหตุการณ์ลูกค้ามาถึง

        /// <summary>ยิงเมื่อกระโดดดีใจจบ</summary>
        public event Action HopFinished; // เหตุการณ์กระโดดจบ

        /// <summary>ยิงเมื่อลูกค้าเลื่อนออกและถูกลบแล้ว</summary>
        public event Action Left; // เหตุการณ์ลูกค้าจากไป

        /// <summary>true เมื่อมีโมเดลลูกค้าอยู่ใน scene</summary>
        public bool HasCustomer => current != null; // มีลูกค้าอยู่ไหม

        private bool ReduceMotion => settings != null && settings.reduceMotion; // ผู้เล่นขอลดการเคลื่อนไหวไหม

        /// <summary>สร้างโมเดลของ <paramref name="data"/> ด้านข้างแล้วเลื่อนมาที่เคาน์เตอร์</summary>
        public void Arrive(CustomerData data) // ให้ลูกค้าเดินเข้ามา
        {
            Spawn(data, ReduceMotion ? standPoint.position : enterFrom.position); // สร้างที่เคาน์เตอร์เลยถ้าลดการเคลื่อนไหว
            WeatherForSale.Audio.GameAudio.PlayCustomer(true); // กระดิ่งประตู + เสียงเดินเข้าร้าน
            if (ReduceMotion) // ไม่ต้องเลื่อน
            {
                motion = Motion.Standing; // ยืนอยู่เลย
                Arrived?.Invoke(); // แจ้งว่ามาถึง
                return; // จบ
            }
            Run(SlideRoutine(enterFrom.position, standPoint.position, config.slideInSeconds, false)); // เริ่มเลื่อนเข้ามา
        }

        /// <summary>สร้างโมเดลของ <paramref name="data"/> ยืนที่เคาน์เตอร์เลย (ตอนกลับมาพร้อมขวด)</summary>
        public void PlaceAtCounter(CustomerData data) // วางลูกค้าที่เคาน์เตอร์ทันที
        {
            Spawn(data, standPoint.position); // สร้างที่จุดยืน
            motion = Motion.Standing; // สถานะยืน
        }

        /// <summary>เล่นท่ากระโดดดีใจ แล้วยิง <see cref="HopFinished"/></summary>
        public void Hop() // ให้ลูกค้ากระโดด
        {
            if (current == null || ReduceMotion) // ไม่มีลูกค้าหรือลดการเคลื่อนไหว
            {
                HopFinished?.Invoke(); // แจ้งว่าจบเลย
                return; // จบ
            }
            Run(HopRoutine()); // เริ่มกระโดด
        }

        /// <summary>เลื่อนลูกค้าออกไป ลบโมเดล แล้วยิง <see cref="Left"/></summary>
        public void Leave() // ให้ลูกค้าเดินออก
        {
            if (current != null) WeatherForSale.Audio.GameAudio.PlayCustomer(false); // เสียงเดินออก + กระดิ่งประตู
            if (current == null || ReduceMotion) // ไม่มีลูกค้าหรือลดการเคลื่อนไหว
            {
                Clear(); // ลบทันที
                Left?.Invoke(); // แจ้งว่าจากไปแล้ว
                return; // จบ
            }
            Run(SlideRoutine(current.transform.position, exitTo.position, config.slideOutSeconds, true)); // เริ่มเลื่อนออก
        }

        /// <summary>ลบลูกค้าปัจจุบันทันทีโดยไม่ยิงเหตุการณ์</summary>
        public void Clear() // ล้างลูกค้า
        {
            if (routine != null) StopCoroutine(routine); // หยุดการเคลื่อนไหวที่ค้าง
            routine = null; // ไม่มี coroutine แล้ว
            if (current != null) Destroy(current); // ลบโมเดล
            current = null; // ไม่มีลูกค้าแล้ว
            motion = Motion.None; // ไม่มีการเคลื่อนไหว
        }

        private void Spawn(CustomerData data, Vector3 position) // สร้างโมเดลลูกค้า
        {
            Clear(); // ลบลูกค้าเก่าก่อน
            Quaternion facing = Quaternion.Euler(0f, faceCounterYaw, 0f); // หันหน้าเข้าเคาน์เตอร์
            if (data != null && data.prefab != null) // มี prefab ให้ใช้
            {
                current = Instantiate(data.prefab, position, facing, transform); // สร้างโมเดลจาก prefab
                current.name = data.displayName; // ตั้งชื่อตามลูกค้า
            }
            else // ไม่มี prefab
            {
                Debug.LogWarning("[CustomerController] Customer '" + (data != null ? data.name : "null") + "' has no prefab."); // เตือนว่าไม่มีโมเดล
                current = new GameObject(data != null ? data.displayName : "Customer"); // สร้างวัตถุเปล่าแทน
                current.transform.SetParent(transform, false); // ใส่ไว้ใต้ตัวคุม
                current.transform.SetPositionAndRotation(position, facing); // วางตำแหน่งและทิศ
            }
            bobTime = 0f; // เริ่มนับการโยกใหม่
        }

        private void Run(IEnumerator coroutine) // เริ่มการเคลื่อนไหวใหม่แทนอันเก่า
        {
            if (routine != null) StopCoroutine(routine); // หยุดอันเก่า
            routine = StartCoroutine(coroutine); // เริ่มอันใหม่
        }

        private void Update() // โยกตัวเบาๆ ตอนยืนรอ
        {
            if (motion != Motion.Standing || current == null || ReduceMotion) return; // โยกเฉพาะตอนยืน
            bobTime += Time.deltaTime; // นับเวลา
            float y = Mathf.Sin(bobTime * config.bobFrequency * Mathf.PI * 2f) * config.bobAmplitude; // ความสูงตามคลื่น sin
            current.transform.position = standPoint.position + Vector3.up * (y + config.bobAmplitude); // ยกตัวขึ้นลง ไม่ต่ำกว่าพื้น
        }

        private IEnumerator SlideRoutine(Vector3 from, Vector3 to, float seconds, bool leaving) // เลื่อนลูกค้าจากจุดหนึ่งไปอีกจุด
        {
            motion = Motion.Sliding; // สถานะกำลังเลื่อน
            float t = 0f; // เวลาที่ผ่านไป
            while (t < seconds) // จนกว่าจะครบเวลา
            {
                t += Time.deltaTime; // นับเวลา
                float k = Mathf.Clamp01(t / seconds); // ความคืบหน้า 0-1
                float eased = k * k * (3f - 2f * k); // ทำให้เริ่มและจบนุ่มๆ
                float waddle = Mathf.Abs(Mathf.Sin(t * config.slideWaddleFrequency * Mathf.PI)) * config.slideWaddleHeight; // เด้งเตาะแตะ
                if (current != null) current.transform.position = Vector3.Lerp(from, to, eased) + Vector3.up * waddle; // ย้ายตำแหน่ง
                yield return null; // รอเฟรมถัดไป
            }
            routine = null; // จบ coroutine
            if (leaving) // กำลังออก
            {
                Clear(); // ลบโมเดล
                Left?.Invoke(); // แจ้งว่าจากไปแล้ว
            }
            else // กำลังเข้า
            {
                if (current != null) current.transform.position = to; // วางให้ตรงจุดยืน
                motion = Motion.Standing; // เปลี่ยนเป็นยืน
                bobTime = 0f; // เริ่มโยกใหม่
                Arrived?.Invoke(); // แจ้งว่ามาถึง
            }
        }

        private IEnumerator HopRoutine() // กระโดดดีใจ
        {
            motion = Motion.Hopping; // สถานะกระโดด
            int hops = Mathf.Max(1, config.hopCount); // จำนวนครั้งที่กระโดด อย่างน้อย 1
            float t = 0f; // เวลาที่ผ่านไป
            while (t < config.hopSeconds) // จนกว่าจะครบเวลา
            {
                t += Time.deltaTime; // นับเวลา
                float k = Mathf.Clamp01(t / config.hopSeconds) * hops; // ความคืบหน้ารวมทุกครั้งที่กระโดด
                float phase = k - Mathf.Floor(k); // ความคืบหน้าของการกระโดดครั้งนี้
                if (k >= hops) phase = 0f; // จบแล้วให้อยู่ที่พื้น
                float y = 4f * config.hopHeight * phase * (1f - phase); // ความสูงแบบโค้งพาราโบลา
                if (current != null) current.transform.position = standPoint.position + Vector3.up * y; // ยกตัวลูกค้า
                yield return null; // รอเฟรมถัดไป
            }
            routine = null; // จบ coroutine
            motion = Motion.Standing; // กลับไปยืน
            bobTime = 0f; // เริ่มโยกใหม่
            HopFinished?.Invoke(); // แจ้งว่ากระโดดจบ
        }
    }
}

using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// แกว่ง transform นี้ไปมารอบแกน local แบบลูกตุ้ม (มุม = amplitude * sin(เวลา)). ลูกที่ห้อยอยู่
    /// เป็นอันตราย (<see cref="KillVolume"/>) หรือที่เหยียบ (<see cref="RideableSurface"/>) ก็ได้.
    /// <c>keepUpright</c> กันที่เหยียบเอียงตามเชือก. ใช้เวลาจริงจึงไม่ขึ้นกับ frame rate. Implements: story-004.
    /// </summary>
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class PendulumSwing : MonoBehaviour // ลูกตุ้มแกว่ง
    {
        [SerializeField, Tooltip("Local axis the pendulum rotates around. (1,0,0) swings front-to-back along local Z; (0,0,1) swings left-to-right along local X.")] // แกนที่แกว่ง
        private Vector3 swingAxis = Vector3.right; // แกนหมุนของลูกตุ้ม

        [SerializeField, Range(0f, 80f), Tooltip("Peak angle from hanging straight down, degrees.")] // มุมสูงสุด
        private float amplitudeDegrees = 35f; // มุมแกว่งสูงสุด (องศา)

        [SerializeField, Min(0.1f), Tooltip("Seconds for one full swing (there and back).")] // คาบการแกว่ง
        private float periodSeconds = 3f; // วินาทีต่อรอบไป-กลับ

        [SerializeField, Tooltip("Time offset of the swing, seconds (half a period = the opposite phase).")] // เลื่อนเฟส
        private float phaseSeconds; // เลื่อนเวลาเริ่มแกว่ง

        [SerializeField, Tooltip("Child kept at its starting world rotation while the rope swings (a standable foothold). Optional.")] // ลูกที่ไม่ให้เอียง
        private Transform keepUpright; // ที่เหยียบที่ต้องตั้งตรงเสมอ

        private Quaternion baseLocalRotation; // มุมเริ่มต้น
        private Quaternion uprightWorldRotation = Quaternion.identity; // มุมโลกของที่เหยียบตอนเริ่ม

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            baseLocalRotation = transform.localRotation; // จำมุมเริ่มต้น
            if (keepUpright != null) uprightWorldRotation = keepUpright.rotation; // จำมุมที่เหยียบ
        }

        private void Update() // ทุกเฟรม
        {
            float angle = amplitudeDegrees * Mathf.Sin((Time.time + phaseSeconds) * (2f * Mathf.PI / periodSeconds)); // คำนวณมุมแกว่งตอนนี้
            transform.localRotation = baseLocalRotation * Quaternion.AngleAxis(angle, swingAxis.normalized); // หมุนตามมุม
            if (keepUpright != null) keepUpright.rotation = uprightWorldRotation; // คืนที่เหยียบให้ตั้งตรง
        }
    }
}

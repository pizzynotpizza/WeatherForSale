using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// หมุน transform ด้วยความเร็วคงที่รอบแกน local: หินลอยหมุนช้า (มี <see cref="RideableSurface"/>)
    /// หรือใบพัดที่มี <see cref="KillVolume"/>. ใช้เวลาจริงจึงไม่ขึ้นกับ frame rate. Implements: story-004 Valley 1, 2.
    /// </summary>
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class Spinner : MonoBehaviour // ตัวหมุน
    {
        [SerializeField, Tooltip("Local axis to rotate around.")] // แกนหมุน
        private Vector3 axis = Vector3.up; // แกน local ที่หมุนรอบ

        [SerializeField, Tooltip("Rotation speed, degrees per second (negative = the other way).")] // ความเร็วหมุน
        private float degreesPerSecond = 15f; // องศาต่อวินาที

        [SerializeField, Tooltip("Angle at time zero, degrees (offsets neighbouring spinners from each other).")] // มุมเริ่ม
        private float phaseDegrees; // มุมเริ่มต้น

        private Quaternion baseLocalRotation; // มุมเริ่มต้นของวัตถุ

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            baseLocalRotation = transform.localRotation; // จำมุมเริ่ม
        }

        private void Update() => transform.localRotation = baseLocalRotation * Quaternion.AngleAxis(phaseDegrees + degreesPerSecond * Time.time, axis.normalized); // หมุนตามเวลา
    }
}

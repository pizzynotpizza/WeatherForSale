using System.Collections.Generic; // ใช้ List
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// แท่นที่พังหลังผู้เล่นยืน: สั่นเตือน แล้วร่วงลง (ปิด collider เมื่อตกไปนิดหนึ่ง) หายไปสักพักแล้วลอยกลับ.
    /// สองแบบ: เหยียบแล้วนับถอยหลังคงที่ (เห็ด) หรือนับเฉพาะตอนยืนค้าง (กิ่งผุ, ดู <c>requireContinuousStand</c>).
    /// ต้องมี <see cref="RideableSurface"/>; ใส่โมเดลไว้ใต้ <c>visual</c> เพื่อให้สั่นเฉพาะภาพ.
    /// Implements: story-004 Rainforest 1, 2. ลำดับ: Solid -> Warning -> Falling -> Gone -> Returning -> Solid.
    /// </summary>
    [RequireComponent(typeof(RideableSurface))] // ต้องมีพื้นที่ขี่ได้
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class CollapsingPlatform : MonoBehaviour // แท่นถล่ม
    {
        private enum Phase { Solid, Warning, Falling, Gone, Returning } // สถานะของแท่น

        [Header("Trigger")] // หมวดการเริ่มพัง
        [SerializeField, Min(0.05f), Tooltip("Seconds between the first step and the platform giving way.")] // เวลาก่อนพัง
        private float standSeconds = 1f; // วินาทีก่อนพัง
        [SerializeField, Tooltip("False: the countdown starts at the first step and runs even if the player leaves. True: it only runs while the player stands on it and drains when they step off.")] // โหมดยืนค้าง
        private bool requireContinuousStand; // ต้องยืนค้างถึงจะนับ
        [SerializeField, Min(0f), Tooltip("When continuous: how many times faster than real time the countdown drains while nobody stands on it.")] // อัตราลดเวลา
        private float drainRate = 2f; // ลดเวลาเร็วกว่าปกติกี่เท่า

        [Header("Warning")] // หมวดเตือน
        [SerializeField, Tooltip("Visual shaken during the warning (and tilted while falling). Optional.")] // โมเดลที่สั่น
        private Transform visual; // โมเดลของแท่น
        [SerializeField, Min(0f), Tooltip("Peak shake offset of the visual, metres.")] // ระยะสั่น
        private float shakeAmplitude = 0.06f; // สั่นกว้างสุด
        [SerializeField, Min(0f), Tooltip("Shake speed, radians per second.")] // ความเร็วสั่น
        private float shakeFrequency = 45f; // ความถี่การสั่น

        [Header("Fall")] // หมวดการร่วง
        [SerializeField, Min(0.05f), Tooltip("Seconds the fall takes (accelerating).")] // เวลาร่วง
        private float fallSeconds = 0.6f; // วินาทีที่ร่วง
        [SerializeField, Min(0f), Tooltip("How far the platform drops, metres. Make it deep enough to vanish under the water.")] // ระยะร่วง
        private float fallDistance = 6f; // ร่วงลงกี่เมตร
        [SerializeField, Min(0f), Tooltip("The collider switches off once the platform has dropped this far, metres, so a rider falls with it.")] // ความลึกที่ปิด collider
        private float colliderOffDepth = 0.4f; // ร่วงเท่านี้แล้วปิด collider
        [SerializeField, Tooltip("Degrees the visual tilts around its local Z axis by the end of the fall (0 = none).")] // มุมเอียงตอนร่วง
        private float tiltDegrees; // เอียงกี่องศา

        [Header("Reset")] // หมวดคืนสภาพ
        [SerializeField, Min(0f), Tooltip("Seconds the platform stays gone before it comes back.")] // เวลาหายไป
        private float goneSeconds = 3f; // หายไปกี่วินาที
        [SerializeField, Min(0.05f), Tooltip("Seconds the platform takes to rise back to its place.")] // เวลาลอยกลับ
        private float returnSeconds = 0.8f; // ลอยกลับกี่วินาที

        private RideableSurface surface; // พื้นที่ผู้เล่นยืน
        private Collider[] solidColliders; // collider ที่ไม่ใช่ trigger
        private Renderer[] renderers; // Renderer ทั้งหมด
        private Vector3 homeLocalPosition; // ตำแหน่งเริ่มต้น
        private Vector3 visualHomePosition; // ตำแหน่งเริ่มของโมเดล
        private Quaternion visualHomeRotation = Quaternion.identity; // มุมเริ่มของโมเดล
        private Phase phase = Phase.Solid; // สถานะปัจจุบัน
        private float timer; // ตัวนับเวลาของสถานะ
        private bool collidersOn = true; // collider เปิดอยู่ไหม

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            surface = GetComponent<RideableSurface>(); // เก็บพื้นผิว
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            homeLocalPosition = transform.localPosition; // จำตำแหน่งเริ่ม
            if (visual != null) // มีโมเดล
            {
                visualHomePosition = visual.localPosition; // จำตำแหน่งโมเดล
                visualHomeRotation = visual.localRotation; // จำมุมโมเดล
            }

            var colliders = new List<Collider>(); // รายการ collider ทึบ
            foreach (Collider c in GetComponentsInChildren<Collider>(true)) // วน collider ทั้งหมด
            {
                if (!c.isTrigger) colliders.Add(c); // เก็บเฉพาะที่ไม่ใช่ trigger
            }
            solidColliders = colliders.ToArray(); // แปลงเป็นอาร์เรย์
            renderers = GetComponentsInChildren<Renderer>(true); // เก็บ Renderer ทั้งหมด
        }

        private void Update() // ทุกเฟรม
        {
            float dt = Time.deltaTime; // เวลาของเฟรมนี้
            switch (phase) // ทำตามสถานะ
            {
                case Phase.Solid: // ปกติ
                    if (surface.HasRider) // มีคนเหยียบ
                    {
                        phase = Phase.Warning; // เริ่มเตือน
                        timer = 0f; // เริ่มนับใหม่
                        WeatherForSale.Audio.GameAudio.PlayNear("BranchCrack", transform.position, 20f); // เสียงพื้นลั่นเตือนว่ากำลังจะหล่น
                    }
                    break; // จบสถานะนี้

                case Phase.Warning: // กำลังเตือน
                    if (!requireContinuousStand || surface.HasRider) timer += dt; // นับเวลาเดินหน้า
                    else timer = Mathf.Max(0f, timer - dt * drainRate); // ไม่มีคนยืนก็ลดเวลา

                    ApplyShake(Mathf.Clamp01(timer / standSeconds)); // สั่นแรงขึ้นตามเวลา
                    if (timer >= standSeconds) // ครบเวลา
                    {
                        phase = Phase.Falling; // เริ่มร่วง
                        timer = 0f; // เริ่มนับใหม่
                    }
                    else if (requireContinuousStand && timer <= 0f && !surface.HasRider) // เวลาหมดลงและไม่มีคน
                    {
                        ResetVisual(); // คืนโมเดล
                        phase = Phase.Solid; // กลับปกติ
                    }
                    break; // จบสถานะนี้

                case Phase.Falling: // กำลังร่วง
                {
                    timer += dt; // นับเวลา
                    float f = Mathf.Clamp01(timer / fallSeconds); // ความคืบหน้า 0 ถึง 1
                    float depth = fallDistance * f * f; // ร่วงแบบเร่งขึ้น
                    transform.localPosition = homeLocalPosition + Vector3.down * depth; // ย้ายลง
                    if (visual != null) visual.localRotation = visualHomeRotation * Quaternion.Euler(0f, 0f, tiltDegrees * f); // เอียงโมเดล
                    if (collidersOn && depth >= colliderOffDepth) SetColliders(false); // ลึกพอแล้วปิด collider
                    if (f >= 1f) // ร่วงจบ
                    {
                        if (collidersOn) SetColliders(false); // ปิด collider ให้แน่ใจ
                        SetRenderers(false); // ซ่อนแท่น
                        phase = Phase.Gone; // หายไป
                        timer = 0f; // เริ่มนับใหม่
                    }
                    break; // จบสถานะนี้
                }

                case Phase.Gone: // หายไปอยู่
                    timer += dt; // นับเวลา
                    if (timer >= goneSeconds) // ครบเวลา
                    {
                        ResetVisual(); // คืนโมเดล
                        SetRenderers(true); // แสดงแท่น
                        phase = Phase.Returning; // เริ่มลอยกลับ
                        timer = 0f; // เริ่มนับใหม่
                    }
                    break; // จบสถานะนี้

                case Phase.Returning: // กำลังลอยกลับ
                {
                    timer += dt; // นับเวลา
                    float f = Mathf.Clamp01(timer / returnSeconds); // ความคืบหน้า 0 ถึง 1
                    float eased = f * f * (3f - 2f * f); // smoothstep ให้นุ่ม
                    transform.localPosition = homeLocalPosition + Vector3.down * (fallDistance * (1f - eased)); // ลอยขึ้น
                    if (f >= 1f) // ถึงที่แล้ว
                    {
                        transform.localPosition = homeLocalPosition; // วางที่เดิมพอดี
                        SetColliders(true); // เปิด collider
                        phase = Phase.Solid; // กลับปกติ
                    }
                    break; // จบสถานะนี้
                }
            }
        }

        private void ApplyShake(float strength) // สั่นโมเดล
        {
            if (visual == null) return; // ไม่มีโมเดลก็ข้าม
            float t = Time.time * shakeFrequency; // เฟสการสั่น
            Vector3 offset = new Vector3(Mathf.Sin(t), 0f, Mathf.Cos(t * 1.3f)) * (shakeAmplitude * strength); // ระยะสั่น
            visual.localPosition = visualHomePosition + offset; // ขยับโมเดล
        }

        private void ResetVisual() // คืนโมเดลที่เดิม
        {
            if (visual == null) return; // ไม่มีโมเดลก็ข้าม
            visual.localPosition = visualHomePosition; // คืนตำแหน่ง
            visual.localRotation = visualHomeRotation; // คืนมุม
        }

        private void SetColliders(bool on) // เปิด/ปิด collider ทึบ
        {
            collidersOn = on; // จำสถานะ
            foreach (Collider c in solidColliders) // วนทุก collider
            {
                if (c != null) c.enabled = on; // เปิด/ปิด
            }
        }

        private void SetRenderers(bool on) // แสดง/ซ่อนแท่น
        {
            foreach (Renderer r in renderers) // วนทุก Renderer
            {
                if (r != null) r.enabled = on; // เปิด/ปิดการแสดงผล
            }
        }
    }
}

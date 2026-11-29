using System.Collections.Generic; // ใช้ List
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// อันตรายที่กลิ้งตามเส้นทางซ้ำ ๆ (ทัมเบิลวีด, ก้อนหิมะ): เริ่มที่ตำแหน่งบ้าน กลิ้งไป <c>travel</c> ด้วย <c>speed</c>
    /// หายไป รอ แล้วเริ่มใหม่. ใส่ trigger collider และ <see cref="KillVolume"/> บนวัตถุเดียวกัน. collider/renderer ปิดตอนรอ.
    /// ใช้เวลาจริงจึงจังหวะเหมือนเดิม. ตัวเลือก: <c>stopAtBlockers</c> หยุดก่อนชนฉาก (หินกำบัง), <c>burstVisual</c>
    /// พ่นฝุ่นตอนจบ (และตอนเริ่ม), <c>deflectAtBlockers</c> กลิ้งหลบด้านข้างแล้วไปต่อ (เส้นทางซิกแซก ไม่เกิน <c>deflectLimit</c>).
    /// Implements: story-004 Desert 1, 2 (ทัมเบิลวีด) และ Glacier 1, 2 (ก้อนหิมะ).
    /// </summary>
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class RollingHazard : MonoBehaviour // อันตรายที่กลิ้ง
    {
        [SerializeField, Tooltip("Path from the home position, in the parent's space, metres. The hazard rolls along it.")] // เส้นทาง
        private Vector3 travel = new Vector3(0f, 0f, -15f); // ระยะทางที่กลิ้ง
        [SerializeField, Min(0.1f), Tooltip("Rolling speed, metres per second.")] // ความเร็ว
        private float speed = 5f; // ความเร็วกลิ้ง
        [SerializeField, Min(0f), Tooltip("Seconds it stays away after reaching the end, before it starts again.")] // เวลารอ
        private float restartDelaySeconds = 2f; // รอก่อนเริ่มใหม่
        [SerializeField, Tooltip("Time offset of the cycle, seconds (to space several hazards on one path).")] // เลื่อนเฟส
        private float phaseSeconds; // เลื่อนเวลา
        [SerializeField, Tooltip("Optional bent path: points relative to the home position, in the parent's space, rolled through in order (replaces travel; e.g. down a chute, across a pad, off its edge).")] // เส้นทางหักมุม
        private Vector3[] waypoints; // จุดผ่านแทน travel
        [SerializeField, Tooltip("Visual that rolls (optional).")] // โมเดลที่หมุน
        private Transform spinVisual; // โมเดลที่กลิ้ง
        [SerializeField, Tooltip("Local axis the visual rolls around: for travel toward -Z use (-1,0,0); toward +Z use (1,0,0).")] // แกนกลิ้ง
        private Vector3 spinAxis = new Vector3(-1f, 0f, 0f); // แกนหมุนของโมเดล
        [SerializeField, Min(0.05f), Tooltip("Radius of the rolling visual, metres (sets how fast it spins).")] // รัศมี
        private float rollRadius = 0.6f; // รัศมีโมเดล

        [Header("Blockers (optional)")] // หมวดสิ่งกีดขวาง
        [SerializeField, Tooltip("When on, the run ends where a sphere swept along the path first touches a solid (non-trigger) collider that is not the player, e.g. a cover boulder. Computed once at start.")] // หยุดที่สิ่งกีดขวาง
        private bool stopAtBlockers; // หยุดก่อนชนไหม
        [SerializeField, Min(0.05f), Tooltip("Radius of the swept sphere, metres. A little under the visual radius, so the sweep does not graze the ground the hazard rolls on.")] // รัศมีทรงกลมตรวจ
        private float blockerProbeRadius = 0.5f; // รัศมีที่ใช้ตรวจชน
        [SerializeField, Min(0f), Tooltip("The run ends this far (metres, along the path) before the touch point, so the visual never overlaps the blocker.")] // ระยะเว้น
        private float blockerGap = 0.15f; // หยุดก่อนจุดชน
        [SerializeField, Tooltip("With stopAtBlockers: instead of ending at a blocker, roll sideways round it (along deflectAxis) and carry on.")] // กลิ้งหลบ
        private bool deflectAtBlockers; // หลบแล้วไปต่อไหม
        [SerializeField, Tooltip("Sideways direction for deflecting, in the parent's space (across the slope).")] // ทิศหลบ
        private Vector3 deflectAxis = Vector3.right; // ทิศด้านข้างที่หลบ
        [SerializeField, Tooltip("Preferred deflect side along deflectAxis: +1 or -1 (the other side is used when this one is out of bounds or blocked).")] // ข้างที่ชอบ
        private float deflectPreferSign = 1f; // หลบข้างไหนก่อน
        [SerializeField, Min(0f), Tooltip("Deflecting never takes the hazard's centre further than this from the parent origin along deflectAxis, metres (keeps it on the slope).")] // ขอบเขตหลบ
        private float deflectLimit = 5f; // หลบได้ไกลสุด
        [SerializeField, Min(0f), Tooltip("The veer round a blocker starts this many times its sideways shift uphill of the blocker (bigger = gentler).")] // ความนุ่มของการเลี้ยว
        private float deflectBendRatio = 1.8f; // เริ่มเลี้ยวก่อนถึงเท่าไร
        [SerializeField, Min(0f), Tooltip("Corners of the deflected path are rounded off over up to this distance each side, metres.")] // รัศมีมุม
        private float deflectCornerRadius = 1.2f; // ปัดมุมกี่เมตร
        [SerializeField, Min(0), Tooltip("Most blockers one run can deflect around.")] // จำนวนหลบสูงสุด
        private int maxDeflections = 6; // หลบได้กี่ครั้งต่อรอบ
        [SerializeField, Tooltip("Normal of the ground it rolls on, in the parent's space (sets the roll axis on each leg of a deflected path).")] // normal พื้น
        private Vector3 groundNormal = Vector3.up; // ทิศตั้งฉากพื้น

        [Header("Burst (optional)")] // หมวดฝุ่นพ่น
        [SerializeField, Tooltip("A puff shown briefly where the run ends. Must NOT be a child of this object (it stays put while this one resets).")] // ฝุ่นตอนจบ
        private Transform burstVisual; // โมเดลฝุ่น
        [SerializeField, Min(0.05f), Tooltip("Seconds the puff stays visible, growing.")] // เวลาแสดงฝุ่น
        private float burstSeconds = 0.35f; // ฝุ่นอยู่กี่วินาที
        [SerializeField, Tooltip("Also show the puff where each run starts (the hazard appears out of it).")] // ฝุ่นตอนเริ่ม
        private bool burstAtStart; // แสดงฝุ่นตอนเริ่มด้วยไหม

        private Vector3 homeLocalPosition; // ตำแหน่งบ้าน
        private Quaternion baseSpinRotation = Quaternion.identity; // มุมเริ่มของโมเดล
        private Collider[] colliders; // collider ทั้งหมด
        private Renderer[] renderers; // Renderer ทั้งหมด
        private Renderer[] burstRenderers; // Renderer ของฝุ่น
        private Vector3 burstBaseScale = Vector3.one; // สเกลเดิมของฝุ่น
        private bool burstShown = true; // ฝุ่นแสดงอยู่ไหม
        private bool active = true; // กำลังกลิ้งอยู่ไหม
        private float runLength; // ความยาวรอบการกลิ้ง
        private const int CornerSamples = 6; // จำนวนจุดต่อมุมโค้ง
        private const float BendSweepMargin = 0.2f; // ความกว้างเพิ่มตอนตรวจทางเลี้ยว
        private Vector3[] pathPoints; // จุดของเส้นทาง (พิกัด parent)
        private float[] pathDistances; // ระยะสะสมที่แต่ละจุด
        private Quaternion spinRotation = Quaternion.identity; // มุมหมุนสะสมบนเส้นทางหักมุม
        private float lastDistance; // ระยะในเฟรมก่อน

        /// <summary>ความยาวหนึ่งรอบ (เมตร, พิกัด parent) สั้นกว่า <c>travel</c> เมื่อถูกขวาง</summary>
        public float RunLength => runLength; // ความยาวรอบ

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            homeLocalPosition = transform.localPosition; // จำตำแหน่งบ้าน
            if (spinVisual != null) baseSpinRotation = spinVisual.localRotation; // จำมุมโมเดล
            colliders = GetComponentsInChildren<Collider>(true); // เก็บ collider
            renderers = GetComponentsInChildren<Renderer>(true); // เก็บ Renderer
            runLength = travel.magnitude; // ความยาวเริ่มต้น

            if (burstVisual != null) // มีฝุ่น
            {
                burstRenderers = burstVisual.GetComponentsInChildren<Renderer>(true); // เก็บ Renderer ฝุ่น
                burstBaseScale = burstVisual.localScale; // จำสเกลฝุ่น
                SetBurstShown(false); // ซ่อนฝุ่น
            }
        }

        private void Start() // สร้างเส้นทางครั้งเดียว
        {
            if (waypoints != null && waypoints.Length > 0) // ใช้จุดผ่าน
            {
                var points = new List<Vector3> { homeLocalPosition }; // เริ่มที่บ้าน
                foreach (Vector3 w in waypoints) points.Add(homeLocalPosition + w); // เพิ่มทุกจุดผ่าน
                SetPath(points); // ตั้งเส้นทาง
            }
            else if (stopAtBlockers && deflectAtBlockers) BuildDeflectedPath(); // สร้างเส้นทางซิกแซก
            else // เส้นตรง
            {
                if (stopAtBlockers) runLength = MeasureRunToBlocker(); // ตัดสั้นที่สิ่งกีดขวาง
                SetPath(new List<Vector3> { homeLocalPosition, homeLocalPosition + travel.normalized * runLength }); // เส้นตรงสองจุด
            }
        }

        private void SetPath(List<Vector3> points) // ตั้งเส้นทางและระยะสะสม
        {
            pathPoints = points.ToArray(); // เก็บจุด
            pathDistances = new float[pathPoints.Length]; // เตรียมระยะสะสม
            for (int i = 1; i < pathPoints.Length; i++) pathDistances[i] = pathDistances[i - 1] + Vector3.Distance(pathPoints[i - 1], pathPoints[i]); // บวกระยะแต่ละช่วง
            runLength = pathDistances[pathDistances.Length - 1]; // ความยาวทั้งหมด
        }

        /// <summary>
        /// สร้างเส้นทางซิกแซก: ลงตาม <c>travel</c> จนเจอสิ่งกีดขวาง หลบด้านข้างจนพ้น แล้วลงต่อ; ทำซ้ำทุกสิ่งกีดขวาง.
        /// ถ้าหลบไม่ได้ทั้งสองข้างจะจบที่สิ่งกีดขวางนั้น.
        /// </summary>
        private void BuildDeflectedPath() // สร้างเส้นทางหลบ
        {
            var points = new List<Vector3> { homeLocalPosition }; // เริ่มที่บ้าน
            Vector3 down = travel.normalized; // ทิศลงเนิน
            float remaining = travel.magnitude; // ระยะที่เหลือ
            Vector3 p = homeLocalPosition; // ตำแหน่งปัจจุบัน
            Physics.SyncTransforms(); // ให้ฟิสิกส์ตรงกับฉาก
            for (int i = 0; remaining > 0.01f; i++) // วนจนหมดระยะ
            {
                if (!Sweep(p, down, remaining, out float hitDistance, out Collider blocker)) // ไม่มีอะไรขวาง
                {
                    p += down * remaining; // ไปจนสุด
                    points.Add(p); // เพิ่มจุดสุดท้าย
                    break; // จบ
                }
                float advance = Mathf.Max(0f, hitDistance - blockerGap); // เดินได้ถึงก่อนชน
                Vector3 face = p + down * advance; // จุดหน้าสิ่งกีดขวาง
                remaining -= advance; // ลดระยะที่เหลือ
                if (i >= maxDeflections || !TryDeflect(face, blocker, out Vector3 shifted)) // หลบไม่ได้
                {
                    points.Add(face); // จบที่หน้าสิ่งกีดขวาง
                    break; // จบ
                }
                float bend = Mathf.Min(advance, Vector3.Distance(face, shifted) * deflectBendRatio); // เริ่มเลี้ยวก่อนถึง (ดูเหมือนถูกผลัก)
                for (int tries = 0; tries < 4 && bend > 0.01f; tries++) // ลดทางโค้งถ้าชนสิ่งอื่น
                {
                    Vector3 bendStart = face - down * bend; // จุดเริ่มเลี้ยว
                    Vector3 diagonal = shifted - bendStart; // ทางเฉียง
                    if (!SweepBlocked(bendStart, diagonal.normalized, diagonal.magnitude, blockerProbeRadius + BendSweepMargin)) break; // ทางโล่งก็ใช้ได้
                    bend = tries < 2 ? bend * 0.5f : 0f; // ลดครึ่งหรือเลิกโค้ง
                }
                if (bend > 0.01f && advance - bend > 0.01f) points.Add(face - down * bend); // เพิ่มจุดเริ่มเลี้ยว
                else points.Add(face); // เลี้ยวหักที่หน้าสิ่งกีดขวาง
                p = shifted; // ย้ายไปด้านข้าง
                points.Add(p); // เพิ่มจุดหลบ
            }
            SetPath(RoundCorners(points)); // ปัดมุมแล้วตั้งเส้นทาง
        }

        private Vector3 ToWorldVector(Vector3 parentLocal) => transform.parent != null ? transform.parent.TransformVector(parentLocal) : parentLocal; // แปลงเวกเตอร์จาก parent เป็นโลก

        private bool IsIgnored(Collider other) => other.transform.IsChildOf(transform) || other is CharacterController || other.GetComponentInParent<PlayerController>() != null; // ไม่นับตัวเองและผู้เล่น

        /// <summary>true เมื่อทรงกลมรัศมี <paramref name="radius"/> ที่กวาดจากจุด (พิกัด parent) ชน collider ทึบที่ไม่ใช่ตัวเอง ผู้เล่น หรือพื้นที่เริ่ม</summary>
        private bool SweepBlocked(Vector3 fromLocal, Vector3 dirLocal, float lengthLocal, float radius) // ตรวจว่าทางถูกขวางไหม
        {
            Vector3 origin = ToWorld(fromLocal); // จุดเริ่มในโลก
            Vector3 worldTravel = ToWorldVector(dirLocal * lengthLocal); // ระยะในโลก
            float worldLength = worldTravel.magnitude; // ความยาวในโลก
            if (worldLength < 0.0001f) return false; // สั้นมากก็ไม่ขวาง
            Collider ground = Physics.Raycast(origin, Vector3.down, out RaycastHit below, radius * 3f, // พื้นใต้จุดเริ่มไม่นับ
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) ? below.collider : null; // collider พื้น
            foreach (RaycastHit hit in Physics.SphereCastAll(origin, radius, worldTravel / worldLength, worldLength, // กวาดทรงกลม
                         Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) // ไม่นับ trigger
            {
                Collider other = hit.collider; // collider ที่โดน
                if (other == null || other == ground || IsIgnored(other)) continue; // ข้ามพื้น ตัวเอง และผู้เล่น
                return true; // มีสิ่งขวาง
            }
            return false; // ทางโล่ง
        }

        /// <summary>แทนมุมด้านในของเส้นทางด้วยเส้นโค้งสั้น (quadratic, ไม่เกิน deflectCornerRadius แต่ละข้าง)</summary>
        private List<Vector3> RoundCorners(List<Vector3> points) // ปัดมุมเส้นทาง
        {
            if (points.Count < 3 || deflectCornerRadius <= 0f) return points; // ไม่มีมุมหรือไม่ปัดก็คืนเดิม
            var rounded = new List<Vector3> { points[0] }; // เริ่มที่จุดแรก
            for (int i = 1; i < points.Count - 1; i++) // วนทุกมุมด้านใน
            {
                Vector3 inLeg = points[i] - points[i - 1]; // ช่วงขาเข้า
                Vector3 outLeg = points[i + 1] - points[i]; // ช่วงขาออก
                float r = Mathf.Min(deflectCornerRadius, 0.45f * Mathf.Min(inLeg.magnitude, outLeg.magnitude)); // รัศมีที่ใช้ได้
                if (r < 0.01f) // สั้นเกินปัด
                {
                    rounded.Add(points[i]); // ใช้มุมเดิม
                    continue; // ไปมุมถัดไป
                }
                Vector3 a = points[i] - inLeg.normalized * r; // จุดเริ่มโค้ง
                Vector3 b = points[i] + outLeg.normalized * r; // จุดจบโค้ง
                for (int k = 0; k <= CornerSamples; k++) // สุ่มจุดบนโค้ง
                {
                    float t = k / (float)CornerSamples; // สัดส่วนบนโค้ง
                    rounded.Add((1f - t) * (1f - t) * a + 2f * (1f - t) * t * points[i] + t * t * b); // จุดบนเส้นโค้ง quadratic
                }
            }
            rounded.Add(points[points.Count - 1]); // ปิดด้วยจุดสุดท้าย
            return rounded; // ส่งเส้นทางที่ปัดแล้ว
        }

        /// <summary>หาจุดด้านข้างที่โล่งข้าง <paramref name="blocker"/> ลองข้างที่ชอบก่อน</summary>
        private bool TryDeflect(Vector3 from, Collider blocker, out Vector3 shifted) // หาจุดหลบ
        {
            Vector3 side = deflectAxis.sqrMagnitude > 0.0001f ? deflectAxis.normalized : Vector3.right; // ทิศด้านข้าง
            Transform parent = transform.parent; // parent ของวัตถุ
            Bounds b = blocker.bounds; // ขอบเขตสิ่งกีดขวาง
            Vector3 sideWorld = parent != null ? parent.TransformDirection(side) : side; // ทิศด้านข้างในโลก
            float centre = Vector3.Dot(b.center, sideWorld); // กึ่งกลางสิ่งกีดขวางตามแกนข้าง
            float half = Mathf.Abs(b.extents.x * sideWorld.x) + Mathf.Abs(b.extents.y * sideWorld.y) + Mathf.Abs(b.extents.z * sideWorld.z); // ครึ่งความกว้างตามแกนข้าง
            float here = Vector3.Dot(ToWorld(from), sideWorld); // ตำแหน่งเราตามแกนข้าง
            float clearance = blockerProbeRadius + blockerGap + 0.35f; // ระยะเผื่อไม่ให้มุมโค้งเฉี่ยว

            float first = deflectPreferSign >= 0f ? 1f : -1f; // ข้างที่ลองก่อน
            foreach (float sign in new[] { first, -first }) // ลองทั้งสองข้าง
            {
                float shift = sign > 0f ? (centre + half + clearance) - here : here - (centre - half - clearance); // ต้องเลื่อนเท่าไร
                if (shift <= 0f) shift = 0.01f; // พ้นอยู่แล้วก็เลื่อนนิดเดียว
                Vector3 candidate = from + side * (sign * shift); // จุดที่จะไป
                if (Mathf.Abs(Vector3.Dot(candidate, side)) > deflectLimit) continue; // ออกนอกเนินก็ข้าม
                if (Sweep(from, side * sign, shift, out _, out _)) continue; // ทางข้างถูกขวางก็ข้าม
                shifted = candidate; // ได้จุดหลบ
                return true; // หลบได้
            }
            shifted = from; // หลบไม่ได้
            return false; // ล้มเหลว
        }

        /// <summary>กวาดทรงกลมในพิกัด parent; true เมื่อมี collider ทึบ (ไม่ใช่ตัวเองหรือผู้เล่น) ขวางอยู่</summary>
        private bool Sweep(Vector3 fromLocal, Vector3 dirLocal, float lengthLocal, out float hitDistanceLocal, out Collider blocker) // กวาดหาสิ่งกีดขวางที่ใกล้สุด
        {
            hitDistanceLocal = lengthLocal; // ค่าเริ่มต้นคือไม่ชน
            blocker = null; // ยังไม่เจอ
            Vector3 origin = ToWorld(fromLocal); // จุดเริ่มในโลก
            Vector3 worldTravel = ToWorldVector(dirLocal * lengthLocal); // ระยะในโลก
            float worldLength = worldTravel.magnitude; // ความยาวในโลก
            if (worldLength < 0.0001f) return false; // สั้นมากก็ไม่ชน
            float toLocal = lengthLocal / worldLength; // ตัวแปลงระยะโลกเป็น local

            RaycastHit[] hits = Physics.SphereCastAll(origin, blockerProbeRadius, worldTravel / worldLength, worldLength, // กวาดทรงกลม
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore); // ไม่นับ trigger
            float nearest = float.MaxValue; // ระยะชนที่ใกล้สุด
            foreach (RaycastHit hit in hits) // วนทุกการชน
            {
                Collider other = hit.collider; // collider ที่โดน
                if (other == null || hit.distance <= 0f || IsIgnored(other)) continue; // ข้ามที่ซ้อนตอนเริ่ม ตัวเอง และผู้เล่น
                if (hit.distance < nearest) // ใกล้กว่าเดิม
                {
                    nearest = hit.distance; // จำระยะ
                    blocker = other; // จำสิ่งกีดขวาง
                }
            }
            if (blocker == null) return false; // ไม่เจออะไร
            hitDistanceLocal = nearest * toLocal; // ระยะชนในพิกัด local
            return true; // เจอสิ่งกีดขวาง
        }

        /// <summary>ตำแหน่งบนเส้นทาง (พิกัด parent) และทิศของช่วงที่อยู่</summary>
        private Vector3 PointAt(float distance, out Vector3 legDirection) // หาตำแหน่งจากระยะ
        {
            for (int i = 1; i < pathPoints.Length; i++) // วนทุกช่วง
            {
                if (distance <= pathDistances[i] || i == pathPoints.Length - 1) // อยู่ในช่วงนี้ (หรือช่วงสุดท้าย)
                {
                    float legLength = pathDistances[i] - pathDistances[i - 1]; // ความยาวช่วง
                    legDirection = legLength > 0.0001f ? (pathPoints[i] - pathPoints[i - 1]) / legLength : travel.normalized; // ทิศของช่วง
                    float f = legLength > 0.0001f ? Mathf.Clamp01((distance - pathDistances[i - 1]) / legLength) : 1f; // สัดส่วนในช่วง
                    return Vector3.Lerp(pathPoints[i - 1], pathPoints[i], f); // ตำแหน่งในช่วง
                }
            }
            legDirection = travel.normalized; // มีจุดเดียว: ใช้ทิศ travel
            return pathPoints[0]; // อยู่ที่จุดแรก
        }

        /// <summary>กวาดทรงกลมจากบ้านตามเส้นทาง คืนความยาวรอบ (พิกัด parent) ถึง collider ทึบแรก ลบ <c>blockerGap</c></summary>
        private float MeasureRunToBlocker() // วัดระยะถึงสิ่งกีดขวาง
        {
            float localLength = travel.magnitude; // ความยาว local
            if (localLength < 0.0001f) return 0f; // ไม่มีทางก็ศูนย์

            Physics.SyncTransforms(); // ให้ฟิสิกส์ตรงกับฉาก
            Vector3 origin = ToWorld(homeLocalPosition); // จุดเริ่มในโลก
            Vector3 worldTravel = ToWorldVector(travel); // เส้นทางในโลก
            float worldLength = worldTravel.magnitude; // ความยาวในโลก
            if (worldLength < 0.0001f) return localLength; // สั้นมากก็ใช้ความยาวเดิม

            RaycastHit[] hits = Physics.SphereCastAll(origin, blockerProbeRadius, worldTravel / worldLength, worldLength, // กวาดทรงกลม
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore); // ไม่นับ trigger
            float nearest = worldLength; // ระยะชนใกล้สุด
            foreach (RaycastHit hit in hits) // วนทุกการชน
            {
                Collider other = hit.collider; // collider ที่โดน
                if (other == null || hit.distance <= 0f || IsIgnored(other)) continue; // ข้ามที่ซ้อนตอนเริ่ม ตัวเอง และผู้เล่น
                if (hit.distance < nearest) nearest = hit.distance; // จำระยะที่ใกล้กว่า
            }

            float worldRun = Mathf.Clamp(nearest - blockerGap, 0f, worldLength); // ระยะกลิ้งในโลก
            return worldRun * (localLength / worldLength); // แปลงกลับเป็น local
        }

        private void Update() // ทุกเฟรม
        {
            float runSeconds = runLength / speed; // เวลาที่กลิ้ง
            float cycle = runSeconds + restartDelaySeconds; // เวลาทั้งรอบ
            if (cycle <= 0.0001f) return; // รอบสั้นเกินก็ข้าม
            float t = Mathf.Repeat(Time.time + phaseSeconds, cycle); // เวลาในรอบ
            bool running = t < runSeconds; // กำลังกลิ้งไหม

            if (running != active) // สถานะเปลี่ยน
            {
                SetActive(running); // เปิด/ปิด collider และ Renderer
                if (running && gameObject.scene.name == "Obby_Glacier") WeatherForSale.Audio.GameAudio.PlayNear("SnowRoll", transform.position, 30f); // ก้อนหิมะเริ่มกลิ้ง
                spinRotation = Quaternion.identity; // รีเซ็ตมุมหมุน
                lastDistance = 0f; // รีเซ็ตระยะ
            }
            UpdateBurst(t, runSeconds); // อัปเดตฝุ่น
            if (!running) return; // รออยู่ก็จบ

            float distance = t * speed; // ระยะที่กลิ้งมา
            transform.localPosition = PointAt(distance, out Vector3 leg); // ย้ายไปตามเส้นทาง
            if (spinVisual == null) return; // ไม่มีโมเดลก็จบ
            if (!deflectAtBlockers && (waypoints == null || waypoints.Length == 0)) // เส้นตรง: หมุนตามระยะ
            {
                spinVisual.localRotation = baseSpinRotation * Quaternion.AngleAxis(distance / rollRadius * Mathf.Rad2Deg, spinAxis.normalized); // หมุนรอบแกนเดียว
            }
            else // เส้นทางหักมุม: หมุนรอบ (normal พื้น x ทิศช่วง) ทีละขั้น
            {
                Vector3 axis = Vector3.Cross(groundNormal.normalized, leg); // แกนหมุนของช่วงนี้
                if (axis.sqrMagnitude < 0.0001f) axis = spinAxis; // แกนเป็นศูนย์ใช้แกนสำรอง
                float step = Mathf.Max(0f, distance - lastDistance); // ระยะที่เพิ่มในเฟรมนี้
                lastDistance = distance; // จำระยะ
                spinRotation = Quaternion.AngleAxis(step / rollRadius * Mathf.Rad2Deg, axis.normalized) * spinRotation; // สะสมการหมุน
                spinVisual.localRotation = spinRotation * baseSpinRotation; // ตั้งมุมโมเดล
            }
        }

        /// <summary>แสดงฝุ่น (ขยายขึ้น) หลังจบรอบ และหลังเริ่มรอบถ้าเปิดไว้</summary>
        private void UpdateBurst(float t, float runSeconds) // อัปเดตฝุ่น
        {
            if (burstVisual == null) return; // ไม่มีฝุ่นก็ข้าม
            float sinceEnd = t - runSeconds; // เวลาตั้งแต่จบรอบ
            bool atEnd = sinceEnd >= 0f && sinceEnd < burstSeconds; // อยู่ช่วงฝุ่นตอนจบ
            bool atStart = burstAtStart && !atEnd && t < burstSeconds; // อยู่ช่วงฝุ่นตอนเริ่ม
            bool show = atEnd || atStart; // ต้องแสดงไหม
            if (show != burstShown) SetBurstShown(show); // เปลี่ยนการแสดง
            if (!show) return; // ไม่แสดงก็จบ

            float f = Mathf.Clamp01((atEnd ? sinceEnd : t) / burstSeconds); // ความคืบหน้าของฝุ่น
            Vector3 local = atEnd ? pathPoints[pathPoints.Length - 1] : homeLocalPosition; // ตำแหน่งฝุ่น
            burstVisual.position = ToWorld(local); // วางฝุ่น
            burstVisual.localScale = burstBaseScale * Mathf.Lerp(0.5f, 1.3f, f); // ขยายฝุ่น
        }

        private Vector3 ToWorld(Vector3 parentLocal) => transform.parent != null ? transform.parent.TransformPoint(parentLocal) : parentLocal; // แปลงจุดจาก parent เป็นโลก

        private void SetBurstShown(bool on) // แสดง/ซ่อนฝุ่น
        {
            burstShown = on; // จำสถานะ
            if (burstRenderers == null) return; // ไม่มี Renderer ก็จบ
            foreach (Renderer r in burstRenderers) // วนทุก Renderer
            {
                if (r != null) r.enabled = on; // เปิด/ปิด
            }
        }

        private void SetActive(bool on) // เปิด/ปิดอันตราย
        {
            active = on; // จำสถานะ
            foreach (Collider c in colliders) // วนทุก collider
            {
                if (c != null) c.enabled = on; // เปิด/ปิด collider
            }
            foreach (Renderer r in renderers) // วนทุก Renderer
            {
                if (r != null) r.enabled = on; // เปิด/ปิดการแสดงผล
            }
            if (!on) transform.localPosition = homeLocalPosition; // ซ่อนแล้วกลับบ้าน
        }
    }
}

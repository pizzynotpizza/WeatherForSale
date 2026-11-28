using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ขณะร่อน ยกแขนขึ้นและวางมือบนเสาจับสองข้างของเครื่องร่อน และให้ขาห้อยแกว่งแบบลูกตุ้ม
    /// (<see cref="PlayerAnimator"/> ค้างท่ายืนตอนร่อน). ใช้ humanoid IK (base layer ต้องเปิด IK Pass).
    /// เสาอยู่บนแกน X ของเครื่องร่อนที่ +-<see cref="gripHalfWidth"/> (<see cref="GlideMode.Glider"/>). ค่อย ๆ เฟดเข้าออก.
    /// เป็นภาพอย่างเดียว อยู่บนโมเดลคู่กับ Animator. Implements: story-004 Valley 1.
    /// </summary>
    [RequireComponent(typeof(Animator))] // ต้องมี Animator
    public sealed class GlideHandsIK : MonoBehaviour // IK มือและขาตอนร่อน
    {
        [SerializeField, Min(0f), Tooltip("Distance of each handle pole from the glider's centre line, metres.")] // ระยะเสาจากกึ่งกลาง
        private float gripHalfWidth = 0.32f; // ครึ่งความกว้างที่จับ

        [SerializeField, Min(0.1f), Tooltip("How fast the arms blend onto / off the bar, weight per second.")] // ความเร็วเฟด
        private float blendSpeed = 6f; // น้ำหนัก IK ต่อวินาที

        [SerializeField, Tooltip("Elbow hint, model-local metres from the shoulder line centre (X is mirrored per arm): elbows out to the sides and slightly back.")] // ตำแหน่งชี้ศอก
        private Vector3 elbowHint = new Vector3(0.6f, 1.0f, 0f); // ให้ศอกกางออกข้าง

        [Header("Legs")] // หมวดขา
        [SerializeField, Tooltip("Where each foot hangs at rest, model-local metres (X mirrored per leg): a little apart, lifted and behind the hips.")] // ตำแหน่งเท้าพัก
        private Vector3 footRest = new Vector3(0.09f, 0.1f, -0.1f); // เท้าห้อยหลังสะโพก

        [SerializeField, Min(0f), Tooltip("Forward / back swing of each foot, metres (the legs swing in opposite phase).")] // ระยะแกว่งเท้า
        private float footSwing = 0.13f; // แกว่งหน้า-หลังกี่เมตร

        [SerializeField, Min(0.01f), Tooltip("Seconds per full leg swing.")] // คาบแกว่งขา
        private float swingPeriod = 1.6f; // วินาทีต่อรอบแกว่ง

        [SerializeField, Tooltip("Knee hint, model-local metres (X mirrored per leg): knees a little forward.")] // ตำแหน่งชี้เข่า
        private Vector3 kneeHint = new Vector3(0.12f, 0.35f, 0.45f); // ให้เข่าไปข้างหน้าเล็กน้อย

        private Animator animator; // Animator ของโมเดล
        private GlideMode glide; // โหมดร่อนของผู้เล่น
        private float weight; // น้ำหนัก IK ปัจจุบัน

        [Header("Grip")] // หมวดการจับ
        [SerializeField, Min(0f), Tooltip("Bar radius plus a little: the palm sits this far inside the pole's centre line (on Sam's side), metres.")] // ระยะฝ่ามือจากเสา
        private float palmClearance = 0.035f; // ฝ่ามือห่างแกนเสา

        [SerializeField, Range(0f, 1f), Tooltip("Where the bar crosses the hand, as a fraction of the hand's length from the wrist (Sam's rig has no finger bones, so the flat hand is placed, not curled).")] // ตำแหน่งเสาบนมือ
        private float barAcrossHand = 0.55f; // สัดส่วนจากข้อมือ

        private Hand left, right; // ข้อมูลมือซ้ายและขวา

        /// <summary>แกนของมือในท่า bind (local ของกระดูกมือ) และความยาวข้อมือถึงข้อนิ้ว</summary>
        private struct Hand // ข้อมูลมือ
        {
            public Quaternion LocalFrame; // forward = หน้าฝ่ามือ, up = ทิศนิ้ว (local ของกระดูก)
            public float Palm; // ความยาวมือ
        }

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            animator = GetComponent<Animator>(); // เก็บ Animator
            left = MeasureHand(HumanBodyBones.LeftHand, HumanBodyBones.LeftLowerArm); // วัดมือซ้าย
            right = MeasureHand(HumanBodyBones.RightHand, HumanBodyBones.RightLowerArm); // วัดมือขวา
        }

        /// <summary>
        /// อ่านแกนมือจากท่า bind (กางแขน คว่ำมือ). rig ไม่มีกระดูกนิ้ว จึงให้นิ้วชี้ตามแขนท่อนล่าง
        /// และฝ่ามือคว่ำลง; ความยาวมือประมาณ 0.4 ของแขนท่อนล่าง.
        /// </summary>
        private Hand MeasureHand(HumanBodyBones hand, HumanBodyBones forearm) // วัดแกนและขนาดมือ
        {
            Transform h = animator.GetBoneTransform(hand), f = animator.GetBoneTransform(forearm); // กระดูกมือและแขนล่าง
            if (h == null || f == null) return new Hand { LocalFrame = Quaternion.identity, Palm = 0.06f }; // ไม่มีกระดูกใช้ค่าสำรอง
            Vector3 fingers = h.InverseTransformDirection(h.position - f.position).normalized; // ทิศนิ้ว
            Vector3 palm = Vector3.ProjectOnPlane(h.InverseTransformDirection(Vector3.down), fingers).normalized; // ทิศหน้าฝ่ามือ
            return new Hand { LocalFrame = Quaternion.LookRotation(palm, fingers), Palm = Vector3.Distance(h.position, f.position) * 0.4f }; // ส่งข้อมูลมือ
        }

        /// <summary>
        /// เป้า IK ของมือบนเสา: นิ้วชี้ขึ้นตามเครื่องร่อน ฝ่ามือหันออกแนบด้านในเสา จับที่ <see cref="barAcrossHand"/>
        /// ของความยาวมือ. <paramref name="side"/> = -1 เสาซ้าย, +1 เสาขวา.
        /// </summary>
        private void SetGrip(AvatarIKGoal goal, Hand hand, Transform bar, float side) // วางมือบนเสา
        {
            Vector3 up = bar.up, outward = bar.right * side; // ทิศขึ้นและทิศออกด้านข้าง
            Quaternion world = Quaternion.LookRotation(outward, up) * Quaternion.Inverse(hand.LocalFrame); // มุมมือในโลก
            Vector3 wrist = bar.TransformPoint(side * gripHalfWidth, 0f, 0f) - up * hand.Palm * barAcrossHand - outward * palmClearance; // ตำแหน่งข้อมือ
            animator.SetIKPosition(goal, wrist); // ตั้งตำแหน่งมือ
            animator.SetIKRotation(goal, world); // ตั้งมุมมือ
        }

        private void OnAnimatorIK(int layerIndex) // Unity เรียกตอนคำนวณ IK
        {
            if (glide == null) glide = GetComponentInParent<GlideMode>(); // หา GlideMode (ถูกเพิ่มตอนร่อนครั้งแรก)
            Transform bar = glide != null ? glide.Glider : null; // เครื่องร่อนที่กำลังใช้
            weight = Mathf.MoveTowards(weight, bar != null ? 1f : 0f, blendSpeed * Time.deltaTime); // เฟดน้ำหนัก IK

            if (weight <= 0f || bar == null) // ไม่ได้ร่อน
            {
                SetWeights(0f); // ปิด IK ทั้งหมด
                return; // จบ
            }

            SetWeights(weight); // ตั้งน้ำหนัก IK
            SetGrip(AvatarIKGoal.LeftHand, left, bar, -1f); // มือซ้ายจับเสาซ้าย
            SetGrip(AvatarIKGoal.RightHand, right, bar, 1f); // มือขวาจับเสาขวา

            animator.SetIKHintPosition(AvatarIKHint.LeftElbow, transform.TransformPoint(new Vector3(-elbowHint.x, elbowHint.y, elbowHint.z))); // ชี้ศอกซ้าย
            animator.SetIKHintPosition(AvatarIKHint.RightElbow, transform.TransformPoint(elbowHint)); // ชี้ศอกขวา

            float phase = Time.time * 2f * Mathf.PI / swingPeriod; // เฟสการแกว่งขา
            float swing = Mathf.Sin(phase) * footSwing; // ระยะแกว่งหน้า-หลัง
            float lift = (1f - Mathf.Cos(2f * phase)) * 0.25f * footSwing; // ยกเท้าเล็กน้อยที่ปลายแกว่ง
            animator.SetIKPosition(AvatarIKGoal.LeftFoot, transform.TransformPoint(new Vector3(-footRest.x, footRest.y + lift, footRest.z + swing))); // เท้าซ้าย
            animator.SetIKPosition(AvatarIKGoal.RightFoot, transform.TransformPoint(new Vector3(footRest.x, footRest.y + lift, footRest.z - swing))); // เท้าขวา (แกว่งสลับ)
            animator.SetIKHintPosition(AvatarIKHint.LeftKnee, transform.TransformPoint(new Vector3(-kneeHint.x, kneeHint.y, kneeHint.z))); // ชี้เข่าซ้าย
            animator.SetIKHintPosition(AvatarIKHint.RightKnee, transform.TransformPoint(kneeHint)); // ชี้เข่าขวา
        }

        private void SetWeights(float w) // ตั้งน้ำหนัก IK ทุกส่วน
        {
            animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, w); // ตำแหน่งมือซ้าย
            animator.SetIKPositionWeight(AvatarIKGoal.RightHand, w); // ตำแหน่งมือขวา
            animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, w); // มุมมือซ้าย
            animator.SetIKRotationWeight(AvatarIKGoal.RightHand, w); // มุมมือขวา
            animator.SetIKHintPositionWeight(AvatarIKHint.LeftElbow, w); // ศอกซ้าย
            animator.SetIKHintPositionWeight(AvatarIKHint.RightElbow, w); // ศอกขวา
            animator.SetIKPositionWeight(AvatarIKGoal.LeftFoot, w); // เท้าซ้าย
            animator.SetIKPositionWeight(AvatarIKGoal.RightFoot, w); // เท้าขวา
            animator.SetIKHintPositionWeight(AvatarIKHint.LeftKnee, w); // เข่าซ้าย
            animator.SetIKHintPositionWeight(AvatarIKHint.RightKnee, w); // เข่าขวา
        }
    }
}

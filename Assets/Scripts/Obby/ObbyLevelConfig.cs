using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ค่าที่นักออกแบบปรับได้ของหนึ่งด่าน obby: การเคลื่อนที่, เวลา, ความสูงที่ตาย และกล้อง.
    /// สร้างหนึ่ง asset ต่อด่าน (Assets/Create/Weather For Sale/Obby Level Config).
    /// Implements: design/game-brief.md และ story-001-obby-first-level.md.
    /// </summary>
    [CreateAssetMenu(fileName = "ObbyLevelConfig", menuName = "Weather For Sale/Obby Level Config")] // เมนูสร้าง asset
    public sealed class ObbyLevelConfig : ScriptableObject // ไฟล์ตั้งค่าด่าน
    {
        [Header("Player movement")] // หมวดการเคลื่อนที่ผู้เล่น
        [Tooltip("Top horizontal speed in metres per second.")] // คำอธิบาย
        [Min(0f)] public float moveSpeed = 6f; // ความเร็ววิ่งสูงสุด

        [Tooltip("Horizontal acceleration on the ground, metres per second squared.")] // คำอธิบาย
        [Min(0f)] public float groundAcceleration = 45f; // ความเร่งบนพื้น

        [Tooltip("Horizontal acceleration in the air as a fraction of ground acceleration (0..1).")] // คำอธิบาย
        [Range(0f, 1f)] public float airControl = 0.6f; // บังคับกลางอากาศได้แค่ไหน

        [Tooltip("How fast the character turns toward the move direction, degrees per second.")] // คำอธิบาย
        [Min(0f)] public float turnSpeed = 720f; // ความเร็วหันตัว

        [Tooltip("Upward speed at the moment of a jump, metres per second.")] // คำอธิบาย
        [Min(0f)] public float jumpSpeed = 9f; // ความเร็วกระโดด

        [Tooltip("Downward acceleration, metres per second squared (positive number).")] // คำอธิบาย
        [Min(0f)] public float gravity = 25f; // แรงโน้มถ่วง

        [Tooltip("Terminal falling speed, metres per second (positive number).")] // คำอธิบาย
        [Min(0f)] public float maxFallSpeed = 40f; // ความเร็วตกสูงสุด

        [Tooltip("Seconds after leaving a ledge during which a jump is still allowed.")] // คำอธิบาย
        [Min(0f)] public float coyoteTime = 0.1f; // เวลากระโดดได้หลังเดินตกขอบ

        [Tooltip("Seconds a jump press is remembered before landing.")] // คำอธิบาย
        [Min(0f)] public float jumpBufferTime = 0.12f; // จำปุ่มกระโดดก่อนถึงพื้น

        [Tooltip("Small downward speed applied while grounded so the controller stays glued to the floor.")] // คำอธิบาย
        [Min(0f)] public float groundedStickSpeed = 2f; // แรงกดติดพื้น

        [Header("Level rules")] // หมวดกติกาด่าน
        [Tooltip("Time limit for the level in seconds. The timer keeps running across respawns.")] // คำอธิบาย
        [Min(1f)] public float levelTimeSeconds = 180f; // เวลาจำกัดของด่าน

        [Tooltip("Remaining seconds at or below which the HUD timer is shown in the warning colour.")] // คำอธิบาย
        [Min(0f)] public float lowTimeWarningSeconds = 30f; // เวลาที่เริ่มเตือน

        [Tooltip("World Y below which the player counts as fallen and respawns at the last checkpoint.")] // คำอธิบาย
        public float killHeight = -15f; // ต่ำกว่านี้นับว่าตก

        [Tooltip("Metres above a checkpoint's respawn point at which the player is placed.")] // คำอธิบาย
        [Min(0f)] public float respawnHeightOffset = 0.25f; // ความสูงตอนเกิดใหม่

        [Header("Camera")] // หมวดกล้อง
        [Tooltip("Distance from the pivot to the camera, metres.")] // คำอธิบาย
        [Min(0.1f)] public float cameraDistance = 2.75f; // ระยะกล้องเริ่มต้น

        [Tooltip("Closest the player can zoom in, metres. 0 = first person.")] // คำอธิบาย
        [Min(0f)] public float cameraMinDistance = 0f; // ซูมเข้าใกล้สุด

        [Tooltip("Farthest the player can zoom out, metres.")] // คำอธิบาย
        [Min(0.1f)] public float cameraMaxDistance = 4f; // ซูมออกไกลสุด

        [Tooltip("Zooming closer than this (metres) snaps to first person.")] // คำอธิบาย
        [Min(0f)] public float firstPersonEnterDistance = 0.75f; // ใกล้กว่านี้เข้ามุมมองบุคคลที่หนึ่ง

        [Tooltip("The player model is hidden (shadow kept) when the camera is closer than this, metres.")] // คำอธิบาย
        [Min(0f)] public float firstPersonHideDistance = 0.5f; // ใกล้กว่านี้ซ่อนโมเดล

        [Tooltip("Camera height above the player's feet in first person, metres (eye level).")] // คำอธิบาย
        public float firstPersonEyeHeight = 1.25f; // ความสูงระดับตา

        [Tooltip("Lowest pitch in first person, degrees (negative looks up).")] // คำอธิบาย
        public float firstPersonMinPitch = -60f; // มองขึ้นได้สุดในบุคคลที่หนึ่ง

        [Tooltip("Metres zoomed per mouse-wheel notch.")] // คำอธิบาย
        [Min(0f)] public float scrollZoomStep = 0.5f; // ซูมต่อการหมุนล้อเมาส์

        [Tooltip("Metres zoomed when two fingers spread apart by one full screen height.")] // คำอธิบาย
        [Min(0f)] public float pinchZoomPerScreen = 8f; // ซูมด้วยสองนิ้ว

        [Tooltip("Higher = the camera reaches a new zoom distance faster.")] // คำอธิบาย
        [Min(0f)] public float zoomSharpness = 12f; // ความไวของการซูม

        [Tooltip("Height of the camera pivot above the player's feet, metres.")] // คำอธิบาย
        public float cameraPivotHeight = 1.1f; // ความสูงจุดหมุนกล้อง

        [Tooltip("Pitch the camera starts at, degrees (positive looks down).")] // คำอธิบาย
        public float cameraStartPitch = 18f; // มุมก้มเริ่มต้น

        [Tooltip("Lowest pitch, degrees (negative looks up).")] // คำอธิบาย
        public float cameraMinPitch = -10f; // มุมเงยสุด

        [Tooltip("Highest pitch, degrees.")] // คำอธิบาย
        public float cameraMaxPitch = 65f; // มุมก้มสุด

        [Tooltip("Mouse look speed in degrees per pixel (hold right mouse button).")] // คำอธิบาย
        [Min(0f)] public float mouseLookSensitivity = 0.15f; // ความไวเมาส์

        [Tooltip("Touch look speed in degrees per screen pixel dragged.")] // คำอธิบาย
        [Min(0f)] public float touchLookSensitivity = 0.2f; // ความไวการลากนิ้ว

        [Tooltip("Gamepad right-stick look speed in degrees per second.")] // คำอธิบาย
        [Min(0f)] public float gamepadLookSpeed = 140f; // ความไวจอยขวา

        [Tooltip("Higher = the camera pivot catches up with the player faster.")] // คำอธิบาย
        [Min(0f)] public float cameraFollowSharpness = 14f; // ความไวที่กล้องตามผู้เล่น
    }
}

using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ช่องลม: ขณะผู้เล่นอยู่ใน trigger จะถูกยกขึ้น (<see cref="PlayerController.AddLift"/>) จนถึงความเร็วสูงสุด
    /// จึงลอยขึ้นและบังคับออกไปยังขอบที่สูงกว่าได้. Implements: story-004 Valley 2.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class UpdraftVent : MonoBehaviour // ช่องลมพัดขึ้น
    {
        [SerializeField, Min(0f), Tooltip("Upward acceleration added while inside, metres per second squared. Must beat gravity (25) to lift: the net lift is this minus gravity.")] // แรงยก
        private float liftAcceleration = 55f; // ความเร่งขึ้นข้างบน

        [SerializeField, Min(0f), Tooltip("Upward speed the lift will not push the player beyond, metres per second.")] // ความเร็วขึ้นสูงสุด
        private float maxUpSpeed = 8.5f; // เพดานความเร็วขาขึ้น

        private PlayerController playerInside; // ผู้เล่นที่อยู่ในช่องลม

        private void OnTriggerEnter(Collider other) // มีอะไรเข้ามา
        {
            PlayerController player = other.GetComponentInParent<PlayerController>(); // หาผู้เล่น
            if (player == null) return;
            if (playerInside == null) WeatherForSale.Audio.GameAudio.PlayKey("Updraft"); // เสียงลมพุ่งตอนเริ่มถูกยก
            playerInside = player; // จำผู้เล่นไว้
        }

        private void OnTriggerExit(Collider other) // มีอะไรออกไป
        {
            if (other.GetComponentInParent<PlayerController>() != null) playerInside = null; // ผู้เล่นออกแล้ว
        }

        private void Update() // ทุกเฟรม
        {
            if (playerInside == null) return;
            playerInside.AddLift(liftAcceleration, maxUpSpeed); // ยกผู้เล่นขึ้น
            WeatherForSale.Audio.GameAudio.NotifyLift(); // เสียงลมเป่าขณะถูกยก
        }
    }
}

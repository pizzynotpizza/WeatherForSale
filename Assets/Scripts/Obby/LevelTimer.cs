using System; // ใช้ Action และ Math

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ตัวจับเวลานับถอยหลังของด่าน (C# ธรรมดา ไม่พึ่ง Unity) เจ้าของเรียก Tick ด้วย delta time.
    /// การเกิดใหม่ไม่รีเซ็ตเวลา นับลงจนกว่า <see cref="Stop"/> หรือหมดเวลา. Implements: story-001.
    /// </summary>
    public sealed class LevelTimer // คลาสตัวจับเวลา
    {
        /// <summary>เกิดครั้งเดียวเมื่อเวลาเหลือศูนย์</summary>
        public event Action Expired; // แจ้งว่าหมดเวลา

        /// <summary>เวลาทั้งหมด (วินาที)</summary>
        public float Duration { get; } // ความยาวเวลาทั้งหมด

        /// <summary>เวลาที่เหลือ ไม่ต่ำกว่าศูนย์</summary>
        public float Remaining { get; private set; } // เวลาที่เหลือ

        /// <summary>true ขณะกำลังนับถอยหลัง</summary>
        public bool IsRunning { get; private set; } // กำลังเดินอยู่ไหม

        /// <summary>true เมื่อเวลาหมดแล้ว</summary>
        public bool HasExpired { get; private set; } // หมดเวลาแล้วหรือยัง

        /// <summary>สร้างตัวจับเวลาที่หยุดอยู่ ด้วยเวลาเป็นวินาที</summary>
        public LevelTimer(float durationSeconds) // สร้างตัวจับเวลาใหม่
        {
            Duration = Math.Max(0f, durationSeconds); // กันเวลาติดลบ
            Remaining = Duration; // เริ่มด้วยเวลาเต็ม
        }

        /// <summary>เริ่ม/เดินต่อ ไม่มีผลถ้าหมดเวลาแล้ว</summary>
        public void Start() // เริ่มนับ
        {
            if (!HasExpired) IsRunning = true; // เดินต่อเฉพาะตอนยังไม่หมดเวลา
        }

        /// <summary>หยุดนับแต่เก็บเวลาที่เหลือ (ใช้ตอนผ่านด่าน)</summary>
        public void Stop() => IsRunning = false; // หยุดนับเวลา

        /// <summary>เดินเวลาไป <paramref name="deltaSeconds"/> ถ้ากำลังนับอยู่</summary>
        public void Tick(float deltaSeconds) // เรียกทุกเฟรม
        {
            if (!IsRunning || deltaSeconds <= 0f) return; // ไม่ได้นับหรือ delta ไม่ถูกต้องก็ข้าม

            Remaining -= deltaSeconds; // ลดเวลาที่เหลือ
            if (Remaining > 0f) return; // ยังเหลือเวลาก็จบ

            Remaining = 0f; // ล็อกไว้ที่ศูนย์
            IsRunning = false; // หยุดนับ
            HasExpired = true; // บันทึกว่าหมดเวลา
            Expired?.Invoke(); // แจ้งว่าหมดเวลา
        }
    }
}

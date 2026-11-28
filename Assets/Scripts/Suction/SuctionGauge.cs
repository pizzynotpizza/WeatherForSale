using System; // ใช้ Action และ Math

namespace WeatherForSale.Suction // กลุ่มโค้ดของมินิเกมดูดอากาศ
{
    /// <summary>
    /// เกจ "Collecting" ของมินิเกมดูด เป็น C# ล้วนจึงทดสอบได้โดยไม่ต้องมี scene ค่าอยู่ช่วง 0..<see cref="Max"/>
    /// เริ่มที่ 0 และลดลงเองได้จนกว่าจะเต็ม เต็มแล้วจะค้างไว้ ทุกครั้งที่แตะช่วงใหม่ (ทีละ <see cref="StepSize"/>)
    /// จะยิง <see cref="StepReached"/> หนึ่งครั้ง ลดลงแล้วขึ้นใหม่จะไม่ยิงซ้ำ (story-003 ข้อ 2-6)
    /// </summary>
    public sealed class SuctionGauge // เกจการดูดอากาศ
    {
        /// <summary>ยิงพร้อมเลขช่วง (เริ่มที่ 1) เมื่อถึงช่วงใหม่ (ไม่ยิงตอนเต็ม)</summary>
        public event Action<int> StepReached; // เหตุการณ์ถึงช่วงใหม่

        /// <summary>ยิงครั้งเดียวเมื่อเกจถึง <see cref="Max"/></summary>
        public event Action Filled; // เหตุการณ์เกจเต็ม

        /// <summary>ค่าสูงสุดของเกจ (ปกติ 100)</summary>
        public float Max { get; } // ค่าเต็มของเกจ

        /// <summary>ระยะต่อหนึ่งช่วงที่สุ่มปุ่มใหม่ 0 หรือน้อยกว่าคือไม่มีช่วง</summary>
        public float StepSize { get; } // ขนาดของแต่ละช่วง

        /// <summary>ค่าที่ลดลงต่อวินาทีตอนยังไม่เต็ม 0 คือไม่ลด</summary>
        public float DecayPerSecond { get; } // ความเร็วที่เกจลดลง

        /// <summary>ค่าปัจจุบัน อยู่ในช่วง 0..<see cref="Max"/> เสมอ</summary>
        public float Value { get; private set; } // ค่าเกจตอนนี้

        /// <summary>ค่าเป็นสัดส่วน 0..1</summary>
        public float Normalized => Max > 0f ? Value / Max : 1f; // แปลงเป็น 0-1 สำหรับวาดหลอด

        /// <summary>true เมื่อเกจเต็มแล้ว หลังจากนั้นค่าไม่เปลี่ยนอีก</summary>
        public bool IsFull { get; private set; } // เกจเต็มหรือยัง

        /// <summary>ช่วงสูงสุดที่เคยถึง (0 = ยังไม่ถึง)</summary>
        public int HighestStep { get; private set; } // ช่วงสูงสุดที่ผ่านมา

        /// <summary>สร้างเกจเปล่า</summary>
        /// <param name="max">ค่าเต็ม ถ้าน้อยกว่า 1 จะเป็น 1</param>
        /// <param name="stepSize">ขนาดช่วงที่สุ่มปุ่มใหม่ (เช่น 25 คือทุก 25%) 0 = ไม่มีช่วง</param>
        /// <param name="decayPerSecond">ค่าที่ลดต่อวินาที 0 = ไม่ลด</param>
        public SuctionGauge(float max = 100f, float stepSize = 25f, float decayPerSecond = 0f) // สร้างเกจ
        {
            Max = Math.Max(1f, max); // ค่าเต็มอย่างน้อย 1
            StepSize = Math.Max(0f, stepSize); // ขนาดช่วงไม่ติดลบ
            DecayPerSecond = Math.Max(0f, decayPerSecond); // ความเร็วลดไม่ติดลบ
        }

        /// <summary>เพิ่ม <paramref name="amount"/> (กดถูกหนึ่งครั้ง) ไม่ทำอะไรถ้าค่าไม่เป็นบวกหรือเต็มแล้ว</summary>
        public void Add(float amount) // เพิ่มค่าเกจ
        {
            if (IsFull || amount <= 0f) return; // เต็มแล้วหรือค่าไม่ถูกต้อง
            Value = Math.Min(Max, Value + amount); // บวกค่าแต่ไม่เกินค่าเต็ม

            if (Value >= Max) // ถึงค่าเต็ม
            {
                IsFull = true; // จำว่าเต็มแล้ว
                Filled?.Invoke(); // แจ้งว่าเกจเต็ม
                return; // จบ ไม่ต้องเช็คช่วง
            }

            if (StepSize <= 0f) return; // ไม่มีระบบช่วง
            int step = (int)Math.Floor(Value / StepSize); // ช่วงที่ค่าปัจจุบันอยู่
            while (HighestStep < step) // ยังมีช่วงใหม่ที่ยังไม่แจ้ง
            {
                HighestStep++; // ขยับช่วงสูงสุด
                StepReached?.Invoke(HighestStep); // แจ้งว่าถึงช่วงใหม่
            }
        }

        /// <summary>ลดค่าตามเวลา <paramref name="deltaSeconds"/> ไม่ต่ำกว่า 0 และไม่ทำอะไรเมื่อเต็มแล้ว</summary>
        public void Tick(float deltaSeconds) // ลดเกจตามเวลา
        {
            if (IsFull || DecayPerSecond <= 0f || deltaSeconds <= 0f) return; // ไม่ต้องลด
            Value = Math.Max(0f, Value - DecayPerSecond * deltaSeconds); // ลดค่าแต่ไม่ติดลบ
        }
    }
}

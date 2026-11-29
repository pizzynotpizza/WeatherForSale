using System; // ใช้ Action สำหรับ event
using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>สถานะของการสู้บอส เรียงตามลำดับที่วนผ่าน.</summary>
    public enum BossState // สถานะบอส
    {
        /// <summary>ยังไม่เริ่ม.</summary>
        Idle, // ยังไม่เริ่ม
        /// <summary>ช่วงเปิดตัว ยังไม่โจมตี.</summary>
        Intro, // ช่วงเปิดตัว
        /// <summary>กำลังเล่นท่าโจมตี.</summary>
        Attack, // กำลังโจมตี
        /// <summary>ลอยต่ำลงและโชว์ว่าเหนื่อย; ต่อไปเปิดให้ดูด.</summary>
        Tired, // บอสเหนื่อย
        /// <summary>ผู้เล่นเติมเกจดูด.</summary>
        Suction, // กำลังดูด
        /// <summary>ดูดสำเร็จ: บอสกุมหัวเจ็บ.</summary>
        Pain, // บอสเจ็บ
        /// <summary>HP เป็น 0: ถูกดูดเข้าขวด.</summary>
        Defeated, // แพ้แล้ว
        /// <summary>การสู้จบ (ผู้เล่นแพ้หรือหมดเวลา).</summary>
        Stopped, // หยุดการสู้
    }

    /// <summary>
    /// Tempest บอสลับ. state machine เล็กๆ: Attack(ท่า) -> Tired -> Suction -> Attack ... จน HP เป็น 0 (Defeated).
    /// ท่าโจมตีเป็น asset <see cref="BossAttackPattern"/> คลาสนี้จึงไม่รู้จักท่าใดเลย. ดูดสำเร็จลด HP หนึ่ง; หมดเวลาก่อนเต็มบอสฟื้น.
    /// Implements: story-008 criteria 2, 5, 6, 7.
    /// </summary>
    public sealed class TempestBoss : MonoBehaviour // ตัวควบคุมบอส Tempest
    {
        [SerializeField] private BossConfig config; // ค่าตั้งการสู้บอส
        [SerializeField, Tooltip("The Tempest model; turns to face the player and bobs.")] private Transform visual; // โมเดลบอส
        [SerializeField] private BossSuction suction; // ระบบดูด
        [SerializeField, Tooltip("Where the boss is drawn to when defeated (the purple bottle).")] private Transform absorbTarget; // ขวดบนพื้นที่บอสถูกดูดเข้า
        [SerializeField, Min(0.2f), Tooltip("Seconds the defeat animation takes.")] private float defeatSeconds = 2.4f; // เวลาแอนิเมชันแพ้
        [SerializeField, Tooltip("Optional rigged model animator. When set, the pain moment triggers \"Pain\"; without one the boss shakes and squashes instead.")] private Animator painAnimator; // animator ท่าเจ็บ (ถ้ามี)

        private IBossArena arena; // สนามที่บอสสู้
        private float targetHeight; // ความสูงเป้าหมายของบอส
        private Vector3 baseScale = Vector3.one; // สเกลเดิมของโมเดล
        private Vector3 baseLocalPosition; // ตำแหน่งจัดกลางของโมเดล (คงไว้ตอนสั่น)
        private Coroutine loop; // coroutine วงจรการโจมตี
        private float painStarted; // เวลาที่เริ่มเจ็บ

        /// <summary>สถานะปัจจุบัน.</summary>
        public BossState State { get; private set; } = BossState.Idle; // สถานะบอสตอนนี้

        /// <summary>HP ปัจจุบัน.</summary>
        public int Hp { get; private set; } // HP ตอนนี้

        /// <summary>HP สูงสุด.</summary>
        public int MaxHp => config != null ? config.bossMaxHp : 1; // HP สูงสุดจาก config

        /// <summary>จำนวนรอบที่จบแล้ว (หนึ่งรอบ = ท่าของเฟส แล้วช่วงเหนื่อย).</summary>
        public int Round { get; private set; } // นับรอบ

        /// <summary>เฟส 1-3 ตาม HP ที่เหลือ (ดู <see cref="BossConfig"/>).</summary>
        public int Phase => PhaseForHp(Hp); // เฟสปัจจุบัน

        /// <summary>เรียกทุกครั้งที่สถานะเปลี่ยน.</summary>
        public event Action<BossState> StateChanged; // แจ้งเปลี่ยนสถานะ

        /// <summary>เรียกพร้อม (hp, max) ทุกครั้งที่ HP เปลี่ยน.</summary>
        public event Action<int, int> HpChanged; // แจ้ง HP เปลี่ยน

        /// <summary>เรียกพร้อมชื่อท่าเมื่อเริ่มโจมตี.</summary>
        public event Action<string> PatternStarted; // แจ้งเริ่มท่า

        /// <summary>เรียกเมื่อดูดสำเร็จและลด HP.</summary>
        public event Action Hit; // แจ้งบอสโดน

        /// <summary>เรียกพร้อมเฟสใหม่เมื่อเปลี่ยน (2 หรือ 3).</summary>
        public event Action<int> PhaseChanged; // แจ้งเปลี่ยนเฟส

        /// <summary>เรียกหลังดูดสำเร็จเมื่อบอสดรอปคริสตัล.</summary>
        public event Action ItemDropped; // แจ้งดรอปคริสตัล

        /// <summary>เรียกเมื่อหมดเวลาดูดก่อนเกจเต็ม.</summary>
        public event Action SuctionFailed; // แจ้งดูดไม่สำเร็จ

        /// <summary>เรียกเมื่อเริ่มแอนิเมชันแพ้ (ขวดโผล่ได้แล้ว).</summary>
        public event Action DefeatStarted; // แจ้งเริ่มแพ้

        /// <summary>เรียกครั้งเดียวเมื่อบอสหายไป.</summary>
        public event Action Defeated; // แจ้งบอสหายไปแล้ว

        private int PhaseForHp(int hp) // หาเฟสจาก HP
        {
            if (config == null) return 1; // ไม่มี config ถือเป็นเฟส 1
            if (hp <= config.phase3AtHp) return 3; // HP ต่ำพอ เฟส 3
            return hp <= config.phase2AtHp ? 2 : 1; // ไม่งั้นเฟส 2 หรือ 1
        }

        /// <summary>ความสูงกลางตัวเหนือพื้นตอนเริ่มสู้ (ที่ฉากวางบอสไว้). ทุกรอบกลับมาที่นี่.</summary>
        public float RestHeight { get; private set; } // ความสูงพักของบอส

        /// <summary>ตั้งความสูงกลางตัวเหนือพื้น (ทุกท่าใหม่รีเซ็ตเป็น <see cref="RestHeight"/>).</summary>
        public void SetTargetHeight(float centreHeight) => targetHeight = centreHeight; // ตั้งความสูงเป้าหมาย

        /// <summary>ให้สนามแก่บอส. เรียกก่อน <see cref="Begin"/>.</summary>
        public void Initialize(IBossArena bossArena) // เตรียมบอสก่อนสู้
        {
            arena = bossArena; // จำสนาม
            Hp = config.bossMaxHp; // HP เต็ม
            RestHeight = transform.position.y - arena.Center.y; // ใช้ความสูงที่ฉากวางไว้ตลอดการสู้
            if (RestHeight < 1f) RestHeight = config.bossHoverHeight; // ต่ำเกิน ใช้ค่าจาก config
            targetHeight = RestHeight; // เริ่มที่ความสูงพัก
            if (visual != null) // มีโมเดล
            {
                baseScale = visual.localScale; // จำสเกลเดิม
                baseLocalPosition = visual.localPosition; // จำตำแหน่งเดิม
            }
            HpChanged?.Invoke(Hp, config.bossMaxHp); // แจ้ง HP เริ่มต้น
        }

        /// <summary>เริ่มวงจรการโจมตี.</summary>
        public void Begin() // เริ่มสู้
        {
            if (loop != null || arena == null) return; // เริ่มแล้วหรือยังไม่มีสนาม ข้าม
            loop = StartCoroutine(Cycle()); // เริ่มวงจร
        }

        /// <summary>หยุดวงจร (ผู้เล่นแพ้หรือหมดเวลา). บอสอยู่ที่เดิม.</summary>
        public void Stop() // หยุดสู้
        {
            if (loop != null) StopCoroutine(loop); // หยุด coroutine
            loop = null; // ล้างตัวอ้างอิง
            if (suction != null) suction.End(); // ปิดการดูด
            if (State != BossState.Defeated) SetState(BossState.Stopped); // ตั้งสถานะหยุดถ้ายังไม่แพ้
        }

        private void Update() // ทำงานทุกเฟรม
        {
            if (arena == null || State == BossState.Defeated) return; // ไม่มีสนามหรือแพ้แล้ว ข้าม
            float bob = Mathf.Sin(Time.time * 1.6f) * 0.25f; // ลอยขึ้นลงเบาๆ
            if (!attackMovesBoss) // ท่าไม่ได้ขยับบอสเอง ลอยกลับกลาง
            {
                Vector3 p = transform.position; // ตำแหน่งปัจจุบัน
                p.y = Mathf.Lerp(p.y, arena.Center.y + targetHeight + bob, 1f - Mathf.Exp(-4f * Time.deltaTime)); // ค่อยๆ ไปความสูงเป้าหมาย
                float side = 1f - Mathf.Exp(-2.5f * Time.deltaTime); // อัตราลอยกลับกลางแนวราบ
                p.x = Mathf.Lerp(p.x, arena.Center.x, side); // ลอยกลับกลางแกน X
                p.z = Mathf.Lerp(p.z, arena.Center.z, side); // ลอยกลับกลางแกน Z
                transform.position = p; // ตั้งตำแหน่งใหม่
            }

            if (State == BossState.Pain && visual != null && painAnimator == null) // ไม่มี rig: สั่นและบีบแทนท่าเจ็บ
            {
                float k = Mathf.Clamp01(1f - (Time.time - painStarted) / config.painSeconds); // ความแรงที่ค่อยๆ ลด
                visual.localPosition = baseLocalPosition + new Vector3(Mathf.Sin(Time.time * 55f), Mathf.Cos(Time.time * 47f) * 0.5f, 0f) * (0.35f * k); // สั่นโมเดล
                visual.localScale = baseScale * (1f - 0.12f * Mathf.Sin(Mathf.Clamp01(1f - k) * Mathf.PI)); // บีบตัวแล้วคืน
            }

            if (visual != null && arena.Player != null) // หันหน้าหาผู้เล่น
            {
                Vector3 to = arena.Player.position - visual.position; // ทิศไปผู้เล่น
                to.y = 0f; // หมุนแนวราบเท่านั้น
                if (to.sqrMagnitude > 0.01f) visual.rotation = Quaternion.Slerp(visual.rotation, Quaternion.LookRotation(to), 1f - Mathf.Exp(-5f * Time.deltaTime)); // ค่อยๆ หัน
            }
        }

        /// <summary>True ขณะที่ท่าโจมตีขยับบอสเอง (ท่าพุ่ง); บอสจะไม่ลอยกลับกลาง.</summary>
        public bool attackMovesBoss; // ท่ากำลังขยับบอสเองหรือไม่

        private IEnumerator Cycle() // วงจรการสู้หลัก
        {
            SetState(BossState.Intro); // เข้าช่วงเปิดตัว
            yield return new WaitForSeconds(config.introSeconds); // รอเปิดตัว

            while (true) // วนจนบอสแพ้
            {
                int phase = Phase; // เฟสของรอบนี้
                float difficulty = config.phaseDifficulty != null && config.phaseDifficulty.Length >= phase ? config.phaseDifficulty[phase - 1] : 1f + 0.7f * (phase - 1); // ความยากของเฟส
                BossAttackPattern[] pool = phase == 1 && config.phase1Patterns != null && config.phase1Patterns.Length > 0 ? config.phase1Patterns : config.patterns; // ชุดท่าของเฟส
                int attacks = config.attacksPerRound != null && config.attacksPerRound.Length >= phase ? Mathf.Max(1, config.attacksPerRound[phase - 1]) : pool.Length; // จำนวนท่าในรอบนี้
                int played = 0; // นับท่าที่เล่นไป
                foreach (BossAttackPattern pattern in Shuffled(pool)) // เล่นท่าแบบสุ่มลำดับ
                {
                    if (pattern == null) continue; // ช่องว่าง ข้าม
                    if (played++ >= attacks) break; // ครบจำนวนแล้ว หยุด
                    targetHeight = RestHeight; // กลับความสูงพัก
                    attackMovesBoss = false; // เริ่มท่าโดยบอสยังลอยเอง
                    SetState(BossState.Attack); // เข้าสถานะโจมตี
                    PatternStarted?.Invoke(pattern.displayName); // แจ้งชื่อท่า
                    WeatherForSale.Audio.GameAudio.PlayBossAttack("BossRoar"); // บอสคำรามก่อนโจมตี
                    yield return StartCoroutine(pattern.Run(arena, difficulty)); // เล่นท่าจนจบ
                    attackMovesBoss = false; // ไม่ค้างสถานะ "ท่าขยับบอส"
                    targetHeight = RestHeight; // กลับความสูงพัก
                    yield return new WaitForSeconds(config.pauseBetweenAttacks / difficulty); // พักก่อนท่าถัดไป
                }

                SetState(BossState.Tired); // บอสเหนื่อย
                targetHeight = RestHeight; // ความสูงเดิม (ขวดเอื้อมถึง)
                yield return new WaitForSeconds(config.tiredWarnSeconds); // เตือนก่อนเปิดดูด

                SetState(BossState.Suction); // เข้าช่วงดูด
                suction.Begin(); // เริ่มเกจดูด
                float left = suction.WindowSeconds; // เวลาที่เหลือ
                while (left > 0f && !suction.IsFull) // รอจนเต็มหรือหมดเวลา
                {
                    left -= Time.deltaTime; // ลดเวลาที่เหลือ
                    yield return null; // รอเฟรมถัดไป
                }
                bool success = suction.IsFull; // ดูดสำเร็จหรือไม่
                bool finalBlow = success && Hp <= 1; // เป็นการดูดครั้งสุดท้ายหรือไม่
                suction.End(finalBlow); // ครั้งสุดท้าย Sam ค้างท่าถือขวด

                if (success) // ดูดสำเร็จ
                {
                    int phaseBefore = Phase; // เฟสก่อนลด HP
                    Hp = Mathf.Max(0, Hp - 1); // ลด HP หนึ่ง
                    HpChanged?.Invoke(Hp, config.bossMaxHp); // แจ้ง HP ใหม่
                    Hit?.Invoke(); // แจ้งบอสโดน
                    if (Hp == 0) // HP หมด
                    {
                        yield return StartCoroutine(Defeat()); // เล่นฉากแพ้
                        loop = null; // จบวงจร
                        yield break; // ออกจาก coroutine
                    }

                    yield return StartCoroutine(Pain()); // บอสเจ็บ
                    if (Phase != phaseBefore) PhaseChanged?.Invoke(Phase); // แจ้งเฟสใหม่
                    if (Phase >= config.dropFromPhase) ItemDropped?.Invoke(); // ดรอปคริสตัลในเฟสหลัง
                    yield return new WaitForSeconds(0.6f); // พักสั้นๆ
                }
                else // ดูดไม่ทัน
                {
                    SuctionFailed?.Invoke(); // แจ้งบอสหลุด
                    yield return new WaitForSeconds(0.8f); // พักสั้นๆ
                }
                Round++; // นับรอบ
            }
        }

        private IEnumerator Pain() // ลำดับบอสเจ็บ
        {
            SetState(BossState.Pain); // เข้าสถานะเจ็บ
            painStarted = Time.time; // จำเวลาเริ่มเจ็บ
            if (painAnimator != null) painAnimator.SetTrigger("Pain"); // เล่นท่าเจ็บถ้ามี rig
            yield return new WaitForSeconds(config.painSeconds); // รอจนหายเจ็บ
            if (visual != null) // คืนโมเดลเป็นปกติ
            {
                visual.localPosition = baseLocalPosition; // คืนตำแหน่งจัดกลาง (ไม่ใช่ศูนย์)
                visual.localScale = baseScale; // คืนสเกลเดิม
            }
        }

        private IEnumerator Defeat() // ลำดับบอสถูกดูดเข้าขวด
        {
            SetState(BossState.Defeated); // เข้าสถานะแพ้
            DefeatStarted?.Invoke(); // แจ้งเริ่มแพ้
            Vector3 from = transform.position; // ตำแหน่งเริ่ม
            for (float t = 0f; t < defeatSeconds; t += Time.deltaTime) // ช่วงถูกดูด
            {
                float k = Mathf.SmoothStep(0f, 1f, t / defeatSeconds); // ความคืบหน้าแบบนุ่ม
                Vector3 to = suction != null && suction.BottleMouth != suction.transform.position ? suction.BottleMouth // ปากขวดในมือ Sam
                    : absorbTarget != null ? absorbTarget.position + Vector3.up * 0.6f : from; // หรือขวดบนพื้น หรือที่เดิม
                transform.position = Vector3.Lerp(from, to, k); // เลื่อนเข้าขวด
                if (visual != null) // ย่อและหมุนโมเดล
                {
                    visual.localScale = baseScale * Mathf.Max(0.02f, 1f - k); // หดเล็กลง
                    visual.Rotate(0f, 540f * Time.deltaTime * k, 0f, Space.World); // หมุนเร็วขึ้น
                }
                yield return null; // รอเฟรมถัดไป
            }
            if (visual != null) visual.gameObject.SetActive(false); // ซ่อนโมเดล
            WeatherForSale.Audio.GameAudio.PlaySuckDone(); // เสียง cork ครั้งเดียว เมื่อบอสถูกดูดลงขวดครบ ก่อนเริ่มฉาก Boss Sealed
            Defeated?.Invoke(); // แจ้งบอสหายไป
        }

        private void SetState(BossState next) // เปลี่ยนสถานะและแจ้ง
        {
            State = next; // ตั้งสถานะใหม่
            StateChanged?.Invoke(next); // แจ้งผู้ฟัง
        }

        private static BossAttackPattern[] Shuffled(BossAttackPattern[] source) // สุ่มลำดับท่า
        {
            var copy = (BossAttackPattern[])source.Clone(); // สำเนาไม่แก้ของเดิม
            for (int i = copy.Length - 1; i > 0; i--) // สลับแบบ Fisher-Yates
            {
                int j = UnityEngine.Random.Range(0, i + 1); // ตำแหน่งสุ่ม
                (copy[i], copy[j]) = (copy[j], copy[i]); // สลับสองช่อง
            }
            return copy; // คืนชุดที่สุ่มแล้ว
        }
    }
}

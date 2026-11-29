# ระบบเซฟและ Achievement (`Assets/Scripts/Progress`)

> บันทึกความคืบหน้าถาวร (localStorage บนเว็บ / PlayerPrefs ใน Editor) และเงื่อนไข Achievement

**ไฟล์ในโฟลเดอร์นี้:** 8 script · 628 บรรทัด

## สารบัญ

1. [ตารางสรุป script](#ตารางสรุป-script)
2. [รายละเอียดแต่ละ script](#รายละเอียดแต่ละ-script)
3. [โค้ดทั้งหมด](#โค้ดทั้งหมด)

## ตารางสรุป script

| Script | ใช้ทำอะไรในเกม | ทำงานยังไง (ฟังก์ชันหลัก) | ค่าที่ตั้งได้ใน Inspector | บรรทัด |
|---|---|---|---|---|
| [AchievementService.cs](#achievementservicecs) | เกณฑ์ของ achievement แบบนับจำนวน (ตั้งค่าใน asset ProgressService) | `IsUnlocked`, `IsConditionMet`, `Evaluate` | - | 75 |
| [AchievementToast.cs](#achievementtoastcs) | ป้าย "Achievement Unlocked!" บนจอ สร้างด้วยโค้ดโดย `ProgressService` ตอนปลดล็อกครั้งแรก และอยู่ข้ามฉาก ป้ายจะต่อคิวแสดงทีละอัน ใช้เวลาจริง (ทำงานตอนหยุดเกมได้) (story-005 ข้อ 6) | `Create`, `Enqueue` | `IsShowing` | 107 |
| [IAchievementSource.cs](#iachievementsourcecs) | achievement ทั้งสี่ในสมุด (design/game-brief.md Features 7) |  | - | 25 |
| [IProgressStore.cs](#iprogressstorecs) | ที่เก็บ JSON ความคืบหน้า WebGL ใช้ `LocalStorageProgressStore` Editor และแพลตฟอร์มอื่นใช้ `PlayerPrefsProgressStore` (story-005 ข้อ 2 และ 4) |  | - | 15 |
| [LocalStorageProgressStore.cs](#localstorageprogressstorecs) | ที่เก็บเซฟของ WebGL: localStorage ของเบราว์เซอร์ ผ่าน Assets/Plugins/WebGL/LocalStorage.jslib เกม itch.io ใช้ origin เดียวกัน คีย์จึงขึ้นต้นด้วย "weatherforsale." และเซฟอยู่รอดแม้อัปโหลดบิลด์ใหม่ นอก WebGL (Editor, เทสต์) จะใช้ PlayerPrefs แทน (story-005 ข้อ 2 | `Load`, `Save` | - | 47 |
| [PlayerPrefsProgressStore.cs](#playerprefsprogressstorecs) | ที่เก็บเซฟสำหรับ Editor และแพลตฟอร์มที่ไม่ใช่ WebGL (บน WebGL PlayerPrefs ผูกกับ URL ซึ่ง itch.io เปลี่ยนทุกครั้งที่อัปโหลด) (story-005 ข้อ 4) | `Load`, `Save` | - | 26 |
| [ProgressData.cs](#progressdatacs) | ดาวที่ดีที่สุดของหนึ่งแมพ | `BestStars`, `FindStars`, `FillMissing` | `mapId`, `stars`, `version`, `shardMaps`, `bestStars`, `normalEndingSeen`, `trueEndingSeen`, `achievements` … | 90 |
| [ProgressService.cs](#progressservicecs) | ฉากจบที่ดูแล้ว (บันทึกโดย story 006) | `UseStore`, `IsUnlocked`, `RecordDeaths`, `RecordShard`, `RecordMapCleared`, `RecordEnding`, `RecordSecretStars`, `SetSecretBossUnlocked`, `ResetAll`, `Parse` | `rules`, `noticeTitle`, `achievementNames`, `noticeSeconds` | 243 |

## รายละเอียดแต่ละ script

### AchievementService.cs

- **class `AchievementRules`** — เกณฑ์ของ achievement แบบนับจำนวน (ตั้งค่าใน asset ProgressService)
- **class `AchievementService`** — ตรรกะ achievement ล้วนๆ บน `ProgressData`: เงื่อนไขไหนครบ และอันไหนเพิ่งปลดล็อก achievement ไม่มีวันปลดล็อกซ้ำ (story-005 ข้อ 5 และ 6)

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `IsUnlocked` | public | true เมื่อ `data` บันทึกว่า `id` ปลดล็อกแล้ว |
| `IsConditionMet` | public | true เมื่อเงื่อนไขของ `id` เป็นจริงสำหรับ `data` |
| `Evaluate` | public | ปลดล็อกใน `data` ทุก achievement ที่เงื่อนไขครบและยังไม่ปลดล็อก คืนเฉพาะอันที่เพิ่งปลดล็อก (ว่างถ้าไม่มี) |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่มีข้อมูลถือว่าไม่ครบ
- แยกตามชนิด achievement
- ไม่มีข้อมูลก็คืนรายการว่าง
- ข้ามถ้าได้แล้วหรือยังไม่ครบ

### AchievementToast.cs

- **class `AchievementToast`** — ป้าย "Achievement Unlocked!" บนจอ สร้างด้วยโค้ดโดย `ProgressService` ตอนปลดล็อกครั้งแรก และอยู่ข้ามฉาก ป้ายจะต่อคิวแสดงทีละอัน ใช้เวลาจริง (ทำงานตอนหยุดเกมได้) (story-005 ข้อ 6)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `IsShowing` | `bool` | `> panel != null && panel.activeSelf` | ป้ายกำลังแสดงอยู่ไหม |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Create` | public | สร้าง canvas ของป้าย (อยู่ข้ามฉาก) |
| `Enqueue` | public | ต่อคิวป้าย ถ้าไม่มีป้ายบนจอจะแสดงทันที |
| `Update` | private | เรียกทุกเฟรม |
| `ShowNext` | private | แสดงป้ายถัดไปในคิว |
| `Build` | private | สร้างหน้าตาป้าย |
| `CreateText` | private | สร้างตัวหนังสือหนึ่งบรรทัด |

**เงื่อนไขที่ใช้ในการทำงาน**

- ว่างอยู่ก็แสดงเลย
- หมดเวลาแล้วไปป้ายถัดไป
- คิวว่าง

### IAchievementSource.cs

- **enum `AchievementId`** — achievement ทั้งสี่ในสมุด (design/game-brief.md Features 7)
- **interface `IAchievementSource`** — ข้อมูล achievement แบบอ่านอย่างเดียวสำหรับสมุด achievement ทำโดย WeatherForSale.Progress.ProgressService (story 005)

### IProgressStore.cs

- **interface `IProgressStore`** — ที่เก็บ JSON ความคืบหน้า WebGL ใช้ `LocalStorageProgressStore` Editor และแพลตฟอร์มอื่นใช้ `PlayerPrefsProgressStore` (story-005 ข้อ 2 และ 4)

### LocalStorageProgressStore.cs

- **class `LocalStorageProgressStore`** — ที่เก็บเซฟของ WebGL: localStorage ของเบราว์เซอร์ ผ่าน Assets/Plugins/WebGL/LocalStorage.jslib เกม itch.io ใช้ origin เดียวกัน คีย์จึงขึ้นต้นด้วย "weatherforsale." และเซฟอยู่รอดแม้อัปโหลดบิลด์ใหม่ นอก WebGL (Editor, เทสต์) จะใช้ PlayerPrefs แทน (story-005 ข้อ 2 และ 3)

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Load` | public | โหลดเซฟ |
| `Save` | public | บันทึกเซฟ |

**เงื่อนไขที่ใช้ในการทำงาน**

- เขียนไม่สำเร็จ

### PlayerPrefsProgressStore.cs

- **class `PlayerPrefsProgressStore`** — ที่เก็บเซฟสำหรับ Editor และแพลตฟอร์มที่ไม่ใช่ WebGL (บน WebGL PlayerPrefs ผูกกับ URL ซึ่ง itch.io เปลี่ยนทุกครั้งที่อัปโหลด) (story-005 ข้อ 4)

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Load` | public | อ่านเซฟจาก PlayerPrefs |
| `Save` | public | บันทึกเซฟ |

### ProgressData.cs

- **class `MapStars`** — ดาวที่ดีที่สุดของหนึ่งแมพ
- **class `ProgressData`** — ทุกอย่างที่เกมจำไว้ระหว่างการเล่น เซฟเป็น JSON ก้อนเดียว (JsonUtility) ลิสต์เก็บรหัสเป็นข้อความ ไม่ใช่เลข enum เพื่อให้เรียง enum ใหม่แล้วเซฟไม่เพี้ยน (story-005 ข้อ 1)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `mapId` | `string` | `""` | รหัสแมพ |
| `stars` | `int` | - | จำนวนดาว |
| `version` | `int` | `CurrentVersion` | เวอร์ชันของเซฟนี้ |
| `shardMaps` | `List<string>` | `new List<string>()` | แมพที่เก็บ Shard แล้ว |
| `bestStars` | `List<MapStars>` | `new List<MapStars>()` | ดาวดีที่สุดรายแมพ |
| `normalEndingSeen` | `bool` | - | เคยดูฉากจบปกติ |
| `trueEndingSeen` | `bool` | - | เคยดูฉากจบจริง |
| `achievements` | `List<string>` | `new List<string>()` | achievement ที่ได้แล้ว |
| `totalDeaths` | `int` | - | ตายรวมทั้งหมด |
| `unlockedMaps` | `List<string>` | `new List<string>()` | แมพที่เคยผ่าน |
| `secretBossUnlocked` | `bool` | - | ปลดล็อกบอสลับแล้วไหม |
| `secretStars` | `int` | - | ดาวลับที่ดีที่สุด |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `BestStars` | public | ดาวที่ดีที่สุดของ `mapId` เป็น 0 ถ้ายังไม่เคยผ่าน |
| `FindStars` | public | ข้อมูลดาวของ `mapId` หรือ null |
| `FillMissing` | public | เปลี่ยนลิสต์ที่เป็น null (หายจาก JSON เก่าหรือแก้มือ) ให้เป็นลิสต์ว่าง |

**เงื่อนไขที่ใช้ในการทำงาน**

- บวกดาวของแมพนั้น
- เจอแมพที่ตรงกัน
- จำนวนตายติดลบให้เป็น 0

### ProgressService.cs

- **enum `EndingKind`** — ฉากจบที่ดูแล้ว (บันทึกโดย story 006)
- **class `ProgressService`** — ความคืบหน้าที่เซฟข้ามการเล่น: Shard, ดาวดีที่สุด, ฉากจบ, achievement, จำนวนตาย, แมพที่ผ่าน, ธงบอสลับ อ้างผ่านช่อง serialized (ไม่ใช่ singleton) เลือกที่เก็บตามแพลตฟอร์ม หรือฉีดเองด้วย `UseStore` ทุกการ Record จะเซฟทันทีและโชว์ป้ายเมื่อปลดล็อก achievement ใหม่ เซฟเสียจะเริ่มใหม่โดยไม่ error (story-005)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `rules` | `AchievementRules` | `new AchievementRules()` | เกณฑ์ achievement |
| `noticeTitle` | `string` | `"Achievement Unlocked!"` | ข้อความหัวป้าย |
| `achievementNames` | `string[]` | `{ "Die 10 times", "Earn 12 stars", "Norm` | ชื่อ achievement ตามลำดับสมุด |
| `noticeSeconds` | `float` | `3f` | ป้ายแสดงกี่วินาที |

**เหตุการณ์ (event) ที่ระบบอื่นฟังได้**

- `AchievementUnlocked` — เรียกครั้งเดียวต่อ achievement ตอนปลดล็อก

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `OnEnable` | private | ตอน asset ถูกเปิดใช้ |
| `OnDisable` | private | ตอน asset ถูกปิด |
| `OnPlayModeStateChanged` | private | เมื่อสถานะ Play เปลี่ยน |
| `UseStore` | public | ใช้ `progressStore` ต่อจากนี้และโหลดใหม่จากที่นั่น |
| `IsUnlocked` | public | เช็กว่าได้ achievement แล้วไหม |
| `RecordDeaths` | public | เพิ่มจำนวนตาย (ตก) ในยอดรวม ค่าที่ไม่เป็นบวกจะถูกข้าม |
| `RecordShard` | public | บันทึกว่าเก็บ Shard สีม่วงของ `mapId` แล้ว |
| `RecordMapCleared` | public | บันทึกแมพที่ผ่าน: เพิ่มในรายการแมพที่ผ่าน และเก็บดาวที่ดีที่สุดระหว่าง `stars` (0-3) กับของเดิม |
| `RecordEnding` | public | บันทึกว่าดู `ending` แล้ว (story 006 เรียก) |
| `RecordSecretStars` | public | เซฟดาวลับ (0-3) จากการชนะ Tempest เก็บผลที่ดีที่สุด |
| `SetSecretBossUnlocked` | public | ตั้งธงบอสลับ (story 007 เป็นคนตัดสินว่าเมื่อไร) |
| `ResetAll` | public | ล้างเซฟทั้งหมดให้เหมือนผู้เล่นใหม่ (ดาว Shard ฉากจบ achievement จำนวนตก การปลดล็อก) แล้วบันทึกทันที |
| `Parse` | public | แปลง JSON ที่เซฟ ถ้า null ว่าง หรือเสีย จะได้ค่าเริ่มต้นใหม่ (ไม่ throw) |
| `EnsureLoaded` | private | โหลดเซฟถ้ายังไม่โหลด |
| `Commit` | private | ตรวจ achievement แล้วเซฟ |
| `ShowNotice` | private | โชว์ป้าย achievement |
| `ClearCache` | private | ล้างข้อมูลที่จำไว้ |
| `CreateDefaultStore` | private | เลือกที่เก็บตามแพลตฟอร์ม |

**เงื่อนไขที่ใช้ในการทำงาน**

- โหลดใหม่ทุกครั้งที่กด Play
- ไม่มีการตายก็ไม่ทำอะไร
- ไม่มีรหัสหรือเก็บแล้วก็ข้าม
- ไม่มีรหัสแมพก็ข้าม
- เพิ่มแมพที่ผ่านถ้ายังไม่มี
- ยังไม่มีก็เพิ่มใหม่
- ดูฉากจบจริงแล้ว
- ไม่ดีกว่าเดิมก็ข้าม
- ค่าเดิมก็ไม่ต้องเซฟ
- ไม่มีเซฟก็เริ่มใหม่
- แปลงไม่ได้ก็เริ่มใหม่
- โหลดแล้วไม่ต้องทำซ้ำ
- ไม่ได้เล่นอยู่ก็ไม่โชว์
- ยังไม่มีป้ายก็สร้าง

## โค้ดทั้งหมด

โค้ดเต็มของทุก script ในโฟลเดอร์นี้ ทุกบรรทัดมีคำอธิบายภาษาไทยท้ายบรรทัด (`// ...`)

<details>
<summary><b>AchievementService.cs</b> (75 บรรทัด)</summary>

```csharp
using System; // ใช้ [Serializable]
using System.Collections.Generic; // ใช้ List
using UnityEngine; // ใช้ [Min]
using WeatherForSale.Shop; // ใช้ AchievementId

namespace WeatherForSale.Progress // กลุ่มโค้ดระบบเซฟความคืบหน้า
{
    /// <summary>เกณฑ์ของ achievement แบบนับจำนวน (ตั้งค่าใน asset ProgressService)</summary>
    [Serializable] // ให้ Unity เซฟค่านี้ใน asset ได้
    public sealed class AchievementRules // ชุดเกณฑ์ปลดล็อก achievement
    {
        /// <summary>จำนวนครั้งที่ต้องตายเพื่อได้ <see cref="AchievementId.Die10Times"/></summary>
        [Min(1)] public int deathsNeeded = 10; // ต้องตายกี่ครั้งถึงปลดล็อก

        /// <summary>จำนวนดาวรวมที่ต้องได้เพื่อ <see cref="AchievementId.Earn12Stars"/></summary>
        [Min(1)] public int starsNeeded = 12; // ต้องเก็บดาวรวมกี่ดวงถึงปลดล็อก
    }

    /// <summary>
    /// ตรรกะ achievement ล้วนๆ บน <see cref="ProgressData"/>: เงื่อนไขไหนครบ และอันไหนเพิ่งปลดล็อก
    /// achievement ไม่มีวันปลดล็อกซ้ำ (story-005 ข้อ 5 และ 6)
    /// </summary>
    public sealed class AchievementService // ตัวตรวจและปลดล็อก achievement
    {
        /// <summary>achievement ทั้งหมด เรียงตามลำดับในสมุด</summary>
        public static readonly AchievementId[] All = // รายการ achievement ตามลำดับในสมุด
        {
            AchievementId.Die10Times, // ตาย 10 ครั้ง
            AchievementId.Earn12Stars, // เก็บดาวครบ 12 ดวง
            AchievementId.NormalEnding, // ดูฉากจบปกติ
            AchievementId.TrueEnding, // ดูฉากจบจริง
        };

        private readonly AchievementRules rules; // เกณฑ์ที่ใช้ตรวจ

        /// <summary>สร้างตัวตรวจด้วย <paramref name="rules"/> (ใช้ค่าเริ่มต้นถ้าเป็น null)</summary>
        public AchievementService(AchievementRules rules) => this.rules = rules ?? new AchievementRules(); // เก็บเกณฑ์ ถ้าไม่มีใช้ค่าเริ่มต้น

        /// <summary>true เมื่อ <paramref name="data"/> บันทึกว่า <paramref name="id"/> ปลดล็อกแล้ว</summary>
        public static bool IsUnlocked(ProgressData data, AchievementId id) => // เช็กว่าปลดล็อกแล้วหรือยัง
            data?.achievements?.Contains(id.ToString()) == true; // มีชื่อ achievement นี้อยู่ในเซฟไหม

        /// <summary>true เมื่อเงื่อนไขของ <paramref name="id"/> เป็นจริงสำหรับ <paramref name="data"/></summary>
        public bool IsConditionMet(ProgressData data, AchievementId id) // เช็กว่าเงื่อนไขครบหรือยัง
        {
            if (data == null) return false; // ไม่มีข้อมูลถือว่าไม่ครบ
            switch (id) // แยกตามชนิด achievement
            {
                case AchievementId.Die10Times: return data.totalDeaths >= rules.deathsNeeded; // ตายครบจำนวนหรือยัง
                case AchievementId.Earn12Stars: return data.TotalStars >= rules.starsNeeded; // ดาวรวมครบหรือยัง
                case AchievementId.NormalEnding: return data.normalEndingSeen; // เคยดูฉากจบปกติไหม
                case AchievementId.TrueEnding: return data.trueEndingSeen; // เคยดูฉากจบจริงไหม
                default: return false; // ชนิดอื่นถือว่าไม่ครบ
            }
        }

        /// <summary>
        /// ปลดล็อกใน <paramref name="data"/> ทุก achievement ที่เงื่อนไขครบและยังไม่ปลดล็อก
        /// คืนเฉพาะอันที่เพิ่งปลดล็อก (ว่างถ้าไม่มี)
        /// </summary>
        public List<AchievementId> Evaluate(ProgressData data) // ตรวจและปลดล็อกอันใหม่
        {
            var newlyUnlocked = new List<AchievementId>(); // รายการที่เพิ่งปลดล็อก
            if (data == null) return newlyUnlocked; // ไม่มีข้อมูลก็คืนรายการว่าง
            data.FillMissing(); // เติมลิสต์ที่หายไปให้ครบก่อน
            foreach (AchievementId id in All) // ไล่ทุก achievement
            {
                if (IsUnlocked(data, id) || !IsConditionMet(data, id)) continue; // ข้ามถ้าได้แล้วหรือยังไม่ครบ
                data.achievements.Add(id.ToString()); // บันทึกว่าปลดล็อกแล้ว
                newlyUnlocked.Add(id); // ใส่ในรายการที่เพิ่งได้
            }
            return newlyUnlocked; // ส่งรายการที่เพิ่งปลดล็อกกลับไป
        }
    }
}
```

</details>

<details>
<summary><b>AchievementToast.cs</b> (107 บรรทัด)</summary>

```csharp
using System.Collections.Generic; // ใช้ Queue
using UnityEngine; // ใช้ MonoBehaviour และ GameObject
using UnityEngine.UI; // ใช้ Canvas UI (Text, Image)

namespace WeatherForSale.Progress // กลุ่มโค้ดระบบเซฟความคืบหน้า
{
    /// <summary>
    /// ป้าย "Achievement Unlocked!" บนจอ สร้างด้วยโค้ดโดย <see cref="ProgressService"/> ตอนปลดล็อกครั้งแรก
    /// และอยู่ข้ามฉาก ป้ายจะต่อคิวแสดงทีละอัน ใช้เวลาจริง (ทำงานตอนหยุดเกมได้) (story-005 ข้อ 6)
    /// </summary>
    public sealed class AchievementToast : MonoBehaviour // ป้ายแจ้งเตือน achievement
    {
        private readonly Queue<(string title, string name)> pending = new Queue<(string, string)>(); // คิวป้ายที่รอแสดง
        private GameObject panel; // กรอบป้าย
        private Text titleText; // ข้อความหัวป้าย
        private Text nameText; // ชื่อ achievement
        private float seconds = 3f; // แสดงป้ายละกี่วินาที
        private float hideAt; // เวลาที่ต้องซ่อนป้าย

        /// <summary>true ขณะมีป้ายแสดงอยู่บนจอ</summary>
        public bool IsShowing => panel != null && panel.activeSelf; // ป้ายกำลังแสดงอยู่ไหม

        /// <summary>สร้าง canvas ของป้าย (อยู่ข้ามฉาก)</summary>
        public static AchievementToast Create(float showSeconds) // สร้างป้ายใหม่
        {
            var root = new GameObject("AchievementToast"); // วัตถุหลักของป้าย
            DontDestroyOnLoad(root); // ไม่ให้หายตอนเปลี่ยนฉาก

            var canvas = root.AddComponent<Canvas>(); // เพิ่ม Canvas
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; // วาดทับบนจอ
            canvas.sortingOrder = 500; // ให้อยู่บนสุดเหนือ UI อื่น
            var scaler = root.AddComponent<CanvasScaler>(); // ตัวย่อขยาย UI ตามจอ
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; // ขยายตามขนาดจอ
            scaler.referenceResolution = new Vector2(1920f, 1080f); // ความละเอียดอ้างอิง
            scaler.matchWidthOrHeight = 0.5f; // เฉลี่ยกว้างกับสูง

            var toast = root.AddComponent<AchievementToast>(); // เพิ่มสคริปต์ป้าย
            toast.seconds = Mathf.Max(0.5f, showSeconds); // ตั้งเวลาแสดง อย่างน้อยครึ่งวินาที
            toast.Build(root.transform); // สร้างกรอบและตัวหนังสือ
            return toast; // ส่งป้ายกลับไป
        }

        /// <summary>ต่อคิวป้าย ถ้าไม่มีป้ายบนจอจะแสดงทันที</summary>
        public void Enqueue(string title, string achievementName) // เพิ่มป้ายเข้าคิว
        {
            pending.Enqueue((title, achievementName)); // ใส่ป้ายในคิว
            if (!IsShowing) ShowNext(); // ว่างอยู่ก็แสดงเลย
        }

        private void Update() // เรียกทุกเฟรม
        {
            if (IsShowing && Time.unscaledTime >= hideAt) ShowNext(); // หมดเวลาแล้วไปป้ายถัดไป
        }

        private void ShowNext() // แสดงป้ายถัดไปในคิว
        {
            if (pending.Count == 0) // คิวว่าง
            {
                panel.SetActive(false); // ซ่อนป้าย
                return; // จบ
            }
            (string title, string name) = pending.Dequeue(); // ดึงป้ายถัดไปออกจากคิว
            titleText.text = title; // ใส่หัวป้าย
            nameText.text = name; // ใส่ชื่อ achievement
            panel.SetActive(true); // แสดงป้าย
            hideAt = Time.unscaledTime + seconds; // ตั้งเวลาซ่อน
        }

        private void Build(Transform parent) // สร้างหน้าตาป้าย
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); // ฟอนต์ในตัวของ Unity

            panel = new GameObject("Panel", typeof(RectTransform), typeof(Image)); // กรอบพื้นหลังป้าย
            panel.transform.SetParent(parent, false); // ใส่ไว้ใต้ canvas
            var rect = (RectTransform)panel.transform; // ตำแหน่งกรอบ
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 0f); // ยึดมุมขวาล่าง (ด้านบนมีตัวจับเวลา)
            rect.pivot = new Vector2(1f, 0f); // จุดหมุนที่มุมขวาล่าง
            rect.anchoredPosition = new Vector2(-40f, 40f); // เว้นห่างขอบจอ
            rect.sizeDelta = new Vector2(560f, 120f); // ขนาดกรอบ
            var image = panel.GetComponent<Image>(); // รูปพื้นหลัง
            image.color = new Color(0.16f, 0.1f, 0.06f, 0.9f); // สีน้ำตาลเข้มโปร่งนิดๆ
            image.raycastTarget = false; // ไม่บังการคลิก

            titleText = CreateText(rect, font, 30, new Color(1f, 0.84f, 0.35f), new Vector2(0f, 0.5f), new Vector2(1f, 1f)); // หัวป้ายสีทองครึ่งบน
            nameText = CreateText(rect, font, 40, Color.white, new Vector2(0f, 0f), new Vector2(1f, 0.55f)); // ชื่อสีขาวครึ่งล่าง
            panel.SetActive(false); // เริ่มต้นซ่อนไว้
        }

        private static Text CreateText(RectTransform parent, Font font, int size, Color color, Vector2 anchorMin, Vector2 anchorMax) // สร้างตัวหนังสือหนึ่งบรรทัด
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text)); // วัตถุตัวหนังสือ
            go.transform.SetParent(parent, false); // ใส่ไว้ในกรอบ
            var rect = (RectTransform)go.transform; // ตำแหน่งตัวหนังสือ
            rect.anchorMin = anchorMin; // มุมล่างซ้ายของพื้นที่
            rect.anchorMax = anchorMax; // มุมบนขวาของพื้นที่
            rect.offsetMin = new Vector2(20f, 6f); // เว้นขอบซ้ายล่าง
            rect.offsetMax = new Vector2(-20f, -6f); // เว้นขอบขวาบน
            var text = go.GetComponent<Text>(); // ตัว Text
            text.font = font; // ตั้งฟอนต์
            text.fontSize = size; // ตั้งขนาดตัวอักษร
            text.color = color; // ตั้งสี
            text.alignment = TextAnchor.MiddleCenter; // จัดกึ่งกลาง
            text.raycastTarget = false; // ไม่บังการคลิก
            return text; // ส่งตัวหนังสือกลับ
        }
    }
}
```

</details>

<details>
<summary><b>IAchievementSource.cs</b> (25 บรรทัด)</summary>

```csharp
namespace WeatherForSale.Shop // กลุ่มโค้ดร้านค้า (สมุด achievement อยู่ที่นี่)
{
    /// <summary>achievement ทั้งสี่ในสมุด (design/game-brief.md Features 7)</summary>
    public enum AchievementId // รหัส achievement
    {
        /// <summary>ตาย 10 ครั้ง</summary>
        Die10Times, // ตาย 10 ครั้ง
        /// <summary>เก็บดาวครบ 12 ดวง</summary>
        Earn12Stars, // เก็บดาวครบ 12 ดวง
        /// <summary>ดูฉากจบปกติ</summary>
        NormalEnding, // ดูฉากจบปกติ
        /// <summary>ดูฉากจบจริง</summary>
        TrueEnding, // ดูฉากจบจริง
    }

    /// <summary>
    /// ข้อมูล achievement แบบอ่านอย่างเดียวสำหรับสมุด achievement
    /// ทำโดย WeatherForSale.Progress.ProgressService (story 005)
    /// </summary>
    public interface IAchievementSource // แหล่งข้อมูล achievement
    {
        /// <summary>true เมื่อได้ <paramref name="id"/> แล้ว</summary>
        bool IsUnlocked(AchievementId id); // เช็กว่าได้ achievement นี้หรือยัง
    }
}
```

</details>

<details>
<summary><b>IProgressStore.cs</b> (15 บรรทัด)</summary>

```csharp
namespace WeatherForSale.Progress // กลุ่มโค้ดระบบเซฟความคืบหน้า
{
    /// <summary>
    /// ที่เก็บ JSON ความคืบหน้า WebGL ใช้ <see cref="LocalStorageProgressStore"/>
    /// Editor และแพลตฟอร์มอื่นใช้ <see cref="PlayerPrefsProgressStore"/> (story-005 ข้อ 2 และ 4)
    /// </summary>
    public interface IProgressStore // ที่เก็บเซฟ
    {
        /// <summary>JSON ที่เซฟไว้ หรือ null/ว่างถ้ายังไม่มีหรือใช้ที่เก็บไม่ได้</summary>
        string Load(); // โหลดเซฟ

        /// <summary>เขียน <paramref name="json"/> ห้าม throw ถ้าใช้ที่เก็บไม่ได้</summary>
        void Save(string json); // บันทึกเซฟ
    }
}
```

</details>

<details>
<summary><b>LocalStorageProgressStore.cs</b> (47 บรรทัด)</summary>

```csharp
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices; // ใช้ DllImport เรียก JavaScript
#endif
using UnityEngine; // ใช้ PlayerPrefs และ Debug

namespace WeatherForSale.Progress // กลุ่มโค้ดระบบเซฟความคืบหน้า
{
    /// <summary>
    /// ที่เก็บเซฟของ WebGL: <c>localStorage</c> ของเบราว์เซอร์ ผ่าน Assets/Plugins/WebGL/LocalStorage.jslib
    /// เกม itch.io ใช้ origin เดียวกัน คีย์จึงขึ้นต้นด้วย "weatherforsale." และเซฟอยู่รอดแม้อัปโหลดบิลด์ใหม่
    /// นอก WebGL (Editor, เทสต์) จะใช้ PlayerPrefs แทน (story-005 ข้อ 2 และ 3)
    /// </summary>
    public sealed class LocalStorageProgressStore : IProgressStore // ที่เก็บเซฟแบบ localStorage
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern string WFS_LocalStorageGet(string key); // อ่านค่าจาก localStorage
        [DllImport("__Internal")] private static extern int WFS_LocalStorageSet(string key, string value); // เขียนค่าลง localStorage
#endif

        private readonly string key; // ชื่อคีย์ที่ใช้เก็บ

        /// <summary>สร้างที่เก็บที่เก็บ JSON ไว้ใต้ <paramref name="key"/></summary>
        public LocalStorageProgressStore(string key) => this.key = key; // จำชื่อคีย์

        /// <inheritdoc />
        public string Load() // โหลดเซฟ
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return WFS_LocalStorageGet(key); // อ่านจากเบราว์เซอร์
#else
            return PlayerPrefs.GetString(key, null); // อ่านจาก PlayerPrefs แทน
#endif
        }

        /// <inheritdoc />
        public void Save(string json) // บันทึกเซฟ
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (WFS_LocalStorageSet(key, json) == 0) // เขียนไม่สำเร็จ
                Debug.LogWarning("[LocalStorageProgressStore] localStorage is unavailable; progress was not saved."); // เตือนว่าเซฟไม่ได้
#else
            PlayerPrefs.SetString(key, json); // เขียนลง PlayerPrefs
            PlayerPrefs.Save(); // บันทึกลงดิสก์ทันที
#endif
        }
    }
}
```

</details>

<details>
<summary><b>PlayerPrefsProgressStore.cs</b> (26 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ PlayerPrefs

namespace WeatherForSale.Progress // กลุ่มโค้ดระบบเซฟความคืบหน้า
{
    /// <summary>
    /// ที่เก็บเซฟสำหรับ Editor และแพลตฟอร์มที่ไม่ใช่ WebGL (บน WebGL PlayerPrefs ผูกกับ URL
    /// ซึ่ง itch.io เปลี่ยนทุกครั้งที่อัปโหลด) (story-005 ข้อ 4)
    /// </summary>
    public sealed class PlayerPrefsProgressStore : IProgressStore // ที่เก็บเซฟแบบ PlayerPrefs
    {
        private readonly string key; // ชื่อคีย์ที่ใช้เก็บ

        /// <summary>สร้างที่เก็บที่เก็บ JSON ไว้ใต้ <paramref name="key"/></summary>
        public PlayerPrefsProgressStore(string key) => this.key = key; // จำชื่อคีย์

        /// <inheritdoc />
        public string Load() => PlayerPrefs.GetString(key, null); // อ่านเซฟจาก PlayerPrefs

        /// <inheritdoc />
        public void Save(string json) // บันทึกเซฟ
        {
            PlayerPrefs.SetString(key, json); // เขียนลง PlayerPrefs
            PlayerPrefs.Save(); // บันทึกลงดิสก์ทันที
        }
    }
}
```

</details>

<details>
<summary><b>ProgressData.cs</b> (90 บรรทัด)</summary>

```csharp
using System; // ใช้ [Serializable]
using System.Collections.Generic; // ใช้ List

namespace WeatherForSale.Progress // กลุ่มโค้ดระบบเซฟความคืบหน้า
{
    /// <summary>ดาวที่ดีที่สุดของหนึ่งแมพ</summary>
    [Serializable] // ให้ JsonUtility เซฟได้
    public sealed class MapStars // ดาวของแมพหนึ่ง
    {
        /// <summary>รหัสแมพ (MapEntry.id) เช่น "rainforest"</summary>
        public string mapId = ""; // รหัสแมพ

        /// <summary>ดาวที่ดีที่สุดของแมพ 0-3</summary>
        public int stars; // จำนวนดาว
    }

    /// <summary>
    /// ทุกอย่างที่เกมจำไว้ระหว่างการเล่น เซฟเป็น JSON ก้อนเดียว (JsonUtility)
    /// ลิสต์เก็บรหัสเป็นข้อความ ไม่ใช่เลข enum เพื่อให้เรียง enum ใหม่แล้วเซฟไม่เพี้ยน (story-005 ข้อ 1)
    /// </summary>
    [Serializable] // ให้ JsonUtility เซฟได้
    public sealed class ProgressData // ข้อมูลเซฟทั้งหมด
    {
        /// <summary>เวอร์ชันรูปแบบเซฟที่บิลด์นี้เขียน</summary>
        public const int CurrentVersion = 1; // เวอร์ชันเซฟปัจจุบัน

        /// <summary>เวอร์ชันรูปแบบเซฟของข้อมูลนี้</summary>
        public int version = CurrentVersion; // เวอร์ชันของเซฟนี้

        /// <summary>รหัสแมพที่เก็บ Shard สีม่วงแล้ว</summary>
        public List<string> shardMaps = new List<string>(); // แมพที่เก็บ Shard แล้ว

        /// <summary>ดาวที่ดีที่สุดของแต่ละแมพ</summary>
        public List<MapStars> bestStars = new List<MapStars>(); // ดาวดีที่สุดรายแมพ

        /// <summary>true เมื่อเคยดูฉากจบปกติ</summary>
        public bool normalEndingSeen; // เคยดูฉากจบปกติ

        /// <summary>true เมื่อเคยดูฉากจบจริง</summary>
        public bool trueEndingSeen; // เคยดูฉากจบจริง

        /// <summary>achievement ที่ปลดล็อกแล้ว เก็บตามชื่อ <see cref="WeatherForSale.Shop.AchievementId"/></summary>
        public List<string> achievements = new List<string>(); // achievement ที่ได้แล้ว

        /// <summary>จำนวนตาย/ตกรวมทุกรอบที่เคยเล่น</summary>
        public int totalDeaths; // ตายรวมทั้งหมด

        /// <summary>รหัสแมพที่เคยผ่านอย่างน้อยหนึ่งครั้ง</summary>
        public List<string> unlockedMaps = new List<string>(); // แมพที่เคยผ่าน

        /// <summary>ธงบอสลับ (story 006/007 เป็นคนตั้งและอ่าน)</summary>
        public bool secretBossUnlocked; // ปลดล็อกบอสลับแล้วไหม

        /// <summary>ดาวลับที่ดีที่สุด (0-3) จากการผนึก Tempest ตามเวลา</summary>
        public int secretStars; // ดาวลับที่ดีที่สุด

        /// <summary>ผลรวมดาวที่ดีที่สุดของทุกแมพ</summary>
        public int TotalStars // ดาวรวมทุกแมพ
        {
            get // คำนวณตอนอ่าน
            {
                int total = 0; // ตัวนับผลรวม
                foreach (MapStars entry in bestStars) // ไล่ทุกแมพ
                    if (entry != null) total += entry.stars; // บวกดาวของแมพนั้น
                return total; // คืนผลรวม
            }
        }

        /// <summary>ดาวที่ดีที่สุดของ <paramref name="mapId"/> เป็น 0 ถ้ายังไม่เคยผ่าน</summary>
        public int BestStars(string mapId) => FindStars(mapId)?.stars ?? 0; // หาดาวของแมพ ไม่เจอให้ 0

        /// <summary>ข้อมูลดาวของ <paramref name="mapId"/> หรือ null</summary>
        public MapStars FindStars(string mapId) // หาข้อมูลดาวของแมพ
        {
            foreach (MapStars entry in bestStars) // ไล่ทุกแมพ
                if (entry != null && entry.mapId == mapId) return entry; // เจอแมพที่ตรงกัน
            return null; // ไม่เจอ
        }

        /// <summary>เปลี่ยนลิสต์ที่เป็น null (หายจาก JSON เก่าหรือแก้มือ) ให้เป็นลิสต์ว่าง</summary>
        public void FillMissing() // ซ่อมข้อมูลที่ขาดหาย
        {
            shardMaps ??= new List<string>(); // ลิสต์ Shard หายก็สร้างใหม่
            bestStars ??= new List<MapStars>(); // ลิสต์ดาวหายก็สร้างใหม่
            achievements ??= new List<string>(); // ลิสต์ achievement หายก็สร้างใหม่
            unlockedMaps ??= new List<string>(); // ลิสต์แมพที่ผ่านหายก็สร้างใหม่
            if (totalDeaths < 0) totalDeaths = 0; // จำนวนตายติดลบให้เป็น 0
        }
    }
}
```

</details>

<details>
<summary><b>ProgressService.cs</b> (243 บรรทัด)</summary>

```csharp
using System; // ใช้ Action, Exception, Array
using System.Collections.Generic; // ใช้ List
using UnityEngine; // ใช้ ScriptableObject, JsonUtility
using WeatherForSale.Shop; // ใช้ AchievementId และ IAchievementSource
#if UNITY_EDITOR
using UnityEditor; // ใช้ EditorApplication ตอนอยู่ใน Editor
#endif

namespace WeatherForSale.Progress // กลุ่มโค้ดระบบเซฟความคืบหน้า
{
    /// <summary>ฉากจบที่ดูแล้ว (บันทึกโดย story 006)</summary>
    public enum EndingKind // ชนิดฉากจบ
    {
        /// <summary>ฉากจบปกติ</summary>
        Normal, // ฉากจบปกติ
        /// <summary>ฉากจบจริง</summary>
        True, // ฉากจบจริง
    }

    /// <summary>
    /// ความคืบหน้าที่เซฟข้ามการเล่น: Shard, ดาวดีที่สุด, ฉากจบ, achievement, จำนวนตาย, แมพที่ผ่าน, ธงบอสลับ
    /// อ้างผ่านช่อง serialized (ไม่ใช่ singleton) เลือกที่เก็บตามแพลตฟอร์ม หรือฉีดเองด้วย <see cref="UseStore"/>
    /// ทุกการ Record จะเซฟทันทีและโชว์ป้ายเมื่อปลดล็อก achievement ใหม่ เซฟเสียจะเริ่มใหม่โดยไม่ error (story-005)
    /// </summary>
    [CreateAssetMenu(fileName = "ProgressService", menuName = "Weather For Sale/Progress/Progress Service")] // เมนูสร้าง asset
    public sealed class ProgressService : ScriptableObject, IAchievementSource // ตัวจัดการเซฟความคืบหน้า
    {
        /// <summary>คีย์เก็บเซฟ ขึ้นต้น "weatherforsale." ไม่ให้ชนเกม itch.io อื่น</summary>
        public const string StorageKey = "weatherforsale.progress"; // ชื่อคีย์เซฟ

        [SerializeField] private AchievementRules rules = new AchievementRules(); // เกณฑ์ achievement

        [Header("Unlock notice")] // หัวข้อใน Inspector: ป้ายปลดล็อก
        [SerializeField] private string noticeTitle = "Achievement Unlocked!"; // ข้อความหัวป้าย
        [SerializeField, Tooltip("Names in book order: Die 10 times, Earn 12 stars, Normal Ending, True Ending.")] // คำอธิบายใน Inspector
        private string[] achievementNames = { "Die 10 times", "Earn 12 stars", "Normal Ending", "True Ending" }; // ชื่อ achievement ตามลำดับสมุด
        [SerializeField, Min(0.5f), Tooltip("Seconds each notice stays on screen.")] // คำอธิบายใน Inspector
        private float noticeSeconds = 3f; // ป้ายแสดงกี่วินาที

        [NonSerialized] private IProgressStore store; // ที่เก็บเซฟที่ใช้อยู่
        [NonSerialized] private ProgressData data; // ข้อมูลที่โหลดแล้ว
        [NonSerialized] private AchievementService achievements; // ตัวตรวจ achievement
        [NonSerialized] private AchievementToast toast; // ป้ายแจ้งเตือนบนจอ

        /// <summary>เรียกครั้งเดียวต่อ achievement ตอนปลดล็อก</summary>
        public event Action<AchievementId> AchievementUnlocked; // อีเวนต์ปลดล็อก achievement
        /// <summary>แจ้งทุกครั้งที่ปลดล็อก achievement ไม่ว่ามาจากตัวไหน (ระบบเสียงฟังอันนี้)</summary>
        public static event Action<AchievementId> AnyAchievementUnlocked; // อีเวนต์รวมสำหรับเสียง

        /// <summary>ข้อมูลความคืบหน้า (โหลดตอนเข้าถึงครั้งแรก)</summary>
        public ProgressData Data // ข้อมูลเซฟ
        {
            get // ตอนอ่าน
            {
                EnsureLoaded(); // โหลดก่อนถ้ายังไม่โหลด
                return data; // คืนข้อมูล
            }
        }

        private void OnEnable() // ตอน asset ถูกเปิดใช้
        {
            hideFlags |= HideFlags.DontUnloadUnusedAsset; // กันไม่ให้ Unity ปล่อย asset ทิ้ง
            ClearCache(); // ล้างข้อมูลค้าง
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged; // ถอดก่อนกันผูกซ้ำ
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged; // ฟังตอนกด Play
#endif
        }

        private void OnDisable() // ตอน asset ถูกปิด
        {
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged; // เลิกฟังตอนกด Play
#endif
        }

#if UNITY_EDITOR
        private void OnPlayModeStateChanged(PlayModeStateChange change) // เมื่อสถานะ Play เปลี่ยน
        {
            if (change == PlayModeStateChange.ExitingEditMode) ClearCache(); // โหลดใหม่ทุกครั้งที่กด Play
        }
#endif

        /// <summary>ใช้ <paramref name="progressStore"/> ต่อจากนี้และโหลดใหม่จากที่นั่น</summary>
        public void UseStore(IProgressStore progressStore) // เปลี่ยนที่เก็บเซฟ
        {
            store = progressStore; // ตั้งที่เก็บใหม่
            data = null; // บังคับโหลดใหม่
        }

        /// <inheritdoc />
        public bool IsUnlocked(AchievementId id) => AchievementService.IsUnlocked(Data, id); // เช็กว่าได้ achievement แล้วไหม

        /// <summary>เพิ่มจำนวนตาย (ตก) ในยอดรวม ค่าที่ไม่เป็นบวกจะถูกข้าม</summary>
        public void RecordDeaths(int count) // บันทึกจำนวนตาย
        {
            if (count <= 0) return; // ไม่มีการตายก็ไม่ทำอะไร
            Data.totalDeaths += count; // บวกจำนวนตาย
            Commit(); // เซฟและตรวจ achievement
        }

        /// <summary>บันทึกว่าเก็บ Shard สีม่วงของ <paramref name="mapId"/> แล้ว</summary>
        public void RecordShard(string mapId) // บันทึกการเก็บ Shard
        {
            if (string.IsNullOrEmpty(mapId) || Data.shardMaps.Contains(mapId)) return; // ไม่มีรหัสหรือเก็บแล้วก็ข้าม
            data.shardMaps.Add(mapId); // เพิ่มแมพที่เก็บ Shard
            Commit(); // เซฟและตรวจ achievement
        }

        /// <summary>บันทึกแมพที่ผ่าน: เพิ่มในรายการแมพที่ผ่าน และเก็บดาวที่ดีที่สุดระหว่าง <paramref name="stars"/> (0-3) กับของเดิม</summary>
        public void RecordMapCleared(string mapId, int stars) // บันทึกการผ่านแมพ
        {
            if (string.IsNullOrEmpty(mapId)) return; // ไม่มีรหัสแมพก็ข้าม
            stars = Mathf.Clamp(stars, 0, 3); // จำกัดดาวไว้ 0-3
            if (!Data.unlockedMaps.Contains(mapId)) data.unlockedMaps.Add(mapId); // เพิ่มแมพที่ผ่านถ้ายังไม่มี
            MapStars entry = data.FindStars(mapId); // หาดาวเดิมของแมพ
            if (entry == null) data.bestStars.Add(new MapStars { mapId = mapId, stars = stars }); // ยังไม่มีก็เพิ่มใหม่
            else entry.stars = Mathf.Max(entry.stars, stars); // มีแล้วเก็บค่าที่มากกว่า
            Commit(); // เซฟและตรวจ achievement
        }

        /// <summary>บันทึกว่าดู <paramref name="ending"/> แล้ว (story 006 เรียก)</summary>
        public void RecordEnding(EndingKind ending) // บันทึกฉากจบ
        {
            if (ending == EndingKind.True) Data.trueEndingSeen = true; // ดูฉากจบจริงแล้ว
            else Data.normalEndingSeen = true; // ดูฉากจบปกติแล้ว
            Commit(); // เซฟและตรวจ achievement
        }

        /// <summary>เซฟดาวลับ (0-3) จากการชนะ Tempest เก็บผลที่ดีที่สุด</summary>
        public void RecordSecretStars(int stars) // บันทึกดาวลับ
        {
            stars = Mathf.Clamp(stars, 0, 3); // จำกัดดาวไว้ 0-3
            if (stars <= Data.secretStars) return; // ไม่ดีกว่าเดิมก็ข้าม
            data.secretStars = stars; // เก็บดาวใหม่
            Commit(); // เซฟและตรวจ achievement
        }

        /// <summary>ตั้งธงบอสลับ (story 007 เป็นคนตัดสินว่าเมื่อไร)</summary>
        public void SetSecretBossUnlocked(bool unlocked) // ตั้งธงบอสลับ
        {
            if (Data.secretBossUnlocked == unlocked) return; // ค่าเดิมก็ไม่ต้องเซฟ
            data.secretBossUnlocked = unlocked; // ตั้งค่าใหม่
            Commit(); // เซฟและตรวจ achievement
        }

        /// <summary>ล้างเซฟทั้งหมดให้เหมือนผู้เล่นใหม่ (ดาว Shard ฉากจบ achievement จำนวนตก การปลดล็อก) แล้วบันทึกทันที</summary>
        public void ResetAll() // ล้างข้อมูลเกมทั้งหมด
        {
            EnsureLoaded(); // ให้มีที่เก็บเซฟก่อน
            data = new ProgressData(); // ข้อมูลใหม่ว่างเปล่า
            try // ลองเซฟ
            {
                store.Save(JsonUtility.ToJson(data)); // เขียนทับเซฟเดิม
            }
            catch (Exception e) // เซฟไม่ได้
            {
                Debug.LogWarning("[ProgressService] Could not save the reset progress. " + e.Message); // เตือนว่าเซฟไม่ได้
            }
        }

        /// <summary>แปลง JSON ที่เซฟ ถ้า null ว่าง หรือเสีย จะได้ค่าเริ่มต้นใหม่ (ไม่ throw)</summary>
        public static ProgressData Parse(string json) // แปลงข้อความเซฟเป็นข้อมูล
        {
            if (string.IsNullOrWhiteSpace(json)) return new ProgressData(); // ไม่มีเซฟก็เริ่มใหม่
            try // ลองแปลง
            {
                ProgressData parsed = JsonUtility.FromJson<ProgressData>(json); // แปลง JSON
                if (parsed == null) return new ProgressData(); // แปลงไม่ได้ก็เริ่มใหม่
                parsed.FillMissing(); // เติมลิสต์ที่หาย
                return parsed; // คืนข้อมูลที่แปลงได้
            }
            catch (Exception e) // JSON เสีย
            {
                Debug.LogWarning("[ProgressService] Saved progress is damaged; starting fresh. " + e.Message); // เตือนว่าเซฟเสีย
                return new ProgressData(); // เริ่มใหม่
            }
        }

        private void EnsureLoaded() // โหลดเซฟถ้ายังไม่โหลด
        {
            if (data != null) return; // โหลดแล้วไม่ต้องทำซ้ำ
            store ??= CreateDefaultStore(); // ยังไม่มีที่เก็บก็สร้างตามแพลตฟอร์ม
            achievements = new AchievementService(rules); // สร้างตัวตรวจ achievement
            string json = null; // ข้อความเซฟ
            try // ลองอ่าน
            {
                json = store.Load(); // อ่านเซฟ
            }
            catch (Exception e) // อ่านไม่ได้
            {
                Debug.LogWarning("[ProgressService] Could not read saved progress; starting fresh. " + e.Message); // เตือนว่าอ่านไม่ได้
            }
            data = Parse(json); // แปลงเป็นข้อมูล
            data.version = ProgressData.CurrentVersion; // อัปเวอร์ชันเป็นปัจจุบัน
        }

        private void Commit() // ตรวจ achievement แล้วเซฟ
        {
            List<AchievementId> unlocked = achievements.Evaluate(data); // หา achievement ที่เพิ่งได้
            try // ลองเซฟ
            {
                store.Save(JsonUtility.ToJson(data)); // เขียนเซฟเป็น JSON
            }
            catch (Exception e) // เซฟไม่ได้
            {
                Debug.LogWarning("[ProgressService] Could not save progress. " + e.Message); // เตือนว่าเซฟไม่ได้
            }
            foreach (AchievementId id in unlocked) // ไล่ achievement ที่เพิ่งได้
            {
                AchievementUnlocked?.Invoke(id); // แจ้งอีเวนต์
                AnyAchievementUnlocked?.Invoke(id); // แจ้งระบบเสียง
                ShowNotice(id); // โชว์ป้ายบนจอ
            }
        }

        private void ShowNotice(AchievementId id) // โชว์ป้าย achievement
        {
            if (!Application.isPlaying) return; // ไม่ได้เล่นอยู่ก็ไม่โชว์
            if (toast == null) toast = AchievementToast.Create(noticeSeconds); // ยังไม่มีป้ายก็สร้าง
            int index = Array.IndexOf(AchievementService.All, id); // ลำดับในสมุด
            string name = achievementNames != null && index >= 0 && index < achievementNames.Length // มีชื่อตั้งไว้ไหม
                ? achievementNames[index] : id.ToString(); // ใช้ชื่อที่ตั้ง ไม่มีใช้ชื่อ enum
            toast.Enqueue(noticeTitle, name); // ต่อคิวป้าย
        }

        private void ClearCache() // ล้างข้อมูลที่จำไว้
        {
            store = null; // ลืมที่เก็บ
            data = null; // ลืมข้อมูล
            toast = null; // ลืมป้าย
        }

        private static IProgressStore CreateDefaultStore() // เลือกที่เก็บตามแพลตฟอร์ม
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return new LocalStorageProgressStore(StorageKey); // WebGL ใช้ localStorage
#else
            return new PlayerPrefsProgressStore(StorageKey); // ที่อื่นใช้ PlayerPrefs
#endif
        }
    }
}
```

</details>


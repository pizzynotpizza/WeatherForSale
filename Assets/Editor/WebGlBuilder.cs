using System.IO; // จัดการไฟล์และโฟลเดอร์
using System.Linq; // ใช้ Where/Select
using UnityEditor; // เครื่องมือของ Editor
using UnityEditor.Build.Reporting; // รายงานผลการบิลด์
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor
{
    /// <summary>
    /// Builds the game for WebGL (itch.io / a phone browser) into <c>Builds/WebGL</c> with Brotli compression and the
    /// decompression fallback on (some static servers skip the Content-Encoding header), using the enabled Build
    /// Settings scenes, then zips it for itch.io.
    /// Menu: Weather For Sale / Build WebGL. Batch: <c>-executeMethod WeatherForSale.EditorTools.WebGlBuilder.BuildFromCommandLine</c>.
    /// Implements: story-001 criterion 7 (WebGL build to test on PC and phone).
    /// </summary>
    public static class WebGlBuilder // ตัวบิลด์เว็บ
    {
        private const string OutputFolder = "Builds/WebGL"; // โฟลเดอร์ผลลัพธ์ของเว็บบิลด์
        private const string ItchZip = "Builds/WeatherForSale_itch.zip"; // zip พร้อมอัปโหลด itch.io (index.html อยู่ชั้นบนสุด)

        /// <summary>Clears the saved progress on this machine, so the next play starts like a brand-new player.</summary>
        [MenuItem("Weather For Sale/Reset Saved Progress (new player)")] // เมนูล้างเซฟ
        public static void ResetSavedProgress() // ล้างความคืบหน้าที่บันทึกไว้
        {
            PlayerPrefs.DeleteKey(WeatherForSale.Progress.ProgressService.StorageKey); // ลบเซฟในเครื่องนี้ (Editor เก็บใน PlayerPrefs)
            PlayerPrefs.Save(); // บันทึกการลบทันที
            Debug.Log("[WebGlBuilder] Saved progress cleared: Stage, the secret boss and every achievement are locked again."); // แจ้งผลใน Console
        }

        /// <summary>Menu entry: starts the build after the current editor operation finishes.</summary>
        [MenuItem("Weather For Sale/Build WebGL")] // เมนูบิลด์เว็บ
        public static void BuildFromMenu() => EditorApplication.delayCall += () => Build(); // รอ Editor ว่างแล้วค่อยบิลด์

        /// <summary>Batch-mode entry point. Exits non-zero on failure.</summary>
        public static void BuildFromCommandLine() => EditorApplication.Exit(Build() ? 0 : 1); // บิลด์แล้วปิดพร้อมรหัสผล

        /// <summary>Applies the WebGL settings and builds. Returns true on success.</summary>
        public static bool Build() // ตั้งค่าและบิลด์
        {
            PlayerSettings.WebGL.template = "PROJECT:WeatherForSale"; // ใช้หน้าเว็บที่รักษาสัดส่วน 16:9
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli; // บีบอัดแบบ Brotli
            PlayerSettings.WebGL.decompressionFallback = true; // คลายบีบอัดเองถ้าเซิร์ฟเวอร์ไม่ส่ง header
            PlayerSettings.WebGL.dataCaching = true; // เก็บแคชข้อมูลในเบราว์เซอร์
            PlayerSettings.productName = "Weather For Sale"; // ชื่อเกมบนแท็บเบราว์เซอร์และหน้าโหลด

            string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(); // ฉากที่เปิดใช้
            if (scenes.Length == 0) // ไม่มีฉาก
            {
                Debug.LogError("[WebGlBuilder] No enabled scenes in the Build Settings."); // แจ้งข้อผิดพลาด
                return false; // บิลด์ไม่ได้
            }

            Directory.CreateDirectory(OutputFolder); // สร้างโฟลเดอร์ผลลัพธ์
            var options = new BuildPlayerOptions // ตัวเลือกการบิลด์
            {
                scenes = scenes, // ฉากที่จะบิลด์
                locationPathName = OutputFolder, // ที่เก็บผลลัพธ์
                target = BuildTarget.WebGL, // เป้าหมาย WebGL
                targetGroup = BuildTargetGroup.WebGL, // กลุ่ม WebGL
                options = BuildOptions.None, // ไม่มีตัวเลือกพิเศษ
            };
            BuildSummary summary = BuildPipeline.BuildPlayer(options).summary; // บิลด์และอ่านสรุปผล
            Debug.Log("[WebGlBuilder] " + summary.result + " in " + summary.totalTime.TotalSeconds.ToString("0") + " s, " // แจ้งผล เวลา
                      + (summary.totalSize / (1024 * 1024)) + " MB, " + summary.totalErrors + " errors -> " + OutputFolder); // ขนาดและจำนวนข้อผิดพลาด
            if (summary.result != BuildResult.Succeeded) return false; // บิลด์ไม่ผ่าน ไม่ต้องทำ zip
            if (File.Exists(ItchZip)) File.Delete(ItchZip); // ลบ zip เก่าก่อน
            System.IO.Compression.ZipFile.CreateFromDirectory(OutputFolder, ItchZip); // zip ทั้งโฟลเดอร์ให้ index.html อยู่ชั้นบนสุด
            Debug.Log("[WebGlBuilder] itch.io upload ready: " + Path.GetFullPath(ItchZip)); // บอกที่อยู่ไฟล์ zip
            return true; // สำเร็จ
        }
    }
}

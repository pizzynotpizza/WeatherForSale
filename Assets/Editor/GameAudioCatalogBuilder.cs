using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEditor;
using WeatherForSale.Audio;
public static class GameAudioCatalogBuilder
{
    [MenuItem("Weather For Sale/Audio/Rebuild Catalog")]
    public static void Build()
    {
        AssetDatabase.Refresh();
        var keys = new List<string>(); var clips = new List<AudioClip>();
        var imported = new HashSet<string>();
        foreach (Match m in Regex.Matches(File.ReadAllText("Assets/Audio/catalog.json"), "\"([^\"]+)\"\\s*:\\s*\"([^\"]+)\""))
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(m.Groups[2].Value);
            if (clip == null) throw new System.Exception("Missing clip: " + m.Groups[2].Value);
            keys.Add(m.Groups[1].Value); clips.Add(clip);
            if (!imported.Add(m.Groups[2].Value)) continue;
            var importer = (AudioImporter)AssetImporter.GetAtPath(m.Groups[2].Value);
            var setting = importer.defaultSampleSettings;
            bool longClip = clip.length > 8f;
            if (setting.loadType == (longClip ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad)
                && setting.compressionFormat == AudioCompressionFormat.Vorbis && Mathf.Approximately(setting.quality, 0.8f)) continue;
            setting.loadType = longClip ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            setting.compressionFormat = AudioCompressionFormat.Vorbis; setting.quality = 0.8f;
            importer.defaultSampleSettings = setting; importer.SaveAndReimport();
        }
        const string path = "Assets/Resources/GameAudioCatalog.asset";
        var catalog = AssetDatabase.LoadAssetAtPath<GameAudioCatalog>(path);
        if (catalog == null) { catalog = ScriptableObject.CreateInstance<GameAudioCatalog>(); AssetDatabase.CreateAsset(catalog, path); }
        catalog.keys = keys.ToArray(); catalog.clips = clips.ToArray();
        EditorUtility.SetDirty(catalog); AssetDatabase.SaveAssets();
        Debug.Log("Audio catalog: " + keys.Count + " keys");
    }
}

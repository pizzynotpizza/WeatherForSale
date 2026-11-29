using UnityEngine;
namespace WeatherForSale.Audio
{
    public sealed class GameAudioCatalog : ScriptableObject
    {
        public string[] keys;
        public AudioClip[] clips;
        public AudioClip Get(string key)
        {
            if (keys == null || clips == null) return null;
            for (int i = 0; i < keys.Length && i < clips.Length; i++)
                if (keys[i] == key) return clips[i];
            return null;
        }
    }
}

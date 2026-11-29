using UnityEngine;

namespace WeatherForSale.Core
{
    /// <summary>Story obbies keep the map's authored sky, matching the same map in Freeplay.</summary>
    public sealed class StoryTimeOfDay : MonoBehaviour
    {
        /// <summary>No dynamic sky phase is applied in Story Mode.</summary>
        public int PhaseIndex => -1;

        private void Start() { } // Keep each obby's authored sky unchanged, just like Freeplay.

        /// <summary>Kept for scene and tool compatibility; Story Mode does not tint the sky.</summary>
        public void Apply(int index) { }
    }
}

using UnityEngine;

namespace Scrapfall.Data
{
    /// <summary>
    /// One rarity tier (Common, Rare, Epic, Legendary).
    /// It only describes how a rarity LOOKS and how it RANKS.
    /// The chance of rolling it lives in the DropTable, so the same rarity
    /// could have different odds in different boxes later on.
    /// </summary>
    [CreateAssetMenu(fileName = "Rarity_New", menuName = "Scrapfall/Data/Rarity", order = 0)]
    public class RarityData : ScriptableObject
    {
        [Header("Display")]
        [Tooltip("Name shown in the UI, e.g. 'Legendary'.")]
        [SerializeField] private string displayName = "Common";

        [Tooltip("Colour used for text, frames and icons of this rarity.")]
        [SerializeField] private Color color = Color.white;

        [Header("Ranking")]
        [Tooltip("Higher number = rarer. Suggested: Common 0, Rare 1, Epic 2, Legendary 3.\n" +
                 "The pity system uses this to decide what counts as 'Epic or better'.")]
        [SerializeField, Min(0)] private int tier = 0;

        // Read-only access for other scripts. Values are only changed in the Inspector.
        public string DisplayName => displayName;
        public Color Color => color;
        public int Tier => tier;

        /// <summary>True if this rarity is the same as, or rarer than, the other one.</summary>
        public bool IsAtLeast(RarityData other)
        {
            return other != null && tier >= other.tier;
        }
    }
}

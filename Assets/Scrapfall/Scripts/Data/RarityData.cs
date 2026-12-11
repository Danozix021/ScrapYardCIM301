using UnityEngine;

namespace Scrapfall.Data
{
    // One rarity tier. Its drop chance is set in the DropTable.
    [CreateAssetMenu(fileName = "Rarity_New", menuName = "Scrapfall/Data/Rarity", order = 0)]
    public class RarityData : ScriptableObject
    {
        [Header("Display")]
        [SerializeField] private string displayName = "Common";
        [SerializeField] private Color color = Color.white;

        [Header("Ranking")]
        [SerializeField, Min(0)] private int tier = 0; // higher = rarer (Common 0 ... Legendary 3), pity uses this

        // Read-only access for other scripts. Values are only changed in the Inspector.
        public string DisplayName => displayName;
        public Color Color => color;
        public int Tier => tier;

        public bool IsAtLeast(RarityData other)
        {
            return other != null && tier >= other.tier;
        }
    }
}

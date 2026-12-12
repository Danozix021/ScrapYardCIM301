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

        // Read-only access for other scripts. Values are only changed in the Inspector.
        public string DisplayName => displayName;
        public Color Color => color;
    }
}

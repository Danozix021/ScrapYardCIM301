using Scrapfall.Core;
using UnityEngine;

namespace Scrapfall.Gameplay
{
    // Gives the ship the bonus of every item the player owns.
    // Awake runs after the SaveSystem's Awake (order -100), so the Inventory is
    // already loaded, and before any Start, so the stats are ready when others read them.
    // Items can't be bought during a run, so this only needs to happen once.
    public class ItemEffectApplier : MonoBehaviour
    {
        [SerializeField] private Inventory inventory;
        [SerializeField] private PlayerStats stats;

        private void Awake()
        {
            foreach (OwnedItem owned in inventory.GetOwnedItems())
            {
                stats.AddBonus(owned.Item.StatType, owned.Item.GetValueAtLevel(owned.Level));
            }
        }
    }
}

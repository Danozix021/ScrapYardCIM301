namespace Scrapfall.Data
{
    /// <summary>
    /// Which ship stat an item changes.
    /// The item effect script (step 6) reads this to decide what to do with
    /// the item's value. To add a new kind of item, add a new entry here and
    /// handle it in the effect script - the ship code itself does not change.
    /// </summary>
    public enum StatType
    {
        FireRate,       // % faster shooting per level
        MoveSpeed,      // % faster movement per level
        Damage,         // extra bullet damage per level
        ScrapGain,      // % more Scrap per kill per level (Scrap Magnet)
        ExtraLife,      // extra lives per level
        Shield,         // shield hits absorbed per level
        ExtraShot,      // extra parallel bullets per level (Double Shot)
        Piercing,       // extra enemies a bullet passes through per level
        SpreadShot,     // extra pairs of angled bullets per level
        OrbitingDrone   // extra drones per level
    }
}

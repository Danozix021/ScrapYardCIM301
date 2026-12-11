namespace Scrapfall.Data
{
    // Which ship stat an item changes (used by PlayerStats).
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

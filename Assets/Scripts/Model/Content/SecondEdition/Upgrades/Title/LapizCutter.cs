using ActionsList;
using Content;
using Ship.SecondEdition.SheathipedeIClassShuttle;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class LapizCutter : GenericUpgrade
    {
        public LapizCutter() : base()
        {
            UpgradeInfo = new(
                name: "Lapiz Cutter",
                type: UpgradeType.Title,
                cost: 0,
                isLimited: true,
                addSlot: new(UpgradeType.Crew),
                forbidSlot: UpgradeType.TacticalRelay,
                addAction: new(typeof(JamAction), source: this),
                restrictions: new(new FactionRestriction(Faction.Separatists), new ShipRestriction(typeof(SheathipedeIClassShuttle))),
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "lapizcutter-specialoperatives";
        }
    }
}
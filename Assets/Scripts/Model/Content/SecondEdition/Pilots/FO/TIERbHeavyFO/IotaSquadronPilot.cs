using Content;
using System.Collections.Generic;
using Upgrade;

namespace Ship.SecondEdition.TIERbHeavyFO
{
    public class IotaSquadronPilot : TIERbHeavyFO
    {
        public IotaSquadronPilot() : base()
        {
            PilotInfo = new PilotCardInfo25
            (
                "Iota Squadron Pilot",
                "",
                Faction.FirstOrder,
                2,
                9,
                10,
                extraUpgradeIcons: new List<UpgradeType>()
                {
                    UpgradeType.Gunner,
                    UpgradeType.Modification,
                    UpgradeType.Cannon,
                    UpgradeType.Cannon,
                    UpgradeType.Tech,
                    UpgradeType.Configuration
                },
                tags: new List<Tags>
                {
                    Tags.Tie
                },
                legality: new List<Legality> { Legality.XWA }
            );

            PilotNameCanonical = "iotasquadronpilot-specialoperatives";
        }
    }
}
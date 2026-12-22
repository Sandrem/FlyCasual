using Actions;
using ActionsList;
using Content;
using Ship.SecondEdition.FiresprayClassPatrolCraft;
using System.Collections.Generic;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class Andrasta : GenericUpgrade
    {
        public Andrasta() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                "Andrasta",
                UpgradeType.Title,
                cost: 0,
                isLimited: true,
                addSlot: new UpgradeSlot(UpgradeType.Device),
                addAction: new ActionInfo(typeof(ReloadAction)),
                restrictions: new UpgradeCardRestrictions(
                    new ShipRestriction(typeof(Ship.SecondEdition.FiresprayClassPatrolCraft.FiresprayClassPatrolCraft)),
                    new FactionRestriction(Faction.Scum)
                ),
                seImageNumber: 146,
                legalityInfo: new List<Legality> { Legality.StandardLegal, Legality.ExtendedLegal }
            );
        }
    }

    public class AndrastaXWA : Andrasta
    {
        public AndrastaXWA() : base()
        {
            UpgradeInfo.Cost = 0;
            UpgradeInfo.LegalityInfo = new List<Legality> { Legality.XWA };
            UpgradeInfo.Restrictions.AddRestriction(new PilotRestriction(typeof(EmonAzzameen)));
        }
    }
}
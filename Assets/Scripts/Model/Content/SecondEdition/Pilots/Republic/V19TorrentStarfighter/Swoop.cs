using Actions;
using ActionsList;
using Content;
using Ship;
using System.Collections.Generic;
using Upgrade;

namespace Ship.SecondEdition.V19TorrentStarfighter
{
    public class Swoop : V19TorrentStarfighter
    {
        public Swoop()
        {
            PilotInfo = new PilotCardInfo25
            (
                "\"Swoop\"",
                "Blue Six",
                Faction.Republic,
                3,
                4,
                13,
                isLimited: true,
                abilityType: typeof(Abilities.SecondEdition.SwoopAbility),
                extraUpgradeIcons: new List<UpgradeType>
                {
                    UpgradeType.Talent,
                    UpgradeType.Modification,
                    UpgradeType.Missile,
                    UpgradeType.Missile,
                },
                tags: new List<Tags>
                {
                    Tags.Clone
                },
                legality: new List<Legality> { Legality.StandardLegal, Legality.ExtendedLegal }
            );
        }
    }

    public class SwoopXWA : Swoop
    {
        public SwoopXWA() : base()
        {
            (PilotInfo as PilotCardInfo25).Cost = 8;
            (PilotInfo as PilotCardInfo25).LoadoutValue = 16;
            (PilotInfo as PilotCardInfo25).LegalityInfo = new List<Legality> { Legality.XWA };
            (PilotInfo as PilotCardInfo25).ExtraUpgrades = new List<UpgradeType>
            {
                UpgradeType.Talent,
                UpgradeType.Modification,
                UpgradeType.Modification,
                UpgradeType.Missile,
            };
        }
    }
}

namespace Abilities.SecondEdition
{
    //After a friendly small or medium ship fully executes a speed 3-4 maneuver, if it is at range 0-1, it may perform a red boost action.
    public class SwoopAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            GenericShip.OnMovementFinishSuccessfullyGlobal += RegisterTrigger;
        }

        public override void DeactivateAbility()
        {
            GenericShip.OnMovementFinishSuccessfullyGlobal -= RegisterTrigger;
        }

        private void RegisterTrigger(GenericShip ship)
        {
            if (ship.Owner == HostShip.Owner
                && (ship.ShipInfo.BaseSize == BaseSize.Small || ship.ShipInfo.BaseSize == BaseSize.Medium)
                && (ship.AssignedManeuver.Speed == 3 || ship.AssignedManeuver.Speed == 4)
                && new BoardTools.DistanceInfo(ship, HostShip).Range <= 1)
            {
                TargetShip = ship;
                RegisterAbilityTrigger(TriggerTypes.OnMovementFinish, AskPerformBoostAction);
            }
        }

        private void AskPerformBoostAction(object sender, System.EventArgs e)
        {
            TargetShip.AskPerformFreeAction(
                new List<GenericAction>() { new BoostAction() { Color = ActionColor.Red } },
                Triggers.FinishTrigger,
                HostShip.PilotInfo.PilotName,
                "You perform a red Boost action",
                HostShip
            );
        }
    }
}

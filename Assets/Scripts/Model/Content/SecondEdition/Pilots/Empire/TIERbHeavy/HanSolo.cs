using ActionsList;
using BoardTools;
using Content;
using Obstacles;
using Ship;
using System.Collections.Generic;
using Upgrade;

namespace Ship.SecondEdition.TIERbHeavy
{
    public class HanSolo : TIERbHeavy
    {
        public HanSolo() : base()
        {
            PilotInfo = new PilotCardInfo25
            (
                "Han Solo",
                "Imperial Cadet",
                Faction.Imperial,
                4,
                12,
                26,
                isLimited: true,
                extraUpgradeIcons: new List<UpgradeType>
                {
                    UpgradeType.Talent,
                    UpgradeType.Talent,
                    UpgradeType.Gunner,
                    UpgradeType.Modification,
                    UpgradeType.Cannon,
                    UpgradeType.Cannon,
                    UpgradeType.Configuration
                },
                tags: new List<Tags>
                {
                    Tags.Tie
                },
                abilityType: typeof(Abilities.SecondEdition.HanSoloTIEHeavyAbility),
                legality: new List<Legality> { Legality.XWA },
                charges: 1,
                regensCharges: 1
            );

            PilotNameCanonical = "hansolo-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    /// <summary>
    /// After you fully execute a maneuver or perform a [roll] action, if you are at range 0-1 of an obstacle, you may spend 1 [charge] to perform an action.
    /// </summary>
    public class HanSoloTIEHeavyAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnMovementFinishSuccessfully += AddHanSoloTIEHeavyAbilityAfterMovement;
            HostShip.OnActionIsPerformed += AddHanSoloTIEHeavyAbilityAfterAction;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnMovementFinishSuccessfully -= AddHanSoloTIEHeavyAbilityAfterMovement;
            HostShip.OnActionIsPerformed -= AddHanSoloTIEHeavyAbilityAfterAction;
        }

        private void AddHanSoloTIEHeavyAbilityAfterMovement(GenericShip ship)
        {
            if (CheckObstacleProximity())
            {
                RegisterAbilityTrigger(TriggerTypes.OnMovementExecuted, OfferAction);
            }
        }

        private bool CheckObstacleProximity()
        {
            if (HostShip.IsLandedOnObstacle)
            {
                return true;
            }

            foreach (GenericObstacle obstacle in ObstaclesManager.GetPlacedObstacles())
            {
                ShipObstacleDistance shipObstacleDist = new ShipObstacleDistance(HostShip, obstacle);
                if (shipObstacleDist.Range < 2)
                {
                    return true;
                }
            }

            return false;
        }

        private void AddHanSoloTIEHeavyAbilityAfterAction(GenericAction action)
        {
            if (CheckObstacleProximity() && action is BarrelRollAction)
            {
                RegisterAbilityTrigger(TriggerTypes.OnActionIsPerformed, OfferAction);
            }
        }

        private void OfferAction(object sender, System.EventArgs e)
        {
            if (HostShip.State.Charges <= 0)
            {
                Triggers.FinishTrigger();
                return;
            }

            List<GenericAction> actions = HostShip.GetAvailableActions();

            HostShip.BeforeActionIsPerformed += PayChargeCost;
            Selection.ThisShip.AskPerformFreeAction(
                actions,
                () =>
                {
                    HostShip.BeforeActionIsPerformed -= PayChargeCost;
                    Triggers.FinishTrigger();
                },
                "Han Solo",
                "You may spend a charge to perform an action",
                HostShip);
        }

        private void PayChargeCost(GenericAction action, ref bool isFreeAction)
        {
            HostShip.BeforeActionIsPerformed -= PayChargeCost;
            HostShip.SpendCharge();
        }
    }
}
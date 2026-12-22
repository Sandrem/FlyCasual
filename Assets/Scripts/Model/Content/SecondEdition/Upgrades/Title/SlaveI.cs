using Content;
using Movement;
using Ship;
using Ship.SecondEdition.FiresprayClassPatrolCraft;
using System.Collections.Generic;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class SlaveI : GenericUpgrade
    {
        public SlaveI() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                "Slave I",
                UpgradeType.Title,
                cost: 0,
                isLimited: true,
                addSlot: new UpgradeSlot(UpgradeType.Torpedo),
                restrictions: new UpgradeCardRestrictions(
                    new ShipRestriction(typeof(FiresprayClassPatrolCraft)),
                    new FactionRestriction(Faction.Scum)
                ),
                abilityType: typeof(Abilities.SecondEdition.SlaveIAbility),
                seImageNumber: 154,
                legalityInfo: new List<Legality>
                {
                    Legality.StandardBanned,
                    Legality.ExtendedLegal
                }
            );
        }
    }

    public class SlaveIXWA : SlaveI
    {
        public SlaveIXWA() : base()
        {
            UpgradeInfo.Cost = 10;
            UpgradeInfo.LegalityInfo = new() { Legality.XWA };
            ImageUrl = "Upgrades/slavei-xwa";

            UpgradeInfo.Restrictions.Restrictions.Clear();
            UpgradeInfo.Restrictions.AddRestriction(new ShipRestriction(typeof(FiresprayClassPatrolCraft)));
            UpgradeInfo.Restrictions.AddRestriction(new PilotRestriction(typeof(Ship.SecondEdition.FiresprayClassPatrolCraft.BobaFettSV),
                typeof(Ship.SecondEdition.FiresprayClassPatrolCraft.JangoFett), typeof(Ship.SecondEdition.FiresprayClassPatrolCraft.BobaFettSep)));
        }
    }
}

namespace Abilities.SecondEdition
{
    //After you reveal a turn or bank maneuver, you may set your dial to the maneuver of the same speed and bearing in the other direction.
    public class SlaveIAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnManeuverIsRevealed += RegisterAskChangeManeuver;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnManeuverIsRevealed -= RegisterAskChangeManeuver;
        }

        private void RegisterAskChangeManeuver(GenericShip ship)
        {
            RegisterAbilityTrigger(TriggerTypes.OnManeuverIsRevealed, AskChangeManeuver);
        }

        private void AskChangeManeuver(object sender, System.EventArgs e)
        {
            if (HostShip.AssignedManeuver.Bearing == ManeuverBearing.Bank || HostShip.AssignedManeuver.Bearing == ManeuverBearing.Turn)
            {
                HostShip.Owner.ChangeManeuver(ShipMovementScript.SendAssignManeuverCommand, Triggers.FinishTrigger, IsManeuverSameSpeedAndBearing);
            }
            else
            {
                Triggers.FinishTrigger();
            }
        }

        private bool IsManeuverSameSpeedAndBearing(string maneuverString)
        {
            bool result = false;
            ManeuverHolder movementStruct = new ManeuverHolder(maneuverString);
            if ((movementStruct.Bearing == ManeuverBearing.Bank || movementStruct.Bearing == ManeuverBearing.Turn)
                && movementStruct.Bearing == HostShip.AssignedManeuver.Bearing
                && movementStruct.Speed == HostShip.AssignedManeuver.ManeuverSpeed)
            {
                result = true;
            }
            return result;
        }
    }
}
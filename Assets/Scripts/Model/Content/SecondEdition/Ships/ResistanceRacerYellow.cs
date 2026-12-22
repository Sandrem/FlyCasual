using Abilities.SecondEdition;
using Movement;
using Ship;
using SubPhases;
using System;

namespace Ship.SecondEdition.ResistanceRacer
{
    // Design variant of the Resistance Racer: same ship type in the Squad Builder, different model
    public class ResistanceRacerYellow : ResistanceRacer
    {
        public ResistanceRacerYellow() : base()
        {
            ShipAbilities.Add(new StuntFlyerAbility());

            ModelInfo.ModelName = "Resistance Racer Yellow";
        }
    }
}

namespace Abilities.SecondEdition
{
    // After you reveal a red turn [[hard turn left] or [hard turn right]] maneuver, you may spend 2[charges] to perform that maneuver as a red sideslip.
    public class StuntFlyerAbility : GenericAbility
    {
        public override string Name => "Stunt Flyer";

        public override void ActivateAbility()
        {
            HostShip.OnManeuverIsRevealed += RegisterStuntFlyer;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnManeuverIsRevealed -= RegisterStuntFlyer;
        }

        private void RegisterStuntFlyer(GenericShip ship)
        {
            if (HostShip.AssignedManeuver.Bearing == ManeuverBearing.Turn
                && HostShip.AssignedManeuver.ColorComplexity == MovementComplexity.Complex
                && HostShip.State.Charges >= 2)
            {
                RegisterAbilityTrigger(TriggerTypes.OnManeuverIsRevealed, AskPerformSideslip);
            }
        }

        private void AskPerformSideslip(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostShip.PilotInfo.PilotName,
                descriptionLong: "Spend 2 charges to perform a red sideslip instead?",
                useByDefault: NeverUseByDefault,
                useAbility: PerformSideslip,
                imageHolder: HostShip
            );
        }

        private void PerformSideslip(object sender, EventArgs e)
        {
            HostShip.SpendCharges(2);

            HostShip.SetAssignedManeuver(new SideslipTurnMovement(HostShip.AssignedManeuver.Speed, HostShip.AssignedManeuver.Direction, ManeuverBearing.SideslipTurn, MovementComplexity.Complex));

            DecisionSubPhase.ConfirmDecision();
        }
    }
}
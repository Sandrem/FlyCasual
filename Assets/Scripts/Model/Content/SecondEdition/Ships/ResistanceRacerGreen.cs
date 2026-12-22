using Abilities.SecondEdition;
using ActionsList;
using Movement;
using Ship;
using System;

namespace Ship.SecondEdition.ResistanceRacer
{
    public class ResistanceRacerGreen : ResistanceRacer
    {
        public ResistanceRacerGreen() : base()
        {
            ShipAbilities.Add(new MadeForApplauseAbility());

            ModelInfo.ModelName = "Resistance Racer Green";
        }
    }
}

namespace Abilities.SecondEdition
{
    // After you fully execute a blue maneuver, you may perform a [boost] action. After you fully execute a white maneuver, you may perform a [roll] action.

    public class MadeForApplauseAbility : GenericAbility
    {
        public override string Name => "Made for Applause";

        public override void ActivateAbility()
        {
            HostShip.OnMovementFinishSuccessfully += RegisterActions;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnMovementFinishSuccessfully -= RegisterActions;
        }

        private void RegisterActions(GenericShip ship)
        {
            switch (HostShip.AssignedManeuver.ColorComplexity)
            {
                case MovementComplexity.Easy:
                    RegisterAbilityTrigger(TriggerTypes.OnMovementFinish, AskPerformBoost);
                    break;
                case MovementComplexity.Normal:
                    RegisterAbilityTrigger(TriggerTypes.OnMovementFinish, AskPerformRoll);
                    break;
            }
        }

        private void AskPerformBoost(object sender, EventArgs e)
        {
            AskPerformAction(new BoostAction());
        }

        private void AskPerformRoll(object sender, EventArgs e)
        {
            AskPerformAction(new BarrelRollAction());
        }

        private void AskPerformAction(GenericAction action)
        {
            HostShip.AskPerformFreeAction(
                freeAction: action,
                callback: Triggers.FinishTrigger,
                descriptionShort: HostShip.PilotInfo.PilotName,
                descriptionLong: "You may perform a free action.",
                imageHolder: HostShip
            );
        }
    }
}
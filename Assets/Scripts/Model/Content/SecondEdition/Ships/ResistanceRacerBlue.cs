using Abilities.SecondEdition;
using Actions;
using ActionsList;
using System;
using System.Collections.Generic;

namespace Ship.SecondEdition.ResistanceRacer
{
    public class ResistanceRacerBlue : ResistanceRacer
    {
        public ResistanceRacerBlue() : base()
        {
            ShipAbilities.Add(new MadeForSpeedAbility());

            ModelInfo.ModelName = "Resistance Racer Blue";
        }
    }
}

namespace Abilities.SecondEdition
{
    // After you perform a [SLAM] action, if you fully executed the maneuver, you may perform a red [boost] or red [roll] action.
    public class MadeForSpeedAbility : GenericAbility
    {
        public override string Name => "Made for Speed";

        public override void ActivateAbility()
        {
            HostShip.OnSlam += RegisterMadeForSpeed;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnSlam -= RegisterMadeForSpeed;
        }

        private void RegisterMadeForSpeed()
        {
            if (HostShip.CheckSuccessOfManeuver())
            {
                RegisterAbilityTrigger(TriggerTypes.OnSlam, AskPerformRedAction);
            }
        }

        private void AskPerformRedAction(object sender, EventArgs e)
        {
            List<GenericAction> actions = new()
            {
                new BoostAction() { Color = ActionColor.Red },
                new BarrelRollAction() { Color = ActionColor.Red }
            };

            HostShip.AskPerformFreeAction(
                freeActions: actions,
                callback: Triggers.FinishTrigger,
                descriptionShort: Name,
                descriptionLong: $"You may perform a red Boost or red Barrel Roll action.",
                imageHolder: HostShip
            );
        }
    }
}
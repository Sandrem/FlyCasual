using Abilities.SecondEdition;
using ActionsList;
using System;

namespace Ship.SecondEdition.ResistanceRacer
{
    public class ResistanceRacerRed : ResistanceRacer
    {
        public ResistanceRacerRed() : base()
        {
            ShipAbilities.Add(new RacerVectoredThrustersAbility());

            ModelInfo.ModelName = "Resistance Racer Red";
        }
    }
}

namespace Abilities.SecondEdition
{
    // After you perform an action, you may perform a red [boost] action.

    public class RacerVectoredThrustersAbility : GenericAbility
    {
        public override string Name => "Vectored Thrusters";

        public override void ActivateAbility()
        {
            HostShip.OnActionIsPerformed += RegisterBonusAction;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnActionIsPerformed -= RegisterBonusAction;
        }

        private void RegisterBonusAction(GenericAction action)
        {
            if (!HostShip.IsStressed)
                RegisterAbilityTrigger(TriggerTypes.OnActionIsPerformed, AskPerformBoostAction);
        }

        private void AskPerformBoostAction(object sender, EventArgs e)
        {
            BoostAction boostAction = new()
            {
                Color = Actions.ActionColor.Red
            };

            HostShip.AskPerformFreeAction(
                freeAction: boostAction,
                callback: Triggers.FinishTrigger,
                descriptionShort: Name,
                descriptionLong: "You may perform a red boost action.",
                imageHolder: HostShip
            );
        }
    }
}
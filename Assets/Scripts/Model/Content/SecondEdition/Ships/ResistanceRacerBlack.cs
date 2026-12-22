using Abilities.SecondEdition;
using ActionsList;
using Ship;
using System;

namespace Ship.SecondEdition.ResistanceRacer
{
    public class ResistanceRacerBlack : ResistanceRacer
    {
        public ResistanceRacerBlack() : base()
        {
            ShipAbilities.Add(new ModifiedAileronsAbility());

            ModelInfo.ModelName = "Resistance Racer Black";
        }
    }
}

namespace Abilities.SecondEdition
{
    // Before you reveal your dial, if you are not stressed, you may boost or barrel roll
    public class ModifiedAileronsAbility : GenericAbility
    {
        public override string Name => "Modified Ailerons";

        public override void ActivateAbility()
        {
            HostShip.OnManeuverIsReadyToBeRevealed += RegisterModifiedAilerons;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnManeuverIsReadyToBeRevealed -= RegisterModifiedAilerons;
        }

        private void RegisterModifiedAilerons(GenericShip ship)
        {
            RegisterAbilityTrigger(TriggerTypes.OnManeuverIsReadyToBeRevealed, CheckCanUseAbility);
        }

        private void CheckCanUseAbility(object sender, EventArgs e)
        {
            // AI doesn't know how to boost
            if (HostShip.IsStressed || HostShip.Owner.GetType().IsSubclassOf(typeof(Players.GenericAiPlayer)))
            {
                Triggers.FinishTrigger();
            }
            else
            {
                AskPerformBoostOrRoll();
            }
        }

        private void AskPerformBoostOrRoll()
        {
            HostShip.AskPerformFreeAction(
                freeActions: new()
                {
                    new BoostAction() { HostShip = HostShip, IsRealAction = false },
                    new BarrelRollAction() { HostShip = HostShip, IsRealAction = false }
                },
                callback: Triggers.FinishTrigger,
                descriptionShort: HostShip.PilotInfo.PilotName,
                descriptionLong: $"{Name}: You may boost or barrel roll before revealing your dial (this is not an action).",
                imageHolder: HostShip
            );
        }
    }
}
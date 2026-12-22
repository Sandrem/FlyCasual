using Abilities.SecondEdition;
using Content;
using SubPhases;
using System;
using Tokens;
using Upgrade;

namespace Ship.SecondEdition.OmicronClassAttackShuttle
{
    public class Tech : OmicronClassAttackShuttle
    {
        public Tech() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Tech",
                pilotTitle: "CT-9902",
                faction: Faction.Republic,
                initiative: 4,
                cost: 15,
                loadoutValue: 16,
                isLimited: true,
                charges: 2,
                regensCharges: 1,
                abilityType: typeof(TechAbility),
                tags: new()
                {
                    Tags.Clone,
                    Tags.BadBatch
                },
                extraUpgradeIcons: new()
                {
                    UpgradeType.Crew,
                    UpgradeType.Crew,
                    UpgradeType.Gunner,
                    UpgradeType.Modification,
                    UpgradeType.Title
                },
                legality: new() { Legality.XWA }
            );

            PilotNameCanonical = "tech-specialoperatives-galacticrepublic";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class TechAbility : GenericAbility
    {
        // At the start of the End Phase, if you have no shields, you may spend 2[charge]. if you do, gain 1 strain token and recover 1 shield.
        public override void ActivateAbility()
        {
            Phases.Events.OnEndPhaseStart_Triggers += RegisterTechAbility;
        }

        public override void DeactivateAbility()
        {
            Phases.Events.OnEndPhaseStart_Triggers -= RegisterTechAbility;
        }

        private void RegisterTechAbility()
        {
            if (HostShip.State.ShieldsCurrent == 0 && HostShip.State.Charges >= 2)
            {
                RegisterAbilityTrigger(TriggerTypes.OnEndPhaseStart, AskRecoverShield);
            }
        }

        private void AskRecoverShield(object sender, EventArgs e)
        {
            if (alwaysUseAbility)
            {
                RecoverShield(Triggers.FinishTrigger);
            }
            else
            {
                AskToUseAbility(
                    descriptionShort: HostShip.PilotInfo.PilotName,
                    descriptionLong: "Would you like to spend 2 charges and gain 1 strain to recover 1 shield?",
                    useByDefault: AlwaysUseByDefault,
                    useAbility: RecoverShield,
                    showAlwaysUseOption: true,
                    imageHolder: HostShip,
                    requiredPlayer: HostShip.Owner.PlayerNo
                );
            }
        }

        private void RecoverShield(object sender, EventArgs e)
        {
            RecoverShield(DecisionSubPhase.ConfirmDecision);
        }

        private void RecoverShield(Action callback)
        {
            if (HostShip.TryRegenShields())
            {
                HostShip.SpendCharges(2);
                HostShip.Tokens.AssignToken(new StrainToken(HostShip), callback);
            }
            else
            {
                callback();
            }
        }
    }
}

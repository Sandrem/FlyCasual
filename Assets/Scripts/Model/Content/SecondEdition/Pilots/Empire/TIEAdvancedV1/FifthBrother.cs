using Content;
using SubPhases;
using System;
using System.Collections.Generic;
using Upgrade;

namespace Ship
{
    namespace SecondEdition.TIEAdvancedV1
    {
        public class FifthBrother : TIEAdvancedV1
        {
            public FifthBrother() : base()
            {
                PilotInfo = new PilotCardInfo25
                (
                    "Fifth Brother",
                    "Ruthless Brute",
                    Faction.Imperial,
                    4,
                    4,
                    7,
                    isLimited: true,
                    abilityType: typeof(Abilities.SecondEdition.FifthBrotherPilotAbility),
                    force: 2,
                    extraUpgradeIcons: new List<UpgradeType>()
                    {
                        UpgradeType.ForcePower,
                        UpgradeType.Talent,
                        UpgradeType.Sensor,
                        UpgradeType.Missile
                    },
                    tags: new List<Tags>
                    {
                        Tags.DarkSide,
                        Tags.Tie
                    },
                    legality: new List<Legality> { Legality.StandardLegal, Legality.ExtendedLegal }
                );
            }
        }

        public class FifthBrotherXWA : FifthBrother
        {
            public FifthBrotherXWA() : base()
            {
                (PilotInfo as PilotCardInfo25).Cost = 11;
                (PilotInfo as PilotCardInfo25).LoadoutValue = 14;
                (PilotInfo as PilotCardInfo25).ExtraUpgrades = new List<UpgradeType>
                {
                    UpgradeType.ForcePower,
                    UpgradeType.Sensor,
                    UpgradeType.Modification,
                    UpgradeType.Missile
                };
                (PilotInfo as PilotCardInfo25).LegalityInfo = new List<Legality> { Legality.XWA };
            }
        }
    }
}

namespace Abilities.SecondEdition
{
    // While you perform an attack, after the Neutralize Results step, if the attack hit,
    // you may spend 2 force to add 1 crit result.

    public class FifthBrotherPilotAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnShotHitAsAttacker += RegisterFifthBrotherPilotAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnShotHitAsAttacker -= RegisterFifthBrotherPilotAbility;
        }

        protected virtual void RegisterFifthBrotherPilotAbility()
        {
            if (HostShip.State.Force >= 2)
            {
                Phases.CurrentSubPhase.Pause();
                RegisterAbilityTrigger(TriggerTypes.OnShotHit, PromptToAddCrit);
            }
        }

        private void PromptToAddCrit(object sender, EventArgs e)
        {
            DecisionSubPhase decisionSubPhase = (DecisionSubPhase)Phases.StartTemporarySubPhaseNew(
                Name,
                typeof(DecisionSubPhase),
                Triggers.FinishTrigger);

            decisionSubPhase.DescriptionShort = HostShip.PilotInfo.PilotName;
            decisionSubPhase.DescriptionLong = "Would you like to spend 2 Force to add 1 critical result?";
            decisionSubPhase.ImageSource = HostShip;

            decisionSubPhase.AddDecision("Yes", AddCriticalResult);
            decisionSubPhase.AddDecision("No", delegate { DecisionSubPhase.ConfirmDecision(); });

            decisionSubPhase.RequiredPlayer = HostShip.Owner.PlayerNo;
            decisionSubPhase.ShowSkipButton = true;

            decisionSubPhase.DefaultDecisionName = "Yes";

            decisionSubPhase.Start();
        }

        private void AddCriticalResult(object sender, EventArgs e)
        {
            DecisionSubPhase.ConfirmDecisionNoCallback();

            Combat.DiceRollAttack.AddDice(DieSide.Crit);

            Messages.ShowInfoToHuman(HostShip.PilotInfo.PilotName + ": Critical hit result was added");

            HostShip.State.SpendForce(
                2,
                delegate
                {
                    Triggers.FinishTrigger();
                    Phases.CurrentSubPhase.Resume();
                }
            );
        }
    }
}
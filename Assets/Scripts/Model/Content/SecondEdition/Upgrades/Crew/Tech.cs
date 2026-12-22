using Abilities.SecondEdition;
using ActionsList;
using Content;
using SubPhases;
using System;
using System.Linq;
using Tokens;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class Tech : GenericUpgrade
    {
        public Tech() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Tech",
                type: UpgradeType.Crew,
                cost: 7,
                restriction: new EchoCrewUpgradeRestriction(), // Republic or squad including Bad Batch
                isLimited: true,
                abilityType: typeof(TechCrewAbility),
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "tech-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    // After you perform a [Reinforce] action, you may gain 1 deplete token to repair a faceup damage card.
    // If you do, and that card has the Ship trait, repair that card again.
    public class TechCrewAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnActionIsPerformed += RegisterAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnActionIsPerformed -= RegisterAbility;
        }

        private void RegisterAbility(GenericAction action)
        {
            if (action is ReinforceAction && HostShip.Damage.HasFaceupCards)
            {
                RegisterAbilityTrigger(TriggerTypes.OnActionIsPerformed, AskToRepair);
            }
        }

        private void AskToRepair(object sender, EventArgs e)
        {
            if (!HostShip.Damage.HasFaceupCards)
            {
                Triggers.FinishTrigger();
                return;
            }

            TechCrewDecisionSubphase subphase = Phases.StartTemporarySubPhaseNew<TechCrewDecisionSubphase>(
                HostUpgrade.UpgradeInfo.Name,
                Triggers.FinishTrigger
            );

            subphase.DecisionOwner = HostShip.Owner;
            subphase.DescriptionShort = HostUpgrade.UpgradeInfo.Name;
            subphase.DescriptionLong = "You may gain 1 deplete token to repair a faceup damage card. A card with the Ship trait is repaired twice.";
            subphase.ImageSource = HostUpgrade;
            subphase.ShowSkipButton = true;

            // Cards with the Ship trait go first: AI uses the first option
            foreach (GenericDamageCard damageCard in HostShip.Damage.GetFaceupCrits().OrderByDescending(c => c.Type == CriticalCardType.Ship))
            {
                subphase.AddDecision(damageCard.Name, delegate { GainDepleteAndRepair(damageCard); }, damageCard.ImageUrl);
            }

            subphase.DefaultDecisionName = subphase.GetDecisions().First().Name;

            subphase.Start();
        }

        private void GainDepleteAndRepair(GenericDamageCard damageCard)
        {
            DecisionSubPhase.ConfirmDecisionNoCallback();

            HostShip.Tokens.AssignToken(typeof(DepleteToken), delegate { Repair(damageCard); });
        }

        private void Repair(GenericDamageCard damageCard)
        {
            HostShip.Damage.FlipFaceupCritFacedown(damageCard);

            if (damageCard.Type == CriticalCardType.Ship && HostShip.Damage.DamageCards.Remove(damageCard))
            {
                HostShip.CallAfterAssignedDamageIsChanged();

                Messages.ShowInfo($"{HostUpgrade.UpgradeInfo.Name}: \"{damageCard.Name}\" has the Ship trait and is repaired again");
            }

            Triggers.FinishTrigger();
        }

        private class TechCrewDecisionSubphase : DecisionSubPhase { }
    }
}
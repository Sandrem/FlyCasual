using Abilities.SecondEdition;
using ActionsList;
using Content;
using Ship;
using SubPhases;
using System;
using System.Linq;
using Tokens;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class Gonky : GenericUpgrade
    {
        public Gonky() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Gonky",
                type: UpgradeType.Crew,
                cost: 8,
                isLimited: true,
                abilityType: typeof(GonkyAbility),
                restriction: new GonkyUpgradeRestriction(),
                charges: 2,
                regensCharges: true,
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "gonky";
        }
    }
}

namespace Upgrade
{
    public class GonkyUpgradeRestriction : UpgradeCardRestriction
    {
        public override bool IsAllowedForShip(GenericShip ship)
        {
            return Global.SquadBuilder.CurrentSquad.Ships.Any(sl => (sl.Instance.PilotInfo as PilotCardInfo25).Tags.Contains(Tags.BadBatch));
        }
    }
}

namespace Abilities.SecondEdition
{
    public class GonkyAbility : GenericAbility
    {
        // After you perform a [Reinforce] action, if you have no shields, you may spend 2[charges] and gain 1 strain token to recover 1 shield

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
            if (action is ReinforceAction && HostShip.State.ShieldsCurrent == 0 && HostUpgrade.State.Charges >= 2)
            {
                RegisterAbilityTrigger(TriggerTypes.OnActionIsPerformed, AskRecoverShield);
            }
        }

        private void AskRecoverShield(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostUpgrade.UpgradeInfo.Name,
                descriptionLong: "Spend 2 charges and gain 1 strain token to recover 1 shield?",
                useByDefault: AlwaysUseByDefault,
                imageHolder: HostUpgrade,
                useAbility: PayCostAndGainShield
            );
        }

        private void PayCostAndGainShield(object sender, EventArgs e)
        {
            if (HostUpgrade.State.Charges < 2)
            {
                Messages.ShowErrorToHuman($"{HostUpgrade.UpgradeInfo.Name}: Not enough charges to use ability.");
                DecisionSubPhase.ConfirmDecision();
                return;
            }

            if (HostShip.TryRegenShields())
            {
                HostUpgrade.State.SpendCharges(2);
                HostShip.Tokens.AssignToken(new StrainToken(HostShip), DecisionSubPhase.ConfirmDecision);
            }
            else
            {
                Messages.ShowErrorToHuman($"{HostUpgrade.UpgradeInfo.Name}: No shields to recover.");
                DecisionSubPhase.ConfirmDecision();
                return;
            }
        }
    }
}
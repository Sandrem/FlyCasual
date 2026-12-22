using Abilities.SecondEdition;
using Content;
using Ship;
using SubPhases;
using System;
using System.Linq;
using Tokens;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class Omega : GenericUpgrade
    {
        public Omega() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Omega",
                type: UpgradeType.Crew,
                cost: 5,
                restriction: new GonkyUpgradeRestriction(), // Squad including Bad Batch
                isLimited: true,
                charges: 2,
                abilityType: typeof(OmegaCrewAbility),
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "omega-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    // After you activate, you may spend 2[charges] to remove 1 non-lock red token.
    // At the end of the End Phase, you may transfer 1 non-lock red token from a friendly ship at range 1-2 to you.
    // If you do, recover 1[charge].
    public class OmegaCrewAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnMovementActivationFinish += CheckRemoveToken;
            Phases.Events.OnRoundEnd += CheckTransferToken;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnMovementActivationFinish -= CheckRemoveToken;
            Phases.Events.OnRoundEnd -= CheckTransferToken;
        }

        private void CheckRemoveToken(GenericShip ship)
        {
            if (HostUpgrade.State.Charges >= 2 && HostShip.Tokens.GetNonLockRedTokens().Count > 0)
            {
                RegisterAbilityTrigger(TriggerTypes.OnMovementActivationFinish, AskRemoveToken);
            }
        }

        private void AskRemoveToken(object sender, EventArgs e)
        {
            AskSelectRedToken(
                HostShip,
                "You may spend 2 charges to remove 1 non-lock red token",
                RemoveToken
            );
        }

        private void RemoveToken(GenericToken token)
        {
            HostUpgrade.State.SpendCharges(2);
            HostShip.Tokens.RemoveToken(token, Triggers.FinishTrigger);
        }

        private void CheckTransferToken()
        {
            if (TargetsForAbilityExist(FilterTargets))
            {
                RegisterAbilityTrigger(TriggerTypes.OnRoundEnd, AskSelectShip);
            }
        }

        private void AskSelectShip(object sender, EventArgs e)
        {
            SelectTargetForAbility(
                selectTargetAction: ShipIsSelected,
                filterTargets: FilterTargets,
                getAiPriority: GetAiPriority,
                subphaseOwnerPlayerNo: HostShip.Owner.PlayerNo,
                name: HostUpgrade.UpgradeInfo.Name,
                description: "Choose a friendly ship to transfer 1 non-lock red token from it to you and recover 1 charge",
                imageSource: HostUpgrade
            );
        }

        private bool FilterTargets(GenericShip ship)
        {
            return Tools.IsAnotherFriendly(HostShip, ship)
                && ship.Tokens.GetNonLockRedTokens().Count > 0
                && FilterTargetsByRange(ship, 1, 2);
        }

        private int GetAiPriority(GenericShip ship)
        {
            // AI uses this ability only to recover a charge, and only if it has no red tokens itself
            bool isUseful = HostUpgrade.State.Charges < HostUpgrade.State.MaxCharges
                && HostShip.Tokens.GetNonLockRedTokens().Count == 0;

            return isUseful ? ship.Tokens.GetNonLockRedTokens().Count : 0;
        }

        private void ShipIsSelected()
        {
            SelectShipSubPhase.FinishSelectionNoCallback();

            AskSelectRedToken(
                TargetShip,
                $"Choose a red token to transfer from {TargetShip.PilotInfo.PilotName} to {HostShip.PilotInfo.PilotName}",
                TransferToken
            );
        }

        private void TransferToken(GenericToken token)
        {
            HostUpgrade.State.RestoreCharge();
            ActionsHolder.ReassignToken(token, TargetShip, HostShip, Triggers.FinishTrigger);
        }

        private void AskSelectRedToken(GenericShip ship, string description, Action<GenericToken> useToken)
        {
            if (ship.Tokens.GetNonLockRedTokens().Count == 0)
            {
                Triggers.FinishTrigger();
                return;
            }

            OmegaDecisionSubphase subphase = Phases.StartTemporarySubPhaseNew<OmegaDecisionSubphase>(
                HostUpgrade.UpgradeInfo.Name,
                Triggers.FinishTrigger
            );

            subphase.DecisionOwner = HostShip.Owner;
            subphase.DescriptionShort = HostUpgrade.UpgradeInfo.Name;
            subphase.DescriptionLong = description;
            subphase.ImageSource = HostUpgrade;
            subphase.ShowSkipButton = true;

            foreach (GenericToken token in ship.Tokens.GetNonLockRedTokens().Distinct(new TokenComparer()))
            {
                subphase.AddDecision(token.Name, delegate
                {
                    DecisionSubPhase.ConfirmDecisionNoCallback();
                    useToken(token);
                });
            }

            subphase.DefaultDecisionName = subphase.GetDecisions().First().Name;

            subphase.Start();
        }

        private class OmegaDecisionSubphase : DecisionSubPhase { }
    }
}

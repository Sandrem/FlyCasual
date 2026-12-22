using Abilities.SecondEdition;
using Content;
using Movement;
using Ship;
using SubPhases;
using System;
using System.Collections.Generic;
using System.Linq;
using Tokens;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class RuneHaako : GenericUpgrade
    {
        public RuneHaako() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Rune Haako",
                type: UpgradeType.Crew,
                cost: 2,
                restriction: new FactionRestriction(Faction.Separatists),
                isLimited: true,
                abilityType: typeof(RuneHaakoCrewAbility),
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "runehaako-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    // Before you engage, if your revealed maneuver is white or red, you may choose a friendly ship inside your firing arc
    // and transfer any number of their green tokens to you. For each green token transferred, that ship may remove 1 non-lock red token.
    public class RuneHaakoCrewAbility : GenericAbility
    {
        private int RedTokensToRemove;

        public override void ActivateAbility()
        {
            HostShip.OnCombatActivation += CheckAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnCombatActivation -= CheckAbility;
        }

        private void CheckAbility(GenericShip ship)
        {
            if (HostShip.RevealedManeuver != null
                && HostShip.RevealedManeuver.ColorComplexity is MovementComplexity.Normal or MovementComplexity.Complex
                && TargetsForAbilityExist(FilterTargets))
            {
                RegisterAbilityTrigger(TriggerTypes.OnCombatActivation, AskSelectShip);
            }
        }

        private void AskSelectShip(object sender, EventArgs e)
        {
            RedTokensToRemove = 0;

            SelectTargetForAbility(
                selectTargetAction: ShipIsSelected,
                filterTargets: FilterTargets,
                getAiPriority: GetAiPriority,
                subphaseOwnerPlayerNo: HostShip.Owner.PlayerNo,
                name: HostUpgrade.UpgradeInfo.Name,
                description: "Choose a friendly ship to transfer any number of its green tokens to you. It may remove 1 non-lock red token for each.",
                imageSource: HostUpgrade
            );
        }

        private bool FilterTargets(GenericShip ship)
        {
            return Tools.IsAnotherFriendly(HostShip, ship)
                && ship.Tokens.HasGreenTokens
                && FilterTargetsByRangeInArc(ship, 0, 3);
        }

        private int GetAiPriority(GenericShip ship)
        {
            // AI uses this ability only if the other ship gets rid of red tokens
            return ship.Tokens.GetNonLockRedTokens().Count;
        }

        private void ShipIsSelected()
        {
            SelectShipSubPhase.FinishSelectionNoCallback();
            AskTransferGreenToken();
        }

        private void AskTransferGreenToken()
        {
            AskSelectToken(
                tokens: TargetShip.Tokens.GetTokensByColor(TokenColors.Green),
                description: $"Choose a green token to transfer from {TargetShip.PilotInfo.PilotName} to {HostShip.PilotInfo.PilotName}. Skip when done.",
                useToken: TransferGreenToken,
                whenDone: AskRemoveRedToken
            );
        }

        private void TransferGreenToken(GenericToken token)
        {
            RedTokensToRemove++;
            ActionsHolder.ReassignToken(token, TargetShip, HostShip, AskTransferGreenToken);
        }

        private void AskRemoveRedToken()
        {
            if (RedTokensToRemove == 0)
            {
                Triggers.FinishTrigger();
                return;
            }

            AskSelectToken(
                tokens: TargetShip.Tokens.GetNonLockRedTokens(),
                description: $"Choose a red token to remove from {TargetShip.PilotInfo.PilotName} (up to {RedTokensToRemove}). Skip when done.",
                useToken: RemoveRedToken,
                whenDone: Triggers.FinishTrigger
            );
        }

        private void RemoveRedToken(GenericToken token)
        {
            RedTokensToRemove--;
            TargetShip.Tokens.RemoveToken(token, AskRemoveRedToken);
        }

        private void AskSelectToken(List<GenericToken> tokens, string description, Action<GenericToken> useToken, Action whenDone)
        {
            if (tokens.Count == 0)
            {
                whenDone();
                return;
            }

            RuneHaakoDecisionSubphase subphase = Phases.StartTemporarySubPhaseNew<RuneHaakoDecisionSubphase>(
                HostUpgrade.UpgradeInfo.Name,
                whenDone // Is called only if skipped
            );

            subphase.DecisionOwner = HostShip.Owner;
            subphase.DescriptionShort = HostUpgrade.UpgradeInfo.Name;
            subphase.DescriptionLong = description;
            subphase.ImageSource = HostUpgrade;
            subphase.ShowSkipButton = true;

            foreach (GenericToken token in tokens.Distinct(new TokenComparer()))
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

        private class RuneHaakoDecisionSubphase : DecisionSubPhase { }
    }
}

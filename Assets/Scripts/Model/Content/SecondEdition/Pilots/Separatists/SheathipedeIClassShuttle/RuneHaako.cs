using Abilities.SecondEdition;
using Actions;
using ActionsList;
using Content;
using Ship;
using SubPhases;
using System;
using System.Collections.Generic;
using System.Linq;
using Tokens;
using Upgrade;

namespace Ship.SecondEdition.SheathipedeIClassShuttle
{
    public class RuneHaako : SheathipedeIClassShuttle
    {
        public RuneHaako() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Rune Haako",
                pilotTitle: "Settlement Officer",
                faction: Faction.Separatists,
                initiative: 1,
                cost: 9,
                loadoutValue: 9,
                isLimited: true,
                abilityType: typeof(RuneHaakoAbility),
                extraUpgradeIcons: new()
                {
                    UpgradeType.Crew,
                    UpgradeType.TacticalRelay,
                    UpgradeType.Modification,
                    UpgradeType.Title
                },
                legality: new() { Legality.XWA }
            );

            PilotNameCanonical = "runehaako-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    /// <summary>
    /// At the start of the Engagement Phase, you may choose an enemy ship at range 1-2 in your firing arc.
    /// That ship may transfer all its green tokens to you. If you do not gain any green tokens this way, you may coordinate.
    /// </summary>
    public class RuneHaakoAbility : GenericAbility
    {
        private bool gainedGreenToken;

        public override void ActivateAbility()
        {
            Phases.Events.OnCombatPhaseStart_Triggers += CheckAbility;
        }

        public override void DeactivateAbility()
        {
            Phases.Events.OnCombatPhaseStart_Triggers -= CheckAbility;
        }

        private void CheckAbility()
        {
            if (TargetsForAbilityExist(FilterTargets))
            {
                RegisterAbilityTrigger(TriggerTypes.OnCombatPhaseStart, AskSelectEnemy);
            }
        }

        private void AskSelectEnemy(object sender, EventArgs e)
        {
            gainedGreenToken = false;

            SelectTargetForAbility(
                selectTargetAction: EnemyIsSelected,
                filterTargets: FilterTargets,
                getAiPriority: GetAiPriority,
                subphaseOwnerPlayerNo: HostShip.Owner.PlayerNo,
                name: HostShip.PilotInfo.PilotName,
                description: "Choose an enemy ship. It may transfer all its green tokens to you. If you do not gain any tokens this way, you may coordinate.",
                imageSource: HostShip
            );
        }

        private bool FilterTargets(GenericShip ship)
        {
            return FilterByTargetType(ship, TargetTypes.Enemy) && FilterTargetsByRangeInArc(ship, 1, 2);
        }

        private int GetAiPriority(GenericShip ship)
        {
            // Any choice leads to either tokens or a coordinate
            return 1 + ship.Tokens.CountTokensByColor(TokenColors.Green);
        }

        private void EnemyIsSelected()
        {
            SelectShipSubPhase.FinishSelectionNoCallback();

            if (TargetShip.Tokens.HasGreenTokens)
            {
                AskToUseAbility(
                    descriptionShort: HostShip.PilotInfo.PilotName,
                    descriptionLong: $"Transfer all green tokens from {TargetShip.PilotInfo.PilotName} to {HostShip.PilotInfo.PilotName}? If you do not, {HostShip.PilotInfo.PilotName} may coordinate.",
                    useByDefault: NeverUseByDefault,
                    useAbility: TransferAllGreenTokens,
                    dontUseAbility: DeclineTransfer,
                    imageHolder: HostShip,
                    showSkipButton: false,
                    requiredPlayer: TargetShip.Owner.PlayerNo
                );
            }
            else
            {
                Coordinate();
            }
        }

        private void TransferAllGreenTokens(object sender, EventArgs e)
        {
            DecisionSubPhase.ConfirmDecisionNoCallback();

            HostShip.OnTokenIsAssigned += CheckGainedToken;
            TransferTokensRecursive(TargetShip.Tokens.GetTokensByColor(TokenColors.Green));
        }

        private void CheckGainedToken(GenericShip ship, GenericToken token)
        {
            if (token.TokenColor == TokenColors.Green) gainedGreenToken = true;
        }

        private void TransferTokensRecursive(List<GenericToken> tokens)
        {
            if (tokens.Count > 0)
            {
                GenericToken token = tokens.First();
                tokens.Remove(token);

                ActionsHolder.ReassignToken(token, TargetShip, HostShip, delegate { TransferTokensRecursive(tokens); });
            }
            else
            {
                HostShip.OnTokenIsAssigned -= CheckGainedToken;

                if (gainedGreenToken)
                {
                    Messages.ShowInfo($"{HostShip.PilotInfo.PilotName}: Green tokens are transferred from {TargetShip.PilotInfo.PilotName}");
                    Triggers.FinishTrigger();
                }
                else
                {
                    Coordinate();
                }
            }
        }

        private void DeclineTransfer(object sender, EventArgs e)
        {
            DecisionSubPhase.ConfirmDecisionNoCallback();
            Coordinate();
        }

        private void Coordinate()
        {
            Selection.ChangeActiveShip(HostShip);

            CoordinateActionData coordinateData = HostShip.CallCheckCoordinateModeModification();
            if (!TargetsForAbilityExist(s => s != HostShip && coordinateData.Filter(s)))
            {
                Messages.ShowInfo($"{HostShip.PilotInfo.PilotName}: No ships can be coordinated");
                Triggers.FinishTrigger();
                return;
            }

            // "You may coordinate" is an effect, not an action
            HostShip.AskPerformFreeAction(
                new RuneHaakoCoordinateAction() { IsRealAction = false, CanBePerformedWhileStressed = true },
                Triggers.FinishTrigger,
                descriptionShort: HostShip.PilotInfo.PilotName,
                descriptionLong: "You may coordinate",
                imageHolder: HostShip
            );
        }

        private class RuneHaakoCoordinateAction : CoordinateAction { }
    }
}

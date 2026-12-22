using Abilities.SecondEdition;
using Content;
using Ship;
using SubPhases;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Tokens;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class Echo : GenericUpgrade
    {
        public Echo() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Echo",
                type: UpgradeType.Crew,
                cost: 6,
                restriction: new EchoCrewUpgradeRestriction(),
                isLimited: true,
                charges: 2,
                regensCharges: true,
                abilityType: typeof(EchoCrewAbility),
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "echo-specialoperatives";
        }
    }
}

namespace Upgrade
{
    public class EchoCrewUpgradeRestriction : UpgradeCardRestriction
    {
        public override bool IsAllowedForShip(GenericShip ship)
        {
            return ship.PilotInfo.Faction == Faction.Republic || Global.SquadBuilder.CurrentSquad.Ships.Any(sl => (sl.Instance.PilotInfo as PilotCardInfo25).Tags.Contains(Tags.BadBatch));
        }
    }
}

namespace Abilities.SecondEdition
{
    // During the System Phase, you may spend 2[charges].
    // At the start of the Engagement Phase, if all your [charges] are inactive,
    // you may gain 1 strain token to jam an enemy ship at range 1 of you, or an enemy ship at range 1-3 of you that you have locked.
    public class EchoCrewAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnCheckSystemsAbilityActivation += CheckCharges;
            HostShip.OnSystemsAbilityActivation += RegisterSystemPhaseAbility;
            Phases.Events.OnCombatPhaseStart_Triggers += RegisterEngagementPhaseAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnCheckSystemsAbilityActivation -= CheckCharges;
            HostShip.OnSystemsAbilityActivation -= RegisterSystemPhaseAbility;
            Phases.Events.OnCombatPhaseStart_Triggers -= RegisterEngagementPhaseAbility;
        }

        private void RegisterEngagementPhaseAbility()
        {
            if (HostUpgrade.State.Charges == 0 && SelectableShips().Count() > 0)
            {
                RegisterAbilityTrigger(TriggerTypes.OnCombatPhaseStart, AskJamEnemy);
            }
        }

        private void AskJamEnemy(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostUpgrade.UpgradeInfo.Name,
                descriptionLong: "Gain 1 strain token to jam an enemy ship at range 1, or an enemy ship at range 1-3 that you have locked?",
                useByDefault: GetAiUseCase,
                useAbility: SelectEnemyToJam,
                requiredPlayer: HostShip.Owner.PlayerNo
            );
        }

        private bool isEnemyJammed;

        private void SelectEnemyToJam(object sender, EventArgs e)
        {
            isEnemyJammed = false;

            SelectTargetForAbility(
                selectTargetAction: JamEnemy,
                filterTargets: AllowableTargets,
                getAiPriority: GetAiPriority,
                subphaseOwnerPlayerNo: HostShip.Owner.PlayerNo,
                name: HostUpgrade.UpgradeInfo.Name,
                description: "Select ship to jam.",
                imageSource: HostUpgrade,
                callback: FinishJam
            );
        }

        private bool GetAiUseCase()
        {
            return SelectableShips().Any(s => GetAiPriority(s) > 0);
        }

        private int GetAiPriority(GenericShip ship)
        {
            return (4 - HostShip.GetRangeToShip(ship)) * ship.PilotInfo.Initiative * (ship.Tokens.CountTokensByColor(TokenColors.Green) + ship.Tokens.CountTokensByColor(TokenColors.Blue));
        }

        private void JamEnemy()
        {
            isEnemyJammed = true;
            TargetShip.Tokens.AssignToken(new JamToken(TargetShip, HostShip.Owner), SelectShipSubPhase.FinishSelection);
        }

        private bool AllowableTargets(GenericShip ship)
        {
            return IsValidTarget(ship);
        }

        private void FinishJam()
        {
            if (isEnemyJammed)
            {
                HostShip.Tokens.AssignToken(new StrainToken(HostShip), DecisionSubPhase.ConfirmDecision);
            }
            else
            {
                DecisionSubPhase.ConfirmDecision();
            }
        }

        private void CheckCharges(GenericShip ship, ref bool isAvailable)
        {
            if (HostUpgrade.State.Charges >= 2) isAvailable = true;
        }

        private void RegisterSystemPhaseAbility(GenericShip ship)
        {
            if (HostUpgrade.State.Charges >= 2) RegisterAbilityTrigger(TriggerTypes.OnSystemsAbilityActivation, AskSpendCharges);
        }

        private void AskSpendCharges(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostUpgrade.UpgradeInfo.Name,
                descriptionLong: "Spend charges?",
                useByDefault: AlwaysUseByDefault,
                useAbility: SpendCharges,
                requiredPlayer: HostShip.Owner.PlayerNo
            );
        }

        private void SpendCharges(object sender, EventArgs e)
        {
            HostUpgrade.State.SpendCharges(2);
            DecisionSubPhase.ConfirmDecision();
        }

        private List<GenericShip> SelectableShips()
        {
            return HostShip.Owner.AnotherPlayer.Ships.Values.Where(s => IsValidTarget(s)).ToList();
        }

        private bool IsValidTarget(GenericShip ship)
        {
            return HostShip.GetRangeToShip(ship) == 1
                || (HostShip.GetRangeToShip(ship) is >= 1 and <= 3 && HostShip.Tokens.GetTokens<BlueTargetLockToken>('*').Any(t => t.OtherTargetLockTokenOwner == ship));
        }
    }
}
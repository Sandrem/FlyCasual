using Abilities.SecondEdition;
using ActionsList;
using Content;
using Ship;
using SubPhases;
using System;
using Upgrade;

namespace Ship.SecondEdition.OmicronClassAttackShuttle
{
    public class Hunter : OmicronClassAttackShuttle
    {
        public Hunter() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Hunter",
                pilotTitle: "CT-9901",
                faction: Faction.Republic,
                initiative: 3,
                cost: 14,
                loadoutValue: 16,
                isLimited: true,
                abilityType: typeof(HunterAbility),
                charges: 3,
                regensCharges: 1,
                extraUpgradeIcons: new()
                {
                    UpgradeType.Crew,
                    UpgradeType.Crew,
                    UpgradeType.Gunner,
                    UpgradeType.Modification,
                    UpgradeType.Title
                },
                tags: new()
                {
                    Tags.Clone,
                    Tags.BadBatch
                },
                legality: new() { Legality.XWA }
            );

            PilotNameCanonical = "hunter-specialoperatives-galacticrepublic";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class HunterAbility : GenericAbility
    {
        // After you fully execute a maneuver, you may spend 3[charges]. If you do, you may perform a [boost] action.
        // While you have at least 1 inactive[charge], you may ignore range restrictions while acquiring locks.

        int maxLockRange = 0;

        public override void ActivateAbility()
        {
            HostShip.OnMovementFinishSuccessfully += RegisterAskBoostAction;
            HostShip.BeforeActionIsPerformed += IncreaseTargetLockRange;
            HostShip.OnActionIsPerformed += ResetTargetLockRange;
            HostShip.OnActionIsReallyFailed += ResetTargetLockRange;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnMovementFinishSuccessfully -= RegisterAskBoostAction;
            HostShip.BeforeActionIsPerformed -= IncreaseTargetLockRange;
            HostShip.OnActionIsPerformed -= ResetTargetLockRange;
            HostShip.OnActionIsReallyFailed -= ResetTargetLockRange;
        }

        private void RegisterAskBoostAction(GenericShip ship)
        {
            if (HostShip.State.Charges >= 3 && HostShip.CanPerformFreeAction(new BoostAction()))
            {
                RegisterAbilityTrigger(TriggerTypes.OnMovementFinish, AskPerformBoost);
            }
        }

        private void AskPerformBoost(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostShip.PilotInfo.PilotName,
                useByDefault: NeverUseByDefault,
                useAbility: PerformBoost,
                descriptionLong: "Spend 3 charges to perform a Boost action?",
                imageHolder: HostShip,
                requiredPlayer: HostShip.Owner.PlayerNo
            );
        }

        private void PerformBoost(object sender, EventArgs e)
        {
            HostShip.SpendCharges(3);

            HostShip.AskPerformFreeAction(
                freeAction: new BoostAction(),
                callback: DecisionSubPhase.ConfirmDecision,
                descriptionShort: HostShip.PilotInfo.PilotName,
                imageHolder: HostShip
            );
        }

        private void IncreaseTargetLockRange(GenericAction action, ref bool canPerform)
        {
            if (action is TargetLockAction && HostShip.State.Charges < HostShip.State.MaxCharges)
            {
                maxLockRange = HostShip.TargetLockMaxRange;
                HostShip.SetTargetLockRange(HostShip.TargetLockMinRange, int.MaxValue);
            }
        }

        private void ResetTargetLockRange(GenericAction action)
        {
            if (maxLockRange > 0)
            {
                HostShip.SetTargetLockRange(HostShip.TargetLockMinRange, maxLockRange);
                maxLockRange = 0;
            }
        }
    }
}
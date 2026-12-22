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
    public class HunterCrew : GenericUpgrade
    {
        public HunterCrew() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Hunter",
                type: UpgradeType.Crew,
                cost: 5,
                isLimited: true,
                abilityType: typeof(HunterCrewAbility),
                restriction: new HunterCrewRestriction(),
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "hunter-specialoperatives";
        }
    }
}

namespace Upgrade
{
    public class HunterCrewRestriction : UpgradeCardRestriction
    {
        public override bool IsAllowedForShip(GenericShip ship)
        {
            return ship.PilotInfo.Faction == Faction.Republic || Global.SquadBuilder.CurrentSquad.Ships.Any(sl => (sl.Instance.PilotInfo as PilotCardInfo25).Tags.Contains(Tags.BadBatch));
        }
    }
}

namespace Abilities.SecondEdition
{
    public class HunterCrewAbility : GenericAbility
    {
        // While you perform a [lock] action, you may gain 1 strain token to ignore range restrictions

        int originalMaxLockRange = 0;

        public override void ActivateAbility()
        {
            HostShip.BeforeActionIsPerformed += RegisterAskUseAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.BeforeActionIsPerformed -= RegisterAskUseAbility;
        }

        private void RegisterAskUseAbility(GenericAction action, ref bool isAllowed)
        {
            if (action is TargetLockAction)
                RegisterAbilityTrigger(TriggerTypes.BeforeActionIsPerformed, AskUseAbility);
        }

        private void AskUseAbility(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostUpgrade.UpgradeInfo.Name,
                descriptionLong: "Gain 1 strain to ignore range restrictions?",
                useAbility: UseAbility,
                useByDefault: AiCheckUse,
                imageHolder: HostUpgrade,
                requiredPlayer: HostShip.Owner.PlayerNo
            );
        }

        private bool AiCheckUse()
        {
            return !HostShip.Owner.AnotherPlayer.Ships.Values.Any(s => HostShip.GetRangeToShip(s) <= 3);
        }

        private void UseAbility(object sender, EventArgs e)
        {
            HostShip.OnActionIsPerformed += Cleanup;
            HostShip.OnActionIsReallyFailed += Cleanup;

            originalMaxLockRange = HostShip.TargetLockMaxRange;
            HostShip.SetTargetLockRange(HostShip.TargetLockMinRange, int.MaxValue);
            HostShip.Tokens.AssignToken(new StrainToken(HostShip), DecisionSubPhase.ConfirmDecision);
        }

        private void Cleanup(GenericAction action)
        {
            HostShip.OnActionIsPerformed -= Cleanup;
            HostShip.OnActionIsReallyFailed -= Cleanup;

            HostShip.SetTargetLockRange(HostShip.TargetLockMinRange, originalMaxLockRange);
            originalMaxLockRange = 0;
        }
    }
}

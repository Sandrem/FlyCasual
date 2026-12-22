using System.Collections.Generic;
using Abilities.SecondEdition;
using ActionsList;
using Content;
using Ship;
using SubPhases;
using System;
using System.Linq;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class AdmiralTrench : GenericUpgrade
    {
        public AdmiralTrench() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Admiral Trench",
                types: new() { UpgradeType.Crew, UpgradeType.Crew },
                cost: 6,
                isLimited: true,
                abilityType: typeof(AdmiralTrenchAbility),
                restriction: new FactionRestriction(Faction.Separatists),
                charges: 2,
                regensCharges: true,
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "admiraltrench-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    // After a friendly ship at range 0-2 defends, if the attacker was not in the defender's firing arc, you may spend 1[charge].
    // If you do, that friendly ship may perform a [roll] or [boost] action on its action bar.

    public class AdmiralTrenchAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            GenericShip.OnAttackFinishGlobal += RegisterFriendlyFreeAction;
        }

        public override void DeactivateAbility()
        {
            GenericShip.OnAttackFinishGlobal -= RegisterFriendlyFreeAction;
        }

        private void RegisterFriendlyFreeAction(GenericShip attacker)
        {
            if (Tools.IsSameTeam(HostShip, Combat.Defender)
                && !Combat.Defender.IsDestroyed
                && HostShip.GetRangeToShip(Combat.Defender) <= 2
                && !Combat.Defender.GetAllWeapons().Any(w => w.WeaponType == WeaponTypes.PrimaryWeapon && w.IsShotAvailable(Combat.Attacker))
                && HostUpgrade.State.Charges > 0
                && GetRepositionActions(Combat.Defender).Count > 0)
            {
                TargetShip = Combat.Defender;
                RegisterAbilityTrigger(TriggerTypes.OnAttackFinish, AskUseAbility);
            }
        }

        private List<GenericAction> GetRepositionActions(GenericShip ship)
        {
            return ship.ActionBar.AllActions.Where(a => a is BoostAction or BarrelRollAction).ToList();
        }

        private void AskUseAbility(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostUpgrade.UpgradeInfo.Name,
                useByDefault: NeverUseByDefault,
                useAbility: AskPerformFreeAction,
                descriptionLong: $"You may spend 1 charge to allow {TargetShip.PilotInfo.PilotName} to perform a free Barrel Roll or Boost action.",
                requiredPlayer: HostShip.Owner.PlayerNo
            );
        }

        private void AskPerformFreeAction(object sender, EventArgs e)
        {
            HostUpgrade.State.SpendCharge();

            GenericShip activeShip = Selection.ActiveShip;

            Selection.ChangeActiveShip(TargetShip);

            TargetShip.AskPerformFreeAction(
                freeActions: GetRepositionActions(TargetShip),
                callback: delegate { Selection.ChangeActiveShip(activeShip); DecisionSubPhase.ConfirmDecision(); },
                descriptionShort: HostUpgrade.UpgradeInfo.Name,
                descriptionLong: "You may perform a free Barrel Roll or Boost action from your action bar.",
                imageHolder: HostUpgrade);
        }
    }
}
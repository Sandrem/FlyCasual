using Abilities.SecondEdition;
using Content;
using MainPhases;
using Ship;
using SubPhases;
using System.Linq;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class WatTambor : GenericUpgrade
    {
        public WatTambor() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Wat Tambor",
                type: UpgradeType.Crew,
                cost: 8,
                restriction: new FactionRestriction(Faction.Separatists),
                isLimited: true,
                charges: 2,
                abilityType: typeof(WatTamborCrewAbility),
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "wattambor-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    // After a friendly Droid ship at range 1-2 is destroyed, before it is removed, you may spend 1[charge].
    // If you do, that ship may perform a bonus attack.
    public class WatTamborCrewAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            GenericShip.OnShipIsDestroyedGlobal += CheckAbility;
        }

        public override void DeactivateAbility()
        {
            GenericShip.OnShipIsDestroyedGlobal -= CheckAbility;
        }

        private void CheckAbility(GenericShip ship, bool isFled)
        {
            if (isFled
                || HostUpgrade.State.Charges == 0
                || ship.IsCannotAttackSecondTime
                || !Tools.IsFriendly(HostShip, ship)
                || !(ship.PilotInfo as PilotCardInfo25).Tags.Contains(Tags.Droid)
                || HostShip.GetRangeToShip(ship) is < 1 or > 2)
            {
                return;
            }

            if (Combat.Attacker == null)
            {
                RegisterAbilityTrigger(TriggerTypes.OnShipIsDestroyed, delegate { AskToUseWatTambor(ship); });
            }
            else if (Phases.CurrentPhase is CombatPhase)
            {
                // Attacks cannot be nested, so wait until the current one is finished.
                // Ships destroyed during the Engagement Phase are not removed before that.
                ship.OnCombatCheckExtraAttack += RegisterAfterAttack;
            }
        }

        private void RegisterAfterAttack(GenericShip ship)
        {
            ship.OnCombatCheckExtraAttack -= RegisterAfterAttack;

            RegisterAbilityTrigger(TriggerTypes.OnCombatCheckExtraAttack, delegate { AskToUseWatTambor(ship); });
        }

        private void AskToUseWatTambor(GenericShip destroyedShip)
        {
            if (HostUpgrade.State.Charges == 0 || destroyedShip.IsCannotAttackSecondTime || !HasTarget(destroyedShip))
            {
                Triggers.FinishTrigger();
                return;
            }

            AskToUseAbility(
                descriptionShort: HostUpgrade.UpgradeInfo.Name,
                descriptionLong: $"Do you want to spend 1 charge? If you do, {destroyedShip.PilotInfo.PilotName} may perform a bonus attack before it is removed.",
                useByDefault: AlwaysUseByDefault,
                useAbility: delegate { PerformBonusAttack(destroyedShip); },
                imageHolder: HostUpgrade,
                requiredPlayer: HostShip.Owner.PlayerNo
            );
        }

        private bool HasTarget(GenericShip destroyedShip)
        {
            return HostShip.Owner.AnotherPlayer.Ships.Values.Any(enemy =>
                destroyedShip.GetAllWeapons().Any(weapon => weapon.IsShotAvailable(enemy))
            );
        }

        private void PerformBonusAttack(GenericShip destroyedShip)
        {
            DecisionSubPhase.ConfirmDecisionNoCallback();

            HostUpgrade.State.SpendCharge();

            GenericShip previousShip = Selection.ThisShip;
            bool wasAttackPerformed = destroyedShip.IsAttackPerformed;

            destroyedShip.StartBonusAttack(delegate
            {
                destroyedShip.IsAttackPerformed = wasAttackPerformed;
                if (previousShip != null) Selection.ChangeActiveShip(previousShip);

                Triggers.FinishTrigger();
            });
        }
    }
}

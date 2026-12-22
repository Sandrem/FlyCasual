using Abilities.SecondEdition;
using ActionsList;
using BoardTools;
using Content;
using Ship;
using Ship.SecondEdition.BTLS8KWing;
using SubPhases;
using System;
using Tokens;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class PowerDivertedTurrets : GenericDualUpgrade
    {
        public PowerDivertedTurrets() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Power Diverted: Turrets",
                type: UpgradeType.Configuration,
                cost: 0,
                restriction: new ShipRestriction(typeof(BTLS8KWing)),
                abilityType: typeof(PowerDivertedTurretsAbility),
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "powerdiverted-specialoperatives";
            AnotherSide = typeof(PowerDivertedOrdnance);
            ImageUrl = "Upgrades/powerdivertedturrets-specialoperatives";
        }
    }

    public class PowerDivertedOrdnance : GenericDualUpgrade
    {
        public PowerDivertedOrdnance() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Power Diverted: Ordnance",
                type: UpgradeType.Configuration,
                cost: 0,
                restriction: new ShipRestriction(typeof(BTLS8KWing)),
                abilityType: typeof(PowerDivertedOrdnanceAbility),
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "powerdiverted-sideb-specialoperatives";
            AnotherSide = typeof(PowerDivertedTurrets);
            ImageUrl = "Upgrades/powerdivertedordnance-specialoperatives";
            IsHidden = true;
            IsSecondSide = true;
        }
    }
}

namespace Abilities.SecondEdition
{
    public abstract class PowerDivertedCommonAbility : GenericAbility
    {
        // After you gain a disarm token, you may flip this card.

        protected abstract string FlipQuestion { get; }

        protected abstract bool IsAttackAllowed(IShipWeapon weapon, GenericShip target);

        public override void ActivateAbility()
        {
            HostShip.OnTokenIsAssigned += CheckFlip;
            HostShip.OnWeaponsDisabledCheck += CheckAttackIsAllowed;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnTokenIsAssigned -= CheckFlip;
            HostShip.OnWeaponsDisabledCheck -= CheckAttackIsAllowed;
        }

        private void CheckFlip(GenericShip ship, GenericToken token)
        {
            if (token is WeaponsDisabledToken)
            {
                RegisterAbilityTrigger(TriggerTypes.OnTokenIsAssigned, AskToFlip);
            }
        }

        private void AskToFlip(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostUpgrade.UpgradeInfo.Name,
                descriptionLong: FlipQuestion,
                useByDefault: NeverUseByDefault,
                useAbility: Flip,
                imageHolder: HostUpgrade,
                requiredPlayer: HostShip.Owner.PlayerNo
            );
        }

        private void Flip(object sender, EventArgs e)
        {
            (HostUpgrade as GenericDualUpgrade).Flip();
            DecisionSubPhase.ConfirmDecision();
        }

        private void CheckAttackIsAllowed(ref bool isDisabled)
        {
            if (HasExactlyOneDisarmToken()
                && Combat.ChosenWeapon != null
                && Selection.AnotherShip != null
                && IsAttackAllowed(Combat.ChosenWeapon, Selection.AnotherShip))
            {
                isDisabled = false;
            }
        }

        protected bool HasExactlyOneDisarmToken()
        {
            return HostShip.Tokens.CountTokensByType<WeaponsDisabledToken>() == 1;
        }
    }

    // While you have exactly 1 disarm token, you can still perform primary attacks at range 1.
    public class PowerDivertedTurretsAbility : PowerDivertedCommonAbility
    {
        protected override string FlipQuestion =>
            "Do you want to flip to Ordnance? (Allows missile and torpedo attacks against enemies you have locked)";

        protected override bool IsAttackAllowed(IShipWeapon weapon, GenericShip target)
        {
            return weapon.WeaponType == WeaponTypes.PrimaryWeapon
                && new ShotInfo(HostShip, target, weapon).Range == 1;
        }
    }

    // While you have exactly 1 disarm token, you can still perform [Missile] and [Torpedo] attacks against enemies you have locked.
    // If you do, during the Modify Dice step, you can only modify your dice by spending your lock.
    public class PowerDivertedOrdnanceAbility : PowerDivertedCommonAbility
    {
        protected override string FlipQuestion =>
            "Do you want to flip to Turrets? (Allows primary attacks at range 1)";

        public override void ActivateAbility()
        {
            base.ActivateAbility();
            HostShip.OnAttackStartAsAttacker += CheckDiceModificationsRestriction;
        }

        public override void DeactivateAbility()
        {
            base.DeactivateAbility();
            HostShip.OnAttackStartAsAttacker -= CheckDiceModificationsRestriction;
        }

        protected override bool IsAttackAllowed(IShipWeapon weapon, GenericShip target)
        {
            return IsOrdnance(weapon) && ActionsHolder.HasTargetLockOn(HostShip, target);
        }

        private bool IsOrdnance(IShipWeapon weapon)
        {
            return weapon.WeaponType is WeaponTypes.Missile or WeaponTypes.Torpedo;
        }

        private void CheckDiceModificationsRestriction()
        {
            if (HasExactlyOneDisarmToken() && IsOrdnance(Combat.ChosenWeapon))
            {
                HostShip.OnTryAddAvailableDiceModification += AllowOnlySpendingLock;
                HostShip.OnAttackFinishAsAttacker += ClearRestriction;
            }
        }

        private void AllowOnlySpendingLock(GenericShip ship, GenericAction action, ref bool isAllowed)
        {
            if (Combat.Attacker == HostShip
                && Combat.AttackStep == CombatStep.Attack
                && !action.TokensSpend.Contains(typeof(BlueTargetLockToken)))
            {
                isAllowed = false;
            }
        }

        private void ClearRestriction(GenericShip ship)
        {
            HostShip.OnTryAddAvailableDiceModification -= AllowOnlySpendingLock;
            HostShip.OnAttackFinishAsAttacker -= ClearRestriction;
        }
    }
}

using Abilities.SecondEdition;
using Content;
using Ship;
using Ship.SecondEdition.BTLS8KWing;
using SubPhases;
using System;
using System.Collections.Generic;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class HeavyTwinLaserTurret : GenericUpgrade
    {
        public HeavyTwinLaserTurret() : base()
        {
            UpgradeInfo = new(
                name: "Heavy Twin Laser Turret",
                type: UpgradeType.Modification,
                cost: 5,
                isLimited: true,
                restriction: new ShipRestriction(typeof(BTLS8KWing)),
                abilityType: typeof(HeavyTwinLaserTurretAbility),
                legalityInfo: new List<Legality>() { Legality.XWA }
            );

            NameCanonical = "heavytwinlaserturret";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class HeavyTwinLaserTurretAbility : GenericAbility
    {
        // While you perform a primary attack at range 2-3, you may roll 1 additional die. If you do and the attack hits, the defender suffers 1[hit] damage, then cancel all dice results; if the attack misses, you may perform the same attack as a bonus attack against the same target

        GenericShip defender = null;

        public override void ActivateAbility()
        {
            HostShip.OnAttackStartAsAttacker += RegisterUseAbility;
            Phases.Events.OnRoundEnd += Cleanup;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnAttackStartAsAttacker -= RegisterUseAbility;
            Phases.Events.OnRoundEnd -= Cleanup;
        }

        private void RegisterUseAbility()
        {
            if (!IsAbilityUsed && Combat.ChosenWeapon is PrimaryWeaponClass && Combat.ShotInfo.Range is >= 2 and <= 3)
                RegisterAbilityTrigger(TriggerTypes.OnAttackStart, AskUseAbility);
        }

        private void AskUseAbility(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostUpgrade.UpgradeInfo.Name,
                descriptionLong: "Gain an extra attack die? If you do and the attack hits, the defender suffers 1 non-crit damage, then cancel all dice results.\nIf the attack misses, you may perform the same attack as a bonus attack against the same target.",
                useByDefault: AlwaysUseByDefault,
                useAbility: UseTurret,
                imageHolder: HostUpgrade,
                requiredPlayer: HostShip.Owner.PlayerNo
            );
        }

        private void UseTurret(object sender, EventArgs e)
        {
            SetIsAbilityIsUsed(HostShip);
            defender = Combat.Defender;

            HostShip.AfterGotNumberOfAttackDice += AddAttackDie;
            HostShip.OnShotHitAsAttacker += RegisterCancelHits;
            HostShip.OnAttackMissedAsAttacker += RegisterMissedAttack;

            DecisionSubPhase.ConfirmDecision();
        }

        private void AddAttackDie(ref int count)
        {
            count++;
        }

        private void RegisterCancelHits()
        {
            HostShip.OnAttackMissedAsAttacker -= RegisterMissedAttack;

            Combat.DiceRollAttack = new(DiceKind.Attack, 0, DiceRollCheckType.Combat);

            Triggers.RegisterTrigger(new Trigger()
            {
                Name = $"{HostUpgrade.UpgradeInfo.Name} effect",
                TriggerType = TriggerTypes.OnShotHit,
                TriggerOwner = Combat.Attacker.Owner.PlayerNo,
                EventHandler = CancelHits
            });
        }

        private void CancelHits(object sender, EventArgs e)
        {
            Cleanup();

            DamageSourceEventArgs damage = new()
            {
                Source = HostShip,
                DamageType = DamageTypes.ShipAttack
            };

            Combat.Defender.Damage.TryResolveDamage(1, damage, Triggers.FinishTrigger);
        }

        private void RegisterMissedAttack()
        {
            HostShip.OnAttackMissedAsAttacker -= RegisterMissedAttack;

            HostShip.OnCombatCheckExtraAttack += RegisterBonusAttack;
        }

        private void RegisterBonusAttack(GenericShip ship)
        {
            HostShip.OnCombatCheckExtraAttack -= RegisterBonusAttack;

            RegisterAbilityTrigger(TriggerTypes.OnCombatCheckExtraAttack, AddBonusAttack);
        }

        private void Cleanup()
        {
            defender = null;
            ClearIsAbilityUsedFlag();
            HostShip.AfterGotNumberOfAttackDice -= AddAttackDie;
            HostShip.OnShotHitAsAttacker -= RegisterCancelHits;
            HostShip.OnAttackMissedAsAttacker -= RegisterMissedAttack;
            HostShip.OnCombatCheckExtraAttack -= RegisterBonusAttack;
        }

        private void AddBonusAttack(object sender, EventArgs e)
        {
            HostShip.OnAttackMissedAsAttacker -= RegisterMissedAttack;

            if (HostShip.IsCannotAttackSecondTime)
            {
                Messages.ShowErrorToHuman($"{HostShip.PilotInfo.PilotName} cannot make additional attacks");
                Cleanup();
                Triggers.FinishTrigger();
                return;
            }

            HostShip.IsCannotAttackSecondTime = true;

            Combat.StartSelectAttackTarget(
                HostShip,
                FinishBonusAttack,
                abilityName: HostUpgrade.UpgradeInfo.Name,
                description: $"{HostUpgrade.UpgradeInfo.Name}: You may perform a bonus primary attack against {defender.PilotInfo.PilotName}.",
                showSkipButton: true,
                imageSource: HostUpgrade,
                extraAttackFilter: SameTargetPrimaryWeaponOnly
            );
        }

        private bool SameTargetPrimaryWeaponOnly(GenericShip ship, IShipWeapon weapon, bool isSilent)
        {
            return ship == defender && weapon is PrimaryWeaponClass;
        }

        private void FinishBonusAttack()
        {
            Cleanup();

            // If the bonus attack was skipped, allow bonus attacks again
            if (HostShip.IsAttackSkipped) HostShip.IsCannotAttackSecondTime = false;

            Triggers.FinishTrigger();
        }
    }
}
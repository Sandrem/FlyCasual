using Abilities.SecondEdition;
using Content;
using Ship;
using SubPhases;
using System;
using Tokens;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class Crosshair : GenericUpgrade
    {
        public Crosshair() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Crosshair",
                isLimited: true,
                type: UpgradeType.Gunner,
                abilityType: typeof(CrosshairAbility),
                restriction: new FactionRestriction(Faction.Imperial, Faction.Republic),
                charges: 2,
                regensCharges: true,
                cost: 11,
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "crosshair-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    // While you perform a primary attack against a ship you have locked, you may spend 2[charges].
    // While you perfom a primary attack, if all your [charges] are inactive, before the Neutralize Results step, you may gain 1 strain token to cancel 1 [evade] result.

    public class CrosshairAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnAttackStartAsAttacker += RegisterAskSpendCharges;

            AddDiceModification(
                name: HostUpgrade.UpgradeInfo.Name,
                isAvailable: DiceModIsAvailable,
                aiPriority: GetAiPriority,
                modificationType: DiceModificationType.Cancel,
                count: 1,
                sidesCanBeSelected: new() { DieSide.Success },
                timing: DiceModificationTimingType.CompareResults,
                payAbilityCost: GainStrain
            );
        }

        public override void DeactivateAbility()
        {
            HostShip.OnAttackStartAsAttacker -= RegisterAskSpendCharges;
            RemoveDiceModification();
        }

        private void RegisterAskSpendCharges()
        {
            if (Combat.ShotInfo.Weapon.WeaponType == WeaponTypes.PrimaryWeapon
                && HostShip.Tokens.GetTargetLockLetterPairsOn(Combat.Defender).Count > 0
                && HostUpgrade.State.Charges > 1)
            {
                RegisterAbilityTrigger(TriggerTypes.OnAttackStart, AskSpendCharges);
            }
        }

        private void AskSpendCharges(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostUpgrade.UpgradeInfo.Name,
                useByDefault: AlwaysUseByDefault,
                useAbility: SpendCharges,
                descriptionLong: "Spend two charges?", // TODO: better description?
                imageHolder: HostUpgrade,
                requiredPlayer: HostShip.Owner.PlayerNo
            );
        }

        private void SpendCharges(object sender, EventArgs e)
        {
            HostUpgrade.State.SpendCharges(2);
            DecisionSubPhase.ConfirmDecision();
        }

        private bool DiceModIsAvailable()
        {
            return HostShip == Combat.Attacker
                && Combat.AttackStep == CombatStep.CompareResults
                && Combat.ChosenWeapon.WeaponType == WeaponTypes.PrimaryWeapon
                && HostUpgrade.State.Charges == 0 && Combat.DiceRollDefence.SuccessesCancelable > 0;
        }

        private int GetAiPriority()
        {
            return 100;
        }

        private void GainStrain(Action<bool> callback)
        {
            HostShip.Tokens.AssignToken(new StrainToken(HostShip), delegate { callback(true); });
        }
    }
}
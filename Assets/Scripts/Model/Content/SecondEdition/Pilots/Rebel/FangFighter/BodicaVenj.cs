using Content;
using Ship;
using System;
using System.Collections.Generic;
using Tokens;
using Upgrade;

namespace Ship.SecondEdition.FangFighter
{
    public class BodicaVenj : FangFighter
    {
        public BodicaVenj() : base()
        {
            PilotInfo = new PilotCardInfo25
            (
                "Bodica Venj",
                "Wrathful Warrior",
                Faction.Rebel,
                4,
                4,
                7,
                isLimited: true,
                abilityType: typeof(Abilities.SecondEdition.BodicaVenjAbility),
                extraUpgradeIcons: new List<UpgradeType>()
                {
                    UpgradeType.Talent,
                    UpgradeType.Talent,
                    UpgradeType.Torpedo,
                    UpgradeType.Modification,
                    UpgradeType.Modification
                },
                tags: new List<Tags>()
                {
                    Tags.Mandalorian
                },
                skinName: "Bodica Venj",
                legality: new List<Legality> { Legality.StandardLegal, Legality.ExtendedLegal }
            );
        }
    }

    public class BodicaVenjXWA : BodicaVenj
    {
        public BodicaVenjXWA() : base()
        {
            (PilotInfo as PilotCardInfo25).Cost = 12;
            (PilotInfo as PilotCardInfo25).LoadoutValue = 11;
            (PilotInfo as PilotCardInfo25).ExtraUpgrades = new List<UpgradeType>()
            {
                UpgradeType.Talent,
                UpgradeType.Talent,
                UpgradeType.Modification,
                UpgradeType.Modification,
                UpgradeType.Torpedo
            };
            (PilotInfo as PilotCardInfo25).LegalityInfo = new List<Legality> { Legality.XWA };
        }
    }
}

namespace Abilities.SecondEdition
{
    public class BodicaVenjAbility : GenericAbility
    {
        GenericShip bonusAttackTarget;
        bool hasActivated = false;
        bool hasPerformedBonusAttack = false;

        public override void ActivateAbility()
        {
            GenericShip.OnAttackFinishGlobal += CheckBodicaVenjAbility;
            Phases.Events.OnRoundEnd += ResetFlags;
        }

        public override void DeactivateAbility()
        {
            GenericShip.OnAttackFinishGlobal -= CheckBodicaVenjAbility;
            Phases.Events.OnRoundEnd -= ResetFlags;
        }

        public void ResetFlags()
        {
            hasActivated = false;
            hasPerformedBonusAttack = false;
        }

        private void CheckBodicaVenjAbility(GenericShip ship)
        {
            if (!hasPerformedBonusAttack
                && !HostShip.IsDepleted
                && !HostShip.IsCannotAttackSecondTime
                && Combat.Defender != null
                && Tools.IsFriendly(Combat.Defender, HostShip)
                && !Tools.IsSameShip(Combat.Defender, HostShip))
            {
                hasActivated = HostShip.IsAttackPerformed;
                bonusAttackTarget = Combat.Attacker;
                bonusAttackTarget.OnCombatCheckExtraAttack += RegisterBodicaVenjAbility;
            }
        }

        private void RegisterBodicaVenjAbility(GenericShip ship)
        {
            bonusAttackTarget.OnCombatCheckExtraAttack -= RegisterBodicaVenjAbility;

            RegisterAbilityTrigger(TriggerTypes.OnCombatCheckExtraAttack, UseBodicaVenjAbility);
        }

        private void UseBodicaVenjAbility(object sender, EventArgs e)
        {
            Messages.ShowInfo(HostShip.PilotInfo.PilotName + " can perform a bonus attack against " + bonusAttackTarget.PilotInfo.PilotName + " and then gain 1 deplete token.");

            Combat.StartSelectAttackTarget
            (
                HostShip,
                Cleanup,
                IsPrimaryWeaponShot,
                HostShip.PilotInfo.PilotName,
                "You may perform a bonus attack against " + bonusAttackTarget.PilotInfo.PilotName + " and then gain 1 deplete token.",
                HostShip
            );
        }

        private bool IsPrimaryWeaponShot(GenericShip ship, IShipWeapon weapon, bool isSilent)
        {
            if (weapon.WeaponType == WeaponTypes.PrimaryWeapon && ship == bonusAttackTarget)
            {
                return true;
            }
            else if (weapon.WeaponType != WeaponTypes.PrimaryWeapon)
            {
                Messages.ShowError(HostShip.PilotInfo.PilotName + "'s bonus attack must be performed using primary weapon");
                return false;
            }
            else
            {
                Messages.ShowError(HostShip.PilotInfo.PilotName + "'s bonus attack must target " + bonusAttackTarget.PilotInfo.PilotName);
                return false;
            }
        }

        private void Cleanup()
        {
            bonusAttackTarget = null;

            // If the bonus attacked occurred prior to activation, this lets Bodica get their normal activation
            HostShip.IsAttackPerformed = hasActivated;

            //if bonus attack was skipped, allow bonus attacks again
            if (HostShip.IsAttackSkipped)
            {
                hasPerformedBonusAttack = false;
                HostShip.IsCannotAttackSecondTime = false;
                Triggers.FinishTrigger();
            }
            else
            {
                hasPerformedBonusAttack = true;
                HostShip.IsCannotAttackSecondTime = true;
                HostShip.Tokens.AssignToken(typeof(DepleteToken), Triggers.FinishTrigger);
            }
        }
    }
}
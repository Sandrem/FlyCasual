using Abilities.SecondEdition;
using Content;
using Ship;
using System;
using System.Collections.Generic;
using Tokens;
using Upgrade;

namespace Ship.SecondEdition.TIERbHeavyFO
{
    public class Thunderclap : TIERbHeavyFO
    {
        public Thunderclap() : base()
        {
            PilotInfo = new PilotCardInfo25
            (
                pilotName: "\"Thunderclap\"",
                pilotTitle: "Overloaded Fury",
                Faction.FirstOrder,
                initiative: 2,
                cost: 11,
                loadoutValue: 18,
                isLimited: true,
                tags: new List<Tags> { Tags.Tie },
                abilityType: typeof(ThunderclapAbility),
                legality: new List<Legality> { Legality.XWA },
                extraUpgradeIcons: new List<UpgradeType>
                {
                    UpgradeType.Gunner,
                    UpgradeType.Modification,
                    UpgradeType.Cannon,
                    UpgradeType.Cannon,
                    UpgradeType.Tech,
                    UpgradeType.Configuration
                }
            );

            PilotNameCanonical = "thunderclap-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class ThunderclapAbility : GenericAbility
    {
        // After you perform a [cannon] attack, you may gain 1 ion token to perform a bonus primary attack against the same target.

        private GenericShip shipToDoubleTap;

        public override void ActivateAbility()
        {
            HostShip.OnAttackFinishAsAttacker += CheckAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnAttackFinishAsAttacker -= CheckAbility;
        }

        private void CheckAbility(GenericShip ship)
        {
            shipToDoubleTap = Combat.Defender;

            if (Combat.ChosenWeapon.WeaponType == WeaponTypes.Cannon && !HostShip.IsCannotAttackSecondTime)
            {
                HostShip.OnCombatCheckExtraAttack += RegisterThunderclapAbility;
            }
        }

        private void RegisterThunderclapAbility(GenericShip ship)
        {
            HostShip.OnCombatCheckExtraAttack -= RegisterThunderclapAbility;

            RegisterAbilityTrigger(TriggerTypes.OnCombatCheckExtraAttack, UseThunderclapAbility);
        }

        private void UseThunderclapAbility(object sender, EventArgs e)
        {
            if (HostShip.IsCannotAttackSecondTime)
            {
                Triggers.FinishTrigger();
                return;
            }

            HostShip.IsCannotAttackSecondTime = true;

            HostShip.OnCheckIsForbiddenWeapon += PrimaryWeaponOnly;

            Combat.StartSelectAttackTarget(
                HostShip,
                FinishAdditionalAttack,
                IsPrimaryAttack,
                HostShip.PilotInfo.PilotName,
                "You may gain an Ion token to perform a primary attack against the same target",
                HostShip,
                payAttackCost: callback => HostShip.Tokens.AssignToken(typeof(IonToken), callback)
            );
        }

        private void PrimaryWeaponOnly(GenericShip ship, IShipWeapon weapon, ref bool isForbidden)
        {
            isForbidden = weapon is not PrimaryWeaponClass;
        }

        private void FinishAdditionalAttack()
        {
            HostShip.OnCheckIsForbiddenWeapon -= PrimaryWeaponOnly;

            // If attack is skipped, set this flag, otherwise regular attack can be performed second time
            Selection.ThisShip.IsAttackPerformed = true;

            //if bonus attack was skipped, allow bonus attacks again
            if (Selection.ThisShip.IsAttackSkipped) Selection.ThisShip.IsCannotAttackSecondTime = false;

            Triggers.FinishTrigger();
        }

        private bool IsPrimaryAttack(GenericShip defender, IShipWeapon weapon, bool isSilent)
        {
            if (defender != shipToDoubleTap)
            {
                if (!isSilent) Messages.ShowErrorToHuman(
                    $"{HostShip.PilotInfo.PilotName} can only attack {shipToDoubleTap.PilotInfo.PilotName}");
                return false;
            }

            if (weapon is PrimaryWeaponClass)
            {
                return true;
            }

            if (!isSilent) Messages.ShowError("This attack must be performed using the primary weapon");

            return false;
        }
    }
}
using Arcs;
using Content;
using System.Collections.Generic;
using Tokens;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class BarrageRockets : GenericSpecialWeapon
    {
        public BarrageRockets() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                "Barrage Rockets",
                types: new List<UpgradeType>(){
                    UpgradeType.Missile,
                    UpgradeType.Missile
                },
                cost: 6,
                weaponInfo: new SpecialWeaponInfo(
                    attackValue: 3,
                    minRange: 2,
                    maxRange: 3,
                    charges: 5,
                    requiresToken: typeof(FocusToken)
                ),
                abilityType: typeof(Abilities.SecondEdition.BarrageRocketsAbility),
                seImageNumber: 36,
                legalityInfo: new() { Legality.StandardLegal, Legality.ExtendedLegal }
            );
        }
    }

    public class BarrageRocketsXWA : BarrageRockets
    {
        public BarrageRocketsXWA() : base()
        {
            UpgradeInfo.Cost = 10;
            UpgradeInfo.LegalityInfo = new() { Legality.XWA };
            UpgradeInfo.Limited = 2;
        }
    }
}

namespace Abilities.SecondEdition
{
    public class BarrageRocketsAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            AddDiceModification(
                HostUpgrade.UpgradeInfo.Name,
                IsAvailable,
                GetAiPriority,
                DiceModificationType.Reroll,
                GetRerollCount,
                payAbilityPostCost: PayAbilityCost
            );
        }

        private bool IsAvailable()
        {
            return Combat.ChosenWeapon == HostUpgrade
                && HostShip.SectorsInfo.IsShipInSector(Combat.Defender, ArcType.Bullseye)
                && HostUpgrade.State.Charges > 0
                && Combat.AttackStep == CombatStep.Attack;
        }

        private int GetAiPriority()
        {
            return 81; // Just a bit higher than TL
        }

        private int GetRerollCount()
        {
            return HostUpgrade.State.Charges;
        }

        private void PayAbilityCost()
        {
            for (int i = 0; i < DiceRoll.CurrentDiceRoll.DiceWereSelectedForRerollCount; i++)
            {
                HostUpgrade.State.SpendCharge();
            }
        }

        public override void DeactivateAbility()
        {
            RemoveDiceModification();
        }
    }
}
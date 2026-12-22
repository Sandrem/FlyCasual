using Abilities.SecondEdition;
using ActionsList.SecondEdition;
using Content;
using Ship;
using System;
using System.Collections.Generic;
using Upgrade;

namespace Ship
{
    namespace SecondEdition.TIELnFighter
    {
        public class SeynMarana : TIELnFighter
        {
            public SeynMarana() : base()
            {
                PilotInfo = new PilotCardInfo25
                (
                    "Seyn Marana",
                    "Inferno Four",
                    Faction.Imperial,
                    4,
                    3,
                    12,
                    isLimited: true,
                    abilityType: typeof(SeynMaranaAbility),
                    extraUpgradeIcons: new List<UpgradeType>
                    {
                        UpgradeType.Talent,
                        UpgradeType.Cannon,
                        UpgradeType.Modification
                    },
                    tags: new List<Tags>
                    {
                        Tags.Tie
                    },
                    seImageNumber: 86,
                    skinName: "Inferno",
                    legality: new List<Legality> { Legality.StandardLegal, Legality.ExtendedLegal }
                );
            }
        }

        public class SeynMaranaXWA : SeynMarana
        {
            public SeynMaranaXWA() : base()
            {
                (PilotInfo as PilotCardInfo25).Cost = 8;
                (PilotInfo as PilotCardInfo25).LoadoutValue = 12;
                (PilotInfo as PilotCardInfo25).LegalityInfo = new List<Legality> { Legality.XWA };
                (PilotInfo as PilotCardInfo25).ExtraUpgrades = new List<UpgradeType>
                {
                    UpgradeType.Talent,
                    UpgradeType.Sensor,
                    UpgradeType.Modification,
                    UpgradeType.Modification,
                    UpgradeType.Missile
                };
            }
        }
    }
}

namespace Abilities.SecondEdition
{
    public class SeynMaranaAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnGenerateDiceModifications += AddSeynMaranaAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnGenerateDiceModifications -= AddSeynMaranaAbility;
        }

        protected virtual void AddSeynMaranaAbility(GenericShip ship)
        {
            ship.AddAvailableDiceModificationOwn(new SeynMaranaDiceModificationSE()
            {
                ImageUrl = HostShip.ImageUrl
            }); ;
        }
    }
}

namespace ActionsList.SecondEdition
{
    public class SeynMaranaDiceModificationSE : GenericAction
    {
        public SeynMaranaDiceModificationSE()
        {
            Name = DiceModificationName = "Seyn Marana's ability";
        }

        public override bool IsDiceModificationAvailable()
        {
            if (Combat.AttackStep != CombatStep.Attack) return false;
            if (Combat.DiceRollAttack.CriticalSuccesses == 0) return false;

            return true;
        }

        public override void ActionEffect(Action callBack)
        {
            Combat.CurrentDiceRoll.RemoveAll();

            DamageSourceEventArgs SeynMaranaDamage = new DamageSourceEventArgs()
            {
                Source = HostShip,
                DamageType = DamageTypes.CardAbility
            };

            Combat.Defender.Damage.SufferFacedownDamageCard(SeynMaranaDamage, callBack);
        }
    }
}
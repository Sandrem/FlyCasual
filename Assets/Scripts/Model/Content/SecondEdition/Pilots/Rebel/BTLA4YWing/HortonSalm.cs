using Abilities.SecondEdition;
using BoardTools;
using Content;
using Ship;
using System.Collections.Generic;
using UnityEngine;
using Upgrade;

namespace Ship.SecondEdition.BTLA4YWing
{
    public class HortonSalm : BTLA4YWing
    {
        public HortonSalm() : base()
        {
            PilotInfo = new PilotCardInfo25
            (
                "Horton Salm",
                "Gray Leader",
                Faction.Rebel,
                4,
                3,
                7,
                isLimited: true,
                abilityType: typeof(HortonSalmAbility),
                extraUpgradeIcons: new List<UpgradeType>
                {
                    UpgradeType.Turret,
                    UpgradeType.Torpedo,
                    UpgradeType.Missile,
                    UpgradeType.Astromech,
                    UpgradeType.Device,
                    UpgradeType.Modification
                },
                tags: new List<Tags>
                {
                    Tags.YWing
                },
                seImageNumber: 15,
                skinName: "Gray",
                legality: new List<Legality> { Legality.StandardLegal, Legality.ExtendedLegal }
            );
        }
    }

    public class HortonSalmXWA : HortonSalm
    {
        public HortonSalmXWA() : base()
        {
            (PilotInfo as PilotCardInfo25).Cost = 9;
            (PilotInfo as PilotCardInfo25).LoadoutValue = 14;
            (PilotInfo as PilotCardInfo25).ExtraUpgrades = new List<UpgradeType>
            {
                UpgradeType.Talent,
                UpgradeType.Astromech,
                UpgradeType.Modification,
                UpgradeType.Device,
                UpgradeType.Turret,
                UpgradeType.Torpedo
            };
            (PilotInfo as PilotCardInfo25).LegalityInfo = new List<Legality> { Legality.XWA };
        }
    }
}

namespace Abilities.SecondEdition
{
    public class HortonSalmAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnGenerateDiceModifications += HortonSalmPilotAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnGenerateDiceModifications -= HortonSalmPilotAbility;
        }

        public void HortonSalmPilotAbility(GenericShip ship)
        {
            ship.AddAvailableDiceModificationOwn(new HortonSalmActionSE());
        }

        private class HortonSalmActionSE : ActionsList.GenericAction
        {
            public override string Name => HostShip.PilotInfo.PilotName;
            public override string DiceModificationName => HostShip.PilotInfo.PilotName;
            public override string ImageUrl => HostShip.ImageUrl;

            int numFriendlyShips = 0;

            public HortonSalmActionSE()
            {
                IsReroll = true;
            }

            public override void ActionEffect(System.Action callBack)
            {
                int tempFriendlyShips = numFriendlyShips;
                numFriendlyShips = 0;

                DiceRerollManager diceRerollManager = new DiceRerollManager
                {
                    NumberOfDiceCanBeRerolled = tempFriendlyShips,
                    CallBack = callBack
                };
                diceRerollManager.Start();
            }

            public override bool IsDiceModificationAvailable()
            {
                if (Combat.AttackStep != CombatStep.Attack)
                    return false;

                List<GenericShip> friendlyShipsAtRange = Board.GetShipsAtRange(Combat.Defender, new Vector2(0, 1), Team.Type.Enemy);

                foreach (GenericShip friendlyShip in friendlyShipsAtRange)
                {
                    if (friendlyShip != HostShip)
                    {
                        numFriendlyShips++;
                    }
                }

                if (numFriendlyShips > 0)
                {
                    return true;
                }

                return false;
            }

            public override int GetDiceModificationPriority()
            {
                return 90;
            }
        }
    }
}

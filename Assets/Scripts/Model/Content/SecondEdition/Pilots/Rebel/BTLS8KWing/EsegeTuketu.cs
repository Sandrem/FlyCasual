using BoardTools;
using Content;
using Ship;
using System;
using System.Collections.Generic;
using Tokens;
using Upgrade;

namespace Ship.SecondEdition.BTLS8KWing
{
    public class EsegeTuketu : BTLS8KWing
    {
        public EsegeTuketu() : base()
        {
            PilotInfo = new PilotCardInfo25
            (
                "Esege Tuketu",
                "Selfless Hero",
                Faction.Rebel,
                3,
                5,
                16,
                isLimited: true,
                abilityType: typeof(Abilities.SecondEdition.EsegeTuketuAbility),
                extraUpgradeIcons: new List<UpgradeType>()
                {
                    UpgradeType.Torpedo,
                    UpgradeType.Missile,
                    UpgradeType.Missile,
                    UpgradeType.Gunner,
                    UpgradeType.Crew,
                    UpgradeType.Device,
                    UpgradeType.Modification
                },
                seImageNumber: 63,
                skinName: "Esege",
                legality: new List<Legality>() { Legality.ExtendedLegal }
            );
        }
    }

    public class EsegeTuketuXWA : EsegeTuketu
    {
        public EsegeTuketuXWA() : base()
        {
            (PilotInfo as PilotCardInfo25).Cost = 12;
            (PilotInfo as PilotCardInfo25).LoadoutValue = 12;
            (PilotInfo as PilotCardInfo25).ExtraUpgrades = new List<UpgradeType>()
            {
                UpgradeType.Crew,
                UpgradeType.Gunner,
                UpgradeType.Modification,
                UpgradeType.Modification,
                UpgradeType.Device,
                UpgradeType.Device,
                UpgradeType.Missile,
                UpgradeType.Torpedo,
                UpgradeType.Configuration
            };
            (PilotInfo as PilotCardInfo25).LegalityInfo = new List<Legality> { Legality.XWA };
        }
    }
}

namespace Abilities.SecondEdition
{
    public class EsegeTuketuAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            AddDiceModification(
                HostName,
                IsAvailable,
                () => 20,
                DiceModificationType.Change,
                int.MaxValue,
                new List<DieSide> { DieSide.Focus },
                DieSide.Success,
                isGlobal: true,
                payAbilityCost: PayAbilityCost
            );
        }

        public override void DeactivateAbility()
        {
            RemoveDiceModification();
        }

        private bool IsAvailable()
        {
            GenericShip activeShip = Combat.AttackStep == CombatStep.Attack ? Combat.Attacker : Combat.Defender;
            return activeShip.Owner == HostShip.Owner
                && activeShip != HostShip
                && Board.IsShipBetweenRange(HostShip, activeShip, 0, 2)
                && HostShip.Tokens.HasToken(typeof(FocusToken));
        }

        private void PayAbilityCost(Action<bool> callback)
        {
            if (HostShip.Tokens.HasToken(typeof(FocusToken)))
            {
                HostShip.Tokens.RemoveToken(typeof(FocusToken), () => callback(true));
            }
            else callback(false);
        }
    }
}

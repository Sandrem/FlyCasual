using Abilities.SecondEdition;
using ActionsList;
using Content;
using Ship;
using System;
using System.Collections.Generic;
using Upgrade;

namespace Ship.SecondEdition.ResistanceTransportPod
{
    public class Finn : ResistanceTransportPod
    {
        public Finn()
        {
            PilotInfo = new PilotCardInfo25
            (
                "Finn",
                "Big Deal",
                Faction.Resistance,
                2,
                4,
                15,
                isLimited: true,
                abilityType: typeof(FinnResistanceTransportPodAbility),
                extraUpgradeIcons: new List<UpgradeType>
                {
                    UpgradeType.Talent,
                    UpgradeType.Talent,
                    UpgradeType.Tech,
                    UpgradeType.Crew,
                    UpgradeType.Modification
                },
                legality: new List<Legality> { Legality.StandardLegal, Legality.ExtendedLegal }
            );
        }
    }

    public class FinnXWA : Finn
    {
        public FinnXWA() : base()
        {
            (PilotInfo as PilotCardInfo25).Cost = 10;
            (PilotInfo as PilotCardInfo25).LoadoutValue = 23;
            (PilotInfo as PilotCardInfo25).ExtraUpgrades = new List<UpgradeType>
            {
                UpgradeType.Talent,
                UpgradeType.Crew,
                UpgradeType.Modification,
                UpgradeType.Tech
            };
            (PilotInfo as PilotCardInfo25).LegalityInfo = new List<Legality> { Legality.XWA };
        }
    }
}

namespace Abilities.SecondEdition
{
    public class FinnResistanceTransportPodAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnGenerateDiceModifications += AddFinnDiceModifications;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnGenerateDiceModifications -= AddFinnDiceModifications;
        }

        private void AddFinnDiceModifications(GenericShip ship)
        {
            ship.AddAvailableDiceModificationOwn(
                new FinnTransportPodDiceModificationBlank()
                {
                    HostShip = HostShip,
                    ImageUrl = HostShip.ImageUrl
                }
            );

            ship.AddAvailableDiceModificationOwn(
                new FinnTransportPodDiceModificationFocus()
                {
                    HostShip = HostShip,
                    ImageUrl = HostShip.ImageUrl
                }
            );
        }
    }
}

namespace ActionsList
{
    public class FinnTransportPodDiceModificationBlank : GenericAction
    {
        public FinnTransportPodDiceModificationBlank()
        {
            Name = DiceModificationName = "Finn (Blank)";
        }

        public override int GetDiceModificationPriority()
        {
            return 0;
        }

        public override bool IsDiceModificationAvailable()
        {
            return true;
        }

        public override void ActionEffect(Action callBack)
        {
            HostShip.AddAlreadyUsedDiceModification(new FinnTransportPodDiceModificationFocus() { HostShip = HostShip });

            Combat.CurrentDiceRoll.AddDiceAndShow(DieSide.Blank);

            callBack();
        }
    }

    public class FinnTransportPodDiceModificationFocus : GenericAction
    {
        public FinnTransportPodDiceModificationFocus()
        {
            Name = DiceModificationName = "Finn (Focus)";
        }

        public override int GetDiceModificationPriority()
        {
            return 0;
        }

        public override bool IsDiceModificationAvailable()
        {
            return true;
        }

        public override void ActionEffect(Action callBack)
        {
            HostShip.AddAlreadyUsedDiceModification(new FinnTransportPodDiceModificationBlank() { HostShip = HostShip });

            Combat.CurrentDiceRoll.AddDiceAndShow(DieSide.Focus);

            HostShip.Tokens.AssignToken(typeof(Tokens.StrainToken), callBack);
        }
    }
}
using Ship;
using Abilities.SecondEdition;
using Content;
using System.Collections.Generic;
using Upgrade;

namespace Ship.SecondEdition.ResistanceRacer
{
    public class GriffHalloran : ResistanceRacerBlack
    {
        public GriffHalloran() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Griff Halloran",
                pilotTitle: "Black Ace",
                faction: Faction.Resistance,
                initiative: 4,
                cost: 11,
                loadoutValue: 10,
                isLimited: true,
                abilityType: typeof(GriffHalloranAbility),
                extraUpgradeIcons: new()
                {
                    UpgradeType.Talent,
                    UpgradeType.Astromech,
                    UpgradeType.Modification,
                    UpgradeType.Modification,
                    UpgradeType.Missile,
                    UpgradeType.Tech
                },
                legality: new List<Legality>() { Legality.XWA }
            );

            PilotNameCanonical = "griffhalloran-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class GriffHalloranAbility : GenericAbility
    {
        // While you defend or perform a primary attack, if the attack range is 0-1 and the enemy ship is in your [front arc], you may add an [evade] or [hit] result.
        public override void ActivateAbility()
        {
            AddDiceModification(
                name: HostShip.PilotInfo.PilotName,
                isAvailable: IsAvailable,
                aiPriority: GetAiPriority,
                modificationType: DiceModificationType.Add,
                count: 1,
                sideCanBeChangedTo: DieSide.Success
            );
        }

        public override void DeactivateAbility()
        {
            RemoveDiceModification();
        }

        private bool IsAvailable()
        {
            return Combat.ShotInfo.Range <= 1
                && (HostShip == Combat.Defender || Combat.ChosenWeapon.WeaponType == WeaponTypes.PrimaryWeapon)
                && HostShip.SectorsInfo.IsShipInSector(HostShip == Combat.Attacker ? Combat.Defender : Combat.Attacker, Arcs.ArcType.Front);
        }

        private int GetAiPriority()
        {
            return 100;
        }
    }
}
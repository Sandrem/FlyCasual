using Abilities.SecondEdition;
using Content;
using Upgrade;

namespace Ship.SecondEdition.ResistanceRacer
{
    public class TorraDoza : ResistanceRacerBlue
    {
        public TorraDoza() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Torra Doza",
                pilotTitle: "Blue Ace",
                faction: Faction.Resistance,
                initiative: 5,
                cost: 10,
                loadoutValue: 8,
                isLimited: true,
                abilityType: typeof(TorraDozaAbility),
                extraUpgradeIcons: new()
                {
                    UpgradeType.Talent,
                    UpgradeType.Astromech,
                    UpgradeType.Modification,
                    UpgradeType.Modification,
                    UpgradeType.Missile,
                    UpgradeType.Tech
                },
                legality: new() { Legality.XWA }
            );

            PilotNameCanonical = "torradoza-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class TorraDozaAbility : GenericAbility
    {
        // While you defend or perform a primary attack, if the speed of your revealed maneuver is 3-4, you may roll 1 additional die.

        public override void ActivateAbility()
        {
            HostShip.AfterGotNumberOfPrimaryWeaponAttackDice += CheckAdditionalDie;
            HostShip.AfterGotNumberOfDefenceDice += CheckAdditionalDie;
        }

        public override void DeactivateAbility()
        {
            HostShip.AfterGotNumberOfPrimaryWeaponAttackDice -= CheckAdditionalDie;
            HostShip.AfterGotNumberOfDefenceDice -= CheckAdditionalDie;
        }

        private void CheckAdditionalDie(ref int count)
        {
            // No maneuver is revealed while ionized
            if (HostShip.RevealedManeuver == null) return;

            if (HostShip.RevealedManeuver.Speed is >= 3 and <= 4)
            {
                Messages.ShowInfoToHuman($"{HostShip.PilotInfo.PilotName}: Adds 1 die if revealed maneuver is speed 3 or 4.");
                count++;
            }
        }
    }
}
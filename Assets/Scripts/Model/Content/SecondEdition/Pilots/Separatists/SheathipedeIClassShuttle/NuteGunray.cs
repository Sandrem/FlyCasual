using BoardTools;
using Abilities.SecondEdition;
using ActionsList;
using Content;
using Ship;
using System.Linq;
using Tokens;
using Upgrade;

namespace Ship.SecondEdition.SheathipedeIClassShuttle
{
    public class NuteGunray : SheathipedeIClassShuttle
    {
        public NuteGunray() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Nute Gunray",
                pilotTitle: "Separatist Senator",
                faction: Faction.Separatists,
                initiative: 3,
                cost: 8,
                loadoutValue: 7,
                isLimited: true,
                abilityType: typeof(NuteGunrayAbility),
                extraUpgradeIcons: new()
                {
                    UpgradeType.Talent,
                    UpgradeType.Crew,
                    UpgradeType.TacticalRelay,
                    UpgradeType.Modification,
                    UpgradeType.Title
                },
                legality: new() { Legality.XWA }
            );

            PilotNameCanonical = "nutegunray-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class NuteGunrayAbility : GenericAbility
    {
        // While you defend or perform an attack, if there are 2 or more friendly calculating ships at range 0-1 of you, you may roll 1 additional die.
        // While you defend, if there are no friendly calculating ships in the attack arc, you cannot modify your dice.

        public override void ActivateAbility()
        {
            HostShip.AfterGotNumberOfAttackDice += CheckAddDie;
            HostShip.AfterGotNumberOfDefenceDice += CheckAddDie;
            HostShip.OnTryAddAvailableDiceModification += CheckAllowDiceModifications;
        }

        public override void DeactivateAbility()
        {
            HostShip.AfterGotNumberOfAttackDice -= CheckAddDie;
            HostShip.AfterGotNumberOfDefenceDice -= CheckAddDie;
            HostShip.OnTryAddAvailableDiceModification -= CheckAllowDiceModifications;
        }

        private void CheckAddDie(ref int count)
        {
            if (HostShip.Owner.Ships.Values.Where(s => HostShip.GetRangeToShip(s) <= 1 && s.Tokens.HasToken<CalculateToken>()).Count() >= 2)
            {
                Messages.ShowInfo($"{HostShip.PilotInfo.PilotName} gets an additional die due to friendly calculating units in range.");
                count++;
            }
        }

        private void CheckAllowDiceModifications(GenericShip ship, GenericAction action, ref bool isAllowed)
        {
            if (Combat.Defender == HostShip && !HasFriendlyInAttackArc())
            {
                Messages.ShowInfo($"{HostShip.PilotInfo.PilotName}: Not allowed to modify dice, no friendly ships in firing arc.");
                isAllowed = false;
            }
        }

        private bool HasFriendlyInAttackArc()
        {
            return HostShip.Owner.Ships.Values.Any(s => s != HostShip && s.Tokens.HasToken<CalculateToken>() && IsInAttackArc(s));
        }

        private bool IsInAttackArc(GenericShip ship)
        {
            // Attacks outside of arcs have no attack arc
            if (Combat.ArcForShot == null) return false;

            return Combat.ArcForShot.IsTurretArc
                ? new ShotInfoArc(Combat.Attacker, ship, Combat.ArcForShot).InArc
                : Combat.Attacker.SectorsInfo.IsShipInSector(ship, Combat.ArcForShot.ArcType);
        }
    }
}
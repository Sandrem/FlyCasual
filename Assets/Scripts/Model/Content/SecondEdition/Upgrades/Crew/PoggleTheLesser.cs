using Abilities.SecondEdition;
using Arcs;
using Content;
using Ship;
using Ship.SecondEdition.NantexClassStarfighter;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class PoggleTheLesser : GenericUpgrade
    {
        public PoggleTheLesser() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Poggle the Lesser",
                types: new() { UpgradeType.Crew, UpgradeType.Crew },
                cost: 4,
                restriction: new FactionRestriction(Faction.Separatists),
                isLimited: true,
                abilityType: typeof(PoggleTheLesserAbility),
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "pogglethelesser-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    // While a friendly Droid or Nantex-class Starfighter performs a primary attack against an enemy in your [Front Arc],
    // if the attacker is not stressed, they may change 1[hit] result to a [crit] result.
    public class PoggleTheLesserAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            AddDiceModification(
                name: HostUpgrade.UpgradeInfo.Name,
                isAvailable: IsDiceModificationAvailable,
                aiPriority: GetAiPriority,
                modificationType: DiceModificationType.Change,
                count: 1,
                sidesCanBeSelected: new() { DieSide.Success },
                sideCanBeChangedTo: DieSide.Crit,
                isGlobal: true
            );
        }

        public override void DeactivateAbility()
        {
            RemoveDiceModification();
        }

        private bool IsDiceModificationAvailable()
        {
            return Combat.AttackStep == CombatStep.Attack
                && Combat.ChosenWeapon.WeaponType == WeaponTypes.PrimaryWeapon
                && Tools.IsFriendly(HostShip, Combat.Attacker)
                && IsDroidOrNantex(Combat.Attacker)
                && !Combat.Attacker.IsStressed
                && Combat.DiceRollAttack.RegularSuccesses > 0
                && HostShip.SectorsInfo.IsShipInSector(Combat.Defender, ArcType.Front);
        }

        private bool IsDroidOrNantex(GenericShip ship)
        {
            return ship is NantexClassStarfighter
                || (ship.PilotInfo as PilotCardInfo25).Tags.Contains(Tags.Droid);
        }

        private int GetAiPriority()
        {
            return 20;
        }
    }
}

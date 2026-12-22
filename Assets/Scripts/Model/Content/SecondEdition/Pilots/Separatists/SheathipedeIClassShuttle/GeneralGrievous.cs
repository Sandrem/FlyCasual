using Abilities.SecondEdition;
using Content;
using Ship;
using SubPhases;
using System;
using System.Linq;
using Upgrade;

namespace Ship.SecondEdition.SheathipedeIClassShuttle
{
    public class GeneralGrievous : SheathipedeIClassShuttle
    {
        public GeneralGrievous() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "General Grievous",
                pilotTitle: "Ruthless General",
                faction: Faction.Separatists,
                initiative: 4,
                cost: 10,
                loadoutValue: 15,
                isLimited: true,
                abilityType: typeof(GeneralGrievousSheathipedeAbility),
                extraUpgradeIcons: new()
                {
                    UpgradeType.Talent,
                    UpgradeType.Crew,
                    UpgradeType.TacticalRelay,
                    UpgradeType.Modification
                },
                legality: new() { Legality.XWA }
            );

            PilotNameCanonical = "generalgrievous-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class GeneralGrievousSheathipedeAbility : GenericAbility
    {
        // While you defend or perform an attack, if there is a friendly Droid ship at range 0-1 of the defender, that ship may suffer 1[hit]. If it does, you may add 1[hit] or 1[evade] result.

        public override void ActivateAbility()
        {
            AddDiceModification(
                name: HostShip.PilotInfo.PilotName,
                isAvailable: IsDiceModAvailable,
                aiPriority: GetAiPriority,
                modificationType: DiceModificationType.Add,
                count: 1,
                sideCanBeChangedTo: DieSide.Success,
                payAbilityCost: SelectShipToTakeDamage
            );
        }

        public override void DeactivateAbility()
        {
            RemoveDiceModification();
        }

        private bool IsDiceModAvailable()
        {
            return HostShip.Owner.Ships.Values.Any(s => IsFriendlyDroidShipAtCloseRange(s));
        }

        private bool IsFriendlyDroidShipAtCloseRange(GenericShip ship)
        {
            return Tools.IsFriendly(HostShip, ship) && (ship.PilotInfo as PilotCardInfo25).Tags.Contains(Tags.Droid) && Combat.Defender.GetRangeToShip(ship) <= 1;
        }

        private int GetAiPriority()
        {
            // TODO not sure we want AI using this
            return 0;

        }

        private int GetAiPriority(GenericShip ship)
        {
            // TODO Update this if we change the base GetAiPriority
            return 0;

        }

        private bool isCostPaid;

        private void SelectShipToTakeDamage(Action<bool> action)
        {
            isCostPaid = false;

            SelectTargetForAbility(
                name: HostShip.PilotInfo.PilotName,
                description: "Select a droid ship to take damage",
                selectTargetAction: DamageFriendly,
                filterTargets: IsFriendlyDroidShipAtCloseRange,
                getAiPriority: GetAiPriority,
                subphaseOwnerPlayerNo: HostShip.Owner.PlayerNo,
                callback: delegate
                {
                    // Target selection makes this ship active, but the attacker must be active during the attack
                    Selection.ChangeActiveShip(Combat.Attacker);
                    action(isCostPaid);
                }
            );
        }

        private void DamageFriendly()
        {
            isCostPaid = true;
            DealDamageToShip(TargetShip, 1, false, SelectShipSubPhase.FinishSelection);
        }
    }
}
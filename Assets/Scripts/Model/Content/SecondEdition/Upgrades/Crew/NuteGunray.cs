using Abilities.SecondEdition;
using BoardTools;
using Content;
using Ship;
using SubPhases;
using System;
using System.Linq;
using Tokens;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class NuteGunray : GenericUpgrade
    {
        public NuteGunray() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Nute Gunray",
                type: UpgradeType.Crew,
                cost: 3,
                restriction: new FactionRestriction(Faction.Separatists),
                isLimited: true,
                abilityType: typeof(NuteGunrayCrewAbility),
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "nutegunray-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    // While you defend or perform an attack, you may spend 1 calculate token from a friendly ship at range 0-1
    // without the Independent Calculations ship ability to change 1 of your [focus] results to an [evade] or [hit] result.
    // After you defend, if there are no calculating friendly ships in the attack arc, gain 1 strain token.
    public class NuteGunrayCrewAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            AddDiceModification(
                name: HostUpgrade.UpgradeInfo.Name,
                isAvailable: IsDiceModificationAvailable,
                aiPriority: GetDiceModificationAiPriority,
                modificationType: DiceModificationType.Change,
                count: 1,
                sidesCanBeSelected: new() { DieSide.Focus },
                sideCanBeChangedTo: DieSide.Success,
                payAbilityCost: SelectShipToSpendToken
            );

            HostShip.OnAttackFinishAsDefender += CheckStrain;
        }

        public override void DeactivateAbility()
        {
            RemoveDiceModification();

            HostShip.OnAttackFinishAsDefender -= CheckStrain;
        }

        private bool IsDiceModificationAvailable()
        {
            return Combat.AttackStep is CombatStep.Attack or CombatStep.Defence
                && Combat.CurrentDiceRoll.Focuses > 0
                && TargetsForAbilityExist(FilterTargets);
        }

        private int GetDiceModificationAiPriority()
        {
            bool isUseful = Combat.AttackStep == CombatStep.Attack
                || Combat.DiceRollAttack.Successes > Combat.DiceRollDefence.Successes;

            return isUseful ? 41 : 0;
        }

        private void SelectShipToSpendToken(Action<bool> callback)
        {
            SelectTargetForAbility(
                selectTargetAction: delegate { SpendToken(callback); },
                filterTargets: FilterTargets,
                getAiPriority: GetAiPriority,
                subphaseOwnerPlayerNo: HostShip.Owner.PlayerNo,
                name: HostUpgrade.UpgradeInfo.Name,
                description: "Choose a friendly ship to spend its calculate token",
                imageSource: HostUpgrade,
                callback: delegate { callback(false); } // Is called only if skipped
            );
        }

        private bool FilterTargets(GenericShip ship)
        {
            return Tools.IsFriendly(HostShip, ship)
                && ship.Tokens.HasToken<CalculateToken>()
                && !ship.ShipAbilities.Any(a => a is IndependentCalculationsAbility)
                && HostShip.GetRangeToShip(ship) <= 1;
        }

        private int GetAiPriority(GenericShip ship)
        {
            // Prefer ships with spare tokens and ships that have already attacked
            return ship.Tokens.CountTokensByType<CalculateToken>() + (ship.IsAttackPerformed ? 10 : 0);
        }

        private void SpendToken(Action<bool> callback)
        {
            SelectShipSubPhase.FinishSelectionNoCallback();

            TargetShip.Tokens.SpendToken(typeof(CalculateToken), delegate { callback(true); });
        }

        private void CheckStrain(GenericShip ship)
        {
            if (!HostShip.IsDestroyed && !HasCalculatingFriendlyShipInAttackArc())
            {
                RegisterAbilityTrigger(TriggerTypes.OnAttackFinish, GainStrain);
            }
        }

        private bool HasCalculatingFriendlyShipInAttackArc()
        {
            return Combat.ArcForShot != null
                && HostShip.Owner.Ships.Values.Any(s =>
                    s.Tokens.HasToken<CalculateToken>()
                    && new ShotInfoArc(Combat.Attacker, s, Combat.ArcForShot).InArc
                );
        }

        private void GainStrain(object sender, EventArgs e)
        {
            Messages.ShowInfo($"{HostUpgrade.UpgradeInfo.Name}: No calculating friendly ships in the attack arc, {HostShip.PilotInfo.PilotName} gains 1 strain token");
            HostShip.Tokens.AssignToken(typeof(StrainToken), Triggers.FinishTrigger);
        }
    }
}
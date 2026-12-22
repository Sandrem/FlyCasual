using Abilities.SecondEdition;
using ActionsList;
using Content;
using Ship;
using SubPhases;
using System;
using Tokens;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class Sarnath : GenericUpgrade
    {
        public Sarnath() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Sarnath",
                type: UpgradeType.TacticalRelay,
                cost: 4,
                restriction: new FactionRestriction(Faction.Separatists),
                isLimited: true,
                isSolitary: true,
                charges: 3,
                regensCharges: true,
                abilityType: typeof(SarnathAbility),
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "sarnath-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    /// <summary>
    /// After a friendly ship at range 0-3 with [Calculate] on its action bar performs an attack, if the attack missed,
    /// you may spend 1[charge]. If you do, a friendly ship at range 0-1 of the attacker may gain a calculate token. 
    /// </summary>
    public class SarnathAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            GenericShip.OnAttackMissedAsAttackerGlobal += CheckAbility;
        }

        public override void DeactivateAbility()
        {
            GenericShip.OnAttackMissedAsAttackerGlobal -= CheckAbility;
        }

        private void CheckAbility()
        {
            if (HostUpgrade.State.Charges > 0
                && Tools.IsFriendly(HostShip, Combat.Attacker)
                && HostShip.GetRangeToShip(Combat.Attacker) <= 3
                && Combat.Attacker.ActionBar.HasAction(typeof(CalculateAction)))
            {
                RegisterAbilityTrigger(TriggerTypes.OnAttackMissed, AskSelectShip);
            }
        }

        private void AskSelectShip(object sender, EventArgs e)
        {
            SelectTargetForAbility(
                selectTargetAction: AssignCalculateToken,
                filterTargets: FilterTargets,
                getAiPriority: GetAiPriority,
                subphaseOwnerPlayerNo: HostShip.Owner.PlayerNo,
                name: HostUpgrade.UpgradeInfo.Name,
                description: "You may spend 1 charge. If you do, choose a friendly ship at range 0-1 of the attacker to gain a calculate token.",
                imageSource: HostUpgrade
            );
        }

        private bool FilterTargets(GenericShip ship)
        {
            return Tools.IsFriendly(HostShip, ship) && Combat.Attacker.GetRangeToShip(ship) <= 1;
        }

        private int GetAiPriority(GenericShip ship)
        {
            int result = ship.PilotInfo.Cost;

            if (!ship.IsAttackPerformed) result += 100;
            if (!ship.Tokens.HasToken<CalculateToken>()) result += 50;

            return result;
        }

        private void AssignCalculateToken()
        {
            SelectShipSubPhase.FinishSelectionNoCallback();

            HostUpgrade.State.SpendCharge();

            Messages.ShowInfo($"{HostUpgrade.UpgradeInfo.Name}: {TargetShip.PilotInfo.PilotName} gains a calculate token");
            TargetShip.Tokens.AssignToken(typeof(CalculateToken), Triggers.FinishTrigger);
        }
    }
}

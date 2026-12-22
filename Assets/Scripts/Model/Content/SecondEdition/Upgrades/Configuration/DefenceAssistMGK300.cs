using Actions;
using ActionsList;
using Content;
using Ship;
using Ship.SecondEdition.TIERbHeavy;
using Ship.SecondEdition.TIERbHeavyFO;
using System.Collections.Generic;
using System.Linq;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class DefenceAssistMGK300 : GenericUpgrade
    {
        public DefenceAssistMGK300() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                "Defense-Assist MGK-300",
                UpgradeType.Configuration,
                cost: 5,
                addActions: new List<ActionInfo>()
                {
                    new(typeof(CalculateAction)),
                    new(typeof(ReinforceAction))
                },
                addActionLink: new LinkedActionInfo(typeof(ReinforceAction), typeof(CalculateAction), ActionColor.White),
                restriction: new ShipRestriction(typeof(TIERbHeavy),
                    typeof(TIERbHeavyFO)),
                abilityType: typeof(Abilities.SecondEdition.DefenceAssistMGK300Ability),
                legalityInfo: new List<Legality> { Legality.XWA }
            );

            NameCanonical = "defenceassistmgk300-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    /// <summary>
    /// While you defend, during the Neutralize Results step, if you are reinforced and the attacker is in the [full front arc] or [full rear arc] matching your reinforce token, 
    /// you may change 1 of the attacker's [crit] results to a [hit] result.
    /// </summary>
    public class DefenceAssistMGK300Ability : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnGenerateDiceModificationsCompareResults += AddDefenceAssistDiceModification;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnGenerateDiceModificationsCompareResults -= AddDefenceAssistDiceModification;
        }

        private void AddDefenceAssistDiceModification(GenericShip ship)
        {
            GenericAction action = new GenericAction
            {
                Name = HostUpgrade.UpgradeInfo.Name,
                DiceModificationName = HostUpgrade.UpgradeInfo.Name,
                ImageUrl = HostUpgrade.ImageUrl,
                HostShip = HostShip,
                Source = HostUpgrade,
                DiceModificationTiming = DiceModificationTimingType.CompareResults,
                CheckDiceModificationAvailable = CheckConditions,
                GenerateDiceModificationAiPriority = () => 100,
                DoDiceModification = callback =>
                {
                    Combat.DiceRollAttack.ChangeOne(DieSide.Crit, DieSide.Success);
                    Combat.DiceRollDefence.UpdateDiceCompareHelperPrediction();
                    callback();
                }
            };
            ship.AddAvailableDiceModificationOwn(action);
        }

        private bool CheckConditions()
        {
            return Combat.Defender == HostShip
                && HostShip.IsReinforcedAgainstShip(Combat.Attacker)
                && Combat.DiceRollAttack.DiceList.Any(die => die.Side == DieSide.Crit && !die.CannotBeModified);
        }
    }
}
using Actions;
using ActionsList;
using BoardTools;
using Content;
using Remote;
using Ship;
using System;
using System.Collections.Generic;
using Tokens;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class TargetAssistMGK300 : GenericUpgrade
    {
        public TargetAssistMGK300() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                "Target-Assist MGK-300",
                UpgradeType.Configuration,
                cost: 0,
                addActions: new List<ActionInfo>()
                {
                    new ActionInfo(typeof(CalculateAction)),
                    new ActionInfo(typeof(RotateArcAction))
                },
                addActionLink: new LinkedActionInfo(typeof(RotateArcAction), typeof(CalculateAction), ActionColor.White),
                restriction: new ShipRestriction(typeof(Ship.SecondEdition.TIERbHeavy.TIERbHeavy), typeof(Ship.SecondEdition.TIERbHeavyFO.TIERbHeavyFO)),
                abilityType: typeof(Abilities.SecondEdition.TargetAssistMGK300Ability),
                legalityInfo: new() { Legality.StandardLegal, Legality.ExtendedLegal }
            );
        }
    }

    public class TargetAssistMGK300XWA : TargetAssistMGK300
    {
        public TargetAssistMGK300XWA() : base()
        {
            UpgradeInfo.Cost = 2;
            UpgradeInfo.LegalityInfo = new() { Legality.XWA };
        }
    }
}

namespace Abilities.SecondEdition
{
    public class TargetAssistMGK300Ability : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnCombatActivation += RegisterAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnCombatActivation -= RegisterAbility;
        }

        private void RegisterAbility(GenericShip ship)
        {
            RegisterAbilityTrigger(TriggerTypes.OnCombatActivation, CheckConditions);
        }

        private void CheckConditions(object sender, EventArgs e)
        {
            if (!HostShip.IsStressed && !HostShip.Tokens.HasGreenTokens)
            {
                int shipsToGetTokens = CountShipsToGetTokens();
                int tokensToAssign = Math.Min(shipsToGetTokens, 2);
                if (tokensToAssign > 0) Messages.ShowInfo("Target-Assist MGK-300: " + HostShip.PilotInfo.PilotName + " gains " + tokensToAssign + " Calculate token(s))");
                HostShip.Tokens.AssignTokens(CreateCalculateToken, tokensToAssign, Triggers.FinishTrigger);
            }
            else
            {
                Triggers.FinishTrigger();
            }
        }

        private int CountShipsToGetTokens()
        {
            int result = 0;

            foreach (GenericShip enemyShip in HostShip.Owner.EnemyShips.Values)
            {
                if (enemyShip is GenericRemote) continue;

                ShotInfo shotInfo = new ShotInfo(HostShip, enemyShip, HostShip.PrimaryWeapons);
                if (shotInfo.InArc && shotInfo.Range >= 2 && shotInfo.Range <= 3)
                {
                    result++;
                }
            }

            return result;
        }

        private GenericToken CreateCalculateToken()
        {
            return new CalculateToken(HostShip);
        }
    }
}
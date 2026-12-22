using ActionsList;
using Content;
using Ship;
using SubPhases;
using System;
using System.Collections.Generic;
using System.Linq;
using Tokens;
using Upgrade;

namespace Ship.SecondEdition.TIERbHeavyFO
{
    public class Pulse : TIERbHeavyFO
    {
        public Pulse() : base()
        {
            PilotInfo = new PilotCardInfo25
            (
                "Pulse",
                "Fierce Opportunist",
                Faction.FirstOrder,
                3,
                10,
                11,
                isLimited: true,
                abilityType: typeof(Abilities.SecondEdition.PulseAbility),
                extraUpgradeIcons: new List<UpgradeType>()
                {
                    UpgradeType.Gunner,
                    UpgradeType.Modification,
                    UpgradeType.Cannon,
                    UpgradeType.Cannon,
                    UpgradeType.Tech,
                    UpgradeType.Configuration
                },
                tags: new List<Tags>
                {
                    Tags.Tie
                },
                seImageNumber: 100,
                legality: new List<Legality> { Legality.XWA }
            );

            PilotNameCanonical = "pulse-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class PulseAbility : GenericAbility
    {
        // Before you engage, you may spend 1 reinforce token. If you do, you may perform an action from your action bar.

        public override void ActivateAbility()
        {
            HostShip.OnCombatActivation += PulseActionEffect;
        }
        public override void DeactivateAbility()
        {
            HostShip.OnCombatActivation -= PulseActionEffect;
        }

        private void PulseActionEffect(GenericShip ship)
        {
            if (!HostShip.IsReinforced || HostShip.IsStressed) return;

            RegisterAbilityTrigger(TriggerTypes.OnCombatActivation, AskToUsePulseAbility);
        }

        private void AskToUsePulseAbility(object sender, EventArgs e)
        {
            AskToUseAbility(descriptionShort: "Pulse",
                descriptionLong: "You may spend your Reinforce token to perform an action",
                useByDefault: HaveAllEnemiesFiredAlready,
                useAbility: DoPulseAbility,
                showAlwaysUseOption: false,
                showSkipButton: true,
                imageHolder: HostShip);
        }

        private bool HaveAllEnemiesFiredAlready()
        {
            return !HostShip.Owner.EnemyShips.Values.Any(s => !s.IsAttackPerformed && s.GetAllWeapons().Any(w => w.IsShotAvailable(HostShip)));
        }

        private void DoPulseAbility(object sender, EventArgs e)
        {
            if (HostShip.Tokens.GetTokens<GenericReinforceToken>().Count == 1)
            {
                SpendReinforceToken(HostShip.Tokens.GetTokens<GenericReinforceToken>().FirstOrDefault());
            }
            else
            {
                AskToSelectReinforceToken();
            }
        }

        private void AskToSelectReinforceToken()
        {
            SelectReinforceTokenSubPhase subPhase = (SelectReinforceTokenSubPhase)Phases.StartTemporarySubPhaseNew(
                "Select Reinforce Token",
                typeof(SelectReinforceTokenSubPhase),
                DecisionSubPhase.ConfirmDecision
            );
            subPhase.DescriptionShort = "Pulse";
            subPhase.DescriptionLong = "Select a Reinforce token to spend";
            subPhase.ImageSource = HostShip;
            subPhase.RequiredPlayer = HostShip.Owner.PlayerNo;

            foreach (GenericReinforceToken token in HostShip.Tokens.GetTokens<GenericReinforceToken>())
            {
                subPhase.AddDecision(token is ReinforceAftToken ? "Aft" : "Fore", delegate { SpendReinforceToken(token); });
            }

            subPhase.Start();
        }

        private void SpendReinforceToken(GenericReinforceToken token)
        {
            HostShip.Tokens.SpendToken(token, PerformFreeAction);
        }

        private void PerformFreeAction()
        {
            List<GenericAction> actions = HostShip.GetAvailableActions();

            HostShip.AskPerformFreeAction(
                freeActions: actions,
                callback: DecisionSubPhase.ConfirmDecision,
                descriptionShort: HostShip.PilotInfo.PilotName,
                descriptionLong: "You may perform an action",
                imageHolder: HostShip
            );
        }

        private class SelectReinforceTokenSubPhase : DecisionSubPhase { }
    }
}


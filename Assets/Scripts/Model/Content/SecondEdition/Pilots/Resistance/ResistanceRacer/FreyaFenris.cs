using Abilities.SecondEdition;
using ActionsList;
using Content;
using SubPhases;
using System;
using Tokens;
using Upgrade;

namespace Ship.SecondEdition.ResistanceRacer
{
    public class FreyaFenris : ResistanceRacerRed
    {
        public FreyaFenris() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Freya Fenris",
                pilotTitle: "Red Ace",
                faction: Faction.Resistance,
                initiative: 4,
                cost: 9,
                loadoutValue: 10,
                isLimited: true,
                abilityType: typeof(FreyaFenrisAbility),
                charges: 2,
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

            PilotNameCanonical = "freyafenris-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    /// <summary>
    /// At the start of the Engagement Phase, if you are stressed, you may spend 1[charge]. If you do, you may remove 1 stress token to perform a [roll] action.
    /// </summary>
    public class FreyaFenrisAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            Phases.Events.OnCombatPhaseStart_Triggers += CheckStress;
        }

        public override void DeactivateAbility()
        {
            Phases.Events.OnCombatPhaseStart_Triggers -= CheckStress;
        }

        private void CheckStress()
        {
            if (CanUseAbility())
            {
                RegisterAbilityTrigger(TriggerTypes.OnCombatPhaseStart, AskSpendCharge);
            }
        }

        private bool CanUseAbility()
        {
            return HostShip.IsStressed && HostShip.State.Charges > 0 && CanAttemptBarrelRoll();
        }

        // The barrel roll may fail, but it must be possible to attempt it after 1 stress token is removed
        private bool CanAttemptBarrelRoll()
        {
            BarrelRollAction action = new()
            {
                HostShip = HostShip,
                CanBePerformedWhileStressed = HostShip.Tokens.CountTokensByType<StressToken>() == 1
            };

            return !HostShip.IsAlreadyExecutedAction(action) && HostShip.CanPerformFreeAction(action);
        }

        private void AskSpendCharge(object sender, EventArgs e)
        {
            // Another ability may have changed the situation since this trigger was registered
            if (!CanUseAbility())
            {
                Triggers.FinishTrigger();
                return;
            }

            AskToUseAbility(
                descriptionShort: HostShip.PilotInfo.PilotName,
                descriptionLong: "Spend 1 charge to remove 1 stress and perform a roll action?",
                useByDefault: AlwaysUseByDefault,
                useAbility: SpendCharge,
                imageHolder: HostShip
            );
        }

        private void SpendCharge(object sender, EventArgs e)
        {
            HostShip.SpendCharge();
            HostShip.Tokens.RemoveToken(HostShip.Tokens.GetToken<StressToken>(), PerformBarrelRollAction);
        }

        private void PerformBarrelRollAction()
        {
            // At the start of the Engagement Phase another ship may be active
            Selection.ChangeActiveShip(HostShip);

            HostShip.AskPerformFreeAction(
                freeAction: new BarrelRollAction() { HostShip = HostShip },
                callback: DecisionSubPhase.ConfirmDecision,
                descriptionShort: HostShip.PilotInfo.PilotName,
                descriptionLong: "You must attempt a barrel roll action.",
                imageHolder: HostShip,
                isForced: true
            );
        }
    }
}
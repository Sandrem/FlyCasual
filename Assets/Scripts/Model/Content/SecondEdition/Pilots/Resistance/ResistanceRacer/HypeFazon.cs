using MainPhases;
using Abilities.SecondEdition;
using ActionsList;
using Content;
using Ship;
using Upgrade;

namespace Ship.SecondEdition.ResistanceRacer
{
    public class HypeFazon : ResistanceRacerGreen
    {
        public HypeFazon() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Hype Fazon",
                pilotTitle: "Green Ace",
                faction: Faction.Resistance,
                initiative: 6,
                cost: 12,
                loadoutValue: 24,
                isLimited: true,
                charges: 1,
                regensCharges: 1,
                abilityType: typeof(HypeFazonAbility),
                extraUpgradeIcons: new()
                {
                    UpgradeType.Talent,
                    UpgradeType.Talent,
                    UpgradeType.Astromech,
                    UpgradeType.Modification,
                    UpgradeType.Modification,
                    UpgradeType.Missile,
                    UpgradeType.Tech
                },
                legality: new() { Legality.XWA }
            );

            PilotNameCanonical = "hypefazon-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class HypeFazonAbility : GenericAbility, IModifyPilotSkill
    {
        // After you perform a [boost] or [roll] action, you must spend 1[charge], if able.
        // During the Engagement Phase, if your [charge] is active, treat your initiative value as 3.

        private bool isInitiativeModified;
        private bool isActivationOverridden;

        public override void ActivateAbility()
        {
            HostShip.OnActionIsPerformed += CheckSpendCharge;
            Phases.Events.OnCombatPhaseStart_NoTriggers += ApplyInitiative;
            Phases.Events.OnCombatPhaseEnd_NoTriggers += RemoveInitiative;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnActionIsPerformed -= CheckSpendCharge;
            Phases.Events.OnCombatPhaseStart_NoTriggers -= ApplyInitiative;
            Phases.Events.OnCombatPhaseEnd_NoTriggers -= RemoveInitiative;
            RemoveInitiative();
        }

        private void CheckSpendCharge(GenericAction action)
        {
            // "Must", so no prompt is needed
            if ((action is BoostAction || action is BarrelRollAction) && HostShip.State.Charges > 0)
            {
                HostShip.SpendCharge();
                if (isInitiativeModified) RestoreInitiativeDuringEngagement();
            }
        }

        private void ApplyInitiative()
        {
            if (HostShip.State.Charges > 0)
            {
                Messages.ShowInfo($"{HostShip.PilotInfo.PilotName} engages at initiative 3");
                HostShip.State.AddPilotSkillModifier(this);
                isInitiativeModified = true;
            }
        }

        private void RestoreInitiativeDuringEngagement()
        {
            RemoveInitiative();

            // If the window of the restored initiative is already passed, engage at the current initiative instead of losing the engagement
            if (!HostShip.IsAttackPerformed && CombatPhase.LastInitiative < HostShip.State.Initiative)
            {
                HostShip.State.CombatActivationAtInitiative = CombatPhase.LastInitiative;
                isActivationOverridden = true;
            }
        }

        private void RemoveInitiative()
        {
            if (isInitiativeModified)
            {
                HostShip.State.RemovePilotSkillModifier(this);
                isInitiativeModified = false;
            }

            if (isActivationOverridden)
            {
                HostShip.State.CombatActivationAtInitiative = -1;
                isActivationOverridden = false;
            }
        }

        public void ModifyPilotSkill(ref int pilotSkill)
        {
            pilotSkill = 3;
        }
    }
}
using Content;
using Ship;
using SubPhases;
using System.Collections.Generic;
using Tokens;
using Upgrade;

namespace Ship.SecondEdition.TIEFoFighter
{
    public class Muse : TIEFoFighter
    {
        public Muse() : base()
        {
            PilotInfo = new PilotCardInfo25
            (
                "\"Muse\"",
                "Epsilon Leader",
                Faction.FirstOrder,
                2,
                3,
                9,
                isLimited: true,
                abilityType: typeof(Abilities.SecondEdition.MuseAbility),
                extraUpgradeIcons: new List<UpgradeType>()
                {
                    UpgradeType.Tech,
                    UpgradeType.Modification
                },
                tags: new List<Tags>
                {
                    Tags.Tie
                },
                legality: new List<Legality> { Legality.StandardLegal, Legality.ExtendedLegal }
            );
        }
    }

    public class MuseXWA : Muse
    {
        public MuseXWA() : base()
        {
            (PilotInfo as PilotCardInfo25).Cost = 8;
            (PilotInfo as PilotCardInfo25).LoadoutValue = 13;
            (PilotInfo as PilotCardInfo25).ExtraUpgrades = new List<UpgradeType>
            {
                UpgradeType.Talent,
                UpgradeType.Sensor,
                UpgradeType.Modification,
                UpgradeType.Tech
            };
            (PilotInfo as PilotCardInfo25).LegalityInfo = new List<Legality> { Legality.XWA };
        }
    }
}

namespace Abilities.SecondEdition
{
    public class MuseAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            Phases.Events.OnCombatPhaseStart_Triggers += TryRegisterMuseAbility;
        }

        public override void DeactivateAbility()
        {
            Phases.Events.OnCombatPhaseStart_Triggers -= TryRegisterMuseAbility;
        }

        protected virtual void TryRegisterMuseAbility()
        {
            if (TargetsForAbilityExist(FilterTargetsOfAbility))
            {
                RegisterAbilityTrigger(TriggerTypes.OnCombatPhaseStart, AskSelectShip);
            }
        }

        protected virtual void AskSelectShip(object sender, System.EventArgs e)
        {
            Selection.ChangeActiveShip(HostShip);

            SelectTargetForAbility(
                TryRemoveStress,
                FilterTargetsOfAbility,
                GetAiPriorityOfTarget,
                HostShip.Owner.PlayerNo,
                HostShip.PilotInfo.PilotName,
                "Choose a ship to remove 1 Stress token from it",
                HostShip
            );
        }

        protected bool FilterTargetsOfAbility(GenericShip ship)
        {
            return FilterByTargetType(
                ship, new List<TargetTypes>() { TargetTypes.This, TargetTypes.OtherFriendly })
                && FilterTargetsByRange(ship, 0, 1);
        }

        protected int GetAiPriorityOfTarget(GenericShip ship)
        {
            return ship.Tokens.CountTokensByType(typeof(StressToken));
        }

        private void TryRemoveStress()
        {
            DecisionSubPhase.ConfirmDecisionNoCallback();

            if (TargetShip.Tokens.HasToken<StressToken>())
            {
                TargetShip.Tokens.RemoveToken(typeof(StressToken), Triggers.FinishTrigger);
            }
            else
            {
                Triggers.FinishTrigger();
            }
        }
    }
}
using Abilities.SecondEdition;
using ActionsList;
using Content;
using Remote;
using Ship;
using SubPhases;
using System;
using System.Collections.Generic;
using Upgrade;

namespace Ship.SecondEdition.TIERbHeavyFO
{
    public class Disruptor : TIERbHeavyFO
    {
        public Disruptor() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "\"Disruptor\"",
                pilotTitle: "Frequency Jammer",
                faction: Faction.FirstOrder,
                initiative: 4,
                cost: 11,
                loadoutValue: 21,
                isLimited: true,
                abilityType: typeof(DisruptorAbility),
                charges: 3,
                regensCharges: 1,
                tags: new List<Tags>() 
                { 
                    Tags.Tie 
                },
                extraUpgradeIcons: new()
                {
                    UpgradeType.Talent,
                    UpgradeType.Gunner,
                    UpgradeType.Modification,
                    UpgradeType.Cannon,
                    UpgradeType.Cannon,
                    UpgradeType.Tech,
                    UpgradeType.Configuration
                },
                legality: new() { Legality.XWA }
            );

            PilotNameCanonical = "disruptor-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    // During the System Phase, you may spend 3[charges].
    // While all your [charges] are inactive, ships at range 0-1 of you cannot be coordinated or gain jam tokens, and ships may not acquire new locks on them.

    public class DisruptorAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnSystemsPhaseStart += CheckUseCharges;
            GenericShip.OnActionTargetIsAllowedGlobal += CheckTargetIsAllowed;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnSystemsPhaseStart -= CheckUseCharges;
            GenericShip.OnActionTargetIsAllowedGlobal -= CheckTargetIsAllowed;
        }

        private void CheckUseCharges(GenericShip ship)
        {
            if (HostShip.State.Charges == 3)
            {
                RegisterAbilityTrigger(TriggerTypes.OnSystemsPhaseStart, AskUseCharges);
            }
        }

        private void AskUseCharges(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostShip.PilotInfo.PilotName,
                descriptionLong: "Spend 3 charges?",
                useByDefault: NeverUseByDefault,
                useAbility: SpendCharges,
                imageHolder: HostShip
            );
        }

        private void SpendCharges(object sender, EventArgs e)
        {
            HostShip.SpendCharges(3);
            DecisionSubPhase.ConfirmDecision();
        }

        private void CheckTargetIsAllowed(GenericShip ship, GenericAction action, ref bool isAllowed)
        {
            if (isAllowed // Verify they could be a valid target first
                && HostShip.State.Charges == 0
                && ship is not GenericRemote
                && HostShip.GetRangeToShip(ship) <= 1
                && (action is JamAction || action is CoordinateAction || action is TargetLockAction))
            {
                isAllowed = false;
            }
        }
    }
}

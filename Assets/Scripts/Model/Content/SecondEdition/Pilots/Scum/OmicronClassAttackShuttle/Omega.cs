using Abilities.SecondEdition;
using Content;
using Movement;
using Ship;
using SubPhases;
using System;
using System.Collections.Generic;
using Tokens;
using Upgrade;

namespace Ship.SecondEdition.OmicronClassAttackShuttle
{
    public class Omega : OmicronClassAttackShuttle
    {
        public Omega() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Omega",
                pilotTitle: "Curious Mind",
                faction: Faction.Scum,
                initiative: 1,
                cost: 14,
                loadoutValue: 14,
                isLimited: true,
                abilityType: typeof(OmegaAbility),
                charges: 2,
                regensCharges: 1,
                extraUpgradeIcons: new()
                {
                    UpgradeType.Crew,
                    UpgradeType.Crew,
                    UpgradeType.Gunner,
                    UpgradeType.Modification,
                    UpgradeType.Title
                },
                tags: new() {
                    Tags.Clone,
                    Tags.BadBatch
                },
                legality: new List<Legality>() { Legality.XWA }
            );

            PilotNameCanonical = "omega-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class OmegaAbility : GenericAbility
    {
        //After you reveal a speed 3 turn ([hard turn left] or [hard turn right]) maneuver,
        //you may spend 2[charges] and gain 1 deplete token to perform it as a white Tallon Roll ([tallon roll left] or [tallon roll right]) in the same direction.
        public override void ActivateAbility()
        {
            HostShip.OnManeuverIsRevealed += CheckAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnManeuverIsRevealed -= CheckAbility;
        }

        private void CheckAbility(GenericShip ship)
        {
            if (HostShip.State.Charges >= 2 && HostShip.AssignedManeuver.Speed == 3 && HostShip.AssignedManeuver.Bearing == ManeuverBearing.Turn)
            {
                RegisterAbilityTrigger(TriggerTypes.OnManeuverIsRevealed, AskUseOmegaAbility);
            }
        }

        private void AskUseOmegaAbility(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostShip.PilotInfo.PilotName,
                descriptionLong: "Spend 2 charges and gain a deplete token to treat your turn as a white Tallon Roll in the same direction?",
                useByDefault: NeverUseByDefault,
                useAbility: PayCostsAndPerformTallonRoll,
                imageHolder: HostShip,
                requiredPlayer: HostShip.Owner.PlayerNo
            );
        }

        private void PayCostsAndPerformTallonRoll(object sender, EventArgs e)
        {
            HostShip.SpendCharges(2);

            HostShip.Tokens.AssignToken(new DepleteToken(HostShip), PerformTallonRoll);
        }

        private void PerformTallonRoll()
        {
            HostShip.SetAssignedManeuver(new TallonRollMovement(HostShip.AssignedManeuver.Speed, HostShip.AssignedManeuver.Direction, ManeuverBearing.TallonRoll, MovementComplexity.Normal));

            DecisionSubPhase.ConfirmDecision();
        }
    }
}
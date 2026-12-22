using Abilities.SecondEdition;
using Content;
using Ship;
using SubPhases;
using System;
using Tokens;
using Upgrade;

namespace Ship.SecondEdition.TIERbHeavyFO
{
    public class Screech : TIERbHeavyFO
    {
        public Screech() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "\"Screech\"",
                pilotTitle: "IK-0016",
                faction: Faction.FirstOrder,
                initiative: 1,
                cost: 10,
                loadoutValue: 18,
                isLimited: true,
                abilityType: typeof(ScreechAbility),
                tags: new()
                {
                    Tags.Tie
                },
                extraUpgradeIcons: new()
                {
                    UpgradeType.Gunner,
                    UpgradeType.Modification,
                    UpgradeType.Cannon,
                    UpgradeType.Cannon,
                    UpgradeType.Tech,
                    UpgradeType.Configuration
                },
                legality: new() { Legality.XWA }
            );

            PilotNameCanonical = "screech-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class ScreechAbility : GenericAbility
    {
        // After an enemy ship overlaps you, you may gain 1 strain token. If you do, that ship gains 1 strain token.

        GenericShip bumpingEnemyShip = null;

        public override void ActivateAbility()
        {
            HostShip.OnMovementBumped += RegisterAskGainStrain;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnMovementBumped -= RegisterAskGainStrain;
        }

        private void RegisterAskGainStrain(GenericShip ship)
        {
            if (!Tools.IsFriendly(HostShip, ship))
            {
                bumpingEnemyShip = ship;
                RegisterAbilityTrigger(TriggerTypes.OnMovementExecuted, AskGainStrain);
            }
        }

        private void AskGainStrain(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostShip.PilotInfo.PilotName,
                descriptionLong: $"Gain 1 strain to assign 1 strain to {bumpingEnemyShip.PilotInfo.PilotName}",
                useByDefault: NeverUseByDefault, // TODO, when should AI use this?
                useAbility: GainAndAssignStrain,
                imageHolder: HostShip,
                requiredPlayer: HostShip.Owner.PlayerNo
            );
        }

        private void GainAndAssignStrain(object sender, EventArgs e)
        {
            AssignStrain(HostShip, delegate { AssignStrain(bumpingEnemyShip, DecisionSubPhase.ConfirmDecision); });
        }

        private void AssignStrain(GenericShip target, Action callback)
        {
            target.Tokens.AssignToken(new StrainToken(HostShip), callback);
        }
    }
}
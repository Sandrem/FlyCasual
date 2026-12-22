using Abilities.SecondEdition;
using Content;
using Ship;
using SubPhases;
using System;
using System.Collections.Generic;
using System.Linq;
using Tokens;
using Upgrade;

namespace Ship.SecondEdition.ResistanceRacer
{
    public class BoKeevil : ResistanceRacerYellow
    {
        public BoKeevil() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Bo Keevil",
                pilotTitle: "Yellow Ace",
                faction: Faction.Resistance,
                initiative: 4,
                cost: 8,
                loadoutValue: 6,
                isLimited: true,
                charges: 2,
                regensCharges: 1,
                abilityType: typeof(BoKeevilAbility),
                extraUpgradeIcons: new()
                {
                    UpgradeType.Talent,
                    UpgradeType.Astromech,
                    UpgradeType.Modification,
                    UpgradeType.Modification,
                    UpgradeType.Missile,
                    UpgradeType.Tech
                },
                legality: new List<Legality>() { Legality.XWA }
            );

            PilotNameCanonical = "bokeevil-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class BoKeevilAbility : GenericAbility
    {
        // After you fully execute a maneuver, if there is an enemy ship at range 1, you may remove a disarm token.
        // This includes the disarm token gained from a SLAM action, which is assigned after the SLAM maneuver is executed.

        public override void ActivateAbility()
        {
            HostShip.OnMovementFinishSuccessfully += RegisterAskRemoveDisarm;
            HostShip.OnSlam += CheckSlam;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnMovementFinishSuccessfully -= RegisterAskRemoveDisarm;
            HostShip.OnSlam -= CheckSlam;
        }

        private void CheckSlam()
        {
            if (HostShip.CheckSuccessOfManeuver()) RegisterAskRemoveDisarm(TriggerTypes.OnSlam);
        }

        private void RegisterAskRemoveDisarm(GenericShip ship)
        {
            RegisterAskRemoveDisarm(TriggerTypes.OnMovementFinish);
        }

        private void RegisterAskRemoveDisarm(TriggerTypes triggerType)
        {
            if (HostShip.Owner.AnotherPlayer.Ships.Values.Any(s => HostShip.GetRangeToShip(s) == 1) && HostShip.Tokens.GetTokens<WeaponsDisabledToken>().Count > 0)
            {
                RegisterAbilityTrigger(triggerType, AskRemoveDisarm);
            }
        }

        private void AskRemoveDisarm(object sender, EventArgs e)
        {
            if (alwaysUseAbility)
            {
                RemoveDisarm(Triggers.FinishTrigger);
            }
            else
            {
                AskToUseAbility(
                    descriptionShort: HostShip.PilotInfo.PilotName,
                    descriptionLong: "Remove a disarm token?",
                    useByDefault: AlwaysUseByDefault,
                    useAbility: RemoveDisarm,
                    showAlwaysUseOption: true,
                    imageHolder: HostShip,
                    requiredPlayer: HostShip.Owner.PlayerNo
                );
            }
        }

        private void RemoveDisarm(object sender, EventArgs e)
        {
            RemoveDisarm(DecisionSubPhase.ConfirmDecision);
        }

        private void RemoveDisarm(Action callback)
        {
            HostShip.Tokens.RemoveToken(typeof(WeaponsDisabledToken), callback);
        }
    }
}
using Actions;
using ActionsList;
using Movement;
using Ship;
using System.Collections.Generic;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class ManeuverAssistMGK300 : GenericUpgrade
    {
        public ManeuverAssistMGK300() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                "Maneuver-Assist MGK-300",
                UpgradeType.Configuration,
                cost: 0,
                addActions: new List<ActionInfo>()
                {
                    new ActionInfo(typeof(CalculateAction)),
                    new ActionInfo(typeof(BarrelRollAction))
                },
                addActionLink: new LinkedActionInfo(typeof(BarrelRollAction), typeof(CalculateAction), ActionColor.Red),
                restriction: new ShipRestriction(typeof(Ship.SecondEdition.TIERbHeavy.TIERbHeavy), typeof(Ship.SecondEdition.TIERbHeavyFO.TIERbHeavyFO)),
                abilityType: typeof(Abilities.SecondEdition.ManeuverAssistMGK300Ability)
            );
        }
    }
}

namespace Abilities.SecondEdition
{
    public class ManeuverAssistMGK300Ability : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.AfterGetManeuverColorDecreaseComplexity += ApplyAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.AfterGetManeuverColorDecreaseComplexity -= ApplyAbility;
        }

        private void ApplyAbility(GenericShip ship, ref ManeuverHolder movement)
        {
            if (movement.Speed == ManeuverSpeed.Speed3)
            {
                if (movement.Bearing == ManeuverBearing.Straight || movement.Bearing == ManeuverBearing.Bank)
                {
                    movement.ColorComplexity = GenericMovement.ReduceComplexity(movement.ColorComplexity);
                    // Update revealed dial in UI
                    Roster.UpdateAssignedManeuverDial(HostShip, HostShip.AssignedManeuver);
                    Messages.ShowInfoToHuman("Maneuver-Assist MGK-300: Difficulty of maneuvers is reduced");
                }
            }
        }
    }
}
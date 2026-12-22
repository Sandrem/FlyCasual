using Abilities.SecondEdition;
using BoardTools;
using Content;
using Obstacles;
using Ship;
using SubPhases;
using System;
using System.Linq;
using Tokens;
using Upgrade;


namespace Ship.SecondEdition.SheathipedeIClassShuttle
{
    public class Kalani : SheathipedeIClassShuttle
    {
        public Kalani() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Kalani",
                pilotTitle: "Cold Logic",
                faction: Faction.Separatists,
                initiative: 1,
                cost: 8,
                loadoutValue: 9,
                isLimited: true,
                abilityType: typeof(KalaniSheathipedeAbility),
                charges: 2,
                extraUpgradeIcons: new()
                {
                    UpgradeType.Crew,
                    UpgradeType.Crew,
                    UpgradeType.Modification
                },
                tags: new()
                {
                    Tags.Droid
                },
                legality: new() { Legality.XWA }
            );

            PilotNameCanonical = "kalani-specialoperatives";

            ShipAbilities.Add(new NetworkCrashAbility());
            ShipInfo.ActionIcons.SwitchToDroidActions();
        }
    }
}

namespace Abilities.SecondEdition
{
    // Action: Spend 1 [Charge] and gain 1 stress token to choose an obstacle at range 0-3.
    // Place 1 DRK-1 probe droid at range 1 of the chosen obstacle, without overlapping any objects.

    public class KalaniSheathipedeAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnGenerateActions += AddKalaniAction;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnGenerateActions -= AddKalaniAction;
        }

        private void AddKalaniAction(Ship.GenericShip ship)
        {
            HostShip.AddAvailableAction(
                new ActionsList.SecondEdition.KalaniDeployProbeAction()
                {
                    HostShip = HostShip,
                    ImageUrl = HostShip.ImageUrl
                }
            );
        }
    }
}

namespace ActionsList.SecondEdition
{
    public class KalaniDeployProbeAction : GenericAction
    {
        private Action FinishAction;
        private GenericObstacle ChosenObstacle;

        public KalaniDeployProbeAction()
        {
            Name = DiceModificationName = "Deploy DRK-1 Probe Droid";
        }

        public override bool IsActionAvailable()
        {
            return HostShip.State.Charges > 0
                && ObstaclesManager.GetPlacedObstacles().Any(IsObstacleInRange);
        }

        public override int GetActionPriority()
        {
            return 0; // The AI doesn't know how to place remotes yet
        }

        public override void ActionTake()
        {
            FinishAction = Phases.CurrentSubPhase.CallBack;
            ChosenObstacle = null;

            HostShip.SpendCharge();
            HostShip.Tokens.AssignToken(typeof(StressToken), StartSelectObstacle);
        }

        private bool IsObstacleInRange(GenericObstacle obstacle)
        {
            return new ShipObstacleDistance(HostShip, obstacle).Range <= 3;
        }

        private void StartSelectObstacle()
        {
            SelectObstacleSubPhase subphase = Phases.StartTemporarySubPhaseNew<SelectObstacleSubPhase>(
                "Kalani: choose obstacle",
                StartPlaceRemote
            );

            subphase.PrepareByParameters(
                selectTargetAction: OnObstacleSelected,
                filterTargets: IsObstacleInRange,
                subphaseOwnerPlayerNo: HostShip.Owner.PlayerNo,
                showSkipButton: false,
                abilityName: HostShip.PilotInfo.PilotName,
                description: "Choose an obstacle at range 0-3",
                imageSource: HostShip
            );

            subphase.Start();
        }

        private void OnObstacleSelected(GenericObstacle obstacle)
        {
            ChosenObstacle = obstacle;
            SelectObstacleSubPhase.SelectObstacle(); // finishes the subphase and calls StartPlaceRemote
        }

        private void StartPlaceRemote()
        {
            RemoteSetupSubPhase subPhase = Phases.StartTemporarySubPhaseNew<RemoteSetupSubPhase>(
                "Kalani: place DRK-1 Probe Droid",
                FinishAction
            );

            subPhase.PrepareRemoteSetup(typeof(Remote.Drk1ProbeDroid), HostShip.Owner);
            subPhase.PositionFilter = IsRemotePositionValid;

            subPhase.DescriptionShort = HostShip.PilotInfo.PilotName;
            subPhase.DescriptionLong = "Place 1 DRK-1 probe droid at range 1 of the chosen obstacle, without overlapping any objects";
            subPhase.ImageSource = HostShip;

            subPhase.Start();
        }

        private bool IsRemotePositionValid(GenericShip remote)
        {
            if (ChosenObstacle == null || new ShipObstacleDistance(remote, ChosenObstacle).Range > 1)
            {
                Messages.ShowErrorToHuman("The probe droid must be at range 1 of the chosen obstacle");
                return false;
            }

            if (OverlapsAnyObject(remote))
            {
                Messages.ShowErrorToHuman("The probe droid cannot overlap any objects");
                return false;
            }

            return true;
        }

        // RemoteSetupSubPhase refreshes this detector right before calling the position filter
        private static bool OverlapsAnyObject(GenericShip remote)
        {
            ObstaclesStayDetectorForced detector = remote.Model.GetComponentInChildren<ObstaclesStayDetectorForced>();

            return detector.OverlapsShipNow
                || detector.OverlappedRemotesNow.Any(other => other != null && other != remote)
                || detector.OverlapsAsteroidNow
                || detector.OverlappedMinesNow.Count > 0;
        }
    }
}

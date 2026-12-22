using BoardTools;
using SubPhases;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
namespace ActionsList
{

    public class BarrelRollAction : GenericAction
    {
        public bool IsThroughObstacle { get; set; }

        public BarrelRollAction()
        {
            Name = "Barrel Roll";
        }
        public ManeuverTemplate SelectedTemplate { get; set; }

        public override void ActionTake()
        {
            if (Selection.ThisShip.Owner.UsesHotacAiRules)
            {
                Phases.CurrentSubPhase.CallBack();
            }
            else
            {
                Phases.CurrentSubPhase.Pause();

                BarrelRollPlanningSubPhase subphase = Phases.StartTemporarySubPhaseNew<BarrelRollPlanningSubPhase>(
                    "Barrel Roll",
                    Phases.CurrentSubPhase.CallBack
                );
                subphase.HostAction = this;
                subphase.Start();
            }
        }

        public override void RevertActionOnFail(bool hasSecondChance = false)
        {
            // The action is skipped right after this (see SecondEdition.ActionIsFailed), so don't resume the action decision:
            // a forced action or an AI would queue a new decision command, which blocks all further commands once the action is skipped.
            Phases.FinishSubPhase(Phases.CurrentSubPhase.GetType());
        }

    }

}

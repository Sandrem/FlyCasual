using Actions;
using ActionsList;
using BoardTools;
using Bombs;
using Editions;
using Movement;
using Obstacles;
using Ship;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SubPhases
{

    public class BarrelRollPlanningSubPhase : GenericSubPhase
    {
        //Saves forward-center-bottom temporary ship bases and their collisions
        private class BarrelRollShiftData
        {
            public GameObject TemporaryShipBase { get; private set; }
            public Direction Direction { get; private set; }
            public ObstaclesStayDetectorForced Collider { get; private set; }

            public BarrelRollShiftData(Direction direction, GameObject temporaryShipBase)
            {
                Direction = direction;
                TemporaryShipBase = temporaryShipBase;
            }

            public IEnumerator CheckCollisions()
            {
                Collider = TemporaryShipBase.GetComponentInChildren<ObstaclesStayDetectorForced>();
                Collider.TheShip = (Phases.CurrentSubPhase as BarrelRollPlanningSubPhase).TheShip;
                Collider.ReCheckCollisionsStart();

                yield return Tools.WaitForFrames(3);
            }
        }

        public GenericAction HostAction { get; set; }

        public override List<GameCommandTypes> AllowedGameCommandTypes
        {
            get
            {
                return new List<GameCommandTypes>() { GameCommandTypes.PressNext };
            }
        }

        protected List<ManeuverTemplate> AvailableRepositionTemplates = new();

        List<BarrelRollShiftData> BarrelRollShiftVariants = new();

        public ObstaclesStayDetectorForced TemporaryBaseCollider
        {
            get
            {
                return BarrelRollShiftVariants.First(n => n.Direction == SelectedShift).Collider;
            }
        }
        public GameObject TemporaryShipBaseFinal;

        protected ManeuverTemplate SelectedTemplate;

        protected Direction SelectedDirectionPrimary;
        protected Direction SelectedDirectionSecondary;
        protected Direction SelectedShift;

        public bool IsTractorBeamBarrelRoll = false;
        public bool IsIgnoreObstacles = false;

        private Players.GenericPlayer controller;
        public Players.GenericPlayer Controller
        {
            get
            {
                return controller ?? TheShip.Owner;
            }
            set
            {
                controller = value;
            }
        }

        public List<ActionFailReason> BarrelRollProblems { get; private set; } = new List<ActionFailReason>();

        public bool inReposition;

        public override void Start()
        {
            Name = "Barrel Roll planning";
            IsTemporary = true;
            UpdateHelpInfo();

            StartBarrelRollPlanning();
        }

        // Core

        protected void StartBarrelRollPlanning()
        {
            AskToSelectTemplate(PerformTemplatePlanning);
        }

        public virtual void PerformTemplatePlanning()
        {
            Selection.ThisShip.CallUpdateChosenBarrelRollTemplate(ref SelectedTemplate);

            Edition.Current.BarrelRollTemplatePlanning();
        }

        public void PerformTemplatePlanningSecondEdition()
        {
            GameManagerScript.Instance.StartCoroutine(
                CheckCollisionsOfTemporaryElements(AskBarrelRollShift)
            );
        }

        private void AskBarrelRollShift()
        {
            Triggers.RegisterTrigger(new Trigger()
            {
                Name = "Barrel Roll position",
                TriggerType = TriggerTypes.OnAbilityDirect,
                TriggerOwner = Controller.PlayerNo,
                EventHandler = StartAskBarrelRollShiftSubphase
            });

            Triggers.ResolveTriggers(TriggerTypes.OnAbilityDirect, ConfirmBarrelRollPosition);
        }

        public void ConfirmBarrelRollPosition()
        {
            CheckBarrelRollThroughObstacle();
            CheckMines();
            SyncCollisions(TemporaryBaseCollider);
            DestroyTemporaryElements();

            StartRepositionExecution();
        }

        private void CheckBarrelRollThroughObstacle()
        {
            if (SelectedTemplate.Collider.OverlapsAsteroidNow || TemporaryBaseCollider.OverlapsAsteroidNow)
            {
                if (HostAction is BarrelRollAction)
                {
                    (HostAction as BarrelRollAction).IsThroughObstacle = true;
                }
            }
        }

        public void StartRepositionExecution()
        {
            StartRepositionExecutionSubphase();
        }

        // Subs

        private void AskToSelectTemplate(Action callback)
        {
            GenerateListOfAvailableTemplates();

            if (AvailableRepositionTemplates.Count > 0)
            {
                RegisterDirectionDecisionTrigger(callback);
            }
            else
            {
                //
            }
        }

        protected virtual void GenerateListOfAvailableTemplates()
        {
            List<ManeuverTemplate> allowedTemplates = Selection.ThisShip.GetAvailableBarrelRollActionTemplates(HostAction);

            foreach (ManeuverTemplate barrelRollTemplate in allowedTemplates)
            {
                AvailableRepositionTemplates.Add(barrelRollTemplate);
            }
        }

        private void RegisterDirectionDecisionTrigger(Action callback)
        {
            Triggers.RegisterTrigger(new Trigger()
            {
                Name = "Select direction and template",
                TriggerType = TriggerTypes.OnAbilityDirect,
                TriggerOwner = Controller.PlayerNo,
                EventHandler = StartSelectTemplateSubphase
            });

            Triggers.ResolveTriggers(TriggerTypes.OnAbilityDirect, callback);
        }

        protected void StartSelectTemplateSubphase(object sender, System.EventArgs e)
        {
            BarrelRollDirectionDecisionSubPhase selectBarrelRollTemplate = (BarrelRollDirectionDecisionSubPhase)Phases.StartTemporarySubPhaseNew(
                Name,
                typeof(BarrelRollDirectionDecisionSubPhase),
                Triggers.FinishTrigger
            );

            GenerateSelectTemplateDecisions(selectBarrelRollTemplate);

            selectBarrelRollTemplate.DescriptionShort = "Barrel Roll: Select template";

            selectBarrelRollTemplate.DefaultDecisionName = selectBarrelRollTemplate.GetDecisions().First().Name;

            selectBarrelRollTemplate.RequiredPlayer = Controller.PlayerNo;

            selectBarrelRollTemplate.Start();
        }

        protected virtual void GenerateSelectTemplateDecisions(DecisionSubPhase subphase)
        {
            // Straight templates
            foreach (ManeuverTemplate template in AvailableRepositionTemplates)
            {
                if (template.Bearing == ManeuverBearing.Straight)
                {
                    subphase.AddDecision(
                        "Left " + template.NameNoDirection,
                        (EventHandler)delegate
                        {
                            SelectTemplate(template, Direction.Left);
                            DecisionSubPhase.ConfirmDecision();
                        }
                    );

                    subphase.AddDecision(
                        "Right " + template.NameNoDirection,
                        (EventHandler)delegate
                        {
                            SelectTemplate(template, Direction.Right);
                            DecisionSubPhase.ConfirmDecision();
                        }
                    );
                }
            }

            // Bank templates
            ManeuverTemplate bankLeft = AvailableRepositionTemplates.FirstOrDefault(n => n.Bearing == ManeuverBearing.Bank && n.Direction == ManeuverDirection.Left);
            ManeuverTemplate bankRight = AvailableRepositionTemplates.FirstOrDefault(n => n.Bearing == ManeuverBearing.Bank && n.Direction == ManeuverDirection.Right);

            if (bankLeft != null && bankRight != null)
            {
                subphase.AddDecision(
                    "Left " + bankRight.NameNoDirection + " Forward",
                    (EventHandler)delegate
                    {
                        SelectTemplate(bankRight, Direction.Left, Direction.Top);
                        DecisionSubPhase.ConfirmDecision();
                    }
                );

                subphase.AddDecision(
                    "Right " + bankLeft.NameNoDirection + " Forward",
                    (EventHandler)delegate
                    {
                        SelectTemplate(bankLeft, Direction.Right, Direction.Top);
                        DecisionSubPhase.ConfirmDecision();
                    }
                );

                subphase.AddDecision(
                    "Left " + bankLeft.NameNoDirection + " Backwards",
                    (EventHandler)delegate
                    {
                        SelectTemplate(bankLeft, Direction.Left, Direction.Bottom);
                        DecisionSubPhase.ConfirmDecision();
                    }
                );

                subphase.AddDecision(
                    "Right " + bankRight.NameNoDirection + " Backwards",
                    (EventHandler)delegate
                    {
                        SelectTemplate(bankRight, Direction.Right, Direction.Bottom);
                        DecisionSubPhase.ConfirmDecision();
                    }
                );
            }

            // Turn templates
            ManeuverTemplate turnLeft = AvailableRepositionTemplates.FirstOrDefault(n => n.Bearing == ManeuverBearing.Turn && n.Direction == ManeuverDirection.Left);
            ManeuverTemplate turnRight = AvailableRepositionTemplates.FirstOrDefault(n => n.Bearing == ManeuverBearing.Turn && n.Direction == ManeuverDirection.Right);

            if (turnLeft != null && turnRight != null)
            {
                subphase.AddDecision(
                    "Left " + turnRight.NameNoDirection + " Forward",
                    (EventHandler)delegate
                    {
                        SelectTemplate(turnRight, Direction.Left, Direction.Top);
                        DecisionSubPhase.ConfirmDecision();
                    }
                );

                subphase.AddDecision(
                    "Right " + turnLeft.NameNoDirection + " Forward",
                    (EventHandler)delegate
                    {
                        SelectTemplate(turnLeft, Direction.Right, Direction.Top);
                        DecisionSubPhase.ConfirmDecision();
                    }
                );

                subphase.AddDecision(
                    "Left " + turnLeft.NameNoDirection + " Backwards",
                    (EventHandler)delegate
                    {
                        SelectTemplate(turnLeft, Direction.Left, Direction.Bottom);
                        DecisionSubPhase.ConfirmDecision();
                    }
                );

                subphase.AddDecision(
                    "Right " + turnRight.NameNoDirection + " Backwards",
                    (EventHandler)delegate
                    {
                        SelectTemplate(turnRight, Direction.Right, Direction.Bottom);
                        DecisionSubPhase.ConfirmDecision();
                    }
                );
            }
        }

        public void SelectTemplate(ManeuverTemplate template, Direction directionPrimary, Direction directionSecondary = Direction.None)
        {
            SelectedTemplate = template;
            SelectedDirectionPrimary = directionPrimary;
            SelectedDirectionSecondary = directionSecondary;

            if (HostAction is BarrelRollAction)
            {
                (HostAction as BarrelRollAction).SelectedTemplate = template;
            }
        }

        protected virtual IEnumerator CheckCollisionsOfTemporaryElements(Action callback)
        {
            yield return CheckTemplate();

            if (!IsColliderDataAllowed(SelectedTemplate.Collider))
            {
                CancelBarrelRoll();
            }
            else
            {
                yield return CheckPotentialFinalPositions();

                if (IsPotentialFinalPositionsAnyAllowed())
                {
                    callback();
                }
                else
                {
                    CancelBarrelRoll();
                }
            }
        }

        protected virtual void CancelBarrelRoll()
        {
            DestroyTemporaryElements(isAll: true);
            ShowInformationAboutProblems();

            WhenCancelBarrelRollWithProblems(BarrelRollProblems);
        }

        private void ShowInformationAboutProblems()
        {
            foreach (ActionFailReason problem in BarrelRollProblems)
            {
                switch (problem)
                {
                    case ActionFailReason.Bumped:
                        Messages.ShowError("Barrel Roll would cause this ship to overlap another ship");
                        break;
                    case ActionFailReason.OffTheBoard:
                        Messages.ShowError("Barrel Roll would cause this ship to leave the battlefield");
                        break;
                    case ActionFailReason.ObstacleHit:
                        Messages.ShowError("Barrel Roll would cause this ship to overlap an obstacle");
                        break;
                    default:
                        break;
                }
            }
        }

        private IEnumerator CheckTemplate()
        {
            ShowBarrelRollTemplate();

            SelectedTemplate.Collider.TheShip = TheShip;
            SelectedTemplate.Collider.ReCheckCollisionsStart();

            yield return Tools.WaitForFrames(3);
        }

        private bool IsColliderDataAllowed(ObstaclesStayDetectorForced collider, bool isBaseFinalPosition = false)
        {
            if (collider.OverlapsShipNow && isBaseFinalPosition)
            {
                BarrelRollProblems.Add(ActionFailReason.Bumped);
            }
            else if (!TheShip.IsIgnoreObstacles
                && !TheShip.IsIgnoreObstaclesDuringBarrelRoll()
                && !IsIgnoreObstacles
                && collider.OverlapsAsteroidNow
                && !TheShip.IgnoreObstacleTypes.Contains(typeof(Asteroid)))
            {
                BarrelRollProblems.Add(ActionFailReason.ObstacleHit);
            }
            else if (collider.OffTheBoardNow)
            {
                BarrelRollProblems.Add(ActionFailReason.OffTheBoard);
            }

            return BarrelRollProblems.Count == 0;
        }

        private IEnumerator CheckPotentialFinalPositions()
        {
            List<Direction> directions = new() {
                Direction.Top,
                Direction.None,
                Direction.Bottom
            };

            foreach (Direction direction in directions)
            {
                BarrelRollShiftData currentData = new(
                    direction,
                    ShowTemporaryShipBase(direction, isVisible: false)
                );

                BarrelRollShiftVariants.Add(currentData);
                yield return currentData.CheckCollisions();
            }
        }

        private bool IsPotentialFinalPositionsAnyAllowed()
        {
            bool isAllowed = false;

            foreach (BarrelRollShiftData barrelRollData in BarrelRollShiftVariants)
            {
                BarrelRollProblems = new List<ActionFailReason>();
                if (IsColliderDataAllowed(barrelRollData.Collider, isBaseFinalPosition: true))
                {
                    isAllowed = true;
                }
            }

            return isAllowed;
        }

        private void StartAskBarrelRollShiftSubphase(object sender, System.EventArgs e)
        {
            BarrelRollPositionDecisionSubPhase selectBarrelRollPosition = (BarrelRollPositionDecisionSubPhase)Phases.StartTemporarySubPhaseNew(
                 Name,
                 typeof(BarrelRollPositionDecisionSubPhase),
                 Triggers.FinishTrigger
            );

            selectBarrelRollPosition.AddDecision("Forward", delegate { SetBarrelRollPosition(Direction.Top); }, isCentered: true);
            selectBarrelRollPosition.AddDecision("Center", delegate { SetBarrelRollPosition(Direction.None); }, isCentered: true);
            selectBarrelRollPosition.AddDecision("Backwards", delegate { SetBarrelRollPosition(Direction.Bottom); }, isCentered: true);

            selectBarrelRollPosition.DescriptionShort = "Barrel Roll: Select position";

            selectBarrelRollPosition.DefaultDecisionName = "Center";

            selectBarrelRollPosition.RequiredPlayer = Controller.PlayerNo;

            selectBarrelRollPosition.ShowSkipButton = false;
            selectBarrelRollPosition.OnNextButtonIsPressed = DecisionSubPhase.ConfirmDecision;

            selectBarrelRollPosition.Start();
        }

        private void SetBarrelRollPosition(Direction direction)
        {
            SelectedShift = direction;

            foreach (BarrelRollShiftData barrelRollShiftVariant in BarrelRollShiftVariants)
            {
                ToggleTemporaryShipBaseVisibility(
                    barrelRollShiftVariant.TemporaryShipBase,
                    barrelRollShiftVariant.Direction == SelectedShift
                );
            }

            BarrelRollProblems = new List<ActionFailReason>();

            if (!IsColliderDataAllowed(TemporaryBaseCollider, isBaseFinalPosition: true))
            {
                Messages.ShowError("This final position is not valid, choose another position");
                UI.HideNextButton();
            }
            else
            {
                UI.ShowNextButton();
                UI.HighlightNextButton();
            }

            DecisionSubPhase.ResetInput();
        }

        private void ShowBarrelRollTemplate()
        {
            SelectedTemplate.ApplyTemplate(
                TheShip,
                (SelectedDirectionPrimary == Direction.Left) ? TheShip.GetLeft() : TheShip.GetRight(),
                SelectedDirectionPrimary
            );
        }

        private GameObject ShowTemporaryShipBase(Direction shiftDirection, bool isVisible = true)
        {
            GameObject prefab = (GameObject)Resources.Load(TheShip.ShipBase.TemporaryPrefabPath, typeof(GameObject));
            GameObject temporaryShipBase = MonoBehaviour.Instantiate(
                prefab,
                SelectedTemplate.GetFinalPosition(),
                SelectedTemplate.GetFinalRotation(),
                Board.GetBoard()
            );

            int directionModifier = (SelectedDirectionPrimary == Direction.Left) ? -1 : 1;

            float finalShift = 0;
            switch (shiftDirection)
            {
                case Direction.Top:
                    finalShift += (SelectedTemplate.IsSideTemplate) ? 0.5f : 0.25f;
                    break;
                case Direction.Bottom:
                    finalShift -= (SelectedTemplate.IsSideTemplate) ? 0.5f : 0.25f;
                    break;
                default:
                    break;
            }

            temporaryShipBase.transform.localEulerAngles += new Vector3(0, directionModifier * -90, 0);

            Vector3 shift = new(
                directionModifier * TheShip.ShipBase.HALF_OF_SHIPSTAND_SIZE,
                0,
                TheShip.ShipBase.HALF_OF_SHIPSTAND_SIZE + finalShift
            );
            Vector3 absPosition = temporaryShipBase.transform.TransformPoint(shift);

            temporaryShipBase.transform.position = absPosition;

            temporaryShipBase.transform.Find("ShipBase").Find("ShipStandInsert").Find("ShipStandInsertImage").Find("default").GetComponent<Renderer>().material = TheShip.Model.transform.Find("RotationHelper").Find("RotationHelper2").Find("ShipAllParts").Find("ShipBase").Find("ShipStandInsert").Find("ShipStandInsertImage").Find("default").GetComponent<Renderer>().material;
            temporaryShipBase.transform.Find("ShipBase").Find("ObstaclesStayDetector").gameObject.AddComponent<ObstaclesStayDetectorForced>();

            ToggleTemporaryShipBaseVisibility(temporaryShipBase, isVisible);

            return temporaryShipBase;
        }

        private void ToggleTemporaryShipBaseVisibility(GameObject shipBase, bool isVisible)
        {
            foreach (Renderer renderer in shipBase.GetComponentsInChildren<Renderer>())
            {
                renderer.enabled = isVisible;
            }
        }

        protected class BarrelRollDirectionDecisionSubPhase : DecisionSubPhase { }

        protected class BarrelRollPositionDecisionSubPhase : DecisionSubPhase { }

        public void WhenCancelBarrelRollWithProblems(List<ActionFailReason> barrelRollProblems)
        {
            HostAction ??= new BarrelRollAction() { HostShip = TheShip };
            Rules.Actions.ActionIsFailed(TheShip, HostAction, barrelRollProblems);
        }

        private void DestroyTemporaryElements(bool isAll = false)
        {
            foreach (BarrelRollShiftData data in BarrelRollShiftVariants)
            {
                if (data.Direction == SelectedShift && !isAll)
                {
                    TemporaryShipBaseFinal = data.TemporaryShipBase;
                }
                else
                {
                    GameObject.Destroy(data.TemporaryShipBase);
                }
            }

            BarrelRollShiftVariants = new List<BarrelRollShiftData>();
            SelectedTemplate.DestroyTemplate();
        }

        private void CheckMines()
        {
            foreach (Collider mineCollider in SelectedTemplate.Collider.OverlappedMinesNow)
            {
                GenericDeviceGameObject mineObject = mineCollider.transform.parent.GetComponent<GenericDeviceGameObject>();
                if (!TheShip.MinesHit.Contains(mineObject)) TheShip.MinesHit.Add(mineObject);
            }
        }

        private void SyncCollisions(ObstaclesStayDetectorForced collider)
        {
            TheShip.ObstaclesLanded = new List<GenericObstacle>(collider.OverlappedAsteroidsNow);
            if (!TheShip.IsIgnoreObstaclesDuringBarrelRoll())
            {
                collider.OverlappedAsteroidsNow
                    .Where((a) => !TheShip.ObstaclesHit.Contains(a)).ToList()
                    .ForEach(TheShip.ObstaclesHit.Add);
            }
        }

        protected virtual void StartRepositionExecutionSubphase()
        {
            Pause();

            TheShip.ToggleShipStandAndPeg(false);

            BarrelRollExecutionSubPhase executionSubphase = (BarrelRollExecutionSubPhase)Phases.StartTemporarySubPhaseNew(
                "Barrel Roll execution",
                typeof(BarrelRollExecutionSubPhase),
                CallBack
            );

            executionSubphase.TheShip = TheShip;
            executionSubphase.TemporaryShipBase = TemporaryShipBaseFinal;
            executionSubphase.Direction = SelectedDirectionPrimary;
            executionSubphase.IsTractorBeamBarrelRoll = IsTractorBeamBarrelRoll;

            executionSubphase.Start();
        }

        public override void Next()
        {
            Phases.CurrentSubPhase = PreviousSubPhase;
            UpdateHelpInfo();
        }

        public override bool ThisShipCanBeSelected(GenericShip ship, int mouseKeyIsPressed)
        {
            return false;
        }

        public override bool AnotherShipCanBeSelected(GenericShip anotherShip, int mouseKeyIsPressed)
        {
            return false;
        }
    }

    public class BarrelRollExecutionSubPhase : GenericSubPhase
    {
        private float progressCurrent;
        private float progressTarget;

        private float initialRotation;
        private float plannedRotation;

        private bool performingAnimation;

        public bool IsTractorBeamBarrelRoll;

        public GameObject TemporaryShipBase;
        public Direction Direction;

        public override void Start()
        {
            Name = "Barrel Roll execution";
            IsTemporary = true;
            UpdateHelpInfo();

            StartBarrelRollExecution();
        }

        private void StartBarrelRollExecution()
        {
            Rules.Collision.ClearBumps(TheShip);

            progressCurrent = 0;
            progressTarget = Vector3.Distance(TheShip.GetPosition(), TemporaryShipBase.transform.position);

            initialRotation = (TheShip.GetAngles().y < 180) ? TheShip.GetAngles().y : -(360 - TheShip.GetAngles().y);
            plannedRotation = (TemporaryShipBase.transform.eulerAngles.y - initialRotation < 180) ? TemporaryShipBase.transform.eulerAngles.y : -(360 - TemporaryShipBase.transform.eulerAngles.y);

            if (!IsTractorBeamBarrelRoll) Sounds.PlayFly(TheShip);

            performingAnimation = true;
        }

        public override void Update()
        {
            if (performingAnimation) DoBarrelRollAnimation();
        }

        private void DoBarrelRollAnimation()
        {
            float progressStep = Time.deltaTime * 0.2f * (0.5f + Options.AnimationSpeed * 10f);
            progressStep = Mathf.Min(progressStep, progressTarget - progressCurrent);
            progressCurrent += progressStep;

            TheShip.SetPosition(Vector3.MoveTowards(TheShip.GetPosition(), TemporaryShipBase.transform.position, progressStep));
            TheShip.SetRotationHelper2Angles(new Vector3(0, progressCurrent / progressTarget * (plannedRotation - initialRotation), 0));

            if (!IsTractorBeamBarrelRoll && !TheShip.IsLandedModel)
            {
                TheShip.RotateModelDuringBarrelRoll(progressCurrent / progressTarget, (Direction == Direction.Left) ? -1 : 1);
                TheShip.MoveUpwards(progressCurrent / progressTarget);
            }

            if (progressCurrent >= progressTarget)
            {
                performingAnimation = false;
                FinishReposition();
            }
        }

        protected virtual void FinishReposition()
        {
            FinishBarrelRollAnimation();
        }

        public void FinishBarrelRollAnimation()
        {
            performingAnimation = false;

            TheShip.ResetModelCenter();
            TheShip.ApplyRotationHelpers();
            TheShip.ResetRotationHelpers();
            TheShip.SetAngles(TemporaryShipBase.transform.eulerAngles);

            MonoBehaviour.DestroyImmediate(TemporaryShipBase);

            GameManagerScript Game = GameObject.Find("GameManager").GetComponent<GameManagerScript>();
            Game.Movement.CollidedWith = null;

            MovementTemplates.HideLastMovementRuler();

            TheShip.ToggleShipStandAndPeg(true);
            if (TheShip.IsLandedModel) TheShip.TogglePeg(false);

            TheShip.CallPositionIsReadyToFinish(FinishBarrelRollAnimationPart2);
        }

        protected virtual void FinishBarrelRollAnimationPart2()
        {
            Phases.FinishSubPhase(typeof(BarrelRollExecutionSubPhase));
            CallBack();
        }

        public override void Next()
        {
            Phases.CurrentSubPhase = Phases.CurrentSubPhase.PreviousSubPhase;
            Phases.CurrentSubPhase = Phases.CurrentSubPhase.PreviousSubPhase;
            UpdateHelpInfo();
        }

        public override bool ThisShipCanBeSelected(GenericShip ship, int mouseKeyIsPressed)
        {
            bool result = false;
            return result;
        }

        public override bool AnotherShipCanBeSelected(GenericShip anotherShip, int mouseKeyIsPressed)
        {
            bool result = false;
            return result;
        }
    }
}

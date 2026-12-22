using ActionsList;
using Editions;
using Mods;
using Obstacles;
using SquadBuilderNS;
using System;
using System.Collections.Generic;
using System.Linq;
using Tokens;
using UnityEngine;
using Upgrade;

namespace Ship
{
    public partial class GenericShip
    {
        public Dictionary<Faction, Type> IconicPilots;
        public ShipSoundInfo SoundInfo;

        public delegate void EventHandlerObstacleRefBool(GenericObstacle obstacle, ref bool isAllowed);

        public event EventHandlerShip OnDocked;
        public event EventHandlerShip OnUndocked;
        public event EventHandlerShip OnUndockingFinish;
        public event EventHandlerShip OnAnotherShipDocked;
        public event EventHandlerShip OnAnotherShipUndocked;

        public event EventHandlerShip OnShipIsPlaced;
        public event EventHandler OnGameStart;

        public event EventHandlerActionInt OnAiGetDiceModificationPriority;

        public event EventHandlerBool OnCanReleaseDockedShipRegular;
        public event EventHandlerBoolDirection OnOffTheBoard;

        public event EventHandlerShip OnSetupSelected;
        public static event EventHandlerShip OnSetupSelectedGlobal;
        public event EventHandlerShip OnSetupPlaced;
        public static event EventHandlerShip OnSetupPlacedGlobal;

        public event EventHandlerShipRefBool OnBullseyeArcCheck;

        public event EventHandlerShipRefBool OnTryAttackSameTeamCheck;

        public event EventHandlerShipRefVector OnGetDockingRange;

        public event EventHandlerBool OnSelectDamageCardToExpose;
        public event EventHandlerDamageCard OnFaceupDamageCardIsRepaired;

        public static event EventHandlerShipRefInt OnForceTokensAreSpent;
        public event EventHandlerObstacleRefBool OnCheckObstacleDenyAttack;

        public event EventHandlerBool OnCheckCanUseForceNow;

        public GenericShip DockingHost;

        public List<GenericShip> TwoTargetLocksOnDifferentTargetsAreAllowed = new();
        public List<GenericShip> TwoTargetLocksOnSameTargetsAreAllowed = new();


        private string imageUrl;
        public string ImageUrl
        {
            get
            {
                return imageUrl ?? ImageUrls.GetImageUrl(this);
            }
            set
            {
                imageUrl = value;
            }
        }

        public string ShipImageUrl { get; protected set; }

        public string ManeuversImageUrl { get; protected set; }

        public bool IsHidden { get; protected set; }
        public bool IsHiddenSquadbuilderOnly { get; protected set; }

        public bool IsWIP { get; protected set; }

        public bool IsStressed { get { return Tokens.HasToken<Tokens.StressToken>(); } }

        public bool IsJammed { get { return Tokens.HasToken<Tokens.JamToken>(); } }

        public bool IsCloaked { get { return Tokens.HasToken<Tokens.CloakToken>(); } }

        public bool IsTractored
        {
            get
            {
                return Tokens.CountTokensByType<TractorBeamToken>() >= Edition.Current.NegativeTokensToAffectShip[ShipBase.Size];
            }
        }

        public bool IsAttacking { get { return Combat.AttackStep == CombatStep.Attack && Combat.Attacker == this; } }

        public bool IsDefending { get { return Combat.AttackStep == CombatStep.Defence && Combat.Defender == this; } }

        public char ShipIconLetter { get; protected set; } = '*';

        public List<Type> RequiredMods { get; set; }

        public event EventHandler OnDiscardUpgrade;
        public static EventHandler OnDiscardUpgradeGlobal;

        public event EventHandlerUpgrade OnAfterDiscardUpgrade;

        public event EventHandler OnFlipFaceUpUpgrade;
        public event EventHandlerUpgrade OnAfterFlipFaceUpUpgrade;

        public event EventHandlerUpgrade OnPreInstallUpgrade;
        public event EventHandlerUpgrade OnRemovePreInstallUpgrade;

        public event EventHandlerDualUpgrade OnAfterDualCardSideSelected;

        public event EventHandlerShip OnSystemsAbilityActivation;
        public event EventHandlerShipRefBool OnCheckSystemsAbilityActivation;

        public event EventHandlerCheckRange OnCheckRange;

        public event EventHandlerShipRefBool OnCheckIsFriendly;

        public event EventHandlerBool OnCheckForceRecurring;

        public event EventHandlerBool BeforeForceRecovers;
        public event EventHandlerBool BeforeChargeRecovers;

        public Func<Direction, bool> FilterUndockDirection { get; set; } = delegate { return true; };

        public bool IsStrained
        {
            get { return RulesList.StrainRule.CheckIsStrained(this); }
        }

        public bool IsDepleted
        {
            get { return RulesList.DepleteRule.CheckIsDepleted(this); }
        }

        public bool IsReinforced
        {
            get { return Tokens.HasToken<ReinforceAftToken>() || Tokens.HasToken<ReinforceForeToken>(); }
        }

        public bool IsReinforcedAgainstShip(GenericShip attacker)
        {
            if (Tokens.HasToken<ReinforceAftToken>()
                && Edition.Current.DefenderIsReinforcedAgainstAttacker(Arcs.ArcFacing.FullRear, this, attacker))
                return true;

            if (Tokens.HasToken<ReinforceForeToken>()
                && Edition.Current.DefenderIsReinforcedAgainstAttacker(Arcs.ArcFacing.FullFront, this, attacker))
                return true;

            return false;
        }

        public virtual bool IsAllowedForSquadBuilderPostCheck(SquadList squadList)
        {
            return true;
        }

        public bool IsForceRecurring
        {
            get
            {
                bool isForceRecurring = true;
                OnCheckForceRecurring?.Invoke(ref isForceRecurring);
                return isForceRecurring;
            }
        }

        public void CallOnGameStart()
        {
            OnGameStart?.Invoke();
        }

        public bool CheckSystemsAbilityActivation()
        {
            bool hasSystemActivation = false;
            OnCheckSystemsAbilityActivation?.Invoke(this, ref hasSystemActivation);
            return hasSystemActivation;
        }

        public void CallOnSystemsPhaseActivation(Action callback)
        {
            this.IsSystemsAbilityInactive = true;
            OnSystemsAbilityActivation?.Invoke(this);

            Triggers.ResolveTriggers(TriggerTypes.OnSystemsAbilityActivation, callback);
        }

        public void CallOnShipIsPlaced(Action callback)
        {
            OnShipIsPlaced?.Invoke(this);

            Triggers.ResolveTriggers(TriggerTypes.OnShipIsPlaced, callback);
        }

        public void CallDiscardUpgrade(Action callBack)
        {
            OnDiscardUpgrade?.Invoke();
            OnDiscardUpgradeGlobal?.Invoke();

            Triggers.ResolveTriggers(TriggerTypes.OnDiscard, callBack);
        }

        public void CallFlipFaceUpUpgrade(Action callBack)
        {
            OnFlipFaceUpUpgrade?.Invoke();

            Triggers.ResolveTriggers(TriggerTypes.OnFlipFaceUp, callBack);
        }

        public void CallAfterDiscardUpgrade(GenericUpgrade discardedUpgrade, Action callBack)
        {
            OnAfterDiscardUpgrade?.Invoke(discardedUpgrade);

            Triggers.ResolveTriggers(TriggerTypes.OnAfterDiscard, callBack);
        }

        public void CallAfterFlipFaceUpUpgrade(GenericUpgrade flippedFaceUpUpgrade, Action callBack)
        {
            OnAfterFlipFaceUpUpgrade?.Invoke(flippedFaceUpUpgrade);

            Triggers.ResolveTriggers(TriggerTypes.OnAfterFlipFaceUp, callBack);
        }

        public void CallOnAfterDualUpgradeSideSelected(GenericDualUpgrade upgrade)
        {
            OnAfterDualCardSideSelected?.Invoke(upgrade);
        }

        public List<GenericShip> DockedShips = new();

        public void ToggleDockedModel(GenericShip dockedShip, bool isVisible)
        {
            GetModelTransform().Find("DockedShips").transform.Find(dockedShip.ModelInfo.ModelName).gameObject.SetActive(isVisible);
        }

        public void CallDocked(GenericShip hostShip)
        {
            OnDocked?.Invoke(hostShip);
        }

        public void CallUndocked(GenericShip host)
        {
            OnUndocked?.Invoke(host);
        }

        public void CallUndockingFinish(GenericShip host, Action callback)
        {
            OnUndockingFinish?.Invoke(host);

            Triggers.ResolveTriggers(TriggerTypes.OnUndockingFinish, callback);
        }

        public void CallAnotherShipDocked(GenericShip dockedShip)
        {
            OnAnotherShipDocked?.Invoke(dockedShip);
        }

        public void CallAnotherShipUndocked(GenericShip dockedShip)
        {
            OnAnotherShipUndocked?.Invoke(dockedShip);
        }

        public virtual bool IsAllowedForSquadBuilder()
        {
            bool result = true;

            if (IsHidden) return false;

            if (RequiredMods.Count != 0)
            {
                foreach (Type modType in RequiredMods)
                {
                    if (!ModsManager.Mods[modType].IsAvailable()) return false;
                }
            }

            return result;
        }

        public void CheckAITable()
        {
            HotacManeuverTable?.Check(this.Maneuvers);
        }

        public void SetDockedName(bool isActive)
        {
            string dockedPosfix = " (Docked)";

            if (isActive)
            {
                PilotName += dockedPosfix;
            }
            else
            {
                PilotName = PilotName.Replace(dockedPosfix, "");
            }

            Roster.UpdateShipStats(this);
        }

        public void SetInReserveName(bool isActive)
        {
            string dockedPosfix = " (In Reserve)";

            if (isActive)
            {
                PilotName += dockedPosfix;
            }
            else
            {
                PilotName = PilotName.Replace(dockedPosfix, "");
            }

            Roster.UpdateShipStats(this);
        }

        // AI

        public void CallOnAiGetDiceModificationPriority(GenericAction diceModification, ref int priority)
        {
            OnAiGetDiceModificationPriority?.Invoke(diceModification, ref priority);
        }

        public bool CheckCanReleaseDockedShipRegular()
        {
            bool canRelease = true;
            OnCanReleaseDockedShipRegular?.Invoke(ref canRelease);
            return canRelease;
        }

        public void CallOffTheBoard(ref bool shouldDestroyShip, Direction direction)
        {
            OnOffTheBoard?.Invoke(ref shouldDestroyShip, direction);
        }

        public event EventHandlerShipRefInt OnModifyAIStressPriority;

        /// <summary>
        /// This number can be used by the AI to determine who to assign stress to when there is a choice, 
        /// or whether or not to use an ability or maneuver that causes stress.
        /// Abilities and upgrades that makes stress more or less harmful should modify this number.
        /// </summary>
        public int GetAIStressPriority()
        {
            /*
             * Default value for a ship is -50 + the number of blue maneuvers on its dial.
             * 
             * 100 - Always wants more stress tokens
             * 90 - Wants to have multiple stress tokens (Ten Numb)
             * 50 - Stress is a good thing, but not too much
             * 0 - Stress is neither negative or positive for this ship
             * -50 - Stress is always negative
             * -100 - Stress is really bad for this ship, avoid at all cost!
             */

            int result = -50 + this.Maneuvers.Values.Count(m => m == Movement.MovementComplexity.Easy);

            OnModifyAIStressPriority?.Invoke(this, ref result);

            return result;
        }

        // Squadbuilder

        public void CallOnPreInstallUpgrade(GenericUpgrade upgrade)
        {
            OnPreInstallUpgrade?.Invoke(upgrade);
        }

        public void CallOnRemovePreInstallUpgrade(GenericUpgrade upgrade)
        {
            OnRemovePreInstallUpgrade?.Invoke(upgrade);
        }

        // Setup filters

        public void CallOnSetupSelected()
        {
            OnSetupSelected?.Invoke(this);
            OnSetupSelectedGlobal?.Invoke(this);
        }

        public void CallOnSetupPlaced()
        {
            OnSetupPlaced?.Invoke(this);
            OnSetupPlacedGlobal?.Invoke(this);
        }

        // Arcs and distance override

        public void CallOnBullseyeArcCheck(GenericShip anotherShip, ref bool result)
        {
            OnBullseyeArcCheck?.Invoke(anotherShip, ref result);
        }

        public bool CallOnCheckRange(GenericShip anotherShip, int minRange, int maxRange, BoardTools.RangeCheckReason reason, bool isInRange)
        {
            OnCheckRange?.Invoke(anotherShip, minRange, maxRange, reason, ref isInRange);
            return isInRange;
        }

        public bool CallOnCheckIsFriendly(GenericShip anotherShip, bool isFriendly)
        {
            OnCheckIsFriendly?.Invoke(anotherShip, ref isFriendly);
            return isFriendly;
        }

        public bool CallBeforeForceRecovers(ref bool doesRecover)
        {
            BeforeForceRecovers?.Invoke(ref doesRecover);
            return doesRecover;
        }

        public bool CallBeforeChargeRecovers(ref bool doesRecover)
        {
            BeforeChargeRecovers?.Invoke(ref doesRecover);
            return doesRecover;
        }

        // Teams

        public void CallTryAttackSameTeamCheck(GenericShip ship, ref bool result)
        {
            OnTryAttackSameTeamCheck?.Invoke(ship, ref result);
        }

        // Docking

        public Vector2 GetDockingRange(GenericShip carrier)
        {
            Vector2 dockingRange = new(0, 0);
            OnGetDockingRange?.Invoke(carrier, ref dockingRange);
            return dockingRange;
        }

        // Expose Damage Cards
        public void CallSelectDamageCardToExpose(int index, Action<int, Action, bool> exposeFacedownCardByIndex, Action callback)
        {
            bool isOverriden = false;
            OnSelectDamageCardToExpose?.Invoke(ref isOverriden);

            Triggers.ResolveTriggers(
                TriggerTypes.OnSelectDamageCardToExpose,
                delegate { exposeFacedownCardByIndex.Invoke(index, callback, isOverriden); }
            );
        }

        public void CallFaceupDamageCardIsRepaired(GenericDamageCard damageCard, Action callback)
        {
            OnFaceupDamageCardIsRepaired?.Invoke(damageCard);
            Triggers.ResolveTriggers(TriggerTypes.OnFaceupDamageCardIsRepaired, callback);
        }

        public void CallForceTokensAreSpent(int count, Action callback)
        {
            OnForceTokensAreSpent?.Invoke(this, ref count);
            Triggers.ResolveTriggers(TriggerTypes.OnForceTokensAreSpent, callback);
        }

        public void CallCheckObstacleDenyAttack(GenericObstacle obstacle, ref bool isAllowed)
        {
            OnCheckObstacleDenyAttack?.Invoke(obstacle, ref isAllowed);
        }

        public bool IsCanUseForceNow()
        {
            bool canUseForceNow = true;
            OnCheckCanUseForceNow?.Invoke(ref canUseForceNow);
            return canUseForceNow;
        }
    }
}
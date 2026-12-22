using Arcs;
using BoardTools;
using Content;
using Ship;
using SubPhases;
using System;
using System.Collections.Generic;
using System.Linq;
using Upgrade;

namespace Ship
{
    namespace SecondEdition.StarViperClassAttackPlatform
    {
        public class PrinceXizor : StarViperClassAttackPlatform
        {
            public PrinceXizor() : base()
            {
                PilotInfo = new PilotCardInfo25
                (
                    "Prince Xizor",
                    "Black Sun Kingpin",
                    Faction.Scum,
                    4,
                    5,
                    7,
                    isLimited: true,
                    abilityType: typeof(Abilities.SecondEdition.PrinceXizorAbility),
                    extraUpgradeIcons: new List<UpgradeType>()
                    {
                        UpgradeType.Talent,
                        UpgradeType.Modification,
                        UpgradeType.Tech,
                        UpgradeType.Torpedo,
                        UpgradeType.Title
                    },
                    seImageNumber: 180,
                    legality: new List<Legality>() { Legality.ExtendedLegal }
                );
            }
        }

        public class PrinceXizorXWA : PrinceXizor
        {
            public PrinceXizorXWA() : base()
            {
                (PilotInfo as PilotCardInfo25).Cost = 12;
                (PilotInfo as PilotCardInfo25).LoadoutValue = 19;
                (PilotInfo as PilotCardInfo25).LegalityInfo = new List<Legality> { Legality.XWA };
                (PilotInfo as PilotCardInfo25).ExtraUpgrades = new List<UpgradeType>
                {
                    UpgradeType.Talent,
                    UpgradeType.Sensor,
                    UpgradeType.Illicit,
                    UpgradeType.Modification,
                    UpgradeType.Tech,
                    UpgradeType.Torpedo,
                    UpgradeType.Title
                };
            }
        }
    }
}

namespace Abilities.SecondEdition
{
    public class PrinceXizorAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnAfterNeutralizeResults += CheckAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnAfterNeutralizeResults -= CheckAbility;
        }

        private void CheckAbility()
        {
            if (Combat.DiceRollAttack.Successes > 0 && IsAnyRedirectTargetPresent())
            {
                RegisterAbilityTrigger(TriggerTypes.OnAfterNeutralizeResults, AskToRedirect);
            }
        }

        private bool IsAnyRedirectTargetPresent()
        {
            bool result = false;

            foreach (GenericShip ship in HostShip.Owner.Ships.Values)
            {
                if (IsPossibleRedirectTarget(ship)) return true;
            }

            return result;
        }

        private bool IsPossibleRedirectTarget(GenericShip ship)
        {
            bool result = false;

            if (ship.Owner.PlayerNo != HostShip.Owner.PlayerNo) return false;

            if (ship.ShipId == HostShip.ShipId) return false;

            DistanceInfo distInfo = new DistanceInfo(HostShip, ship);
            if (distInfo.Range > 1) return false;

            result = CheckInArcRequirements(ship);

            return result;
        }

        protected virtual bool CheckInArcRequirements(GenericShip ship)
        {
            foreach (GenericArc arc in Combat.Attacker.ArcsInfo.Arcs)
            {
                ShotInfoArc shotInfoArcDefender = new ShotInfoArc(Combat.Attacker, HostShip, arc);
                if (shotInfoArcDefender.InArc && shotInfoArcDefender.IsShotAvailable)
                {
                    ShotInfoArc shotInfoArcRedirect = new ShotInfoArc(Combat.Attacker, ship, arc);
                    if (shotInfoArcRedirect.InArc && shotInfoArcDefender.IsShotAvailable) return true;
                }
            }

            return false;
        }

        private void AskToRedirect(object sender, EventArgs e)
        {
            SelectTargetForAbility(
                RedirectTargetIsSelected,
                IsPossibleRedirectTarget,
                GetAiPriority,
                HostShip.Owner.PlayerNo,
                HostShip.PilotInfo.PilotName,
                "Select another friendly ship to redirect one damage result",
                HostShip,
                showSkipButton: IsShowSkipButton()
            );
        }

        protected virtual bool IsShowSkipButton()
        {
            return true;
        }

        private void RedirectTargetIsSelected()
        {
            SelectShipSubPhase.FinishSelectionNoCallback();

            if (Combat.DiceRollAttack.CriticalSuccesses == 0) // && Combat.DiceRollAttack.RegularSuccesses == 0
            {
                DealDamageToTargetShip(DieSide.Success);
            }
            else if (Combat.DiceRollAttack.RegularSuccesses == 0) // && Combat.DiceRollAttack.CriticalSuccesses > 0
            {
                DealDamageToTargetShip(DieSide.Crit);
            }
            else // Combat.DiceRollAttack.CriticalSuccesses > 0 && && Combat.DiceRollAttack.RegularSuccesses > 0
            {
                StartHitCritDecisionSubphase();
            }
        }

        private void StartHitCritDecisionSubphase()
        {
            var subphase = Phases.StartTemporarySubPhaseNew<HitOrCritDecisionSubphase>(HostName, Triggers.FinishTrigger);

            subphase.DescriptionShort = HostName;
            subphase.DescriptionLong = "Suffer Hit or Crit result instead of " + HostName + "?";
            subphase.ImageSource = HostShip;

            subphase.AddDecision(
                "Hit",
                delegate
                {
                    DecisionSubPhase.ConfirmDecisionNoCallback();
                    DealDamageToTargetShip(DieSide.Success);
                }
            );

            subphase.AddDecision(
                "Crit",
                delegate
                {
                    DecisionSubPhase.ConfirmDecisionNoCallback();
                    DealDamageToTargetShip(DieSide.Crit);
                }
            );

            subphase.DefaultDecisionName = "Crit";

            subphase.DecisionOwner = HostShip.Owner;
            subphase.ShowSkipButton = false;

            subphase.Start();
        }

        private void DealDamageToTargetShip(DieSide dieSide)
        {
            Combat.DiceRollAttack.DiceList.Remove(Combat.DiceRollAttack.DiceList.First(d => d.Side == dieSide));

            int regularDamage = 0;
            int criticalDamage = 0;
            if (dieSide == DieSide.Success)
            {
                regularDamage = 1;
            }
            else if (dieSide == DieSide.Crit)
            {
                criticalDamage = 1;
            }

            DamageSourceEventArgs redirectedDamageArgs = new DamageSourceEventArgs()
            {
                Source = HostShip,
                DamageType = DamageTypes.CardAbility
            };

            TargetShip.Damage.TryResolveDamage(regularDamage, redirectedDamageArgs, Triggers.FinishTrigger, criticalDamage);
        }

        private int GetAiPriority(GenericShip ship)
        {
            int priority = 0;

            priority = 100 - ship.PilotInfo.Cost;

            priority += (ship.State.HullCurrent + ship.State.ShieldsCurrent);

            if (ship.State.HullCurrent + ship.State.ShieldsCurrent == 1) priority -= 50;

            return priority;
        }

        public class HitOrCritDecisionSubphase : DecisionSubPhase { }
    }
}

using BoardTools;
using Content;
using Ship;
using System.Collections.Generic;
using Upgrade;

namespace Ship.SecondEdition.TIERbHeavy
{
    public class FlightLeaderUbbel : TIERbHeavy
    {
        public FlightLeaderUbbel() : base()
        {
            PilotInfo = new PilotCardInfo25
            (
                "Flight Leader Ubbel",
                "Onyx Leader",
                Faction.Imperial,
                5,
                5,
                12,
                abilityType: typeof(Abilities.SecondEdition.FlightLeaderUbbelAbility),
                isLimited: true,
                extraUpgradeIcons: new List<UpgradeType>
                {
                    UpgradeType.Talent,
                    UpgradeType.Gunner,
                    UpgradeType.Modification,
                    UpgradeType.Modification,
                    UpgradeType.Cannon,
                    UpgradeType.Cannon,
                    UpgradeType.Configuration
                },
                tags: new List<Tags>
                {
                    Tags.Tie
                },
                legality: new List<Legality> { Legality.StandardLegal, Legality.ExtendedLegal }
            );
        }
    }

    public class FlightLeaderUbbelXWA : FlightLeaderUbbel
    {
        public FlightLeaderUbbelXWA() : base()
        {
            (PilotInfo as PilotCardInfo25).Cost = 12;
            (PilotInfo as PilotCardInfo25).LoadoutValue = 18;
            (PilotInfo as PilotCardInfo25).LegalityInfo = new List<Legality> { Legality.XWA };
            (PilotInfo as PilotCardInfo25).ExtraUpgrades = new List<UpgradeType>
            {
                UpgradeType.Talent,
                UpgradeType.Gunner,
                UpgradeType.Modification,
                UpgradeType.Cannon,
                UpgradeType.Cannon,
                UpgradeType.Configuration
            };
        }
    }
}

namespace Abilities.SecondEdition
{
    public class FlightLeaderUbbelAbility : GenericAbility
    {
        private GenericShip Attacker;
        private bool PerformedRegularAttack;
        private bool IsAlreadyRegistered;
        private bool AttackerIsCannotAttackSecondTime;

        public override void ActivateAbility()
        {
            GenericShip.OnDamageCardIsDealtGlobal += TryRegisterAbility;
        }

        public override void DeactivateAbility()
        {
            GenericShip.OnDamageCardIsDealtGlobal -= TryRegisterAbility;
        }

        protected void TryRegisterAbility(GenericShip ship)
        {
            if (Tools.IsFriendly(ship, HostShip)
                && Board.IsShipBetweenRange(HostShip, ship, 0, 2)
                && (Combat.Defender != null)
                && Tools.IsSameShip(ship, Combat.Defender)
                && !IsAlreadyRegistered
            )
            {
                Attacker = Combat.Attacker;
                AttackerIsCannotAttackSecondTime = Attacker.IsCannotAttackSecondTime;
                // allows extra attack to be called outside norrmal flow
                Attacker.IsCannotAttackSecondTime = false;
                Attacker.OnCombatCheckExtraAttack += StartBonusAttack;
                PerformedRegularAttack = HostShip.IsAttackPerformed;
                IsAlreadyRegistered = true;
            }
        }

        private void StartBonusAttack(GenericShip ship)
        {
            IsAlreadyRegistered = false;
            Attacker.OnCombatCheckExtraAttack -= StartBonusAttack;
            RegisterAbilityTrigger(TriggerTypes.OnCombatCheckExtraAttack, RegisterBonusAttack);
        }

        private void RegisterBonusAttack(object sender, System.EventArgs e)
        {
            if (!HostShip.IsCannotAttackSecondTime)
            {
                HostShip.IsCannotAttackSecondTime = true;

                Combat.StartSelectAttackTarget(
                    HostShip,
                    FinishBonusAttack,
                    CounterAttackFilter,
                    HostShip.PilotInfo.PilotName,
                    "You may perform a bonus attack",
                    HostShip
                );
            }
            else
            {
                Messages.ShowErrorToHuman(string.Format("{0} cannot perform second bonus attack", HostShip.PilotInfo.PilotName));
                FinishBonusAttack();
            }
        }

        private bool CounterAttackFilter(GenericShip targetShip, IShipWeapon weapon, bool isSilent)
        {
            bool result = true;

            if (targetShip != Attacker)
            {
                if (!isSilent) Messages.ShowErrorToHuman(string.Format("{0} can only attack {1}", HostShip.PilotInfo.PilotName, Attacker.PilotInfo.PilotName));
                result = false;
            }

            return result;
        }

        private void FinishBonusAttack()
        {
            // Restore previous value of "is already attacked" flag
            Attacker.IsCannotAttackSecondTime = AttackerIsCannotAttackSecondTime;
            HostShip.IsAttackPerformed = PerformedRegularAttack;
            //if bonus attack was skipped, allow bonus attacks again
            if (HostShip.IsAttackSkipped) HostShip.IsCannotAttackSecondTime = false;
            Triggers.FinishTrigger();
        }
    }
}
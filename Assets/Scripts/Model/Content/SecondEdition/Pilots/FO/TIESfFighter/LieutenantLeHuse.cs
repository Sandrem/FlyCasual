using BoardTools;
using Content;
using Ship;
using SubPhases;
using System;
using System.Collections.Generic;
using System.Linq;
using Tokens;
using Upgrade;

namespace Ship.SecondEdition.TIESfFighter
{
    public class LieutenantLeHuse : TIESfFighter
    {
        public LieutenantLeHuse() : base()
        {
            PilotInfo = new PilotCardInfo25
            (
                "Lieutenant LeHuse",
                "Unflinching Executioner",
                Faction.FirstOrder,
                5,
                4,
                7,
                isLimited: true,
                abilityType: typeof(Abilities.SecondEdition.LieutenantLeHuseAbility),
                extraUpgradeIcons: new List<UpgradeType>()
                {
                    UpgradeType.Talent,
                    UpgradeType.Sensor,
                    UpgradeType.Tech,
                    UpgradeType.Missile,
                    UpgradeType.Missile,
                    UpgradeType.Gunner,
                    UpgradeType.Modification
                },
                tags: new List<Tags>
                {
                    Tags.Tie
                },
                legality: new List<Legality> { Legality.StandardLegal, Legality.ExtendedLegal }
            );
        }
    }

    public class LieutenantLeHuseXWA : LieutenantLeHuse
    {
        public LieutenantLeHuseXWA() : base()
        {
            (PilotInfo as PilotCardInfo25).Cost = 11;
            (PilotInfo as PilotCardInfo25).LoadoutValue = 15;
            (PilotInfo as PilotCardInfo25).ExtraUpgrades = new List<UpgradeType>()
            {
                UpgradeType.Talent,
                UpgradeType.Sensor,
                UpgradeType.Gunner,
                UpgradeType.Modification,
                UpgradeType.Modification,
                UpgradeType.Tech,
                UpgradeType.Missile
            };
            (PilotInfo as PilotCardInfo25).LegalityInfo = new List<Legality> { Legality.XWA };
        }
    }
}

namespace Abilities.SecondEdition
{
    public class LieutenantLeHuseAbility : GenericAbility
    {
        // While you perform an attack, you may spend another friendly ship's lock on the defender
        // to reroll any number of your results.

        public override void ActivateAbility()
        {
            AddDiceModification(
                HostShip.PilotInfo.PilotName,
                CheckIsAvailable,
                GetAiPriority,
                DiceModificationType.Reroll,
                int.MaxValue,
                payAbilityCost: PayAbilityCost
            );
        }

        private bool CheckIsAvailable()
        {
            return Combat.AttackStep == CombatStep.Attack && IsLockedByAnotherFriendly(Combat.Defender);
        }

        private bool IsLockedByAnotherFriendly(GenericShip ship)
        {
            return ship.Tokens.GetAllTokens()
                .Where(n => n is RedTargetLockToken)
                .Where(n => ((n as RedTargetLockToken).OtherTargetLockTokenOwner as GenericShip).Owner.PlayerNo == HostShip.Owner.PlayerNo)
                .Where(n => ((n as RedTargetLockToken).OtherTargetLockTokenOwner as GenericShip).ShipId != HostShip.ShipId)
                .Count() != 0;
        }

        private bool HasLockOnDefenderAndIsFriendly(GenericShip ship)
        {
            if (ship.Owner.PlayerNo != HostShip.Owner.PlayerNo) return false;
            if (ship.ShipId == HostShip.ShipId) return false;

            return ship.Tokens.GetAllTokens()
                .Where(n => n is BlueTargetLockToken)
                .Where(n => ((n as BlueTargetLockToken).OtherTargetLockTokenOwner as GenericShip).ShipId == Combat.Defender.ShipId)
                .Count() != 0;
        }

        private int GetAiPriority()
        {
            return int.MaxValue;
        }

        private void PayAbilityCost(Action<bool> callback)
        {
            RegisterAbilityTrigger(TriggerTypes.OnAbilityDirect, SelectShipToSpendTL);

            Triggers.ResolveTriggers(TriggerTypes.OnAbilityDirect, delegate { callback(true); });
        }

        private void SelectShipToSpendTL(object sender, EventArgs e)
        {
            SelectTargetForAbility(
                SpendTLonDefender,
                HasLockOnDefenderAndIsFriendly,
                GetAiPriority,
                HostShip.Owner.PlayerNo,
                HostShip.PilotInfo.PilotName,
                "Spend another friendly ship's lock on the defender",
                imageSource: HostShip,
                showSkipButton: false
            );
        }

        private int GetAiPriority(GenericShip ship)
        {
            ShotInfo shotInfo = new ShotInfo(ship, Combat.Defender, ship.PrimaryWeapons.First());
            return (shotInfo.IsShotAvailable) ? 100 - ship.State.Firepower + shotInfo.Range : 100 - ship.PilotInfo.Cost;
        }

        private void SpendTLonDefender()
        {
            SelectShipSubPhase.FinishSelectionNoCallback();

            List<char> tlLetters = ActionsHolder.GetTargetLocksLetterPairs(TargetShip, Combat.Defender);
            TargetShip.Tokens.SpendToken(typeof(BlueTargetLockToken), Triggers.FinishTrigger, tlLetters.First());
        }

        public override void DeactivateAbility()
        {
            RemoveDiceModification();
        }
    }
}

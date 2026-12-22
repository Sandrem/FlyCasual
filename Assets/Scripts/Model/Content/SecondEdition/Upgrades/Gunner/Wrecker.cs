using Abilities.SecondEdition;
using Content;
using Ship;
using SubPhases;
using System;
using Tokens;
using UnityEngine;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class Wrecker : GenericUpgrade
    {
        public Wrecker() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Wrecker",
                UpgradeType.Gunner,
                cost: 3,
                isLimited: true,
                abilityType: typeof(WreckerGunnerAbility),
                restriction: new EchoCrewUpgradeRestriction(),
                legalityInfo: new() { Legality.XWA }
            );

            Avatar = new AvatarInfo(
                Faction.Republic,
                new Vector2(249, 5),
                new Vector2(360, 360)
            );

            NameCanonical = "wrecker-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    /// <summary>
    /// After an enemy ship at range 0-1 defends, if it spent at least 1 green token and you are not strained, you may gain 1 strain token to assign that ship 1 strain token.
    /// </summary>
    public class WreckerGunnerAbility : GenericAbility
    {
        GenericShip enemyShip = null;

        public override void ActivateAbility()
        {
            GenericShip.OnTokenIsSpentGlobal += TrackSpentToken;
            GenericShip.OnAttackFinishGlobal += RegisterAskStrain;
        }

        public override void DeactivateAbility()
        {
            GenericShip.OnTokenIsSpentGlobal -= TrackSpentToken;
            GenericShip.OnAttackFinishGlobal -= RegisterAskStrain;
        }

        private void TrackSpentToken(GenericShip ship, GenericToken token)
        {
            if (!Tools.IsFriendly(HostShip, ship)
                && Combat.AttackStep != CombatStep.None
                && ship == Combat.Defender
                && token.TokenColor == TokenColors.Green)
            {
                enemyShip = ship;
            }
        }

        private void RegisterAskStrain(GenericShip ship)
        {
            if (enemyShip is not null
                && !HostShip.IsStrained
                && HostShip.GetRangeToShip(enemyShip) <= 1)
            {
                RegisterAbilityTrigger(TriggerTypes.OnAttackFinish, AskStrainTarget);
            }
            else
            {
                enemyShip = null;
            }
        }

        private void AskStrainTarget(object sender, EventArgs e)
        {
            AskToUseAbility(
               descriptionShort: HostUpgrade.UpgradeInfo.Name,
               useByDefault: NeverUseByDefault,
               callback: Cleanup,
               useAbility: ApplyStrainToShips,
               descriptionLong: $"Gain 1 strain token to assign 1 strain to defender?",
               imageHolder: HostUpgrade,
               requiredPlayer: HostShip.Owner.PlayerNo
            );
        }

        private void ApplyStrainToShips(object sender, EventArgs e)
        {
            ApplyStrain(HostShip, delegate { ApplyStrain(enemyShip, DecisionSubPhase.ConfirmDecision); });
        }

        private void ApplyStrain(GenericShip ship, Action callback)
        {
            ship.Tokens.AssignToken(new StrainToken(HostShip), callback);
        }

        private void Cleanup()
        {
            enemyShip = null;
            Triggers.FinishTrigger();
        }
    }
}
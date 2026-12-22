using Abilities.SecondEdition;
using Arcs;
using Content;
using Ship;
using SubPhases;
using System;
using System.Collections.Generic;
using System.Linq;
using Upgrade;

namespace Ship.SecondEdition.TIERbHeavyFO
{
    public class Tormentor : TIERbHeavyFO
    {
        public Tormentor() : base()
        {
            PilotInfo = new PilotCardInfo25
            (
                "\"Tormentor\"",
                "Skillful Marksman",
                Faction.FirstOrder,
                5,
                13,
                22,
                isLimited: true,
                abilityType: typeof(TormentorAbility),
                extraUpgradeIcons: new List<UpgradeType>()
                {
                    UpgradeType.Talent,
                    UpgradeType.Gunner,
                    UpgradeType.Modification,
                    UpgradeType.Cannon,
                    UpgradeType.Cannon,
                    UpgradeType.Tech,
                    UpgradeType.Configuration
                },
                tags: new List<Tags>
                {
                    Tags.Tie
                },
                legality: new List<Legality> { Legality.XWA }
            );

            PilotNameCanonical = "tormentor-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    /// <summary>
    /// While you perform a [cannon] attack, you may treat the [bullseye] requirement as [rotating arc] for that attack.
    /// If you do, treat the range requirement as 2.
    /// </summary>
    public class TormentorAbility : GenericAbility
    {
        // Implemented as an extra permission rather than a replacement: a bullseye-restricted cannon may also fire from
        // its rotating arc, but only at range 2. The bullseye option (with its normal range) stays available. If the
        // target satisfies both, the player chooses which arc is used for the attack.
        public override void ActivateAbility()
        {
            HostShip.OnCheckWeaponArcRestriction += AllowRotatingArcForBullseyeCannon;
            HostShip.OnUpdateWeaponRangeForArc += LimitRangeForRotatingArcShot;
            HostShip.OnArcForShotSelection += RegisterArcChoice;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnCheckWeaponArcRestriction -= AllowRotatingArcForBullseyeCannon;
            HostShip.OnUpdateWeaponRangeForArc -= LimitRangeForRotatingArcShot;
            HostShip.OnArcForShotSelection -= RegisterArcChoice;
        }

        private static bool IsBullseyeRestrictedCannon(IShipWeapon weapon)
        {
            return weapon.WeaponType == WeaponTypes.Cannon
                && weapon.WeaponInfo.ArcRestrictions.Contains(ArcType.Bullseye);
        }

        private void AllowRotatingArcForBullseyeCannon(GenericShip ship, IShipWeapon weapon, ArcType arcType, ref bool isAllowed)
        {
            if (arcType == ArcType.SingleTurret && IsBullseyeRestrictedCannon(weapon))
            {
                isAllowed = true;
            }
        }

        private void LimitRangeForRotatingArcShot(IShipWeapon weapon, ArcType arcType, ref int minRange, ref int maxRange, GenericShip target)
        {
            if (arcType == ArcType.SingleTurret && IsBullseyeRestrictedCannon(weapon))
            {
                minRange = 2;
                maxRange = 2;
            }
        }

        private void RegisterArcChoice()
        {
            if (IsBullseyeRestrictedCannon(Combat.ChosenWeapon)
                && Combat.ArcForShot?.ArcType == ArcType.Bullseye
                && GetAvailableRotatingArc() != null)
            {
                RegisterAbilityTrigger(TriggerTypes.OnArcForShotSelection, AskToUseRotatingArc);
            }
        }

        private GenericArc GetAvailableRotatingArc()
        {
            return Combat.ShotInfo.ShotAvailableFromArcs.FirstOrDefault(a => a.ArcType == ArcType.SingleTurret);
        }

        private void AskToUseRotatingArc(object sender, EventArgs e)
        {
            AskToUseAbility(
                HostShip.PilotInfo.PilotName,
                AlwaysUseByDefault,
                UseRotatingArc,
                descriptionLong: "Do you want to treat the bullseye arc requirement as turret arc for this attack?",
                imageHolder: HostShip
            );
        }

        private void UseRotatingArc(object sender, EventArgs e)
        {
            Combat.ArcForShot = GetAvailableRotatingArc();
            DecisionSubPhase.ConfirmDecision();
        }
    }
}
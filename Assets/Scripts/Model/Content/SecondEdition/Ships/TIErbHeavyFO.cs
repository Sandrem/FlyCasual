using Actions;
using ActionsList;
using Arcs;
using Content;
using Movement;
using Ship;
using Ship.CardInfo;
using System;
using System.Collections.Generic;
using UnityEngine;
using Upgrade;

namespace Ship.SecondEdition.TIERbHeavyFO
{
    public class TIERbHeavyFO : GenericShip
    {
        public TIERbHeavyFO() : base()
        {
            ShipInfo = new ShipCardInfo25
            (
                "TIE/rb Heavy FO",
                BaseSize.Medium,
                new FactionData
                (
                    new Dictionary<Faction, Type>
                    {
                        {Faction.FirstOrder, typeof(IotaSquadronPilot)}
                    }
                ),
                new ShipArcsInfo(ArcType.SingleTurret, 2), 1, 6, 2,
                new ShipActionsInfo
                (
                    new ActionInfo(typeof(FocusAction)),
                    new ActionInfo(typeof(ReinforceAction)),
                    new ActionInfo(typeof(TargetLockAction)),
                    new ActionInfo(typeof(BarrelRollAction), ActionColor.Red)
                ),
                new ShipUpgradesInfo(),
                legality: new List<Legality> { Legality.XWA }
            );

            ShipTypeCanonical = "firstordertierbheavy";

            ShipImageUrl = "Ships/DA-v1";

            ShipIconLetter = '¤';

            ModelInfo = new ShipModelInfo
            (
                "TIE rb Heavy FO",
                "Default",
                new Vector3(-3.73f, 7.9f, 5.55f),
                2.3f
            );

            DialInfo = new ShipDialInfo
            (
                new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Left, ManeuverBearing.Turn,
                    MovementComplexity.Complex),
                new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Left, ManeuverBearing.Bank,
                    MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Forward, ManeuverBearing.Straight,
                    MovementComplexity.Easy),
                new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Right, ManeuverBearing.Bank,
                    MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Right, ManeuverBearing.Turn,
                    MovementComplexity.Complex),

                new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Left, ManeuverBearing.Turn,
                    MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Left, ManeuverBearing.Bank,
                    MovementComplexity.Easy),
                new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Forward, ManeuverBearing.Straight,
                    MovementComplexity.Easy),
                new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Right, ManeuverBearing.Bank,
                    MovementComplexity.Easy),
                new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Right, ManeuverBearing.Turn,
                    MovementComplexity.Normal),

                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Left, ManeuverBearing.TallonRoll,
                    MovementComplexity.Complex),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Left, ManeuverBearing.Turn,
                    MovementComplexity.Complex),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Left, ManeuverBearing.Bank,
                    MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Forward, ManeuverBearing.Straight,
                    MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Right, ManeuverBearing.Bank,
                    MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Right, ManeuverBearing.Turn,
                    MovementComplexity.Complex),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Right, ManeuverBearing.TallonRoll,
                    MovementComplexity.Complex),

                new ManeuverInfo(ManeuverSpeed.Speed4, ManeuverDirection.Forward, ManeuverBearing.Straight,
                    MovementComplexity.Normal)
            );

            SoundInfo = new ShipSoundInfo
            (
                new List<string>()
                {
                    "TIE-Fly1",
                    "TIE-Fly2",
                    "TIE-Fly3",
                    "TIE-Fly4",
                    "TIE-Fly5",
                    "TIE-Fly6",
                    "TIE-Fly7"
                },
                "TIE-Fire", 2
            );

            ShipAbilities.Add(new Abilities.SecondEdition.AutomatedCannons());
        }
    }
}

namespace Abilities.SecondEdition
{
    /// <summary>
    /// After you perform an action, you may perform a red [rotate] action. You can only rotate your [rotating arc] to your [front arc] or [rear arc]. 
    /// You must treat the [front arc] requirement of your equipped [cannon] upgrades as [rotating arc].
    /// </summary>
    public class AutomatedCannons : GenericAbility
    {
        public override string Name => "Automated Cannons";

        public override void ActivateAbility()
        {
            HostShip.OnGameStart += RestrictCannonArcRequirements;
            HostShip.OnGetAvailableArcFacings += RestrictArcFacings;
            HostShip.OnActionIsPerformed += OfferTurretRotation;
        }

        private void OfferTurretRotation(GenericAction action)
        {
            RegisterAbilityTrigger(TriggerTypes.OnActionIsPerformed, AskPerformRotation);
        }

        private void AskPerformRotation(object sender, EventArgs e)
        {
            HostShip.AskPerformFreeAction(
                new RotateArcAction() { Color = ActionColor.Red },
                Triggers.FinishTrigger,
                descriptionShort: Name,
                descriptionLong: "After you perform an action, you may perform a red Rotate action"
            );
        }

        public override void DeactivateAbility()
        {
            HostShip.OnGameStart -= RestrictCannonArcRequirements;
            HostShip.OnGetAvailableArcFacings -= RestrictArcFacings;
            HostShip.OnActionIsPerformed -= OfferTurretRotation;
        }

        private void RestrictArcFacings(List<ArcFacing> facings)
        {
            facings.Remove(ArcFacing.Left);
            facings.Remove(ArcFacing.Right);
        }

        private void RestrictCannonArcRequirements()
        {
            foreach (GenericUpgrade weaponUpgrade in HostShip.UpgradeBar.GetSpecialWeaponsAll())
            {
                IShipWeapon specialWeapon = weaponUpgrade as IShipWeapon;
                if (specialWeapon.WeaponType == WeaponTypes.Cannon)
                {
                    if (specialWeapon.WeaponInfo.ArcRestrictions.Contains(ArcType.Front))
                    {
                        specialWeapon.WeaponInfo.ArcRestrictions.Remove(ArcType.Front);
                        specialWeapon.WeaponInfo.ArcRestrictions.Add(ArcType.SingleTurret);
                    }
                }
            }
        }
    }
}
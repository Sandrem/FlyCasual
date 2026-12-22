using Abilities.SecondEdition;
using Actions;
using ActionsList;
using Arcs;
using Content;
using Movement;
using System.Collections.Generic;
using UnityEngine;

namespace Ship.SecondEdition.OmicronClassAttackShuttle
{
    public class OmicronClassAttackShuttle : GenericShip
    {
        public OmicronClassAttackShuttle() : base()
        {
            ShipInfo = new ShipCardInfo25(
                shipName: "Omicron-class Attack Shuttle",
                baseSize: BaseSize.Large,
                factionData: new CardInfo.FactionData(
                    new Dictionary<Faction, System.Type> {
                    { Faction.Scum, typeof(Omega) },
                    { Faction.Republic, typeof(Tech) }
                }),
                arcInfo: new(new ShipArcInfo(ArcType.Front, 3), new ShipArcInfo(ArcType.Rear, 2)),
                agility: 1,
                hull: 6,
                shields: 4,
                actionIcons: new(
                    new ActionInfo(typeof(FocusAction)),
                    new ActionInfo(typeof(TargetLockAction)),
                    new ActionInfo(typeof(BarrelRollAction), ActionColor.Red),
                    new ActionInfo(typeof(ReinforceAction))
                ),
                legality: new() { Legality.XWA }
            );

            ShipAbilities.Add(new OmicronPoweredUpAbility());

            ShipImageUrl = "Ships/Omega-v1";

            ModelInfo = new ShipModelInfo
            (
                "Omicron-Class Attack Shuttle",
                "Plain",
                new Vector3(-3.25f, 7.1f, 5.55f),
                2.5f
            );

            DialInfo = new ShipDialInfo
            (
                new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Left, ManeuverBearing.Bank, MovementComplexity.Easy),
                new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Forward, ManeuverBearing.Straight, MovementComplexity.Easy),
                new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Right, ManeuverBearing.Bank, MovementComplexity.Easy),

                new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Left, ManeuverBearing.Turn, MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Left, ManeuverBearing.Bank, MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Forward, ManeuverBearing.Straight, MovementComplexity.Easy),
                new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Right, ManeuverBearing.Bank, MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Right, ManeuverBearing.Turn, MovementComplexity.Normal),

                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Left, ManeuverBearing.Turn, MovementComplexity.Complex),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Left, ManeuverBearing.Bank, MovementComplexity.Complex),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Forward, ManeuverBearing.Straight, MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Right, ManeuverBearing.Bank, MovementComplexity.Complex),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Right, ManeuverBearing.Turn, MovementComplexity.Complex),

                new ManeuverInfo(ManeuverSpeed.Speed4, ManeuverDirection.Forward, ManeuverBearing.Straight, MovementComplexity.Complex),
                new ManeuverInfo(ManeuverSpeed.Speed4, ManeuverDirection.Forward, ManeuverBearing.KoiogranTurn, MovementComplexity.Complex)
            );

            SoundInfo = new ShipSoundInfo
            (
                new List<string>()
                {
                        "XWing-Fly1",
                        "XWing-Fly2",
                        "XWing-Fly3"
                },
                "XWing-Laser", 2
            );

            ShipIconLetter = '£';
        }
    }
}

namespace Abilities.SecondEdition
{
    public class OmicronPoweredUpAbility : GenericAbility
    {
        // Powered Up: While you defend, if you are shielded, you may roll 1 additional defense die.
        public override void ActivateAbility()
        {
            HostShip.AfterGotNumberOfDefenceDice += PoweredUpAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.AfterGotNumberOfDefenceDice -= PoweredUpAbility;
        }

        private void PoweredUpAbility(ref int count)
        {
            if (HostShip.State.ShieldsCurrent > 0) count++;
        }
    }
}
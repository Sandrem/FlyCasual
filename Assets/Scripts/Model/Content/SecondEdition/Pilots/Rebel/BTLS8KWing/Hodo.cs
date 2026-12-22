using Abilities.SecondEdition;
using Content;
using Ship;
using Upgrade;

namespace Ship.SecondEdition.BTLS8KWing
{
    public class Hodo : BTLS8KWing
    {
        public Hodo() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Hodo",
                pilotTitle: "Black Flight Leader",
                faction: Faction.Rebel,
                initiative: 3,
                cost: 11,
                loadoutValue: 13,
                isLimited: true,
                abilityType: typeof(HodoAbility),
                extraUpgradeIcons: new()
                {
                    UpgradeType.Torpedo,
                    UpgradeType.Missile,
                    UpgradeType.Missile,
                    UpgradeType.Gunner,
                    UpgradeType.Crew,
                    UpgradeType.Device,
                    UpgradeType.Device,
                    UpgradeType.Modification,
                    UpgradeType.Modification,
                    UpgradeType.Configuration
                },
                legality: new() { Legality.XWA }
            );

            PilotNameCanonical = "hodo-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class HodoAbility : GenericAbility
    {
        // While you perform a [Missile] or [Torpedo] attack, you must treat the [front arc] requirement as [rotating arc] for that attack.
        public override void ActivateAbility()
        {
            HostShip.OnSetupPlaced += ModifyMissileAndTorpAttacks;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnSetupPlaced -= ModifyMissileAndTorpAttacks;
        }

        private void ModifyMissileAndTorpAttacks(GenericShip ship)
        {
            foreach (IShipWeapon weapon in HostShip.GetAllWeapons())
            {
                if ((weapon.WeaponType == WeaponTypes.Torpedo || weapon.WeaponType == WeaponTypes.Missile)
                    && weapon.WeaponInfo.ArcRestrictions.Contains(Arcs.ArcType.Front))
                {
                    weapon.WeaponInfo.ArcRestrictions.Remove(Arcs.ArcType.Front);
                    weapon.WeaponInfo.ArcRestrictions.Add(Arcs.ArcType.SingleTurret);
                }
            }
        }
    }
}
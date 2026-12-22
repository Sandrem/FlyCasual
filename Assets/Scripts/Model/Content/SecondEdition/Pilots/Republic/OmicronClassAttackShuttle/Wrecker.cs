using Abilities.SecondEdition;
using Content;
using System;
using Tokens;
using Upgrade;

namespace Ship.SecondEdition.OmicronClassAttackShuttle
{
    public class Wrecker : OmicronClassAttackShuttle
    {
        public Wrecker() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Wrecker",
                pilotTitle: "CT-9903",
                faction: Faction.Republic,
                initiative: 2,
                cost: 13,
                loadoutValue: 13,
                isLimited: true,
                abilityType: typeof(WreckerAbility),
                tags: new()
                {
                    Tags.Clone,
                    Tags.BadBatch
                },
                extraUpgradeIcons: new()
                {
                    UpgradeType.Crew,
                    UpgradeType.Crew,
                    UpgradeType.Gunner,
                    UpgradeType.Modification,
                    UpgradeType.Title
                },
                legality: new() { Legality.XWA }
            );

            PilotNameCanonical = "wrecker-specialoperatives-galacticrepublic";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class WreckerAbility : GenericAbility
    {
        //While you defend or perform an attack, if the attack range is 1, the attacker may gain 1 strain token to change 1 of their [hit] results to a [crit] result.
        public override void ActivateAbility()
        {
            AddDiceModification(
                name: HostShip.PilotInfo.PilotName,
                isAvailable: IsAvailable,
                aiPriority: GetAiPriority,
                count: 1,
                modificationType: DiceModificationType.Change,
                sidesCanBeSelected: new() { DieSide.Success },
                sideCanBeChangedTo: DieSide.Crit,
                isGlobal: true,
                payAbilityCost: GainStrain
            );
        }

        public override void DeactivateAbility()
        {
            RemoveDiceModification();
        }

        private bool IsAvailable()
        {
            return Selection.ActiveShip == Combat.Attacker
                && Combat.ShotInfo.Range == 1
                && Combat.DiceRollAttack.RegularSuccesses > 0
                && (HostShip == Combat.Attacker || HostShip == Combat.Defender);
        }

        private void GainStrain(Action<bool> callback)
        {
            Selection.ActiveShip.Tokens.AssignToken(new StrainToken(HostShip), delegate { callback(true); });
        }

        private int GetAiPriority()
        {
            return 100;
        }
    }
}

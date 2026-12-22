using Abilities.SecondEdition;
using Content;
using Editions;
using Ship;
using SubPhases;
using System;
using System.Linq;
using Upgrade;
using UpgradesList.SecondEdition;

namespace Ship.SecondEdition.SheathipedeIClassShuttle
{
    public class NuvoVindi : SheathipedeIClassShuttle
    {
        public NuvoVindi() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Nuvo Vindi",
                pilotTitle: "Genetic Engineer",
                faction: Faction.Separatists,
                initiative: 3,
                cost: 7,
                loadoutValue: 4,
                isLimited: true,
                abilityType: typeof(NuvoVindiAbility),
                extraUpgradeIcons: new()
                {
                    UpgradeType.Crew,
                    UpgradeType.Illicit,
                    UpgradeType.Modification
                },
                legality: new() { Legality.XWA }
            );

            PilotNameCanonical = "nuvovindi-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class NuvoVindiAbility : GenericAbility
    {
        // Setup: After placing forces, choose up to 3 friendly Droid ships.
        // Each chosen Droid ship is equipped with a Deadman's Switch upgrade.

        public override void ActivateAbility()
        {
            Phases.Events.OnSetupEnd += CheckAbility;
        }

        public override void DeactivateAbility()
        {
            Phases.Events.OnSetupEnd -= CheckAbility;
        }

        private void CheckAbility()
        {
            if (TargetsForAbilityExist(FilterTargets))
            {
                RegisterAbilityTrigger(TriggerTypes.OnSetupEnd, SelectDroids);
            }
        }

        private void SelectDroids(object sender, EventArgs e)
        {
            MultiSelectionSubphase subphase = Phases.StartTemporarySubPhaseNew<MultiSelectionSubphase>(
                HostShip.PilotInfo.PilotName,
                Triggers.FinishTrigger
            );

            subphase.RequiredPlayer = HostShip.Owner.PlayerNo;

            subphase.Filter = FilterTargets;
            subphase.GetAiPriority = GetAiPriority;
            subphase.MaxToSelect = 3;
            subphase.WhenDone = EquipSelectedShips;

            subphase.DescriptionShort = HostShip.PilotInfo.PilotName;
            subphase.DescriptionLong = "Choose up to 3 friendly Droid ships. Each is equipped with a Deadman's Switch upgrade.";
            subphase.ImageSource = HostShip;

            subphase.Start();
        }

        private bool FilterTargets(GenericShip ship)
        {
            // A ship cannot be equipped with more than one copy of the same card
            return Tools.IsFriendly(HostShip, ship)
                && (ship.PilotInfo as PilotCardInfo25).Tags.Contains(Tags.Droid)
                && !ship.UpgradeBar.GetUpgradesAll().Any(u => u is DeadmansSwitch);
        }

        private int GetAiPriority(GenericShip ship)
        {
            return ship.PilotInfo.Cost;
        }

        private void EquipSelectedShips(Action callback)
        {
            foreach (GenericShip ship in Selection.MultiSelectedShips)
            {
                EquipDeadmansSwitch(ship);
            }

            callback();
        }

        private void EquipDeadmansSwitch(GenericShip ship)
        {
            DeadmansSwitch upgrade = new();
            Edition.Current.AdaptUpgradeToRules(upgrade);

            // The upgrade is equipped even if the ship has no free illicit slot
            UpgradeSlot slot = new(UpgradeType.Illicit) { GrantedBy = this };
            ship.UpgradeBar.AddSlot(slot);
            slot.PreInstallUpgrade(upgrade, ship);
            slot.TryInstallUpgrade(upgrade, ship);

            Roster.UpdateUpgradesPanel(ship, ship.InfoPanel);
            Roster.SubscribeUpgradesPanel(ship, ship.InfoPanel);

            Messages.ShowInfo($"{HostShip.PilotInfo.PilotName}: {ship.PilotInfo.PilotName} is equipped with {upgrade.UpgradeInfo.Name}");
        }
    }
}
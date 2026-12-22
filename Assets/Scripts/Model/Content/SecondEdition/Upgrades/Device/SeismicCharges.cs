using BoardTools;
using Bombs;
using Content;
using Obstacles;
using Ship;
using SubPhases;
using System;
using UnityEngine;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class SeismicCharges : GenericTimedBombSE
    {
        private GenericObstacle ChosenObstacle;

        public SeismicCharges() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                "Seismic Charges",
                type: UpgradeType.Device,
                charges: 2,
                cost: 3,
                subType: UpgradeSubType.Bomb,
                seImageNumber: 67,
                legalityInfo: new() { Legality.StandardLegal, Legality.ExtendedLegal }
            );

            bombPrefabPath = "Prefabs/Bombs/SeismicCharge";
        }

        protected override void Detonate()
        {
            Triggers.RegisterTrigger(new Trigger()
            {
                Name = "Detonation of Seismic Charges",
                TriggerType = TriggerTypes.OnAbilityDirect,
                TriggerOwner = HostShip.Owner.PlayerNo,
                EventHandler = StartSelectObstacle
            });

            Triggers.ResolveTriggers(TriggerTypes.OnAbilityDirect, FinallyDetonateBomb);
        }

        private void FinallyDetonateBomb()
        {
            BombsManager.UnregisterBomb(BombsManager.CurrentBombObject);
            CurrentBombObjects.Remove(BombsManager.CurrentBombObject);

            if (ChosenObstacle != null)
            {
                foreach (GenericShip ship in Roster.AllShips.Values)
                {
                    ShipObstacleDistance shipOstacleDist = new ShipObstacleDistance(ship, ChosenObstacle);
                    if (shipOstacleDist.Range < 2)
                    {
                        RegisterDetonationTriggerForShip(ship);
                    }
                }
            }

            PlayDetonationAnimSound(BombsManager.CurrentBombObject, DetonateObstacle);
        }

        private void DetonateObstacle()
        {
            //TODO: Animation
            if (ChosenObstacle != null) ObstaclesManager.DestroyObstacle(ChosenObstacle);

            BombsManager.ResolveDetonationTriggers();
        }

        private void StartSelectObstacle(object sender, System.EventArgs e)
        {
            ChosenObstacle = null;

            BombsManager.ToggleReadyToDetonateHighLight(true);

            SelectObstacleSubPhase subphase = Phases.StartTemporarySubPhaseNew<SelectObstacleSubPhase>(
                UpgradeInfo.Name,
                delegate
                {
                    BombsManager.ToggleReadyToDetonateHighLight(false);
                    Triggers.FinishTrigger();
                }
            );

            subphase.PrepareByParameters(
                SelectObstacle,
                TrySelectObstacle,
                HostShip.Owner.PlayerNo,
                true,
                UpgradeInfo.Name,
                "Select obstacle to destroy",
                this
            );

            subphase.Start();
        }

        private bool TrySelectObstacle(GenericObstacle obstacle)
        {
            BombObstacleDistance bombOstacleDist = new BombObstacleDistance(BombsManager.CurrentDevice as GenericBomb, obstacle);
            return bombOstacleDist.Range < 2;
        }

        private void SelectObstacle(GenericObstacle obstacle)
        {
            Messages.ShowInfo("An obstacle was selected");
            ChosenObstacle = obstacle;

            SelectObstacleSubPhase.SelectObstacle();
        }

        // FIRST EDITION

        public override void ExplosionEffect(GenericShip ship, Action callBack)
        {
            DamageSourceEventArgs seismicDamage = new DamageSourceEventArgs()
            {
                Source = this,
                DamageType = DamageTypes.BombDetonation
            };

            ship.Damage.TryResolveDamage(1, seismicDamage, callBack);
        }

        public override void PlayDetonationAnimSound(GenericDeviceGameObject bombObject, Action callBack)
        {
            BombsManager.CurrentDevice = this;
            bombObject.transform.Find("Explosion/Explosion").GetComponent<ParticleSystem>().Play();

            GameManagerScript.Wait(1, delegate { PlayDefferedSound(bombObject, callBack); });
        }

        private void PlayDefferedSound(GenericDeviceGameObject bombObject, Action callBack)
        {
            Sounds.PlayBombSound(bombObject, "SeismicBomb");
            bombObject.transform.Find("Explosion/Ring").GetComponent<ParticleSystem>().Play();

            GameManagerScript.Wait(1.4f, delegate { callBack(); });
        }
    }

    public class SeismicChargesXWA : SeismicCharges
    {
        public SeismicChargesXWA() : base()
        {
            UpgradeInfo.Cost = 4;
            UpgradeInfo.LegalityInfo = new() { Legality.XWA };
        }
    }
}
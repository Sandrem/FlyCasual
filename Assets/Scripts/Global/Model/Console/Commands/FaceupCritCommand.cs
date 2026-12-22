using DamageDeckCardSE;
using Ship;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CommandsList
{
    public class CritCardCommand : GenericCommand
    {
        private Dictionary<string, Type> stringToType = new Dictionary<string, Type>()
        {
            { "blindedpilot",       typeof(BlindedPilot)        },
            { "consolefire",        typeof(ConsoleFire)         },
            { "damagedengine",      typeof(DamagedEngine)       },
            { "damagedsensorarray", typeof(DamagedSensorArray)  },
            { "directhit",          typeof(DirectHit)           },
            { "disabledpowerregulator", typeof(DisabledPowerRegulator)},
            { "fuelleak",           typeof(FuelLeak)            },
            { "hullbreach",         typeof(HullBreach)          },
            { "loosestabilizer",    typeof(LooseStabilizer)     },
            { "panickedpilot",      typeof(PanickedPilot)       },
            { "structuraldamage",   typeof(StructuralDamage)    },
            { "stunnedpilot",       typeof(StunnedPilot)        },
            { "weaponsfailure",     typeof(WeaponsFailure)      },
            { "woundedpilot",       typeof(WoundedPilot)        }
        };

        public CritCardCommand()
        {
            Keyword = "faceupcrit";
            string[] critList = stringToType.Keys.ToArray();
            string critListString = string.Join(", ", critList);
            Description = "Deals faceup damage card to ship\n" +
                            "faceupcrit id:<shipId> type:<critCardName>\n" +
                            "where critcardname: " + critListString;

            Console.AddAvailableCommand(this);
        }

        public override void Execute(Dictionary<string, string> parameters)
        {
            int shipId = -1;
            if (parameters.ContainsKey("id")) int.TryParse(parameters["id"], out shipId);

            Type critType = null;
            string typeString = (parameters.ContainsKey("type")) ? parameters["type"] : null;
            if (typeString != null)
            {
                stringToType.TryGetValue(typeString.ToLower(), out critType);
            }

            if (shipId != -1 && critType != null)
            {
                RegisterDealFaceupCrit(shipId, critType);
            }
            else
            {
                if (typeString != null && critType == null)
                {
                    Console.Write($"Unknown damage card type: {typeString}", color: "red");
                }
                ShowHelp();
            }
        }

        private void RegisterDealFaceupCrit(int shipId, Type critType)
        {
            GenericShip ship = Roster.AllShips.FirstOrDefault(n => n.Key == "ShipId:" + shipId).Value;

            if (ship != null)
            {
                GenericDamageCard critCard = (GenericDamageCard)System.Activator.CreateInstance(critType);
                DamageDecks.GetDamageDeck(ship.Owner.PlayerNo).PutOnTop(critCard);

                Triggers.RegisterTrigger(new Trigger()
                {
                    Name = "Console: dead faceup crit card",
                    TriggerType = TriggerTypes.OnAbilityDirect,
                    TriggerOwner = ship.Owner.PlayerNo,
                    EventHandler = delegate
                    {
                        ship.SufferHullDamage(
                            true,
                            new DamageSourceEventArgs
                            {
                                Source = "Console",
                                DamageType = DamageTypes.Console
                            },
                            Triggers.FinishTrigger
                        );
                    },
                });

                Triggers.ResolveTriggers(TriggerTypes.OnAbilityDirect, ShowMessage);
            }
            else
            {
                ShowHelp();
            }
        }

        private void ShowMessage()
        {
            Console.Write("FaceupCrit command is resolved", true);
        }
    }
}
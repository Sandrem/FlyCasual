using Movement;
using Ship;
using System.Collections.Generic;
using System.Linq;
using Tokens;

namespace RulesList
{
    public class StrainRule
    {
        public static event GenericShip.EventHandlerShipRefBool OnCheckIsStrained;

        public static bool CheckIsStrained(GenericShip ship)
        {
            // Ship is strained while it has 1 or more strain tokens, unless an ability overrides it
            bool result = ship.Tokens.HasToken<StrainToken>();

            OnCheckIsStrained?.Invoke(ship, ref result);

            return result;
        }

        public void CheckForStrainedDebuff(ref int count)
        {
            if (Combat.Defender.IsStrained)
            {
                Messages.ShowInfo("Strained: Defender rolls -1 defense die");
                Combat.Defender.Tokens.GetToken<StrainToken>().WasApplied = true;
                count--;
            }
        }

        public void TryRemoveAppliedStrainTokenAfterAttack(GenericShip ship)
        {
            List<StrainToken> strainTokens = Combat.Defender.Tokens.GetTokens<StrainToken>().Where(t => t.WasApplied).ToList();

            foreach (StrainToken token in strainTokens)
            {
                Triggers.RegisterTrigger(
                    new Trigger()
                    {
                        Name = "Remove Strain token",
                        TriggerOwner = Combat.Defender.Owner.PlayerNo,
                        TriggerType = TriggerTypes.OnAttackFinish,
                        EventHandler = delegate { RemoveAppliedStrainToken(Combat.Defender, token); }
                    }
                );
            }
        }

        private void RemoveAppliedStrainToken(GenericShip ship, StrainToken token)
        {
            ship.Tokens.RemoveToken(token, Triggers.FinishTrigger);
        }

        public void TryRemoveStrainTokenAfterManeuver(GenericShip ship)
        {
            if (Selection.ThisShip.Tokens.HasToken<StrainToken>() && Selection.ThisShip.GetLastManeuverColor() == MovementComplexity.Easy)
            {
                Triggers.RegisterTrigger(
                    new Trigger()
                    {
                        Name = "Remove Strain token",
                        TriggerOwner = Selection.ThisShip.Owner.PlayerNo,
                        TriggerType = TriggerTypes.OnMovementExecuted,
                        EventHandler = delegate { RemoveStrainToken(Selection.ThisShip); }
                    }
                );
            }
        }

        private void RemoveStrainToken(GenericShip ship)
        {
            ship.Tokens.RemoveToken(typeof(StrainToken), Triggers.FinishTrigger);
        }
    }
}


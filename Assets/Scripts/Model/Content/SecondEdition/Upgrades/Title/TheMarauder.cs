using Abilities.SecondEdition;
using Actions;
using ActionsList;
using Content;
using RulesList;
using Ship;
using Ship.SecondEdition.OmicronClassAttackShuttle;
using Tokens;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class TheMarauder : GenericUpgrade
    {
        public TheMarauder() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "The Marauder",
                type: UpgradeType.Title,
                cost: 0,
                restriction: new ShipRestriction(typeof(OmicronClassAttackShuttle)),
                isLimited: true,
                addActionLink: new LinkedActionInfo(typeof(FocusAction), typeof(ReinforceAction)),
                abilityType: typeof(TheMarauderAbility),
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "marauder-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    // You are not considered depleted or strained unless you have 2 or more deplete or strain tokens, respectively.
    // (You still remove 1 deplete and 1 strain token after you execute a blue maneuver.)
    public class TheMarauderAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            DepleteRule.OnCheckIsDepleted += CheckDepleted;
            StrainRule.OnCheckIsStrained += CheckStrained;
        }

        public override void DeactivateAbility()
        {
            DepleteRule.OnCheckIsDepleted -= CheckDepleted;
            StrainRule.OnCheckIsStrained -= CheckStrained;
        }

        private void CheckDepleted(GenericShip ship, ref bool isDepleted)
        {
            if (ship == HostShip && ship.Tokens.CountTokensByType<DepleteToken>() < 2) isDepleted = false;
        }

        private void CheckStrained(GenericShip ship, ref bool isStrained)
        {
            if (ship == HostShip && ship.Tokens.CountTokensByType<StrainToken>() < 2) isStrained = false;
        }
    }
}
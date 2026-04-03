using System.Linq;
using Kingmaker.Blueprints;
using Kingmaker.PubSubSystem;
using Kingmaker.UnitLogic.Buffs.Components;
using Kingmaker.UnitLogic.Parts;
using Kingmaker.RuleSystem.Rules.Damage;
using Kingmaker.RuleSystem;
using Kingmaker.RuleSystem.Rules;
using System;
using Kingmaker.EntitySystem.Stats;
using Kingmaker.UnitLogic.Mechanics;
using Kingmaker.Blueprints.Facts;
using Kingmaker.Enums;
using Kingmaker.UnitLogic;
using Kingmaker.Items;
using Kingmaker.Items.Slots;
using Kingmaker.Blueprints.Items.Armors;
using Kingmaker.Controllers.Units;

namespace CallOfTheWild.VeranaMechanics
{
    // Adds a stat bonus to a target stat equal to a source ability score modifier,
    // but only while wearing no armor and no shield.
    [AllowMultipleComponents]
    [AllowedOn(typeof(BlueprintUnitFact))]
    public class AddAbilityModToStatIfNoArmor : OwnedGameLogicComponent<UnitDescriptor>, IUnitActiveEquipmentSetHandler, IUnitEquipmentHandler, IGlobalSubscriber
    {
        public StatType source_stat;
        public StatType target_stat;
        public ModifierDescriptor descriptor;
        private ModifiableValue.Modifier m_Modifier;

        public override void OnTurnOn()
        {
            base.OnTurnOn();
            CheckArmor();
        }

        public override void OnTurnOff()
        {
            base.OnTurnOff();
            DeactivateModifier();
        }

        public void HandleUnitChangeActiveEquipmentSet(UnitDescriptor unit)
        {
            CheckArmor();
        }

        public void HandleEquipmentSlotUpdated(ItemSlot slot, ItemEntity previousItem)
        {
            if (slot.Owner != this.Owner)
                return;
            CheckArmor();
        }

        public void CheckArmor()
        {
            if (!Owner.Body.Armor.HasArmor && !Owner.Body.SecondaryHand.HasShield)
                ActivateModifier();
            else
                DeactivateModifier();
        }

        public void ActivateModifier()
        {
            var bonus = ((ModifiableValueAttributeStat)Owner.Stats.GetStat(source_stat)).Bonus;
            if (bonus <= 0)
            {
                DeactivateModifier();
                return;
            }

            if (m_Modifier != null)
            {
                if (m_Modifier.ModValue == bonus)
                    return;
                m_Modifier.Remove();
            }
            m_Modifier = Owner.Stats.GetStat(target_stat).AddModifier(bonus, this, descriptor);
        }

        public void DeactivateModifier()
        {
            if (m_Modifier != null)
                m_Modifier.Remove();
            m_Modifier = null;
        }
    }

    // Adds bonus damage on confirmed critical hits equal to half an ability score modifier.
    public class BonusDamageOnCritFromStat : RuleInitiatorLogicComponent<RuleCalculateDamage>
    {
        public StatType stat;

        public override void OnEventAboutToTrigger(RuleCalculateDamage evt)
        {
            if (!(evt.ParentRule?.AttackRoll?.IsCriticalConfirmed).GetValueOrDefault())
                return;

            var bonus = ((ModifiableValueAttributeStat)Owner.Stats.GetStat(stat)).Bonus / 2;
            if (bonus <= 0)
                return;

            var damage = new EnergyDamage(new DiceFormula(bonus, DiceType.D6), Kingmaker.Enums.Damage.DamageEnergyType.Divine);
            evt.DamageBundle.Add(damage);
        }

        public override void OnEventDidTrigger(RuleCalculateDamage evt)
        {
        }
    }

    // Adds a stat modifier as bonus to crit confirmation rolls.
    public class CriticalConfirmationBonusFromStat : RuleInitiatorLogicComponent<RuleAttackRoll>
    {
        public StatType stat;

        public override void OnEventAboutToTrigger(RuleAttackRoll evt)
        {
            var bonus = ((ModifiableValueAttributeStat)Owner.Stats.GetStat(stat)).Bonus;
            if (bonus > 0)
                evt.CriticalConfirmationBonus += bonus;
        }

        public override void OnEventDidTrigger(RuleAttackRoll evt)
        {
        }
    }

    // Reduces max HP by a stat modifier.
    public class ReduceHpByStat : OwnedGameLogicComponent<UnitDescriptor>
    {
        public StatType stat;
        private ModifiableValue.Modifier m_Modifier;

        public override void OnTurnOn()
        {
            base.OnTurnOn();
            var penalty = ((ModifiableValueAttributeStat)Owner.Stats.GetStat(stat)).Bonus;
            if (penalty > 0)
                m_Modifier = Owner.Stats.HitPoints.AddModifier(-penalty, this, ModifierDescriptor.UntypedStackable);
        }

        public override void OnTurnOff()
        {
            base.OnTurnOff();
            if (m_Modifier != null)
                m_Modifier.Remove();
            m_Modifier = null;
        }
    }

    // Heals a flat amount of HP each round (fast healing as a feature component).
    public class FastHealingFeature : OwnedGameLogicComponent<UnitDescriptor>, ITickEachRound
    {
        public int heal_amount;

        public void OnNewRound()
        {
            if (Owner.State.IsDead || Owner.Damage <= 0)
                return;
            Rulebook.Trigger(new RuleHealDamage(Owner.Unit, Owner.Unit, DiceFormula.Zero, heal_amount));
        }
    }
}

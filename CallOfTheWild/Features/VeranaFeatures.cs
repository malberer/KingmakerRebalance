using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Classes.Prerequisites;
using Kingmaker.Blueprints.Classes.Selection;
using Kingmaker.Blueprints.Classes.Spells;
using Kingmaker.Blueprints.Facts;
using Kingmaker.Blueprints.Items.Armors;
using Kingmaker.Blueprints.Items.Ecnchantments;
using Kingmaker.Blueprints.Items.Equipment;
using Kingmaker.Blueprints.Items.Shields;
using Kingmaker.Blueprints.Items.Weapons;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.Designers.Mechanics.Buffs;
using Kingmaker.Designers.Mechanics.Facts;
using Kingmaker.Designers.Mechanics.EquipmentEnchants;
using Kingmaker.ElementsSystem;
using Kingmaker.EntitySystem.Stats;
using Kingmaker.Enums;
using Kingmaker.Enums.Damage;
using Kingmaker.Localization;
using Kingmaker.ResourceLinks;
using Kingmaker.RuleSystem;
using Kingmaker.RuleSystem.Rules.Abilities;
using Kingmaker.UI.Common;
using Kingmaker.UnitLogic;
using Kingmaker.UnitLogic.Abilities;
using Kingmaker.UnitLogic.Abilities.Blueprints;
using Kingmaker.UnitLogic.Abilities.Components;
using Kingmaker.UnitLogic.Abilities.Components.AreaEffects;
using Kingmaker.UnitLogic.Abilities.Components.Base;
using Kingmaker.UnitLogic.Abilities.Components.CasterCheckers;
using Kingmaker.UnitLogic.Abilities.Components.TargetCheckers;
using Kingmaker.UnitLogic.ActivatableAbilities;
using Kingmaker.UnitLogic.Alignments;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Kingmaker.UnitLogic.Buffs.Components;
using Kingmaker.UnitLogic.Commands.Base;
using Kingmaker.UnitLogic.FactLogic;
using Kingmaker.UnitLogic.Mechanics;
using Kingmaker.UnitLogic.Mechanics.Actions;
using Kingmaker.UnitLogic.Mechanics.Components;
using Kingmaker.UnitLogic.Mechanics.Conditions;
using Kingmaker.UnitLogic.Parts;
using Kingmaker.Utility;
using static Kingmaker.UnitLogic.ActivatableAbilities.ActivatableAbilityResourceLogic;
using static Kingmaker.UnitLogic.Commands.Base.UnitCommand;

namespace CallOfTheWild
{
    public class VeranaFeatures
    {
        static public BlueprintFeature mesmerising_grace;
        static public BlueprintFeature fortunes_edge;
        static public BlueprintFeature all_eyes_on_me;
        static public BlueprintItemArmor green_dress;
        static public BlueprintItemArmor green_dress_act1;
        static public BlueprintItemArmor green_dress_act2;
        static public BlueprintItemArmor green_dress_act3;
        static public BlueprintItemArmor green_dress_act4;

        static LibraryScriptableObject library => Main.library;

        static public void create()
        {
            createMesmerisingGrace();
            createFortunesEdge();
            createAllEyesOnMe();
            createGreenDresses();
        }

        static void createMesmerisingGrace()
        {
            mesmerising_grace = Helpers.CreateFeature("MesmerisingGraceFeature",
                                                      "Mesmerising Grace",
                                                      "While wearing no armor and no shield, add Charisma modifier as a dodge bonus to AC and as a morale bonus to Reflex saves. Lost if helpless.",
                                                      "df160c314cd846398ea2ffa6f45dda28",
                                                      Helpers.GetIcon("4be5757b85af47545a5789f1d03abda9"), //mobility
                                                      FeatureGroup.None,
                                                      Helpers.Create<VeranaMechanics.AddAbilityModToStatIfNoArmor>(c =>
                                                      {
                                                          c.source_stat = StatType.Charisma;
                                                          c.target_stat = StatType.AC;
                                                          c.descriptor = ModifierDescriptor.Dodge;
                                                      }),
                                                      Helpers.Create<VeranaMechanics.AddAbilityModToStatIfNoArmor>(c =>
                                                      {
                                                          c.source_stat = StatType.Charisma;
                                                          c.target_stat = StatType.SaveReflex;
                                                          c.descriptor = ModifierDescriptor.Morale;
                                                      })
                                                     );
        }

        static void createFortunesEdge()
        {
            fortunes_edge = Helpers.CreateFeature("FortunesEdgeFeature",
                                                   "Fortune's Edge",
                                                   "On a confirmed critical hit, deal bonus divine damage equal to half your Charisma modifier in d6s. "
                                                   + "Add Charisma modifier as a bonus to critical hit confirmation rolls. "
                                                   + "Maximum HP is permanently reduced by Charisma modifier.",
                                                   "427635f4d55547d5b78bb754d2bb6b34",
                                                   Helpers.GetIcon("82962a820ebc0e7408b8582fdc3f4c0c"), //sense vitals
                                                   FeatureGroup.None,
                                                   Helpers.Create<VeranaMechanics.BonusDamageOnCritFromStat>(c =>
                                                   {
                                                       c.stat = StatType.Charisma;
                                                   }),
                                                   Helpers.Create<VeranaMechanics.CriticalConfirmationBonusFromStat>(c =>
                                                   {
                                                       c.stat = StatType.Charisma;
                                                   }),
                                                   Helpers.Create<VeranaMechanics.ReduceHpByStat>(c =>
                                                   {
                                                       c.stat = StatType.Charisma;
                                                   })
                                                  );
        }

        static void createAllEyesOnMe()
        {
            all_eyes_on_me = Helpers.CreateFeature("AllEyesOnMeFeature",
                                                    "All Eyes on Me",
                                                    "While wearing no armor: +1 morale bonus to attack rolls and +1 morale bonus to sneak attack damage.",
                                                    "eee77ffc1ac64bfaad2c8e035b90566e",
                                                    Helpers.GetIcon("fd4d9fd7f87575d47aafe2a64a6e2d8d"), //hideous laughter
                                                    FeatureGroup.None,
                                                    Helpers.CreateAddStatBonus(StatType.AdditionalAttackBonus, 1, ModifierDescriptor.Morale),
                                                    Helpers.CreateAddStatBonus(StatType.SneakAttack, 1, ModifierDescriptor.Morale)
                                                   );
        }

        static readonly string dress_flavor = "Taldan silk, deep emerald, gold threadwork in a thorned-vine pattern. "
            + "A bonded Fey artifact — an ancient First World hag's lure woven into the gold thread, designed for changeling blood.";

        static BlueprintItemArmor copyRobe(string name, string guid, string displayName, string description)
        {
            var protector_robe = library.Get<BlueprintItemArmor>("70c13c319f3d18841bb4c4e5c27125c9");
            var item = library.CopyAndAdd<BlueprintItemArmor>(protector_robe.AssetGuid, name, guid);
            item.RemoveComponents<EquipmentRestrictionClass>();
            Helpers.SetField(item, "m_DisplayNameText", Helpers.CreateString($"{name}.Name", displayName));
            Helpers.SetField(item, "m_DescriptionText", Helpers.CreateString($"{name}.Description", description));
            return item;
        }

        static BlueprintArmorEnchantment createDressEnchantment(string name, string displayName, string description,
            BlueprintFeature feature, string guid, params BlueprintComponent[] statBonuses)
        {
            var components = new List<BlueprintComponent>(statBonuses);
            if (feature != null)
                components.Add(Helpers.Create<AddUnitFeatureEquipment>(a => a.Feature = feature));
            return Common.createArmorEnchantment(name, displayName, description,
                "", "", guid, 0, 0, components.ToArray());
        }

        static void createGreenDresses()
        {
            // ---- Acquisition (campaign start): +4 CHA, +2 Initiative insight ----
            green_dress = copyRobe("GreenDressItem", "260d0a42b38843c1bc81a3cb100f50d0",
                "The Green Dress",
                dress_flavor + "\n+4 enhancement CHA, +2 insight Initiative.");

            var acqEnch = createDressEnchantment("GreenDressAcqEnchantment", "Fey Binding",
                "+4 enhancement bonus to Charisma, +2 insight bonus to Initiative.", null, "9084e29c9c524164b970efcf297de1d5",
                Helpers.CreateAddStatBonus(StatType.Charisma, 4, ModifierDescriptor.Enhancement),
                Helpers.CreateAddStatBonus(StatType.Initiative, 2, ModifierDescriptor.Insight));
            Helpers.SetField(green_dress, "m_Enchantments", new BlueprintEquipmentEnchantment[] { acqEnch });
            Helpers.SetField(green_dress, "m_Cost", 16000);

            // ---- Act 1: +6 CHA, +2 Initiative insight ----
            green_dress_act1 = copyRobe("GreenDressAct1Item", "4c98333f709b46b089ccd212da836679",
                "The Green Dress (Awakened)",
                dress_flavor + " The silk is warmer than it should be.\n+6 enhancement CHA, +2 insight Initiative.");

            var act1Ench = createDressEnchantment("GreenDressAct1Enchantment", "Fey Binding (Awakened)",
                "+6 enhancement bonus to Charisma, +2 insight bonus to Initiative.", null, "8c7675839b39441dab31df820eeb1e81",
                Helpers.CreateAddStatBonus(StatType.Charisma, 6, ModifierDescriptor.Enhancement),
                Helpers.CreateAddStatBonus(StatType.Initiative, 2, ModifierDescriptor.Insight));
            Helpers.SetField(green_dress_act1, "m_Enchantments", new BlueprintEquipmentEnchantment[] { act1Ench });
            Helpers.SetField(green_dress_act1, "m_Cost", 36000);

            // ---- Act 2: +8 CHA, +2 DEX, +1 natural armor, +2 Initiative insight, +2 profane vs mind-affecting, fast healing 1 ----
            green_dress_act2 = copyRobe("GreenDressAct2Item", "388ec68015c24bd58345f4d5db66b28f",
                "The Green Dress (Bound)",
                dress_flavor + " The gold vines have begun to grow.\n"
                + "+8 enhancement CHA, +2 enhancement DEX, +1 natural armor, +2 insight Initiative, "
                + "+2 profane bonus on saves vs. mind-affecting, fast healing 1.");

            var act2Feature = Helpers.CreateFeature("GreenDressAct2Feature", "", "",
                "19ecf1b781cd45c396f49bfb3292189a", null, FeatureGroup.None,
                Common.createContextSavingThrowBonusAgainstDescriptor(
                    Common.createSimpleContextValue(2), ModifierDescriptor.Profane, SpellDescriptor.MindAffecting),
                Helpers.Create<VeranaMechanics.FastHealingFeature>(c => c.heal_amount = 1));
            act2Feature.HideInCharacterSheetAndLevelUp = true;

            var act2Ench = createDressEnchantment("GreenDressAct2Enchantment", "Fey Binding (Bound)",
                "+8 CHA, +2 DEX, +1 natural armor, +2 Initiative, +2 profane vs. mind-affecting, fast healing 1.",
                act2Feature, "14ef77579eab4e26a4e6597ebe113571",
                Helpers.CreateAddStatBonus(StatType.Charisma, 8, ModifierDescriptor.Enhancement),
                Helpers.CreateAddStatBonus(StatType.Dexterity, 2, ModifierDescriptor.Enhancement),
                Helpers.CreateAddStatBonus(StatType.AC, 1, ModifierDescriptor.NaturalArmor),
                Helpers.CreateAddStatBonus(StatType.Initiative, 2, ModifierDescriptor.Insight));
            Helpers.SetField(green_dress_act2, "m_Enchantments", new BlueprintEquipmentEnchantment[] { act2Ench });
            Helpers.SetField(green_dress_act2, "m_Cost", 64000);

            // ---- Act 3: +8 CHA, +4 DEX, +2 natural armor, +4 Initiative insight, +4 profane vs mind-affecting, 25% fortification, SR 21, fast healing 2 ----
            green_dress_act3 = copyRobe("GreenDressAct3Item", "25b2c476a5c5488db4767376f4e299d7",
                "The Green Dress (Consuming)",
                dress_flavor + " The fabric glows with a faint emerald phosphorescence.\n"
                + "+8 enhancement CHA, +4 enhancement DEX, +2 natural armor, +4 insight Initiative, "
                + "+4 profane bonus on saves vs. mind-affecting, 25% fortification, SR 21, fast healing 2.");

            var act3Feature = Helpers.CreateFeature("GreenDressAct3Feature", "", "",
                "377186a2636241d0862d3898e5528e34", null, FeatureGroup.None,
                Common.createContextSavingThrowBonusAgainstDescriptor(
                    Common.createSimpleContextValue(4), ModifierDescriptor.Profane, SpellDescriptor.MindAffecting),
                Common.createAddFortification(25),
                Helpers.Create<AddSpellResistance>(a => a.Value = Common.createSimpleContextValue(21)),
                Helpers.Create<VeranaMechanics.FastHealingFeature>(c => c.heal_amount = 2));
            act3Feature.HideInCharacterSheetAndLevelUp = true;

            var act3Ench = createDressEnchantment("GreenDressAct3Enchantment", "Fey Binding (Consuming)",
                "+8 CHA, +4 DEX, +2 natural armor, +4 Initiative, +4 profane vs. mind-affecting, 25% fortification, SR 21, fast healing 2.",
                act3Feature, "87625bc5c60d4a2792cce776c9dc6a9c",
                Helpers.CreateAddStatBonus(StatType.Charisma, 8, ModifierDescriptor.Enhancement),
                Helpers.CreateAddStatBonus(StatType.Dexterity, 4, ModifierDescriptor.Enhancement),
                Helpers.CreateAddStatBonus(StatType.AC, 2, ModifierDescriptor.NaturalArmor),
                Helpers.CreateAddStatBonus(StatType.Initiative, 4, ModifierDescriptor.Insight));
            Helpers.SetField(green_dress_act3, "m_Enchantments", new BlueprintEquipmentEnchantment[] { act3Ench });
            Helpers.SetField(green_dress_act3, "m_Cost", 120000);

            // ---- Act 4 (Tamed): +10 CHA, +4 DEX, +2 natural armor, +4 Initiative insight, +4 profane vs mind-affecting, 25% fortification, SR 25, fast healing 2, +1 profane attack/damage ----
            green_dress_act4 = copyRobe("GreenDressAct4Item", "42fc10e4fdf949579fb49990bb2b6510",
                "The Green Dress (Tamed)",
                dress_flavor + " The dress obeys. The vines rest flat when told.\n"
                + "+10 enhancement CHA, +4 enhancement DEX, +2 natural armor, +4 insight Initiative, "
                + "+4 profane bonus on saves vs. mind-affecting, 25% fortification, SR 25, fast healing 2, "
                + "+1 profane bonus to attack and damage.");

            var act4Feature = Helpers.CreateFeature("GreenDressAct4Feature", "", "",
                "751edfb9cd6941f4b00f2fe17c78bebc", null, FeatureGroup.None,
                Common.createContextSavingThrowBonusAgainstDescriptor(
                    Common.createSimpleContextValue(4), ModifierDescriptor.Profane, SpellDescriptor.MindAffecting),
                Common.createAddFortification(25),
                Helpers.Create<AddSpellResistance>(a => a.Value = Common.createSimpleContextValue(25)),
                Helpers.Create<VeranaMechanics.FastHealingFeature>(c => c.heal_amount = 2));
            act4Feature.HideInCharacterSheetAndLevelUp = true;

            var act4Ench = createDressEnchantment("GreenDressAct4Enchantment", "Fey Binding (Tamed)",
                "+10 CHA, +4 DEX, +2 natural armor, +4 Initiative, +4 profane vs. mind-affecting, 25% fortification, SR 25, fast healing 2, +1 profane attack/damage.",
                act4Feature, "a1f5ed6ed37345b6b9d72c461c27ae64",
                Helpers.CreateAddStatBonus(StatType.Charisma, 10, ModifierDescriptor.Enhancement),
                Helpers.CreateAddStatBonus(StatType.Dexterity, 4, ModifierDescriptor.Enhancement),
                Helpers.CreateAddStatBonus(StatType.AC, 2, ModifierDescriptor.NaturalArmor),
                Helpers.CreateAddStatBonus(StatType.Initiative, 4, ModifierDescriptor.Insight),
                Helpers.CreateAddStatBonus(StatType.AdditionalAttackBonus, 1, ModifierDescriptor.Profane),
                Helpers.CreateAddStatBonus(StatType.AdditionalDamage, 1, ModifierDescriptor.Profane));
            Helpers.SetField(green_dress_act4, "m_Enchantments", new BlueprintEquipmentEnchantment[] { act4Ench });
            Helpers.SetField(green_dress_act4, "m_Cost", 200000);
        }
    }
}

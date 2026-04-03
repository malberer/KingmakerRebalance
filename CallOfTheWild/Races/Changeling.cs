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

namespace CallOfTheWild.Races
{
    public class Changeling
    {
        static public BlueprintRace race;

        static public BlueprintFeature ability_modifiers;
        static public BlueprintFeature natural_armor;
        static public BlueprintFeature claws;
        static public BlueprintFeature darkvision;
        static public BlueprintFeature green_widow;
        static public BlueprintFeature object_of_desire;
        static public BlueprintFeature psychic_insight;

        static LibraryScriptableObject library => Main.library;

        static public void create()
        {
            createRace();
            createAbilityModifiers();
            createNaturalArmor();
            createClaws();
            createDarkvision();
            createGreenWidow();
            createObjectOfDesire();
            createPsychicInsight();
            assembleRace();
            registerRace();
        }

        static void createRace()
        {
            var human = library.Get<BlueprintRace>("0a5d473ead98b0646b94495af250fdc4");
            race = library.CopyAndAdd<BlueprintRace>(human.AssetGuid, "ChangelingRace", "fa6e2c8051564464a6b9921eb71e5a6a");
            race.name = "ChangelingRace";
            race.SelectableRaceStat = false;
            race.Features = new BlueprintFeature[0];
        }

        static void createAbilityModifiers()
        {
            ability_modifiers = Helpers.CreateFeature("ChangelingAbilityModifiers",
                                                      "Changeling",
                                                      "Changelings receive +2 Wisdom, +2 Charisma, and -2 Constitution.",
                                                      "29b0b7c4d826485f8f0fef459d48bb55",
                                                      null,
                                                      FeatureGroup.None,
                                                      Helpers.CreateAddStatBonus(StatType.Wisdom, 2, ModifierDescriptor.Racial),
                                                      Helpers.CreateAddStatBonus(StatType.Charisma, 2, ModifierDescriptor.Racial),
                                                      Helpers.CreateAddStatBonus(StatType.Constitution, -2, ModifierDescriptor.Racial)
                                                     );
        }

        static void createNaturalArmor()
        {
            natural_armor = Helpers.CreateFeature("ChangelingNaturalArmor",
                                                  "Natural Armor",
                                                  "Changelings have a +1 natural armor bonus to AC.",
                                                  "95235b5e753743f185020dba79fcae4c",
                                                  null,
                                                  FeatureGroup.None,
                                                  Helpers.CreateAddStatBonus(StatType.AC, 1, ModifierDescriptor.NaturalArmor)
                                                 );
        }

        static void createClaws()
        {
            var claw1d4 = library.Get<BlueprintItemWeapon>("118fdd03e569a66459ab01a20af6811a");

            claws = Helpers.CreateFeature("ChangelingClaws",
                                          "Claws",
                                          "Changelings have two claw attacks that each deal 1d4 points of damage. These are primary natural attacks.",
                                          "3039864209d34fd49a0ece40e7a2badc",
                                          Helpers.GetIcon("f68af48f9ebf32549b5f9fdc4edfd475"), //claws
                                          FeatureGroup.None,
                                          Helpers.Create<AddAdditionalLimb>(a => a.Weapon = claw1d4),
                                          Helpers.Create<AddAdditionalLimb>(a => a.Weapon = claw1d4)
                                         );
        }

        static void createDarkvision()
        {
            darkvision = Helpers.CreateFeature("ChangelingDarkvision",
                                              "Darkvision",
                                              "Changelings can see in the dark up to 60 feet.",
                                              "dca5690c249c496092d12d0d801e3cf5",
                                              null,
                                              FeatureGroup.None
                                             );
        }

        static void createGreenWidow()
        {
            green_widow = Helpers.CreateFeature("ChangelingGreenWidow",
                                                "Green Widow",
                                                "The changeling gains a +2 racial bonus on Persuasion checks.",
                                                "d0a34f74728d4b61a881ae10aca0f0de",
                                                null,
                                                FeatureGroup.None,
                                                Helpers.CreateAddStatBonus(StatType.SkillPersuasion, 2, ModifierDescriptor.Racial)
                                               );
        }

        static void createObjectOfDesire()
        {
            object_of_desire = Helpers.CreateFeature("ChangelingObjectOfDesire",
                                                     "Object of Desire",
                                                     "The changeling gains a +1 racial bonus on Persuasion checks against humanoids.",
                                                     "85d40280bfc844e4b71542cdd660126d",
                                                     null,
                                                     FeatureGroup.None,
                                                     Helpers.CreateAddStatBonus(StatType.SkillPersuasion, 1, ModifierDescriptor.UntypedStackable)
                                                    );
        }

        static void createPsychicInsight()
        {
            var guidance_buff = library.Get<BlueprintBuff>("ec931b882e806ce42906597e5585c13f");

            var resource = Helpers.CreateAbilityResource("ChangelingPsychicInsightResource", "", "", "926d78e342504a788e5da24400e6da52", null);
            resource.SetIncreasedByLevelStartPlusDivStep(0, 1, 1, 1, 1, 0, 1.0f, new BlueprintCharacterClass[0]);

            var buff = Helpers.CreateBuff("ChangelingPsychicInsightBuff",
                                          "Psychic Insight",
                                          "As a swift action, the changeling can tap into her empathic gift to gain supernatural insight. "
                                          + "She gains an insight bonus equal to 1/2 her character level (minimum +1) on her next ability check, attack roll, or skill check. "
                                          + "This ability can be used once per character level per day.",
                                          "6ae1f185383e4f35a7a44951f5204cdc",
                                          guidance_buff.Icon,
                                          null,
                                          Helpers.CreateAddContextStatBonus(StatType.AdditionalAttackBonus, ModifierDescriptor.Insight),
                                          Common.createAbilityScoreCheckBonus(Helpers.CreateContextValue(AbilityRankType.Default), ModifierDescriptor.Insight),
                                          Helpers.Create<BuffAllSkillsBonus>(b => { b.Value = 1; b.Descriptor = ModifierDescriptor.Insight; b.Multiplier = Helpers.CreateContextValue(AbilityRankType.Default); }),
                                          Helpers.CreateContextRankConfig(baseValueType: ContextRankBaseValueType.CharacterLevel, progression: ContextRankProgression.Div2, min: 1)
                                         );

            var remove_self = Helpers.CreateActionList(Common.createContextActionRemoveBuff(buff));
            buff.AddComponents(guidance_buff.GetComponent<AddInitiatorAttackRollTrigger>().CreateCopy(a => a.Action = remove_self),
                               guidance_buff.GetComponent<AddInitiatorPartySkillRollTrigger>().CreateCopy(a => a.Action = remove_self),
                               guidance_buff.GetComponent<AddInitiatorSkillRollTrigger>().CreateCopy(a => a.Action = remove_self)
                              );

            var ability = Helpers.CreateAbility("ChangelingPsychicInsightAbility",
                                                buff.Name,
                                                buff.Description,
                                                "23cce23380924c70ab8f07f4bd168fa7",
                                                buff.Icon,
                                                AbilityType.SpellLike,
                                                CommandType.Swift,
                                                AbilityRange.Personal,
                                                Helpers.oneRoundDuration,
                                                "",
                                                Helpers.CreateSpellComponent(SpellSchool.Divination),
                                                Helpers.CreateRunActions(Common.createContextActionApplySpellBuff(buff, Helpers.CreateContextDuration(1))),
                                                Common.createAbilitySpawnFx("c388856d0e8855f429a83ccba67944ba", anchor: AbilitySpawnFxAnchor.SelectedTarget),
                                                resource.CreateResourceLogic()
                                                );

            ability.setMiscAbilityParametersSelfOnly();

            psychic_insight = Common.AbilityToFeature(ability, false, "76b4ad2c339e403687be437548af69f7");
            psychic_insight.AddComponent(resource.CreateAddAbilityResource());
        }

        static void assembleRace()
        {
            race.Features = new BlueprintFeature[]
            {
                ability_modifiers,
                natural_armor,
                claws,
                darkvision,
                green_widow,
                object_of_desire,
                psychic_insight
            };

            race.SetNameDescription("Changeling",
                "Born of hags and raised by unsuspecting foster parents, changelings are the offspring of hag mothers and mortal fathers. "
                + "Most changelings are born to green hags, and exhibit telltale signs of their heritage: pale skin, dark hair, and sharp features. "
                + "Though many fight against it, the call of their mothers is strong, and some eventually succumb to the lure of the coven.\n\n"
                + "Changelings receive +2 Wisdom, +2 Charisma, and -2 Constitution. They have natural armor, darkvision, two claw attacks, "
                + "and a racial bonus to Persuasion from their Green Widow heritage.");
        }

        static void registerRace()
        {
            var progressionRoot = Main.library.Root.Progression;
            var races = progressionRoot.CharacterRaces.ToList();
            races.Add(race);
            races.Sort((x, y) => x.Name.CompareTo(y.Name));
            progressionRoot.CharacterRaces = races.ToArray();
        }
    }
}

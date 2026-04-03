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

namespace CallOfTheWild
{
    public class Assassin
    {
        static LibraryScriptableObject library => Main.library;
        internal static bool test_mode = false;

        static public BlueprintCharacterClass assassin_class;
        static public BlueprintProgression assassin_progression;

        static public BlueprintFeature death_attack;
        static public BlueprintAbility death_attack_ability;
        static public BlueprintFeature poison_use;
        static public BlueprintFeature sneak_attack_give;
        static public BlueprintFeature save_vs_poison;
        static public BlueprintFeature quiet_death;
        static public BlueprintFeature hidden_thoughts;
        static public BlueprintFeature swift_death;
        static public BlueprintFeature hide_in_plain_sight;
        static public BlueprintFeature true_death;
        static public BlueprintFeature invisible_blade;
        static public BlueprintFeature angel_of_death;
        static public BlueprintAbilityResource swift_death_resource;


        internal static void createAssassinClass()
        {
            var rogue_class = library.Get<BlueprintCharacterClass>("299aa766dee3cbf4790da4efb8c72484");
            var savesPrestigeLow = library.Get<BlueprintStatProgression>("dc5257e1100ad0d48b8f3b9798421c72");
            var savesPrestigeHigh = library.Get<BlueprintStatProgression>("1f309006cd2855e4e91a6c3707f3f700");
            var sneak_attack = library.Get<BlueprintFeature>("9b9eac6709e1c084cb18c3a366e0ec87");

            assassin_class = Helpers.Create<BlueprintCharacterClass>();
            assassin_class.name = "AssassinClass";
            library.AddAsset(assassin_class, "d7f14e1c0000400180000000000000a1");

            assassin_class.LocalizedName = Helpers.CreateString("AssassinClass.Name", "Assassin");
            assassin_class.LocalizedDescription = Helpers.CreateString("AssassinClass.Description",
                "A mercenary undertaking his task with cold, professional detachment, the assassin is equally adept at espionage, bounty hunting, and terrorism. At his core, an assassin is a targeted killer who can study a target for a short period of time and then deliver a blow that can kill his target before the victim can react.\n"
                + "Assassins can fill a variety of roles in a group, but their niche is infiltration and taking out a specific target. An assassin's role in the party should take advantage of his unique ability to study a target and then deliver a devastating death attack, as well as his skill at remaining unseen.");

            assassin_class.m_Icon = rogue_class.Icon;
            assassin_class.SkillPoints = 4;
            assassin_class.HitDie = DiceType.D8;
            assassin_class.BaseAttackBonus = rogue_class.BaseAttackBonus; // 3/4 BAB
            assassin_class.FortitudeSave = savesPrestigeLow;
            assassin_class.ReflexSave = savesPrestigeHigh;
            assassin_class.WillSave = savesPrestigeLow;
            assassin_class.ClassSkills = new StatType[]
            {
                StatType.SkillStealth,
                StatType.SkillPerception,
                StatType.SkillPersuasion,
                StatType.SkillThievery,
                StatType.SkillUseMagicDevice,
                StatType.SkillAthletics,
                StatType.SkillMobility,
                StatType.SkillKnowledgeWorld,
            };
            assassin_class.IsDivineCaster = false;
            assassin_class.IsArcaneCaster = false;
            assassin_class.PrestigeClass = true;
            assassin_class.StartingGold = rogue_class.StartingGold;
            assassin_class.PrimaryColor = rogue_class.PrimaryColor;
            assassin_class.SecondaryColor = rogue_class.SecondaryColor;
            assassin_class.RecommendedAttributes = new StatType[] { StatType.Intelligence, StatType.Dexterity };
            assassin_class.EquipmentEntities = rogue_class.EquipmentEntities;
            assassin_class.MaleEquipmentEntities = rogue_class.MaleEquipmentEntities;
            assassin_class.FemaleEquipmentEntities = rogue_class.FemaleEquipmentEntities;
            assassin_class.StartingItems = rogue_class.StartingItems;
            assassin_class.ComponentsArray = rogue_class.ComponentsArray;

            // Non-good alignment required
            assassin_class.AddComponent(Common.createPrerequisiteAlignment(
                AlignmentMaskType.LawfulNeutral | AlignmentMaskType.TrueNeutral | AlignmentMaskType.ChaoticNeutral |
                AlignmentMaskType.LawfulEvil | AlignmentMaskType.NeutralEvil | AlignmentMaskType.ChaoticEvil));
            assassin_class.AddComponent(Helpers.PrerequisiteStatValue(StatType.SkillStealth, 5));
            assassin_class.AddComponent(Helpers.PrerequisiteFeature(sneak_attack));

            createAssassinProgression();
            assassin_class.Progression = assassin_progression;

            Helpers.RegisterClass(assassin_class);
        }


        static void createAssassinProgression()
        {
            var uncanny_dodge = library.Get<BlueprintFeature>("3c08d842e802c3e4eb19d15496145709");
            var improved_uncanny_dodge = library.Get<BlueprintFeature>("485a18c05792521459c7d06c63128c79");

            // quiet_death and invisible_blade must be created BEFORE death_attack —
            // the death_attack ability checks for them in its kill branch.
            createQuietDeath();
            createInvisibleBlade();

            createDeathAttack();
            createPoisonUse();
            createSneakAttackGive();
            createSaveVsPoison();
            createHiddenThoughts();
            createSwiftDeathAndAngelOfDeath();
            createHideInPlainSight();
            createTrueDeath();

            assassin_progression = Helpers.CreateProgression(
                "AssassinProgression",
                assassin_class.Name,
                assassin_class.Description,
                "d7f14e1c0000400180000000000000a2",
                assassin_class.Icon,
                FeatureGroup.None
            );
            assassin_progression.Classes = getAssassinArray();

            assassin_progression.LevelEntries = new LevelEntry[]
            {
                Helpers.LevelEntry(1,  death_attack, poison_use, sneak_attack_give),
                Helpers.LevelEntry(2,  save_vs_poison, uncanny_dodge),
                Helpers.LevelEntry(3,  quiet_death, sneak_attack_give),
                Helpers.LevelEntry(4,  hidden_thoughts),
                Helpers.LevelEntry(5,  improved_uncanny_dodge, sneak_attack_give),
                Helpers.LevelEntry(6,  swift_death),
                Helpers.LevelEntry(7,  hide_in_plain_sight, sneak_attack_give),
                Helpers.LevelEntry(8,  true_death),
                Helpers.LevelEntry(9,  invisible_blade, sneak_attack_give),
                Helpers.LevelEntry(10, angel_of_death),
            };

            assassin_progression.UIDeterminatorsGroup = new BlueprintFeatureBase[] { death_attack };
            assassin_progression.UIGroups = new UIGroup[]
            {
                Helpers.CreateUIGroup(sneak_attack_give, sneak_attack_give, sneak_attack_give, sneak_attack_give, sneak_attack_give),
                Helpers.CreateUIGroup(uncanny_dodge, improved_uncanny_dodge, hide_in_plain_sight),
                Helpers.CreateUIGroup(poison_use, save_vs_poison, hidden_thoughts, true_death),
                Helpers.CreateUIGroup(quiet_death, swift_death, invisible_blade, angel_of_death),
            };
        }


        // Created before createDeathAttack() so the death attack ability can reference it.
        static void createQuietDeath()
        {
            var invisibility_buff = library.Get<BlueprintBuff>("525f980cb29bc2240b93e953974cb325");
            quiet_death = Helpers.CreateFeature(
                "AssassinQuietDeathFeature",
                "Quiet Death",
                "Whenever the assassin kills a creature using her death attack, she becomes briefly invisible as nearby enemies fail to identify the killer. This grants 1 round of invisibility after a successful death attack kill. Enemies can still spot the assassin through Perception checks.",
                "d7f14e1c0000400180000000000000b1",
                invisibility_buff.Icon,
                FeatureGroup.None
            );
        }


        // Created before createDeathAttack() so the death attack ability can reference it.
        static void createInvisibleBlade()
        {
            var improved_invisibility_buff = library.Get<BlueprintBuff>("e6b35473a237a6045969253beb09777c");
            invisible_blade = Helpers.CreateFeature(
                "AssassinInvisibleBladeFeature",
                "Invisible Blade",
                "The assassin's technique has become so refined that after a death attack kill, her presence is completely undetectable for 1 round. This upgrades Quiet Death: the assassin gains greater invisibility (which persists even through further attacks) rather than standard invisibility.",
                "d7f14e1c0000400180000000000000b8",
                improved_invisibility_buff.Icon,
                FeatureGroup.None
            );
        }


        static void createDeathAttack()
        {
            var sneak_attack = library.Get<BlueprintFeature>("9b9eac6709e1c084cb18c3a366e0ec87");
            var invisibility_buff = library.Get<BlueprintBuff>("525f980cb29bc2240b93e953974cb325");
            var improved_invisibility_buff = library.Get<BlueprintBuff>("e6b35473a237a6045969253beb09777c");

            var da_buff = Helpers.CreateBuff("AssassinDeathAttackBuff",
                "Mark for Death",
                "This target has been marked for death. The assassin's next sneak attack against this flat-footed creature triggers a Fortitude saving throw (DC = 10 + assassin level + Intelligence modifier) or death.",
                "d7f14e1c0000400180000000000000a3",
                sneak_attack.Icon,
                null);
            da_buff.Stacking = StackingType.Stack;

            var da_cooldown_buff = Helpers.CreateBuff("AssassinDeathAttackCooldownBuff",
                "Death Attack Cooldown",
                "This target cannot be marked for death again for 24 hours.",
                "d7f14e1c0000400180000000000000a4",
                sneak_attack.Icon,
                null);
            da_cooldown_buff.Stacking = StackingType.Stack;

            var apply_cooldown = Helpers.CreateConditional(
                Common.createContextConditionHasBuffFromCaster(da_cooldown_buff),
                null,
                Common.createContextActionApplyBuff(da_cooldown_buff,
                    Helpers.CreateContextDuration(1, DurationRate.Days), dispellable: false));
            var apply_mark = Common.createContextActionApplyBuff(da_buff,
                Helpers.CreateContextDuration(2, DurationRate.Rounds), dispellable: false);

            // Stealth-after-kill: check quiet_death / invisible_blade on the CASTER (initiator context)
            var apply_greater_invis = Common.createContextActionApplyBuff(improved_invisibility_buff,
                Helpers.CreateContextDuration(1, DurationRate.Rounds), dispellable: false);
            var apply_invis = Common.createContextActionApplyBuff(invisibility_buff,
                Helpers.CreateContextDuration(1, DurationRate.Rounds), dispellable: false);
            var stealth_after_kill = Helpers.CreateConditional(
                Common.createContextConditionHasFact(invisible_blade),
                apply_greater_invis,
                Helpers.CreateConditional(
                    Common.createContextConditionHasFact(quiet_death),
                    apply_invis));

            // The core death attack check: flat-footed AND has the study mark from this caster
            var attempt_death_attack = Helpers.CreateConditional(
                Helpers.CreateConditionsCheckerAnd(
                    Helpers.Create<ContextConditionIsFlatFooted>(),
                    Common.createContextConditionHasBuffFromCaster(da_buff)),
                Helpers.CreateActionSavingThrow(SavingThrowType.Fortitude,
                    Helpers.CreateConditionalSaved(
                        null,
                        new GameAction[] { Helpers.Create<ContextActionKillTarget>(), stealth_after_kill }
                    ))
            );

            var da_description =
                "If an assassin studies his victim for 1 round and the target is unaware of the danger, " +
                "she can deliver a death attack on the next sneak attack while the target is flat-footed. " +
                "The target must succeed at a Fortitude saving throw " +
                "(DC = 10 + assassin level + Intelligence modifier) or be slain. " +
                "If the save succeeds, the attack still deals sneak attack damage but has no additional effect. " +
                "Once a death attack attempt is made against a target, the assassin cannot target the same " +
                "creature again for 24 hours.";

            death_attack_ability = Helpers.CreateAbility("AssassinDeathAttackAbility",
                "Death Attack",
                da_description,
                "d7f14e1c0000400180000000000000a5",
                sneak_attack.Icon,
                AbilityType.Extraordinary,
                CommandType.Standard,
                AbilityRange.Close,
                "2 rounds",
                "",
                Helpers.CreateRunActions(apply_mark),
                Common.createAbilityTargetHasNoFactUnlessBuffsFromCaster(
                    new BlueprintBuff[] { da_cooldown_buff, da_buff }),
                Common.createAbilityTargetHasFact(true, Common.construct, Common.elemental, Common.undead),
                Helpers.Create<NonOffensiveActionMechanics.NonOffensiveAbility>()
            );
            death_attack_ability.setMiscAbilityParametersSingleTargetRangedHarmful();
            death_attack_ability.EffectOnEnemy = AbilityEffectOnUnit.None;
            death_attack_ability.EffectOnAlly = AbilityEffectOnUnit.None;

            death_attack = Helpers.CreateFeature("AssassinDeathAttackFeature",
                death_attack_ability.Name,
                death_attack_ability.Description,
                "d7f14e1c0000400180000000000000a6",
                sneak_attack.Icon,
                FeatureGroup.None,
                Helpers.CreateAddFact(death_attack_ability),
                Helpers.Create<AddInitiatorAttackRollTrigger>(a =>
                {
                    a.OnlyHit = true;
                    a.SneakAttack = true;
                    a.Action = Helpers.CreateActionList(attempt_death_attack);
                }),
                Helpers.Create<AddInitiatorAttackRollTrigger>(a =>
                {
                    a.OnlyHit = false;
                    a.Action = Helpers.CreateActionList(
                        apply_cooldown,
                        Common.createContextActionRemoveBuffFromCaster(da_buff));
                }),
                Common.createContextCalculateAbilityParamsBasedOnClass(assassin_class, StatType.Intelligence)
            );
        }


        static void createPoisonUse()
        {
            var sneak_attack = library.Get<BlueprintFeature>("9b9eac6709e1c084cb18c3a366e0ec87");
            poison_use = Helpers.CreateFeature("AssassinPoisonUseFeature",
                "Poison Use",
                "Assassins are trained in the use of poison and never risk accidentally poisoning themselves when applying poison to a blade. The assassin's constant exposure to toxins also toughens her constitution, granting a +2 competence bonus to Fortitude saving throws.",
                "d7f14e1c0000400180000000000000a7",
                sneak_attack.Icon,
                FeatureGroup.None,
                Helpers.CreateAddStatBonus(StatType.SaveFortitude, 2, ModifierDescriptor.Competence)
            );
        }


        static void createSneakAttackGive()
        {
            var sneak_attack = library.Get<BlueprintFeature>("9b9eac6709e1c084cb18c3a366e0ec87");
            sneak_attack_give = library.CopyAndAdd<BlueprintFeature>(
                "9b9eac6709e1c084cb18c3a366e0ec87",
                "AssassinSneakAttack",
                "d7f14e1c0000400180000000000000a8");
            sneak_attack_give.SetDescription(
                "At 1st level the assassin gains sneak attack +1d6. This improves by +1d6 at 3rd level " +
                "and every 2 levels thereafter (maximum +5d6 at 9th level). " +
                "This functions as the rogue sneak attack ability. " +
                "If the assassin already has sneak attack from another source, the bonuses stack.");
            sneak_attack_give.ComponentsArray = new BlueprintComponent[]
            {
                Helpers.Create<AddFeatureOnApply>(a => a.Feature = sneak_attack)
            };
        }


        static void createSaveVsPoison()
        {
            var sneak_attack = library.Get<BlueprintFeature>("9b9eac6709e1c084cb18c3a366e0ec87");
            save_vs_poison = Helpers.CreateFeature("AssassinSaveVsPoisonFeature",
                "Poison Resistance",
                "At 2nd level, the assassin gains a +2 resistance bonus on saving throws against poison. " +
                "This bonus increases to +4 at 4th level, +6 at 6th level, and +8 at 8th level.",
                "d7f14e1c0000400180000000000000a9",
                sneak_attack.Icon,
                FeatureGroup.None,
                Common.createContextSavingThrowBonusAgainstDescriptor(
                    Helpers.CreateContextValue(AbilityRankType.Default),
                    ModifierDescriptor.Resistance,
                    SpellDescriptor.Poison),
                Helpers.CreateContextRankConfig(
                    baseValueType: ContextRankBaseValueType.ClassLevel,
                    progression: ContextRankProgression.Custom,
                    classes: getAssassinArray(),
                    customProgression: new (int, int)[] { (3, 2), (5, 4), (7, 6), (10, 8) }
                )
            );
        }


        static void createHiddenThoughts()
        {
            var sneak_attack = library.Get<BlueprintFeature>("9b9eac6709e1c084cb18c3a366e0ec87");
            hidden_thoughts = Helpers.CreateFeature("AssassinHiddenThoughtsFeature",
                "Hidden Thoughts",
                "At 4th level, the assassin learns to conceal her true intentions and inner thoughts, " +
                "granting a +2 competence bonus on saving throws against mind-affecting effects.",
                "d7f14e1c0000400180000000000000b2",
                sneak_attack.Icon,
                FeatureGroup.None,
                Common.createSavingThrowBonusAgainstDescriptor(2, ModifierDescriptor.Competence, SpellDescriptor.MindAffecting)
            );
        }


        static void createSwiftDeathAndAngelOfDeath()
        {
            var sneak_attack = library.Get<BlueprintFeature>("9b9eac6709e1c084cb18c3a366e0ec87");

            // Shared resource: 1/day at levels 6–9, 2/day at level 10+
            swift_death_resource = Helpers.CreateAbilityResource(
                "AssassinSwiftDeathResource", "", "", "d7f14e1c0000400180000000000000b3", null);
            swift_death_resource.SetIncreasedByLevelStartPlusDivStep(
                1, 10, 1, 100, 0, 0, 0.0f, getAssassinArray());

            // Swift Death: copy of death_attack_ability as a swift action, 1/day
            var swift_ability = library.CopyAndAdd<BlueprintAbility>(
                death_attack_ability, "AssassinSwiftDeathAbility", "d7f14e1c0000400180000000000000b4");
            swift_ability.ActionType = CommandType.Swift;
            swift_ability.SetNameDescription("Swift Death",
                "Once per day, the assassin can attempt a death attack without a prior study round. " +
                "Using a swift action to mark her target, the assassin can attack in the same turn. " +
                "At 10th level, the assassin can use this ability twice per day (shared with Angel of Death).");
            swift_ability.AddComponent(swift_death_resource.CreateResourceLogic());

            swift_death = Helpers.CreateFeature("AssassinSwiftDeathFeature",
                swift_ability.Name,
                swift_ability.Description,
                "d7f14e1c0000400180000000000000b5",
                sneak_attack.Icon,
                FeatureGroup.None,
                Helpers.CreateAddFact(swift_ability),
                swift_death_resource.CreateAddAbilityResource()
            );

            // Angel of Death: second swift-death use at level 10 (same resource, second button)
            var angel_ability = library.CopyAndAdd<BlueprintAbility>(
                death_attack_ability, "AssassinAngelOfDeathAbility", "d7f14e1c0000400180000000000000b9");
            angel_ability.ActionType = CommandType.Swift;
            angel_ability.SetNameDescription("Angel of Death",
                "At 10th level, the assassin has mastered the art of killing. She can use her swift-action " +
                "death attack a second time per day (shared resource with Swift Death). " +
                "The assassin's perfected technique also increases all Death Attack save DCs by +2 " +
                "(granted by the True Death ability at 8th level).");
            angel_ability.AddComponent(swift_death_resource.CreateResourceLogic());

            angel_of_death = Helpers.CreateFeature("AssassinAngelOfDeathFeature",
                angel_ability.Name,
                angel_ability.Description,
                "d7f14e1c0000400180000000000000c1",
                sneak_attack.Icon,
                FeatureGroup.None,
                Helpers.CreateAddFact(angel_ability)
            );
        }


        static void createHideInPlainSight()
        {
            var hips_ability = library.CopyAndAdd<BlueprintAbility>(
                "b26a123a009d4a141ac9c19355913285",
                "AssassinHideInPlainSight",
                "d7f14e1c0000400180000000000000b6");
            hips_ability.RemoveComponents<AbilityCasterIsOnFavoredTerrain>();
            hips_ability.SetName("Hide in Plain Sight");
            hips_ability.Type = AbilityType.Supernatural;
            hips_ability.SetDescription(
                "At 7th level, an assassin can use the Stealth skill even while being observed. " +
                "As long as she is within 10 feet of an area of dim light, she can hide herself from " +
                "view in the open without anything to hide behind. She cannot, however, hide in her own shadow.");
            hide_in_plain_sight = Common.AbilityToFeature(hips_ability, false, "d7f14e1c0000400180000000000000c0");
        }


        static void createTrueDeath()
        {
            var sneak_attack = library.Get<BlueprintFeature>("9b9eac6709e1c084cb18c3a366e0ec87");
            var swift_ability = library.Get<BlueprintAbility>("d7f14e1c0000400180000000000000b4");
            var angel_ability = library.Get<BlueprintAbility>("d7f14e1c0000400180000000000000b9");

            true_death = Helpers.CreateFeature("AssassinTrueDeathFeature",
                "True Death",
                "At 8th level, the assassin's killing technique has been honed to such perfection that " +
                "her victims are extremely difficult to restore to life. This grants a +2 bonus to the " +
                "DC of all Death Attack saving throws.",
                "d7f14e1c0000400180000000000000b7",
                sneak_attack.Icon,
                FeatureGroup.None,
                Helpers.Create<NewMechanics.IncreaseSpecifiedSpellsDC>(c =>
                {
                    c.BonusDC = 2;
                    c.spells = new BlueprintAbility[]
                    {
                        death_attack_ability,
                        swift_ability,
                        angel_ability
                    };
                })
            );
        }


        static BlueprintCharacterClass[] getAssassinArray()
        {
            return new BlueprintCharacterClass[] { assassin_class };
        }
    }
}

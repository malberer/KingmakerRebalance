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

namespace CallOfTheWild.Archetypes
{
    public class Spy
    {
        static public BlueprintArchetype archetype;

        static public BlueprintFeature skilled_liar;
        static public BlueprintFeature poison_use;

        static LibraryScriptableObject library => Main.library;

        static BlueprintCharacterClass[] getRogueArray()
        {
            var rogue_class = ResourcesLibrary.TryGetBlueprint<BlueprintCharacterClass>("299aa766dee3cbf4790da4efb8c72484");
            return new BlueprintCharacterClass[] { rogue_class };
        }

        static public void create()
        {
            var rogue_class = ResourcesLibrary.TryGetBlueprint<BlueprintCharacterClass>("299aa766dee3cbf4790da4efb8c72484");

            archetype = Helpers.Create<BlueprintArchetype>(a =>
            {
                a.name = "SpyArchetype";
                a.LocalizedName = Helpers.CreateString($"{a.name}.Name", "Spy");
                a.LocalizedDescription = Helpers.CreateString($"{a.name}.Description", "The best spies are like chameleons, but not only can they change their appearances to fool others, they can also change their personalities, allegiances, and even their values if the job requires it. A good spy can be your best friend, your worst enemy, or even both at once.");
            });
            Helpers.SetField(archetype, "m_ParentClass", rogue_class);
            library.AddAsset(archetype, Guid.NewGuid().ToString("N"));

            var trapfinding = library.Get<BlueprintFeature>("dbb6b3bffe6db3547b31c3711653838e");
            var danger_sense = library.Get<BlueprintFeature>("0bcbe9e450b0e7b428f08f66c53c5136");

            createSkilledLiar();
            createPoisonUse();

            archetype.RemoveFeatures = new LevelEntry[] { Helpers.LevelEntry(1, trapfinding),
                                                          Helpers.LevelEntry(3, danger_sense),
                                                       };

            archetype.AddFeatures = new LevelEntry[] { Helpers.LevelEntry(1, skilled_liar),
                                                       Helpers.LevelEntry(3, poison_use),
                                                     };

            rogue_class.Progression.UIGroups = rogue_class.Progression.UIGroups.AddToArray(Helpers.CreateUIGroup(skilled_liar, poison_use));
            rogue_class.Archetypes = rogue_class.Archetypes.AddToArray(archetype);
        }

        static void createSkilledLiar()
        {
            skilled_liar = Helpers.CreateFeature("SpySkilledLiarFeature",
                                                "Skilled Liar",
                                                "Whenever a spy uses Bluff to attempt to deceive someone, she gains a bonus on the opposed roll equal to 1/2 her rogue level (minimum +1). This bonus does not apply to feint attempts or attempts to pass secret messages.",
                                                Guid.NewGuid().ToString("N"),
                                                Helpers.GetIcon("fd4d9fd7f87575d47aafe2a64a6e2d8d"), //hideous laughter
                                                FeatureGroup.None,
                                                Helpers.CreateAddContextStatBonus(StatType.SkillPersuasion, ModifierDescriptor.UntypedStackable),
                                                Helpers.CreateContextRankConfig(
                                                    baseValueType: ContextRankBaseValueType.ClassLevel,
                                                    classes: new BlueprintCharacterClass[] { ResourcesLibrary.TryGetBlueprint<BlueprintCharacterClass>("299aa766dee3cbf4790da4efb8c72484") },
                                                    progression: ContextRankProgression.Div2,
                                                    min: 1
                                                )
                                               );
            skilled_liar.ReapplyOnLevelUp = true;
        }

        static void createPoisonUse()
        {
            poison_use = Helpers.CreateFeature("SpyPoisonUseFeature",
                                              "Poison Use",
                                              "At 3rd level, a spy is trained in the use of poison and cannot accidentally poison herself when applying poison to a blade.",
                                              Guid.NewGuid().ToString("N"),
                                              Helpers.GetIcon("b48b4c5ffb4eab0469feba27fc86a023"), //delay poison
                                              FeatureGroup.None
                                             );
        }
    }
}

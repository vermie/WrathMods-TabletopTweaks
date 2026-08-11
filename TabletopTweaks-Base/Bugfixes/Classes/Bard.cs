using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.UnitLogic.ActivatableAbilities;
using Kingmaker.Utility;
using System.Collections.Generic;
using System.Linq;
using TabletopTweaks.Core.MechanicsChanges;
using TabletopTweaks.Core.NewComponents.Prerequisites;
using TabletopTweaks.Core.Utilities;
using static TabletopTweaks.Base.Main;

namespace TabletopTweaks.Base.Bugfixes.Classes {
    internal class Bard {
        [HarmonyPatch(typeof(BlueprintsCache), "Init")]
        static class Bard_AlternateCapstone_Patch {
            static bool Initialized;
            [HarmonyPriority(Priority.Last)]
            static void Postfix() {
                if (Initialized) return;
                Initialized = true;
                PatchAlternateCapstone();
            }
            static void PatchAlternateCapstone() {
                if (Main.TTTContext.Fixes.AlternateCapstones.IsDisabled("Bard")) { return; }

                var DeadlyPerformanceFeature = BlueprintTools.GetBlueprintReference<BlueprintFeatureBaseReference>("a6e13797b0a20d2458a086a8a511fd8c");
                var BardAlternateCapstone = NewContent.AlternateCapstones.Bard.BardAlternateCapstone.ToReference<BlueprintFeatureBaseReference>();

                DeadlyPerformanceFeature.Get().TemporaryContext(bp => {
                    bp.AddComponent<PrerequisiteInPlayerParty>(c => {
                        c.CheckInProgression = true;
                        c.HideInUI = true;
                        c.Not = true;
                    });
                    bp.HideNotAvailibleInUI = true;
                    TTTContext.Logger.LogPatch(bp);
                });
                ClassTools.Classes.BardClass.TemporaryContext(bp => {
                    bp.Progression.UIGroups
                        .Where(group => group.m_Features.Any(f => f.deserializedGuid == DeadlyPerformanceFeature.deserializedGuid))
                        .ForEach(group => group.m_Features.Add(BardAlternateCapstone));
                    bp.Progression.LevelEntries
                        .Where(entry => entry.Level == 20)
                        .ForEach(entry => entry.m_Features.Add(BardAlternateCapstone));
                    bp.Archetypes.ForEach(a => {
                        a.RemoveFeatures
                            .Where(remove => remove.Level == 20)
                            .Where(remove => remove.m_Features.Any(f => f.deserializedGuid == DeadlyPerformanceFeature.deserializedGuid))
                            .ForEach(remove => remove.m_Features.Add(BardAlternateCapstone));
                    });
                    TTTContext.Logger.LogPatch("Enabled Alternate Capstones", bp);
                });
            }
        }
        [HarmonyPatch(typeof(BlueprintsCache), "Init")]
        static class BlueprintsCache_Init_Patch {
            static bool Initialized;

            static void Postfix() {
                if (Initialized) return;
                Initialized = true;
                TTTContext.Logger.LogHeader("Patching Bard");
                PatchBardsongResourceSpendInterval();
            }
            static void PatchBardsongResourceSpendInterval() {
                var bardicPerformanceResource = BlueprintTools.GetBlueprintReference<BlueprintAbilityResourceReference>("e190ba276831b5c4fa28737e5e49e6a6");
                var ragingSongResource = BlueprintTools.GetBlueprintReference<BlueprintAbilityResourceReference>("4a2302c4ec2cfb042bba67d825babfec");

                var lingeringPerformance = BlueprintTools.GetBlueprintReference<BlueprintFeatureBaseReference>("17239b298065efc459cffe2220ecb559");

                lingeringPerformance.Get().TemporaryContext(bp => {
                    bp.AddComponent(AddResourceSpendIntervalModifier.Create(2, bardicPerformanceResource));
                    bp.AddComponent(AddResourceSpendIntervalModifier.Create(2, ragingSongResource));
                    TTTContext.Logger.LogPatch("Enabled Lingering Performance Inerval Modifier", bp);
                });

                var songs = new Dictionary<string, string>() {
                    // bardsong
                    { "12dc796147c42e04487fcad3aaa40cea", "Archaeologist's Luck (Archeologist)" },
                    { "08cc564a5e2c49e4b8eefef393d8041c", "Inspire Ferocity (Beast Tamer)" },
                    { "ac2ac148ea164282b93910569e4b4a33", "Banshee's Requiem (Chelaxian Diva)" },
                    { "1fab002ef1e94ab1ae63b78eed46599b", "Blazing Rondo (Chelaxian Diva)" },
                    { "315bbddd588f4eb3b34d3019149f1a52", "Deadly Vibrato (Chelaxian Diva)" },
                    { "0f34d20626f9459bae6ebda8b69e459b", "The Tragedy of False Hope (Chelaxian Diva)" },
                    { "406e8baa9e223d14ca981ee3e80426d1", "Dance of the Dead (Dirge Bard)" },
                    { "1b28d456a5b1b4744a1d87cf24309ad1", "Fire Dance (Flame Dancer)" },
                    { "32d247b6e6b65794ab47fc372c444a96", "Incite Rage - All (Thundercaller)" },
                    { "b1d8fdffd132bfd428a8045b7b8b363c", "Incite Rage - Allies (Thundercaller)" },
                    { "dbd7c54ba43e1d54592e037d63117f7b", "Incite Rage - Enemies (Thundercaller)" },
                    { "8dbe4b444ce64592a47d96d9bdcbc02d", "Incite Rage - All (Thundercaller Penta)" },
                    { "d716bdb9e3f44e6e9eb64feaf9076ed9", "Incite Rage - Enemies (Thundercaller Penta)" },
                    { "d5ee8a2e5bf46c549988e9b09a59acd4", "Storm Call (Stormcaller)" },
                    { "1bf09d2956d0f7a4eb4f6a2bcfb8970f", "Inspire Tranquility (Tranquil Whisperer)" },
                    { "d99d63f84e180d44e8f92b9a832c609d", "Dirge of Doom (Bard)" },
                    { "993908ad3fb81f34ba0ed168b7c61f58", "Fascinate (Bard)" },
                    { "b2f8b8f5103146b7989681c7722774c2", "Fascinate (Bard Penta)" },
                    { "ad8a93dfa2db7ac4e85133b5e4f14a5f", "Frightening Tune (Bard)" },
                    { "430ab3bb57f2cfc46b7b3a68afd4f74e", "Inspire Competence (Bard)" },
                    { "5250fe10c377fdb49be449dfe050ba70", "Inspire Courage (Bard)" },
                    { "be36959e44ac33641ba9e0204f3d227b", "Inspire Greatness (Bard)" },
                    { "a4ce06371f09f504fa86fcf6d0e021e4", "Inspire Heroics (Bard)" },
                    { "72e4699d1f86461429bf5c22866b5c4a", "Inspire Competence (Sensei)" },
                    { "70274c5aa9124424c984217b62dabee8", "Inspire Courage (Sensei)" },
                    { "29f4e6db62a482741b30fb548ce55598", "Inspire Greatness (Sensei)" },
                    { "2ce9653d7d2e9d948aa0b03e50ae52a6", "Inspire Courage (Bandit)" },
                    { "c2b46413ce734405bbe7fbe92b92961f", "Courage (NPC)" },
                    { "7dec1f71ee1dedf42a9444f4a260cc88", "Inspire Courage (Aranka)" },
                    // ragingsong
                    { "82f83a21ecbf9344d939c757152f5621", "Battle Prowess (Battle Scion)" },
                    { "2aa2ee37286e2f94083f6a36cf40c17f", "Insightful Contemplation (Court Poet)" },
                    { "e7fef5dae0700cd428e92a9d049c6cf3", "Song of Inspiration (Court Poet)" },
                    { "80e0c9d9cbcdc2c49a8b59560e049d47", "Call of the Wild — Beast Shape I (Hunt Caller)" },
                    { "d928fdebd9958a746a15d01334305d19", "Call of the Wild — Beast Shape II (Hunt Caller)" },
                    { "33f957216dfccc8458f8bb048ae74c71", "Call of the Wild — Beast Shape III (Hunt Caller)" },
                    { "5860ff292cd73f7438049b175bbefdd9", "Song of the Senses (Hunt Caller)" },
                    { "44bfb3d43e68de84e9b5cef8defd2bfb", "Dirge of Doom (Skald)" },
                    { "264e93ac44ace16488226b8f7756bf26", "Inspired Rage (Skald)" },
                    { "e8e5a5cc8b603d5448d9098cc20065f2", "Song of Strength (Skald)" },
                    { "c62bb8123ebc5874d9601ba02907afca", "Song of the Fallen (Skald)" },
                    { "97ad1ef4b80640cebfabee1f794e157b", "Dirge of Doom (Sarkorian)" },
                    { "cbffca886b884712a202f6bf68302b6c", "Inspired Rage (Sarkorian)" },
                };
                foreach (var (songId, source) in songs) {
                    var song = BlueprintTools.GetBlueprintReference<BlueprintActivatableAbilityReference>(songId);
                    song.Get().TemporaryContext(bp => {
                        var logic = bp.ComponentsArray.OfType<ActivatableAbilityResourceLogic>().FirstOrDefault();
                        if (logic is null) { return; }
                        if (logic.SpendType != ActivatableAbilityResourceLogic.ResourceSpendType.NewRound) { return; }
                        logic.SpendType = (ActivatableAbilityResourceLogic.ResourceSpendType)ActivatableAbilitySpendLogic.ResourceSpendFlags.DynamicInterval;
                        TTTContext.Logger.LogPatch("Enabled Dynamic Interval for '" + source + "'", bp);
                    });
                }
            }
        }
    }
}

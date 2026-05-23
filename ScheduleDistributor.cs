using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AttributeBasedPriority
{
    public static class ScheduleDistributor
    {
        public static void DistributeAll()
        {
            if (ScheduleManager.Instance == null || Db.Get() == null) return;

            var allSchedules = ScheduleManager.Instance.GetSchedules();
            if (allSchedules == null || allSchedules.Count == 0) return;

            var allMinions = Components.LiveMinionIdentities.Items;
            if (allMinions == null || allMinions.Count == 0) return;

            // 1. Identify Sleeper Schedules (>12 Sleep blocks)
            var sleeperSchedules = new HashSet<Schedule>();
            foreach (var schedule in allSchedules)
            {
                int sleepCount = schedule.GetBlocks().Count(b => b.GroupId == "Sleep");
                if (sleepCount > 12)
                {
                    sleeperSchedules.Add(schedule);
                }
            }

            // 2. Filter out duplicants currently in sleeper schedules
            var availableMinions = new List<MinionIdentity>();
            foreach (var minion in allMinions)
            {
                var schedulable = minion.GetComponent<Schedulable>();
                if (schedulable != null)
                {
                    var currentSchedule = ScheduleManager.Instance.GetSchedule(schedulable);
                    if (currentSchedule != null && sleeperSchedules.Contains(currentSchedule))
                    {
                        continue; // Do not adjust
                    }
                    availableMinions.Add(minion);
                }
            }

            // 3. Separate Normal vs Bionic
            var normalDupes = availableMinions.Where(m => m.model != GameTags.Minions.Models.Bionic).ToList();
            var bionicDupes = availableMinions.Where(m => m.model == GameTags.Minions.Models.Bionic).ToList();

            var normalSchedules = allSchedules.Where(s => !sleeperSchedules.Contains(s) && s.GetBlocks().Count <= 24).ToList();
            var bionicSchedules = allSchedules.Where(s => !sleeperSchedules.Contains(s) && s.GetBlocks().Count > 24).ToList();

            // 4. Distribute
            DistributeGroup(normalDupes, normalSchedules);
            DistributeGroup(bionicDupes, bionicSchedules);
        }

        private static void DistributeGroup(List<MinionIdentity> dupes, List<Schedule> schedules)
        {
            if (dupes.Count == 0 || schedules.Count == 0) return;

            var choreGroups = Db.Get().ChoreGroups.resources;

            // Pre-calculate duplicant priority vectors
            var dupeVectors = new Dictionary<MinionIdentity, Dictionary<string, int>>();
            var dupeSums = new Dictionary<MinionIdentity, int>();

            foreach (var dupe in dupes)
            {
                var consumer = dupe.GetComponent<ChoreConsumer>();
                var vector = new Dictionary<string, int>();
                int sum = 0;
                
                if (consumer != null)
                {
                    foreach (var group in choreGroups)
                    {
                        int prio = consumer.GetPersonalPriority(group);
                        int normalizedPrio = prio / 10; // Convert 0-50 to 0-5
                        vector[group.Id] = normalizedPrio;
                        sum += normalizedPrio;
                    }
                }
                dupeVectors[dupe] = vector;
                dupeSums[dupe] = sum;
            }

            // Sort duplicants by highest total skill sum first
            var sortedDupes = dupes.OrderByDescending(d => dupeSums[d]).ToList();

            // Track schedule state
            var scheduleVectors = new Dictionary<Schedule, Dictionary<string, int>>();
            var scheduleCounts = new Dictionary<Schedule, int>();

            foreach (var schedule in schedules)
            {
                scheduleCounts[schedule] = 0;
                scheduleVectors[schedule] = new Dictionary<string, int>();
                foreach (var group in choreGroups)
                {
                    scheduleVectors[schedule][group.Id] = 0;
                }

                // If schedules ALREADY have duplicants from sleeper logic etc that we didn't touch?
                // Wait, we are unassigning EVERY available minion and reassigning them.
                // We should unassign them all first!
            }

            // We unassign all participating duplicants via direct list manipulation to avoid triggering O(N^2) UI rebuilds
            var participatingSchedulables = new HashSet<Schedulable>(sortedDupes.Select(d => d.GetComponent<Schedulable>()));
            foreach (var schedule in schedules)
            {
                var assigned = schedule.GetAssigned();
                for (int i = assigned.Count - 1; i >= 0; i--)
                {
                    if (participatingSchedulables.Contains(assigned[i].Get()))
                    {
                        assigned.RemoveAt(i);
                    }
                }
            }

            // Greedy distribution
            foreach (var dupe in sortedDupes)
            {
                var schedulable = dupe.GetComponent<Schedulable>();
                var vector = dupeVectors[dupe];

                Schedule bestSchedule = null;
                int bestScore = int.MaxValue;

                foreach (var schedule in schedules)
                {
                    int count = scheduleCounts[schedule];
                    int penalty = count * 10000; // Heavily penalize count

                    var sVector = scheduleVectors[schedule];
                    foreach (var group in choreGroups)
                    {
                        penalty += sVector[group.Id] * vector[group.Id];
                    }

                    if (penalty < bestScore)
                    {
                        bestScore = penalty;
                        bestSchedule = schedule;
                    }
                }

                if (bestSchedule != null)
                {
                    // Add directly to the list to bypass immediate UI triggers
                    bestSchedule.GetAssigned().Add(new Ref<Schedulable>(schedulable));
                    scheduleCounts[bestSchedule]++;
                    
                    var sVector = scheduleVectors[bestSchedule];
                    foreach (var group in choreGroups)
                    {
                        sVector[group.Id] += vector[group.Id];
                    }
                }
            }

            // Trigger the Changed() event ONCE per schedule using Harmony Reflection
            foreach (var schedule in schedules)
            {
                HarmonyLib.Traverse.Create(schedule).Method("Changed").GetValue();
            }
            
            Mod.Log($"Distributed {dupes.Count} duplicants across {schedules.Count} schedules.");
        }
    }
}

using CNCProduction.Models;

namespace CNCProduction.Services;

/// <summary>
/// Planner is deterministic: target is distributed by available productive minutes.
/// Actual production is never fabricated; operators enter it per time slot.
/// </summary>
public class ProductionCalculator : IProductionCalculator
{
    public List<HourlyProduction> BuildHourlyPlan(DateTime start, DateTime end,
        int target, decimal cycleSeconds, IEnumerable<(DateTime Start, DateTime End)>? breaks = null)
    {
        if (end <= start) throw new ArgumentException("End must be after start.");
        if (target < 0) throw new ArgumentOutOfRangeException(nameof(target));
        if (cycleSeconds <= 0) throw new ArgumentOutOfRangeException(nameof(cycleSeconds));

        var breakList = (breaks ?? []).ToList();
        var slots = new List<(DateTime s, DateTime e, bool pause, double weight)>();
        for (var cursor = start; cursor < end;)
        {
            var next = cursor.AddHours(1);
            if (next > end) next = end;
            var midpoint = cursor.AddTicks((next - cursor).Ticks / 2);
            var isBreak = breakList.Any(b => midpoint >= b.Start && midpoint < b.End);
            var minutes = (next - cursor).TotalMinutes;
            slots.Add((cursor, next, isBreak, isBreak ? 0 : minutes));
            cursor = next;
        }

        var totalWeight = slots.Sum(x => x.weight);
        if (target > 0 && totalWeight == 0)
            throw new InvalidOperationException("No productive time is available.");

        var result = new List<HourlyProduction>();
        var assigned = 0;
        for (var i = 0; i < slots.Count; i++)
        {
            var slot = slots[i];
            // Largest remainder is handled by assigning floor to all but the last productive slot.
            var qty = 0;
            if (!slot.pause && totalWeight > 0)
            {
                var isLastProductive = !slots.Skip(i + 1).Any(x => !x.pause && x.weight > 0);
                qty = isLastProductive
                    ? target - assigned
                    : (int)Math.Floor(target * slot.weight / totalWeight);
                assigned += qty;
            }
            result.Add(new HourlyProduction
            {
                StartAt = slot.s, EndAt = slot.e,
                PlannedQuantity = qty, IsBreak = slot.pause
            });
        }
        return result;
    }

    public void RebalanceRemaining(IList<HourlyProduction> rows, int fromIndex, int shiftTarget)
    {
        if (fromIndex < 0 || fromIndex > rows.Count) throw new ArgumentOutOfRangeException(nameof(fromIndex));
        var produced = rows.Sum(x => x.ActualQuantity);
        var remaining = Math.Max(0, shiftTarget - produced);
        var future = rows.Skip(fromIndex).Where(x => !x.IsBreak && !x.IsManuallyAdjusted).ToList();
        if (future.Count == 0) return;
        var each = remaining / future.Count;
        var extra = remaining % future.Count;
        foreach (var row in future)
        {
            row.PlannedQuantity = each + (extra-- > 0 ? 1 : 0);
        }
    }
}

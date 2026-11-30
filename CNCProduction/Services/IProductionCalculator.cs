using CNCProduction.Models;

namespace CNCProduction.Services;

public interface IProductionCalculator
{
    List<HourlyProduction> BuildHourlyPlan(DateTime start, DateTime end,
        int target, decimal cycleSeconds, IEnumerable<(DateTime Start, DateTime End)>? breaks = null);
    void RebalanceRemaining(IList<HourlyProduction> rows, int fromIndex, int shiftTarget);
}

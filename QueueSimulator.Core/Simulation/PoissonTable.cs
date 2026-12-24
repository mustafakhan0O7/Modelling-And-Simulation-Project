using QueueSimulator.Contracts;

namespace QueueSimulator.Core.Simulation;

/// <summary>
/// Poisson lookup table: P(x) = e^(−λ) λˣ / x!, Cumulative = P(0) + … + P(x),
/// Lookup = previous Cumulative + 0.0001 (0 for x = 0). Rows until Cumulative ≥ 0.9999.
/// Lookup ≤ R ≤ Cumulative gives the inter-arrival time x.
/// </summary>
public static class PoissonTable
{
    public const double Threshold = 0.9999;
    public const double MaxLambda = 100;

    // Built once per λ, then reused.
    private static readonly Dictionary<double, List<PoissonRow>> SavedTables = new();
    private static readonly object SaveLock = new();

    public static IReadOnlyList<PoissonRow> Build(double lambda)
    {
        if (!(lambda > 0) || lambda > MaxLambda)
        {
            throw new ArgumentOutOfRangeException(nameof(lambda), $"λ must be greater than 0 and at most {MaxLambda}.");
        }

        lock (SaveLock)
        {
            if (SavedTables.ContainsKey(lambda))
            {
                return SavedTables[lambda];
            }

            var rows = new List<PoissonRow>();
            double probability = Math.Exp(-lambda);   // P(0) = e^(−λ)
            double cumulative = 0;
            int x = 0;

            while (true)
            {
                // P(x) = P(x − 1) × λ / x
                if (x > 0)
                {
                    probability = probability * lambda / x;
                }

                // Lookup = previous cumulative (4 decimals) + 0.0001; 0 for the first row.
                double lookup = 0;
                if (x > 0)
                {
                    lookup = Math.Round(Math.Round(cumulative, 4) + 0.0001, 4);
                }
                cumulative = cumulative + probability;
                rows.Add(new PoissonRow(x, probability, cumulative, lookup));

                if (cumulative >= Threshold)
                {
                    break;
                }
                x = x + 1;
            }

            SavedTables[lambda] = rows;
            return rows;
        }
    }

    /// <summary>The row where Lookup ≤ R ≤ Cumulative (Cumulative taken with 4 decimals).</summary>
    public static PoissonRow Lookup(IReadOnlyList<PoissonRow> table, double r)
    {
        foreach (PoissonRow row in table)
        {
            if (r <= Math.Round(row.Cumulative, 4) + 1e-9)
            {
                return row;
            }
        }
        return table[table.Count - 1];
    }
}

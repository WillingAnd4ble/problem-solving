using System.Diagnostics;

// Empirical Big-O estimator: runs your algorithm on growing n, measures time,
// and fits the timings against common complexity classes.
static class BigO
{
    static readonly (string Name, Func<double, double> LogF)[] Classes =
    {
        ("O(1)",       n => 0),
        ("O(log n)",   n => Math.Log(Math.Log(n))),
        ("O(n)",       n => Math.Log(n)),
        ("O(n log n)", n => Math.Log(n) + Math.Log(Math.Log(n))),
        ("O(n^2)",     n => 2 * Math.Log(n)),
        ("O(n^3)",     n => 3 * Math.Log(n)),
        ("O(2^n)",     n => n * Math.Log(2)),
    };

    static class Sink<R> { public static R Value; } // stores results so the JIT can't skip the work

    // Operation counter: put `BigO.Ops++;` next to the operation you want counted
    // (e.g. each multiplication). The report then shows how many ran per call.
    // If you never increment it, the ops columns are hidden.
    public static long Ops;

    // Overload for void functions.
    public static void Analyze<T>(Func<int, T> generate, Action<T> algorithm,
        int startN = 16, int maxN = 1 << 24, double maxSingle = 1.0, double totalBudget = 10.0)
        => Analyze(generate, x => { algorithm(x); return 0; }, startN, maxN, maxSingle, totalBudget);

    public static void Analyze<T, R>(Func<int, T> generate, Func<T, R> algorithm,
        int startN = 16, int maxN = 1 << 24, double maxSingle = 1.0, double totalBudget = 10.0)
    {
        Console.Out.Flush();
        Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
        for (int k = 0; k < 5; k++) Sink<R>.Value = algorithm(generate(startN)); // JIT warm-up

        // Probe: does the algorithm count anything? If not, hide the ops columns.
        Ops = 0;
        Sink<R>.Value = algorithm(generate(startN));
        bool countOps = Ops > 0;

        var ns = new List<int>();
        var ts = new List<double>();
        var ops = new List<long>();
        var total = Stopwatch.StartNew();
        int n = startN;
        bool slowGrowth = false;

        Console.WriteLine($"{"n",12} {"time/call",14} {"x prev",8}" +
                          (countOps ? $" {"ops/call",16} {"ops x prev",10}" : ""));
        while (true)
        {
            GC.Collect();
            double t = Measure(generate, algorithm, n);
            string ratio = ts.Count > 0 && ts[^1] > 0 ? $"{t / ts[^1]:F2}" : "-";
            string opsCols = "";
            if (countOps)
            {
                // One separate, untimed call to count operations exactly.
                var input = generate(n);
                Ops = 0;
                Sink<R>.Value = algorithm(input);
                long o = Ops;
                string oRatio = ops.Count > 0 && ops[^1] > 0 ? $"{(double)o / ops[^1]:F2}" : "-";
                opsCols = $" {o,16:N0} {oRatio,10}";
                ops.Add(o);
            }
            Console.WriteLine($"{n,12} {Fmt(t),14} {ratio,8}{opsCols}");
            ns.Add(n); ts.Add(t);

            if (t > maxSingle || total.Elapsed.TotalSeconds > totalBudget || n >= maxN) break;

            // Explodes when doubling (worse than ~n^3) -> step n slowly (exponential algorithms).
            if (!slowGrowth && ts.Count >= 2 && t > 1e-5 && t / ts[^2] > 10) slowGrowth = true;
            if (slowGrowth) n += Math.Max(1, n / 16);
            else if (t > maxSingle / 8) n = (int)(n * 1.25);
            else n *= 2;
        }

        Fit(ns, ts);
        if (countOps && ops[0] > 0)
            Console.WriteLine($"Ops growth small->large n: x{(double)ops[^1] / ops[0]:F1}  " +
                              $"(n grew x{(double)ns[^1] / ns[0]:F1})");
    }

    static double Measure<T, R>(Func<int, T> generate, Func<T, R> algorithm, int n)
    {
        var sw = new Stopwatch();
        var wall = Stopwatch.StartNew();
        double acc = 0; int reps = 0;
        do
        {
            var input = generate(n);          // input generation is NOT timed
            sw.Restart();
            Sink<R>.Value = algorithm(input);
            sw.Stop();
            acc += (double)sw.ElapsedTicks / Stopwatch.Frequency; // full precision (Elapsed rounds to 100 ns)
            reps++;
        } while (acc < 0.05 && wall.Elapsed.TotalSeconds < 0.3);
        return acc / reps;
    }

    static void Fit(List<int> ns, List<double> ts)
    {
        // Use the larger sizes only (small n is dominated by noise/overhead).
        var pts = Enumerable.Range(0, ns.Count).Skip(ns.Count / 3)
                            .Select(i => (n: (double)ns[i], t: ts[i])).ToList();
        if (pts.Count < 3) { Console.WriteLine("\nNot enough data points to estimate."); return; }

        // Empirical exponent: slope of log t vs log n.
        double mx = pts.Average(p => Math.Log(p.n)), my = pts.Average(p => Math.Log(p.t));
        double slope = pts.Sum(p => (Math.Log(p.n) - mx) * (Math.Log(p.t) - my)) /
                       pts.Sum(p => Math.Pow(Math.Log(p.n) - mx, 2));

        // For each class, log t - log f(n) should be constant -> pick the smallest spread.
        var scores = Classes.Select(c =>
        {
            var d = pts.Select(p => Math.Log(p.t) - c.LogF(p.n)).ToList();
            double avg = d.Average();
            return (c.Name, Spread: Math.Sqrt(d.Average(x => (x - avg) * (x - avg))));
        }).OrderBy(s => s.Spread).ToList();

        // Flat timings (noise only) -> O(1). Compare small-n vs large-n medians.
        int third = Math.Max(1, ts.Count / 3);
        double Median(IEnumerable<double> xs) { var s = xs.OrderBy(x => x).ToList(); return s[s.Count / 2]; }
        double growth = Median(ts.TakeLast(third)) / Median(ts.Take(third));
        string best = growth < 1.5 ? "O(1)" : scores[0].Name;

        Console.WriteLine($"\nEmpirical exponent (t ~ n^k): k = {slope:F2}   (time growth small->large n: x{growth:F1})");
        Console.WriteLine("Fit (lower = better):");
        foreach (var s in scores) Console.WriteLine($"  {s.Name,-11} {s.Spread:F3}");
        Console.WriteLine($"\n>>> Estimated complexity: {best}");
    }

    static string Fmt(double s) =>
        s < 1e-6 ? $"{s * 1e9:F1} ns" : s < 1e-3 ? $"{s * 1e6:F1} us" : s < 1 ? $"{s * 1e3:F1} ms" : $"{s:F2} s";
}

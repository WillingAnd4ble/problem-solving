# Exercise: computing xⁿ faster than O(n)

**Task:** compute `x` to the power `n` (`double x`, `int n`) in O(1).

I started from the obvious approach, multiplying `x` by itself `n` times, which is O(n), and worked my way down. Along the way: can x¹⁰⁰ be computed in fewer than 100 multiplications?

**Result:** two working solutions in [Program.cs](Program.cs).

| Version | Complexity | Ops for n = 16,777,216 | Exact? | Works for x ≤ 0? |
|---|---|---|---|---|
| Naive loop | O(n) | 16,777,216 | yes | yes |
| `SolveRecursively`: recursive squaring | **O(log n)** | **24** | yes | yes |
| `Solve`: log/exp identity | **O(1)** | **3** | no, approximate | no |

Fewer than 100 multiplications for x¹⁰⁰? Yes. Recursive squaring computes x¹⁰⁰ in **8 multiplications**, where the naive loop needs 100. The chain is 100 → 50 → 25 → 12 → 6 → 3 → 1, with one multiplication per even level and two per odd level.

---

## How to run

```bash
./run.sh          # run Solve on input.txt (first line: x, second line: n)
./run.sh watch    # re-run on every save
./run.sh bigo     # measure how Solve scales as n grows
```

`bigo` prints time per call and, if the code increments `BigO.Ops`, an **exact operation count** per call. Timing below about 2 µs is dominated by a fixed overhead, so for fast algorithms the ops column is the reliable signal (see attempt 5).

---

## The journey

Every attempt is a commit, including the failed ones, so the diffs show what changed in my thinking.

### Attempt 1: halving in a loop (`b70673f`): still O(n)

**Idea:** split the exponent in half repeatedly: x¹⁶ = x⁸ · x⁴ · x² · x¹ · x¹.

**What went wrong:** the halving was real, but each piece was computed from scratch by a plain loop (`Power(x, k)` = k multiplications). 8 + 4 + 2 + 1 + 1 = 16, exactly as many as the naive loop.

**Measurement:** `x prev ≈ 2.0` every time n doubled, which means linear time.

**Lesson:** splitting a problem only helps if the pieces **reuse** each other.

### Attempt 2: power of a power (`b9af96b`): still O(n)

**Idea:** (xᵃ)ᵇ = xᵃᵇ, so x¹⁰⁰ = (x⁵⁰)². Compute x⁵⁰ once and square it.

**What went wrong:** the squaring trick was applied only **once**, at the top. x⁵⁰ was still built by the slow loop, so it took 50 + 1 multiplications, about n/2: faster by a constant, still O(n).

**Lesson:** the right idea used once is not enough. It needs to be applied at every level.

### Attempt 3: precomputed lookup table (`0ebb2e4`): O(1) lookup, but only moves the cost

**Idea:** precompute x⁰ … x^N into my own hash map ([MyHashMap.cs](MyHashMap.cs)), then each query is a single lookup.

**Measurement:** timing only `map.Retrieve(n)` gave a flat 1.4 µs: **O(1)**.

**What went wrong:**
- The work didn't disappear; it moved into `Precompute`, which the stopwatch didn't see. With one query per run, the setup is the real cost.
- The table only works for **one base** and **one range** of n.
- The benchmark couldn't go past the table size. 16 million entries, each built with the slow solution, would take hours.

**Lesson:** an O(1) measurement can be misleading if the expensive part sits outside the timed code. Always ask what the stopwatch can't see.

### Attempt 4: recursive squaring (`0916345`): O(log n) ✓

**The key observation:** writing the steps for x²⁵ on paper:

```
x^1  = x
x^3  = (x^1)^2 · x
x^6  = (x^3)^2
x^12 = (x^6)^2
x^25 = (x^12)^2 · x
```

- The exponents 1, 3, 6, 12, 25 are just the halving chain 25 → 12 → 6 → 3 → 1 read **backwards**.
- Each row needs **only the row above it**, so no list or hash map is needed.
- Odd exponent means one extra `· x`.

**The algorithm in three rules:**
1. **Stop:** n = 0 gives 1, and n = 1 gives x.
2. **Ask:** recursively get `half = xⁿᐟ²` (integer division).
3. **Build:** return `half · half`, times `x` once more if n is odd.

**Bugs along the way** (each one taught something):
| Symptom | Cause |
|---|---|
| `Stack overflow`, 47,594 repeated calls | no stop case, and the odd branch made the exponent bigger |
| always printed `1` | `x` was never used, so everything was built from the stop case's `1` |
| 2⁸ printed `4` | returned `x * x` and threw away the recursive result |
| 2⁸ printed `32` | returned `x * answer` instead of `answer * answer`, so it multiplied by 2 instead of squaring |

**How it actually works:** going **down**, nothing is computed; the exponent is only halved. Coming back **up**, each level squares the single value it received:

```
Solve(2,1) → 2        = 2^1
Solve(2,2) → 2 · 2    = 2^2
Solve(2,4) → 4 · 4    = 2^4
Solve(2,8) → 16 · 16  = 2^8 = 256
```

The exponents **double** each step (1 → 2 → 4 → 8); they are not added up across levels.

**Measurement:**

| n | ops/call |
|---|---|
| 16 | 4 |
| 1,024 | 10 |
| 1,048,576 | 20 |
| 16,777,216 | 24 |

One extra op each time n doubles, which is **O(log n)**.

**A trap I fell into:** the *timing* column was flat (about 1.6 µs) and the tool said "O(1)". But the ops count keeps growing, slowly. 24 multiplications are hidden under the timer's fixed overhead. **O(1) means the count does not grow at all**, not that it's small. This is why I added the exact operation counter to the benchmark.

With only multiplication, O(log n) is the best possible, because each squaring depends on the previous result. More CPU cores or a GPU can't help a dependency chain like `2 → 4 → 16 → 256`.

### Attempt 5: log/exp identity (`a308399`): O(1) ✓ (with caveats)

**Idea:** use different math instead of more multiplication:

```
log(xⁿ) = n · ln(x)   →   xⁿ = e^(n · ln(x))
```

```csharp
double LogOfResult = power * Math.Log(x);   // this is log of the answer, not the answer
return Math.Exp(LogOfResult);               // translate back from "log space"
```

**Measurement:** exactly **3 ops** (Log, one `*`, Exp) for every n from 16 to 16,777,216, and the fit says O(1). This time the ops column agrees with the timing.

**Caveats:**
- **Approximate:** 2⁴ prints `15.999999999999998`. A `double` holds about 15–16 significant digits. Rounding the result hides this for small cases but breaks fractional results (0.5¹⁰ would become 0.0).
- **Fails for x ≤ 0:** `Math.Log` of a negative number is `NaN`, and `Math.Log(0)` is `-∞`.
- **Is it cheating?** It doesn't call `Math.Pow`; it uses a math identity. But it relies on `Log`/`Exp` taking a fixed number of steps, which only holds for fixed-precision `double`. For exact big integers this wouldn't be O(1).

---

## Takeaways

1. **Measure operations, not only time.** Timers have a noise floor. An exact op counter showed the difference between O(log n) and O(1) that timing couldn't.
2. **Check what the measurement can't see.** The lookup table looked O(1) because the expensive part ran before the stopwatch started.
3. **Reuse, don't recompute.** Attempts 1 and 2 had the right halving idea, but rebuilt every piece from scratch.
4. **Recursion:** stop case first, a smaller problem, then build the answer from the smaller result.
5. **Test with answers you already know**, and test both odd and even cases (2⁵ = 32, 2⁸ = 256). A coincidentally correct output (`32` for 2⁸ via the wrong formula) can look like success.
6. **Faster algorithms often come from different math, not more hardware.**

---

## Project layout

| File | Purpose |
|---|---|
| [Program.cs](Program.cs) | template plus solutions (below the `SOLUTION` marker) |
| [Helpers/BigO.cs](Helpers/BigO.cs) | empirical Big-O estimator with timing and an op counter (`BigO.Ops`) |
| [Helpers/Gen.cs](Helpers/Gen.cs) | input generators for benchmarks |
| [Helpers/Scanner.cs](Helpers/Scanner.cs) | fast input reading |
| [MyHashMap.cs](MyHashMap.cs) | my own hash map (separate chaining, resize at 0.75 load), used in attempt 3 |
| `* run.txt` | saved `bigo` outputs from the attempts |
| [input.txt](input.txt) | test input (x, then n) |

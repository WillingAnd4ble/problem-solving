// ./run.sh        -> run Solve on input.txt
// ./run.sh watch  -> re-run on every save
// ./run.sh bigo   -> estimate Big-O of Solve

if (args.Length > 0 && args[0] == "bigo")
{
    // Gen.Number = Solve gets n itself. For arrays use Gen.Array, for strings Gen.String.
    BigO.Analyze(Gen.Number, n => Solve(10, n));
    return;
}

var sc = new Scanner();

int t = 1;
// t = sc.Int();  // uncomment for multi-testcase problems (Codeforces style)
while (t-- > 0)
{
    double answer = Solve(sc.Double(), sc.Int());
    Console.WriteLine(answer);
}

Console.Out.Flush();

// =================== SOLUTION ===================
double Power(double x, int power)
{
    double answer = 1;

    for (int i = 0; i < power; i++)
    {
        answer *= x;
    }

    return answer;
}
double Solve(double x, int power)
{
    // Divide until remainder
    int helper = power;
    double divided = 1;

    while (helper > 0){
        if (helper % 2 == 0) 
        { 
            divided *= Power(x, helper/2);
            helper = helper/2;
        }
        else 
        { 
            divided *= Power(x, 1); 
            helper--;
        };
        
    }
    return divided;
}
// =================== SOLUTION ===================
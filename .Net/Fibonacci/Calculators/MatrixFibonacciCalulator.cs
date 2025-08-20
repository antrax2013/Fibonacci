using Fibonacci.API;
using System.Numerics;

namespace Fibonacci.Calculators;

public class MatrixFibonacciCalulator : IFibonacciCalculator<BigInteger>
{
    private static readonly Matrix2x2 T = new(0, 1, 1, 1);
    private static readonly Matrix1x2 M0 = new(1, 1);

    public static BigInteger GetValue(UInt128 index)
    {
        if (index == 0)
            return 0;

        if (index <= 2)
            return 1;

        Matrix2x2 tmp = T ^ (index - 2);
        Matrix1x2 res = (M0 * tmp);

        return res.Second;
    }
}

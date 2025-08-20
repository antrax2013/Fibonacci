using System.Numerics;

namespace Fibonacci;

//https://youtu.be/Hh3bfcbUdzo?si=9bAHnegLpwoMUCPW&t=473
public class Matrix2x2 : IMultiplyOperators<Matrix2x2, Matrix2x2, Matrix2x2>, IEquatable<Matrix2x2>, IEqualityOperators<Matrix2x2, Matrix2x2, Boolean>
{
    private readonly BigInteger[] content = new BigInteger[4];

    public BigInteger First => content[0];
    public BigInteger Second => content[1];
    public BigInteger Third => content[2];
    public BigInteger Fourth => content[3];

    public Matrix2x2(BigInteger v1, BigInteger v2, BigInteger v3, BigInteger v4)
    {
        content[0] = v1;
        content[1] = v2;
        content[2] = v3;
        content[3] = v4;
    }

    public static Matrix2x2 Clone(Matrix2x2 matrix)
    {
        return new(matrix.First, matrix.Second, matrix.Third, matrix.Fourth);
    }

    public static Matrix2x2 operator *(Matrix2x2 left, Matrix2x2 right)
    {
        BigInteger v1 = left.First * right.First + left.Second * right.Third;
        BigInteger v2 = left.First * right.Second + left.Second * right.Fourth;
        BigInteger v3 = left.Third * right.First + left.Fourth * right.Third;
        BigInteger v4 = left.Third * right.Second + left.Fourth * right.Fourth;

        return new(v1, v2, v3, v4);
    }

    public static readonly Matrix2x2 IDENTITY = new(1, 0, 0, 1);

    public static bool operator ==(Matrix2x2? left, Matrix2x2? right)
    {
        return left!.Equals(right);
    }

    public static bool operator !=(Matrix2x2? left, Matrix2x2? right)
    {
        return !left!.Equals(right);
    }

    public static Matrix2x2 operator ^(Matrix2x2 current, UInt128 n)
    {
        Matrix2x2 result = IDENTITY;
        Matrix2x2 tmp = Clone(current);

        if (n == 1)
            return tmp;

        while (n > 0)
        {
            if (n % 2 == 1)
            {
                result *= tmp;
            }
            tmp *= tmp;
            n /= 2;
        }

        return result;
    }

    public bool Equals(Matrix2x2? other)
    {
        bool areEquals = true;
        areEquals &= this.First.Equals(other!.First);
        areEquals &= this.Second.Equals(other!.Second);
        areEquals &= this.Third.Equals(other!.Third);
        areEquals &= this.Fourth.Equals(other!.Fourth);
        return areEquals;
    }

    public override bool Equals(object? other)
    {
        if (other is not Matrix2x2) return false;
        return this.Equals((Matrix2x2)other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(content, First, Second, Third, Fourth);
    }
}

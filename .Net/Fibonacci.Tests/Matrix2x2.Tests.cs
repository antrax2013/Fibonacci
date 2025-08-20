namespace Fibonacci.Tests;

public class Matrix2x2Tests
{
    public static IEnumerable<object[]> MatrixMultiplicationCases =>
    [
        [
            new Matrix2x2(2, 3, 1, 2),
            Matrix2x2.IDENTITY,
            new Matrix2x2(2, 3, 1, 2),
        ],
        [
            new Matrix2x2(2, 3, 1, 2),
            new Matrix2x2(0, 0, 0, 0),
            new Matrix2x2(0, 0, 0, 0)
        ],
        [
            new Matrix2x2(2, 3, 1, 2),
            new Matrix2x2(4, 5, 6, 7),
            new Matrix2x2(26, 31, 16, 19)
        ],
        [
            new Matrix2x2(2, 3, 0, 0),
            new Matrix2x2(0, 1, 1, 1),
            new Matrix2x2(3, 5, 0, 0)
        ]
    ];

    [Theory]
    [MemberData(nameof(MatrixMultiplicationCases))]
    public void When_2_Matrix2x2_Are_Multiplied_Then_The_Expected_Result_Is_Returned(Matrix2x2 M1, Matrix2x2 M2, Matrix2x2 expected)
    {
        Matrix2x2 result = M1 * M2;
        Assert.Equal(expected, result);
    }

    public static IEnumerable<object[]> MatrixNExponentCases =>
    [
        [
            new Matrix2x2(2, 3, 1, 2),
            0,
            Matrix2x2.IDENTITY,
        ],
        [
            new Matrix2x2(2, 3, 1, 2),
            1,
            new Matrix2x2(2, 3, 1, 2)
        ],
        [
            new Matrix2x2(2, 3, 1, 2),
            2,
            new Matrix2x2(7, 12, 4, 7)
        ],
    ];


    [Theory]
    [MemberData(nameof(MatrixNExponentCases))]
    public void When_The_Exponent_N_Of_A_Matrix2x2_Is_Computed_Then_The_Expected_Result_Is_Returned(Matrix2x2 input, UInt128 exponent, Matrix2x2 expected)
    {
        Matrix2x2 result = input ^ exponent;

        Assert.Equal(expected, result);
    }
}
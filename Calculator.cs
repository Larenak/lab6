namespace Lab6;

internal delegate int MathOperation(int left, int right);

internal static class Calculator
{
    public static int Add(int left, int right)
    {
        return checked(left + right);
    }

    public static int Subtract(int left, int right)
    {
        return checked(left - right);
    }

    public static int Multiply(int left, int right)
    {
        return checked(left * right);
    }

    public static int Calculate(
        int left, int right, MathOperation operation)
    {
        return operation(left, right);
    }
}

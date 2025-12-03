class MaxBefore
{
    public T Max<T>(T x, T y)
    {
        return default(T); //невозможно сравнить
    }
}
class MaxAfter : MaxBefore
{
    public T Max<T>(T x, T y) where T : IComparable<T>
    {
        if (x.CompareTo(y) >= 0)
            return x;
        else
            return y;
    }
}

class Program
{
    static void Main()
    {
        MaxBefore before = new MaxBefore();
        int a = 10, b = 20;
        Console.WriteLine("MaxBefore: " + before.Max(a, b));

        MaxAfter after = new MaxAfter();
        Console.WriteLine($"{a} ///// {b} -------- {after.Max(a, b)}");

        string s1 = "бяя", s2 = "баа";
        Console.WriteLine($"{s1} ///// {s2} -------- {after.Max(s1, s2)}");

        DateTime d1 = new DateTime(2023, 1, 1);
        DateTime d2 = new DateTime(2022, 12, 31);
        Console.WriteLine($"{d1} ///// {d2} -------- {after.Max(d1, d2)}");
    }
}

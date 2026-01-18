namespace ConsoleApp7
{
    class Triangle
    {
        public int A { get; set; }
        public int B { get; set; }
        public int C { get; set; }

        public Triangle()
        {
            A = 1;
            B = 1;
            C = 1;
        }

        public Triangle(int a, int b, int c)
        {
            A = a;
            B = b;
            C = c;
        }

        public override string ToString()
        {
            return $"Triangle: A = {A}, B = {B}, C = {C}";
        }

        #region ++ --
        public static Triangle operator ++(Triangle t)
        {
            t.A++;
            t.B++;
            t.C++;
            return t;
        }

        public static Triangle operator --(Triangle t)
        {
            if (t.A > 0) t.A--;
            if (t.B > 0) t.B--;
            if (t.C > 0) t.C--;
            return t;
        }
        #endregion

        #region + - * /
        public static Triangle operator +(Triangle t1, Triangle t2)
        {
            return new Triangle(
                t1.A + t2.A,
                t1.B + t2.B,
                t1.C + t2.C
            );
        }

        public static Triangle operator -(Triangle t1, Triangle t2)
        {
            return new Triangle(
                t1.A - t2.A < 0 ? 0 : t1.A - t2.A,
                t1.B - t2.B < 0 ? 0 : t1.B - t2.B,
                t1.C - t2.C < 0 ? 0 : t1.C - t2.C
            );
        }

        public static Triangle operator *(Triangle t1, Triangle t2)
        {
            return new Triangle(
                t1.A * t2.A,
                t1.B * t2.B,
                t1.C * t2.C
            );
        }

        public static Triangle operator /(Triangle t1, Triangle t2)
        {
            return new Triangle(
                t2.A != 0 ? t1.A / t2.A : 0,
                t2.B != 0 ? t1.B / t2.B : 0,
                t2.C != 0 ? t1.C / t2.C : 0
            );
        }
        #endregion

        #region == != < > <= >=
        public override bool Equals(object obj)
        {
            Triangle t = obj as Triangle;
            if (t == null) return false;
            return A == t.A && B == t.B && C == t.C;
        }

        public override int GetHashCode()
        {
            return A + B + C;
        }

        public static bool operator ==(Triangle t1, Triangle t2)
        {
            return t1.Equals(t2);
        }

        public static bool operator !=(Triangle t1, Triangle t2)
        {
            return !t1.Equals(t2);
        }

        public static bool operator >(Triangle t1, Triangle t2)
        {
            return (t1.A + t1.B + t1.C) > (t2.A + t2.B + t2.C);
        }

        public static bool operator <(Triangle t1, Triangle t2)
        {
            return (t1.A + t1.B + t1.C) < (t2.A + t2.B + t2.C);
        }

        public static bool operator >=(Triangle t1, Triangle t2)
        {
            return (t1.A + t1.B + t1.C) >= (t2.A + t2.B + t2.C);
        }

        public static bool operator <=(Triangle t1, Triangle t2)
        {
            return (t1.A + t1.B + t1.C) <= (t2.A + t2.B + t2.C);
        }
        #endregion

        #region true / false
        public static bool operator true(Triangle t)
        {
            return t.A != 0 && t.B != 0 && t.C != 0;
        }

        public static bool operator false(Triangle t)
        {
            return t.A == 0 || t.B == 0 || t.C == 0;
        }
        #endregion

        #region Type casting
        public static implicit operator int(Triangle t)
        {
            return t.A + t.B + t.C;
        }
        #endregion
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Triangle t1 = new Triangle(3, 4, 5);
            Triangle t2 = new Triangle(1, 2, 3);

            Console.WriteLine("Original triangles:");
            Console.WriteLine(t1);
            Console.WriteLine(t2);

            Console.WriteLine("\n++ / --");
            Console.WriteLine(++t1);
            Console.WriteLine(--t2);

            Console.WriteLine("\nBinary operators");
            Console.WriteLine(t1 + t2);
            Console.WriteLine(t1 - t2);
            Console.WriteLine(t1 * t2);
            Console.WriteLine(t1 / t2);

            Console.WriteLine("\nCompare");
            Console.WriteLine(t1 == t2);
            Console.WriteLine(t1 != t2);
            Console.WriteLine(t1 > t2);
            Console.WriteLine(t1 < t2);
            Console.WriteLine(t1 >= t2);
            Console.WriteLine(t1 <= t2);

            Console.WriteLine("\ntrue / false");
            if (t1)
                Console.WriteLine("Triangle t1 is TRUE");
            else
                Console.WriteLine("Triangle t1 is FALSE");

            Console.WriteLine("\nCasting");
            int p = t1;
            Console.WriteLine(p);
        }
    }
}

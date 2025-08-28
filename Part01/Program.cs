using System;
using System.Collections.Generic;
namespace DayC_
{
    
        public class Employee : ICloneable
        {
            public string Name { get; set; }
            public decimal Salary { get; set; }

            public Employee(string name, decimal salary)
            {
                Name = name;
                Salary = salary;
            }

            public object Clone() => new Employee(Name, Salary);

            public override string ToString() => $"{Name} ({Salary})";
        }

        public class Manager : Employee, IComparable<Manager>
        {
            public Manager(string name, decimal salary) : base(name, salary) { }

            public int CompareTo(Manager? other)
            {
                if (other is null) return 1;
                return Salary.CompareTo(other.Salary);
            }

            public override string ToString() => $"[Manager] {base.ToString()}";
        }

        public static class SortingTwo<T>
        {
            public static void Sort(T[] arr, Comparison<T> cmp)
            {
                for (int i = 0; i < arr.Length - 1; i++)
                    for (int j = 0; j < arr.Length - i - 1; j++)
                        if (cmp(arr[j], arr[j + 1]) > 0)
                            Swap(ref arr[j], ref arr[j + 1]);
            }

            public static void Swap(ref T a, ref T b)
            {
                T tmp = a;
                a = b;
                b = tmp;
            }
        }

        public class SortingAlgorithm<T> where T : ICloneable
        {
            public void Sort(T[] arr, Comparison<T> cmp)
            {
                SortingTwo<T>.Sort(arr, cmp);
            }

            public T[] CloneAndSort(T[] arr, Comparison<T> cmp)
            {
                T[] cloned = new T[arr.Length];
                for (int i = 0; i < arr.Length; i++)
                    cloned[i] = (T)arr[i].Clone();

                Sort(cloned, cmp);
                return cloned;
            }
        }

        public static class GenericHelpers
        {
            public static void Swap<T>(ref T a, ref T b)
            {
                T temp = a;
                a = b;
                b = temp;
            }

            public static T GetDefault<T>() => default!;
        }

      
        public delegate string StringTransformer(string s);
        public delegate int IntOp(int a, int b);
        public delegate R Transformer<T, R>(T input);

        public static class DelegateUtils
        {
            public static List<string> TransformAll(List<string> items, StringTransformer transformer)
            {
                var result = new List<string>();
                foreach (var s in items)
                    result.Add(transformer(s));
                return result;
            }

            public static int Compute(int a, int b, IntOp op) => op(a, b);

            public static List<R> TransformList<T, R>(IEnumerable<T> source, Transformer<T, R> transformer)
            {
                var result = new List<R>();
                foreach (var item in source)
                    result.Add(transformer(item));
                return result;
            }

            public static List<int> ApplySquare(List<int> nums, Func<int, int> square)
            {
                var result = new List<int>();
                foreach (var n in nums)
                    result.Add(square(n));
                return result;
            }

            public static void ForEachString(List<string> items, Action<string> action)
            {
                foreach (var s in items) action(s);
            }

            public static List<int> FilterEven(List<int> nums, Predicate<int> isEven)
            {
                var result = new List<int>();
                foreach (var n in nums)
                    if (isEven(n)) result.Add(n);
                return result;
            }

            public static List<string> FilterStringsAnonymous(List<string> items, Func<string, bool> predicate)
            {
                var result = new List<string>();
                foreach (var s in items)
                    if (predicate(s)) result.Add(s);
                return result;
            }

            public static int ComputeAnonymous(int a, int b, Func<int, int, int> op) => op(a, b);

            public static List<string> FilterStringsLambda(List<string> items, Func<string, bool> lambda)
            {
                var result = new List<string>();
                foreach (var s in items)
                    if (lambda(s)) result.Add(s);
                return result;
            }

            public static List<double> ComputeDoublesLambda(List<(double a, double b)> pairs, Func<double, double, double> op)
            {
                var result = new List<double>();
                foreach (var p in pairs)
                    result.Add(op(p.a, p.b));
                return result;
            }
        }

        public static class Demo
        {
            public static Comparison<T> ToComparison<T>(Func<T, T, bool> before) =>
                (x, y) => before(x, y) ? -1 : (before(y, x) ? 1 : 0);

            public static void Print<T>(IEnumerable<T> items, string title)
            {
                Console.WriteLine($"-- {title} --");
                foreach (var item in items)
                    Console.Write(item + ", ");
                Console.WriteLine("\n");
            }
        }

        internal class Program
        {
            static void Main()
            {
                var employees = new[]
                {
                new Employee("Omar", 9000),
                new Employee("Mona", 12000),
                new Employee("Ali", 9000),
                new Employee("Zain", 15000),
            };

                var managers = new[]
                {
                new Manager("Hana", 18000),
                new Manager("Kareem", 17000),
                new Manager("Nadia", 22000),
            };

            #region P1
            var sorterEmp = new SortingAlgorithm<Employee>();
            var empBySalary = sorterEmp.CloneAndSort(employees, (a, b) => a.Salary.CompareTo(b.Salary));
            Demo.Print(empBySalary, "Employees by Salary (asc)");

            #endregion


            #region P2
            int[] nums = { 5, 1, 9, 2, 7 };
            SortingTwo<int>.Sort(nums, (a, b) => b.CompareTo(a));
            Demo.Print(nums, "Integers (desc)");
            #endregion


            #region P3
            string[] words = { "cat", "elephant", "dog", "hippo" };
            SortingTwo<string>.Sort(words, (a, b) => a.Length.CompareTo(b.Length));
            Demo.Print(words, "Strings by Length (asc)");
            #endregion


            #region P4
            Array.Sort(managers);
            Demo.Print(managers, "Managers by Salary (asc)");

            #endregion

            #region P5
            Func<Employee, Employee, bool> nameLenBefore = (x, y) => x.Name.Length < y.Name.Length;
            var cmpByNameLen = Demo.ToComparison(nameLenBefore);
            var byNameLen = (Employee[])employees.Clone();
            SortingTwo<Employee>.Sort(byNameLen, cmpByNameLen);
            Demo.Print(byNameLen, "Employees by Name Length (asc)");
            #endregion


            #region P6
            int[] a1 = { 3, 1, 4, 2 };
            SortingTwo<int>.Sort(a1, delegate (int x, int y) { return x.CompareTo(y); });
            Demo.Print(a1, "Integers (asc) via anonymous");

            int[] a2 = { 3, 1, 4, 2 };
            SortingTwo<int>.Sort(a2, (x, y) => x.CompareTo(y));
            Demo.Print(a2, "Integers (asc) via lambda");
            #endregion


            #region P7
            int[] arrSwap = { 10, 20, 30 };
            GenericHelpers.Swap(ref arrSwap[0], ref arrSwap[2]);
            Demo.Print(arrSwap, "After Swap<T>");
            #endregion


            #region P8
            var bySalaryThenName = (Employee[])employees.Clone();
            SortingTwo<Employee>.Sort(bySalaryThenName, (x, y) =>
            {
                int c = x.Salary.CompareTo(y.Salary);
                return c != 0 ? c : string.Compare(x.Name, y.Name, StringComparison.Ordinal);
            });
            Demo.Print(bySalaryThenName, "Employees by Salary then Name");
            #endregion


            #region P9
            int defInt = GenericHelpers.GetDefault<int>();
            string defStr = GenericHelpers.GetDefault<string>();
            Console.WriteLine($"Default<int> = {defInt}, Default<string> = {(defStr is null ? "null" : defStr)}\n");
            #endregion


            #region P10
            var clonedThenSorted = new SortingAlgorithm<Employee>().CloneAndSort(
                       employees, (a, b) => a.Salary.CompareTo(b.Salary));
            Demo.Print(clonedThenSorted, "Cloned Employees then Sorted");
            #endregion


            #region P11
            var texts = new List<string> { "hello", "World" };
            var upper = DelegateUtils.TransformAll(texts, s => s.ToUpper());
            var reversed = DelegateUtils.TransformAll(texts, s =>
            {
                char[] chars = s.ToCharArray();
                Array.Reverse(chars);
                return new string(chars);
            });
            Demo.Print(upper, "Strings Uppercase");
            Demo.Print(reversed, "Strings Reversed");
            #endregion


            #region P12
            int add = DelegateUtils.Compute(7, 5, (x, y) => x + y);
            int sub = DelegateUtils.Compute(7, 5, (x, y) => x - y);
            int mul = DelegateUtils.Compute(7, 5, (x, y) => x * y);
            int div = DelegateUtils.Compute(10, 2, (x, y) => y != 0 ? x / y : 0);
            Console.WriteLine($"Add={add}, Sub={sub}, Mul={mul}, Div={div}\n");
            #endregion


            #region P13
            var nums13 = new List<int> { 1, 2, 3 };
            var asStrings = DelegateUtils.TransformList(nums13, n => $"#{n}");
            Demo.Print(asStrings, "Transform<int,string>");
            #endregion


            #region P14
            var squared = DelegateUtils.ApplySquare(new List<int> { 2, 3, 4 }, x => x * x);
            Demo.Print(squared, "Squares");
            #endregion


            #region P15
            DelegateUtils.ForEachString(new List<string> { "A", "B", "C" }, s => Console.WriteLine($"Item: {s}"));
            Console.WriteLine();
            #endregion


            #region P16
            var evens = DelegateUtils.FilterEven(new List<int> { 1, 2, 3, 4, 6, 7 }, x => x % 2 == 0);
            Demo.Print(evens, "Even numbers");
            #endregion


            #region P17
            var fruits = new List<string> { "apple", "banana", "avocado", "berry" };
            var startsWithA = DelegateUtils.FilterStringsAnonymous(fruits, delegate (string s) { return s.StartsWith("a"); });
            var containsAn = DelegateUtils.FilterStringsAnonymous(fruits, delegate (string s) { return s.Contains("an"); });
            Demo.Print(startsWithA, "Starts with 'a'");
            Demo.Print(containsAn, "Contains 'an'");
            #endregion


            #region P18
            int anonAdd = DelegateUtils.ComputeAnonymous(4, 9, delegate (int x, int y) { return x + y; });
            int anonMul = DelegateUtils.ComputeAnonymous(4, 9, delegate (int x, int y) { return x * y; });
            Console.WriteLine($"Anonymous Add={anonAdd}, Anonymous Mul={anonMul}\n");
            #endregion


            #region P19
            var longerThan3 = DelegateUtils.FilterStringsLambda(fruits, s => s.Length > 3);
            var containsE = DelegateUtils.FilterStringsLambda(fruits, s => s.Contains('e'));
            Demo.Print(longerThan3, "Length > 3");
            Demo.Print(containsE, "Contains 'e'");
            #endregion


            #region P20
            var pairs = new List<(double a, double b)> { (10, 2), (5, 0.5), (2, 8) };
            var divisions = DelegateUtils.ComputeDoublesLambda(pairs, (x, y) => x / y);
            var powers = DelegateUtils.ComputeDoublesLambda(pairs, (x, y) => Math.Pow(x, y));
            Demo.Print(divisions, "Division");
            Demo.Print(powers, "Exponentiation"); 
            #endregion
        }
        }
    }

   


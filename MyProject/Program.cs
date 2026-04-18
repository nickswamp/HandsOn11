using System;
using System.Runtime.CompilerServices;

// Allow the test project to see 'internal' access modifiers
[assembly: InternalsVisibleTo("MyProject.Tests")]

namespace MyProject
{
    // 1. Create an interface to abstract the database call
    public interface IA 
    {
        int f8(int x);
    }

    // 2. Implement the interface on A
    public class A : IA 
    {
        public static int f1(int x) => x + 1;
        
        internal static int f2(int x) => x + 2;
        
        protected static int f3(int x) => x + 3;
        
        private static int f4(int x) => x + 4; // Dead code, cannot be accessed directly
        
        // Note: x/y performs integer division, then casts to double. 5/2 = 2.0.
        public static double f5(int x, int y) => x / y; 
        
        public static int f6(int x) 
        {
            if (x < 0) throw new Exception("x can't be negative");
            return x + 5;
        }
        
        public static string f7(string s) => s + " more stuff";
        
        public int f8(int x) 
        {
            // Assume this calls a sql database such as "select * from where something = x"
            return x + 8;
        }
    }

    internal class B
    {
        // 3. Inject the interface instead of the concrete class A
        internal static int g1(int x, IA a) 
        {
            return a.f8(x);
        }
    }
}
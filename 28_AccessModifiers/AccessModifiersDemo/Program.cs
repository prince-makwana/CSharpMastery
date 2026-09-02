using System;
using AccessModifiersLib;
using SealedClassesLib;
using AbstractClassesLib;
using StaticClassesLib;
using PartialClassesLib;
using InterfaceModifiersLib;
using NestedTypesLib;

namespace AccessModifiersDemo
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("--- Access Modifiers Demonstration ---\n");

            // Access modifiers examples
            var pub = new PublicClass();
            pub.PublicMethod();
            var internalObj = new InternalClass();
            internalObj.InternalMethod();
            var protectedBase = new ProtectedBase();
            protectedBase.ProtectedMethod();
            var derived = new ProtectedDerived();
            derived.ProtectedMethod();
            var privateProtected = new PrivateProtectedClass();
            privateProtected.Show();
            var protectedInternal = new ProtectedInternalClass();
            protectedInternal.Show();

            // Sealed class example
            var sealedObj = new SealedBase();
            sealedObj.Show();

            // Abstract class example
            AbstractBase abs = new ConcreteDerived();
            abs.DoWork();

            // Static class example
            Utility.PrintMessage("Hello from static Utility class");
            Console.WriteLine($"Utility constant: {Utility.ConstantValue}");

            // Partial class example
            var partial = new PartialClass();
            partial.PartOne();
            partial.PartTwo();

            // Interface with default implementation
            IExample example = new ExampleImplementation();
            example.Method();
            example.DefaultMethod();

            // Nested types example
            var outer = new OuterClass();
            outer.Show();
            var nested = new OuterClass.NestedPublic();
            nested.Show();
            var nestedProtected = new OuterClass.NestedProtected();
            nestedProtected.Show();
            // private nested class cannot be accessed here (demonstrated by compile‑time restriction)

            Console.WriteLine("\nDemo complete.");
        }
    }
}

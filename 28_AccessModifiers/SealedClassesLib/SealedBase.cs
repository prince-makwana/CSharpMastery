using System;

namespace SealedClassesLib
{
    // Sealed class cannot be inherited
    public sealed class SealedBase
    {
        public void Show()
        {
            Console.WriteLine("SealedBase.Show called");
        }
    }

    // Attempt to inherit (commented out to show compile‑time error)
    // public class Derived : SealedBase { }
}

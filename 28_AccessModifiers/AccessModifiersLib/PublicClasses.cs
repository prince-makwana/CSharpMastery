using System;

namespace AccessModifiersLib
{
    // Public class – accessible from any assembly
    public class PublicClass
    {
        public void PublicMethod()
        {
            Console.WriteLine("PublicClass.PublicMethod called");
        }
    }

    // Internal class – accessible only within this assembly
    internal class InternalClass
    {
        public void InternalMethod()
        {
            Console.WriteLine("InternalClass.InternalMethod called");
        }
    }

    // Base class with a protected method
    public class ProtectedBase
    {
        protected void ProtectedMethod()
        {
            Console.WriteLine("ProtectedBase.ProtectedMethod called");
        }
    }

    // Derived class can call the protected method from base
    public class ProtectedDerived : ProtectedBase
    {
        public void CallBase()
        {
            ProtectedMethod();
        }
        // Expose for demo
        public void ProtectedMethod()
        {
            base.ProtectedMethod();
        }
    }

    // Private protected – visible to this class and derived classes within the same assembly
    public class PrivateProtectedClass
    {
        private protected void Show()
        {
            Console.WriteLine("PrivateProtectedClass.Show called");
        }
        // Expose via public wrapper for demo
        public void ShowPublic()
        {
            Show();
        }
    }

    // Protected internal – accessible within the assembly or by derived types
    public class ProtectedInternalClass
    {
        protected internal void Show()
        {
            Console.WriteLine("ProtectedInternalClass.Show called");
        }
    }
}

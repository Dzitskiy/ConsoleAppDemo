using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class DerivedClassInLibrary : BaseClass
    {
        public void TestAccessInSameAssembly()
        {
            Console.WriteLine("Доступ в производном классе в той же сборке:");
            Console.WriteLine($"Public: {PublicMember}");                    // ✓ Доступно
            Console.WriteLine($"Protected: {ProtectedMember}");              // ✓ Доступно
            Console.WriteLine($"Internal: {InternalMember}");                // ✓ Доступно
            Console.WriteLine($"Protected Internal: {ProtectedInternalMember}"); // ✓ Доступно
            Console.WriteLine($"Private Protected: {PrivateProtectedMember}");   // ✓ Доступно
            // PrivateMember - ✗ Недоступно (только в BaseClass)
            Console.WriteLine();
        }
    }
}

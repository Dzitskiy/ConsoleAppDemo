using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    public class DerivedClassInApp : BaseClass
    {
        public void TestAccessInDifferentAssembly()
        {
            Console.WriteLine("Доступ в производном классе в другой сборке:");
            Console.WriteLine($"Public: {PublicMember}");                    // ✓ Доступно
            Console.WriteLine($"Protected: {ProtectedMember}");              // ✓ Доступно
            Console.WriteLine($"Protected Internal: {ProtectedInternalMember}"); // ✓ Доступно
            // InternalMember - ✗ Недоступно (разные сборки)
            // PrivateProtectedMember - ✗ Недоступно (разные сборки)
            // PrivateMember - ✗ Недоступно (только в BaseClass)
            Console.WriteLine();
        }
    }
}

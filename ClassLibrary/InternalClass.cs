using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    internal class InternalClass
    {
        public void TestAccessToBaseClass()
        {
            var baseInstance = new BaseClass();
            Console.WriteLine("Доступ из другого класса в той же сборке:");
            Console.WriteLine($"Public: {baseInstance.PublicMember}");                    // ✓ Доступно
            Console.WriteLine($"Internal: {baseInstance.InternalMember}");                // ✓ Доступно
            Console.WriteLine($"Protected Internal: {baseInstance.ProtectedInternalMember}"); // ✓ Доступно
            // Остальные модификаторы недоступны
            Console.WriteLine();
        }
    }
}

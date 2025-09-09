using System;
using ClassLibrary1;
using ConsoleApp15;

namespace ConsoleApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Демонстрация модификаторов доступа в двух сборках");
            Console.WriteLine("=================================================");
            Console.WriteLine();

            // Создаем экземпляр BaseClass
            var baseInstance = new BaseClass();
            baseInstance.DisplayAllMembers();

            // Доступ из другой сборки
            Console.WriteLine("Доступ из другой сборки:");
            Console.WriteLine($"Public: {baseInstance.PublicMember}");                    // ✓ Доступно
            // ProtectedMember - ✗ Недоступно (только для производных классов)
            // InternalMember - ✗ Недоступно (разные сборки)
           
            // Console.WriteLine($"Protected Internal: {baseInstance.ProtectedInternalMember}"); // ✓ Доступно (через экземпляр)
            
            // PrivateProtectedMember - ✗ Недоступно (разные сборки)
            // PrivateMember - ✗ Недоступно (только в BaseClass)
            Console.WriteLine();

            // Доступ через производный класс в той же сборке (ClassLibrary)
            var derivedInLibrary = new DerivedClassInLibrary();
            derivedInLibrary.TestAccessInSameAssembly();

            // Доступ через производный класс в другой сборке
            var derivedInApp = new DerivedClassInApp();
            derivedInApp.TestAccessInDifferentAssembly();

            // Доступ к private члену через public метод
            Console.WriteLine($"Доступ к private члену через public метод: {baseInstance.GetPrivateMember()}");
            Console.WriteLine();

            // InternalClass недоступен здесь, так как он internal
            // var internalInstance = new InternalClass(); // ✗ Ошибка компиляции

            Console.WriteLine("=================================================");
            Console.WriteLine("Демонстрация завершена");
        }
    }
}
namespace ClassLibrary1
{
    public class BaseClass
    {
        // Все модификаторы доступа
        public int PublicMember = 1;
        private int privateMember = 2;
        public int PrivateMember {
            get { return privateMember;}
            //set { privateMember = value}
            }

        protected int ProtectedMember = 3;
        internal int InternalMember = 4;
        protected internal int ProtectedInternalMember = 5;
        private protected int PrivateProtectedMember = 6;

        public void DisplayAllMembers()
        {
   
            Console.WriteLine("Доступ внутри класса BaseClass:");
            Console.WriteLine($"Public: {PublicMember}");
            Console.WriteLine($"Private: {PrivateMember}");
            Console.WriteLine($"Protected: {ProtectedMember}");
            Console.WriteLine($"Internal: {InternalMember}");
            Console.WriteLine($"Protected Internal: {ProtectedInternalMember}");
            Console.WriteLine($"Private Protected: {PrivateProtectedMember}");

            Console.WriteLine();
        }

        public int GetPrivateMember()
        {
            return PrivateMember;
        }
        //=> PrivateMember;
    }
}

namespace BankingSystem
{
    public class User
    {
        public string Name { get; set; }
        protected string LastName { get; set; }
        private int Age { get; set; }
        public User(string name)
        {
            Name = name;
        }
        public void SetAge(int age)
        {
            if (age < 0)
                throw new ArgumentException("Age cannot be negative");
            Age = age;
        }
        public int GetAge()
        {
            return Age;
        }
    }
}
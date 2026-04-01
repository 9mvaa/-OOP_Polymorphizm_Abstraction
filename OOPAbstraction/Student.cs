
namespace OOPAbstraction
{
    internal class Student : BaseEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }

        public override void ShowText()
        {
            Console.WriteLine("Hello students");
        }
    }
}

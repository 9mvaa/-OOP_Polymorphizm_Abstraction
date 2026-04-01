using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAbstraction
{
    internal abstract class BaseEntity
    {
        public int Id { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public abstract void ShowText();

        public void Test() 
        {
            Console.WriteLine("Hello");
        }
    }
}

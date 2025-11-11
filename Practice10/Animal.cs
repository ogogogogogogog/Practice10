using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice10
{
    public class Animal
    {
        public string Name { get; set; }

        public Animal(string name)
        {
            Name = name;
        }

        public void Speak()
        {
            Console.WriteLine($"{Name} издаёт звук.");
        }
    }

    public class Cat : Animal
    {
        private int lives;
        public int Lives
        {
            get => lives;
            set
            {
                if (value < 1 || value > 9)
                    Console.WriteLine("Жизней должно быть от 1 до 9!");
                else
                    lives = value;
            }
        }

        public Cat(string name, int lives) : base(name)
        {
            Lives = lives;
        }

        public Cat(string name) : this(name, 9) { }

        public void Meow()
        {
            if (Lives > 1)
                Lives--;
            Console.WriteLine($"{Name} мяукнул, осталось жизней: {Lives}.");
        }
    }

}

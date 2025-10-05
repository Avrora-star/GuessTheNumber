using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace guess_the_number
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (0 == 0)
            {
                Random random = new Random();
                int attempts = 3;

                int secretNumber = random.Next(1, 11);
                while (attempts > 0)
                {
                    Console.WriteLine("Компьютер загадал число от 1 до 10. Попробуй его угадать.");
                    Console.WriteLine($"Количество попыток {attempts}");
                    int userNumber = int.Parse(Console.ReadLine());

                    if (userNumber == secretNumber)
                    {
                        Console.WriteLine("Вы угадали(");
                        break;
                    }
                    else if (userNumber < secretNumber)
                    {
                        Console.WriteLine("Число больше " + userNumber);
                    }
                    else if (userNumber > secretNumber)
                    {
                        Console.WriteLine($"Число меньше {userNumber}");
                    }
                    else
                    {
                        Console.WriteLine("Вы не угадали)");
                    }

                    attempts--;
                    if (attempts == 0)
                    {
                        Console.WriteLine($"Вы проиграли. Секретное число было {secretNumber}");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}

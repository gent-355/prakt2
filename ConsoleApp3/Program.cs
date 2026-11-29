using System;
namespace GroupListApp
{public class StudentRepository
    { public static string GetStudentByNumber(int number)
        { switch (number)
            {
                case 1: return "Биндю Крістіян";
                case 2: return "Білоткач Роман";
                case 3: return "Величко Дмитро";
                case 4: return "Вербовський Олександр";
                case 5: return "Дарійчук Юрій";
                case 6: return "Жук Андрій";
                case 7: return "Зубжицький Вадим";
                case 8: return "Калінчук Роман";
                case 9: return "Лупу Іван";
                case 10: return "Цуркан Арсеній";
                default: return "Невідомий студент";
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            while (true) { 
            Console.Write("Введіть номер студента (1-10):");
                string input = Console.ReadLine();
                if (input == "0")
                {
                    break;
                }
                if (int.TryParse(input, out int number))
            {
                string result = StudentRepository.GetStudentByNumber(number);
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("Будь ласка, введіть дійсний номер студента.");
            }
        }
    }
}
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

//Создание и запись в файл
namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Указываем имя файла.Создается в той же папке, в которой лежит программа
            string failname = "Приветствие.txt";

            //Используем конструкцию using, которая автоматический закроет поток
            using (StreamWriter writer = new StreamWriter(failname))
            {
                //Записываем первую строку
                writer.WriteLine("Привет мир, это мой первый файл в C#");

                //Записываем вторую строку с текущей датой

                writer.WriteLine($"Файл создан {DateTime.Now}");

                //Записываем третью строку без перехода на новую 

                writer.Write("Этот текст ");
                writer.Write(" будет записан на одной строке");

                Console.WriteLine("Данные успешно записаны");
            }
            //После выхода из блока using поток автоматический закроется
            //Данные гарантированно записаны на диск
        }
    }
}
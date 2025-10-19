using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string file = "C:\\Users\\fedotova_ev\\Desktop\\1.txt";
            int symb = 0;
            int str = 0;
            int word = 0;            
            using (StreamReader sr = new StreamReader(file))
            {
                string line;
                while ((line = sr.ReadLine()) != "")
                {
                    str++;                   // счетчик строк
                    symb+= line.Length;    // считаем символы в строке без учета перевода строки

                    // считаем слова
                    string[] parts = line.Split();
                    word += parts.Length;
                }
            }          

            Console.WriteLine($"Количество строк: {str}");
            Console.WriteLine($"Количество слов: {word}");
            Console.WriteLine($"Количество символов: {symb}");
        }
    }    
}

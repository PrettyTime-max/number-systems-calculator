public class desing
{
    public static string Convert_System_Numeration(string num, string system_numeration_start, string system_numeration_end)
    {
        Console.WriteLine("Перевод чисел работает легко, если понять");
        if (num=="0") { Console.WriteLine($"Ноль и в {system_numeration_end} системе счисления будет нулем"); return "0"; }
        string end = "";
        if (int.Parse(system_numeration_start) == 10)
        { //работа с 10-чной системой
            Console.WriteLine("Если у нас система счисления - 10\n Мы делим это число на основание другой системы счисления\n Пока число не станер равняться нулю");
            int time = int.Parse(num);
            while (time > 0)
            {
                end = calculator.alp[time % int.Parse(system_numeration_end)].ToString() + end; // перевод в любую другую систему из 10-тичной
                Console.WriteLine($"Мы число - {time} делим на основание другой системы счисления - {system_numeration_end} получаем остаток - {time % int.Parse(system_numeration_end)}\n Который записываем в новое число\n Промежуточный итог - {end}");
                time /= int.Parse(system_numeration_end);

            }
        }
        else
        {
            Console.WriteLine("Если у нас не десятичная система счисления, тогда мы переводим в десятичную\n Поэтому каждый разряд умножается на основание системы счисления в степени соответствующей разряду\n (единицы - 0, десятки - 1, сотни - 2 и так далее)\n В последствии это все складываем");
            int prittytime = 0; // работа с не 10-тичной системой
            int line = num.Length; //вычисление длины начального числа для работы со степенями
            int srez = 0; // хочу срезом вырезать символы
            while (line > 0)
            {
                line--;
                int stepi = Array.IndexOf(calculator.alp, char.Parse(num[srez..(srez + 1)])); // сопоставлял символ с его номеров в массиве
                Console.WriteLine($"Число - {stepi} умножаем на основание системы счисления - {system_numeration_end} в степени - {line}");
                prittytime += stepi * (int)Math.Pow(int.Parse(system_numeration_start), line); // классика в переведении в десятичную систему (номер в массиве) * начальну систему счисления в степени убывающей длины числа
                srez++;
            }
            int time = prittytime; // число в 10-тичной системе
            Console.WriteLine($"После перевода в десятичную системы счисления, мы получаем - {time}");
            Console.WriteLine("Мы делим это число на основание другой системы счисления\n Пока число не станер равняться нулю");
            while (time > 0)
            {
                end = calculator.alp[time % int.Parse(system_numeration_end)].ToString() + end; // перевод из 10-тичной в любую другую систему
                Console.WriteLine($"Число - {time} делим на основание другой системы счисления - {system_numeration_end} получаем остаток - {time % int.Parse(system_numeration_end)}\n Который записываем в новое число\n Промежуточный итог - {end}");
                time /= int.Parse(system_numeration_end);
            }
        }
        Console.WriteLine($"Итог - {end}");
        return (end);
    }
}
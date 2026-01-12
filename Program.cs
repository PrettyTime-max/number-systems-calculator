using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using static System.Runtime.InteropServices.JavaScript.JSType;
public class memu
{
    public static string Input_memu(string dept)
    {
        string finish = null;
        if (dept == "1") // перевод
        {
            Console.WriteLine("приветствуем в отделе перевода в различне системы счисления");
            string number;
            string num;
            string numend;
            Console.WriteLine("введите число с системой счисления от 2 до 35 (включая)");
            number = Console.ReadLine();
            other.CheckToInputTheNumber(number);
            other.WorkWithLeadingZeroInInput(number);
            Console.WriteLine("введите систему счисления");
            num = Console.ReadLine();
            other.CheckToInputTheSystemNumeration(num);
            other.CompareTheSystemNumerationWithNumber(number, num);
            Console.WriteLine("введите систему счисления для результата  от 2 до 35 (включая)");
            numend = Console.ReadLine();
            finish = desing.Convert_System_Numeration(number, num, numend);
        }
        if (dept == "2") // сложение
        {
            Console.WriteLine("приветствуем в отделе сложения чисел без отрицательных чисел");
            Console.WriteLine("введите первое число с системой счисления от 2 до 35 (включая)");
            string firstNum = Console.ReadLine();
            other.CheckToInputTheNumber(firstNum);
            other.WorkWithLeadingZeroInInput(firstNum);
            Console.WriteLine("введите систему счисления");
            string firstSysNumeration = Console.ReadLine();
            other.CheckToInputTheSystemNumeration(firstSysNumeration);
            other.CompareTheSystemNumerationWithNumber(firstNum, firstSysNumeration);
            Console.WriteLine("введите второе число с системой счисления от 2 до 35 (включая)");
            string secondNum = Console.ReadLine();
            other.CheckToInputTheNumber(secondNum);
            other.WorkWithLeadingZeroInInput(secondNum);
            Console.WriteLine("введите систему счисления");
            string secondSysNumeration = Console.ReadLine();
            other.CheckToInputTheSystemNumeration(secondSysNumeration);
            other.CompareTheSystemNumerationWithNumber(secondNum, secondSysNumeration);
            finish = calculator.Add(firstNum, secondNum, firstSysNumeration, secondSysNumeration);
        }
        if (dept == "3") // вычитание
        {
            Console.WriteLine("приветствуем в отделе вычитание чисел");
            Console.WriteLine("введите первое число без минуса с системой счисления от 2 до 35 (включая)");
            string firstNum = Console.ReadLine();
            other.CheckToInputTheNumber(firstNum);
            other.WorkWithLeadingZeroInInput(firstNum);
            Console.WriteLine("введите систему счисления");
            string firstSysNumeration = Console.ReadLine();
            other.CheckToInputTheSystemNumeration(firstSysNumeration);
            other.CompareTheSystemNumerationWithNumber(firstNum, firstSysNumeration);
            Console.WriteLine("введите второе число без минуса с системой счисления от 2 до 35 (включая)");
            string secondNum = Console.ReadLine();
            other.CheckToInputTheNumber(secondNum);
            other.WorkWithLeadingZeroInInput(secondNum);
            Console.WriteLine("введите систему счисления");
            string secondSysNumeration = Console.ReadLine();
            other.CheckToInputTheSystemNumeration(secondSysNumeration);
            other.CompareTheSystemNumerationWithNumber(secondNum, secondSysNumeration);
            finish = calculator.Subtraction(firstNum, secondNum, firstSysNumeration, secondSysNumeration);

        }
        if (dept == "4") // умножение
        {
            Console.WriteLine("приветствуем в отделе умножения чисел без отрицательных чисел");
            Console.WriteLine("введите первое число с системой счисления от 2 до 35 (включая)");
            string firstNum = Console.ReadLine();
            other.CheckToInputTheNumber(firstNum);
            other.WorkWithLeadingZeroInInput(firstNum);
            Console.WriteLine("введите систему счисления");
            string firstSysNumeration = Console.ReadLine();
            other.CheckToInputTheSystemNumeration(firstSysNumeration);
            other.CompareTheSystemNumerationWithNumber(firstNum, firstSysNumeration);
            Console.WriteLine("введите второе число с системой счисления от 2 до 35 (включая)");
            string secondNum = Console.ReadLine();
            other.CheckToInputTheNumber(secondNum);
            other.WorkWithLeadingZeroInInput(secondNum);
            Console.WriteLine("введите систему счисления");
            string secondSysNumeration = Console.ReadLine();
            other.CheckToInputTheSystemNumeration(secondSysNumeration);
            other.CompareTheSystemNumerationWithNumber(secondNum, secondSysNumeration);
            finish = calculator.Multiplicator(firstNum, secondNum, firstSysNumeration, secondSysNumeration);
        }
        if (dept == "5") // прямой код
        {
            Console.WriteLine("приветствуем в отделе прямых кодов чисел");
            Console.WriteLine("введите число с системой счисления от 2 до 35 (включая)");
            string number = Console.ReadLine();
            other.CheckToInputTheNumberForCods(number);
            other.WorkWithLeadingZeroInInput(number);
            Console.WriteLine("введите систему счисления");
            string systemNumeration = Console.ReadLine();
            other.CheckToInputTheSystemNumeration(systemNumeration);
            other.CompareTheSystemNumerationWithNumber(number, systemNumeration);
            finish = straightCodeNumberAndAdditionalCodeNumeberAndBackCodeNumeration.ConvertInStaightCode(number, systemNumeration);
        }
        if (dept == "6") // обратный код
        {
            Console.WriteLine("приветствуем в отделе обратных кодов чисел");
            Console.WriteLine("введите число с системой счисления от 2 до 35 (включая)");
            string number = Console.ReadLine();
            other.CheckToInputTheNumberForCods(number);
            other.WorkWithLeadingZeroInInput(number);
            Console.WriteLine("введите систему счисления");
            string systemNumeration = Console.ReadLine();
            other.CheckToInputTheSystemNumeration(systemNumeration);
            other.CompareTheSystemNumerationWithNumber(number, systemNumeration);
            finish = straightCodeNumberAndAdditionalCodeNumeberAndBackCodeNumeration.ConvertInBackCode(number, systemNumeration);
        }
        if (dept == "7") // прямой код
        {
            Console.WriteLine("приветствуем в отделе дополнительных кодов чисел");
            Console.WriteLine("введите число с системой счисления от 2 до 35 (включая)");
            string number = Console.ReadLine();
            other.CheckToInputTheNumberForCods(number);
            other.WorkWithLeadingZeroInInput(number);
            Console.WriteLine("введите систему счисления");
            string systemNumeration = Console.ReadLine();
            other.CheckToInputTheSystemNumeration(systemNumeration);
            other.CompareTheSystemNumerationWithNumber(number, systemNumeration);
            finish = straightCodeNumberAndAdditionalCodeNumeberAndBackCodeNumeration.ConvertInAdditionalCode(number, systemNumeration);
        }
        other.Write(finish);
        return dept;
    }
}
public class program 
{
    public static void Main()
    {
        Console.WriteLine("приветсвуем вас в нашем калькуляторе \n в какой отдел вас перевести?\n нажмите на клавиатуре \n 1, если хотите перевести число в другую систему счисления \n 2, если хотите сложить числа\n 3, если хотите вычесть числа\n 4, если хотите умножить числа\n 5, если хотите вывести прямой код числа\n 6, если хотите вывести обратный код числа\n 7, если хотите вывести дополнительный код числа");
        string dept = Console.ReadLine();
        string test = "1234567";
        while (test.Contains(dept) && !string.IsNullOrEmpty(dept) && dept.Length == 1 && dept!="")
        {
            memu.Input_memu(dept);            
            Console.WriteLine("что еще хотите сделать?\n введите 0, если хотите закончить");
            dept = Console.ReadLine();
        }
        Console.WriteLine("*производитель не несет ответственность за неправильность ответа");
    }
}

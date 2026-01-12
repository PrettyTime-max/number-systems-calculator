using System.Security.Cryptography.X509Certificates;

public class other
{
    public static (string,string,string,string) CompareSysNumeration(string firstNum, string secondNum, string firstSysNumeration, string secondSysNumeration)
    {
        if (int.Parse(firstSysNumeration)!=int.Parse(secondSysNumeration))
        {
            if (int.Parse(firstSysNumeration) < int.Parse(secondSysNumeration))
            {
                (firstNum, secondNum) = (secondNum, firstNum);
                (firstSysNumeration, secondSysNumeration) = (secondSysNumeration, firstSysNumeration);
            }
            secondNum=desing.Convert_System_Numeration(secondNum, secondSysNumeration, firstSysNumeration);
            secondSysNumeration = firstSysNumeration;
            
        }
        if (firstNum.Length < secondNum.Length)
        {
            (firstNum, secondNum) = (secondNum, firstNum);
        }
        if (firstNum.Length == secondNum.Length)
        {
            bool timeDispute = false;
            int index = 0;
            while (index < firstNum.Length && !timeDispute)
            {
                if (Array.IndexOf(calculator.alp, firstNum[index]) == Array.IndexOf(calculator.alp, secondNum[index]))
                {
                    index++;
                }
                else 
                { 
                    timeDispute = true; 
                    if (Array.IndexOf(calculator.alp, firstNum[index]) < Array.IndexOf(calculator.alp, secondNum[index])) { (firstNum,secondNum)=(secondNum,firstNum); }
                }
            }
            
        }
        return (firstNum, secondNum, firstSysNumeration, secondSysNumeration);
    }
    public static string WorkWithLeadingZeroInInput(string number)
    {
        int countZero = 0;
        
        while (number[countZero]=='0') { countZero++; }
        if (countZero==number.Length)
        {
            Console.WriteLine($"Убираем ведущие нули итог - 0");
            return "0";
        }
        if (countZero > 0)
        {
            Console.WriteLine($"Убираем ведущие нули итог - {number[countZero..number.Length]}");
        }
        return number[countZero..number.Length];
    }
    public static string WorkWithLeadingZero(string num)
    {
        int count = 0;
        while (count < num.Length-1 && num[count] == '0' ) {  count++; }
        return (num[count..num.Length]);
    }
    public static string WorkWithZeroForMultiplicator (string num, int lenght)
    {
        string result = num;
        while (lenght > 0) { result += "0"; lenght--; }
        return result;
    }
    public static void Write(string word)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Наш итоговый конечный результат - {word}");
        Console.ForegroundColor = originalColor;
    }
    public static void CheckToInputTheSystemNumeration(string sysNumeration)
    {
        try 
        { 
            int num = int.Parse(sysNumeration); 
            if (num > 1 && num < 36) { return; }
            ConsoleColor originalColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ввод недопустимого числа");
            Console.ForegroundColor = originalColor;
            Environment.Exit(0);
        }
        catch 
        {
            ConsoleColor originalColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ввод недопустимого числа");
            Console.ForegroundColor = originalColor;
            Environment.Exit(0);
        }
    }
    public static void CheckToInputTheNumber(string number)
    {
        try
        {
            bool check = true;
            foreach (char index in number)
            {
                if (!calculator.alp.Contains(index)) { check = false; break; }
            }
            if (check && !string.IsNullOrEmpty(number)) { return; }
            ConsoleColor originalColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ввод недопустимого числа");
            Console.ForegroundColor = originalColor;
            Environment.Exit(0);
        }
        catch
        {
            ConsoleColor originalColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ввод недопустимого числа");
            Console.ForegroundColor = originalColor;
            Environment.Exit(0);
        }
    }
    public static void CheckToInputTheNumberForCods(string number)
    {
        try
        {
            bool check = true;
            int startLine = 0;
            if (number[0] == '-') { startLine = 1; }
            foreach (char index in number[startLine..number.Length])
            {
                if (!calculator.alp.Contains(index)) { check = false; break; }
            }
            if (check && !string.IsNullOrEmpty(number)) { return; }
            ConsoleColor originalColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ввод недопустимого числа");
            Console.ForegroundColor = originalColor;
            Environment.Exit(0);
        }
        catch
        {
            ConsoleColor originalColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ввод недопустимого числа");
            Console.ForegroundColor = originalColor;
            Environment.Exit(0);
        }
    }
    public static void CompareTheSystemNumerationWithNumber(string number, string systemNumeration)
    {
        try
        {
            int maxNum = 0;
            foreach (char index in number)
            {
                int timeNum = Array.IndexOf(calculator.alp, index);
                if (timeNum > maxNum) { maxNum = timeNum; }
            }
            if (maxNum < int.Parse(systemNumeration)) { return; }
            ConsoleColor originalColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Как так получилось, что в числе имеются цифры больше системы счисления?");
            Console.ForegroundColor = originalColor;
            Environment.Exit(0);
        }
        catch
        {
            ConsoleColor originalColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Как так получилось, что в числе имеются цифры больше системы счисления?");
            Console.ForegroundColor = originalColor;
            Environment.Exit(0);
        }
    }
}
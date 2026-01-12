public class straightCodeNumberAndAdditionalCodeNumeberAndBackCodeNumeration
{
    public static string ConvertInStaightCode (string number, string systemNumeration)
    {
        if (number == "0") { Console.WriteLine("0 - это восемь нулей"); return "00000000"; }
        if (number == "-0") { Console.WriteLine("0 - это единица и семь нулей"); return "10000000"; }
        bool minus = false;
        Console.WriteLine("диапазон от -2^(byte*n) + 1  до 2^(byte*n) - 1");
        Console.WriteLine("Перевод в двоичную систему счисления");
        if (number[0]=='-') { minus = true; number = desing.Convert_System_Numeration(number[1..number.Length], systemNumeration, "2"); }
        else { number = desing.Convert_System_Numeration(number, systemNumeration, "2"); }
        number = otherForStraightCodeNumber.GoToBite(number);
        Console.WriteLine($"Дополнение до байта - {number}");
        if (number[0] == '1') { Console.WriteLine("Так как у нас нет бита для знака, дополняем до следующего байта"); number = otherForStraightCodeNumber.AddTheMinus(otherForStraightCodeNumber.GoToBite("0" + number), minus); Console.WriteLine($"Учитываем знак, итог - {number}"); }
        else { number = otherForStraightCodeNumber.AddTheMinus(number, minus); Console.WriteLine($"Учитываем знак, итог - {number}"); }
        return number;
    }
    public static string ConvertInBackCode (string number, string systemNumeration)
    {
        bool minus = false;
        Console.WriteLine("Переводим число в прямой код");
        if (number == "0") { Console.WriteLine("0 - это восемь нулей"); return "00000000"; }
        if (number == "-0") { Console.WriteLine("0 - это восемь единиц");  return "11111111"; }
        if (number[0] == '-') { minus = true; }
        number = ConvertInStaightCode(number, systemNumeration);
        Console.WriteLine("диапазон от -2^(byte*n) + 1  до 2^(byte*n) - 1");
        string otherNumber = "";
        if (minus)
        {
            foreach (char index in number)
            {
                if (index == '0') { otherNumber += "1"; }
                else { otherNumber += "0"; }
            }
            otherNumber = "1" + otherNumber[1..otherNumber.Length];
            Console.WriteLine($"Для отрицательного числа происходит инверсия цифр (1 заменяется на 0 и наоборот), итог - {otherNumber}");
        }
        else { otherNumber = number; Console.WriteLine($"Для положительного числа пишем прямой код, итог - {otherNumber}"); }
        return otherNumber;
    }
    public static string ConvertInAdditionalCode(string number, string systemNumeration)
    {
        
        if (number == "0" || number == "-0") { Console.WriteLine("0 - это восемь нулей ну потому что потому, диапазон от -2^(byte*n)  до 2^(byte*n) - 1"); return "00000000"; }
        bool minus = false;
        Console.WriteLine("диапазон от -2^(byte*n) до 2^(byte*n) - 1");
        if (number[0] == '-') { minus = true; }
        if (minus) 
        {
            int n = 7;
            int compareVariable = (int)Math.Pow(2, n);
            while (compareVariable < int.Parse(number[1..number.Length]))
            {
                compareVariable = (int)Math.Pow(2, n);
                n += 8;
            }
            if (number[1..number.Length] == Convert.ToString(compareVariable)) 
            {
                string result = "1";
                for (int i = 0; i <= n; i++)
                {
                    result += "0";
                }
                Console.WriteLine($"{number} является границей");
                return result;
            }
        }
        number = ConvertInBackCode(number, systemNumeration);
        if (minus) { Console.WriteLine($"Прибвляем к {number} единицу"); number = calculator.Add(number, "1", "2", "2"); }
        return number;
    }
}
public class otherForStraightCodeNumber
{
    public static string GoToBite(string number)
    {
        while (number.Length % 8 != 0)
        {
            number = "0" + number;
        }
        return number;
    }
    public static string AddTheMinus (string number, bool minus)
    {
        if (minus) {  return "1" + number[1..number.Length]; }
        return "0" + number[1..number.Length];
    }
}

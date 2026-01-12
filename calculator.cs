public class calculator
{
    public static char[] alp = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };
    public static string Add(string firstNum, string secondNum, string firstSysNumeration, string secondSysNumeration) // метод а не def для сложения двух чисел
    {
        Console.WriteLine("Если одно из числел равняется нулю, то курто, можем ничего не делать и вывестти результат");
        if (firstNum == "0") { return secondNum; }
        if (secondNum == "0") { return firstNum; }
        Console.WriteLine("Супер, такого числа нет, идем дальше\n Чтобы легче было складывать пусть первое число будет больше второго");
        (firstNum, secondNum, firstSysNumeration, secondSysNumeration) = other.CompareSysNumeration(firstNum, secondNum, firstSysNumeration, secondSysNumeration);
        Console.WriteLine($"Получаем, что первое число равно {firstNum} , а второе {secondNum} они оба в системе счисления {firstSysNumeration}");
        int firstLenght = firstNum.Length - 1;
        int secondLenght = secondNum.Length - 1;
        string result = null;
        int time = 0;
        Console.WriteLine($"Сложение начинается с концов чисел\n Сложение работает так, что есть некий предел как система счисления {firstSysNumeration}\n Который нельзя привысить, если сумма двух цифр под одинаковыми разрядами дает результат больше\n Или равный системе счисления {firstSysNumeration}\n То цифра следующего разряда становится на единицу больше");
        while (firstLenght >= 0)
        {
            if (secondLenght >= 0)
            {
                result = Convert.ToString(alp[(Array.IndexOf(alp,firstNum[firstLenght]) + Array.IndexOf(alp, secondNum[secondLenght]) + time) % int.Parse(firstSysNumeration)]) + result;
                Console.WriteLine($"Сложение цифр одинаковых разрядов дает результат - {Array.IndexOf(alp,firstNum[firstLenght]) + Array.IndexOf(alp, secondNum[secondLenght])}");
                if (Array.IndexOf(alp, firstNum[firstLenght]) + Array.IndexOf(alp, secondNum[secondLenght]) + time >= int.Parse(firstSysNumeration))
                {
                    Console.WriteLine($"Так как сложение цифр одинаковых разрядов дает результат - {Array.IndexOf(alp, firstNum[firstLenght]) + Array.IndexOf(alp, secondNum[secondLenght])}, а это не меньше системы счисления - {firstSysNumeration} \n Мы запоминаем, что следующий разряд увеличен на единицу, а нынешний разряд получается\n С помощью вычитаня системы счисления - {firstSysNumeration} из суммы разрядов - {Array.IndexOf(alp, firstNum[firstLenght]) + Array.IndexOf(alp, secondNum[secondLenght])}\n То есть ответ - {(Array.IndexOf(alp, firstNum[firstLenght]) + Array.IndexOf(alp, secondNum[secondLenght]) + time) % int.Parse(firstSysNumeration)}\n Промежуточный итог - {result}");
                    time = 1;
                }
                else
                {
                    Console.WriteLine($"Так как сложение цифр одинаковых разрядов дает результат - {Array.IndexOf(alp, firstNum[firstLenght]) + Array.IndexOf(alp, secondNum[secondLenght])}, а это меньше системы счисления - {firstSysNumeration} \n Мы получаем, что нынешний разряд равен сумме индексов - {Convert.ToString(alp[(Array.IndexOf(alp, firstNum[firstLenght]) + Array.IndexOf(alp, secondNum[secondLenght]))])}\n Промежуточный итог - {result}");
                    time = 0;
                }
            }
            if (secondLenght == 0 && firstLenght !=0)
            {
                Console.WriteLine("Так как у нас разряды перешли на тот момент, что второе число не имеет таких разрядов\n Мы смотрим на повышение цифр следующих разрядов");
            }
            bool supportTime = false;
            if (time==1)
            {
                Console.WriteLine("Так как у нас есть повышение разряда, мы сравниваем цифру с повышением на единицу и основание системы счисления");
                supportTime = true;
            }
            if (secondLenght < 0) 
            { 
                if (Array.IndexOf(alp, firstNum[firstLenght]) + time >= int.Parse(firstSysNumeration) )
                {
                    Console.WriteLine($"Цифра с повышением на единицу - {Convert.ToString(Array.IndexOf(alp, firstNum[firstLenght]) + time)} оказалась больше основания системы счисления - {firstSysNumeration},\n Поэтому мы запоминаем, что цифра следующего разряда будет больше на единицу ");
                    result = Convert.ToString(alp[(Array.IndexOf(alp, firstNum[firstLenght]) + time) % int.Parse(firstSysNumeration)]) + result;  
                    time = 1;
                }
                else
                {
                    if (supportTime)
                    {
                        Console.WriteLine($"Цифра с повышением на единицу - {Convert.ToString(Array.IndexOf(alp, firstNum[firstLenght]) + time)} оказалась меньше основания системы счисления - {firstSysNumeration},\n Поэтому мы запоминаем, что цифра следующего разряда остается прежней\n Промежуточный итог - {result}");
                    }
                    else 
                    {
                        Console.WriteLine($"Переписываем цифру {Convert.ToString(alp[Array.IndexOf(alp, firstNum[firstLenght])])}\n Промежуточный итог - {"1" + result}");
                    }
                    result = Convert.ToString(alp[Array.IndexOf(alp, firstNum[firstLenght]) + time]) + result;
                    time = 0;
                }
            }
            firstLenght--;
            secondLenght--;
        }
        if (time > 0) 
        {
            Console.WriteLine("Так как разряды закончились, а повышение осталось\n Мы дописываем единицу спереди");
            result = Convert.ToString(alp[time]) + result;
        }
        return result; 
    }
    public static string Subtraction(string firstNum, string secondNum, string firstSysNumeration, string secondSysNumeration)
    {
        string timeFirstNum = firstNum;
        Console.WriteLine("Если одно из числел равняется нулю, то курто, можем ничего не делать и вывестти результат\n Только обратим, где нужно или не нужно ставить минус");
        if (firstNum == "0") { firstSysNumeration = secondSysNumeration; return "-" + secondNum; }
        if (secondNum == "0") { secondSysNumeration = firstSysNumeration; return firstNum; }
        Console.WriteLine($"Супер, оба числа не равны нулю!\n Первое число - {firstNum} (система {firstSysNumeration})\n Второе число - {secondNum} (система {secondSysNumeration})");
        Console.WriteLine("Приводим числа к одной системе счисления для удобства вычитания");
        (firstNum, secondNum, firstSysNumeration, secondSysNumeration) = other.CompareSysNumeration(firstNum, secondNum, firstSysNumeration, secondSysNumeration);
        Console.WriteLine($"После приведения:\n Первое число - {firstNum} (система {firstSysNumeration})\n Второе число - {secondNum} (система {firstSysNumeration})");
        bool time = true;
        if (timeFirstNum != firstNum)
        {
            time = false;
            Console.WriteLine($"Мы поменяли числа местами, поэтому в результате будет минус! Так как первое число меньше второго");
        }
        string result = "";
        int firstLenght = firstNum.Length - 1;
        int secondLenght = secondNum.Length - 1;
        char timeSpace;
        int supportVariable = 0;
        int supportLenght = firstLenght;
        Console.WriteLine($"Начинаем вычитание разрядов (справа налево):\n Длина первого числа - {firstNum.Length} цифр\n Длина второго числа - {secondNum.Length} цифр\n Основание системы - {firstSysNumeration}");
        Console.WriteLine("Если цифра первого числа меньше цифры второго, занимаем 1 из старшего разряда");
        while (firstLenght >= 0)
        {
            if (secondLenght >= 0)
            {
                Console.WriteLine($"Сравниваем цифры: первая - {firstNum[firstLenght]}, вторая - {secondNum[secondLenght]}");
                if (secondLenght != secondNum.Length-1) { Console.WriteLine($"Заем с прошлого шага - {supportVariable}"); }
                if ((Array.IndexOf(alp, firstNum[firstLenght]) - supportVariable) >= Array.IndexOf(alp, secondNum[secondLenght]))
                {
                    Console.WriteLine($"Первая цифра (с учетом заема) ,больше или равна второй, вычитаем просто");
                    timeSpace = Convert.ToChar(alp[Array.IndexOf(alp, firstNum[firstLenght]) - Array.IndexOf(alp, secondNum[secondLenght]) - supportVariable]);
                    result = Convert.ToString(timeSpace) + result;
                    supportVariable = 0;
                    Console.WriteLine($"Результат - {timeSpace}");
                }
                else
                {
                    Console.WriteLine($"Первая цифра (с учетом заема) меньше второй, нужно занять из старшего разряда");
                    timeSpace = Convert.ToChar(alp[int.Parse(firstSysNumeration) + Array.IndexOf(alp, firstNum[firstLenght]) - Array.IndexOf(alp, secondNum[secondLenght]) - supportVariable]);
                    result = Convert.ToString(timeSpace) + result;
                    supportVariable = 1;
                    Console.WriteLine($"Результат - {timeSpace}, запоминаем заем 1 для следующего разряда");
                }
                secondLenght--;
                Console.WriteLine($"Промежуточный результат: {result}");
            }
            else
            {
                Console.WriteLine("У второго числа закончились разряды, работаем только с первым числом");
                try
                {
                    if (firstLenght >= supportLenght) { supportVariable = 1; Console.WriteLine("Нужно вернуть ранее занятый заем"); }
                    timeSpace = Convert.ToChar(alp[Array.IndexOf(alp, (firstNum[firstLenght])) - supportVariable]);
                    result = Convert.ToString(timeSpace) + result;
                    Console.WriteLine($"Просто берем цифру - {firstNum[firstLenght]} (с учетом заема - {supportVariable})");
                    Console.WriteLine($"Промежуточный результат: {result}");
                    supportVariable = 0;
                }
                catch
                {
                    Console.WriteLine("Цифра на этом разряде стала отрицательной, значит нужно занять у более старшего разряда");
                    supportLenght = firstLenght;
                    Console.WriteLine($"Ищем ненулевой разряд, начиная с позиции {supportLenght}");

                    while (firstNum[supportLenght] == '0')
                    {
                        supportLenght--;
                        Console.WriteLine($"Цифра под индексом {firstNum.Length - 1 - supportLenght} тоже ноль, идем дальше");
                    }
                    Console.WriteLine($"Ненулевой разряд на индексе {firstNum.Length - 1 - supportLenght}");
                    string supportList = "";
                    Console.WriteLine($"Заменяем все пройденные нули на - {firstSysNumeration}");
                    for (int fastTimeLenght = supportLenght; fastTimeLenght < firstLenght; fastTimeLenght++)
                    {
                        supportList = Convert.ToString(alp[int.Parse(firstSysNumeration)]) + supportList;
                    }
                    firstNum = firstNum[0..(supportLenght + 1)] + supportList;
                    firstLenght++;
                    supportVariable = 0;
                }
            }
            firstLenght--;
        }
        if (!time) 
        {
            Console.WriteLine("Так как числа менялись местами, ставим минус перед результатом");
            Console.WriteLine($"Убираем ведущие нули из {result}"); 
            return result = "-" + other.WorkWithLeadingZero(result); 
        }
        else 
        { 
            Console.WriteLine($"Числа не менялись, просто убираем ведущие нули из {result}");
            return other.WorkWithLeadingZero(result);
        }
    }
    public static string Multiplicator(string firstNum, string secondNum, string firstSysNumeration, string secondSysNumeration)
    {
        if (secondNum == "0" || firstNum == "0") { Console.WriteLine("Одно из чисел равно нулю, результат умножения ноль"); return "0"; }
        Console.WriteLine($"Супер, оба числа не равны нулю!\n Первое число - {firstNum} (система {firstSysNumeration})\n Второе число - {secondNum} (система {secondSysNumeration})");
        Console.WriteLine("Приводим числа к одной системе счисления для удобства умножения и переставляем числа так, чтобы мы умножали на наименьшее число ");
        (firstNum, secondNum, firstSysNumeration, secondSysNumeration) = other.CompareSysNumeration(firstNum, secondNum, firstSysNumeration, secondSysNumeration);
        Console.WriteLine($"После приведения:\n Первое число - {firstNum} (система {firstSysNumeration})\n Второе число - {secondNum} (система {firstSysNumeration})");
        int firstLength = firstNum.Length-1;
        int secondLength = secondNum.Length-1;
        List<string> arrayTerm = [];
        Console.WriteLine($"Начинаем умножение в столбик, все как обычно");
        Console.WriteLine("Будем умножать каждую цифру второго числа на все цифры первого");
        int supportVariable = 0;
        while (secondLength >= 0)
        {
            string partResult = null;
            Console.WriteLine($"Умножаем на цифру второго числа - {secondNum[secondLength]}");
            Console.WriteLine($"Эта цифра находится на позиции {secondNum.Length - secondLength - 1}");
            while (firstLength >= 0)
            {
                int timeIndexForFirstNum = firstLength;
                int timeIndexForSecondNum = secondLength;
                Console.WriteLine($"Берем цифру {firstNum[timeIndexForFirstNum]} из первого числа");
                Console.WriteLine($"Умножаем на цифру {secondNum[timeIndexForSecondNum]} из второго числа");
                partResult = Convert.ToString(alp[(Array.IndexOf(alp, firstNum[timeIndexForFirstNum]) * Array.IndexOf(alp, secondNum[timeIndexForSecondNum]) + supportVariable) % int.Parse(firstSysNumeration)]) + partResult;
                supportVariable = (Array.IndexOf(alp, firstNum[timeIndexForFirstNum]) * Array.IndexOf(alp, secondNum[timeIndexForSecondNum]) + supportVariable) / int.Parse(firstSysNumeration);
                Console.WriteLine($"Получили цифру - {partResult[0]}");
                Console.WriteLine($"Новый перенос - {supportVariable}");
                Console.WriteLine($"Промежуточный результат - {partResult}");
                firstLength--;
            }
            secondLength--;
            if (supportVariable > 0) 
            {
                Console.WriteLine($"После умножения всех цифр остался перенос - {supportVariable}");
                Console.WriteLine($"Добавляем цифру {alp[supportVariable]} в начало");
                partResult = Convert.ToString(alp[supportVariable]) + partResult; supportVariable = 0;
                Console.WriteLine($"Результат после добавления переноса - {partResult}");
            }
            Console.WriteLine($"Добавляем частичное произведение в список {partResult}");
            arrayTerm.Add(partResult);
            Console.WriteLine($"Всего частичных произведений: {arrayTerm.Count}");
            firstLength = firstNum.Length - 1;
        }
        if (arrayTerm.Count > 1)
        {
            Console.WriteLine($"Получили {arrayTerm.Count} частичных произведения:");
            Console.WriteLine("Теперь складываем все частичные произведения:");
            Console.WriteLine("Каждое следующее произведение сдвигается на одну позицию влево");
        }
        string timeVariableFinish = arrayTerm[0];
        int theLengthArray = arrayTerm.Count-1;
        Console.WriteLine($"Начинаем с первого произведения - {timeVariableFinish}");
        while (theLengthArray  > 0)
        {
            string timePartForToWork = other.WorkWithZeroForMultiplicator(arrayTerm[theLengthArray], theLengthArray);
            Console.WriteLine($"Складываем с {timeVariableFinish}");
            timeVariableFinish = Add(timePartForToWork, timeVariableFinish, firstSysNumeration, firstSysNumeration);
            Console.WriteLine($"Получили - {timeVariableFinish}");
            theLengthArray--;
        }
        return timeVariableFinish;
    }
}
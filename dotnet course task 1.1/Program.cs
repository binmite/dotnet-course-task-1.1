namespace dotnet_course_task_1._1
{
    internal class Program
    {
        private static readonly List<string> _operations = ["+", "-", "*", "/"];
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Введите первое число: ");
                double frst = InputNumber();

                Console.WriteLine("Выберите операцию которую хотите выполнить:");
                Console.WriteLine("+, -, *, /");

                string op = GetOperation();

                Console.WriteLine("Введите второе число: ");
                double scnd = InputNumber();

                double result = 0;

                switch (op)
                {
                    case "+":
                        result = frst + scnd;
                        break;
                    case "-":
                        result = frst - scnd;
                        break;
                    case "*":
                        result = frst * scnd;
                        break;
                    case "/":
                        if (scnd == 0)
                        {
                            Console.WriteLine("Ошибка: деление на ноль невозможно.");
                            continue;
                        }

                        result = frst / scnd;
                        break;
                }

                Console.WriteLine($"{frst} {op} {scnd} = {result}");

                if (CheckExit())
                {
                    return;
                }
            }
        }

        private static string GetOperation()
        {
            while (true)
            {
                string op = Console.ReadLine();

                if (_operations.Contains(op))
                {
                    return op;
                }

                Console.WriteLine("Введите корректную операцию");
            }
        }

        private static double InputNumber()
        {
            double number;

            while (!double.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Ошибка: введите корректное число: ");
            }

            return number;
        }

        private static bool CheckExit()
        {
            Console.WriteLine("Для выхода из программы введите 0, для продолжения введите любой другой символ");

            var symbol = Console.ReadLine();

            if (symbol == "0")
            {
                return true;
            }

            return false;
        }
    }
}

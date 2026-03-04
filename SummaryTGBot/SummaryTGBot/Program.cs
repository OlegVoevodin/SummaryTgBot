namespace SummaryTGBot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string StartCommand = "/start";
            const string HelpCommand = "/help";
            const string InfoCommand = "/info";
            const string EchoCommand = "/echo";
            const string ExitCommand = "/exit";
            const string HelpMessage = "Перешлите любой пост, наберите /Set Time и установите период времени за который создавать саммари " +
                "\nнаберите /Set Like и установите тип постов, который вы хотите получить." +
                "\nТипы могут быть: " +
                "\n1. Минимальное колличество реакций. " +
                "\n2. Максимальное колличество реакций. " +
                "\n3. Оба варианта. Если вы наберете. " +
                "\n/Now, то бот пришлет все саммари и посты сразу же.";
            const string InfoMessage = "Версия программы: 01 от 2026.02.26";
            string userAnswer = "";
            string userName = "";

            while (userAnswer != ExitCommand)
            {
                Console.WriteLine("\nЗдравствуйте.\nЭто бот предназначен для краткого изложения постов в выбранных вами каналах.\nДоступны следующие комманды:");
                Console.WriteLine($"{StartCommand} - начало работы \n{HelpCommand} - показать помощь \n{InfoCommand} - показать версию и дату создания бота \n{ExitCommand} - выход из меню");
                Console.WriteLine("Пожалуйста введите команду\n");
                userAnswer = Console.ReadLine();
                switch (userAnswer)
                {
                    case StartCommand:
                        Console.WriteLine("Пожалуйста, введите ваше имя");
                        userName = Console.ReadLine();
                        if (!String.IsNullOrEmpty(userName))
                        {
                            while (userAnswer != ExitCommand)
                            {
                                Console.WriteLine($"\nЗдравствуйте, {userName}.\nЭто бот предназначен для краткого изложения постов в выбранных вами каналах.\nДоступны следующие комманды:");
                                Console.WriteLine($"{StartCommand} - начало работы \n{HelpCommand} - показать помощь" +
                                    $" \n{InfoCommand} - показать версию и дату создания бота" +
                                    $"\n{EchoCommand} - введите комманду с аргументом" +
                                    $" \n{ExitCommand} - выход из меню");
                                Console.WriteLine("Пожалуйста введите команду\n");
                                userAnswer = Console.ReadLine();
                                switch (userAnswer)
                                {
                                    case HelpCommand:
                                        Console.WriteLine($"{userName}, {HelpMessage}");
                                        break;
                                    case InfoCommand:
                                        Console.WriteLine($"{userName}, {InfoMessage}");
                                        break;
                                    default:
                                        break;
                                }
                                string[] echoAnswer = userAnswer.Split(' ');
                                for (int i = 1; i < echoAnswer.Length; i++)
                                {
                                    Console.Write($"{echoAnswer[i]} ");
                                }
                                Console.WriteLine(" ");

                            }
                        }
                        break;
                    case HelpCommand:
                        Console.WriteLine($"{HelpMessage}");
                        break;
                    case InfoCommand:
                        Console.WriteLine($"{InfoMessage}");
                        break;

                    default:
                        break;

                }

            }
        }
    }
}

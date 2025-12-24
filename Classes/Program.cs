using System;
using System.Collections;
using System.Collections.Generic;
using Classes;

public enum ToDoItemState
{
    Active,
    Completed
}

class Program
{

    private static List<ToDoItem> Tasks = new List<ToDoItem>();
    private static int TasksLimit;
    private static int TaskLenght;
    private static ToDoUser CurrentUser;

    static void Main()
    {
        try
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Message();

            Console.Write("Введите максимально допустимое количество задач (от 1 до 100): ");
            TasksLimit = ParseAndValidateInt(Input(), 1, 100);

            Console.Write("Введите максимально допустимую длину задачи (от 1 до 100): ");
            TaskLenght = ParseAndValidateInt(Input(), 1, 100);

            while (true)
            {
                string command = Input();

                if (command.StartsWith("/"))
                {
                    Commands(command.Trim());

                    if (command.ToLower() == "/exit") break;
                }
                else
                {
                    Console.WriteLine("Неверная команда.");
                }
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (TaskCountLimitException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (TaskLengthLimitException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (DuplicateTaskException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла непредвиденная ошибка:\nТип: {ex.GetType().Name}\nСообщение: {ex.Message}\nStackTrace: {ex.StackTrace}");
        }
    }

    private static void Message()
    {
        Console.WriteLine("Добро пожаловать!");
        Console.WriteLine("Доступные команды:");
        Console.WriteLine("/start - Начало взаимодействия");
        Console.WriteLine("/help - Справочная информация");
        Console.WriteLine("/info - Информация о программе");
        Console.WriteLine("/addtask - Добавить задачу в список");
        Console.WriteLine("/showtasks - Показать активные задачи в списке");
        Console.WriteLine("/showalltasks - Показать все задачи в списке");
        Console.WriteLine("/completetask - Закончить выполнение задачи");
        Console.WriteLine("/removetask - Удалить задачу из списка по её номеру");
        Console.WriteLine("/exit - Завершение работы");
    }

    private static string Input()
    {
        return Console.ReadLine()?.Trim();
    }

    private static void Commands(string command)
    {
        switch (command.ToLower())
        {
            case "/start":
                Start();
                break;
            case "/help":
                Help();
                break;
            case "/info":
                Info();
                break;
            case "/addtask":
                AddTask();
                break;
            case "/showtasks":
                ShowActiveTasks();
                break;
            case "/showalltasks":
                ShowAllTasks();
                break;
            case "/completetask":
                CompleteTask();
                break;
            case "/removetask":
                RemoveTask();
                break;
            case "/exit":
                Exit();
                break;
            default:
                Console.WriteLine("Неверная команда.");
                break;
        }
    }

    private static void Start()
    {
        Console.Write("Введите ваше имя: ");
        string username = Input();

        CurrentUser = new ToDoUser(username);
        Console.WriteLine($"Вы зарегистрированы как {CurrentUser.TelegramUserName}, ID пользователя: {CurrentUser.UserId}");
    }

    private static void Help()
    {
        Console.WriteLine("Для начала работы используйте команду '/start'.");
        Console.WriteLine("Команда '/echo' покажет то, что вы напишете.");
        Console.WriteLine("Команда '/info', покажет версию программы.");
        Console.WriteLine("Команда '/addtask' позволит добавить задачу в список.");
        Console.WriteLine("Команда '/showtasks' покажет ваши активные задачи.");
        Console.WriteLine("Команда '/showalltasks' покажет все задачи.");
        Console.WriteLine("Команда '/completetask' помечает задачу выполненной.");
        Console.WriteLine("Команда '/removetask' удалит задачу по её номеру в списке.");
        Console.WriteLine("Команда '/exit' завершит работу программы.");
    }

    private static void Info()
    {
        Console.WriteLine("Версия программы: v1.0");
        Console.WriteLine("Дата создания: ноябрь 2023 г.");
    }

    private static void AddTask()
    {
        if (Tasks.Count >= TasksLimit)
        {
            throw new TaskCountLimitException(TasksLimit);
        }

        Console.Write("Введите описание задачи: ");
        string taskDescription = Input();
        ValidateString(taskDescription);

        if (taskDescription.Length > TaskLenght)
        {
            throw new TaskLengthLimitException(taskDescription.Length, TaskLenght);
        }

        foreach (var item in Tasks)
        {
            if (item.Name.Equals(taskDescription, StringComparison.OrdinalIgnoreCase))
            {
                throw new DuplicateTaskException(taskDescription);
            }
        }

        var todoItem = new ToDoItem(CurrentUser, taskDescription);
        Tasks.Add(todoItem);
        Console.WriteLine("Задача успешно добавлена.");
    }

    private static void ShowActiveTasks()
    {
        var activeTasks = Tasks.FindAll(t => t.State == ToDoItemState.Active);

        if (activeTasks.Count > 0)
        {
            foreach (var task in activeTasks)
            {
                Console.WriteLine($"{task.Name} - {task.CreatedAt:dd.MM.yyyy HH:mm:ss} - {task.Id}");
            }
        }
        else
        {
            Console.WriteLine("Активных задач нет.");
        }
    }

    private static void ShowAllTasks()
    {
        if (Tasks.Count > 0)
        {
            foreach (var task in Tasks)
            {
                Console.WriteLine($"({task.State}) {task.Name} - {task.CreatedAt:dd.MM.yyyy HH:mm:ss} - {task.Id}");
            }
        }
        else
        {
            Console.WriteLine("Задачи отсутствуют.");
        }
    }

    private static void CompleteTask()
    {
        Console.Write("Введите ID задачи для завершения: ");
        string inputId = Input();
        Guid guidInput;

        if (Guid.TryParse(inputId, out guidInput))
        {
            var task = Tasks.Find(t => t.Id == guidInput);

            if (task != null)
            {
                task.Complete();
                Console.WriteLine("Задача выполнена.");
            }
            else
            {
                Console.WriteLine("Задача с указанным ID не найдена.");
            }
        }
        else
        {
            Console.WriteLine("Неправильный формат ID.");
        }
    }

    private static void RemoveTask()
    {
        if (Tasks.Count == 0)
        {
            Console.WriteLine("Нет задач для удаления.");
            return;
        }

        ShowAllTasks();
        Console.Write("Введите ID задачи для удаления: ");
        string inputId = Input();
        Guid guidInput;

        if (Guid.TryParse(inputId, out guidInput))
        {
            var task = Tasks.Find(t => t.Id == guidInput);

            if (task != null)
            {
                Tasks.Remove(task);
                Console.WriteLine("Задача успешно удалена.");
            }
            else
            {
                Console.WriteLine("Задача с указанным ID не найдена.");
            }
        }
        else
        {
            Console.WriteLine("Неправильный формат ID.");
        }
    }

    private static void Exit()
    {
    }



    public class TaskCountLimitException : Exception
    {
        public TaskCountLimitException(int taskCountLimit) :
            base($"Превышено максимальное количество задач равное {taskCountLimit}")
        { }
    }

    public class TaskLengthLimitException : Exception
    {
        public TaskLengthLimitException(int taskLength, int taskLengthLimit) :
            base($"Длина задачи '{taskLength}' превышает максимально допустимое значение {taskLengthLimit}")
        { }
    }

    public class DuplicateTaskException : Exception
    {
        public DuplicateTaskException(string task) :
            base($"Задача '{task}' уже существует.")
        { }
    }



    private static int ParseAndValidateInt(string? str, int min, int max)
    {
        if (!int.TryParse(str, out var value))
        {
            throw new ArgumentException("Некорректное число");
        }

        if (value < min || value > max)
        {
            throw new ArgumentException($"Число должно находиться в пределах от {min} до {max}");
        }

        return value;
    }

    private static void ValidateString(string? str)
    {
        if (string.IsNullOrWhiteSpace(str))
        {
            throw new ArgumentException("Строка не должна быть пустой или содержать только пробелы");
        }
    }

}
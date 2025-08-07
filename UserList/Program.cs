using System.Text.Json;

namespace UserList;

class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Age { get; set; }
}

class Program
{
    static string filePath = "UserList.json";

    static void Main()
    {
        List<Person> people = LoadData();

        while (true)
        {
            Console.WriteLine("\n--- МЕНЮ ---");
            Console.WriteLine("1. Показать всех людей");
            Console.WriteLine("2. Добавить человека");
            Console.WriteLine("3. Удалить человека");
            Console.WriteLine("4. Выход");
            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowPeople(people);
                    break;
                case "2":
                    AddPerson(people);
                    break;
                case "3":
                    DeletePerson(people);
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }
    
    static List<Person> LoadData()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Person>>(json) ?? new List<Person>();
        }
        return new List<Person>();
    }
    
    static void SaveData(List<Person> people)
    {
        string json = JsonSerializer.Serialize(people, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }
    
    static void AddPerson(List<Person> people)
    {
        Console.Write("Введите имя: ");
        string name = Console.ReadLine();

        Console.Write("Введите возраст: ");
        if (!int.TryParse(Console.ReadLine(), out int age))
        {
            Console.WriteLine("Возраст должен быть числом!");
            return;
        }

        int newId = (people.Count > 0) ? people[^1].Id + 1 : 1;
        people.Add(new Person { Id = newId, Name = name, Age = age });
        SaveData(people);

        Console.WriteLine("Человек добавлен!");
    }
    
    static void DeletePerson(List<Person> people)
    {
        Console.Write("Введите ID человека для удаления: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID должен быть числом!");
            return;
        }

        Person person = people.Find(p => p.Id == id);
        if (person != null)
        {
            people.Remove(person);
            SaveData(people);
            Console.WriteLine("Человек удалён!");
        }
        else
        {
            Console.WriteLine("Человек с таким ID не найден!");
        }
    }
    
    static void ShowPeople(List<Person> people)
    {
        if (people.Count == 0)
        {
            Console.WriteLine("Список пуст.");
        }
        else
        {
            foreach (var p in people)
            {
                Console.WriteLine($"ID: {p.Id} | Имя: {p.Name} | Возраст: {p.Age}");
            }
        }
    }
}

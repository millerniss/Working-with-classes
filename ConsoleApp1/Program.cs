using System;

namespace DatabaseProcessing
{
    // Базовый класс, содержащий общую функциональность для всех БД
    abstract class Database
    {
        // Общее свойство - статус подключения
        public bool IsConnected { get; protected set; }

        // Общий метод для подключения (виртуальный, может быть переопределён)
        public virtual void Connect()
        {
            Console.WriteLine("Базовое подключение к БД...");
            IsConnected = true;
        }

        // Общий метод для отключения
        public virtual void Disconnect()
        {
            Console.WriteLine("Базовое отключение от БД...");
            IsConnected = false;
        }

        // Абстрактный метод для выполнения запроса (должен быть реализован в производных)
        public abstract void ExecuteQuery(string query);

        // Конструктор базового класса (по умолчанию)
        public Database()
        {
            Console.WriteLine("Вызван конструктор базового класса Database");
            IsConnected = false;
        }
    }

    // Производный класс для работы с SQL-базой данных (например, MS SQL, PostgreSQL)
    class SqlDatabase : Database
    {
        private string _connectionString;

        // Собственный конструктор, не зависящий от базового (базовый вызывается неявно)
        public SqlDatabase(string connectionString)
        {
            Console.WriteLine("Вызван конструктор SqlDatabase с параметром connectionString");
            _connectionString = connectionString;
        }

        // Переопределение методов
        public override void Connect()
        {
            Console.WriteLine($"Подключение к SQL БД по строке: {_connectionString}");
            base.Connect(); // вызов базового метода для установки IsConnected и вывода сообщения
        }

        public override void ExecuteQuery(string query)
        {
            if (!IsConnected)
            {
                Console.WriteLine("Ошибка: сначала подключитесь к БД!");
                return;
            }
            Console.WriteLine($"Выполнение SQL-запроса: {query}");
            // Симуляция выполнения
        }
    }

    // Производный класс для работы с NoSQL-базой данных (например, MongoDB)
    class NoSqlDatabase : Database
    {
        private string _connectionString;
        private string _collectionName;

        // Собственный конструктор с двумя параметрами
        public NoSqlDatabase(string connectionString, string collectionName)
        {
            Console.WriteLine("Вызван конструктор NoSqlDatabase с параметрами");
            _connectionString = connectionString;
            _collectionName = collectionName;
        }

        public override void Connect()
        {
            Console.WriteLine($"Подключение к NoSQL БД по строке: {_connectionString}, коллекция: {_collectionName}");
            base.Connect();
        }

        public override void ExecuteQuery(string query)
        {
            if (!IsConnected)
            {
                Console.WriteLine("Ошибка: сначала подключитесь к БД!");
                return;
            }
            Console.WriteLine($"Выполнение NoSQL-запроса: {query}");
            // Симуляция
        }

        // Дополнительный метод, специфичный для NoSQL
        public void CreateCollection(string name)
        {
            Console.WriteLine($"Создание новой коллекции: {name}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Демонстрация работы классов для обработки БД\n");

            // Создаём объект SQL-базы
            Console.WriteLine("--- Работа с SQL базой ---");
            SqlDatabase sqlDb = new SqlDatabase("Server=myServer;Database=myDB;User Id=myUser;Password=myPass;");
            sqlDb.Connect();          // подключение
            sqlDb.ExecuteQuery("SELECT * FROM Users"); // запрос
            sqlDb.Disconnect();       // отключение

            Console.WriteLine("\n--- Работа с NoSQL базой ---");
            // Создаём объект NoSQL-базы
            NoSqlDatabase noSqlDb = new NoSqlDatabase("mongodb://localhost:27017", "myCollection");
            noSqlDb.Connect();
            noSqlDb.ExecuteQuery("{ name: 'John' }");
            noSqlDb.CreateCollection("newCollection"); // специфичный метод
            noSqlDb.Disconnect();

            Console.WriteLine("\n--- Демонстрация полиморфизма: работа через базовый класс ---");
            // Массив базового типа, содержащий объекты производных классов
            Database[] databases = {
                new SqlDatabase("Server=test;Database=testDB;..."),
                new NoSqlDatabase("mongodb://test", "testCollection")
            };

            foreach (var db in databases)
            {
                db.Connect();
                db.ExecuteQuery("SAMPLE QUERY");
                db.Disconnect();
                Console.WriteLine();
            }

            Console.WriteLine("Программа завершена.");
        }
    }
}
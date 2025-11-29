using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace labr7_
{
    public partial class Form1 : Form
    {
        private readonly StringBuilder log = new StringBuilder();

        public Form1()
        {
            InitializeComponent();

            // Підписую обробники подій (якщо не призначив їх у дизайнері)
            buttonStart.Click += buttonStart_Click;
            buttonClose.Click += buttonClose_Click;
        }

        private void buttonStart_Click(object? sender, EventArgs e)
        {
            log.Clear();
            textBoxLog.Clear();

            log.AppendLine("Демонстраційна програма (додаткове завдання):");
            log.AppendLine("Кіберспортивна команда NAVI CS2 – приклад реалізації принципів ООП у C#.");
            log.AppendLine(new string('-', 70));

            // 1. Створюю тренера та менеджера NaVi
            Coach coach = new Coach("Andrey \"B1ad3\" Gorodenskiy", 37, 10);
            Manager manager = new Manager("Yevhen Zolotarov", 36, 100000m);

            // 2. Створюю гравців NaVi CS2 (нікнейми + позиції)
            Player p1 = new Player("Oleksandr \"s1mple\" Kostyliev", 27, "AWPer", 3000);
            Player p2 = new Player("Valerii \"b1t\" Vakhovskyi", 21, "Rifler", 2600);
            Player p3 = new Player("Aleksi \"Aleksib\" Virolainen", 27, "In-game leader", 2550);
            Player p4 = new Player("Justinas \"jL\" Lekavicius", 24, "Entry", 2500);
            Player p5 = new Player("Ihor \"w0nderful\" Zhdanov", 19, "Rifler", 2450);

            // 3. Формую команду
            Team team = new Team("NAVI CS2", coach, manager);
            team.AddPlayer(p1);
            team.AddPlayer(p2);
            team.AddPlayer(p3);
            team.AddPlayer(p4);
            team.AddPlayer(p5);

            // 4. Виводжу інформацію про команду
            team.ShowTeamInfo(log);

            // 5. Поліморфізм через базовий клас Person
            log.AppendLine("Поліморфізм: опис ролей через базовий тип Person:");
            List<Person> staff = new List<Person> { coach, manager, p1, p2, p3, p4, p5 };
            foreach (Person person in staff)
            {
                person.DescribeRole(log);
            }
            log.AppendLine();

            // 6. Тренування (інтерфейс ITrainable)
            team.RunTraining(log);

            // 7. Матч (інтерфейс IPlayable + робота з бюджетом менеджера)
            team.PlayMatch(log);

            textBoxLog.Text = log.ToString();
        }

        private void buttonClose_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void textBoxLog_TextChanged(object sender, EventArgs e)
        {
            // можна залишити порожнім
        }
    }

    // ====== ДАЛІ – УСІ ДОПОМІЖНІ КЛАСИ ООП ======

    // Інтерфейс для об’єктів, які можуть тренуватися (поліморфізм по інтерфейсу)
    public interface ITrainable
    {
        void Train(StringBuilder log);
    }

    // Інтерфейс для об’єктів, які можуть грати матч
    public interface IPlayable
    {
        void PlayMatch(StringBuilder log);
    }

    // Абстрактний базовий клас – спільна модель для всіх людей в організації (абстракція + успадкування)
    public abstract class Person
    {
        // Інкапсуляція через автовластивості
        public string Name { get; set; }
        public int Age { get; set; }

        protected Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        // Абстрактний метод – кожен нащадок реалізує по-своєму (поліморфізм)
        public abstract void DescribeRole(StringBuilder log);

        public override string ToString()
        {
            return $"{GetType().Name}: {Name}, {Age} років";
        }
    }

    // Клас-нащадок: гравець кіберспортивної команди
    public class Player : Person, ITrainable, IPlayable
    {
        public string Role { get; set; }      // Наприклад: Entry, AWPer, Support, IGL
        public int Rating { get; private set; }

        public Player(string name, int age, string role, int rating)
            : base(name, age)
        {
            Role = role;
            Rating = rating;
        }

        public override void DescribeRole(StringBuilder log)
        {
            log.AppendLine($"{Name} – гравець ({Role}) з рейтингом {Rating}.");
        }

        public void Train(StringBuilder log)
        {
            Rating += 10; // умовно підвищуємо рейтинг після тренування
            log.AppendLine($"{Name} тренується. Новий рейтинг: {Rating}.");
        }

        public void PlayMatch(StringBuilder log)
        {
            log.AppendLine($"{Name} грає матч на позиції {Role}.");
        }
    }

    // Клас-нащадок: тренер
    public class Coach : Person, ITrainable
    {
        public int ExperienceYears { get; set; }

        public Coach(string name, int age, int expYears)
            : base(name, age)
        {
            ExperienceYears = expYears;
        }

        public override void DescribeRole(StringBuilder log)
        {
            log.AppendLine($"{Name} – тренер з досвідом {ExperienceYears} років.");
        }

        public void Train(StringBuilder log)
        {
            log.AppendLine($"{Name} проводить тактичне тренування з командою.");
        }
    }

    // Клас-нащадок: менеджер
    public class Manager : Person
    {
        public decimal Budget { get; private set; }

        public Manager(string name, int age, decimal budget)
            : base(name, age)
        {
            Budget = budget;
        }

        public override void DescribeRole(StringBuilder log)
        {
            log.AppendLine($"{Name} – менеджер команди. Бюджет: {Budget} $.");
        }

        public void SpendMoney(decimal amount, StringBuilder log)
        {
            if (amount <= Budget)
            {
                Budget -= amount;
                log.AppendLine($"{Name} витрачає {amount} $. Залишок бюджету: {Budget} $.");
            }
            else
            {
                log.AppendLine($"{Name} не може витратити {amount} $. Недостатньо бюджету!");
            }
        }
    }

    // Клас Team – агрегує гравців, тренера та менеджера
    public class Team
    {
        public string Name { get; set; }
        public Coach Coach { get; set; }
        public Manager Manager { get; set; }
        public List<Player> Players { get; } = new List<Player>();

        public Team(string name, Coach coach, Manager manager)
        {
            Name = name;
            Coach = coach;
            Manager = manager;
        }

        public void AddPlayer(Player player)
        {
            Players.Add(player);
        }

        // Вивід інформації про команду
        public void ShowTeamInfo(StringBuilder log)
        {
            log.AppendLine($"Команда: {Name}");
            log.AppendLine("- Тренер:");
            Coach.DescribeRole(log);

            log.AppendLine("- Менеджер:");
            Manager.DescribeRole(log);

            log.AppendLine("- Гравці:");
            foreach (var p in Players)
            {
                p.DescribeRole(log);
            }

            log.AppendLine();
        }

        // Тренування команди – демонстрація роботи інтерфейсу ITrainable
        public void RunTraining(StringBuilder log)
        {
            log.AppendLine($"Тренування команди {Name}:");

            List<ITrainable> trainables = new List<ITrainable>();
            trainables.Add(Coach);
            trainables.AddRange(Players);

            foreach (var t in trainables)
            {
                t.Train(log);
            }

            log.AppendLine();
        }

        // Матч команди – демонстрація інтерфейсу IPlayable і взаємодії з Manager
        public void PlayMatch(StringBuilder log)
        {
            log.AppendLine($"Команда {Name} грає матч:");

            foreach (var p in Players)
            {
                p.PlayMatch(log);
            }

            Manager.SpendMoney(500, log);
            log.AppendLine();
        }
    }
}

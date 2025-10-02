using System;
using System.Collections.Generic;

namespace RoguelikeGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();
            game.Start();
        }
    }

    // Класс Оружие
    public class Weapon
    {
        public string Name { get; set; }
        public int Damage { get; set; }
        public int Durability { get; set; }
        public int MaxDurability { get; set; }

        public Weapon(string name, int damage, int durability)
        {
            Name = name;
            Damage = damage;
            Durability = durability;
            MaxDurability = durability;
        }

        public int Attack()
        {
            if (Durability > 0)
            {
                Durability--;
                return Damage;
            }
            return 0; // Оружие сломалось
        }

        public bool IsBroken()
        {
            return Durability <= 0;
        }
    }

    // Класс Аптечка
    public class Aid
    {
        public string Name { get; set; }
        public int HealAmount { get; set; }

        public Aid(string name, int healAmount)
        {
            Name = name;
            HealAmount = healAmount;
        }
    }

    // Базовый класс для всех персонажей
    public abstract class Character
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public Weapon Weapon { get; set; }

        public bool IsAlive => Health > 0;

        protected Character(string name, int health, Weapon weapon)
        {
            Name = name;
            Health = health;
            MaxHealth = health;
            Weapon = weapon;
        }

        public virtual int Attack()
        {
            if (Weapon != null && !Weapon.IsBroken())
            {
                return Weapon.Attack();
            }
            return 1; // Базовый урон без оружия
        }

        public void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health < 0) Health = 0;
        }

        public void Heal(int amount)
        {
            Health += amount;
            if (Health > MaxHealth) Health = MaxHealth;
        }
    }

    // Класс Игрок
    public class Player : Character
    {
        public int Score { get; set; }
        public Aid AidKit { get; set; }

        public Player(string name, int health, Weapon weapon, Aid aidKit)
            : base(name, health, weapon)
        {
            Score = 0;
            AidKit = aidKit;
        }

        public void UseAidKit()
        {
            if (AidKit != null)
            {
                Heal(AidKit.HealAmount);
                AidKit = null; // Аптечка используется один раз
            }
        }

        public bool HasAidKit()
        {
            return AidKit != null;
        }
    }

    // Класс Враг
    public class Enemy : Character
    {
        public Enemy(string name, int health, Weapon weapon)
            : base(name, health, weapon)
        {
        }
    }

    // Главный класс игры
    public class Game
    {
        private Player player;
        private Random random;

        // Списки для рандомизации
        private readonly List<string> enemyNames = new List<string>
        {
            "Варвар", "Гоблин", "Орк", "Скелет", "Зомби",
            "Демон", "Вампир", "Оборотень", "Призрак", "Тролль"
        };

        private readonly List<Weapon> possibleWeapons = new List<Weapon>
        {
            new Weapon("Меч", 15, 20),
            new Weapon("Топор", 20, 15),
            new Weapon("Лук", 12, 25),
            new Weapon("Кинжал", 10, 30),
            new Weapon("Булава", 18, 18),
            new Weapon("Копье", 16, 22)
        };

        private readonly List<Aid> possibleAidKits = new List<Aid>
        {
            new Aid("Маленькая аптечка", 20),
            new Aid("Средняя аптечка", 40),
            new Aid("Большая аптечка", 60),
            new Aid("Эликсир здоровья", 80)
        };

        public Game()
        {
            random = new Random();
        }

        public void Start()
        {
            Console.WriteLine("Добро пожаловать, воин!");
            Console.WriteLine("Назови себя:");
            string playerName = Console.ReadLine();

            InitializePlayer(playerName);
            ShowPlayerInfo();

            // Игровой цикл
            while (player.IsAlive)
            {
                Enemy enemy = GenerateEnemy();
                Console.WriteLine($"\n**{player.Name}** встречает врага **{enemy.Name} ({enemy.Health}hp)**, " +
                                $"у врага на поясе сияет оружие **{enemy.Weapon.Name} ({enemy.Weapon.Damage})**");

                FightEnemy(enemy);

                if (player.IsAlive)
                {
                    Console.WriteLine($"\nВы победили {enemy.Name}! +10 очков");
                    player.Score += 10;
                    Console.WriteLine($"Ваш текущий счет: {player.Score} очков");
                }
            }

            GameOver();
        }

        private void InitializePlayer(string name)
        {
            Weapon playerWeapon = possibleWeapons[random.Next(possibleWeapons.Count)];
            Aid playerAid = possibleAidKits[random.Next(possibleAidKits.Count)];

            player = new Player(name, 100, playerWeapon, playerAid);
        }

        private void ShowPlayerInfo()
        {
            Console.WriteLine($"\nВаше имя **{player.Name}**!");
            Console.WriteLine($"Вам был ниспослан {player.Weapon.Name} ({player.Weapon.Damage} урона, {player.Weapon.Durability} прочности), " +
                            $"а также **{player.AidKit.Name}** ({player.AidKit.HealAmount}hp).");
            Console.WriteLine($"У вас {player.Health}hp.");
        }

        private Enemy GenerateEnemy()
        {
            string enemyName = enemyNames[random.Next(enemyNames.Count)];
            int enemyHealth = random.Next(30, 81);
            Weapon enemyWeapon = possibleWeapons[random.Next(possibleWeapons.Count)];

            return new Enemy(enemyName, enemyHealth, enemyWeapon);
        }

        private void FightEnemy(Enemy enemy)
        {
            while (player.IsAlive && enemy.IsAlive)
            {
                ShowCombatOptions();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": // Атака
                        PlayerAttack(enemy);
                        if (enemy.IsAlive)
                        {
                            EnemyAttack(enemy);
                        }
                        break;

                    case "2": // Пропуск хода
                        Console.WriteLine($"**{player.Name}** пропускает ход");
                        EnemyAttack(enemy);
                        break;

                    case "3": // Использовать аптечку
                        if (player.HasAidKit())
                        {
                            player.UseAidKit();
                            Console.WriteLine($"**{player.Name}** использовал аптечку");
                            Console.WriteLine($"У противника {enemy.Health}hp, у вас {player.Health}hp");
                            EnemyAttack(enemy);
                        }
                        else
                        {
                            Console.WriteLine("У вас нет аптечки!");
                        }
                        break;

                    default:
                        Console.WriteLine("Неверный выбор! Пропускаем ход.");
                        EnemyAttack(enemy);
                        break;
                }
            }
        }

        private void ShowCombatOptions()
        {
            Console.WriteLine("\nЧто вы будете делать?");
            Console.WriteLine("1. Ударить");
            Console.WriteLine("2. Пропустить ход");
            if (player.HasAidKit())
            {
                Console.WriteLine("3. Использовать аптечку");
            }
            Console.Write("> ");
        }

        private void PlayerAttack(Enemy enemy)
        {
            int damage = player.Attack();
            enemy.TakeDamage(damage);
            Console.WriteLine($"**{player.Name}** ударил противника **{enemy.Name}**");

            if (player.Weapon.IsBroken())
            {
                Console.WriteLine($"Ваше оружие {player.Weapon.Name} сломалось!");
            }

            Console.WriteLine($"У противника {enemy.Health}hp, у вас {player.Health}hp");
        }

        private void EnemyAttack(Enemy enemy)
        {
            if (enemy.IsAlive)
            {
                int damage = enemy.Attack();
                player.TakeDamage(damage);
                Console.WriteLine($"Противник **{enemy.Name}** ударил вас!");

                if (enemy.Weapon.IsBroken())
                {
                    Console.WriteLine($"Оружие врага {enemy.Weapon.Name} сломалось!");
                }

                Console.WriteLine($"У противника {enemy.Health}hp, у вас {player.Health}hp");
            }
        }

        private void GameOver()
        {
            Console.WriteLine("\n=== ИГРА ОКОНЧЕНА ===");
            Console.WriteLine($"Ваш итоговый счет: {player.Score} очков");
            Console.WriteLine("Спасибо за игру!");
            Console.ReadKey();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Морской_бой
{
    class Ship
    {
        public string Type;
        public int Length;
        public int StartX;
        public int StartY;
        public bool IsHorizontal;
        public int Hits;
        // Хранение попаданий по клеткам корабля
        private bool[] damagedParts;
        public Ship(string type, int length, int startX, int startY, bool isHorizontal)
        {
            Type = type;
            Length = length;
            StartX = startX;
            StartY = startY;
            IsHorizontal = isHorizontal;
            Hits = 0;
            damagedParts = new bool[length];
        }
        // Проверка, занимает ли корабль клетку
        public bool OccupiesCell(int x, int y, out int partIndex)
        {
            for (int i = 0; i < Length; i++)
            {
                int currentX = IsHorizontal ? StartX + i : StartX;
                int currentY = IsHorizontal ? StartY : StartY + i;
                if (currentX == x && currentY == y)
                {
                    partIndex = i;
                    return true;
                }
            }
            partIndex = -1;
            return false;
        }
        // Попадание по конкретной части
        public bool Hit(int partIndex)
        {
            if (!damagedParts[partIndex])
            {
                damagedParts[partIndex] = true;
                Hits++;
            }
            return Hits == Length;
        }
        public bool IsPartDamaged(int partIndex)
        {
            return damagedParts[partIndex];
        }
        public bool IsDestroyed()
        {
            return Hits == Length;
        }
        public string GetShipType()
        {
            return Type;
        }
        public void DisplayStatus()
        {
            Console.WriteLine($"{Type}: {Hits} из {Length} палуб повреждено");
        }
    }
    class GameField
    {
        public int Size = 10;

        private Ship[,] grid;
        private List<Ship> ships;
        private bool[,] shots;
        private bool[,] misses;
        public GameField()
        {
            grid = new Ship[Size, Size];
            ships = new List<Ship>();
            shots = new bool[Size, Size];
            misses = new bool[Size, Size];
        }
        // Добавление короблей
        public bool AddShip(Ship ship)
        {
            for (int i = 0; i < ship.Length; i++)
            {
                int x = ship.IsHorizontal ? ship.StartX + i : ship.StartX;
                int y = ship.IsHorizontal ? ship.StartY : ship.StartY + i;
                // Проверка выхода за границы
                if (x < 0 || x >= Size || y < 0 || y >= Size)
                {
                    return false;
                }
                // Проверка пересечения
                if (grid[x, y] != null)
                {
                    return false;
                }
            }
            // Размещение корабля
            for (int i = 0; i < ship.Length; i++)
            {
                int x = ship.IsHorizontal ? ship.StartX + i : ship.StartX;
                int y = ship.IsHorizontal ? ship.StartY : ship.StartY + i;
                grid[x, y] = ship;
            }
            ships.Add(ship);
            return true;
        }
        // Выбор координнат для выстрела
        public bool ReceiveShot(int x, int y)
        {
            x--;
            y--;
            if (x < 0 || x >= Size || y < 0 || y >= Size)
            {
                Console.WriteLine("Координаты вне поля!");
                return false;
            }
            if (shots[x, y] || misses[x, y])
            {
                Console.WriteLine("Вы уже стреляли сюда!");
                return false;
            }
            Ship ship = grid[x, y];
            if (ship == null)
            {
                misses[x, y] = true;
                Console.WriteLine("Промах!");
                return false;
            }
            int partIndex;
            if (ship.OccupiesCell(x, y, out partIndex))
            {
                shots[x, y] = true;
                bool destroyed = ship.Hit(partIndex);
                Console.WriteLine("Попадание!");
                if (destroyed)
                {
                    Console.WriteLine($"Корабль \"{ship.GetShipType()}\" уничтожен!");
                }

                return true;
            }
            return false;
        }
        //Если все коробли уничтожены
        public bool AllShipsDestroyed()
        {
            foreach (Ship ship in ships)
            {
                if (!ship.IsDestroyed())
                {
                    return false;
                }
            }
            return true;
        }
        // Вывод карты
        public void PrintField(bool hideShips)
        {
            Console.Write("   ");

            for (int i = 1; i <= Size; i++)
            {
                Console.Write(i.ToString().PadLeft(2) + " ");
            }
            Console.WriteLine();
            for (int y = 0; y < Size; y++)
            {
                Console.Write((y + 1).ToString().PadLeft(2) + " ");

                for (int x = 0; x < Size; x++)
                {
                    char symbol = '~';
                    Ship ship = grid[x, y];
                    if (ship != null)
                    {
                        int partIndex;
                        if (ship.OccupiesCell(x, y, out partIndex))
                        {
                            if (ship.IsPartDamaged(partIndex))
                            {
                                symbol = '#';
                            }
                            else
                            {
                                symbol = hideShips ? '~' : 'S';
                            }
                        }
                    }

                    if (misses[x, y])
                    {
                        symbol = 'o';
                    }

                    Console.Write(" " + symbol + " ");
                }

                Console.WriteLine();
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            GameField field = new GameField();
            // Создание кораблей
            Ship battleship = new Ship("Линкор", 4, 0, 0, true);
            Ship cruiser = new Ship("Крейсер", 3, 2, 2, false);
            Ship destroyer1 = new Ship("Эсминец", 2, 5, 5, true);
            Ship destroyer2 = new Ship("Эсминец уже другой", 2, 7, 1, false);
            // Добавление кораблей
            field.AddShip(battleship);
            field.AddShip(cruiser);
            field.AddShip(destroyer1);
            field.AddShip(destroyer2);
            int shotsCount = 0;
            while (!field.AllShipsDestroyed())
            {
                Console.Clear();
                Console.WriteLine("=== МОРСКОЙ БОЙ ===");
                Console.WriteLine();
                field.PrintField(true);
                Console.WriteLine();
                Console.Write("Введите координаты выстрела (x y): ");
                string input = Console.ReadLine();
                string[] parts = input.Split(' ');
                if (parts.Length != 2)
                {
                    Console.WriteLine("Неверный формат!");
                    Console.ReadKey();
                    continue;
                }
                bool parsedX = int.TryParse(parts[0], out int x);
                bool parsedY = int.TryParse(parts[1], out int y);
                if (!parsedX || !parsedY)
                {
                    Console.WriteLine("Введите числа!");
                    Console.ReadKey();
                    continue;
                }
                shotsCount++;
                field.ReceiveShot(x, y);
                Console.WriteLine();
                Console.WriteLine("Текущее состояние кораблей:");
                battleship.DisplayStatus();
                cruiser.DisplayStatus();
                destroyer1.DisplayStatus();
                destroyer2.DisplayStatus();
                Console.WriteLine();
                Console.WriteLine("Нажмите любую клавишу...");
                Console.ReadKey();
            }
            Console.Clear();
            Console.WriteLine("=================================");
            Console.WriteLine("ПОЗДРАВЛЯЕМ! ВСЕ КОРАБЛИ УНИЧТОЖЕНЫ!");
            Console.WriteLine("=================================");
            Console.WriteLine($"Количество выстрелов: {shotsCount}");
            Console.WriteLine();
            Console.WriteLine("Финальное поле:");
            field.PrintField(false);
            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
    }

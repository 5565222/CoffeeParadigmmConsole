using System;
using System.Linq;

namespace ConsoleParadigm
{
    class Program
    {
        static void Main()
        {
            Console.Title = "Coffee System";
            Console.WriteLine("СИСТЕМА УПРАВЛЕНИЯ РОЖКОВЫМИ КОФЕЙНЫМИ НАПИТКАМИ");

            var service = new DrinkCrudService();

            Console.WriteLine();

            Console.WriteLine("СОЗДАНИЕ ПРИМЕРОВ НАПИТКОВ");

            Console.WriteLine(new string('-', 50));

            var espresso = service.CreateDrink("Эспрессо");
            var coffeeArabica = service.GetIngredientsByType<Coffee>().First(c => c.Name == "Арабика");
            var water = service.GetIngredientsByType<Water>().First();

            service.AddIngredientToDrink(espresso.Id, coffeeArabica.Id, 18);
            service.AddIngredientToDrink(espresso.Id, water.Id, 30);
            service.AddActionToDrink(espresso.Id, new GrindAction("мелкий", 10), 1);
            service.AddActionToDrink(espresso.Id, new AddAction(coffeeArabica), 2);
            service.AddActionToDrink(espresso.Id, new BoilAction(25, 92), 3);
            service.AddActionToDrink(espresso.Id, new PourAction(30, "30мл"), 4);
            Console.WriteLine();

            var latte = service.CreateDrink("Латте");
            var milk = service.GetIngredientsByType<Milk>().First(m => Math.Abs(m.FatPercentage - 3.2) < 0.01);
            var vanilla = service.GetIngredientsByType<Syrup>().First(s => s.Flavor == "Ванильный");

            service.AddIngredientToDrink(latte.Id, coffeeArabica.Id, 18);
            service.AddIngredientToDrink(latte.Id, water.Id, 30);
            service.AddIngredientToDrink(latte.Id, milk.Id, 150);
            service.AddIngredientToDrink(latte.Id, vanilla.Id, 20);
            service.AddActionToDrink(latte.Id, new GrindAction("средний", 8), 1);
            service.AddActionToDrink(latte.Id, new AddAction(coffeeArabica), 2);
            service.AddActionToDrink(latte.Id, new BoilAction(25, 92), 3);
            service.AddActionToDrink(latte.Id, new PourAction(30, "30мл"), 4);
            service.AddActionToDrink(latte.Id, new WhipAction(20, "высокая"), 5);
            service.AddActionToDrink(latte.Id, new AddAction(milk), 6);
            service.AddActionToDrink(latte.Id, new AddAction(vanilla), 7);
            service.AddActionToDrink(latte.Id, new MixAction(15, "ложкой"), 8);
            Console.WriteLine();

            var icedCoffee = service.CreateDrink("Айс-Латте");
            var ice = service.GetIngredientsByType<Ice>().First(i => i.IceType == "кубики");
            var caramel = service.GetIngredientsByType<Syrup>().First(s => s.Flavor == "Карамельный");

            service.AddIngredientToDrink(icedCoffee.Id, coffeeArabica.Id, 18);
            service.AddIngredientToDrink(icedCoffee.Id, water.Id, 100);
            service.AddIngredientToDrink(icedCoffee.Id, ice.Id, 80);
            service.AddIngredientToDrink(icedCoffee.Id, milk.Id, 100);
            service.AddIngredientToDrink(icedCoffee.Id, caramel.Id, 25);
            service.AddActionToDrink(icedCoffee.Id, new GrindAction("средний", 8), 1);
            service.AddActionToDrink(icedCoffee.Id, new AddAction(coffeeArabica), 2);
            service.AddActionToDrink(icedCoffee.Id, new BoilAction(25, 92), 3);
            service.AddActionToDrink(icedCoffee.Id, new PourAction(40, "100мл"), 4);
            service.AddActionToDrink(icedCoffee.Id, new AddAction(caramel), 5);
            service.AddActionToDrink(icedCoffee.Id, new AddAction(ice), 6);
            service.AddActionToDrink(icedCoffee.Id, new AddAction(milk), 7);
            service.AddActionToDrink(icedCoffee.Id, new MixAction(20, "трубочкой"), 8);

            Console.WriteLine();

            Console.WriteLine(new string('-', 50));

            bool running = true;
            while (running)
            {
                Console.WriteLine("ГЛАВНОЕ МЕНЮ");

                Console.WriteLine(new string('-', 50));

                Console.WriteLine("1 Показать все напитки");
                Console.WriteLine("2 Показать рецепт напитка");
                Console.WriteLine("3 Создать новый напиток");
                Console.WriteLine("4 Добавить ингредиент к напитку");
                Console.WriteLine("5 Добавить действие к напитку");
                Console.WriteLine("6 Изменить название напитка");
                Console.WriteLine("7 Удалить напиток");
                Console.WriteLine("8 Показать доступные ингредиенты");
                Console.WriteLine("0 Выход");
                
                Console.WriteLine(new string('-', 50));

                Console.Write("Выберите действие: ");

                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        service.DisplayAllDrinks();
                        break;

                    case "2":
                        service.DisplayAllDrinks();
                        Console.Write("Введите ID напитка: ");
                        if (int.TryParse(Console.ReadLine(), out int showId))
                            service.DisplayDrinkRecipe(showId);
                        else
                            Console.WriteLine("Неверный ID");
                        break;

                    case "3":
                        Console.Write("Введите название напитка: ");
                        var newName = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(newName))
                            service.CreateDrink(newName);
                        else
                            Console.WriteLine("Название не может быть пустым");
                        break;

                    case "4":
                        service.DisplayAllDrinks();
                        service.DisplayAllIngredients();
                        Console.Write("Введите ID напитка: ");
                        if (int.TryParse(Console.ReadLine(), out int drinkId4))
                        {
                            Console.Write("Введите ID ингредиента: ");
                            if (int.TryParse(Console.ReadLine(), out int ingId4))
                            {
                                Console.Write("Введите количество (г): ");
                                if (double.TryParse(Console.ReadLine(), out double qty))
                                    service.AddIngredientToDrink(drinkId4, ingId4, qty);
                                else
                                    Console.WriteLine("Неверное количество");
                            }
                        }
                        break;

                    case "5":
                        Console.Write("Введите ID напитка: ");
                        if (int.TryParse(Console.ReadLine(), out int actionDrinkId))
                        {
                            Console.WriteLine("Доступные действия:");
                            Console.WriteLine("1 Добавить ингредиент");
                            Console.WriteLine("2 Перемешать");
                            Console.WriteLine("3 Вскипятить");
                            Console.WriteLine("4 Пролить");
                            Console.WriteLine("5 Перемолоть");
                            Console.WriteLine("6 Взбить");
                            Console.Write("Выберите тип действия: ");
                            var actionType = Console.ReadLine();

                            Console.Write("Введите порядковый номер шага: ");
                            if (!int.TryParse(Console.ReadLine(), out int stepOrder))
                                stepOrder = (service.GetDrinkById(actionDrinkId)?.DrinkActions.Count ?? 0) + 1;

                            switch (actionType)
                            {
                                case "1":
                                    service.DisplayAllIngredients();
                                    Console.Write("Введите ID ингредиента: ");
                                    if (int.TryParse(Console.ReadLine(), out int ingId5))
                                    {
                                        var ingredient = service.GetIngredientById(ingId5);
                                        if (ingredient != null)
                                            service.AddActionToDrink(actionDrinkId, new AddAction(ingredient), stepOrder);
                                        else
                                            Console.WriteLine("Ингредиент не найден");
                                    }
                                    break;

                                case "2":
                                    Console.Write("Длительность (сек): ");
                                    if (int.TryParse(Console.ReadLine(), out int mixSec))
                                    {
                                        Console.Write("Способ перемешивания (ложкой/трубочкой/венчиком): ");
                                        var method = Console.ReadLine();
                                        service.AddActionToDrink(actionDrinkId, new MixAction(mixSec, method ?? "ложкой"), stepOrder);
                                    }
                                    break;

                                case "3":
                                    Console.Write("Длительность (сек): ");
                                    if (int.TryParse(Console.ReadLine(), out int boilSec))
                                    {
                                        Console.Write("Температура кипения (°C): ");
                                        double temp = double.TryParse(Console.ReadLine(), out double t) ? t : 100;
                                        service.AddActionToDrink(actionDrinkId, new BoilAction(boilSec, temp), stepOrder);
                                    }
                                    break;

                                case "4":
                                    Console.Write("Длительность (сек): ");
                                    if (int.TryParse(Console.ReadLine(), out int pourSec))
                                    {
                                        Console.Write("Количество воды (мл): ");
                                        var waterAmount = Console.ReadLine();
                                        service.AddActionToDrink(actionDrinkId, new PourAction(pourSec, waterAmount ?? "30мл"), stepOrder);
                                    }
                                    break;

                                case "5":
                                    Console.Write("Помол (мелкий/средний/крупный): ");
                                    var grindSize = Console.ReadLine();
                                    Console.Write("Длительность (сек): ");
                                    if (int.TryParse(Console.ReadLine(), out int grindSec))
                                        service.AddActionToDrink(actionDrinkId, new GrindAction(grindSize ?? "средний", grindSec), stepOrder);
                                    break;

                                case "6":
                                    Console.Write("Длительность (сек): ");
                                    if (int.TryParse(Console.ReadLine(), out int whipSec))
                                    {
                                        Console.Write("Интенсивность (низкая/средняя/высокая): ");
                                        var intensity = Console.ReadLine();
                                        service.AddActionToDrink(actionDrinkId, new WhipAction(whipSec, intensity ?? "средняя"), stepOrder);
                                    }
                                    break;

                                default:
                                    Console.WriteLine("Неверный тип действия");
                                    break;
                            }
                        }
                        break;

                    case "6":
                        Console.Write("Введите ID напитка: ");
                        if (int.TryParse(Console.ReadLine(), out int updateId))
                        {
                            Console.Write("Новое название: ");
                            var newDrinkName = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(newDrinkName))
                                service.UpdateDrinkName(updateId, newDrinkName);
                        }
                        break;

                    case "7":
                        Console.Write("Введите ID напитка для удаления: ");
                        if (int.TryParse(Console.ReadLine(), out int deleteId))
                            service.DeleteDrink(deleteId);
                        break;

                    case "8":
                        service.DisplayAllIngredients();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("До свидания! Приятного аппетита!");
                        break;

                    default:
                        Console.WriteLine("Неверный выбор. Пожалуйста, выберите пункт от 0 до 8.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("Нажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }
    }
}
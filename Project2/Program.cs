using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2
{
    internal class Program
    {
        enum MMenu
        {
            Breakfast = 1,
            Chips,
            Burgers,
            Drinks,
            Checkout,
            exit
        }
        enum menu1
        {
            BreakfastSpecial= 40,//Use index of the item as the price 
            HashbrownAndEggs = 20,
            SundaySpecial = 60,
        }
        enum menu2
        {
            SmallChips = 20,
            MediumChips = 30,
            LargeChips = 35,
        }
        enum menu3
        {
            SmallBurger = 25,
            MediumBurger = 40,
            LargeBurger = 50,
        }
        enum menu4
        {
            SoftDrinks = 1,
            Milkshake,
            Juice,
           HotDrinks,
            back
        }

        enum menuSoft
        {
            Coke = 15,
            Sprite = 14,
            Fanta = 16,
            Pepsi = 12,
            CreamSoda = 13,
        }
        enum menuMilk
        {
            Chocolate = 25,
            StrawBerry = 20,

        }
        enum menuJuice
        {
            Apple = 10,
            Lemon = 15,
            Orange = 20,
        }
        enum menuHot
        {
            Coffee = 20,
            Cappachino= 25,
            Tea = 15,
            HotChocolate = 30,
            back
        }


        static void Main(string[] args)
        {
            int Select = 0;
            int drinks = 0;
            bool exit = false;
            double totalCost = 0;
            List<string> Order = new List<string>();

            while (exit != true)
            {

                Console.Clear();
                Console.WriteLine("Menu");
                foreach (MMenu Main in Enum.GetValues(typeof(MMenu)))
                {
                    Console.WriteLine($"{(int)Main}. {Main.ToString()}");
                }

                Select = int.Parse(Console.ReadLine());

                switch (Select)
                {
                    case 1:
                        { 
                            Console.WriteLine();
                            Breakfast();
                            Console.WriteLine();
                            Console.WriteLine("Please select your choice of breakfast:");
                            int breakfast = int.Parse(Console.ReadLine());//Find the number the user has chosen
                            int counter = 0;
                            foreach (menu1 menu in Enum.GetValues(typeof(menu1)))//Loop through the entire breakfast menu
                            {
                                counter++;
                                if (counter == breakfast)//If counter == breakfast, we know that that is the option the user has chosen, so we add it to Order
                                {
                                    Order.Add($"{menu.ToString()} = R{(int)menu}");//Add the order to the list
                                    totalCost += (int)menu;//Add the price to the total cost
                                }
                            }
                            Console.WriteLine();
                            //Display message to show the user their item has been added, aswell as what their current cost is
                            Console.WriteLine($"The item has been added to your cart. You can view your cart at checkout. Your total current cost is R{totalCost}");
                            Console.ReadLine();
                            break;
                        }

                    case 2:
                        { 
                            Console.WriteLine();
                            Chips();
                            Console.WriteLine();
                            Console.WriteLine("Please select the size you would like:");
                            int chips = int.Parse(Console.ReadLine());
                            int counter = 0;
                            foreach (menu2 menu in Enum.GetValues(typeof(menu2)))
                            {
                                counter++;
                                if (counter == chips)
                                {
                                    Order.Add($"{menu.ToString()} = R{(int)menu}");
                                    totalCost += (int)menu;
                                }
                            }
                            Console.WriteLine();
                            Console.WriteLine($"The item has been added to your cart. You can view your cart at checkout. Your total current cost is R{totalCost}");
                            Console.ReadLine();
                            break;
                        }



                    case 3:
                        { 
                            Console.WriteLine();
                            Burgers();
                            Console.WriteLine();
                            Console.WriteLine("Please select the size you would like:");
                            int burger = int.Parse(Console.ReadLine());
                            int counter = 0;
                            foreach (menu3 menu in Enum.GetValues(typeof(menu3)))
                            {
                                counter++;
                                if (counter == burger)
                                {
                                    Order.Add($"{menu.ToString()} = R{(int)menu}");
                                    totalCost += (int)menu;
                                }
                            }
                            Console.WriteLine();
                            Console.WriteLine($"The item has been added to your cart. You can view your cart at checkout. Your total current cost is R{totalCost}");
                            Console.ReadLine();
                            break;
                        }



                    case 4:
                        { 
                            Console.WriteLine();
                            foreach (menu4 menu in Enum.GetValues(typeof(menu4)))
                            {
                                Console.WriteLine($"{(int)menu}. {menu.ToString()}");
                            }
                            //Find what type of drink the user wants to know what menu to work with, (soft drinks, milkshakes, hot drinks ect.)
                            drinks = int.Parse(Console.ReadLine());
                            if (drinks <= 4)//If the user has chosen one of the drink options, and not to go back
                            { 
                                Drinks(drinks);
                                int choice = int.Parse(Console.ReadLine());
                                int counter = 0;
                                //Use a case to check what menu should be used (soft drinks, milkshakes ect.)
                                switch (drinks)//Case in a case, very fancy!
                                {
                                    case 1://The user wants a soft drink so the item and cost from the soft drink menu should be added
                                        {
                                            foreach (menuSoft menu in Enum.GetValues(typeof(menuSoft)))//Loops throuhg the soft drinks menu
                                            {
                                                counter++;
                                                if (counter == choice)
                                                {
                                                    Order.Add($"{menu.ToString()} = R{(int)menu}");//Adds the soft drink the user chose
                                                    totalCost += (int)menu;
                                                }
                                            }
                                            break;
                                        }

                                    case 2://The user wants a milkshake, so we need to work only with the milkshake menu
                                        {
                                            foreach (menuMilk menu in Enum.GetValues(typeof(menuMilk)))//Loops throuhg the milkshake menu
                                            {
                                                counter++;
                                                if (counter == choice)
                                                {
                                                    Order.Add($"{menu.ToString()} = R{(int)menu}");//Adds the milkshake the user chose
                                                    totalCost += (int)menu;
                                                }
                                            }
                                            break;
                                        }

                                    case 3://The user wants juice, so we need to work only with the juice menu
                                        {
                                            foreach (menuJuice menu in Enum.GetValues(typeof(menuJuice)))//Loops throuhg the juice menu
                                            {
                                                counter++;
                                                if (counter == choice)
                                                {
                                                    Order.Add($"{menu.ToString()} = R{(int)menu}");//Adds the juice the user chose
                                                    totalCost += (int)menu;
                                                }
                                            }
                                            break;
                                        }

                                    case 4://The user wants a hot drink, so we need to work only with the hot drinks menu
                                        {
                                            foreach (menuHot menu in Enum.GetValues(typeof(menuHot)))//Loops throuhg the hot drinks menu
                                            {
                                                counter++;
                                                if (counter == choice)
                                                {
                                                    Order.Add($"{menu.ToString()} = R{(int)menu}");//Adds the hot drink the user chose
                                                    totalCost += (int)menu;
                                                }
                                            }
                                            break;
                                        }
                                }
                                Console.WriteLine($"The item has been added to your cart. You can view your cart at checkout. Your total current cost is R{totalCost}");
                                Console.ReadLine();
                            }
                            break;
                        }



                    case 5:
                        { 
                            Console.WriteLine();
                            Console.WriteLine("Your order:");
                            foreach (var item in Order)
                            {
                                Console.WriteLine(item);
                            }
                            Console.WriteLine();
                            Console.WriteLine("Press 1 to continue with checkout");
                            Console.WriteLine("Press 2 to remove items from order");
                            int choice = int.Parse(Console.ReadLine());
                            switch (choice)
                            {
                                case 1:
                                    {
                                        Console.WriteLine($"Your order comes out to R{totalCost}. Press any key to accept and complete the order");
                                        Console.ReadLine();
                                        Console.WriteLine("Thank you for your order and please enjoy your food!");
                                        Order.Clear();
                                        totalCost = 0;
                                        break;
                                    }

                                case 2://Not finished yet, subject to change this is very not well done!
                                    {
                                        Console.WriteLine("Your order:");
                                        foreach (var food in Order)
                                        {
                                            Console.WriteLine(food);
                                        }
                                        Console.WriteLine();
                                        Console.WriteLine("Please input the name of the item you would like to remove");
                                        string remove = Console.ReadLine();
                                        Console.WriteLine("Please input the price of the item you would like to remove");
                                        double price = Double.Parse(Console.ReadLine());
                                        if (Order.BinarySearch(remove + " = R" + price) >= 0)
                                        {
                                            Order.Remove(remove + " = R" + price);
                                            totalCost -= price;
                                            Console.WriteLine("The item has been removed from the order");
                                        }
                                        else
                                        {
                                            Console.WriteLine("The item has not been found in the order, please try again");
                                        }
                                        break;
                                    }
                            }
                            Console.ReadLine();
                            break;
                        }

                    case 6:
                        Console.WriteLine();
                        exit = true;
                        break;
                        

                    default:
                        Console.WriteLine("that option is invalid, Press any key to continue");
                        Console.ReadLine();
                        break;


                }
            }
        }

        static void Breakfast()
        {
            Console.WriteLine("Breakfast");
            int number = 1;
            foreach (menu1 menu in Enum.GetValues(typeof(menu1)))
            {
                Console.WriteLine($"{number}. {menu.ToString()} = R{(int)menu}");
                number++;
            }
        }

        static void Chips()
        {
            Console.WriteLine("Chips");
            int number = 1;
            foreach (menu2 menu in Enum.GetValues(typeof(menu2)))
            {
                Console.WriteLine($"{number}. {menu.ToString()} = R{(int)menu}");
                number++;
            }
        }

        static void Burgers()
        {
            Console.WriteLine("Burgers");
            int number = 1;
            foreach (menu3 menu in Enum.GetValues(typeof(menu3)))
            {
                Console.WriteLine($"{number}. {menu.ToString()} = R{(int)menu}");
                number++;
            }
        }
        
        static void Drinks(int drinks)
        {
            int number = 1;
            Console.WriteLine("Please select the drink you would like:");
            switch (drinks)
            {
                case 1:
                    Console.WriteLine();
                    Console.WriteLine("Soft Drinks");
                    foreach (menuSoft menu in Enum.GetValues(typeof(menuSoft)))
                    {
                        Console.WriteLine($"{number}. {menu.ToString()} = R{(int)menu}");
                        number++;
                    }

                    break;

                case 2:
                    Console.WriteLine();
                    Console.WriteLine("Milkshakes");
                    foreach (menuMilk menu in Enum.GetValues(typeof(menuMilk)))
                    {
                        Console.WriteLine($"{number}. {menu.ToString()} Milkshake = R{(int)menu}");
                        number++;
                    }

                    break;

                case 3:
                    Console.WriteLine();
                    Console.WriteLine("Juice");
                    foreach (menuJuice menu in Enum.GetValues(typeof(menuJuice)))
                    {
                        Console.WriteLine($"{number}. {menu.ToString()} = R{(int)menu}");
                        number++;
                    }

                    break;

                case 4:
                    Console.WriteLine();
                    Console.WriteLine("Hot Drinks");
                    foreach (menuHot menu in Enum.GetValues(typeof(menuHot)))
                    {
                        Console.WriteLine($"{number}. {menu.ToString()} = R{(int)menu}");
                        number++;
                    }

                    break;

                case 5:
                    Console.WriteLine();
                    break;

                default:
                    Console.WriteLine("no valid option selected, press any key to go back to the main menu");
                    Console.ReadLine();
                    break;
            }
        }
    }
}

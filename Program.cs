




String[] ProductName = { "Sword of Shadows", "Elixer of Life", "Mana Crystals", "Helmet of Igris", "Cape of Magician" };
int[] ProductPrice = { 200, 500, 100, 350, 200 };
String[] CartNames = new string[10];
int[] CartPrices = new int[10];
int Coins = 1000;


void DisplayPage()
{
    int j = 1;
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("\t**RPG Storefront --- SHOP**");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("| Sr. |\tProduct Name        \t|\tProduct Price   |");
    Console.WriteLine("===========================================================");
    Console.ForegroundColor = ConsoleColor.White;
    for (int i = 0; i < ProductName.Length; i++)
    {
        Console.WriteLine($"|  {j}  |\t{ProductName[i]}   \t|\t    {ProductPrice[i]}       \t|");
        j++;
    }

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.Write($"You have ");
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write(Coins);
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine(" Coins in Total.");
    Console.WriteLine();
}
bool ISContinue = true;
int j = 0;

Console.ForegroundColor = ConsoleColor.DarkMagenta;
Console.WriteLine("**    RPG Store-Front    **");
Console.ForegroundColor = ConsoleColor.DarkBlue;
Console.WriteLine("Inspired by the System's Shop of Sung Jinwoo —-- Solo Leveling");
Console.ForegroundColor = ConsoleColor.White;
Console.ReadKey();
Console.Clear();
do
{
    DisplayPage();
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("Add to Cart: ");
    Console.WriteLine($"Press 1 to Add {ProductName[0]}");
    Console.WriteLine($"Press 2 to Add {ProductName[1]}");
    Console.WriteLine($"Press 3 to Add {ProductName[2]}");
    Console.WriteLine($"Press 4 to Add {ProductName[3]}");
    Console.WriteLine($"Press 5 to Add {ProductName[4]}");
    Console.WriteLine("Press 0 to Proceed.");
    Console.WriteLine("--------------------------------");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("Enter your Choice: ");
    int Choice = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine();
    Console.Clear();
    switch (Choice)
    {
        case 0:
            ISContinue = false;
            break;
        case 1:
            if (Coins >= ProductPrice[0])
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"\"{ProductName[0]}\"");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("..........Purchased..............");
                Coins -= ProductPrice[0];
                CartNames[0] = ProductName[0];
                CartPrices[0] = ProductPrice[0];
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Insufficient  Gold Coins....");
            }
                break;
        case 2:
            if (Coins >= ProductPrice[1])
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"\"{ProductName[1]}\"");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("..........Purchased..............");
                Coins -= ProductPrice[1];
                CartNames[1] = ProductName[1];
                CartPrices[1] = ProductPrice[1];
            }
            else
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Insufficient  Gold Coins....");
            }
            break;
        case 3:
            if (Coins >= ProductPrice[2])
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"\"{ProductName[2]}\"");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("..........Purchased..............");
                Coins -= ProductPrice[2];
                CartNames[2] = ProductName[2];
                CartPrices[2] = ProductPrice[2];

            }
            else
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Insufficient  Gold Coins....");
            }
            break;
        case 4:
            if (Coins >= ProductPrice[3])
            {

                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"\"{ProductName[3]}\"");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("..........Purchased..............");
                Coins -= ProductPrice[3];
                CartNames[3] = ProductName[3];
                CartPrices[3] = ProductPrice[3];
            }
            else
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Insufficient  Gold Coins....");
            }
            break;
        case 5:
            if (Coins >= ProductPrice[4])
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"\"{ProductName[4]}\"");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("..........Purchased..............");
                Coins -= ProductPrice[4];
                CartNames[4] = ProductName[4];
                CartPrices[4] = ProductPrice[4];
            }
            else
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Insufficient  Gold Coins....");
            }
            break;
        default:
            break;
    }
} while (ISContinue);

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine();
Console.WriteLine();
Console.WriteLine();
Console.WriteLine("Thank you for Purchasing......Heading back to Game.......");
Console.ForegroundColor = ConsoleColor.White;
CheckOutPage();
Console.ReadKey();
Console.Clear();
Console.ForegroundColor = ConsoleColor.White;

void CheckOutPage()
{
    int j = 1;
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("\t**Purchase History**");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("| Sr. |\tProduct Name    \t|\tProduct Price   |");
    Console.WriteLine("=========================================================");
    Console.ForegroundColor = ConsoleColor.White;
    for (int i = 0; i < CartNames.Length; i++)
    {
        if (CartPrices[i] != 0)
        {
            Console.WriteLine($"|  {j}  |\t{CartNames[i]}   \t|\t    {CartPrices[i]}       \t|");
            j++;
        }
    }
    
}







Console.WriteLine("1-Pizza");
Console.WriteLine("2-Burger");
Console.WriteLine("3-Salat");
Console.WriteLine("4-Drink");
int Num = Convert.ToInt32(Console.ReadLine());
switch (Num)
{
    case 1:
        Console.WriteLine("Pizza-10$");
        break;
    case 2:
        Console.WriteLine("Burger-3.99$");
        break;
    case 3:
        Console.WriteLine("Salat-4$");
        break;
    case 4:
        Console.WriteLine("Drink-2$");
        break;

    default:
        Console.WriteLine("Введён неверный номер ");
        break;
}
// bool isAlive = 3 < 16;
// bool isAlive = 3 > 16;
// bool isAlive = 3 == 16;
// bool isAlive = 3 != 16;
// bool isAlive = 3 != 16 && 3 > 3;
// Console.WriteLine(isAlive);
// string name = Console.ReadLine().ToLower();
// if (name == "mathias")
// {
//     // Console.WriteLine("Hej");
// }
// else if (name == "sixten")
// {
//     Console.WriteLine("Hej kansboll!");
// }
// else
// {
//     Console.WriteLine("Nooo");

Console.Title = "Story";
Console.ForegroundColor = ConsoleColor.DarkBlue;

bool Spela = true;

static void Print(string a, int time)
{
    for (int i = 0; i < a.Length; i++)
    {
        Console.Write(a[i]);
        Thread.Sleep(time / a.Length);
        if (Console.KeyAvailable == true)
        {
            if (Console.ReadKey().KeyChar == ' ')
            {  
                time = 0;
            }
        }
            
    }
    Console.Write("\n");
}

while (Spela == true)
{



    Print("Du går inte på cooop för att köpa en energi dryck", 1500);
    Print("Vilken sort väljer du? Monster eller Nocco", 1500);

    String Svar1 = Console.ReadLine().ToLower();


    if (Svar1 == "monster")
    {
        Print("Du tar en klunk av din goda dryck och väljer att gå till gymmet. Väll där ser du Sixten som bänkar -100kg", 2500);
        Print("\n1. Gå fram till honnom.  \n2. För att ignorera", 2000);
        String Svar2 = Console.ReadLine().ToLower();
        if (Svar2 == "1")
        {
            Print("Han ser dig och skriker ut hur han bänkar 100kg medans du skyndar dig till omklädnings rummet och dör av skam.", 2300);
            Spela = false;
        }
        else if (Svar2 == "2")
        {
            Print("Han börjar dirrekt yappa om att han bänkar 100kg och hur han ska gå för pb. Du testar och dör.", 2000);
            Spela = false;
        }

    }

    else if (Svar1 == "nocco")
    {
        Print("Eww nocco.", 1100);
        Print("Du känner dig aldeles för bra för gymmet och väljer att ta dig hem. Skriv 1 för att ta tunnelbannan hem och 2 för att gå hem" ,1850);
        String Svar2 = Console.ReadLine().ToLower();
        if (Svar2 == "1")
        {
            Print("Du tar tunnelbanan och hinner hem i tid till middag." ,2000);
            Spela = false;
        }
        else if (Svar2 == "2")
        {
            Print("Du går hem och kommer hem när hela din familj redan gått och lagt sig. Du fick ingen middag. Du svälter ihjäl. HA!!", 1500);
            Spela = false;
        }
    }

    else if (Svar1 == "red berry")
    {
        Print("Bästa valet du har en fortsatt bra dag.",2000);
        Spela = false;
    }
    else
    {
        Console.Clear();
        Print("Det var inte ett alternativ. Testa igen. \n", 1000);
    }

}

Console.ReadLine();
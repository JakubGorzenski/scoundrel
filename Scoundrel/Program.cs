{
    var game = new Game(new Deck());
    game.run();
}

public class Game {
    public delegate void KeyPressHandler(ConsoleKey key);
    public event KeyPressHandler? KeyPress;

    private Dungeon   d;
    private Scoundrel s;

    public Game(Deck deck)
    {
        d = new Dungeon(deck);
        s = new Scoundrel(d);

        KeyPress             += s.OnKeyPress;
        
        d.CardEffect         += s.OnCardEffect;
        d.NextRoom           += s.OnNextRoom;

        s.Interaction        += d.OnInteract;
        s.GetMonsterStrength  = d.GetMonsterStrength;

        d.DrawCards();

        Console.CursorVisible = false;
        Console.Clear();
        if(OperatingSystem.IsWindows())
        {
            Console.SetWindowSize(97, 33);
            Console.SetBufferSize(97, 33);
        }
    }

    public void run()
    {
        try
        {
            while(true)
            {
                Display();
                KeyPress?.Invoke(Console.ReadKey(true).Key);
            }
        }
        catch (Exception e)
        {
            Console.Clear();
            (int X, int Y) = Console.GetCursorPosition();
            Display();
            Console.SetCursorPosition(X, Y + 27);
            switch(e.Message)
            {
                case "Victory!":
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("""
 _ _   ___   _ _    ___   ___   ___   __ __  _   ___   ___   ___   ___   _   ___   _ _   ___   _
| | | |   | | | |  | _ | | _ \ | __|  \ V / | | |  _| |_ _| |   | | _ \ | | |   | | | | / __| | |
\   / | | | | | |  |   | |   / | __|   \ /  | | | |_   | |  | | | |   / | | | | | | | | \__ \ |_|
 |_|  |___| |___|  |_|_| |_|_\ |___|    V   |_| |___|  |_|  |___| |_|_\ |_| |___| |___| |___/ (_)
""");
                    break;
                case "Defeat!":
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("""
 _ _   ___   _ _    ___   ___   ___    ___   ___   ___   ___   _
| | | |   | | | |  | _ | | _ \ | __|  |   \ | __| | _ | |   \ | |
\   / | | | | | |  |   | |   / | __|  | | | | __| |   | | | | |_|
 |_|  |___| |___|  |_|_| |_|_\ |___|  |___/ |___| |_|_| |___/ (_)
""");
                    break;
                default:
                    Console.WriteLine(e);
                break;
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.CursorVisible   = true;
        }
        
    }
    public void Display()
    {
        Console.Clear();
        s.DisplayHints();
        d.DisplaySlots();
        s.DisplayPlayer();
    }
}
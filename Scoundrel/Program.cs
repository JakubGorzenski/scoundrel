using System.Text;

{
    Console.OutputEncoding = Encoding.UTF8;
    var logger = new Logger();
    bool run = true;
    while(run) {
        var game = new Game(
            new Deck(),
            logger
        );
        run = game.Run();
    }
}

public class Game {
    public static bool debug = false;

    public delegate void KeyPressHandler(ConsoleKey key);
    public event KeyPressHandler? KeyPress;

    private Dungeon   d;
    private Scoundrel s;

    public Game(Deck deck, Logger? logger = null)
    {
        d = new Dungeon(deck);
        s = new Scoundrel();

        if(logger is Logger l) {
            l.OnGameStart();

            KeyPress      += l.OnKeyPress;
            d.CardEffect  += l.OnCardEffect;
            d.NextRoom    += l.OnNextRoom;
            s.Interaction += l.OnInteract;
            s.RunAway     += l.RunAway;
        }

        KeyPress      += s.OnKeyPress;
        
        d.CardEffect  += s.OnCardEffect;
        d.NextRoom    += s.OnNextRoom;
        
        s.Interaction += d.OnInteract;
        s.RunAway     += d.RunAway;
        s.GetCardAt    = d.GetCardAt;

        d.DrawCards();
        ResetConsole();
    }

    public void ResetConsole()
    {
        Console.Title = "Scoundrel - by Jakub Gorzeński";
        Console.CursorVisible = false;
        if(!debug) Console.Clear();
        if(OperatingSystem.IsWindows())
        {
            if(!debug) Console.SetWindowSize(97, 32);
            if(!debug) Console.SetBufferSize(97, 32);
        }
    }

    public bool Run()
    {
        try
        {
            while(true)
            {
                ResetConsole();
                Display();
                ConsoleKey CK = Console.ReadKey(true).Key;
                if(CK == ConsoleKey.Escape) return false;
                KeyPress?.Invoke(CK);
            }
        }
        catch (Exception e)
        {
            if(!debug) Console.Clear();
            (int X, int Y) = Console.GetCursorPosition();
            Display();
            Console.SetCursorPosition(X, Y + 25);
            switch(e.Message)
            {
                case "Victory!":
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("""
  _ _  ___  _ _     ___  ___  ___    __ __ _  ___  ___  ___  ___  _  ___  _ _  ___   _
 | | ||   || | |   | _ || _ \| __|   \ V /| ||  _||_ _||   || _ \| ||   || | |/ __| | |
 \   /| | || | |   |   ||   /| __|    \ / | || |_  | | | | ||   /| || | || | |\__ \ |_|
  |_| |___||___|   |_|_||_|_\|___|     V  |_||___| |_| |___||_|_\|_||___||___||___/ (_)
""");
                    break;
                case "Defeat!":
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("""
  _ _  ___  _ _     ___  ___  ___     ___  ___  ___  ___   _
 | | ||   || | |   | _ || _ \| __|   |   \| __|| _ ||   \ | |
 \   /| | || | |   |   ||   /| __|   | | || __||   || | | |_|
  |_| |___||___|   |_|_||_|_\|___|   |___/|___||_|_||___/ (_)
""");
                    break;
                default:
                    Console.WriteLine(e);
                break;
            }
            Console.WriteLine($" Your Score Is: {d.Score + s.Hp}.");
            Console.WriteLine($" Press Esc To Quit.");
            Console.Write($" Press Enter To Play Again.");
            Console.ForegroundColor = ConsoleColor.White;
            Console.CursorVisible   = true;
            return Console.ReadKey(false).Key != ConsoleKey.Escape;
        }
        
    }
    public void Display()
    {
        if(!debug) Console.Clear();
        s.DisplayHints();
        d.DisplaySlots();
        s.DisplayPlayer();
    }
}
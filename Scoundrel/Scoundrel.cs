public class Scoundrel(Dungeon d)
{
    public delegate void InteractionHandler(int pos);
    public event InteractionHandler? Interaction;
    public Func<int, int>? GetMonsterStrength;

    private int               pos = 0;
    private int                hp = 20;
    private Card?          weapon = null;
    private int     weaponMaxKill = 0;
    private bool      weaponDrawn = true;
    private bool  runAwayAvalible = true;

    public void OnKeyPress(ConsoleKey CK)
    {
        switch(CK) {
            case ConsoleKey.LeftArrow:  pos = Math.Clamp(pos - 1, 0, 3);                               break;
            case ConsoleKey.RightArrow: pos = Math.Clamp(pos + 1, 0, 3);                               break;
            case ConsoleKey.Enter:      Interaction?.Invoke(pos);                                      break;
            case ConsoleKey.Spacebar:   weaponDrawn = !weaponDrawn;                                    break;
            case ConsoleKey.Backspace:  if(runAwayAvalible) { runAwayAvalible = false; d.RunAway(); }  break;
        }
    }

    public void OnNextRoom()
    {
        runAwayAvalible = true;
    }

    public void OnCardEffect(Card card)
    {
        switch(card.Type) {
            case CardType.Monster:
                if(weaponDrawn && weaponMaxKill >= card.Strength) {
                    hp -= Math.Max(0, card.Strength - (weapon?.Strength ?? 0));
                    weaponMaxKill = card.Strength;
                } else {
                    hp -= card.Strength;
                }
                if(hp <= 0)
                    throw new Exception("Defeat!");
                break;
            case CardType.Potion:
                hp = Math.Min(hp + card.Strength, 20);
                break;
            case CardType.Weapon:
                weapon = card;
                weaponMaxKill = int.MaxValue;
                break;
        }
    }

    public void DisplayHints()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" Arrow Keys To Move.");

        switch(d.CardAt(pos)?.Type) {   //  TODO: change to something else!
            case CardType.Monster: Console.WriteLine(" Enter To Attack A Monster."); break;
            case CardType.Potion:  Console.WriteLine(" Enter To Heal Yourseld.");    break;
            case CardType.Weapon:  Console.WriteLine(" Enter To Take A Weapon.");    break;
            case null:             Console.WriteLine("");                            break;
        }

        if(weapon is not null) {
            if(weaponDrawn)
                Console.WriteLine(" Space To Sheathe Your Weapon.");
            else
                Console.WriteLine(" Space To Draw Your Weapon.");
        } else
            Console.WriteLine("");

        if(runAwayAvalible)
            Console.WriteLine(" Backspace To Bravely Run Away.");
        else
            Console.WriteLine("");
    }
    public void DisplayPlayer()
    {
        Console.WriteLine("");
        (int X, int Y) = Console.GetCursorPosition();
        Display.Scoundrel(hp, weapon is not null & weaponDrawn & weaponMaxKill >= (GetMonsterStrength?.Invoke(pos) ?? 0), X + 16 + pos * 16, Y);

        if(weaponDrawn) Console.ForegroundColor = ConsoleColor.White;
        else             Console.ForegroundColor = ConsoleColor.DarkGray;

        if(weapon is Card c) {
            foreach(var line in c.Art.Split("\r\n")) {
                Console.SetCursorPosition(X, Y++);
                Console.Write(line);
            }
            if(weaponMaxKill != int.MaxValue) {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.SetCursorPosition(X, Y++);
                Console.Write($"│          {weaponMaxKill, 2}  │");
                Console.SetCursorPosition(X, Y++);
                Console.Write("╰──────────────╯");
            }
        }
    }
}
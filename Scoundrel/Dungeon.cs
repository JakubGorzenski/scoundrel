public class Dungeon(Deck deck)
{
    public delegate void CardEffectHandler(Card card);
    public event CardEffectHandler? CardEffect;
    public event Action? NextRoom;

    Card?[] slots  = {null, null, null, null};

    public Card? CardAt(int pos)
    {
        return slots[pos];
    }

    public void DrawCards()
    {
        for(int i = 0; i < slots.Length; i++) {
            if(slots[i] is null) {
                slots[i] = deck - 1;
            }
        }
    }

    public int GetMonsterStrength(int pos) {
        if(slots[pos] is Card c)
            if(c.Type == CardType.Monster)
                return c.Strength;
        return 0;
    }

    public void OnInteract(int pos)
    {
        if(slots[pos] is Card card)
            CardEffect?.Invoke(card);
        slots[pos] = null;

        if(slots.Count(x => x is not null) <= 1)
        {
            DrawCards();
            NextRoom?.Invoke();
        }

        if(deck.Count() == 0 & slots.Count(x => x is not null) == 0) throw new Exception("Victory!");
    }

    public void RunAway()
    {
        foreach(var card in slots) {
            deck += card;
        }
        Array.Clear(slots);
        DrawCards();
    }

    public void DisplaySlots()
    {
        Console.WriteLine("");
        (int x, int y) = Console.GetCursorPosition();
        x += 16;
        foreach (var card in slots) {
            Display.Card(card, x, y);
            x += 16;
        }
        Display.Deck(deck.Count(), x, y);
        Console.SetCursorPosition(x, y + 9);
    }
}
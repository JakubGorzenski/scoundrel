public class Deck
{
    public int Score { private set; get; } = 0;
    private Queue<Card> cards = new();

    public Deck(int? seed = null, int size = 1)
    {
        var shuffle = new List<Card>(52 * size);

        for (int i = 0; i < 52 * size; i++) {
            shuffle.Add(new Card(i % 52));
        }

        var rng = seed.HasValue ? new Random(seed.Value) : new Random();

        while(shuffle.Count > 0) {
            int idx = rng.Next(shuffle.Count);
            var ret = shuffle[idx];
            shuffle[idx] = shuffle[^1];
            shuffle.RemoveAt(shuffle.Count - 1);

            if((ret.Type == CardType.Potion | ret.Type == CardType.Weapon)
                & (ret.Strength > 10)) continue;
            
            if(ret.Type == CardType.Monster) {
                Score -= ret.Strength;
            }

            cards.Enqueue(ret);
        }
    }

    public int Count()
    {
        return cards.Count;
    }

    public void operator +=(Card? card)
    {
        if(card is Card valid)
            cards.Enqueue(valid);
    }

    public static Card? operator -(Deck deck, int drawNCards)
    {
        if(drawNCards != 1) throw new Exception("Drawing more/less cards then 1 is not implemented!");

        if(deck.cards.Count > 0)
            return deck.cards.Dequeue();
        return null;
    }
}
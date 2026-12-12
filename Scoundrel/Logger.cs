//using namespace System.IO

public class Logger {
    public Logger() {
        if(File.Exists("Log.txt")) {
            File.Copy("Log.txt", "Log.old.txt", overwrite:true);
        }
        File.WriteAllText("Log.txt", "-- Start Of Log File --\n");
    }

    public void OnGameStart()
    {
        File.AppendAllText("Log.txt", $"g> -- GameStart --\n");
    }
    public void OnGameEnd(int score)
    {
        File.AppendAllText("Log.txt", $"g> -- End score:{score} --\n");
    }
    public void OnKeyPress(ConsoleKey CK)
    {
        File.AppendAllText("Log.txt", $"g> KeyPress({CK})\n");
    }
    public void OnCardEffect(Card card)
    {
        File.AppendAllText("Log.txt", $"d> CardEffect({card.Type}, {card.Strength})\n");
    }
    public void OnNextRoom()
    {
        File.AppendAllText("Log.txt", $"d> NextRoom\n");
    }
    public void OnInteract(int pos)
    {
        File.AppendAllText("Log.txt", $"s> Interaction({pos})\n");
    }
    public void RunAway()
    {
        File.AppendAllText("Log.txt", $"s> RunAway\n");
    }
}
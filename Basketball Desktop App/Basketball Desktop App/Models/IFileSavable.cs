namespace BasketballDesktopApp.Models
{
    // ABSTRACTION (interface): any class that implements this promises it can
    // turn itself into one line of text for the file.
    public interface IFileSavable
    {
        string ToFileLine();
    }
}

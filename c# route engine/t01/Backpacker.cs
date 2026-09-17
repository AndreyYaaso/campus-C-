namespace Travelling;

public class Backpacker : Traveler
{

    public Backpacker(string name) : base(name)
    {
    }

    public override string GetTravelSummary()
    {
        return ("Traveler: " + GetName() + " [Backpacker] | Location: " + GetLocation() + " | Route: " + GetRoute());
    }

}

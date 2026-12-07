namespace TestSpotsToTry;

public class Places{
    public uint Id{get; set;}
    public String Name{get; set;}

    public string Category{get; set;} //could be enum?
    public string Location{get; set;}

    public bool haveVisited{get; set;}

    public string Address{get; set;}

    public int Rating{get; set;}

    public string Notes{get; set;}

}
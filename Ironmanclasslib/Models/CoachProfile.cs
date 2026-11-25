namespace Ironmanclasslib.Models;

public class CoachProfile
{
    private int _id;
    private Coach coach;
    private List<Offer> _offers;

    private string _imagePath;
    private string _logoPath;

    private string _infoText;

    public CoachProfile(int id, Coach coach, List<Offer> offers, string imagePath, string logoPath, string infoText)
    {
        _id = id;
        this.coach = coach;
        _offers = offers;
        _imagePath = imagePath;
        _logoPath = logoPath;
        _infoText = infoText;
    }

    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    public Coach Coach
    {
        get { return coach; }
        set { coach = value; }
    }

    public List<Offer> Offers
    {
        get { return _offers; }
        set { _offers = value; }
    }

    public string ImagePath
    {
        get { return _imagePath; }
        set { _imagePath = value; }
    }

    public string LogoPath
    {
        get { return _logoPath; }
        set { _logoPath = value; }
    }

    public string InfoText
    {
        get { return _infoText; }
        set { _infoText = value; }
    }

}

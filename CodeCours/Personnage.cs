namespace CoursUML;

class Personnage
{
    private int _hp;
    private string _nom;

    public int HP
    {
        get
        {
            return _hp;
        }
        set
        {
            _hp = value;
        }
    }

    public string Nom
    {
        get
        {
            return _nom;
        }
        set
        {
            _nom = value;
        }
    }

    public Personnage(int hp, int nom)
    {
        HP = hp;
        Nom = nom;
    }

    public void Attaquer()
    {
        Console.WriteLine("On attaque!");
    }

    public void SeDeplacer(int posX, int posY)
    {
        
    }
}
namespace Evasion.Formules;


public abstract class Option : IFormule
{
    protected readonly IFormule _formule;

    protected Option(IFormule formule) => _formule = formule;

    public virtual string Description => _formule.Description;
    public int Nuits => _formule.Nuits;
    public int Voyageurs => _formule.Voyageurs;
    public virtual decimal Prix() => _formule.Prix();
}

// + 4% du prix de la formule enveloppée et on arrondi au centime
public class Assurance : Option
{
    public Assurance(IFormule formule) : base(formule) { }

    public override string Description => _formule.Description + " + assurance";
    public override decimal Prix() => Math.Round(_formule.Prix() * 1.04m, 2, MidpointRounding.AwayFromZero);
}

// + 40€/voyageiur
public class Transfert : Option
{
    public Transfert(IFormule formule) : base(formule) { }

    public override string Description => _formule.Description + " + transfert aéroport";
    public override decimal Prix() => _formule.Prix() + 40m * Voyageurs;
}

// + 22€/voyageur et /nuit
public class DemiPension : Option
{
    public DemiPension(IFormule formule) : base(formule) { }

    public override string Description => _formule.Description + " + demi-pension";
    public override decimal Prix() => _formule.Prix() + 22m * Nuits * Voyageurs;
}
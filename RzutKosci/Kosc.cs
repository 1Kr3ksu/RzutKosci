namespace RzutKosci;

public class Kosc
{
    private readonly Image obraz;

    public bool Dostepna { get; set; } = true;

    public int LiczbaOczek { get; private set; }

    public Kosc(Image obraz)
    {
        this.obraz = obraz;
        LiczbaOczek = 0;
        obraz.BindingContext = this;
    }

    public void PrzelaczDostepnosc()
    {
        Dostepna = !Dostepna;
        obraz.Opacity = Dostepna ? 1.0 : 0.5;
    }

    public int Rzut()
    {
        if (!Dostepna)
        {
            return LiczbaOczek;
        }

        LiczbaOczek = Random.Shared.Next(1, 7);
        obraz.Source = $"kosc{LiczbaOczek}.png";

        return LiczbaOczek;
    }
}

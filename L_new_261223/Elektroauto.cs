using System;
using System.Collections.Generic;
using System.Text;

namespace L_new_261223;

public class Elektroauto : Pkw
{
    private int reichweite;

    public int Reichweite
    {
        get
        {
            return reichweite;
        }
        set
        {
            if (value < 100 || value > 800)
            { 
                throw new ArgumentException("Reichweite muss zwischen 100 und 800 liegen");
            }
            reichweite = value;
        }
    }

    public Elektroauto(int reichweite, decimal grundpreis, String kennzeichen, String marke, DateTime erstzulassung) : base(grundpreis, kennzeichen, marke, erstzulassung)
    {
        Reichweite = reichweite;
    }

    public override decimal Tagespreis()
    {
        return Grundpreis * 0.9m;
    }

    public String ToString()
    {
        return $"Reichweite: {Reichweite}, Grundpreis: {Grundpreis}, Kennzeichen: {Kennzeichen}, Marke: {Marke}, Erstzulassung: {Erstzulassung}";
    }

    public void PrintInfo()
    {
        Console.WriteLine(ToString());
    }

}

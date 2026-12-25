using System;
using System.Collections.Generic;
using System.Text;

namespace L_new_261223;

public class Pkw : Fahrzeug
{
    private decimal grundpreis;

    public decimal Grundpreis
    {
        get 
        { 
            return grundpreis; 
        }
        set
        {
            if(value <= 0)
            {
                throw new ArgumentException("value ist 0 oder kleiner 0");
            }
            grundpreis = value;
        }
    }

    public Pkw(decimal grundpreis, String kennzeichen, String marke, DateTime erstzulassung) : base(kennzeichen,marke,erstzulassung)
    {
        Grundpreis = grundpreis;
    }


    public override decimal Tagespreis()
    {
        return Grundpreis;
    }

    public String ToString()
    {
        return $"Grundpreis: {Grundpreis}, Kennzeichen: {Kennzeichen}, Marke: {Marke}, Erstzulassung: {Erstzulassung}";
    }

    public void PrintInfo()
    {
        Console.WriteLine(ToString());
    }
}


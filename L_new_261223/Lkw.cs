using System;
using System.Collections.Generic;
using System.Text;

namespace L_new_261223;

public class Lkw : Fahrzeug
{
    private decimal nutzlast;

    public decimal Nutzlast
    {
        get
        {
            return nutzlast;
        }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("value ist 0 oder kleiner 0");
            }
            nutzlast = value;
        }
    }

    private decimal preisProTonne;

    public decimal PreisProTonne
    {
        get
        {
            return preisProTonne;
        }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("value ist 0 oder kleiner 0");
            }
            preisProTonne = value;
        }
    }

    public Lkw(decimal nutzlast, decimal preisProTonne, String kennzeichen, String marke, DateTime erstzulassung) : base(kennzeichen, marke, erstzulassung)
    {
        Nutzlast = nutzlast;
        PreisProTonne = preisProTonne;
    }


    public override decimal Tagespreis()
    {
        return Nutzlast * PreisProTonne;
    }

    public String ToString()
    {
        return $"Nutzlast: {Nutzlast}, PreisProTonne: {PreisProTonne}, Kennzeichen: {Kennzeichen}, Marke: {Marke}, Erstzulassung: {Erstzulassung}";
    }

}

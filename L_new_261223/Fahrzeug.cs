using System;
using System.Collections.Generic;
using System.Text;

namespace L_new_261223;

public abstract class Fahrzeug
{
    private String kennzeichen;

    private String marke;

    private DateTime erstzulassung;


    public String Kennzeichen 
    { 
        get
        {
            return kennzeichen;
        }
        set
        {
            if (value.Length < 4 || value.Length > 9)
            {
                throw new ArgumentException("Kennzeichen nicht zwischen 4 und 9 Zeichen lang");
            }
            kennzeichen = value;
        }
    }

    public String Marke 
    { 
        get
        {
            return marke;
        }
        set
        {
            if (value.Length <= 0)
            {
                throw new ArgumentException("Marke Name ist nicht da");
            }
            marke = value;
        }
    }

    public DateTime Erstzulassung 
    {
        get
        {
            return erstzulassung;
        }
        set
        {
            if (value.Year <= 1900 || value > DateTime.Now)
            {
                throw new ArgumentException("Erstzulassung ist gültig");
            }
            erstzulassung = value;
        }
    }

    public Fahrzeug(String kennzeichen, String marke, DateTime erstzulassung) 
    { 
        Kennzeichen = kennzeichen;
        Marke = marke;
        Erstzulassung = erstzulassung;
    }

    public abstract decimal Tagespreis();


    public String ToString()
    {
        return $"Kennzeichen: {Kennzeichen}, Marke: {Marke}, Erstzulassung: {Erstzulassung}";
    }

    public void PrintInfo()
    {
        Console.WriteLine(ToString());
    }


    // override object.Equals
    public override bool Equals(object obj)
    {
        if (obj is not Fahrzeug anderes) 
        {
            return false;
        }

        return string.Equals(Kennzeichen,anderes.Kennzeichen,StringComparison.OrdinalIgnoreCase);
    }

    // override object.GetHashCode
    public override int GetHashCode()
    {
        return StringComparer.OrdinalIgnoreCase.GetHashCode(Kennzeichen);
    }

    public static bool operator ==(Fahrzeug a, Fahrzeug b)
    {
        return Equals(a, b);
    }

    public static bool operator !=(Fahrzeug a, Fahrzeug b)
    {
        return !Equals(a, b);
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace L_new_261223;

public class Kleinbus : Pkw
{
    private int sitzplaetze;

    public int Sitzplaetze
    {
        get
        {
            return sitzplaetze;
        }
        set
        {
            if (value < 6 || value > 9)
            {
                throw new ArgumentException("value ist nicht zwischen 6 und 9");
            }
            sitzplaetze = value;
        }
    }

    public Kleinbus(int sitzplaetze, decimal grundpreis, String kennzeichen, String marke, DateTime erstzulassung) : base(grundpreis, kennzeichen, marke, erstzulassung)
    {
        Sitzplaetze = sitzplaetze;
    }

    public override decimal Tagespreis()
    {
        if (Sitzplaetze > 5) 
        {
            return Grundpreis + (Sitzplaetze - 5) * 8;
        }
        return Grundpreis;
    }

}

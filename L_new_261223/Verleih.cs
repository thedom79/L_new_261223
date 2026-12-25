using System;
using System.Collections.Generic;
using System.Text;

namespace L_new_261223;

public class Verleih
{
    private List<Fahrzeug> fahrzeuge = new List<Fahrzeug>();

    public IReadOnlyList<Fahrzeug> Fahrzeuge => fahrzeuge.AsReadOnly();

    public bool Aufnehmen(Fahrzeug neu)
    {
        if (fahrzeuge.Contains(neu))
        {
            return false;
        }
        else
        {
            fahrzeuge.Add(neu);
            return true;
        }
    }

    public bool Ausscheiden(string kennzeichen)
    {
        Fahrzeug gefundenes = null;

        foreach (var f in fahrzeuge)
        {
            if (f.Kennzeichen.Equals(kennzeichen))
            {
                gefundenes = f;
            }
        }

        if (gefundenes != null)
        {
            fahrzeuge.Remove(gefundenes);
            return true;
        }
        return false;        
    }

    public int AlteAusscheiden(DateTime stichtag)
    {
        return fahrzeuge.RemoveAll(f => f.Erstzulassung < stichtag);
    }


    public List<Fahrzeug> GetFahrzeuge(decimal maxTagespreis)
    {
        List<Fahrzeug> gueltigeFahrzeuge = new List<Fahrzeug>();

        foreach (Fahrzeug f in fahrzeuge)
        {
            if (f.Tagespreis() < maxTagespreis)
            {
                gueltigeFahrzeuge.Add(f);
            }
        }

        return gueltigeFahrzeuge;
    }


    public List<Fahrzeug> GetFahrzeuge(bool nurElektro)
    {
        List<Fahrzeug> elektroFahrzeuge = new List<Fahrzeug>();

        foreach (Fahrzeug f in fahrzeuge)
        {
            if (f is Elektroauto)
            {
                elektroFahrzeuge.Add(f);
            }
        }

        if(nurElektro)
        {
            return elektroFahrzeuge;
        }
        else
        {
            return fahrzeuge;
        }
    }


    public Fahrzeug? SucheMarke(string marke)
    {
        foreach (Fahrzeug f in fahrzeuge)
        {
            if (f.Marke == marke)
            {
                return f;
            }
        }
        return null;
    }
}

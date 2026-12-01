using System;
using System.Collections.Generic;

class Ukol
{
    public int Id { get; set; }
    public DateTime Datum { get; set; }
    public string Text { get; set; }
    public DateTime DoKdy { get; set; }
    public bool Splneno { get; set; }
    
    public Ukol(int id, string text, DateTime doKdy)
    {
        Id = id;
        Datum = DateTime.Now;
        Text = text;
        DoKdy = doKdy;
        Splneno = false;
    }
    
    public virtual void Vypis()
    {
        Console.WriteLine($"[{Id}] {Text}");
        Console.WriteLine($"    Vytvořeno: {Datum:dd.MM.yyyy}");
        Console.WriteLine($"    Splnit do: {DoKdy:dd.MM.yyyy}");
        Console.WriteLine($"    Splněno:    {(Splneno ? "ano" : "ne")}");
    }
}

class DulezityUkol : Ukol
{
    public DulezityUkol(int id, string text, DateTime doKdy)
        : base(id, text, doKdy)
    {
    }
        
    public override void Vypis()
    {
        Console.WriteLine("!!! DŮLEŽITÝ ÚKOL !!!");
        base.Vypis();
    }
}

class Zaznamnik
{
    private List<Ukol> ukoly = new List<Ukol>();
    
    public void Pridat(Ukol ukol)
    {
        ukoly.Add(ukol);
    }
    
    public void VypsatVsechny()
    {
        Console.WriteLine("=== Zápisník úkolů ===");
        foreach (var u in ukoly)
        {
          u.Vypis();
          Console.WriteLine();
        }
    }
    
    public bool ZmenitStav(int id, bool splneno)
    {
        var ukol = ukoly.Find(u => u.Id == id);
        if(ukol == null)
        {
            return false;
        }
        ukol.Splneno = splneno;
        return true;
    }
    
    public bool Odstranit(int id)
    {
        var ukol = ukoly.Find(u => u.Id == id);
        if(ukol == null)
        {
            return false;
        }
        return ukoly.Remove(ukol);
    }
}





class Program
{
  static void Main()
  {
        var zaznamnik = new Zaznamnik();
      
        zaznamnik.Pridat(new Ukol(1, "Udělat domácí úkol", new DateTime(2026, 12, 10)));
        zaznamnik.Pridat(new DulezityUkol(2, "Odevzdat prezentaci", new DateTime(2026, 12, 5)));
        zaznamnik.Pridat(new Ukol(3, "odevzdat Projekt", new DateTime(2026, 12, 23)));
        
        Console.WriteLine("--- Po přidání úkolů ---");
        zaznamnik.VypsatVsechny();
        
        Console.WriteLine("--- Úkol 2 označen jako splněný ---");
        zaznamnik.ZmenitStav(2, true);
        zaznamnik.VypsatVsechny();
        
        Console.WriteLine("--- Úkol 1 odstraněn ---");
        zaznamnik.Odstranit(1);
        zaznamnik.VypsatVsechny();
        
        Console.WriteLine("--- Pokus o odstranění neexistujícího úkolu ---");
        bool ok = zaznamnik.Odstranit(99);
        Console.WriteLine(ok ? "Odstraněno" : "Úkol s tímto Id neexistuje.");
      
  }
}
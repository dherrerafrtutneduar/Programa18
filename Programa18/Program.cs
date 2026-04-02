using System.Globalization;

namespace Programa18;

class Program
{
    

    static private DateTime _ahora = DateTime.Now;

    static void Main(string[] args)
    {
        // Cambiamos la cultura para ver la diferencia (Español de España)
        var culturaEs = new CultureInfo("es-ES");
        CultureInfo.CurrentCulture = culturaEs;

        Console.WriteLine($"""
            ====================================================
            FORMATOS DE FECHA ESTÁNDAR (Cultura: {culturaEs.Name})
            ====================================================
            
            1. FECHA CORTA (:d):       {_ahora:d}
            2. FECHA LARGA (:D):       {_ahora:D}
            3. TIEMPO CORTO (:t):      {_ahora:t}
            4. TIEMPO LARGO (:T):      {_ahora:T}
            5. COMPLETO CORTO (:f):    {_ahora:f}
            6. COMPLETO LARGO (:F):    {_ahora:F}
            7. MES Y DÍA (:m):         {_ahora:m}
            8. FORMATO SORTABLE (:s):  {_ahora:s} (Ideal para DBs o JSON)
            ====================================================
            """);
    }

}

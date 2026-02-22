//namespace ConsoleApp1
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//        }
//    }
//}


//class Program
//{
//    static void Main()
//    {
//        Console.Write("Monto del préstamo: ");
//        decimal monto = decimal.Parse(Console.ReadLine());

//        Console.Write("Tasa anual (%): ");
//        decimal tasaAnual = decimal.Parse(Console.ReadLine());

//        Console.Write("Plazo en meses: ");
//        int plazo = int.Parse(Console.ReadLine());

//        decimal tasaMensual = tasaAnual / 12m / 100m;

//        decimal potencia = (decimal)Math.Pow((double)(1 + tasaMensual), plazo);
//        decimal cuota = monto * (tasaMensual * potencia) / (potencia - 1);
//        cuota = Math.Round(cuota, 2);

//        decimal saldo = monto;

//        Console.WriteLine("\nCuota | Pago | Interés | Capital | Saldo");

//        for (int i = 1; i <= plazo; i++)
//        {
//            decimal interes = Math.Round(saldo * tasaMensual, 2);
//            decimal capital = Math.Round(cuota - interes, 2);
//            saldo = Math.Round(saldo - capital, 2);

//            if (saldo < 0)
//                saldo = 0;

//            Console.WriteLine($"{i} | {cuota:N2} | {interes:N2} | {capital:N2} | {saldo:N2}");
//        }
//    }
//}



using System;
using Spectre.Console; // Asegúrate que esta línea no tenga raya roja

namespace ConsoleApp1
{
    class Program
    {
        // Variables de clase para que todos los métodos las vean
        static decimal monto;
        static decimal tasaAnual;
        static int plazo;

        static void Main(string[] args)
        {
            try
            {
                // 1. Configuración inicial
                Console.Title = "Sistema de Amortización";

                // 2. Llamada a los métodos (Orden lógico)
                MostrarEncabezado();
                CapturarDatos();


                // Calculamos e imprimimos en un solo flujo para evitar errores de redondeo
                GenerarTablaResultados();

                AnsiConsole.MarkupLine("\n[bold yellow]Proceso finalizado con éxito.[/]");
            }
            catch (Exception ex)
            {
                // Si algo falla, esto te dirá EXACTAMENTE qué pasó
                AnsiConsole.WriteException(ex);
            }

            Console.WriteLine("\nPresione cualquier tecla para cerrar...");
            Console.ReadKey();
        }

        // METODO 1: Responsabilidad Visual
        static void MostrarEncabezado()
        {
            AnsiConsole.Clear();

            // Cambiamos el Rule complejo por uno más directo
            var regla = new Rule("[yellow]TABLA DE AMORTIZACIÓN[/]");
            regla.Style = Style.Parse("grey");
            // Eliminamos el .LeftAligned() que está dando el error de compilación

           // Esto sucede porque en la versión de Spectre.Console para .NET Framework, el método.LeftAligned() a veces tiene conflictos con el objeto Rule.

            //tatic void MostrarEncabezado()
            //{
            //    AnsiConsole.Clear();
            //    AnsiConsole.Write(
            //        new Rule("[yellow]TABLA DE AMORTIZACIÓN (SISTEMA FRANCÉS)[/]")
            //        .RuleStyle("grey")
            //        .LeftAligned());
            //    Console.WriteLine();
            //}
            //AnsiConsole.Write(regla);

            Console.WriteLine();
        }

        // METODO 2: Captura de datos
        static void CapturarDatos()
        {
            // Spectre.Console maneja la validación automáticamente
            monto = AnsiConsole.Ask<decimal>("Monto del préstamo [green]$[/]:");
            tasaAnual = AnsiConsole.Ask<decimal>("Tasa de interés anual [green]%[/]:");
            plazo = AnsiConsole.Ask<int>("Plazo en [green]meses[/]:");
        }

        // METODO 3: Lógica de alculo y Presentación
        static void GenerarTablaResultados()
        {
            // Creamos la tabla de Spectre
            var tabla = new Table();
            tabla.Border(TableBorder.Rounded);
            tabla.AddColumn("[blue]Mes[/]");
            tabla.AddColumn("[blue]Cuota[/]");
            tabla.AddColumn("[blue]Interés[/]");
            tabla.AddColumn("[blue]Capital[/]");
            tabla.AddColumn("[blue]Saldo[/]");

            // Logica financiera
            decimal tasaMensual = (tasaAnual / 100) / 12;
            double factor = Math.Pow((double)(1 + tasaMensual), plazo);
            decimal cuota = monto * (tasaMensual * (decimal)factor) / ((decimal)factor - 1);

            decimal saldoRestante = monto;

            for (int i = 1; i <= plazo; i++)
            {
                decimal interesMes = Math.Round(saldoRestante * tasaMensual, 2);
                decimal capitalMes = Math.Round(cuota - interesMes, 2);
                saldoRestante = Math.Round(saldoRestante - capitalMes, 2);

                // Ajuste de último mes
                if (i == plazo)
                {
                    capitalMes += saldoRestante;
                    saldoRestante = 0;
                }

                // Agregamos la fila a la tabla con colores
                tabla.AddRow(
                    i.ToString(),
                    $"{cuota:N2}",
                    $"[red]{interesMes:N2}[/]",
                    $"[green]{capitalMes:N2}[/]",
                    $"[bold white]{Math.Abs(saldoRestante):N2}[/]"
                );
            }

            // Dibujar la tabla en la consola
            AnsiConsole.Write(tabla);
        }
    }
}
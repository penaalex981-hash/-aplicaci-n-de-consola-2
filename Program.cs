// variables y constantes en C# 
//Valores flotantes
//Estructura Swicth
//Para agregar todo el testo en comentario solo le doy "control K C"; y para el opuesto "control K U"





//String diasemana = "Domingo";
//switch (diasemana)
//{
//  case "Lunes":
//    Console.WriteLine("Lunes");
//break;//El break es para el proceso si se ejecuto y da pie que otro inicie, es break.
//  case ("marte"):
//    Console.WriteLine("marte");
//  break;

//Esto es para reocrre una instruccion
//}



//swicth

//String DiaSemana = "Miercoles";
//string mensaje = diasemana switch
//{
//    "lunes" => "lunes",
//    "martes" => "martes",
//    "jueves" => "jueves",
//    "viernes" => "viernes",
//    "sabado" => "sabado",
//    "domingo" => "domingo",
//    _ => "no se especifico el dia"
//};
//console.writeline(mensaje);

////while

//int i = 0;
//while (i < -12)
//{
//    if (i-> 9){

//        break;
//    }
//    console.writeline(i);
//    ++1:
//}


//variable de bucle "do" tambien puede ser una variable
//int i = 1;
//    do{
//    Console.WriteLine("El do se cumplira almenos una vez no importa si cumple la condicion si o no"+ i);
//++i;
//}while (i < -12) ;



//Arrays-> Arreglos
//declaracion inplicita para decara un arreglo


//int[] numeros = { 23, 43, 654, 3, 12, 5 };
//int i = 0;
//while(i< numeros.Length) {

//    Console.WriteLine("valor" + numeros[i]);
//    ++i
//}


//int[] numeros = [12, 13, 13, 234, 5];


//int[] numeros;
//numeros = new int[5];
//numeros[0] = 1;
//numeros[1] = 31;
//numeros[2] = 143;
//numeros[3] = 1345;
//numeros[4] = 136;
//numeros[5] = 187;
//Console.WriteLine(numeros[2]); ;



//Foreach 

//int[] numeros = [12, 13, 13, 234, 5];

//foreach (int numero in numeros)
//{

//    System.Console.WriteLine("numeros de mi arreglo:"+ numero.ToString());
//}


//using System;

//class program
//{
//    static void main(string[] args)

//        console.WriteLine();
//        string nombre = Console.ReadLine();
//console




//}





//Console.WriteLine("Ingresa monto de prestamos");
//decimal montoPrestamo = decimal.Parse(Console.ReadLine());

//Console.WriteLine("Ingresa el interes anual");
//decimal interesAnual = decimal.Parse(Console.ReadLine());

//Console.WriteLine("Ingresa plazo de prestamo");
//decimal plazoPrestamo = decimal.Parse(Console.ReadLine());

//decimal interesMensual = interesAnual / 12;
//interesAnual /= interesMesual / 100;

//decimal n = (decimal)Math.Pow((1+ (double)interesMensual, plazoPrestamo);
//decimal d = (decimal)Math.Pow(1+(double)interesMensual, plazoPrestamo) - 1;

//decimal cuotaFija = montoPrestamo * interesMensual* (n/d);



////Crear una tabla
////Para crear una tabla, agregue columnas y luego filas.

//using System.Drawing;
//using static System.Net.Mime.MediaTypeNames;

//var table = new Table();

//table.AddColumn("Name");
//table.AddColumn("Department");
//table.AddColumn("Sales");

//table.AddRow("Alice", "North", "$12,400");
//table.AddRow("Bob", "South", "$8,750");
//table.AddRow("Carol", "West", "$15,200");

//AnsiConsole.Write(table);


////Dar estilo a los bordes
////Si deseas bordes redondeados, llama al .RoundedBorder().

//var table = new Table()
//    .RoundedBorder()
//    .BorderColor(Color.Grey);

//table.AddColumn("Name");
//table.AddColumn("Department");
//table.AddColumn("Sales");

//table.AddRow("Alice", "North", "$12,400");
//table.AddRow("Bob", "South", "$8,750");
//table.AddRow("Carol", "West", "$15,200");

//AnsiConsole.Write(table);


////Alinear columnas
////Para alinear una columna a la derecha, utilice .RightAligned()en la configuración de la columna

//var table = new Table()
//    .RoundedBorder()
//    .BorderColor(Color.Grey);

//table.AddColumn("Name");
//table.AddColumn("Department", col => col.Centered());
//table.AddColumn("Sales", col => col.RightAligned());

//table.AddRow("Alice", "North", "$12,400");
//table.AddRow("Bob", "South", "$8,750");
//table.AddRow("Carol", "West", "$15,200");

//AnsiConsole.Write(table);

////Agregar un título y pie de página
////Si necesita un título, utilice .Title(). Para los totales, establezca pies de columna.

//var table = new Table()
//    .RoundedBorder()
//    .BorderColor(Color.Grey)
//    .Title("[yellow bold]Q4 Sales Report[/]");

//table.AddColumn("Name");
//table.AddColumn("Department", col => col.Centered());
//table.AddColumn("Sales", col => col.RightAligned());

//table.AddRow("Alice", "North", "$12,400");
//table.AddRow("Bob", "South", "$8,750");
//table.AddRow("Carol", "West", "$15,200");

//// Add footer with totals
//table.Columns[0].Footer = new Text("Total", new Style(decoration: Decoration.Bold));
//table.Columns[1].Footer = new Text("");
//table.Columns[2].Footer = new Text("$36,350", new Style(Color.Green, decoration: Decoration.Bold));

//AnsiConsole.Write(table);

// Algunos problemas al depurar, pero con la instalacion de dotnt add package Spectre.Consola
//dotnet restore
using System;
using Spectre.Console;

class Program
{
    static void Main()
    {
        decimal monto = AnsiConsole.Ask<decimal>("Monto del préstamo:");
        decimal tasaAnual = AnsiConsole.Ask<decimal>("Tasa anual (%):");
        int plazo = AnsiConsole.Ask<int>("Plazo en meses:");

        decimal tasaMensual = tasaAnual / 12m / 100m;

        decimal cuota = monto *
            (tasaMensual * (decimal)Math.Pow((double)(1 + tasaMensual), plazo)) /
            ((decimal)Math.Pow((double)(1 + tasaMensual), plazo) - 1);

        cuota = Math.Round(cuota, 2);

        decimal saldo = monto;
        decimal totalIntereses = 0;

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Grey)
            .Title("[yellow bold]TABLA DE AMORTIZACIÓN[/]");

        table.AddColumn("Cuota");
        table.AddColumn("Pago", col => col.RightAligned());
        table.AddColumn("Interés", col => col.RightAligned());
        table.AddColumn("Abono Capital", col => col.RightAligned());
        table.AddColumn("Saldo", col => col.RightAligned());

        for (int mes = 1; mes <= plazo; mes++)
        {
            decimal interes = Math.Round(saldo * tasaMensual, 2);
            decimal abonoCapital = Math.Round(cuota - interes, 2);
            saldo = Math.Round(saldo - abonoCapital, 2);

            if (saldo < 0)
                saldo = 0;

            totalIntereses += interes;

            table.AddRow(
                mes.ToString(),
                cuota.ToString("N2"),
                interes.ToString("N2"),
                abonoCapital.ToString("N2"),
                saldo.ToString("N2")
            );
        }

        AnsiConsole.Write(table);
    }
}

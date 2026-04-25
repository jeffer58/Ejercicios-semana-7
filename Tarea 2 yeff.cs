using System;
class Operaciones
{public string Modelo;
 public string Codigo;
    public Operaciones(string modelo, string codigo)
    {Modelo = modelo;
     Codigo = codigo; }
    public double Suma(double x, double y)
    { return x + y;}
    public double Resta(double x, double y)
    { return x - y; }
    public double Multiplicacion(double x, double y)
    {return x * y;}
    public double Division(double x, double y)
    {
        if (y == 0)
        {
            Console.WriteLine("Error: división entre cero");
            return 0;}
        return x / y;1}}
class OperacionesAvanzadas : Operaciones
{
    public OperacionesAvanzadas(string modelo, string codigo) : base(modelo, codigo)
    public double Potencia(double num, double exp)
    { return Math.Pow(num, exp);
    public double RaizCuadrada(double num)
    {return Math.Sqrt(num);}
    public double Residuo(double x, double y)
    { return x % y;}
    public double LogaritmoBase10(double num)
    { return Math.Log10(num);}
class Programa
{   static void Main()
    {Operaciones op = new Operaciones("Modelo A", "001");
     Console.WriteLine("Suma: " + op.Suma(8, 2))
     OperacionesAvanzadas op2 = new OperacionesAvanzadas("Modelo Pro", "002");
     Console.WriteLine("Potencia: " + op2.Potencia(3, 2));
     Console.WriteLine("Raíz: " + op2.RaizCuadrada(25)); }}
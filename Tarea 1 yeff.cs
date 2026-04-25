using System;
interface IAlerta
{void Enviar();}
class AlertaCorreo : IAlerta
{private string correo;
    public AlertaCorreo(string correo)
    {this.correo = correo;}
    public void Enviar()
    {Console.WriteLine("Correo enviado a: " + correo);}}
class AlertaWhatsApp : IAlerta
{private string telefono;
    public AlertaWhatsApp(string telefono)
    {this.telefono = telefono; }
    public void Enviar()
    { Console.WriteLine("Mensaje de WhatsApp enviado a: " + telefono); }}
class AlertaSMS : IAlerta
{private string telefono;
    public AlertaSMS(string telefono)
    {this.telefono = telefono;}
    public void Enviar()
    {Console.WriteLine("SMS enviado al número: " + telefono); }}
class Progr
{
    static void Main()
    {   IAlerta a1 = new AlertaCorreo("Fredjeff@gmail.com");
        IAlerta a2 = new AlertaWhatsApp("123456");
        IAlerta a3 = new AlertaSMS("123456");
        a1.Enviar();
        a2.Enviar();
        a3.Enviar();}}
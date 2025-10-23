/*using System;
using System.Collections.Generic;
public interface IPago
{
    void RealizarPago(double monto);
}
public class PagoTarjeta : IPago
{
    public void RealizarPago(double monto)
    {
        Console.WriteLine($"Pago de Q{monto} realizado con TARJETA.");
    }
}
public class PagoEfectivo : IPago
{
    public void RealizarPago(double monto)
    {
        Console.WriteLine($"Pago de Q{monto} realizado en EFECTIVO.");
    }
}
public class PagoPayPal : IPago
{
    public void RealizarPago(double monto)
    {
        Console.WriteLine($"Pago de Q{monto} realizado con PAYPAL.");
    }
}
public class SistemaDePagos
{
    private IPago metodoPago;

    public SistemaDePagos(IPago pago)
    {
        metodoPago = pago;
    }

    public void ProcesarPago(double monto)
    {
        metodoPago.RealizarPago(monto);
    }
}
public class Program
{
    public static void Main()
    {
        SistemaDePagos pago1 = new SistemaDePagos(new PagoTarjeta());
        pago1.ProcesarPago(150.75);

        SistemaDePagos pago2 = new SistemaDePagos(new PagoEfectivo());
        pago2.ProcesarPago(80.00);

        SistemaDePagos pago3 = new SistemaDePagos(new PagoPayPal());
        pago3.ProcesarPago(250.00);
    }
}


/*using System;


public interface IImprimible
{
    void Imprimir();
}
public class Factura : IImprimible
{
    public void Imprimir()
    {
        Console.WriteLine("Imprimiendo Factura: Detalle de compra con total a pagar.");
    }
}
public class Reporte : IImprimible
{
    public void Imprimir()
    {
        Console.WriteLine("Imprimiendo Reporte: Resumen de ventas del mes.");
    }
}
public class Etiqueta : IImprimible
{
    public void Imprimir()
    {
        Console.WriteLine("Imprimiendo Etiqueta: Código de barras y nombre del producto.");
    }
}
public class ProgramaImpresion
{
    public static void Main()
    {
        IImprimible f = new Factura();
        IImprimible r = new Reporte();
        IImprimible e = new Etiqueta();

        f.Imprimir();
        r.Imprimir();
        e.Imprimir();
    }
}


/*using System;

public interface IAutenticable
{
    bool Autenticar(string usuario, string contraseña);
}

public class UsuarioWeb : IAutenticable
{
    public bool Autenticar(string usuario, string contraseña)
    {
        if (usuario == "cliente" && contraseña == "1234")
        {
            Console.WriteLine("Usuario Web autenticado correctamente.");
            return true;
        }
        Console.WriteLine("Error: credenciales incorrectas (Usuario Web).");
        return false;
    }
}

public class Administrador : IAutenticable
{
    public bool Autenticar(string usuario, string contraseña)
    {
        if (usuario == "admin" && contraseña == "adminpass")
        {
            Console.WriteLine("Administrador autenticado correctamente.");
            return true;
        }
        Console.WriteLine("Error: credenciales incorrectas (Administrador).");
        return false;
    }
}

public class Invitado : IAutenticable
{
    public bool Autenticar(string usuario, string contraseña)
    {
        Console.WriteLine("El invitado no requiere autenticación. Acceso limitado concedido.");
        return true;
    }
}

public class SistemaLogin
{
    public static void Main()
    {
        IAutenticable user = new UsuarioWeb();
        user.Autenticar("cliente", "1234");

        IAutenticable admin = new Administrador();
        admin.Autenticar("admin", "adminpass");

        IAutenticable invitado = new Invitado();
        invitado.Autenticar("", "");
    }
}
*/
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
internal class Program
{
    private static void Main(string[] args)
    {
        List<Dispositivo> stock = new List<Dispositivo>();
        LeerInformacion(stock);
        int opcion;

        do
        {
            Console.Write("=== TecnoRepair ===\n" +
                          "1. Agregar dispositivo\n" +
                          "2. Listar dispositivos\n" +
                          "3. Filtrar dispositivos\n" +
                          "4. Costo de reparaciones pendientes\n" +
                          "5. Salir\n" +
                          "Opcion: ");
            VerificarEntero(out opcion);

            switch(opcion)
            {
                case 1:
                    AgregarDispositivo(stock);
                    Console.WriteLine("\nDispositivo agregado exitosamente\n");
                    break;
                case 2:
                    ListarDispositivos(stock);
                    break;
                case 3:
                    FiltrarDispositivos(stock);
                    break;
                case 4:
                    CalcularCostosReparacion(stock);
                    break;
                case 5:
                    Console.WriteLine("\nSaliendo del programa...\n");
                    GuardarInformacion(stock);
                    break;
                default:
                    Console.WriteLine("\nIngreso invalido\n");
                    break;
            }
        } while (opcion != 5);
    }

    static void VerificarEntero(out int numero)
    {
        bool ok;

        do
        {
            ok = int.TryParse(Console.ReadLine(), out numero);

            if (!ok)
            {
                Console.Write("Error al ingresar, vuelva a intentar: ");
            }
        } while (!ok);
    }

    static void VerificarDecimal(out double numero)
    {
        bool ok;

        do
        {
            ok = double.TryParse(Console.ReadLine(), out numero);

            if (!ok)
            {
                Console.Write("Error al ingresar, vuelva a intentar: ");
            }
        } while (!ok);
    }

    static void VerificarString(out string palabra)
    {
        do
        {
            palabra = Console.ReadLine() ?? "";

            if (palabra == null || palabra == "")
            {
                Console.Write("Error al ingresar, vuelva a intentar: ");
            }
        } while (palabra == null || palabra == "");
    }

    static void VerificarBool(out string respuesta, out bool decision)
    {
        decision = false;

        do
        {
            VerificarString(out respuesta);
            if (respuesta.ToLower() == "si")
            {
                decision = true;
            }
            else if (respuesta.ToLower() == "no")
            {
                decision = false;
            }
            else
            {
                Console.Write("\nIngreso invalido. Palabras clave SI o NO: ");
            }
        } while (respuesta.ToLower() != "si" && respuesta.ToLower() != "no");
    }

    static void AgregarDispositivo(List<Dispositivo> listado)
    {
        Console.Write("\nMarca del dispositivo: ");
        string marcaAux;
        VerificarString(out marcaAux);
        Console.Write("Modelo: ");
        string modeloAux;
        VerificarString(out modeloAux);
        Console.Write("Precio: ");
        double precioAux;
        VerificarDecimal(out precioAux);
        Console.Write("El dispositivo tiene daños a reparar?: ");
        string respuesta;
        bool repararAux;
        VerificarBool(out respuesta, out repararAux);
        
        Console.Write("Qué tipo de dispositivo desea registrar? (CELULAR o LAPTOP): ");
        string tipoDispositivo;
        do
        {
            VerificarString(out tipoDispositivo);
            if (tipoDispositivo.ToLower() != "celular" && tipoDispositivo.ToLower() != "laptop")
            {
                Console.Write("\nIngreso invalido. Palabras clave CELULAR o LAPTOP: ");
            }
        } while (tipoDispositivo.ToLower() != "celular" && tipoDispositivo.ToLower() != "laptop");
        
        if (tipoDispositivo.ToLower() == "celular")
        {
            Console.Write("Ingrese el tamaño de la pantalla (px): ");
            int tamanoPantallaAux;
            VerificarEntero(out tamanoPantallaAux);
            Console.Write("Indique versión de Android: ");
            string versionAndroidAux;
            VerificarString(out versionAndroidAux);
            Celular dispositivoNuevo = new Celular(marcaAux, modeloAux, precioAux, repararAux, tamanoPantallaAux, versionAndroidAux);
            listado.Add(dispositivoNuevo);
        }
        if (tipoDispositivo.ToLower() == "laptop")
        {
            Console.Write("Ingrese el modelo del procesador: ");
            string procesadorAux;
            VerificarString(out procesadorAux);
            Console.Write("Indique la cantidad de memoria RAM: ");
            int ramAux;
            VerificarEntero(out ramAux);
            Console.Write("Indique el almacenamiento: ");
            int almacenamientoAux;
            VerificarEntero(out almacenamientoAux);
            Laptop dispositivoNuevo = new Laptop(marcaAux, modeloAux, precioAux, repararAux, procesadorAux, ramAux, almacenamientoAux);
            listado.Add(dispositivoNuevo);
        }

    }

    static void RecorrerCOL(IEnumerable<Dispositivo> coleccion)
    {
        foreach (Dispositivo item in coleccion)
        {
            if (item.Reparar)
            {
                item.ObtenerDetalle();
                Console.WriteLine($"Costo de reparación: {item.CalcularCostoReparacion():C}");
            }
            else
            {
                item.ObtenerDetalle();
            }
        }
    }
    static void ListarDispositivos(List<Dispositivo> listado)
    {
        if (listado == null || listado.Count == 0)
        {
            Console.WriteLine("\nNo se han registrado dispositivos\n");
        }
        else
        {
            var dispositivosLista = from ejemplar in listado
                                    select ejemplar;

            RecorrerCOL(dispositivosLista);
        }
    }
    static void FiltrarDispositivos(List<Dispositivo> listado)
    {
        if (listado == null || listado.Count == 0)
        {
            Console.WriteLine("\nNo se han registrado dispositivos\n");
        }
        else
        {
            Console.Write("Desea filtrar por marca u ordenar por precio? (palabras clave MARCA o PRECIO): ");
            string decisionAux;
            do
            {
                VerificarString(out decisionAux);

                if (decisionAux.ToLower() != "marca" && decisionAux.ToLower() != "precio")
                {
                    Console.Write("\nIngreso invalido. Palabras clave MARCA o PRECIO: ");
                }
            } while (decisionAux.ToLower() != "marca" && decisionAux.ToLower() != "precio");

            if (decisionAux.ToLower() == "marca")
            {
                Console.Write("Qué marca desea buscar en el listado?: ");
                string marcaBuscada;
                VerificarString(out marcaBuscada);

                var dispositivos = from ejemplar in listado
                                   where ejemplar.Marca.ToLower() == marcaBuscada.ToLower()
                                   select ejemplar;

                RecorrerCOL(dispositivos);
            }
            if (decisionAux.ToLower() == "precio")
            {
                var dispositivos = from ejemplar in listado
                                   orderby ejemplar.Precio
                                   select ejemplar;

                RecorrerCOL(dispositivos);
            }
        }
    }

    static void CalcularCostosReparacion(List<Dispositivo> listado)
    {
        if (listado == null || listado.Count() == 0)
        {
            Console.WriteLine("\nNo se han registrado dispositivos\n");
        }
        else
        {
            var dispositivos = from ejemplar in listado
                               where ejemplar.Reparar == true
                               select ejemplar;

            double costoTotal = 0;
            foreach (Dispositivo item in dispositivos)
            {
                costoTotal += item.CalcularCostoReparacion();
            }
            Console.WriteLine($"\nEl costo total de reparaciones es de {costoTotal:C}\n");
        }
    }

    static void GuardarInformacion(List<Dispositivo> listado)
    {
        if (listado != null && listado.Count() > 0)
        {
            try
            {
                var lectura = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(listado, lectura);
                File.WriteAllText("taller.json", json);
                Console.WriteLine("\nArchivo JSON guardado correctamente\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nError al intentar guardar el archivo " + ex.Message);
            }
        }
    }

    static void LeerInformacion(List<Dispositivo> listado)
    {
        try
        {
            if (File.Exists("taller.json"))
            {
                string json = File.ReadAllText("taller.json");
                var lista = JsonSerializer.Deserialize<List<Dispositivo>>(json);
                if (lista != null)
                {
                    listado.AddRange(lista);
                }
            }
        }
        catch(Exception ex)
        {
            Console.WriteLine("\nError al intentar leer el archivo " + ex.Message);
        }
    }
}
public interface IReparable
{
    double CalcularCostoReparacion();
    void ObtenerDetalle();
}

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$Tipo")]
[JsonDerivedType(typeof(Celular), typeDiscriminator: "Celular")]
[JsonDerivedType(typeof(Laptop), typeDiscriminator: "Laptop")]
public abstract class Dispositivo : IReparable
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public double Precio { get; set; }
    public bool Reparar { get; set; }

    public Dispositivo(string marca, string modelo, double precio, bool reparar)
    {
        this.Marca = marca;
        this.Modelo = modelo;
        this.Precio = precio;
        this.Reparar = reparar;
    }

    public double CalcularCostoReparacion()
    {
        return (double) (Precio / 4);
    }

    public virtual void ObtenerDetalle()
    {
        Console.WriteLine($"\nMarca: {Marca}\n" +
                           $"Modelo: {Modelo}\n" +
                           $"Precio: {Precio}\n");
    }

}

public class Celular : Dispositivo
{
    public int TamanoPantalla { get; set; }
    public string VersionAndroid { get; set; }

    public Celular(string marca, string modelo, double precio, bool reparar, int tamanoPantalla, string versionAndroid) : base(marca, modelo, precio, reparar)
    {
        this.TamanoPantalla = tamanoPantalla;
        this.VersionAndroid = versionAndroid;
    }
    public override void ObtenerDetalle()
    {
        Console.WriteLine($"\nMarca: {Marca}\n" +
                           $"Modelo: {Modelo}\n" +
                           $"Precio: {Precio:C}\n" +
                           $"Pantalla: {TamanoPantalla}px\n" +
                           $"Android Versión: {VersionAndroid}\n");
    }

}

public class Laptop : Dispositivo
{
    public string Procesador { get; set; }
    public int MemoriaRam { get; set; }
    public int Almacenamiento { get; set; }

    public Laptop(string marca, string modelo, double precio, bool reparar, string cpu, int ram, int espacio) : base(marca, modelo, precio, reparar)
    {
        this.Procesador = cpu;
        this.MemoriaRam = ram;
        this.Almacenamiento = espacio;
    }

    public override void ObtenerDetalle()
    {
        Console.WriteLine($"\nMarca: {Marca}\n" +
                           $"Modelo: {Modelo}\n" +
                           $"Precio: {Precio:C}\n" +
                           $"Procesador: {Procesador}\n" +
                           $"RAM: {MemoriaRam}gb\n" +
                           $"Almacenamiento: {Almacenamiento}gb\n");
    }
}
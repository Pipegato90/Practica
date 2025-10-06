using System;
using System.Collections.Generic;

class GrafoVuelos
{
    // Diccionario donde clave es ciudad origen y valor es lista de (destino, precio)
    private Dictionary<string, List<(string destino, decimal precio)>> grafo;

    public GrafoVuelos()
    {
        grafo = new Dictionary<string, List<(string, decimal)>>();
    }

    public void AgregarVuelo(string origen, string destino, decimal precio)
    {
        if (!grafo.ContainsKey(origen))
            grafo[origen] = new List<(string, decimal)>();

        grafo[origen].Add((destino, precio));
    }

    public void MostrarVuelos()
    {
        foreach (var origen in grafo.Keys)
        {
            Console.WriteLine($"Desde {origen}:");
            foreach (var vuelo in grafo[origen])
            {
                Console.WriteLine($"  Hacia {vuelo.destino} - Precio: {vuelo.precio} USD");
            }
        }
    }
}  //fin

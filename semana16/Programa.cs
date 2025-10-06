class Program
{
    static void Main()
    {
        var grafoVuelos = new GrafoVuelos();

        grafoVuelos.AgregarVuelo("Quito", "Guayaquil", 80);
        grafoVuelos.AgregarVuelo("Quito", "Cuenca", 60);
        grafoVuelos.AgregarVuelo("Guayaquil", "Quito", 82);
        grafoVuelos.AgregarVuelo("Guayaquil", "Cuenca", 55);

        grafoVuelos.MostrarVuelos();
    }
}
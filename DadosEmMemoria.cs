using LHPets.Models;

namespace LHPets.Data
{
    public static class DadosEmMemoria
    {
        public static List<Cliente> Clientes { get; set; } = new();

        public static List<Pet> Pets { get; set; } = new();
    }
}
namespace OficinaSystem.Application.Common;

// Nomes dos perfis (roles) do sistema
public static class Perfis
{
    public const string Admin = "Admin";
    public const string Mecanico = "Mecanico";
    public const string Cliente = "Cliente";

    public static readonly string[] Todos = { Admin, Mecanico, Cliente };
}

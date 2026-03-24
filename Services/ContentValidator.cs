using Arquitetura.Domain;
using Arquitetura.Interfaces;

namespace Arquitetura.Services;

public class ContentValidator
{
    private readonly List<ISanitizerModule> _modulos = [];

    // Permite que outros paradigmas sejam acoplados à arquitetura O.O.
    public void AdicionarModulo(ISanitizerModule modulo)
    {
        _modulos.Add(modulo);
    }

    // Orquestrar a sanitização
    public void Sanitizar(Post post)
    {
        Console.WriteLine("[Arquiteto] Iniciando fluxo de segurança de dados...");

        foreach (var modulo in _modulos)
        {
            // Delegação de responsabilidade (Encapsulamento de comportamento)
            modulo.Process(post);
        }

        Console.WriteLine("[Arquiteto] Fluxo finalizado. Dados em conformidade.");
    }
}
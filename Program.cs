using Arquitetura.Domain;
using Arquitetura.Services;

class Program
{
    static void Main(string[] args)
    {
        // Dados de Entrada
        var usuario = new Usuario("aluno_tads", "contato@empresa.com.br");
        var post = new Post(usuario, "Este serviço é uma droga, quero meu dinheiro agora!");

        // Instanciando o Orquestrador
        var validador = new ContentValidator();

        // Simulando a entrega técnica dos outros grupos
        // Em um projeto real, aqui seriam classes injetadas via Dependência.
        validador.AdicionarModulo(new MockGrupo1());
        validador.AdicionarModulo(new MockGrupo3());

        // Execução da Arquitetura
        validador.Sanitizar(post);
    }
}

// Exemplos de como os outros grupos se acoplariam à sua arquitetura:
class MockGrupo1 : Arquitetura.Interfaces.ISanitizerModule
{
    public void Process(Post post) => Console.WriteLine("-> Grupo 1: Limpando palavras proibidas via Loop...");
}

class MockGrupo3 : Arquitetura.Interfaces.ISanitizerModule
{
    public void Process(Post post) => Console.WriteLine("-> Grupo 3: Mascarando e-mail via Funções Puras...");
}
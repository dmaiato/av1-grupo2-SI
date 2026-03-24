using Arquitetura.Domain;

namespace Arquitetura.Interfaces;

// O Arquiteto define o contrato, os outros grupos o executam.
public interface ISanitizerModule
{
    void Process(Post post);
}
namespace Arquitetura.Domain;

public class Usuario(string username, string email)
{
    public string Username { get; private set; } = username;
    public string Email { get; private set; } = email;

    // Método para permitir a alteração controlada pelo Arquiteto
    public void UpdateEmail(string newEmail)
    {
        Email = newEmail;
    }
}
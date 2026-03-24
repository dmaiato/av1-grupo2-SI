namespace Arquitetura.Domain;

public class Post(Usuario autor, string comentario)
{
    public Usuario Autor { get; private set; } = autor;
    public string Comentario { get; private set; } = comentario;

    // Método para permitir a alteração controlada pelo Arquiteto
    public void UpdateComentario(string novoComentario)
    {
        Comentario = novoComentario;
    }
}
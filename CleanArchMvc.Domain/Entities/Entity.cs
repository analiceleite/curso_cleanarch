namespace CleanArchMvc.Domain.Entities;

//* A classe abstrata Entity é uma classe base que fornece uma propriedade Id para todas as entidades do domínio. Isso permite que todas as entidades compartilhem a mesma estrutura básica e facilita a implementação de funcionalidades comuns, como persistência e comparação de entidades.

public abstract class Entity
{
    public int Id { get; protected set; }
}

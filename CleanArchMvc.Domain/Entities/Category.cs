using System.Collections.Generic;
using CleanArchMvc.Domain.Entities;
using CleanArchMvc.Domain.Validation;

namespace CleanArchMvc.Domain.Entities;

// * A classe sealed garante isolamento domínio, ou seja, não permite que outras classes herdem dela. Isso é importante para manter a integridade do domínio e evitar alterações indesejadas na lógica de negócios.

public sealed class Category : Entity
{
    public string Name { get; private set; }

    public ICollection<Product> Products { get; private set; }

    public Category(string name)
    {
        ValidateDomain(name);
    }

    public Category(int id, string name)
    {
        DomainExceptionValidation.When(id < 0, "Invalid Id. Id must be greater than 0");
        Id = id;
        ValidateDomain(name);
    }

    public void UpdateCategory(string name)
    {
        ValidateDomain(name);
    }

    public void ValidateDomain(string name)
    {
        DomainExceptionValidation.When(
            string.IsNullOrEmpty(name),
            "Invalid name. Name is required"
        );
        DomainExceptionValidation.When(
            name.Length < 3,
            "Invalid name, too short, minimum 3 characters"
        );
        Name = name;
    }
}

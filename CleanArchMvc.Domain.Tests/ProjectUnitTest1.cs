using System;
using CleanArchMvc.Domain.Entities;
using FluentAssertions;

namespace CleanArchMvc.Domain.Tests;

public class ProjectUnitTest1
{
    [Fact]
    public void CreateProduct_WithValidParameters_ResultObjectValidState()
    {
        Action action = () =>
            new Product(1, "Product Name", "Description valid", 9.99m, 10, "image.png");
        action.Should().NotThrow<CleanArchMvc.Domain.Validation.DomainExceptionValidation>();
    }

    [Fact]
    public void CreateProduct_WithNullImage_NoDomainException()
    {
        Action action = () => new Product(1, "Product Name", "Description valid", 9.99m, 10, null);
        action.Should().NotThrow<NullReferenceException>();
    }

    [Fact]
    public void CreateProduct_WithNullName_ShouldThrowDomainException()
    {
        Action action = () => new Product(1, null, "Description valid", 9.99m, 10, "image.png");
        action
            .Should()
            .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
            .WithMessage("Invalid name. Name is required");
    }

    [Fact]
    public void CreateProduct_WithShortName_ShouldThrowDomainException()
    {
        Action action = () =>
            new Product(1, "ABCSSSS", "Description valid", 9.99m, 10, "image.png");
        action
            .Should()
            .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
            .WithMessage("Invalid name, too short, minimum 3 characters");
    }

    [Fact]
    public void CreateProduct_WithNegativePrice_ShouldThrowDomainException()
    {
        Action action = () => new Product(1, "Product", "Description valid", -1m, 10, "image.png");
        action
            .Should()
            .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
            .WithMessage("Invalid price value");
    }

    [Fact]
    public void CreateProduct_WithNegativeStock_ShouldThrowDomainException()
    {
        Action action = () => new Product(1, "Product", "Description valid", 1m, -5, "image.png");
        action
            .Should()
            .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
            .WithMessage("Invalid stock value");
    }
}

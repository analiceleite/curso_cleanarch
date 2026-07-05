using System;
using CleanArchMvc.Domain.Entities;
using FluentAssertions;

namespace CleanArchMvc.Domain.Tests;

public class CategoryUnitTest1
{
    [Fact(DisplayName = "Create Category with valid state")]
    public void CreateCategory_WithValidParameters_ResultObjectValidState()
    {
        // Arrange
        Action action = () => new Category(1, "Category Name");

        // Act & Assert
        action.Should().NotThrow<CleanArchMvc.Domain.Validation.DomainExceptionValidation>();
    }

    [Fact]
    public void CreateCategory_WithNullName_ShouldThrowDomainException()
    {
        // Arrange
        Action action = () => new Category(1, null);

        // Act & Assert
        action
            .Should()
            .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
            .WithMessage("Invalid name. Name is required");
    }

    [Fact]
    public void CreateCategory_WithShortName_ShouldThrowDomainException()
    {
        // Arrange
        Action action = () => new Category(1, "Ab");

        // Act & Assert
        action
            .Should()
            .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
            .WithMessage("Invalid name, too short, minimum 3 characters");
    }

    [Fact]
    public void CreateCategory_WithoutId_ShouldSetName()
    {
        // Arrange & Act
        var category = new Category("Valid Name");

        // Assert
        category.Name.Should().Be("Valid Name");
    }
}

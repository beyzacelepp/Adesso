using AdessoWorldLeague.Application.Operations.Draw.Commands.CreateDraw;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace AdessoWorldLeague.Tests.Validators;

[TestClass]
public class CreateDrawValidatorTests
{
    private CreateDrawValidator _validator = null!;

    [TestInitialize]
    public void Setup()
    {
        _validator = new CreateDrawValidator();
    }

    [TestMethod]
    public void Should_HaveError_When_DrawerFirstName_IsEmpty()
    {
        // Arrange
        var request = new CreateDrawRequest
        {
            DrawerFirstName = "",
            DrawerLastName = "Yılmaz",
            GroupCount = 4
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DrawerFirstName)
            .WithErrorMessage("İsim boş olamaz.");
    }

    [TestMethod]
    public void Should_HaveError_When_DrawerFirstName_IsTooShort()
    {
        // Arrange
        var request = new CreateDrawRequest
        {
            DrawerFirstName = "A",
            DrawerLastName = "Yılmaz",
            GroupCount = 4
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DrawerFirstName)
            .WithErrorMessage("İsim en az 2 karakter olmalıdır.");
    }

    [TestMethod]
    public void Should_HaveError_When_DrawerFirstName_IsTooLong()
    {
        // Arrange
        var request = new CreateDrawRequest
        {
            DrawerFirstName = new string('A', 51),
            DrawerLastName = "Yılmaz",
            GroupCount = 4
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DrawerFirstName)
            .WithErrorMessage("İsim en fazla 50 karakter olabilir.");
    }

    [TestMethod]
    public void Should_HaveError_When_DrawerLastName_IsEmpty()
    {
        // Arrange
        var request = new CreateDrawRequest
        {
            DrawerFirstName = "Ahmet",
            DrawerLastName = "",
            GroupCount = 4
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DrawerLastName)
            .WithErrorMessage("Soyisim boş olamaz.");
    }

    [TestMethod]
    public void Should_HaveError_When_DrawerLastName_IsTooShort()
    {
        // Arrange
        var request = new CreateDrawRequest
        {
            DrawerFirstName = "Ahmet",
            DrawerLastName = "Y",
            GroupCount = 4
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DrawerLastName)
            .WithErrorMessage("Soyisim en az 2 karakter olmalıdır.");
    }

    [TestMethod]
    public void Should_HaveError_When_DrawerLastName_IsTooLong()
    {
        // Arrange
        var request = new CreateDrawRequest
        {
            DrawerFirstName = "Ahmet",
            DrawerLastName = new string('Y', 51),
            GroupCount = 4
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DrawerLastName)
            .WithErrorMessage("Soyisim en fazla 50 karakter olabilir.");
    }

    [TestMethod]
    [DataRow(3)]
    [DataRow(5)]
    [DataRow(0)]
    [DataRow(10)]
    public void Should_HaveError_When_GroupCount_IsNotValid(int groupCount)
    {
        // Arrange
        var request = new CreateDrawRequest
        {
            DrawerFirstName = "Ahmet",
            DrawerLastName = "Yılmaz",
            GroupCount = groupCount
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.GroupCount)
            .WithErrorMessage("Grup sayısı sadece 4 veya 8 olabilir.");
    }

    [TestMethod]
    [DataRow(4)]
    [DataRow(8)]
    public void Should_NotHaveError_When_GroupCount_IsValid(int groupCount)
    {
        // Arrange
        var request = new CreateDrawRequest
        {
            DrawerFirstName = "Ahmet",
            DrawerLastName = "Yılmaz",
            GroupCount = groupCount
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.GroupCount);
    }

    [TestMethod]
    public void Should_NotHaveAnyErrors_When_RequestIsValid()
    {
        // Arrange
        var request = new CreateDrawRequest
        {
            DrawerFirstName = "Ahmet",
            DrawerLastName = "Yılmaz",
            GroupCount = 4
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [TestMethod]
    public void Should_HaveMultipleErrors_When_AllFieldsAreInvalid()
    {
        // Arrange
        var request = new CreateDrawRequest
        {
            DrawerFirstName = "",
            DrawerLastName = "",
            GroupCount = 3
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DrawerFirstName);
        result.ShouldHaveValidationErrorFor(x => x.DrawerLastName);
        result.ShouldHaveValidationErrorFor(x => x.GroupCount);
    }
}


using PIPECAD.Application.Common.Models;
using PIPECAD.Application.Common.Exceptions;
using FluentAssertions;

namespace PIPECAD.Application.Tests;

/// <summary>
/// Phase 1 Application Tests - Result Pattern
/// </summary>
public class ResultTests
{
    [Fact]
    public void Success_ShouldReturnSuccessResult()
    {
        // Act
        var result = Result.Success();

        // Assert
        result.Succeeded.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Failure_WithSingleError_ShouldReturnFailureResult()
    {
        // Arrange
        var errorMessage = "Something went wrong";

        // Act
        var result = Result.Failure(errorMessage);

        // Assert
        result.Succeeded.Should().BeFalse();
        result.Errors.Should().ContainSingle(errorMessage);
    }

    [Fact]
    public void Failure_WithMultipleErrors_ShouldReturnAllErrors()
    {
        // Arrange
        var errors = new[] { "Error 1", "Error 2", "Error 3" };

        // Act
        var result = Result.Failure(errors);

        // Assert
        result.Succeeded.Should().BeFalse();
        result.Errors.Should().HaveCount(3);
        result.Errors.Should().BeEquivalentTo(errors);
    }
}

/// <summary>
/// Phase 1 Application Tests - Result<T> Pattern
/// </summary>
public class ResultTTests
{
    [Fact]
    public void Success_WithData_ShouldReturnSuccessResultWithData()
    {
        // Arrange
        var data = new { Name = "Test", Value = 42 };

        // Act
        var result = Result<object>.Success(data);

        // Assert
        result.Succeeded.Should().BeTrue();
        result.Data.Should().Be(data);
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Failure_ShouldReturnFailureResultWithNullData()
    {
        // Arrange
        var errorMessage = "Data not found";

        // Act
        var result = Result<string>.Failure(errorMessage);

        // Assert
        result.Succeeded.Should().BeFalse();
        result.Data.Should().BeNull();
        result.Errors.Should().ContainSingle(errorMessage);
    }
}

/// <summary>
/// Phase 1 Application Tests - Custom Exceptions
/// </summary>
public class ExceptionTests
{
    [Fact]
    public void NotFoundException_WithNameAndKey_ShouldFormatMessage()
    {
        // Arrange & Act
        var exception = new NotFoundException("User", Guid.Parse("12345678-1234-1234-1234-123456789012"));

        // Assert
        exception.Message.Should().Contain("User");
        exception.Message.Should().Contain("12345678-1234-1234-1234-123456789012");
    }

    [Fact]
    public void NotFoundException_WithCustomMessage_ShouldUseMessage()
    {
        // Arrange
        var message = "Custom not found message";

        // Act
        var exception = new NotFoundException(message);

        // Assert
        exception.Message.Should().Be(message);
    }

    [Fact]
    public void ForbiddenAccessException_ShouldHaveDefaultMessage()
    {
        // Act
        var exception = new ForbiddenAccessException();

        // Assert
        exception.Message.Should().Contain("permission");
    }

    [Fact]
    public void ForbiddenAccessException_WithCustomMessage_ShouldUseMessage()
    {
        // Arrange
        var message = "You cannot access this resource";

        // Act
        var exception = new ForbiddenAccessException(message);

        // Assert
        exception.Message.Should().Be(message);
    }

    [Fact]
    public void UnauthorizedException_ShouldHaveDefaultMessage()
    {
        // Act
        var exception = new UnauthorizedException();

        // Assert
        exception.Message.Should().Contain("authenticated");
    }
}

/// <summary>
/// Phase 1 Application Tests - PaginatedList
/// </summary>
public class PaginatedListTests
{
    [Fact]
    public void PaginatedList_ShouldCalculateTotalPages()
    {
        // Arrange
        var items = new List<int> { 1, 2, 3, 4, 5 };
        var totalCount = 23;
        var pageNumber = 2;
        var pageSize = 5;

        // Act
        var paginatedList = new PaginatedList<int>(items, totalCount, pageNumber, pageSize);

        // Assert
        paginatedList.TotalPages.Should().Be(5); // 23 / 5 = 4.6 -> 5
        paginatedList.TotalCount.Should().Be(23);
        paginatedList.PageNumber.Should().Be(2);
        paginatedList.Items.Should().HaveCount(5);
    }

    [Fact]
    public void PaginatedList_HasPreviousPage_ShouldBeTrue_WhenNotFirstPage()
    {
        // Arrange
        var items = new List<int> { 1, 2, 3 };

        // Act
        var firstPage = new PaginatedList<int>(items, 10, 1, 3);
        var secondPage = new PaginatedList<int>(items, 10, 2, 3);

        // Assert
        firstPage.HasPreviousPage.Should().BeFalse();
        secondPage.HasPreviousPage.Should().BeTrue();
    }

    [Fact]
    public void PaginatedList_HasNextPage_ShouldBeTrue_WhenNotLastPage()
    {
        // Arrange
        var items = new List<int> { 1, 2, 3 };

        // Act
        var secondPage = new PaginatedList<int>(items, 10, 2, 3);
        var lastPage = new PaginatedList<int>(items, 10, 4, 3);

        // Assert
        secondPage.HasNextPage.Should().BeTrue();
        lastPage.HasNextPage.Should().BeFalse();
    }
}

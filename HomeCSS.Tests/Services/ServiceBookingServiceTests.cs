using HomeCSS.Models;
using HomeCSS.Models.DTOs;
using HomeCSS.Repositories.Contracts;
using HomeCSS.Services;
using Moq;

namespace HomeCSS.Tests.Services;

public class ServiceBookingServiceTests
{
    private readonly ServiceBookingService _srvcBookSrvc;
    private readonly Mock<IServiceBookingRepository> _mockSrvcBookRepo;

    public ServiceBookingServiceTests()
    {
        _mockSrvcBookRepo = new Mock<IServiceBookingRepository>();
        _srvcBookSrvc = new ServiceBookingService(_mockSrvcBookRepo.Object);
    }

    [Fact]
    public async Task AddBookAndUpdateApplicantAvailabilityAsyncTest()
    {
        // Arrange
        _mockSrvcBookRepo.Setup(x => x.AddBookAndUpdateApplicantAvailabilityAsync(It.IsAny<BookingDto>(), It.IsAny<ApplicantDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BookingModel
            {
                Id = 5,
                Is1Time = true
            });

        // Act
        var result = await _srvcBookSrvc.AddBookAndUpdateApplicantAvailabilityAsync(It.IsAny<BookingDto>(), It.IsAny<ApplicantDto>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.NotNull(result);

        _mockSrvcBookRepo.Verify(x => x.AddBookAndUpdateApplicantAvailabilityAsync(It.IsAny<BookingDto>(), It.IsAny<ApplicantDto>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateBookAndApplicantAvailabilityAsyncTest()
    {
        // Arrange
        _mockSrvcBookRepo.Setup(x => x.UpdateBookAndApplicantAvailabilityAsync(It.IsAny<BookingDto>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _srvcBookSrvc.UpdateBookAndApplicantAvailabilityAsync(It.IsAny<BookingDto>(), It.IsAny<bool>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.True(result);

        _mockSrvcBookRepo.Verify(x => x.UpdateBookAndApplicantAvailabilityAsync(It.IsAny<BookingDto>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetListAsyncTest()
    {
        // Arrange
        _mockSrvcBookRepo.Setup(x => x.GetListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new() { Id = 66 }
            ]);

        // Act
        var result = await _srvcBookSrvc.GetListAsync(It.IsAny<CancellationToken>());

        // Assert
        Assert.NotNull(result);
        Assert.Equal(66, result[0].Id);

        _mockSrvcBookRepo.Verify(x => x.GetListAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsyncTest()
    {
        // Arrange
        _mockSrvcBookRepo.Setup(x => x.CreateAsync(It.IsAny<BookingDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BookingDto { Id = 66 });

        // Act
        var result = await _srvcBookSrvc.CreateAsync(It.IsAny<BookingDto>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.NotNull(result);
        Assert.Equal(66, result.Id);

        _mockSrvcBookRepo.Verify(x => x.CreateAsync(It.IsAny<BookingDto>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsyncTest()
    {
        // Arrange
        _mockSrvcBookRepo.Setup(x => x.UpdateAsync(It.IsAny<BookingDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _srvcBookSrvc.UpdateAsync(It.IsAny<BookingDto>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.True(result);

        _mockSrvcBookRepo.Verify(x => x.UpdateAsync(It.IsAny<BookingDto>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsyncTest()
    {
        // Arrange
        _mockSrvcBookRepo.Setup(x => x.DeleteAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _srvcBookSrvc.DeleteAsync(It.IsAny<CancellationToken>());

        // Assert
        Assert.True(result);

        _mockSrvcBookRepo.Verify(x => x.DeleteAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteByIdAsyncTest()
    {
        // Arrange
        _mockSrvcBookRepo.Setup(x => x.DeleteByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _srvcBookSrvc.DeleteByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.True(result);

        _mockSrvcBookRepo.Verify(x => x.DeleteByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}

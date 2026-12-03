using HomeCSS.Models;
using HomeCSS.Models.DTOs;
using HomeCSS.Repositories.Contracts;
using HomeCSS.Services;
using Moq;

namespace HomeCSS.Tests.Services;

public class HomeCareServiceServiceTests
{
    private readonly HomeCareServiceService _homeCareSrvcSrvc;
    private readonly Mock<IHomeCareServiceRepository> _mockHomeCareSrvcRepo;

    public HomeCareServiceServiceTests()
    {
        _mockHomeCareSrvcRepo = new Mock<IHomeCareServiceRepository>();
        _homeCareSrvcSrvc = new HomeCareServiceService(_mockHomeCareSrvcRepo.Object);
    }

    [Fact]
    public async Task GetByIdAsyncTest()
    {
        // Arrange
        _mockHomeCareSrvcRepo.Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HomeCareServiceDto
            {
                Name = "Mallow-mallow Service"
            });

        // Act
        var homeCareSrvc = await _homeCareSrvcSrvc.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.NotNull(homeCareSrvc);

        _mockHomeCareSrvcRepo.Verify(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetListAsyncTest()
    {
        // Arrange
        _mockHomeCareSrvcRepo.Setup(x => x.GetListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new()
                {
                    Id = 1,
                    Name = "Mallow-mallow Service"
                }
            ]);

        // Act
        var homeCareSrvc = await _homeCareSrvcSrvc.GetListAsync(It.IsAny<CancellationToken>());

        // Assert
        Assert.NotNull(homeCareSrvc);
        Assert.NotNull(homeCareSrvc.ElementAt(0));

        _mockHomeCareSrvcRepo.Verify(x => x.GetListAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsyncTest()
    {
        // Arrange
        _mockHomeCareSrvcRepo.Setup(x => x.UpdateAsync(It.IsAny<HomeCareServiceListDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _homeCareSrvcSrvc.UpdateAsync(It.IsAny<HomeCareServiceListDto>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.True(result);

        _mockHomeCareSrvcRepo.Verify(x => x.UpdateAsync(It.IsAny<HomeCareServiceListDto>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsyncTest()
    {
        // Arrange
        _mockHomeCareSrvcRepo.Setup(x => x.CreateAsync(It.IsAny<HomeCareServiceListDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HomeCareServiceListDto
            {
                Id = 88
            });

        // Act
        var result = await _homeCareSrvcSrvc.CreateAsync(It.IsAny<HomeCareServiceListDto>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.NotNull(result);
        Assert.Equal(88, result.Id);

        _mockHomeCareSrvcRepo.Verify(x => x.CreateAsync(It.IsAny<HomeCareServiceListDto>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsyncTest()
    {
        // Arrange
        _mockHomeCareSrvcRepo.Setup(x => x.DeleteAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _homeCareSrvcSrvc.DeleteAsync(It.IsAny<CancellationToken>());

        // Assert
        Assert.True(result);

        _mockHomeCareSrvcRepo.Verify(x => x.DeleteAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteByIdAsyncTest()
    {
        // Arrange
        _mockHomeCareSrvcRepo.Setup(x => x.DeleteByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _homeCareSrvcSrvc.DeleteByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.True(result);

        _mockHomeCareSrvcRepo.Verify(x => x.DeleteByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}

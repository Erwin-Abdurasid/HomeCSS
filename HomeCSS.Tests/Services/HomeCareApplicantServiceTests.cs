using HomeCSS.Models;
using HomeCSS.Repositories.Contracts;
using HomeCSS.Services;
using Moq;

namespace HomeCSS.Tests.Services;

public class HomeCareApplicantServiceTests
{
    private readonly HomeCareApplicantService _homeCareAplSrvc;
    private readonly Mock<IHomeCareApplicantRepository> _mockHomeCareAplRepo;

    public HomeCareApplicantServiceTests()
    {
        _mockHomeCareAplRepo = new Mock<IHomeCareApplicantRepository>();
        _homeCareAplSrvc = new HomeCareApplicantService(_mockHomeCareAplRepo.Object);
    }

    [Fact]
    public async Task GetByIdAsyncTest()
    {
        // Arrange
        _mockHomeCareAplRepo.Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Models.DTOs.ApplicantDto
            {
                Id = 1,
                Price = 200
            });

        // Act
        var applicant = await _homeCareAplSrvc.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.NotNull(applicant);

        _mockHomeCareAplRepo.Verify(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetListAsyncTest()
    {
        // Arrange
        _mockHomeCareAplRepo.Setup(x => x.GetListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new() { Id = 3 }
            ]);

        // Act
        var applicant = await _homeCareAplSrvc.GetListAsync(It.IsAny<CancellationToken>());

        // Assert
        Assert.NotNull(applicant);

        _mockHomeCareAplRepo.Verify(x => x.GetListAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task FindIfApplicantWithUserIdExistsTest()
    {
        // Arrange
        _mockHomeCareAplRepo.Setup(x => x.FindIfApplicantWithUserIdExists(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _homeCareAplSrvc.FindIfApplicantWithUserIdExists(It.IsAny<string>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.True(result);

        _mockHomeCareAplRepo.Verify(x => x.FindIfApplicantWithUserIdExists(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsyncTest()
    {
        // Arrange
        _mockHomeCareAplRepo.Setup(x => x.CreateAsync(It.IsAny<Applicant>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Models.DTOs.ApplicantDto
            {
                Id = 52
            });

        // Act
        var result = await _homeCareAplSrvc.CreateAsync(It.IsAny<Applicant>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.NotNull(result);
        Assert.Equal(52, result.Id);

        _mockHomeCareAplRepo.Verify(x => x.CreateAsync(It.IsAny<Applicant>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsyncTest()
    {
        // Arrange
        _mockHomeCareAplRepo.Setup(x => x.UpdateAsync(It.IsAny<Applicant>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _homeCareAplSrvc.UpdateAsync(It.IsAny<Applicant>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.True(result);

        _mockHomeCareAplRepo.Verify(x => x.UpdateAsync(It.IsAny<Applicant>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsyncTest()
    {
        // Arrange
        _mockHomeCareAplRepo.Setup(x => x.DeleteAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _homeCareAplSrvc.DeleteAsync(It.IsAny<CancellationToken>());

        // Assert
        Assert.True(result);

        _mockHomeCareAplRepo.Verify(x => x.DeleteAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteByIdAsyncTest()
    {
        // Arrange
        _mockHomeCareAplRepo.Setup(x => x.DeleteByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _homeCareAplSrvc.DeleteByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.True(result);

        _mockHomeCareAplRepo.Verify(x => x.DeleteByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}

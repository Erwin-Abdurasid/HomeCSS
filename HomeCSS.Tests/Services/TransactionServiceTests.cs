using HomeCSS.Models.DTOs;
using HomeCSS.Models;
using HomeCSS.Repositories.Contracts;
using HomeCSS.Services;
using Moq;

namespace HomeCSS.Tests.Services;

public class TransactionServiceTests
{
    private readonly TransactionService _tranSrvc;
    private readonly Mock<ITransactionRepository> _mockTranRepo;

    public TransactionServiceTests()
    {
        _mockTranRepo = new Mock<ITransactionRepository>();
        _tranSrvc = new TransactionService(_mockTranRepo.Object);
    }

    [Fact]
    public async Task AddTransactionAsyncTest()
    {
        // Arrange
        _mockTranRepo.Setup(x => x.AddTransactionAsync(It.IsAny<NotificationDto>(), It.IsAny<CancellationToken>()));

        // Act
        await _tranSrvc.AddTransactionAsync(It.IsAny<NotificationDto>(), It.IsAny<CancellationToken>());

        // Assert
        _mockTranRepo.Verify(x => x.AddTransactionAsync(It.IsAny<NotificationDto>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetListAsyncTest()
    {
        // Arrange
        _mockTranRepo.Setup(x => x.GetListAsync(It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new() { Id = 1 }
            ]);

        // Act
        var result = await _tranSrvc.GetListAsync(It.IsAny<string?>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.NotNull(result);

        _mockTranRepo.Verify(x => x.GetListAsync(It.IsAny<string?>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetByIdAsyncTest()
    {
        // Arrange
        _mockTranRepo.Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Notification { Id = 3 });

        // Act
        var result = await _tranSrvc.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.NotNull(result);

        _mockTranRepo.Verify(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsyncTest()
    {
        // Arrange
        _mockTranRepo.Setup(x => x.UpdateAsync(It.IsAny<NotificationListDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _tranSrvc.UpdateAsync(It.IsAny<NotificationListDto>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.True(result);

        _mockTranRepo.Verify(x => x.UpdateAsync(It.IsAny<NotificationListDto>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CountOfUnreadTransactionsTest()
    {
        // Arrange
        _mockTranRepo.Setup(x => x.CountOfUnreadTransactions(It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _tranSrvc.CountOfUnreadTransactions(It.IsAny<string?>(), It.IsAny<CancellationToken>());

        // Assert
        Assert.Equal(1, result);

        _mockTranRepo.Verify(x => x.CountOfUnreadTransactions(It.IsAny<string?>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}

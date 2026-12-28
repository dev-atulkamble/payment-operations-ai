using Payment.Operations.AI.Domain.Enums;

namespace Payment.Operations.AI.UnitTests;

public class PaymentTests
{
    [Fact]
    public void CreatePayment_ShouldSetInitialStatusToPending()
    {
        // Arrange & Act
        var payment = new Payment.Operations.AI.Domain.Entities.Payment(
            "Pay-001",
            1500m,
            "SEK");

        // Assert
        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Equal("SEK", payment.Currency);
        Assert.Equal(1500m, payment.Amount);
    }

    [Fact]
    public void CreatePayment_withInvalidAmount_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Payment.Operations.AI.Domain.Entities.Payment("Pay-001", 0m, "SEK"));
    }

    [Fact]
    public void MarkAsFailed_ShouldUpdateFailedPaymentStatus()
    {
        // Arrange & Act
        var payment = new Payment.Operations.AI.Domain.Entities.Payment(
            "Pay-001",
            1500m,
            "SEK");

        // Assert
        payment.MarkAsFailed("Invalid account reference.");
        Assert.Equal(PaymentStatus.Failed, payment.Status);
        Assert.Equal("Invalid account reference.", payment.FailureReason);
    }
}

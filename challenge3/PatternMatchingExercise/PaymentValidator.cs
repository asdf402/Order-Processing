using System.Threading.Channels;

namespace OrderProcessing;

// Base class for payment methods
public abstract class PaymentMethod
{
    public decimal Amount { get; set; }
}

// Different payment method types
public class CreditCardPayment : PaymentMethod
{
    public string CardNumber { get; set; } = string.Empty;
    public string CVV { get; set; } = string.Empty;
}

public class DebitCardPayment : PaymentMethod
{
    public string CardNumber { get; set; } = string.Empty;
    public string PIN { get; set; } = string.Empty;
}

public class PayPalPayment : PaymentMethod
{
    public string Email { get; set; } = string.Empty;
}

public class BankTransferPayment : PaymentMethod
{
    public string AccountNumber { get; set; } = string.Empty;
    public string RoutingNumber { get; set; } = string.Empty;
}

public class CashPayment : PaymentMethod
{
    public decimal TenderedAmount { get; set; }
}

public class ApplePayPayment : PaymentMethod
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class PaymentValidator
{
    public void ValidatePayments()
    {
        List<PaymentMethod> payments = GetSamplePayments();

        foreach (PaymentMethod payment in payments)
        {
            ValidatePayment(payment);
        }
    }

    private void ValidatePayment(PaymentMethod payment)
    {
        bool isValid = false;
        string paymentType = string.Empty;
        string message = string.Empty;

        // TODO: This type checking is repetitive and can be simplified with pattern matching
        (paymentType, (message, isValid)) = payment switch
        {
            CreditCardPayment creditCard =>
                ("Credit Card",
                creditCard switch
                {
                    { CardNumber: null or "" } => ("Invalid: Card number is required", false),
                    { CardNumber.Length: not 16 } => ("Invalid: Card number must be 16 digits", false),
                    { CVV: null or "" } => ("Invalid: CVV is required", false),
                    { CVV.Length: not 3 } => ("Invalid: CVV must be 3 digits", false),
                    { Amount: <= 0 } => ("Invalid: Amount must be positive", false),
                    { Amount: > 10_000 } => ("Invalid: Amount exceeds credit card limit", false),
                    _ => ("Valid", true)
                }),

            DebitCardPayment debitCard =>
                ("Debit Card",
                debitCard switch
                {
                    { CardNumber: null or "" } => ("Invalid: Card number is required", false),
                    { CardNumber.Length: not 16 } => ("Invalid: Card number must be 16 digits", false),
                    { PIN: null or "" } => ("Invalid: PIN is required", false),
                    { PIN.Length: not 4 } => ("Invalid: PIN must be 4 digits", false),
                    { Amount: <= 0 } => ("Invalid: Amount must be positive", false),
                    { Amount: > 5_000 } => ("Invalid: Amount exceeds daily debit limit", false),
                    _ => ("Valid", true)
                }),

            PayPalPayment paypal =>
                ("PayPal",
                paypal switch
                {
                    { Email: null or "" } => ("Invalid: Email is required", false),
                    { Amount: <= 0 } => ("Invalid: Amount must be positive", false),
                    _ when !paypal.Email.Contains('@') => ("Invalid: Invalid email format", false),
                    _ => ("Valid", true)
                }),

            BankTransferPayment bankTransfer =>
                ("Bank Transfer",
                bankTransfer switch
                {
                    { AccountNumber: null or "" } => ("Invalid: Account number is required", false),
                    { RoutingNumber: null or "" } => ("Invalid: Routing number is required", false),
                    { Amount: <= 0 } => ("Invalid: Amount must be positive", false),
                    _ => ("Valid", true)
                }),

            CashPayment cash =>
                ("Cash",
                cash switch
                {
                    { Amount: <= 0 } => ("Invalid: Amount must be positive", false),
                    _ when cash.TenderedAmount < cash.Amount =>
                        ($"Invalid: Insufficient cash (need ${cash.Amount - cash.TenderedAmount:F2} more)",
                        false),
                    _ => ((cash.TenderedAmount - cash.Amount) > 0 ?
                        $"Valid (Change: ${(cash.TenderedAmount - cash.Amount):F2})" :
                        "Valid (Exact amount)", true)
                }),


            ApplePayPayment applePay =>
                ("ApplePay",
                applePay switch
                {
                    { Email: null or "" } => ("Invalid: Email is required", false),
                    { Amount: <= 0 } => ("Invalid: Amount must be positive", false),
                    { Password: null or "" } => ("Invalid: Password is required", false),
                    _ when !applePay.Email.Contains('@') => ("Invalid: Invalid email format", false),
                    _ => ("Valid", true)
                }),

            _ =>
                ("Unknown",
                ("Invalid: Unknown payment type",
                false))
        };

        string status = isValid ? "✓" : "✗";
        Console.WriteLine($"{status} {paymentType} (${payment.Amount:F2}): {message}");
    }

    private List<PaymentMethod> GetSamplePayments()
    {
        return
        [
            new CreditCardPayment { Amount = 150.00m, CardNumber = "1234567890123456", CVV = "123" },
            new CreditCardPayment { Amount = 15000.00m, CardNumber = "1234567890123456", CVV = "123" }, // Exceeds limit
            new DebitCardPayment { Amount = 75.50m, CardNumber = "9876543210987654", PIN = "1234" },
            new DebitCardPayment { Amount = 100.00m, CardNumber = "9876543210987654", PIN = "12" }, // Invalid PIN
            new PayPalPayment { Amount = 299.99m, Email = "user@example.com" },
            new PayPalPayment { Amount = 50.00m, Email = "invalid-email" }, // Invalid email
            new BankTransferPayment { Amount = 1000.00m, AccountNumber = "1234567890", RoutingNumber = "987654321" },
            new CashPayment { Amount = 25.00m, TenderedAmount = 30.00m },
            new CashPayment { Amount = 50.00m, TenderedAmount = 40.00m } // Insufficient
        ];
    }
}

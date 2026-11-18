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

public class PaymentValidator
{
    public void ValidatePayments()
    {
        List<PaymentMethod> payments = GetSamplePayments();

        foreach (PaymentMethod payment in payments)
        {
            // TODO: Consider using type patterns with property patterns for validation
            ValidatePayment(payment);
        }
    }

    private void ValidatePayment(PaymentMethod payment)
    {
        bool isValid = false;
        string paymentType = string.Empty;
        string message = string.Empty;

        // TODO: This type checking is repetitive and can be simplified with pattern matching

        if (payment.GetType() == typeof(CreditCardPayment))
        {
            CreditCardPayment creditCard = (CreditCardPayment)payment;
            paymentType = "Credit Card";

            // TODO: These validation checks could use property patterns
            // Consider combining type and property patterns
            if (string.IsNullOrEmpty(creditCard.CardNumber))
            {
                message = "Invalid: Card number is required";
                isValid = false;
            }
            else if (creditCard.CardNumber.Length != 16)
            {
                message = "Invalid: Card number must be 16 digits";
                isValid = false;
            }
            else if (string.IsNullOrEmpty(creditCard.CVV))
            {
                message = "Invalid: CVV is required";
                isValid = false;
            }
            else if (creditCard.CVV.Length != 3)
            {
                message = "Invalid: CVV must be 3 digits";
                isValid = false;
            }
            else if (creditCard.Amount <= 0)
            {
                message = "Invalid: Amount must be positive";
                isValid = false;
            }
            else if (creditCard.Amount > 10000)
            {
                message = "Invalid: Amount exceeds credit card limit";
                isValid = false;
            }
            else
            {
                message = "Valid";
                isValid = true;
            }
        }
        else if (payment.GetType() == typeof(DebitCardPayment))
        {
            DebitCardPayment debitCard = (DebitCardPayment)payment;
            paymentType = "Debit Card";

            if (string.IsNullOrEmpty(debitCard.CardNumber))
            {
                message = "Invalid: Card number is required";
                isValid = false;
            }
            else if (debitCard.CardNumber.Length != 16)
            {
                message = "Invalid: Card number must be 16 digits";
                isValid = false;
            }
            else if (string.IsNullOrEmpty(debitCard.PIN))
            {
                message = "Invalid: PIN is required";
                isValid = false;
            }
            else if (debitCard.PIN.Length != 4)
            {
                message = "Invalid: PIN must be 4 digits";
                isValid = false;
            }
            else if (debitCard.Amount <= 0)
            {
                message = "Invalid: Amount must be positive";
                isValid = false;
            }
            else if (debitCard.Amount > 5000)
            {
                message = "Invalid: Amount exceeds daily debit limit";
                isValid = false;
            }
            else
            {
                message = "Valid";
                isValid = true;
            }
        }
        else if (payment.GetType() == typeof(PayPalPayment))
        {
            PayPalPayment paypal = (PayPalPayment)payment;
            paymentType = "PayPal";

            // TODO: Email validation could use property patterns with logical operators
            if (string.IsNullOrEmpty(paypal.Email))
            {
                message = "Invalid: Email is required";
                isValid = false;
            }
            else if (!paypal.Email.Contains("@"))
            {
                message = "Invalid: Invalid email format";
                isValid = false;
            }
            else if (paypal.Amount <= 0)
            {
                message = "Invalid: Amount must be positive";
                isValid = false;
            }
            else
            {
                message = "Valid";
                isValid = true;
            }
        }
        else if (payment.GetType() == typeof(BankTransferPayment))
        {
            BankTransferPayment bankTransfer = (BankTransferPayment)payment;
            paymentType = "Bank Transfer";

            if (string.IsNullOrEmpty(bankTransfer.AccountNumber))
            {
                message = "Invalid: Account number is required";
                isValid = false;
            }
            else if (string.IsNullOrEmpty(bankTransfer.RoutingNumber))
            {
                message = "Invalid: Routing number is required";
                isValid = false;
            }
            else if (bankTransfer.Amount <= 0)
            {
                message = "Invalid: Amount must be positive";
                isValid = false;
            }
            else
            {
                message = "Valid";
                isValid = true;
            }
        }
        else if (payment.GetType() == typeof(CashPayment))
        {
            CashPayment cash = (CashPayment)payment;
            paymentType = "Cash";

            // TODO: These comparisons could use relational patterns
            if (cash.Amount <= 0)
            {
                message = "Invalid: Amount must be positive";
                isValid = false;
            }
            else if (cash.TenderedAmount < cash.Amount)
            {
                message = $"Invalid: Insufficient cash (need ${cash.Amount - cash.TenderedAmount:F2} more)";
                isValid = false;
            }
            else
            {
                decimal change = cash.TenderedAmount - cash.Amount;
                message = change > 0 ? $"Valid (Change: ${change:F2})" : "Valid (Exact amount)";
                isValid = true;
            }
        }
        else
        {
            paymentType = "Unknown";
            message = "Invalid: Unknown payment type";
            isValid = false;
        }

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

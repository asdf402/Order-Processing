// Pattern Matching Exercise - C# Sample Application
// This application intentionally DOES NOT use pattern matching features
// Students should identify areas where pattern matching could improve the code

using OrderProcessing;

Console.WriteLine("=== Order Processing System ===\n");

// Example 1: Processing different order types
OrderProcessor processor = new();
processor.ProcessOrders();

Console.WriteLine("\n=== Shape Calculator ===\n");

// Example 2: Calculating areas for different shapes
ShapeCalculator calculator = new();
calculator.CalculateAreas();

Console.WriteLine("\n=== Payment Validator ===\n");

// Example 3: Validating different payment methods
PaymentValidator validator = new();
validator.ValidatePayments();

Console.WriteLine("\n=== Message Handler ===\n");

// Example 4: Handling different message types
MessageHandler handler = new();
handler.HandleMessages();

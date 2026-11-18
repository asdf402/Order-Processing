# Pattern Matching Exercise - C# Learning Sample

## Overview

This is a learning exercise designed to help you understand and practice **C# pattern matching** features. The application intentionally **DOES NOT use pattern matching**, even in places where it would significantly improve the code's readability, maintainability, and elegance.

## Purpose

The goal of this exercise is to:
1. Review the existing code and identify areas where pattern matching would be beneficial
2. Understand the limitations and verbosity of traditional approaches (type checking with `GetType()`, cascading `if-else` statements, explicit casting)
3. Refactor the code to use modern C# pattern matching features
4. Compare the before and after versions to appreciate the improvements

## Application Description

This console application simulates several common business scenarios:

### 1. **Order Processing System** (`OrderProcessor.cs`)
Handles different types of orders (Standard, Express, Bulk, International) with varying fee calculations based on order type and properties.

### 2. **Shape Calculator** (`ShapeCalculator.cs`)
Calculates areas for different geometric shapes (Circle, Rectangle, Triangle, Square) and classifies them by size.

### 3. **Payment Validator** (`PaymentValidator.cs`)
Validates different payment methods (Credit Card, Debit Card, PayPal, Bank Transfer, Cash) with specific validation rules for each type.

### 4. **Message Handler** (`MessageHandler.cs`)
Processes different message types (Text, Image, Video, Audio, File) and categorizes them based on their properties.

## Running the Application

### Prerequisites
- .NET 10 SDK (or later)

### Build and Run
```bash
cd OrderProcessing
dotnet build
dotnet run
```

## Current Implementation Problems

The code currently uses **anti-patterns** that make it verbose and harder to maintain:

1. **Type Checking with `GetType()`**: Uses reflection-based type checking instead of pattern matching
   ```csharp
   if (order.GetType() == typeof(StandardOrder))
   {
       StandardOrder standardOrder = (StandardOrder)order;
       // ... process standard order
   }
   ```

2. **Explicit Casting**: After type checking, the code manually casts to the specific type
   ```csharp
   StandardOrder standardOrder = (StandardOrder)order;
   ```

3. **Cascading If-Else Chains**: Uses long chains of `if-else` statements for range checking
   ```csharp
   if (order.Amount < 50)
   {
       return 5.00m;
   }
   else if (order.Amount >= 50 && order.Amount < 100)
   {
       return 3.00m;
   }
   ```

4. **Repetitive Logic**: Similar validation patterns repeated across multiple types

## What You Should Learn

### Pattern Matching Features to Apply

1. **Type Patterns** (`is` operator with variable declaration)
   - Simplify type checking and eliminate explicit casting
   - Combine type checking and variable assignment in one step

2. **Switch Expressions**
   - Replace long `if-else` chains with concise switch expressions
   - Use pattern-based switching instead of type comparison

3. **Property Patterns**
   - Match based on object properties
   - Combine type and property checking

4. **Relational Patterns** (`>`, `<`, `>=`, `<=`)
   - Express numeric ranges more clearly
   - Simplify conditional logic for comparisons

5. **Logical Patterns** (`and`, `or`, `not`)
   - Combine multiple conditions elegantly
   - Express complex boolean logic more naturally

6. **Constant Patterns**
   - Match specific values directly in switch expressions
   - Simplify equality checks

## Exercise Steps

### Step 1: Identify Pattern Matching Opportunities
Read through the code and look for comments marked with `TODO:`. These highlight areas where pattern matching would improve the code. Also look for:
- Uses of `GetType()` and type comparison
- Explicit type casting
- Long `if-else` chains with range checks
- Repetitive conditional logic

### Step 2: Refactor with Type Patterns
Start by replacing `GetType()` checks with type patterns using the `is` operator:

**Before:**
```csharp
if (order.GetType() == typeof(StandardOrder))
{
    StandardOrder standardOrder = (StandardOrder)order;
    // process standardOrder
}
```

**After (with type patterns):**
```csharp
if (order is StandardOrder standardOrder)
{
    // process standardOrder - no casting needed!
}
```

### Step 3: Introduce Switch Expressions
Replace long `if-else if` chains with switch expressions:

**Before:**
```csharp
if (shape.GetType() == typeof(Circle))
{
    Circle circle = (Circle)shape;
    area = Math.PI * circle.Radius * circle.Radius;
}
else if (shape.GetType() == typeof(Rectangle))
{
    Rectangle rectangle = (Rectangle)shape;
    area = rectangle.Width * rectangle.Height;
}
```

**After (with switch expressions):**
```csharp
area = shape switch
{
    Circle circle => Math.PI * circle.Radius * circle.Radius,
    Rectangle rectangle => rectangle.Width * rectangle.Height,
    _ => 0.0
};
```

### Step 4: Apply Relational Patterns
Replace range checking with relational patterns:

**Before:**
```csharp
if (order.Amount < 50)
{
    return 5.00m;
}
else if (order.Amount >= 50 && order.Amount < 100)
{
    return 3.00m;
}
```

**After (with relational patterns):**
```csharp
return order.Amount switch
{
    < 50 => 5.00m,
    >= 50 and < 100 => 3.00m,
    >= 100 => 0.00m,
    _ => 0.00m
};
```

### Step 5: Use Property Patterns
Combine type and property checking:

**Before:**
```csharp
if (payment.GetType() == typeof(CreditCardPayment))
{
    CreditCardPayment cc = (CreditCardPayment)payment;
    if (cc.Amount > 10000)
    {
        // handle high amount
    }
}
```

**After (with property patterns):**
```csharp
if (payment is CreditCardPayment { Amount: > 10000 })
{
    // handle high amount credit card payment
}
```

### Step 6: Test Your Changes
After refactoring, run the application and ensure:
- The output remains the same
- The code is more concise and readable
- No functionality has been lost

## Discussion Questions

After completing the refactoring, consider these questions:

1. **Readability**: How does pattern matching improve code readability?
2. **Maintainability**: How would adding a new order type or shape be easier with pattern matching?
3. **Performance**: Are there any performance implications of pattern matching vs. traditional approaches?
4. **Type Safety**: How does pattern matching improve type safety compared to explicit casting?
5. **Modern C#**: What other modern C# features complement pattern matching?

## Additional Challenges

Once you've completed the basic refactoring, try these advanced challenges:

1. **Add New Types**: Add a new order type (e.g., `SubscriptionOrder`) and implement it using pattern matching from the start
2. **Nested Patterns**: Create validation logic that uses nested property patterns
3. **List Patterns**: Add functionality that uses list/collection patterns (available in C# 11+)
4. **Discard Patterns**: Find places where discard patterns (`_`) can simplify the code
5. **Performance Comparison**: Measure the performance difference between the original and refactored versions

## Learning Resources

- [Microsoft Docs: Pattern Matching](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/patterns/pattern-matching)

## License

This is a learning sample provided for educational purposes.

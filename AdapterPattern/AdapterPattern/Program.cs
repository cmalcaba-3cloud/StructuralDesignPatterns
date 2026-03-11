using AdapterPattern.Adapters;
using AdapterPattern.Legacy;
using AdapterPattern.Modern;

Console.WriteLine("== Adapter Pattern: Payment Processing ==\n");

// Modern payment processor
IPaymentProcessor modernProcessor = new ModernPaymentProcessor();
Console.WriteLine(modernProcessor.ProcessPayment(100.50m, "USD"));

// Legacy system wrapped with an adapter
var legacySystem = new LegacyPaymentSystem();
IPaymentProcessor adaptedLegacy = new LegacyPaymentAdapter(legacySystem);
Console.WriteLine(adaptedLegacy.ProcessPayment(250.75m, "USD"));

Console.WriteLine("\n-- Both use the same interface! --");

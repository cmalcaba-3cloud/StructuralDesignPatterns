using CompositePattern.InvoiceSystem;
using ItemGroup = CompositePattern.InvoiceSystem.ItemGroup;
using InvoiceItem = CompositePattern.InvoiceSystem.InvoiceItem;

var laptop = new InvoiceItem("Laptop", 60000m);
var mouse = new InvoiceItem("Mouse", 1500m);

var wfhBundle = new ItemGroup("Work From Home Bundle");
wfhBundle.Add(new InvoiceItem("Keyboard", 2000m));
wfhBundle.Add(new InvoiceItem("Headset", 3000m));

var invoice = new ItemGroup("Invoice #1001");
invoice.Add(laptop);
invoice.Add(mouse);
invoice.Add(wfhBundle);

invoice.Print();
Console.WriteLine($"Grand Total: {invoice.GetTotal():C}");
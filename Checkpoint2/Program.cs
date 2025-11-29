/* Level 1: Productlist - an app that asks for a Category, Product Name and Price
At least one class
Use the class when I add items to a list
The user should be able to add items until the 'q' for quit is the input
Present a list with all its items added

Level 2:
as above AND
2 classes
Summarize price when presenting the list
The list should be sorted from low to high and a sum at the bottom
*/

Console.WriteLine("To enter a new product - follow the steps | To quit - enter: 'Q'.");

List<Product> ProductList = new List<Product>();
int Counter = 1;

while (Counter > 0)
{
    /*Asks for user input - Category, Product Name, Price
to use class - first a constructor, so I create an object of the class Product
then I can use the variables from the class 
*/
    Console.WriteLine("Enter a category: ");
    Product Product1 = new Product();
    Product1.Category = Console.ReadLine();

    //If the Input is q, then break and exit the loop
    if (Product1.Category.Equals("q", StringComparison.OrdinalIgnoreCase))
    {
        // Sort products by price ascending
        var SortedProducts = ProductList.OrderBy(p => p.Price).ToList();

        Console.WriteLine();
        Console.WriteLine("Du angav följande produkter:");

        int totalPrice = 0;
        foreach (var item in SortedProducts)
        {
            Console.WriteLine($"{item.Category}, {item.ProductName}, {item.Price}");
            totalPrice += item.Price;
        }

        Console.WriteLine($"Total sum: {totalPrice}");
        break;
    }

    Console.WriteLine("Enter a Product Name: ");
    Product1.ProductName = Console.ReadLine();

    Console.WriteLine("Enter a Price: ");
    int Price = int.Parse(Console.ReadLine());
    Product1.Price = Price;

    Console.WriteLine("The product is registered.");

    ProductList.Add(Product1);

    Counter = Counter + 1;
    
}

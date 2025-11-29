class Product
{
    //variables in the class
    public string Category;
    public string ProductName;
    public int Price;

    //the function to set the category
    public string SetCategory(string category)
    {
        Category = category;
        return Category;
    }

    //the function to set the product name
    public string SetProductName(string Name)
    {
        ProductName = Name;
        return ProductName;
    }

    //the function to set the price
    public int SetPrice(int price)
    {
        Price = price;
        return Price;
    }

}
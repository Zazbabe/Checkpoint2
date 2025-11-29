//using System.Security.Cryptography.X509Certificates;

//class List
//{
//    //constructor for this class
//    List<string> ListOfProducts = new List<string>();

//    //variables for this class List

//    int ListCounter = 0;

//    //functions for this class 
//    //Add to the list
//    public string AddProducts(string Product)
//    {
//        foreach (string Item in ListOfProducts)
//        {
//            if (Item.Equals("q", StringComparison.OrdinalIgnoreCase))
//            {
//                break;
//            }

//            if (Item != "q")
//            {
//                ListOfProducts.Add(Product);

//                ListCounter = ListCounter + 1;
//            }
//        }

//        return Product;
//    }

//    //sort the list
//    public List<string> SortList(List<string> list)
//    {
//        list.Sort();
//        return list;
//    }
//    public List<string> ListToWrite(List<string> SortedList)
//    {
//        // Render list except the last item 'exit' (-1 renders the list without the last input 'q')
//        while (ListCounter < SortedList.Count - 1)
//        {
//            Console.WriteLine(SortedList[ListCounter]);
//            ListCounter = ListCounter + 1;
//        }
//        return SortedList;
//    }
//}


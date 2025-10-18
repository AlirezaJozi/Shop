namespace ConsoleApp9;

public static class ItemService
{
 static  List<Item> items = new List<Item>();

 public static string addItem(User user,Item item)
 {
     if (user.isAdmin)
     {
         items.Add(item);
         return "item added";
     }
     return "you are not admin";
 }
 public static string DeleteItem(User user,Item item)
 {
     if (user.isAdmin)
     {
         items.Remove(item);
         return "item deleted";
     }
     return "you are not admin";
 }

 public static string BuyItem(User user, Item item)
 {
     if (user.isAdmin)
         return "admin can not buy item";
     
     if(user.salary < item.price)
         return "you do not have enough salary";
     user.salary -= item.price;
     return "you buy item";
     
     
 }
    
}
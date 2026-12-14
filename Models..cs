using System.Collections.Generic;

namespace Практика_27
{
    public class Account
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
    }

    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public decimal Price { get; set; }
    }

    public static class Data
    {
        public static List<Account> Accounts = new List<Account>();
        public static List<Book> Books = new List<Book>();
        public static Account Current = null;
    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace Практика_27
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            string folder = AppDomain.CurrentDomain.BaseDirectory;

            string accFile = folder + "accounts.json";
            if (File.Exists(accFile))
                Data.Accounts = JsonSerializer.Deserialize<List<Account>>(File.ReadAllText(accFile));

            string bookFile = folder + "books.json";
            if (File.Exists(bookFile))
                Data.Books = JsonSerializer.Deserialize<List<Book>>(File.ReadAllText(bookFile));
        }
    }
}
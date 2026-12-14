using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace Практика_27
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string pwd = PwdBox.Password;

            Account found = null;
            foreach (var a in Data.Accounts)
            {
                if (a.Login == login && a.Password == pwd)
                {
                    found = a;
                    break;
                }
            }

            if (found == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            Data.Current = found;

            if (found.Role == "Employee")
                ShowPanel(EmployeePanel);
            else
                ShowPanel(ClientPanel);
        }

        private void GoRegister_Click(object sender, RoutedEventArgs e)
        {
            ShowPanel(RegisterPanel);
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string login = RegLoginBox.Text.Trim();
            string pwd = RegPwdBox.Password;

            if (login == "" || pwd == "")
            {
                MessageBox.Show("Заполните поля");
                return;
            }

            foreach (var a in Data.Accounts)
            {
                if (a.Login == login)
                {
                    MessageBox.Show("Логин занят");
                    return;
                }
            }

            Data.Accounts.Add(new Account { Login = login, Password = pwd, Role = "Client" });
            SaveAccounts();

            MessageBox.Show("Готово!");
            ShowPanel(LoginPanel);
        }

        private void BackToLogin_Click(object sender, RoutedEventArgs e)
        {
            ShowPanel(LoginPanel);
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            string file = AppDomain.CurrentDomain.BaseDirectory + "books.json";
            if (File.Exists(file))
                Data.Books = JsonSerializer.Deserialize<List<Book>>(File.ReadAllText(file));

            ClientBooks.ItemsSource = null;
            ClientBooks.ItemsSource = Data.Books;
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            if (Data.Current == null || Data.Current.Role != "Employee")
            {
                MessageBox.Show("Нет доступа");
                return;
            }

            Data.Books.Add(new Book { Title = "Новая книга", Author = "Автор", Price = 100 });
            SaveBooks();

            EmployeeBooks.ItemsSource = null;
            EmployeeBooks.ItemsSource = Data.Books;
        }

        private void ChangePwd_Click(object sender, RoutedEventArgs e)
        {
            if (OldPwdBox.Password != Data.Current.Password)
            {
                MessageBox.Show("Старый пароль неверный");
                return;
            }

            Data.Current.Password = NewPwdBox.Password;
            SaveAccounts();

            MessageBox.Show("Пароль изменён");
            ShowPanel(Data.Current.Role == "Employee" ? EmployeePanel : ClientPanel);
        }

        private void BackFromProfile_Click(object sender, RoutedEventArgs e)
        {
            ShowPanel(Data.Current.Role == "Employee" ? EmployeePanel : ClientPanel);
        }

        private void ShowPanel(StackPanel panel)
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            RegisterPanel.Visibility = Visibility.Collapsed;
            ClientPanel.Visibility = Visibility.Collapsed;
            EmployeePanel.Visibility = Visibility.Collapsed;
            ProfilePanel.Visibility = Visibility.Collapsed;

            panel.Visibility = Visibility.Visible;
        }

        private void SaveAccounts()
        {
            string file = AppDomain.CurrentDomain.BaseDirectory + "accounts.json";
            File.WriteAllText(file, JsonSerializer.Serialize(Data.Accounts));
        }

        private void SaveBooks()
        {
            string file = AppDomain.CurrentDomain.BaseDirectory + "books.json";
            File.WriteAllText(file, JsonSerializer.Serialize(Data.Books));
        }
    }
}
using System;
using System.Windows;
using System.Windows.Input; 

namespace Lab_rab1_1_SagitovRG_БПИz_23_02
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DiscountButton.Click += ButtonDiscount_Click;
        }

        private void ButtonAddPages(object sender, RoutedEventArgs e)
        {
            try
            {
                Book currentBook = GetBook();
                currentBook.AddPages();
                UpdateInterface(currentBook);
                ResultBlock.Text = $"Добавлены новые страницы: {currentBook.PageCount}";
            }
            catch
            {
                MessageBox.Show("Ошибка данных.");
            }
        }

        private void ButtonDiscount_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Book currentBook = GetBook();
                bool isSuccess = currentBook.ApplyDiscount();
                UpdateInterface(currentBook);
                if (isSuccess)
                {
                    ResultBlock.Text = "Цена уменьшена в 2 раза.";
                }
                else
                {
                    ResultBlock.Text = "Скидка не применена (мало страниц или низкая цена).";
                }
            }
            catch
            {
                MessageBox.Show("Ошибка данных.");
            }
        }
        private Book GetBook()
        {
            Book book = new Book();
            book.Title = TitleBox.Text;
            book.PageCount = int.Parse(PagesBox.Text);
            book.Price = double.Parse(PriceBox.Text);
            return book;
        }

        private void UpdateInterface(Book book)
        {
            PagesBox.Text = book.PageCount.ToString();
            PriceBox.Text = book.Price.ToString();
        }

        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            int val;           
            if (!Int32.TryParse(e.Text, out val) && e.Text != "-")
            {
                e.Handled = true; 
            }
        }

        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true; 
            }
        }


    }
}
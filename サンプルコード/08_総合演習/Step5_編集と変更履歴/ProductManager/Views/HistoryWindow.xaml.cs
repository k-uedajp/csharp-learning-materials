using System.Windows;
using ProductManager.Models;

namespace ProductManager.Views
{
    /// <summary>変更履歴の画面</summary>
    public partial class HistoryWindow : Window
    {
        public HistoryWindow(List<ChangeHistory> histories)
        {
            InitializeComponent();
            HistoryGrid.ItemsSource = histories;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}

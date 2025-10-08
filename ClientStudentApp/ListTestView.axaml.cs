using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System;

namespace YourNamespace
{
    public partial class ListTestView : UserControl
    {
        public ListTestView()
        {
            InitializeComponent();
            DataContext = new ListTestViewModel(); // ViewModelをバインド
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);

            // ボタンにイベントハンドラーを追加
            var sendButton = this.FindControl<Button>("SendButton");
            if (sendButton != null)
            {
                sendButton.Click += OnSendButtonClick;
            }
            else
            {
                Console.WriteLine("SendButton not found.");
            }
        }

        // ボタンのクリックイベントを処理
        private void OnSendButtonClick(object sender, RoutedEventArgs e)
        {
            if (DataContext is ListTestViewModel viewModel)
            {
                viewModel.SubmitData();
            }
        }
    }
}


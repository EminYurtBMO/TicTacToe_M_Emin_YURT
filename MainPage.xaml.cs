using Microsoft.Maui.Controls;

namespace TicTacToe_M_E_YURT
{
    public partial class MainPage : ContentPage
    {
        string currentPlayer = "Efe"; // Başlangıç oyuncusu
        string[] board = new string[9];
        bool gameEnded = false;

        public MainPage()
        {
            InitializeComponent();
            TurnLabel.Text = "Sıra: Efe";
        }

        private void OnCellClicked(object sender, EventArgs e)
        {
            if (gameEnded)
                return;

            Button button = (Button)sender;
            int index = int.Parse(button.StyleId);

            if (!string.IsNullOrEmpty(board[index]))
                return;

            // Butona oyuncu adını yaz
            button.Text = currentPlayer;
            board[index] = currentPlayer;

            // Kazanan var mı kontrol et
            if (CheckWinner())
            {
                TurnLabel.Text = $"{currentPlayer} kazandı!";
                gameEnded = true;
                ResetButton.IsEnabled = true;
                return;
            }

            // Berabere kontrolü
            if (board.All(x => !string.IsNullOrEmpty(x)))
            {
                TurnLabel.Text = "Berabere!";
                gameEnded = true;
                ResetButton.IsEnabled = true;
                return;
            }

            // Oyuncu değiştir
            currentPlayer = currentPlayer == "Efe" ? "Can" : "Efe";
            TurnLabel.Text = $"Sıra: {currentPlayer}";
        }

        private bool CheckWinner()
        {
            int[][] winPatterns = new int[][]
            {
                new int[]{0,1,2},
                new int[]{3,4,5},
                new int[]{6,7,8},
                new int[]{0,3,6},
                new int[]{1,4,7},
                new int[]{2,5,8},
                new int[]{0,4,8},
                new int[]{2,4,6}
            };

            foreach (var pattern in winPatterns)
            {
                if (!string.IsNullOrEmpty(board[pattern[0]]) &&
                    board[pattern[0]] == board[pattern[1]] &&
                    board[pattern[1]] == board[pattern[2]])
                {
                    return true;
                }
            }

            return false;
        }

        private void OnResetClicked(object sender, EventArgs e)
        {
            // Tüm butonları temizle
            foreach (var child in GameGrid.Children)
            {
                if (child is Button btn)
                    btn.Text = "";
            }

            // Oyun verilerini sıfırla
            for (int i = 0; i < board.Length; i++)
                board[i] = "";

            currentPlayer = "Efe";
            TurnLabel.Text = "Sıra: Efe";
            gameEnded = false;
            ResetButton.IsEnabled = false;
        }
    }
}

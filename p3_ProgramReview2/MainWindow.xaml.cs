using p3_ProgramReview2.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace p3_ProgramReview2;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        LoadBooks();
    }

    private void buttonAdd_Click(object sender, RoutedEventArgs e)
    {
        int price;
        MessageBoxResult result;

        // 書籍コードの入力データ前後の空白を除き、入力データが無ければエラーを表示
        if (string.IsNullOrWhiteSpace(textBoxCD.Text))
        {
            System.Windows.MessageBox.Show(
                "書籍コードは必須入力です。", "入力エラー",
                MessageBoxButton.OK, MessageBoxImage.Error);

            // 書籍コードにフォーカス移動
            textBoxCD.Focus();
            return;
        }

        //<注意！！！>解答プログラムはありません
        //各自で作成してください
        //書籍名の入力データ前後の空白を除き、入力データが無ければエラーを表示    
        // 書籍名の入力データ前後の空白を除き、入力データが無ければエラーを表示
        if (string.IsNullOrWhiteSpace(textBoxName.Text))
        {
            System.Windows.MessageBox.Show(
                "書籍名は必須入力です。", "入力エラー",
                MessageBoxButton.OK, MessageBoxImage.Error);

            // 書籍コードにフォーカス移動
            textBoxName.Focus();
            return;
        }
        // 金額の入力データが数値に変換できなければ
        // （変換できた時は、変換内容をpriceへ）
        if (!int.TryParse(textBoxPrice.Text, out price))
        {
            System.Windows.MessageBox.Show(
                "金額は必須の数値入力です。", "入力エラー",
                MessageBoxButton.OK, MessageBoxImage.Error);

            textBoxPrice.Focus();
            return;
        }

        result = System.Windows.MessageBox.Show(
            "データを追加してよろしいですか？", "追加確認",
        MessageBoxButton.OKCancel, MessageBoxImage.Question);

        // 確認メッセージでキャンセルを選択した場合
        if (result == MessageBoxResult.Cancel)
        {
            return;
        }
        try
        {
            // データベースに追加するデータを設定
            var book = new Book()
            {
                BookCode = textBoxCD.Text.Trim(),
                BookName = textBoxName.Text.Trim(),
                BookPrice = price
            };

            // 利用するデータベースの設定
            using (var context = new SampleContext())
            {
                // データベースへ追加処理
                context.Books.Add(book);
                // データベースへ反映
                context.SaveChanges();
            }

            System.Windows.MessageBox.Show("データを追加しました。","追加完了",
                MessageBoxButton.OK,MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(ex.Message,"追加エラー",
                MessageBoxButton.OK,MessageBoxImage.Error);
        }
        LoadBooks();
    }

    private void buttonSelect_Click(object sender, RoutedEventArgs e)
    {
        // 書籍コードの入力データ前後の空白を除き、入力データが無ければエラーを表示
        if (string.IsNullOrWhiteSpace(textBoxCD.Text))
        {
            System.Windows.MessageBox.Show(
                "書籍コードは必須入力です。", "入力エラー",
                MessageBoxButton.OK, MessageBoxImage.Error);
            // 書籍コードにフォーカス移動
            textBoxCD.Focus();
            return;
        }

        try
        {
            // 利用するデータベースの設定
            using (var context = new SampleContext())
            {
                // 書籍コード取得（前後の空白除去）
                string cd = textBoxCD.Text.Trim();

                // 一致するデータを1件取得
                var book = context.Books
                                  .FirstOrDefault(x => x.BookCode == cd);

                // データが存在する場合
                if (book != null)
                {
                    textBoxName.Text = book.BookName;
                    textBoxPrice.Text = book.BookPrice.ToString();
                }
                else
                {
                    System.Windows.MessageBox.Show(
                        "指定した書籍コードは存在しません。","検索結果",
                        MessageBoxButton.OK,MessageBoxImage.Information);
                    textBoxName.Clear();
                    textBoxPrice.Clear();
                }
            }
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(ex.Message,"検索エラー",
                MessageBoxButton.OK,MessageBoxImage.Error);
        }
    }

    private void buttonUpdate_Click(object sender, RoutedEventArgs e)
    {
        int price;
        MessageBoxResult result;

        // 書籍コードの入力データ前後の空白を除き、入力データが無ければエラーを表示
        if (string.IsNullOrWhiteSpace(textBoxCD.Text))
        {
            System.Windows.MessageBox.Show(
                "書籍コードは必須入力です。", "入力エラー",
                MessageBoxButton.OK, MessageBoxImage.Error);

            // 書籍コードにフォーカス移動
            textBoxCD.Focus();
            return;
        }

        //<注意！！！>解答プログラムはありません
        //各自で作成してください
        //書籍名の入力データ前後の空白を除き、入力データが無ければエラーを表示    
        // 書籍名の入力データ前後の空白を除き、入力データが無ければエラーを表示
        if (string.IsNullOrWhiteSpace(textBoxName.Text))
        {
            System.Windows.MessageBox.Show(
                "書籍名は必須入力です。", "入力エラー",
                MessageBoxButton.OK, MessageBoxImage.Error);

            // 書籍コードにフォーカス移動
            textBoxName.Focus();
            return;
        }
        // 金額の入力データが数値に変換できなければ
        // （変換できた時は、変換内容をpriceへ）
        if (!int.TryParse(textBoxPrice.Text, out price))
        {
            System.Windows.MessageBox.Show(
                "金額は必須の数値入力です。", "入力エラー",
                MessageBoxButton.OK, MessageBoxImage.Error);

            textBoxPrice.Focus();
            return;
        }

        result = System.Windows.MessageBox.Show(
            "データを更新してよろしいですか？", "更新確認",
        MessageBoxButton.OKCancel, MessageBoxImage.Question);

        // 確認メッセージでキャンセルを選択した場合
        if (result == MessageBoxResult.Cancel)
        {
            return;
        }

        try
        {
            using (var context = new SampleContext())
            {
                string cd = textBoxCD.Text.Trim();

                // 更新対象のレコード取得
                var book = context.Books
                                  .FirstOrDefault(x => x.BookCode == cd);

                if (book != null)
                {
                    // 更新データの設定
                    book.BookName = textBoxName.Text.Trim();
                    book.BookPrice = price;

                    // 更新をデータベースに反映
                    context.SaveChanges();

                    System.Windows.MessageBox.Show("更新しました。","更新確認",
                        MessageBoxButton.OK,MessageBoxImage.Information);
                }
                else
                {
                    System.Windows.MessageBox.Show(
                        "指定した書籍コードは存在しません。","入力エラー",
                        MessageBoxButton.OK,MessageBoxImage.Error);
                }
            }
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(ex.Message,"更新エラー",
                MessageBoxButton.OK,MessageBoxImage.Error);
        }

    }

    private void buttonDelete_Click(object sender, RoutedEventArgs e)
    {
        MessageBoxResult result;

        // 書籍コードの入力データ前後の空白を除き、入力データが無ければエラーを表示
        if (string.IsNullOrWhiteSpace(textBoxCD.Text))
        {
            System.Windows.MessageBox.Show("書籍コードは必須入力です。", "入力エラー",
                MessageBoxButton.OK, MessageBoxImage.Error);
            // 書籍コードにフォーカス移動
            textBoxCD.Focus();
            return;
        }

        result = System.Windows.MessageBox.Show(
            "データを削除してよろしいですか？", "削除確認",
        MessageBoxButton.OKCancel, MessageBoxImage.Question);

        // 確認メッセージでキャンセルを選択した場合
        if (result == MessageBoxResult.Cancel)
        {
            return;
        }

        try
        {
            using (var context = new SampleContext())
            {
                // 書籍コード取得
                string cd = textBoxCD.Text.Trim();
                // データ取得
                var book = context.Books
                                  .FirstOrDefault(x => x.BookCode == cd);
                if (book != null)
                {
                    // 削除
                    context.Books.Remove(book);
                    // DBに反映
                    context.SaveChanges();
                    System.Windows.MessageBox.Show("削除しました。", "確認",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    System.Windows.MessageBox.Show("存在する書籍コードを入力してください", "エラー",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(ex.Message, "削除エラー",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }

    }
    private void LoadBooks()
    {
        try
        {
            using (var context = new SampleContext())
            {
                var books = context.Books
                                   .OrderBy(x => x.BookCode)
                                   .ToList();

                dataGridBooks.ItemsSource = books;
            }
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(ex.Message,
                                           "一覧表示エラー",
                                           MessageBoxButton.OK,
                                           MessageBoxImage.Error);
        }
    }
}

using Library.Model;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Library
{
    public partial class MainWindow : Window
    {
        // Контекст базы данных
        libraryEntities db;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            db = new libraryEntities();
            LoadAllData();
        }

        // Загрузка всех данных
        private void LoadAllData()
        {
            LoadReaders();
            LoadBooks();
            LoadAuthors();
            LoadLoans();
        }

        // 1. Загрузка читателей
        private void LoadReaders()
        {
            var readers = db.Читатели.ToList();
            dgvReaders.ItemsSource = readers;
        }

        // 2. Загрузка книг
        private void LoadBooks()
        {
            var books = db.Книги.ToList();
            dgvBooks.ItemsSource = books;
        }

        // 3. Загрузка авторов
        private void LoadAuthors()
        {
            var authors = db.Авторы.ToList();
            dgvAuthors.ItemsSource = authors;
        }

        // 4. Загрузка выдачи книг
        private void LoadLoans()
        {
            var loans = from l in db.Выдача_книг
                        join r in db.Читатели on l.ID_Читателя equals r.ID_читателя
                        join b in db.Книги on l.ID_Книги equals b.ID_Книги
                        select new
                        {
                            l.ID_Выдачи,
                            Читатель = r.ФИО,
                            Книга = b.Название,
                            l.Дата_выдачи,
                            l.Срок_возврата,
                            l.Дата_возврата
                        };
            dgvLoans.ItemsSource = loans.ToList();
        }

        // Кнопка: Добавить читателя
        private void btnAddReader_Click(object sender, RoutedEventArgs e)
        {
            var newReader = new Читатели();
            db.Читатели.Add(newReader);
            db.SaveChanges();
            LoadReaders();
            MessageBox.Show("Читатель добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Кнопка: Удалить читателя
        private void btnDeleteReader_Click(object sender, RoutedEventArgs e)
        {
            if (dgvReaders.SelectedItem != null)
            {
                var reader = (Читатели)dgvReaders.SelectedItem;
                db.Читатели.Remove(reader);
                db.SaveChanges();
                LoadReaders();
                MessageBox.Show("Читатель удалён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите строку для удаления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Кнопка: Добавить книгу
        private void btnAddBook_Click(object sender, RoutedEventArgs e)
        {
            var newBook = new Книги();
            db.Книги.Add(newBook);
            db.SaveChanges();
            LoadBooks();
            MessageBox.Show("Книга добавлена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Кнопка: Удалить книгу
        private void btnDeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (dgvBooks.SelectedItem != null)
            {
                var book = (Книги)dgvBooks.SelectedItem;
                db.Книги.Remove(book);
                db.SaveChanges();
                LoadBooks();
                MessageBox.Show("Книга удалена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите строку для удаления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Кнопка: Добавить автора
        private void btnAddAuthor_Click(object sender, RoutedEventArgs e)
        {
            var newAuthor = new Авторы();
            db.Авторы.Add(newAuthor);
            db.SaveChanges();
            LoadAuthors();
            MessageBox.Show("Автор добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Кнопка: Удалить автора
        private void btnDeleteAuthor_Click(object sender, RoutedEventArgs e)
        {
            if (dgvAuthors.SelectedItem != null)
            {
                var author = (Авторы)dgvAuthors.SelectedItem;
                db.Авторы.Remove(author);
                db.SaveChanges();
                LoadAuthors();
                MessageBox.Show("Автор удалён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите строку для удаления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Кнопка: Обновить все данные
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAllData();
            MessageBox.Show("Данные обновлены", "Обновление", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
using Avalonia.Controls;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TheMovies.Model;
using TheMovies.ViewModel;

namespace TheMovies.MainViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private const string ConnectionString = "Data Source=app.db";

        public event PropertyChangedEventHandler? PropertyChanged;
        public ObservableCollection<Movies> Movies { get; } = new();
        public ObservableCollection<Generes> Generes { get; } = new();
        public ICommand AddClickMoviesCommand { get; }
        public ICommand LoadClickMoviesCommand { get; }
        public ICommand OpenAddMoviesCommand { get; }

        
        public MainViewModel()
        {
            AddClickMoviesCommand = new AsyncRelayCommand(AddMoviesAsync);
            LoadClickMoviesCommand = new AsyncRelayCommand(LoadMoviesAsync);
            OpenAddMoviesCommand = new AsyncRelayCommand(OpenAddMoviesAsync);
        }
        private async Task OpenAddMoviesAsync()
        {
            var addWindow = new AddMoviesWindow();
            addWindow.Show();    
        }
        public async Task LoadMoviesAsync()
        {
            IsLoading = true;
            Info = "Загрузка...";

            try
            {
                using var connection = new SqliteConnection(ConnectionString);
                await connection.OpenAsync();

                string sql = "SELECT Id, Name, Rating, Genres_Id FROM Movies";
                using var command = new SqliteCommand(sql, connection);
                using var reader = await command.ExecuteReaderAsync();

                Movies.Clear();
                while (await reader.ReadAsync())
                {
                    var movie = new Movies
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Rating = reader.GetDouble(2),
                        Genres_Id = reader.GetInt32(3)
                    };
                    Movies.Add(movie);
                }

                Info = $"Загружено фильмов: {Movies.Count}";
            }
            catch (Exception ex)
            {
                Info = $"Ошибка: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
        public async Task AddMoviesAsync()
        {
            if (string.IsNullOrWhiteSpace(Name) || Rating <= 0 || Genres_Id <= 0)
            {
                Info = "Заполните все поля корректно!";
                return;
            }

            IsLoading = true;
            Info = "Добавление...";

            try
            {
                using var connection = new SqliteConnection(ConnectionString);
                await connection.OpenAsync();

                string sql = @"INSERT INTO Movies (Name, Rating, Genres_Id) 
                       VALUES (@Name, @Rating, @Genres_Id)";
                using var command = new SqliteCommand(sql, connection);
                command.Parameters.AddWithValue("@Name", Name);
                command.Parameters.AddWithValue("@Rating", Rating);
                command.Parameters.AddWithValue("@Genres_Id", Genres_Id);

                int rows = await command.ExecuteNonQueryAsync();
                if (rows > 0)
                {
                    Info = "Фильм добавлен!";
                    
                    await LoadMoviesAsync();
                }
                else
                {
                    Info = "Не удалось добавить фильм.";
                }
            }
            catch (Exception ex)
            {
                Info = $"Ошибка: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
        private string _name = "";
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        private double _rating;
        public double Rating
        {
            get => _rating;
            set
            {
                _rating = value;
                OnPropertyChanged();
            }
        }

        private int _genresId;
        public int Genres_Id
        {
            get => _genresId;
            set 
            {
                _genresId = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<Movies> _moviess = new();
        public ObservableCollection<Movies> Moviess
        {
            get => _moviess;
            set
            {
                _moviess = value;
                OnPropertyChanged();
            }
        }

        

        
        
        private string _info = "Нажмите кнопку загрузки";
        public string Info
        {
            get => _info;
            set
            {
                _info = value;
                OnPropertyChanged();
            }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

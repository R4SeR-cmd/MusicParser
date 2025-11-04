using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using MusicParser.Models;
using MusicParser.Services;
using MusicParser.Services.MusicParser.Services;

namespace MusicParser.ViewModels
{
	public class MainWindowViewModel : ViewModelBase
	{
		private readonly MusicService _musicService = new();

		private string _url = "";
		private string _playlistName = "";
		private string _description = "";
		private string _avatar = "";
		private ObservableCollection<Song> _songs = new();

		public string Url
		{
			get => _url;
			set => SetProperty(ref _url, value);
		}

		public string PlaylistName
		{
			get => _playlistName;
			set => SetProperty(ref _playlistName, value);
		}

		public string Description
		{
			get => _description;
			set => SetProperty(ref _description, value);
		}

		public string Avatar
		{
			get => _avatar;
			set => SetProperty(ref _avatar, value);
		}

		public ObservableCollection<Song> Songs
		{
			get => _songs;
			set => SetProperty(ref _songs, value);
		}

		public ICommand LoadCommand { get; }

		public MainWindowViewModel()
		{
			LoadCommand = new RelayCommand(async () => await LoadAsync());
		}

		public async Task LoadAsync()
		{
			if (string.IsNullOrWhiteSpace(Url))
			{
				PlaylistName = "Please enter a valid URL.";
				return;
			}
			try
			{
				var result = await _musicService.ParseAsync(Url);

				PlaylistName = result.playlistName;
				Avatar = result.avatar;
				Description = result.description;
				Songs = new ObservableCollection<Song>(result.songs);
			}
			catch (Exception ex)
			{
				PlaylistName = "Error loading playlist";
				Description = ex.Message;
				Songs = new ObservableCollection<Song>();
			}
		}


	}

	public class RelayCommand : ICommand
	{
		private readonly Func<Task> _execute;
		public RelayCommand(Func<Task> execute) => _execute = execute;
		public event EventHandler? CanExecuteChanged;
		public bool CanExecute(object? parameter) => true;
		public async void Execute(object? parameter) => await _execute();
	}
}

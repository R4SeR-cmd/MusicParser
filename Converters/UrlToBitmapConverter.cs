using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using System;
using System.Globalization;
using System.Net;

namespace MusicParser.Converters
{
	public class UrlToBitmapConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is string url && !string.IsNullOrWhiteSpace(url))
			{
				try
				{
					using var client = new WebClient();
					var data = client.DownloadData(url);
					using var stream = new System.IO.MemoryStream(data);
					return new Bitmap(stream);
				}
				catch
				{
					return null;
				}
			}
			return null;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
			=> throw new NotSupportedException();
	}
}

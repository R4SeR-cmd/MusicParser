using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HtmlAgilityPack;
using Microsoft.Playwright;
using MusicParser.Models;


namespace MusicParser.Services
{
	
	namespace MusicParser.Services
	{
		public class MusicService
		{
			public async Task<(string playlistName, string avatar, string description, List<Song> songs)> ParseAsync(string url)
			{

				using var playwright = await Playwright.CreateAsync();
				var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
				{
					Headless = false // set false to watch it in real-time
				});

				var page = await browser.NewPageAsync();
				await page.GotoAsync(url, new PageGotoOptions
				{
					WaitUntil = WaitUntilState.NetworkIdle // wait for all network calls
				});

				// optional: wait a bit for lazy elements
				await page.WaitForTimeoutAsync(3000);

				// get fully rendered HTML after JS runs
				string content = await page.ContentAsync();

				// close browser
				await browser.CloseAsync();

				var doc = new HtmlDocument();
				doc.LoadHtml(content);

				var possibleNodes = doc.DocumentNode.SelectNodes("//div[contains(@class, '_3bX1IY2t1o6SakF2rd-yk_')]");
				var node = possibleNodes[0];
				if (possibleNodes.Count == 2)
				{
					node = possibleNodes[1];
				}

				if (node is null)
				{
					return (string.Empty, string.Empty, string.Empty, []);
				}
				var songsContainer = node.SelectSingleNode(".//div[@style[contains(., 'height') and contains(., 'width')]]");

				var songNodes = songsContainer.SelectNodes(".//music-image-row");

				if (songNodes == null)
				{
					Console.WriteLine("❌ No song rows found inside playlist.");
					return (string.Empty, string.Empty, string.Empty, []);
				}
				var songs = new List<Song>();

				foreach (var songNode in songNodes)
				{
					var image = songNode.SelectSingleNode(".//music-image")?.GetAttributeValue("src", "") ?? "";
					var title = songNode.SelectSingleNode(".//div[contains(@class,'col1')]//a")?.InnerText?.Trim() ?? "";
					var artist = songNode.SelectSingleNode(".//div[contains(@class,'col2')]//a")?.InnerText?.Trim() ?? "";
					var album = songNode.SelectSingleNode(".//div[contains(@class,'col3')]//a")?.InnerText?.Trim() ?? "";
					var duration = songNode.SelectSingleNode(".//div[contains(@class,'col4')]//span")?.InnerText?.Trim() ?? "";

					songs.Add(new Song
					{
						ImageUrl = image,
						Name = title,
						Artist = artist,
						Album = album,
						Duration = duration
					});
				}

				return (string.Empty, string.Empty, string.Empty, songs);
				
			}
		}
	}


}


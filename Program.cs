using System;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

class Program
{
	[STAThread]
	static void Main()
	{
		var image = LoadImage();

		PopDialog(image);
	}

	static BitmapSource LoadImage()
	{
		string path = Path.Combine(
			Path.GetDirectoryName(typeof(Program).Assembly.Location)!,
			"SillyFace.png");

		using (var stream = File.OpenRead(path))
		{
			var decoder = new PngBitmapDecoder(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);

			return decoder.Frames[0];
		}
	}

	static void PopDialog(BitmapSource image)
	{
		var documentX = new PrintDialogX.PrintDocument();

		documentX.Pages.Add(
			new PrintDialogX.PrintPage()
			{
				Content =
					new Image()
					{
						Source = image
					}
			});

		var printDialogX =
			new PrintDialogX.PrintDialog.PrintDialog()
			{
				Document = documentX
			};

		printDialogX.ShowDialog();
	}
}

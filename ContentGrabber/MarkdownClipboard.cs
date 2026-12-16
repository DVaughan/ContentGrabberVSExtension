using System.Runtime.InteropServices;
using System.Windows;

using Microsoft.VisualStudio.Shell;

namespace ContentGrabber
{
	static class MarkdownClipboard
	{
		const int ClipboardCannotOpen = unchecked((int)0x800401D0);

		public static void SetText(string markdown)
		{
			ThreadHelper.ThrowIfNotOnUIThread();

			var data = new DataObject(DataFormats.UnicodeText, markdown);
			Clipboard.SetDataObject(data, copy: false);

			try
			{
				Clipboard.Flush();
			}
			catch (ExternalException ex)
				when (ex.ErrorCode == ClipboardCannotOpen
					  && Clipboard.IsCurrent(data))
			{
				/* The Markdown is still available while Visual Studio is open. */
			}
		}
	}
}
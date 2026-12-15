using System.ComponentModel;
using System.Runtime.InteropServices;

using Microsoft.VisualStudio.Shell;

namespace ContentGrabber
{
	[Guid("b78af0b2-989a-4e37-9ac4-56103b4c64b0")]
	public sealed class ContentGrabberOptions : DialogPage
	{
		[Category("Markdown")]
		[DisplayName("Include full file paths")]
		[Description("Adds the absolute file path to each Markdown header.")]
		[DefaultValue(true)]
		public bool IncludeFullFilePaths { get; set; } = true;
	}
}
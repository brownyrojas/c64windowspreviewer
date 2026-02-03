using System;
using System.Runtime.InteropServices;
using SharpShell.Attributes;
using SharpShell.SharpPreviewHandler;

namespace C64PreviewHandler
{
    [ComVisible(true)]
    // This attribute was missing and is required for RegAsm to work:
    [PreviewHandler]
    [COMServerAssociation(AssociationType.ClassOfExtension, ".prg", ".bin")]
    [DisplayName("C64 Image Preview Handler")]
    [Guid("D8F015C0-C4C4-49E0-80E2-5D6C23111972")]
    public class C64PreviewHandler : SharpPreviewHandler
    {
        protected override PreviewHandlerControl DoPreview()
        {
            // Create our UI control
            var handler = new C64PreviewControl();

            // Pass the file path to our logic
            handler.LoadFile(SelectedFilePath);

            // Return the UI control to Windows Explorer
            return handler;
        }
    }
}
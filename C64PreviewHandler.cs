using System;
using System.Runtime.InteropServices;
using SharpShell.Attributes;
using SharpShell.SharpPreviewHandler;

namespace C64PreviewHandler
{
    [ComVisible(true)]
    // This attribute was missing and is required for RegAsm to work:
    [PreviewHandler]
    // Also handle Koala files (.koa, .kla)
    [COMServerAssociation(AssociationType.ClassOfExtension, ".prg", ".bin", ".koa", ".kla")]
    [DisplayName("C64 Image Preview Handler")]
    [Guid("8B5B0F07-0414-4B7F-982F-9CBFB71F424A")]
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
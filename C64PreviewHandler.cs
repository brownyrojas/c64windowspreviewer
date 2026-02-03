using System.Runtime.InteropServices;
using SharpShell.Attributes;
using SharpShell.SharpPreviewHandler;

namespace C64PreviewHandler
{
    [ComVisible(true)]
    [COMServerAssociation(AssociationType.ClassOfExtension, ".prg", ".bin")]
    [DisplayName("C64 Image Preview Handler")]
    [Guid("D8F015C0-C9C4-49E0-80E2-5D6C11223344")] // Generate a unique GUID here!
    public class C64PreviewHandler : SharpPreviewHandler
    {
        protected override PreviewHandlerControl DoPreview()
        {
            // Create the UI Control
            var handler = new C64PreviewControl();

            // Pass the file path selected in Explorer
            handler.LoadFile(SelectedFilePath);

            return handler;
        }
    }
}
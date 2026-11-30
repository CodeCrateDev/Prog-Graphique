// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

using Microsoft.UI.Xaml;

namespace SharedUtils
{
    public sealed class WindowHelper
    {
        public static Window WinHandle { get; private set; }

        public static void Init(Window window)
        {
            WinHandle = window;
        }
    }
}

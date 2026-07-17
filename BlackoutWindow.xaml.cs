using System.Windows;
namespace BlackScreens.CustomHotkeys
{
    public partial class BlackoutWindow : Window
    {
        public BlackoutWindow(System.Windows.Forms.Screen screen, bool hideCursor)
        {
            InitializeComponent(); WindowStartupLocation=WindowStartupLocation.Manual;
            Left=screen.Bounds.Left; Top=screen.Bounds.Top; Width=screen.Bounds.Width; Height=screen.Bounds.Height;
            if(hideCursor) Cursor=System.Windows.Input.Cursors.None;
        }
    }
}

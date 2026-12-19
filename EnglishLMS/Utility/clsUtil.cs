using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace EnglishLMS.Utility
{
    internal class clsUtil
    {
        public static void AddResponsivenessToFitAnyDisplayScale(Window window,Grid grid)
        {
            DpiScale dpi = VisualTreeHelper.GetDpi(window);

            grid.LayoutTransform = new ScaleTransform(
                1.0 / dpi.DpiScaleX,
                1.0 / dpi.DpiScaleY
            );
        }
    }
}

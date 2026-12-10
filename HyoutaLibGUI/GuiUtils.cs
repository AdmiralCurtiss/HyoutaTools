using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyoutaLibGUI {
	internal static class GuiUtils {
		public static System.Drawing.Bitmap SystemBitmapFromHyoutaBitmap(HyoutaUtils.Image2D.Bitmap bitmap) {
			if (bitmap == null) {
				return null;
			}

			int width = bitmap.Width;
			int height = bitmap.Height;
			var output = new System.Drawing.Bitmap(width, height);
			for (int y = 0; y < height; ++y) {
				for (int x = 0; x < width; ++x) {
					HyoutaUtils.Image2D.Color c = bitmap.GetPixel(x, y);
					output.SetPixel(x, y, System.Drawing.Color.FromArgb(c.A, c.R, c.G, c.B));
				}
			}
			return output;
		}
	}
}

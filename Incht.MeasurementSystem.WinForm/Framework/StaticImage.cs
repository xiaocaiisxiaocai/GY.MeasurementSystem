using Incht.Windows.FontImages;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace Incht.WinForm
{
    static class StaticImage
    {
        public static readonly Image ManageAdd = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_PLUS, 18, Color.Green);
        public static readonly Image ManageModify = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_EDIT, 18, Color.DodgerBlue);
        public static readonly Image ManageCopy = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_COPY, 18, Color.DeepSkyBlue);
        public static readonly Image ManageDelete = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_TRASH_O, 18, Color.Crimson);
        public static readonly Image ManageSearch = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_SEARCH, 18, Color.DimGray);
        public static readonly Image ManageSave = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_SAVE, 18, Color.DimGray);
        public static readonly Image ManageCheck = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_CHECK_SQUARE_O, 18, Color.DimGray);

        public static readonly Image StatusInfo = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_INFO_CIRCLE, 60, Color.DeepSkyBlue);
        public static readonly Image StatusBell = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_BELL_O, 60, Color.DeepSkyBlue);
        public static readonly Image StatusSuccess = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_CHECK_CIRCLE, 60, Color.Lime);
        public static readonly Image StatusError = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_WINDOW_CLOSE, 60, Color.Red);

        public static readonly Image StatusConnect = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_CODE_FORK, 60, Color.Lime);
        public static readonly Image StatusDisconnect = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_MINUS_CIRCLE, 60, Color.Red);

        public static readonly Image StatusUser = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_USERS, 60, Color.DeepSkyBlue);
        public static readonly Image StatusComputer = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_WINDOWS, 60, Color.DeepSkyBlue);

        public static readonly Image Referencecs = FontAwesome.GetFontAwesomeImage(FontAwesomeType.FA_CALCULATOR, 25, Color.DeepSkyBlue);

    }
}

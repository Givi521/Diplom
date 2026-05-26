using System.IO;

namespace Podgotovka
{
    public partial class Товар
    {
        public string FullImagePath
        {
            get
            {
                if (string.IsNullOrEmpty(Фото))
                    return "pack://application:,,,/Assets/picture.png";

                if (File.Exists(Фото))
                    return Фото;

                return "pack://application:,,,/Assets/picture.png";
            }
        }

        public decimal Цена_со_скидкой
        {
            get
            {
                if (ДействующаяСкидка > 0)
                    return Цена * (100 - ДействующаяСкидка) / 100;
                return Цена;
            }
        }
    }
}
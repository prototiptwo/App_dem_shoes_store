using System;

namespace App_dem.Model
{
    public partial class Товар
    {
        public string Наименование_товара => Наименование;
        public string Единица_измерения => Единица;
        public string Категория_товара => Категория;
        public int Кол_во_на_складе => Количество ?? 0;
        public string Описание_товара => Описание;
        public decimal Действующая_скидка => Convert.ToDecimal(Скидка ?? 0);
        public decimal Цена_со_скидкой => (Цена ?? 0m) * (100m - Действующая_скидка) / 100m;
        public string FullImagePath => string.IsNullOrWhiteSpace(Фото)
            ? "/Assets/picture.png"
            : $"/Assets/{Фото}";
    }
}

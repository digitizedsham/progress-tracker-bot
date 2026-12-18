namespace ProgressTrackerBot.Host.Common.SvgGenerators;

/// <summary>
/// Константы для генерации svg.
/// </summary>
internal static class SvgConstants
{
    /// <summary>
    /// Константы ячеек дней.
    /// </summary>
    public static class CellConstants
    {
        /// <summary>
        /// Размер ячейки дня.
        /// </summary>
        public const int CellSize = 28;
        
        /// <summary>
        /// Радиус скругления ячейки дня.
        /// </summary>
        public const int CellRadius = 4;

        /// <summary>
        /// Расстояние между ячейками дней.
        /// </summary>
        public const int CellDistance = 4;

        /// <summary>
        /// Отступы в разметке ячеек дня.
        /// </summary>
        public const int CellOffset = CellSize + CellDistance;

        /// <summary>
        /// Цвет по умолчанию для ячейки дня.
        /// </summary>
        public const string DefaultCellColor = "#272944";

        /// <summary>
        /// Цвет для красной ячейки дня.
        /// </summary>
        public const string RedCellColor = "#961919";

        /// <summary>
        /// Цвет для зеленой ячейки дня.
        /// </summary>
        public const string GreenCellColor = "#199619";

        /// <summary>
        /// Цвет рамки для ячейки текущего дня.
        /// </summary>
        public const string GoldenStrokeColor = "#FFC800";

        /// <summary>
        /// Ширина рамки для ячейки текущего дня.
        /// </summary>
        public const int GoldenStrokeWidth = 4;
    }

    /// <summary>
    /// Константы для заголовка.
    /// </summary>
    public static class HeaderConstants
    {
        /// <summary>
        /// Настройки отображения заголовка.
        /// </summary>
        public const string HeaderParams =
            "x=\"50%\" y=\"10%\" text-anchor=\"middle\" dominant-baseline=\"central\" fill=\"#FAFAFA\" font-size=\"30\" font-weight=\"bold\" font-family=\"Liberation Sans\"";
    }

    /// <summary>
    /// Константы заднего фона.
    /// </summary>
    public static class BackgroundConstants
    {
        /// <summary>
        /// Цвет заднего фона svg.
        /// </summary>
        public const string BackgroundColor = "#111827";
    }

    /// <summary>
    /// Константы подписей.
    /// </summary>
    public static class LabelsConstants
    {
        /// <summary>
        /// Стили для подписей.
        /// </summary>
        public const string LabelClass = ".label { fill: #d2d2d2; font-family: Liberation Sans; font-size: 25px; }";

        /// <summary>
        /// Смещение блока с подписями дней недели по оси Y.
        /// </summary>
        public const int DaysOfWeekLabelsYTranslate = 83;

        /// <summary>
        /// Смещение подписи месяца по оси Y.
        /// </summary>
        public const int MonthLabelsYTranslate = -20;
    }
    
    /// <summary>
    /// Константы групп с месяцами.
    /// </summary>
    public static class MonthGroupsConstants
    {
        /// <summary>
        /// Смещение группы предыдущего месяца по оси X (относительно группы с подписями дней недели).
        /// </summary>
        public const int PreviousMonthGroupXTranslate = 40;

        /// <summary>
        /// Смещение группы предыдущего месяца по оси Y.
        /// </summary>
        public const int MonthGroupYTranslate = 60;
    }

    /// <summary>
    /// Коснстанты для общей группы.
    /// </summary>
    public static class CommonGroupConstants
    {
        /// <summary>
        /// Смещение общей группы по оси Y.
        /// </summary>
        public const int CommonGroupYTranslate = 50;
    }

    /// <summary>
    /// Константы ссылки на бота.
    /// </summary>
    public static class LinkConstants
    {
        /// <summary>
        /// Настройки отображения заголовка.
        /// </summary>
        public const string LinkParams =
            "x=\"595\" y=\"375\" fill=\"#464664\" font-size=\"19\" text-anchor=\"middle\" dominant-baseline=\"central\" font-weight=\"bold\" font-family=\"Liberation Sans\"";
    }
}
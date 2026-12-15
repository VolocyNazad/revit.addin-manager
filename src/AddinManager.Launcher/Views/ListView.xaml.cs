namespace AddinManager.Launcher.Views;

/// <summary>
/// Вид зоны списка: поиск, кнопка обновления, фильтр по scope/версии, сортировка и группировка в тулбаре
/// (см. ListViewModel), ниже — строки .addin файлов: toggle, имя файла, строка метаданных и Vendor.
/// Механика встроенного переименования вынесена в <c>InlineRenameBehavior</c>; code-behind — только
/// композиция вида.
/// </summary>
public partial class ListView
{
    /// <summary>Создает вид.</summary>
    public ListView() => InitializeComponent();
}

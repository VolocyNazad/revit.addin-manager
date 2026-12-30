namespace AddinManager.Testing;

/// <summary>
/// Конструкторы XML-разметки манифеста, общие для headless-тестов. Одно определение удерживает все тесты на одной и той же
/// допустимой форме вместо десяти почти одинаковых локальных копий.
/// </summary>
public static class TestManifestXml
{
    /// <summary>Создаёт одну допустимую запись <c>Application</c> с заданным отображаемым именем.</summary>
    /// <param name="name">Значение элемента <c>Name</c>.</param>
    public static string ValidAddin(string name) => $"""
        <RevitAddIns>
          <AddIn Type="Application">
            <Name>{name}</Name>
            <Assembly>a.dll</Assembly>
            <AddInId>11111111-1111-1111-1111-111111111111</AddInId>
            <FullClassName>A.App</FullClassName>
          </AddIn>
        </RevitAddIns>
        """;
}

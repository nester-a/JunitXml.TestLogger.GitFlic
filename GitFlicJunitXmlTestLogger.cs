using Microsoft.VisualStudio.TestPlatform.ObjectModel;

namespace JunitXml.TestLogger.GitFlic
{
    /// <summary>
    /// VSTest-логгер JUnit XML, формирующий отчёт с корневым элементом <c>testsuite</c>,
    /// который корректно разбирается GitFlic.
    /// </summary>
    [FriendlyName(FriendlyNameValue)]
    [ExtensionUri(ExtensionUriValue)]
    public class GitFlicJunitXmlTestLogger : Spekt.TestLogger.TestLogger
    {
        /// <summary>Уникальный URI расширения логгера.</summary>
        public const string ExtensionUriValue = "logger://Exams/JUnitXmlGitFlicLogger/v1";

        /// <summary>Имя логгера для параметра <c>--logger</c>.</summary>
        public const string FriendlyNameValue = "gitflic-junit";

        /// <summary>
        /// Создаёт логгер с сериализатором, нормализующим корневой элемент JUnit-отчёта.
        /// </summary>
        public GitFlicJunitXmlTestLogger()
            : base(new SingleTestsuiteJunitXmlSerializer())
        {
        }

        /// <inheritdoc />
        protected override string DefaultTestResultFile => "TestResults.xml";
    }
}

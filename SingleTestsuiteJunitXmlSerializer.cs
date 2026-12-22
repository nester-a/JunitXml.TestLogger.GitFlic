using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestPlatform.Extension.Junit.Xml.TestLogger;
using Spekt.TestLogger.Core;

namespace JunitXml.TestLogger.GitFlic
{
    /// <summary>
    /// Оборачивает <see cref="JunitXmlSerializer"/> и преобразует корневой элемент
    /// <c>testsuites</c> в <c>testsuite</c>, как ожидает GitFlic.
    /// </summary>
    public sealed class SingleTestsuiteJunitXmlSerializer : ITestResultSerializer
    {
        private readonly JunitXmlSerializer _inner = new JunitXmlSerializer();

        /// <inheritdoc />
        public IInputSanitizer InputSanitizer => _inner.InputSanitizer;

        /// <inheritdoc />
        public string Serialize(
            LoggerConfiguration loggerConfiguration,
            TestRunConfiguration runConfiguration,
            List<TestResultInfo> results,
            List<TestMessageInfo> messages)
        {
            var xml = _inner.Serialize(loggerConfiguration, runConfiguration, results, messages);
            var document = XDocument.Parse(xml);
            var suites = document.Root?.Elements("testsuite").ToList() ?? new List<XElement>();

            if (suites.Count == 0)
            {
                return new XDocument(CreateEmptyTestSuite(runConfiguration)).ToString();
            }

            if (suites.Count == 1)
            {
                return new XDocument(suites[0]).ToString();
            }

            return new XDocument(MergeTestSuites(suites)).ToString();
        }

        private static XElement CreateEmptyTestSuite(TestRunConfiguration runConfiguration)
        {
            return new XElement(
                "testsuite",
                new XAttribute("name", "tests"),
                new XAttribute("tests", 0),
                new XAttribute("skipped", 0),
                new XAttribute("failures", 0),
                new XAttribute("errors", 0),
                new XAttribute("time", 0),
                new XAttribute("timestamp", runConfiguration.StartTime.ToString("s", CultureInfo.InvariantCulture)),
                new XAttribute("hostname", Environment.MachineName),
                new XAttribute("id", 0),
                new XAttribute("package", "tests"));
        }

        private static XElement MergeTestSuites(IReadOnlyCollection<XElement> suites)
        {
            var testCases = suites
                .SelectMany(suite => suite.Elements("testcase"))
                .ToList();

            var name = string.Join(
                ", ",
                suites
                    .Select(suite => (string?)suite.Attribute("name"))
                    .Where(value => !string.IsNullOrWhiteSpace(value)));

            var timestamp = suites
                .Select(suite => (string?)suite.Attribute("timestamp"))
                .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))
                ?? DateTime.Now.ToString("s", CultureInfo.InvariantCulture);

            var hostname = suites
                .Select(suite => (string?)suite.Attribute("hostname"))
                .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))
                ?? Environment.MachineName;

            var tests = suites.Sum(suite => GetIntAttribute(suite, "tests"));
            var skipped = suites.Sum(suite => GetIntAttribute(suite, "skipped"));
            var failures = suites.Sum(suite => GetIntAttribute(suite, "failures"));
            var errors = suites.Sum(suite => GetIntAttribute(suite, "errors"));
            var time = suites.Sum(suite => GetDoubleAttribute(suite, "time"));

            if (tests == 0 && testCases.Count > 0)
            {
                tests = testCases.Count;
            }

            var merged = new XElement(
                "testsuite",
                new XAttribute("name", string.IsNullOrWhiteSpace(name) ? "tests" : name),
                new XAttribute("tests", tests),
                new XAttribute("skipped", skipped),
                new XAttribute("failures", failures),
                new XAttribute("errors", errors),
                new XAttribute("time", time.ToString("0.0000000", CultureInfo.InvariantCulture)),
                new XAttribute("timestamp", timestamp),
                new XAttribute("hostname", hostname),
                new XAttribute("id", 0),
                new XAttribute("package", string.IsNullOrWhiteSpace(name) ? "tests" : name));

            foreach (var testCase in testCases)
            {
                merged.Add(new XElement(testCase));
            }

            return merged;
        }

        private static int GetIntAttribute(XElement element, string name)
        {
            var value = (string?)element.Attribute(name);
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result)
                ? result
                : 0;
        }

        private static double GetDoubleAttribute(XElement element, string name)
        {
            var value = (string?)element.Attribute(name);
            return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result)
                ? result
                : 0d;
        }
    }
}

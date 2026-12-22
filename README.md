# JunitXml.TestLogger.GitFlic

A VSTest JUnit XML logger that produces a report with a root `<testsuite>` element.
Designed for GitFlic CI, which does not parse the `<testsuites>` wrapper.

This package is a thin wrapper over `JunitXml.TestLogger 8.0.0`: all parameters
(`LogFilePath`, `MethodFormat`, `FailureBodyFormat`, `StoreConsoleOutput`) are supported.
This package replaces `JunitXml.TestLogger` — do not reference both packages at the same time.

## Usage

Add the package to your test project instead of `JunitXml.TestLogger`:

```xml
<PackageReference Include="JunitXml.TestLogger.GitFlic" Version="1.0.0" PrivateAssets="all" />
```

Run tests with the `gitflic-junit` logger:

```bash
dotnet test --logger "gitflic-junit;LogFilePath=TestResults/junit.xml;MethodFormat=Class;FailureBodyFormat=Verbose"
```

When tests run across multiple test assemblies, the report merges their `testcase` elements
into a single root `<testsuite>` with aggregated counters.

VSTest only (Microsoft.Testing.Platform is not supported).

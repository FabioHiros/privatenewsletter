; Unshipped analyzer release
; https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|-------
DUNE001 | Dune.Hygiene | Error | NoCommentsAnalyzer
DUNE002 | Dune.Exceptions | Error | NoPragmaSuppressionAnalyzer
DUNE003 | Dune.Exceptions | Error | NoSuppressMessageAnalyzer
DUNE004 | Dune.Layout | Error | OneTypePerFileAnalyzer
DUNE005 | Dune.Layout | Error | FileNameMatchesTypeAnalyzer
DUNE006 | Dune.Boundaries | Error | FeatureIsolationAnalyzer
DUNE007 | Dune.Footguns | Error | NoAsyncVoidAnalyzer
DUNE008 | Dune.Boundaries | Error | FeaturePublicSurfaceAnalyzer
DUNE009 | Dune.Footguns | Error | HandlersReturnResultsAnalyzer

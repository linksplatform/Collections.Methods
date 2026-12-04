using System.Diagnostics.CodeAnalysis;

// The methods work over storage the inheritor owns, so the root lives wherever the
// inheritor keeps it (a field, a memory-mapped header) and the trees update it in place,
// as the public Attach(ref root, node) and Detach(ref root, node) do.
[assembly: SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The root is stored by the inheritor and updated in place.", Scope = "namespaceanddescendants", Target = "~N:Platform.Collections.Methods")]

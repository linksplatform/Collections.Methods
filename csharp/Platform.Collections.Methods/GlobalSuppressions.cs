using System.Diagnostics.CodeAnalysis;

// The methods work over storage the inheritor owns, so the root lives wherever the
// inheritor keeps it (a field, a memory-mapped header) and the trees update it in place,
// as the public Attach(ref root, node) and Detach(ref root, node) do.
[assembly: SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The root is stored by the inheritor and updated in place.", Scope = "namespaceanddescendants", Target = "~N:Platform.Collections.Methods")]

// These public base types are inherited by consumers. Keep their published names
// and class inheritance contracts while upgrading the analyzer.
[assembly: SuppressMessage("Minor Code Smell", "S101:Types should be named in PascalCase", Justification = "AVL is the published algorithm acronym and public type name.", Scope = "type", Target = "~T:Platform.Collections.Methods.Trees.SizedAndThreadedAVLBalancedTreeMethods`1")]
[assembly: SuppressMessage("Minor Code Smell", "S101:Types should be named in PascalCase", Justification = "AVL matches the published tree interface and algorithm family.", Scope = "type", Target = "~T:Platform.Collections.Methods.Trees.ISizedAndThreadedAVLBalancedTreeMethods`2")]
[assembly: SuppressMessage("Minor Code Smell", "S101:Types should be named in PascalCase", Justification = "AVL matches the published tree interface and algorithm family.", Scope = "type", Target = "~T:Platform.Collections.Methods.Trees.SizedAndThreadedAVLBalancedTreeAlgorithms")]
[assembly: SuppressMessage("Major Code Smell", "S1694:An abstract class should have both abstract and concrete methods", Justification = "Changing this public storage base class to an interface would break derived consumers.", Scope = "type", Target = "~T:Platform.Collections.Methods.Lists.DoublyLinkedListMethodsBase`1")]

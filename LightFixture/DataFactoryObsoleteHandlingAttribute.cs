namespace LightFixture;

/// <summary>
/// Enables application of common patterns for dealing with Obsolete members.
/// </summary>
/// <param name="behavior">The behavior to apply.</param>
[AttributeUsage(AttributeTargets.Class)]
#pragma warning disable CS9113 // Parameter is target for source generation.
public sealed class DataFactoryObsoleteHandlingAttribute(ObsoleteHandlingBehavior behavior) : Attribute;
#pragma warning restore CS9113

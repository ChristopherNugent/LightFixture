using Shouldly;

namespace LightFixture.Tests;

[DataFactory(typeof(InitOnlyType))]
[DataFactory(typeof(RequiredType))]
[DataFactory(typeof(RecordType))]
[DataFactory(typeof(StructType))]
[DataFactory(typeof(OuterType))]
[DataFactory(typeof(SelfReferencingRequiredType))]
public sealed partial class InitAndRequiredPropertyTests
{
    [Fact]
    public void InitOnlyPropertiesAreResolved()
    {
        var provider = new DataProviderBuilder()
            .Customize(this)
            .Build();

        var data = provider.Resolve<InitOnlyType>();

        data.Value
            .ShouldNotBeNull()
            .ShouldSatisfyAllConditions(
                d => d.SomeInt.ShouldNotBe(0),
                d => d.SomeString.ShouldNotBeNull());
    }

    [Fact]
    public void RequiredPropertiesAreResolved()
    {
        var provider = new DataProviderBuilder()
            .Customize(this)
            .Build();

        var data = provider.Resolve<RequiredType>();

        data.Value
            .ShouldNotBeNull()
            .ShouldSatisfyAllConditions(
                d => d.SomeInt.ShouldNotBe(0),
                d => d.SomeString.ShouldNotBeNull());
    }

    [Fact]
    public void RecordWithInitPropertiesIsResolved()
    {
        var provider = new DataProviderBuilder()
            .Customize(this)
            .Build();

        var data = provider.Resolve<RecordType>();

        data.Value
            .ShouldNotBeNull()
            .ShouldSatisfyAllConditions(
                d => d.SomeInt.ShouldNotBe(0),
                d => d.SomeString.ShouldNotBeNull());
    }

    private sealed class InitOnlyType
    {
        public int SomeInt { get; init; }

        public string? SomeString { get; init; }
    }

    private sealed class RequiredType
    {
        public required int SomeInt { get; set; }

        public required string SomeString { get; set; }
    }

    private sealed record RecordType(int SomeInt)
    {
        public string? SomeString { get; init; }
    }

    [Fact]
    public void StructWithRequiredMembersIsResolved()
    {
        var provider = new DataProviderBuilder()
            .Customize(this)
            .Build();

        var data = provider.Resolve<StructType>();

        data.Value.SomeInt.ShouldNotBe(0);
    }

    [Fact]
    public void NestedRequiredReferenceTypeIsResolved()
    {
        var provider = new DataProviderBuilder()
            .Customize(this)
            .Build();

        var data = provider.Resolve<OuterType>();

        data.Value
            .ShouldNotBeNull()
            .Inner.ShouldNotBeNull()
            .SomeInt.ShouldNotBe(0);
    }

    [Fact]
    public void UnresolvedRequiredNonNullableReferencePropertyFallsBackToDefault()
    {
        // Self-reference trips the recursion guard, so the required, non-nullable
        // `Self` property can never be resolved and must fall back to `default!`.
        var provider = new DataProviderBuilder()
            .Customize(this)
            .Build();

        var data = provider.Resolve<SelfReferencingRequiredType>();

        data.Value.ShouldNotBeNull().Self.ShouldBeNull();
    }

    private struct StructType
    {
        public required int SomeInt { get; set; }
    }

    private sealed class InnerReferenceType
    {
        public int SomeInt { get; init; }
    }

    private sealed class OuterType
    {
        public required InnerReferenceType Inner { get; init; }
    }

    private sealed class SelfReferencingRequiredType
    {
        public required SelfReferencingRequiredType Self { get; set; }
    }
}

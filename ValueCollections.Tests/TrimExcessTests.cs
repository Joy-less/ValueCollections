namespace ValueCollections.Tests;

public class TrimExcessTests {
    [Fact]
    public void GrowingTrimmedListKeepsOtherListsIndependent() {
        using ValueList<string> trimmed = new(4) { "a" };
        trimmed.TrimExcess();
        trimmed.Capacity.ShouldBe(1);

        using ValueList<string> first = new(4) { "b" };
        trimmed.Add("d");
        using ValueList<string> second = new(4) { "c" };

        first.ToList().ShouldBe(["b"]);
        trimmed.ToList().ShouldBe(["a", "d"]);
    }
    [Fact]
    public void DisposingTrimmedStackKeepsProjectionIndependent() {
        using (ValueStack<string> stack = new(4)) {
            stack.Push("a");
            stack.TrimExcess();
            stack.Capacity.ShouldBe(1);
            stack.Peek().ShouldBe("a");
        }

        using ValueStack<string> source = new(["a", "b", "c", "d"]);
        using var result = source.Select(value => value);
        source.ToList().ShouldBe(["d", "c", "b", "a"]);
        result.ToList().ShouldBe(["d", "c", "b", "a"]);
    }
    [Fact]
    public void GrowingTrimmedSetKeepsOtherSetsIndependent() {
        using ValueHashSet<char> trimmed = new(4) { 'a' };
        trimmed.TrimExcess();
        trimmed.Capacity.ShouldBe(1);

        using ValueHashSet<char> first = new(4) { 'b' };
        trimmed.Add('d');
        using ValueHashSet<char> second = new(4) { 'c' };

        first.Contains('b').ShouldBeTrue();
        trimmed.Contains('a').ShouldBeTrue();
    }
    [Fact]
    public void GrowingTrimmedDictionaryKeepsOtherDictionariesIndependent() {
        using ValueDictionary<int, string> trimmed = new(4) { [1] = "a" };
        trimmed.TrimExcess();
        trimmed.Capacity.ShouldBe(1);

        using ValueDictionary<int, string> first = new(4) { [2] = "b" };
        trimmed.Add(4, "d");
        using ValueDictionary<int, string> second = new(4) { [3] = "c" };

        first[2].ShouldBe("b");
        trimmed[1].ShouldBe("a");
    }
}
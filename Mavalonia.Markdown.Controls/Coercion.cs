using Avalonia;

namespace Mavalonia.Markdown.Controls;

///<summary>What the properties of the controls are made when they're given what they can't be.</summary>
static class Coercion
{
   ///<summary><paramref name="value"/> in place of null, which a binding may give for what can't be null.</summary>
   internal static Func<AvaloniaObject, TValue, TValue> InsteadOfNull<TValue>(TValue value) where TValue : class => (_, given) => (TValue?)given ?? value;
}

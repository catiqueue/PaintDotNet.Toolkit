using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

public delegate void Binder<in TOptions, in T>(PropertyCollection props, TOptions options);

// // is there a point?
// public delegate void ResolvedBinder();

// public static class Binder {
//   // public static Binder<TSettings, T> From<TSettings, T>(BindSource<T> source, BindTarget<TSettings, T> target) {
//     // return 
//   // }
// }

// public static partial class Extensions {
//   extension<TSettings, T>(Binder<TSettings, T> binder) {
//     public ResolvedBinder Resolve(PropertyCollection props, TSettings settings) => () => binder(props, settings);
//   }
// }
/*
AI suggested alternative to unions:

// The shared base entity
public abstract sealed record CustomCallback
{
    // Private constructor prevents external inheritance, locking down the "enum" variants
    private CustomCallback() { }

    // Variant 1: Wraps a delegate that takes a string
    public sealed record OnSuccess(Action<string> Action) : CustomCallback;

    // Variant 2: Wraps a completely different delegate signature
    public sealed record OnFailure(Action<int, string> Action) : CustomCallback;
}

public class CallbackProcessor
{
    // A single list or variable can now hold either delegate type under the shared base
    public void ExecuteCallback(CustomCallback callback)
    {
        _ = callback switch
        {
            CustomCallback.OnSuccess success => InvokeSuccess(success.Action),
            CustomCallback.OnFailure failure => InvokeFailure(failure.Action),
            // No default case needed if compiler handles exhaustiveness checking
        };
    }

    private int InvokeSuccess(Action<string> action)
    {
        action("Operation completed perfectly!");
        return 0;
    }

    private int InvokeFailure(Action<int, string> action)
    {
        action(500, "Internal Server Error");
        return 0;
    }
}

var processor = new CallbackProcessor();

// Create and pass the first delegate variant
CustomCallback successToken = new CustomCallback.OnSuccess(message => 
    Console.WriteLine($"[SUCCESS] {message}"));

// Create and pass the second delegate variant
CustomCallback failureToken = new CustomCallback.OnFailure((code, error) => 
    Console.WriteLine($"[ERROR {code}] {error}"));

processor.ExecuteCallback(successToken);
processor.ExecuteCallback(failureToken);

*/
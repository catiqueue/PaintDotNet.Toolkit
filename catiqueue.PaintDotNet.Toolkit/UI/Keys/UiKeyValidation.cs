namespace catiqueue.PaintDotNet.Toolkit.UI;

/// <summary>
/// Internal one-time key validators shared by the public <see cref="UiKey"/> and
/// <see cref="UiLocalKey"/> value types. Full keys are dot-separated paths with non-empty,
/// non-whitespace, dot-free segments; local and root keys are single dot-free segments.
/// </summary>
internal static class UiKeyValidation {
  /// <summary>Validates a full dot-separated node key and returns it unchanged.</summary>
  public static string ValidateFullKey(string key, string parameterName = "key") {
    Guard.NotNullOrWhiteSpace(key, "A UI node key cannot be null, empty, or whitespace.", parameterName);

    var segmentStart = 0;
    while (segmentStart <= key.Length) {
      var dotIndex = key.IndexOf('.', segmentStart);
      var segmentEnd = dotIndex < 0 ? key.Length : dotIndex;
      if (segmentEnd == segmentStart)
        throw new System.ArgumentException($"A UI node key cannot contain empty segments: '{key}'.", parameterName);

      var segment = key[segmentStart..segmentEnd];
      if (string.IsNullOrWhiteSpace(segment))
        throw new System.ArgumentException($"A UI node key cannot contain whitespace-only segments: '{key}'.", parameterName);

      if (dotIndex < 0)
        break;
      segmentStart = dotIndex + 1;
    }
    return key;
  }

  /// <summary>Validates a dot-free local key and returns it unchanged.</summary>
  public static string ValidateLocalKey(string localKey, string parameterName = "localKey") {
    Guard.NotNullOrWhiteSpace(localKey, "A local key cannot be null, empty, or whitespace.", parameterName);
    Guard.Argument(!localKey.Contains('.'), $"A local key cannot contain '.': '{localKey}'.", parameterName);
    return localKey;
  }

  /// <summary>Validates a dot-free root key and returns it unchanged.</summary>
  public static string ValidateRootKey(string rootKey, string parameterName = "rootKey") {
    Guard.NotNullOrWhiteSpace(rootKey, "A root key cannot be null, empty, or whitespace.", parameterName);
    Guard.Argument(!rootKey.Contains('.'), $"A root key cannot contain '.': '{rootKey}'.", parameterName);
    return rootKey;
  }
}

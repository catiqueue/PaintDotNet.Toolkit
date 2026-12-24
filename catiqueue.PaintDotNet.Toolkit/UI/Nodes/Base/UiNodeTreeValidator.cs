using System;
using System.Collections.Generic;
using System.Linq;
using catiqueue.PaintDotNet.Toolkit.UI.Builders;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Tabs;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

/// <summary>
/// Validates a materialized UI node tree before it is compiled. Raw node construction bypasses
/// the builder context's duplicate registration, so this pass verifies key format/hierarchy,
/// key uniqueness, value-node property names, and structural child types.
/// </summary>
internal static class UiNodeTreeValidator {
  /// <summary>Validates the whole tree rooted at <paramref name="root"/>.</summary>
  public static void Validate(IUiNode root) {
    ArgumentNullException.ThrowIfNull(root);
    // The root key is a single dot-free path segment, matching the builder root rule.
    UiBuilderBase.ValidateRootKey(root.Key);
    var seenKeys = new HashSet<string>(StringComparer.Ordinal);
    ValidateNode(root, parent: null, seenKeys);
  }

  /// <summary>Recursively validates one node and its children.</summary>
  private static void ValidateNode(IUiNode node, IUiNode? parent, HashSet<string> seenKeys) {
    // Re-check the full key format so custom IUiNode implementations receive the same rules
    // as built-in nodes constructed through UiNodeBase.
    UiBuilderBase.ValidateKey(node.Key);
    if (!seenKeys.Add(node.Key)) {
      var parentContext = parent is null
        ? "the root"
        : $"a child of '{parent.Key}' ({parent.GetType().Name})";
      throw new InvalidOperationException(
        $"UI tree contains duplicate node key '{node.Key}' at node '{node.Key}' ({node.GetType().Name}, {parentContext}).");
    }

    if (parent is not null) {
      // Every direct child key must add exactly one path segment to its parent key.
      var expectedPrefix = parent.Key + ".";
      if (!node.Key.StartsWith(expectedPrefix, StringComparison.Ordinal)) {
        throw new InvalidOperationException(
          $"UI node '{node.Key}' ({node.GetType().Name}) is a child of '{parent.Key}' ({parent.GetType().Name}) " +
          $"but its key must start with '{expectedPrefix}'.");
      }
      var segment = node.Key[expectedPrefix.Length..];
      if (segment.Length == 0 || string.IsNullOrWhiteSpace(segment) || segment.Contains('.')) {
        throw new InvalidOperationException(
          $"UI node '{node.Key}' ({node.GetType().Name}) is a child of '{parent.Key}' ({parent.GetType().Name}) " +
          "but its key must add exactly one non-empty, non-whitespace, dot-free path segment.");
      }
    }

    if (IsLeafValueNode(node)) {
      var properties = node.Properties.ToArray();
      if (properties.Length != 1 || properties[0] is null) {
        throw new InvalidOperationException(
          $"Value node '{node.Key}' ({node.GetType().Name}) must own exactly one property named '{node.Key}', " +
          $"but it owns {properties.Length} properties.");
      }
      if (properties[0].Name != node.Key) {
        throw new InvalidOperationException(
          $"Value node '{node.Key}' ({node.GetType().Name}) must own a property named '{node.Key}', " +
          $"but its property is named '{properties[0].Name}'.");
      }
    }

    if (node is IUiNodeWithChildren withChildren) {
      foreach (var child in withChildren.ChildNodes) {
        if (child is null) {
          throw new InvalidOperationException(
            $"UI node '{node.Key}' ({node.GetType().Name}) contains a null child node.");
        }
        // Panel, tab-page, and tool-tab children are controls inside a container, not tab
        // pages; tab pages are only valid as direct children of a tab container or tool selector.
        if (node is UiContainerNodeBase && child is UiTabPageNode) {
          throw new InvalidOperationException(
            $"UI node '{node.Key}' ({node.GetType().Name}) cannot directly contain tab page node " +
            $"'{child.Key}' ({child.GetType().Name}); tab pages belong in a tab container or tool selector.");
        }
        ValidateNode(child, node, seenKeys);
      }
    }
  }

  /// <summary>True when the node derives from the leaf value-node base.</summary>
  private static bool IsLeafValueNode(IUiNode node) {
    for (var type = node.GetType(); type is not null; type = type.BaseType) {
      if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(UiValueNodeBase<>))
        return true;
    }
    return false;
  }
}

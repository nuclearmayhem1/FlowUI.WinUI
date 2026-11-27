# Troubleshooting and limitations

[Documentation index](README.md)

| Symptom | Check |
|---|---|
| UIElement is ambiguous | Alias FlowUI.WinUI.Core.UIElement as FlowElement. |
| UIRuntime cannot be found | It is compiled into standalone consumers through the package bootstrap, not exposed as an ordinary library type. |
| Startup resource errors | Verify the native WinUI project configuration and XamlControlsResources; do not define a competing standalone App.xaml. |
| An element cannot be added | Check its existing parent, root ownership, mount state, sibling name and stylesheet declaration. |
| Text does not update | Change the logical property through `.Value`; check for competing native writers. |
| A conditional panel does not appear | Change the relevant state, then call InvalidateConditions. |
| A stylesheet does not update after a tag change | Rules are passive and do not automatically reapply. |
| A callback runs repeatedly | Native actions are reactive; use custom component Connect and Subscribe for event wiring. |
| A native control remains subscribed after removal | Verify explicit unmount and matching cleanup registration. |
| A clone changes the original's data | Check shared reference values, delegates and captured state. |
| A window transfer throws | Check application ownership, lifecycle state, thread affinity and effective stylesheet reference identity. |

## Render failures

WinUIRenderer.ErrorMode is global. The default Show displays an error representation. Closable displays a closable error representation, Hide collapses it, Skip omits it, and DeferredDelete schedules removal of a failed child. DeferredDelete is not immediate and does not provide general root deletion. A successful Mount call is not proof every child rendered successfully. Inspect the resulting UI.

Ownership, structural, conditional and lifecycle failures may still throw. Cleanup attempts registered actions and may aggregate exceptions. Do not assume arbitrary callbacks or custom child hosts can always be rolled back perfectly.

## Deliberate limits of 1.0.0

FlowUI targets WinUI, not cross-platform rendering. UIField is unfinished. There is no universal field renderer, built-in virtualization, automatic collection-to-view mapping, general two-way binding DSL, async condition engine, automatic stylesheet reapplication or graceful shutdown coordinator. Native WinUI APIs remain available, but a native wrapper does not automatically become a logical child host. Trimming and AOT compatibility are not established by the public API.

For a bug report, include the framework version, hosting mode, target framework, Windows App SDK version, minimal logical tree, exception details and reproduction steps. Distinguish logical state from native representation when diagnosing the problem.

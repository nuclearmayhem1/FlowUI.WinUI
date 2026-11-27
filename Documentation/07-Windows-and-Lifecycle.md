# Windows, applications and lifecycle

[Documentation index](README.md)

A UIApplication is a logical collection of windows, not a native WinUI Application. A UIWindow owns at most one logical root container. Both are optional when integrating FlowUI into existing native hosts.

```csharp
var app = new UIApplication("Workspace")
{
    new UIWindow("Main").Content(new UIStack()),
    new UIWindow("Tools").Content(new UIStack())
};
app.Activation(WindowActivationPolicy.FirstWindow);
app["Main"]!["Heading"] = new UIText("Workspace");
```

Activation policies are Manual, FirstWindow (default) and AllWindows. Activate applies the policy; Close closes owned windows. Adding, removing or replacing a logical window changes ownership, not native lifetime. Close explicitly when needed.

## Native window lifetime

Once the native runtime is running, call Open or Activate on the UI thread. Close releases the native representation but retains the logical root. Reopening creates a new native window using its factory. NativeWindow is null before opening and after closing.

Configure Factory and Native declarations while closed. Wrap attaches an existing native window immediately; configure declarations before wrapping. The existing window must be unowned and must not contain competing content when mounting the root. Do not directly replace NativeWindow.Content. Use Root or Content instead. Root replacement may remount and has best-effort recovery on failure.

Window indexers and dynamic member access forward to direct root children. A window has no Add method for arbitrary children; add to its root. Transfer non-root elements between windows with `source.Move(element, destination)` when both windows belong to the same logical application or both are unowned. Transfer windows with `sourceApp.Move(window, destinationApp)`. Open-window transfers cannot change effective stylesheet identity, even between separate instances of the same stylesheet class.

## Integrated mounting

Mount a detached element on the UI thread using WinUIRenderer.Mount. Keep the returned FrameworkElement and pass it to WinUIRenderer.Unmount at teardown. Removing it from native content alone is not sufficient. Do not mount a logical child or window-owned root independently. Mount may return a host even if the root is ineligible.

## Threading and shutdown

Native operations must run on the owning UI thread. Logical windows and applications retain thread affinity after closing. Avoid reentrant lifecycle operations, including closing a window inside its native configuration callback. Multi-window activation and closure are not atomic transactions.

Standalone UIRuntime.Run starts the native application once per process on an STA thread. UIRuntime.Exit delegates to native application exit and does not guarantee graceful logical cleanup. Close owned windows explicitly where appropriate. Closing the last native window may terminate the process. There is no global logical shutdown coordinator in 1.0.0.

Next: [Troubleshooting](08-Troubleshooting.md).

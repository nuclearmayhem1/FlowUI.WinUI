using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace FlowUI.WinUI.Rendering;

internal static class NativeCoreCompatibility
{
    internal const int MeasureSlot = 113;
    internal const int ArrangeSlot = 114;
    internal const int ArrangeOverrideSlot = 176;

    internal const int OrdinaryCoreOffset = 0x80;
    internal const int ManagedCoreOffset = 0x98;

    internal const int ImageSize = 0xE83000;

    private const string ExpectedHash =
        "92F7B9B7FD0A26368C6A28AFB34697A80AB88349032A701C86BCF89009916D76";

    internal readonly record struct VtableProfile(
        string Name,
        int VtableRva,
        int EntryCount,
        int MeasureRva,
        int ArrangeRva);

    private static readonly Dictionary<int, VtableProfile> Profiles = new()
    {
        [0xa1a360] = new("CTextBlock", 0xa1a360, 180, 0x7d0e0, 0x221930),
        [0xa1a900] = new("CShape", 0xa1a900, 188, 0x7d0e0, 0x7d570),
        [0xa1aee0] = new("CRectangle", 0xa1aee0, 188, 0x7d0e0, 0x7d570),
        [0xa1b4d0] = new("CMediaBase", 0xa1b4d0, 186, 0x7d0e0, 0x7d570),
        [0xa1baa0] = new("CImageBase", 0xa1baa0, 188, 0x7d0e0, 0x7d570),
        [0xa1c080] = new("CImage", 0xa1c080, 188, 0x7d0e0, 0x7d570),
        [0xa1c660] = new("CPanel", 0xa1c660, 180, 0x7d0e0, 0x7d570),
        [0xa1cc00] = new("CGrid", 0xa1cc00, 180, 0x7d0e0, 0x7d570),
        [0xa1ff98] = new("CControl", 0xa1ff98, 180, 0x7d0e0, 0x7d570),
        [0xa207d0] = new("CFrameworkElement", 0xa207d0, 180, 0x7d0e0, 0x7d570),
        [0xa3fa10] = new("CBorder", 0xa3fa10, 180, 0x7d0e0, 0x7d570),
        [0xa4a298] = new("CConnectedAnimationRoot", 0xa4a298, 180, 0x7d0e0, 0x7d570),
        [0xa4d1e0] = new("CTransitionRoot", 0xa4d1e0, 180, 0x7d0e0, 0x7d570),
        [0xa4f5f8] = new("CStackPanel", 0xa4f5f8, 183, 0x7d0e0, 0x7d570),
        [0xa53f18] = new("CSelectorItem", 0xa53f18, 180, 0x7d0e0, 0x7d570),
        [0xa544b8] = new("CListViewItem", 0xa544b8, 180, 0x7d0e0, 0x7d570),
        [0xa54a58] = new("CScrollViewer", 0xa54a58, 180, 0x7d0e0, 0x7d570),
        [0xa54ff8] = new("CScrollContentControl", 0xa54ff8, 180, 0x7d0e0, 0x7d570),
        [0xa55598] = new("CContentControl", 0xa55598, 180, 0x7d0e0, 0x7d570),
        [0xa55b38] = new("CToolTip", 0xa55b38, 180, 0x7d0e0, 0x7d570),
        [0xa560d8] = new("CAppBarButton", 0xa560d8, 180, 0x7d0e0, 0x7d570),
        [0xa56678] = new("CButton", 0xa56678, 180, 0x7d0e0, 0x7d570),
        [0xa56c18] = new("CRepeatButton", 0xa56c18, 180, 0x7d0e0, 0x7d570),
        [0xa571b8] = new("CCheckBox", 0xa571b8, 180, 0x7d0e0, 0x7d570),
        [0xa57758] = new("CCommandBar", 0xa57758, 180, 0x7d0e0, 0x7d570),
        [0xa58760] = new("CSplitView", 0xa58760, 180, 0x7d0e0, 0x7d570),
        [0xa58d00] = new("CTextBox", 0xa58d00, 209, 0x7d0e0, 0x7d570),
        [0xa59388] = new("CTextBoxBase", 0xa59388, 209, 0x7d0e0, 0x7d570),
        [0xa76410] = new("CContentPresenter", 0xa76410, 181, 0x7d0e0, 0x7d570),
        [0xa769b8] = new("CScrollContentPresenter", 0xa769b8, 181, 0x7d0e0, 0x7d570),
        [0xa76f60] = new("CListViewItemChrome", 0xa76f60, 181, 0x7d0e0, 0x7d570),
        [0xa77508] = new("CListViewBaseItemChrome", 0xa77508, 181, 0x7d0e0, 0x7d570),
        [0xa78e40] = new("CBitmapIcon", 0xa78e40, 180, 0x7d0e0, 0x7d570),
        [0xa80118] = new("CFontIcon", 0xa80118, 180, 0x7d0e0, 0x7d570),
        [0xa89618] = new("CToggleMenuFlyoutItem", 0xa89618, 180, 0x7d0e0, 0x7d570),
        [0xa8d760] = new("CPopup", 0xa8d760, 181, 0x7d0e0, 0x7d570),
        [0xa8edd8] = new("CItemsPresenter", 0xa8edd8, 180, 0x7d0e0, 0x7d570),
        [0xa916c8] = new("CMenuFlyoutItem", 0xa916c8, 180, 0x7d0e0, 0x7d570),
        [0xa9c0d8] = new("CViewbox", 0xa9c0d8, 182, 0x7d0e0, 0x7d570),
        [0xa9cb10] = new("CAutoSuggestBox", 0xa9cb10, 180, 0x7d0e0, 0x7d570),
        [0xa9d0b0] = new("CItemsControl", 0xa9d0b0, 180, 0x7d0e0, 0x7d570),
        [0xa9d650] = new("CListViewBase", 0xa9d650, 180, 0x7d0e0, 0x7d570),
        [0xa9dbf0] = new("CListView", 0xa9dbf0, 180, 0x7d0e0, 0x7d570),
        [0xa9e190] = new("CCommandBarOverflowPresenter", 0xa9e190, 180, 0x7d0e0, 0x7d570),
        [0xa9e730] = new("CGridView", 0xa9e730, 180, 0x7d0e0, 0x7d570),
        [0xaa1380] = new("CAppBarSeparator", 0xaa1380, 180, 0x7d0e0, 0x7d570),
        [0xaa43b8] = new("CRangeBase", 0xaa43b8, 180, 0x7d0e0, 0x7d570),
        [0xaa4958] = new("CScrollBar", 0xaa4958, 180, 0x7d0e0, 0x7d570),
        [0xaa8870] = new("CMenuFlyoutSeparator", 0xaa8870, 180, 0x7d0e0, 0x7d570),
        [0xaaadc0] = new("CSymbolIcon", 0xaaadc0, 180, 0x7d0e0, 0x7d570),
        [0xaabfb0] = new("CUserControl", 0xaabfb0, 180, 0x7d0e0, 0x7d570),
        [0xab40f0] = new("CXamlIslandRoot", 0xab40f0, 180, 0x7d0e0, 0x7d570),
        [0xabe2e8] = new("CPopupRoot", 0xabe2e8, 180, 0x7d0e0, 0x7d570),
        [0xabedb0] = new("CMenuFlyoutSubItem", 0xabedb0, 180, 0x7d0e0, 0x7d570),
        [0xac3aa8] = new("CFullWindowMediaRoot", 0xac3aa8, 180, 0x7d0e0, 0x7d570),
        [0xac5868] = new("CPathIcon", 0xac5868, 180, 0x7d0e0, 0x7d570),
        [0xac6a28] = new("CPrintRoot", 0xac6a28, 180, 0x7d0e0, 0x7d570),
        [0xac8200] = new("CRootScrollViewer", 0xac8200, 180, 0x7d0e0, 0x7d570),
        [0xacba90] = new("CRootVisual", 0xacba90, 180, 0x7d0e0, 0x7d570),
        [0xacc260] = new("CThumb", 0xacc260, 180, 0x7d0e0, 0x7d570),
        [0xad1c58] = new("CPath", 0xad1c58, 188, 0x7d0e0, 0x7d570),
        [0xad78a8] = new("CItemsStackPanel", 0xad78a8, 180, 0x7d0e0, 0x7d570),
        [0xad8e10] = new("CCanvas", 0xad8e10, 180, 0x7d0e0, 0x7d570),
        [0xada9a8] = new("CXamlIslandRootCollection", 0xada9a8, 180, 0x7d0e0, 0x7d570),
        [0xaf07c0] = new("CToggleButton", 0xaf07c0, 180, 0x7d0e0, 0x7d570),
        [0xaf0d60] = new("CHyperlinkButton", 0xaf0d60, 180, 0x7d0e0, 0x7d570),
        [0xaf1838] = new("CItemsWrapGrid", 0xaf1838, 180, 0x7d0e0, 0x7d570),
        [0xaf2f90] = new("CFlyoutPresenter", 0xaf2f90, 180, 0x7d0e0, 0x7d570),
        [0xaffb48] = new("CRenderTargetBitmapRoot", 0xaffb48, 182, 0x7d0e0, 0x7d570),
        [0xb00b20] = new("CSwapChainBackgroundPanel", 0xb00b20, 180, 0x7d0e0, 0x7d570),
        [0xb044c0] = new("CCaretBrowsingCaret", 0xb044c0, 180, 0x7d0e0, 0x7d570),
        [0xb05620] = new("CEllipse", 0xb05620, 188, 0x7d0e0, 0x7d570),
        [0xb06630] = new("CMenuFlyoutItemBase", 0xb06630, 180, 0x7d0e0, 0x7d570),
        [0xb06bd0] = new("CGripperPopup", 0xb06bd0, 181, 0x7d0e0, 0x7d570),
        [0xb0e160] = new("CGridViewItemChrome", 0xb0e160, 181, 0x7d0e0, 0x7d570),
        [0xb0e708] = new("CCalendarViewItemChrome", 0xb0e708, 183, 0x7d0e0, 0x7d570),
        [0xb0f718] = new("CSplitMenuFlyoutItem", 0xb0f718, 180, 0x7d0e0, 0x7d570),
        [0xb0fcb8] = new("CSemanticZoom", 0xb0fcb8, 180, 0x7d0e0, 0x7d570),
        [0xb10258] = new("CMenuFlyoutPresenter", 0xb10258, 180, 0x7d0e0, 0x7d570),
        [0xb107f8] = new("CListViewBaseItem", 0xb107f8, 180, 0x7d0e0, 0x7d570),
        [0xb10d98] = new("CModernCollectionBasePanel", 0xb10d98, 180, 0x7d0e0, 0x7d570),
        [0xb11710] = new("CAppBar", 0xb11710, 180, 0x7d0e0, 0x7d570),
        [0xb11cb0] = new("CCalendarViewDayItemChrome", 0xb11cb0, 183, 0x7d0e0, 0x7d570),
        [0xb12268] = new("CButtonBase", 0xb12268, 180, 0x7d0e0, 0x7d570),
        [0xb16c08] = new("CWindowChrome", 0xb16c08, 180, 0x7d0e0, 0x7d570),
        [0xb261f8] = new("CCarouselPanel", 0xb261f8, 180, 0x7d0e0, 0x7d570),
        [0xb271b8] = new("CTickBar", 0xb271b8, 180, 0x7d0e0, 0x7d570),
        [0xb27c68] = new("CToggleSwitch", 0xb27c68, 180, 0x7d0e0, 0x7d570),
        [0xb28208] = new("CVariableSizedWrapGrid", 0xb28208, 180, 0x7d0e0, 0x7d570),
        [0xb287a8] = new("CVirtualizingStackPanel", 0xb287a8, 180, 0x7d0e0, 0x7d570),
        [0xb28d48] = new("CWrapGrid", 0xb28d48, 180, 0x7d0e0, 0x7d570),
        [0xb29a80] = new("CCalendarPanel", 0xb29a80, 180, 0x7d0e0, 0x7d570),
        [0xb2a2a8] = new("CListBoxItem", 0xb2a2a8, 180, 0x7d0e0, 0x7d570),
        [0xb2a848] = new("CListViewHeaderItem", 0xb2a848, 180, 0x7d0e0, 0x7d570),
        [0xb2ade8] = new("CMediaTransportControls", 0xb2ade8, 180, 0x7d0e0, 0x7d570),
        [0xb2b388] = new("CPage", 0xb2b388, 180, 0x7d0e0, 0x7d570),
        [0xb2bbb0] = new("CRadioButton", 0xb2bbb0, 180, 0x7d0e0, 0x7d570),
        [0xb2c3d8] = new("CTimePicker", 0xb2c3d8, 180, 0x7d0e0, 0x7d570),
        [0xb2c978] = new("CDatePicker", 0xb2c978, 180, 0x7d0e0, 0x7d570),
        [0xb2cf18] = new("CFlipView", 0xb2cf18, 180, 0x7d0e0, 0x7d570),
        [0xb2d4b8] = new("CFlipViewItem", 0xb2d4b8, 180, 0x7d0e0, 0x7d570),
        [0xb2da58] = new("CGridViewHeaderItem", 0xb2da58, 180, 0x7d0e0, 0x7d570),
        [0xb2dff8] = new("CGridViewItem", 0xb2dff8, 180, 0x7d0e0, 0x7d570),
        [0xb2e598] = new("CGroupItem", 0xb2e598, 180, 0x7d0e0, 0x7d570),
        [0xb2edc0] = new("CHub", 0xb2edc0, 180, 0x7d0e0, 0x7d570),
        [0xb2f360] = new("CHubSection", 0xb2f360, 180, 0x7d0e0, 0x7d570),
        [0xb30320] = new("CCalendarDatePicker", 0xb30320, 180, 0x7d0e0, 0x7d570),
        [0xb308c0] = new("CComboBox", 0xb308c0, 180, 0x7d0e0, 0x7d570),
        [0xb30e60] = new("CComboBoxItem", 0xb30e60, 180, 0x7d0e0, 0x7d570),
        [0xb31400] = new("CComboBoxLightDismiss", 0xb31400, 180, 0x7d0e0, 0x7d570),
        [0xb319a0] = new("CCommandingContainer", 0xb319a0, 181, 0x7d0e0, 0x7d570),
        [0xb31f48] = new("CContentDialog", 0xb31f48, 180, 0x7d0e0, 0x7d570),
        [0xb329f8] = new("CAppBarElementContainer", 0xb329f8, 180, 0x7d0e0, 0x7d570),
        [0xb32f98] = new("CAppBarLightDismiss", 0xb32f98, 180, 0x7d0e0, 0x7d570),
        [0xb33538] = new("CAppBarToggleButton", 0xb33538, 180, 0x7d0e0, 0x7d570),
        [0xb9e230] = new("CCalendarView", 0xb9e230, 180, 0x7d0e0, 0x7d570),
        [0xb9f030] = new("CGlyphs", 0xb9f030, 181, 0x7d0e0, 0x7d570),
        [0xbaaff0] = new("CSwapChainPanel", 0xbaaff0, 180, 0x7d0e0, 0x7d570),
        [0xbac360] = new("CListViewBaseItemSecondaryChrome", 0xbac360, 180, 0x7d0e0, 0x7d570),
        [0xbac9c8] = new("CIconSourceElement", 0xbac9c8, 180, 0x7d0e0, 0x7d570),
        [0xbb0680] = new("CFocusRectangle", 0xbb0680, 188, 0x7d0e0, 0x7d570),
        [0xc7b748] = new("CMediaPlayerElement", 0xc7b748, 180, 0x7d0e0, 0x7d570),
        [0xc7c2b0] = new("CPolyline", 0xc7c2b0, 188, 0x7d0e0, 0x7d570),
        [0xc7c890] = new("CPolygon", 0xc7c890, 188, 0x7d0e0, 0x7d570),
        [0xc7ce70] = new("CLine", 0xc7ce70, 188, 0x7d0e0, 0x7d570),
        [0xc7f860] = new("CListBox", 0xc7f860, 180, 0x7d0e0, 0x7d570),
        [0xc7fe00] = new("CSlider", 0xc7fe00, 180, 0x7d0e0, 0x7d570),
        [0xc803a0] = new("CFrame", 0xc803a0, 180, 0x7d0e0, 0x7d570),
        [0xc95d30] = new("CRelativePanel", 0xc95d30, 180, 0x7d0e0, 0x7d570),
        [0xc96348] = new("CCalendarViewBaseItemChrome", 0xc96348, 183, 0x7d0e0, 0x7d570),
        [0xc96a10] = new("CRichEditGripperChild", 0xc96a10, 180, 0x7d0e0, 0x7d570),
        [0xc96fb0] = new("CTouchableRectangle", 0xc96fb0, 188, 0x7d0e0, 0x7d570),
        [0xc975f8] = new("CPasswordBox", 0xc975f8, 209, 0x7d0e0, 0x7d570),
        [0xc97c80] = new("CRichEditBox", 0xc97c80, 209, 0x7d0e0, 0x7d570),
    };

    private sealed record RuntimeStatus(nint Base, string? Reason, bool Retryable = false);
    private static readonly object CompatibilityGate = new();
    private static volatile RuntimeStatus? _runtimeStatus;

    private static RuntimeStatus Status
    {
        get
        {
            if (_runtimeStatus is { } cached)
                return cached;

            lock (CompatibilityGate)
            {
                if (_runtimeStatus is { } resolved)
                    return resolved;

                var status = ResolveModuleBase();
                // A call made before XAML is loaded must not permanently
                // poison compatibility for the process.
                if (!status.Retryable)
                    _runtimeStatus = status;
                return status;
            }
        }
    }

    internal static bool IsSupported => Status.Base != 0;

    internal static nint BaseAddress => Status.Base;

    internal static string? UnsupportedReason => Status.Reason;

    internal static bool IsModuleAddress(nint address)
    {
        var module = BaseAddress;
        long rva = address.ToInt64() - module.ToInt64();
        return module != 0 && rva >= 0 && rva < ImageSize;
    }

    internal static bool TryResolve(
        nint vtable,
        out VtableProfile profile)
    {
        profile = default;

        var moduleBase = BaseAddress;

        if (moduleBase == 0 || vtable == 0)
            return false;

        long rva = vtable.ToInt64() - moduleBase.ToInt64();

        if (rva < 0 || rva >= ImageSize)
            return false;

        return Profiles.TryGetValue((int)rva, out profile);
    }

    private static RuntimeStatus ResolveModuleBase()
    {
        if (!OperatingSystem.IsWindows() ||
            RuntimeInformation.ProcessArchitecture != Architecture.X64)
            return new(0, "Native layout interception requires a Windows x64 process.");

        try
        {
            using var process = Process.GetCurrentProcess();

            foreach (ProcessModule module in process.Modules)
            {
                if (!string.Equals(
                    module.ModuleName,
                    "Microsoft.ui.xaml.dll",
                    StringComparison.OrdinalIgnoreCase))
                    continue;

                if (module.ModuleMemorySize != ImageSize)
                    return new(0, $"Unverified Microsoft.UI.Xaml.dll image size: 0x{module.ModuleMemorySize:X}.");

                using var stream = File.OpenRead(module.FileName);

                var hash = Convert.ToHexString(
                    SHA256.HashData(stream));

                if (!string.Equals(
                    hash,
                    ExpectedHash,
                    StringComparison.OrdinalIgnoreCase))
                    return new(0, $"Unverified Microsoft.UI.Xaml.dll SHA-256: {hash}. Expected {ExpectedHash}.");

                return new(module.BaseAddress, null);
            }
        }
        catch (Exception ex)
        {
            return new(0, $"Native runtime verification failed: {ex.Message}", Retryable: true);
        }

        return new(0, "Microsoft.UI.Xaml.dll is not loaded.", Retryable: true);
    }
}
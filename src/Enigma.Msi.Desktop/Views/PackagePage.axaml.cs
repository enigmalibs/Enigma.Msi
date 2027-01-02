using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Avalonia.Controls;
using Avalonia.Threading;
using Enigma.Msi.Desktop.ViewModels;

namespace Enigma.Msi.Desktop.Views;

/// <summary>The package's page: its commands, its form, and the problems and the build log beside it.</summary>
public partial class PackagePage : UserControl
{
    private ObservableCollection<string>? _buildLog;
    private bool _isScrollPending;

    /// <summary>Creates the page.</summary>
    public PackagePage() => InitializeComponent();

    /// <summary>
    /// Keeps the log pane pinned to the newest line. Scrolling is a view concern, so it is wired here
    /// rather than pushed into the ViewModel.
    /// </summary>
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (_buildLog is not null)
        {
            _buildLog.CollectionChanged -= OnBuildLogChanged;
        }

        _buildLog = (DataContext as PackagePageViewModel)?.BuildLog;

        if (_buildLog is not null)
        {
            _buildLog.CollectionChanged += OnBuildLogChanged;
        }
    }

    private void OnBuildLogChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action != NotifyCollectionChangedAction.Add || _isScrollPending)
        {
            return;
        }

        // Once per burst, not once per line: each line is its own dispatcher job at a higher priority, so
        // this runs when the queued ones are in.
        _isScrollPending = true;
        Dispatcher.UIThread.Post(ScrollLogToEnd, DispatcherPriority.Background);
    }

    private void ScrollLogToEnd()
    {
        _isScrollPending = false;
        LogScroller.ScrollToEnd();
    }
}

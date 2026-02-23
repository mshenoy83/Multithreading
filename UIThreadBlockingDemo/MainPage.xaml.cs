namespace UIThreadBlockingDemo;

public partial class MainPage : ContentPage
{
    private int tapCount = 0;
    private CancellationTokenSource? cancellationTokenSource;

    public MainPage()
    {
        InitializeComponent();
    }

    /// <summary>
    /// THIS IS THE BAD APPROACH - Blocks the UI thread
    /// This method demonstrates what NOT to do - it will freeze the entire app
    /// </summary>
    private void OnBlockUIClicked(object? sender, EventArgs e)
    {
        try
        {
            // Disable the button to prevent multiple clicks
            BlockUIBtn.IsEnabled = false;
            StatusLabel.Text = "⚠️ UI THREAD BLOCKED! App is frozen...";
            StatusLabel.TextColor = Colors.Red;

            // // This is WRONG! Never do this in a real app
            // // Thread.Sleep blocks the UI thread, making the app completely unresponsive
            // Thread.Sleep(5000); // 5 seconds of UI freeze
            LoadDataAsync().Wait();

            StatusLabel.Text = "UI thread unblocked - spinner should animate again";
            StatusLabel.TextColor = Colors.Green;
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Error: {ex.Message}";
            StatusLabel.TextColor = Colors.Red;
        }
        finally
        {
            BlockUIBtn.IsEnabled = true;
        }
    }

    /// <summary>
    /// THIS IS THE CORRECT APPROACH - Uses async/await to keep UI responsive
    /// This method demonstrates proper long-running operation handling
    /// </summary>
    private async void OnAsyncClicked(object? sender, EventArgs e)
    {
        try
        {
            // Cancel any previous operation
            cancellationTokenSource?.Cancel();
            cancellationTokenSource = new CancellationTokenSource();
            var token = cancellationTokenSource.Token;

            // Disable button and reset progress
            AsyncBtn.IsEnabled = false;
            ProgressBar.Progress = 0;
            StatusLabel.Text = "✅ Async operation running - UI remains responsive!";
            StatusLabel.TextColor = Colors.Blue;

            // Simulate a long-running task with progress updates
            for (int i = 0; i <= 100; i += 2)
            {
                // Check for cancellation
                if (token.IsCancellationRequested)
                {
                    ProgressLabel.Text = "Operation cancelled";
                    return;
                }

                // Update progress on UI thread
                ProgressBar.Progress = i / 100.0;
                ProgressLabel.Text = $"Progress: {i}%";

                // Simulate work without blocking UI thread
                // Task.Delay is non-blocking, unlike Thread.Sleep
                await Task.Delay(100, token);
            }

            ProgressLabel.Text = "Async operation completed!";
            StatusLabel.Text = "UI remained responsive throughout the operation";
            StatusLabel.TextColor = Colors.Green;
        }
        catch (OperationCanceledException)
        {
            ProgressLabel.Text = "Operation was cancelled";
            StatusLabel.Text = "UI is responsive - spinner should be animating";
            StatusLabel.TextColor = Colors.Green;
        }
        catch (Exception ex)
        {
            ProgressLabel.Text = $"Error: {ex.Message}";
            StatusLabel.Text = "Error occurred during async operation";
            StatusLabel.TextColor = Colors.Red;
        }
        finally
        {
            AsyncBtn.IsEnabled = true;
        }
    }

    /// <summary>
    /// Simple counter to test UI responsiveness during operations
    /// </summary>
    private void OnTapTestClicked(object? sender, EventArgs e)
    {
        tapCount++;
        TapTestBtn.Text = $"Tap Counter: {tapCount}";
        
        // Visual feedback
        TapTestBtn.BackgroundColor = Color.FromRgb(
            Random.Shared.Next(100, 255),
            Random.Shared.Next(100, 255),
            Random.Shared.Next(100, 255)
        );
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        
        // Reset state when page appears
        StatusLabel.Text = "UI is responsive - spinner should be animating";
        StatusLabel.TextColor = Colors.Green;
        ProgressBar.Progress = 0;
        ProgressLabel.Text = "Ready";
        tapCount = 0;
        TapTestBtn.Text = "Tap Counter: 0";
        TapTestBtn.BackgroundColor = Colors.Blue;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        
        // Cancel any running async operations
        cancellationTokenSource?.Cancel();
    }

    private Task LoadDataAsync() => Task.Delay(5000);
}

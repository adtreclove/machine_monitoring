using System.Diagnostics;



class Machine
{

    public float Temperature
    {
        get { return _temperature; }
    }

    public bool Enabled
    {
        get { return _enabled; }

    }


    public event EventHandler<TempChangedEventArgs>? TempChanged;
    private float _temperature;
    private bool _enabled;
    private CancellationTokenSource? _cts;


    public async Task StartMachine()
    {
        Debug.WriteLine("Machine started");

        if (_enabled)
        {
            StopMachine();
        }

        _enabled = true;
        _cts = new CancellationTokenSource();
        await Loop(_cts.Token);

    }

    public void StopMachine()
    {
        if (_cts != null)
        {
            Debug.WriteLine("Machine stopped");
            _enabled = false;
            _cts.Cancel();
            _cts.Dispose();

        }
    }


    private async Task Loop(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        Random random = new Random();

        try
        {
            while (await timer.WaitForNextTickAsync(ct))
            {
                float oldTemp = _temperature;
                _temperature = (float)random.NextDouble();
                Debug.WriteLine($"New temperature value: {_temperature}");
                TempChanged?.Invoke(this, new TempChangedEventArgs(oldTemp, _temperature));

            }
        }
        catch (OperationCanceledException)
        {
            Debug.WriteLine("Timer stopped!");
        }



    }

}

public sealed class TempChangedEventArgs : EventArgs
{
    public TempChangedEventArgs(float oldTemp, float newTemp)
    {

        OldTemp = oldTemp;
        NewTemp = newTemp;
    }

    public float OldTemp { get; }
    public float NewTemp { get; }
}

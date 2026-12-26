using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using static PI_Calculator2.PICalculatorContract;

namespace PI_Calculator2
{
    [AddINotifyPropertyChangedInterface]

    internal class CalculatorViewModel : IPIView
    {
        public ICommand AddSampleSizeCommand { get; set; }

        public ICommand StopAddSampleSizeCommand { get; set; }
        public ICommand StopSingleSampleSizeCommand { get; set; }

        public string SampleText { get; set; }

        public string StopText { get; set; } = "Stop";

        public bool Allowed { get; set; } = true;

        private Dictionary<long, PiResult> _total { get; set; } = new Dictionary<long, PiResult>();

        public ObservableCollection<PiResult> items { get; set; } = new ObservableCollection<PiResult>();

        private System.Threading.Timer _timer;

        public CalculatorViewModel()
        {
            IPIPresenter presenter = new PICalculatorPresenter(this);
            _timer = new Timer((x) =>
            {
                presenter.FetchCompletedMissions();
            }, null, 0, 1000);

            presenter.StartMission();

            this.AddSampleSizeCommand = new RelayCommand<string>((x) =>
            {
                bool sample = long.TryParse(x, out long y);
                if (sample && y > 0 && !this._total.ContainsKey(y))
                {
                    PiResult result = new PiResult() { Sample = y.ToString(), Time = "", Value = "", Cts = new CancellationTokenSource() };
                    items.Add(result);
                    _total.Add(y, result);
                    presenter.SendMissionRequest(y, result.Cts);
                }
            });

            this.StopSingleSampleSizeCommand = new RelayCommand<PiResult>((x) =>
            {
                if (x.Status == MissionStatus.Pending || x.Status == MissionStatus.Running)
                {
                    x.Cts.Cancel();
                    return;
                }

                items.Remove(x);
                _total.Remove(long.Parse(x.Sample));
            });

            this.StopAddSampleSizeCommand = new RelayCommand<object>((x) =>
            {
                presenter.StopMission();
                Allowed = !Allowed;
                StopText = Allowed ? "Stop" : "Resume";
            });
        }

        public void OnMissionResponse(List<PiResultDTO> list)
        {
            Application.Current?.Dispatcher.Invoke(() =>
            {
                foreach (var x in list)
                {
                    if (_total.ContainsKey(x.Sample))
                    {
                        _total.TryGetValue(x.Sample, out PiResult result);
                        result.Status = x.Status;
                        if (x.Status == MissionStatus.Running || x.Status == MissionStatus.Pending)
                            continue;

                        result.Time = x.Time.ToString();
                        result.Value = x.Value.ToString();
                    }
                }
            });
        }
    }
}

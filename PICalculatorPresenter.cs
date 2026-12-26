using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;
using static PI_Calculator2.PICalculatorContract;

namespace PI_Calculator2
{
    internal class PICalculatorPresenter : IPIPresenter
    {
        private readonly IPIView _view = null;

        private ConcurrentQueue<(PiMission Mission, CancellationTokenSource Cts)> _queue = new ConcurrentQueue<(PiMission Mission, CancellationTokenSource Cts)>();

        private bool isRunning = true;

        private bool allowed = true;

        public PICalculatorPresenter(IPIView view)
        {
            _view = view;
        }

        AutoResetEvent autoResetEvent = new(false);

        private ConcurrentDictionary<long, PiResultDTO> _results { get; set; } = new ConcurrentDictionary<long, PiResultDTO>();

        //10000000	306	3.1411452
        //100000000	2804	3.14129076
        //200000000	5756	3.1416575
        //300000000	8523	3.14152362666667
        //400000000	11538	3.14155892
        //500000000	15832	3.141604928
        //600000000	17140	3.14157771333333
        //700000000	20380	3.14174573142857
        //800000000	22751	3.141667955
        //900000000	25560	3.14155527111111
        //1000000000	28332	3.141619124

        public void StartMission()
        {
            if (!isRunning)
                return;

            isRunning = true;

            _ = Task.Run(async () =>
            {
                while (allowed)
                {
                    if (autoResetEvent.WaitOne() && _queue.TryDequeue(out var entry))
                    {
                        PiMission mission = entry.Mission;
                        CancellationTokenSource cts = entry.Cts;

                        _results[mission.SampleSize] = new PiResultDTO() { Sample = mission.SampleSize, Status = MissionStatus.Running };

                        double result;
                        long elapsedMs;
                        try
                        {
                            (result, elapsedMs) = await Task.Run(async () =>
                            {
                                Stopwatch watch = Stopwatch.StartNew();
                                double pi = await mission.Calculate(cts.Token);
                                return (pi, watch.ElapsedMilliseconds);
                            });
                        }
                        catch (OperationCanceledException)
                        {
                            _results[mission.SampleSize] = new PiResultDTO() { Sample = mission.SampleSize, Status = MissionStatus.Canceled };
                            continue;
                        }

                        _results[mission.SampleSize] = new PiResultDTO()
                        {
                            Sample = mission.SampleSize,
                            Time = elapsedMs,
                            Value = result,
                            Status = cts.IsCancellationRequested ? MissionStatus.Canceled : MissionStatus.Complete
                        };
                    }
                }

                isRunning = false;
            });
        }

        public void StopMission()
        {
            allowed = false;
        }

        public void SendMissionRequest(long samplesize, CancellationTokenSource cts)
        {
            PiMission piMission = new PiMission(samplesize);
            _results[samplesize] = new PiResultDTO() { Sample = samplesize, Status = MissionStatus.Pending };

            // 等待中被取消就立刻標成 Canceled，不用等輪到它
            //cts.Token.Register(() =>
            //{
            //    if (!_results.TryGetValue(samplesize, out PiResultDTO current) || current.Status == MissionStatus.Complete)
            //        return;

            //    _results.TryUpdate(samplesize, new PiResultDTO() { Sample = samplesize, Status = MissionStatus.Canceled }, current);
            //});
            autoResetEvent.Set();
            _queue.Enqueue((piMission, cts));
        }

        public void FetchCompletedMissions()
        {
            this._view.OnMissionResponse(_results.Values.ToList());
        }
    }
}

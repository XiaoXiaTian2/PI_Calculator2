using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PI_Calculator2
{
    public class PiMission
    {
        public readonly long SampleSize;

        public async Task<double> Calculate(CancellationToken token)
        {
            //sample / time / value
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
            //1000000000 28332	3.141619124


            long sum = 0;
            long baseBatch = 2_500_000;
            int batchCount = (int)Math.Ceiling((double)SampleSize / baseBatch);
            object key = new object();
            await Parallel.ForAsync(0, batchCount, new ParallelOptions() { CancellationToken = token }, (idx, token) =>
            {
                long batchSize = Math.Min(baseBatch, SampleSize - idx * baseBatch);
                int subTotal = 0;
                //Random random = new Random(Guid.NewGuid().GetHashCode());
                for (long i = 0; i < batchSize; i++)
                {
                    if (token.IsCancellationRequested)
                        return ValueTask.CompletedTask;
                    double x = Random.Shared.NextDouble(); //random.NextDouble();
                    double y = Random.Shared.NextDouble();

                    if (x * x + y * y < 1)
                        subTotal++;
                }

                Interlocked.Add(ref sum, subTotal);
                //lock (key)
                //{
                //    sum += subTotal;
                //}

                return ValueTask.CompletedTask;
            });

            return 4.0 * sum / SampleSize;
        }

        public PiMission(long sampleSize)
        {
            this.SampleSize = sampleSize;
        }
    }
}

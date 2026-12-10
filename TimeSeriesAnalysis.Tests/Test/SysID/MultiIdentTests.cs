using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeSeriesAnalysis.Dynamic;
using TimeSeriesAnalysis.Test.PlantSimulations;
using TimeSeriesAnalysis.Utility;

namespace TimeSeriesAnalysis.Test.SysID
{
    [TestFixture]
    internal class MultiIdentTests
    {
        [TestCase(2)]
        public void SimpleTest(int nInputs)
        {
            ////////////////////// create dataset ///////////////////
            var timeBase_s = 1;
            var timeConstant_s = 0;
            var timeDelay_s = 0;
            var bias = 0;
            var N = 100;

            var modelList = new List<ISimulatableModel>();
            var inputData = new TimeSeriesDataSet();
            for (int i = 0; i < nInputs; i++)
            {
                var unitParams = new UnitParameters()
                {
                    TimeConstant_s = timeConstant_s,
                    TimeDelay_s = timeDelay_s,
                    LinearGains = new double[] { 1 },
                    U0 = Vec<double>.Fill(1, 1),
                    Bias = bias
                };
                var processModel = new UnitModel(unitParams);
                modelList.Add(processModel);
            }

            var plantSim = new PlantSimulator(modelList);
            for (int i = 0; i < nInputs; i++)
            {
                var signalName = plantSim.AddExternalSignal(modelList.ElementAt(i), SignalType.External_U, (int)INDEX.FIRST);
                inputData.Add(signalName, TimeSeriesCreator.Step(60, N, 50, 55));
            }

            inputData.CreateTimestamps(timeBase_s);
            var isOk = plantSim.Simulate(inputData, out TimeSeriesDataSet simData);

            Assert.IsTrue(isOk);
            PsTest.CommonAsserts(inputData, simData, plantSim);
            ///




        }


    }
}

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
        [TestCase(3)]
        public void SimpleTest(int nInputs)
        {
            ////////////////////// create dataset ///////////////////
            var timeBase_s = 1;
            var timeConstant_s = 10;
            var timeDelay_s = 0;
            var bias = 0;
            var N = (nInputs+1)*(timeConstant_s+ timeDelay_s+1)*6;

            var modelList = new List<ISimulatableModel>();
            var inputData = new TimeSeriesDataSet();
            var signalsToPlot = new List<string>();
            for (int i = 0; i < nInputs; i++)
            {
                var unitParams = new UnitParameters()
                {
                    TimeConstant_s = timeConstant_s,
                    TimeDelay_s = timeDelay_s,
                    LinearGains = new double[] { 1 },
                    U0 = Vec<double>.Fill(0, 1),
                    Bias = bias
                };
                var processModel = new UnitModel(unitParams,"well"+i);
                modelList.Add(processModel);
            }
            {
                // finally, add the "addition" model
                var unitParams = new UnitParameters()
                {
                    TimeConstant_s = 0,
                    TimeDelay_s = 0,
                    LinearGains = Vec<double>.Fill(1, nInputs),
                    U0 = Vec<double>.Fill(0, nInputs),
                    Bias = bias
                };
                var additionModel = new UnitModel(unitParams, "add");
                modelList.Add(additionModel);
            }
            var plantSim = new PlantSimulator(modelList);

            for (int idx = 0; idx < nInputs; idx++)
            {
                var inputSignalName = plantSim.AddExternalSignal(modelList.ElementAt(idx), SignalType.External_U);
                signalsToPlot.Add(inputSignalName);
                inputData.Add(inputSignalName, TimeSeriesCreator.TwoSteps((int)Math.Round(N * (double)(idx +0.5 ) / (nInputs + 1)),
                    (int)Math.Round(N* (double)(idx+1)/(nInputs + 1)), N, 1,0, 1));
                // 
                var ret = plantSim.ConnectModels(modelList.ElementAt(idx), modelList.Last(), idx );
                Assert.IsNotNull(ret);
            }

            // simulate and assert
            inputData.CreateTimestamps(timeBase_s);
            var isOk = plantSim.Simulate(inputData, out TimeSeriesDataSet simData);
            Assert.IsTrue(isOk, Shared.GetParserObj().GetStringOfAllLogLines());
            //  PsTest.CommonAsserts(inputData, simData, plantSim);

            var jointData = inputData.Combine(simData);

            var unitDataSet = plantSim.GetUnitDataSetForUnitModel(jointData, (UnitModel)modelList.Last());
            Assert.IsNotNull(unitDataSet);

            //  var identModel = UnitIdentifier.IdentifyLinearAndStatic(ref unitDataSet, new FittingSpecs());
            var identModel = UnitIdentifier.Identify(ref unitDataSet, new FittingSpecs());

            Console.WriteLine(identModel.ToString());
            
            // plotting
            bool doPlot = false;
            if (doPlot)
            {
                Shared.EnablePlots();
                var plotStrings = new List<string>();
                var dataToPlot = new List<double[]>();
                var addOutputSignalName = modelList.Last().GetOutputID();
                plotStrings.Add("y1=" + addOutputSignalName);
                dataToPlot.Add(simData.GetValues(addOutputSignalName));

                for (int i = 0; i < signalsToPlot.Count; i++)
                {
                    var curSignalName = signalsToPlot.ElementAt(i);
                    plotStrings.Add("y3="+ curSignalName);
                    dataToPlot.Add(inputData.GetValues(curSignalName));
                }
                Plot.FromList(dataToPlot,plotStrings,
                    timeBase_s, "MultiIdentTest");
                Shared.DisablePlots();
            }

        }


    }
}

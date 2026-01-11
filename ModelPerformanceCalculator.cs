using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FMISC.Class
{
    class ModelPerformanceCalculator
    {
        private double _RMSE;
        private double _R_square;
        private double _MAE;
        private double _PBAIS;
        private double _NSE;
        private double _RSR;
        private double _peakError;

        public ModelPerformanceCalculator(List<string> modelDataObservedDataList)
        {
            List<float> observedData = new List<float>(); // obsData = []
            List<float> simulatedData = new List<float>();
            List<DateTime> dateOfPeak = new List<DateTime>();
            foreach (var VARIABLE in modelDataObservedDataList)
            {
                var dataSimuObs = VARIABLE.Split(',');
                simulatedData.Add(float.Parse(dataSimuObs[1]));
                observedData.Add(float.Parse(dataSimuObs[2]));
                dateOfPeak.Add(DateTime.Parse(dataSimuObs[0]));
            }

            var peakOfObserved = observedData.Max();
            var indexOfPeakData = observedData.IndexOf(peakOfObserved);
            var peakofSimulated = simulatedData[indexOfPeakData];
            _peakError = peakOfObserved - peakofSimulated;

            var Oavg = observedData.Average();
            var Savg = simulatedData.Average();
            var Osum = observedData.Sum();

            List<float> Oi_Si = new List<float>();
            List<float> Oi_Oavg = new List<float>();
            List<float> Si_Savg = new List<float>();
            List<float> Oi_Si_square = new List<float>();
            List<float> Oi_Oavg_square = new List<float>();
            List<float> Si_Savg_square = new List<float>();
            List<float> Oi_Si_Absulate = new List<float>();
            List<float> Oi_Oavg_Si_Savg = new List<float>();

            foreach (var f in observedData)
            {
                Oi_Oavg.Add(f - Oavg);
                Oi_Oavg_square.Add((f - Oavg) * (f - Oavg));
            }

            foreach (var f in simulatedData)
            {
                Si_Savg.Add(f - Savg);
                Si_Savg_square.Add((f - Savg) * (f - Savg));
            }

            for (int i = 0; i < simulatedData.Count; i++)
            {
                Oi_Si.Add(observedData[i] - simulatedData[i]);
                Oi_Si_square.Add((observedData[i] - simulatedData[i]) * (observedData[i] - simulatedData[i]));
                Oi_Si_Absulate.Add(Math.Abs(observedData[i] - simulatedData[i]));
            }


            for (int i = 0; i < Si_Savg.Count; i++)
            {
                Oi_Oavg_Si_Savg.Add(Oi_Oavg[i] * Si_Savg[i]);
            }

            _RMSE = Math.Pow(Convert.ToDouble(Oi_Si_square.Sum() / Oi_Si_square.Count), 0.5);
            _R_square = Math.Pow((Oi_Oavg_Si_Savg.Sum() / (Math.Pow(Convert.ToDouble(Oi_Oavg_square.Sum()), 0.5) * Math.Pow(Convert.ToDouble(Si_Savg_square.Sum()), 0.5))), 2.0);
            _MAE = Oi_Si_Absulate.Sum() / Oi_Si_Absulate.Count;
            _PBAIS = (Oi_Si.Sum() / observedData.Sum()) * 100;
            _NSE = 1 - (Oi_Si_square.Sum() / Oi_Oavg_square.Sum());
            _RSR = Math.Pow(Convert.ToDouble(Oi_Si_square.Sum() / Oi_Oavg_square.Sum()), 0.5);


            observedData.Clear();
            simulatedData.Clear();

            Oi_Si.Clear();
            Oi_Oavg.Clear();
            Si_Savg.Clear();
            Oi_Si_square.Clear();
            Oi_Oavg_square.Clear();
            Si_Savg_square.Clear();
            Oi_Si_Absulate.Clear();
            Oi_Oavg_Si_Savg.Clear();
        }

        public double RMSE
        {
            get { return _RMSE; }
            set { RMSE = _RMSE; }
        }
        public double R_square
        {
            get { return _R_square; }
            set { R_square = _R_square; }
        }
        public double MAE
        {
            get { return _MAE; }
            set { MAE = _MAE; }
        }
        public double PBAIS
        {
            get { return _PBAIS; }
            set { PBAIS = _PBAIS; }
        }
        public double NSE
        {
            get { return _NSE; }
            set { NSE = _NSE; }
        }
        public double RSR
        {
            get { return _RSR; }
            set { RSR = _RSR; }
        }
        public double peakError
        {
            get { return _peakError; }
            set { peakError = _peakError; }
        }

    }
}

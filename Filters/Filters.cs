using System;
using System.Collections.Generic;

namespace MoveR_Wearable.Filters
{
    public class Block
    {
        // Unique identifier
        public string Id { get; set; }

        // Signal type: PPG, GSR, ECG, ACC, etc.
        public string Signal { get; set; }

        // Filter type: HP, LP, BP, etc.
        public string Mode { get; set; }

        // Filter implementation: IIR, FIR, Moving Average, etc.
        public string FilterImplementation { get; set; }

        // Method: Butterworth, Elliptic, Chebyshev Type I/II, etc.
        public string Method { get; set; }

        // Priority (order in processing chain)
        public int Priority { get; set; }

        // Filter order
        public int Order { get; set; }

        // Window size (for moving average, FIR, etc.)
        public int WindowSize { get; set; }

        // Sample rate of the signal
        public double SampleRate { get; set; }

        // Biquad filter coefficients for 3 sections
        public double[] B0 { get; set; } = new double[3];
        public double[] B1 { get; set; } = new double[3];
        public double[] B2 { get; set; } = new double[3];
        public double[] A1 { get; set; } = new double[3];
        public double[] A2 { get; set; } = new double[3];

        // Frequencies for filter sections
        public double[] F1 { get; set; } = new double[3];
        public double[] F2 { get; set; } = new double[3];

        // Bandwidths for filter sections
        public double[] Bandwidth { get; set; } = new double[3];

        // Next blocks in the processing chain
        public List<string> NextBlocks { get; set; }

        // Constructor
        public Block()
        {
            NextBlocks = new List<string>();
        }
    }
}

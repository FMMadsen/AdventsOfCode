namespace AdventOfCode2026Solutions.Day04
{
    [Puzzle(2026, 4)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 4: Perilous Pier";

        public string SolvePart1(string[] datasetLines)
        {
            var barcodes = datasetLines.Select(l => new Barcode(l));
            var totalInstructions = barcodes.Sum(b => b.CreateCompressedPrinterInstructions().Length);
            return totalInstructions.ToString();
        }

        public string SolvePart2(string[] datasetLines)
        {
            var giantBarcodeString = string.Concat(datasetLines);
            var giantBarcode = new Barcode(giantBarcodeString);
            var compressedPrinterInstruction = giantBarcode.CreateCompressedPrinterInstructions();
            return compressedPrinterInstruction.Length.ToString();
        }
    }
}
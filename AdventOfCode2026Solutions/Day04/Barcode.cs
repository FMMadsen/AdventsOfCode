namespace AdventOfCode2026Solutions.Day04
{
    internal class Barcode
    {
        internal string PrinterInstructions { get; private init; }

        public Barcode(string barcodeString)
        {
            PrinterInstructions = PrinterInstructionsTool.CreateCompressedInstructions(barcodeString);
        }
    }
}

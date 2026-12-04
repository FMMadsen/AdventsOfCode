namespace AdventOfCode2026Solutions.Day04
{
    internal class Barcode(string barcodeString)
    {
        internal string CreateCompressedPrinterInstructions() => PrinterInstructionsTool.CreateCompressedInstructions(barcodeString);
    }
}

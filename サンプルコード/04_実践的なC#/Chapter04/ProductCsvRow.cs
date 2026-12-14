using CsvHelper;

namespace Chapter04
{
    /// <summary>CSVの1行（CsvHelper で読み書きする用）</summary>
    [CsvRecord]
    internal partial class ProductCsvRow
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}

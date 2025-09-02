namespace PartsCounterAPI.Model
{
    public class SummaryPartsCounterModel
    {
        public string ItemCode { get; set; }
        public string BatchNo { get; set; }
        public string SubLotNo { get; set; }
        public int NoOfBlocks { get; set; }
        public int ActualCount { get; set; }
        public int NGMark { get; set; }
    }
}

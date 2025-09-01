namespace PartsCounterAPI.Model
{
    public class SummaryPartsCounterModel
    {
        public DateTime datetime { get; set; }
        public string wos { get; set; }
        public string itemCode { get; set; }
        public string batchNo { get; set; }
        public string subLotNo { get; set; }
        public int noOfBlocks { get; set; }
        public int actualCount { get; set; }
        public int ngMark { get; set; }
        public int unacc { get; set; }
        public string reason { get; set; }
        public string high_unacc_reason { get; set; }
        public int part_counter_no { get; set; }
    }
}

namespace PartsCounterAPI.Model
{
    public class SummaryPartsCounterModel
    {
        public DateTime datetime { get; set; }
        public string wos { get; set; }
        public string item_code { get; set; }
        public string batch_no { get; set; }
        public string sublot_no { get; set; }
        public int no_of_blocks { get; set; }
        public int actual_count { get; set; }
        public int ng_mark { get; set; }
        public int unacc { get; set; }
        public string reason { get; set; }
        public string high_unacc_reason { get; set; }
        public int part_counter_no { get; set; }
    }
}

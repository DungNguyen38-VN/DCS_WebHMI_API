namespace WebHMI.API.Charts.Models
{
    public abstract class ChartRawData
	{
		protected ChartRawData(int widthPx, int heightPx)
		{
			WidthPx = widthPx;
			HeightPx = heightPx;
		}
		public int WidthPx { get; set; }
		public int HeightPx { get; set; }
		public abstract bool HasAtLeastOneMeasurement { get; }
    }
}

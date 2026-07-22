namespace CCE.Rendering
{
    public interface IChartToScreenCoordinatesConverter
    {
        float ClickNoteSize { get; }
        float FlickNoteSize { get; }
        float DragHeadNoteSize { get; }
        float CDragHeadNoteSize { get; }
        float DragChildNoteSize { get; }
        float HoldNoteSize { get; }
        float LongHoldNoteSize { get; }
        float ScreenSize { get; }
        float AspectRatio { get; }

        float ScreenXFromChartX(double chartX);
        float ScreenYFromChartY(double chartY);
        float ChartXFromScreenX(float screenX);
        float ChartYFromScreenY(float screenY);
    }
}
namespace CCE.Rendering
{
    public interface IEditAreaRenderer
    {
        /// <summary>
        ///     The number of vertical lines to render. This includes the edges of the play area.
        /// </summary>
        int VerticalLineCount { set; }
    }
}
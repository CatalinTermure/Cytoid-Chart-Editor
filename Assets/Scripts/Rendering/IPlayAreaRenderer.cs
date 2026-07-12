using UnityEngine;

namespace CCE.Rendering
{
    public interface IPlayAreaRenderer
    {
        /// <summary>
        /// Checks if a point is inside the play area.
        /// </summary>
        /// <param name="position"> The world position of the point to check </param>
        /// <returns> Whether the point is inside the play area </returns>
        bool IsInsidePlayArea(Vector2 position);

        /// <summary>
        /// Number of intervals that one page is divided in. This is one below the number of distinct timings on the
        /// play area. If BeatDivisor is 8, there are 9 horizontal lines that can house notes.
        /// </summary>
        int BeatDivisor { get; set; }

        /// <summary>
        /// The number of vertical lines to render. This includes the edges of the play area.
        /// </summary>
        int VerticalLineCount { get; set; }
    }
}
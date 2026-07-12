using UnityEngine;

namespace CCE.Rendering
{
    public interface IPlayAreaRenderer
    {
        /// <summary>
        ///     The number of vertical lines to render. This includes the edges of the play area.
        /// </summary>
        int VerticalLineCount { set; }

        /// <summary>
        ///     Checks if a point is inside the play area.
        /// </summary>
        /// <param name="position"> The world position of the point to check </param>
        /// <returns> Whether the point is inside the play area </returns>
        bool IsInsidePlayArea(Vector2 position);
    }
}
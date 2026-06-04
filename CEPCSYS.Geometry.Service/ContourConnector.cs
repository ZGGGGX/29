using CEPCSYS.Geometry.Core;
using CEPCSYS.SharedKernel.DTOs.GeometryModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Geometry.Service
{
    public class ContourConnector : IContourConnector
    {
        public List<List<Vec2>> ConnectSegmentsToClosedContours(List<List<Vec2>> segments)
        {
            var contours = new List<List<Vec2>>();
            var available = new List<List<Vec2>>(segments);

            while (available.Count > 0)
            {
                var current = new List<Vec2>();
                var first = available[0];
                available.RemoveAt(0);
                current.AddRange(first);

                bool merged;
                do
                {
                    merged = false;
                    for (int i = 0; i < available.Count; i++)
                    {
                        var seg = available[i];
                        if (PointsEqual(current.Last(), seg[0]))
                        {
                            current.AddRange(seg.Skip(1));
                            available.RemoveAt(i);
                            merged = true;
                            break;
                        }
                        else if (PointsEqual(current.Last(), seg.Last()))
                        {
                            current.AddRange(seg.AsEnumerable().Reverse().Skip(1));
                            available.RemoveAt(i);
                            merged = true;
                            break;
                        }
                    }
                } while (merged);

                if (current.Count > 2 && !PointsEqual(current.First(), current.Last()))
                    current.Add(current.First());

                if (current.Count >= 3) contours.Add(current);
            }
            return contours;
        }

        private bool PointsEqual(Vec2 a, Vec2 b) => Math.Abs(a.X - b.X) < 1e-6 && Math.Abs(a.Y - b.Y) < 1e-6;
    }
}

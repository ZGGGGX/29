using CEPCSYS.Geometry.Core;
using CEPCSYS.SharedKernel.DTOs.GeometryModels;
using netDxf;
using netDxf.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;
using System.Xml.Linq;
using Line = netDxf.Entities.Line;

namespace CEPCSYS.Geometry.Service
{
    public class DxfParser : IDxfParser
    {
        private readonly IContourConnector _connector;
        private readonly IGeometryCalculator _geometry;

        public DxfParser(IContourConnector connector, IGeometryCalculator geometry)
        {
            _connector = connector;
            _geometry = geometry;
        }

        public Model2DEntity ExtractContours(DxfDocument dxf)
        {
            var model = new Model2DEntity();
            var modelLayout = dxf.Layouts["Model"];
            if (modelLayout == null) return model;

            var openSegments = new List<List<Vec2>>();

            foreach (var entity in modelLayout.AssociatedBlock.Entities)
            {
                switch (entity)
                {
                    case Line line:
                        openSegments.Add(new List<Vec2>
                        {
                            new Vec2(line.StartPoint.X, line.StartPoint.Y),
                            new Vec2(line.EndPoint.X, line.EndPoint.Y)
                        });
                        break;
                    case Arc arc:
                        var arcPts = _geometry.DiscretizeArc(arc.Center.X, arc.Center.Y, arc.Radius, arc.StartAngle, arc.EndAngle);
                        openSegments.Add(arcPts);
                        break;
                    case Circle circle:
                        model.OuterContours.Add(_geometry.DiscretizeCircle(circle.Center.X, circle.Center.Y, circle.Radius));
                        break;
                    case Polyline2D poly2d:
                        var pts2 = poly2d.Vertexes.Select(v => new Vec2(v.Position.X, v.Position.Y)).ToList();
                        if (poly2d.IsClosed) model.OuterContours.Add(pts2);
                        else openSegments.Add(pts2);
                        break;
                    case Polyline3D poly3d:
                        var pts3 = poly3d.Vertexes.Select(v => new Vec2(v.X, v.Y)).ToList();
                        if (poly3d.IsClosed) model.OuterContours.Add(pts3);
                        else openSegments.Add(pts3);
                        break;
                }
            }

            // 连接散乱线段
            var closedFromOpen = _connector.ConnectSegmentsToClosedContours(openSegments);
            model.OuterContours.AddRange(closedFromOpen);

            return model;
        }
    }
}

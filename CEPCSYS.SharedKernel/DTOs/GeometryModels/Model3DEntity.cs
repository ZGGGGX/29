
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels
{

    public class Model3DEntity
    {
        public string ModelName { get; set; } = "";
        public string ModelFilePath { get; set; } = "";
        public List<MeshTriangle> Triangles { get; set; } = new();

        public ModelBoundingBox BoundingBox { get; set; } = new();
    }

    public class MeshTriangle
    {
        public Vec3 P1 { get; set; }
        public Vec3 P2 { get; set; }
        public Vec3 P3 { get; set; }
        public Vec3 Normal { get; set; }
    }

   
}

using System;
using System.Collections.Generic;

namespace Simple3DEngine
{
    public class Mesh
    {
        public List<Vector3> Vertices { get; set; } = new List<Vector3>();
        public List<int[]> Faces { get; set; } = new List<int[]>();
        public Vector3 Position { get; set; } = new Vector3(0, 0, 0);
        public Vector3 Rotation { get; set; } = new Vector3(0, 0, 0);
        public Vector3 Scale { get; set; } = new Vector3(1, 1, 1);
        public char DisplayChar { get; set; } = '#';

        public Mesh() { }

        public Mesh Clone()
        {
            var clone = new Mesh
            {
                Position = new Vector3(Position.X, Position.Y, Position.Z),
                Rotation = new Vector3(Rotation.X, Rotation.Y, Rotation.Z),
                Scale = new Vector3(Scale.X, Scale.Y, Scale.Z),
                DisplayChar = DisplayChar
            };

            foreach (var vertex in Vertices)
            {
                clone.Vertices.Add(new Vector3(vertex.X, vertex.Y, vertex.Z));
            }

            foreach (var face in Faces)
            {
                clone.Faces.Add((int[])face.Clone());
            }

            return clone;
        }
    }

    public static class MeshFactory
    {
        public static Mesh CreateCube(double size = 2)
        {
            var mesh = new Mesh();
            double halfSize = size / 2;

            // 8 вершин куба
            for (int x = -1; x <= 1; x += 2)
                for (int y = -1; y <= 1; y += 2)
                    for (int z = -1; z <= 1; z += 2)
                        mesh.Vertices.Add(new Vector3(x * halfSize, y * halfSize, z * halfSize));

            // 6 граней
            mesh.Faces.Add(new int[] { 0, 1, 3, 2 }); // задняя
            mesh.Faces.Add(new int[] { 4, 5, 7, 6 }); // передняя
            mesh.Faces.Add(new int[] { 0, 1, 5, 4 }); // нижняя
            mesh.Faces.Add(new int[] { 2, 3, 7, 6 }); // верхняя
            mesh.Faces.Add(new int[] { 0, 2, 6, 4 }); // левая
            mesh.Faces.Add(new int[] { 1, 3, 7, 5 }); // правая

            return mesh;
        }

        

        public static Mesh CreateCactus(CactusType type = CactusType.Saguaro)
        {
            return type switch
            {
                CactusType.Saguaro => Cactus.CreateSaguaro(),
                CactusType.Barrel => Cactus.CreateBarrelCactus(),
                CactusType.PricklyPear => Cactus.CreatePricklyPear(),
                CactusType.Simple => Cactus.CreateSimpleCactus(),
                _ => Cactus.CreateSaguaro()
            };
        }




        public static Mesh CreatePyramid(double height = 2, double baseSize = 2)
        {
            var mesh = new Mesh();
            double halfBase = baseSize / 2;

            // Вершины пирамиды
            mesh.Vertices.Add(new Vector3(0, height / 2, 0));               // вершина (0)
            mesh.Vertices.Add(new Vector3(-halfBase, -height / 2, -halfBase)); // (1)
            mesh.Vertices.Add(new Vector3(halfBase, -height / 2, -halfBase));  // (2)
            mesh.Vertices.Add(new Vector3(halfBase, -height / 2, halfBase));   // (3)
            mesh.Vertices.Add(new Vector3(-halfBase, -height / 2, halfBase));  // (4)

            // Грани
            mesh.Faces.Add(new int[] { 0, 1, 2 }); // грань 1
            mesh.Faces.Add(new int[] { 0, 2, 3 }); // грань 2
            mesh.Faces.Add(new int[] { 0, 3, 4 }); // грань 3
            mesh.Faces.Add(new int[] { 0, 4, 1 }); // грань 4
            mesh.Faces.Add(new int[] { 1, 2, 3, 4 }); // основание

            return mesh;
        }

        

        public static Mesh CreatePlane(double size = 4)
        {
            var mesh = new Mesh();
            double halfSize = size / 2;

            mesh.Vertices.Add(new Vector3(-halfSize, 0, -halfSize));
            mesh.Vertices.Add(new Vector3(halfSize, 0, -halfSize));
            mesh.Vertices.Add(new Vector3(halfSize, 0, halfSize));
            mesh.Vertices.Add(new Vector3(-halfSize, 0, halfSize));

            mesh.Faces.Add(new int[] { 0, 1, 2, 3 });
            mesh.DisplayChar = '=';

            return mesh;
        }

        public static Mesh CreateGoogleDino(DinoPose pose = DinoPose.Running)
        {
            return pose switch
            {
                DinoPose.Standing => GoogleDino.CreateDinoSprite(true),
                DinoPose.Running => GoogleDino.CreateRunningDino(),
                DinoPose.Jumping => GoogleDino.CreateJumpingDino(),
                DinoPose.Ducking => GoogleDino.CreateDuckingDino(),
                DinoPose.Dead => GoogleDino.CreateDeadDino(),
                DinoPose.Simple => GoogleDino.CreateSimplePixelDino(),
                _ => GoogleDino.CreateRunningDino()
            };
        }

        public static Mesh CreateDinoGameScene(bool withObstacles = true)
        {
            return GoogleDino.CreateGameScene(withObstacles);
        }
    }

    


    public enum DinoPose
    {
        Standing,
        Running,
        Jumping,
        Ducking,
        Dead,
        Simple
    }
    public enum CactusType
    {
        Saguaro,
        Barrel,
        PricklyPear,
        Simple
    }
}
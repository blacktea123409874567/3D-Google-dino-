using System;
using System.Collections.Generic;

namespace Simple3DEngine
{
    public class Renderer
    {
        private const int ScreenWidth = 80;
        private const int ScreenHeight = 40;
        private const double PixelAspect = 0.5;

        private char[] screenBuffer;
        private double[] zBuffer;

        public Renderer()
        {
            screenBuffer = new char[ScreenWidth * ScreenHeight];
            zBuffer = new double[ScreenWidth * ScreenHeight];
        }

        public void ClearBuffers()
        {
            Array.Fill(screenBuffer, ' ');
            Array.Fill(zBuffer, double.MaxValue);
        }

        public Vector3 ProjectPoint(Vector3 point, Camera camera)
        {
            // Применяем вращение камеры
            Vector3 rotated = point
                .RotateX(camera.Rotation.X)
                .RotateY(camera.Rotation.Y)
                .RotateZ(camera.Rotation.Z);

            // Сдвигаем относительно камеры
            Vector3 translated = new Vector3(
                rotated.X - camera.Position.X,
                rotated.Y - camera.Position.Y,
                rotated.Z - camera.Position.Z
            );

            // Проверка на видимость
            if (translated.Z <= camera.NearClip || translated.Z >= camera.FarClip)
                return null;

            // Перспективная проекция
            double fovRad = camera.FOV * Math.PI / 180;
            double f = 1 / Math.Tan(fovRad / 2);

            double x = translated.X * f / translated.Z;
            double y = translated.Y * f / translated.Z;

            // Преобразуем в экранные координаты
            x = (x + 1) * 0.5 * ScreenWidth;
            y = (1 - y) * 0.5 * ScreenHeight / PixelAspect;

            return new Vector3(x, y, translated.Z);
        }

        private void DrawLine(int x1, int y1, int x2, int y2, char c)
        {
            int dx = Math.Abs(x2 - x1);
            int dy = Math.Abs(y2 - y1);
            int sx = x1 < x2 ? 1 : -1;
            int sy = y1 < y2 ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                if (x1 >= 0 && x1 < ScreenWidth && y1 >= 0 && y1 < ScreenHeight)
                {
                    int idx = y1 * ScreenWidth + x1;
                    screenBuffer[idx] = c;
                }

                if (x1 == x2 && y1 == y2) break;

                int e2 = 2 * err;
                if (e2 > -dy) { err -= dy; x1 += sx; }
                if (e2 < dx) { err += dx; y1 += sy; }
            }
        }

        private void DrawLine(Vector3 p1, Vector3 p2, char c)
        {
            if (p1 == null || p2 == null) return;

            int x1 = (int)Math.Round(p1.X);
            int y1 = (int)Math.Round(p1.Y);
            int x2 = (int)Math.Round(p2.X);
            int y2 = (int)Math.Round(p2.Y);

            DrawLine(x1, y1, x2, y2, c);
        }

        public void RenderMesh(Mesh mesh, Camera camera)
        {
            // Трансформируем и проецируем все вершины
            List<Vector3> projectedVertices = new List<Vector3>();

            foreach (var vertex in mesh.Vertices)
            {
                // Применяем масштаб
                Vector3 scaled = new Vector3(
                    vertex.X * mesh.Scale.X,
                    vertex.Y * mesh.Scale.Y,
                    vertex.Z * mesh.Scale.Z
                );

                // Применяем вращение объекта
                Vector3 rotated = scaled
                    .RotateX(mesh.Rotation.X)
                    .RotateY(mesh.Rotation.Y)
                    .RotateZ(mesh.Rotation.Z);

                // Применяем позицию
                Vector3 positioned = rotated + mesh.Position;

                // Проецируем
                Vector3 projected = ProjectPoint(positioned, camera);
                projectedVertices.Add(projected);
            }

            // Рисуем грани
            foreach (var face in mesh.Faces)
            {
                for (int i = 0; i < face.Length; i++)
                {
                    int next = (i + 1) % face.Length;
                    var p1 = projectedVertices[face[i]];
                    var p2 = projectedVertices[face[next]];

                    DrawLine(p1, p2, mesh.DisplayChar);
                }
            }
        }

        public void RenderScene(List<Mesh> objects, Camera camera)
        {
            ClearBuffers();

            foreach (var obj in objects)
            {
                RenderMesh(obj, camera);
            }
        }

        public void Display()
        {
            Console.Clear();

            for (int y = 0; y < ScreenHeight; y++)
            {
                for (int x = 0; x < ScreenWidth; x++)
                {
                    Console.Write(screenBuffer[y * ScreenWidth + x]);
                }
                Console.WriteLine();
            }
        }
    }
}
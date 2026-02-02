using System;
using System.Collections.Generic;

namespace Simple3DEngine
{
    public class Cactus
    {
        public static Mesh CreateSaguaro()
        {
            var mesh = new Mesh();
            mesh.DisplayChar = '♣'; // Символ кактуса

            double height = 3;
            double baseRadius = 0.5;

            // Основной ствол
            for (int i = 0; i < 8; i++)
            {
                double y = (i / 7.0) * height - height / 2;
                double radius = baseRadius * (1 - i * 0.05); // слегка сужающийся

                // 4 стороны ствола
                mesh.Vertices.Add(new Vector3(radius, y, 0));        // правая
                mesh.Vertices.Add(new Vector3(0, y, radius));        // передняя
                mesh.Vertices.Add(new Vector3(-radius, y, 0));       // левая
                mesh.Vertices.Add(new Vector3(0, y, -radius));       // задняя
            }

            // Верхушка (игла)
            mesh.Vertices.Add(new Vector3(0, height / 2 + 0.3, 0));

            // Рукава кактуса
            int armBase = 32; // начало индексов для рук
            for (int arm = 0; arm < 2; arm++)
            {
                double armHeight = 1 + arm * 0.5;
                double armStartY = -0.5 + arm * 1.5;
                double armLength = 1.5;

                for (int i = 0; i < 4; i++)
                {
                    double y = armStartY + (i / 3.0) * armHeight;
                    double x = baseRadius * 0.8 + (i / 3.0) * armLength;
                    if (arm == 1) x = -x; // вторая рука в другую сторону

                    mesh.Vertices.Add(new Vector3(x, y, 0));
                    mesh.Vertices.Add(new Vector3(x, y, baseRadius * 0.4));
                    mesh.Vertices.Add(new Vector3(x, y, -baseRadius * 0.4));
                }
            }

            // Рёбра кактуса (вертикальные линии)
            for (int i = 0; i < 8; i++)
            {
                int baseIdx = i * 4;
                if (i < 7)
                {
                    for (int side = 0; side < 4; side++)
                    {
                        mesh.Faces.Add(new int[] {
                            baseIdx + side,
                            baseIdx + 4 + side
                        });
                    }
                }
            }

            // Верхушка
            int topIndex = 32;
            for (int i = 0; i < 4; i++)
            {
                mesh.Faces.Add(new int[] { 28 + i, topIndex });
            }

            // Рукава
            for (int arm = 0; arm < 2; arm++)
            {
                int armStart = 33 + arm * 12;
                for (int i = 0; i < 3; i++)
                {
                    // Соединяем точки рукава
                    mesh.Faces.Add(new int[] {
                        armStart + i*3,
                        armStart + (i+1)*3
                    });
                    mesh.Faces.Add(new int[] {
                        armStart + i*3 + 1,
                        armStart + (i+1)*3 + 1
                    });
                    mesh.Faces.Add(new int[] {
                        armStart + i*3 + 2,
                        armStart + (i+1)*3 + 2
                    });
                }
            }

            // Колючки
            int spineStart = 57;
            for (int i = 0; i < 8; i += 2)
            {
                double y = (i / 7.0) * height - height / 2;
                for (int side = 0; side < 4; side++)
                {
                    double angle = side * Math.PI / 2;
                    double x = Math.Cos(angle) * (baseRadius + 0.1);
                    double z = Math.Sin(angle) * (baseRadius + 0.1);

                    mesh.Vertices.Add(new Vector3(x * 1.2, y, z * 1.2));
                    mesh.Vertices.Add(new Vector3(x * 1.5, y, z * 1.5));

                    // Колючка
                    mesh.Faces.Add(new int[] { spineStart, spineStart + 1 });
                    spineStart += 2;
                }
            }

            return mesh;
        }

        public static Mesh CreateBarrelCactus()
        {
            var mesh = new Mesh();
            mesh.DisplayChar = '●';

            double radius = 1;
            double height = 1.5;

            // Создаём бочкообразную форму
            int segments = 12;
            int rings = 6;

            // Вершины
            for (int ring = 0; ring <= rings; ring++)
            {
                double y = (ring / (double)rings - 0.5) * height;
                double ringRadius = radius * (1 - Math.Abs(y / height) * 0.3);

                for (int segment = 0; segment < segments; segment++)
                {
                    double angle = segment * 2 * Math.PI / segments;
                    double x = Math.Cos(angle) * ringRadius;
                    double z = Math.Sin(angle) * ringRadius;

                    mesh.Vertices.Add(new Vector3(x, y, z));
                }
            }

            // Верхушка
            int topCenter = mesh.Vertices.Count;
            mesh.Vertices.Add(new Vector3(0, height / 2, 0));

            // Низ
            int bottomCenter = mesh.Vertices.Count;
            mesh.Vertices.Add(new Vector3(0, -height / 2, 0));

            // Грани между кольцами
            for (int ring = 0; ring < rings; ring++)
            {
                for (int segment = 0; segment < segments; segment++)
                {
                    int current = ring * segments + segment;
                    int next = current + 1;
                    int above = current + segments;
                    int aboveNext = above + 1;

                    if (segment == segments - 1)
                    {
                        next = ring * segments;
                        aboveNext = (ring + 1) * segments;
                    }

                    mesh.Faces.Add(new int[] { current, next, aboveNext, above });
                }
            }

            // Верхняя крышка
            for (int segment = 0; segment < segments; segment++)
            {
                int next = (segment + 1) % segments;
                int topVert = (rings) * segments + segment;
                int topVertNext = (rings) * segments + next;

                mesh.Faces.Add(new int[] { topCenter, topVertNext, topVert });
            }

            // Нижняя крышка
            for (int segment = 0; segment < segments; segment++)
            {
                int next = (segment + 1) % segments;
                int bottomVert = segment;
                int bottomVertNext = next;

                mesh.Faces.Add(new int[] { bottomCenter, bottomVert, bottomVertNext });
            }

            return mesh;
        }

        public static Mesh CreatePricklyPear()
        {
            var mesh = new Mesh();
            mesh.DisplayChar = '◎'; // Символ для опунции

            // Центральный подушечек
            double centerSize = 1.2;
            mesh.Vertices.Add(new Vector3(0, 0, 0));                    // 0 - центр
            mesh.Vertices.Add(new Vector3(centerSize, 0, 0));           // 1
            mesh.Vertices.Add(new Vector3(0, 0, centerSize));           // 2
            mesh.Vertices.Add(new Vector3(-centerSize, 0, 0));          // 3
            mesh.Vertices.Add(new Vector3(0, 0, -centerSize));          // 4
            mesh.Vertices.Add(new Vector3(0, centerSize * 0.3, 0));     // 5 - верх
            mesh.Vertices.Add(new Vector3(0, -centerSize * 0.3, 0));    // 6 - низ

            // Боковые подушечки
            int padCount = 4;
            for (int i = 0; i < padCount; i++)
            {
                double angle = i * Math.PI * 2 / padCount;
                double distance = 2.0;
                double x = Math.Cos(angle) * distance;
                double z = Math.Sin(angle) * distance;
                double size = 0.8;

                int baseIdx = mesh.Vertices.Count;

                mesh.Vertices.Add(new Vector3(x, 0, z));                     // центр подушечки
                mesh.Vertices.Add(new Vector3(x + size, 0, z));              // право
                mesh.Vertices.Add(new Vector3(x, 0, z + size));              // перед
                mesh.Vertices.Add(new Vector3(x - size, 0, z));              // лево
                mesh.Vertices.Add(new Vector3(x, 0, z - size));              // зад
                mesh.Vertices.Add(new Vector3(x, size * 0.2, z));            // верх
                mesh.Vertices.Add(new Vector3(x, -size * 0.2, z));           // низ

                // Соединяем с центральным подушечком
                mesh.Faces.Add(new int[] { 0, baseIdx });

                // Овал подушечки
                mesh.Faces.Add(new int[] { baseIdx + 1, baseIdx + 2, baseIdx + 3, baseIdx + 4 });
            }

            // Центральный овал
            mesh.Faces.Add(new int[] { 1, 2, 3, 4 });

            // Колючки на центральном подушечке
            for (int i = 0; i < 8; i++)
            {
                double angle = i * Math.PI / 4;
                double length = 0.4;
                double x = Math.Cos(angle) * (centerSize + 0.1);
                double z = Math.Sin(angle) * (centerSize + 0.1);

                int baseIdx = mesh.Vertices.Count;
                mesh.Vertices.Add(new Vector3(x, 0, z));
                mesh.Vertices.Add(new Vector3(x * 1.5, 0, z * 1.5));

                mesh.Faces.Add(new int[] { baseIdx, baseIdx + 1 });
            }

            return mesh;
        }

        public static Mesh CreateSimpleCactus()
        {
            var mesh = new Mesh();
            mesh.DisplayChar = 'Y'; // Простой символ

            // Простой вертикальный кактус с парой веток
            mesh.Vertices.Add(new Vector3(0, -1.5, 0));   // 0 - низ ствола
            mesh.Vertices.Add(new Vector3(0.3, -1, 0));   // 1
            mesh.Vertices.Add(new Vector3(0, -0.5, 0));   // 2
            mesh.Vertices.Add(new Vector3(-0.3, 0, 0));   // 3
            mesh.Vertices.Add(new Vector3(0, 0.5, 0));    // 4
            mesh.Vertices.Add(new Vector3(0.3, 1, 0));    // 5
            mesh.Vertices.Add(new Vector3(0, 1.5, 0));    // 6 - верх

            // Правая ветка
            mesh.Vertices.Add(new Vector3(0.3, 0, 0));    // 7 - начало ветки
            mesh.Vertices.Add(new Vector3(1.3, 0.5, 0));  // 8
            mesh.Vertices.Add(new Vector3(1.8, 0, 0));    // 9

            // Левая ветка
            mesh.Vertices.Add(new Vector3(-0.3, 0.5, 0)); // 10
            mesh.Vertices.Add(new Vector3(-1.3, 1, 0));   // 11
            mesh.Vertices.Add(new Vector3(-1.8, 0.5, 0)); // 12

            // Ствол
            mesh.Faces.Add(new int[] { 0, 1, 2, 3, 4, 5, 6 });

            // Ветки
            mesh.Faces.Add(new int[] { 7, 8, 9 });
            mesh.Faces.Add(new int[] { 10, 11, 12 });

            // Колючки (упрощённые)
            for (int i = 0; i < 7; i += 2)
            {
                int baseIdx = mesh.Vertices.Count;
                var v = mesh.Vertices[i];
                mesh.Vertices.Add(new Vector3(v.X * 1.5, v.Y, v.Z));
                mesh.Faces.Add(new int[] { i, baseIdx });
            }

            return mesh;
        }
    }
}
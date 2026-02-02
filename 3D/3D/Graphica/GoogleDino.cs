using System;
using System.Collections.Generic;

namespace Simple3DEngine
{
    public class GoogleDino
    {
        public static Mesh CreateDinoSprite(bool withDetails = true)
        {
            var mesh = new Mesh();
            mesh.DisplayChar = '█'; // Блок для тела

            // Координаты основаны на спрайте 8x16 пикселей
            // Упрощаем до сетки 8x8 для нашей консоли

            // Тело динозавра (основная форма)
            // Позиции вершин (x, y, z)
            // z = 0 для 2D спрайта в 3D пространстве

            // Ноги и тело
            mesh.Vertices.Add(new Vector3(-2, -1, 0));  // 0: левая нога низ
            mesh.Vertices.Add(new Vector3(-1.5, -1, 0)); // 1: левая нога верх
            mesh.Vertices.Add(new Vector3(-1.5, 0, 0));  // 2: левое бедро
            mesh.Vertices.Add(new Vector3(-0.5, 1, 0));  // 3: живот
            mesh.Vertices.Add(new Vector3(0.5, 1.5, 0)); // 4: грудь
            mesh.Vertices.Add(new Vector3(1.5, 1, 0));   // 5: спина
            mesh.Vertices.Add(new Vector3(1, 0, 0));     // 6: правое бедро
            mesh.Vertices.Add(new Vector3(1.5, -1, 0));  // 7: правая нога верх
            mesh.Vertices.Add(new Vector3(2, -1, 0));    // 8: правая нога низ

            // Голова и шея
            mesh.Vertices.Add(new Vector3(1, 1.5, 0));   // 9: основание шеи
            mesh.Vertices.Add(new Vector3(2, 2, 0));     // 10: середина шеи
            mesh.Vertices.Add(new Vector3(3, 2.5, 0));   // 11: затылок
            mesh.Vertices.Add(new Vector3(3.5, 2, 0));   // 12: макушка
            mesh.Vertices.Add(new Vector3(3.5, 1.5, 0)); // 13: лоб
            mesh.Vertices.Add(new Vector3(3, 1, 0));     // 14: нос
            mesh.Vertices.Add(new Vector3(2.5, 1, 0));   // 15: нижняя челюсть

            // Хвост
            mesh.Vertices.Add(new Vector3(-1.5, 0.5, 0)); // 16: основание хвоста
            mesh.Vertices.Add(new Vector3(-2.5, 1, 0));   // 17: изгиб хвоста
            mesh.Vertices.Add(new Vector3(-3, 0.5, 0));   // 18: кончик хвоста

            // Лапы (передние)
            mesh.Vertices.Add(new Vector3(0, 0.5, 0));    // 19: левая лапа тело
            mesh.Vertices.Add(new Vector3(-0.5, 0, 0));   // 20: левая лапа кончик
            mesh.Vertices.Add(new Vector3(0.5, 0.5, 0));  // 21: правая лапа тело
            mesh.Vertices.Add(new Vector3(1, 0, 0));      // 22: правая лапа кончик

            // Глаз
            mesh.Vertices.Add(new Vector3(3.2, 2, 0));    // 23: глаз

            // Улыбка (опционально)
            mesh.Vertices.Add(new Vector3(2.8, 1.3, 0));  // 24: начало улыбки
            mesh.Vertices.Add(new Vector3(3, 1.2, 0));    // 25: середина улыбки
            mesh.Vertices.Add(new Vector3(3.2, 1.3, 0));  // 26: конец улыбки

            if (!withDetails)
            {
                // Упрощённая версия - только контур
                mesh.Faces.Add(new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8 }); // Тело и ноги
                mesh.Faces.Add(new int[] { 9, 10, 11, 12, 13, 14, 15 }); // Голова
                mesh.Faces.Add(new int[] { 16, 17, 18 }); // Хвост
            }
            else
            {
                // Детализированная версия со всеми частями

                // Контур тела
                mesh.Faces.Add(new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8 });

                // Голова и шея
                mesh.Faces.Add(new int[] { 9, 10, 11, 12, 13, 14, 15, 9 });

                // Хвост
                mesh.Faces.Add(new int[] { 2, 16, 17, 18 });

                // Лапы
                mesh.Faces.Add(new int[] { 19, 20 });
                mesh.Faces.Add(new int[] { 21, 22 });

                // Глаз (точка)
                mesh.Faces.Add(new int[] { 23 });

                // Улыбка
                mesh.Faces.Add(new int[] { 24, 25, 26 });
            }

            // Делаем слегка объёмным (немного в глубину)
            if (withDetails)
            {
                var backVertices = new List<Vector3>();
                foreach (var vertex in mesh.Vertices)
                {
                    backVertices.Add(new Vector3(vertex.X, vertex.Y, 0.3));
                }
                mesh.Vertices.AddRange(backVertices);

                // Соединяем переднюю и заднюю части для объёма
                for (int i = 0; i < mesh.Vertices.Count / 2 - 1; i++)
                {
                    int backIdx = i + mesh.Vertices.Count / 2;
                    mesh.Faces.Add(new int[] { i, backIdx });
                }
            }

            return mesh;
        }

        public static Mesh CreateRunningDino()
        {
            // Анимированная версия для бега
            var mesh = CreateDinoSprite(false);
            mesh.DisplayChar = '▓'; // Более плотный символ

            // Немного изменяем позу для бега
            // Поднимаем одну ногу, опускаем другую
            mesh.Vertices[0] = new Vector3(-2, -0.5, 0);  // Левая нога выше
            mesh.Vertices[8] = new Vector3(2, -1.5, 0);   // Правая нога ниже

            // Наклоняем тело вперёд
            for (int i = 2; i <= 6; i++)
            {
                mesh.Vertices[i] = new Vector3(
                    mesh.Vertices[i].X,
                    mesh.Vertices[i].Y - 0.2,
                    mesh.Vertices[i].Z
                );
            }

            // Хвост поднимаем
            if (mesh.Vertices.Count > 18)
            {
                mesh.Vertices[18] = new Vector3(-3, 0.8, 0); // Кончик хвоста выше
            }

            return mesh;
        }

        public static Mesh CreateJumpingDino()
        {
            // Поза для прыжка
            var mesh = CreateDinoSprite(false);
            mesh.DisplayChar = '▒';

            // Поднимаем все ноги
            mesh.Vertices[0] = new Vector3(-2, 0, 0);    // Левая нога
            mesh.Vertices[1] = new Vector3(-1.5, 0, 0);
            mesh.Vertices[7] = new Vector3(1.5, 0, 0);   // Правая нога
            mesh.Vertices[8] = new Vector3(2, 0, 0);

            // Поднимаем тело
            for (int i = 2; i <= 6; i++)
            {
                mesh.Vertices[i] = new Vector3(
                    mesh.Vertices[i].X,
                    mesh.Vertices[i].Y + 0.5,
                    mesh.Vertices[i].Z
                );
            }

            // Поднимаем голову
            for (int i = 9; i <= 15 && i < mesh.Vertices.Count; i++)
            {
                mesh.Vertices[i] = new Vector3(
                    mesh.Vertices[i].X,
                    mesh.Vertices[i].Y + 0.5,
                    mesh.Vertices[i].Z
                );
            }

            // Хвост выпрямляем
            if (mesh.Vertices.Count > 18)
            {
                mesh.Vertices[17] = new Vector3(-2.5, 1.5, 0);
                mesh.Vertices[18] = new Vector3(-3, 1, 0);
            }

            // Лапы поджаты
            if (mesh.Vertices.Count > 22)
            {
                mesh.Vertices[20] = new Vector3(-0.5, 0.5, 0);
                mesh.Vertices[22] = new Vector3(1, 0.5, 0);
            }

            return mesh;
        }

        public static Mesh CreateDuckingDino()
        {
            // Поза для приседания/уклонения
            var mesh = CreateDinoSprite(false);
            mesh.DisplayChar = '░';

            // Опускаем тело
            for (int i = 2; i <= 15 && i < mesh.Vertices.Count; i++)
            {
                mesh.Vertices[i] = new Vector3(
                    mesh.Vertices[i].X,
                    mesh.Vertices[i].Y - 0.8,
                    mesh.Vertices[i].Z
                );
            }

            // Ноги шире расставлены
            mesh.Vertices[0] = new Vector3(-2.5, -1, 0);
            mesh.Vertices[8] = new Vector3(2.5, -1, 0);

            // Голова втянута
            if (mesh.Vertices.Count > 15)
            {
                for (int i = 9; i <= 15; i++)
                {
                    mesh.Vertices[i] = new Vector3(
                        mesh.Vertices[i].X - 0.5,
                        mesh.Vertices[i].Y,
                        mesh.Vertices[i].Z
                    );
                }
            }

            // Хвост поджат
            if (mesh.Vertices.Count > 18)
            {
                mesh.Vertices[16] = new Vector3(-1, 0, 0);
                mesh.Vertices[17] = new Vector3(-1.5, -0.5, 0);
                mesh.Vertices[18] = new Vector3(-2, -0.5, 0);
            }

            return mesh;
        }

        public static Mesh CreateDeadDino()
        {
            // Поза "мёртвого" динозавра
            var mesh = CreateDinoSprite(false);
            mesh.DisplayChar = 'X';

            // Падаем на бок (поворот на 90 градусов)
            for (int i = 0; i < mesh.Vertices.Count; i++)
            {
                var v = mesh.Vertices[i];
                // Поворот: x становится y, y становится -x
                mesh.Vertices[i] = new Vector3(v.Y, -v.X, v.Z);
            }

            // Опускаем на "землю"
            for (int i = 0; i < mesh.Vertices.Count; i++)
            {
                mesh.Vertices[i] = new Vector3(
                    mesh.Vertices[i].X,
                    mesh.Vertices[i].Y - 2,
                    mesh.Vertices[i].Z
                );
            }

            return mesh;
        }

        public static Mesh CreateSimplePixelDino()
        {
            // Максимально упрощённая версия как в оригинальной игре
            var mesh = new Mesh();
            mesh.DisplayChar = '█';

            // Всего 6 ключевых точек для супер-простого динозавра
            mesh.Vertices.Add(new Vector3(-1, -1, 0));  // 0: левая нога
            mesh.Vertices.Add(new Vector3(-1, 0, 0));   // 1: левое колено
            mesh.Vertices.Add(new Vector3(0, 1, 0));    // 2: живот
            mesh.Vertices.Add(new Vector3(1, 1, 0));    // 3: спина
            mesh.Vertices.Add(new Vector3(1, 0, 0));    // 4: правое колено
            mesh.Vertices.Add(new Vector3(1, -1, 0));   // 5: правая нога
            mesh.Vertices.Add(new Vector3(1.5, 1.5, 0)); // 6: шея
            mesh.Vertices.Add(new Vector3(2.5, 1.5, 0)); // 7: голова
            mesh.Vertices.Add(new Vector3(0, 0, 0));    // 8: хвост начало
            mesh.Vertices.Add(new Vector3(-1.5, 0.5, 0));// 9: хвост конец

            // Простой контур
            mesh.Faces.Add(new int[] { 0, 1, 2, 3, 4, 5 }); // Тело
            mesh.Faces.Add(new int[] { 3, 6, 7 }); // Шея и голова
            mesh.Faces.Add(new int[] { 2, 8, 9 }); // Хвост

            // Глаз
            mesh.Vertices.Add(new Vector3(2.3, 1.7, 0));
            mesh.Faces.Add(new int[] { 10 });

            return mesh;
        }

        public static Mesh CreateGameScene(bool withObstacles = true)
        {
            // Создаём целую игровую сцену с динозавром и препятствиями
            var scene = new Mesh();
            scene.DisplayChar = '█';

            // Динозавр (основной)
            var dino = CreateSimplePixelDino();
            foreach (var vertex in dino.Vertices)
            {
                // Сдвигаем динозавра влево
                scene.Vertices.Add(new Vector3(vertex.X - 3, vertex.Y, vertex.Z));
            }

            // Земля
            int groundStart = scene.Vertices.Count;
            for (int i = -10; i <= 10; i += 2)
            {
                scene.Vertices.Add(new Vector3(i, -2, 0));
                scene.Vertices.Add(new Vector3(i + 1, -2, 0));
            }

            // Кактусы (препятствия)
            int cactusStart = scene.Vertices.Count;
            if (withObstacles)
            {
                // Кактус 1
                scene.Vertices.Add(new Vector3(5, -1, 0));   // низ
                scene.Vertices.Add(new Vector3(5, 0, 0));    // середина
                scene.Vertices.Add(new Vector3(5, 1, 0));    // верх
                scene.Vertices.Add(new Vector3(5.5, 0, 0));  // боковой отросток

                // Кактус 2 (двойной)
                scene.Vertices.Add(new Vector3(8, -1, 0));
                scene.Vertices.Add(new Vector3(8, 0, 0));
                scene.Vertices.Add(new Vector3(8, 1, 0));
                scene.Vertices.Add(new Vector3(8.5, -0.5, 0));
                scene.Vertices.Add(new Vector3(8.5, 0.5, 0));

                // Кактус 3 (маленький)
                scene.Vertices.Add(new Vector3(12, -1, 0));
                scene.Vertices.Add(new Vector3(12, 0, 0));
            }

            // Облака (декорации)
            int cloudStart = scene.Vertices.Count;
            scene.Vertices.Add(new Vector3(2, 3, 0));   // облако 1
            scene.Vertices.Add(new Vector3(2.5, 3, 0));
            scene.Vertices.Add(new Vector3(3, 3, 0));
            scene.Vertices.Add(new Vector3(2.5, 3.5, 0));

            scene.Vertices.Add(new Vector3(6, 4, 0));   // облако 2
            scene.Vertices.Add(new Vector3(6.5, 4, 0));
            scene.Vertices.Add(new Vector3(7, 4, 0));

            // Создаём грани (линии)

            // Динозавр
            for (int i = 0; i < dino.Faces.Count; i++)
            {
                scene.Faces.Add(dino.Faces[i]);
            }

            // Земля (сплошная линия)
            List<int> groundLine = new List<int>();
            for (int i = groundStart; i < groundStart + 20; i++)
            {
                groundLine.Add(i);
            }
            scene.Faces.Add(groundLine.ToArray());

            // Кактусы
            if (withObstacles)
            {
                // Кактус 1
                scene.Faces.Add(new int[] { cactusStart, cactusStart + 1, cactusStart + 2 });
                scene.Faces.Add(new int[] { cactusStart + 1, cactusStart + 3 });

                // Кактус 2
                scene.Faces.Add(new int[] { cactusStart + 4, cactusStart + 5, cactusStart + 6 });
                scene.Faces.Add(new int[] { cactusStart + 5, cactusStart + 7 });
                scene.Faces.Add(new int[] { cactusStart + 5, cactusStart + 8 });

                // Кактус 3
                scene.Faces.Add(new int[] { cactusStart + 9, cactusStart + 10 });
            }

            // Облака
            scene.Faces.Add(new int[] { cloudStart, cloudStart + 1, cloudStart + 2, cloudStart + 3 });
            scene.Faces.Add(new int[] { cloudStart + 4, cloudStart + 5, cloudStart + 6 });

            return scene;
        }
    }

    public class DinoAnimator
    {
        private double animationTime = 0;
        private int currentFrame = 0;
        private bool isJumping = false;
        private bool isDucking = false;
        private bool isDead = false;
        private double jumpHeight = 0;
        private double jumpVelocity = 0;
        private const double Gravity = -9.8;
        private const double JumpForce = 5.0;

        public Mesh UpdateDino(Mesh dino, double deltaTime, bool jumpCommand, bool duckCommand)
        {
            animationTime += deltaTime;

            // Обработка смерти
            if (isDead)
            {
                return GoogleDino.CreateDeadDino();
            }

            // Обработка прыжка
            if (jumpCommand && !isJumping && !isDucking)
            {
                isJumping = true;
                jumpVelocity = JumpForce;
                jumpHeight = 0;
            }

            // Физика прыжка
            if (isJumping)
            {
                jumpVelocity += Gravity * deltaTime;
                jumpHeight += jumpVelocity * deltaTime;

                if (jumpHeight <= 0)
                {
                    jumpHeight = 0;
                    isJumping = false;
                }

                // Поднимаем динозавра
                for (int i = 0; i < dino.Vertices.Count; i++)
                {
                    dino.Vertices[i] = new Vector3(
                        dino.Vertices[i].X,
                        dino.Vertices[i].Y + jumpHeight,
                        dino.Vertices[i].Z
                    );
                }

                return GoogleDino.CreateJumpingDino();
            }

            // Обработка приседания
            if (duckCommand && !isJumping)
            {
                isDucking = true;
                return GoogleDino.CreateDuckingDino();
            }
            else if (!duckCommand && isDucking)
            {
                isDucking = false;
            }

            // Анимация бега (переключение кадров)
            if (animationTime > 0.2) // 5 кадров в секунду
            {
                animationTime = 0;
                currentFrame = (currentFrame + 1) % 2;

                if (currentFrame == 0 && !isDucking && !isJumping)
                {
                    return GoogleDino.CreateRunningDino();
                }
                else if (currentFrame == 1 && !isDucking && !isJumping)
                {
                    return GoogleDino.CreateDinoSprite(true);
                }
            }

            return dino;
        }

        public void KillDino()
        {
            isDead = true;
        }

        public void Reset()
        {
            isJumping = false;
            isDucking = false;
            isDead = false;
            jumpHeight = 0;
            jumpVelocity = 0;
            animationTime = 0;
            currentFrame = 0;
        }
    }
}
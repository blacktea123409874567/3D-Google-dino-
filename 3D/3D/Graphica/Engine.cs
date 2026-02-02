using System;
using System.Collections.Generic;

namespace Simple3DEngine
{
    public class Engine
    {
        public List<Mesh> Objects { get; private set; }
        public Camera Camera { get; private set; }
        public Renderer renderer;
        private InputManager inputManager;
        private Random random;

        public Engine()
        {
            Objects = new List<Mesh>();
            Camera = new Camera();
            renderer = new Renderer();
            inputManager = new InputManager();
            random = new Random();

            InitializeScene();
        }

        private void InitializeScene()
        {
           
            
        }
        public void AddObject(Mesh newobject)
        {
           Objects.Add(newobject);
        }

        public void AddCube()
        {
            var cube = MeshFactory.CreateCube(random.NextDouble() * 2 + 0.5);
            cube.Position = new Vector3(
                random.Next(-5, 5),
                random.Next(-3, 3),
                random.Next(-2, 5)
            );
            cube.DisplayChar = GetRandomChar();
            Objects.Add(cube);
        }

        

        public void AddCactus()
        {
            CactusType[] types = { CactusType.Saguaro, CactusType.Barrel, CactusType.PricklyPear, CactusType.Simple };
            var type = types[random.Next(types.Length)];

            var cactus = MeshFactory.CreateCactus(type);
            cactus.Position = new Vector3(
                random.Next(-8, 8),
                random.Next(-5, -3), // кактусы на земле
                random.Next(-5, 10)
            );
            cactus.Scale = new Vector3(
                random.NextDouble() * 0.8 + 0.4,
                random.NextDouble() * 0.8 + 0.4,
                random.NextDouble() * 0.8 + 0.4
            );

            Objects.Add(cactus);
        }

        public void AddPyramid()
        {
            var pyramid = MeshFactory.CreatePyramid();
            pyramid.Position = new Vector3(
                random.Next(-5, 5),
                random.Next(-3, 3),
                random.Next(-2, 5)
            );
            pyramid.DisplayChar = '^';
            Objects.Add(pyramid);
        }

        public void AddPlane()
        {
            var plane = MeshFactory.CreatePlane(random.NextDouble() * 4 + 1);
            plane.Position = new Vector3(
                random.Next(-5, 5),
                random.Next(-5, 0),
                random.Next(-2, 5)
            );
            plane.DisplayChar = '=';
            Objects.Add(plane);
        }

        public void RemoveLastObject()
        {
            if (Objects.Count > 0)
                Objects.RemoveAt(Objects.Count - 1);
        }

        public void RotateAllObjects()
        {
            foreach (var obj in Objects)
            {
                obj.Rotation = new Vector3(
                    obj.Rotation.X + 0.1,
                    obj.Rotation.Y + 0.1,
                    obj.Rotation.Z
                );
            }
        }

        public void ResetScene()
        {
            Objects.Clear();
            InitializeScene();
            Camera = new Camera();
        }

        private char GetRandomChar()
        {
            string chars = "#@%&*+=~-";
            return chars[random.Next(chars.Length)];
        }

        public void Run()
        {
            Console.CursorVisible = false;

            try
            {
                bool running = true;
                inputManager.PrintControls();

                while (running)
                {
                    
                    renderer.RenderScene(Objects, Camera);
                    renderer.Display();

                    
                    // Обрабатываем ввод
                    running = inputManager.ProcessInput(this); 
                    Task.Delay(3).Wait();
                    ;
                }
            }
            finally
            {
                Console.CursorVisible = true;
                Console.Clear();
                Console.WriteLine("Engine stopped.");
            }
        }
    }
}
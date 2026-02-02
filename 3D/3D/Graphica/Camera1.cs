namespace Simple3DEngine
{
    public class Camera
    {
        public Vector3 Position { get; set; }
        public Vector3 Rotation { get; set; }
        public double FOV { get; set; } = 90; // поле зрения в градусах
        public double NearClip { get; set; } = 0.1;
        public double FarClip { get; set; } = 100;

        public Camera()
        {
            Position = new Vector3(0, 0, -10);
            Rotation = new Vector3(0, 0, 0);
        }

        public Camera(Vector3 position) : this()
        {
            Position = position;
        }

        public void Move(Vector3 delta)
        {
            Position = Position + delta;
        }

        public void Rotate(Vector3 delta)
        {
            Rotation = new Vector3(
                Rotation.X + delta.X,
                Rotation.Y + delta.Y,
                Rotation.Z + delta.Z
            );
        }
    }
}
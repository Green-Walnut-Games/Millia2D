using System.Drawing;
using Millia2D.Rendering.Shaders;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Vector3 = Millia2D.Mathematics.Vector3;
using Vector4 = OpenTK.Mathematics.Vector4;

namespace Millia2D.Rendering;

internal class Renderer
{
    int VertexBufferObject;
    int DebugVertexBufferObject;
    int VertexArrayObject;
    int DebugVertexArrayObject;
    int ElementBufferObject;
    Shader ColorShader;
    Shader TextureShader;
    internal List<Sprite> Sprites = new();

    float[] debugVerticesUnitVector = [0f, 0f, 0f, 1f, 1f, 1f];

    float[] vertices =
    {
        0.5f,
        0.5f,
        0.0f,
        1.0f,
        1.0f, // top right
        0.5f,
        -0.5f,
        0.0f,
        1.0f,
        0.0f, // bottom right
        -0.5f,
        -0.5f,
        0.0f,
        0.0f,
        0.0f, // bottom left
        -0.5f,
        0.5f,
        0.0f,
        0.0f,
        1.0f, // top left
    };

    uint[] indices =
    {
        0,
        1,
        3, // first triangle
        1,
        2,
        3, // second triangle
    };

    internal void RegisterSprite(Sprite sprite)
    {
        Sprites.Add(sprite);
    }

    internal void RemoveSprite(Sprite sprite)
    {
        Sprites.Remove(sprite);
    }

    internal void OnLoad()
    {
        ColorShader = new("assets/shaders/color-shader.vert", "assets/shaders/color-shader.frag");
        TextureShader = new(
            "assets/shaders/texture-shader.vert",
            "assets/shaders/texture-shader.frag"
        );

        VertexBufferObject = GL.GenBuffer();
        DebugVertexBufferObject = GL.GenBuffer();

        VertexArrayObject = GL.GenVertexArray();
        DebugVertexArrayObject = GL.GenVertexArray();

        ElementBufferObject = GL.GenBuffer();

        SetupVAOs();
    }

    private void SetupVAOs()
    {
        GL.Enable(EnableCap.Blend);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

        GL.BindVertexArray(VertexArrayObject);

        GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
        GL.BufferData(
            BufferTarget.ArrayBuffer,
            vertices.Length * sizeof(float),
            vertices,
            BufferUsageHint.DynamicDraw
        );

        GL.BindBuffer(BufferTarget.ElementArrayBuffer, ElementBufferObject);
        GL.BufferData(
            BufferTarget.ElementArrayBuffer,
            indices.Length * sizeof(uint),
            indices,
            BufferUsageHint.DynamicDraw
        );

        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 5 * sizeof(float), 0);
        ApplyTextureVAO();

        // Debugging lines
        GL.BindVertexArray(DebugVertexArrayObject);

        GL.BindBuffer(BufferTarget.ArrayBuffer, DebugVertexBufferObject);
        GL.BufferData(
            BufferTarget.ArrayBuffer,
            debugVerticesUnitVector.Length * sizeof(float),
            debugVerticesUnitVector,
            BufferUsageHint.DynamicDraw
        );

        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
    }

    private void ApplyTextureVAO()
    {
        int texture0Location = TextureShader.GetUniformLocation("texture0");
        GL.Uniform1(texture0Location, 0);

        int texCoordLocation = TextureShader.GetAttribLocation("aTexCoord");

        GL.EnableVertexAttribArray(texCoordLocation);
        GL.VertexAttribPointer(
            texCoordLocation,
            2,
            VertexAttribPointerType.Float,
            false,
            5 * sizeof(float),
            3 * sizeof(float)
        );
    }

    static Matrix4 orthographicProjection;
    static Matrix4 view;
    static float windowWidth;
    static float windowHeight;
    internal static float gameHeight = 10;

    internal void OnRenderFrame(double deltaTime)
    {
        // Use client size instead of window height in order to get true accurate size of playable area
        windowHeight = MilliaGame.Instance.Window.otk_Window.ClientSize.Y;
        windowWidth = MilliaGame.Instance.Window.otk_Window.ClientSize.X;

        float aspect = windowWidth / windowHeight;
        float gameWidth = aspect * gameHeight;

        orthographicProjection = Matrix4.CreateOrthographic(gameWidth, gameHeight, -500f, 500f);
        view = Matrix4.CreateTranslation(-Camera.Position.X, -Camera.Position.Y, Camera.Position.Z);

        GL.BindVertexArray(VertexArrayObject);

        // Take into account z position to order sprites
        Sprites = Sprites.OrderBy(sprite => sprite.Transform.Position.Z).ToList();

        for (int i = 0; i < Sprites.Count; i++)
        {
            Sprite sprite = Sprites[i];
            if (sprite.Actor != null && !sprite.Actor.Active)
            {
                continue;
            }

            RenderFrameSprite(sprite);
        }

        for (int i = 0; i < DrawLineQueue.Count; i++)
        {
            (Vector3, Vector3, float, Color) q = DrawLineQueue[i];

            if (q.Item3 <= 0)
            {
                continue;
            }

            q.Item3 -= (float)Clock.UnscaledDeltaTime;

            DrawLineQueue[i] = q;

            DrawLine(q.Item1, q.Item2, q.Item4);
        }
    }

    internal void ClearDebugDrawLines()
    {
        DrawLineQueue.RemoveAll(x => x.Item3 <= 0);
    }

    private void RenderFrameSprite(Sprite sprite)
    {
        GL.BindVertexArray(VertexArrayObject);
        Shader activeShader;
        // Picks correct shader for sprite
        if (sprite.Texture != null)
        {
            activeShader = TextureShader;
        }
        else
        {
            activeShader = ColorShader;
        }
        activeShader.Use();

        if (sprite.Texture != null)
            GL.BindTexture(TextureTarget.Texture2D, sprite.Texture.Handle);

        ApplyTransformations(sprite, activeShader);

        GL.DrawElements(PrimitiveType.Triangles, indices.Length, DrawElementsType.UnsignedInt, 0);
    }

    private static void ApplyTransformations(Sprite sprite, Shader activeShader)
    {
        Vector3 spriteRotation = sprite.Transform.Rotation;
        Matrix4 rotationZ = Matrix4.CreateRotationZ(MathHelper.DegreesToRadians(spriteRotation.Z));
        Matrix4 rotationY = Matrix4.CreateRotationY(MathHelper.DegreesToRadians(spriteRotation.Y));
        Matrix4 rotationX = Matrix4.CreateRotationX(MathHelper.DegreesToRadians(spriteRotation.X));

        Vector3 spriteScale = sprite.Transform.Scale;
        Matrix4 scale = Matrix4.CreateScale(spriteScale.X, spriteScale.Y, spriteScale.Z);

        Vector3 spritePosition = sprite.Transform.Position;
        Matrix4 position = Matrix4.CreateTranslation(
            spritePosition.X,
            spritePosition.Y,
            spritePosition.Z
        );

        Matrix4 finalTrans = scale * rotationZ * position * view * orthographicProjection;

        int transformLocation = GL.GetUniformLocation(activeShader.Handle, "transform");
        GL.UniformMatrix4(transformLocation, true, ref finalTrans);
    }

    internal static Vector3 GetScreenCoordinatesFromWorld(Vector3 coords)
    {
        Matrix4 resultMatrix = view * orthographicProjection;

        Vector4 result = Vector4.TransformRow(
            new Vector4(coords.X, coords.Y, coords.Z, 1),
            resultMatrix
        );

        // scale result by the window size. Right now, result is in NDC.
        // NDC is -1 to 1, whereas screen would be 0 to width
        // + 1, / 2, * width

        float x = (result.X + 1) / 2 * windowWidth;
        float y = (result.Y + 1) / 2 * windowHeight;

        return new Vector3(x, windowHeight - y, 0);
    }

    internal static Vector3 GetWorldCoordinatesFromScreen(Vector3 coords)
    {
        // TODO: I think something is going wrong here with translating the camera position
        float NDCX = coords.X * 2 / windowWidth - 1;
        float NDCY = 1 - coords.Y * 2 / windowHeight;

        Matrix4 resultMatrix = view * orthographicProjection;

        Vector4 inverseResult = Vector4.TransformRow(
            new Vector4(NDCX, NDCY, coords.Z, 1),
            resultMatrix.Inverted()
        );

        return new Vector3(inverseResult.X, inverseResult.Y, 0);
    }

    internal void OnUnload()
    {
        ColorShader.Dispose();
        TextureShader.Dispose();
    }

    List<(Vector3, Vector3, float, Color)> DrawLineQueue = new();

    internal void AddDrawLineQueue(Vector3 start, Vector3 end, float time, Color? color = null)
    {
        if (color == null)
        {
            color = Color.White;
        }

        DrawLineQueue.Add(((Vector3, Vector3, float, Color))(start, end, time, color));

        Log.LiveMeasurementEngine("Draw line queue: ", DrawLineQueue.Count);
    }

    /// <summary>
    /// Takes in world coordinates, and draws a line.
    /// </summary>
    private void DrawLine(Vector3 start, Vector3 end, Color color)
    {
        GL.BindVertexArray(DebugVertexArrayObject);

        // Get correct shader
        Shader activeShader = ColorShader;
        activeShader.Use();

        // Work out direction vector
        Vector3 direction = end - start;
        Matrix4 scale = Matrix4.CreateScale(direction.X, direction.Y, direction.Z);

        // Translation matrix
        Matrix4 translation = Matrix4.CreateTranslation(start.X, start.Y, start.Z);

        // Apply transformation to convert from right coordinates
        // My thinking is that we multiply the unity vector of the debug indices, with the direction vector
        Matrix4 finalTrans = scale * translation * view * orthographicProjection;

        // Apply matrix to shader
        int transformLocation = GL.GetUniformLocation(activeShader.Handle, "transform");
        GL.UniformMatrix4(transformLocation, true, ref finalTrans);

        int colorLocation = GL.GetUniformLocation(activeShader.Handle, "Color");
        GL.Uniform4(colorLocation, color);

        // Draw elements
        GL.DrawArrays(PrimitiveType.Lines, 0, 2);
    }
}

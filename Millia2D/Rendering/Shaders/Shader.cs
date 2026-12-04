using System.Reflection;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace Millia2D.Rendering.Shaders;

public class Shader : IDisposable
{
    public int Handle { get; private set; }

    // TODO: Add documentation here
    public Shader(string vertexPath, string fragmentPath)
    {
        int VertexShader,
            FragmentShader;

        string appPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        // Use Path.Join to use the correct \ or / for each distro.
        string vertPath = Path.Join(appPath, vertexPath);
        string fragPath = Path.Join(appPath, fragmentPath);

        string VertexShaderSource = File.ReadAllText(vertPath);
        string FragmentShaderSource = File.ReadAllText(fragPath);

        VertexShader = GL.CreateShader(ShaderType.VertexShader);
        GL.ShaderSource(VertexShader, VertexShaderSource);

        FragmentShader = GL.CreateShader(ShaderType.FragmentShader);
        GL.ShaderSource(FragmentShader, FragmentShaderSource);

        GL.CompileShader(VertexShader);

        GL.GetShader(VertexShader, ShaderParameter.CompileStatus, out int successVert);
        if (successVert == 0)
        {
            string infoLog = GL.GetShaderInfoLog(VertexShader);
            Console.WriteLine(infoLog);
        }

        GL.CompileShader(FragmentShader);

        GL.GetShader(FragmentShader, ShaderParameter.CompileStatus, out int successFrag);
        if (successFrag == 0)
        {
            string infoLog = GL.GetShaderInfoLog(FragmentShader);
            Console.WriteLine(infoLog);
        }

        Handle = GL.CreateProgram();

        GL.AttachShader(Handle, VertexShader);
        GL.AttachShader(Handle, FragmentShader);

        GL.LinkProgram(Handle);

        GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int successHandle);
        if (successHandle == 0)
        {
            string infoLog = GL.GetProgramInfoLog(Handle);
            Console.WriteLine(infoLog);
        }

        GL.DetachShader(Handle, VertexShader);
        GL.DetachShader(Handle, FragmentShader);
        GL.DeleteShader(FragmentShader);
        GL.DeleteShader(VertexShader);
    }

    private bool disposedValue = false;

    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            GL.DeleteProgram(Handle);

            disposedValue = true;
        }
    }

    ~Shader()
    {
        if (disposedValue == false)
        {
            Console.WriteLine("GPU Resource leak! Did you forget to call Dispose()?");
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public void Use()
    {
        GL.UseProgram(Handle);
    }

    public int GetAttribLocation(string attribName)
    {
        return GL.GetAttribLocation(Handle, attribName);
    }

    public int GetUniformLocation(string uniformName)
    {
        return GL.GetUniformLocation(Handle, uniformName);
    }

    internal void Set(string location, Matrix4 matrix)
    {
        Use();
        var x = GetUniformLocation(location);
        if (x == -1)
            return;

        GL.UniformMatrix4(x, false, ref matrix);
    }

    internal void Set(string location, int value)
    {
        Use();

        var loc = GetAttribLocation(location);
        if (loc == -1)
            return;

        GL.Uniform1(loc, value);
    }
}

using Millia2D.Resources;
using OpenTK.Graphics.OpenGL4;
using StbImageSharp;

namespace Millia2D.Rendering;

public class Texture
{
    public int Handle { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }

    public Texture(byte[] result, int imageWidth, int imageHeight)
    {
        Handle = GL.GenTexture();
        Use();

        LoadTextureData(result, imageWidth, imageHeight);
    }

    public Texture(string path)
    {
        if (ResourceStore.HasObject(path))
        {
            Handle = (ResourceStore.ResourceCache[path] as Texture).Handle;
            return;
        }

        Handle = GL.GenTexture();
        Use();

        StbImage.stbi_set_flip_vertically_on_load(1);

        ImageResult image = ImageResult.FromStream(
            File.OpenRead(path),
            ColorComponents.RedGreenBlueAlpha
        );

        LoadTextureData(image.Data, image.Width, image.Height);

        ResourceStore.ResourceCache.Add(path, this);
    }

    private void LoadTextureData(byte[] image, int width, int height)
    {
        // Have to set the minification filter to something. This is because
        // openTk assumes we are using mipmaps, and if we don't set anything, it errors
        // and it's all black.
        GL.TexParameter(
            TextureTarget.Texture2D,
            TextureParameterName.TextureMinFilter,
            (int)TextureMinFilter.Nearest
        );
        GL.TexParameter(
            TextureTarget.Texture2D,
            TextureParameterName.TextureMagFilter,
            (int)TextureMagFilter.Nearest
        );

        Width = width;
        Height = height;

        GL.TexImage2D(
            TextureTarget.Texture2D,
            0,
            PixelInternalFormat.Rgba,
            width,
            height,
            0,
            PixelFormat.Rgba,
            PixelType.UnsignedByte,
            image
        );
    }

    internal void Use()
    {
        GL.BindTexture(TextureTarget.Texture2D, Handle);
    }
}

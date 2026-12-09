using StbImageSharp;

namespace Millia2D.Rendering;

public class SpriteSheet
{
    public List<Texture> LoadedTextures { get; private set; } = new();

    public SpriteSheet(string path, int frameWidth, int frameHeight)
    {
        // all sprites
        ImageResult allSprites = ImageResult.FromStream(
            File.OpenRead(path),
            ColorComponents.RedGreenBlueAlpha
        );

        Log.Info($"Loading spritesheet with {allSprites.Data.Count()} total bytes");
        Log.Info($"Image width: {allSprites.Width} height: {allSprites.Height}");

        int numOfSpritesX = (int)(allSprites.Width / frameWidth);
        int numOfSpritesY = (int)(allSprites.Height / frameHeight);

        // Convert byte[] of multiple sprites into byte[] for each sprite

        // 1000000 for 25 planets, 2500x100
        // Total pixels     : 250000
        // Total bytes      : 1000000
        // Bytes per pixel  : 4 (assumedly RGBA)

        List<Pixel> pixels = new();
        for (int i = 0; i < allSprites.Data.Count(); i += 4)
        {
            int r = allSprites.Data[i];
            int g = allSprites.Data[i + 1];
            int b = allSprites.Data[i + 2];
            int a = allSprites.Data[i + 3];

            pixels.Add(new(r, g, b, a));
        }

        Pixel[,] pixelGrid = new Pixel[allSprites.Width, allSprites.Height];

        // Work out creating the pixel grid
        // Getting the pixel coordinate from sprite offset

        for (int i = 0; i < allSprites.Width * allSprites.Height; i++)
        {
            // Total for this will be 250000
            // Index for this can mean index of byte
            int xIndex = i % allSprites.Width;
            int yIndex = i / allSprites.Width;

            pixelGrid[xIndex, yIndex] = pixels[i];
        }

        List<byte[]> separateSprites = new();
        for (int yOffset = 0; yOffset < numOfSpritesY; yOffset++)
        {
            for (int xOffset = 0; xOffset < numOfSpritesX; xOffset++)
            {
                // This will be for each sprite here
                separateSprites.Add(
                    GenerateResultFromFrame(pixelGrid, xOffset, yOffset, frameWidth, frameHeight)
                );
            }
        }

        for (int i = 0; i < separateSprites.Count; i++)
        {
            byte[] result = separateSprites[i];
            Log.Info($"Adding new texture: {i}");
            LoadedTextures.Add(new Texture(result, frameWidth, frameHeight));
        }
    }

    private static byte[] GenerateResultFromFrame(
        Pixel[,] data,
        int offsetX, // sprite column
        int offsetY, // sprite row
        int frameWidth,
        int frameHeight
    )
    {
        int startX = offsetX * frameWidth;
        int startY = offsetY * frameHeight;

        List<byte> newData = new();
        for (int y = startY; y < startY + frameHeight; y++)
        {
            for (int x = startX; x < startX + frameWidth; x++)
            {
                Pixel pixel = data[x, y];

                newData.Add((byte)pixel.R);
                newData.Add((byte)pixel.G);
                newData.Add((byte)pixel.B);
                newData.Add((byte)pixel.A);
            }
        }

        return newData.ToArray();
    }
}

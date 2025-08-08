// Reemplaza "ruta_de_tu_imagen.jpg" con la ruta real de tu archivo JPG
using System.Diagnostics;

string baseDir = AppContext.BaseDirectory;                 // carpeta donde corre el exe
string imgDir = Path.Combine(baseDir, "assets", "images");
string logo = Path.Combine(imgDir, "avatar.png");

AbrirImagen(logo);


static void AbrirImagen(string ruta)
{
    if (!File.Exists(ruta))
    {
        Console.WriteLine("No existe: " + ruta);
        return;
    }

    try
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = ruta,
            UseShellExecute = true // clave: abre con la app asociada
        });
    }
    catch
    {
        // Fallback según SO
        if (OperatingSystem.IsWindows())
            Process.Start(new ProcessStartInfo("explorer", $"\"{ruta}\"") { CreateNoWindow = true });
        else if (OperatingSystem.IsLinux())
            Process.Start("xdg-open", $"\"{ruta}\"");   // requiere xdg-utils
        else if (OperatingSystem.IsMacOS())
            Process.Start("open", $"\"{ruta}\"");
        else
            throw;
    }
}


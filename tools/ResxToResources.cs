// Build helper: converts a .resx file to a binary .resources file without the Windows SDK.
using System;
using System.Collections;
using System.Resources;

static class ResxToResources
{
    static int Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.Error.WriteLine("usage: ResxToResources <in.resx> <out.resources>");
            return 2;
        }
        try
        {
            using (var reader = new ResXResourceReader(args[0]))
            using (var writer = new ResourceWriter(args[1]))
            {
                foreach (DictionaryEntry entry in reader)
                    writer.AddResource((string)entry.Key, entry.Value);
                writer.Generate();
            }
            return 0;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e.Message);
            return 1;
        }
    }
}

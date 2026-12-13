namespace Mergance.AI.Tools
{
    public class TextChunkTool
    {
        public List<string> CreateChunks(
        string text,
        int chunkSize = 500)
        {
            var chunks = new List<string>();

        if (string.IsNullOrWhiteSpace(text))
                return chunks;

            for (int i = 0; i < text.Length; i += chunkSize)
            {
                int length =
                    Math.Min(chunkSize, text.Length - i);

                string chunk =
                    text.Substring(i, length);

                chunks.Add(chunk);
            }

            return chunks;
        }
    }

}

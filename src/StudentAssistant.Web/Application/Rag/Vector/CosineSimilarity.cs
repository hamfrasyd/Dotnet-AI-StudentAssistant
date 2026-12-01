namespace StudentAssistant.Web.Application.Rag.Vector;

/// <summary>Visible mathematics from teaching: L2-normalization and dot product.</summary>
public static class CosineSimilarity
{
    /// <summary>Divide each component by the vector's length, so the norm becomes 1.</summary>
    /// <param name="vector">Embedding with a fixed numeric dimension.</param>
    /// <returns>A new vector with length 1.</returns>
    /// <exception cref="InvalidOperationException">The vector has zero or invalid length.</exception>
    public static double[] Normalize(double[] vector)
    {
        double sumOfSquares = 0;

        foreach (double component in vector)
        {
            sumOfSquares += component * component;
        }

        double norm = Math.Sqrt(sumOfSquares);
        bool hasValidNorm = double.IsFinite(norm) && norm > 0;

        if (hasValidNorm is false)
        {
            throw new InvalidOperationException("Embedding har ugyldig længde eller indeholder ugyldige tal.");
        }

        // Arrays anvendes her, fordi embeddings er numeriske vektorer med fast dimension.
        double[] normalizedEmbedding = new double[vector.Length];

        for (int index = 0; index < vector.Length; index++)
        {
            normalizedEmbedding[index] = vector[index] / norm;
        }

        return normalizedEmbedding;
    }

    /// <summary>Cosine(A,B) = A·B / (||A|| ||B||). For normalized vectors the denominator is 1.</summary>
    /// <param name="normalizedChunkEmbedding">Normalized chunk embedding.</param>
    /// <param name="normalizedQueryEmbedding">Normalized query embedding.</param>
    /// <returns>Cosine similarity between -1 and 1.</returns>
    /// <exception cref="InvalidOperationException">The vectors have different dimensions.</exception>
    public static double Calculate(double[] normalizedChunkEmbedding, double[] normalizedQueryEmbedding)
    {
        if (normalizedChunkEmbedding.Length != normalizedQueryEmbedding.Length)
        {
            throw new InvalidOperationException("Embeddings har forskellig dimension. Genindlæs knowledge base.");
        }

        double dotProduct = 0;

        for (int index = 0; index < normalizedChunkEmbedding.Length; index++)
        {
            dotProduct += normalizedChunkEmbedding[index] * normalizedQueryEmbedding[index];
        }

        // Afrundingsfejl kan give værdier lige uden for [-1,1].
        double similarity = Math.Clamp(dotProduct, -1.0, 1.0);

        return similarity;
    }
}

using photo_resizer.Helpers;
using photo_resizer.Models;

namespace photo_resizer.Services
{
    public class FaceGroupingService
    {
        private readonly List<FaceGroup> _groups = new();
        private readonly double _threshold;
        private int _groupCounter = 1;

        public FaceGroupingService(double threshold)
        {
            _threshold = threshold;
        }

        public string AssignGroup(float[] embedding)
        {
            FaceGroup? bestGroup = null;
            double bestScore = 0;

            foreach (var group in _groups)
            {
                foreach (var existingEmbedding in group.Embeddings)
                {
                    double score = SimilarityHelper.CosineSimilarity(existingEmbedding, embedding);

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestGroup = group;
                    }
                }
            }

            if (bestGroup is not null && bestScore >= _threshold)
            {
                bestGroup.Embeddings.Add(embedding);
                return bestGroup.GroupName;
            }

            var newGroup = new FaceGroup
            {
                GroupName = $"Persona_{_groupCounter:D3}"
            };

            newGroup.Embeddings.Add(embedding);
            _groups.Add(newGroup);
            _groupCounter++;

            return newGroup.GroupName;
        }

        public IReadOnlyList<FaceGroup> GetGroups() => _groups.AsReadOnly();

    }
}

public class Solution {
    public int MinimumTotal(IList<IList<int>> triangle) {
        int n = triangle.Count;
        for (int i = 1; i < n; i++) {
            for (int j = 0; j <= i; j++) {
                if (j == 0) {
                    triangle[i][j] += triangle[i-1][0];
                } else if (j == i) {
                    triangle[i][j] += triangle[i-1][i-1];
                } else {
                    triangle[i][j] += Math.Min(triangle[i-1][j], triangle[i-1][j-1]);
                }
            }
        }

        int best = triangle[n-1][0];
        for (int j = 1; j < n; j++) {
            best = Math.Min(best, triangle[n-1][j]);
        }
        return best;
    }
}

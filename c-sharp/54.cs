public class Solution {
    public IList<int> SpiralOrder(int[][] matrix) {
        int n = matrix.Length;
        int m = matrix[0].Length;
        int c = 0;
        int amt = n*m;
        int[] res = new int[amt];
        int loops = (n+1) / 2;
        for (int k = 0; k < loops; k++) {
			if (c == amt) {break;}
            bool stop = false;
            // right
            for (int i = k; i < m-k; i++) {
                res[c] = matrix[k][i];
                c++;
				if (c == amt) { stop = true; break; }
            }
			if (stop) {break;}
            // bottom
            for (int j = k+1; j < n-k; j++) {
                res[c] = matrix[j][m-1-k];
                c++;
                if (c == amt) { stop = true; break; }
            }
            if (stop) { break; }
            // left
            for (int i = m-k-2; i >= k; i--) {
                res[c] = matrix[n-1-k][i];
                c++;
                if (c == amt) { stop = true; break; }
            }
            if (stop) { break; }
            // up
            for (int j = n-2-k; j > k; j--) {
                res[c] = matrix[j][k];
                c++;
                if (c == amt) { stop = true; break; }
            }
        }

        return res;
    }
}

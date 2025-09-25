public class Solution {
    public void SetZeroes(int[][] matrix) {
        int n = matrix.Length; int m = matrix[0].Length;
        HashSet<int> rows = new HashSet<int>(); // rows to zero-out
        HashSet<int> columns = new HashSet<int>(); // columns to zero-out
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                if (matrix[i][j] == 0) {
                    rows.Add(i);
                    columns.Add(j);
                }
            }
        }

        foreach (int r in rows) {
            for (int j = 0; j < m; j++) {
                matrix[r][j] = 0;
            }
        }
        foreach (int c in columns) {
            for (int i = 0; i < n; i++) {
                matrix[i][c] = 0;
            }
        }

    }
}

public class Solution {
    public void SetZeroes(int[][] matrix) {
        int n = matrix.Length; int m = matrix[0].Length;
        bool zero_first_line = false;
        bool zero_first_column = false;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                if (matrix[i][j] == 0) {
                    if (i == 0) {
                        zero_first_line = true;
                    }
                    if (j == 0) {
                        zero_first_column = true;
                    }
                    matrix[i][0] = 0;
                    matrix[0][j] = 0;
                }
            }
        }

        for (int i = 1; i < n; i++) {
            if (matrix[i][0] == 0) {
                for (int j = 1; j < m; j++) {
                    matrix[i][j] = 0;
                }
            }
        }
        for (int j = 1; j < m; j++) {
            if (matrix[0][j] == 0) {
                for (int i = 1; i < n; i++) {
                    matrix[i][j] = 0;
                }
            }
        }

        if (zero_first_line) {
            for (int j = 0; j < m; j++) {
                matrix[0][j] = 0;
            }
        }
        if (zero_first_column) {
            for (int i = 0; i < n; i++) {
                matrix[i][0] = 0;
            }
        }

    }
}

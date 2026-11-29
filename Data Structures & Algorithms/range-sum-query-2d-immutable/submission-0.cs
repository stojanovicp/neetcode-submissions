public class NumMatrix {
    private int[,] prefixM;

    public NumMatrix(int[][] matrix) {
        prefixM = new int[matrix.Length+1,matrix[0].Length+1];

        for(int i = 1; i < prefixM.GetLength(0); i++)
        {
            for(int j = 1; j < prefixM.GetLength(1); j++)
            {
                prefixM[i,j] = prefixM[i-1,j] + prefixM[i,j-1] - prefixM[i-1,j-1] + matrix[i-1][j-1];
            }
        }        
    }
    
    public int SumRegion(int row1, int col1, int row2, int col2) {
        return prefixM[row2+1,col2+1] - prefixM[row1, col2+1] - prefixM[row2+1,col1] + prefixM[row1,col1]; 
    }
}

/**
 * Your NumMatrix object will be instantiated and called as such:
 * NumMatrix obj = new NumMatrix(matrix);
 * int param_1 = obj.SumRegion(row1,col1,row2,col2);
 */
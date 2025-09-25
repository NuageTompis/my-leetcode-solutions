public class Solution {
    public bool ParseBoolExpr(string expression) {
        int l = expression.Length;
        List<int> commas;
        switch (expression[0]) {
            case 't':
                return true;
            case 'f':
                return false;
            case '!':
                return !ParseBoolExpr(expression.Substring(2, l-3));
            case '&':
                commas = GetCommas(expression);
                Console.WriteLine("[{0}]", string.Join(", ", commas));
                for (int i = 0; i < commas.Count - 1; i++) {
                    bool value = ParseBoolExpr(expression.Substring(commas[i]+1, commas[i+1]-commas[i]-1));
                    if (!value) {
                        return false;
                    }
                }
                return true;
            case '|':
                commas = GetCommas(expression);
                for (int i = 0; i < commas.Count - 1; i++) {
                    bool value = ParseBoolExpr(expression.Substring(commas[i]+1, commas[i+1]-commas[i]-1));
                    if (value) {
                        return true;
                    }
                }
                return false;
                break;
            default:
                throw new ArgumentException("wrong input");
        }
    }

    // get the indices of the commas
    public List<int> GetCommas(string expression) {
        int l = expression.Length;
        List<int> commas = new List<int>() {1};
        int brackets = 0;
        for (int i = 2; i < l; i++) {
            if (expression[i] == ',' && brackets == 0) {
                commas.Add(i);
            } else if (expression[i] == '(') {
                brackets++;
            } else if (expression[i] == ')') {
                brackets--;
            }
        }
        commas.Add(l-1);
        return commas;
    }
}

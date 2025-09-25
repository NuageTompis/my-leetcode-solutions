public class Solution {
    public IList<string> FullJustify(string[] words, int maxWidth) {
        List<string> res = new List<string>();
        int ndx = 0;
        int lastNdx = ndx;
        while (ndx < words.Length) {
            lastNdx = ndx;
            int wordsLength = 0;
            int k = ndx;
            while (k < words.Length) {
                if (wordsLength + (k-ndx) + words[k].Length > maxWidth) {
                    break;
                }
                wordsLength += words[k].Length;
                k++;
            }
            if (k == ndx + 1) {
                res.Add(words[ndx] + new string(' ', maxWidth-words[ndx].Length));
            } else {
                int spaces = maxWidth - wordsLength;
                int slots = Math.Max(1,k-ndx-1);
                int remainder = spaces % slots;
                string line = "";
                for (int i = ndx; i < k-1; i++) {
                    line += words[i] + new string(' ', spaces / slots);
                    if (remainder > 0) {
                        line += ' ';
                        remainder--;
                    }
                }
                line += words[k-1];
                res.Add(line);
            }
            ndx = k;
        }

        // re-do last line
        res.RemoveAt(res.Count-1);
        int l = 0;
        string endLine = "";
        while (lastNdx < words.Length) {
            endLine += words[lastNdx];
            if (endLine.Length < maxWidth) {
                endLine += ' ';
            }
            lastNdx++;
        }
        endLine += new string(' ', maxWidth - endLine.Length);
        res.Add(endLine);
        return res;
    }
}

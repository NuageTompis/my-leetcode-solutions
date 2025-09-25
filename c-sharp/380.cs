public class RandomizedSet {

    Dictionary<int, int> elementsPos;
    List<int> elements;
    Random random;

    public RandomizedSet() {
        elementsPos = new Dictionary<int, int>();
        elements = new List<int>();
        random = new Random();
    }
    
    public bool Insert(int val) {
        if (elementsPos.ContainsKey(val)) {
            return false;
        } else {
            int ndx = elements.Count;
            elements.Add(val);
            elementsPos.Add(val, ndx);
            return true;
        }
    }
    
    public bool Remove(int val) {
        if (elementsPos.TryGetValue(val, out int ndx)) {
            int last_ndx = elements.Count-1;
            int last_el = elements[last_ndx];
            elements[ndx] = last_el;

            elements.RemoveAt(last_ndx);
            elementsPos[last_el] = ndx;
            elementsPos.Remove(val);

            return true;
        } else {
            return false;
        }
    }
    
    public int GetRandom() {
        int ndx = random.Next(elements.Count);
        return elements[ndx];   
    }
}

/**
 * Your RandomizedSet object will be instantiated and called as such:
 * RandomizedSet obj = new RandomizedSet();
 * bool param_1 = obj.Insert(val);
 * bool param_2 = obj.Remove(val);
 * int param_3 = obj.GetRandom();
 */

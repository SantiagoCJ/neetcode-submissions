public class DynamicArray {
    
    private int[] values;
    private int currentCapacity = 0;
    private int currentSize = 0;

    public DynamicArray(int capacity) {
        if (capacity > 0) 
        {
            this.values = new int[capacity];
            this.currentCapacity = capacity;
        }
    }

    public int Get(int i) {
        if (this.values.Length > i && i >= 0)
        {
            return this.values[i];
        }

        return Int32.MaxValue;
    }

    public void Set(int i, int n) {
        if (this.values.Length > i && i >= 0)
        {
            this.values[i] = n;
            var pos = i + 1;
            if (pos > this.currentSize) 
            {
                this.currentSize = pos;
            }
        }
    }

    public void PushBack(int n) {
        if (this.currentSize == this.currentCapacity)
        {
            this.Resize();
        }
        
        this.values[this.currentSize] = n;
        this.currentSize++;
    }

    public int PopBack() {
        var lastPosition = this.currentSize;
        this.currentSize--;
        return this.values[this.currentSize];
    }

    private void Resize() {
        if(this.currentCapacity > 0) {
            var currentArray = this.values;
            this.currentCapacity *= 2;
            this.values = new int[this.currentCapacity];
            Array.Copy(currentArray, this.values, currentArray.Length);
        }
    }

    public int GetSize() {
        return this.currentSize;
    }

    public int GetCapacity() {
        return this.currentCapacity;
    }
}

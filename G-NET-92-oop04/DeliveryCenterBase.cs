namespace G_NET_92_oop04
{
    #region DeliveryCenterBase Indexer & Storage
    public class DeliveryCenterBase
    {
        private readonly Shipment?[] _shipments;
        private int _count;

        public DeliveryCenterBase(int capacity = 50)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero.");

            _shipments = new Shipment?[capacity];
            _count = 0;
        }

        public int Count => _count;

        public void Add(Shipment shipment)
        {
            if (shipment == null)
                throw new ArgumentNullException(nameof(shipment), "Shipment cannot be null.");

            if (_count >= _shipments.Length)
                throw new InvalidOperationException("Delivery center storage is full.");

            _shipments[_count] = shipment;
            _count++;
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    return null;
                return _shipments[index];
            }
            set
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException("Shipment index is out of range.");
                if (value == null)
                    throw new ArgumentNullException(nameof(value), "Shipment cannot be null.");
                _shipments[index] = value;
            }
        }
    }
    #endregion
}
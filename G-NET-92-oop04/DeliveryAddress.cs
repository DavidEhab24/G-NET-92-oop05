namespace G_NET_92_oop04
{
    #region DeliveryAddress Class
    public class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }

        public DeliveryAddress(string city = "Cairo", string street = "Main Street")
        {
            City = city;
            Street = street;
        }

        public DeliveryAddress Clone()
        {
            return new DeliveryAddress(City, Street);
        }

        public override string ToString() => City;
    }
    #endregion
}
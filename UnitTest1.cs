namespace PracticoDosTest
{
    [TestFixture]
    public class Tests
    {
        private ProductManager manager;

        [SetUp]
        public void Setup()
        {
            // Se ejecuta antes de cada test
            manager = new ProductManager();
        }

        [Test]
        public void CrearProducto_Valido_DeberiaTenerPropiedadesCorrectas()
        {
            var product = new Product(1, "Televisor", 50000, "Electrónica");

            Assert.That(product.Id, Is.EqualTo(1));
            Assert.That(product.Name, Is.EqualTo("Televisor"));
            Assert.That(product.Price, Is.EqualTo(50000));
            Assert.That(product.Category, Is.EqualTo("Electrónica"));
        }

        [Test]
        public void AddProduct_DeberiaAgregarProductoALaLista()
        {
            var product = new Product(2, "Pan", 100, "Alimentos");

            manager.AddProduct(product);
            var products = manager.GetAllProducts();

            Assert.That(products, Has.Count.EqualTo(1));
            Assert.That(products[0].Name, Is.EqualTo("Pan"));
        }

        [Test]
        public void FindProductByName_DeberiaEncontrarProductoCorrecto()
        {
            manager.AddProduct(new Product(1, "Televisor", 50000, "Electrónica"));
            manager.AddProduct(new Product(2, "Pan", 100, "Alimentos"));

            var result = manager.FindProductByName("Pan");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(2));
        }

        [Test]
        public void CalculateTotalPrice_Electronica_DeberiaSumar10PorCiento()
        {
            var product = new Product(1, "Televisor", 1000, "Electrónica");

            double total = manager.CalculateTotalPrice(product);

            Assert.That(total, Is.EqualTo(1100));
        }

        [Test]
        public void CalculateTotalPrice_Alimentos_DeberiaSumar5PorCiento()
        {
            var product = new Product(2, "Pan", 100, "Alimentos");

            double total = manager.CalculateTotalPrice(product);

            Assert.That(total, Is.EqualTo(105));
        }
    }
}
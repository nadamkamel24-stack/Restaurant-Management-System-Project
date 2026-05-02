using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
namespace Resturent
{
    public partial class Form1 : Form
    {
        Order currentOrder;
        void LoadMenu()
        {
            List<Menu> menuList = new List<Menu>();

            menuList.Add(new Menu("Chicken Burger", 90m));
            menuList.Add(new Menu("Beef Burger", 100m));
            menuList.Add(new Menu("Pepperoni Pizza", 130m));
            menuList.Add(new Menu("Chicken Pizza", 120m));
            menuList.Add(new Menu("Beef Pizza", 140m));
            menuList.Add(new Menu("Beef Sandwich", 80m));
            menuList.Add(new Menu("Chicken Sandwich", 75m));
            menuList.Add(new Menu("Steak with Rice", 180m));
            menuList.Add(new Menu("Shawarma", 70m));
            menuList.Add(new Menu("French Fries", 45m));

            listBox1.Items.Clear();

            foreach (var item in menuList)
            {
                listBox1.Items.Add(item);
            }
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            if (currentOrder.Items.Count == 0) { MessageBox.Show("Your cart is empty!"); return; }

            string receipt = $"Customer: {currentOrder.Customer.Name}\n";
            receipt += $"Phone: {currentOrder.Customer.Phone}\n";
            receipt += "----------------------------------\n";

            foreach (var item in currentOrder.Items)
            {
                receipt += $"{item.Item.Name} (x{item.Quantity}) = {item.GetTotalPrice()} EGP\n";
            }

            receipt += "----------------------------------\n";
            receipt += $"GRAND TOTAL: {currentOrder.GetTotal()} EGP";
            MessageBox.Show(receipt, "Order Finalized");
            Application.Exit();
        }


        public Form1(Customer cust)
        {
            InitializeComponent();

            currentOrder = new Order(1, cust);

            LoadMenu();



        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                Menu selected = (Menu)listBox1.SelectedItem;
                OrderItem item = new OrderItem(selected, (int)numericUpDown1.Value);

                // هنا الربط الحقيقي  Order object بنضيف العنصر للـ
                currentOrder.AddItem(item);

                //  UI باستخدام ميثود GetTotal اللي في كلاس Orderبنحدث الـ 
                label1.Text = "Total: " + currentOrder.GetTotal() + " EGP";

                listBox1.Items.Add(item); // عرض في قائمة المشتريات
            }
        }



        private void button2_Click(object sender, EventArgs e)
        {
            // التأكد من وجود أصناف في الطلب قبل الإنهاء
            if (currentOrder.Items.Count == 0)
            {
                MessageBox.Show("Please add items to your order first!");
                return;
            }

            // 1. تجميع بيانات العميل من كائن currentOrder
            string receipt = $"--- Final Receipt ---\n";
            receipt += $"Customer: {currentOrder.Customer.Name}\n";
            receipt += $"Phone: {currentOrder.Customer.Phone}\n";
            receipt += "----------------------------------\n";

            // 2. تجميع الوجبات المختارة
            foreach (var item in currentOrder.Items)
            {
                receipt += $"{item.Item.Name} (x{item.Quantity}) = {item.GetTotalPrice()} EGP\n";
            }

            // 3. الإجمالي النهائي
            receipt += "----------------------------------\n";
            receipt += $"GRAND TOTAL: {currentOrder.GetTotal()} EGP\n";
            receipt += "Thank you for visiting us!";

            // إظهار الفاتورة في رسالة واحدة
            MessageBox.Show(receipt, "Order Completed ✅");

            // إغلاق البرنامج
            Application.Exit();


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }

    public class Menu 
        {
            public string Name { get; set; }
            public decimal Price { get; set; }

            public Menu(string name, decimal price)
            {
                Name = name;
                Price = price;
            }

            public override string ToString()
            {
                return Name + " - " + Price + " EGP";
            }
        }

        // 2. كلاس العميل (Customer)
        public class Customer
        {
            public string Name { get; set; }
            public string Phone { get; set; }

            public Customer(string name, string phone)
            {
                Name = name;
                Phone = phone;
            }

            public override string ToString()
            {
                return Name + " - " + Phone;
            }
        }

        // 3. كلاس عنصر الطلب (OrderItem)
        public class OrderItem
        {
            public Menu Item { get; set; } // ربط مع كلاس Menu
            public int Quantity { get; set; }
            public OrderItem(Menu item, int quantity)
            {
                Item = item;
                Quantity = quantity;
            }
            public decimal GetTotalPrice()
            {
                return Item.Price * Quantity;
            }
            public override string ToString()
            {
                return Item.Name + " x " + Quantity + " = " + GetTotalPrice();
            }
        }

        // 4. كلاس الحسابات (Calculate)
        public static class Calculate
        {
            public static decimal ComputeTotal(List<OrderItem> items)
            {
                if (items == null || items.Count == 0)
                    return 0;
                decimal total = 0;
                foreach (var item in items)
                {
                    if (item != null)
                        total += item.GetTotalPrice();
                }
                return total;
            }
        }

        // 5. كلاسات الدفع (Payment System)
        public class Transaction
        {
            public decimal Amount { get; set; }
            public DateTime Date { get; set; }
            public Transaction(decimal amount)
            {
                Amount = amount;
                Date = DateTime.Now;
            }
            public virtual string GetInfo()
            {
                return "Amount:" + Amount + " | Date: " + Date;
            }
        }

        public enum PaymentStatus { pending, paid, failed }

        public class Payment : Transaction
        {
            public PaymentStatus Status { get; set; }
            public Payment(decimal amount) : base(amount)
            {
                Status = PaymentStatus.pending;
            }
            public virtual void ProcessPayment()
            {
                if (Amount > 0) Status = PaymentStatus.paid;
                else Status = PaymentStatus.failed;
            }
            public override string GetInfo()
            {
                return base.GetInfo() + " | Status: " + Status;
            }
        }

        public class CashPayment : Payment
        {
            public CashPayment(decimal amount) : base(amount) { }
            public override void ProcessPayment() { Status = PaymentStatus.paid; }
            public override string GetInfo() { return base.GetInfo() + " | Method: Cash "; }
        }

        public class CardPayment : Payment
        {
            public string CardNumber { get; set; }
            public CardPayment(decimal amount, string cardNumber) : base(amount) { CardNumber = cardNumber; }
            public override void ProcessPayment()
            {
                if (!string.IsNullOrEmpty(CardNumber)) Status = PaymentStatus.paid;
                else Status = PaymentStatus.failed;
            }
            public override string GetInfo() { return base.GetInfo() + " | Card: " + CardNumber; }
        }

        // 6. كلاس الطلب (Order)
        public class Order
        {
            private int _orderId;
            private Customer _customer;
            private List<OrderItem> _items;
            private Payment _payment;

            public int OrderId { get { return _orderId; } private set { _orderId = value; } }
            public Customer Customer { get { return _customer; } }
            public List<OrderItem> Items { get { return _items; } }

            public Order(int orderId, Customer customer)
            {
                _orderId = orderId;
                _customer = customer;
                _items = new List<OrderItem>();
            }

            public void AddItem(OrderItem item) { _items.Add(item); }
            public decimal GetTotal() { return Calculate.ComputeTotal(_items); }
        }

        // 7. شاشة تسجيل العميل (Form3)
        public partial class Form3 : Form
        {
            TextBox textBoxName = new TextBox();
            TextBox textBoxPhone = new TextBox();
            Button btnAddCustomer = new Button();
            ListBox listBoxCustomers = new ListBox();

            public Form3()
            {
                this.Text = "Customer System";
                this.Size = new Size(400, 450);
                // إعدادات الـ UI (نفس كودك بالظبط)
                textBoxName.SetBounds(20, 20, 250, 30);
                textBoxPhone.SetBounds(20, 60, 250, 30);
                btnAddCustomer.SetBounds(20, 100, 120, 35);
                btnAddCustomer.Text = "Add Customer";
                listBoxCustomers.SetBounds(20, 150, 340, 200);

                btnAddCustomer.Click += (s, e) => {
                    Customer c = new Customer(textBoxName.Text, textBoxPhone.Text);
                    Form4 menuForm = new Form4(c); // الربط وفتح المنيو
                    menuForm.Show();
                    this.Hide();
                };

                this.Controls.AddRange(new Control[] { textBoxName, textBoxPhone, btnAddCustomer, listBoxCustomers });
            }
        }

        // 8. شاشة المنيو (Form4)
        public partial class Form4 : Form
        {
            Order currentOrder;
            ListBox listBoxMenu = new ListBox();

            public Form4(Customer customer)
            {
                currentOrder = new Order(1, customer);
                this.Text = "Menu for " + customer.Name;
                this.Size = new Size(400, 400);
                listBoxMenu.Dock = DockStyle.Top;
                listBoxMenu.Height = 200;
                this.Controls.Add(listBoxMenu);
                
            }
        }
    }


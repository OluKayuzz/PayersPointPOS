using PayersPointPOS.BusinessLogic;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PayersPointPOS
{
    public partial class frmCashRegister : Form
    {
        private const int WM_SYSCOMMAND = 0x0112;
        private const int SC_MONITORPOWER = 0xF170;

        [DllImport("user32.dll")]
        static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        internal struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        public static int secCnt = 0;
        public static bool timeCnt = false;

        public frmCashRegister()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyPress += new KeyPressEventHandler(FrmCashRegister_KeyPress);
            this.KeyDown += new KeyEventHandler(FrmCashRegister_KeyDown);
            this.KeyUp += new KeyEventHandler(FrmCashRegister_KeyUp);
            this.MouseMove += new MouseEventHandler(FrmCashRegister_MouseMove);
            this.MouseDown += new MouseEventHandler(FrmCashRegister_MouseDown);
            this.MouseHover += new System.EventHandler(FrmCashRegister_MouseHover);

            this.timeCashRegister.Enabled = true;
            this.timeCashRegister.Interval = 1000;
            this.timeCashRegister.Start();
            this.timeCashRegister.Tick += new EventHandler(TimeCashRegister_Tick);

            lblProductName.Text = Utilities.ProductName;
            lblProductDef.Text = Utilities.ProductDef;

            lblClientName.Text = Utilities.ClientName;
            lblClientAddress.Text = Utilities.ClientAddress;

        }

        private void TimeCashRegister_Tick(object sender, System.EventArgs e)
        {

            LASTINPUTINFO lastInput = new LASTINPUTINFO();
            lastInput.cbSize = (uint)Marshal.SizeOf(lastInput);
            lastInput.dwTime = 0;

            if (GetLastInputInfo(ref lastInput))
            {
                uint idleTime = (uint)Environment.TickCount - lastInput.dwTime;
                if (idleTime > 120000) // 2 minutes
                {
                    SendMessage(this.Handle, WM_SYSCOMMAND, (IntPtr)SC_MONITORPOWER, (IntPtr)2);
                }

                //Set time of 5mins inactivity to lock App and request user for re-activation  
                if (idleTime > 300000)
                    secCnt = 0;
            }

            secCnt++;
            Utilities.activityCnt++;
            if (secCnt == 1)
            {
                timeCashRegister.Stop();
                Opacity = 0.05;
                frmLogin FrmLogin = new frmLogin(this);
                FrmLogin.ShowDialog();
                if (FrmLogin.Success)
                {
                    //Call funcrion to implement users privileges
                    timeCnt = true;
                    Utilities.activityCnt = 0;
                    Opacity = 1;
                    timeCashRegister.Start();
                }
                else
                {
                    //Alart the admin of unauthorized access attempt and lock system
                }
            }
            if (timeCnt)
                lblCurrentDateTime.Text = System.DateTime.Today.ToLongDateString() + ". " + System.DateTime.Now.ToLongTimeString();

        }

        private void gbtnShutDown_Click(object sender, System.EventArgs e)
        {
            Application.Exit();
        }

        private void GbtnSupplies_Click(object sender, System.EventArgs e)
        {
            frmSupplies FrmSupplies = new frmSupplies(this);
            FrmSupplies.ShowDialog();
        }

        private void GbtnDepartments_Click(object sender, System.EventArgs e)
        {
            frmDepartment FrmDepartment = new frmDepartment(this);
            FrmDepartment.ShowDialog();
        }

        private void GbtnManufacturer_Click(object sender, System.EventArgs e)
        {
            frmManufacturers FrmManufacturers = new frmManufacturers(this);
            FrmManufacturers.ShowDialog();
        }

        private void GbtnProducts_Click(object sender, System.EventArgs e)
        {
            frmProducts FrmProducts = new frmProducts(this);
            FrmProducts.ShowDialog();
        }

        private void GbtnMerchants_Click(object sender, System.EventArgs e)
        {
            frmMerchants FrmMerchants = new frmMerchants(this);
            FrmMerchants.ShowDialog();
        }

        private void GbtnTax_Click(object sender, System.EventArgs e)
        {
            frmTax FrmTax = new frmTax(this);
            FrmTax.ShowDialog();
        }

        private void GbtnDiscount_Click(object sender, System.EventArgs e)
        {
            frmDiscount FrmDiscount = new frmDiscount(this);
            FrmDiscount.ShowDialog();
        }

        private void ResetTimer()
        {
            timeCashRegister.Stop();
            timeCashRegister.Start();
        }

        private void FrmCashRegister_KeyPress(object sender, KeyPressEventArgs e)
        {
            Utilities.activityCnt = 0;
            ResetTimer();
        }

        private void FrmCashRegister_MouseMove(object sender, MouseEventArgs e)
        {
            Utilities.activityCnt = 0;
            ResetTimer();
        }

        private void FrmCashRegister_KeyDown(object sender, KeyEventArgs e)
        {
            Utilities.activityCnt = 0;
            ResetTimer();
        }

        private void FrmCashRegister_KeyUp(object sender, KeyEventArgs e)
        {
            Utilities.activityCnt = 0;
            ResetTimer();
        }

        private void FrmCashRegister_MouseHover(object sender, System.EventArgs e)
        {
            Utilities.activityCnt = 0;
            ResetTimer();
        }

        private void FrmCashRegister_MouseDown(object sender, MouseEventArgs e)
        {
            Utilities.activityCnt = 0;
            ResetTimer();
        }

        private void GbtnUsers_Click(object sender, EventArgs e)
        {
            frmUsers FrmUsers = new frmUsers(this);
            FrmUsers.ShowDialog();
        }

        private void GbtnPrivileges_Click(object sender, EventArgs e)
        {
            frmPrivileges FrmPrivileges = new frmPrivileges(this);
            FrmPrivileges.ShowDialog();
        }
        /*


These codes listen for the KeyPress and MouseMove events of a form. 
When the user presses a key or moves the mouse over the form, 
the code inside the respective event handler will execute. 
The code also starts a timer that checks for idle time every second. 
If the user is idle for more than 30 seconds, the code will turn off the monitor12.

You can modify the timer1_Tick method to perform any other action you want when the user is idle.


public partial class Form1 : Form
{
private const int WM_SYSCOMMAND = 0x0112;
private const int SC_MONITORPOWER = 0xF170;

[DllImport("user32.dll")]
static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

[DllImport("user32.dll")]
static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

internal struct LASTINPUTINFO
{
public uint cbSize;
public uint dwTime;
}

public Form1()
{
InitializeComponent();
this.KeyPreview = true;
this.KeyPress += new KeyPressEventHandler(Form1_KeyPress);
this.MouseMove += new MouseEventHandler(Form1_MouseMove);
this.timer1.Interval = 1000;
this.timer1.Tick += new EventHandler(timer1_Tick);
this.timer1.Start();
}

private void Form1_KeyPress(object sender, KeyPressEventArgs e)
{
// handle key press event
ResetTimer();
}

private void Form1_MouseMove(object sender, MouseEventArgs e)
{
// handle mouse move event
ResetTimer();
}

private void timer1_Tick(object sender, EventArgs e)
{
LASTINPUTINFO lastInput = new LASTINPUTINFO();
lastInput.cbSize = (uint)Marshal.SizeOf(lastInput);
lastInput.dwTime = 0;

if (GetLastInputInfo(ref lastInput))
{
uint idleTime = (uint)Environment.TickCount - lastInput.dwTime;
if (idleTime > 30000) // 30 seconds
{
SendMessage(this.Handle, WM_SYSCOMMAND, (IntPtr)SC_MONITORPOWER, (IntPtr)2);
}
}
}

private void ResetTimer()
{
timer1.Stop();
timer1.Start();
}
}
*/
    }
}

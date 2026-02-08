namespace lab4CP26_omelenko;

public partial class CustomForm : Form
{
    private bool _Moving = false;
    private Point _Offset;
    public CustomForm()
    {
        InitializeComponent();
    }

    private void CustomForm_MouseDown(object sender, MouseEventArgs e)
    {
        _Moving = true;
        _Offset = new Point(e.X, e.Y);
    }

    private void CustomForm_MouseMove(object sender, MouseEventArgs e)
    {
        if (_Moving)
        {
            Point newlocation = this.Location;
            newlocation.X += e.X - _Offset.X;
            newlocation.Y += e.Y - _Offset.Y;
            this.Location = newlocation;
        }
    }
    private void CustomForm_MouseUp(object sender, MouseEventArgs e)
    {
        if (_Moving)
        {
            _Moving = false;
        }
    }
    private void CloseButton_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}

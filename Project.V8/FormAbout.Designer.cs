namespace Tyuiu.SadykovSV.Sprint7.Project.V8;
partial class FormAbout_SSV
{
    private TextBox textBoxInformation_SSV = null!;
    private Button buttonClose_SSV = null!;
    private void InitializeComponent()
    {
        SuspendLayout();
        Name = "FormAbout_SSV"; Text = "О программе";
        Font = new Font("Segoe UI", 10); AutoScaleMode = AutoScaleMode.Dpi;
        StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(660,490);
        MinimumSize = new Size(480,350); ShowInTaskbar = false; MaximizeBox = false; MinimizeBox = false;
        var panelContent_SSV = new Panel { Name = "panelContent_SSV", Dock = DockStyle.Fill, Padding = new Padding(14) };
        textBoxInformation_SSV = new TextBox { Name = "textBoxInformation_SSV", Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, BackColor = Color.White, WordWrap = true };
        var panelButtons_SSV = new FlowLayoutPanel { Name = "panelButtons_SSV", Dock = DockStyle.Bottom, AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0,8,0,0) };
        buttonClose_SSV = new Button { Name = "buttonClose_SSV", Text = "Закрыть", AutoSize = true, Cursor = Cursors.Hand, DialogResult = DialogResult.Cancel };
        buttonClose_SSV.Click += buttonClose_SSV_Click;
        panelButtons_SSV.Controls.Add(buttonClose_SSV); panelContent_SSV.Controls.Add(textBoxInformation_SSV); panelContent_SSV.Controls.Add(panelButtons_SSV);
        Controls.Add(panelContent_SSV); CancelButton = buttonClose_SSV;
        ResumeLayout(true);
    }
}

using Model;
using BussinesLogic;
using System.ComponentModel;

namespace View_WinForms
{
    public partial class VersionInput : UserControl
    {
        private EntityVersion _version;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public EntityVersion Version 
        { 
            get => _version; 
            set
            {
                _version = value;
                VersionAInput.Value = _version.A;
                VersionBInput.Value = _version.B;
                VersionCInput.Value = _version.C;
                VersionTypeInput.SelectedIndex = (int)_version.Type;
            }  
        }
        public VersionInput()
        {
            InitializeComponent();
            VersionTypeInput.SelectedIndex = 0;
        }
        public void UpdateChanges()
        {
            _version.A = (int)VersionAInput.Value;
            _version.B = (int)VersionBInput.Value;
            _version.C = (int)VersionCInput.Value;
            _version.Type = (TypeVersion)VersionTypeInput.SelectedIndex;
        }

        private void VersionTypeInput_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (VersionTypeInput.SelectedIndex == -1)
            {
                MessageBox.Show(null, $"Incorrect mod version type \"{VersionTypeInput.Text}\"!", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _version.Type = (TypeVersion)VersionTypeInput.SelectedIndex;
        }

        private void VersionAInput_ValueChanged(object sender, EventArgs e)
        {
            _version.A = (int)VersionAInput.Value;
        }

        private void VersionBInput_ValueChanged(object sender, EventArgs e)
        {
            _version.B = (int)VersionAInput.Value;
        }

        private void VersionCInput_ValueChanged(object sender, EventArgs e)
        {
            _version.C = (int)VersionAInput.Value;
        }
    }
}

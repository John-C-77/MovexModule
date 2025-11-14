using Eplan.EplApi.DataModel.MasterData;
using EplanOfflineControl;
using McnsSchemGenEngine.Controls;
using McnsSchemGenEngine.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using McnsSchemGenTest.DataControl;
using DevExpress.Internal.WinApi.Windows.UI.Notifications;
using DevExpress.XtraEditors;

namespace McnsSchemGenTest
{
    public partial class Form1 : Form
    {
        private EplanOfflineStarter eplanOffline = new EplanOfflineStarter();
        private McnsControl mcnsControl; //= new McnsControl();

        private DataTableSet dSet = new DataTableSet();


        public Form1()
        {
            InitializeComponent();

            mcnsControl = new McnsControl();

        }

        private void btnEplanOfflineStanby_Click(object sender, EventArgs e)
        {
            this.StartEplanAplication();

        }

        private void StartEplanAplication()
        {
            if (this.eplanOffline.IsEplanAlreadyInitialized == false)
            {
                IEnumerable<IEplanInstalledInfo> eplanVersions = this.eplanOffline.GetInstalledEplanVersions("2023");

                this.eplanOffline.SetInitEplanApiOfflineBinPath((eplanVersions.ToArray()[0].EplanPath));

                this.eplanOffline.InitEplanApplicationOffline();
            }

            if (this.eplanOffline.IsEplanAlreadyInitialized == false)
            {
                MessageBox.Show("err", "err");

                this.lbEplanOfflineStatus.Text = "EPLAN 연동 오류";

            }
            else
            {
                this.lbEplanOfflineStatus.Text = "EPLAN 라이선스 정상 확인";
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.eplanOffline.IsEplanAlreadyInitialized == true)
            {
                this.eplanOffline.ExitEplanApplicationOffline();
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            this.StartEplanGeneration();



        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.tbxBasicProject.Text = @"D:\01.Project\현대무벡스\test\BasicProject\HMX_BasicProject_R0_V15.0_20241202204115.zw9";

            this.tbxTargetDirectory.Text = @"D:\01.Project\현대무벡스\test\generatedProject";

            this.tbxTargetProjectName.Text = "testMCNS";

            this.tbxMacroRootPath.Text = @"\\192.168.10.12\1_Solution_bu\1_고객사_프로젝트\00_현대무벡스\###자동화테스트";
            //this.tbxMacroRootPath.Text = @"G:\공유 드라이브\1_Solution_bu\1_고객사_프로젝트\00_현대무벡스\###자동화테스트";


            this.InitComboBox();

            this.InitControlTable();
        }

        private void InitControlTable()
        {
            this.dgvControllerCards.DataSource = this.dSet.ControllerCardTable;
            this.dgvControllerIos.DataSource = this.dSet.ControllerIoTable;

            this.dgvBrakeTable.DataSource = this.dSet.BrakeTalbe;

            this.dgvPartsTablle.DataSource = this.dSet.PartsTable;

        }



        private void InitComboBox()
        {
            this.cbxInstallPlace.DataSource = Enum.GetValues(typeof(InstallSiteType));
            this.cbxPowerDpType.DataSource = Enum.GetValues(typeof(PowerDpType));
            this.cbxController.DataSource = Enum.GetValues(typeof(ControllerType));

            this.cbxInverterMaker.DataSource = Enum.GetValues(typeof(InverterMakerType));
            this.cbxInverterType.DataSource = Enum.GetValues(typeof(InverterType));
            this.cbxInverterRegen.DataSource = Enum.GetValues(typeof(InverterRegenType));

            this.cbxMotorFunction.DataSource = Enum.GetValues(typeof(FunctionType));

            this.cbxForkType.DataSource = Enum.GetValues(typeof(ForkType));
            this.cbxTravelType.DataSource = Enum.GetValues(typeof(TravelType));

            this.cbxMotorCable.DataSource = Enum.GetValues(typeof(MotorCableType));

            this.cbxEncoderType.DataSource = Enum.GetValues(typeof(EncoderType));

            this.cbxSensorOutputType.DataSource = Enum.GetValues(typeof(SensorOutputType));

            this.cbxVoltageType.DataSource = Enum.GetValues(typeof(ControlVoltageType));

            // for window macro

            this.cbxFluorenscentLamp.DataSource = Enum.GetValues(typeof(FluorescentType));

            this.cbxTowerlampType.DataSource = Enum.GetValues(typeof(TowerLampType));


            // ctr

            this.tbxHmiModel.Text = "PROFACE";
            this.tbxHubModel.Text = "PHOENIX";


            // barke

            this.cbxBrakeOption.DataSource = Enum.GetValues(typeof(BrakeOptionType));


            // for CB, SMPS, cable

            this.cbxCBMaker.DataSource = Enum.GetValues(typeof(CBMakerType));

            this.cbxSMPSMaker.DataSource = Enum.GetValues(typeof(SMPSMakerType));

            this.cbxCableMaker.DataSource = Enum.GetValues(typeof(CableMakerType));
        }

        private void StartEplanGeneration()
        {
            this.dgvControllerIos.EndEdit();
            this.dgvControllerCards.EndEdit();

            this.dgvBrakeTable.EndEdit();


            this.tbxOutputLog.Text = string.Empty;

            if (this.eplanOffline.IsEplanAlreadyInitialized == false)
            {
                MessageBox.Show("이플랜 연동 안됨", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (File.Exists(this.tbxBasicProject.Text) == false)
            {
                MessageBox.Show("기본 프로젝트가 존재하지않음", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Directory.Exists(this.tbxTargetDirectory.Text) == false)
            {
                MessageBox.Show("출력 디렉토리가 존재하지 않음", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (this.tbxTargetProjectName.Text.Trim() == string.Empty)
            {
                MessageBox.Show("프로젝트이름이 존재하지않음", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string outputFullPath = Path.Combine(this.tbxTargetDirectory.Text,
                Path.GetFileNameWithoutExtension(this.tbxTargetProjectName.Text) + DateTime.Now.ToString("yyyyMMddHHmmss") + ".elk");


            this.mcnsControl = new McnsControl();


            //this.mcnsControl.SetMacroRootDirectory(@"D:\01.Project\현대무벡스\test\Macros");            //this.mcnsControl.SetMacroRootDirectory(@"D:\01.Project\현대무벡스\test\Macros");
            this.mcnsControl.SetMacroRootDirectory(this.tbxMacroRootPath.Text);

            ResponseModel result = this.mcnsControl.CreateAndOpenProject(outputFullPath, this.tbxBasicProject.Text.Trim());





            if (result.Success == true)
            {
                //result = this.mcnsControl.InsertACPowerEmpMacro(InstallSiteType.DOMESTIC, PowerDpType.GENERAL, InverterRegenType.GENERAL);
                result = this.mcnsControl.InsertACPowerEmpMacro((InstallSiteType)this.cbxInstallPlace.SelectedItem, (PowerDpType)this.cbxPowerDpType.SelectedItem, (InverterRegenType)this.cbxInverterRegen.SelectedItem, (InverterMakerType)this.cbxInverterMaker.SelectedItem, (InverterType)this.cbxInverterType.SelectedItem, (ControlVoltageType)this.cbxVoltageType.SelectedItem,
                    (BrakeOptionType)this.cbxBrakeOption.SelectedItem, (int)this.tbxBrakeQty.Value);
            }

            if (result.Success == true)
            {
                result = this.mcnsControl.InsertDCPowerEmpMacro((InstallSiteType)this.cbxInstallPlace.SelectedItem, (PowerDpType)this.cbxPowerDpType.SelectedItem, (InverterMakerType)this.cbxInverterMaker.SelectedItem, (InverterType)this.cbxInverterType.SelectedItem, (ControllerType)this.cbxController.SelectedItem);
            }

            // INVERTER

            if (result.Success == true)
            {
                result = this.mcnsControl.InsertInverterPublicEmpMacro((InstallSiteType)this.cbxInstallPlace.SelectedItem, (InverterMakerType)this.cbxInverterMaker.SelectedItem,
                    (InverterType)this.cbxInverterType.SelectedItem, (InverterRegenType)this.cbxInverterRegen.SelectedItem,
                    (PowerDpType)this.cbxPowerDpType.SelectedItem, (ControllerType)this.cbxController.SelectedItem,
                    (ForkType)this.cbxForkType.SelectedItem, (TravelType)this.cbxTravelType.SelectedItem,
                    (ControlVoltageType)this.cbxVoltageType.SelectedItem);
            }

            // MOTOR
            if (result.Success == true)
            {
                result = this.mcnsControl.InsertMotorPublicEmpMacro(
                    (FunctionType)this.cbxMotorFunction.SelectedItem,
                    (MotorCableType)this.cbxMotorCable.SelectedItem,
                    (EncoderType)this.cbxEncoderType.SelectedItem,
                    (InstallSiteType)this.cbxInstallPlace.SelectedItem,
                    (InverterMakerType)this.cbxInverterMaker.SelectedItem,
                    (InverterType)this.cbxInverterType.SelectedItem,
                    (InverterRegenType)this.cbxInverterRegen.SelectedItem,
                    (PowerDpType)this.cbxPowerDpType.SelectedItem,
                    (ControllerType)this.cbxController.SelectedItem,
                    (ForkType)this.cbxForkType.SelectedItem,
                    (TravelType)this.cbxTravelType.SelectedItem,
                    (BrakeOptionType)this.cbxBrakeOption.SelectedItem,
                    5,
                    3);
            }

            // sys tem
            if (result.Success == true)
            {

                result = this.mcnsControl.InsertSystemEmpMacro((SensorOutputType)this.cbxSensorOutputType.SelectedItem, (ControllerType)this.cbxController.SelectedItem, (ControlVoltageType)this.cbxVoltageType.SelectedItem, (InstallSiteType)this.cbxInstallPlace.SelectedItem);

            }

            // insert flu win macro
            if (result.Success == true)
            {
                result = this.mcnsControl.InsertWindowMacorFluorenscentLamp((FluorescentType)cbxFluorenscentLamp.SelectedItem, (InstallSiteType)this.cbxInstallPlace.SelectedItem, (ControlVoltageType)this.cbxVoltageType.SelectedItem);
            }


            // insert fan win macro
            if (result.Success == true)
            {
                result = this.mcnsControl.InsertWindowMacorFan((int)this.tbxFanQty.Value);
            }



            /////////////////////


            if (result.Success == true)
            {
                result = this.mcnsControl.InsertWindowMacorHMI(this.tbxHmiModel.Text);
            }

            if (result.Success == true)
            {
                result = this.mcnsControl.InsertWindowMacorHub(this.tbxHubModel.Text);
            }

            // insert opt win macro
            if (result.Success == true)
            {
                result = this.mcnsControl.InsertWindowMacorOPT((InstallSiteType)cbxInstallPlace.SelectedIndex, (ControllerType)cbxController.SelectedItem,  this.dSet.ControllerCardTable, (SensorOutputType)cbxSensorOutputType.SelectedItem);
            }

            // insert safety relay win macro
            if (result.Success == true)
            {
                if ((InstallSiteType)this.cbxInstallPlace.SelectedItem == InstallSiteType.OVERSEAS)
                {
                    result = this.mcnsControl.InsertWindowMacroSafetyRelay();
                }
            }


            // insert safety emergency win macro
            if (result.Success == true)
            {

                result = this.mcnsControl.InsertWindowMacorSafetyEmergency((InstallSiteType)this.cbxInstallPlace.SelectedItem, (int)tbxEmgSwitchQty.Value, (ForkType)this.cbxForkType.SelectedItem, (TravelType)this.cbxTravelType.SelectedItem);
            }

            // insert safety relay RESET win macro
            if (result.Success == true)
            {
                if ((InstallSiteType)this.cbxInstallPlace.SelectedItem == InstallSiteType.OVERSEAS)
                {
                    result = this.mcnsControl.InsertWindowMacroSafetyReset();
                }
            }
            ////////////////////////
            ///
            /// 
            /// 

            // controller
            if (result.Success == true)
            {

                result = this.mcnsControl.InsertControllerMacro((ControllerType)this.cbxController.SelectedItem, this.dSet.ControllerCardTable, this.dSet.ControllerIoTable);
            }

            // plc switch
            if (result.Success == true)
            {

                result = this.mcnsControl.InsertPlcIOSwitchWindowMacro((InstallSiteType)this.cbxInstallPlace.SelectedItem, (ControllerType)this.cbxController.SelectedItem, (int)this.tbxEmgSwitchQty.Value);
            }

            // plc towerlamp
            if (result.Success == true)
            {

                result = this.mcnsControl.InsertPlcTowerLampWindowMacro((ControllerType)this.cbxController.SelectedItem, (TowerLampType)this.cbxTowerlampType.SelectedItem);
            }


            // plc bit io
            if (result.Success == true)
            {

                //result = this.mcnsControl.InsertControllerBitIOMacro((ControllerType)this.cbxController.SelectedItem, this.dSet.ControllerCardTable, this.dSet.ControllerIoTable, (BrakeOptionType)cbxBrakeOption.SelectedItem);
                result = this.mcnsControl.InsertControllerBitIOMacro((ControllerType)this.cbxController.SelectedItem, this.dSet.ControllerCardTable, this.dSet.ControllerIoTable, (BrakeOptionType)cbxBrakeOption.SelectedItem, this.dSet.BrakeTalbe);
            }

            // cctv

            if (result.Success == true)
            {

                result = this.mcnsControl.InsertOptionCCTV();
            }


            ///

            if (result.Success == true)
            {
                if (this.chkColdStorage.Checked == true)
                {
                    result = this.mcnsControl.InsertColdStorageOption((InstallSiteType)cbxInstallPlace.SelectedItem, (ControllerType)cbxController.SelectedItem);

                }
            }

            if (result.Success == true)
            {
                if (this.chkMaintanenceCage.Checked == true)
                {
                    result = this.mcnsControl.InsertMaintenanceOption(this.chkColdStorage.Checked);

                }
            }

            if (result.Success == true)
            {

                result = this.mcnsControl.InsertCfgPageMacro((InverterMakerType)this.cbxInverterMaker.SelectedItem, (ControllerType)this.cbxController.SelectedItem);


            }

            if (result.Success == true)
            {

                result = this.mcnsControl.InsertSLDPageMacro((InstallSiteType)cbxInstallPlace.SelectedItem, (InverterMakerType)this.cbxInverterMaker.SelectedItem, (InverterType)this.cbxInverterType.SelectedItem, (ControllerType)this.cbxController.SelectedItem);


            }

            /////////////////////////

            // SET PARTS
            if (result.Success == true)
            {
                result = this.mcnsControl.ApplyPartsName(this.dSet.PartsTable);

            }


            /////////////////////////

            // update wire place holder

            if (result.Success == true)
            {
                result = this.mcnsControl.ApplyWirePlaceHolder((InstallSiteType)this.cbxInstallPlace.SelectedItem);
            }

            if (result.Success == true)
            {
                result = this.mcnsControl.ApplyCBMakerlaceHolder((InstallSiteType)this.cbxInstallPlace.SelectedItem, (CBMakerType)this.cbxCBMaker.SelectedItem);
            }

            if (result.Success == true)
            {
                result = this.mcnsControl.ApplySMPSMMakerlaceHolder((SMPSMakerType)this.cbxSMPSMaker.SelectedItem);
            }

            if (result.Success == true)
            {
                result = this.mcnsControl.ApplyCableMMakerlaceHolder((InstallSiteType)this.cbxInstallPlace.SelectedItem, (CableMakerType)this.cbxCableMaker.SelectedItem);
            }

            if (result.Success == true)
            {
                result = this.mcnsControl.ApplyNpnPnpSensorOption((SensorOutputType)this.cbxSensorOutputType.SelectedItem);
            }

            if (result.Success == true)
            {
                result = this.mcnsControl.ApplyGlobalPartsVariable("aa", "bb", "cc", "dd");
            }



            //

            if (result.Success == true)
            {
                if ((InverterMakerType)this.cbxInverterMaker.SelectedItem == InverterMakerType.SEW)
                {

                    result = this.mcnsControl.DeleteSEWModularIINH((FunctionType)this.cbxMotorFunction.SelectedItem);
                }
            }



            // output pdf

            if (result.Success == true)
            {
                result = this.mcnsControl.GeneratePdf();
            }


            this.mcnsControl.SetProjectProperty("10015", "test", 0);

            // show expoler
            System.Diagnostics.Process.Start(this.tbxTargetDirectory.Text);


            this.tbxOutputLog.Text = result.Success == true ? "정상생성" : "오류발생" + Environment.NewLine + result.Message;

            this.mcnsControl.CloseProject();


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new Form2().ShowDialog();
        }

        private void btnLoadPlcTable_Click(object sender, EventArgs e)
        {
            this.LoardTable();
        }

        private void LoardTable()
        {
            this.dSet.SetControllerType((ControllerType)this.cbxController.SelectedItem);

            this.dgvControllerCards.DataSource = null;
            this.dgvControllerIos.DataSource = null;

            this.dgvControllerCards.DataSource = this.dSet.ControllerCardTable;
            this.dgvControllerIos.DataSource = this.dSet.ControllerIoTable;
        }

        private void btnIOCheck_Click(object sender, EventArgs e)
        {
            this.mcnsControl.SetMacroRootDirectory(this.tbxMacroRootPath.Text);

            this.mcnsControl.InsertControllerBitIOMacro((ControllerType)this.cbxController.SelectedItem, this.dSet.ControllerCardTable, this.dSet.ControllerIoTable, (BrakeOptionType)this.cbxBrakeOption.SelectedItem, this.dSet.BrakeTalbe);
        }
    }
}

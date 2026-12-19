namespace Zelda_3_Launcher
{
    partial class settingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(settingsForm));
            this.general = new System.Windows.Forms.GroupBox();
            this.checkBoxExtend = new System.Windows.Forms.CheckBox();
            this.disableFrameDelay = new System.Windows.Forms.CheckBox();
            this.noVisualFixes = new System.Windows.Forms.CheckBox();
            this.unchangedSprites = new System.Windows.Forms.CheckBox();
            this.aspectRatio = new System.Windows.Forms.GroupBox();
            this.steamdeck = new System.Windows.Forms.RadioButton();
            this.widescreen = new System.Windows.Forms.RadioButton();
            this.normal = new System.Windows.Forms.RadioButton();
            this.performance = new System.Windows.Forms.CheckBox();
            this.autosaveCheck = new System.Windows.Forms.CheckBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.radioFullscreenMode = new System.Windows.Forms.RadioButton();
            this.radioFullscreen = new System.Windows.Forms.RadioButton();
            this.radioWindowed = new System.Windows.Forms.RadioButton();
            this.height = new System.Windows.Forms.TextBox();
            this.width = new System.Windows.Forms.TextBox();
            this.customSize = new System.Windows.Forms.RadioButton();
            this.windowAuto = new System.Windows.Forms.RadioButton();
            this.checkPPU = new System.Windows.Forms.CheckBox();
            this.numericWindowScale = new System.Windows.Forms.NumericUpDown();
            this.labelScale = new System.Windows.Forms.Label();
            this.checkMode7 = new System.Windows.Forms.CheckBox();
            this.checkStretch = new System.Windows.Forms.CheckBox();
            this.checkSpriteLimit = new System.Windows.Forms.CheckBox();
            this.checkLinearFiltering = new System.Windows.Forms.CheckBox();
            this.buttonOpenShader = new System.Windows.Forms.Button();
            this.textBoxGLSLShader = new System.Windows.Forms.TextBox();
            this.buttonOpenSprites = new System.Windows.Forms.Button();
            this.textBoxCustomLink = new System.Windows.Forms.TextBox();
            this.checkBoxCustomLinkSprites = new System.Windows.Forms.CheckBox();
            this.checkBoxShader = new System.Windows.Forms.CheckBox();
            this.checkBoxEnableAudio = new System.Windows.Forms.CheckBox();
            this.labelAudioFrequency = new System.Windows.Forms.Label();
            this.labelAudioSamples = new System.Windows.Forms.Label();
            this.checkBoxQuickSwitch = new System.Windows.Forms.CheckBox();
            this.checkBoxLRLimit = new System.Windows.Forms.CheckBox();
            this.checkBoxDashTurning = new System.Windows.Forms.CheckBox();
            this.checkBoxMirrorDark = new System.Windows.Forms.CheckBox();
            this.checkBoxSwordItems = new System.Windows.Forms.CheckBox();
            this.checkBoxSwordPots = new System.Windows.Forms.CheckBox();
            this.checkBoxHeartBeep = new System.Windows.Forms.CheckBox();
            this.checkBoxIntroSkip = new System.Windows.Forms.CheckBox();
            this.checkBoxMaxResources = new System.Windows.Forms.CheckBox();
            this.checkBoxMoreBombs = new System.Windows.Forms.CheckBox();
            this.checkBoxLargerWallet = new System.Windows.Forms.CheckBox();
            this.checkBoxMiscFixes = new System.Windows.Forms.CheckBox();
            this.checkBoxMajorFixes = new System.Windows.Forms.CheckBox();
            this.checkBoxCancelBird = new System.Windows.Forms.CheckBox();
            this.groupBoxMSUSettings = new System.Windows.Forms.GroupBox();
            this.comboBoxMSU = new System.Windows.Forms.ComboBox();
            this.textBoxMSUDirectory = new System.Windows.Forms.TextBox();
            this.labelMSUVersion = new System.Windows.Forms.Label();
            this.labelMSUDirectory = new System.Windows.Forms.Label();
            this.numericMSUVolume = new System.Windows.Forms.NumericUpDown();
            this.checkBoxResumeMSU = new System.Windows.Forms.CheckBox();
            this.labelMSUVolume = new System.Windows.Forms.Label();
            this.buttonMSUDirectory = new System.Windows.Forms.Button();
            this.comboBoxSamples = new System.Windows.Forms.ComboBox();
            this.comboBoxFrequency = new System.Windows.Forms.ComboBox();
            this.checkBoxEnableMSU = new System.Windows.Forms.CheckBox();
            this.radioButtonStereo = new System.Windows.Forms.RadioButton();
            this.radioButtonMono = new System.Windows.Forms.RadioButton();
            this.buttonReset = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.labelRenderMethod = new System.Windows.Forms.Label();
            this.comboRenderMethod = new System.Windows.Forms.ComboBox();
            this.linkLabelCustomSprites = new System.Windows.Forms.LinkLabel();
            this.buttonKeymapping = new System.Windows.Forms.Button();
            this.linkLabelMinorFixes = new System.Windows.Forms.LinkLabel();
            this.comboBoxLanguage = new System.Windows.Forms.ComboBox();
            this.graphics = new System.Windows.Forms.GroupBox();
            this.checkBoxDimFlashing = new System.Windows.Forms.CheckBox();
            this.linkLabelGLSLShaders = new System.Windows.Forms.LinkLabel();
            this.fullscreenMode = new System.Windows.Forms.GroupBox();
            this.windowSize = new System.Windows.Forms.GroupBox();
            this.windowSizeX = new System.Windows.Forms.Label();
            this.groupBoxSound = new System.Windows.Forms.GroupBox();
            this.groupBoxAudioChannels = new System.Windows.Forms.GroupBox();
            this.groupBoxGameplay = new System.Windows.Forms.GroupBox();
            this.linkLabelMajorFixes = new System.Windows.Forms.LinkLabel();
            this.labelHoverNote = new System.Windows.Forms.Label();
            this.labelMSUCopy = new System.Windows.Forms.Label();
            this.progressMSU = new System.Windows.Forms.ProgressBar();
            this.labelLanguage = new System.Windows.Forms.Label();
            this.general.SuspendLayout();
            this.aspectRatio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericWindowScale)).BeginInit();
            this.groupBoxMSUSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericMSUVolume)).BeginInit();
            this.graphics.SuspendLayout();
            this.fullscreenMode.SuspendLayout();
            this.windowSize.SuspendLayout();
            this.groupBoxSound.SuspendLayout();
            this.groupBoxAudioChannels.SuspendLayout();
            this.groupBoxGameplay.SuspendLayout();
            this.SuspendLayout();
            // 
            // general
            // 
            this.general.Controls.Add(this.checkBoxExtend);
            this.general.Controls.Add(this.disableFrameDelay);
            this.general.Controls.Add(this.noVisualFixes);
            this.general.Controls.Add(this.unchangedSprites);
            this.general.Controls.Add(this.aspectRatio);
            this.general.Controls.Add(this.performance);
            this.general.Controls.Add(this.autosaveCheck);
            this.general.Location = new System.Drawing.Point(220, 35);
            this.general.Name = "general";
            this.general.Size = new System.Drawing.Size(381, 127);
            this.general.TabIndex = 5;
            this.general.TabStop = false;
            this.general.Text = "一般設定";
            // 
            // checkBoxExtend
            // 
            this.checkBoxExtend.AutoSize = true;
            this.checkBoxExtend.Location = new System.Drawing.Point(6, 47);
            this.checkBoxExtend.Name = "checkBoxExtend";
            this.checkBoxExtend.Size = new System.Drawing.Size(72, 19);
            this.checkBoxExtend.TabIndex = 3;
                        this.checkBoxExtend.Text = "垂直解析度延伸";
            this.toolTip1.SetToolTip(this.checkBoxExtend, "顯示 240 條垂直掃描線，而非預設的 224 條");
            this.checkBoxExtend.UseVisualStyleBackColor = true;
            // 
            // disableFrameDelay
            // 
            this.disableFrameDelay.AutoSize = true;
            this.disableFrameDelay.Location = new System.Drawing.Point(140, 47);
            this.disableFrameDelay.Name = "disableFrameDelay";
            this.disableFrameDelay.Size = new System.Drawing.Size(132, 19);
            this.disableFrameDelay.TabIndex = 4;
            this.disableFrameDelay.Text = "停用幀延遲";
            this.toolTip1.SetToolTip(this.disableFrameDelay, "停用每幀執行的 SDL_Delay（若螢幕更新率精確設為 60Hz，可微幅提升效能）");
            this.disableFrameDelay.UseVisualStyleBackColor = true;
            // 
            // noVisualFixes
            // 
            this.noVisualFixes.AutoSize = true;
            this.noVisualFixes.Location = new System.Drawing.Point(250, 47);
            this.noVisualFixes.Name = "noVisualFixes";
            this.noVisualFixes.Size = new System.Drawing.Size(105, 19);
            this.noVisualFixes.TabIndex = 5;
            this.noVisualFixes.Text = "不修正視覺瑕疵";
            this.toolTip1.SetToolTip(this.noVisualFixes, "保留原版的部分圖形瑕疵。若啟用此項，記憶體比對功能將無法運作。");
            this.noVisualFixes.UseVisualStyleBackColor = true;
            // 
            // unchangedSprites
            // 
            this.unchangedSprites.AutoSize = true;
            this.unchangedSprites.Location = new System.Drawing.Point(250, 22);
            this.unchangedSprites.Name = "unchangedSprites";
            this.unchangedSprites.Size = new System.Drawing.Size(125, 19);
            this.unchangedSprites.TabIndex = 2;
            this.unchangedSprites.Text = "保留原版精靈圖行為";
            this.toolTip1.SetToolTip(this.unchangedSprites, "維持原版的精靈物件生成與消失機制。（確保重播檔案相容性的必要選項）");
            this.unchangedSprites.UseVisualStyleBackColor = true;
            // 
            // aspectRatio
            // 
            this.aspectRatio.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.aspectRatio.Controls.Add(this.steamdeck);
            this.aspectRatio.Controls.Add(this.widescreen);
            this.aspectRatio.Controls.Add(this.normal);
            this.aspectRatio.Location = new System.Drawing.Point(6, 72);
            this.aspectRatio.Name = "aspectRatio";
            this.aspectRatio.Size = new System.Drawing.Size(369, 50);
            this.aspectRatio.TabIndex = 6;
            this.aspectRatio.TabStop = false;
                        this.aspectRatio.Text = "畫面比例";
            this.toolTip1.SetToolTip(this.aspectRatio, "設定遊戲渲染的畫面長寬比。選擇「標準」以外的比例時，部分場景左右兩側會出現黑邊。");
            // 
            // steamdeck
            // 
            this.steamdeck.AutoSize = true;
            this.steamdeck.Location = new System.Drawing.Point(238, 22);
            this.steamdeck.Name = "steamdeck";
            this.steamdeck.Size = new System.Drawing.Size(125, 19);
            this.steamdeck.TabIndex = 2;
            this.steamdeck.Text = "Steam Deck (16:10)";
            this.toolTip1.SetToolTip(this.steamdeck, "Steam Deck 掌機使用的 16:10 特殊寬螢幕比例");
            this.steamdeck.UseVisualStyleBackColor = true;
            // 
            // widescreen
            // 
            this.widescreen.AutoSize = true;
            this.widescreen.Location = new System.Drawing.Point(107, 22);
            this.widescreen.Name = "widescreen";
            this.widescreen.Size = new System.Drawing.Size(118, 19);
            this.widescreen.TabIndex = 1;
            this.widescreen.Text = "寬螢幕 (16:9)";
            this.toolTip1.SetToolTip(this.widescreen, "一般常見的傳統寬螢幕比例");
            this.widescreen.UseVisualStyleBackColor = true;
            // 
            // normal
            // 
            this.normal.AutoSize = true;
            this.normal.Checked = true;
            this.normal.Location = new System.Drawing.Point(6, 22);
            this.normal.Name = "normal";
            this.normal.Size = new System.Drawing.Size(91, 19);
            this.normal.TabIndex = 0;
            this.normal.TabStop = true;
            this.normal.Text = "標準 (4:3)";
            this.toolTip1.SetToolTip(this.normal, "超級任天堂（SNES）原版畫面輸出比例");
            this.normal.UseVisualStyleBackColor = true;
            // 
            // performance
            // 
            this.performance.AutoSize = true;
            this.performance.Location = new System.Drawing.Point(140, 22);
            this.performance.Name = "performance";
            this.performance.Size = new System.Drawing.Size(132, 19);
            this.performance.TabIndex = 1;
            this.performance.Text = "標題列顯示效能";
            this.toolTip1.SetToolTip(this.performance, "在視窗標題列即時顯示目前的執行效能（FPS）");
            this.performance.UseVisualStyleBackColor = true;
            // 
            // autosaveCheck
            // 
            this.autosaveCheck.AutoSize = true;
            this.autosaveCheck.Location = new System.Drawing.Point(6, 22);
            this.autosaveCheck.Name = "autosaveCheck";
            this.autosaveCheck.Size = new System.Drawing.Size(75, 19);
            this.autosaveCheck.TabIndex = 0;
            this.autosaveCheck.Text = "自動存檔";
            this.toolTip1.SetToolTip(this.autosaveCheck, "關閉遊戲時自動建立即時存檔，下次啟動時自動載入");
            this.autosaveCheck.UseVisualStyleBackColor = true;
            // 
            // toolTip1
            // 
            this.toolTip1.Tag = "toolTip1";
            // 
            // radioFullscreenMode
            // 
            this.radioFullscreenMode.AutoSize = true;
            this.radioFullscreenMode.Location = new System.Drawing.Point(6, 72);
            this.radioFullscreenMode.Name = "radioFullscreenMode";
            this.radioFullscreenMode.Size = new System.Drawing.Size(78, 19);
            this.radioFullscreenMode.TabIndex = 2;
                        this.radioFullscreenMode.Text = "全螢幕";
            this.toolTip1.SetToolTip(this.radioFullscreenMode, "遊戲將以獨佔全螢幕模式啟動");
            this.radioFullscreenMode.UseVisualStyleBackColor = true;
            // 
            // radioFullscreen
            // 
            this.radioFullscreen.AutoSize = true;
            this.radioFullscreen.Location = new System.Drawing.Point(6, 47);
            this.radioFullscreen.Name = "radioFullscreen";
            this.radioFullscreen.Size = new System.Drawing.Size(135, 19);
            this.radioFullscreen.TabIndex = 1;
            this.radioFullscreen.Text = "無邊框全螢幕";
            this.toolTip1.SetToolTip(this.radioFullscreen, "遊戲將以無邊框全螢幕模式啟動");
            this.radioFullscreen.UseVisualStyleBackColor = true;
            // 
            // radioWindowed
            // 
            this.radioWindowed.AutoSize = true;
            this.radioWindowed.Checked = true;
            this.radioWindowed.Location = new System.Drawing.Point(6, 22);
            this.radioWindowed.Name = "radioWindowed";
            this.radioWindowed.Size = new System.Drawing.Size(82, 19);
            this.radioWindowed.TabIndex = 0;
            this.radioWindowed.TabStop = true;
            this.radioWindowed.Text = "視窗模式";
            this.toolTip1.SetToolTip(this.radioWindowed, "遊戲將依照您設定的畫面比例與視窗縮放倍數，在桌面上以視窗方式執行");
            this.radioWindowed.UseVisualStyleBackColor = true;
            // 
            // height
            // 
            this.height.Enabled = false;
            this.height.Location = new System.Drawing.Point(59, 71);
            this.height.MaxLength = 4;
            this.height.Name = "height";
            this.height.Size = new System.Drawing.Size(35, 23);
            this.height.TabIndex = 3;
            this.toolTip1.SetToolTip(this.height, "Height");
            // 
            // width
            // 
            this.width.Enabled = false;
            this.width.Location = new System.Drawing.Point(6, 71);
            this.width.MaxLength = 4;
            this.width.Name = "width";
            this.width.Size = new System.Drawing.Size(35, 23);
            this.width.TabIndex = 2;
            this.toolTip1.SetToolTip(this.width, "Width");
            // 
            // customSize
            // 
            this.customSize.AutoSize = true;
            this.customSize.Location = new System.Drawing.Point(6, 47);
            this.customSize.Name = "customSize";
            this.customSize.Size = new System.Drawing.Size(67, 19);
            this.customSize.TabIndex = 1;
                        this.customSize.Text = "自訂";
            this.toolTip1.SetToolTip(this.customSize, "設定自訂的視窗尺寸與長寬比");
            this.customSize.UseVisualStyleBackColor = true;
            // 
            // windowAuto
            // 
            this.windowAuto.AutoSize = true;
            this.windowAuto.Checked = true;
            this.windowAuto.Location = new System.Drawing.Point(6, 22);
            this.windowAuto.Name = "windowAuto";
            this.windowAuto.Size = new System.Drawing.Size(51, 19);
            this.windowAuto.TabIndex = 0;
            this.windowAuto.TabStop = true;
            this.windowAuto.Text = "自動";
            this.toolTip1.SetToolTip(this.windowAuto, "自動調整視窗大小以符合所選的畫面比例");
            this.windowAuto.UseVisualStyleBackColor = true;
            this.windowAuto.CheckedChanged += new System.EventHandler(this.customSizeChange);
            // 
            // checkPPU
            // 
            this.checkPPU.AutoSize = true;
            this.checkPPU.Checked = true;
            this.checkPPU.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkPPU.Location = new System.Drawing.Point(6, 130);
            this.checkPPU.Name = "checkPPU";
            this.checkPPU.Size = new System.Drawing.Size(136, 19);
            this.checkPPU.TabIndex = 2;
            this.checkPPU.Text = "最佳化 SNES PPU";
            this.toolTip1.SetToolTip(this.checkPPU, "使用最佳化版本的 SNES PPU 渲染實作（可能存在部分錯誤）");
            this.checkPPU.UseVisualStyleBackColor = true;
            // 
            // numericWindowScale
            // 
            this.numericWindowScale.Location = new System.Drawing.Point(340, 180);
            this.numericWindowScale.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericWindowScale.Name = "numericWindowScale";
            this.numericWindowScale.Size = new System.Drawing.Size(35, 23);
            this.numericWindowScale.TabIndex = 7;
            this.toolTip1.SetToolTip(this.numericWindowScale, "1 = 100%\r\n2 = 200%\r\n3 = 300%\r\n依此類推");
            this.numericWindowScale.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // labelScale
            // 
            this.labelScale.Location = new System.Drawing.Point(239, 180);
            this.labelScale.Name = "labelScale";
            this.labelScale.Size = new System.Drawing.Size(95, 23);
            this.labelScale.TabIndex = 4;
            this.labelScale.Text = "視窗縮放倍數：";
            this.labelScale.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolTip1.SetToolTip(this.labelScale, "設定非全螢幕模式下的遊戲視窗縮放倍數");
            // 
            // checkMode7
            // 
            this.checkMode7.AutoSize = true;
            this.checkMode7.Checked = true;
            this.checkMode7.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkMode7.Location = new System.Drawing.Point(6, 155);
            this.checkMode7.Name = "checkMode7";
            this.checkMode7.Size = new System.Drawing.Size(118, 19);
            this.checkMode7.TabIndex = 5;
                        this.checkMode7.Text = "強化 Mode7";
            this.toolTip1.SetToolTip(this.checkMode7, "以更高的解析度顯示世界地圖");
            this.checkMode7.UseVisualStyleBackColor = true;
            // 
            // checkStretch
            // 
            this.checkStretch.AutoSize = true;
            this.checkStretch.Location = new System.Drawing.Point(152, 155);
            this.checkStretch.Name = "checkStretch";
            this.checkStretch.Size = new System.Drawing.Size(63, 19);
            this.checkStretch.TabIndex = 6;
            this.checkStretch.Text = "畫面拉伸";
            this.toolTip1.SetToolTip(this.checkStretch, "忽略畫面比例，將影像拉伸以填滿整個視窗或螢幕。");
            this.checkStretch.UseVisualStyleBackColor = true;
            // 
            // checkSpriteLimit
            // 
            this.checkSpriteLimit.AutoSize = true;
            this.checkSpriteLimit.Checked = true;
            this.checkSpriteLimit.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkSpriteLimit.Location = new System.Drawing.Point(152, 130);
            this.checkSpriteLimit.Name = "checkSpriteLimit";
            this.checkSpriteLimit.Size = new System.Drawing.Size(105, 19);
            this.checkSpriteLimit.TabIndex = 3;
            this.checkSpriteLimit.Text = "無精靈數量上限";
            this.toolTip1.SetToolTip(this.checkSpriteLimit, "移除每條水平掃描線的精靈物件數量限制（可消除閃爍）");
            this.checkSpriteLimit.UseVisualStyleBackColor = true;
            // 
            // checkLinearFiltering
            // 
            this.checkLinearFiltering.AutoSize = true;
            this.checkLinearFiltering.Location = new System.Drawing.Point(270, 130);
            this.checkLinearFiltering.Name = "checkLinearFiltering";
            this.checkLinearFiltering.Size = new System.Drawing.Size(104, 19);
            this.checkLinearFiltering.TabIndex = 4;
            this.checkLinearFiltering.Text = "線性過濾";
            this.toolTip1.SetToolTip(this.checkLinearFiltering, "啟用線性濾鏡。會柔化影像邊緣，使像素感較不銳利。");
            this.checkLinearFiltering.UseVisualStyleBackColor = true;
            // 
            // buttonOpenShader
            // 
            this.buttonOpenShader.AutoSize = true;
            this.buttonOpenShader.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonOpenShader.Location = new System.Drawing.Point(348, 284);
            this.buttonOpenShader.Name = "buttonOpenShader";
            this.buttonOpenShader.Size = new System.Drawing.Size(26, 25);
            this.buttonOpenShader.TabIndex = 13;
            this.buttonOpenShader.Text = "...";
            this.toolTip1.SetToolTip(this.buttonOpenShader, "開啟對話框以選擇您的 GLSL 著色器檔案。");
            this.buttonOpenShader.UseVisualStyleBackColor = true;
            this.buttonOpenShader.Click += new System.EventHandler(this.buttonOpenShader_Click);
            // 
            // textBoxGLSLShader
            // 
            this.textBoxGLSLShader.Location = new System.Drawing.Point(6, 285);
            this.textBoxGLSLShader.Name = "textBoxGLSLShader";
            this.textBoxGLSLShader.Size = new System.Drawing.Size(336, 23);
            this.textBoxGLSLShader.TabIndex = 12;
            this.toolTip1.SetToolTip(this.textBoxGLSLShader, "您的 .glsl 或 .glslp 檔案所在路徑");
            // 
            // buttonOpenSprites
            // 
            this.buttonOpenSprites.AutoSize = true;
            this.buttonOpenSprites.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonOpenSprites.Location = new System.Drawing.Point(348, 233);
            this.buttonOpenSprites.Name = "buttonOpenSprites";
            this.buttonOpenSprites.Size = new System.Drawing.Size(26, 25);
            this.buttonOpenSprites.TabIndex = 10;
                        this.buttonOpenSprites.Text = "...";
            this.toolTip1.SetToolTip(this.buttonOpenSprites, "開啟對話框以選擇您的 ZSPR 自訂精靈外觀檔案。");
            this.buttonOpenSprites.UseVisualStyleBackColor = true;
            this.buttonOpenSprites.Click += new System.EventHandler(this.buttonOpenSprites_Click);
            // 
            // textBoxCustomLink
            // 
            this.textBoxCustomLink.Location = new System.Drawing.Point(6, 234);
            this.textBoxCustomLink.Name = "textBoxCustomLink";
            this.textBoxCustomLink.Size = new System.Drawing.Size(336, 23);
            this.textBoxCustomLink.TabIndex = 9;
            this.toolTip1.SetToolTip(this.textBoxCustomLink, "您的 .zspr 檔案所在路徑");
            // 
            // checkBoxCustomLinkSprites
            // 
            this.checkBoxCustomLinkSprites.AutoSize = true;
            this.checkBoxCustomLinkSprites.Location = new System.Drawing.Point(6, 209);
            this.checkBoxCustomLinkSprites.Name = "checkBoxCustomLinkSprites";
            this.checkBoxCustomLinkSprites.Size = new System.Drawing.Size(131, 19);
            this.checkBoxCustomLinkSprites.TabIndex = 0;
            this.checkBoxCustomLinkSprites.Text = "自訂林克外觀";
            this.toolTip1.SetToolTip(this.checkBoxCustomLinkSprites, "啟用自訂的 ZSPR 林克精靈外觀");
            this.checkBoxCustomLinkSprites.UseVisualStyleBackColor = true;
            this.checkBoxCustomLinkSprites.CheckedChanged += new System.EventHandler(this.checkBoxCustomLinkSprites_CheckedChanged);
            // 
            // checkBoxShader
            // 
            this.checkBoxShader.AutoSize = true;
            this.checkBoxShader.Location = new System.Drawing.Point(6, 263);
            this.checkBoxShader.Name = "checkBoxShader";
            this.checkBoxShader.Size = new System.Drawing.Size(113, 19);
            this.checkBoxShader.TabIndex = 17;
            this.checkBoxShader.Text = "使用 GLSL 著色器";
            this.toolTip1.SetToolTip(this.checkBoxShader, "啟用 GLSL 著色器功能。\r\n\r\n僅支援 OpenGL 渲染器。");
            this.checkBoxShader.UseVisualStyleBackColor = true;
            this.checkBoxShader.CheckedChanged += new System.EventHandler(this.checkBoxShader_CheckedChanged);
            // 
            // checkBoxEnableAudio
            // 
            this.checkBoxEnableAudio.AutoSize = true;
            this.checkBoxEnableAudio.Checked = true;
            this.checkBoxEnableAudio.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxEnableAudio.Location = new System.Drawing.Point(619, 47);
            this.checkBoxEnableAudio.Name = "checkBoxEnableAudio";
            this.checkBoxEnableAudio.Size = new System.Drawing.Size(96, 19);
            this.checkBoxEnableAudio.TabIndex = 7;
            this.checkBoxEnableAudio.Text = "啟用音效";
            this.toolTip1.SetToolTip(this.checkBoxEnableAudio, "開啟遊戲音效輸出");
            this.checkBoxEnableAudio.UseVisualStyleBackColor = true;
            this.checkBoxEnableAudio.CheckedChanged += new System.EventHandler(this.checkBoxEnableAudio_CheckedChanged);
            // 
            // labelAudioFrequency
            // 
            this.labelAudioFrequency.AutoSize = true;
            this.labelAudioFrequency.Location = new System.Drawing.Point(35, 84);
            this.labelAudioFrequency.Name = "labelAudioFrequency";
            this.labelAudioFrequency.Size = new System.Drawing.Size(100, 15);
            this.labelAudioFrequency.TabIndex = 1;
            this.labelAudioFrequency.Text = "音訊取樣率：";
            this.toolTip1.SetToolTip(this.labelAudioFrequency, "DSP 音訊取樣頻率（每秒取樣數）");
            // 
            // labelAudioSamples
            // 
            this.labelAudioSamples.AutoSize = true;
            this.labelAudioSamples.Location = new System.Drawing.Point(46, 112);
            this.labelAudioSamples.Name = "labelAudioSamples";
            this.labelAudioSamples.Size = new System.Drawing.Size(89, 15);
            this.labelAudioSamples.TabIndex = 2;
            this.labelAudioSamples.Text = "音訊緩衝樣本：";
            this.toolTip1.SetToolTip(this.labelAudioSamples, "音訊緩衝區大小（以樣本數計算）");
            // 
            // checkBoxQuickSwitch
            // 
            this.checkBoxQuickSwitch.AutoSize = true;
            this.checkBoxQuickSwitch.Location = new System.Drawing.Point(6, 26);
            this.checkBoxQuickSwitch.Name = "checkBoxQuickSwitch";
            this.checkBoxQuickSwitch.Size = new System.Drawing.Size(157, 19);
            this.checkBoxQuickSwitch.TabIndex = 0;
            this.checkBoxQuickSwitch.Text = "進階道具選擇";
            this.toolTip1.SetToolTip(this.checkBoxQuickSwitch, resources.GetString("checkBoxQuickSwitch.ToolTip"));
            this.checkBoxQuickSwitch.UseVisualStyleBackColor = true;
            this.checkBoxQuickSwitch.CheckedChanged += new System.EventHandler(this.checkBoxQuickSwitch_CheckedChanged);
            // 
            // checkBoxLRLimit
            // 
            this.checkBoxLRLimit.AutoSize = true;
            this.checkBoxLRLimit.Location = new System.Drawing.Point(6, 51);
            this.checkBoxLRLimit.Name = "checkBoxLRLimit";
            this.checkBoxLRLimit.Size = new System.Drawing.Size(192, 19);
            this.checkBoxLRLimit.TabIndex = 1;
                        this.checkBoxLRLimit.Text = "限制 L/R 僅切換前四項道具";
            this.toolTip1.SetToolTip(this.checkBoxLRLimit, "將 L/R 鍵快速輪替的範圍限制在道具欄的前四個項目");
            this.checkBoxLRLimit.UseVisualStyleBackColor = true;
            // 
            // checkBoxDashTurning
            // 
            this.checkBoxDashTurning.AutoSize = true;
            this.checkBoxDashTurning.Location = new System.Drawing.Point(6, 76);
            this.checkBoxDashTurning.Name = "checkBoxDashTurning";
            this.checkBoxDashTurning.Size = new System.Drawing.Size(179, 19);
            this.checkBoxDashTurning.TabIndex = 2;
            this.checkBoxDashTurning.Text = "衝刺時允許轉向";
            this.toolTip1.SetToolTip(this.checkBoxDashTurning, "允許角色在衝刺過程中改變方向");
            this.checkBoxDashTurning.UseVisualStyleBackColor = true;
            // 
            // checkBoxMirrorDark
            // 
            this.checkBoxMirrorDark.AutoSize = true;
            this.checkBoxMirrorDark.Location = new System.Drawing.Point(6, 101);
            this.checkBoxMirrorDark.Name = "checkBoxMirrorDark";
            this.checkBoxMirrorDark.Size = new System.Drawing.Size(185, 19);
            this.checkBoxMirrorDark.TabIndex = 3;
            this.checkBoxMirrorDark.Text = "魔鏡可雙向傳送至黑暗世界";
            this.toolTip1.SetToolTip(this.checkBoxMirrorDark, "魔法鏡可雙向使用，無論身處光明或黑暗世界皆可來回傳送");
            this.checkBoxMirrorDark.UseVisualStyleBackColor = true;
            // 
            // checkBoxSwordItems
            // 
            this.checkBoxSwordItems.AutoSize = true;
            this.checkBoxSwordItems.Location = new System.Drawing.Point(6, 126);
            this.checkBoxSwordItems.Name = "checkBoxSwordItems";
            this.checkBoxSwordItems.Size = new System.Drawing.Size(148, 19);
            this.checkBoxSwordItems.TabIndex = 4;
            this.checkBoxSwordItems.Text = "揮劍收集物品";
            this.toolTip1.SetToolTip(this.checkBoxSwordItems, "可從遠處揮劍取得紅心、盧比等掉落物品");
            this.checkBoxSwordItems.UseVisualStyleBackColor = true;
            // 
            // checkBoxSwordPots
            // 
            this.checkBoxSwordPots.AutoSize = true;
            this.checkBoxSwordPots.Location = new System.Drawing.Point(6, 151);
            this.checkBoxSwordPots.Name = "checkBoxSwordPots";
            this.checkBoxSwordPots.Size = new System.Drawing.Size(134, 19);
            this.checkBoxSwordPots.TabIndex = 5;
            this.checkBoxSwordPots.Text = "揮劍打破陶罐";
            this.toolTip1.SetToolTip(this.checkBoxSwordPots, "持有 Lv2（大師之劍）或以上等級的劍時，可直接揮劍打破陶罐");
            this.checkBoxSwordPots.UseVisualStyleBackColor = true;
            // 
            // checkBoxHeartBeep
            // 
            this.checkBoxHeartBeep.AutoSize = true;
            this.checkBoxHeartBeep.Location = new System.Drawing.Point(6, 176);
            this.checkBoxHeartBeep.Name = "checkBoxHeartBeep";
            this.checkBoxHeartBeep.Size = new System.Drawing.Size(150, 19);
            this.checkBoxHeartBeep.TabIndex = 6;
            this.checkBoxHeartBeep.Text = "關閉低血量提示音";
            this.toolTip1.SetToolTip(this.checkBoxHeartBeep, "停用血量過低時發出的警告嗶嗶聲");
            this.checkBoxHeartBeep.UseVisualStyleBackColor = true;
            // 
            // checkBoxIntroSkip
            // 
            this.checkBoxIntroSkip.AutoSize = true;
            this.checkBoxIntroSkip.Location = new System.Drawing.Point(6, 201);
            this.checkBoxIntroSkip.Name = "checkBoxIntroSkip";
            this.checkBoxIntroSkip.Size = new System.Drawing.Size(142, 19);
            this.checkBoxIntroSkip.TabIndex = 7;
            this.checkBoxIntroSkip.Text = "按鍵跳過開場動畫";
            this.toolTip1.SetToolTip(this.checkBoxIntroSkip, "允許按下任意鍵跳過開頭的三角神力動畫");
            this.checkBoxIntroSkip.UseVisualStyleBackColor = true;
            // 
            // checkBoxMaxResources
            // 
            this.checkBoxMaxResources.AutoSize = true;
            this.checkBoxMaxResources.Location = new System.Drawing.Point(6, 226);
            this.checkBoxMaxResources.Name = "checkBoxMaxResources";
            this.checkBoxMaxResources.Size = new System.Drawing.Size(150, 19);
            this.checkBoxMaxResources.TabIndex = 8;
            this.checkBoxMaxResources.Text = "資源達上限時變色提示";
            this.toolTip1.SetToolTip(this.checkBoxMaxResources, "當資源（盧比、箭矢、炸彈）達到持有上限時，數字會顯示為黃／橘色");
            this.checkBoxMaxResources.UseVisualStyleBackColor = true;
            // 
            // checkBoxMoreBombs
            // 
            this.checkBoxMoreBombs.AutoSize = true;
            this.checkBoxMoreBombs.Location = new System.Drawing.Point(6, 251);
            this.checkBoxMoreBombs.Name = "checkBoxMoreBombs";
            this.checkBoxMoreBombs.Size = new System.Drawing.Size(130, 19);
            this.checkBoxMoreBombs.TabIndex = 9;
            this.checkBoxMoreBombs.Text = "炸彈上限增至四顆";
            this.toolTip1.SetToolTip(this.checkBoxMoreBombs, "畫面上同時可放置的炸彈數量從 2 顆增加為 4 顆");
            this.checkBoxMoreBombs.UseVisualStyleBackColor = true;
            // 
            // checkBoxLargerWallet
            // 
            this.checkBoxLargerWallet.AutoSize = true;
            this.checkBoxLargerWallet.Location = new System.Drawing.Point(6, 276);
            this.checkBoxLargerWallet.Name = "checkBoxLargerWallet";
            this.checkBoxLargerWallet.Size = new System.Drawing.Size(95, 19);
            this.checkBoxLargerWallet.TabIndex = 10;
                        this.checkBoxLargerWallet.Text = "大容量錢包";
            this.toolTip1.SetToolTip(this.checkBoxLargerWallet, "盧比攜帶上限提升至 9999");
            this.checkBoxLargerWallet.UseVisualStyleBackColor = true;
            // 
            // checkBoxMiscFixes
            // 
            this.checkBoxMiscFixes.AutoSize = true;
            this.checkBoxMiscFixes.Location = new System.Drawing.Point(6, 301);
            this.checkBoxMiscFixes.Name = "checkBoxMiscFixes";
            this.checkBoxMiscFixes.Size = new System.Drawing.Size(165, 19);
            this.checkBoxMiscFixes.TabIndex = 11;
            this.checkBoxMiscFixes.Text = "細微錯誤修正";
            this.toolTip1.SetToolTip(this.checkBoxMiscFixes, "修正原版遊戲中的各項雜項小錯誤");
            this.checkBoxMiscFixes.UseVisualStyleBackColor = true;
            // 
            // checkBoxMajorFixes
            // 
            this.checkBoxMajorFixes.AutoSize = true;
            this.checkBoxMajorFixes.Location = new System.Drawing.Point(6, 326);
            this.checkBoxMajorFixes.Name = "checkBoxMajorFixes";
            this.checkBoxMajorFixes.Size = new System.Drawing.Size(165, 19);
            this.checkBoxMajorFixes.TabIndex = 12;
            this.checkBoxMajorFixes.Text = "影響玩法之錯誤修正";
            this.toolTip1.SetToolTip(this.checkBoxMajorFixes, "修正部分足以改變原版遊戲機制的重要錯誤");
            this.checkBoxMajorFixes.UseVisualStyleBackColor = true;
            // 
            // checkBoxCancelBird
            // 
            this.checkBoxCancelBird.AutoSize = true;
            this.checkBoxCancelBird.Location = new System.Drawing.Point(6, 351);
            this.checkBoxCancelBird.Name = "checkBoxCancelBird";
            this.checkBoxCancelBird.Size = new System.Drawing.Size(86, 19);
            this.checkBoxCancelBird.TabIndex = 13;
            this.checkBoxCancelBird.Text = "取消飛鳥傳送";
            this.toolTip1.SetToolTip(this.checkBoxCancelBird, "允許在召喚飛鳥傳送時按下 X 鍵取消");
            this.checkBoxCancelBird.UseVisualStyleBackColor = true;
            // 
            // groupBoxMSUSettings
            // 
            this.groupBoxMSUSettings.Controls.Add(this.comboBoxMSU);
            this.groupBoxMSUSettings.Controls.Add(this.textBoxMSUDirectory);
            this.groupBoxMSUSettings.Controls.Add(this.labelMSUVersion);
            this.groupBoxMSUSettings.Controls.Add(this.labelMSUDirectory);
            this.groupBoxMSUSettings.Controls.Add(this.numericMSUVolume);
            this.groupBoxMSUSettings.Controls.Add(this.checkBoxResumeMSU);
            this.groupBoxMSUSettings.Controls.Add(this.labelMSUVolume);
            this.groupBoxMSUSettings.Controls.Add(this.buttonMSUDirectory);
            this.groupBoxMSUSettings.Location = new System.Drawing.Point(6, 155);
            this.groupBoxMSUSettings.Name = "groupBoxMSUSettings";
            this.groupBoxMSUSettings.Size = new System.Drawing.Size(190, 145);
            this.groupBoxMSUSettings.TabIndex = 4;
            this.groupBoxMSUSettings.TabStop = false;
            this.groupBoxMSUSettings.Text = "MSU 音軌設定";
            this.toolTip1.SetToolTip(this.groupBoxMSUSettings, "MSU 高音質音軌專屬設定");
            // 
            // comboBoxMSU
            // 
            this.comboBoxMSU.FormattingEnabled = true;
            this.comboBoxMSU.Items.AddRange(new object[] {
            "MSU",
            "MSU Deluxe",
            "OPUZ",
            "OPUZ Deluxe"});
            this.comboBoxMSU.Location = new System.Drawing.Point(85, 68);
            this.comboBoxMSU.MaxDropDownItems = 4;
            this.comboBoxMSU.Name = "comboBoxMSU";
            this.comboBoxMSU.Size = new System.Drawing.Size(99, 23);
            this.comboBoxMSU.TabIndex = 2;
            this.comboBoxMSU.Text = "MSU";
            this.toolTip1.SetToolTip(this.comboBoxMSU, "選擇您要使用的 MSU 音軌版本");
            // 
            // textBoxMSUDirectory
            // 
            this.textBoxMSUDirectory.Location = new System.Drawing.Point(6, 115);
            this.textBoxMSUDirectory.Name = "textBoxMSUDirectory";
            this.textBoxMSUDirectory.Size = new System.Drawing.Size(146, 23);
            this.textBoxMSUDirectory.TabIndex = 3;
            this.toolTip1.SetToolTip(this.textBoxMSUDirectory, "MSU 音軌資料夾路徑");
            // 
            // labelMSUVersion
            // 
            this.labelMSUVersion.AutoSize = true;
            this.labelMSUVersion.Location = new System.Drawing.Point(6, 71);
            this.labelMSUVersion.Name = "labelMSUVersion";
            this.labelMSUVersion.Size = new System.Drawing.Size(73, 15);
            this.labelMSUVersion.TabIndex = 7;
            this.labelMSUVersion.Text = "MSU 版本：";
            // 
            // labelMSUDirectory
            // 
            this.labelMSUDirectory.AutoSize = true;
            this.labelMSUDirectory.Location = new System.Drawing.Point(6, 94);
            this.labelMSUDirectory.Name = "labelMSUDirectory";
            this.labelMSUDirectory.Size = new System.Drawing.Size(86, 15);
            this.labelMSUDirectory.TabIndex = 8;
                        this.labelMSUDirectory.Text = "MSU 資料夾：";
            this.toolTip1.SetToolTip(this.labelMSUDirectory, "MSU 音軌檔案所在的資料夾路徑");
            // 
            // numericMSUVolume
            // 
            this.numericMSUVolume.Location = new System.Drawing.Point(90, 39);
            this.numericMSUVolume.Name = "numericMSUVolume";
            this.numericMSUVolume.Size = new System.Drawing.Size(42, 23);
            this.numericMSUVolume.TabIndex = 1;
            this.toolTip1.SetToolTip(this.numericMSUVolume, "MSU 音軌輸出音量（0–100）");
            this.numericMSUVolume.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // checkBoxResumeMSU
            // 
            this.checkBoxResumeMSU.AutoSize = true;
            this.checkBoxResumeMSU.Location = new System.Drawing.Point(6, 20);
            this.checkBoxResumeMSU.Name = "checkBoxResumeMSU";
            this.checkBoxResumeMSU.Size = new System.Drawing.Size(96, 19);
            this.checkBoxResumeMSU.TabIndex = 0;
            this.checkBoxResumeMSU.Text = "續播 MSU 音軌";
            this.toolTip1.SetToolTip(this.checkBoxResumeMSU, "返回先前的區域時，從上次中斷處繼續播放 MSU 背景音樂，而非從頭播放");
            this.checkBoxResumeMSU.UseVisualStyleBackColor = true;
            // 
            // labelMSUVolume
            // 
            this.labelMSUVolume.AutoSize = true;
            this.labelMSUVolume.Location = new System.Drawing.Point(6, 43);
            this.labelMSUVolume.Name = "labelMSUVolume";
            this.labelMSUVolume.Size = new System.Drawing.Size(78, 15);
            this.labelMSUVolume.TabIndex = 8;
            this.labelMSUVolume.Text = "MSU 音量：";
            this.toolTip1.SetToolTip(this.labelMSUVolume, "MSU 音軌輸出音量（0–100）");
            // 
            // buttonMSUDirectory
            // 
            this.buttonMSUDirectory.AutoSize = true;
            this.buttonMSUDirectory.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonMSUDirectory.Location = new System.Drawing.Point(158, 114);
            this.buttonMSUDirectory.Name = "buttonMSUDirectory";
            this.buttonMSUDirectory.Size = new System.Drawing.Size(26, 25);
            this.buttonMSUDirectory.TabIndex = 4;
            this.buttonMSUDirectory.Text = "...";
            this.toolTip1.SetToolTip(this.buttonMSUDirectory, "開啟對話框以選擇 MSU 音軌資料夾");
            this.buttonMSUDirectory.UseVisualStyleBackColor = true;
            this.buttonMSUDirectory.Click += new System.EventHandler(this.buttonMSUDirectory_Click);
            // 
            // comboBoxSamples
            // 
            this.comboBoxSamples.FormattingEnabled = true;
            this.comboBoxSamples.Items.AddRange(new object[] {
            "512",
            "1024",
            "2048",
            "4096"});
            this.comboBoxSamples.Location = new System.Drawing.Point(141, 109);
            this.comboBoxSamples.MaxDropDownItems = 4;
            this.comboBoxSamples.Name = "comboBoxSamples";
            this.comboBoxSamples.Size = new System.Drawing.Size(55, 23);
            this.comboBoxSamples.TabIndex = 2;
            this.toolTip1.SetToolTip(this.comboBoxSamples, "音訊緩衝區大小（以樣本數計算）");
            // 
            // comboBoxFrequency
            // 
            this.comboBoxFrequency.FormattingEnabled = true;
            this.comboBoxFrequency.Items.AddRange(new object[] {
            "48000",
            "44100",
            "32000",
            "22050",
            "11025"});
            this.comboBoxFrequency.Location = new System.Drawing.Point(141, 80);
            this.comboBoxFrequency.MaxDropDownItems = 5;
            this.comboBoxFrequency.Name = "comboBoxFrequency";
            this.comboBoxFrequency.Size = new System.Drawing.Size(55, 23);
            this.comboBoxFrequency.TabIndex = 1;
            this.toolTip1.SetToolTip(this.comboBoxFrequency, "DSP 音訊取樣頻率（每秒取樣數）");
            // 
            // checkBoxEnableMSU
            // 
            this.checkBoxEnableMSU.AutoSize = true;
            this.checkBoxEnableMSU.Location = new System.Drawing.Point(6, 130);
            this.checkBoxEnableMSU.Name = "checkBoxEnableMSU";
            this.checkBoxEnableMSU.Size = new System.Drawing.Size(89, 19);
            this.checkBoxEnableMSU.TabIndex = 3;
            this.checkBoxEnableMSU.Text = "啟用 MSU";
            this.toolTip1.SetToolTip(this.checkBoxEnableMSU, resources.GetString("checkBoxEnableMSU.ToolTip"));
            this.checkBoxEnableMSU.UseVisualStyleBackColor = true;
            this.checkBoxEnableMSU.CheckedChanged += new System.EventHandler(this.checkBoxEnableMSU_CheckedChanged);
            // 
            // radioButtonStereo
            // 
            this.radioButtonStereo.AutoSize = true;
            this.radioButtonStereo.Checked = true;
            this.radioButtonStereo.Location = new System.Drawing.Point(92, 22);
            this.radioButtonStereo.Name = "radioButtonStereo";
            this.radioButtonStereo.Size = new System.Drawing.Size(58, 19);
            this.radioButtonStereo.TabIndex = 1;
            this.radioButtonStereo.TabStop = true;
                        this.radioButtonStereo.Text = "立體聲";
            this.toolTip1.SetToolTip(this.radioButtonStereo, "依據畫面上聲音發生的位置，分別從左聲道或右聲道輸出音效");
            this.radioButtonStereo.UseVisualStyleBackColor = true;
            // 
            // radioButtonMono
            // 
            this.radioButtonMono.AutoSize = true;
            this.radioButtonMono.Location = new System.Drawing.Point(29, 22);
            this.radioButtonMono.Name = "radioButtonMono";
            this.radioButtonMono.Size = new System.Drawing.Size(57, 19);
            this.radioButtonMono.TabIndex = 0;
            this.radioButtonMono.Text = "單聲道";
            this.toolTip1.SetToolTip(this.radioButtonMono, "所有喇叭均輸出相同的混合音效");
            this.radioButtonMono.UseVisualStyleBackColor = true;
            // 
            // buttonReset
            // 
            this.buttonReset.Location = new System.Drawing.Point(607, 373);
            this.buttonReset.Name = "buttonReset";
            this.buttonReset.Size = new System.Drawing.Size(202, 35);
            this.buttonReset.TabIndex = 3;
            this.buttonReset.Text = "重設";
            this.toolTip1.SetToolTip(this.buttonReset, "將所有設定恢復為預設值");
            this.buttonReset.UseVisualStyleBackColor = true;
            this.buttonReset.Click += new System.EventHandler(this.buttonReset_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(607, 412);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(202, 35);
            this.buttonSave.TabIndex = 2;
            this.buttonSave.Text = "儲存";
            this.toolTip1.SetToolTip(this.buttonSave, "儲存目前設定並關閉視窗");
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(607, 450);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(202, 35);
            this.buttonCancel.TabIndex = 1;
            this.buttonCancel.Text = "取消";
            this.toolTip1.SetToolTip(this.buttonCancel, "不儲存任何變更並關閉視窗");
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // labelRenderMethod
            // 
            this.labelRenderMethod.AutoSize = true;
            this.labelRenderMethod.Location = new System.Drawing.Point(6, 183);
            this.labelRenderMethod.Name = "labelRenderMethod";
            this.labelRenderMethod.Size = new System.Drawing.Size(92, 15);
            this.labelRenderMethod.TabIndex = 11;
            this.labelRenderMethod.Text = "渲染方式：";
            this.toolTip1.SetToolTip(this.labelRenderMethod, "設定遊戲使用的圖形渲染器。在 Raspberry Pi 上使用 SDL-Software 可能會有較佳效能");
            // 
            // comboRenderMethod
            // 
            this.comboRenderMethod.FormattingEnabled = true;
            this.comboRenderMethod.Items.AddRange(new object[] {
            "SDL (Default)",
            "SDL-Software",
            "OpenGL",
            "OpenGL ES"});
            this.comboRenderMethod.Location = new System.Drawing.Point(104, 180);
            this.comboRenderMethod.MaxDropDownItems = 3;
            this.comboRenderMethod.Name = "comboRenderMethod";
            this.comboRenderMethod.Size = new System.Drawing.Size(129, 23);
            this.comboRenderMethod.TabIndex = 8;
            this.toolTip1.SetToolTip(this.comboRenderMethod, "設定遊戲使用的圖形渲染器。在 Raspberry Pi 上使用 SDL-Software 可能會有較佳效能");
            // 
            // linkLabelCustomSprites
            // 
            this.linkLabelCustomSprites.AutoSize = true;
            this.linkLabelCustomSprites.Location = new System.Drawing.Point(230, 210);
            this.linkLabelCustomSprites.Name = "linkLabelCustomSprites";
            this.linkLabelCustomSprites.Size = new System.Drawing.Size(144, 15);
            this.linkLabelCustomSprites.TabIndex = 11;
            this.linkLabelCustomSprites.TabStop = true;
            this.linkLabelCustomSprites.Text = "下載自訂外觀資源";
            this.toolTip1.SetToolTip(this.linkLabelCustomSprites, "點擊此處前往下載可套用的自訂角色精靈外觀");
            this.linkLabelCustomSprites.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelCustomSprites_LinkClicked);
            // 
            // buttonKeymapping
            // 
            this.buttonKeymapping.Location = new System.Drawing.Point(12, 450);
            this.buttonKeymapping.Name = "buttonKeymapping";
            this.buttonKeymapping.Size = new System.Drawing.Size(202, 35);
            this.buttonKeymapping.TabIndex = 0;
            this.buttonKeymapping.Text = "按鍵設定";
            this.toolTip1.SetToolTip(this.buttonKeymapping, "開啟專屬設定視窗以自訂遊戲操作按鍵與快速鍵");
            this.buttonKeymapping.UseVisualStyleBackColor = true;
            this.buttonKeymapping.Click += new System.EventHandler(this.buttonKeymapping_Click);
            // 
            // linkLabelMinorFixes
            // 
            this.linkLabelMinorFixes.AutoSize = true;
            this.linkLabelMinorFixes.Location = new System.Drawing.Point(165, 302);
            this.linkLabelMinorFixes.Name = "linkLabelMinorFixes";
            this.linkLabelMinorFixes.Size = new System.Drawing.Size(12, 15);
            this.linkLabelMinorFixes.TabIndex = 9;
            this.linkLabelMinorFixes.TabStop = true;
            this.linkLabelMinorFixes.Text = "?";
            this.toolTip1.SetToolTip(this.linkLabelMinorFixes, "點擊開啟網頁查看詳細的錯誤修正清單");
            this.linkLabelMinorFixes.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelMinorFixes_LinkClicked);
            // 
            // comboBoxLanguage
            // 
            this.comboBoxLanguage.FormattingEnabled = true;
            this.comboBoxLanguage.Items.AddRange(new object[] {
            "01-荷蘭文",
            "02-英文 (歐版)",
            "03-英文 (Redux 修正版)",
            "04-英文 (美版)",
            "05-法文 (加拿大)",
            "06-法文 (歐版)",
            "07德文",
            "08-波蘭文",
            "09-葡萄牙文",
            "10-西班牙文",
            "11-瑞典文"});
            this.comboBoxLanguage.Location = new System.Drawing.Point(76, 421);
            this.comboBoxLanguage.Name = "comboBoxLanguage";
            this.comboBoxLanguage.Size = new System.Drawing.Size(138, 23);
            this.comboBoxLanguage.Sorted = true;
            this.comboBoxLanguage.TabIndex = 10;
            this.toolTip1.SetToolTip(this.comboBoxLanguage, "選擇您要使用的遊戲語言版本。");
            this.comboBoxLanguage.SelectedIndexChanged += new System.EventHandler(this.comboBoxLanguage_Select);
            // 
            // graphics
            // 
            this.graphics.Controls.Add(this.checkBoxDimFlashing);
            this.graphics.Controls.Add(this.linkLabelGLSLShaders);
            this.graphics.Controls.Add(this.linkLabelCustomSprites);
            this.graphics.Controls.Add(this.checkBoxShader);
            this.graphics.Controls.Add(this.checkBoxCustomLinkSprites);
            this.graphics.Controls.Add(this.textBoxCustomLink);
            this.graphics.Controls.Add(this.buttonOpenSprites);
            this.graphics.Controls.Add(this.checkStretch);
            this.graphics.Controls.Add(this.textBoxGLSLShader);
            this.graphics.Controls.Add(this.buttonOpenShader);
            this.graphics.Controls.Add(this.labelRenderMethod);
            this.graphics.Controls.Add(this.comboRenderMethod);
            this.graphics.Controls.Add(this.checkLinearFiltering);
            this.graphics.Controls.Add(this.checkSpriteLimit);
            this.graphics.Controls.Add(this.checkMode7);
            this.graphics.Controls.Add(this.numericWindowScale);
            this.graphics.Controls.Add(this.labelScale);
            this.graphics.Controls.Add(this.checkPPU);
            this.graphics.Controls.Add(this.fullscreenMode);
            this.graphics.Controls.Add(this.windowSize);
            this.graphics.Location = new System.Drawing.Point(220, 168);
            this.graphics.Name = "graphics";
            this.graphics.Size = new System.Drawing.Size(381, 317);
            this.graphics.TabIndex = 6;
            this.graphics.TabStop = false;
                        this.graphics.Text = "繪圖設定";
            // 
            // checkBoxDimFlashing
            // 
            this.checkBoxDimFlashing.AutoSize = true;
            this.checkBoxDimFlashing.Location = new System.Drawing.Point(270, 155);
            this.checkBoxDimFlashing.Name = "checkBoxDimFlashing";
            this.checkBoxDimFlashing.Size = new System.Drawing.Size(95, 19);
            this.checkBoxDimFlashing.TabIndex = 9;
            this.checkBoxDimFlashing.Text = "降低閃光強度";
            this.checkBoxDimFlashing.UseVisualStyleBackColor = true;
            // 
            // linkLabelGLSLShaders
            // 
            this.linkLabelGLSLShaders.AutoSize = true;
            this.linkLabelGLSLShaders.Location = new System.Drawing.Point(268, 264);
            this.linkLabelGLSLShaders.Name = "linkLabelGLSLShaders";
            this.linkLabelGLSLShaders.Size = new System.Drawing.Size(106, 15);
            this.linkLabelGLSLShaders.TabIndex = 14;
            this.linkLabelGLSLShaders.TabStop = true;
            this.linkLabelGLSLShaders.Text = "推薦著色器清單";
            this.linkLabelGLSLShaders.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelGLSLShaders_LinkClicked);
            // 
            // fullscreenMode
            // 
            this.fullscreenMode.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.fullscreenMode.Controls.Add(this.radioFullscreenMode);
            this.fullscreenMode.Controls.Add(this.radioFullscreen);
            this.fullscreenMode.Controls.Add(this.radioWindowed);
            this.fullscreenMode.Location = new System.Drawing.Point(189, 22);
            this.fullscreenMode.Name = "fullscreenMode";
            this.fullscreenMode.Size = new System.Drawing.Size(185, 102);
            this.fullscreenMode.TabIndex = 1;
            this.fullscreenMode.TabStop = false;
            this.fullscreenMode.Text = "全螢幕模式";
            // 
            // windowSize
            // 
            this.windowSize.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.windowSize.Controls.Add(this.height);
            this.windowSize.Controls.Add(this.windowSizeX);
            this.windowSize.Controls.Add(this.width);
            this.windowSize.Controls.Add(this.customSize);
            this.windowSize.Controls.Add(this.windowAuto);
            this.windowSize.Location = new System.Drawing.Point(6, 22);
            this.windowSize.Name = "windowSize";
            this.windowSize.Size = new System.Drawing.Size(177, 102);
            this.windowSize.TabIndex = 0;
            this.windowSize.TabStop = false;
            this.windowSize.Text = "視窗大小";
            // 
            // windowSizeX
            // 
            this.windowSizeX.AutoSize = true;
            this.windowSizeX.Enabled = false;
            this.windowSizeX.ForeColor = System.Drawing.SystemColors.ControlText;
            this.windowSizeX.Location = new System.Drawing.Point(43, 76);
            this.windowSizeX.Name = "windowSizeX";
            this.windowSizeX.Size = new System.Drawing.Size(14, 15);
            this.windowSizeX.TabIndex = 3;
            this.windowSizeX.Text = "X";
            // 
            // groupBoxSound
            // 
            this.groupBoxSound.Controls.Add(this.groupBoxMSUSettings);
            this.groupBoxSound.Controls.Add(this.comboBoxSamples);
            this.groupBoxSound.Controls.Add(this.comboBoxFrequency);
            this.groupBoxSound.Controls.Add(this.checkBoxEnableMSU);
            this.groupBoxSound.Controls.Add(this.groupBoxAudioChannels);
            this.groupBoxSound.Controls.Add(this.labelAudioSamples);
            this.groupBoxSound.Controls.Add(this.labelAudioFrequency);
            this.groupBoxSound.Location = new System.Drawing.Point(607, 66);
            this.groupBoxSound.Name = "groupBoxSound";
            this.groupBoxSound.Size = new System.Drawing.Size(202, 305);
            this.groupBoxSound.TabIndex = 8;
            this.groupBoxSound.TabStop = false;
                        this.groupBoxSound.Text = "音效設定";
            // 
            // groupBoxAudioChannels
            // 
            this.groupBoxAudioChannels.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.groupBoxAudioChannels.Controls.Add(this.radioButtonStereo);
            this.groupBoxAudioChannels.Controls.Add(this.radioButtonMono);
            this.groupBoxAudioChannels.Location = new System.Drawing.Point(6, 22);
            this.groupBoxAudioChannels.Name = "groupBoxAudioChannels";
            this.groupBoxAudioChannels.Size = new System.Drawing.Size(190, 54);
            this.groupBoxAudioChannels.TabIndex = 0;
            this.groupBoxAudioChannels.TabStop = false;
            this.groupBoxAudioChannels.Text = "聲道選擇";
            // 
            // groupBoxGameplay
            // 
            this.groupBoxGameplay.Controls.Add(this.linkLabelMajorFixes);
            this.groupBoxGameplay.Controls.Add(this.checkBoxCancelBird);
            this.groupBoxGameplay.Controls.Add(this.linkLabelMinorFixes);
            this.groupBoxGameplay.Controls.Add(this.checkBoxMajorFixes);
            this.groupBoxGameplay.Controls.Add(this.checkBoxLargerWallet);
            this.groupBoxGameplay.Controls.Add(this.checkBoxMoreBombs);
            this.groupBoxGameplay.Controls.Add(this.checkBoxMiscFixes);
            this.groupBoxGameplay.Controls.Add(this.checkBoxMaxResources);
            this.groupBoxGameplay.Controls.Add(this.checkBoxIntroSkip);
            this.groupBoxGameplay.Controls.Add(this.checkBoxHeartBeep);
            this.groupBoxGameplay.Controls.Add(this.checkBoxSwordPots);
            this.groupBoxGameplay.Controls.Add(this.checkBoxSwordItems);
            this.groupBoxGameplay.Controls.Add(this.checkBoxMirrorDark);
            this.groupBoxGameplay.Controls.Add(this.checkBoxDashTurning);
            this.groupBoxGameplay.Controls.Add(this.checkBoxLRLimit);
            this.groupBoxGameplay.Controls.Add(this.checkBoxQuickSwitch);
            this.groupBoxGameplay.Location = new System.Drawing.Point(12, 35);
            this.groupBoxGameplay.Name = "groupBoxGameplay";
            this.groupBoxGameplay.Size = new System.Drawing.Size(202, 380);
            this.groupBoxGameplay.TabIndex = 4;
            this.groupBoxGameplay.TabStop = false;
            this.groupBoxGameplay.Text = "遊戲玩法";
            // 
            // linkLabelMajorFixes
            // 
            this.linkLabelMajorFixes.AutoSize = true;
            this.linkLabelMajorFixes.Location = new System.Drawing.Point(165, 327);
            this.linkLabelMajorFixes.Name = "linkLabelMajorFixes";
            this.linkLabelMajorFixes.Size = new System.Drawing.Size(12, 15);
            this.linkLabelMajorFixes.TabIndex = 9;
            this.linkLabelMajorFixes.TabStop = true;
            this.linkLabelMajorFixes.Text = "?";
            this.linkLabelMajorFixes.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel2_LinkClicked);
            // 
            // labelHoverNote
            // 
            this.labelHoverNote.Location = new System.Drawing.Point(6, 9);
            this.labelHoverNote.Name = "labelHoverNote";
            this.labelHoverNote.Size = new System.Drawing.Size(797, 23);
            this.labelHoverNote.TabIndex = 5;
            this.labelHoverNote.Text = "提示：將滑鼠游標停留在選項上方，即可查看各項設定的詳細功能說明。";
            this.labelHoverNote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelMSUCopy
            // 
            this.labelMSUCopy.Location = new System.Drawing.Point(12, 488);
            this.labelMSUCopy.Name = "labelMSUCopy";
            this.labelMSUCopy.Size = new System.Drawing.Size(797, 23);
            this.labelMSUCopy.TabIndex = 6;
            this.labelMSUCopy.Text = "正在複製 MSU 音軌檔案...";
            this.labelMSUCopy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelMSUCopy.Visible = false;
            // 
            // progressMSU
            // 
            this.progressMSU.Location = new System.Drawing.Point(15, 514);
            this.progressMSU.Name = "progressMSU";
            this.progressMSU.Size = new System.Drawing.Size(797, 23);
            this.progressMSU.TabIndex = 7;
            this.progressMSU.Visible = false;
            // 
            // labelLanguage
            // 
            this.labelLanguage.AutoSize = true;
            this.labelLanguage.Location = new System.Drawing.Point(8, 424);
            this.labelLanguage.Name = "labelLanguage";
            this.labelLanguage.Size = new System.Drawing.Size(62, 15);
            this.labelLanguage.TabIndex = 9;
            this.labelLanguage.Text = "遊戲語言：";
            // 
            // settingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(821, 619);
            this.Controls.Add(this.comboBoxLanguage);
            this.Controls.Add(this.labelLanguage);
            this.Controls.Add(this.buttonKeymapping);
            this.Controls.Add(this.progressMSU);
            this.Controls.Add(this.labelMSUCopy);
            this.Controls.Add(this.labelHoverNote);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonReset);
            this.Controls.Add(this.groupBoxGameplay);
            this.Controls.Add(this.groupBoxSound);
            this.Controls.Add(this.graphics);
            this.Controls.Add(this.general);
            this.Controls.Add(this.checkBoxEnableAudio);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "settingsForm";
            this.Padding = new System.Windows.Forms.Padding(6);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "設定";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.formClosing);
            this.general.ResumeLayout(false);
            this.general.PerformLayout();
            this.aspectRatio.ResumeLayout(false);
            this.aspectRatio.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericWindowScale)).EndInit();
            this.groupBoxMSUSettings.ResumeLayout(false);
            this.groupBoxMSUSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericMSUVolume)).EndInit();
            this.graphics.ResumeLayout(false);
            this.graphics.PerformLayout();
            this.fullscreenMode.ResumeLayout(false);
            this.fullscreenMode.PerformLayout();
            this.windowSize.ResumeLayout(false);
            this.windowSize.PerformLayout();
            this.groupBoxSound.ResumeLayout(false);
            this.groupBoxSound.PerformLayout();
            this.groupBoxAudioChannels.ResumeLayout(false);
            this.groupBoxAudioChannels.PerformLayout();
            this.groupBoxGameplay.ResumeLayout(false);
            this.groupBoxGameplay.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private GroupBox general;
        private CheckBox autosaveCheck;
        private ToolTip toolTip1;
        private GroupBox aspectRatio;
        private RadioButton steamdeck;
        private RadioButton widescreen;
        private RadioButton normal;
        private CheckBox performance;
        private CheckBox noVisualFixes;
        private CheckBox unchangedSprites;
        private CheckBox disableFrameDelay;
        private GroupBox graphics;
        private RadioButton windowAuto;
        private GroupBox windowSize;
        private TextBox width;
        private RadioButton customSize;
        private TextBox height;
        private Label windowSizeX;
        private GroupBox fullscreenMode;
        private RadioButton radioFullscreenMode;
        private RadioButton radioFullscreen;
        private RadioButton radioWindowed;
        private NumericUpDown numericWindowScale;
        private Label labelScale;
        private CheckBox checkPPU;
        private CheckBox checkMode7;
        private CheckBox checkStretch;
        private Label labelRenderMethod;
        private ComboBox comboRenderMethod;
        private CheckBox checkLinearFiltering;
        private CheckBox checkSpriteLimit;
        private CheckBox checkBoxShader;
        private CheckBox checkBoxCustomLinkSprites;
        private TextBox textBoxCustomLink;
        private Button buttonOpenSprites;
        private TextBox textBoxGLSLShader;
        private Button buttonOpenShader;
        private GroupBox groupBoxSound;
        private ComboBox comboBoxFrequency;
        private GroupBox groupBoxAudioChannels;
        private RadioButton radioButtonStereo;
        private RadioButton radioButtonMono;
        private Label labelAudioSamples;
        private Label labelAudioFrequency;
        private CheckBox checkBoxEnableAudio;
        private ComboBox comboBoxSamples;
        private NumericUpDown numericMSUVolume;
        private GroupBox groupBoxMSUSettings;
        private CheckBox checkBoxResumeMSU;
        private Label labelMSUVolume;
        private CheckBox checkBoxEnableMSU;
        private TextBox textBoxMSUDirectory;
        private Label labelMSUDirectory;
        private Button buttonMSUDirectory;
        private GroupBox groupBoxGameplay;
        private CheckBox checkBoxCancelBird;
        private CheckBox checkBoxMajorFixes;
        private CheckBox checkBoxMiscFixes;
        private CheckBox checkBoxLargerWallet;
        private CheckBox checkBoxMoreBombs;
        private CheckBox checkBoxMaxResources;
        private CheckBox checkBoxIntroSkip;
        private CheckBox checkBoxHeartBeep;
        private CheckBox checkBoxSwordPots;
        private CheckBox checkBoxSwordItems;
        private CheckBox checkBoxMirrorDark;
        private CheckBox checkBoxDashTurning;
        private CheckBox checkBoxLRLimit;
        private CheckBox checkBoxQuickSwitch;
        private Button buttonReset;
        private Button buttonSave;
        private Button buttonCancel;
        private CheckBox checkBoxExtend;
        private Label labelHoverNote;
        private ComboBox comboBoxMSU;
        private Label labelMSUVersion;
        private LinkLabel linkLabelCustomSprites;
        private LinkLabel linkLabelGLSLShaders;
        private Label labelMSUCopy;
        private ProgressBar progressMSU;
        private Button buttonKeymapping;
        private LinkLabel linkLabelMinorFixes;
        private LinkLabel linkLabelMajorFixes;
        private CheckBox checkBoxDimFlashing;
        private Label labelLanguage;
        private ComboBox comboBoxLanguage;
    }
}
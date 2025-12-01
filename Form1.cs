using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PathConverter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetFormIcon();

            // 设置窗体属性
            this.Text = "路径转换器";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new System.Drawing.Size(800, 450);

            // 实时转换
            txtInput.TextChanged += TxtInput_TextChanged;

            // 复制按钮点击事件
            btnCopy.Click += BtnCopy_Click;

            // 新增：清空按钮点击事件
            btnClear.Click += BtnClear_Click;  // 添加这行
        }

        private void TxtInput_TextChanged(object sender, EventArgs e)
        {
            // 实时将反斜杠转换为正斜杠
            txtOutput.Text = txtInput.Text.Replace('\\', '/');
        }

        private void BtnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtOutput.Text))
            {
                Clipboard.SetText(txtOutput.Text);
                // MessageBox.Show("已复制到剪贴板！", "成功",
                    // MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("没有内容可复制！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SetFormIcon()
        {
            try
            {
                // 从嵌入资源加载图标
                var assembly = System.Reflection.Assembly.GetExecutingAssembly();
                var resourceName = "PathConverter.favicon.ico"; // 格式: 命名空间.文件名

                using (var stream = assembly.GetManifestResourceStream(resourceName))
                {
                    if (stream != null)
                    {
                        this.Icon = new Icon(stream);
                    }
                    else
                    {
                        // 如果找不到资源，尝试其他方法
                        System.Diagnostics.Debug.WriteLine("找不到嵌入的图标资源");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("图标加载失败: " + ex.Message);
            }
        }

        // 新增：清空按钮点击事件处理方法
        private void BtnClear_Click(object sender, EventArgs e)
        {
            // 清空输入框
            txtInput.Text = string.Empty;

            // 由于 TextChanged 事件会自动触发，输出框也会被清空
            // 可以添加可选的声音或视觉反馈
            txtInput.Focus();  // 将焦点设置回输入框
        }
    }
}

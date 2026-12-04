using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace EventParticipantSystem
{
    public partial class Form1 : Form
    {
        // 본인 MySQL 환경에 맞게 uid / pwd 를 확인하세요.
        private readonly string connStr =
            "Server=localhost;Database=EventDB;Uid=root;Pwd=1234;Charset=utf8mb4;";

        private int selectedId = -1;

        public Form1()
        {
            InitializeComponent();
            InitializeControlsAndEvents();
        }

        private void InitializeControlsAndEvents()
        {
            this.Load += Form1_Load;

            if (cboStatus.Items.Count == 0)
            {
                cboStatus.Items.AddRange(new object[] { "참가", "불참" });
            }
            if (cboStatus.SelectedIndex < 0 && cboStatus.Items.Count > 0)
            {
                cboStatus.SelectedIndex = 0;
            }

            ListView lv = GetEventListView();
            if (lv != null)
            {
                lv.View = View.Details;
                lv.FullRowSelect = true;
                lv.GridLines = true;
                lv.MultiSelect = false;

                if (lv.Columns.Count == 0)
                {
                    lv.Columns.Add("참가자", 120);
                    lv.Columns.Add("학과", 125);
                    lv.Columns.Add("행사명", 155);
                    lv.Columns.Add("상태", 100);
                }

                lv.SelectedIndexChanged -= IvEvent_SelectedIndexChanged;
                lv.SelectedIndexChanged += IvEvent_SelectedIndexChanged;
            }

            btnInsert.Click -= btnInsert_Click;
            btnInsert.Click += btnInsert_Click;

            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;

            btnLoad.Click -= btnLoad_Click;
            btnLoad.Click += btnLoad_Click;
        }

        private ListView GetEventListView()
        {
            if (this.Controls.Find("IvEvent", true).Length > 0 &&
                this.Controls.Find("IvEvent", true)[0] is ListView lv1)
            {
                return lv1;
            }
            if (this.Controls.Find("lvEvent", true).Length > 0 &&
                this.Controls.Find("lvEvent", true)[0] is ListView lv2)
            {
                return lv2;
            }
            return null;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadEventMembers();
        }

        // 요구사항 6: 참가자명과 행사명이 입력되지 않은 경우 등록하지 않음
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("참가자명을 입력하세요.", "입력 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEvent.Text))
            {
                MessageBox.Show("행사명을 입력하세요.", "입력 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEvent.Focus();
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtDept.Clear();
            txtEvent.Clear();
            if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0;
            selectedId = -1;
            txtName.Focus();
        }

        // 2. 등록 (INSERT)
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string sql = @"INSERT INTO EventMember (name, dept, event_name, status)
                           VALUES (@name, @dept, @event_name, @status);";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@dept", txtDept.Text.Trim());
                    cmd.Parameters.AddWithValue("@event_name", txtEvent.Text.Trim());
                    cmd.Parameters.AddWithValue("@status", cboStatus.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("참가자 정보가 등록되었습니다.", "등록 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEventMembers();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("등록 중 오류가 발생했습니다.\n" + ex.Message, "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. 전체조회 (SELECT)
        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadEventMembers();
        }

        private void LoadEventMembers()
        {
            ListView lv = GetEventListView();
            if (lv == null) return;

            string sql = @"SELECT id, name, dept, event_name, status
                           FROM EventMember
                           ORDER BY id DESC;";

            try
            {
                lv.Items.Clear();
                selectedId = -1;

                using (MySqlConnection conn = new MySqlConnection(connStr))
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32("id");
                            string name = reader["name"]?.ToString() ?? "";
                            string dept = reader["dept"]?.ToString() ?? "";
                            string eventName = reader["event_name"]?.ToString() ?? "";
                            string status = reader["status"]?.ToString() ?? "";

                            ListViewItem item = new ListViewItem(name);
                            item.SubItems.Add(dept);
                            item.SubItems.Add(eventName);
                            item.SubItems.Add(status);
                            item.Tag = id;

                            lv.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("조회 중 오류가 발생했습니다.\n" + ex.Message, "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ListView 항목 선택 시 입력 컨트롤에 반영
        private void IvEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListView lv = GetEventListView();
            if (lv == null || lv.SelectedItems.Count == 0) return;

            ListViewItem item = lv.SelectedItems[0];
            if (item.Tag != null && int.TryParse(item.Tag.ToString(), out int id))
            {
                selectedId = id;
            }

            txtName.Text = item.SubItems[0].Text;
            txtDept.Text = item.SubItems[1].Text;
            txtEvent.Text = item.SubItems[2].Text;
            cboStatus.Text = item.SubItems[3].Text;
        }

        // 4. 선택 항목 수정 (UPDATE)
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("수정할 참가자 항목을 목록에서 먼저 선택하세요.", "선택 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            string sql = @"UPDATE EventMember
                           SET name = @name,
                               dept = @dept,
                               event_name = @event_name,
                               status = @status
                           WHERE id = @id;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@dept", txtDept.Text.Trim());
                    cmd.Parameters.AddWithValue("@event_name", txtEvent.Text.Trim());
                    cmd.Parameters.AddWithValue("@status", cboStatus.Text);
                    cmd.Parameters.AddWithValue("@id", selectedId);

                    conn.Open();
                    int affected = cmd.ExecuteNonQuery();

                    if (affected > 0)
                    {
                        MessageBox.Show("선택한 참가자 정보가 수정되었습니다.", "수정 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEventMembers();
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show("수정할 대상을 찾지 못했습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("수정 중 오류가 발생했습니다.\n" + ex.Message, "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 5. 선택 항목 삭제 (DELETE)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("삭제할 참가자 항목을 목록에서 먼저 선택하세요.", "선택 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "선택한 참가자 정보를 삭제하시겠습니까?",
                "삭제 확인",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            string sql = "DELETE FROM EventMember WHERE id = @id;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedId);

                    conn.Open();
                    int affected = cmd.ExecuteNonQuery();

                    if (affected > 0)
                    {
                        MessageBox.Show("선택한 참가자 정보가 삭제되었습니다.", "삭제 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEventMembers();
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show("삭제할 대상을 찾지 못했습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("삭제 중 오류가 발생했습니다.\n" + ex.Message, "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
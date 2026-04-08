using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoPackTest
{
    public partial class Form1 : Form
    {
        private WebSocketClient _webWebSocket;

        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            _webWebSocket = new WebSocketClient();

            if (!await _webWebSocket.InitializeAsync())
            {
                MessageBox.Show("포장기 제어 서버에 접속 실패. 해당 제어 프로그램을 확인하십시오");
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            bool bReject = false;
            //bReject : false - 박스 포장 처리 
            //bReject : true -  박스 제외 하기 : 고속화 라인에서 해당 박스 제외 처리
            //리젝처리 하는 경우는 운송장이 취소 되었거나 했을때 제외 시켜서 박스에 운송장을 붙이기 전에 
            //라인에서 제외 시키는 경우에 사용 합니다.

            string sku_id = "123456789"; // 상품 바코드
            string l_id = "123456789"; //출고 번호
            string o_id = "987654321"; //주문번호
            string lc_id = "DHL"; //택배회사 코드

            //오르스마트는 합포에서 사용 할 때 sku_id 과 l_id에 택배운송장 번호 사용
            //sku_id : 택배 운송장 번호
            //l_id : 택배 운송장 번호
            //o_id : 주문번호, 택배 운송장 발행 되기 전에 사용하는 주문번호로 사용
            //lc_id : 택배회사 코드, 택배사 코드 없으면 고객사코드로 사용

            //bReject 이 값은 고속화 라인 WCS에게 어떻게 처리 할지 알려 주는 값
            var result = await _webWebSocket.SendPrintData(sku_id, l_id, o_id, lc_id, bReject);

            //WCS에서 처리 결과
            if (result)
            {
                //전송 성공

            }
            else
            {
                //전송 실패
                Debug.WriteLine("[리첵서버 전송 실패]");
            }

        }


        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            //프로그램 종료 할때 웹소켓 정리
            _webWebSocket?.Dispose();
        }
    }
}

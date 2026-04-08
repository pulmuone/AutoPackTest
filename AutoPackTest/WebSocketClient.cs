using Newtonsoft.Json;
using System;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AutoPackTest
{
    public class WebSocketClient : IDisposable
    {
        private ClientWebSocket _ws;
        private CancellationTokenSource _cts;
        private bool _disposed;

        public WebSocketClient()
        {
            _ws = new ClientWebSocket();
            _cts = new CancellationTokenSource();
        }

        public async Task<bool> InitializeAsync()
        {
            try
            {
                //고속화라인 WCS서버 웹소켓 주소 ws://127.0.0.1:8064/AutoPack
                //고속화라인과 같은 pc에 있으면 아래와 같이 사용
                //다른 pc에서 고속화 라인 웹소켓으로 통신하려면
                //고속화 라인 pc 에서 방화벽을 열어야 합니다. 
                /*
                 * [방화벽 추가]
                   - PowerShell(관리자 권한)에서:
                   -이렇게 하면 외부에서 TCP 8064 포트로 접근할 수 있습니다.
                    New-NetFirewallRule -DisplayName "WCS Port 8064" -Direction Inbound -Protocol TCP -LocalPort 8064 -Action Allow
                 */
                var uri = new Uri("ws://127.0.0.1:8064/AutoPack");

                if (_ws != null)
                {
                    await _ws.ConnectAsync(uri, _cts.Token).ConfigureAwait(false);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private async Task<bool> SendAsync(object payload, string logTitle = "[Send Data]")
        {
            try
            {
                if (_ws.State != WebSocketState.Open)
                {
                    //고속화라인 WCS서버 웹소켓 주소 ws://127.0.0.1:8064/AutoPack
                    await _ws.ConnectAsync(new Uri("ws://127.0.0.1:8064/AutoPack"), _cts.Token).ConfigureAwait(false);
                }

                var json = JsonConvert.SerializeObject(payload);
                var buffer = Encoding.UTF8.GetBytes(json);

                await _ws.SendAsync(
                    new ArraySegment<byte>(buffer),
                    WebSocketMessageType.Text,
                    true,
                    _cts.Token
                ).ConfigureAwait(false);

                return true;
            }
            catch
            {
                return false;
            }
        }

        #region ==== 송신 메서드 ====

        public Task<bool> SendPrintData(string sku_id, string l_id, string o_id, string lc_id, bool reject = false)
        {
            return SendAsync(
                new { code = reject ? 1 : 0, msg = "", data = new { sku_id, l_id, o_id, lc_id } },
                "[Send Data Pre Print]");
        }

        #endregion

        #region ==== 수신 처리 ====

        //private async Task ReceiveLoopAsync()
        //{
        //    var buffer = new byte[4096];

        //    try
        //    {
        //        while (_ws.State == WebSocketState.Open && !_cts.Token.IsCancellationRequested)
        //        {
        //            var result = await _ws.ReceiveAsync(new ArraySegment<byte>(buffer), _cts.Token).ConfigureAwait(false);

        //            if (result.MessageType == WebSocketMessageType.Close)
        //            {
        //                await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Server closed", _cts.Token).ConfigureAwait(false);
        //                break;
        //            }

        //            var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
        //            ReceiveData(message);
        //        }
        //    }
        //    catch
        //    {
        //    }
        //    finally
        //    {
        //        DisConnectServer();
        //    }
        //}

        

        #endregion

        private async Task DisposeInternalAsync()
        {
            if (_disposed) return;
            _disposed = true;

            try
            {
                if (_cts != null && !_cts.IsCancellationRequested)
                {
                    _cts.Cancel();
                }

                if (_ws != null &&
                    (_ws.State == WebSocketState.Open || _ws.State == WebSocketState.CloseReceived))
                {
                    await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Dispose", CancellationToken.None)
                             .ConfigureAwait(false);
                }
            }
            catch
            {
            }
            finally
            {
                if (_ws != null)
                {
                    _ws.Dispose();
                    _ws = null;
                }

                if (_cts != null)
                {
                    _cts.Dispose();
                    _cts = null;
                }
            }
        }

        //프로그램 종료 할때 웹소켓 리소스 정리
        public void Dispose()
        {
            DisposeInternalAsync().GetAwaiter().GetResult();
            GC.SuppressFinalize(this);
        }
    }
}

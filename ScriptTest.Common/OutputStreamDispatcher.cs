using System;
using System.Collections.Generic;
using System.IO;


namespace ScriptTest.Common
{
    /// <summary>
    /// 標準出力、標準入力をどこかの出力へ転送するためのクラス。
    /// </summary>
    /// <remarks>ScriptEngineの出力先をディスパッチするために使用する。</remarks>
    public sealed class OutputStreamDispatcher : System.IO.Stream
    {
        private bool isDisposed = false;

        private byte[] internalBuffer;

        private int dataLen;

        private byte lastByte;

        public OutputStreamDispatcher(Action<string> outputProc) 
            : this(outputProc, System.Text.Encoding.UTF8)
        {
        }

        public OutputStreamDispatcher(Action<string> outputProc, System.Text.Encoding encoding)
        {
            Encoding = encoding;
            OutputProc = outputProc;
            internalBuffer = new byte[512];
            dataLen = 0;
            lastByte = (byte)('\0');
        }

        /// <summary>
        /// ファイナライザ
        /// </summary>
        ~OutputStreamDispatcher() => Dispose(false);

        /// <summary>
        /// オブジェクトのリソースを破棄する
        /// </summary>
        /// <param name="isDisposing">Dispose()からの呼び出しの場合にはtrue, それ以外はfalse.</param>
        protected override void Dispose(bool isDisposing)
        {
            if (isDisposed)
            {
                return;
            }

            base.Dispose(isDisposing);

            if (isDisposing)
            {
            }
            isDisposed = true;
        }

        public override void Flush()
        {
            var s = Encoding.GetString(internalBuffer, 0, dataLen);
            OutputProc(s);
            dataLen = 0; // リセット
            lastByte = (byte)('\0');
        }

        private Action<string> OutputProc { get; }

        public override int Read(byte[] buffer, int offset, int count)
            => throw new NotSupportedException("Read operation not supported.");

        public override long Seek(long offset, SeekOrigin origin)
            => throw new NotSupportedException("Seek operation not supported.");

        public override void SetLength(long value)
            => throw new NotSupportedException("SetLength operation not supported.");

        /// <summary>
        /// 出力する
        /// </summary>
        /// <param name="buffer">バッファー</param>
        /// <param name="offset">オフセット</param>
        /// <param name="count">カウント</param>
        public override void Write(byte[] buffer, int offset, int count)
        {
            // unsafeでポインター使うと早いんだろうけどそこまではやらん。
            int index = offset;
            for (int i = 0; i < count; i++, index++)
            {
                var b = buffer[index];

                internalBuffer[dataLen] = b;
                dataLen++;

                if ((b == '\n') // 改行
                    || (lastByte == '\r' && b != '\n') // CRのみの世界
                    || (dataLen >= internalBuffer.Length)) // バッファーがいっぱい
                {
                    var s = Encoding.GetString(internalBuffer, 0, dataLen);
                    OutputProc(s);
                    dataLen = 0; // リセット
                    lastByte = (byte)('\0');
                }
                else
                {
                    lastByte = b;
                }
            }
        }

        /// <summary>
        /// エンコーディング
        /// </summary>
        public System.Text.Encoding Encoding { get; }

        public override bool CanRead { get => false; }

        public override bool CanSeek { get => false; }

        public override bool CanWrite { get => true; }

        public override long Length { get => 0; }

        public override long Position {
            get => 0;
            set {
                // do nothing.
            }
        }
    }
}

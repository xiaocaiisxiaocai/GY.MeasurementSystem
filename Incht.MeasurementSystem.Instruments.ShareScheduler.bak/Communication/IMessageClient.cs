using System;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication
{
    public interface IMessageClient
    {
        string ClientID { get; }
        Action<int, IMessageClient, string, string, string> CommandCallBack { get; set; }
        string IP { get; }
        int Port { get; }
        string SenderID { get; }
        bool RespondCommand(string msgID);
        bool CommandReturn(string msgID, CommandResult result);
        bool IsOnLine();
        void QueryCommand<T>(string command, T param, Action<CommandResult> callback, int tryCount, int waitResult) where T : class, new();
        CommandResult SendCommand<T>(string command, T param, int tryCount = 1, int waitResult = 0) where T : class, new();
        CommandResult SendMessage(string message);
    }
}
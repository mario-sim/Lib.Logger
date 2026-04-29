using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using NLog;
namespace Lib.Logger {
	public static class TLoggerContainer {
		private static string m_fileConfig = "";
		public static NLog.Logger NLogger = null;
		static NLog.LogLevel VerbousLevelToLogLevel(EVerbousLevel value) {
			if (value == EVerbousLevel.Fatal)
				return LogLevel.Fatal;
			if (value == EVerbousLevel.Error)
				return LogLevel.Error;
			if (value == EVerbousLevel.Warn)
				return LogLevel.Warn;
			if (value == EVerbousLevel.Info)
				return LogLevel.Info;
			if (value == EVerbousLevel.Debug)
				return LogLevel.Debug;
			if (value == EVerbousLevel.Trace)
				return LogLevel.Trace;
			return LogLevel.Off;
		}
		static EVerbousLevel LogLevelToVerbousLevel(NLog.LogLevel value) {
			if (value == LogLevel.Fatal)
				return EVerbousLevel.Fatal;
			if (value == LogLevel.Error)
				return EVerbousLevel.Error;
			if (value == LogLevel.Warn)
				return EVerbousLevel.Warn;
			if (value == LogLevel.Info)
				return EVerbousLevel.Info;
			if (value == LogLevel.Debug)
				return EVerbousLevel.Debug;
			if (value == LogLevel.Trace)
				return EVerbousLevel.Trace;
			//				if (value == LogLevel.Off)
			return EVerbousLevel.None;
		}
		public static EVerbousLevel VerbousLevel {
			get { return LogLevelToVerbousLevel(NLog.LogManager.GlobalThreshold); }
			set { NLog.LogManager.GlobalThreshold = VerbousLevelToLogLevel(value); }
		}
		public static void Init([Localizable(false)] string sConfig) {
			/*NLog.LogManager.Setup().LoadConfigurationFromFile(sConfig);
			NLog.LogManager.LogFactory.Setup().LoadConfigurationFromFile(sConfig);
			NLog.LogManager.Configuration = new NLog.Config.XmlLoggingConfiguration(sConfig);*/
			try {
				if (m_fileConfig != sConfig)
					NLog.LogManager.Setup().LoadConfigurationFromFile(sConfig);
				LogLevel vl = NLog.LogManager.GlobalThreshold;
				NLog.LogManager.GlobalThreshold = LogLevel.Debug;
				if (NLogger == null) {
					NLogger = NLog.LogManager.GetLogger("Lib.Logger");
					if (NLogger == null) {
						NLogger = NLog.LogManager.GetCurrentClassLogger();
						NLogger?.Log(LogMsg(NLog.LogLevel.Error, "Logger.CSV",
							string.Format("{0} [{1}]", NLogger.Name, NLogger.GetHashCode()),
							string.Format("Запуск неудачен [{0}]", sConfig), null));
					}
					else {
						NLogger.Log(LogMsg(NLog.LogLevel.Info, "Logger.CSV",
							NLogger.Name, string.Format("Система запущена [{0}]", sConfig), null));
					}
				}
				else {
					NLog.Logger nlogger = NLog.LogManager.GetLogger("Lib.Logger");
					if (nlogger == NLogger) {
						if (m_fileConfig != sConfig) {
							NLogger.Log(LogMsg(NLog.LogLevel.Info, "Logger.CSV",
								NLogger.Name, string.Format("Смена конфигурации [{0} => {1}]", m_fileConfig, sConfig)));
							m_fileConfig = sConfig;
						}
					}
					else
					{
						NLogger = nlogger;
						if (m_fileConfig != sConfig) {
							NLogger.Log(LogMsg(NLog.LogLevel.Info, "Logger.CSV",
								NLogger.Name, string.Format("Смена конфигурации [{0} => {1}]", m_fileConfig, sConfig)));
							m_fileConfig = sConfig;
						}
						NLogger.Log(LogMsg(NLog.LogLevel.Info, "Logger.CSV",
							NLogger.Name, "Новый экземпляр логера"));
					}
				}
				NLog.LogManager.GlobalThreshold = vl;
			}
			catch (System.IO.FileNotFoundException ex) {
				NLogger = NLog.LogManager.GetCurrentClassLogger();
				NLogger?.Log(LogMsg(NLog.LogLevel.Fatal, "TLoggerCSV",
					string.Format("{0} [{1}]", NLogger.Name, NLogger.GetHashCode()),
					string.Format("Запуск неудачен {1}[{0}]", sConfig, "Lib.Logger"), ex));
			}
		}
		public static NLog.LogEventInfo Trace([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			return LogMsg(NLog.LogLevel.Trace, actor, action, message, exception);
		}
		public static NLog.LogEventInfo Debug([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			return LogMsg(NLog.LogLevel.Debug, actor, action, message, exception);
		}
		public static NLog.LogEventInfo Info([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			return LogMsg(NLog.LogLevel.Info, actor, action, message, exception);
		}
		public static NLog.LogEventInfo Warn([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			return LogMsg(NLog.LogLevel.Warn, actor, action, message, exception);
		}
		public static NLog.LogEventInfo Error([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			return LogMsg(NLog.LogLevel.Error, actor, action, message, exception);
		}
		public static NLog.LogEventInfo Fatal([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			return LogMsg(NLog.LogLevel.Fatal, actor, action, message, exception);
		}
		public static NLog.LogEventInfo LogMsgForWG(NLog.LogLevel level,
			[Localizable(false)] string actor,
			[Localizable(false)] string action,
			[Localizable(false)] string message,
			Exception exception = null) {
			return LogMsg(level, actor, action, message, exception);
		}
		private static NLog.LogEventInfo LogMsg(
			NLog.LogLevel level,
			[Localizable(false)] string actor,
			[Localizable(false)] string action,
			[Localizable(false)] string message,
			Exception exception = null) {
			if (NLogger == null) {
				return NLog.LogEventInfo.CreateNullEvent();
			}
			//			NLog.LogLevel lvl = VerbousLevelToLogLevel(level);
			NLog.LogEventInfo theEvent = new NLog.LogEventInfo(level, NLogger?.Name, message);
			theEvent.Properties["actor"] = actor;
			theEvent.Properties["action"] = action;
			theEvent.Exception = exception;
			return theEvent;
		}
		private static void ForceLogMsg(
			NLog.LogLevel level,
			[Localizable(false)] string actor,
			[Localizable(false)] string action,
			[Localizable(false)] string message,
			Exception exception = null) {
			NLog.LogEventInfo theEvent =new NLog.LogEventInfo(level, NLogger?.Name, message);
			theEvent.Properties["actor"] = actor;
			theEvent.Properties["action"] = action;
			theEvent.Exception = exception;
			LogLevel vl = NLog.LogManager.GlobalThreshold;
			NLog.LogManager.GlobalThreshold = level;
			if (NLogger == null)
				NLog.LogManager.GetCurrentClassLogger()?.Log(theEvent);
			else
				NLogger.Log(theEvent);
			NLog.LogManager.GlobalThreshold = vl;
		}
		public static void LogTrace([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			ForceLogMsg(LogLevel.Trace, actor, action, message, exception);
		}
		public static void LogDebug([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			ForceLogMsg(LogLevel.Debug, actor, action, message, exception);
		}
		public static void LogInfo([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			ForceLogMsg(LogLevel.Info, actor, action, message, exception);
		}
		public static void LogWarn([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			ForceLogMsg(LogLevel.Warn, actor, action, message, exception);
		}
		public static void LogError([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			ForceLogMsg(LogLevel.Error, actor, action, message, exception);
		}
		public static void LogFatal([Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message, Exception exception = null) {
			ForceLogMsg(LogLevel.Fatal, actor, action, message, exception);
		}
		/*
		public static void PragmaLogTrace([Localizable(false)] string config, [Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message) {
			EVerbousLevel vl = _verbousLevel;
			_verbousLevel = EVerbousLevel.Trace;
			Init(config);
			NLogger?.Log(LogMsg(EVerbousLevel.Trace, actor, action, message, null));
			_verbousLevel = vl;
		}
		public static void PragmaLogDebug([Localizable(false)] string config, [Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message) {
			EVerbousLevel vl = _verbousLevel;
			_verbousLevel = EVerbousLevel.Debug;
			Init(config);
			NLogger?.Log(LogMsg(EVerbousLevel.Debug, actor, action, message, null));
			_verbousLevel = vl;
		}
		public static void PragmaLogInfo([Localizable(false)] string config, [Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message) {
			EVerbousLevel vl = _verbousLevel;
			_verbousLevel = EVerbousLevel.Info;
			Init(config);
			NLogger?.Log(LogMsg(EVerbousLevel.Info, actor, action, message, null));
			_verbousLevel = vl;
		}
		public static void PragmaLogWarn([Localizable(false)] string config, [Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message) {
			EVerbousLevel vl = _verbousLevel;
			_verbousLevel = EVerbousLevel.Warn;
			Init(config);
			NLogger?.Log(LogMsg(EVerbousLevel.Warn, actor, action, message, null));
			_verbousLevel = vl;
		}
		public static void PragmaLogError([Localizable(false)] string config, [Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message) {
			EVerbousLevel vl = _verbousLevel;
			_verbousLevel = EVerbousLevel.Error;
			Init(config);
			NLogger?.Log(LogMsg(EVerbousLevel.Error, actor, action, message, null));
			_verbousLevel = vl;
		}
		public static void PragmaLogFatal([Localizable(false)] string config, [Localizable(false)] string actor, [Localizable(false)] string action, [Localizable(false)] string message) {
			EVerbousLevel vl = _verbousLevel;
			_verbousLevel = EVerbousLevel.Fatal;
			Init(config);
			NLogger?.Log(LogMsg(EVerbousLevel.Fatal, actor, action, message, null));
			_verbousLevel = vl;
		}
*/
	}
}

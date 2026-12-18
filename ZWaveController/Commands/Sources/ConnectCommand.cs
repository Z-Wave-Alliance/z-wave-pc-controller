// SPDX-License-Identifier: BSD-3-Clause
// SPDX-FileCopyrightText: Silicon Laboratories Inc. <https://www.silabs.com>
// SPDX-FileCopyrightText: Z-Wave Alliance <https://z-wavealliance.org>
﻿using System;
using System.Collections.Generic;
using Utils;
using ZWave.Enums;
using ZWaveController.Enums;
using ZWaveController.Interfaces;
using ZWaveController.Services;

namespace ZWaveController.Commands
{
    public class ConnectCommand : SourcesCommandBase
    {
        private List<IDataSource> _dataSources { get; set; }
        private LogBaseService _logger { get; set; }
        public ISenderHistoryService SenderHistoryService { get; set; }
        public IPredefinedPayloadsService PredefinedPayloadsService { get; set; }
        public ConnectCommand(IApplicationModel applicationModel, List<IDataSource> dataSources, LogBaseService logger) : base(applicationModel)
        {
            _dataSources = dataSources;
            _logger = logger;
            SenderHistoryService = new SenderHistoryService(ApplicationModel);
            PredefinedPayloadsService = new PredefinedPayloadsService(ApplicationModel);
        }

        /// <summary>Overrides default so the overlay shows what is running during Connect (device open, init, etc.).</summary>
        protected override string BusyMessage => "Connecting to Source";

        protected override void ExecuteInner(object param)
        {
            ApplicationModel.TraceCapture.TraceCaptureSettingsModel.WriteDefault();
            ApplicationModel.LastCommandExecutionResult = CommandExecutionResult.Failed;

            var selectedDataSource = param as IDataSource;
            if (selectedDataSource == null)
            {
                if (ApplicationModel.AppSettings.SourceOnStartup != null)
                {
                    selectedDataSource = ApplicationModel.AppSettings.SourceOnStartup;
                    ApplicationModel.AppSettings.SourceOnStartup = null;
                }
                else
                {
                    return;
                }
            }

            ApplicationModel.Invoke(() => ApplicationModel.SetBusyMessage("Connecting to " + selectedDataSource.SourceName + " ..."));

            if (ApplicationModel.DataSource != null &&
                ControllerSessionsContainer.ControllerSessions.ContainsKey(ApplicationModel.DataSource.SourceId))
            {
                ControllerSessionsContainer.Remove(ApplicationModel.DataSource.SourceId);
                ApplicationModel.DataSource = null;
            }

            IControllerSession controllerSession = ControllerSessionsContainer.
                ControllerSessionCreator.CreateControllerSession(selectedDataSource, ApplicationModel);
            controllerSession.Logger = _logger;
            controllerSession.Logger.Log($"Connecting to {selectedDataSource.SourceName} ...");
            controllerSession.SenderHistoryService = SenderHistoryService;
            controllerSession.PredefinedPayloadsService = PredefinedPayloadsService;
            if (ControllerSessionsContainer.Add(selectedDataSource.SourceId, controllerSession))
            {
                ApplicationModel.TraceCapture.Init(selectedDataSource.SourceId);
                if (TryConnect(controllerSession, selectedDataSource))
                {
                    ApplicationModel.LastCommandExecutionResult = CommandExecutionResult.OK;
                    controllerSession.Logger.LogOk($"Connected to {selectedDataSource.SourceName}");
                    if (ApplicationModel.AppSettings != null)
                    {
                        if (ApplicationModel.AppSettings.SaveLastUsedDeviceSecondary)
                        {
                            ApplicationModel.AppSettings.LastUsedDeviceAlt = selectedDataSource.SourceName;
                        }
                        else
                        {
                            ApplicationModel.AppSettings.LastUsedDevice = selectedDataSource.SourceName;
                        }
                        ApplicationModel.AppSettings.SaveSettings();
                    }
                    ApplicationModel.InitControllerSessionCommands();
                    ApplicationModel.NotifyControllerChanged(NotifyProperty.ToggleSource, new { SourceId = selectedDataSource.SourceId, IsActive = true });
                    controllerSession.SenderHistoryService.Load();
                    controllerSession.PredefinedPayloadsService.Initialize();
                }
                else
                {
                    controllerSession.Logger.LogFail($"Connect to {selectedDataSource.SourceName} Failed");
                }
            }
        }

        /// <summary>
        /// Connects the controller session to the data source and returns whether that succeeded. A session that could not be connected is removed
        /// from the sessions container again. An exception of the connect or of the removal is logged and counts as a failed connect, so that the
        /// data source can be connected again.
        /// </summary>
        private static bool TryConnect(IControllerSession controllerSession, IDataSource dataSource)
        {
            try
            {
                if (controllerSession.Connect(dataSource) == CommunicationStatuses.Done)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogException(controllerSession, $"Connect to {dataSource.SourceName}", ex);
            }

            try
            {
                ControllerSessionsContainer.Remove(dataSource.SourceId);
            }
            catch (Exception ex)
            {
                LogException(controllerSession, $"Disconnect from {dataSource.SourceName}", ex);

                // The container removes a session only after its disconnect returned.
                ControllerSessionsContainer.ControllerSessions.Remove(dataSource.SourceId);
            }

            return false;
        }

        private static void LogException(IControllerSession controllerSession, string action, Exception ex)
        {
            controllerSession.Logger.LogFail($"{action} threw {ex.GetType().Name}: {ex.Message}");
            ex.ToString()._DLOG();
        }
    }
}

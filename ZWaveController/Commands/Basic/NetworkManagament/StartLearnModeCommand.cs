// SPDX-License-Identifier: BSD-3-Clause
// SPDX-FileCopyrightText: Silicon Laboratories Inc. <https://www.silabs.com>
// SPDX-FileCopyrightText: Z-Wave Alliance <https://z-wavealliance.org>
﻿using ZWave.BasicApplication.Enums;
using ZWave.Enums;
using ZWaveController.Enums;
using ZWaveController.Interfaces;
using ZWaveController.Models;

namespace ZWaveController.Commands
{
    public class StartLearnModeCommand : NetworkManagamentCommandBase
    {
        public LearnModes LearnMode { get; private set; }
        public StartLearnModeCommand(IControllerSession controllerSession, LearnModes learnMode)
            : base(controllerSession)
        {
            IsCancelAtController = true;
            LearnMode = learnMode;
            Text = $"Start Learn mode {LearnMode.ToString()}";
        }

        protected override bool IsExecuteOnEndDeviceAlloved => true;

        protected override bool CanCancelAction(object param)
        {
            return true;
        }

        public override CommandTypes CommandType
        {
            get { return CommandTypes.CmdZWaveSetLearnMode; }
        }

        protected override void ExecuteInner(object param)
        {
            if (ControllerSession.SetLearnMode(LearnMode, out _token) == null)
            {
                // The Learn Mode did not start, so there is nothing that finished.
                ApplicationModel.LastCommandExecutionResult = CommandExecutionResult.Failed;

                return;
            }

            ApplicationModel.Invoke(() => ApplicationModel.NotifyControllerChanged(NotifyProperty.CommandSucceeded, new NotifyCommandData { CommandName = nameof(StartLearnModeCommand), Message = $"{LearnMode.ToString()} Mode Finished"}));
        }
    }
}

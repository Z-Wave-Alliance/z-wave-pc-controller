// SPDX-License-Identifier: BSD-3-Clause
// SPDX-FileCopyrightText: Silicon Laboratories Inc. <https://www.silabs.com>
// SPDX-FileCopyrightText: Z-Wave Alliance <https://z-wavealliance.org>
﻿using System.Collections.Generic;

namespace ZWaveController.Interfaces
{
    public interface INodeInformationService
    {
        byte[] GetSelectedCommandClasses();
        byte[] GetDefaultCommandClasses();

        /// <summary>
        /// The given Command Classes with the Security 0 and the Security 2 Command Class, each only if the node has it, as
        /// the last supported Command Classes: At the end of the list, or in front of the Command Class mark, which starts
        /// the controlled Command Classes.
        /// </summary>
        byte[] PlaceSecurityCommandClasses(byte[] commandClasses, bool hasSecurity0, bool hasSecurity2);
    }
}

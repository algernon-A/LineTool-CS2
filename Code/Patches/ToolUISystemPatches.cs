// <copyright file="ToolUISystemPatches.cs" company="algernon (K. Algernon A. Sheppard)">
// Copyright (c) algernon (K. Algernon A. Sheppard). All rights reserved.
// Licensed under the Apache Licence, Version 2.0 (the "License"); you may not use this file except in compliance with the License.
// See LICENSE.txt file in the project root for full license information.
// </copyright>

namespace LineTool
{
    using Colossal.UI.Binding;
    using Game;
    using Game.Tools;
    using Game.UI.InGame;
    using HarmonyLib;
    using static Game.GameModeExtensions;

    /// <summary>
    /// Harmony patches for <see cref="ToolUISystem"/> to ensure visibility of tree age selection buttons when Line Tool is active.
    /// </summary>
    [HarmonyPatch(typeof(ToolUISystem))]
    internal static class ToolUISystemPatches
    {
        /// <summary>
        /// Harmony postfix for <c>ToolUISystem.Apply</c> to ensure that tree age selection controls remain visible if Line Tool is selected (and the selected prefab is a tree).
        /// </summary>
        /// <param name="__result">Original method result.</param>
        [HarmonyPatch("AllowAge")]
        [HarmonyPostfix]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1313:Parameter names should begin with lower-case letter", Justification = "Harmony patching syntax")]
        internal static void ApplyPostfix(ref bool __result)
        {
            // Check if we're in-game and Line Tool is active.
            if (LineToolSystem.Instance.World.GetOrCreateSystemManaged<ToolSystem>() is ToolSystem toolSystem && toolSystem.actionMode.IsGame())
            {
                // Check if a tree is currently selected.
                if (toolSystem.activeTool is LineToolSystem lineToolSystem && lineToolSystem.TreeSelected)
                {
                    __result = true;
                }
            }
        }
    }
}

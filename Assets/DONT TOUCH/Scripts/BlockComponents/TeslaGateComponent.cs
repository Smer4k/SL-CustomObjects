using System.Collections.Generic;
using DONT_TOUCH.Enums;
using DONT_TOUCH.Scripts.BlockSerialization;
using UnityEngine;

namespace DONT_TOUCH.Scripts.BlockComponents
{
	[ExecuteInEditMode, SelectionBase]
	public sealed class TeslaGateComponent : SchematicBlock
	{
		public override bool RequiredUniqName { get; } = true;
		public override BlockType BlockType => BlockType.TeslaGate;

		public override void Compile(SchematicBlockData block)
		{
			block.Properties = new Dictionary<string, object>();
			base.Compile(block);
		}

		public override void Decompile(ref GameObject gameObject, SchematicBlockData block, Transform parent)
		{
			TeslaGateComponent teslaGate = Create<TeslaGateComponent>("Assets/DONT TOUCH/Tesla gate/Prefabs/Tesla Gate Rework.prefab");
			gameObject = teslaGate.gameObject;
			base.Decompile(ref gameObject, block, parent);
		}
	}
}

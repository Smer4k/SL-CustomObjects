using System;
using System.Collections.Generic;
using DONT_TOUCH.Enums;
using DONT_TOUCH.Scripts.BlockSerialization;
using UnityEngine;

namespace DONT_TOUCH.Scripts.BlockComponents
{
	[ExecuteInEditMode, SelectionBase]
	public sealed class ElevatorDoorComponent : SchematicBlock
	{
		public override bool RequiredUniqName { get; } = true;
		public override BlockType BlockType => BlockType.ElevatorDoor;
		public string Id;
		public ElevatorComponent ElevatorChamber;
		public bool IsOpen;

		private void Update()
		{
			if (string.IsNullOrEmpty(Id))
				Id = Guid.NewGuid().ToString("N").Substring(0, 8);
			if (ElevatorChamber == null)
				throw new InvalidOperationException($"Elevator door '{name}' must reference an ElevatorComponent.");
		}

		public override void Compile(SchematicBlockData block)
		{
			if (string.IsNullOrEmpty(Id))
				Id = Guid.NewGuid().ToString("N").Substring(0, 8);

			block.Properties = new Dictionary<string, object>
			{
				{ "Id", Id },
				{ "ElevatorId", ElevatorChamber.Id },
				{ nameof(IsOpen), IsOpen },
			};
			base.Compile(block);
		}

		public override void Decompile(ref GameObject gameObject, SchematicBlockData block, Transform parent)
		{
			ElevatorDoorComponent door = Create<ElevatorDoorComponent>(
				"Assets/Resources/Blocks/Elevator/ElevatorDoor.prefab");
			gameObject = door.gameObject;
			door.Id = block.Properties.TryGetValue("Id", out object id) ? Convert.ToString(id) : block.Name;
			door.IsOpen = block.Properties.TryGetValue(nameof(IsOpen), out object isOpen) && Convert.ToBoolean(isOpen);
			base.Decompile(ref gameObject, block, parent);
		}

	}
}

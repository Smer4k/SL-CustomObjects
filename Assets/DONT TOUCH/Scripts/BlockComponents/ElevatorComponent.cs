using System;
using System.Collections.Generic;
using DONT_TOUCH.Enums;
using DONT_TOUCH.Scripts.BlockSerialization;
using UnityEngine;

namespace DONT_TOUCH.Scripts.BlockComponents
{
	[ExecuteInEditMode, SelectionBase]
	public sealed class ElevatorComponent : SchematicBlock
	{
		public override bool RequiredUniqName { get; } = true;
		public override BlockType BlockType => BlockType.Elevator;
		public string Id;
		public string ElevatorName;
		public ElevatorDoorComponent TopElevatorDoor;
		public ElevatorDoorComponent BottomElevatorDoor;

		public override void Compile(SchematicBlockData block)
		{
			if (string.IsNullOrEmpty(Id)) Id = Guid.NewGuid().ToString("N").Substring(0, 8);
			ElevatorDoorComponent bottom = BottomElevatorDoor;
			if (TopElevatorDoor == null || bottom == null)
				throw new InvalidOperationException($"Elevator '{name}' must reference both top and bottom ElevatorDoorComponents.");
			if (string.IsNullOrEmpty(TopElevatorDoor.Id)) TopElevatorDoor.Id = Guid.NewGuid().ToString("N").Substring(0, 8);
			if (string.IsNullOrEmpty(bottom.Id)) bottom.Id = Guid.NewGuid().ToString("N").Substring(0, 8);

			block.Properties = new Dictionary<string, object>
			{
				{ "Id", Id },
				{ "ElevatorName", string.IsNullOrWhiteSpace(ElevatorName) ? name : ElevatorName },
				{ "TopElevatorDoorId", TopElevatorDoor.Id },
				{ "BottomElevatorDoorId", bottom.Id },
			};
			base.Compile(block);
		}

		public override void Decompile(ref GameObject gameObject, SchematicBlockData block, Transform parent)
		{
			ElevatorComponent elevator = Create<ElevatorComponent>(
				"Assets/Resources/Blocks/Elevator/ElevatorChamber.prefab");
			gameObject = elevator.gameObject;
			base.Decompile(ref gameObject, block, parent);
		}

	}
}

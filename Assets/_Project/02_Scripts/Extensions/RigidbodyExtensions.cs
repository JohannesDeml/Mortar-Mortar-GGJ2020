// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RigidbodyExtensions.cs" company="Supyrb">
//   Copyright (c) 2020 Supyrb. All rights reserved.
// </copyright>
// <author>
//   Johannes Deml
//   public@deml.io
// </author>
// --------------------------------------------------------------------------------------------------------------------

using UnityEngine;

public static class RigidbodyExtensions
{
	public static void Merge(this Rigidbody a, Rigidbody b)
	{
		if (b == null)
		{
			return;
		}
		
		var mass = a.mass + b.mass;
		var velocity = a.linearVelocity * (a.mass / mass) + b.linearVelocity * (b.mass / mass);
		var angularVelocity = a.angularVelocity * (a.mass / mass) + b.angularVelocity * (b.mass / mass);

		a.mass = mass;
		a.linearVelocity = velocity;
		a.angularVelocity = angularVelocity;
		a.ResetCenterOfMass();
	}
}
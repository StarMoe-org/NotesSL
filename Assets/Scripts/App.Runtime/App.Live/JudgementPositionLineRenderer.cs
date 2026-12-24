using System;
using UnityEngine;

namespace App.Live
{
	public class JudgementPositionLineRenderer : MonoBehaviour
	{
		[SerializeField]
		private LineRenderer _lineRenderer;

		[SerializeField]
		private Transform _lineCamera;

		[SerializeField]
		private Transform _tapAreaAnchor;

		[SerializeField]
		private float _leftEndPosX;

		[SerializeField]
		private float _rightEndPosX;

		private void Awake()
		{
			SetActive(active: false);
		}

		public void UpdateEndpointsViaCameraProjection(Vector3 startWorld, Vector3 endWorld)
		{
			Vector3 position = _lineCamera.position;
			Vector3 position2 = _tapAreaAnchor.position;
			Vector3 vector = ProjectToPlane(position, startWorld, position2.y);
			float leftEndPosX = _leftEndPosX;
			Vector3 vector2 = ProjectToPlane(position, endWorld, position2.y);
			LineRenderer lineRenderer = _lineRenderer;
			float rightEndPosX = _rightEndPosX;
			lineRenderer.useWorldSpace = true;
			_lineRenderer.SetPosition(0, new Vector3
			{
				x = leftEndPosX,
				y = vector.y,
				z = vector.z
			});
			_lineRenderer.SetPosition(1, new Vector3
			{
				x = rightEndPosX,
				y = vector2.y,
				z = vector2.z
			});
		}

		private static Vector3 ProjectToPlane(Vector3 camPos, Vector3 worldPoint, float planeY)
		{
			float z;
			float y;
			float x2;
			if (Math.Abs(worldPoint.y - camPos.y) < 1E-05f)
			{
				float x = worldPoint.x;
				z = worldPoint.z;
				y = planeY;
				x2 = x;
			}
			else
			{
				float num = camPos.x + (worldPoint.x - camPos.x) * ((planeY - camPos.y) / (worldPoint.y - camPos.y));
				float num2 = camPos.y + (worldPoint.y - camPos.y) * ((planeY - camPos.y) / (worldPoint.y - camPos.y));
				z = camPos.z + (worldPoint.z - camPos.z) * ((planeY - camPos.y) / (worldPoint.y - camPos.y));
				y = num2;
				x2 = num;
			}
			return new Vector3
			{
				x = x2,
				y = y,
				z = z
			};
		}

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}
	}
}

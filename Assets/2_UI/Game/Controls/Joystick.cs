using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace stickin.asteroids
{
	public class Joystick : AControlDirection, IPointerDownHandler, IPointerUpHandler, IDragHandler, ICancelHandler
	{
		[SerializeField] private RectTransform _touchAreaRt;
		[SerializeField] private RectTransform _joystickAreaRt;
		[SerializeField] private RectTransform _joystickCenterRt;
		[SerializeField] private bool _workKeyboard = true;

		private float _maxRadius;
		private bool _isPreviousPressed;
		private Vector2 _startJoystickAreaPosition;

		private void Start()
		{
			InjectService.Bind<AControlDirection>(this);
			
			_startJoystickAreaPosition = _joystickAreaRt.anchoredPosition;
			_maxRadius = _joystickAreaRt.rect.width / 2f;
			
			ResetJoystickCenter();
		}

		private void OnDisable()
		{
			ChangeDirection(Vector2.zero);
		}

		private void ResetJoystickCenter()
		{
			_joystickCenterRt.anchoredPosition = Vector2.zero;
		}

		private void ResetJoystickArea()
		{
			_joystickAreaRt.anchoredPosition = _startJoystickAreaPosition;
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			var localPos = ConvertPosToTransform(eventData.position, _touchAreaRt);

			_joystickAreaRt.anchoredPosition = localPos;
			ResetJoystickCenter();

			ChangeDirection(Vector2.zero);
		}

		public void OnDrag(PointerEventData eventData)
		{
			var localPos = ConvertPosToTransform(eventData.position, _touchAreaRt);
			var centerPos = localPos - _joystickAreaRt.anchoredPosition;

			var radius = Vector2.Distance(Vector2.zero, centerPos);
			radius = Mathf.Min(radius, _maxRadius);

			centerPos = centerPos.normalized;

			_joystickCenterRt.anchoredPosition = centerPos * radius;

			ChangeDirection(centerPos);
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			ResetJoystickCenter();
			ResetJoystickArea();
			ChangeDirection(Vector2.zero);
		}

		public void OnCancel(BaseEventData eventData)
		{
		}

		private Vector2 ConvertPosToTransform(Vector2 pos, RectTransform parent)
		{
			var result = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(
				parent,
				pos,
				Camera.main,
				out result);

			return result;
		}

		private void Update()
		{
			if (!_workKeyboard)
				return;

			var direction = Vector2.zero;

			if (Input.GetKey(KeyCode.W))
				direction.y = 1;

			if (Input.GetKey(KeyCode.S))
				direction.y = -1;

			if (Input.GetKey(KeyCode.A))
				direction.x = -1;

			if (Input.GetKey(KeyCode.D))
				direction.x = 1;

			if (direction != Vector2.zero)
				_isPreviousPressed = true;
			
			if (_isPreviousPressed)
				ChangeDirection(direction.normalized);
			
			if (direction == Vector2.zero)
				_isPreviousPressed = false;
		}
	}
}
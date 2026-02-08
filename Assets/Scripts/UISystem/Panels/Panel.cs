using UnityEngine;
using UnityEngine.UIElements;

namespace UISystem.Panels
{
	[RequireComponent(typeof(UIDocument))]
	public abstract class Panel : MonoBehaviour
	{
		public bool IsShowing { get; private set; }

		public VisualElement RootElement { get; private set; }
		
		[SerializeField] private UIDocument _uiDocument;

		protected void Awake()
		{
			RootElement = _uiDocument.rootVisualElement;
		}

		public void Show()
		{
			IsShowing = true;
			gameObject.SetActive(true);
			ShowHandle();
		}

		protected virtual void ShowHandle() {}
		
		public void Hide()
		{
			IsShowing = false;
			HideHandle();
			gameObject.SetActive(false);
		}
		
		protected virtual void HideHandle() {}
	}
}
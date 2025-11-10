using UnityEngine;
using UnityEngine.Assertions;
using System;
using System.Collections;

namespace Oculus.Interaction
{
    /// <summary>
    /// Visually displays the current state of an interactable by changing a sprite.
    /// </summary>
    public class changeSprite : MonoBehaviour
    {
        [SerializeField, Interface(typeof(IInteractableView))]
        private UnityEngine.Object _interactableView;

        [SerializeField]
        private SpriteRenderer _spriteRenderer;

        [SerializeField]
        private Sprite _normalSprite;

        [SerializeField]
        private Sprite _hoverSprite;

        [SerializeField]
        private Sprite _selectSprite;

        [SerializeField]
        private Sprite _disabledSprite;

        private IInteractableView InteractableView;

        protected bool _started = false;



        //Added by Daniel
        private bool isSelected = false;
        public event Action OnVisualUpdated;
        

        protected virtual void Awake()
        {
            InteractableView = _interactableView as IInteractableView;
        }

        protected virtual void Start()
        {
            this.BeginStart(ref _started);
            this.AssertField(InteractableView, nameof(InteractableView));
            this.AssertField(_spriteRenderer, nameof(_spriteRenderer));
            UpdateVisual();
            this.EndStart(ref _started);
        }

        protected virtual void OnEnable()
        {
            if (_started)
            {
                InteractableView.WhenStateChanged += UpdateVisualState;
                UpdateVisual();
            }
        }

        protected virtual void OnDisable()
        {
            if (_started)
            {
                InteractableView.WhenStateChanged -= UpdateVisualState;
            }
        }

        //Changed by Daniel
        // Was originally private
        protected void UpdateVisual()
        {

            if (InteractableView.State == InteractableState.Select)
            {
                //Sprite currentSprite = _spriteRenderer.sprite;
                //_spriteRenderer.sprite = _selectSprite;
                OnVisualUpdated?.Invoke();


                //if (!isSelected)
                //{
                //    isSelected = true;
                //    StartCoroutine(ResetSpriteAfterDelay(currentSprite, .5f));
                //}

            }

            //switch (InteractableView.State)
            //{
            //    case InteractableState.Normal:
            //        _spriteRenderer.sprite = _normalSprite;
            //        break;
            //    case InteractableState.Hover:
            //        _spriteRenderer.sprite = _hoverSprite;
            //        break;
            //    case InteractableState.Select:
            //        _spriteRenderer.sprite = _selectSprite;
            //        break;
            //    case InteractableState.Disabled:
            //        _spriteRenderer.sprite = _disabledSprite;
            //        break;
            //}
        }


        private IEnumerator ResetSpriteAfterDelay(Sprite originalSprite, float delay)
        {
            yield return new WaitForSeconds(delay);
            _spriteRenderer.sprite = originalSprite;
            isSelected = false;
        }


        public bool wasSelected()
        { 
            return isSelected;
        }

        private void UpdateVisualState(InteractableStateChangeArgs args) => UpdateVisual();

        #region Inject

        public void InjectAll(SpriteRenderer spriteRenderer, IInteractableView interactableView)
        {
            InjectSpriteRenderer(spriteRenderer);
            InjectInteractableView(interactableView);
        }

        public void InjectSpriteRenderer(SpriteRenderer spriteRenderer)
        {
            _spriteRenderer = spriteRenderer;
        }

        public void InjectInteractableView(IInteractableView interactableView)
        {
            _interactableView = interactableView as UnityEngine.Object;
            InteractableView = interactableView;
        }

        #endregion
    }
}


















//using UnityEngine;
//using Oculus.Interaction;

//public class changeSprite : MonoBehaviour
//{
//    public RayInteractable rayInteractable;
//    public SpriteRenderer spriteRenderer;

//    public Sprite normalSprite;
//    public Sprite selectedSprite;

//    private void OnEnable()
//    {
//        rayInteractable.WhenStateChanged += OnStateChanged;
//        UpdateSprite(rayInteractable.State);
//    }

//    private void OnDisable()
//    {
//        rayInteractable.WhenStateChanged -= OnStateChanged;
//    }

//    private void OnStateChanged(InteractableStateChangeArgs args)
//    {
//        UpdateSprite(args.NewState);
//    }

//    private void UpdateSprite(InteractableState state)
//    {
//        if (state == InteractableState.Select)
//        {
//            spriteRenderer.sprite = selectedSprite;
//            Debug.Log("giraffe Selected");
//        }
//        else
//            spriteRenderer.sprite = normalSprite;
//    }
//}

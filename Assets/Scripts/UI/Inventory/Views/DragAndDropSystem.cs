using System.Collections.Generic;
using System.Linq;
using Services.Inventory;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI.Inventory.Views
{
    public class DragAndDropSystem
    {
        public event DragAndDropHandler DragAndDropExecuted;
        public event SingleDropHandler SingleDropExecuted;

        private bool IsDragging => _draggingFromSlot != default;

        private SlotInfoRequest _slotInfoRequest;
        private List<SlotView> _slots;
        private VisualTreeAsset _draggableItemAsset;
        private SlotView _draggingFromSlot;
        private SlotView _draggingToSlot;
        private VisualElement _dragPreview;
        private VisualElement _inventoryRoot;
        private Vector2 _dragOffset;

        public void Init(IEnumerable<SlotView> slots, VisualTreeAsset draggableItemAsset,
            VisualElement inventoryRoot, SlotInfoRequest slotInfoRequest)
        {
            _slotInfoRequest = slotInfoRequest;
            _inventoryRoot = inventoryRoot;
            _draggableItemAsset = draggableItemAsset;
            _slots = slots.ToList();

            foreach (var slot in _slots)
            {
                slot.RegisterCallback<PointerDownEvent>(PointerDownHandle);
                slot.RegisterCallback<PointerUpEvent>(PointerUpHandle);
                slot.RegisterCallback<PointerEnterEvent>(PointerEnterHandle);
                slot.RegisterCallback<PointerLeaveEvent>(PointerLeaveHandle);
            }

            _inventoryRoot.RegisterCallback<PointerUpEvent>(PointerUpRootHandle);
            _inventoryRoot.RegisterCallback<PointerMoveEvent>(PointerMoveRootHandle);
        }

        private void PointerLeaveHandle(PointerLeaveEvent evt)
        {
            SlotView targetSlot = evt.currentTarget as SlotView;

            if (_draggingToSlot != targetSlot)
            {
                _draggingToSlot = default;
            }
        }

        private void PointerEnterHandle(PointerEnterEvent evt)
        {
            if (IsDragging == false) return;

            SlotView targetSlot = evt.currentTarget as SlotView;

            _draggingToSlot = targetSlot;
        }

        private void PointerMoveRootHandle(PointerMoveEvent evt)
        {
            if (IsDragging == false) return;

            UpdateDragPreviewPosition(evt.position);
        }

        private void PointerDownHandle(PointerDownEvent evt)
        {
            SlotView slot = evt.currentTarget as SlotView;
            
            if (slot == null) return;

            int slotIndex = _slots.IndexOf(slot);
            SlotReadonlyInfo slotInfo = _slotInfoRequest.Invoke(slotIndex);
            
            if(slotInfo.IsEmpty) return;

            if (evt.button == 0)
            {
                _draggingFromSlot = slot;

                CreateDragPreview(slotInfo, evt.position, slot.worldBound.size);
            }
            else if (evt.button == 1)
            {
                SingleDropExecuted?.Invoke(slotIndex);
            }
        }

        private void PointerUpRootHandle(PointerUpEvent evt)
        {
            if (IsDragging == false) return;

            int slotIndex = _slots.IndexOf(_draggingFromSlot);
            
            DragAndDropExecuted?.Invoke(slotIndex, -1);

            StopDragging();
        }

        private void PointerUpHandle(PointerUpEvent evt)
        {
            if (IsDragging == false) return;

            if (_draggingFromSlot != null && _draggingToSlot != null && _draggingFromSlot != _draggingToSlot)
            {
                int fromIndex = _slots.IndexOf(_draggingFromSlot);
                int toIndex = _slots.IndexOf(_draggingToSlot);

                DragAndDropExecuted?.Invoke(fromIndex, toIndex);
            }

            StopDragging();
            evt.StopPropagation();
        }

        private void CreateDragPreview(SlotReadonlyInfo slotInfo, Vector2 position, Vector2 slotSize)
        {
            _dragPreview = _draggableItemAsset.CloneTree();
            _dragPreview.style.position = Position.Absolute;
            _dragPreview.pickingMode = PickingMode.Ignore;
            _dragPreview.style.width = slotSize.x;
            _dragPreview.style.height = slotSize.y;
            
            _dragOffset = new Vector2(slotSize.x / 2, slotSize.y / 2);

            VisualElement root = _inventoryRoot;
            root.Add(_dragPreview);

            UpdateDragPreviewPosition(position);

            SlotView view = _dragPreview.Q<SlotView>();
            view.SetItem(slotInfo.ItemSignature.Value, slotInfo.Amount);
        }

        private void UpdateDragPreviewPosition(Vector2 position)
        {
            if (_dragPreview == null) return;

            _dragPreview.style.left = position.x - _dragOffset.x;
            _dragPreview.style.top = position.y - _dragOffset.y;
        }

        private void DestroyDragPreview()
        {
            if (_dragPreview != null && _dragPreview.parent != null)
            {
                _dragPreview.RemoveFromHierarchy();
                _dragPreview = null;
            }
        }

        private void StopDragging()
        {
            DestroyDragPreview();
            _draggingFromSlot = default;
            _draggingToSlot = default;
        }

        public void Dispose()
        {
            foreach (var slot in _slots)
            {
                slot.UnregisterCallback<PointerDownEvent>(PointerDownHandle);
                slot.UnregisterCallback<PointerUpEvent>(PointerUpHandle);
                slot.UnregisterCallback<PointerEnterEvent>(PointerEnterHandle);
                slot.UnregisterCallback<PointerLeaveEvent>(PointerLeaveHandle);
            }

            _inventoryRoot.UnregisterCallback<PointerUpEvent>(PointerUpRootHandle);
            _inventoryRoot.UnregisterCallback<PointerMoveEvent>(PointerMoveRootHandle);

            StopDragging();
        }

        public delegate void DragAndDropHandler(int slotIndexFrom, int slotIndexTo);
        public delegate void SingleDropHandler(int slotIndex);
    }
}
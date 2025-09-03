using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Infrastructure.Events;

namespace Modules.WordClusters.Presentation
{
    public class GameView : MonoBehaviour
    {
        public event Action BoardChanged;

        public int TotalClusters => _clusterItems.Count;

        private Canvas _canvas;
        private RectTransform _boardRoot;
        private RectTransform _clustersRoot;
        private Text _debugText;

        private readonly List<RowSlot> _rows = new List<RowSlot>();
        private readonly List<ClusterItem> _clusterItems = new List<ClusterItem>();
        private readonly List<List<string>> _cachedRowsSequences = new List<List<string>>();
        private readonly List<string> _tempStringList = new List<string>();

        private class RowSlot
        {
            public RectTransform container;
            public readonly List<ClusterItem> placed = new List<ClusterItem>();
        }

        private class ClusterItem
        {
            public string text;
            public RectTransform rect;
            public Text label;
            public RowSlot row;
        }

        public void BuildUi()
        {
            CommonUI.EventSystemUtility.Ensure();

            var layout = GetComponentInChildren<GameViewLayout>(true);
            if (layout == null)
            {
                var prefab = Resources.Load<GameObject>(Infrastructure.Constants.ResourcePaths.UI_GAME_LAYOUT);
                if (prefab != null)
                {
                    var inst = Instantiate(prefab, transform, false);
                    layout = inst.GetComponentInChildren<GameViewLayout>(true);
                }
            }

            if (layout != null)
            {
                _canvas = layout.canvas;
                _boardRoot = layout.boardRoot;
                _clustersRoot = layout.clustersRoot;
                _debugText = layout.debugText;
            }
            else
            {
                Debug.LogError("GameViewLayout not found. Please ensure UI/GameViewLayout prefab is present or attached as a child of GameView.");
                return;
            }
        }

        public void BuildBoard(int rows)
        {
            _rows.Clear();
            var layoutRoot = new GameObject("Rows");
            var rt = layoutRoot.AddComponent<RectTransform>();
            layoutRoot.transform.SetParent(_boardRoot, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var vlg = layoutRoot.AddComponent<VerticalLayoutGroup>();
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childForceExpandHeight = true;
            vlg.spacing = 10f;

            for (int i = 0; i < rows; i++)
            {
                var rowGO = new GameObject("Row_" + i);
                rowGO.transform.SetParent(layoutRoot.transform, false);
                var bg = rowGO.AddComponent<Image>();
                bg.color = new Color(0, 0, 0, 0.08f);
                var rowRT = rowGO.GetComponent<RectTransform>();
                rowRT.sizeDelta = new Vector2(0, 100);

                var hlg = rowGO.AddComponent<HorizontalLayoutGroup>();
                hlg.childAlignment = TextAnchor.MiddleLeft;
                hlg.spacing = 6f;
                hlg.childForceExpandWidth = false;

                _rows.Add(new RowSlot { container = rowRT });
            }
        }

        public void BuildClusters(IReadOnlyList<string> clusters)
        {
            _clusterItems.Clear();
            foreach (var cluster in clusters)
            {
                var item = CreateClusterItem(cluster);
                _clusterItems.Add(item);
            }
        }

        private ClusterItem CreateClusterItem(string text)
        {
            var go = new GameObject("Cluster_" + text);
            go.transform.SetParent(_clustersRoot, false);
            var frame = go.AddComponent<Image>();
            frame.color = new Color(1, 1, 1, 0.9f);
            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0, 0, 0, 0.7f);
            outline.effectDistance = new Vector2(2, -2);

            var textGO = new GameObject("Text");
            textGO.transform.SetParent(go.transform, false);
            var label = textGO.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.text = text;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.black;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 28;
            label.resizeTextMaxSize = 64;
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = new Vector2(10, 6);
            label.rectTransform.offsetMax = new Vector2(-10, -6);

            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(54 * Mathf.Max(2, text.Length), 100);

            var le = go.AddComponent<LayoutElement>();
            le.preferredWidth = rt.sizeDelta.x;
            le.preferredHeight = rt.sizeDelta.y;

            var item = new ClusterItem
            {
                text = text,
                rect = rt,
                label = label,
                row = null
            };

            var drag = go.AddComponent<GlobalUI.SimpleDragHandler>();
            drag.Initialize(_canvas);
            drag.OnBeginDragAction = () => { };
            drag.OnEndDragAction = _ => OnClusterDropped(item);

            return item;
        }

        private void OnClusterDropped(ClusterItem item)
        {
            var targetRow = FindRowUnder(item.rect);
            if (targetRow != null)
            {
                item.rect.SetParent(targetRow.container, false);
                if (item.row != targetRow)
                {
                    if (item.row != null) item.row.placed.Remove(item);
                    item.row = targetRow;
                    targetRow.placed.Add(item);
                    SortRowBySiblingIndex(targetRow);
                }
            }
            else
            {
                item.rect.SetParent(_clustersRoot, false);
                if (item.row != null) item.row.placed.Remove(item);
                item.row = null;
            }

            BoardChanged?.Invoke();
            GameEvents.BoardChanged(GetRowsSequences());
        }

        private static void SortRowBySiblingIndex(RowSlot row)
        {
            row.placed.Sort(ClusterItemSiblingIndexComparer.Instance);
        }
        
        private class ClusterItemSiblingIndexComparer : IComparer<ClusterItem>
        {
            public static readonly ClusterItemSiblingIndexComparer Instance = new ClusterItemSiblingIndexComparer();
            
            public int Compare(ClusterItem a, ClusterItem b)
            {
                if (a == null && b == null) return 0;
                if (a == null) return -1;
                if (b == null) return 1;
                
                return a.rect.GetSiblingIndex().CompareTo(b.rect.GetSiblingIndex());
            }
        }

        private RowSlot FindRowUnder(RectTransform element)
        {
            var canvas = _canvas;
            Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, element.position);
            foreach (var row in _rows)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(row.container, screenPos, canvas.worldCamera))
                {
                    return row;
                }
            }
            return null;
        }

        public List<List<string>> GetRowsSequences()
        {
            _cachedRowsSequences.Clear();
            
            for (int rowIndex = 0; rowIndex < _rows.Count; rowIndex++)
            {
                var row = _rows[rowIndex];
                
                _tempStringList.Clear();
                for (int i = 0; i < row.placed.Count; i++)
                {
                    _tempStringList.Add(row.placed[i].text);
                }
                
                var sequenceCopy = new List<string>(_tempStringList);
                _cachedRowsSequences.Add(sequenceCopy);
            }
            
            return _cachedRowsSequences;
        }

        public void UpdateDebug(string text)
        {
            if (_debugText != null) _debugText.text = text;
        }

        private void OnDestroy()
        {
            BoardChanged = null;
        }
    }
}



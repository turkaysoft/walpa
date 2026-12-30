using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Walpa
{
    // Walpa-specific list renderer; the shared TS controls remain unchanged.
    public sealed class WalpaThumbnailListBox : TSCustomListBox
    {
        private const int CacheLimit = 160;
        private const int PendingLimit = 64;
        private readonly Dictionary<WalpaMain.TS_FileItem, LinkedListNode<Thumbnail>> _cache =
            new Dictionary<WalpaMain.TS_FileItem, LinkedListNode<Thumbnail>>();
        private readonly LinkedList<Thumbnail> _lru = new LinkedList<Thumbnail>();
        private readonly LinkedList<WalpaMain.TS_FileItem> _pending = new LinkedList<WalpaMain.TS_FileItem>();
        private readonly HashSet<WalpaMain.TS_FileItem> _queued = new HashSet<WalpaMain.TS_FileItem>();
        private CancellationTokenSource _decodeCancellation;
        private WalpaMain.TS_FileItem _active;
        private Task _worker = Task.CompletedTask;
        private bool _suspended;
        private bool _extentPaddingQueued;

        private sealed class Thumbnail
        {
            internal WalpaMain.TS_FileItem Item;
            internal Bitmap Image;
        }

        private int ScalePixels(int pixels) => TSDpiHelper.ScalePx(pixels, TSDpiHelper.EffectiveDpi(this));
        private int ThumbnailColumnWidth => ScalePixels(34);
        private int ThumbnailSize => ScalePixels(24);
        internal Task ThumbnailWork => _worker;

        private void SetRowHeight()
        {
            if (!IsDisposed && !Disposing) ItemHeight = Math.Max(ItemHeight, ScalePixels(32));
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SetRowHeight();
            UpdateHorizontalExtent();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            SetRowHeight();
            if (IsHandleCreated) UpdateHorizontalExtent();
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            SetRowHeight();
            ClearThumbnails();
            UpdateHorizontalExtent();
            Invalidate();
        }

        public new void UpdateHorizontalExtent()
        {
            base.UpdateHorizontalExtent();
            if (!IsDisposed && !Disposing) HorizontalExtent += ThumbnailColumnWidth;
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg != 0x180 && m.Msg != 0x181 && m.Msg != 0x182 && m.Msg != 0x184 &&
                m.Msg != 0x18D && m.Msg != 0x196) return;
            if (_extentPaddingQueued || !IsHandleCreated || IsDisposed || Disposing) return;
            try
            {
                _extentPaddingQueued = true;
                // The shared control first computes text extent in its own queued callback.
                BeginInvoke(new Action(() =>
                {
                    _extentPaddingQueued = false;
                    if (!IsDisposed && !Disposing && IsHandleCreated) HorizontalExtent += ThumbnailColumnWidth;
                }));
            }
            catch (InvalidOperationException) { _extentPaddingQueued = false; }
        }

        private void RequestThumbnail(WalpaMain.TS_FileItem item)
        {
            if (_suspended || IsDisposed || Disposing || !IsHandleCreated ||
                LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode) return;
            if (_cache.ContainsKey(item) || _queued.Contains(item) || ReferenceEquals(_active, item)) return;
            if (_pending.Count >= PendingLimit)
            {
                _queued.Remove(_pending.First.Value);
                _pending.RemoveFirst();
            }
            _pending.AddLast(item);
            _queued.Add(item);
            if (_worker.IsCompleted) _worker = ProcessThumbnailsAsync();
        }

        private async Task ProcessThumbnailsAsync()
        {
            while (!_suspended && !IsDisposed && !Disposing && _pending.Count != 0)
            {
                var item = _pending.Last.Value;
                _pending.RemoveLast();
                _queued.Remove(item);
                _active = item;
                int size = Math.Max(1, ThumbnailSize - ScalePixels(4));
                Bitmap image = null;
                using (var cancellation = new CancellationTokenSource())
                {
                    _decodeCancellation = cancellation;
                    try
                    {
                        try { image = await Task.Run(() => WalpaImageModule.LoadImage(item.FullPath, cancellation.Token, new Size(size, size))); }
                        catch (OperationCanceledException) { }
                        catch (Exception ex) { Debug.WriteLine(ex); }
                        if (!cancellation.IsCancellationRequested && !_suspended && !IsDisposed && !Disposing)
                        {
                            var entry = new Thumbnail { Item = item, Image = image };
                            var node = _lru.AddFirst(entry);
                            _cache[item] = node;
                            image = null;
                            while (_cache.Count > CacheLimit)
                            {
                                var last = _lru.Last;
                                _cache.Remove(last.Value.Item);
                                last.Value.Image?.Dispose();
                                _lru.RemoveLast();
                            }
                            int index = Items.IndexOf(item);
                            if (index >= 0)
                            {
                                Rectangle area = GetItemRectangle(index);
                                if (area.IntersectsWith(ClientRectangle)) Invalidate(area);
                            }
                        }
                    }
                    finally
                    {
                        image?.Dispose();
                        _decodeCancellation = null;
                        _active = null;
                        // If a short suspension canceled the visible decode just before resuming, retry it.
                        if (cancellation.IsCancellationRequested && !_suspended && !IsDisposed && !Disposing && IsHandleCreated)
                        {
                            int index = Items.IndexOf(item);
                            if (index >= 0 && GetItemRectangle(index).IntersectsWith(ClientRectangle)) RequestThumbnail(item);
                        }
                    }
                }
            }
        }

        internal void SuspendThumbnails()
        {
            _suspended = true;
            CancelPending();
        }

        internal void ResumeThumbnails()
        {
            if (!_suspended || IsDisposed || Disposing) return;
            _suspended = false;
            // Cached rows do not need repainting. Queue only missing visible images.
            if (!Visible || !IsHandleCreated || Items.Count == 0 || ItemHeight <= 0) return;
            int first = Math.Max(0, TopIndex);
            int last = Math.Min(Items.Count, first + (ClientSize.Height + ItemHeight - 1) / ItemHeight + 1);
            for (int i = first; i < last; i++)
                if (Items[i] is WalpaMain.TS_FileItem item) RequestThumbnail(item);
        }

        private void CancelPending()
        {
            _pending.Clear();
            _queued.Clear();
            _decodeCancellation?.Cancel();
        }

        internal void ClearThumbnails()
        {
            CancelPending();
            foreach (var item in _lru) item.Image?.Dispose();
            _lru.Clear();
            _cache.Clear();
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count || !(Items[e.Index] is WalpaMain.TS_FileItem item)) return;
            bool selected = (e.State & DrawItemState.Selected) != 0;
            Color background = selected ? SelectedBackColor : BackColor;
            Color foreground = selected ? SelectedForeColor : ForeColor;
            using (var brush = new SolidBrush(background)) e.Graphics.FillRectangle(brush, e.Bounds);
            int size = Math.Min(ThumbnailSize, Math.Max(1, e.Bounds.Height - ScalePixels(4)));
            var tile = new Rectangle(e.Bounds.Left + ScalePixels(4), e.Bounds.Top + (e.Bounds.Height - size) / 2, size, size);
            if (_cache.TryGetValue(item, out var node))
            {
                _lru.Remove(node);
                _lru.AddFirst(node);
                var thumbnail = node.Value.Image;
                if (thumbnail != null)
                {
                    var imageBounds = new Rectangle(tile.X + (tile.Width - thumbnail.Width) / 2,
                        tile.Y + (tile.Height - thumbnail.Height) / 2, thumbnail.Width, thumbnail.Height);
                    e.Graphics.DrawImageUnscaled(thumbnail, imageBounds.Location);
                }
            }
            else RequestThumbnail(item);
            var textBounds = new Rectangle(e.Bounds.Left + ThumbnailColumnWidth, e.Bounds.Top,
                Math.Max(1, e.Bounds.Width - ThumbnailColumnWidth), e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, GetItemText(item), Font, textBounds, foreground,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPrefix |
                TextFormatFlags.SingleLine | TextFormatFlags.PreserveGraphicsClipping);
            if ((e.State & DrawItemState.Focus) != 0) e.DrawFocusRectangle();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (_pending != null) ClearThumbnails();
            base.OnHandleDestroyed(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _pending != null)
            {
                _suspended = true;
                ClearThumbnails();
            }
            base.Dispose(disposing);
        }
    }
}
window.canvasInterop = {
    maxZIndex: 10,
    panX: 0,
    panY: 0,
    zoom: 1,
    isPanning: false,
    startPanX: 0,
    startPanY: 0,
    dotnetHelper: null,
    connections: [],
    snapToGrid: false,
    gridSize: 20,

    setSnapToGrid: function (enabled, size = 20) {
        this.snapToGrid = enabled;
        this.gridSize = size;
    },

    initCanvas: function (containerId, dotnetRef) {
        this.dotnetHelper = dotnetRef;
        const container = document.getElementById(containerId);
        if (!container) return;

        const world = container.querySelector('.canvas-world');
        if (!world) return;

        container.addEventListener('wheel', (e) => {
            e.preventDefault();
            const zoomFactor = 0.08;
            const delta = e.deltaY < 0 ? 1 : -1;
            const newZoom = Math.min(Math.max(0.2, this.zoom + delta * zoomFactor), 2.5);

            const rect = container.getBoundingClientRect();
            const mouseX = e.clientX - rect.left;
            const mouseY = e.clientY - rect.top;

            this.panX -= (mouseX - this.panX) * (newZoom / this.zoom - 1);
            this.panY -= (mouseY - this.panY) * (newZoom / this.zoom - 1);
            this.zoom = newZoom;

            this.applyTransform(world);
        }, { passive: false });

        container.addEventListener('pointerdown', (e) => {
            if (e.button === 1 || (e.button === 0 && (e.shiftKey || e.target === container || e.target === world || e.target.tagName === 'svg'))) {
                this.isPanning = true;
                this.startPanX = e.clientX - this.panX;
                this.startPanY = e.clientY - this.panY;
                container.style.cursor = 'grabbing';
            }
        });

        window.addEventListener('pointermove', (e) => {
            if (this.isPanning) {
                this.panX = e.clientX - this.startPanX;
                this.panY = e.clientY - this.startPanY;
                this.applyTransform(world);
            }
        });

        window.addEventListener('pointerup', () => {
            if (this.isPanning) {
                this.isPanning = false;
                container.style.cursor = 'default';
            }
        });
    },

    applyTransform: function (worldElement) {
        if (!worldElement) return;
        worldElement.style.transform = `translate(${this.panX}px, ${this.panY}px) scale(${this.zoom})`;
    },

    initDrag: function (cardElementOrId, dotnetHelper, noteId) {
        let cardElement = typeof cardElementOrId === 'string' 
            ? document.getElementById(cardElementOrId) 
            : cardElementOrId;

        if (!cardElement) return;

        let isDragging = false;
        let shiftX = 0, shiftY = 0;
        let lastWidth = cardElement.offsetWidth;
        let lastHeight = cardElement.offsetHeight;

        cardElement.addEventListener('pointerdown', (e) => {
            if (e.button !== 0 || e.shiftKey) return;

            this.maxZIndex += 1;
            cardElement.style.zIndex = this.maxZIndex;

            const rect = cardElement.getBoundingClientRect();
            const isResizeHandle = (e.clientX >= rect.right - 25) && (e.clientY >= rect.bottom - 25);

            if (isResizeHandle || e.target.closest('button') || e.target.closest('textarea') || e.target.closest('input')) {
                return;
            }

            isDragging = true;
            cardElement.setPointerCapture(e.pointerId);

            shiftX = (e.clientX - rect.left) / this.zoom;
            shiftY = (e.clientY - rect.top) / this.zoom;

            cardElement.style.cursor = 'grabbing';
            e.stopPropagation();
        });

        cardElement.addEventListener('pointermove', (e) => {
            if (!isDragging) return;

            const world = cardElement.closest('.canvas-world');
            if (!world) return;

            const worldRect = world.getBoundingClientRect();
            let newLeft = (e.clientX - worldRect.left) / this.zoom - shiftX;
            let newTop = (e.clientY - worldRect.top) / this.zoom - shiftY;

            // Aplica o alinhamento da grade se ativado
            if (this.snapToGrid) {
                newLeft = Math.round(newLeft / this.gridSize) * this.gridSize;
                newTop = Math.round(newTop / this.gridSize) * this.gridSize;
            }

            cardElement.style.left = `${newLeft}px`;
            cardElement.style.top = `${newTop}px`;

            this.drawConnections();
        });

        cardElement.addEventListener('pointerup', (e) => {
            if (isDragging) {
                isDragging = false;
                cardElement.releasePointerCapture(e.pointerId);
                cardElement.style.cursor = 'grab';

                const newX = parseFloat(cardElement.style.left) || 0;
                const newY = parseFloat(cardElement.style.top) || 0;
                const currentZ = parseInt(cardElement.style.zIndex) || 1;

                dotnetHelper.invokeMethodAsync('SalvarPosicaoCard', noteId, newX, newY, currentZ);
            }

            let currWidth = cardElement.offsetWidth;
            let currHeight = cardElement.offsetHeight;

            if (this.snapToGrid) {
                currWidth = Math.round(currWidth / this.gridSize) * this.gridSize;
                currHeight = Math.round(currHeight / this.gridSize) * this.gridSize;
                cardElement.style.width = `${currWidth}px`;
                cardElement.style.height = `${currHeight}px`;
            }

            if (currWidth !== lastWidth || currHeight !== lastHeight) {
                lastWidth = currWidth;
                lastHeight = currHeight;
                dotnetHelper.invokeMethodAsync('SalvarTamanhoCard', noteId, lastWidth, lastHeight);
            }
        });
    },

    setConnections: function (connectionsList) {
        this.connections = connectionsList;
        this.drawConnections();
    },

    drawConnections: function () {
        const svg = document.getElementById('canvas-svg-layer');
        if (!svg) return;

        svg.innerHTML = '';

        this.connections.forEach(conn => {
            const sourceCard = document.getElementById(`card-${conn.sourceNoteId}`);
            const targetCard = document.getElementById(`card-${conn.targetNoteId}`);

            if (sourceCard && targetCard) {
                const x1 = sourceCard.offsetLeft + (sourceCard.offsetWidth / 2);
                const y1 = sourceCard.offsetTop + (sourceCard.offsetHeight / 2);
                const x2 = targetCard.offsetLeft + (targetCard.offsetWidth / 2);
                const y2 = targetCard.offsetTop + (targetCard.offsetHeight / 2);

                const dx = Math.abs(x2 - x1) * 0.5;
                const pathData = `M ${x1} ${y1} C ${x1 + dx} ${y1}, ${x2 - dx} ${y2}, ${x2} ${y2}`;

                const path = document.createElementNS('http://www.w3.org/2000/svg', 'path');
                path.setAttribute('d', pathData);
                path.setAttribute('stroke', '#64748b');
                path.setAttribute('stroke-width', '3');
                path.setAttribute('fill', 'none');
                path.setAttribute('stroke-dasharray', '6 3');
                path.setAttribute('class', 'canvas-connection-line');
                
                path.style.cursor = 'pointer';
                path.onclick = () => {
                    if (this.dotnetHelper) {
                        this.dotnetHelper.invokeMethodAsync('RemoverConexao', conn.id);
                    }
                };

                svg.appendChild(path);
            }
        });
    },

    focusOnCard: function (noteId) {
    const card = document.getElementById(`card-${noteId}`);
    const container = document.getElementById('canvas-viewport');
    if (!card || !container) return;

    const world = container.querySelector('.canvas-world');
    if (!world) return;

    // Calcula o ponto central do card
    const cardCenterX = card.offsetLeft + (card.offsetWidth / 2);
    const cardCenterY = card.offsetTop + (card.offsetHeight / 2);

    // Obtém as dimensões da janela de visualização do usuário
    const viewportWidth = container.clientWidth;
    const viewportHeight = container.clientHeight;

    // Aplica transição suave apenas para o movimento da busca
    world.style.transition = 'transform 0.4s cubic-bezier(0.25, 1, 0.5, 1)';

    // Reposiciona o Pan centralizando a nota no Viewport
    this.panX = (viewportWidth / 2) - (cardCenterX * this.zoom);
    this.panY = (viewportHeight / 2) - (cardCenterY * this.zoom);

    this.applyTransform(world);

    // Remove a transição suave para não causar atrasos ao arrastar manualmente depois
    setTimeout(() => {
        world.style.transition = 'none';
    }, 400);
}
};
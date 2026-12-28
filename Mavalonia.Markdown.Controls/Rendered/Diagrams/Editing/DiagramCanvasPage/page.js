//wip: An experiment's stand-in for the page that our fork of Visimer is to have in its package. DiagramCanvas.cs is the other end of it.
const send = message => invokeCSharpAction(JSON.stringify(message))
const canvas = document.querySelector('#canvas')
let editor
let view

const openLabel = () => {
   const focused = document.activeElement
   return focused !== canvas && canvas.contains(focused) && focused.isContentEditable ? focused : null
}

// Called by DiagramCanvas.
window.diagramCanvas = {
   open(source, theme, background) {
      view?.destroy()
      document.body.style.background = background
      editor = new Visimer.MermaidWysiwygEditor({ code: source })
      editor.on('change', ({ code, origin }) => { if(origin !== 'external') send({ kind: 'edited', source: code }) })
      view = new Visimer.MermaidCanvasView({ editor, container: canvas, mermaid: Visimer.mermaid, mermaidConfig: { theme, securityLevel: 'strict' }, panZoom: true })
      view.on('render', ({ ok, error }) => send({ kind: 'drawn', error: ok ? null : error }))
   },

   setSource(source) { if(source !== editor.code) editor.setCode(source, 'external') },

   setLooks(theme, background) {
      document.body.style.background = background
      view.setMermaidConfig({ theme })
   },

   // Visimer checks what is typed against a new drawing first. What it refuses stays open, with why.
   async finishLabel() {
      const isWritten = await view.commitEdit()
      send({ kind: 'finished', source: editor.code, isWritten })
   }
}

const requestOf = event => {
   const control = event.ctrlKey || event.metaKey
   const key = event.key.toLowerCase()
   if(control && key === 'enter') return 'accept'
   if(openLabel()) return null // Its keys are its own.
   if(control && key === 'z') return event.shiftKey ? 'redo' : 'undo'
   if(control && key === 'y') return 'redo'
   if(key === 'escape' && editor.selection.length === 0) return 'cancel' // With something selected, the first press ends that.
   return null
}

// Before Visimer, which has a history of its own.
window.addEventListener('keydown', event => {
   const request = requestOf(event)
   if(!request) return
   event.preventDefault()
   event.stopPropagation()
   view.whenWritesSettle().then(() => send({ kind: request }))
}, { capture: true })

send({ kind: 'loaded' })

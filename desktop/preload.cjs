const {contextBridge,ipcRenderer}=require('electron')
contextBridge.exposeInMainWorld('bright',(cmd,value)=>ipcRenderer.invoke('bright',cmd,value))

ipcRenderer.on('focus-state',(_,value)=>window.dispatchEvent(new CustomEvent(value?'focus-enter':'focus-leave')))

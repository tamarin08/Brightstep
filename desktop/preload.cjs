const {contextBridge,ipcRenderer}=require('electron')
contextBridge.exposeInMainWorld('bright',(cmd,value)=>ipcRenderer.invoke('bright',cmd,value))

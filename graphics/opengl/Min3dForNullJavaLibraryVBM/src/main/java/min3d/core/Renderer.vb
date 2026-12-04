' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot 
'   
Namespace AllBinary

    Public Interface Renderer
        Overloads Sub onSurfaceCreated(ByVal gl_ As GL10, ByVal config As EGLConfig)
        Overloads Sub onSurfaceChanged(ByVal gl_ As GL10, ByVal width As Integer, ByVal height As Integer)
        Overloads Sub onDrawFrame(ByVal gl_ As GL10)
    End Interface

End Namespace


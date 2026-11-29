' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullOpenGLTextureProcessor
        Public Shared f_instance As OpenGLObject3dProcessor

        Shared Sub New()
            NullOpenGLTextureProcessor.f_instance = New OpenGLObject3dProcessor()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLObject3dProcessor
        Return NullOpenGLTextureProcessor.f_instance
        End Function
    End Class

End Namespace


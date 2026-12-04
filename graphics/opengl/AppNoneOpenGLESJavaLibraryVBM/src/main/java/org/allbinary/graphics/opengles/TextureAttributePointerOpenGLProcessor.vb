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

    Public Class TextureAttributePointerOpenGLProcessor
        Inherits ObjectThreedOpenGLProcessor
        Public Shared f_instance As TextureAttributePointerOpenGLProcessor

        Shared Sub New()
            TextureAttributePointerOpenGLProcessor.f_instance = New TextureAttributePointerOpenGLProcessor()
        End Sub
    

        Public Shared Overloads Function getInstance() As TextureAttributePointerOpenGLProcessor
        Return TextureAttributePointerOpenGLProcessor.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub process(ByVal gl_ As GL10, ByVal anyType As Object)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    End Class

End Namespace


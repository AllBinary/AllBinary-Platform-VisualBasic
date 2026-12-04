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

    Public Class WithNormalAttributePointerOpenGLProcessor
        Inherits ObjectThreedOpenGLProcessor
        Public Shared f_instance As WithNormalAttributePointerOpenGLProcessor

        Shared Sub New()
            WithNormalAttributePointerOpenGLProcessor.f_instance = New WithNormalAttributePointerOpenGLProcessor()
        End Sub
    

        Public Shared Overloads Function getInstance() As WithNormalAttributePointerOpenGLProcessor
        Return WithNormalAttributePointerOpenGLProcessor.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub process(ByVal gl_ As GL10, ByVal aObject3d As Object)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    End Class

End Namespace


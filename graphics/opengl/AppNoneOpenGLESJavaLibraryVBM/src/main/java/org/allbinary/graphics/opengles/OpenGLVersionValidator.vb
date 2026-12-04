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

    Public Class OpenGLVersionValidator
        Public f_EGL_CONTEXT_CLIENT_VERSION_VALUE As Integer
        Public Shared f_instance As OpenGLVersionValidator

        Shared Sub New()
            OpenGLVersionValidator.f_instance = New OpenGLVersionValidator()
        End Sub

        Public Sub New()
            Me.jfields_OpenGLVersionValidator()
        End Sub

        Private Sub jfields_OpenGLVersionValidator()
            Me.f_EGL_CONTEXT_CLIENT_VERSION_VALUE = -1
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLVersionValidator
        Return OpenGLVersionValidator.f_instance
        End Function
    

        Public Overridable Overloads Function isGL31OrHigher() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function isAvailable(ByVal glVersionRequired As String) As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub setShaderComposite(ByVal shaderComposite_ As ShaderComposite, ByVal anyType As Object)
        End Sub
    End Class

End Namespace


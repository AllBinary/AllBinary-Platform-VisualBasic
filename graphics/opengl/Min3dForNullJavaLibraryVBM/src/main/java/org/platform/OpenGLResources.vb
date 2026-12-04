' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLResources
        Public Shared f_instance As OpenGLResources

        Shared Sub New()
            OpenGLResources.f_instance = New OpenGLResources()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLResources
        Return OpenGLResources.f_instance
        End Function
    

        Public Overridable Overloads Sub init()
        End Sub
    

        Public Overridable Overloads Function isExcluded(ByVal name As String) As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getIdentifier(ByVal name As String, ByVal defType As String, ByVal defPackage As String) As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function openRawResource(ByVal id_ As Integer) As InputStream
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function openRawResourceFromName(ByVal resourceName As String) As InputStream
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getResourceAsStream(ByVal resourceName As String) As InputStream
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getPackageName() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    End Class

End Namespace


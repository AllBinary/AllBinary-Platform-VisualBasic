' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class MediaIOUtil
        Public Shared f_instance As MediaIOUtil

        Shared Sub New()
            MediaIOUtil.f_instance = New MediaIOUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As MediaIOUtil
        Return MediaIOUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getReaderFormatNames() As String()
        Return ImageIO.getReaderFormatNames()
        End Function
    

        Public Overridable Overloads Function getWriterFormatNames() As String()
        Return ImageIO.getWriterFormatNames()
        End Function
    End Class

End Namespace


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

    Public Class AbXslHelper
        Public Shared f_instance As AbXslHelper

        Shared Sub New()
            AbXslHelper.f_instance = New AbXslHelper()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As AbXslHelper
        Return AbXslHelper.f_instance
        End Function
    

        Public Overridable Overloads Function translate(ByVal xslFile As AbFile, ByVal xmlFile As AbFile) As String
        Return Me.translate(xslFile.getAbsolutePath(), xmlFile.getAbsolutePath())
        End Function
    

        Public Overridable Overloads Function translate(ByVal xslPath As AbPath, ByVal xmlPath As AbPath) As String
        Return Me.translate(xslPath.getPath(), xmlPath.getPath())
        End Function
    

        Public Overridable Overloads Function translate(ByVal xsltFilePath As String, ByVal xmlFilePath As String) As String
        Try
            Dim outputStream_ As ByteArrayOutputStream = New ByteArrayOutputStream()
            Return JR.toString(XslHelper.getInstance().translate(New StreamSource(xsltFilePath), New StreamSource(xmlFilePath), New StreamResult(outputStream_)))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace


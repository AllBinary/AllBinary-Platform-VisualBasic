' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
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

    Public Class BasicErrorNodeUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function [get](ByVal document As Document, ByVal errorText As String) As Node
        Try
            Dim node As Node = document.createElement(ErrorData.getInstance().f_NAME)
            node.appendChild(ModDomHelper.createNameValueNodes(document, ErrorData.getInstance().f_TEXT, errorText))
            Return node
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(New JException("Error Node Creation Failure"))
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace


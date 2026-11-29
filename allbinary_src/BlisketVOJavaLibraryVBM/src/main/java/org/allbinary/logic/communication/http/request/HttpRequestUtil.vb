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

    Public Class HttpRequestUtil
        Public Shared f_instance As HttpRequestUtil

        Shared Sub New()
            HttpRequestUtil.f_instance = New HttpRequestUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As HttpRequestUtil
        Return HttpRequestUtil.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getLastSeparatorIndex(ByVal requestPath As String) As Integer
        Dim beginIndex As Integer = JString.lastIndexOf(requestPath, AbPathData.getInstance().f_SEPARATOR)
        If beginIndex < 0 Then
            beginIndex = JString.lastIndexOf(requestPath, ("" & "\" & ""))
        End If
        Return beginIndex
        End Function
    

        Public Overridable Overloads Function generateFileName(ByVal requestPath As String) As String
        Dim beginIndex As Integer = Me.getLastSeparatorIndex(requestPath)
        If beginIndex < 0 Then
            Return requestPath
        Else
            Return JString.substring(requestPath, beginIndex + 1)
        End If
        End Function
    End Class

End Namespace


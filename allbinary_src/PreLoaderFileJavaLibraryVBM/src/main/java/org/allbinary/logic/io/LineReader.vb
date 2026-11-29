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

    Public Class LineReader
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_fileName As String
        Public f_string As String
        Public f_index As Integer
        Public f_idFile As AbFileInputStream
        Public f_idData As DataInputStream

        Private Sub jfields_LineReader()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_index = 0
        End Sub
    

        Public Sub New(ByVal fileName As String)
            Me.jfields_LineReader()
        Try
            Dim bytes As SByte() = New SByte((100000) - 1) {}
            Me.f_fileName = fileName
            Me.f_idFile = New AbFileInputStream(fileName)
            Me.f_idFile.read(bytes)
            Me.f_string = JString.newString(bytes)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put("File: " & JR.str(fileName), Me, "LineReader", e)
            If True Then
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function hasNext() As Boolean
        Try
            Dim nextIndex As Integer = JString.indexOf(Me.f_string, CommonSeps.getInstance().f_NEW_LINE, Me.f_index)
            If nextIndex = (-1) Then
                Return False
            End If
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "hasNext", e)
            If True Then
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function [next]() As String
        Try
            Dim nextIndex As Integer = JString.indexOf(Me.f_string, CommonSeps.getInstance().f_NEW_LINE, Me.f_index)
            If nextIndex = (-1) Then
                Throw JR.toThrow(New JException("next() should have been called first"))
            End If
            Dim temp As String = JString.substring(Me.f_string, Me.f_index, nextIndex)
            Me.f_index = nextIndex + 1
            Return temp
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "next", e)
            If True Then
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace


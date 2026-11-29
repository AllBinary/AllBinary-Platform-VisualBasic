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

    Public Class SmallInsert
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_fileName As String
        Public f_string As String

        Private Sub jfields_SmallInsert()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal fileName As String)
            Me.jfields_SmallInsert()
        Me.f_fileName = fileName
        Me.f_string = AbFileSystem.getInstance().readAsString(fileName)
        End Sub
    

        Public Overridable Overloads Function atBeginning(ByVal text As String) As Boolean
        Try
            Dim idFile As FileOutputStream = New FileOutputStream(Me.f_fileName)
            Dim idOutData As DataOutputStream = New DataOutputStream(idFile)
            idOutData.writeBytes(JR.str(text) & JR.str(Me.f_string))
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_IDLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "insertAtBeginning", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function after(ByVal text As String, ByVal after_ As String) As Boolean
        Try
            Dim index As Integer = JString.indexOf(Me.f_string, after_)
            If index < 0 Then
                JSystem.f_out.println("No such start: " & JR.str(after_) & " in: " & JR.str(Me.f_string))
                Return False
            End If
            index = index + JString.length(after_)
            Dim start As String = JString.substring(Me.f_string, 0, index)
            Dim [end] As String = JString.substring(Me.f_string, index + 1, JString.length(Me.f_string))
            Dim idFile As FileOutputStream = New FileOutputStream(Me.f_fileName)
            Dim idOutData As DataOutputStream = New DataOutputStream(idFile)
            idOutData.writeBytes(JR.str(start) & JR.str(text) & JR.str([end]))
            idOutData.close()
            idFile.close()
            Return True
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_IDLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "after", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function atEnd(ByVal text As String) As Boolean
        Try
            Dim idFile As FileOutputStream = New FileOutputStream(Me.f_fileName)
            Dim idOutData As DataOutputStream = New DataOutputStream(idFile)
            idOutData.writeBytes(JR.str(Me.f_string) & JR.str(text))
            Return True
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_IDLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "insertAtEnd", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace


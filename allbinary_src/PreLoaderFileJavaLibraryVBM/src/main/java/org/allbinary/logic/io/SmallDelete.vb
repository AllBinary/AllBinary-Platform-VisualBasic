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

    Public Class SmallDelete
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_fileName As String
        Public f_string As String

        Private Sub jfields_SmallDelete()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal fileName As String)
            Me.jfields_SmallDelete()
        Me.f_fileName = fileName
        Me.f_string = AbFileSystem.getInstance().readAsString(fileName)
        End Sub
    

        Public Overridable Overloads Function deleteAtStart(ByVal start As String, ByVal [end] As String) As Boolean
        Try
            Dim beginIndex As Integer = 0
            Dim endIndex As Integer = 0
            beginIndex = JString.indexOf(Me.f_string, start)
            endIndex = JString.indexOf(Me.f_string, [end])
            If ((((endIndex > beginIndex) AndAlso (beginIndex >= 0)) AndAlso (endIndex >= 0)) AndAlso (beginIndex < 10)) AndAlso (endIndex < 525) Then
                Dim text As String = JString.substring(Me.f_string, endIndex, JString.length(Me.f_string))
                Dim idFile As FileOutputStream = New FileOutputStream(Me.f_fileName)
                Dim idOutData As DataOutputStream = New DataOutputStream(idFile)
                idOutData.writeBytes(text)
                Return True
            End If
            Return False
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_IDLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "deleteAtStart", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function deleteBetween(ByVal start As String, ByVal [end] As String, ByVal newText As String) As Boolean
        Try
            Dim beginIndex As Integer = 0
            Dim endIndex As Integer = 0
            beginIndex = JString.indexOf(Me.f_string, start)
            endIndex = JString.indexOf(Me.f_string, [end])
            If ((((endIndex > beginIndex) AndAlso (beginIndex >= 0)) AndAlso (endIndex >= 0)) AndAlso (beginIndex < 50)) AndAlso (endIndex < 425) Then
                Dim newStart As String = JString.substring(Me.f_string, 0, beginIndex)
                Dim text As String = JString.substring(Me.f_string, endIndex + JString.length([end]), JString.length(Me.f_string))
                Dim idFile As FileOutputStream = New FileOutputStream(Me.f_fileName)
                Dim idOutData As DataOutputStream = New DataOutputStream(idFile)
                idOutData.writeBytes(JR.str(newStart) & JR.str(newText) & JR.str(text))
                Return True
            End If
            Return False
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_IDLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "deleteAtStart", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace


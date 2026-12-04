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

    Public Class GuiLog
        Public f_logFormatUtil As LogFormatUtil
        Public f_commonStrings As CommonStrings
        Public Shared f_instance As GuiLog

        Shared Sub New()
            GuiLog.f_instance = New GuiLog()
        End Sub

        Private Sub jfields_GuiLog()
            Me.f_logFormatUtil = LogFormatUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As GuiLog
        Return GuiLog.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_GuiLog()
        End Sub
    

        Public Overridable Overloads Sub showDialog(ByVal msg As String)
        Dim [error] As JDialog = New JDialog()
        Dim size As Integer = JString.length(msg) * 9
        Dim x As Integer = size
        If x > 550 Then
        x = 550
        End If
        [error].getContentPane().setLayout(New GridLayout(1, 1))
        If size > 255 Then
            Dim y As Integer = 550
            [error].setSize(x, y)
            [error].getContentPane().add(New JScrollPane(New JTextArea(msg)))
        ElseIf size > 0 Then
            Dim y As Integer = 50
            [error].setSize(x, y)
            [error].getContentPane().add(New JScrollPane(New JLabel(msg)))
        End If
        [error].show()
        End Sub
    

        Public Overridable Overloads Function put(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String) As String
        Return Me.put(specialMessage, anyType, functionName, Nothing)
        End Function
    

        Public Overridable Overloads Function put(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String, ByVal exception_ As JException) As String
        Try
            Dim data As String = Me.f_logFormatUtil.[get](specialMessage, JR.getClass(anyType), functionName, exception_)
            Me.showDialog(data)
            JSystem.f_out.println(data)
            Return data
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me, "put", e)
            Return "Logging Error"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function put(ByVal specialMessage As String, ByVal className As String, ByVal functionName As String) As String
        Return Me.put(specialMessage, className, functionName, Nothing)
        End Function
    

        Public Overridable Overloads Function put(ByVal specialMessage As String, ByVal className As String, ByVal functionName As String, ByVal exception_ As JException) As String
        Try
            Dim data As String = Me.f_logFormatUtil.[get](specialMessage, className, functionName, exception_)
            Me.showDialog(data)
            JSystem.f_out.println(data)
            Return data
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me, "put", e)
            Return "Logging Error"
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace


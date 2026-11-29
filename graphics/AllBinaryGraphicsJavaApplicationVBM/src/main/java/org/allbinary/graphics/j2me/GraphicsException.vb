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

    Public Class GraphicsException
        Inherits JException
        Public f_logUtil As LogUtil
        Public f_guiLog As GuiLog

        Private Sub jfields_GraphicsException()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_guiLog = GuiLog.getInstance()
        End Sub
    

        Public Sub New(ByVal msg As String, ByVal obj As Object, ByVal method As String)
            MyBase.New(msg)
            Me.jfields_GraphicsException()
        
        Try
            Me.f_guiLog.showDialog(msg)
            Me.f_logUtil.put(msg, obj, method, Me)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Sub New(ByVal msg As String, ByVal className As String, ByVal method As String)
            MyBase.New(msg)
            Me.jfields_GraphicsException()
        
        Try
            Me.f_guiLog.showDialog(msg)
            Me.f_logUtil.put(msg, className, method, Me)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace


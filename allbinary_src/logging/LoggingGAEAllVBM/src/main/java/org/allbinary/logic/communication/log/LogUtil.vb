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

    Public Class LogUtil
        Public f_logger As Logger
        Public f_logFormatUtil As LogFormatUtil
        Public Shared f_instance As LogUtil

        Shared Sub New()
            LogUtil.f_instance = New LogUtil()
        End Sub

        Private Sub jfields_LogUtil()
            Me.f_logger = Logger.getLogger("LogUtil")
            Me.f_logFormatUtil = LogFormatUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As LogUtil
        Return LogUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_LogUtil()
        End Sub
    

        Public Overridable Overloads Sub putL(ByVal log_ As Log)
        Dim specialMessage As String = log_.getSpecialMessage()
        Dim anyType As Object = log_.getObject()
        Dim functionName As String = log_.getFunctionName()
        Dim exception_ As Object = log_.getThrowable()
        Me.put(specialMessage, anyType, functionName, exception_)
        End Sub
    

        Public Overridable Overloads Sub putF(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String)
        Me.put(specialMessage, anyType, functionName, NullUtil.getInstance().f_NULL_OBJECT)
        End Sub
    

        Public Overridable Overloads Sub putFS(ByVal specialMessage As String, ByVal className As String, ByVal functionName As String)
        Me.putS(specialMessage, className, functionName, NullUtil.getInstance().f_NULL_OBJECT)
        End Sub
    

        Public Overridable Overloads Sub put(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String, ByVal exception_ As Object)
        Try
            Dim className As String = CommonStrings.getInstance().f_EMPTY
            Dim clazz As String = JR.getClass(anyType)
            If clazz IsNot Nothing Then
                className = clazz
            End If
            Dim message As String = Me.f_logFormatUtil.getS(className, functionName, specialMessage)
            If exception_ IsNot Nothing Then
                Me.f_logger.log(Level.f_SEVERE, message, exception_)
            Else
                Me.f_logger.log(Level.f_INFO, message)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub putS(ByVal specialMessage As String, ByVal className As String, ByVal functionName As String, ByVal exception_ As Object)
        Try
            Dim message As String = Me.f_logFormatUtil.getS(className, functionName, specialMessage)
            If exception_ IsNot Nothing Then
                Me.f_logger.log(Level.f_SEVERE, message, exception_)
            Else
                Me.f_logger.log(Level.f_INFO, message)
            End If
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


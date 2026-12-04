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

    Public Class ExceptionUtil
        Public f_NONE As String
        Public Shared f_instance As ExceptionUtil
        Public Shared f_PRETEND_EXCEPTION As JException

        Shared Sub New()
            ExceptionUtil.f_instance = New ExceptionUtil()
            ExceptionUtil.f_PRETEND_EXCEPTION = New JException("Not Really An Exception")
        End Sub

        Private Sub jfields_ExceptionUtil()
            Me.f_NONE = "No Stack Trace"
        End Sub
    

        Public Shared Overloads Function getInstance() As ExceptionUtil
        Return ExceptionUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ExceptionUtil()
        End Sub
    

        Public Overridable Overloads Function getStackTrace(ByVal e As JThrowable) As String
        If e IsNot Nothing Then
            Dim byteArrayOutputStream_ As ByteArrayOutputStream = New ByteArrayOutputStream()
            Dim printStream_ As PrintStream = New PrintStream(byteArrayOutputStream_)
            e.printStackTrace(printStream_)
            Dim output As String = JR.toString(byteArrayOutputStream_)
            Return JString.newString(output)
        End If
        Return Me.f_NONE
        End Function
    End Class

End Namespace


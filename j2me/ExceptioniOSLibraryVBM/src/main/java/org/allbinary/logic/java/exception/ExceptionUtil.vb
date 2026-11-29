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
        Public f_PRETEND_EXCEPTION As JException
        Public f_NONE As String
        Public Shared f_instance As ExceptionUtil

        Shared Sub New()
            ExceptionUtil.f_instance = New ExceptionUtil()
        End Sub

        Private Sub jfields_ExceptionUtil()
            Me.f_PRETEND_EXCEPTION = New JException("Not Really An Exception")
            Me.f_NONE = "No Stack Trace"
        End Sub
    

        Public Shared Overloads Function getInstance() As ExceptionUtil
        Return ExceptionUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ExceptionUtil()
        End Sub
    

        Public Overridable Overloads Function getStackTrace(ByVal e As JThrowable) As String
        Dim bs As ByteArrayOutputStream = New ByteArrayOutputStream()
        e.printStackTrace()
        Dim output As String = JR.toString(bs)
        If output IsNot Nothing Then
            Return JString.newString(output)
        End If
        Return Me.f_NONE
        End Function
    End Class

End Namespace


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

    Public Class Log
        Public f_logFormatUtil As LogFormatUtil
        Public f_specialMessage As String
        Public f_anyType As Object
        Public f_functionName As String
        Public f_exception As Object

        Private Sub jfields_Log()
            Me.f_logFormatUtil = LogFormatUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String, ByVal exception As Object)
            Me.jfields_Log()
        Me.f_specialMessage = specialMessage
        Me.f_anyType = anyType
        Me.f_functionName = functionName
        Me.f_exception = exception
        End Sub
    

        Public Overridable Overloads Function getSpecialMessage() As String
        Return Me.f_specialMessage
        End Function
    

        Public Overridable Overloads Function getObject() As Object
        Return Me.f_anyType
        End Function
    

        Public Overridable Overloads Function getFunctionName() As String
        Return Me.f_functionName
        End Function
    

        Public Overridable Overloads Function getThrowable() As Object
        Return Me.f_exception
        End Function
    

        Public Overrides Function ToString() As String
        Dim className As String = CommonStrings.getInstance().f_EMPTY
        Dim clazz As String = JR.getClass(Me.f_anyType)
        If clazz IsNot Nothing Then
            className = clazz
        End If
        Return Me.f_logFormatUtil.[get](className, Me.f_functionName, Me.f_specialMessage, Me.f_exception)
        End Function
    End Class

End Namespace


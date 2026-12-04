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

    Public Class LogFormatUtil
        Public f_timeStampUtil As TimeStampUtil
        Public f_commonSeps As CommonSeps
        Public f_NONE As String
        Public f_LOG_ERROR As String
        Public f_EMPTY As String
        Public f_STACK_TRACE As String
        Public f_TIME As String
        Public f_CLASS_NAME As String
        Public f_FUNCTION_CALL As String
        Public f_SPECIAL_MESSAGE As String
        Public f_stringUtil As StringUtil
        Public f_exceptionUtil As ExceptionUtil
        Public f_nullUtil As NullUtil
        Public Shared f_instance As LogFormatUtil

        Shared Sub New()
            LogFormatUtil.f_instance = New LogFormatUtil()
        End Sub

        Private Sub jfields_LogFormatUtil()
            Me.f_timeStampUtil = TimeStampUtil.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_NONE = "None"
            Me.f_LOG_ERROR = ("" & ChrW(10) & "Log-Error: ")
            Me.f_EMPTY = "Empty"
            Me.f_STACK_TRACE = ("" & ChrW(10) & "Stack Trace: ")
            Me.f_TIME = "Time: "
            Me.f_CLASS_NAME = Me.f_commonSeps.f_SPACE
            Me.f_FUNCTION_CALL = CommonLabels.getInstance().f_COLON_SEP
            Me.f_SPECIAL_MESSAGE = "> "
            Me.f_stringUtil = StringUtil.getInstance()
            Me.f_exceptionUtil = ExceptionUtil.getInstance()
            Me.f_nullUtil = NullUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As LogFormatUtil
        Return LogFormatUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_LogFormatUtil()
        End Sub
    

        Public Overridable Overloads Function [get](ByVal className As String, ByVal functionName As String, ByVal specialMessage As String, ByVal exception_ As Object) As String
        Dim stringBuffer As StringMaker = Me.getF(className, functionName)
        stringBuffer.append(Me.getO(exception_))
        stringBuffer.append(Me.f_SPECIAL_MESSAGE)
        stringBuffer.append(specialMessage)
        stringBuffer.append(Me.f_commonSeps.f_NEW_LINE)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getS(ByVal className As String, ByVal functionName As String, ByVal specialMessage As String) As String
        Dim stringBuffer As StringMaker = Me.getF(className, functionName)
        stringBuffer.append(Me.f_SPECIAL_MESSAGE)
        stringBuffer.append(specialMessage)
        stringBuffer.append(Me.f_commonSeps.f_NEW_LINE)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overloads Function getF(ByVal className As String, ByVal functionName As String) As StringMaker
        If functionName Is Nothing Then
            functionName = Me.f_NONE
        End If
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_TIME)
        stringBuffer.append(Me.f_timeStampUtil.getAsString())
        stringBuffer.append(Me.f_CLASS_NAME)
        stringBuffer.append(className)
        stringBuffer.append(Me.f_FUNCTION_CALL)
        stringBuffer.append(functionName)
        Return stringBuffer
        End Function
    

        Public Overridable Overloads Function getO(ByVal exception_ As Object) As String
        If Not JR.same(exception_, Me.f_nullUtil.f_NULL_OBJECT) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(Me.f_LOG_ERROR)
            Dim exceptionAsString As String = JR.toString(exception_)
            If exceptionAsString IsNot Nothing Then
                stringBuffer.append(exceptionAsString)
            Else
                stringBuffer.append(Me.f_EMPTY)
            End If
            stringBuffer.append(Me.f_STACK_TRACE)
            If Not JR.same(exception_, Me.f_nullUtil.f_NULL_OBJECT) Then
                stringBuffer.append(Me.f_exceptionUtil.getStackTrace(CType(exception_, JThrowable)))
            Else
                stringBuffer.append(Me.f_stringUtil.f_NULL_STRING)
            End If
            Return JR.toString(stringBuffer)
        Else
            Return StringUtil.getInstance().f_EMPTY_STRING
        End If
        End Function
    End Class

End Namespace


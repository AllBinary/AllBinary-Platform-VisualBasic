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
        Public f_logFormatUtil As LogFormatUtil
        Public f_LOG_SUCCESS As String
        Public Shared f_instance As LogUtil

        Shared Sub New()
            LogUtil.f_instance = New LogUtil()
        End Sub

        Private Sub jfields_LogUtil()
            Me.f_logFormatUtil = LogFormatUtil.getInstance()
            Me.f_LOG_SUCCESS = "org.allbinary: "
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
        Dim exception As Object = log_.getThrowable()
        Me.put(specialMessage, anyType, functionName, exception)
        End Sub
    

        Public Overridable Overloads Sub putF(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String)
        Dim className As String = CommonStrings.getInstance().f_EMPTY
        If JR.getClass(anyType) IsNot Nothing Then
            className = JString.newString(JR.toString(New StringMaker().append(JR.getClass(anyType)).append(CommonSeps.getInstance().f_COLON).append(JInteger.toHexString(TsUtil.getInstance().hashCode(anyType)))))
        End If
        Dim message As String = Me.f_logFormatUtil.getS(className, functionName, specialMessage)
        JSystem.f_out.print(Me.f_LOG_SUCCESS)
        JSystem.f_out.println(message)
        End Sub
    

        Public Overridable Overloads Sub putFS(ByVal specialMessage As String, ByVal className As String, ByVal functionName As String)
        Dim message As String = Me.f_logFormatUtil.getS(className, functionName, specialMessage)
        JSystem.f_out.print(Me.f_LOG_SUCCESS)
        JSystem.f_out.println(message)
        End Sub
    

        Public Overridable Overloads Sub put(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String, ByVal exception As Object)
        Dim className As String = CommonStrings.getInstance().f_EMPTY
        If JR.getClass(anyType) IsNot Nothing Then
            Dim hashCodeValue As Integer = TsUtil.getInstance().hashCode(anyType)
            Dim hexString As String = JInteger.toHexString(hashCodeValue)
            className = JString.newString(JR.toString(New StringMaker().append(JR.getClass(anyType)).append(CommonSeps.getInstance().f_COLON).append(hexString)))
        End If
        Dim message As String = Me.f_logFormatUtil.[get](className, functionName, specialMessage, exception)
        JSystem.f_out.print(Me.f_LOG_SUCCESS)
        JSystem.f_out.println(message)
        End Sub
    End Class

End Namespace


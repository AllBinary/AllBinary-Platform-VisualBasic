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
        Public f_commonSeps As CommonSeps
        Public f_logFormatUtil As LogFormatUtil
        Public f_LABEL As String
        Public Shared f_instance As LogUtil

        Shared Sub New()
            LogUtil.f_instance = New LogUtil()
        End Sub

        Private Sub jfields_LogUtil()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_logFormatUtil = LogFormatUtil.getInstance()
            Me.f_LABEL = "org.allbinary"
        End Sub
    

        Public Shared Overloads Function getInstance() As LogUtil
        Return LogUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_LogUtil()
        End Sub
    

        Public Overridable Overloads Sub putL(ByVal log As Log)
        Dim specialMessage As String = log.getSpecialMessage()
        Dim anyType As Object = log.getObject()
        Dim functionName As String = log.getFunctionName()
        Dim exception As Object = log.getThrowable()
        Me.put(specialMessage, anyType, functionName, exception)
        End Sub
    

        Public Overridable Overloads Sub putF(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String)
        Me.put(specialMessage, anyType, functionName, NullUtil.getInstance().f_NULL_OBJECT)
        End Sub
    

        Public Overridable Overloads Sub putFS(ByVal specialMessage As String, ByVal [string] As String, ByVal functionName As String)
        Me.putS(specialMessage, [string], functionName, NullUtil.getInstance().f_NULL_OBJECT)
        End Sub
    

        Public Overridable Overloads Sub put(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String, ByVal exception As Object)
        Dim className As String = Me.f_LABEL
        className = JString.newString(JR.toString(New StringMaker().append(JR.getClass(anyType)).append(Me.f_commonSeps.f_COLON).append(JInteger.toHexString(TsUtil.getInstance().hashCode(anyType)))))
        Dim message As String = Me.f_logFormatUtil.[get](className, functionName, specialMessage, exception)
        android.f_util.f_Log.i(Me.f_LABEL, message)
        End Sub
    

        Public Overridable Overloads Sub putS(ByVal specialMessage As String, ByVal [string] As String, ByVal functionName As String, ByVal exception As Object)
        Dim className As String = Me.f_LABEL
        className = JString.newString(JR.toString(New StringMaker().append([string]).append(Me.f_commonSeps.f_COLON).append(JInteger.toHexString(TsUtil.getInstance().hashCode([string])))))
        Dim message As String = Me.f_logFormatUtil.[get](className, functionName, specialMessage, exception)
        android.f_util.f_Log.i(Me.f_LABEL, message)
        End Sub
    End Class

End Namespace


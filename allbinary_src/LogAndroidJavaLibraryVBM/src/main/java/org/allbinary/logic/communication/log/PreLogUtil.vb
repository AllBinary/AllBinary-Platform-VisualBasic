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

    Public Class PreLogUtil
        Public Const f_LABEL As String = "org.allbinary"
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub put(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String)
        PreLogUtil.putOE(specialMessage, anyType, functionName, NullUtil.getInstance().f_NULL_OBJECT)
        End Sub
    

        Public Shared Overloads Sub putOE(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String, ByVal exception As Object)
        Dim className As String = PreLogUtil.f_LABEL
        Dim actualClassName As String = JR.getClass(anyType)
        If actualClassName IsNot Nothing Then
            className = actualClassName
        End If
        Dim message As String = LogFormatUtil.getInstance().[get](className, functionName, specialMessage, exception)
        android.f_util.f_Log.i(PreLogUtil.f_LABEL, message)
        End Sub
    

        Public Shared Overloads Sub putS(ByVal specialMessage As String, ByVal className As String, ByVal functionName As String)
        PreLogUtil.putSE(specialMessage, className, functionName, NullUtil.getInstance().f_NULL_OBJECT)
        End Sub
    

        Public Shared Overloads Sub putSE(ByVal specialMessage As String, ByVal className As String, ByVal functionName As String, ByVal exception As Object)
        Dim message As String = LogFormatUtil.getInstance().[get](className, functionName, specialMessage, exception)
        android.f_util.f_Log.i(className, message)
        End Sub
    End Class

End Namespace


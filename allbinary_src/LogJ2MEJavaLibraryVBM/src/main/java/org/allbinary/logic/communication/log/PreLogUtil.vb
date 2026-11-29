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
        Public Const f_LOG_SUCCESS As String = "org.allbinary: "
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub put(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String)
        PreLogUtil.putOE(specialMessage, anyType, functionName, NullUtil.getInstance().f_NULL_OBJECT)
        End Sub
    

        Public Shared Overloads Sub putOE(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String, ByVal exception As Object)
        Dim className As String = CommonStrings.getInstance().f_EMPTY
        If JR.getClass(anyType) IsNot Nothing Then
            className = JString.newString(JR.getClass(anyType))
        End If
        Dim message As String = LogFormatUtil.getInstance().[get](className, functionName, specialMessage, exception)
        JSystem.f_out.print(PreLogUtil.f_LOG_SUCCESS)
        JSystem.f_out.println(message)
        End Sub
    

        Public Shared Overloads Sub putS(ByVal specialMessage As String, ByVal className As String, ByVal functionName As String)
        PreLogUtil.putSE(specialMessage, className, functionName, NullUtil.getInstance().f_NULL_OBJECT)
        End Sub
    

        Public Shared Overloads Sub putSE(ByVal specialMessage As String, ByVal className As String, ByVal functionName As String, ByVal exception As Object)
        Dim message As String = LogFormatUtil.getInstance().[get](className, functionName, specialMessage, exception)
        JSystem.f_out.print(PreLogUtil.f_LOG_SUCCESS)
        JSystem.f_out.println(message)
        End Sub
    

        Public Shared Overloads Function getClassName(ByVal anyType As Object) As String
        Return JR.getClass(anyType)
        End Function
    End Class

End Namespace


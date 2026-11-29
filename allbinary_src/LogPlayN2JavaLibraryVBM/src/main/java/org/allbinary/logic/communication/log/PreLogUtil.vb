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

    Public MustInherit Class PreLogUtil
        Public Const f_LOG_SUCCESS As String = "org.allbinary: "
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub put(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String)
        Dim className As String = PreLogUtil.getClassName(anyType)
        If className Is Nothing Then
            className = CommonStrings.getInstance().f_EMPTY
        End If
        className = JR.toString(New StringMaker().append(className).append(CommonSeps.getInstance().f_FORWARD_SLASH).append(StringUtil.getInstance().toString(anyType)))
        Dim message As String = LogFormatUtil.getInstance().getS(className, functionName, specialMessage)
        PlayN.getInstance().log().debug(JR.str(PreLogUtil.f_LOG_SUCCESS) & JR.str(message))
        End Sub
    

        Public Shared Overloads Sub putOE(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String, ByVal exception As Object)
        Dim className As String = PreLogUtil.getClassName(anyType)
        If className Is Nothing Then
            className = CommonStrings.getInstance().f_EMPTY
        End If
        className = JR.toString(New StringMaker().append(className).append(CommonSeps.getInstance().f_FORWARD_SLASH).append(StringUtil.getInstance().toString(anyType)))
        Dim message As String = LogFormatUtil.getInstance().[get](className, functionName, specialMessage, exception)
        PlayN.getInstance().log().[error](JR.str(PreLogUtil.f_LOG_SUCCESS) & JR.str(message), CType(exception, JThrowable))
        End Sub
    

        Public Shared Overloads Sub putS(ByVal specialMessage As String, ByVal className As String, ByVal functionName As String)
        Dim message As String = LogFormatUtil.getInstance().getS(className, functionName, specialMessage)
        PlayN.getInstance().log().debug(JR.str(PreLogUtil.f_LOG_SUCCESS) & JR.str(message))
        End Sub
    

        Public Shared Overloads Sub putSE(ByVal specialMessage As String, ByVal className As String, ByVal functionName As String, ByVal exception As Object)
        Dim message As String = LogFormatUtil.getInstance().[get](className, functionName, specialMessage, exception)
        PlayN.getInstance().log().[error](JR.str(PreLogUtil.f_LOG_SUCCESS) & JR.str(message), CType(exception, JThrowable))
        End Sub
    

        Public MustOverride Overloads Function getClassName(ByVal anyType As Object) As String
    End Class

End Namespace


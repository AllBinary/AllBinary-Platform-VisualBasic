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

    Public Class StoreWorkFlowWrapper
        Inherits WorkFlowWrapper
        Public f_logUtil As LogUtil

        Private Sub jfields_StoreWorkFlowWrapper()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal anyType As Object)
            MyBase.New(anyType)
            Me.jfields_StoreWorkFlowWrapper()
        
        End Sub
    

        Public Overloads Overrides Function getStoreName() As String
        Try
            Dim helperClass As String = JR.getClass(Me.getWorkFlowObject())
            Dim method_ As Method = helperClass.getMethod("getStoreName", Nothing)
            Dim result As String = CType(method_.invoke(Me.getWorkFlowObject(), Nothing), String)
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Reflection Exception"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "getStoreName()", e)
            End If
            Throw JR.toThrow(New JException([error]))
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace


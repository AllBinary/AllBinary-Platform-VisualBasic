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

    Public Class WorkFlowWrapper
        Implements WorkFlowInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_anyType As Object

        Private Sub jfields_WorkFlowWrapper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal anyType As Object)
            Me.jfields_WorkFlowWrapper()
        Me.f_anyType = anyType
        End Sub
    

        Public Overridable Overloads Function getWorkFlowObject() As Object
        Return Me.f_anyType
        End Function
    

        Public Overridable Overloads Function getName() As String
        Try
            Dim helperClass As String = JR.getClass(Me.f_anyType)
            Dim method_ As Method = helperClass.getMethod("getName", Nothing)
            Dim result As String = CType(method_.invoke(Me.f_anyType, Nothing), String)
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Reflection Exception"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getName()", e)
            End If
            Throw JR.toThrow(New JException([error]))
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getStoreName() As String
        Try
            Dim helperClass As String = JR.getClass(Me.f_anyType)
            Dim method_ As Method = helperClass.getMethod("getStoreName", Nothing)
            Dim result As String = CType(method_.invoke(Me.f_anyType, Nothing), String)
            Return result
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Reflection Exception"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getStoreName()", e)
            End If
            Throw JR.toThrow(New JException([error]))
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function process() As Object
        Try
            Dim helperClass As String = JR.getClass(Me.f_anyType)
            Dim method_ As Method = helperClass.getMethod(Me.f_commonStrings.f_PROCESS, Nothing)
            Dim result As Object = CObj(method_.invoke(Me.f_anyType, Nothing))
            Return result
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Reflection Exception"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_PROCESS, e)
            End If
            Throw JR.toThrow(New JException([error]))
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_WorkFlowInterface_getName_1() As String Implements WorkFlowInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_WorkFlowInterface_process_2() As Object Implements WorkFlowInterface.process
            Return Me.process()
        End Function
    End Class

End Namespace


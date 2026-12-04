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

    Public Class WorkFlowRequestHelper
        Inherits ModifyTable
        Public f_logUtil As LogUtil
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_workFlowInterface As WorkFlowInterface

        Private Sub jfields_WorkFlowRequestHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_WorkFlowRequestHelper()
        Me.f_workFlowInterface = NewWorkFlowFactory.getInstance().getInstance(Me.f_abeClientInformation, hashMap, pageContext)
        End Sub
    

        Public Overloads Overrides Function delete() As String
        Try
            Dim stringUtil_ As StringUtil = StringUtil.getInstance()
            WorkFlowEntityFactory.getInstance().create2().delete(Me.f_workFlowInterface.getName(), stringUtil_.f_EMPTY_STRING)
            Dim success As String = "Successfully Removed the workflow with " & JR.str(WorkFlowData.getInstance().f_NAME) & "= " & JR.str(Me.f_workFlowInterface.getName()) & " from "
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "delete()")
            End If
            Return success
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Try
                Dim [error] As String = "Failed to remove workflow with " & JR.str(WorkFlowData.getInstance().f_NAME) & "= " & JR.str(Me.f_workFlowInterface.getName()) & " from "
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                    Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "delete()", e)
                End If
                Throw JR.toThrow(New JException(e))
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e2 As JException = jt2
                Dim [error] As String = "Failed to get data from workflowinterface to set error string"
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                    Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "delete()", e2)
                End If
                Return [error]
                Else
                    Throw
                End If
            End Try
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function insert() As String
        Try
            Dim success As String = "New User Successfully added to the Users Table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "add()")
            End If
            Return success
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to add User"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "add()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function update() As String
        Try
            Dim success As String = "Updated WorkFlow Successfully"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "update()")
            End If
            Return success
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Dim [error] As String = "Failed to update WorkFlow"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "update()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace


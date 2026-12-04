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

    Public Class NewWorkFlowFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As NewWorkFlowFactory

        Shared Sub New()
            NewWorkFlowFactory.f_instance = New NewWorkFlowFactory()
        End Sub

        Private Sub jfields_NewWorkFlowFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As NewWorkFlowFactory
        Return NewWorkFlowFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_NewWorkFlowFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal hashMap As HashMap, ByVal pageContext As PageContext) As WorkFlowInterface
        Try
            Dim className As String = CType(hashMap.[get](DynamicObjectData.f_NAME), String)
            Dim params As Object() = New Object((2) - 1) {}
            Dim classes As String() = New String((2) - 1) {}
            classes(0) = JR.getClass(hashMap)
            classes(1) = AbeFactory.getInstance().getClass(abeClientInformation, "javax.servlet.jsp.PageContext")
            params(0) = CObj(hashMap)
            params(1) = CObj(pageContext)
            Dim anyType As Object = AbeFactory.getInstance().getInstance(abeClientInformation, className, classes, params)
            Return CType(New WorkFlowWrapper(anyType), WorkFlowInterface)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "getInstance(HashMap)", e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "getInstance(HashMap)", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal className As String) As WorkFlowInterface
        Try
            Dim stringUtil_ As StringUtil = StringUtil.getInstance()
            If (className IsNot Nothing) AndAlso (JString.compareTo(className, stringUtil_.f_EMPTY_STRING) <> 0) Then
                Dim anyType As Object = AbeFactory.getInstance().getInstance(abeClientInformation, className, Nothing, Nothing)
                Return CType(New WorkFlowWrapper(anyType), WorkFlowInterface)
            Else
            Throw JR.toThrow(New JException("No WorkFlow ClassName"))
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is LicensingException Then
                Dim e As LicensingException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace


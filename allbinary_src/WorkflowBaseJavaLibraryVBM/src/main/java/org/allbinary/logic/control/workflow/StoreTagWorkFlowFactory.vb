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

    Public Class StoreTagWorkFlowFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As StoreTagWorkFlowFactory

        Shared Sub New()
            StoreTagWorkFlowFactory.f_instance = New StoreTagWorkFlowFactory()
        End Sub

        Private Sub jfields_StoreTagWorkFlowFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As StoreTagWorkFlowFactory
        Return StoreTagWorkFlowFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_StoreTagWorkFlowFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext) As StoreWorkFlowInterface
        Try
            Dim workFlowClassName As String = CType(propertiesHashMap.[get](DynamicObjectData.f_NAME), String)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Creating WorkFlow: ")
                stringBuffer.append(workFlowClassName)
                stringBuffer.append("->")
                stringBuffer.append(JR.getClass(StoreTagWorkFlowFactory.f_instance))
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, commonStrings_.f_GET_INSTANCE)
            End If
            Dim params As Object() = New Object((2) - 1) {}
            Dim classes As String() = New String((2) - 1) {}
            classes(0) = JR.getClass(propertiesHashMap)
            classes(1) = AbeFactory.getInstance().getClass(abeClientInformation, "javax.servlet.jsp.PageContext")
            params(0) = CObj(propertiesHashMap)
            params(1) = CObj(pageContext)
            Return CType(AbeFactory.getInstance().getInstance(abeClientInformation, workFlowClassName, classes, params), StoreWorkFlowInterface)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim workFlowClassName As String = CType(propertiesHashMap.[get](DynamicObjectData.f_NAME), String)
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Error Creating WorkFlow: ")
                stringBuffer.append(workFlowClassName)
                stringBuffer.append("->")
                stringBuffer.append(JR.getClass(StoreTagWorkFlowFactory.f_instance))
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(JR.toString(stringBuffer), Me, commonStrings_.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim workFlowClassName As String = CType(propertiesHashMap.[get](DynamicObjectData.f_NAME), String)
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Error Creating WorkFlow: ")
                stringBuffer.append(workFlowClassName)
                stringBuffer.append("->")
                stringBuffer.append(JR.getClass(StoreTagWorkFlowFactory.f_instance))
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(JR.toString(stringBuffer), Me, commonStrings_.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace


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

    Public Class TagWorkFlowFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As TagWorkFlowFactory

        Shared Sub New()
            TagWorkFlowFactory.f_instance = New TagWorkFlowFactory()
        End Sub

        Private Sub jfields_TagWorkFlowFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As TagWorkFlowFactory
        Return TagWorkFlowFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TagWorkFlowFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext) As WorkFlowInterface
        Try
            Dim workFlowClassName As String = CType(propertiesHashMap.[get](DynamicObjectData.f_NAME), String)
            Dim params As Object() = New Object((2) - 1) {}
            Dim classes As String() = New String((2) - 1) {}
            classes(0) = JR.getClass(propertiesHashMap)
            classes(1) = AbeFactory.getInstance().getClass(abeClientInformation, "javax.servlet.jsp.PageContext")
            params(0) = CObj(propertiesHashMap)
            params(1) = CObj(pageContext)
            Return CType(AbeFactory.getInstance().getInstance(abeClientInformation, workFlowClassName, classes, params), WorkFlowInterface)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim workFlowClassName As String = CType(propertiesHashMap.[get](DynamicObjectData.f_NAME), String)
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Failed To Get Instance: ")
                stringBuffer.append(workFlowClassName)
                stringBuffer.append("->")
                stringBuffer.append(JR.getClass(TagWorkFlowFactory.f_instance))
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(JR.toString(stringBuffer), Me, commonStrings_.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim workFlowClassName As String = CType(propertiesHashMap.[get](DynamicObjectData.f_NAME), String)
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Failed To Get Instance: ")
                stringBuffer.append(workFlowClassName)
                stringBuffer.append("->")
                stringBuffer.append(JR.getClass(TagWorkFlowFactory.f_instance))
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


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

    Public Class BasicWorkFlow
        Implements WorkFlowInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_validationDomNodeInterface As ValidationComponentInterface
        Public f_propertiesHashMap As HashMap
        Public f_pageContext As PageContext

        Private Sub jfields_BasicWorkFlow()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_BasicWorkFlow()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_WORKFLOW) Then
            Me.f_logUtil.putF("Properties: " & JR.str(JR.toString(propertiesHashMap)), Me, "BasicWorkFlow()")
        End If
        Me.f_propertiesHashMap = propertiesHashMap
        Me.f_pageContext = pageContext
        Me.f_validationDomNodeInterface = CType(TransformFactory.getInstance().getInstance(Me.f_abeClientInformation, propertiesHashMap, pageContext), ValidationComponentInterface)
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return CType(Me.getPropertiesHashMap().[get](WorkFlowData.getInstance().f_NAME), String)
        End Function
    

        Public Overridable Overloads Function getPropertiesHashMap() As HashMap
        Return Me.f_propertiesHashMap
        End Function
    

        Public Overridable Overloads Function getPageContext() As PageContext
        Return Me.f_pageContext
        End Function
    

        Public Overridable Overloads Function process() As Object
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_WORKFLOW) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_PROCESS)
        End If
        If Me.f_validationDomNodeInterface.isValid().booleanValue() Then
            Me.f_pageContext.getOut().print(Me.f_validationDomNodeInterface.view())
            Return JInteger.valueOf(TagSupport.f_EVAL_BODY_INCLUDE)
        Else
            Me.f_pageContext.getOut().print(Me.f_validationDomNodeInterface.validationInfo())
            Return JInteger.valueOf(TagSupport.f_SKIP_BODY)
        End If
        End Function

        Private Function jimpl_WorkFlowInterface_getName_1() As String Implements WorkFlowInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_WorkFlowInterface_process_2() As Object Implements WorkFlowInterface.process
            Return Me.process()
        End Function
    End Class

End Namespace


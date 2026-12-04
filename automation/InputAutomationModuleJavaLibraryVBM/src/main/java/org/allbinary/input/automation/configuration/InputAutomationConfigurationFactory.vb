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

    Public Class InputAutomationConfigurationFactory
        Public f_logUtil As LogUtil
        Public f_inputAutomationConfiguration As InputAutomationConfiguration
        Public Shared f_instance As InputAutomationConfigurationFactory

        Shared Sub New()
            InputAutomationConfigurationFactory.f_instance = New InputAutomationConfigurationFactory()
        End Sub

        Private Sub jfields_InputAutomationConfigurationFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_inputAutomationConfiguration = Nothing
        End Sub
    

        Public Shared Overloads Function getInstance() As InputAutomationConfigurationFactory
        Return InputAutomationConfigurationFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_InputAutomationConfigurationFactory()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal abeClientInformation As AbeClientInformationInterface)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim INPUT_AUTOMATION_CONFIGURATION As String = "InputAutomationConfiguration"
        Dim file_ As File = InputAutomationConfiguration.getFile()
        If file_.isFile() Then
            logUtil_.putF("LoadingConfiguration", INPUT_AUTOMATION_CONFIGURATION, commonStrings_.f_INIT)
            Dim jaxbContext As JAXBContext = JAXBContext.newInstance("InputAutomationConfiguration")
            Dim unmarshaller As Unmarshaller = jaxbContext.createUnmarshaller()
            Dim root As JAXBElement = unmarshaller.unmarshal(New StreamSource(New FileInputStream(file_)), "InputAutomationConfiguration")
            Me.f_inputAutomationConfiguration = CType(root.getValue(), InputAutomationConfiguration)
            Dim inputAutomationModuleConfigurationList As List = Me.f_inputAutomationConfiguration.getInputAutomationModuleConfigurationList()
            logUtil_.putF("isInstalled: " & JR.str(Me.f_inputAutomationConfiguration.isInstalled()) & " inputAutomationModuleConfigurationList: " & JR.str(inputAutomationModuleConfigurationList), INPUT_AUTOMATION_CONFIGURATION, commonStrings_.f_INIT)
            If inputAutomationModuleConfigurationList IsNot Nothing Then
                Dim size As Integer = inputAutomationModuleConfigurationList.size()
                Dim inputAutomationModuleConfiguration_ As InputAutomationModuleConfiguration = Nothing
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    inputAutomationModuleConfiguration_ = inputAutomationModuleConfigurationList.[get](index)
                    inputAutomationModuleConfiguration_.init(abeClientInformation)
                jcontinue1:
                    index += 1
                Loop
                End If
                jbreak1:
            End If
            logUtil_.putF("LoadedConfiguration", INPUT_AUTOMATION_CONFIGURATION, commonStrings_.f_INIT)
        Else
            logUtil_.putF("New Configuration", INPUT_AUTOMATION_CONFIGURATION, commonStrings_.f_INIT)
            Me.f_inputAutomationConfiguration = New InputAutomationConfiguration()
        End If
        End Sub
    End Class

End Namespace


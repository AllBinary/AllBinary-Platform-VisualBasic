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

    Public Class InputAutomationModuleFactoryFactory
        Public f_logUtil As LogUtil
        Public f_hashMap As HashMap
        Public f_defaultListModelHelper As DefaultListModelHelper
        Public f_helpSetListenerInterface As HelpSetListener

        Private Sub jfields_InputAutomationModuleFactoryFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal inputAutomationModuleConfigurations_ As InputAutomationModuleConfigurations, ByVal helpSetListenerInterface As HelpSetListener)
            Me.jfields_InputAutomationModuleFactoryFactory()
        Me.f_helpSetListenerInterface = helpSetListenerInterface
        Me.f_defaultListModelHelper = New DefaultListModelHelper()
        Me.f_hashMap = StdUtil.getInstance().createHashMap()
        Dim collection_ As Collection = inputAutomationModuleConfigurations_.getHashMap().values()
        Dim iterator_ As Iterator = collection_.iterator()
        Dim inputAutomationModuleConfiguration_ As InputAutomationModuleConfiguration = Nothing
        Do While iterator_.hasNext()
            inputAutomationModuleConfiguration_ = CType(iterator_.[next](), InputAutomationModuleConfiguration)
            Me.add(inputAutomationModuleConfiguration_)
        jcontinue1:
        Loop
        jbreak1:
        Me.f_defaultListModelHelper.initDefaultModelList()
        Me.f_logUtil.putF("Loaded " & JR.str(Me.f_hashMap.size()) & "/" & JR.str(Me.f_defaultListModelHelper.getListModel().getSize()) & " Input Automation Modules", Me, "Contructor")
        End Sub
    

        Public Overloads Sub add(ByVal inputAutomationModuleConfiguration_ As InputAutomationModuleConfiguration)
        Dim inputAutomationModuleInterface As InputAutomationModuleFactoryInterface = inputAutomationModuleConfiguration_.getInputAutomationModuleInterface()
        Me.f_hashMap.put(inputAutomationModuleConfiguration_.getName(), inputAutomationModuleInterface)
        Me.f_defaultListModelHelper.add(inputAutomationModuleConfiguration_.getName())
        Dim helpSet As HelpSet = inputAutomationModuleInterface.getHelpSet()
        If Not (JavaHelpSetNotifier.isNotified(helpSet)) Then
            Dim helpSetEvent As HelpSetEvent = New HelpSetEvent(Me, helpSet, HelpSetEvent.f_HELPSET_ADDED)
            Me.f_helpSetListenerInterface.helpSetAdded(helpSetEvent)
        End If
        End Sub
    

        Public Overridable Overloads Function getListModel() As ListModel
        Return CType(Me.f_defaultListModelHelper.getListModel(), ListModel)
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal moduleName As String) As InputAutomationModuleFactoryInterface
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF("Getting Module: " & JR.str(moduleName), Me, commonStrings_.f_GET_INSTANCE)
        Dim inputAutomationModuleFactoryInterface_ As InputAutomationModuleFactoryInterface = CType(Me.f_hashMap.[get](moduleName), InputAutomationModuleFactoryInterface)
        If inputAutomationModuleFactoryInterface_ Is Nothing Then
            Me.f_logUtil.putF("Module: " & JR.str(moduleName) & " was null", Me, commonStrings_.f_GET_INSTANCE)
        End If
        Return inputAutomationModuleFactoryInterface_
        End Function
    End Class

End Namespace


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

    Public Class InputAutomationModuleConfigurations
        Public f_logUtil As LogUtil
        Public f_hashMap As HashMap

        Private Sub jfields_InputAutomationModuleConfigurations()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal file As File)
            Me.jfields_InputAutomationModuleConfigurations()
        Me.setHashMap(New HashMap())
        Dim bytes As SByte() = New SByte((100000) - 1) {}
        Dim idFile As FileInputStream = New FileInputStream(file)
        Dim length As Integer = idFile.read(bytes)
        Dim data As String = JString.newString(bytes)
        Dim endIndex As Integer = JString.lastIndexOf(data, AscW(">"c))
        Dim document As Document = DomDocumentHelper.create(JString.substring(data, 0, endIndex + 1))
        Dim nodeList As NodeList = document.getElementsByTagName(NewInputAutomationModulesData.f_NAME)
        If nodeList.getLength() > 0 Then
            Dim nameNodeList As NodeList = document.getElementsByTagName(InputAutomationModuleData.f_NAME)
            Me.f_logUtil.putF("Number Of Module(s) Specified: " & JR.str(nameNodeList.getLength()), Me, "Contructor")
            If True Then
            Dim index As Integer = 0
            Do While index < nameNodeList.getLength()
                Dim node As Node = nameNodeList.item(index)
                Me.add(New InputAutomationModuleConfiguration(abeClientInformation, node))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal document As Document)
            Me.jfields_InputAutomationModuleConfigurations()
        Me.setHashMap(New HashMap())
        Dim nameNodeList As NodeList = document.getElementsByTagName(InputAutomationModuleData.f_NAME)
        Me.f_logUtil.putF("Number Of Module(s) Specified: " & JR.str(nameNodeList.getLength()), Me, "Contructor")
        If True Then
        Dim index As Integer = 0
        Do While index < nameNodeList.getLength()
            Dim node As Node = nameNodeList.item(index)
            Me.add(New InputAutomationModuleConfiguration(abeClientInformation, node))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Sub New(ByVal inputAutomationModuleConfigurationList As List)
            Me.jfields_InputAutomationModuleConfigurations()
        Me.setHashMap(New HashMap())
        Dim size As Integer = inputAutomationModuleConfigurationList.size()
        Dim inputAutomationModuleConfiguration As InputAutomationModuleConfiguration = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            inputAutomationModuleConfiguration = inputAutomationModuleConfigurationList.[get](index)
            Me.add(inputAutomationModuleConfiguration)
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Sub New()
            Me.jfields_InputAutomationModuleConfigurations()
        Me.setHashMap(New HashMap())
        End Sub
    

        Public Overridable Overloads Sub add(ByVal inputAutomationModuleConfiguration As InputAutomationModuleConfiguration)
        Me.getHashMap().put(inputAutomationModuleConfiguration.getClassName(), inputAutomationModuleConfiguration)
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal inputAutomationModuleConfiguration As InputAutomationModuleConfiguration)
        Me.getHashMap().remove(inputAutomationModuleConfiguration.getClassName())
        End Sub
    

        Public Overridable Overloads Function getHashMap() As HashMap
        Return Me.f_hashMap
        End Function
    

        Public Overridable Overloads Sub setHashMap(ByVal hashMap As HashMap)
        Me.f_hashMap = hashMap
        End Sub
    End Class

End Namespace


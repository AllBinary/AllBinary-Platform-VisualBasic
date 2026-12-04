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

    Public Class InputAutomationModuleConfiguration
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_className As String
        Public f_name As String
        Public f_inputAutomationModuleInterface As InputAutomationModuleFactoryInterface

        Private Sub jfields_InputAutomationModuleConfiguration()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_InputAutomationModuleConfiguration()
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal node_ As Node)
            Me.jfields_InputAutomationModuleConfiguration()
        Me.init(abeClientInformation, node_)
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal name As String, ByVal className As String)
            Me.jfields_InputAutomationModuleConfiguration()
        Me.setName(name)
        Me.setClassName(className)
        Me.init(abeClientInformation)
        End Sub
    

        Public Sub New(ByVal inputAutomationModuleInterface As InputAutomationModuleFactoryInterface)
            Me.jfields_InputAutomationModuleConfiguration()
        Me.setInputAutomationModuleInterface(inputAutomationModuleInterface)
        Me.setClassName(JR.getClass(Me.f_inputAutomationModuleInterface))
        End Sub
    

        Public Overridable Overloads Sub init(ByVal abeClientInformation As AbeClientInformationInterface, ByVal node_ As Node)
        Dim nodeList As NodeList = node_.getChildNodes()
        If nodeList IsNot Nothing Then
            Dim classNameNode As Node = DomSearchHelper.getNode(DynamicObjectData.f_NAME, nodeList)
            If classNameNode IsNot Nothing Then
                Me.setClassName(DomNodeHelper.getTextNodeValue(classNameNode))
                Me.init(abeClientInformation)
            Else
                Me.f_logUtil.putF("Class Node Null", Me, Me.f_commonStrings.f_INIT)
            End If
        Else
            Me.f_logUtil.putF(JR.str(InputAutomationData.f_NAME) & " Node Has No Children", Me, "Contructor")
        End If
        End Sub
    

        Public Overridable Overloads Sub init(ByVal abeClientInformation As AbeClientInformationInterface)
        Try
            Me.f_logUtil.putF("Name: " & JR.str(Me.getName()), Me, Me.f_commonStrings.f_INIT)
            Me.f_logUtil.putF("ClassName: " & JR.str(Me.f_className), Me, Me.f_commonStrings.f_INIT)
            Me.setInputAutomationModuleInterface(CType(AbeFactory.getInstance().getInstance().getInstance(abeClientInformation, Me.getClassName()), InputAutomationModuleFactoryInterface))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_INIT, e)
            Throw JR.toThrow(New JRuntimeException())
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function toDomNode(ByVal document_ As Document) As Node
        Dim node_ As Node = document_.createElement(InputAutomationModuleData.f_NAME)
        Dim classNameNode As Node = ModDomHelper.createTextNode(document_, DynamicObjectData.f_NAME, Me.getClassName())
        node_.appendChild(classNameNode)
        Return node_
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_logUtil.putF("Name: " & JR.str(name), Me, "setName")
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Function getClassName() As String
        Return Me.f_className
        End Function
    

        Public Overridable Overloads Sub setClassName(ByVal className As String)
        Me.f_logUtil.putF("ClassName : " & JR.str(className), Me, "setClassName")
        Me.f_className = className
        End Sub
    

        Public Overridable Overloads Function getInputAutomationModuleInterface() As InputAutomationModuleFactoryInterface
        Return Me.f_inputAutomationModuleInterface
        End Function
    

        Public Overridable Overloads Sub setInputAutomationModuleInterface(ByVal inputAutomationModuleInterface As InputAutomationModuleFactoryInterface)
        Me.f_logUtil.putF("InputAutomationModuleFactoryInterface : " & JR.str(inputAutomationModuleInterface), Me, "setInputAutomationModuleInterface")
        Me.f_inputAutomationModuleInterface = inputAutomationModuleInterface
        Me.setName(Me.f_inputAutomationModuleInterface.getName())
        End Sub
    End Class

End Namespace


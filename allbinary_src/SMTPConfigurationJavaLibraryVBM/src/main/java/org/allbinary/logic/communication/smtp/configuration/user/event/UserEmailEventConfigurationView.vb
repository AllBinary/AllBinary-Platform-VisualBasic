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

    Public Class UserEmailEventConfigurationView
        Implements DomNodeInterface
        Public f_userEmailEventConfigurationInterface As UserEmailEventConfigurationInterface
    

        Public Sub New(ByVal node As Node)
        Dim childNodeList As NodeList = node.getChildNodes()
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim name As String = DomNodeHelper.getTextNodeValue(UserEmailEventConfigurationData.f_NAME, childNodeList)
        hashMap.put(UserEmailEventConfigurationData.f_NAME, name)
        Dim eventListenerClassPath As String = DomNodeHelper.getTextNodeValue(UserEmailEventConfigurationData.f_LISTENER_CLASSPATH, childNodeList)
        hashMap.put(UserEmailEventConfigurationData.f_LISTENER_CLASSPATH, eventListenerClassPath)
        Me.setUserEmailEventConfigurationInterface(CType(New UserEmailEventConfiguration(hashMap), UserEmailEventConfigurationInterface))
        End Sub
    

        Public Sub New(ByVal userEmailEventConfigurationInterface As UserEmailEventConfigurationInterface)
        Me.setUserEmailEventConfigurationInterface(userEmailEventConfigurationInterface)
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document As Document) As Node
        Dim userEmailEventConfigurationMapping As UserEmailEventConfigurationMapping = New UserEmailEventConfigurationMapping(Me.getUserEmailEventConfigurationInterface())
        Dim hashMap As HashMap = userEmailEventConfigurationMapping.toHashMap()
        Dim node As Node = ModDomHelper.createNameValueNodes(document, UserEmailEventConfigurationData.f_NAME, hashMap)
        Return node
        End Function
    

        Public Overridable Overloads Function getUserEmailEventConfigurationInterface() As UserEmailEventConfigurationInterface
        Return Me.f_userEmailEventConfigurationInterface
        End Function
    

        Public Overridable Overloads Sub setUserEmailEventConfigurationInterface(ByVal userEmailEventConfigurationInterface As UserEmailEventConfigurationInterface)
        Me.f_userEmailEventConfigurationInterface = userEmailEventConfigurationInterface
        End Sub

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace


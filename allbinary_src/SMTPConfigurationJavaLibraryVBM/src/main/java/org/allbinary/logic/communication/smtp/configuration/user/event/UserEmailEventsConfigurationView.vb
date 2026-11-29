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

    Public Class UserEmailEventsConfigurationView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_userEmailEventsConfigurationInterface As UserEmailEventsConfigurationInterface

        Private Sub jfields_UserEmailEventsConfigurationView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal node As Node)
            Me.jfields_UserEmailEventsConfigurationView()
        Me.f_userEmailEventsConfigurationInterface = CType(New UserEmailEventsConfiguration(), UserEmailEventsConfigurationInterface)
        Dim childNodeList As NodeList = node.getChildNodes()
        Dim emailEventConfigurationNodeVector As BasicArrayList = DomSearchHelper.getAllNodesNoThrow(UserEmailEventConfigurationData.f_NAME, childNodeList)
        Dim size As Integer = emailEventConfigurationNodeVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim userEmailConfigurationNode As Node = CType(emailEventConfigurationNodeVector.[get](index), Node)
            Dim userEmailEventConfigurationView As UserEmailEventConfigurationView = New UserEmailEventConfigurationView(userEmailConfigurationNode)
            Me.f_userEmailEventsConfigurationInterface.addUserEmailEventConfiguration(userEmailEventConfigurationView.getUserEmailEventConfigurationInterface())
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Sub New(ByVal userEmailEventsConfigurationInterface As UserEmailEventsConfigurationInterface)
            Me.jfields_UserEmailEventsConfigurationView()
        Me.f_userEmailEventsConfigurationInterface = userEmailEventsConfigurationInterface
        End Sub
    

        Public Overridable Overloads Function getUserEmailEventsConfigurationInterface() As UserEmailEventsConfigurationInterface
        Return Me.f_userEmailEventsConfigurationInterface
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document As Document) As Node
        Dim userEmailConfigurationMapping As UserEmailEventsConfigurationMapping = New UserEmailEventsConfigurationMapping(Me.f_userEmailEventsConfigurationInterface)
        Dim node As Node = document.createElement(UserEmailEventsConfigurationData.f_NAME)
        Dim emailEventHashMap As HashMap = Me.getUserEmailEventsConfigurationInterface().getEventConfigurationHashMap()
        Dim [set] As [Set] = emailEventHashMap.keySet()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Me.f_logUtil.putF("Number Of Email Events Specified in file: " & JR.str([set].size()), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Dim eventNameArray As Object() = [set].toArray()
        Dim size As Integer = eventNameArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim eventName As String = CType(eventNameArray(index), String)
            Dim userEmailEventsConfigurationInterface As UserEmailEventConfigurationInterface = CType(emailEventHashMap.[get](eventName), UserEmailEventConfigurationInterface)
            Dim userEmailEventConfigurationView As UserEmailEventConfigurationView = New UserEmailEventConfigurationView(userEmailEventsConfigurationInterface)
            node.appendChild(userEmailEventConfigurationView.toXmlNode(document))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return node
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace


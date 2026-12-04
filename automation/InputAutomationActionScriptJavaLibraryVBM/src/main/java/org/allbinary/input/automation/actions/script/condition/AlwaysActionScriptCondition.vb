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

    Public Class AlwaysActionScriptCondition
        Inherits BasicProfileActionScriptCondition
        Implements AlwaysActionScriptConditionInterface
        Public f_logUtil As LogUtil
        Public f_alwaysActionScriptConditionJPanel As AlwaysActionScriptConditionJPanel
        Public f_isOn As Boolean
        Public Const f_NAME As String = "Always On/Off"

        Private Sub jfields_AlwaysActionScriptCondition()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            MyBase.New(AlwaysActionScriptCondition.f_NAME, node_)
            Me.jfields_AlwaysActionScriptCondition()
        
        Dim actionNode As Node = DomSearchHelper.getNode(AlwaysActionScriptConditionData.f_NAME, node_.getChildNodes())
        If actionNode IsNot Nothing Then
            Dim nodeList As NodeList = actionNode.getChildNodes()
            If True Then
            Dim index As Integer = 0
            Do While index < nodeList.getLength()
                Dim childNode As Node = nodeList.item(index)
                If childNode.getNodeName().compareTo(AlwaysActionScriptConditionData.f_IS_ON) = 0 Then
                    Dim booleanString As String = DomNodeHelper.getTextNodeValue(childNode)
                    Me.setIsOn(JR.booleanValue(JR.boxBoolean(booleanString)))
                Else
                    Throw JR.toThrow(New JException("Action Script Condition Unknown Node"))
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        Else
            Throw JR.toThrow(New JException("Action Script Condition Node Null"))
        End If
        Me.init()
        End Sub
    

        Public Sub New()
            MyBase.New(AlwaysActionScriptCondition.f_NAME)
            Me.jfields_AlwaysActionScriptCondition()
        
        Me.init()
        End Sub
    

        Public Overloads Sub init()
        Me.f_alwaysActionScriptConditionJPanel = New AlwaysActionScriptConditionJPanel(Me)
        End Sub
    

        Public Overridable Overloads Function isIsOn() As Boolean
        Return Me.f_isOn
        End Function
    

        Public Overridable Overloads Sub setIsOn(ByVal isOn As Boolean)
        Me.f_isOn = isOn
        End Sub
    

        Public Overloads Overrides Sub showDialog()
        Me.f_alwaysActionScriptConditionJPanel.getAlwaysActionJDialog().setVisible(True)
        End Sub
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(AlwaysActionScriptConditionData.f_IS_ON, JBoolean.toString(Me.isIsOn()))
        Me.f_logUtil.putF("HashMap: " & JR.str(JR.toString(hashMap)), Me, "toHashMap()")
        Return hashMap
        End Function
    

        Public Overloads Overrides Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = MyBase.toXmlNode(document_)
        node_.appendChild(ModDomHelper.createNodeWithValueNodes(document_, AlwaysActionScriptConditionData.f_NAME, Me.toHashMap()))
        Return node_
        End Function
    

        Public Overloads Overrides Function shouldProcess(ByVal frame As Object) As Boolean
        If Me.isIsOn() Then
            Return MyBase.shouldProcess(frame)
        End If
        Return False
        End Function
    

        Public Overridable Overloads Sub log()
        Me.f_logUtil.putF("Is On: " & JR.str(Me.isIsOn()), Me, "log")
        End Sub

        Private Sub jimpl_AlwaysActionScriptConditionInterface_setIsOn_1(ByVal jp0 As Boolean) Implements AlwaysActionScriptConditionInterface.setIsOn
            Me.setIsOn(jp0)
        End Sub

        Private Function jimpl_AlwaysActionScriptConditionInterface_isIsOn_2() As Boolean Implements AlwaysActionScriptConditionInterface.isIsOn
            Return Me.isIsOn()
        End Function

        Private Sub jimpl_AlwaysActionScriptConditionInterface_log_3() Implements AlwaysActionScriptConditionInterface.log
            Me.log()
        End Sub
    End Class

End Namespace


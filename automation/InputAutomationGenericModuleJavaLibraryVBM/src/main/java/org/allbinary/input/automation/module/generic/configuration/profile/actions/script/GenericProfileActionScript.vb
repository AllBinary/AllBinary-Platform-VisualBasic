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

    Public Class GenericProfileActionScript
        Inherits DefaultMutableTreeNode
        Implements ProfileActionScriptNodeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_genericProfileActionJPanel As GenericProfileActionJPanel
        Public f_profileActionConditionInterfaceVector As BasicArrayList
        Public Const f_NAME As String = "Root"

        Private Sub jfields_GenericProfileActionScript()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal genericProfileActionJPanel_ As GenericProfileActionJPanel, ByVal node_ As Node)
            MyBase.New(GenericProfileActionScript.f_NAME)
            Me.jfields_GenericProfileActionScript()
        
        Me.f_genericProfileActionJPanel = genericProfileActionJPanel_
        Me.setProfileActionConditionInterfaceVector(New BasicArrayListD())
        Dim actionScriptNode As Node = DomSearchHelper.getNode(GenericProfileActionData.f_SCRIPT, node_.getChildNodes())
        If actionScriptNode IsNot Nothing Then
            Dim nodeList As NodeList = actionScriptNode.getChildNodes()
            If True Then
            Dim index As Integer = 0
            Do While index < nodeList.getLength()
                Dim actionConditionNode As Node = nodeList.item(index)
                If JR.same(actionConditionNode.getNodeType(), Node.f_ELEMENT_NODE) Then
                    Me.addCondition(ProfileActionScriptConditionFactory.getInstance(actionConditionNode))
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        Else
            Throw JR.toThrow(New JException("Profile Action Script Node Null"))
        End If
        End Sub
    

        Public Sub New(ByVal genericProfileActionJPanel_ As GenericProfileActionJPanel)
            Me.jfields_GenericProfileActionScript()
        Me.f_genericProfileActionJPanel = genericProfileActionJPanel_
        Me.setProfileActionConditionInterfaceVector(New BasicArrayListD())
        End Sub
    

        Public Overridable Overloads Sub addCondition(ByVal profileActionScriptNodeInterface_ As ProfileActionScriptNodeInterface)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "addCondition")
        Me.getProfileActionConditionInterfaceVector().add(profileActionScriptNodeInterface_)
        Me.add(profileActionScriptNodeInterface_)
        End Sub
    

        Public Overridable Overloads Sub removeCondition(ByVal profileActionScriptNodeInterface_ As ProfileActionScriptNodeInterface)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "removeCondition")
        Me.getProfileActionConditionInterfaceVector().remove(profileActionScriptNodeInterface_)
        Me.remove(profileActionScriptNodeInterface_)
        End Sub
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Me.f_logUtil.putF("HashMap: " & JR.str(JR.toString(hashMap)), Me, "toHashMap()")
        Return hashMap
        End Function
    

        Public Overridable Overloads Function getProfileActionConditionInterfaceVector() As BasicArrayList
        Return Me.f_profileActionConditionInterfaceVector
        End Function
    

        Public Overridable Overloads Sub setProfileActionConditionInterfaceVector(ByVal profileActionConditionInterfaceVector As BasicArrayList)
        Me.f_profileActionConditionInterfaceVector = profileActionConditionInterfaceVector
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = document_.createElement(GenericProfileActionData.f_SCRIPT)
        Dim vector_ As BasicArrayList = Me.getProfileActionConditionInterfaceVector()
        Dim size As Integer = vector_.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim profileActionConditionInterface As ProfileActionScriptConditionInterface = CType(vector_.[get](index), ProfileActionScriptConditionInterface)
            node_.appendChild(profileActionConditionInterface.toXmlNode(document_))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return node_
        End Function

        Private Sub jimpl_ProfileActionScriptNodeInterface_addCondition_1(ByVal jp0 As ProfileActionScriptNodeInterface) Implements ProfileActionScriptNodeInterface.addCondition
            Me.addCondition(jp0)
        End Sub

        Private Sub jimpl_ProfileActionScriptNodeInterface_removeCondition_2(ByVal jp0 As ProfileActionScriptNodeInterface) Implements ProfileActionScriptNodeInterface.removeCondition
            Me.removeCondition(jp0)
        End Sub

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace


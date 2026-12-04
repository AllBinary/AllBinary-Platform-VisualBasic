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

    Public Class BasicProfileActionScriptCondition
        Inherits ProfileActionScriptItem
        Implements ProfileActionScriptConditionInterface
        Public f_logUtil As LogUtil
        Public f_profileActionProcessorInterfaceVector As BasicArrayList
        Public f_profileActionConditionInterfaceVector As BasicArrayList

        Private Sub jfields_BasicProfileActionScriptCondition()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal label As String, ByVal node_ As Node)
            MyBase.New(label, node_)
            Me.jfields_BasicProfileActionScriptCondition()
        
        Me.init()
        Dim nodeList As NodeList = node_.getChildNodes()
        If True Then
        Dim index As Integer = 0
        Do While index < nodeList.getLength()
            Dim actionItemNode As Node = nodeList.item(index)
            If JR.same(actionItemNode.getNodeType(), Node.f_ELEMENT_NODE) Then
                If actionItemNode.getNodeName().compareTo(GenericProfileActionScriptConditionData.f_NAME) = 0 Then
                    Me.addCondition(ProfileActionScriptConditionFactory.getInstance(actionItemNode))
                ElseIf actionItemNode.getNodeName().compareTo(GenericProfileActionScriptInputData.f_NAME) = 0 Then
                    Me.addProcessor(ProfileActionScriptInputFactory.getInstance(actionItemNode))
                ElseIf actionItemNode.getNodeName().compareTo(GenericProfileActionScriptOutputData.f_NAME) = 0 Then
                    Me.addProcessor(ProfileActionScriptOutputFactory.getInstance(actionItemNode))
                End If
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub addProcessorNodes(ByVal node_ As Node)
        Dim nodeList As NodeList = node_.getChildNodes()
        If True Then
        Dim index As Integer = 0
        Do While index < nodeList.getLength()
            Dim processorActionItemNode As Node = nodeList.item(index)
            If processorActionItemNode.getNodeName().compareTo(GenericProfileActionScriptInputData.f_NAME) = 0 Then
                Me.addProcessor(ProfileActionScriptInputFactory.getInstance(processorActionItemNode))
            ElseIf processorActionItemNode.getNodeName().compareTo(GenericProfileActionScriptOutputData.f_NAME) = 0 Then
                Me.addProcessor(ProfileActionScriptOutputFactory.getInstance(processorActionItemNode))
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Sub New(ByVal label As String)
            MyBase.New(label)
            Me.jfields_BasicProfileActionScriptCondition()
        
        Me.init()
        End Sub
    

        Public Overloads Sub init()
        Me.setProfileActionProcessorInterfaceVector(New BasicArrayListD())
        Me.setProfileActionConditionInterfaceVector(New BasicArrayListD())
        Me.getJPopupMenu().add(Me.getConditionJPopupMenu())
        Me.getJPopupMenu().add(Me.getInputJPopupMenu())
        Me.getJPopupMenu().add(Me.getOutputJPopupMenu())
        End Sub
    

        Public Overloads Function getConditionJPopupMenu() As JMenu
        Dim jMenu As JMenu = New JMenu(ProfileActionScriptItem.f_NEW_CONDITION)
        Dim jMenuItemColorAt As JMenuItem = New JMenuItem(ProfileActionScriptItem.f_NEW_COLOR_AT)
        Dim jMenuItemAlways As JMenuItem = New JMenuItem(ProfileActionScriptItem.f_NEW_ALWAYS)
        Dim jMenuItemTimeInterval As JMenuItem = New JMenuItem(ProfileActionScriptItem.f_NEW_TIME_INTERVAL)
        jMenuItemColorAt.addActionListener(Me)
        jMenuItemAlways.addActionListener(Me)
        jMenuItemTimeInterval.addActionListener(Me)
        jMenu.add(jMenuItemColorAt)
        jMenu.add(jMenuItemAlways)
        jMenu.add(jMenuItemTimeInterval)
        Return jMenu
        End Function
    

        Public Overloads Function getInputJPopupMenu() As JMenu
        Dim jMenu As JMenu = New JMenu(ProfileActionScriptItem.f_NEW_INPUT)
        Dim jMenuItemKey As JMenuItem = New JMenuItem(ProfileActionScriptItem.f_NEW_KEY_INPUT)
        Dim jMenuItemMouse As JMenuItem = New JMenuItem(ProfileActionScriptItem.f_NEW_MOUSE_INPUT)
        Dim jMenuItemJoystick As JMenuItem = New JMenuItem(ProfileActionScriptItem.f_NEW_JOYSTICK_INPUT)
        jMenuItemKey.addActionListener(Me)
        jMenuItemMouse.addActionListener(Me)
        jMenuItemJoystick.addActionListener(Me)
        jMenu.add(jMenuItemKey)
        jMenu.add(jMenuItemMouse)
        jMenu.add(jMenuItemJoystick)
        Return jMenu
        End Function
    

        Public Overloads Function getOutputJPopupMenu() As JMenu
        Dim jMenu As JMenu = New JMenu(ProfileActionScriptItem.f_NEW_OUTPUT)
        Dim jMenuItemImage As JMenuItem = New JMenuItem(ProfileActionScriptItem.f_NEW_IMAGE_OUTPUT)
        jMenuItemImage.addActionListener(Me)
        jMenu.add(jMenuItemImage)
        Return jMenu
        End Function
    

        Public Overridable Overloads Sub addProcessor(ByVal profileActionProcessorInterface As ProfileActionScriptProcessorInterface)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "addInput")
        Me.getProfileActionProcessorInterfaceVector().add(profileActionProcessorInterface)
        Me.add(profileActionProcessorInterface)
        End Sub
    

        Public Overridable Overloads Sub removeProcessor(ByVal profileActionProcessorInterface As ProfileActionScriptProcessorInterface)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "removeInput")
        Me.getProfileActionProcessorInterfaceVector().remove(profileActionProcessorInterface)
        Me.remove(profileActionProcessorInterface)
        End Sub
    

        Public Overridable Overloads Sub removeCondition(ByVal profileActionScriptNodeInterface_ As ProfileActionScriptNodeInterface)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "removeCondition")
        Me.getProfileActionConditionInterfaceVector().remove(profileActionScriptNodeInterface_)
        Me.remove(profileActionScriptNodeInterface_)
        End Sub
    

        Public Overridable Overloads Sub addCondition(ByVal profileActionScriptNodeInterface_ As ProfileActionScriptNodeInterface)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "addCondition")
        Me.getProfileActionConditionInterfaceVector().add(profileActionScriptNodeInterface_)
        Me.add(profileActionScriptNodeInterface_)
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = document_.createElement(GenericProfileActionScriptConditionData.f_NAME)
        Dim profileActionConditionInterfaceVector As BasicArrayList = Me.getProfileActionConditionInterfaceVector()
        Dim size As Integer = profileActionConditionInterfaceVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim profileActionConditionInterface As ProfileActionScriptConditionInterface = CType(profileActionConditionInterfaceVector.[get](index), ProfileActionScriptConditionInterface)
            node_.appendChild(profileActionConditionInterface.toXmlNode(document_))
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Dim profileActionProcessorInterfaceVector As BasicArrayList = Me.getProfileActionProcessorInterfaceVector()
        Dim size2 As Integer = profileActionProcessorInterfaceVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size2
            Dim profileActionProcessorInterface As ProfileActionScriptProcessorInterface = CType(profileActionProcessorInterfaceVector.[get](index), ProfileActionScriptProcessorInterface)
            node_.appendChild(profileActionProcessorInterface.toXmlNode(document_))
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return node_
        End Function
    

        Public Overridable Overloads Function getProfileActionConditionInterfaceVector() As BasicArrayList
        Return Me.f_profileActionConditionInterfaceVector
        End Function
    

        Public Overridable Overloads Sub setProfileActionConditionInterfaceVector(ByVal profileActionConditionInterfaceVector As BasicArrayList)
        Me.f_profileActionConditionInterfaceVector = profileActionConditionInterfaceVector
        End Sub
    

        Public Overloads Overrides Sub actionPerformed(ByVal actionEvent As ActionEvent)
        Try
            MyBase.actionPerformed(actionEvent)
            If actionEvent.getActionCommand().compareTo(ProfileActionScriptItem.f_DELETE) = 0 Then
                If TypeOf Me.getParent() Is ProfileActionScriptNodeInterface Then
                    Dim profileActionScriptNodeInterface_ As ProfileActionScriptNodeInterface = CType(Me.getParent(), ProfileActionScriptNodeInterface)
                    profileActionScriptNodeInterface_.removeCondition(Me)
                    JTreeInterfaceFactory.getInstance().getJTreeInterface().updateJTree()
                End If
            ElseIf actionEvent.getActionCommand().compareTo(ProfileActionScriptItem.f_NEW_COLOR_AT) = 0 Then
                Me.addCondition(New ColorAtActionScriptCondition())
                Me.updateTree()
            ElseIf actionEvent.getActionCommand().compareTo(ProfileActionScriptItem.f_NEW_ALWAYS) = 0 Then
                Me.addCondition(New AlwaysActionScriptCondition())
                Me.updateTree()
            ElseIf actionEvent.getActionCommand().compareTo(ProfileActionScriptItem.f_NEW_TIME_INTERVAL) = 0 Then
                Me.addCondition(New TimeIntervalActionScriptCondition())
                Me.updateTree()
            ElseIf actionEvent.getActionCommand().compareTo(ProfileActionScriptItem.f_NEW_KEY_INPUT) = 0 Then
                Me.addProcessor(New KeyboardActionScriptInput())
                Me.updateTree()
            ElseIf actionEvent.getActionCommand().compareTo(ProfileActionScriptItem.f_NEW_MOUSE_INPUT) = 0 Then
                Me.addProcessor(New MouseActionScriptInput())
                Me.updateTree()
            ElseIf actionEvent.getActionCommand().compareTo(ProfileActionScriptItem.f_NEW_IMAGE_OUTPUT) = 0 Then
                Me.addProcessor(New ImageActionScriptOutput())
                Me.updateTree()
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put("Error", Me, "actionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getProfileActionProcessorInterfaceVector() As BasicArrayList
        Return Me.f_profileActionProcessorInterfaceVector
        End Function
    

        Public Overridable Overloads Sub setProfileActionProcessorInterfaceVector(ByVal profileActionProcessorInterfaceVector As BasicArrayList)
        Me.f_profileActionProcessorInterfaceVector = profileActionProcessorInterfaceVector
        End Sub
    

        Public Overloads Sub updateTree()
        JTreeInterfaceFactory.getInstance().getJTreeInterface().updateJTree()
        Dim treePath As TreePath = New TreePath(Me)
        JTreeInterfaceFactory.getInstance().getJTreeInterface().getActionScriptJTree().expandPath(treePath)
        End Sub
    

        Public Overridable Overloads Function shouldProcess(ByVal frame As Object) As Boolean
        Dim profileActionConditionInterfaceVector As BasicArrayList = Me.getProfileActionConditionInterfaceVector()
        Dim size As Integer = profileActionConditionInterfaceVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim profileActionScriptConditionInterface_ As ProfileActionScriptConditionInterface = CType(profileActionConditionInterfaceVector.[get](index), ProfileActionScriptConditionInterface)
            If Not (profileActionScriptConditionInterface_.shouldProcess(frame)) Then
                Return False
            End If
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        Return True
        End Function
    

        Public Overloads Overrides Sub process(ByVal frame As Object)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Start - Processing ").appendint(Me.getProfileActionProcessorInterfaceVector().size()).append(" inputs")), Me, Me.f_commonStrings.f_PROCESS)
        Dim profileActionProcessorInterfaceVector As BasicArrayList = Me.getProfileActionProcessorInterfaceVector()
        Dim size As Integer = profileActionProcessorInterfaceVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim profileActionScriptProcessorInterface_ As ProfileActionScriptProcessorInterface = CType(profileActionProcessorInterfaceVector.[get](index), ProfileActionScriptProcessorInterface)
            profileActionScriptProcessorInterface_.process(frame)
        jcontinue6:
            index += 1
        Loop
        End If
        jbreak6:
        End Sub

        Private Sub jimpl_ProfileActionScriptConditionInterface_addProcessor_1(ByVal jp0 As ProfileActionScriptProcessorInterface) Implements ProfileActionScriptConditionInterface.addProcessor
            Me.addProcessor(jp0)
        End Sub

        Private Sub jimpl_ProfileActionScriptConditionInterface_removeProcessor_2(ByVal jp0 As ProfileActionScriptProcessorInterface) Implements ProfileActionScriptConditionInterface.removeProcessor
            Me.removeProcessor(jp0)
        End Sub

        Private Function jimpl_ProfileActionScriptConditionInterface_shouldProcess_3(ByVal jp0 As Object) As Boolean Implements ProfileActionScriptConditionInterface.shouldProcess
            Return Me.shouldProcess(jp0)
        End Function

        Private Sub jimpl_ProfileActionScriptNodeInterface_addCondition_1(ByVal jp0 As ProfileActionScriptNodeInterface) Implements ProfileActionScriptNodeInterface.addCondition
            Me.addCondition(jp0)
        End Sub

        Private Sub jimpl_ProfileActionScriptNodeInterface_removeCondition_2(ByVal jp0 As ProfileActionScriptNodeInterface) Implements ProfileActionScriptNodeInterface.removeCondition
            Me.removeCondition(jp0)
        End Sub

        Private Function jimpl_CustomTreeNodeInterface_getJPopupMenu_1() As JPopupMenu Implements CustomTreeNodeInterface.getJPopupMenu
            Return Me.getJPopupMenu()
        End Function

        Private Sub jimpl_ProfileActionScriptItemInterface_process_1(ByVal jp0 As Object) Implements ProfileActionScriptItemInterface.process
            Me.process(jp0)
        End Sub

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace


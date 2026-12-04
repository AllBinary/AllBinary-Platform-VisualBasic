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

    Public Class WorkAreaJTreeJPanel
        Inherits JPanel
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_rootTreeNode As DefaultMutableTreeNode
        Public f_workAreaJTree As JTree
        Public f_highlightedBasicArrayList As BasicArrayList
        Public f_copyJMenuItem As JMenuItem
        Public f_deleteJMenuItem As JMenuItem
        Public f_itemJPopupMenu As JPopupMenu
        Public f_itemJScrollPane1 As JScrollPane
        Public f_rotateJMenuItem As JMenuItem
        Public f_workAreaPropertiesJPanel As JPanel

        Private Sub jfields_WorkAreaJTreeJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal workAreaName As String)
            Me.jfields_WorkAreaJTreeJPanel()
        Me.initComponents()
        Me.f_rootTreeNode = New DefaultMutableTreeNode(workAreaName)
        Me.f_workAreaPropertiesJPanel.removeAll()
        Me.updateTree()
        Me.f_highlightedBasicArrayList = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub add(ByVal treeNode As MutableTreeNode)
        Me.f_rootTreeNode.add(treeNode)
        End Sub
    

        Public Overridable Overloads Sub updateTree()
        Me.f_workAreaJTree = New JTree(Me.f_rootTreeNode)
        Me.f_workAreaJTree.addMouseListener(New WorkAreaJTreeJPanel_jAnon1(Me))
        Me.f_workAreaPropertiesJPanel.removeAll()
        Me.f_workAreaPropertiesJPanel.add(Me.f_workAreaJTree)
        End Sub
    

        Public Overridable Overloads Function getNode(ByVal treePathArray As TreePath()) As BasicArrayList
        Dim basicArrayList_ As BasicArrayList = New BasicArrayListD()
        If treePathArray IsNot Nothing Then
            If True Then
            Dim index As Integer = 0
            Do While index < treePathArray.Length
                basicArrayList_.add(Me.getNode(treePathArray(index)))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        Return basicArrayList_
        End Function
    

        Public Overridable Overloads Function getNode(ByVal treePath As TreePath) As DefaultMutableTreeNode
        If treePath IsNot Nothing Then
            Dim obj As Object() = treePath.getPath()
            If obj IsNot Nothing Then
                Dim node As DefaultMutableTreeNode = CType(obj(obj.Length - 1), DefaultMutableTreeNode)
                Return node
            End If
        End If
        Return Nothing
        End Function
    

        Public Overridable Overloads Sub deselectAll()
        Dim size As Integer = Me.f_highlightedBasicArrayList.size()
        Me.f_logUtil.putF("size: " & JR.str(size), Me, "deselectAll")
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim node As DefaultMutableTreeNode = CType(Me.f_highlightedBasicArrayList.[get](index), DefaultMutableTreeNode)
            MyGraphicItemEventService.fire(New MyGraphicItemEvent(CObj(New MyGraphicItemEventSource(MyGraphicItemEventService.f_DESELECT, node))))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Me.f_highlightedBasicArrayList.clear()
        End Sub
    

        Public Overridable Overloads Sub selectGraphicItem(ByVal node As DefaultMutableTreeNode)
        Me.f_highlightedBasicArrayList.add(node)
        MyGraphicItemEventService.fire(New MyGraphicItemEvent(CObj(New MyGraphicItemEventSource(MyGraphicItemEventService.f_SELECT, node))))
        End Sub
    

        Public Overridable Overloads Sub removeGraphicItem(ByVal node As DefaultMutableTreeNode)
        MyGraphicItemEventService.fire(New MyGraphicItemEvent(CObj(New MyGraphicItemEventSource(MyGraphicItemEventService.f_DELETE, node))))
        End Sub
    

        Public Overridable Overloads Sub removeCanvas(ByVal node As DefaultMutableTreeNode)
        MyCanvasEventService.fire(New MyCanvasEvent(CObj(New MyCanvasEventSource(MyCanvasEventService.f_DELETE, node))))
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal treePath As TreePath)
        Dim node As DefaultMutableTreeNode = Me.getNode(treePath)
        If node IsNot Nothing Then
            If TypeOf node.getUserObject() Is CanvasTreeLabel Then
                Me.removeCanvas(node)
            Else
                Me.removeGraphicItem(node)
            End If
        End If
        Dim parent As DefaultMutableTreeNode = CType(node.getParent(), DefaultMutableTreeNode)
        parent.remove(node)
        End Sub
    

        Public Overloads Sub copy()
        Dim treePath As TreePath = Me.f_workAreaJTree.getSelectionPath()
        Me.copy(treePath)
        Me.updateTree()
        Me.expand()
        Me.repaint()
        End Sub
    

        Public Overloads Sub copy(ByVal treePath As TreePath)
        Dim node As DefaultMutableTreeNode = Me.getNode(treePath)
        If node IsNot Nothing Then
            If TypeOf node.getUserObject() Is CanvasTreeLabel Then
                MyCanvasEventService.fire(New MyCanvasEvent(CObj(New MyCanvasEventSource(MyCanvasEventService.f_DUPLICATE, node))))
            Else
                MyGraphicItemEventService.fire(New MyGraphicItemEvent(CObj(New MyGraphicItemEventSource(MyGraphicItemEventService.f_DUPLICATE, node))))
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub rotate(ByVal treePath As TreePath, ByVal angle As Double)
        Dim node As DefaultMutableTreeNode = Me.getNode(treePath)
        If node IsNot Nothing Then
            If TypeOf node.getUserObject() Is CanvasTreeLabel Then
                MyCanvasEventService.fire(New MyCanvasEvent(CObj(New MyCanvasEventSource(MyCanvasEventService.f_ROTATE, angle, node))))
            Else
                MyGraphicItemEventService.fire(New MyGraphicItemEvent(CObj(New MyGraphicItemEventSource(MyGraphicItemEventService.f_ROTATE, angle, node))))
            End If
        End If
        End Sub
    

        Public Overridable Overloads Function getRootTreeNode() As MutableTreeNode
        Return Me.f_rootTreeNode
        End Function
    

        Public Overridable Overloads Sub expand()
        Me.f_workAreaJTree.expandRow(0)
        Me.f_workAreaJTree.expandRow(1)
        End Sub
    

        Public Overridable Overloads Sub expand(ByVal treePath As TreePath)
        Me.f_workAreaJTree.expandPath(treePath)
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_itemJPopupMenu = New JPopupMenu()
        Me.f_deleteJMenuItem = New JMenuItem()
        Me.f_copyJMenuItem = New JMenuItem()
        Me.f_rotateJMenuItem = New JMenuItem()
        Me.f_itemJScrollPane1 = New JScrollPane()
        Me.f_workAreaPropertiesJPanel = New JPanel()
        Me.f_itemJPopupMenu.addPopupMenuListener(New WorkAreaJTreeJPanel_jAnon2(Me))
        Me.f_deleteJMenuItem.setText("Delete")
        Me.f_deleteJMenuItem.addMouseListener(New WorkAreaJTreeJPanel_jAnon3(Me))
        Me.f_itemJPopupMenu.add(Me.f_deleteJMenuItem)
        Me.f_copyJMenuItem.setText("Copy")
        Me.f_copyJMenuItem.addMouseListener(New WorkAreaJTreeJPanel_jAnon4(Me))
        Me.f_itemJPopupMenu.add(Me.f_copyJMenuItem)
        Me.f_rotateJMenuItem.setText("Rotate 45*")
        Me.f_rotateJMenuItem.addMouseListener(New WorkAreaJTreeJPanel_jAnon5(Me))
        Me.f_itemJPopupMenu.add(Me.f_rotateJMenuItem)
        Me.setLayout(New GridLayout(1, 1))
        Me.f_workAreaPropertiesJPanel.addMouseListener(New WorkAreaJTreeJPanel_jAnon6(Me))
        Me.f_workAreaPropertiesJPanel.setLayout(New GridLayout(1, 0))
        Me.f_itemJScrollPane1.setViewportView(Me.f_workAreaPropertiesJPanel)
        Me.add(Me.f_itemJScrollPane1)
        End Sub
    

        Public Overloads Sub rotateJMenuItemMousePressed(ByVal evt As MouseEvent)
        Try
            Dim treePath As TreePath = Me.f_workAreaJTree.getSelectionPath()
            Me.rotate(treePath, 45)
            Me.updateTree()
            Me.expand()
            Me.repaint()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "rotateJMenuItemMousePressed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub workAreaJTreeMousePressed(ByVal evt As MouseEvent)
        Try
            Dim selectedTreePathArray As TreePath() = Me.f_workAreaJTree.getSelectionPaths()
            Dim list As BasicArrayList = Me.getNode(selectedTreePathArray)
            If list.size() > 0 Then
                If JR.same((evt.getModifiers() And evt.f_BUTTON3_MASK), evt.f_BUTTON3_MASK) Then
                    If True Then
                    Dim index As Integer = 0
                    Do While index < selectedTreePathArray.Length
                        Dim defaultMutableTreeNode As DefaultMutableTreeNode = CType(list.[get](index), DefaultMutableTreeNode)
                        If TypeOf defaultMutableTreeNode.getUserObject() Is CanvasTreeLabel Then
                            Me.f_itemJPopupMenu.show(Me, evt.getX(), evt.getY())
                        Else
                            Me.f_itemJPopupMenu.show(Me, evt.getX(), evt.getY())
                        End If
                    jcontinue3:
                        index += 1
                    Loop
                    End If
                    jbreak3:
                End If
                If JR.same((evt.getModifiers() And evt.f_BUTTON1_MASK), evt.f_BUTTON1_MASK) Then
                    Me.deselectAll()
                    If True Then
                    Dim index As Integer = 0
                    Do While index < selectedTreePathArray.Length
                        Dim defaultMutableTreeNode As DefaultMutableTreeNode = CType(list.[get](index), DefaultMutableTreeNode)
                        If TypeOf defaultMutableTreeNode.getUserObject() Is CanvasTreeLabel Then
                            MyCanvasEventService.fire(New MyCanvasEvent(CObj(New MyCanvasEventSource(MyCanvasEventService.f_SELECT, defaultMutableTreeNode))))
                        Else
                            Me.selectGraphicItem(defaultMutableTreeNode)
                        End If
                    jcontinue4:
                        index += 1
                    Loop
                    End If
                    jbreak4:
                End If
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "workAreaJTreeMousePressed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub itemJPopupMenuPopupMenuWillBecomeInvisible(ByVal evt As PopupMenuEvent)
        End Sub
    

        Public Overloads Sub itemJPopupMenuPopupMenuWillBecomeVisible(ByVal evt As PopupMenuEvent)
        End Sub
    

        Public Overloads Sub copyJMenuItemMousePressed(ByVal evt As MouseEvent)
        Try
            Me.copy()
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "copyJMenuItemMousePressed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub deleteJMenuItemMousePressed(ByVal evt As MouseEvent)
        Try
            Dim selectedTreePathArray As TreePath() = Me.f_workAreaJTree.getSelectionPaths()
            If True Then
            Dim index As Integer = 0
            Do While index < selectedTreePathArray.Length
                Dim treePath As TreePath = selectedTreePathArray(index)
                Me.remove(treePath)
                Me.updateTree()
                Me.expand()
                Me.repaint()
            jcontinue5:
                index += 1
            Loop
            End If
            jbreak5:
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "deleteJMenuItemMousePressed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub workAreaPropertiesJPanelMousePressed(ByVal evt As MouseEvent)
        End Sub
    End Class

    Public Class WorkAreaJTreeJPanel_jAnon1
        Inherits MouseAdapter
        Public jouter As WorkAreaJTreeJPanel

        Public Sub New(ByVal jouter As WorkAreaJTreeJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.workAreaJTreeMousePressed(evt)
        End Sub
    End Class

    Public Class WorkAreaJTreeJPanel_jAnon2
        Inherits PopupMenuListener
        Public jouter As WorkAreaJTreeJPanel

        Public Sub New(ByVal jouter As WorkAreaJTreeJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub popupMenuCanceled(ByVal evt As PopupMenuEvent)
        End Sub

        Public Overloads Sub popupMenuWillBecomeInvisible(ByVal evt As PopupMenuEvent)
                Me.jouter.itemJPopupMenuPopupMenuWillBecomeInvisible(evt)
        End Sub

        Public Overloads Sub popupMenuWillBecomeVisible(ByVal evt As PopupMenuEvent)
                Me.jouter.itemJPopupMenuPopupMenuWillBecomeVisible(evt)
        End Sub
    End Class

    Public Class WorkAreaJTreeJPanel_jAnon3
        Inherits MouseAdapter
        Public jouter As WorkAreaJTreeJPanel

        Public Sub New(ByVal jouter As WorkAreaJTreeJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.deleteJMenuItemMousePressed(evt)
        End Sub
    End Class

    Public Class WorkAreaJTreeJPanel_jAnon4
        Inherits MouseAdapter
        Public jouter As WorkAreaJTreeJPanel

        Public Sub New(ByVal jouter As WorkAreaJTreeJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.copyJMenuItemMousePressed(evt)
        End Sub
    End Class

    Public Class WorkAreaJTreeJPanel_jAnon5
        Inherits MouseAdapter
        Public jouter As WorkAreaJTreeJPanel

        Public Sub New(ByVal jouter As WorkAreaJTreeJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.rotateJMenuItemMousePressed(evt)
        End Sub
    End Class

    Public Class WorkAreaJTreeJPanel_jAnon6
        Inherits MouseAdapter
        Public jouter As WorkAreaJTreeJPanel

        Public Sub New(ByVal jouter As WorkAreaJTreeJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.workAreaPropertiesJPanelMousePressed(evt)
        End Sub
    End Class

End Namespace


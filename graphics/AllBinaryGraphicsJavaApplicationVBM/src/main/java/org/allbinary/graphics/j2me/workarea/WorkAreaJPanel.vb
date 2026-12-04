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

    Public Class WorkAreaJPanel
        Inherits JPanel
        Implements WorkAreaJPanelInterface, MyCanvasEventListener, EventListener, Runnable
        Public f_logUtil As LogUtil
        Public f_canvasJPanelList As LinkedList
        Public f_canvasHolderJPanel As JPanel
        Public f_name As String
        Public f_selectedFrame As Integer
        Public f_propertiesJPanel As PropertiesJPanel
        Public f_workAreaJTreeJPanel As WorkAreaJTreeJPanel
        Public f_isPlaying As Boolean
        Public f_innerJPanel As JPanel
        Public Shared f_document As Document

        Private Sub jfields_WorkAreaJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_isPlaying = False
        End Sub
    

        Public Sub New(ByVal name As String, ByVal dimension As Dimension, ByVal x As Integer, ByVal y As Integer)
            Me.jfields_WorkAreaJPanel()
        Try
            Me.initComponents()
            Me.f_name = name
            Me.initMyComponents(dimension)
            Me.f_workAreaJTreeJPanel = New WorkAreaJTreeJPanel(Me.f_name)
            Dim canvasJPanel_ As CanvasJPanel = New CanvasJPanel(Me.f_workAreaJTreeJPanel, Me.getSize(), x, y)
            Me.f_canvasJPanelList.add(canvasJPanel_)
            Me.f_selectedFrame = 0
            Me.f_propertiesJPanel.[set](Me.f_workAreaJTreeJPanel)
            Me.f_canvasHolderJPanel.add(CType(canvasJPanel_, Component))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Sub New(ByVal workAreaDom_ As WorkAreaDom, ByVal dimension As Dimension)
            Me.jfields_WorkAreaJPanel()
        Try
            Me.initComponents()
            Me.f_name = workAreaDom_.getName()
            Me.initMyComponents(dimension)
            Dim canvasNodeList As BasicArrayList = workAreaDom_.getCanvasNodes()
            Dim numberOfFrames As Integer = canvasNodeList.size()
            If True Then
            Dim index As Integer = 0
            Do While index < numberOfFrames
                Dim node_ As Node = CType(canvasNodeList.[get](index), Node)
                Dim canvasJPanel_ As CanvasJPanel = New CanvasJPanel(Me.f_workAreaJTreeJPanel, Me.getSize(), New CanvasDom(node_))
                Me.f_canvasJPanelList.add(canvasJPanel_)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Me.f_selectedFrame = 0
            Me.f_canvasHolderJPanel.add(CType(Me.getCurrentFrame(), Component))
            Me.f_propertiesJPanel.[set](Me.f_workAreaJTreeJPanel)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LOGGING.contains(LOGGING.f_LOADINGERROR) Then
                Me.f_logUtil.put("Constructor Error", Me, "WorkAreaJPanel", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub initMyComponents(ByVal dimension As Dimension)
        Me.f_workAreaJTreeJPanel = New WorkAreaJTreeJPanel(Me.f_name)
        Me.f_canvasHolderJPanel = New JPanel()
        Me.f_canvasHolderJPanel.setSize(dimension)
        Me.f_canvasHolderJPanel.setLayout(New GridLayout(1, 1))
        Me.setSize(dimension)
        Me.f_canvasJPanelList = New LinkedList()
        Dim gridBagLayout As GridBagLayout = New GridBagLayout()
        Dim gridBagConstraints As GridBagConstraints = New GridBagConstraints()
        Me.f_innerJPanel.setLayout(gridBagLayout)
        gridBagConstraints.f_gridx = 0
        gridBagConstraints.f_gridy = 0
        gridBagConstraints.f_gridwidth = 1
        gridBagConstraints.f_fill = GridBagConstraints.f_BOTH
        gridBagConstraints.f_weightx = 0.05R
        gridBagConstraints.f_weighty = 0.05R
        Dim toolJPanel_ As ToolJPanel = New ToolJPanel()
        gridBagLayout.setConstraints(toolJPanel_, gridBagConstraints)
        Me.f_innerJPanel.add(toolJPanel_)
        gridBagConstraints = New GridBagConstraints()
        gridBagConstraints.f_gridx = 1
        gridBagConstraints.f_gridy = 0
        gridBagConstraints.f_gridwidth = 6
        gridBagConstraints.f_fill = GridBagConstraints.f_BOTH
        gridBagConstraints.f_weightx = 1
        gridBagConstraints.f_weighty = 1
        gridBagLayout.setConstraints(Me.f_canvasHolderJPanel, gridBagConstraints)
        Me.f_innerJPanel.add(Me.f_canvasHolderJPanel)
        gridBagConstraints = New GridBagConstraints()
        gridBagConstraints.f_gridx = 8
        gridBagConstraints.f_gridy = 0
        gridBagConstraints.f_gridwidth = GridBagConstraints.f_REMAINDER
        gridBagConstraints.f_fill = GridBagConstraints.f_BOTH
        gridBagConstraints.f_weightx = 0.1R
        gridBagConstraints.f_weighty = 0.1R
        Me.f_propertiesJPanel = New PropertiesJPanel()
        gridBagLayout.setConstraints(Me.f_propertiesJPanel, gridBagConstraints)
        Me.f_innerJPanel.add(Me.f_propertiesJPanel)
        MyCanvasEventService.addListener(CType(Me, MyCanvasEventListener))
        End Sub
    

        Public Overloads Function getCanvasHashMap() As HashMap
        Dim canvasJPanelHashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim size As Integer = Me.f_canvasJPanelList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim canvasJPanel_ As CanvasJPanel = CType(Me.f_canvasJPanelList.[get](index), CanvasJPanel)
            canvasJPanelHashMap.put(canvasJPanel_.getTreeNode(), JR.boxInteger(index))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return canvasJPanelHashMap
        End Function
    

        Public Overridable Overloads Sub play()
        Me.f_isPlaying = True
        End Sub
    

        Public Overridable Overloads Sub [stop]()
        Me.f_isPlaying = False
        End Sub
    

        Public Overridable Overloads Function isPlaying() As Boolean
        Return Me.f_isPlaying
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub setName(ByVal value As String)
        Me.f_name = value
        End Sub
    

        Public Overridable Overloads Sub disableCanvas()
        Me.f_canvasHolderJPanel.removeAll()
        End Sub
    

        Public Overridable Overloads Sub enableCanvas()
        Me.f_canvasHolderJPanel.add(CType(Me.getCurrentFrame(), Component))
        End Sub
    

        Public Overridable Overloads Sub deselect()
        MyBase.setVisible(False)
        End Sub
    

        Public Overridable Overloads Sub [select]()
        MyBase.setVisible(True)
        If Me.f_canvasHolderJPanel.getComponentCount() = 1 Then
            Dim component_ As Component = Me.f_canvasHolderJPanel.getComponent(0)
            If component_ IsNot Nothing Then
                component_.repaint()
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub changeZoom(ByVal factor As Integer)
        Dim size As Integer = Me.f_canvasJPanelList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim canvasJPanel_ As CanvasJPanel = CType(Me.f_canvasJPanelList.[get](index), CanvasJPanel)
            canvasJPanel_.getGrid().setZoom(canvasJPanel_.getGrid().getZoom() + factor)
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overridable Overloads Function getCurrentFrame() As CanvasJPanel
        Return CType(Me.f_canvasJPanelList.[get](Me.f_selectedFrame), CanvasJPanel)
        End Function
    

        Public Overloads Sub initDuplicate(ByVal newCanvasJPanel As CanvasJPanel)
        If newCanvasJPanel IsNot Nothing Then
            Me.f_canvasJPanelList.add(newCanvasJPanel)
            Me.[select](Me.f_canvasJPanelList.size() - 1)
        End If
        End Sub
    

        Public Overloads Sub duplicate(ByVal treeNode As MutableTreeNode)
        Dim canvasJPanelHashMap As HashMap = Me.getCanvasHashMap()
        If canvasJPanelHashMap.containsKey(treeNode) Then
            Dim frameInteger As Object = CObj(canvasJPanelHashMap.[get](treeNode))
            Dim canvasJPanel_ As CanvasJPanel = CType(Me.f_canvasJPanelList.[get](JR.intValue(frameInteger)), CanvasJPanel)
            Me.initDuplicate(canvasJPanel_.duplicate())
        End If
        End Sub
    

        Public Overridable Overloads Sub autoRotate(ByVal increments As Integer, ByVal totalAngle As Integer)
        Dim incrementAngle As Integer = (totalAngle \ increments)
        If True Then
        Dim index As Integer = 1
        Do While index < increments
            Dim canvasJPanel_ As CanvasJPanel = CType(Me.getCurrentFrame(), CanvasJPanel)
            Dim newCanvasJPanel As CanvasJPanel = canvasJPanel_.duplicate()
            newCanvasJPanel.setAngle(incrementAngle * index)
            Me.initDuplicate(newCanvasJPanel)
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        End Sub
    

        Public Overridable Overloads Sub explodeAll()
        Dim canvasJPanel_ As CanvasJPanel = CType(Me.getCurrentFrame(), CanvasJPanel)
        canvasJPanel_.explodeAll()
        End Sub
    

        Public Overridable Overloads Sub autoExplode(ByVal numberOfFrames As Integer, ByVal explodeType As Integer)
        If True Then
        Dim index As Integer = 1
        Do While index < numberOfFrames
            Dim canvasJPanel_ As CanvasJPanel = CType(Me.getCurrentFrame(), CanvasJPanel)
            Dim newCanvasJPanel As CanvasJPanel = canvasJPanel_.duplicate()
            newCanvasJPanel.explode(index + 1, explodeType)
            Me.initDuplicate(newCanvasJPanel)
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        End Sub
    

        Public Overridable Overloads Sub autoMirror()
        Dim canvasJPanel_ As CanvasJPanel = CType(Me.getCurrentFrame(), CanvasJPanel)
        Dim newCanvasJPanel As CanvasJPanel = canvasJPanel_.duplicate()
        newCanvasJPanel.mirror()
        Me.initDuplicate(newCanvasJPanel)
        End Sub
    

        Public Overloads Sub [select](ByVal index As Integer)
        If index < Me.f_canvasJPanelList.size() Then
            Dim canvasJPanel_ As CanvasJPanel = CType(Me.f_canvasJPanelList.[get](index), CanvasJPanel)
            If canvasJPanel_ IsNot Nothing Then
                Me.f_canvasHolderJPanel.removeAll()
                Me.f_canvasHolderJPanel.add(canvasJPanel_)
                Me.f_selectedFrame = index
                canvasJPanel_.changed()
                Me.f_canvasHolderJPanel.repaint()
                canvasJPanel_.repaint()
            End If
        End If
        End Sub
    

        Public Overloads Sub [select](ByVal treeNode As MutableTreeNode)
        Dim canvasJPanelHashMap As HashMap = Me.getCanvasHashMap()
        Dim frameInteger As Object = CObj(canvasJPanelHashMap.[get](treeNode))
        If frameInteger IsNot Nothing Then
            Me.[select](JR.intValue(frameInteger))
        End If
        End Sub
    

        Public Shared Overloads Function getDocument() As Document
        Return WorkAreaJPanel.f_document
        End Function
    

        Public Overridable Overloads Function toDocument() As Document
        WorkAreaJPanel.f_document = DomHelper.getInstance().createDocument()
        Dim workAreaNode As Node = WorkAreaJPanel.f_document.createElement(WorkAreaDom.f_WORKAREA)
        Dim nameNode As Node = WorkAreaJPanel.f_document.createElement(WorkAreaDom.f_NAME_u4)
        Dim nameTextNode As Node = WorkAreaJPanel.f_document.createTextNode(Me.f_name)
        nameNode.appendChild(nameTextNode)
        Dim framesNode As Node = WorkAreaJPanel.f_document.createElement(WorkAreaDom.f_FRAMES)
        Dim size As Integer = Me.f_canvasJPanelList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim canvasJPanel_ As CanvasJPanel = CType(Me.f_canvasJPanelList.[get](index), CanvasJPanel)
            framesNode.appendChild(canvasJPanel_.toDom())
        jcontinue6:
            index += 1
        Loop
        End If
        jbreak6:
        workAreaNode.appendChild(nameNode)
        workAreaNode.appendChild(framesNode)
        WorkAreaJPanel.f_document.appendChild(workAreaNode)
        Return WorkAreaJPanel.f_document
        End Function
    

        Public Overloads Sub initComponents()
        Me.f_innerJPanel = New JPanel()
        Me.setLayout(New GridLayout(1, 1))
        Me.f_innerJPanel.addKeyListener(New WorkAreaJPanel_jAnon1(Me))
        Me.add(Me.f_innerJPanel)
        End Sub
    

        Public Overloads Sub innerJPanelKeyReleased(ByVal evt As KeyEvent)
        StatusFactory.getInstance().setStatus("Key Pressed1")
        End Sub
    

        Public Overloads Sub innerJPanelKeyPressed(ByVal evt As KeyEvent)
        StatusFactory.getInstance().setStatus("Key Pressed2")
        End Sub
    

        Public Overloads Sub innerJPanelKeyTyped(ByVal evt As KeyEvent)
        StatusFactory.getInstance().setStatus("Key Pressed3")
        End Sub
    

        Public Overridable Overloads Sub keyPressed(ByVal keyEvent_ As KeyEvent)
        Me.getCurrentFrame().keyPressed(keyEvent_)
        End Sub
    

        Public Overridable Overloads Sub keyReleased(ByVal keyEvent_ As KeyEvent)
        End Sub
    

        Public Overridable Overloads Sub keyTyped(ByVal keyEvent_ As KeyEvent)
        End Sub
    

        Public Overridable Overloads Sub delete(ByVal evt As MyCanvasEvent)
        Dim canvasJPanelHashMap As HashMap = Me.getCanvasHashMap()
        If canvasJPanelHashMap.containsKey(evt.getTreeNode()) Then
            Me.f_canvasHolderJPanel.removeAll()
            Dim frameInt As Object = CObj(canvasJPanelHashMap.[get](evt.getTreeNode()))
            Me.f_canvasJPanelList.remove(JR.intValue(frameInt))
            Me.[select](JR.intValue(frameInt))
        End If
        End Sub
    

        Public Overridable Overloads Sub duplicate(ByVal evt As MyCanvasEvent)
        Me.duplicate(evt.getTreeNode())
        End Sub
    

        Public Overridable Overloads Sub [select](ByVal evt As MyCanvasEvent)
        Me.[select](evt.getTreeNode())
        StatusFactory.getInstance().setStatus("Frame Selected")
        End Sub
    

        Public Overridable Overloads Sub rotate(ByVal evt As MyCanvasEvent)
        Dim canvasJPanelHashMap As HashMap = Me.getCanvasHashMap()
        Dim treeNode As MutableTreeNode = evt.getTreeNode()
        Dim frameInt As Object = CObj(canvasJPanelHashMap.[get](evt.getTreeNode()))
        Dim canvasJPanel_ As CanvasJPanel = CType(Me.f_canvasJPanelList.[get](JR.intValue(frameInt)), CanvasJPanel)
        If canvasJPanel_ IsNot Nothing Then
            canvasJPanel_.addAngle(evt.getAngle())
            Me.[select](JR.intValue(frameInt))
        End If
        StatusFactory.getInstance().setStatus("Canvas Rotated")
        End Sub
    

        Public Overridable Overloads Sub explode(ByVal evt As MyCanvasEvent)
        Me.explodeAll()
        End Sub
    

        Public Overridable Overloads Sub autoExplode(ByVal evt As MyCanvasEvent)
        Me.autoExplode(10, 0)
        End Sub
    

        Public Overridable Overloads Sub center()
        Dim canvasJPanel_ As CanvasJPanel = CType(Me.getCurrentFrame(), CanvasJPanel)
        canvasJPanel_.center()
        End Sub
    

        Public Overridable Overloads Sub center(ByVal evt As MyCanvasEvent)
        Me.center()
        End Sub
    

        Public Overridable Overloads Sub run()
        Try
            Do While True
                If Me.isPlaying() Then
                    Dim size As Integer = Me.f_canvasJPanelList.size()
                    If True Then
                    Dim index As Integer = 0
                    Do While index < size
                        If Not (Me.isPlaying()) Then
                            GoTo jbreak8
                        End If
                        Me.[select](index)
                        Thread.sleep(100)
                    jcontinue8:
                        index += 1
                    Loop
                    End If
                    jbreak8:
                Else
                    Thread.sleep(500)
                End If
                Thread.sleep(250)
            jcontinue7:
            Loop
            jbreak7:
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Else
                Throw
            End If
        End Try
        End Sub

        Private Function jimpl_WorkAreaJPanelInterface_getName_1() As String Implements WorkAreaJPanelInterface.getName
            Return Me.getName()
        End Function

        Private Sub jimpl_WorkAreaJPanelInterface_deselect_2() Implements WorkAreaJPanelInterface.deselect
            Me.deselect()
        End Sub

        Private Sub jimpl_WorkAreaJPanelInterface_select_3() Implements WorkAreaJPanelInterface.[select]
            Me.[select]()
        End Sub

        Private Sub jimpl_WorkAreaJPanelInterface_changeZoom_4(ByVal jp0 As Integer) Implements WorkAreaJPanelInterface.changeZoom
            Me.changeZoom(jp0)
        End Sub

        Private Sub jimpl_WorkAreaJPanelInterface_explodeAll_5() Implements WorkAreaJPanelInterface.explodeAll
            Me.explodeAll()
        End Sub

        Private Sub jimpl_WorkAreaJPanelInterface_autoRotate_6(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements WorkAreaJPanelInterface.autoRotate
            Me.autoRotate(jp0, jp1)
        End Sub

        Private Sub jimpl_WorkAreaJPanelInterface_autoExplode_7(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements WorkAreaJPanelInterface.autoExplode
            Me.autoExplode(jp0, jp1)
        End Sub

        Private Sub jimpl_WorkAreaJPanelInterface_autoMirror_8() Implements WorkAreaJPanelInterface.autoMirror
            Me.autoMirror()
        End Sub

        Private Sub jimpl_WorkAreaJPanelInterface_play_9() Implements WorkAreaJPanelInterface.play
            Me.play()
        End Sub

        Private Sub jimpl_WorkAreaJPanelInterface_stop_10() Implements WorkAreaJPanelInterface.[stop]
            Me.[stop]()
        End Sub

        Private Function jimpl_WorkAreaJPanelInterface_isPlaying_11() As Boolean Implements WorkAreaJPanelInterface.isPlaying
            Return Me.isPlaying()
        End Function

        Private Function jimpl_WorkAreaJPanelInterface_toDocument_12() As Document Implements WorkAreaJPanelInterface.toDocument
            Return Me.toDocument()
        End Function

        Private Sub jimpl_MyCanvasEventListener_delete_1(ByVal jp0 As MyCanvasEvent) Implements MyCanvasEventListener.delete
            Me.delete(jp0)
        End Sub

        Private Sub jimpl_MyCanvasEventListener_duplicate_2(ByVal jp0 As MyCanvasEvent) Implements MyCanvasEventListener.duplicate
            Me.duplicate(jp0)
        End Sub

        Private Sub jimpl_MyCanvasEventListener_select_3(ByVal jp0 As MyCanvasEvent) Implements MyCanvasEventListener.[select]
            Me.[select](jp0)
        End Sub

        Private Sub jimpl_MyCanvasEventListener_rotate_4(ByVal jp0 As MyCanvasEvent) Implements MyCanvasEventListener.rotate
            Me.rotate(jp0)
        End Sub

        Private Sub jimpl_MyCanvasEventListener_explode_5(ByVal jp0 As MyCanvasEvent) Implements MyCanvasEventListener.explode
            Me.explode(jp0)
        End Sub

        Private Sub jimpl_MyCanvasEventListener_autoExplode_6(ByVal jp0 As MyCanvasEvent) Implements MyCanvasEventListener.autoExplode
            Me.autoExplode(jp0)
        End Sub

        Private Sub jimpl_MyCanvasEventListener_center_7(ByVal jp0 As MyCanvasEvent) Implements MyCanvasEventListener.center
            Me.center(jp0)
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub

        Private Sub jimpl_KeyListener_keyPressed_1(ByVal jp0 As KeyEvent) Implements KeyListener.keyPressed
            Me.keyPressed(jp0)
        End Sub

        Private Sub jimpl_KeyListener_keyReleased_2(ByVal jp0 As KeyEvent) Implements KeyListener.keyReleased
            Me.keyReleased(jp0)
        End Sub
    End Class

    Public Class WorkAreaJPanel_jAnon1
        Inherits KeyAdapter
        Public jouter As WorkAreaJPanel

        Public Sub New(ByVal jouter As WorkAreaJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub keyTyped(ByVal evt As KeyEvent)
                Me.jouter.innerJPanelKeyTyped(evt)
        End Sub

        Public Overloads Overrides Sub keyPressed(ByVal evt As KeyEvent)
                Me.jouter.innerJPanelKeyPressed(evt)
        End Sub

        Public Overloads Overrides Sub keyReleased(ByVal evt As KeyEvent)
                Me.jouter.innerJPanelKeyReleased(evt)
        End Sub
    End Class

End Namespace


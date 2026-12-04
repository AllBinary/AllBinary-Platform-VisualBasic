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

    Public Class MyCanvas
        Inherits Canvas
        Implements DisplayableInterface, MyCommandInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_canvasStrings As CanvasStrings
        Public f_stringUtil As StringUtil
        Public f_displayInfo As DisplayInfoSingleton
        Public f_name As String
        Public f_childNameList As BasicArrayList
        Public f_commandStack As ABStack
        Public f_commandListener As CommandListener
        Public f_paused As Boolean
        Public f_touchME As TouchJ2ME

        Private Sub jfields_MyCanvas()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_canvasStrings = CanvasStrings.getInstance()
            Me.f_stringUtil = StringUtil.getInstance()
            Me.f_displayInfo = DisplayInfoSingleton.getInstance()
            Me.f_commandListener = NullCommandListener.f_NULL_COMMAND_LISTENER
            Me.f_touchME = New TouchJ2ME()
        End Sub
    

        Public Sub New(ByVal name As String, ByVal childNameList As BasicArrayList)
            Me.jfields_MyCanvas()
        Me.f_logUtil.putF(Me.f_commonStrings.f_CONSTRUCTOR, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.f_displayInfo.update(Me, Me.f_canvasStrings.f_CONSTRUCTOR)
        Me.f_name = name
        Me.f_childNameList = childNameList
        Me.f_commandStack = StdUtil.getInstance().createStack()
        End Sub
    

        Public Overloads Overrides Function getWidth() As Integer
        Return MyBase.getWidth()
        End Function
    

        Public Overloads Overrides Function getHeight() As Integer
        Return MyBase.getHeight()
        End Function
    

        Public Overloads Overrides Sub setFullScreenMode(ByVal mode As Boolean)
        MyBase.setFullScreenMode(mode)
        Me.f_displayInfo.update(Me, Me.f_canvasStrings.f_SET_FULL_SCREEN_MODE)
        End Sub
    

        Public Overloads Overrides Sub sizeChanged(ByVal w As Integer, ByVal h As Integer)
        Me.f_displayInfo.update(Me, Me.f_canvasStrings.f_SIZE_CHANGED)
        End Sub
    

        Public Overridable Overloads Function getCommandStack() As ABStack
        Return Me.f_commandStack
        End Function
    

        Public Overridable Overloads Function isCommand(ByVal command_ As Command) As Boolean
        Return Me.f_commandStack.contains(command_)
        End Function
    

        Public Overloads Overrides Sub addCommand(ByVal command_ As Command)
        If Not (Me.f_commandStack.contains(command_)) Then
            Me.f_commandStack.push(command_)
            MyBase.addCommand(command_)
        End If
        End Sub
    

        Public Overloads Overrides Sub removeCommand(ByVal command_ As Command)
        Me.f_commandStack.removeElement(command_)
        MyBase.removeCommand(command_)
        End Sub
    

        Public Overridable Overloads Sub removeAllCommands()
        Dim size As Integer = Me.f_commandStack.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            MyBase.removeCommand(CType(Me.f_commandStack.pop(), Command))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub setCommandListener(ByVal l As CommandListener)
        MyBase.setCommandListener(l)
        Me.f_commandListener = l
        End Sub
    

        Public Overridable Overloads Function getCustomCommandListener() As CommandListener
        Return Me.f_commandListener
        End Function
    

        Public Overridable Overloads Function isPaused() As Boolean
        Return Me.f_paused
        End Function
    

        Public Overridable Overloads Sub removePauseCommand()
        Me.removeCommand(MyCommandsFactory.getInstance().f_PAUSE_COMMAND)
        End Sub
    

        Public Overridable Overloads Sub pause()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_canvasStrings.f_PAUSE)
        Me.removePauseCommand()
        Me.addCommand(MyCommandsFactory.getInstance().f_RESUME_COMMAND)
        Me.setPaused(True)
        End Sub
    

        Public Overridable Overloads Sub unPause()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_canvasStrings.f_UN_PAUSE)
        Me.removeCommand(MyCommandsFactory.getInstance().f_RESUME_COMMAND)
        Me.addCommand(MyCommandsFactory.getInstance().f_PAUSE_COMMAND)
        Me.setPaused(False)
        End Sub
    

        Public Overridable Overloads Sub process()
        Me.f_displayInfo.process()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Sub draw(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Function hasChild(ByVal displayable_ As MyCanvas) As Boolean
        Return Me.f_childNameList.contains(displayable_.f_name)
        End Function
    

        Public Overridable Overloads Sub destroy()
        Me.f_logUtil.putF("Destroyed MyCanvas", Me, "destroy")
        End Sub
    

        Public Overridable Overloads Sub setPaused(ByVal isPaused As Boolean)
        Me.f_paused = isPaused
        End Sub
    

        Public Overridable Overloads Sub keyPressedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        End Sub
    

        Public Overridable Overloads Sub keyRepeatedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        End Sub
    

        Public Overridable Overloads Sub keyReleasedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        End Sub
    

        Public Overloads Overrides Sub pointerDragged(ByVal x As Integer, ByVal y As Integer)
        Me.f_touchME.pointerDragged(x, y)
        End Sub
    

        Public Overloads Overrides Sub pointerPressed(ByVal x As Integer, ByVal y As Integer)
        Me.f_touchME.pointerPressed(x, y)
        End Sub
    

        Public Overloads Overrides Sub pointerReleased(ByVal x As Integer, ByVal y As Integer)
        Me.f_touchME.pointerReleased(x, y)
        End Sub
    

        Public Overridable Overloads Sub nextSong(ByVal nextSongSound As Sound, ByVal leftVolume As Integer, ByVal rightVolume As Integer)
        End Sub

        Private Sub jimpl_DisplayableInterface_addCommand_1(ByVal jp0 As Command) Implements DisplayableInterface.addCommand
            Me.addCommand(jp0)
        End Sub

        Private Function jimpl_DisplayableInterface_getHeight_2() As Integer Implements DisplayableInterface.getHeight
            Return Me.getHeight()
        End Function

        Private Function jimpl_DisplayableInterface_getWidth_3() As Integer Implements DisplayableInterface.getWidth
            Return Me.getWidth()
        End Function

        Private Sub jimpl_DisplayableInterface_removeCommand_4(ByVal jp0 As Command) Implements DisplayableInterface.removeCommand
            Me.removeCommand(jp0)
        End Sub

        Private Sub jimpl_DisplayableInterface_setCommandListener_5(ByVal jp0 As CommandListener) Implements DisplayableInterface.setCommandListener
            Me.setCommandListener(jp0)
        End Sub

        Private Sub jimpl_MyCommandInterface_addCommand_1(ByVal jp0 As Command) Implements MyCommandInterface.addCommand
            Me.addCommand(jp0)
        End Sub

        Private Sub jimpl_MyCommandInterface_removeAllCommands_2() Implements MyCommandInterface.removeAllCommands
            Me.removeAllCommands()
        End Sub
    End Class

End Namespace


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

    Public Class GameInputMappingCanvas
        Inherits GameCommandCanvas
        Implements InputMappingInterface
        Public f_paintable As ProcessPaintable
        Public f_helpPaintable As InputMappingHelpPaintable
        Public f_colorFillPaintable As ColorFillBasePaintable
        Public f_inputMapping As PersistentInputMapping
        Public f_NONE As GameKey
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_selectedGameKey As GameKey
        Public f_selectedInput As Input
        Public f_inputFactory As InputFactory
        Public Const f_NAME As String = "GameInputMappingCanvas"
        Public Shared f_DISPLAY As Command
        Public Shared f_DEFAULT As Command

        Shared Sub New()
            GameInputMappingCanvas.f_DISPLAY = New Command("Controls", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 2)
            GameInputMappingCanvas.f_DEFAULT = New Command("Default", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 2)
        End Sub

        Private Sub jfields_GameInputMappingCanvas()
            Me.f_NONE = GameKeyFactory.getInstance().f_NONE
            Me.f_selectedGameKey = Me.f_NONE
            Me.f_selectedInput = Me.f_NONE
            Me.f_inputFactory = InputFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal commandListener_ As CommandListener, ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager, ByVal helpPaintable_ As HelpPaintable)
            MyBase.New(commandListener_, GameInputMappingCanvas.f_NAME, allBinaryGameLayerManager_.getBackgroundBasicColor(), allBinaryGameLayerManager_.getForegroundBasicColor())
            Me.jfields_GameInputMappingCanvas()
        
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        If helpPaintable_ Is Nothing Then
            Throw JR.toThrow(New JException("Help Paintable Exception"))
        End If
        Me.f_abeClientInformation = abeClientInformation
        Me.f_helpPaintable = CType(helpPaintable_, InputMappingHelpPaintable)
        Me.f_inputMapping = PlatformInputMappingFactory.getInstance().getPersistentInputMappingInstance()
        Me.f_paintable = New ProcessPaintable()
        Me.f_colorFillPaintable = ColorFillPaintableFactory.getInstance().getInstance(allBinaryGameLayerManager_.getBackgroundBasicColor(), False)
        End Sub
    

        Public Overloads Overrides Sub close()
        MyBase.close()
        Me.f_paintable.process()
        Me.f_selectedGameKey = Me.f_NONE
        Me.f_selectedInput = Me.f_NONE
        Me.update()
        End Sub
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        Me.removeAllCommands()
        Me.addCommand(GameCommandsFactory.getInstance().f_CLOSE_AND_SHOW_GAME_CANVAS)
        Me.addCommand(GameInputMappingCanvas.f_DEFAULT)
        Me.addCommand(GameInputMappingInstructionsCanvas.f_DISPLAY)
        Me.setCommandListener(cmdListener)
        End Sub
    

        Public Overloads Overrides Sub keyPressed(ByVal keyCode As Integer)
        Me.keyPressedByDevice(keyCode, 0)
        End Sub
    

        Public Overloads Overrides Sub keyReleased(ByVal keyCode As Integer)
        Me.keyReleasedByDevice(keyCode, 0)
        End Sub
    

        Public Overloads Overrides Sub keyRepeated(ByVal keyCode As Integer)
        Me.keyRepeatedByDevice(keyCode, 0)
        End Sub
    

        Public Overloads Overrides Sub keyPressedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        Me.addGameKey(keyCode, False)
        MyBase.keyPressedByDevice(keyCode, 0)
        End Sub
    

        Public Overloads Sub addGameKey(ByVal keyCode As Integer, ByVal repeated As Boolean)
        Try
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Raw Device Key Code: ").append(JInteger.toHexString(keyCode))), Me, Me.f_gameInputStrings.f_ADD_KEY_EVENT)
            Dim gameKey_ As GameKey = Me.f_inputToGameKeyMapping.getInstanceForCanvas(Me, keyCode)
            Dim input_ As Input = Me.f_inputFactory.getInstanceById(keyCode)
            Me.processInputMapping(gameKey_, input_)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put("Key Event Error", Me, Me.f_gameInputStrings.f_ADD_KEY_EVENT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub processInputMapping(ByVal gameKey_ As GameKey, ByVal input_ As Input)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Start Passed GameKey: ")
        stringBuffer.append(Me.f_stringUtil.toString(gameKey_))
        stringBuffer.append(" Input: ")
        stringBuffer.append(Me.f_stringUtil.toString(input_))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_PROCESS)
        If Not JR.same(Me.f_selectedGameKey, Me.f_NONE) Then
            Me.gameActionCrud(gameKey_, input_)
        Else
            Me.setSelectedAction(gameKey_)
        End If
        End Sub
    

        Public Overloads Sub setSelectedAction(ByVal gameKey_ As GameKey)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Selected GameKey: ").append(Me.f_stringUtil.toString(gameKey_))), Me, "setSelectedAction")
        Me.f_selectedGameKey = gameKey_
        Me.f_selectedInput = Me.f_NONE
        Me.f_helpPaintable.update(Me.f_selectedGameKey, Me.f_selectedInput)
        Me.f_repaintBehavior.onChangeRepaint(Me)
        End Sub
    

        Public Overloads Sub gameActionCrud(ByVal gameKey_ As GameKey, ByVal input_ As Input)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Start GameKey: ")
        stringBuffer.append(Me.f_stringUtil.toString(Me.f_selectedGameKey))
        stringBuffer.append(" Input: ")
        stringBuffer.append(Me.f_stringUtil.toString(Me.f_selectedInput))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "gameActionCrud")
        If JR.same(Me.f_selectedInput, Me.f_NONE) Then
            Dim list As BasicArrayList = Me.f_inputMapping.getInputMapping().getMappedInput(Me.f_selectedGameKey)
            Dim isInputAlreadyMappedToSelectedAction As Boolean = list.contains(input_)
            If isInputAlreadyMappedToSelectedAction Then
                Me.f_logUtil.putF(JR.toString(New StringMaker().append("Already Mapped Input: ").append(Me.f_stringUtil.toString(input_))), Me, "gameActionCrud")
                Me.f_selectedInput = input_
                Me.f_helpPaintable.update(Me.f_selectedGameKey, Me.f_selectedInput)
                Me.f_repaintBehavior.onChangeRepaint(Me)
            Else
                Me.addNewMapping(gameKey_, input_)
            End If
        ElseIf Me.f_inputMapping.isDelete(input_) Then
            Me.deleteCurrentMapping()
        Else
            Me.setSelectedAction(gameKey_)
        End If
        End Sub
    

        Public Overloads Sub addNewMapping(ByVal gameKey_ As GameKey, ByVal input_ As Input)
        Dim METHOD_NAME As String = "addNewMapping"
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, METHOD_NAME)
        Dim isInputAlreadyMapped As Boolean = Me.f_inputMapping.getInputMapping().isMapped(input_)
        If (Not (isInputAlreadyMapped)) AndAlso (Not (Me.f_inputMapping.isSystemInput(input_))) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Add Key Mapping : GameKey: ")
            stringBuffer.append(Me.f_stringUtil.toString(Me.f_selectedGameKey))
            stringBuffer.append(" Input: ")
            stringBuffer.append(Me.f_stringUtil.toString(Me.f_selectedInput))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, METHOD_NAME)
            Me.f_inputMapping.getInputMapping().add(Me.f_selectedGameKey, input_)
            Me.f_selectedInput = input_
            Me.update()
        Else
            Me.f_logUtil.putF("Unable to add Mapping since one already exists or is MENU, HOME, or BACK key and setting selected action to what it is already mapped to", Me, METHOD_NAME)
            Me.setSelectedAction(gameKey_)
        End If
        End Sub
    

        Public Overloads Sub deleteCurrentMapping()
        Dim METHOD_NAME As String = "deleteCurrentMapping"
        Dim list As BasicArrayList = Me.f_inputMapping.getInputMapping().getMappedInput(Me.f_selectedGameKey)
        If list.size() > 1 Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Start GameKey: ")
            stringBuffer.append("Remove Key Mapping: GameKey: ")
            stringBuffer.append(Me.f_stringUtil.toString(Me.f_selectedGameKey))
            stringBuffer.append(" Input: ")
            stringBuffer.append(Me.f_stringUtil.toString(Me.f_selectedInput))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, METHOD_NAME)
            Me.f_inputMapping.getInputMapping().remove(Me.f_selectedGameKey, Me.f_selectedInput)
            Me.f_selectedInput = Me.f_NONE
            Me.update()
        Else
            Me.f_logUtil.putF("Can't Remove Last Key Mapping", Me, METHOD_NAME)
        End If
        End Sub
    

        Public Overridable Overloads Sub setDefault()
        Me.f_inputMapping.setDefault(Me.f_abeClientInformation)
        Me.f_helpPaintable.update(Me.f_NONE, Me.f_NONE)
        Me.f_repaintBehavior.onChangeRepaint(Me)
        End Sub
    

        Public Overloads Overrides Sub update()
        Me.f_inputMapping.update(Me.f_abeClientInformation)
        Me.f_helpPaintable.update(Me.f_selectedGameKey, Me.f_selectedInput)
        Me.f_repaintBehavior.onChangeRepaint(Me)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_colorFillPaintable.paint(graphics_)
        Me.f_helpPaintable.paint(graphics_)
        Me.f_paintable.paint(graphics_)
        MyBase.paint(graphics_)
        End Sub

        Private Sub jimpl_InputMappingInterface_processInputMapping_1(ByVal jp0 As GameKey, ByVal jp1 As Input) Implements InputMappingInterface.processInputMapping
            Me.processInputMapping(jp0, jp1)
        End Sub
    End Class

End Namespace


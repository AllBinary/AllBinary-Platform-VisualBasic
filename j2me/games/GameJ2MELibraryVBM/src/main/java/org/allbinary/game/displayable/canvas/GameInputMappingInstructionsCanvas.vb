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

    Public Class GameInputMappingInstructionsCanvas
        Inherits GameCommandCanvas
        Public f_drawStringUtil As DrawStringUtil
        Public f_TITLE As String
        Public f_instructions As String()
        Public f_colorFillPaintable As ColorFillBasePaintable
        Public f_anchor As Integer
        Public Shared f_DISPLAY As Command
        Public Shared f_CLOSE As Command
        Public Const f_NAME As String = "GameInputMappingInstructionsCanvas"

        Shared Sub New()
            GameInputMappingInstructionsCanvas.f_DISPLAY = New Command("Help", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            GameInputMappingInstructionsCanvas.f_CLOSE = New Command("Close", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
        End Sub

        Private Sub jfields_GameInputMappingInstructionsCanvas()
            Me.f_drawStringUtil = DrawStringUtil.getInstance()
            Me.f_TITLE = "Input Instructions"
            Me.f_instructions = New String() {"Add Input Mapping:", "1. Select the desired action by generating a currently defined input for a given action.", "(Example: Press the '1' key to select the Fire action)", "2. Make the newly desired input for the selected action.", "(Example: Press 'f' to add it to the selected action)", "Note: If the input is already mapped to another action then it will not be added. You", "will need to deleted from the other action before adding it to another.", "Warning: Not all keys map for a given platform and show as Unknown.", StringUtil.getInstance().f_EMPTY_STRING, "Remove Input Mapping:", "1. Select the desired action by generating a currently defined input for a given action.", "(Example: Press the key '1' to select the Fire action)", "2. Select a mapped input for the selected action.", "(Example: Press the key '1' to select the '1' key input for the selected Fire action)", "3. Press the Delete Key."}
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Sub New(ByVal commandListener_ As CommandListener, ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager)
            MyBase.New(commandListener_, GameInputMappingInstructionsCanvas.f_NAME, allBinaryGameLayerManager_.getBackgroundBasicColor(), allBinaryGameLayerManager_.getForegroundBasicColor())
            Me.jfields_GameInputMappingInstructionsCanvas()
        
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.f_colorFillPaintable = ColorFillPaintableFactory.getInstance().getInstance(allBinaryGameLayerManager_.getBackgroundBasicColor(), False)
        End Sub
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        Me.removeAllCommands()
        Me.addCommand(GameInputMappingInstructionsCanvas.f_CLOSE)
        Me.setCommandListener(cmdListener)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        Me.f_colorFillPaintable.paint(graphics_)
        Dim halfWidth As Integer = Me.f_displayInfo.getLastHalfWidth()
        Dim beginWidth As Integer = (graphics_.getFont().stringWidth(Me.f_TITLE) >> 1)
        graphics_.setColor(Me.f_foregroundColor)
        graphics_.drawString(Me.f_TITLE, halfWidth - beginWidth, Me.f_fontHeight, Me.f_anchor)
        Me.f_drawStringUtil.drawCenterStrings(graphics_, Me.f_instructions, Me.f_displayInfo.getLastWidth(), Me.f_fontHeight, halfWidth, 3 * Me.f_fontHeight)
        MyBase.paint(graphics_)
        End Sub
    End Class

End Namespace


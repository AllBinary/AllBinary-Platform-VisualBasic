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

    Public Class PlayerGameInputGameLayer
        Inherits AllBinaryGameLayer
        Implements PlayerGameInputCompositeInterface
        Public f_playerGameInput As PlayerGameInput
    

        Public Sub New(ByVal playerInputId As Integer)
            MyBase.New(StringUtil.getInstance().f_EMPTY_STRING, New Rectangle(PointFactory.getInstance().f_ZERO_ZERO, 0, 0), New StaticViewPosition(0, 0, 0))
        
        Me.f_playerGameInput = New PlayerGameInput(Me.getGameKeyEventList(), New BasicArrayListD(), playerInputId)
        Dim canvasStrings_ As CanvasStrings = CanvasStrings.getInstance()
        Me.f_logUtil.putF("Danger Danger Danger: Should Not Be Called Except For Testing Input", Me, canvasStrings_.f_PAINT)
        End Sub
    

        Public Overridable Overloads Function getPlayerGameInput() As PlayerGameInput
        Return Me.f_playerGameInput
        End Function
    

        Public Overridable Overloads Sub initInputProcessors()
        End Sub
    

        Public Overloads Overrides Sub processInput(ByVal myManager As AllBinaryLayerManager)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        End Sub

        Private Function jimpl_PlayerGameInputCompositeInterface_getPlayerGameInput_1() As PlayerGameInput Implements PlayerGameInputCompositeInterface.getPlayerGameInput
            Return Me.getPlayerGameInput()
        End Function

        Private Sub jimpl_GameInputInterface_processInput_1(ByVal jp0 As AllBinaryLayerManager) Implements GameInputInterface.processInput
            Me.processInput(jp0)
        End Sub

        Private Sub jimpl_GameInputInterface_initInputProcessors_2() Implements GameInputInterface.initInputProcessors
            Me.initInputProcessors()
        End Sub

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function
    End Class

End Namespace


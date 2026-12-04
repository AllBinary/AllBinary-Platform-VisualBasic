' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullPlayerGameInputComposite
        Implements PlayerGameInputCompositeInterface
        Public Shared f_NULL_PLAYER_GAME_INPUT_COMPOSITE As NullPlayerGameInputComposite

        Shared Sub New()
            NullPlayerGameInputComposite.f_NULL_PLAYER_GAME_INPUT_COMPOSITE = New NullPlayerGameInputComposite()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Sub processInput(ByVal layerManager_ As AllBinaryLayerManager)
        End Sub
    

        Public Overridable Overloads Sub initInputProcessors()
        End Sub
    

        Public Overridable Overloads Function getPlayerGameInput() As PlayerGameInput
        Return NoPlayerGameInput.getInstance()
        End Function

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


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

    Public Class NullAllBinaryGameCanvas
        Implements AllBinaryGameCanvasInterface
        Public Shared f_NULL_ALLBINARY_GAME_CANVAS As NullAllBinaryGameCanvas

        Shared Sub New()
            NullAllBinaryGameCanvas.f_NULL_ALLBINARY_GAME_CANVAS = New NullAllBinaryGameCanvas()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getLayerManager() As AllBinaryGameLayerManager
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub addCommand(ByVal cmd As Command)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function getHeight() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getWidth() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub removeCommand(ByVal cmd As Command)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub setCommandListener(ByVal l As CommandListener)
        Throw JR.toThrow(New JRuntimeException())
        End Sub

        Private Function jimpl_AllBinaryGameCanvasInterface_getLayerManager_1() As AllBinaryGameLayerManager Implements AllBinaryGameCanvasInterface.getLayerManager
            Return Me.getLayerManager()
        End Function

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
    End Class

End Namespace


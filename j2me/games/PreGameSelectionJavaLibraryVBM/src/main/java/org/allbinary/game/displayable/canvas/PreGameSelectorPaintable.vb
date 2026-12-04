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

    Public Class PreGameSelectorPaintable
        Inherits InitUpdatePaintable
        Public f_title As String
        Public f_canvasDrawLineString As CanvasDrawLineString
        Public f_preGameScrollSelectionForm As PreGameScrollSelectionForm
    

        Public Sub New(ByVal title As String, ByVal preGameScrollSelectionForm_ As PreGameScrollSelectionForm)
        Me.f_title = title
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Me.f_canvasDrawLineString = New CanvasDrawLineString(displayInfo.getLastHalfWidth(), 0)
        Me.f_preGameScrollSelectionForm = preGameScrollSelectionForm_
        End Sub
    

        Public Overloads Overrides Sub update()
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Me.f_canvasDrawLineString = New CanvasDrawLineString(displayInfo.getLastHalfWidth(), 0)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        graphics_.setColor(BasicColorFactory.getInstance().f_WHITE.intValue())
        Me.f_canvasDrawLineString.paint(graphics_, Me.f_title, 0)
        Me.getPreGameSelectionForm().paint(graphics_)
        End Sub
    

        Public Overridable Overloads Function getPreGameSelectionForm() As PreGameScrollSelectionForm
        Return Me.f_preGameScrollSelectionForm
        End Function
    End Class

End Namespace


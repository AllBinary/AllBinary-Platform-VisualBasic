' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class RTSLayerInfoPaintable
        Inherits InitUpdatePaintable
        Public f_initUpdatePaintable As InitUpdatePaintable

        Private Sub jfields_RTSLayerInfoPaintable()
            Me.f_initUpdatePaintable = NullInitUpdatePaintable.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_RTSLayerInfoPaintable()
        End Sub
    

        Public Overloads Overrides Sub update()
        Me.f_initUpdatePaintable.update()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_initUpdatePaintable.paint(graphics_)
        End Sub
    

        Public Overridable Overloads Sub updateRTSLayerInfoInit(ByVal hudPaintable As InitUpdatePaintable)
        Me.f_initUpdatePaintable = hudPaintable
        End Sub
    

        Public Overridable Overloads Sub updateRTSLayerInfoSelection(ByVal hudPaintable As SelectionHudPaintable)
        hudPaintable.updateSelectionInfo()
        Me.f_initUpdatePaintable = hudPaintable
        End Sub
    End Class

End Namespace


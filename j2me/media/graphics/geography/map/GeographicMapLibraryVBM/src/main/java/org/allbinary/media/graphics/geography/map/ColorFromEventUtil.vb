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

    Public Class ColorFromEventUtil
        Public f_YELLOW As BasicColor
        Public f_COLOR_INT As Integer
        Public Shared f_instance As ColorFromEventUtil

        Shared Sub New()
            ColorFromEventUtil.f_instance = New ColorFromEventUtil()
        End Sub

        Public Sub New()
            Me.jfields_ColorFromEventUtil()
        End Sub

        Private Sub jfields_ColorFromEventUtil()
            Me.f_YELLOW = BasicColorFactory.getInstance().f_YELLOW
            Me.f_COLOR_INT = Me.f_YELLOW.intValue()
        End Sub
    

        Public Shared Overloads Function getInstance() As ColorFromEventUtil
        Return ColorFromEventUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getForegroundColor(ByVal gameCanvasInterface As AllBinaryGameCanvas) As BasicColor
        Dim color As BasicColor = Me.f_YELLOW
        Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(gameCanvasInterface.getLayerManager(), GeographicMapCompositeInterface)
        Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
        If geographicMapInterface_ IsNot Nothing Then
            Dim foregroundBasicColor As BasicColor = geographicMapInterface_.getForegroundBasicColor()
            color = foregroundBasicColor
        End If
        Return color
        End Function
    End Class

End Namespace


' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class CanvasStrings
        Public f_CONSTRUCTOR As String
        Public f_PAUSE As String
        Public f_UN_PAUSE As String
        Public f_SET_FULL_SCREEN_MODE As String
        Public f_SIZE_CHANGED As String
        Public f_SCALED_IMAGES As String
        Public f_PAINT As String
        Public f_ON_DISPLAY_CHANGE_EVENT As String
        Public f_UPDATE_MEASUREMENT As String
        Public f_FD_WIDTH As String
        Public f_FD_HEIGHT As String
        Public f_EMPTY_CHILD_NAME_LIST As BasicArrayList
        Public f_ABOUT As String
        Public f_OPTIONS As String
        Public f_FONT_ATLAS As String
        Public f_OBJ_MODEL As String
        Public f_MD2_MODEL As String
        Public f__PNG As String
        Public Shared f_instance As CanvasStrings

        Shared Sub New()
            CanvasStrings.f_instance = New CanvasStrings()
        End Sub

        Public Sub New()
            Me.jfields_CanvasStrings()
        End Sub

        Private Sub jfields_CanvasStrings()
            Me.f_CONSTRUCTOR = "MyCanvas::MyCanvas"
            Me.f_PAUSE = "MyCanvas::pause"
            Me.f_UN_PAUSE = "MyCanvas::unPause"
            Me.f_SET_FULL_SCREEN_MODE = "setFullScreenMode"
            Me.f_SIZE_CHANGED = "sizeChanged"
            Me.f_SCALED_IMAGES = "scaledImages"
            Me.f_PAINT = "paint"
            Me.f_ON_DISPLAY_CHANGE_EVENT = "onDisplayChangeEvent"
            Me.f_UPDATE_MEASUREMENT = "updateMeasurement"
            Me.f_FD_WIDTH = " font/display width: "
            Me.f_FD_HEIGHT = " font/display height: "
            Me.f_EMPTY_CHILD_NAME_LIST = BasicArrayListUtil.getInstance().getImmutableInstance()
            Me.f_ABOUT = "About"
            Me.f_OPTIONS = "Options"
            Me.f_FONT_ATLAS = "/font.png"
            Me.f_OBJ_MODEL = "_obj"
            Me.f_MD2_MODEL = "_md2"
            Me.f__PNG = ".png"
        End Sub
    

        Public Shared Overloads Function getInstance() As CanvasStrings
        Return CanvasStrings.f_instance
        End Function
    End Class

End Namespace


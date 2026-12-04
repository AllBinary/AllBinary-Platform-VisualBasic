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

    Public Class AboutPaintable
        Inherits Paintable
        Implements UpdateMyFontInterface
        Public f_displayInfoSingleton As DisplayInfoSingleton
        Public f_ABOUT As String
        Public f_info As String()
        Public f_developers As String()
        Public f_paintableArray As Paintable()
        Public f_myFontProcessor As MyFontProcessor
        Public f_charHeight As Integer
        Public f_aboutBeginWidth As Integer
        Public f_infoBeginWidth As Integer()
        Public f_developersBeginWidth As Integer()
        Public f_anchor As Integer

        Private Sub jfields_AboutPaintable()
            Me.f_displayInfoSingleton = DisplayInfoSingleton.getInstance()
            Me.f_ABOUT = CanvasStrings.getInstance().f_ABOUT
            Me.f_paintableArray = New Paintable() {Me}
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal info As String(), ByVal developers As String()) As AboutPaintable
        Return New AboutPaintable(info, developers)
        End Function
    

        Public Sub New(ByVal info As String(), ByVal developers As String())
            Me.jfields_AboutPaintable()
        Me.f_info = info
        Me.f_infoBeginWidth = New Integer((Me.f_info.Length) - 1) {}
        Me.f_developers = developers
        Me.f_developersBeginWidth = New Integer((Me.f_developers.Length) - 1) {}
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_charHeight = font_.getHeight()
        Me.f_aboutBeginWidth = (font_.stringWidth(Me.f_ABOUT) >> 1)
        Dim infoSize As Integer = Me.f_info.Length
        If True Then
        Dim index As Integer = 0
        Do While index < infoSize
            Me.f_infoBeginWidth(index) = (font_.stringWidth(Me.f_info(index)) >> 1)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim size As Integer = Me.f_developers.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_developersBeginWidth(index) = (font_.stringWidth(Me.f_developers(index)) >> 1)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overridable Overloads Function getPaintableArrayInstance() As Paintable()
        Return Me.f_paintableArray
        End Function
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        Dim halfWidth As Integer = Me.f_displayInfoSingleton.getLastHalfWidth()
        graphics_.drawString(Me.f_ABOUT, halfWidth - Me.f_aboutBeginWidth, 2 * Me.f_charHeight, Me.f_anchor)
        Dim infoSize As Integer = Me.f_info.Length
        If True Then
        Dim index As Integer = 0
        Do While index < infoSize
            graphics_.drawString(Me.f_info(index), halfWidth - Me.f_infoBeginWidth(index), (4 + index) * Me.f_charHeight, Me.f_anchor)
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Dim size As Integer = Me.f_developers.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            graphics_.drawString(Me.f_developers(index), halfWidth - Me.f_developersBeginWidth(index), ((5 + infoSize) + index) * Me.f_charHeight, Me.f_anchor)
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace


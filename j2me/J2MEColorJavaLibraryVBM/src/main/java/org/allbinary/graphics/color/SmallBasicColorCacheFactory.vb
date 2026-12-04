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

    Public Class SmallBasicColorCacheFactory
        Public f_SIZE As Integer
        Public f_INDEX_TO_COLOR As Integer()
        Public f_BASIC_COLOR_ARRAY As BasicColor()
        Public f_colorIndex As Integer
        Public Shared f_instance As SmallBasicColorCacheFactory

        Shared Sub New()
            SmallBasicColorCacheFactory.f_instance = New SmallBasicColorCacheFactory()
        End Sub

        Private Sub jfields_SmallBasicColorCacheFactory()
            Me.f_SIZE = 255
            Me.f_INDEX_TO_COLOR = New Integer((Me.f_SIZE) - 1) {}
            Me.f_BASIC_COLOR_ARRAY = New BasicColor((Me.f_SIZE) - 1) {}
            Me.f_colorIndex = 0
        End Sub
    

        Public Shared Overloads Function getInstance() As SmallBasicColorCacheFactory
        Return SmallBasicColorCacheFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_SmallBasicColorCacheFactory()
        End Sub
    

        Public Overridable Overloads Sub add(ByVal basicDefaultColor As BasicColor)
        Me.f_BASIC_COLOR_ARRAY(Me.f_colorIndex) = basicDefaultColor
        Me.f_INDEX_TO_COLOR(Me.f_colorIndex) = basicDefaultColor.intValue()
        Me.f_colorIndex += 1
        End Sub
    

        Public Overridable Overloads Function getAndOrCreate(ByVal colorAsInt As Integer) As BasicColor
        Dim basicColor_ As BasicColor = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_SIZE
            If Me.f_INDEX_TO_COLOR(index) = colorAsInt Then
                Return Me.f_BASIC_COLOR_ARRAY(index)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim ALPHA_MASK As Integer = &HFF000000
        basicColor_ = BasicColorFactory.getInstance().createInstanceAN(colorAsInt And ALPHA_MASK, colorAsInt And &H00FFFFFF, StringUtil.getInstance().f_EMPTY_STRING)
        Me.add(basicColor_)
        Return basicColor_
        End Function
    End Class

End Namespace


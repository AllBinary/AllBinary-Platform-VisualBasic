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

    Public Class TrueTypeFontUtilBase
        Public f_shortPattern As String
        Public f_patternAsBytes As SByte()
        Public f_pattern As String
        Public f_charArray As Short()
        Public f__characterWidth As Integer()
        Public f_characterArray As Char()
        Public f_size As Integer
        Public f_lastCapIndex As Integer
        Public f_currentFont As Font
        Public f_scale As Integer
        Public f_CELLS_PER_ROW As Integer
        Public f_fontSize As Integer
        Public f_baseCharWidth As Integer
        Public f_cellSize As Integer
        Public f_textureSize As Integer
        Public f_actualCellsPerRow As Integer

        Private Sub jfields_TrueTypeFontUtilBase()
            Me.f_patternAsBytes = New SByte() {32, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 65, 66, 32, 32, 32, 67, 68, 69, 70, 71, 72, 73, 74, 75, 76, 77, 78, 79, 32, 32, 32, 80, 81, 82, 83, 84, 85, 86, 87, 88, 89, 90, 97, 98, 32, 32, 32, 99, 100, 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 32, 32, 32, 112, 113, 114, 115, 116, 117, 118, 119, 120, 121, 122, 46, 63, 32, 32, 32, 33, 36, 37, 96, -62, -84, -62, -84, 34, -62, -93, -62, -93, 94, 38, 42, 40, 32, 32, 32, 41, 95, 43, 45, 61, 91, 93, 123, 125, 59, 39, 35, 58, 32, 32, 32, 64, 126, 44, 47, 60, 62, 92, 124, -62, -82, -62, -82, -62, -87, -62, -87}
            Me.f_pattern = JString.newString(Me.f_patternAsBytes)
            Me.f_charArray = New Short() {&H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H6f, &H50, &H56, &H6b, &H51, &H52, &H5a, &H6a, &H5c, &H60, &H5b, &H62, &H72, &H63, &H4b, &H73, &H1, &H2, &H3, &H4, &H5, &H6, &H7, &H8, &H9, &Ha, &H6c, &H69, &H74, &H64, &H75, &H4c, &H70, &Hb, &Hc, &H10, &H11, &H12, &H13, &H14, &H15, &H16, &H17, &H18, &H19, &H1a, &H1b, &H1c, &H20, &H21, &H22, &H23, &H24, &H25, &H26, &H27, &H28, &H29, &H2a, &H65, &H76, &H66, &H59, &H61, &H53, &H2b, &H2c, &H30, &H31, &H32, &H33, &H34, &H35, &H36, &H37, &H38, &H39, &H3a, &H3b, &H3c, &H40, &H41, &H42, &H43, &H44, &H45, &H46, &H47, &H48, &H49, &H4a, &H67, &H77, &H68, &H71, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H58, &H0, &H0, &H0, &H0, &H0, &H7b, &H0, &H0, &H55, &H0, &H79, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0, &H0}
            Me.f__characterWidth = New Integer((JString.length(Me.f_pattern)) - 1) {}
            Me.f_characterArray = New Char((1) - 1) {}
            Me.f_size = JString.length(Me.f_pattern)
            Me.f_lastCapIndex = JString.indexOf(Me.f_pattern, "Z"c)
            Me.f_currentFont = Font.getDefaultFont()
        End Sub
    

        Public Sub New(ByVal scale As Integer)
            Me.jfields_TrueTypeFontUtilBase()
        Dim shortPattern As String = StringUtil.getInstance().f_EMPTY_STRING
        If AvianUtil.isAvian() Then
            Dim shortPatterAsByteArray As SByte() = New SByte() {32, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 65, 66, 67, 68, 69, 70, 71, 72, 73, 74, 75, 76, 77, 78, 79, 80, 81, 82, 83, 84, 85, 86, 87, 88, 89, 90, 97, 98, 99, 100, 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113, 114, 115, 116, 117, 118, 119, 120, 121, 122, 46, 63, 33, 36, 37, 96, -62, -84, -62, -84, 34, -62, -93, -62, -93, 94, 38, 42, 40, 41, 95, 43, 45, 61, 91, 93, 123, 125, 59, 39, 35, 58, 64, 126, 44, 47, 60, 62, 92, 124, -62, -82, -62, -82, -62, -87, -62, -87}
            shortPattern = JString.newString(shortPatterAsByteArray)
        Else
            Dim shortPatterAsByteArray As SByte() = New SByte() {32, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 65, 66, 67, 68, 69, 70, 71, 72, 73, 74, 75, 76, 77, 78, 79, 80, 81, 82, 83, 84, 85, 86, 87, 88, 89, 90, 97, 98, 99, 100, 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113, 114, 115, 116, 117, 118, 119, 120, 121, 122, 46, 63, 33, 36, 37, 96, -62, -84, 34, -62, -93, 94, 38, 42, 40, 41, 95, 43, 45, 61, 91, 93, 123, 125, 59, 39, 35, 58, 64, 126, 44, 47, 60, 62, 92, 124, -62, -82, -62, -87}
            shortPattern = JString.newString(shortPatterAsByteArray)
        End If
        Me.f_shortPattern = shortPattern
        Me.f_scale = scale
        Me.f_CELLS_PER_ROW = 16
        Me.f_fontSize = (20 + 6) * Me.f_scale
        Me.f_baseCharWidth = Me.f_fontSize + (6 * Me.f_scale)
        Me.f_cellSize = Me.f_fontSize + (6 * Me.f_scale)
        Me.f_textureSize = Me.getAsTextureSize(Me.f_CELLS_PER_ROW * Me.f_cellSize)
        Me.f_actualCellsPerRow = Me.f_textureSize \ Me.f_cellSize
        End Sub
    

        Public Overridable Overloads Function getAsTextureSize(ByVal textureSize As Integer) As Integer
        If textureSize <= 64 Then
            textureSize = 64
        ElseIf textureSize <= 128 Then
            textureSize = 128
        ElseIf textureSize <= 256 Then
            textureSize = 256
        ElseIf textureSize <= 512 Then
            textureSize = 512
        ElseIf textureSize <= 1024 Then
            textureSize = 1024
        End If
        Return textureSize
        End Function
    

        Public Overridable Overloads Function getCellSize(ByVal cellSize As Integer) As Integer
        If cellSize <= 16 Then
            cellSize = 16
        ElseIf cellSize <= 32 Then
            cellSize = 32
        ElseIf cellSize <= 64 Then
            cellSize = 64
        ElseIf cellSize <= 128 Then
            cellSize = 128
        ElseIf cellSize <= 256 Then
            cellSize = 256
        End If
        Return cellSize
        End Function
    

        Public Overridable Overloads Function getYOffset() As Integer
        Return ((Me.f_scale - 1) * Me.f_cellSize)
        End Function
    End Class

End Namespace


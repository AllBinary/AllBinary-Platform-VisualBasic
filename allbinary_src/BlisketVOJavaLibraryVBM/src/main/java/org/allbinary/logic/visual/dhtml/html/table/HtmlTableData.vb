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

    Public Class HtmlTableData
        Public f_LEFT As String
        Public f_RIGHT As String
        Public f_NONE As String
        Public f_TOP As String
        Public f_BOTTOM As String
        Public f_TOPBOT As String
        Public f_SIDES As String
        Public f_ALL As String
        Public f_BORDERED As String
        Public f_BASIC As String
        Public f_ROWS As String
        Public f_FRAMES As String()
        Public Shared f_instance As HtmlTableData

        Shared Sub New()
            HtmlTableData.f_instance = New HtmlTableData()
        End Sub

        Public Sub New()
            Me.jfields_HtmlTableData()
        End Sub

        Private Sub jfields_HtmlTableData()
            Me.f_LEFT = CommonStrings.getInstance().f_LEFT
            Me.f_RIGHT = CommonStrings.getInstance().f_RIGHT
            Me.f_NONE = "none"
            Me.f_TOP = "top"
            Me.f_BOTTOM = "bottom"
            Me.f_TOPBOT = "topbot"
            Me.f_SIDES = "sides"
            Me.f_ALL = "all"
            Me.f_BORDERED = "border"
            Me.f_BASIC = "basic"
            Me.f_ROWS = "rows"
            Me.f_FRAMES = New String() {Me.f_NONE, Me.f_TOP, Me.f_BOTTOM, Me.f_TOPBOT, Me.f_SIDES, Me.f_ALL, Me.f_BORDERED}
        End Sub
    

        Public Shared Overloads Function getInstance() As HtmlTableData
        Return HtmlTableData.f_instance
        End Function
    End Class

End Namespace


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

    Public Class AboutPaintableFactory
        Public f_paintableArray As Paintable()
        Public Shared f_instance As AboutPaintableFactory

        Shared Sub New()
            AboutPaintableFactory.f_instance = New AboutPaintableFactory()
        End Sub

        Private Sub jfields_AboutPaintableFactory()
            Me.f_paintableArray = New Paintable() {NullPaintable.getInstance()}
        End Sub
    

        Public Shared Overloads Function getInstance() As AboutPaintableFactory
        Return AboutPaintableFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AboutPaintableFactory()
        Dim INFO As String() = New String() {"Built with the", "AllBinary Platform", StringUtil.getInstance().f_EMPTY_STRING, "Comments or Questions:", "support@allbinary.com"}
        Dim DEVELOPERS As String() = New String() {"Developed By:", "Travis Berthelot"}
        Me.f_paintableArray = AboutPaintable.getInstance(INFO, DEVELOPERS).getPaintableArrayInstance()
        End Sub
    End Class

End Namespace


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

    Public Class ProgressCanvasFactory
        Public Shared f_PROGRESS_FORM_SCREEN As Object

        Shared Sub New()
            ProgressCanvasFactory.f_PROGRESS_FORM_SCREEN = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ProgressCanvas
        If JR.same(ProgressCanvasFactory.f_PROGRESS_FORM_SCREEN, NullUtil.getInstance().f_NULL_OBJECT) Then
            ProgressCanvasFactory.f_PROGRESS_FORM_SCREEN = New AndroidBasicTitleProgressBar(StringUtil.getInstance().f_EMPTY_STRING, BasicColorFactory.getInstance().f_BLACK, BasicColorFactory.getInstance().f_WHITE)
        End If
        Return CType(ProgressCanvasFactory.f_PROGRESS_FORM_SCREEN, ProgressCanvas)
        End Function
    

        Public Shared Overloads Function getLazyInstance() As PaintableInterface
        Return NullPaintable.getInstance()
        End Function
    End Class

End Namespace


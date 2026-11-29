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

    Public Class DemoCanvasProgressUtil

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub showProgress(ByVal demoCanvas As DemoCanvas)
        DemoCanvasProgressUtil.showProgressOptionallyInTheBackground(demoCanvas, False)
        End Sub
    

        Public Shared Overloads Sub showProgressOptionallyInTheBackground(ByVal demoCanvas As DemoCanvas, ByVal background As Boolean)
        Dim progressCanvas As ProgressCanvas = ProgressCanvasFactory.getInstance()
        progressCanvas.startBackground(background)
        Dim paintableArray As PaintableInterface() = New PaintableInterface((2) - 1) {}
        paintableArray(0) = progressCanvas
        paintableArray(1) = demoCanvas.getDefaultPaintableInterface()
        demoCanvas.setDefaultPaintableInterface(New PaintableComposite(paintableArray))
        demoCanvas.setPaintableInterface(demoCanvas.getDefaultPaintableInterface())
        End Sub
    End Class

End Namespace


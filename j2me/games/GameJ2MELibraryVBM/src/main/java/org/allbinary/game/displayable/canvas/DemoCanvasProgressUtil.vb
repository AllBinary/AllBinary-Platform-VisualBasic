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
    

        Public Shared Overloads Sub showProgress(ByVal demoCanvas_ As DemoCanvas)
        DemoCanvasProgressUtil.showProgressOptionallyInTheBackground(demoCanvas_, False)
        End Sub
    

        Public Shared Overloads Sub showProgressOptionallyInTheBackground(ByVal demoCanvas_ As DemoCanvas, ByVal background As Boolean)
        Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
        progressCanvas_.startBackground(background)
        Dim paintableArray As PaintableInterface() = New PaintableInterface((2) - 1) {}
        paintableArray(0) = progressCanvas_
        paintableArray(1) = demoCanvas_.getDefaultPaintableInterface()
        demoCanvas_.setDefaultPaintableInterface(New PaintableComposite(paintableArray))
        demoCanvas_.setPaintableInterface(demoCanvas_.getDefaultPaintableInterface())
        End Sub
    End Class

End Namespace


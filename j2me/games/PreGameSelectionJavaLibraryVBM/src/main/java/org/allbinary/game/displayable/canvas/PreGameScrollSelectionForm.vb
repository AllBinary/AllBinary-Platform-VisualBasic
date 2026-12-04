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

    Public Class PreGameScrollSelectionForm
        Inherits ScrollCurrentSelectionForm
    

        Public Sub New(ByVal title As String, ByVal items As ABCustomItem(), ByVal formPaintableFactory As ItemPaintableFactory, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(title, items, formPaintableFactory, 0, 3, False, backgroundBasicColor, foregroundBasicColor)
        
        End Sub
    

        Public Overridable Overloads Sub init(ByVal rectangle_ As Rectangle)
        MyBase.init(rectangle_, FormTypeFactory.getInstance().f_TEMP_HORIZONTAL_FORM)
        End Sub
    End Class

End Namespace


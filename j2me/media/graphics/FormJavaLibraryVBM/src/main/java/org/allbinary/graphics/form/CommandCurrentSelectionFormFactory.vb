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

    Public Class CommandCurrentSelectionFormFactory

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal title As String, ByVal items As ABCustomItem(), ByVal rectangle_ As Rectangle, ByVal formType_ As FormType, ByVal border As Integer, ByVal moveForSmallScreen As Boolean, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor) As ScrollSelectionForm
        If Features.getInstance().isFeature(TouchFeatureFactory.getInstance().f_TOUCH_ENABLED) Then
            Dim scrollSelectionForm_ As ScrollSelectionForm = New CommandCurrentSelectionForm(title, items, border, moveForSmallScreen, backgroundBasicColor, foregroundBasicColor)
            scrollSelectionForm_.init(rectangle_, formType_)
            Return scrollSelectionForm_
        Else
            Return ScrollSelectionFormNoneFactory.getInstance()
        End If
        End Function
    End Class

End Namespace


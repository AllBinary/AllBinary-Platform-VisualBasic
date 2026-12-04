' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class RTSScrollSelectionFormFactory

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal formLabel As String, ByVal items As ABCustomItem()) As ScrollSelectionForm
        Dim basicColorFactory_ As BasicColorFactory = BasicColorFactory.getInstance()
        Dim touchButtonLocationHelper_ As TouchButtonLocationHelper = New TouchButtonLocationHelper()
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Dim menuX As Integer = CommonButtons.getInstance().f_STANDARD_BUTTON_SIZE + touchButtonLocationHelper_.getColumnsRemainderHalf()
        Dim width As Integer = displayInfo.getLastWidth() - (menuX * 2)
        Dim menuRectangle As Rectangle = New Rectangle(PointFactory.getInstance().createXY(menuX, 16), width, CommonButtons.getInstance().f_STANDARD_BUTTON_SIZE)
        Return MultipleScrollSelectionHorizontalForm.createForm(formLabel, items, menuRectangle, FormTypeFactory.getInstance().f_HORIZONTAL_FORM, 0, basicColorFactory_.f_BLACK, basicColorFactory_.f_WHITE)
        End Function
    End Class

End Namespace


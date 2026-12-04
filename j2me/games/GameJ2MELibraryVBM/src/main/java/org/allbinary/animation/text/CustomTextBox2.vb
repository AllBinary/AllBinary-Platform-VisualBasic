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

    Public Class CustomTextBox2
        Inherits CustomTextBox
    

        Public Sub New(ByVal cmdListener As CommandListener, ByVal label As String, ByVal text As String, ByVal maxSize As Integer, ByVal constraints As Integer, ByVal font_ As Font, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(cmdListener, label, text, maxSize, constraints, font_, backgroundBasicColor, foregroundBasicColor)
        
        Me.getTextFieldItem().setFocus(True)
        End Sub
    End Class

End Namespace


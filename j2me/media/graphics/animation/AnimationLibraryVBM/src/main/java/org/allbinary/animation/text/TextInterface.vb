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

    Public Interface TextInterface
        Overloads Sub setTextWithOnMeasure(ByVal text As String, ByVal textChangeListener_ As TextChangeListener)
        Overloads Function getText() As String
        Overloads Sub setText(ByVal text As String)
        Overloads Function getFontHeight() As Integer
        Overloads Function getWidth() As Integer
    End Interface

End Namespace

